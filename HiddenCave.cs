using System.Collections.Generic;
using System.Linq;
using Modding;
using UnityEngine;
using FlingObjectsFromGlobalPool = HutongGames.PlayMaker.Actions.FlingObjectsFromGlobalPool;
using UScene = UnityEngine.SceneManagement.Scene;

namespace HelloHallownest
{
    // A hidden cave behind a breakable wall on the left side of King's Pass's geo-rock room.
    //
    // Layout (world units; measured from the room's terrain outline, TileMap chunk "Chunk 0 0"):
    //   geo-rock room: floor y=10, left wall x=4; solid rock x 0..4; the room's map ends at x=0.
    //   tunnel: x 0..4, y 10..13 (cut out of the rock outline AND the rock's black render mesh)
    //   cave:   beyond the map edge (x < 0) - a copy of the small cave elsewhere in King's Pass
    //           (around (110, 54)): its terrain edges and scenery sprites, shifted so its 3-unit-tall
    //           corridor (floor 54, ceiling 57) lines up with our tunnel (floor 10, ceiling 13).
    //   wall:   Howling Cliffs' breakable wall plugging the tunnel mouth at x≈4 (mirrored)
    //   chest:  King's Pass's chest (its Fury of the Fallen removed), re-purposed to drop 100 geo
    //
    // Before the wall breaks nothing changes: the tunnel is sealed, the cave is covered by black
    // shade and the camera behaves normally. After it breaks (remembered in the save unless the
    // "reset each visit" option is on), the camera pans into the cave while you're in it, and the
    // shade fades out while you're inside / back in when you leave.
    public class HiddenCave
    {
        public const string Scene = "Tutorial_01";

        private const string WallScene = "Cliffs_01", WallPath = "Breakable Wall";
        private const string ChestScene = "Tutorial_01", ChestPath = "_Props/Chest";
        private const string ChunkPath = "TileMap Render Data/Scenemap/Chunk 0 0";
        private const string RoomCameraLockPath = "_Camera Lock Zones/CameraLockArea 1";
        private const string WallId = "HelloHallownest Cave Wall", ChestId = "HelloHallownest Cave Chest";

        private const float Floor = 10f, TunnelTop = 13f, RoomWall = 4f;
        private const float InCaveX = 4.5f;      // Knight left of this = in tunnel/cave (camera pans)
        private const float RevealX = 3.8f;      // Knight left of this = stepped into the tunnel: cave shade fades out
        private const float HideX = 4.6f;        // Knight right of this = back in the room: cave shade fades back in
        private const float ShadeRight = 4.0f;   // cave shade covers up to the room's wall (x = 4), soft over ~1.5 units
        private const float OutsideLeft = 4.0f;  // outside shade (the room, while you're in the cave) starts at the wall
        // HK's camera is a perspective camera: anything not at z = 0 shifts with parallax as the camera
        // moves, so overlays that must line up with the room's geometry sit (just in front of) z = 0.
        // They draw last thanks to overlayMaterial's render queue, not their depth.
        private const float OverlayZ = -0.02f;
        private const float CeilingY = 15.1f;   // the copied cave's highest interior ceiling (example 59.1 - 44)
        private const float FadeH = 0.6f;

        // The example cave in King's Pass (Knight stood at (110.2, 55.4) there).
        private static readonly Vector2 ExampleProbe = new(110.2f, 55.4f);
        private const float ExampleCorridorX = 116f;               // maps to our x = 0 (tunnel start)
        private static readonly Rect ExampleRegion = new(102.5f, 53f, 120f - 102.5f, 7.6f);   // copied region (y 53..60.6)

        private const int LargeGeo = 2, MedGeo = 8, SmallGeo = 10;   // 2*25 + 8*5 + 10*1 = 100
        private const int TerrainMask = 1 << 8;

        public static IEnumerable<(string, string)> PreloadNames => new[] { (WallScene, WallPath), (ChestScene, ChestPath) };

        private readonly GameObject wallTemplate, chestTemplate;
        private readonly Loggable log;
        private readonly Sprite solidSprite, softShadeSprite, softShadeLeftSprite, fadeUpSprite, fadeDownSprite;

        // Per-visit state
        private GameObject wall, art, shade, outside;
        private SpriteRenderer shadeRenderer, outsideRenderer;
        private Transform chunk;           // the room's terrain/render chunk (tunnel mesh is cut when the wall breaks)
        private UScene scene;
        private Material artMaterial;      // most common material among the copied cave sprites
        private Material overlayMaterial;  // draws after everything (HK sprite shaders ignore depth order vs default sprites)
        private bool broken, active, revealed;
        // Settings from the room editor's items (null = the built-in behaviour)
        private EditorFeatures.BuiltinShadeSettings shadeItem;
        private EditorFeatures.BuiltinCameraSettings cameraItem;
        private int? outsideDarkness;
        private const string Group = "hidden cave";
        private Vector2 delta;          // example cave -> our cave offset
        private float caveLeft = -12f;  // our cave's back wall x (measured)
        private float caveTop = 16f;

        public bool Ready => wallTemplate != null && chestTemplate != null;

        public static HiddenCave Current { get; private set; }   // for dev commands

        // ---------- For the developer photo tour ----------
        private GameObject chest;
        public bool IsBuilt => active;
        public float ChamberCenter { get; private set; } = -8f;
        public string DebugState =>
            $"broken={broken} revealed={revealed} caveShade={shadeRenderer?.color.a:F2} outsideShade={outsideRenderer?.color.a:F2} camActive={CaveCamera.Active}";

        public bool BreakWall()
        {
            var fsm = wall != null ? wall.LocateMyFSM("breakable_wall_v2") : null;
            if (fsm == null) return false;
            fsm.SetState("Break");
            return true;
        }

