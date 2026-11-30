using System.Collections.Generic;
using System.Linq;
using Modding;
using UnityEngine;
using UScene = UnityEngine.SceneManagement.Scene;

namespace HelloHallownest
{
    // Shades, camera limits and breakable walls/floors drawn in the room editor (ops "shade", "camera",
    // "breakable" in editor-edits.json), built in any room after the other editor edits.
    //
    // - shade: rectangles with the same `group` make one soft-edged black shade at depth `z` (default -2,
    //   so the room's foreground stays over it). It fades away while the Knight is inside any of its
    //   rectangles; decorations nearer the camera that sit mostly inside it fade with it. `level` sets
    //   the lantern darkness while inside.
    // - camera: while the Knight is inside the rectangle (or its `group` shade is open), the view stays
    //   inside the rectangle.
    // - breakable: the game's breakable wall (Cliffs_01) or King's Pass's breakable floor, sized to the
    //   rectangle. Walls face `facing`; "double" sides mirror the art onto the back; with a `group` the
    //   art only shows while that shade is open (a secret wall). Saved per room like the cave walls.
    public static class EditorFeatures
    {
        private const string WallScene = "Cliffs_01", WallPath = "Breakable Wall";
        private const string FloorScene = "Tutorial_01", FloorPath = "_Scenery/Break Floor 1";
        private static readonly string[] FloorPieces = { "floor 1", "floor 2", "wood small", "wood large", "Solid" };
        private const float FadeSpeed = 3f;

        private static GameObject wallTemplate, floorTemplate;
        public static bool ResetEachVisit;   // the "reset each visit" setting (ResetHiddenCave)

        private class Shade
        {
            public string Name;
            public List<Rect> Rects = new();
            public int? Level;
            public float Z;
            public SpriteRenderer Renderer;
            public readonly List<(SpriteRenderer r, Color c)> FrontArt = new();
            public bool Inside;
            public float Phase = 1f;   // 1 = covered
            public bool Open => Phase < 0.5f;
            public bool In(Vector3 p, float m) => Rects.Any(r => p.x > r.xMin - m && p.x < r.xMax + m && p.y > r.yMin - m && p.y < r.yMax + m);
        }

        private class Breakable
        {
            public GameObject Go;
            public string Group;
            public List<(SpriteRenderer orig, SpriteRenderer copy)> Mirror = new();
            public GameObject MirrorRoot;
        }

        // King's Pass's hidden cave and secret tunnel keep their hand-made art and shading in code;
        // shade / camera items in these groups only carry their settings, and breakables with these
        // ids replace their walls (keeping the walls' old save ids).
        public static readonly HashSet<string> BuiltinGroups = new() { "hidden cave", "secret tunnel" };
        private static readonly Dictionary<string, string> BuiltinSaveIds = new()
        {
            ["cave-wall"] = "HelloHallownest Cave Wall",
            ["tunnel-left"] = "HelloHallownest Tunnel Wall L",
            ["tunnel-right"] = "HelloHallownest Tunnel Wall R",
        };
        public class BuiltinShadeSettings { public List<Rect> Rects = new(); public int? Level; public bool Outside = true; }
        public class BuiltinCameraSettings { public Rect Rect; public bool Follow = true; }
        private static readonly Dictionary<string, BuiltinShadeSettings> builtinShades = new();
        private static readonly Dictionary<string, BuiltinCameraSettings> builtinCameras = new();
        private static readonly Dictionary<string, GameObject> breakableById = new();
        public static readonly Dictionary<string, bool> BuiltinOpen = new();   // set by HiddenCave / SecretTunnel each frame

        public static BuiltinShadeSettings BuiltinShade(string group) => builtinShades.TryGetValue(group, out var s) ? s : null;
        public static BuiltinCameraSettings BuiltinCamera(string group) => builtinCameras.TryGetValue(group, out var c) ? c : null;
        public static GameObject GetBreakable(string id) => id != null && breakableById.TryGetValue(id, out var go) && go ? go : null;

