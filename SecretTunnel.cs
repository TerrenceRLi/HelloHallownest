using System.Collections.Generic;
using System.Linq;
using Modding;
using UnityEngine;
using UScene = UnityEngine.SceneManagement.Scene;

namespace HelloHallownest
{
    // King's Pass: a secret tunnel through the rock between the high platform room (wall face x = 153)
    // and the Fury of the Fallen chest room (its ceiling notch at x 166..169), at y 19..22.
    //
    // - Two hidden breakable walls seal its ends: from outside their art is hidden and their faces sit
    //   flush with the rock, so there's nothing to see or stand on. From inside the tunnel you see the
    //   cracked wall you have to break.
    // - From outside the tunnel looks like solid rock: the room's black rock mesh stays in place. When
    //   the Knight steps in, soft-edged shades fade in around the tunnel, the rock mesh is cut and the
    //   tunnel art fades in. A Deepnest-style darkness region (level 2) shrinks the light to a small
    //   circle around the Knight; dense foreground drips leave the road barely visible.
    // - Walls are saved like the cave's and use the same "reset each visit" setting.
    public class SecretTunnel
    {
        private const string Scene = HiddenCave.Scene;
        private const string WallScene = "Cliffs_01", WallPath = "Breakable Wall";
        private const string LeftId = "HelloHallownest Tunnel Wall L", RightId = "HelloHallownest Tunnel Wall R";
        private const string DarknessTemplatePath = "_Scenery/Darkness Region (9)";
        private const string LeftDarknessPath = "_Scenery/Darkness Region (3)";

        // Tunnel geometry (world units, King's Pass tiles are 1x1)
        private const float Floor = 19f, Ceiling = 22f;
        private const float Mouth = 153f;          // the platform room's rock face
        private const float NotchFace = 166f;      // the chest room notch's rock face (right wall's right side)
        private const float NotchEnd = 169f;       // the notch, opened up to y 22 once the right wall breaks
        private const float CollisionLeft = 152f;  // also clears the slanted roof collider just in front of the face
        private const float CollisionRightOpen = 170.6f;   // ...and where it meets y 22 past the notch
        private const float OverlayZ = -0.02f;
        private const int DarknessLevel = 2;       // Deepnest without a lantern

        private static readonly Vector2 ExampleProbe = new(110.2f, 55.4f);
        private static readonly Rect ExampleRegion = new(102.5f, 52.5f, 120f - 102.5f, 61f - 52.5f);
        private const float ExampleToTunnelX = 50f;   // example x 102.5 -> 152.5

        private readonly GameObject wallTemplate;
        private readonly Loggable log;
        private readonly Sprite solidSprite, fadeLeft, fadeRight, fadeUp, fadeDown;
        private Material overlayMaterial;

        // Per visit
        private GameObject leftWall, rightWall, art, terrain, outside, inner, darkness;
        private SpriteRenderer innerRenderer;
        private PlayMakerFSM darknessFsm;
        private int leftRoomDarkness = -1, chestRoomDarkness = 1;
        private float wallWidth = 1f;
        private float floorEnd = 165f;             // where the tunnel floor ends at the exit hole (measured)
        private readonly List<SpriteRenderer> outsidePanels = new();   // 4 solid far panels + 1 generated shade around the tunnel
        private readonly List<Renderer> hiddenMasks = new();           // the chest room's secret mask, off while inside
        private SpriteRenderer dimmer;                                  // darkens even the Knight's own light
        private Sprite shadeSprite;
        private readonly List<(SpriteRenderer r, Color c)> artSprites = new();   // faded with the transition
        private readonly List<Collider2D> replaced = new();          // original terrain colliders we cut (disabled)
        private readonly List<(MeshFilter mf, int[][] tris)> meshes = new();   // rock mesh chunks + their original triangles
        private readonly List<(Renderer r, Color c)> hiddenRoomArt = new();   // faded out while the tunnel is shown
        private UScene scene;
        private bool active, leftBroken, rightBroken, revealed, swapped;
        private float phase;   // 0 = outside view .. 1 = tunnel fully shown, surroundings black
        private const float FadeSpeed = 1.1f;   // ~0.9 s for the whole cross-fade
        private const int ArtOrderShift = -20;  // copied tunnel art sorts below the inner shade (-19), the Knight stays above
        private int artLayer;
        // Settings from the room editor's items (null = the built-in behaviour)
        private EditorFeatures.BuiltinShadeSettings shadeItem;
        private EditorFeatures.BuiltinCameraSettings cameraItem;
        private const string Group = "secret tunnel";

        public static SecretTunnel Current { get; private set; }
        public bool IsBuilt => active;
        public string DebugState =>
            $"left={(leftBroken ? "broken" : "intact")} right={(rightBroken ? "broken" : "intact")} revealed={revealed} phase={phase:F2} swapped={swapped}";

        public SecretTunnel(Dictionary<string, Dictionary<string, GameObject>> preloaded, Loggable log)
        {
            this.log = log;
            if (preloaded.TryGetValue(WallScene, out var objs) && objs.TryGetValue(WallPath, out var w) && w != null)
            {
                wallTemplate = w;
                foreach (var name in new[] { "Masks", "Camera Locks" })
                    if (wallTemplate.transform.Find(name) is Transform t) Object.DestroyImmediate(t.gameObject);
            }
            else log.LogWarn("Secret tunnel: breakable wall template not found");
            solidSprite = HiddenCave.MakeSolidSprite();
            fadeLeft = MakeFade(horizontal: true, blackAtHigh: false);    // black on the left, clear on the right
            fadeRight = MakeFade(horizontal: true, blackAtHigh: true);
            fadeUp = MakeFade(horizontal: false, blackAtHigh: true);      // clear at the bottom, black at the top
            fadeDown = MakeFade(horizontal: false, blackAtHigh: false);
        }