        public bool OpenChest()
        {
            var fsm = chest != null ? chest.LocateMyFSM("Chest Control") : null;
            if (fsm == null) return false;
            fsm.SetState("Open");
            return true;
        }

        public HiddenCave(Dictionary<string, Dictionary<string, GameObject>> preloaded, Loggable log)
        {
            this.log = log;
            wallTemplate = Get(preloaded, WallScene, WallPath);
            chestTemplate = Get(preloaded, ChestScene, ChestPath);

            if (wallTemplate != null)
            {
                // Its Howling Cliffs shades and camera locks are positioned for that room.
                foreach (var name in new[] { "Masks", "Camera Locks" })
                    if (wallTemplate.transform.Find(name) is Transform t) Object.DestroyImmediate(t.gameObject);
            }
            if (chestTemplate != null)
            {
                // King's Pass's chest holds Fury of the Fallen: remove it from our copy!
                if (chestTemplate.transform.Find("Item") is Transform item)
                    foreach (Transform child in item.Cast<Transform>().ToList()) Object.DestroyImmediate(child.gameObject);
            }

            solidSprite = MakeSolidSprite();
            softShadeSprite = MakeSoftEdgeSprite(fadeOnLeft: false);
            softShadeLeftSprite = MakeSoftEdgeSprite(fadeOnLeft: true);   // (flipX mirrors around the pivot, not the bounds)
            fadeUpSprite = MakeVerticalFadeSprite(blackAtTop: true);
            fadeDownSprite = MakeVerticalFadeSprite(blackAtTop: false);
            ModHooks.DrawBlackBordersHook += OnDrawBlackBorders;
        }

        // ---------- Building the room (called from activeSceneChanged) ----------

        public void OnSceneChanged(UScene to, bool resetEachVisit)
        {
            active = false;
            Current = this;
            CaveCamera.Reset();
            if (to.name != Scene || !Ready) return;

            if (resetEachVisit)
            {
                // Mark the wall as unbroken and the chest as unopened in this save before they spawn.
                foreach (var id in new[] { WallId, ChestId })
                    GameManager.instance.sceneData.SaveMyState(new PersistentBoolData { id = id, sceneName = Scene, activated = false, semiPersistent = false });
                log.Log("Hidden cave: reset (wall unbroken, chest closed)");
            }

            scene = to;
            overlayMaterial ??= new Material(Shader.Find("Sprites/Default")) { renderQueue = 4000 };
            MeasureExample();
            CarveTunnel(to);
            CopyExampleTerrain(to);
            art = CopyExampleArt(to);
            CopyExampleRockMesh(to, art.transform);
            AddTunnelDrips(art.transform);
            AddTunnelMounds(to, art.transform);
            art.SetActive(false);                                     // only shown once the wall is open
            AddBlackBackdrop();
            shadeItem = EditorFeatures.BuiltinShade(Group);
            cameraItem = EditorFeatures.BuiltinCamera(Group);
            outsideDarkness = null;
            wall = EditorFeatures.GetBreakable("cave-wall") ?? SpawnWall();   // the editor's wall item, if any
            SpawnChest();

            // Black shade over the cave, soft on its right edge (in front of everything, even foreground art).
            shade = new GameObject("HelloHallownest Cave Shade");
            shade.transform.position = new Vector3(caveLeft - 2f, Floor - 2f, OverlayZ);
            shade.transform.localScale = new Vector3(ShadeRight - (caveLeft - 2f), caveTop + 2f - (Floor - 2f), 1f);
            shadeRenderer = shade.AddComponent<SpriteRenderer>();
            shadeRenderer.sprite = softShadeSprite;
            shadeRenderer.color = Color.black;
            shadeRenderer.sharedMaterial = overlayMaterial;

            // Outside shade: darkens the geo-rock room side while you're inside the cave (soft left edge).
            outside = new GameObject("HelloHallownest Cave Outside Shade");
            outside.transform.position = new Vector3(OutsideLeft, Floor - 3f, OverlayZ);
            outside.transform.localScale = new Vector3(22f - OutsideLeft, caveTop + 6f - (Floor - 3f), 1f);
            outsideRenderer = outside.AddComponent<SpriteRenderer>();
            outsideRenderer.sprite = softShadeLeftSprite;         // soft edge on the left
            outsideRenderer.color = new Color(0, 0, 0, 0);
            outsideRenderer.sharedMaterial = overlayMaterial;

            broken = false;
            revealed = false;
            active = true;
            CaveCamera.MinX = caveLeft - 0.5f + CaveCamera.VanillaMinX;   // camera's left edge at the cave's back wall
            if (cameraItem != null) CaveCamera.MinX = cameraItem.Rect.xMin + CaveCamera.VanillaMinX;   // the view's left edge from the editor
        }

        // Find the example cave's floor and back wall, and the offset that maps it onto our tunnel.
        private void MeasureExample()
        {
            Physics2D.SyncTransforms();
            var down = Physics2D.Raycast(ExampleProbe, Vector2.down, 5f, TerrainMask);
            float exFloor = down.collider ? down.point.y : 54f;
            delta = new Vector2(0f - ExampleCorridorX, Floor - exFloor);

            var left = Physics2D.Raycast(new Vector2(ExampleProbe.x, exFloor + 0.5f), Vector2.left, 15f, TerrainMask);
            float exLeft = left.collider ? left.point.x : 104f;
            caveLeft = exLeft + delta.x;
            caveTop = ExampleRegion.yMax + delta.y;
            log.Log($"Hidden cave: example floor y={exFloor:F2} (hit={(bool)down.collider}), back wall x={exLeft:F2} (hit={(bool)left.collider}); " +
                    $"offset {delta}; our cave back wall x={caveLeft:F2}");
        }