        private static readonly List<Shade> shades = new();
        private class CameraLimit { public Rect Rect; public string Group; public bool Follow, LockX = true, LockY = true; }
        private static readonly List<CameraLimit> cameras = new();
        private const float CameraEase = 2.5f;   // per second: ~0.4 s to cover most of the way, ~1.2 s to settle
        // The game's camera starts each frame from where we left it, so the limit itself is eased: on
        // entering, its edges close in from around the current view; on leaving, they widen until they
        // no longer touch the view.
        private static CameraLimit activeCamera;
        private static Rect easedLimit;
        private static float followX;
        private static bool releasing;

        // Darkness areas: while the Knight is inside, the lantern darkness is set to the area's level.
        private static readonly List<(Rect rect, int level)> darkAreas = new();
        private static int currentArea = -1;
        private static int? appliedLevel;
        private static readonly List<Breakable> breakables = new();
        private static readonly List<GameObject> spawned = new();
        private static int? outsideDarkness;
        private static float sinceBuilt;

        public static bool HasShades => shades.Count > 0;
        public static bool HasCameras => cameras.Count > 0;
        public static string DebugState => string.Join(" | ", shades.Select(s => $"shade {s.Name}: inside={s.Inside} cover={s.Phase:F2}"))
            + $" | cameras={cameras.Count} darkness areas={darkAreas.Count} (in #{currentArea}, level {appliedLevel?.ToString() ?? "-"}) breakables={string.Join(",", breakables.Select(b => b.Go ? b.Go.name + (Broken(b.Go) ? " broken" : " intact") : "?"))}";

        private const string RockScene = "Town", RockPath = "black_solid 413";   // the game's own black filler sprite
        private static GameObject rockTemplate;
        public static IEnumerable<(string, string)> PreloadNames => new[] { (WallScene, WallPath), (FloorScene, FloorPath), (RockScene, RockPath) };

        public static void SetTemplates(Dictionary<string, Dictionary<string, GameObject>> preloaded)
        {
            if (preloaded.TryGetValue(WallScene, out var a) && a.TryGetValue(WallPath, out var w)) wallTemplate = w;
            if (preloaded.TryGetValue(FloorScene, out var b) && b.TryGetValue(FloorPath, out var f)) floorTemplate = f;
            if (preloaded.TryGetValue(RockScene, out var c) && c.TryGetValue(RockPath, out var r)) rockTemplate = r;
        }

        // ---------- building ----------

        public static void Build(UScene scene, List<EditorEdits.Op> ops, List<string> problems, Loggable log)
        {
            Clear();
            sinceBuilt = 0f;
            foreach (var g in ops.Where(o => o.op == "shade").GroupBy(o => string.IsNullOrEmpty(o.group) ? "shade" : o.group))
            {
                if (BuiltinGroups.Contains(g.Key))
                {
                    builtinShades[g.Key] = new BuiltinShadeSettings
                    {
                        Rects = g.Select(R).ToList(), Level = g.Select(o => o.level).FirstOrDefault(l => l != null),
                        Outside = g.Select(o => o.outside).FirstOrDefault(v => v != null) ?? true,
                    };
                    continue;
                }
                try { shades.Add(BuildShade(g.Key, g.ToList())); }
                catch (System.Exception e) { problems.Add($"shade '{g.Key}': {e.Message}"); }
            }
            foreach (var o in ops.Where(o => o.op == "camera"))
            {
                if (o.group != null && BuiltinGroups.Contains(o.group)) builtinCameras[o.group] = new BuiltinCameraSettings { Rect = R(o), Follow = o.follow ?? true };
                else cameras.Add(new CameraLimit { Rect = R(o), Group = string.IsNullOrEmpty(o.group) ? null : o.group, Follow = o.follow ?? false, LockX = o.lockX ?? true, LockY = o.lockY ?? true });
            }
            foreach (var o in ops.Where(o => o.op == "solid"))   // also in real rooms: their packed rock (from older builds) is switched off on entry
            {
                try { BuildRock(o); }
                catch (System.Exception e) { problems.Add($"rock {o.id}: {e.Message}"); }
            }
            foreach (var o in ops.Where(o => o.op == "darkness"))
                darkAreas.Add((R(o), o.level ?? 1));
            foreach (var o in ops.Where(o => o.op == "breakable"))
            {
                try
                {
                    var b = BuildBreakable(scene, o);
                    if (b == null) { problems.Add($"breakable {o.id}: template not loaded"); continue; }
                    breakables.Add(b);
                    if (o.id != null) breakableById[o.id] = b.Go;
                }
                catch (System.Exception e) { problems.Add($"breakable {o.id}: {e.Message}"); }
            }
            foreach (var s in shades) FindFrontArt(scene, s);
            if (shades.Count + cameras.Count + breakables.Count > 0)
                log.Log($"Editor features: {shades.Count} shades, {cameras.Count} camera limits, {breakables.Count} breakables - {DebugState}");
        }

