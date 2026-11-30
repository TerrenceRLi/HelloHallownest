using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using Modding;
using Newtonsoft.Json;
using UnityEngine;
using UScene = UnityEngine.SceneManagement.Scene;

namespace HelloHallownest
{
    // Developer tool: exports the current room for the Hallownest Room Editor app.
    //
    //   %USERPROFILE%\AppData\LocalLow\Team Cherry\Hollow Knight\HelloHallownest_export\
    //     <Scene>\scene.json   every GameObject (hierarchy, transform, tags, renderer, colliders, FSMs)
    //     img\<hash>.png       what each renderer draws, captured with the game's own textures/shaders
    //
    // Each renderer is drawn on its own by an orthographic camera that only sees a spare layer, so
    // SpriteRenderers, tk2d sprites and the tile-map rock meshes all come out exactly as the game draws
    // them (minus parallax and post effects). Identical images are stored once (named by content hash).
    // The room editor's own edits are taken off during the export: it captures the room as the game
    // builds it (vanilla + this mod's code), and the app shows its edits on top.
    internal static class DevExport
    {
        public static string Root => Path.Combine(Application.persistentDataPath, "HelloHallownest_export");
        private const float Ppu = 64f;
        private const int MaxSize = 2048;

        public class SceneFile
        {
            public string scene, exportedAt, modVersion;
            public string mapZone;   // the game's area of the room (SceneManager.mapZone: CROSSROADS, FOG_CANYON, ...)
            public float[] heroPos, sceneSize;
            public float ppu = Ppu;
            public List<int[]> solid = new();   // solid rock tiles (1x1): runs [y, x0, x1] (x1 inclusive)
            public List<Node> objects = new();
        }

        public class Node
        {
            public string path, name, parent, layer;
            public bool active, activeSelf;
            public int sibling;
            public float[] pos, scale, localScale;
            public float rot;
            public List<string> components = new(), tags = new(), fsms = new();
            public Rend renderer;
            public List<Col> colliders = new();
            public Gate gate;
        }

        public class Gate
        {
            public string targetScene, entryPoint;
            public bool door;
        }

        public class Rend
        {
            public string kind, image, material, sortingLayer, sprite;
            public int sortingOrder, queue;
            public bool enabled;
            public float z;
            public float[] rect, color;
            public bool? flipX, flipY;   // SpriteRenderer mirroring (around the pivot), only when set
        }

        public class Col
        {
            public int index;
            public string kind, layer;
            public bool trigger, enabled, closed;
            public float radius;
            public float[][] points;
        }

        // The room as in a new game: its remembered state (broken walls/planks, opened chests, mined geo
        // rocks, killed one-time enemies...) is taken out of the in-memory save data, the room is
        // reloaded and exported, then the data is put back and the room reloaded again. Saving is off
        // in dev sessions (DevSafety), so the save file never sees the difference.
        public static IEnumerator RunFresh(Loggable log, Action<object> done)
        {
            var gm = GameManager.instance;
            string sceneName = gm.sceneName;
            var sd = gm.sceneData;
            var bools = sd.persistentBoolItems.Where(p => p.sceneName == sceneName).ToList();
            var ints = sd.persistentIntItems.Where(p => p.sceneName == sceneName).ToList();
            var rocks = sd.geoRocks.Where(p => p.sceneName == sceneName).ToList();
            // Leaving a room makes its objects write their state back into this data - stop them first,
            // or the reload would read "broken" again.
            StopSavingState(UnityEngine.SceneManagement.SceneManager.GetActiveScene());
            sd.persistentBoolItems.RemoveAll(p => p.sceneName == sceneName);
            sd.persistentIntItems.RemoveAll(p => p.sceneName == sceneName);
            sd.geoRocks.RemoveAll(p => p.sceneName == sceneName);
            log.Log($"Export fresh: {sceneName} without {bools.Count} saved flags, {ints.Count} counters, {rocks.Count} geo rocks");

            object result = null;
            try
            {
                yield return Reload(sceneName);
                yield return Run(UnityEngine.SceneManagement.SceneManager.GetActiveScene(), log, r => result = r);
            }
            finally
            {
                StopSavingState(UnityEngine.SceneManagement.SceneManager.GetActiveScene());   // the fresh room must not write either
                sd.persistentBoolItems.RemoveAll(p => p.sceneName == sceneName);
                sd.persistentIntItems.RemoveAll(p => p.sceneName == sceneName);
                sd.geoRocks.RemoveAll(p => p.sceneName == sceneName);
                sd.persistentBoolItems.AddRange(bools);
                sd.persistentIntItems.AddRange(ints);
                sd.geoRocks.AddRange(rocks);
            }
            yield return Reload(sceneName);   // back to the room as the save has it
            done(new { ok = true, fresh = true, reset = new { flags = bools.Count, counters = ints.Count, geoRocks = rocks.Count }, export = result });
        }