        // Rewrites the room's terrain outline so a tunnel runs through the rock at x 0..4, y 10..13.
        private void CarveTunnel(UScene scene)
        {
            string rootName = ChunkPath.Substring(0, ChunkPath.IndexOf('/'));          // "TileMap Render Data"
            string subPath = ChunkPath.Substring(ChunkPath.IndexOf('/') + 1);          // "Scenemap/Chunk 0 0"
            var chunk = scene.GetRootGameObjects().Where(r => r.name == rootName)
                             .Select(r => r.transform.Find(subPath)).FirstOrDefault(t => t != null);
            if (chunk == null) { log.LogWarn("Hidden cave: terrain chunk not found"); return; }

            // Find the outline that contains the room's left wall (4,10)->(4,15).
            var edge = chunk.GetComponents<EdgeCollider2D>().FirstOrDefault(e =>
                e.points.Select(p => (Vector2)chunk.TransformPoint(p + e.offset)).Any(p => Near(p, new Vector2(RoomWall, Floor))));
            if (edge == null) { log.LogWarn("Hidden cave: room outline not found"); return; }

            // Original: (0,1)(0,0)(32,0)(32,10)(4,10)(4,15)(7,15)(7,21)(4,21)(4,32)(0,32)(0,1)
            // Floor/bottom part, now running all the way to x=0:
            Vector2[] bottom = { new(0, 1), new(0, 0), new(32, 0), new(32, Floor), new(0, Floor), new(0, 1) };
            // Rock column above the tunnel (tunnel ceiling y=13), then the original wall shape:
            Vector2[] column = { new(0, TunnelTop), new(RoomWall, TunnelTop), new(4, 15), new(7, 15), new(7, 21), new(4, 21), new(4, 32), new(0, 32), new(0, TunnelTop) };

            edge.points = bottom.Select(p => (Vector2)chunk.InverseTransformPoint(p) - edge.offset).ToArray();
            var extra = chunk.gameObject.AddComponent<EdgeCollider2D>();
            extra.edgeRadius = edge.edgeRadius;
            extra.sharedMaterial = edge.sharedMaterial;
            extra.points = column.Select(p => (Vector2)chunk.InverseTransformPoint(p)).ToArray();

            this.chunk = chunk;   // its black render mesh is only cut when the wall breaks
        }

        // The same chunk also draws the solid rock as a black mesh (z = 0), in front of the cave art.
        // Remove the mesh triangles inside the tunnel so the art behind shows through.
        private void CarveTunnelMesh(Transform chunk)
        {
            var mf = chunk.GetComponent<MeshFilter>();
            if (mf == null || mf.sharedMesh == null) { log.LogWarn("Hidden cave: chunk has no mesh"); return; }

            Mesh mesh = mf.mesh;   // per-instance copy, so the shared asset isn't modified
            Vector3[] verts = mesh.vertices;
            var tunnel = new Rect(0f, Floor, RoomWall, TunnelTop - Floor);
            int removed = 0;
            for (int s = 0; s < mesh.subMeshCount; s++)
            {
                int[] tris = mesh.GetTriangles(s);
                var keep = new List<int>(tris.Length);
                for (int i = 0; i < tris.Length; i += 3)
                {
                    Vector3 c = (verts[tris[i]] + verts[tris[i + 1]] + verts[tris[i + 2]]) / 3f;
                    Vector3 w = chunk.TransformPoint(c);
                    if (tunnel.Contains(new Vector2(w.x, w.y))) { removed++; continue; }
                    keep.Add(tris[i]); keep.Add(tris[i + 1]); keep.Add(tris[i + 2]);
                }
                mesh.SetTriangles(keep, s);
            }
            log.Log($"Hidden cave: tunnel carved (collision + {removed} rock mesh triangles)");
        }

        // Copy the example cave's terrain edges (clipped to its region) to our cave.
        private void CopyExampleTerrain(UScene scene)
        {
            var go = new GameObject("HelloHallownest Cave Terrain") { layer = 8 };   // 8 = Terrain
            int n = 0;
            foreach (var col in scene.GetRootGameObjects().SelectMany(r => r.GetComponentsInChildren<Collider2D>()))
            {
                if (col.isTrigger || !col.enabled || col.gameObject.layer != 8 || col.name.StartsWith("HelloHallownest")) continue;
                foreach (var (a0, b0) in Segments(col))
                {
                    Vector2 a = a0, b = b0;
                    if (!Clip(ref a, ref b, ExampleRegion) || (b - a).sqrMagnitude < 0.0004f) continue;
                    go.AddComponent<EdgeCollider2D>().points = new[] { a + delta, b + delta };
                    n++;
                }
            }
            log.Log($"Hidden cave: copied {n} terrain edges from the example cave");
        }