        public static void Clear()
        {
            RestoreLighting(HeroController.SilentInstance);
            foreach (var s in shades) foreach (var (r, c) in s.FrontArt) if (r) r.color = c;
            foreach (var go in spawned) if (go) Object.Destroy(go);
            spawned.Clear(); shades.Clear(); cameras.Clear(); breakables.Clear();
            builtinShades.Clear(); builtinCameras.Clear(); breakableById.Clear(); BuiltinOpen.Clear();
            darkAreas.Clear(); currentArea = -1;
            activeCamera = null; releasing = false;
        }

        private static Rect R(EditorEdits.Op o) => Rect.MinMaxRect(Mathf.Min(o.x0 ?? 0, o.x1 ?? 0), Mathf.Min(o.y0 ?? 0, o.y1 ?? 0), Mathf.Max(o.x0 ?? 0, o.x1 ?? 0), Mathf.Max(o.y0 ?? 0, o.y1 ?? 0));

        // One generated texture: opaque over the rectangles, fading out over each one's soft edge
        // (its own top width above it).
        private static Shade BuildShade(string name, List<EditorEdits.Op> ops)
        {
            var s = new Shade { Name = name, Level = ops.Select(o => o.level).FirstOrDefault(l => l != null), Z = ops.Select(o => o.z).FirstOrDefault(z => z != null) ?? -2f };
            var parts = ops.Select(o => (rect: R(o), soft: Mathf.Max(0.01f, o.soft ?? 1.2f), top: Mathf.Max(0.01f, o.softTop ?? o.soft ?? 1.2f))).ToList();
            s.Rects = parts.Select(p => p.rect).ToList();
            float m = parts.Max(p => Mathf.Max(p.soft, p.top));
            var B = Rect.MinMaxRect(parts.Min(p => p.rect.xMin) - m, parts.Min(p => p.rect.yMin) - m, parts.Max(p => p.rect.xMax) + m, parts.Max(p => p.rect.yMax) + m);
            int ppu = Mathf.Clamp(Mathf.FloorToInt(2048f / Mathf.Max(B.width, B.height)), 2, 16);
            int w = Mathf.CeilToInt(B.width * ppu), h = Mathf.CeilToInt(B.height * ppu);
            var px = new Color32[w * h];
            for (int j = 0; j < h; j++)
                for (int i = 0; i < w; i++)
                {
                    float x = B.xMin + (i + 0.5f) / ppu, y = B.yMin + (j + 0.5f) / ppu;
                    float a = 0f;
                    foreach (var (r, soft, top) in parts)
                    {
                        float dx = Mathf.Max(r.xMin - x, 0f, x - r.xMax), dy = Mathf.Max(r.yMin - y, 0f, y - r.yMax);
                        float d = Mathf.Sqrt(dx * dx + dy * dy);
                        float width = y > r.yMax ? top : soft;
                        a = Mathf.Max(a, 1f - Mathf.SmoothStep(0f, 1f, d / width));
                        if (a >= 1f) break;
                    }
                    px[j * w + i] = new Color32(0, 0, 0, (byte)Mathf.RoundToInt(a * 255));
                }
            var tex = new Texture2D(w, h) { wrapMode = TextureWrapMode.Clamp };
            tex.SetPixels32(px);
            tex.Apply();
            var go = new GameObject("HelloHallownest Editor Shade " + name);
            go.transform.position = new Vector3(B.xMin, B.yMin, s.Z);
            s.Renderer = go.AddComponent<SpriteRenderer>();
            s.Renderer.sprite = Sprite.Create(tex, new Rect(0, 0, w, h), Vector2.zero, ppu);
            s.Renderer.sharedMaterial = new Material(Shader.Find("Sprites/Default"));
            spawned.Add(go);
            return s;
        }