        private static void StopSavingState(UScene scene)
        {
            var kinds = new HashSet<string> { "PersistentBoolItem", "PersistentIntItem", "GeoRock" };
            foreach (var c in scene.GetRootGameObjects().SelectMany(r => r.GetComponentsInChildren<Component>(true)).Where(c => c != null && kinds.Contains(c.GetType().Name)).ToList())
                UnityEngine.Object.DestroyImmediate(c);
        }

        private static IEnumerator Reload(string sceneName)
        {
            var gm = GameManager.instance;
            string gate = gm.entryGateName;
            if (string.IsNullOrEmpty(gate))
                gate = UnityEngine.Object.FindObjectsOfType<TransitionPoint>().Select(t => t.name).FirstOrDefault() ?? "left1";
            bool loaded = false;
            void OnLoaded(UScene a, UScene b) { if (b.name == sceneName) loaded = true; }
            UnityEngine.SceneManagement.SceneManager.activeSceneChanged += OnLoaded;
            gm.BeginSceneTransition(new GameManager.SceneLoadInfo
            {
                SceneName = sceneName, EntryGateName = gate, HeroLeaveDirection = GlobalEnums.GatePosition.unknown,
                EntryDelay = 0f, WaitForSceneTransitionCameraFade = true,
                Visualization = GameManager.SceneLoadVisualizations.Default, AlwaysUnloadUnusedAssets = false,
            });
            float t = 0;
            while (!loaded && t < 30f) { t += Time.unscaledDeltaTime; yield return null; }
            UnityEngine.SceneManagement.SceneManager.activeSceneChanged -= OnLoaded;
            yield return new WaitForSeconds(4f);   // the room's objects settle, the Knight is placed
        }

        public static IEnumerator Run(UScene scene, Loggable log, Action<object> done)
        {
            string dir = Path.Combine(Root, scene.name), imgDir = Path.Combine(Root, "img");
            Directory.CreateDirectory(dir);
            Directory.CreateDirectory(imgDir);
            log.Log($"Export: {scene.name} -> {dir}");

            Layout.Revert();   // take layout.json + editor edits off (re-applied below)
            yield return null;

            int spare = Enumerable.Range(8, 24).Reverse().FirstOrDefault(l => string.IsNullOrEmpty(LayerMask.LayerToName(l)));
            if (spare == 0) spare = 31;
            var camGo = new GameObject("HelloHallownest Export Camera");
            var cam = camGo.AddComponent<Camera>();
            cam.enabled = false;
            cam.orthographic = true;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0, 0, 0, 0);
            cam.cullingMask = 1 << spare;
            cam.allowHDR = false;
            cam.allowMSAA = false;

            var file = new SceneFile
            {
                scene = scene.name,
                exportedAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                modVersion = typeof(DevExport).Assembly.GetName().Version.ToString(),
            };
            var hero = HeroController.instance;
            if (hero != null) file.heroPos = new[] { R(hero.transform.position.x), R(hero.transform.position.y) };
            file.sceneSize = SceneSize();
            try { var sm = UnityEngine.Object.FindObjectOfType<SceneManager>(); if (sm != null) file.mapZone = sm.mapZone.ToString(); } catch { }
            file.solid = SolidRuns(SolidCells(scene));