        // Copy the example cave's scenery sprites, clipped to the cave + tunnel by a SpriteMask.
        private GameObject CopyExampleArt(UScene scene)
        {
            var root = new GameObject("HelloHallownest Cave Art");
            Rect target = new(ExampleRegion.xMin + delta.x, ExampleRegion.yMin + delta.y, ExampleRegion.width, ExampleRegion.height);

            var maskGo = new GameObject("Mask");
            maskGo.transform.SetParent(root.transform);
            maskGo.transform.position = new Vector3(target.xMin, target.yMin, 0);
            maskGo.transform.localScale = new Vector3(target.width, target.height, 1);
            maskGo.AddComponent<SpriteMask>().sprite = solidSprite;

            int copied = 0, skippedMesh = 0, skippedMasks = 0;
            var materials = new Dictionary<Material, int>();
            foreach (var r in scene.GetRootGameObjects().SelectMany(g => g.GetComponentsInChildren<Renderer>()))
            {
                if (!r.enabled || r.name.StartsWith("HelloHallownest")) continue;
                Bounds b = r.bounds;
                if (!ExampleRegion.Overlaps(new Rect(b.min.x, b.min.y, b.size.x, b.size.y))) continue;
                if (b.size.x > 30f || b.size.y > 25f) continue;            // full-room planes, HUD blankers
                if (r.GetComponentInParent<HealthManager>() != null) continue;   // enemies
                if (IsShade(r.transform)) { skippedMasks++; continue; }   // the example's own secret shade

                if (r is SpriteRenderer sr && sr.sprite != null)
                {
                    var c = new GameObject(sr.name);
                    c.transform.SetParent(root.transform);
                    c.transform.position = sr.transform.position + (Vector3)delta;
                    c.transform.rotation = sr.transform.rotation;
                    c.transform.localScale = sr.transform.lossyScale;
                    var n = c.AddComponent<SpriteRenderer>();
                    n.sprite = sr.sprite;
                    n.color = sr.color;
                    n.flipX = sr.flipX;
                    n.flipY = sr.flipY;
                    n.sharedMaterial = sr.sharedMaterial;
                    n.sortingLayerID = sr.sortingLayerID;
                    n.sortingOrder = sr.sortingOrder;
                    n.maskInteraction = SpriteMaskInteraction.VisibleInsideMask;
                    materials[sr.sharedMaterial] = materials.TryGetValue(sr.sharedMaterial, out int k) ? k + 1 : 1;
                    copied++;
                }
                else if (r is MeshRenderer) skippedMesh++;
            }
            log.Log($"Hidden cave: copied {copied} sprites from the example cave ({skippedMasks} shade sprites, {skippedMesh} mesh renderers skipped)");
            artMaterial = materials.OrderByDescending(kv => kv.Value).Select(kv => kv.Key).FirstOrDefault();
            log.Log("Hidden cave: copied materials: " + string.Join(", ", materials.Select(kv => $"{(kv.Key ? kv.Key.name : "null")}[q{(kv.Key ? kv.Key.renderQueue : 0)}] x{kv.Value}")));
            return root;
        }

        // The example cave's solid rock is drawn black by the room's tile-map mesh, not by sprites, so
        // copying only sprites let its background glow show through where there should be rock.
        // Copy the mesh triangles inside the example region too, shifted like everything else.
        private void CopyExampleRockMesh(UScene scene, Transform parent)
        {
            var root = scene.GetRootGameObjects().FirstOrDefault(r => r.name == "TileMap Render Data");
            if (root == null) { log.LogWarn("Hidden cave: no tile-map render data"); return; }

            var verts = new List<Vector3>();
            var uvs = new List<Vector2>();
            var colors = new List<Color32>();
            var tris = new List<int>();
            MeshRenderer source = null;
            foreach (var mf in root.GetComponentsInChildren<MeshFilter>(true))
            {
                Mesh mesh = mf.sharedMesh;
                if (mesh == null || mf.transform == chunk) continue;   // our own room chunk (already carved)
                Vector3[] v = mesh.vertices;
                Vector2[] uv = mesh.uv;
                Color32[] col = mesh.colors32;
                var t = mf.transform;
                for (int s = 0; s < mesh.subMeshCount; s++)
                {
                    int[] tri = mesh.GetTriangles(s);
                    for (int i = 0; i < tri.Length; i += 3)
                    {
                        Vector3 a = t.TransformPoint(v[tri[i]]), b = t.TransformPoint(v[tri[i + 1]]), c = t.TransformPoint(v[tri[i + 2]]);
                        Vector3 centroid = (a + b + c) / 3f;
                        if (!ExampleRegion.Contains(new Vector2(centroid.x, centroid.y))) continue;
                        for (int k = 0; k < 3; k++)
                        {
                            int idx = tri[i + k];
                            tris.Add(verts.Count);
                            verts.Add((k == 0 ? a : k == 1 ? b : c) + (Vector3)delta);
                            uvs.Add(uv.Length > idx ? uv[idx] : Vector2.zero);
                            colors.Add(col.Length > idx ? col[idx] : new Color32(255, 255, 255, 255));
                        }
                    }
                }
                if (source == null && tris.Count > 0) source = mf.GetComponent<MeshRenderer>();
            }
            if (tris.Count == 0 || source == null) { log.LogWarn("Hidden cave: no rock mesh found in the example region"); return; }

            var go = new GameObject("Rock");
            go.transform.SetParent(parent, false);
            var m = new Mesh { indexFormat = verts.Count > 65000 ? UnityEngine.Rendering.IndexFormat.UInt32 : UnityEngine.Rendering.IndexFormat.UInt16 };
            m.SetVertices(verts);
            m.SetUVs(0, uvs);
            m.SetColors(colors);
            m.SetTriangles(tris, 0);
            m.RecalculateBounds();
            go.AddComponent<MeshFilter>().sharedMesh = m;
            var r = go.AddComponent<MeshRenderer>();
            r.sharedMaterial = source.sharedMaterial;
            r.sortingLayerID = source.sortingLayerID;
            r.sortingOrder = source.sortingOrder;
            log.Log($"Hidden cave: copied {tris.Count / 3} rock mesh triangles from the example cave");
        }

        // Secret-area shades ("Secret Mask", "msk_generic", "Tut_msk_04", ...): black while you're
        // outside the example cave, so copying them would black out half of ours.
        internal static bool IsShade(Transform t)
        {
            for (; t != null; t = t.parent)
            {
                string n = t.name.ToLowerInvariant();
                if (n.Contains("msk") || n.Contains("mask")) return true;
                foreach (var f in t.GetComponents<PlayMakerFSM>())
                    if (f.FsmName == "unmasker") return true;
            }
            return false;
        }