        // ---------- Dev helpers ----------
        public bool BreakWall(bool right)
        {
            var fsm = (right ? rightWall : leftWall)?.LocateMyFSM("breakable_wall_v2");
            if (fsm == null) return false;
            fsm.SetState("Break");
            return true;
        }

        // ---------- Building (activeSceneChanged) ----------

        public void OnSceneChanged(UScene to, bool resetEachVisit)
        {
            active = false;
            Current = this;
            CaveCamera.FollowHero = false;
            if (to.name != Scene || wallTemplate == null) return;

            if (resetEachVisit)
                foreach (var id in new[] { LeftId, RightId })
                    GameManager.instance.sceneData.SaveMyState(new PersistentBoolData { id = id, sceneName = Scene, activated = false, semiPersistent = false });

            scene = to;
            overlayMaterial ??= new Material(Shader.Find("Sprites/Default")) { renderQueue = 5000 };   // above glow effects too
            replaced.Clear(); meshes.Clear(); hiddenRoomArt.Clear(); outsidePanels.Clear();
            leftBroken = rightBroken = revealed = swapped = false;
            phase = 0;

            FindRockMeshes();
            shadeItem = EditorFeatures.BuiltinShade(Group);
            cameraItem = EditorFeatures.BuiltinCamera(Group);
            // the editor's wall items, if any (built by EditorFeatures with the same save ids)
            leftWall = EditorFeatures.GetBreakable("tunnel-left") ?? SpawnWall(LeftId, alignLeft: Mouth, faceRight: true);
            rightWall = EditorFeatures.GetBreakable("tunnel-right") ?? SpawnWall(RightId, alignRight: NotchFace, faceRight: false);
            if (EditorFeatures.GetBreakable("tunnel-left") is GameObject lw && lw.GetComponent<Collider2D>() is Collider2D lc) { Physics2D.SyncTransforms(); wallWidth = lc.bounds.size.x; }
            RebuildTerrain();
            art = BuildArt();
            art.SetActive(false);
            BuildShades();
            if (shadeItem == null || shadeItem.Level != null) BuildDarknessRegion();   // the editor's shade item can turn it off
            else { darkness = null; darknessFsm = null; }
            active = true;
            log.Log("Secret tunnel: built");
        }

        // The wall is scaled uniformly so its collider fills the tunnel's height (3 units), flush with the
        // rock on the outside. Its art is only shown from inside, mirrored to face the tunnel.
        private GameObject SpawnWall(string id, float alignLeft = float.NaN, float alignRight = float.NaN, bool faceRight = false)
        {
            var w = Object.Instantiate(wallTemplate);
            w.name = id;
            HiddenCave.SetSaveId(w, id);
            w.SetActive(true);

            Physics2D.SyncTransforms();
            var col = w.GetComponent<Collider2D>();
            Bounds b = col.bounds;
            float k = (Ceiling - Floor) / b.size.y;
            w.transform.localScale = Vector3.Scale(w.transform.localScale, new Vector3(k, k, 1f));
            Physics2D.SyncTransforms();
            b = col.bounds;
            float dx = float.IsNaN(alignLeft) ? alignRight - b.max.x : alignLeft - b.min.x;
            w.transform.position += new Vector3(dx, Floor - b.min.y, 0);
            Physics2D.SyncTransforms();
            wallWidth = col.bounds.size.x;
            foreach (var sr in w.GetComponentsInChildren<SpriteRenderer>(true)) sr.flipX = faceRight ^ sr.flipX;
            ShowArt(w, false);
            log.Log($"Secret tunnel: {id} collider x[{col.bounds.min.x:F2}..{col.bounds.max.x:F2}] y[{col.bounds.min.y:F2}..{col.bounds.max.y:F2}]");
            return w;
        }

        private static void ShowArt(GameObject w, bool show)
        {
            foreach (var r in w.GetComponentsInChildren<Renderer>(true))
                if (r.GetType().Name != "ParticleSystemRenderer" && r.enabled != show) r.enabled = show;   // keep its debris particles
        }

        // ---------- Collision ----------