        // Sprites nearer the camera than the shade that are mostly inside it fade with it.
        private static void FindFrontArt(UScene scene, Shade s)
        {
            foreach (var r in scene.GetRootGameObjects().SelectMany(g => g.GetComponentsInChildren<SpriteRenderer>()))
            {
                if (!r.enabled || r.sprite == null || r.transform.position.z >= s.Z) continue;
                if (r.transform.root.name.StartsWith("HelloHallownest") || r.GetComponentInParent<HeroController>() != null) continue;
                if (breakables.Any(b => b.Go && r.transform.IsChildOf(b.Go.transform))) continue;
                Bounds b0 = r.bounds;
                float area = b0.size.x * b0.size.y;
                if (area <= 0f) continue;
                float inside = s.Rects.Sum(t => Mathf.Max(0f, Mathf.Min(b0.max.x, t.xMax) - Mathf.Max(b0.min.x, t.xMin)) *
                                                Mathf.Max(0f, Mathf.Min(b0.max.y, t.yMax) - Mathf.Max(b0.min.y, t.yMin)));
                if (inside / area >= 0.4f) s.FrontArt.Add((r, r.color));
            }
        }

        // Solid rock: a terrain hitbox filling the rectangle, drawn with the game's black filler sprite
        // (its own material, so it sorts against room art like the real rock).
        private static void BuildRock(EditorEdits.Op o)
        {
            if (o.points != null && o.points.Length >= 3) { BuildRockShape(o); return; }
            var rect = R(o);
            var root = new GameObject("HHEdit rock " + (o.id ?? ""));
            var hit = new GameObject("Hitbox") { layer = 8 };   // Terrain
            hit.transform.SetParent(root.transform, false);
            var box = hit.AddComponent<BoxCollider2D>();
            box.offset = rect.center; box.size = rect.size;
            if (rockTemplate != null)
            {
                var art = Object.Instantiate(rockTemplate);
                art.name = "Art";
                foreach (var col in art.GetComponentsInChildren<Collider2D>(true)) Object.DestroyImmediate(col);
                art.transform.SetParent(root.transform, true);
                art.SetActive(true);
                var sr = art.GetComponentInChildren<SpriteRenderer>(true);
                if (sr != null && sr.sprite != null)
                {
                    art.transform.rotation = Quaternion.identity;
                    var size = sr.sprite.bounds.size;
                    art.transform.localScale = new Vector3(rect.width / size.x, rect.height / size.y, 1f);
                    var b = sr.bounds;
                    art.transform.position += new Vector3(rect.xMin - b.min.x, rect.yMin - b.min.y, -art.transform.position.z);   // z 0 like the room's own rock (further back it goes behind the Knight's light glow)
                }
            }
            spawned.Add(root);
        }