        // Black foreground drips along the tunnel ceiling and spikes along its floor, hiding the seam
        // between the copied cave art and the geo-rock room. Shown with the rest of the cave art.
        private void AddTunnelDrips(Transform parent)
        {
            const float left = -2.2f, right = RoomWall;           // stop at the room's wall
            const float dripH = 1.25f, spikeH = 1.1f;
            var ceiling = new GameObject("Tunnel Drips");
            ceiling.transform.SetParent(parent);
            // Solid edge 0.15 above the tunnel ceiling (y = 13), drips hang down to ~11.9. Just behind the Knight.
            ceiling.transform.position = new Vector3(left, TunnelTop + 0.15f - dripH, 0.03f);
            // Default sprite material: with the copied art's HK material they didn't render at all.
            ceiling.AddComponent<SpriteRenderer>().sprite = MakeSpikeSprite(right - left, dripH, seed: 3, hanging: true);

            var floor = new GameObject("Tunnel Spikes");
            floor.transform.SetParent(parent);
            floor.transform.position = new Vector3(left, Floor - 0.35f, 0.03f);         // from below the floor up to ~10.7
            floor.AddComponent<SpriteRenderer>().sprite = MakeSpikeSprite(right - left, spikeH, seed: 11, hanging: false);
        }

        // Big black foreground mounds over the tunnel/cave joint (where the cave's low corridor meets our
        // tunnel), reusing King's Pass's own foreground rock silhouettes so they match the room's art.
        // (name in _Scenery, centre x, width, top y, mirrored)
        private static readonly (string name, float x, float width, float top, bool flip)[] Mounds =
        {
            ("rocks_FG_114", -1.4f, 4.4f, 11.3f, true),
            ("rocks_FG_112",  2.0f, 4.0f, 11.5f, false),
        };
        private const float MoundZ = -0.3f;   // in front of the Knight, close to z = 0 so parallax stays small
        private const int MoundSortingOrder = 50;

        private void AddTunnelMounds(UScene scene, Transform parent)
        {
            var scenery = scene.GetRootGameObjects().FirstOrDefault(r => r.name == "_Scenery");
            int placed = 0;
            foreach (var (name, x, width, top, flip) in Mounds)
            {
                var src = scenery != null ? scenery.transform.Find(name)?.GetComponent<SpriteRenderer>() : null;
                if (src == null || src.sprite == null) { log.LogWarn($"Hidden cave: foreground rock '{name}' not found"); continue; }

                var go = new GameObject("Mound " + name);
                go.transform.SetParent(parent, false);
                var r = go.AddComponent<SpriteRenderer>();
                r.sprite = src.sprite;
                r.sharedMaterial = src.sharedMaterial;
                r.color = src.color;
                r.flipX = flip ^ src.flipX;
                r.sortingLayerID = src.sortingLayerID;
                // Draw in front of all the copied cave art: HK sprite materials don't reliably sort by depth
                // against each other, so the example's floor stones showed through the mounds.
                r.sortingOrder = MoundSortingOrder;

                // Scale the sprite to the wanted width, then place it by its drawn bounds.
                Vector2 size = src.sprite.bounds.size;
                float k = width / size.x;
                go.transform.localScale = new Vector3(k, k, 1f);
                go.transform.position = new Vector3(0, 0, MoundZ);
                Bounds b = r.bounds;
                go.transform.position = new Vector3(x - b.center.x, top - b.max.y, MoundZ);
                b = r.bounds;
                log.Log($"Hidden cave: mound {name} x[{b.min.x:F1}..{b.max.x:F1}] y[{b.min.y:F1}..{b.max.y:F1}]");
                placed++;
            }
        }

        // Without King's Pass's left black border, the room's background sprites show beyond the map
        // edge. Cover everything at x < 0 except the cave's copied region with black panels.
        private void AddBlackBackdrop()
        {
            Rect cave = new(ExampleRegion.xMin + delta.x, ExampleRegion.yMin + delta.y, ExampleRegion.width, ExampleRegion.height);
            void Panel(string name, float x0, float y0, float x1, float y1, Sprite sprite = null)
            {
                var go = new GameObject("HelloHallownest Cave Backdrop " + name);
                go.transform.position = new Vector3(x0, y0, OverlayZ);
                go.transform.localScale = new Vector3(x1 - x0, y1 - y0, 1f);
                var r = go.AddComponent<SpriteRenderer>();
                r.sprite = sprite ?? solidSprite;
                r.color = Color.black;
                r.sharedMaterial = overlayMaterial;
            }
            // Solid black above the cave's highest ceiling and below its floor art, each with a short
            // soft edge (separate strips, so the fade has enough texture resolution - squeezing it into
            // the big panel's texture produced jagged triangles).
            float top = CeilingY + 0.5f, bottom = Floor - 0.2f;   // bottom: solid black up to 9.2, fading out by 9.8
            Panel("Top", -40f, top + FadeH, 0f, 120f);
            Panel("Top Fade", -40f, top, 0f, top + FadeH, fadeUpSprite);       // transparent -> black going up
            Panel("Bottom", -40f, -40f, 0f, bottom - FadeH);
            Panel("Bottom Fade", -40f, bottom - FadeH, 0f, bottom, fadeDownSprite);   // black -> transparent going up
            Panel("Left", -40f, cave.yMin, cave.xMin, cave.yMax);
        }