            int images = 0, reused = 0, count = 0;
            var all = scene.GetRootGameObjects().SelectMany(r => r.GetComponentsInChildren<Transform>(true)).ToList();
            foreach (var t in all)
            {
                if (t == null) continue;   // destroyed while we yielded (effects, spawned enemies)
                var go = t.gameObject;
                var n = new Node
                {
                    path = SceneQuery.UniquePath(t),
                    name = go.name,
                    parent = t.parent != null ? SceneQuery.UniquePath(t.parent) : null,
                    sibling = t.GetSiblingIndex(),
                    layer = LayerMask.LayerToName(go.layer),
                    active = go.activeInHierarchy,
                    activeSelf = go.activeSelf,
                    pos = new[] { R(t.position.x), R(t.position.y), R(t.position.z) },
                    rot = R(t.eulerAngles.z),
                    scale = new[] { R4(t.lossyScale.x), R4(t.lossyScale.y) },
                    localScale = new[] { R4(t.localScale.x), R4(t.localScale.y) },
                };
                n.components = go.GetComponents<Component>().Where(c => c != null).Select(c => c.GetType().Name).ToList();
                n.fsms = go.GetComponents<PlayMakerFSM>().Select(f => f.FsmName).ToList();

                if (go.GetComponent<TransitionPoint>() is TransitionPoint tp)
                    n.gate = new Gate { targetScene = tp.targetScene, entryPoint = tp.entryPoint, door = tp.isADoor };

                var cols = go.GetComponents<Collider2D>();
                for (int i = 0; i < cols.Length; i++) n.colliders.Add(ExportCollider(cols[i], i));

                var r = go.GetComponent<Renderer>();
                if (r != null && r.GetType().Name != "ParticleSystemRenderer" && r.bounds.size.x > 0.001f && r.bounds.size.y > 0.001f)
                {
                    var b = r.bounds;
                    n.renderer = new Rend
                    {
                        kind = r.GetType().Name,
                        enabled = r.enabled,
                        z = R(b.center.z),
                        rect = new[] { R(b.min.x), R(b.min.y), R(b.max.x), R(b.max.y) },
                        material = r.sharedMaterial != null ? r.sharedMaterial.name : null,
                        queue = r.sharedMaterial != null ? r.sharedMaterial.renderQueue : 0,
                        sortingLayer = r.sortingLayerName,
                        sortingOrder = r.sortingOrder,
                    };
                    if (r is SpriteRenderer sr)
                    {
                        n.renderer.sprite = sr.sprite != null ? sr.sprite.name : null;
                        n.renderer.color = new[] { R(sr.color.r), R(sr.color.g), R(sr.color.b), R(sr.color.a) };
                        if (sr.flipX) n.renderer.flipX = true;
                        if (sr.flipY) n.renderer.flipY = true;
                    }
                    // Only objects that are active can be drawn; inactive ones keep their record (no image).
                    if (go.activeInHierarchy && b.size.x < 400f && b.size.y < 400f)
                    {
                        string name = Capture(cam, r, spare, imgDir, ref reused);
                        if (name != null) { n.renderer.image = "img/" + name; images++; }
                    }
                }
                n.tags = Tags(go, n);
                file.objects.Add(n);
                if (++count % 25 == 0) yield return null;   // keep the game responsive
            }

            UnityEngine.Object.Destroy(camGo);
            File.WriteAllText(Path.Combine(dir, "scene.json"),
                JsonConvert.SerializeObject(file, new JsonSerializerSettings { NullValueHandling = NullValueHandling.Ignore }));
            Layout.Apply(scene, log);

            string msg = $"exported {file.objects.Count} objects, {images} images ({reused} reused) to {dir}";
            log.Log("Export: " + msg);
            done(new { ok = true, scene = scene.name, objects = file.objects.Count, images, reused, dir });
        }