        // A rock drawn as an outline in the editor: a polygon terrain hitbox, and black art of the same shape
        // (a mesh with the game's sprite shader, sorted like the black filler sprite, at z 0).
        private static void BuildRockShape(EditorEdits.Op o)
        {
            var pts = o.points.Select(p => new Vector2(p[0], p[1])).ToArray();
            var root = new GameObject("HHEdit rock " + (o.id ?? ""));
            var hit = new GameObject("Hitbox") { layer = 8 };   // Terrain
            hit.transform.SetParent(root.transform, false);
            hit.AddComponent<PolygonCollider2D>().points = pts;

            var art = new GameObject("Art");
            art.transform.SetParent(root.transform, false);
            var mesh = new Mesh { name = "HHEdit rock shape" };
            mesh.vertices = pts.Select(p => new Vector3(p.x, p.y, 0)).ToArray();
            mesh.triangles = Triangulate(pts);
            mesh.colors = pts.Select(_ => Color.black).ToArray();
            mesh.RecalculateBounds();
            art.AddComponent<MeshFilter>().sharedMesh = mesh;
            var mr = art.AddComponent<MeshRenderer>();
            mr.sharedMaterial = RockShapeMaterial ??= new Material(Shader.Find("Sprites/Default")) { color = Color.black };
            var tsr = rockTemplate != null ? rockTemplate.GetComponentInChildren<SpriteRenderer>(true) : null;
            if (tsr != null) { mr.sortingLayerID = tsr.sortingLayerID; mr.sortingOrder = tsr.sortingOrder; }
            spawned.Add(root);
        }
        private static Material RockShapeMaterial;

        // Ear clipping for a simple polygon (either winding).
        internal static int[] Triangulate(Vector2[] p)
        {
            int n = p.Length;
            var idx = Enumerable.Range(0, n).ToList();
            float area = 0;
            for (int i = 0; i < n; i++) { var a = p[i]; var b = p[(i + 1) % n]; area += a.x * b.y - b.x * a.y; }
            if (area < 0) idx.Reverse();   // make it counter-clockwise
            var tris = new List<int>();
            bool Convex(Vector2 a, Vector2 b, Vector2 c) => (b.x - a.x) * (c.y - a.y) - (b.y - a.y) * (c.x - a.x) > 1e-7f;
            bool Inside(Vector2 q, Vector2 a, Vector2 b, Vector2 c)
            {
                float d1 = (b.x - a.x) * (q.y - a.y) - (b.y - a.y) * (q.x - a.x);
                float d2 = (c.x - b.x) * (q.y - b.y) - (c.y - b.y) * (q.x - b.x);
                float d3 = (a.x - c.x) * (q.y - c.y) - (a.y - c.y) * (q.x - c.x);
                return d1 >= -1e-7f && d2 >= -1e-7f && d3 >= -1e-7f;
            }
            int guard = 0;
            while (idx.Count > 3 && guard++ < 10000)
            {
                bool cut = false;
                for (int i = 0; i < idx.Count; i++)
                {
                    int ia = idx[(i + idx.Count - 1) % idx.Count], ib = idx[i], ic = idx[(i + 1) % idx.Count];
                    if (!Convex(p[ia], p[ib], p[ic])) continue;
                    bool ear = true;
                    foreach (int j in idx)
                        if (j != ia && j != ib && j != ic && p[j] != p[ia] && p[j] != p[ib] && p[j] != p[ic] && Inside(p[j], p[ia], p[ib], p[ic])) { ear = false; break; }
                    if (!ear) continue;
                    tris.Add(ia); tris.Add(ib); tris.Add(ic);
                    idx.RemoveAt(i);
                    cut = true;
                    break;
                }
                if (!cut) break;   // not a simple polygon: what's left isn't filled
            }
            if (idx.Count == 3) { tris.Add(idx[0]); tris.Add(idx[1]); tris.Add(idx[2]); }
            return tris.ToArray();
        }