        private GameObject SpawnWall()
        {
            var w = Object.Instantiate(wallTemplate);
            w.name = WallId;
            SetSaveId(w, WallId);
            // Mirror it: in Howling Cliffs its cracked face points at a player standing on its left;
            // here you approach from the right.
            var s = w.transform.localScale;
            w.transform.localScale = new Vector3(-s.x, s.y, s.z);
            w.SetActive(true);

            // Stand it on the floor with its right edge just inside the room, sealing the tunnel mouth.
            Physics2D.SyncTransforms();
            var col = w.GetComponent<Collider2D>();
            var b = col.bounds;
            w.transform.position += new Vector3(RoomWall + 0.3f - b.max.x, Floor - b.min.y, 0);
            Physics2D.SyncTransforms();
            log.Log($"Hidden cave: wall collider {B(col.bounds)}");
            return w;
        }

        private void SpawnChest()
        {
            chest = Object.Instantiate(chestTemplate);
            chest.name = ChestId;
            SetSaveId(chest, ChestId);   // before activation: read when it starts
            chest.SetActive(true);
            // After activation (PlayMaker has loaded the actions) but before its first update.
            MakeGeoChest(chest.LocateMyFSM("Chest Control"));

            Physics2D.SyncTransforms();
            var col = chest.GetComponent<Collider2D>();
            var b = col.bounds;
            float chestX = ChamberCenter = ChamberCenterX();
            // Stand it on the floor by its drawing, not its hitbox (the hitbox reaches lower than the art).
            var chestArt = chest.GetComponent<Renderer>();
            float bottom = chestArt != null ? chestArt.bounds.min.y : b.min.y;
            chest.transform.position += new Vector3(chestX - b.center.x, Floor - 0.15f - bottom, 0);
            log.Log($"Hidden cave: chest at {chest.transform.position}");
        }

        // Middle of the cave's tall chamber (ignoring the low 3-unit corridor that leads to the tunnel),
        // found by measuring the ceiling height across the cave.
        private float ChamberCenterX()
        {
            Physics2D.SyncTransforms();
            float first = float.NaN, last = float.NaN;
            for (float x = caveLeft + 0.3f; x < 0f; x += 0.25f)
            {
                var up = Physics2D.Raycast(new Vector2(x, Floor + 0.3f), Vector2.up, 20f, TerrainMask);
                float ceiling = up.collider ? up.point.y : Floor + 20f;
                if (ceiling > TunnelTop + 0.6f)
                {
                    if (float.IsNaN(first)) first = x;
                    last = x;
                }
            }
            float center = float.IsNaN(first) ? caveLeft / 2f : (first + last) / 2f;
            log.Log($"Hidden cave: tall chamber x {first:F2}..{last:F2}, center {center:F2}");
            return center;
        }

        // Turn the chest into a geo chest worth exactly 100 geo.
        private void MakeGeoChest(PlayMakerFSM fsm)
        {
            if (fsm == null) { log.LogWarn("Hidden cave: chest has no Chest Control FSM"); return; }
            fsm.FsmVariables.GetFsmBool("Geo Chest").Value = true;
            fsm.FsmVariables.GetFsmInt("Geo Large").Value = LargeGeo;
            fsm.FsmVariables.GetFsmInt("Geo Med").Value = MedGeo;
            fsm.FsmVariables.GetFsmInt("Geo Small").Value = SmallGeo;

            // Also set the fling actions directly, by which geo prefab each one throws.
            var spawn = fsm.FsmStates.FirstOrDefault(s => s.Name == "Spawn Items");
            foreach (var fling in spawn?.Actions.OfType<FlingObjectsFromGlobalPool>() ?? Enumerable.Empty<FlingObjectsFromGlobalPool>())
            {
                string prefab = fling.gameObject.Value != null ? fling.gameObject.Value.name : "?";
                int n = prefab.Contains("Large") ? LargeGeo : prefab.Contains("Med") ? MedGeo : prefab.Contains("Small") ? SmallGeo : -1;
                if (n >= 0) { fling.spawnMin.Value = n; fling.spawnMax.Value = n; }
            }
        }

        // King's Pass's left black border normally covers x -20..0; slide it left past the cave.
        private void OnDrawBlackBorders(List<GameObject> borders)
        {
            if (!HelloHallownest.Settings.AddHiddenCave || GameManager.instance.GetSceneNameString() != Scene) return;
            var leftBorder = borders.FirstOrDefault(b => b.transform.position.x < 0);
            if (leftBorder == null) return;
            leftBorder.transform.position += new Vector3(-16f, 0, 0);   // now covers x -36..-16
            log.Log("Hidden cave: moved the left black border to uncover the cave");
        }

        // ---------- Every frame (HeroUpdateHook) ----------