        // Draws only this renderer into a texture covering its bounds; returns the PNG's file name.
        private static string Capture(Camera cam, Renderer r, int layer, string imgDir, ref int reused)
        {
            var b = r.bounds;
            float ppu = Mathf.Min(Ppu, MaxSize / Mathf.Max(b.size.x, b.size.y));
            int w = Mathf.Clamp(Mathf.CeilToInt(b.size.x * ppu), 1, MaxSize), h = Mathf.Clamp(Mathf.CeilToInt(b.size.y * ppu), 1, MaxSize);

            var go = r.gameObject;
            int oldLayer = go.layer;
            bool wasEnabled = r.enabled;
            var rt = RenderTexture.GetTemporary(w, h, 24, RenderTextureFormat.ARGB32);
            try
            {
                go.layer = layer;
                r.enabled = true;
                cam.transform.position = new Vector3(b.center.x, b.center.y, b.min.z - 1f);
                cam.transform.rotation = Quaternion.identity;
                cam.nearClipPlane = 0.01f;
                cam.farClipPlane = b.size.z + 2f;
                cam.orthographicSize = b.size.y / 2f;
                cam.aspect = b.size.x / b.size.y;
                cam.targetTexture = rt;
                cam.Render();

                var prev = RenderTexture.active;
                RenderTexture.active = rt;
                var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
                tex.ReadPixels(new Rect(0, 0, w, h), 0, 0);
                tex.Apply();
                RenderTexture.active = prev;
                byte[] png = tex.EncodeToPNG();
                UnityEngine.Object.Destroy(tex);

                string name;
                using (var md5 = MD5.Create()) name = BitConverter.ToString(md5.ComputeHash(png)).Replace("-", "").Substring(0, 20).ToLowerInvariant() + ".png";
                string path = Path.Combine(imgDir, name);
                if (File.Exists(path)) reused++;
                else File.WriteAllBytes(path, png);
                return name;
            }
            catch (Exception)
            {
                return null;
            }
            finally
            {
                cam.targetTexture = null;
                RenderTexture.ReleaseTemporary(rt);
                go.layer = oldLayer;
                r.enabled = wasEnabled;
            }
        }

        private static Col ExportCollider(Collider2D c, int index)
        {
            var col = new Col
            {
                index = index,
                kind = c.GetType().Name,
                layer = LayerMask.LayerToName(c.gameObject.layer),
                trigger = c.isTrigger,
                enabled = c.enabled,
            };
            var t = c.transform;
            float[] W(Vector2 p) { var v = t.TransformPoint(p); return new[] { R(v.x), R(v.y) }; }
            switch (c)
            {
                case BoxCollider2D b:
                {
                    Vector2 h = b.size / 2f, o = b.offset;
                    col.points = new[] { W(o + new Vector2(-h.x, -h.y)), W(o + new Vector2(h.x, -h.y)), W(o + new Vector2(h.x, h.y)), W(o + new Vector2(-h.x, h.y)) };
                    col.closed = true;
                    break;
                }
                case CircleCollider2D ci:
                {
                    var centre = W(ci.offset);
                    float rad = ci.radius * Mathf.Max(Mathf.Abs(t.lossyScale.x), Mathf.Abs(t.lossyScale.y));
                    col.points = new[] { centre, new[] { R(centre[0] + rad), centre[1] } };
                    col.radius = R(rad);
                    break;
                }
                case PolygonCollider2D p:
                    col.points = (p.pathCount > 0 ? p.GetPath(0) : new Vector2[0]).Select(q => W(q + p.offset)).ToArray();
                    col.closed = true;
                    break;
                case EdgeCollider2D e:
                    col.points = e.points.Select(q => W(q + e.offset)).ToArray();
                    break;
            }
            return col;
        }

