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
    // - Two hidden breakable walls seal its ends: their art is hidden and their faces sit flush with
    //   the rock, so from outside there's nothing to see or stand on - only the rock you'd hit.
    // - From outside the tunnel always looks like solid rock: the room's black rock mesh stays in place.
    //   Only when the Knight is inside does it swap: the rest of the screen fades to black, the rock
    //   mesh is cut, and the tunnel art (the example cave's background and floor, squeezed into a
    //   3-unit corridor, behind lots of black foreground drips) fades in.
    // - Walls are saved like the cave's and use the same "reset each visit" setting.
    public class SecretTunnel
    {
        private const string Scene = HiddenCave.Scene;
        private const string WallScene = "Cliffs_01", WallPath = "Breakable Wall";
        private const string LeftId = "HelloHallownest Tunnel Wall L", RightId = "HelloHallownest Tunnel Wall R";

        // Tunnel geometry (world units, King's Pass tiles are 1x1)
        private const float Floor = 19f, Ceiling = 22f;
        private const float Mouth = 153f;       // the platform room's rock face
        private const float RightWallX = 165f;  // right wall occupies 165..166 (its right face = the notch's face)
        private const float NotchEnd = 169f;    // the chest room's ceiling notch, opened up to y 22 once the right wall breaks
        private const float CollisionLeft = 152f;   // also clears the slanted roof collider just in front of the face
        private const float OverlayZ = -0.02f;

        private static readonly Vector2 ExampleProbe = new(110.2f, 55.4f);
        private static readonly Rect ExampleRegion = new(102.5f, 52.5f, 120f - 102.5f, 61f - 52.5f);
        private const float ExampleToTunnelX = 50f;   // example x 102.5 -> 152.5

        private readonly GameObject wallTemplate;
        private readonly Loggable log;
        private readonly Sprite solidSprite;
        private Material overlayMaterial;

        // Per visit
        private GameObject leftWall, rightWall, art, terrain, outside, inner;
        private SpriteRenderer innerRenderer;
        private readonly List<SpriteRenderer> outsidePanels = new();
        private readonly List<Collider2D> replaced = new();          // original terrain colliders we cut (disabled)
        private readonly List<(MeshFilter mf, int[][] tris)> meshes = new();   // rock mesh chunks + their original triangles
        private readonly List<Renderer> hiddenRoomArt = new();
        private UScene scene;
        private bool active, leftBroken, rightBroken, revealed, swapped;
        private float phase;   // 0 = outside view .. 1 = screen black around the tunnel .. 2 = tunnel fully shown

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
            leftWall = SpawnWall(LeftId, Mouth, Mouth + 1f);
            rightWall = SpawnWall(RightId, RightWallX, RightWallX + 1f);
            RebuildTerrain();
            art = BuildArt();
            art.SetActive(false);
            BuildShades();
            active = true;
            log.Log("Secret tunnel: built");
        }

        private GameObject SpawnWall(string id, float x0, float x1)
        {
            var w = Object.Instantiate(wallTemplate);
            w.name = id;
            HiddenCave.SetSaveId(w, id);
            w.SetActive(true);

            // Resize the collider to exactly fill the tunnel cross-section: flush with the rock on every
            // side, so there's no ledge to stand on and nothing sticks out.
            Physics2D.SyncTransforms();
            var col = w.GetComponent<Collider2D>();
            Bounds b = col.bounds;
            var s = w.transform.localScale;
            w.transform.localScale = new Vector3(s.x * (x1 - x0) / b.size.x, s.y * (Ceiling - Floor) / b.size.y, s.z);
            Physics2D.SyncTransforms();
            b = col.bounds;
            w.transform.position += new Vector3(x0 - b.min.x, Floor - b.min.y, 0);
            Physics2D.SyncTransforms();
            HideArt(w);
            log.Log($"Secret tunnel: {id} collider x[{col.bounds.min.x:F2}..{col.bounds.max.x:F2}] y[{col.bounds.min.y:F2}..{col.bounds.max.y:F2}]");
            return w;
        }

        private static void HideArt(GameObject w)
        {
            foreach (var r in w.GetComponentsInChildren<Renderer>(true))
                if (r.GetType().Name != "ParticleSystemRenderer") r.enabled = false;   // keep its debris particles
        }

        // ---------- Collision ----------

        // Cuts the tunnel out of every terrain collider (the tile chunks' outlines and the slanted
        // "roof collider" polygon), then adds the tunnel's own floor and ceiling. Rebuilt from the
        // untouched originals each time a wall breaks.
        private void RebuildTerrain()
        {
            if (terrain != null) Object.Destroy(terrain);
            terrain = new GameObject("HelloHallownest Tunnel Terrain") { layer = 8 };   // 8 = Terrain

            float right = rightBroken ? NotchEnd : RightWallX + 1f;
            var cut = Rect.MinMaxRect(CollisionLeft, Floor, right, Ceiling);

            if (replaced.Count == 0)
                foreach (var col in scene.GetRootGameObjects().SelectMany(r => r.GetComponentsInChildren<Collider2D>()))
                {
                    if (col.isTrigger || !col.enabled || col.gameObject.layer != 8) continue;
                    if (!(col is EdgeCollider2D || col is PolygonCollider2D)) continue;
                    if (col.transform.root.name.StartsWith("HelloHallownest")) continue;
                    if (!HiddenCave.Segments(col).Any(seg => Touches(seg.Item1, seg.Item2, cut, out _, out _)) &&
                        !HiddenCave.Segments(col).Any(seg => Touches(seg.Item1, seg.Item2, Rect.MinMaxRect(CollisionLeft, Floor, NotchEnd, Ceiling), out _, out _)))
                        continue;
                    replaced.Add(col);
                }

            int pieces = 0;
            foreach (var col in replaced)
            {
                col.enabled = false;
                // Keep the parts of its outline outside the cut, as chains of connected segments.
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
                    if (!Touches(a, b, cut, out float t0, out float t1) || t1 - t0 < 1e-4f) { Keep(a, b); continue; }
                    if (t0 > 1e-4f) Keep(a, Vector2.Lerp(a, b, t0));
                    chains.Add(new List<Vector2>());   // break the chain at the cut
                    if (t1 < 1f - 1e-4f) Keep(Vector2.Lerp(a, b, t1), b);
                }
                foreach (var c in chains.Where(c => c.Count >= 2)) { AddEdge(c.ToArray()); pieces++; }
            }

            // The tunnel's own surfaces.
            AddEdge(new Vector2(Mouth, Ceiling), new Vector2(right, Ceiling));
            AddEdge(new Vector2(Mouth, Floor), new Vector2(RightWallX, Floor));
            if (!rightBroken) AddEdge(new Vector2(RightWallX + 1f, Ceiling), new Vector2(RightWallX + 1f, 20f));   // rock above the notch
            log.Log($"Secret tunnel: terrain cut x[{cut.xMin}..{cut.xMax}] y[{Floor}..{Ceiling}] in {replaced.Count} colliders ({pieces} pieces kept)");
        }

        private void AddEdge(params Vector2[] points) => terrain.AddComponent<EdgeCollider2D>().points = points;

        // Liang-Barsky: the part [t0, t1] of segment a-b inside the closed rect r.
        private static bool Touches(Vector2 a, Vector2 b, Rect r, out float t0, out float t1)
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
            log.Log($"Secret tunnel: {meshes.Count} rock mesh chunks overlap the tunnel");
        }

        private void SetRockCut(Rect? cut)
        {
            int removed = 0;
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
                        if (cut.Value.Contains(new Vector2(c.x, c.y))) { removed++; continue; }
                        keep.Add(tris[s][i]); keep.Add(tris[s][i + 1]); keep.Add(tris[s][i + 2]);
                    }
                    mesh.SetTriangles(keep, s);
                }
            }
        }

        // What the Knight sees from inside: x from the mouth (or the left wall) to the end (or the right wall).
        private Rect Visible => Rect.MinMaxRect(leftBroken ? Mouth : Mouth + 1f, Floor, rightBroken ? NotchEnd : RightWallX, Ceiling);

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
                    // The floor ends at the exit hole (x = 165): pull pieces that would overhang it back.
                    float over = b.max.x + delta.x - (RightWallX + 0.3f);
                    Copy(r, root.transform, delta - new Vector3(Mathf.Max(0f, over), 0, 0), 0.8f);
                    floor++;
                    // Floor pieces start ~0.7 right of the mouth: add a second copy shifted left to fill it.
                    if (b.min.x + delta.x < Mouth + 1.5f) Copy(r, root.transform, delta + new Vector3(-4.5f, 0, 0), 0.8f);
                }
                else { Copy(r, root.transform, delta, 0.5f); bg++; }
            }

            // Lots of black drips: a row behind the Knight and a denser one in front of everything, plus
            // floor spikes in front - so the road is only glimpsed between them.
            Drips(root.transform, "Ceiling Drips Back", Mouth - 0.3f, NotchEnd + 0.3f, Ceiling + 0.15f, 1.3f, 4, hanging: true, z: 0.03f, order: 0);
            Drips(root.transform, "Ceiling Drips Front", Mouth - 0.3f, NotchEnd + 0.3f, Ceiling + 0.15f, 2.0f, 21, hanging: true, z: -0.4f, order: 60);
            Drips(root.transform, "Ceiling Drips Front 2", Mouth - 0.3f, NotchEnd + 0.3f, Ceiling + 0.15f, 1.6f, 57, hanging: true, z: -0.45f, order: 61);
            Drips(root.transform, "Floor Spikes Front", Mouth - 0.3f, RightWallX + 0.6f, Floor - 0.35f, 1.35f, 33, hanging: false, z: -0.4f, order: 60);
            Drips(root.transform, "Floor Spikes Front 2", Mouth - 0.3f, RightWallX + 0.6f, Floor - 0.35f, 1.0f, 71, hanging: false, z: -0.45f, order: 61);
            log.Log($"Secret tunnel: art copied ({bg} background, {floor} floor sprites; example floor y={exFloor:F2})");
            return root;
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
            n.sortingOrder = sr.sortingOrder;
        }

        private static void Drips(Transform parent, string name, float x0, float x1, float edgeY, float height, int seed, bool hanging, float z, int order)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent);
            go.transform.position = new Vector3(x0, hanging ? edgeY - height : edgeY, z);
            var r = go.AddComponent<SpriteRenderer>();
            r.sprite = HiddenCave.MakeSpikeSprite(x1 - x0, height, seed, hanging);
            r.sortingOrder = order;
        }

        // ---------- Shades ----------

        private void BuildShades()
        {
            // "Outside": black everywhere except the tunnel while the Knight is inside it.
            outside = new GameObject("HelloHallownest Tunnel Outside Shade");
            for (int i = 0; i < 4; i++) Panel(outside.transform, 0, 0, 1, 1);   // sized by PlaceOutsidePanels
            outside.SetActive(false);

            // "Inner": over the tunnel itself; fades out once the swap to the tunnel art has happened.
            inner = new GameObject("HelloHallownest Tunnel Inner Shade");
            innerRenderer = Panel(inner.transform, Mouth - 0.1f, Floor - 1.3f, NotchEnd + 0.1f, Ceiling + 0.5f);
            inner.SetActive(false);
        }

        // Black everywhere except the visible tunnel (which grows when a wall breaks).
        private void PlaceOutsidePanels()
        {
            Rect v = Visible;
            void Set(SpriteRenderer r, float x0, float y0, float x1, float y1)
            {
                r.transform.position = new Vector3(x0, y0, OverlayZ);
                r.transform.localScale = new Vector3(x1 - x0, y1 - y0, 1f);
            }
            Set(outsidePanels[0], v.xMin - 100f, -100f, v.xMin, 200f);          // left (the platform room)
            Set(outsidePanels[1], v.xMax, -100f, v.xMax + 300f, 200f);          // right (wall / chest room)
            Set(outsidePanels[2], v.xMin, Ceiling + 0.4f, v.xMax, 200f);
            Set(outsidePanels[3], v.xMin, -100f, v.xMax, Floor - 0.85f);       // the floor stones show 0.8 deep
        }

        private SpriteRenderer Panel(Transform parent, float x0, float y0, float x1, float y1)
        {
            var go = new GameObject("Panel");
            go.transform.SetParent(parent);
            go.transform.position = new Vector3(x0, y0, OverlayZ);
            go.transform.localScale = new Vector3(x1 - x0, y1 - y0, 1f);
            var r = go.AddComponent<SpriteRenderer>();
            r.sprite = solidSprite;
            r.color = Color.black;
            r.sharedMaterial = overlayMaterial;
            if (parent == outside?.transform) outsidePanels.Add(r);
            return r;
        }

        // While the tunnel is shown, the platform room's own rock art in front of it is hidden.
        private void HideRoomArt(bool hide)
        {
            if (!hide)
            {
                foreach (var r in hiddenRoomArt) if (r) r.enabled = true;
                hiddenRoomArt.Clear();
                return;
            }
            Rect t = Visible;
            foreach (var r in scene.GetRootGameObjects().SelectMany(g => g.GetComponentsInChildren<Renderer>()))
            {
                if (!r.enabled || r.transform.root.name.StartsWith("HelloHallownest") || r.transform.root.name == "TileMap Render Data") continue;
                if (r.GetComponentInParent<HeroController>() != null || HiddenCave.IsShade(r.transform)) continue;
                Bounds b = r.bounds;
                if (b.size.x > 30f || b.size.y > 30f) continue;
                if (!t.Overlaps(new Rect(b.min.x, b.min.y, b.size.x, b.size.y))) continue;
                if (r.transform.position.z > 5f) continue;   // far background: covered by the tunnel art anyway
                r.enabled = false;
                hiddenRoomArt.Add(r);
            }
            log.Log($"Secret tunnel: hid {hiddenRoomArt.Count} room sprites over the tunnel");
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
                if (swapped) { SetRockCut(Visible); PlaceOutsidePanels(); HideRoomArt(false); HideRoomArt(true); }
                log.Log($"Secret tunnel: {DebugState}");
            }
            if (leftBroken && leftWall != null) HideArt(leftWall);
            if (rightBroken && rightWall != null) HideArt(rightWall);

            Vector3 p = hero.transform.position;
            if (leftBroken || rightBroken)
            {
                Rect v = Visible;
                bool inside = p.x > v.xMin + 0.05f && p.x < v.xMax + 0.1f && p.y > Floor + 0.6f && p.y < Ceiling + 1f;
                bool outsideNow = p.x < v.xMin - 0.4f || p.x > v.xMax + 0.5f || p.y < Floor + 0.2f || p.y > Ceiling + 1.5f;
                if (!revealed && inside) revealed = true;
                else if (revealed && outsideNow) revealed = false;
            }

            // The chest room's camera zone starts at x 162.3 and would pin the camera 9 units right of
            // the Knight in the tunnel's last stretch: follow the Knight while inside instead.
            CaveCamera.FollowHero = revealed;

            phase = Mathf.MoveTowards(phase, revealed ? 2f : 0f, Time.deltaTime * 6f);
            bool shouldSwap = phase >= 1f;
            if (shouldSwap != swapped)
            {
                swapped = shouldSwap;
                PlaceOutsidePanels();
                art.SetActive(swapped);
                inner.SetActive(swapped);
                SetRockCut(swapped ? Visible : (Rect?)null);
                HideRoomArt(swapped);
            }
            outside.SetActive(phase > 0f);
            float oa = Mathf.Clamp01(phase);
            foreach (var panel in outsidePanels) panel.color = new Color(0, 0, 0, oa);
            if (swapped) innerRenderer.color = new Color(0, 0, 0, 1f - Mathf.Clamp01(phase - 1f));
        }
    }
}