        public void Update(HeroController hero)
        {
            if (!active) return;
            Vector3 p = hero.transform.position;

            if (!broken && (wall == null || !wall.activeInHierarchy || !wall.GetComponent<Collider2D>().enabled))
            {
                broken = true;
                art.SetActive(true);
                AddCaveCameraLock();
                if (chunk != null) CarveTunnelMesh(chunk);
                HideRoomArtAtMouth();
                log.Log("Hidden cave: wall is open");
            }

            // The broken wall leaves a stub sprite behind: hide it (its rock particles keep playing).
            if (broken && wall != null)
                foreach (var sr in wall.GetComponentsInChildren<SpriteRenderer>())
                    if (sr.enabled) sr.enabled = false;

            bool inCave = broken && p.x < InCaveX && p.y < caveTop + 1f;
            if (cameraItem != null) inCave = cameraItem.Follow && revealed;
            if (inCave != CaveCamera.Active)
                log.Log($"Hidden cave: camera {(inCave ? "follows into cave" : "back to normal")} at Knight ({p.x:F1}, {p.y:F1})");
            CaveCamera.Active = inCave;

            // Shade: the cave stays dark until the Knight actually steps into it, and darkens again once
            // they've walked back out (two thresholds so it doesn't flicker at the boundary).
            if (shadeItem != null && shadeItem.Rects.Count > 0)
            {
                // the editor's shade rectangles: open inside them, closed again 0.8 units outside
                bool In(float m) => shadeItem.Rects.Any(r => p.x > r.xMin - m && p.x < r.xMax + m && p.y > r.yMin - m && p.y < r.yMax + m);
                if (broken && !revealed && In(0f)) revealed = true;
                else if (revealed && !In(0.8f)) revealed = false;
            }
            else if (broken && !revealed && p.x < RevealX && p.y < caveTop + 1f) revealed = true;
            else if (revealed && (p.x > HideX || p.y > caveTop + 1f)) revealed = false;
            EditorFeatures.BuiltinOpen[Group] = revealed;
            if (shadeItem?.Level is int level && hero.isHeroInPosition && revealed != outsideDarkness.HasValue)
            {
                if (revealed) outsideDarkness = TownTunnel.ApplyDarkness(hero, level);
                else if (outsideDarkness is int back) { outsideDarkness = null; TownTunnel.ApplyDarkness(hero, back); }
            }
            float target = revealed ? 0f : 1f;
            var c = shadeRenderer.color;
            c.a = Mathf.MoveTowards(c.a, target, Time.deltaTime * 2.5f);
            shadeRenderer.color = c;
            var o = outsideRenderer.color;
            o.a = Mathf.MoveTowards(o.a, shadeItem != null && !shadeItem.Outside ? 0f : 1f - target, Time.deltaTime * 2.5f);
            outsideRenderer.color = o;
        }

        // The geo-rock room's own rock-edge art at its left wall used to sit against solid rock; once the
        // tunnel opens it hangs in the air at the tunnel mouth. Hide the room's small sprites there.
        private void HideRoomArtAtMouth()
        {
            var mouth = new Rect(1.8f, 10.3f, 5.2f - 1.8f, 13.8f - 10.3f);
            var hidden = new List<string>();
            foreach (var r in scene.GetRootGameObjects().SelectMany(g => g.GetComponentsInChildren<Renderer>()))
            {
                if (!r.enabled || r.GetType().Name == "ParticleSystemRenderer" || r.transform.root.name.StartsWith("HelloHallownest")) continue;
                Bounds b = r.bounds;
                if (b.size.x > 4.5f || b.size.y > 4.5f || !mouth.Contains(new Vector2(b.center.x, b.center.y))) continue;
                if (r.GetComponentInParent<HeroController>() != null) continue;
                r.enabled = false;
                hidden.Add($"{r.name}@({b.center.x:F1},{b.center.y:F1})");
            }
            log.Log($"Hidden cave: hid {hidden.Count} room sprites at the tunnel mouth: {string.Join(", ", hidden)}");
        }

        // Copy the geo-rock room's camera zone over the tunnel + cave, so the camera keeps the same
        // vertical framing (it would otherwise unlock when the Knight crosses x = 0.4).
        private void AddCaveCameraLock()
        {
            var original = GameObject.Find(RoomCameraLockPath);
            if (original == null) { log.LogWarn("Hidden cave: room camera lock not found"); return; }
            var copy = Object.Instantiate(original);
            copy.name = "HelloHallownest Cave Camera Lock";
            var box = copy.GetComponent<BoxCollider2D>();
            var ob = original.GetComponent<BoxCollider2D>().bounds;    // x 0.4..17.3, y 7.1..18.7
            float left = caveLeft - 2f;
            copy.transform.position = new Vector3((left + ob.min.x) / 2f, ob.center.y, 0);
            box.offset = Vector2.zero;
            box.size = new Vector2(ob.min.x - left, ob.size.y);
        }

        // ---------- Helpers ----------

        internal static IEnumerable<(Vector2, Vector2)> Segments(Collider2D c)
        {
            var t = c.transform;
            Vector2 W(Vector2 p, Vector2 off) => t.TransformPoint(p + off);
            switch (c)
            {
                case EdgeCollider2D e:
                    for (int i = 0; i + 1 < e.points.Length; i++) yield return (W(e.points[i], e.offset), W(e.points[i + 1], e.offset));
                    break;
                case PolygonCollider2D p:
                    for (int k = 0; k < p.pathCount; k++)
                    {
                        var path = p.GetPath(k);
                        for (int i = 0; i < path.Length; i++) yield return (W(path[i], p.offset), W(path[(i + 1) % path.Length], p.offset));
                    }
                    break;
                case BoxCollider2D bx:
                    var h = bx.size / 2;
                    var corners = new[] { new Vector2(-h.x, -h.y), new Vector2(h.x, -h.y), new Vector2(h.x, h.y), new Vector2(-h.x, h.y) };
                    for (int i = 0; i < 4; i++) yield return (W(corners[i], bx.offset), W(corners[(i + 1) % 4], bx.offset));
                    break;
            }
        }

        // Liang-Barsky: clip segment a-b to rect r. Returns false if nothing is inside.
        internal static bool Clip(ref Vector2 a, ref Vector2 b, Rect r)
        {
            float t0 = 0, t1 = 1;
            Vector2 d = b - a;
            bool Edge(float p, float q)
            {
                if (Mathf.Approximately(p, 0)) return q >= 0;
                float t = q / p;
                if (p < 0) { if (t > t1) return false; if (t > t0) t0 = t; }
                else { if (t < t0) return false; if (t < t1) t1 = t; }
                return true;
            }
            if (!Edge(-d.x, a.x - r.xMin) || !Edge(d.x, r.xMax - a.x) || !Edge(-d.y, a.y - r.yMin) || !Edge(d.y, r.yMax - a.y)) return false;
            Vector2 na = a + t0 * d, nb = a + t1 * d;
            a = na; b = nb;
            return true;
        }