        // What the object is, for the editor's filters.
        private static List<string> Tags(GameObject go, Node n)
        {
            var tags = new HashSet<string>();
            var comps = n.components;
            bool Has(string type) => comps.Contains(type);
            bool Fsm(string part) => n.fsms.Any(f => f.IndexOf(part, StringComparison.OrdinalIgnoreCase) >= 0);
            string lname = go.name.ToLowerInvariant();

            if (n.colliders.Any(c => !c.trigger && c.layer == "Terrain")) tags.Add("terrain");
            if (n.colliders.Count > 0 && n.colliders.All(c => c.trigger)) tags.Add("trigger");
            if (Fsm("break") || comps.Any(c => c.Contains("Breakable"))) tags.Add("breakable");
            if (n.layer == "Interactive Object" || Fsm("npc") || Fsm("inspect") || Fsm("conversation") || Fsm("shop") || Fsm("lever") || Fsm("bench") || Fsm("door"))
                tags.Add("interactive");
            if (Has("HealthManager")) tags.Add("enemy");
            if (Has("DamageHero") || n.layer == "Damage All" || lname.Contains("spike") && n.colliders.Count > 0) tags.Add("hazard");
            if (Has("TransitionPoint")) tags.Add("transition");
            if (Has("CameraLockArea")) tags.Add("camera");
            if (Fsm("Darkness Region")) tags.Add("darkness");
            if (HiddenCave.IsShade(go.transform)) tags.Add("secret-mask");
            if (Has("PersistentBoolItem") || Has("PersistentIntItem")) tags.Add("saved-state");
            if (Fsm("Chest") || Fsm("Shiny") || lname.Contains("geo rock")) tags.Add("pickup");
            if (lname.StartsWith("plat_")) tags.Add("platform");
            if (comps.Contains("ParticleSystem")) tags.Add("particles");
            if (comps.Contains("AudioSource") && n.renderer == null && n.colliders.Count == 0) tags.Add("audio");
            string root = go.transform.root.name;
            if (root.EndsWith("TileMap Render Data")) tags.Add("tilemap");
            if (root.StartsWith("HelloHallownest") || root.StartsWith("HHLayout") || root.StartsWith("HHDev") || go.name.StartsWith("HHEdit")) tags.Add("modded");
            if (n.renderer != null)
            {
                if (n.colliders.Count == 0 && !tags.Contains("tilemap")) tags.Add("scenery");
                float z = n.renderer.z;
                tags.Add(z > 0.05f ? "background" : z < -0.05f ? "foreground" : "gameplay-plane");
            }
            if (!n.active) tags.Add("inactive");
            return tags.OrderBy(x => x).ToList();
        }

        // Solid rock = the tile-map render mesh: every 1x1 cell that has triangles.
        public static HashSet<(int, int)> SolidCells(UScene scene)
        {
            var cells = new HashSet<(int, int)>();
            var root = scene.GetRootGameObjects().FirstOrDefault(r => r.name.EndsWith("TileMap Render Data"));
            if (root == null) return cells;
            foreach (var mf in root.GetComponentsInChildren<MeshFilter>(true))
            {
                var mesh = mf.sharedMesh;
                if (mesh == null) continue;
                var v = mesh.vertices;
                for (int s = 0; s < mesh.subMeshCount; s++)
                {
                    var t = mesh.GetTriangles(s);
                    for (int i = 0; i < t.Length; i += 3)
                    {
                        var c = mf.transform.TransformPoint((v[t[i]] + v[t[i + 1]] + v[t[i + 2]]) / 3f);
                        cells.Add((Mathf.FloorToInt(c.x), Mathf.FloorToInt(c.y)));
                    }
                }
            }
            return cells;
        }

        private static List<int[]> SolidRuns(HashSet<(int, int)> cells)
        {
            var runs = new List<int[]>();
            foreach (var row in cells.GroupBy(c => c.Item2).OrderBy(g => g.Key))
            {
                var xs = row.Select(c => c.Item1).OrderBy(x => x).ToList();
                int start = xs[0], prev = xs[0];
                foreach (var x in xs.Skip(1))
                {
                    if (x == prev + 1) { prev = x; continue; }
                    runs.Add(new[] { row.Key, start, prev });
                    start = prev = x;
                }
                runs.Add(new[] { row.Key, start, prev });
            }
            return runs;
        }

        private static float[] SceneSize()
        {
            var gm = GameManager.instance;
            float Get(string field) =>
                gm != null && gm.GetType().GetField(field) is var f && f != null && f.GetValue(gm) is float v ? R(v) : 0f;
            return new[] { Get("sceneWidth"), Get("sceneHeight") };
        }

        private static float R(float v) => Mathf.Round(v * 100f) / 100f;
        private static float R4(float v) => Mathf.Round(v * 10000f) / 10000f;
    }
}