        // Cuts the tunnel out of every terrain collider (the tile chunks' outlines and the slanted
        // "roof collider" polygons), then adds the tunnel's own floor and ceiling, joined to where the
        // cut outlines end so there are no stray stubs. Rebuilt from the untouched originals when the
        // opening grows (right wall broken).
        private void RebuildTerrain()
        {
            if (terrain != null) Object.Destroy(terrain);
            terrain = new GameObject("HelloHallownest Tunnel Terrain") { layer = 8 };   // 8 = Terrain

            float right = rightBroken ? CollisionRightOpen : NotchFace;
            var cut = Rect.MinMaxRect(CollisionLeft, Floor, right, Ceiling);
            var widest = Rect.MinMaxRect(CollisionLeft, Floor, CollisionRightOpen, Ceiling);

            if (replaced.Count == 0)
                foreach (var col in scene.GetRootGameObjects().SelectMany(r => r.GetComponentsInChildren<Collider2D>()))
                {
                    if (col.isTrigger || !col.enabled || col.gameObject.layer != 8) continue;
                    if (!(col is EdgeCollider2D || col is PolygonCollider2D)) continue;
                    if (col.transform.root.name.StartsWith("HelloHallownest")) continue;
                    if (HiddenCave.Segments(col).Any(seg => Inside(seg.Item1, seg.Item2, widest, out _, out _))) replaced.Add(col);
                }

            int pieces = 0;
            var cutEnds = new List<Vector2>();   // where kept outlines stop at the cut
            foreach (var col in replaced)
            {
                col.enabled = false;
                var chains = new List<List<Vector2>>();
                void Keep(Vector2 a, Vector2 b)
                {
                    if ((b - a).sqrMagnitude < 1e-8f) return;
                    var last = chains.Count > 0 ? chains[chains.Count - 1] : null;
                    if (last != null && last.Count == 0) { last.Add(a); last.Add(b); }
                    else if (last != null && (last[last.Count - 1] - a).sqrMagnitude < 1e-6f) last.Add(b);
                    else chains.Add(new List<Vector2> { a, b });
                }
                foreach (var (a, b) in HiddenCave.Segments(col))
                {
                    if (!Inside(a, b, cut, out float t0, out float t1) || t1 - t0 < 1e-4f) { Keep(a, b); continue; }
                    if (t0 > 1e-4f) { Keep(a, Vector2.Lerp(a, b, t0)); cutEnds.Add(Vector2.Lerp(a, b, t0)); }
                    chains.Add(new List<Vector2>());   // break the chain at the cut
                    if (t1 < 1f - 1e-4f) { Keep(Vector2.Lerp(a, b, t1), b); cutEnds.Add(Vector2.Lerp(a, b, t1)); }
                }
                foreach (var c in chains.Where(c => c.Count >= 2)) { AddEdge(c.ToArray()); pieces++; }
            }

            // Join the tunnel's surfaces to the cut outlines (the slanted roof collider meets the ceiling
            // left of the tile face, and the floor right of the hole's edge).
            float EndOn(float y, float x0, float x1, bool max, float fallback)
            {
                var xs = cutEnds.Where(p => Mathf.Abs(p.y - y) < 0.02f && p.x >= x0 && p.x <= x1).Select(p => p.x).ToList();
                return xs.Count == 0 ? fallback : max ? xs.Max() : xs.Min();
            }
            float ceilingLeft = EndOn(Ceiling, CollisionLeft, Mouth, max: false, Mouth);
            float ceilingRight = rightBroken ? EndOn(Ceiling, NotchEnd, CollisionRightOpen, max: true, NotchEnd) : NotchFace;
            floorEnd = EndOn(Floor, NotchFace - 2f, NotchFace, max: true, NotchFace - 1f);
            AddEdge(new Vector2(ceilingLeft, Ceiling), new Vector2(ceilingRight, Ceiling));
            AddEdge(new Vector2(Mouth, Floor), new Vector2(floorEnd, Floor));
            if (!rightBroken) AddEdge(new Vector2(NotchFace, Ceiling), new Vector2(NotchFace, 20f));   // rock above the notch
            log.Log($"Secret tunnel: terrain cut x[{cut.xMin}..{cut.xMax}] y[{Floor}..{Ceiling}] in {replaced.Count} colliders " +
                    $"({pieces} pieces kept); ceiling {ceilingLeft:F2}..{ceilingRight:F2}, floor {Mouth}..{floorEnd:F2}");
        }

        private void AddEdge(params Vector2[] points) => terrain.AddComponent<EdgeCollider2D>().points = points;

        // Liang-Barsky: the part [t0, t1] of segment a-b inside the closed rect r.
        private static bool Inside(Vector2 a, Vector2 b, Rect r, out float t0, out float t1)
        {
            float lo = 0, hi = 1;
            Vector2 d = b - a;
            bool Edge(float p, float q)
            {
                if (Mathf.Abs(p) < 1e-6f) return q >= -1e-4f;
                float t = q / p;
                if (p < 0) { if (t > hi) return false; if (t > lo) lo = t; }
                else { if (t < lo) return false; if (t < hi) hi = t; }
                return true;
            }
            bool inside = Edge(-d.x, a.x - r.xMin) && Edge(d.x, r.xMax - a.x) && Edge(-d.y, a.y - r.yMin) && Edge(d.y, r.yMax - a.y);
            t0 = lo; t1 = hi;
            return inside;
        }

        // ---------- Rock mesh (the black "shade" you see from outside) ----------

        private void FindRockMeshes()
        {
            var root = scene.GetRootGameObjects().FirstOrDefault(r => r.name == "TileMap Render Data");
            if (root == null) { log.LogWarn("Secret tunnel: no tile-map render data"); return; }
            var area = Rect.MinMaxRect(Mouth, Floor, NotchEnd, Ceiling);
            foreach (var mf in root.GetComponentsInChildren<MeshFilter>(true))
            {
                if (mf.sharedMesh == null) continue;
                var b = mf.GetComponent<Renderer>().bounds;
                if (!area.Overlaps(new Rect(b.min.x, b.min.y, b.size.x, b.size.y))) continue;
                Mesh mesh = mf.mesh;   // per-instance copy
                meshes.Add((mf, Enumerable.Range(0, mesh.subMeshCount).Select(mesh.GetTriangles).ToArray()));
            }
        }