        internal static void SetSaveId(GameObject go, string id)
        {
            var pbi = go.GetComponent<PersistentBoolItem>();
            if (pbi == null) return;
            pbi.persistentBoolData.id = id;
            pbi.persistentBoolData.sceneName = Scene;
        }

        private GameObject Get(Dictionary<string, Dictionary<string, GameObject>> preloaded, string scene, string path)
        {
            if (preloaded.TryGetValue(scene, out var objs) && objs.TryGetValue(path, out var go) && go != null) return go;
            log.LogWarn($"Hidden cave: '{path}' not found in {scene}");
            return null;
        }

        // 1x1-unit white square, pivot bottom-left (scaled to size). Used for the shade and the mask.
        internal static Sprite MakeSolidSprite()
        {
            var tex = new Texture2D(4, 4);
            tex.SetPixels(Enumerable.Repeat(Color.white, 16).ToArray());
            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, 4, 4), Vector2.zero, 4);
        }

        // 1x1-unit white square whose right edge fades out over ~1.5 units once scaled (pivot bottom-left, scaled to size).
        private Sprite MakeSoftEdgeSprite(bool fadeOnLeft)
        {
            const int w = 128;
            float width = ShadeRight - (caveLeftGuess - 2f);
            float fadeFrom = 1f - 1.5f / width;
            var tex = new Texture2D(w, w) { wrapMode = TextureWrapMode.Clamp };   // square: 1x1 unit at ppu = w
            for (int x = 0; x < w; x++)
            {
                float u = (x + 0.5f) / w;
                if (fadeOnLeft) u = 1f - u;
                float a = u < fadeFrom ? 1f : Mathf.SmoothStep(1f, 0f, (u - fadeFrom) / (1f - fadeFrom));
                for (int y = 0; y < w; y++) tex.SetPixel(x, y, new Color(1, 1, 1, a));
            }
            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, w, w), Vector2.zero, w);
        }
        private const float caveLeftGuess = -12.2f;   // only used to size the shade's soft edge

        // 1x1-unit vertical gradient (scaled to size): opaque at the top or at the bottom.
        private static Sprite MakeVerticalFadeSprite(bool blackAtTop)
        {
            const int n = 64;
            var px = new Color32[n * n];
            for (int y = 0; y < n; y++)
            {
                float v = (y + 0.5f) / n;
                float a = Mathf.SmoothStep(0f, 1f, blackAtTop ? v : 1f - v);
                var c = new Color32(255, 255, 255, (byte)Mathf.RoundToInt(a * 255));
                for (int x = 0; x < n; x++) px[y * n + x] = c;
            }
            var tex = new Texture2D(n, n) { wrapMode = TextureWrapMode.Clamp };
            tex.SetPixels32(px);
            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, n, n), Vector2.zero, n);
        }

        // Black silhouette of rock drips (hanging) or spikes (standing), `width` x `height` world units
        // at 1:1 pixel aspect (so edges don't stair-step), pivot bottom-left. A solid band runs along the
        // rock edge; slender tapered points of varied width and length grow out of it.
        internal static Sprite MakeSpikeSprite(float width, float height, int seed, bool hanging, float thickness = 1f, float density = 4.5f)
        {
            const int ppu = 160;
            int w = Mathf.CeilToInt(width * ppu), h = Mathf.CeilToInt(height * ppu);
            var reach = new float[w];                  // how far (world units) the silhouette reaches from the edge
            var rnd = new System.Random(seed);
            for (int x = 0; x < w; x++) reach[x] = 0.12f + 0.04f * Mathf.Sin(x * 0.05f + seed);   // wavy solid band

            int count = Mathf.RoundToInt(width * density);
            for (int k = 0; k < count; k++)
            {
                float cx = (float)rnd.NextDouble() * width;
                float half = (0.06f + (float)rnd.NextDouble() * 0.16f) * thickness;    // 0.12 .. 0.44 wide (x thickness)
                float len = 0.25f + (float)System.Math.Pow(rnd.NextDouble(), 1.6) * (height - 0.35f);
                for (int x = Mathf.Max(0, (int)((cx - half) * ppu)); x < Mathf.Min(w, (int)((cx + half) * ppu) + 1); x++)
                {
                    float d = Mathf.Abs(x / (float)ppu - cx) / half;               // 0 at the centre .. 1 at the side
                    if (d >= 1f) continue;
                    reach[x] = Mathf.Max(reach[x], len * Mathf.Pow(1f - d, 1.5f));   // concave, slender tip
                }
            }

            var px = new Color32[w * h];
            var black = new Color32(0, 0, 0, 255);
            var clear = new Color32(0, 0, 0, 0);
            for (int y = 0; y < h; y++)
            {
                float fromEdge = (hanging ? (h - 1 - y) : y) / (float)ppu;
                for (int x = 0; x < w; x++)
                {
                    float r = reach[x];
                    // 1-pixel soft edge for antialiasing
                    float a = Mathf.Clamp01((r - fromEdge) * ppu + 0.5f);
                    px[y * w + x] = a <= 0 ? clear : a >= 1 ? black : new Color32(0, 0, 0, (byte)(a * 255));
                }
            }
            var tex = new Texture2D(w, h) { wrapMode = TextureWrapMode.Clamp };
            tex.SetPixels32(px);
            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, w, h), Vector2.zero, ppu);
        }

        private static bool Near(Vector2 a, Vector2 b) => (a - b).sqrMagnitude < 0.01f;
        private static string B(Bounds b) => $"x[{b.min.x:F2}..{b.max.x:F2}] y[{b.min.y:F2}..{b.max.y:F2}]";
    }
}