        private static Breakable BuildBreakable(UScene scene, EditorEdits.Op o)
        {
            bool floor = o.kind == "floor";
            var template = floor ? floorTemplate : wallTemplate;
            if (template == null) return null;
            var rect = R(o);
            string id = o.id != null && BuiltinSaveIds.TryGetValue(o.id, out var keep) ? keep : "HHEdit " + (o.id ?? $"breakable {rect.xMin:F1},{rect.yMin:F1}");
            if (ResetEachVisit)
                GameManager.instance.sceneData.SaveMyState(new PersistentBoolData { id = id, sceneName = scene.name, activated = false, semiPersistent = false });

            var go = Object.Instantiate(template);
            go.name = id;
            foreach (var pbi in go.GetComponentsInChildren<PersistentBoolItem>(true))
            {
                pbi.persistentBoolData.id = id;
                pbi.persistentBoolData.sceneName = scene.name;
            }
            foreach (var name in new[] { "Masks", "Camera Locks" })
                if (go.transform.Find(name) is Transform t) Object.DestroyImmediate(t.gameObject);
            if (floor)
                foreach (var piece in FloorPieces)
                    if (go.transform.Find(piece) is Transform t) t.gameObject.SetActive(true);   // they come switched off with the preloaded floor

            go.transform.position = Vector3.zero;
            Physics2D.SyncTransforms();
            var col = floor ? go.transform.Find("Solid")?.GetComponent<Collider2D>() : go.GetComponent<Collider2D>();
            if (col == null) { Object.Destroy(go); throw new System.Exception("no hitbox on the template"); }
            if (!col.enabled) col.enabled = true;
            Bounds b = BoundsOf(col);
            var s = go.transform.localScale;
            if (floor)
            {
                float k = rect.width / b.size.x;   // the plank keeps its proportions
                go.transform.localScale = new Vector3(s.x * k, s.y * k, s.z);
            }
            else
            {
                float kx = rect.width / b.size.x, ky = rect.height / b.size.y;
                bool flip = (o.facing ?? "right") == "right";   // the game's wall faces left
                go.transform.localScale = new Vector3(s.x * kx * (flip ? -1 : 1), s.y * ky, s.z);
            }
            Physics2D.SyncTransforms();
            b = BoundsOf(col);
            // floor: its top on the rectangle's top; wall: fills the rectangle
            var target = floor ? new Vector3(rect.xMin, rect.yMax - b.size.y) : new Vector3(rect.xMin, rect.yMin);
            go.transform.position += target - b.min;
            go.SetActive(true);
            Physics2D.SyncTransforms();
            spawned.Add(go);

            var result = new Breakable { Go = go, Group = string.IsNullOrEmpty(o.group) ? null : o.group };
            if (!floor && o.sides == "double") MirrorArt(result, BoundsOf(col).center.x);
            return result;
        }

        private static Bounds BoundsOf(Collider2D col)
        {
            if (col is BoxCollider2D box)   // inactive objects report empty bounds: compute from the shape
            {
                var t = box.transform;
                var c = (Vector2)t.TransformPoint(box.offset);
                var e = Vector2.Scale(box.size / 2f, new Vector2(Mathf.Abs(t.lossyScale.x), Mathf.Abs(t.lossyScale.y)));
                return new Bounds(c, e * 2f);
            }
            if (col is PolygonCollider2D poly && poly.points.Length > 0)
            {
                var pts = poly.points.Select(p => (Vector2)poly.transform.TransformPoint(p + poly.offset)).ToList();
                var bb = new Bounds(pts[0], Vector3.zero);
                foreach (var p in pts) bb.Encapsulate(p);
                return bb;
            }
            return col.bounds;
        }