        private void SetRockCut(Rect? cut)
        {
            foreach (var (mf, tris) in meshes)
            {
                Mesh mesh = mf.mesh;
                Vector3[] v = mesh.vertices;
                for (int s = 0; s < tris.Length; s++)
                {
                    if (cut == null) { mesh.SetTriangles(tris[s], s); continue; }
                    var keep = new List<int>(tris[s].Length);
                    for (int i = 0; i < tris[s].Length; i += 3)
                    {
                        Vector3 c = mf.transform.TransformPoint((v[tris[s][i]] + v[tris[s][i + 1]] + v[tris[s][i + 2]]) / 3f);
                        if (cut.Value.Contains(new Vector2(c.x, c.y))) continue;
                        keep.Add(tris[s][i]); keep.Add(tris[s][i + 1]); keep.Add(tris[s][i + 2]);
                    }
                    mesh.SetTriangles(keep, s);
                }
            }
        }

        // The open part of the tunnel: from the mouth (or the left wall) to the notch (or the right wall).
        private Rect Visible => Rect.MinMaxRect(leftBroken ? Mouth : Mouth + wallWidth, Floor,
                                                rightBroken ? NotchEnd : NotchFace - wallWidth, Ceiling);
        // Where the rock mesh is cut: also behind an intact wall, so its art stands against the tunnel's
        // background rather than black rock.
        private Rect MeshCut => Rect.MinMaxRect(Mouth, Floor, rightBroken ? NotchEnd : NotchFace, Ceiling);

        // ---------- Art ----------

        private GameObject BuildArt()
        {
            var root = new GameObject("HelloHallownest Tunnel Art");
            Physics2D.SyncTransforms();
            var down = Physics2D.Raycast(ExampleProbe, Vector2.down, 5f, 1 << 8);
            float exFloor = down.collider ? down.point.y : 54f;
            Vector3 delta = new(ExampleToTunnelX, Floor - exFloor, 0);

            int bg = 0, floor = 0;
            foreach (var r in scene.GetRootGameObjects().SelectMany(g => g.GetComponentsInChildren<SpriteRenderer>()))
            {
                if (!r.enabled || r.sprite == null || r.transform.root.name.StartsWith("HelloHallownest")) continue;
                Bounds b = r.bounds;
                if (!ExampleRegion.Overlaps(new Rect(b.min.x, b.min.y, b.size.x, b.size.y))) continue;
                if (HiddenCave.IsShade(r.transform) || r.GetComponentInParent<HealthManager>() != null) continue;
                float z = r.transform.position.z;
                string path = r.transform.parent != null ? r.transform.parent.name + "/" + r.name : r.name;

                // The example's floor stones (the walkable cobbles just below its floor line)...
                bool isFloor = path.StartsWith("floor_1") && b.max.y < exFloor + 0.6f && b.min.y > exFloor - 1.6f;
                // ...and its background layers (behind the Knight; no foreground rocks or the big root,
                // no far-away glow planes or black fill planes).
                bool isBackground = z > 0.05f && z < 10f && b.size.x < 30f && b.size.y < 25f && !r.name.StartsWith("black_solid");
                if (!isFloor && !isBackground) continue;

                if (isFloor)
                {
                    // The floor ends at the exit hole: pull pieces that would overhang it back.
                    float over = b.max.x + delta.x - (floorEnd + 0.2f);
                    Copy(r, root.transform, delta - new Vector3(Mathf.Max(0f, over), 0, 0), 0.55f);
                    floor++;
                    // Floor pieces start ~0.7 right of the mouth: add a second copy shifted left to fill it.
                    if (b.min.x + delta.x < Mouth + 1.5f) Copy(r, root.transform, delta + new Vector3(-4.5f, 0, 0), 0.55f);
                }
                else { Copy(r, root.transform, delta, 0.32f); bg++; artLayer = r.sortingLayerID; }
            }

            // Big black drips: a row behind the Knight and two dense, thick rows in front of everything,
            // plus thick floor spikes in front - the road is only glimpsed between them.
            Drips(root.transform, "Ceiling Drips Back", 1.4f, 4, hanging: true, z: 0.03f, order: -1, thickness: 1.3f);
            Drips(root.transform, "Ceiling Drips Front", 2.3f, 21, hanging: true, z: -0.4f, order: 60, thickness: 2.2f, density: 3.2f);
            Drips(root.transform, "Ceiling Drips Front 2", 1.8f, 57, hanging: true, z: -0.45f, order: 61, thickness: 1.6f);
            Drips(root.transform, "Floor Spikes Front", 1.6f, 33, hanging: false, z: -0.4f, order: 60, thickness: 2.0f, density: 3.0f);
            Drips(root.transform, "Floor Spikes Front 2", 1.1f, 71, hanging: false, z: -0.45f, order: 61, thickness: 1.4f);
            // A few huge ones scattered at random spots, heights and tilts, and big rock silhouettes of
            // different sizes on the floor - nothing lined up.
            var rnd = new System.Random(1234);
            float R(float a, float b) => a + (float)rnd.NextDouble() * (b - a);
            for (int i = 0; i < 6; i++)
            {
                bool hanging = i % 3 != 2;
                float x = R(Mouth + 0.8f, (hanging ? NotchEnd : floorEnd) - 1.5f);
                var go = new GameObject(hanging ? "Huge Drip" : "Huge Spike");
                go.transform.SetParent(root.transform);
                float w = R(0.9f, 1.8f), h = hanging ? R(1.6f, 2.8f) : R(1.0f, 1.8f);
                var sr = go.AddComponent<SpriteRenderer>();
                sr.sprite = HiddenCave.MakeSpikeSprite(w, h, 300 + i, hanging, thickness: R(3.5f, 6f), density: 1.2f);
                sr.sortingOrder = 62;
                float y = hanging ? Ceiling + R(0.1f, 0.45f) - h : Floor - R(0.35f, 0.6f);
                go.transform.position = new Vector3(x, y, R(-0.7f, -0.5f));
                go.transform.rotation = Quaternion.Euler(0, 0, R(-9f, 9f));
            }
            BigRock(root.transform, "rocks_FG_114", 155.6f, 3.6f, Floor + 1.15f, flip: false, tilt: -4f);
            BigRock(root.transform, "rocks_FG_112", 159.1f, 2.1f, Floor + 0.5f, flip: true, tilt: 6f);
            BigRock(root.transform, "rocks_FG_112", 162.2f, 3.1f, Floor + 0.95f, flip: false, tilt: 3f);
            artSprites.Clear();
            foreach (var sr in root.GetComponentsInChildren<SpriteRenderer>(true)) artSprites.Add((sr, sr.color));
            log.Log($"Secret tunnel: art copied ({bg} background, {floor} floor sprites; example floor y={exFloor:F2})");
            return root;
        }