        // The art again, mirrored across the wall's centre, so its back shows the cracked face too.
        private static void MirrorArt(Breakable b, float centerX)
        {
            var root = new GameObject(b.Go.name + " back");
            root.transform.position = new Vector3(centerX, 0, 0);
            root.transform.localScale = new Vector3(-1, 1, 1);
            foreach (var sr in b.Go.GetComponentsInChildren<SpriteRenderer>(true))
            {
                var copy = new GameObject(sr.name);
                copy.transform.SetParent(root.transform, false);
                var d = sr.transform.position - root.transform.position;
                copy.transform.localPosition = new Vector3(d.x, d.y, d.z + 0.001f);   // the root's -1 scale mirrors x
                copy.transform.localRotation = sr.transform.rotation;
                var ls = sr.transform.lossyScale;
                copy.transform.localScale = ls;
                var r = copy.AddComponent<SpriteRenderer>();
                r.sprite = sr.sprite; r.color = sr.color; r.sharedMaterial = sr.sharedMaterial;
                r.sortingLayerID = sr.sortingLayerID; r.sortingOrder = sr.sortingOrder;
                r.flipX = sr.flipX; r.flipY = sr.flipY;
                r.enabled = sr.enabled && sr.gameObject.activeInHierarchy;
                b.Mirror.Add((sr, r));
            }
            b.MirrorRoot = root;
            spawned.Add(root);
        }

        private static bool Broken(GameObject go)
        {
            if (!go || !go.activeInHierarchy) return true;
            var solid = go.transform.Find("Solid");
            var col = solid != null ? solid.GetComponent<Collider2D>() : go.GetComponent<Collider2D>();
            return col == null || !col.enabled || !col.gameObject.activeInHierarchy;
        }

        // ---------- every frame ----------

        public static void Update(HeroController hero)
        {
            if (shades.Count + breakables.Count + darkAreas.Count == 0 || hero == null) return;
            sinceBuilt += Time.deltaTime;
            Vector3 p = hero.transform.position;
            foreach (var s in shades)
            {
                if (!s.Inside && s.In(p, 0.2f)) s.Inside = true;
                else if (s.Inside && !s.In(p, 0.6f)) s.Inside = false;
                float target = s.Inside ? 0f : 1f;
                s.Phase = sinceBuilt < 0.6f ? target : Mathf.MoveTowards(s.Phase, target, Time.deltaTime * FadeSpeed);   // arriving inside: shown at once
                float k = Mathf.SmoothStep(0f, 1f, s.Phase);
                if (s.Renderer) s.Renderer.color = new Color(1, 1, 1, k);
                foreach (var (r, c) in s.FrontArt) if (r) r.color = new Color(c.r, c.g, c.b, c.a * (1f - k));
            }

            // darkness: the shade the Knight is in, else the darkness area (stays until 0.4 units outside it)
            int? want = shades.FirstOrDefault(s => s.Inside && s.Level != null)?.Level;
            if (want == null)
            {
                bool In(Rect r, float m) => p.x > r.xMin - m && p.x < r.xMax + m && p.y > r.yMin - m && p.y < r.yMax + m;
                if (currentArea < 0 || currentArea >= darkAreas.Count || !In(darkAreas[currentArea].rect, 0.4f))
                    currentArea = darkAreas.FindIndex(d => In(d.rect, 0f));
                if (currentArea >= 0) want = darkAreas[currentArea].level;
            }
            if (hero.isHeroInPosition && want != appliedLevel)
            {
                if (want == null) RestoreLighting(hero);
                else
                {
                    int? before = TownTunnel.ApplyDarkness(hero, want.Value);
                    if (outsideDarkness == null) outsideDarkness = before;   // the room's own level, restored on leaving
                    appliedLevel = want;
                }
            }

            foreach (var b in breakables)
            {
                if (!b.Go) continue;
                bool broken = Broken(b.Go);
                if (b.Group != null)
                {
                    bool show = !broken && (shades.Any(s => s.Name == b.Group && s.Open) || (BuiltinOpen.TryGetValue(b.Group, out var bo) && bo));
                    foreach (var r in b.Go.GetComponentsInChildren<Renderer>(true))
                        if (r.GetType().Name != "ParticleSystemRenderer" && r.enabled != show) r.enabled = show;
                }
                foreach (var (orig, copy) in b.Mirror)
                {
                    if (!copy) continue;
                    bool on = orig && orig.enabled && orig.gameObject.activeInHierarchy && !broken;
                    if (copy.enabled != on) copy.enabled = on;
                    if (on) { copy.sprite = orig.sprite; copy.color = orig.color; }
                }
            }
        }