        // One of King's Pass's own foreground rock silhouettes, scaled to `width` and placed by its drawn
        // bounds (standing with its top at `edge`, or hanging upside-down from the ceiling at `edge`).
        private void BigRock(Transform parent, string name, float x, float width, float edge, bool flip, bool hanging = false, float tilt = 0f)
        {
            var src = SceneQuery.Find(scene, "_Scenery/" + name)?.GetComponent<SpriteRenderer>();
            if (src == null || src.sprite == null) { log.LogWarn($"Secret tunnel: rock '{name}' not found"); return; }
            var go = new GameObject("Big Rock " + name);
            go.transform.SetParent(parent, false);
            var r = go.AddComponent<SpriteRenderer>();
            r.sprite = src.sprite;
            r.sharedMaterial = src.sharedMaterial;
            r.color = new Color(0.25f, 0.25f, 0.3f, 1f);   // near-black silhouette
            r.flipX = flip ^ src.flipX;
            r.flipY = hanging;
            r.sortingLayerID = src.sortingLayerID;
            r.sortingOrder = 63;
            float k = width / src.sprite.bounds.size.x;
            go.transform.localScale = new Vector3(k, k, 1f);
            go.transform.position = new Vector3(0, 0, -0.6f);
            Bounds b = r.bounds;
            float dy = hanging ? edge - b.max.y + (b.size.y * 0.45f) : edge - b.max.y;   // hanging: mostly inside the ceiling
            go.transform.position = new Vector3(x - b.center.x, dy, -0.6f);
            go.transform.rotation = Quaternion.Euler(0, 0, tilt);
        }

        private static void Copy(SpriteRenderer sr, Transform parent, Vector3 delta, float brightness)
        {
            var c = new GameObject(sr.name);
            c.transform.SetParent(parent);
            c.transform.position = sr.transform.position + delta;
            c.transform.rotation = sr.transform.rotation;
            c.transform.localScale = sr.transform.lossyScale;
            var n = c.AddComponent<SpriteRenderer>();
            n.sprite = sr.sprite;
            var col = sr.color;
            n.color = new Color(col.r * brightness, col.g * brightness, col.b * brightness, col.a);
            n.flipX = sr.flipX;
            n.flipY = sr.flipY;
            n.sharedMaterial = sr.sharedMaterial;
            n.sortingLayerID = sr.sortingLayerID;
            n.sortingOrder = sr.sortingOrder + ArtOrderShift;
        }

        // A row of drips (hanging) or spikes (standing) along the tunnel, built from uneven segments with
        // their own offsets, lengths and slight tilts, so the row doesn't read as one straight band.
        private void Drips(Transform parent, string name, float height, int seed, bool hanging, float z, int order,
                           float thickness = 1f, float density = 4.5f)
        {
            float x0 = Mouth, x1 = hanging ? NotchEnd + 0.6f : floorEnd;   // not past the mouth: it would show in the room
            var rnd = new System.Random(seed * 7919);
            float R(float a, float b) => a + (float)rnd.NextDouble() * (b - a);
            int part = 0;
            for (float x = x0; x < x1; part++)
            {
                float w = Mathf.Min(R(1.6f, 3.6f), x1 - x);
                if (w < 0.4f) break;
                float h = height * R(0.7f, 1.2f);
                float edgeY = hanging ? Ceiling + R(0.1f, 0.45f) : Floor - R(0.25f, 0.5f);
                var go = new GameObject($"{name} {part}");
                go.transform.SetParent(parent);
                go.transform.position = new Vector3(x - 0.2f, hanging ? edgeY - h : edgeY, z + R(-0.05f, 0.05f));
                go.transform.rotation = Quaternion.Euler(0, 0, R(-3f, 3f));
                var r = go.AddComponent<SpriteRenderer>();
                r.sprite = HiddenCave.MakeSpikeSprite(w + 0.4f, h, seed * 31 + part, hanging, thickness, density);
                r.sortingOrder = order;
                x += w;
            }
        }