        private static void RestoreLighting(HeroController hero)
        {
            appliedLevel = null;
            if (outsideDarkness is not int level) return;
            outsideDarkness = null;
            if (hero) TownTunnel.ApplyDarkness(hero, level);
        }

        // After the game (and the other camera tweaks) placed the camera: keep the view inside the
        // active camera limit.
        internal static void ClampCamera(CameraController controller)
        {
            var hero = HeroController.SilentInstance;
            if (cameras.Count == 0 || !hero || !controller.cam) return;
            if (CaveCamera.ViewportBottomLeft(controller.cam) is not Vector3 lo || CaveCamera.ViewportTopRight(controller.cam) is not Vector3 hi) return;
            Vector3 p = hero.transform.position;
            var game = controller.transform.position;
            var view = Rect.MinMaxRect(lo.x, lo.y, hi.x, hi.y);
            float k = sinceBuilt < 0.6f ? 1f : 1f - Mathf.Exp(-Time.deltaTime * CameraEase);   // arriving in a room: at once
            Rect Lerp(Rect a, Rect b) => Rect.MinMaxRect(Mathf.Lerp(a.xMin, b.xMin, k), Mathf.Lerp(a.yMin, b.yMin, k), Mathf.Lerp(a.xMax, b.xMax, k), Mathf.Lerp(a.yMax, b.yMax, k));

            var c = cameras.FirstOrDefault(x => x.Group != null ? shades.Any(s => s.Name == x.Group && s.Inside) : x.Rect.Contains(p));
            if (c != null)
            {
                if (activeCamera != c || releasing)
                {
                    if (activeCamera != c) { easedLimit = Union(view, c.Rect); followX = game.x; }
                    activeCamera = c; releasing = false;
                }
                easedLimit = Lerp(easedLimit, c.Rect);
                if (c.Follow) followX = Mathf.Lerp(followX, p.x, k);
            }
            else if (activeCamera != null)
            {
                releasing = true;
                var wide = easedLimit; wide.xMin -= 3f; wide.yMin -= 3f; wide.xMax += 3f; wide.yMax += 3f;   // recedes ~7 units/s
                easedLimit = Lerp(easedLimit, wide);
                followX = Mathf.Lerp(followX, game.x, k);
            }
            else return;

            var cam = activeCamera;
            float dx = cam.Follow ? followX - game.x : 0f;
            if (cam.LockX) dx += Shift(lo.x + dx, hi.x + dx, easedLimit.xMin, easedLimit.xMax);
            float dy = cam.LockY ? Shift(lo.y, hi.y, easedLimit.yMin, easedLimit.yMax) : 0f;
            controller.transform.position = game + new Vector3(dx, dy, 0f);

            // released once the widened limit and the follow no longer move the view
            if (releasing && Mathf.Abs(dx) < 0.01f && Mathf.Abs(dy) < 0.01f &&
                easedLimit.xMin < view.xMin - 2f && easedLimit.xMax > view.xMax + 2f && easedLimit.yMin < view.yMin - 2f && easedLimit.yMax > view.yMax + 2f)
            { activeCamera = null; releasing = false; }
        }

        private static Rect Union(Rect a, Rect b) => Rect.MinMaxRect(Mathf.Min(a.xMin, b.xMin), Mathf.Min(a.yMin, b.yMin), Mathf.Max(a.xMax, b.xMax), Mathf.Max(a.yMax, b.yMax));

        // How far to move a view [lo, hi] so it fits in [min, max] (centred if it's larger).
        private static float Shift(float lo, float hi, float min, float max)
        {
            if (hi - lo >= max - min) return (min + max) / 2f - (lo + hi) / 2f;
            if (lo < min) return min - lo;
            if (hi > max) return max - hi;
            return 0f;
        }
    }
}