        // ---------- Darkness (like Deepnest's dark rooms) ----------

        // A copy of the room's own darkness trigger, resized to the tunnel and set to level 2: the Knight's
        // light shrinks to a small circle while inside. On leaving, it restores the level of the side the
        // Knight leaves to (the platform room's -1 or the chest room's 1).
        private void BuildDarknessRegion()
        {
            var template = SceneQuery.Find(scene, DarknessTemplatePath);
            if (template == null) { log.LogWarn("Secret tunnel: darkness region template not found"); return; }
            int Level(string path) =>
                SceneQuery.Find(scene, path)?.LocateMyFSM("Darkness Region")?.FsmVariables.GetFsmInt("Darkness").Value ?? 0;
            leftRoomDarkness = Level(LeftDarknessPath);
            chestRoomDarkness = Level(DarknessTemplatePath);

            darkness = Object.Instantiate(template);
            darkness.name = "HelloHallownest Tunnel Darkness";
            darkness.transform.SetPositionAndRotation(Vector3.zero, Quaternion.identity);
            darkness.transform.localScale = Vector3.one;
            var boxes = darkness.GetComponents<BoxCollider2D>();
            for (int i = 1; i < boxes.Length; i++) Object.Destroy(boxes[i]);
            var area = Rect.MinMaxRect(Mouth + 0.3f, Floor, NotchEnd, Ceiling + 0.3f);
            boxes[0].offset = area.center;
            boxes[0].size = area.size;
            darknessFsm = darkness.LocateMyFSM("Darkness Region");
            darknessFsm.FsmVariables.GetFsmInt("Darkness").Value = shadeItem?.Level ?? DarknessLevel;
            log.Log($"Secret tunnel: darkness region {DarknessLevel} (platform room {leftRoomDarkness}, chest room {chestRoomDarkness})");
        }

        // ---------- Shades ----------

        private void BuildShades()
        {
            // "Outside": black around the tunnel while the Knight is inside it, with soft edges.
            outside = new GameObject("HelloHallownest Tunnel Outside Shade");
            for (int i = 0; i < 5; i++) Panel(outside.transform);

            // A soft dark disc that follows the Knight: deeper than the game's darkest light radius,
            // so the Knight is barely visible inside.
            dimmer = Panel(outside.transform);
            outsidePanels.Remove(dimmer);
            dimmer.sprite = MakeDimmer();
            outside.SetActive(false);

            // "Inner": black over the tunnel art that fades out as you enter. It sorts just above the copied
            // art but below the Knight, so the Knight stays visible while the tunnel fades in.
            inner = new GameObject("HelloHallownest Tunnel Inner Shade");
            innerRenderer = Panel(inner.transform);
            innerRenderer.sharedMaterial = new Material(Shader.Find("Sprites/Default"));
            innerRenderer.sortingLayerID = artLayer;
            innerRenderer.sortingOrder = ArtOrderShift + 1;
            // exactly the tunnel (a larger box darkened the platform room's far background in a visible rectangle)
            Place(innerRenderer, solidSprite, Mouth, Floor - 0.95f, NotchEnd, Ceiling + 0.3f);
            inner.SetActive(false);
        }

        // Black outside the drawn tunnel. One generated texture covers the area around the tunnel (soft
        // edges, open ends fading to black over their last 2 units inside, the rooms below the floor kept
        // dark); four solid panels abut it on each side. Nothing overlaps, so fading them together never
        // shows darker stacked rectangles.
        private void PlaceOutsidePanels()
        {
            Rect v = MeshCut;
            var R = Rect.MinMaxRect(v.xMin - 3f, Floor - 3f, v.xMax + 3f, Ceiling + 2.5f);
            Place(outsidePanels[0], solidSprite, R.xMin - 300f, -300f, R.xMin, 300f);
            Place(outsidePanels[1], solidSprite, R.xMax, -300f, R.xMax + 300f, 300f);
            Place(outsidePanels[2], solidSprite, R.xMin, R.yMax, R.xMax, 300f);
            Place(outsidePanels[3], solidSprite, R.xMin, -300f, R.xMax, R.yMin);

            const int ppu = 16;
            int w = Mathf.CeilToInt(R.width * ppu), h = Mathf.CeilToInt(R.height * ppu);
            float top = Ceiling + 0.3f, stonesBottom = Floor - 0.95f;
            float S(float t) => Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(t));
            var px = new Color32[w * h];
            for (int j = 0; j < h; j++)
                for (int i = 0; i < w; i++)
                {
                    float x = R.xMin + (i + 0.5f) / ppu, y = R.yMin + (j + 0.5f) / ppu;
                    float hx = 0f;
                    if (x >= v.xMin && x <= v.xMax)
                    {
                        hx = 1f;
                        if (leftBroken) hx *= S((x - v.xMin) / 2f);
                        if (rightBroken) hx *= S((v.xMax - x) / 2f);
                    }
                    float vy = y > top ? 1f - S(y - top) : y >= stonesBottom ? 1f : 1f - S((stonesBottom - y) / 0.4f);
                    if (y < Floor)
                    {
                        if (x < Mouth + 2.3f && y < stonesBottom) vy = 0f;                       // under the platform room's overhang
                        if (x > 162.9f && y < stonesBottom) vy = 0f;                              // under the chest room's ceiling
                        if (x >= NotchFace - 1f && x <= floorEnd && y < Floor - 0.25f) vy = 0f;  // notch right under the floor's end
                        if (!rightBroken && x >= NotchFace - 1f) vy = 0f;                        // notch next to the intact wall
                        if (rightBroken && x > floorEnd) vy = S((y - (Floor - 1.6f)) / 1.6f);    // exit hole fades down into the dark
                    }
                    float a = 1f - hx * vy;
                    px[j * w + i] = new Color32(255, 255, 255, (byte)Mathf.RoundToInt(a * 255));
                }
            if (shadeSprite != null) { Object.Destroy(shadeSprite.texture); Object.Destroy(shadeSprite); }
            var tex = new Texture2D(w, h) { wrapMode = TextureWrapMode.Clamp };
            tex.SetPixels32(px);
            tex.Apply();
            shadeSprite = Sprite.Create(tex, new Rect(0, 0, w, h), Vector2.zero, ppu);
            outsidePanels[4].sprite = shadeSprite;
            outsidePanels[4].transform.position = new Vector3(R.xMin, R.yMin, OverlayZ);
            outsidePanels[4].transform.localScale = Vector3.one;
        }

        // Radial dark disc, 1 unit across (scaled to 40, larger than the view): 55% dark at the centre.
        private static Sprite MakeDimmer()
        {
            const int n = 128;
            var px = new Color32[n * n];
            for (int y = 0; y < n; y++)
                for (int x = 0; x < n; x++)
                {
                    float dx = (x + 0.5f) / n - 0.5f, dy = (y + 0.5f) / n - 0.5f;
                    float r = Mathf.Sqrt(dx * dx + dy * dy) * 2f;
                    // 40 units across: 55% dark within ~0.6 units of the Knight, 97% from ~6.5 units on
                    float a = Mathf.Lerp(0.55f, 0.97f, Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.03f, 0.33f, r)));
                    px[y * n + x] = new Color32(255, 255, 255, (byte)Mathf.RoundToInt(a * 255));
                }
            var tex = new Texture2D(n, n) { wrapMode = TextureWrapMode.Clamp };
            tex.SetPixels32(px);
            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, n, n), new Vector2(0.5f, 0.5f), n);
        }

        private SpriteRenderer Panel(Transform parent)
        {
            var go = new GameObject("Panel");
            go.transform.SetParent(parent);
            var r = go.AddComponent<SpriteRenderer>();
            r.sprite = solidSprite;
            r.color = Color.black;
            r.sharedMaterial = overlayMaterial;
            if (parent == outside?.transform) outsidePanels.Add(r);
            return r;
        }

        private static void Place(SpriteRenderer r, Sprite sprite, float x0, float y0, float x1, float y1)
        {
            r.sprite = sprite;
            r.transform.position = new Vector3(x0, y0, OverlayZ);
            r.transform.localScale = new Vector3(x1 - x0, y1 - y0, 1f);
        }

        // 1x1-unit gradient (scaled to size), pivot bottom-left. blackAtHigh: opaque at the right/top end.
        private static Sprite MakeFade(bool horizontal, bool blackAtHigh)
        {
            const int n = 64;
            var px = new Color32[n * n];
            for (int y = 0; y < n; y++)
                for (int x = 0; x < n; x++)
                {
                    float u = ((horizontal ? x : y) + 0.5f) / n;
                    float a = Mathf.SmoothStep(0f, 1f, blackAtHigh ? u : 1f - u);
                    px[y * n + x] = new Color32(255, 255, 255, (byte)Mathf.RoundToInt(a * 255));
                }
            var tex = new Texture2D(n, n) { wrapMode = TextureWrapMode.Clamp };
            tex.SetPixels32(px);
            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, n, n), Vector2.zero, n);
        }

        // While the tunnel is shown, the platform room's own rock art in front of it fades out (it would
        // otherwise cover the tunnel). Sprites fade with the shades; other renderers just switch off.
        private void HideRoomArt(bool hide)
        {
            foreach (var (r, c) in hiddenRoomArt)
                if (r) { r.enabled = true; if (r is SpriteRenderer sr) sr.color = c; }
            hiddenRoomArt.Clear();
            ShowMasks(true);
            hiddenMasks.Clear();
            if (!hide) return;
            Rect t = MeshCut;
            foreach (var r in scene.GetRootGameObjects().SelectMany(g => g.GetComponentsInChildren<Renderer>()))
            {
                if (!r.enabled || r.transform.root.name.StartsWith("HelloHallownest") || r.transform.root.name == "TileMap Render Data") continue;
                if (r.GetComponentInParent<HeroController>() != null) continue;
                Bounds b = r.bounds;
                if (HiddenCave.IsShade(r.transform))
                {
                    // The chest room's own secret mask reaches into the tunnel: off while you're inside.
                    if (t.Overlaps(new Rect(b.min.x, b.min.y, b.size.x, b.size.y))) hiddenMasks.Add(r);   // switched in Update
                    continue;
                }
                if (b.size.x > 30f || b.size.y > 30f) continue;
                if (!t.Overlaps(new Rect(b.min.x, b.min.y, b.size.x, b.size.y))) continue;
                if (r.transform.position.z > 5f) continue;   // far background: covered by the tunnel art anyway
                hiddenRoomArt.Add((r, r is SpriteRenderer s ? s.color : Color.white));
                if (!(r is SpriteRenderer)) r.enabled = false;
            }
        }

        // Only while the surroundings are fully black - switching it earlier would expose the chest room.
        private void ShowMasks(bool show)
        {
            foreach (var m in hiddenMasks) if (m && m.enabled != show) m.enabled = show;
        }

        // Entering: the room's rock art fades late, under the darkness (it hides the square tile mesh).
        // Leaving: it comes back first, before anything else changes.
        private void FadeRoomArt(float k)
        {
            float gone = revealed ? Mathf.SmoothStep(0f, 1f, (k - 0.3f) / 0.55f) : Mathf.SmoothStep(0f, 1f, (k - 0.8f) / 0.2f);
            foreach (var (r, c) in hiddenRoomArt)
                if (r is SpriteRenderer sr) sr.color = new Color(c.r, c.g, c.b, c.a * (1f - gone));
        }

        // ---------- Every frame ----------

        public void Update(HeroController hero)
        {
            if (!active) return;

            bool l = leftWall == null || !leftWall.activeInHierarchy || !leftWall.GetComponent<Collider2D>().enabled;
            bool r = rightWall == null || !rightWall.activeInHierarchy || !rightWall.GetComponent<Collider2D>().enabled;
            if (l != leftBroken || r != rightBroken)
            {
                bool rightChanged = r != rightBroken;
                leftBroken = l; rightBroken = r;
                if (rightChanged) RebuildTerrain();
                if (swapped) { SetRockCut(MeshCut); PlaceOutsidePanels(); HideRoomArt(true); }
                log.Log($"Secret tunnel: {DebugState}");
            }

            Vector3 p = hero.transform.position;
            if (leftBroken || rightBroken)
            {
                Rect v = Visible;
                bool inside = p.x > v.xMin + 0.05f && p.x < v.xMax + 0.1f && p.y > Floor + 0.6f && p.y < Ceiling + 1f;
                bool outsideNow = p.x < v.xMin - 0.4f || p.x > v.xMax + 0.5f || p.y < Floor + 0.2f || p.y > Ceiling + 1.5f;
                if (shadeItem != null && shadeItem.Rects.Count > 0)
                {
                    // the editor's shade rectangles (still only up to an intact wall); closed again 0.45 units outside
                    bool In(float m) => shadeItem.Rects.Any(r => p.x > r.xMin - m && p.x < r.xMax + m && p.y > r.yMin - m && p.y < r.yMax + m);
                    inside = In(0f) && p.x > v.xMin + 0.05f && p.x < v.xMax + 0.1f;
                    outsideNow = !In(0.45f);
                }
                if (!revealed && inside) revealed = true;
                else if (revealed && outsideNow) revealed = false;
            }

            // The chest room's camera zone starts at x 162.3 and would pin the camera 9 units right of
            // the Knight in the tunnel's last stretch: follow the Knight while inside instead.
            CaveCamera.FollowHero = revealed && (cameraItem?.Follow ?? true);
            EditorFeatures.BuiltinOpen[Group] = swapped;

            // On leaving the darkness region, return to the darkness of the side the Knight leaves to.
            if (darknessFsm != null)
                darknessFsm.FsmVariables.GetFsmInt("Scene Darkness").Value =
                    p.x < (Mouth + NotchEnd) / 2f ? leftRoomDarkness : chestRoomDarkness;

            // Entering: the tunnel opens at once (so the Knight never vanishes into the rock), then the
            // surroundings fade to black while the tunnel art fades in. Leaving reverses it.
            phase = Mathf.MoveTowards(phase, revealed ? 1f : 0f, Time.deltaTime * FadeSpeed);
            bool shouldSwap = phase > 0f;
            if (shouldSwap != swapped)
            {
                swapped = shouldSwap;
                PlaceOutsidePanels();
                art.SetActive(swapped);
                inner.SetActive(swapped);
                outside.SetActive(swapped);
                SetRockCut(swapped ? MeshCut : (Rect?)null);
                HideRoomArt(swapped);
            }

            // Intact walls show their cracked face from inside (only while the tunnel is shown).
            if (leftWall != null) ShowArt(leftWall, swapped && !leftBroken);
            if (rightWall != null) ShowArt(rightWall, swapped && !rightBroken);

            float k = Mathf.SmoothStep(0f, 1f, phase);
            float outsideK = shadeItem != null && !shadeItem.Outside ? 0f : k;   // the editor's "dark outside while inside"
            foreach (var panel in outsidePanels) panel.color = new Color(0, 0, 0, outsideK);
            FadeRoomArt(k);
            // The tunnel's own art fades with it too, so its black drips and rocks don't sit over the
            // returning room art when you leave.
            // the tunnel's art: in after the shades on entering; gone first on leaving
            float artK = revealed ? Mathf.SmoothStep(0f, 1f, (phase - 0.6f) / 0.4f) : Mathf.SmoothStep(0f, 1f, (phase - 0.85f) / 0.15f);
            foreach (var (ar, ac) in artSprites) if (ar) ar.color = new Color(ac.r, ac.g, ac.b, ac.a * artK);
            ShowMasks(!(revealed && phase >= 0.999f));
            if (swapped)
            {
                dimmer.transform.position = new Vector3(p.x, p.y, OverlayZ);
                dimmer.transform.localScale = new Vector3(40f, 40f, 1f);
                dimmer.color = new Color(0, 0, 0, outsideK);
            }
            innerRenderer.color = new Color(0, 0, 0, 1f - k);
        }
    }
}
