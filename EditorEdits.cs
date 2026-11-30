using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Newtonsoft.Json;
using UnityEngine;
using UScene = UnityEngine.SceneManagement.Scene;

namespace HelloHallownest
{
    // Edits made in the Hallownest Room Editor app (editor-edits.json, next to layout.json):
    //
    // { "rooms": { "Tutorial_01": { "edits": [
    //     { "op": "transform", "path": "_Props/Chest", "x": 30, "y": 15.4, "z": 0, "sx": 1, "sy": 1, "rot": 0 },
    //     { "op": "delete",    "path": "_Scenery/rocks_FG_03" },
    //     { "op": "clone",     "from": "_Scenery/plat_float_17", "id": "e1", "x": 40, "y": 14 },
    //     { "op": "collider",  "path": "@e1", "index": 0, "points": [[39,13.7],[41,13.7],[41,14.3],[39,14.3]] },
    //     { "op": "collider",  "path": "_Props/Chest", "index": 0, "shape": "polygon", "points": [...] },
    //     { "op": "split",     "path": "TileMap Render Data/Scenemap/Chunk 0 4", "index": 1, "at": 6 },
    //     { "op": "carve",     "x0": 153, "y0": 19, "x1": 166, "y1": 22 },
    //     { "op": "gate",      "id": "g1", "name": "right2", "x0": 200, "y0": 19, "x1": 201, "y1": 22, "target": "Town", "entry": "left2" }
    // ] } } }
    //
    // Ops apply in order. Positions are world coordinates of the object's transform; sx/sy are its world
    // (lossy) scale; rot is its z rotation in degrees. Collider points are world coordinates (a box takes
    // the rectangle around them; a circle takes [centre, a point on the rim]). Paths are unique hierarchy
    // paths ("name#k" = k-th sibling of that name); "@id" is a clone made by an earlier op.
    // "shape": "polygon" turns a box hitbox into a polygon one (the box is switched off and a
    // PolygonCollider2D with the same settings takes its place; later ops on that index edit the polygon).
    // split: a line hitbox becomes two at point "at" (the new piece gets the next index).
    // carve: a tunnel through a tile-aligned rectangle - every solid line/polygon hitbox is cut there,
    // the rock left around it gets floor/ceiling/wall edges, and the rock tiles inside are removed.
    // gate: a new transition (a copy of one of the room's own gates) covering the rectangle, leading to
    // gate "entry" in room "target"; the name's side (left/right/top/bot) sets how the Knight enters.
    // Collider indexes count the object's original hitboxes plus pieces added by splits, in order.
    // clone with "fromScene": copies an object from another room. Those objects are preloaded when the
    // game starts (read from this file then), so a newly copied one needs a game restart.
    // Applied with layout.json (on entering a room, and live when the file changes with the dev bridge
    // on); every apply first undoes the previous one.
    public static class EditorEdits
    {
        public class FileData { public Dictionary<string, RoomEdits> rooms = new(); }
        public class RoomEdits { public List<Op> edits = new(); }

        public class Op
        {
            public string op, path, from, fromScene, id, time, summary, shape;
            public float? x, y, z, sx, sy, rot, alpha;
            public int index, at;
            public float? x0, y0, x1, y1;
            public string name, target, entry;
            public string group, kind, sides, facing;   // shade / camera / breakable (EditorFeatures)
            public float? soft, softTop;
            public bool? outside, follow;
            public bool? lockX, lockY;                   // camera: limit the view sideways / up and down (default both)               // built-in shade: dark outside while inside; camera: follow the Knight
            public int? level;
            public float[][] points;
        }

        // ---- undo state ----
        private static readonly List<GameObject> Spawned = new();
        private static readonly List<(TransitionPoint tp, string target, string entry)> Retargeted = new();   // undone on re-apply
        private static readonly Dictionary<string, GameObject> ById = new();
        private static readonly Dictionary<Transform, (Vector3 pos, Quaternion rot, Vector3 scale)> Moved = new();
        private static readonly List<GameObject> Deactivated = new();
        private static readonly Dictionary<Collider2D, Action> ColliderUndo = new();
        private static readonly Dictionary<Collider2D, PolygonCollider2D> Converted = new();   // box -> its polygon
        private static readonly Dictionary<GameObject, List<Collider2D>> Logical = new();      // hitbox indexes as the editor counts them
        private static readonly List<Component> Added = new();                                 // colliders added by splits
        private static readonly Dictionary<MeshFilter, int[][]> MeshUndo = new();             // rock meshes before carving

        private static List<Collider2D> LogicalColliders(GameObject go)
        {
            if (!Logical.TryGetValue(go, out var l)) Logical[go] = l = go.GetComponents<Collider2D>().ToList();
            return l;
        }

        private static void OnUndo(Collider2D c, Action a)
        {
            if (ColliderUndo.TryGetValue(c, out var prev)) ColliderUndo[c] = () => { a(); prev(); };
            else ColliderUndo[c] = a;
        }

        public static DateTime LastLoadedWrite { get; private set; }

        public static string OverridePath;   // dev tests: apply another file instead of the user's
        public static string FilePath => OverridePath ?? Path.Combine(Path.GetDirectoryName(Layout.FilePath) ?? ".", "editor-edits.json");

        public static bool FileChanged =>
            File.Exists(FilePath) ? File.GetLastWriteTimeUtc(FilePath) != LastLoadedWrite : LastLoadedWrite != default;

        // Copies made by clone ops in the current room: where each came from.
        private static readonly Dictionary<string, (string from, string fromScene, string time)> Sources = new();
        public static IEnumerable<(string from, string fromScene, GameObject go)> Clones =>
            Sources.Where(kv => GetSpawned(kv.Key) != null).Select(kv => (kv.Value.from, kv.Value.fromScene, GetSpawned(kv.Key)));
        public static List<Rect> Carves { get; private set; } = new();   // the current room's carved tunnels
        public static int Version { get; private set; }                   // +1 every time edits are applied

        public static GameObject GetSpawned(string id) => id != null && ById.TryGetValue(id, out var go) && go ? go : null;

        public static bool IsCloneFrom(string id, string from, string fromScene, string createdAt) =>
            id != null && Sources.TryGetValue(id, out var source) &&
            source.from == from && source.fromScene == fromScene &&
            (createdAt == null || source.time == createdAt);

        // ---------- objects from other rooms ----------

        private static readonly Dictionary<(string scene, string path), GameObject> Preloaded = new();

        // A detached preload retains only its local transform. Preload the root so a nested
        // source still has its original world position, rotation, scale and sibling order.
        private static (string preload, string rest) Split(string path)
        {
            if (string.IsNullOrEmpty(path)) return (null, null);
            int slash = path.IndexOf('/');
            string root = slash < 0 ? path : path.Substring(0, slash);
            if (System.Text.RegularExpressions.Regex.IsMatch(root, @"#\d+$")) return (null, null);
            return (root, slash < 0 ? null : path.Substring(slash + 1));
        }

        public static List<(string, string)> PreloadNames()
        {
            var names = new List<(string, string)>();
            try
            {
                if (!File.Exists(FilePath)) return names;
                var data = JsonConvert.DeserializeObject<FileData>(File.ReadAllText(FilePath));
                foreach (var room in data?.rooms ?? new Dictionary<string, RoomEdits>())
                    foreach (var e in room.Value?.edits ?? new List<Op>())
                        if (e.op == "clone" && !string.IsNullOrEmpty(e.fromScene) && e.fromScene != room.Key && Split(e.from).preload is string p)
                            names.Add((e.fromScene, p));
            }
            catch { }
            return names.Distinct().ToList();
        }

        public static void AddPreloaded(string scene, string path, GameObject go) { if (go != null) Preloaded[(scene, path)] = go; }

        // Sources of copies (in any room of the edits file) that aren't loaded: loaded now in the background
        // (LatePreloads); if this room needed some, it is built again once they're in.
        private static void LoadMissingSources(UScene scene, bool thisRoomNeedsThem, Modding.Loggable log)
        {
            var missing = PreloadNames().Where(p => !Preloaded.TryGetValue(p, out var go) || go == null).ToList();
            if (missing.Count == 0) return;
            string room = scene.name;
            LatePreloads.Request(missing, () =>
            {
                var now = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
                if (thisRoomNeedsThem && now.name == room && HeroController.instance != null) Layout.Apply(now, log);
            }, log);
        }

        public static void SetPreloaded(Dictionary<string, Dictionary<string, GameObject>> preloaded)
        {
            foreach (var scene in preloaded)
                foreach (var obj in scene.Value)
                    if (obj.Value != null) Preloaded[(scene.Key, obj.Key)] = obj.Value;
        }

        private static GameObject FromOtherRoom(string scene, string path)
        {
            var (preload, rest) = Split(path);
            if (preload == null || !Preloaded.TryGetValue((scene, preload), out var go) || go == null) return null;
            if (rest == null) return go;
            return SceneQuery.FindIn(go.transform, rest)?.gameObject;
        }

        private static GameObject CloneFromOtherRoom(GameObject source)
        {
            // Nested preload children may have activeSelf set. Keep the clone inactive until
            // its persistent ID, destination transform and editor ID have all been assigned.
            var staging = new GameObject("HelloHallownest Clone Staging");
            staging.SetActive(false);
            try
            {
                var copy = UnityEngine.Object.Instantiate(source, staging.transform);
                copy.SetActive(false);
                copy.transform.SetParent(null, false);
                var original = source.transform;
                copy.transform.SetPositionAndRotation(original.position, original.rotation);
                copy.transform.localScale = original.lossyScale;
                return copy;
            }
            finally
            {
                UnityEngine.Object.Destroy(staging);
            }
        }

        public static string Apply(UScene scene, Modding.Loggable log)
        {
            Version++;
            if (!File.Exists(FilePath)) { LastLoadedWrite = default; return "editor: no edits file"; }
            FileData data;
            try
            {
                LastLoadedWrite = File.GetLastWriteTimeUtc(FilePath);
                data = JsonConvert.DeserializeObject<FileData>(File.ReadAllText(FilePath)) ?? new FileData();
            }
            catch (Exception e)
            {
                log.LogWarn("editor-edits.json error: " + e.Message);
                return "editor: file error " + e.Message;
            }
            string roomName = CustomRooms.Current ?? scene.name;   // a custom room keeps its edits under its own name
            string idPrefix = CustomRooms.Current != null ? $"HHEdit {CustomRooms.Current} " : "HHEdit ";   // save ids don't clash with the host's
            if (!data.rooms.TryGetValue(roomName, out var room) || room?.edits == null || room.edits.Count == 0)
                return "editor: no edits for " + roomName;

            var problems = new List<string>();
            int missingHere = 0;   // copies whose source from another room isn't loaded yet
            var carves = new List<Rect>();
            var features = new List<Op>();
            if (CustomRooms.BuiltAt() is DateTime builtAt)
            {
                // packed copies edited after the build are built live (their packed picture is hidden)
                var culture = System.Globalization.CultureInfo.InvariantCulture;
                bool Newer(Op o) => DateTime.TryParse(o.time, culture, System.Globalization.DateTimeStyles.None, out var t) && t > builtAt;
                var edited = room.edits.Where(o => o.op != "clone" && o.path != null && o.path.StartsWith("@") && Newer(o))
                                       .Select(o => o.path.Substring(1).Split('/')[0]).Where(CustomRooms.IsBaked).Distinct().ToList();
                if (CustomRooms.Unbake(edited) is string hint) problems.Add(hint);
            }
            else CustomRooms.Unbake(new string[0]);
            foreach (var e in SourcesFirst(room.edits))
            {
                // a real room has these copies' pictures packed in (Room > Build as real room)
                if (e.op == "clone" && CustomRooms.IsBaked(e.id)) continue;
                if (e.path != null && e.path.StartsWith("@") && CustomRooms.IsBaked(e.path.Substring(1).Split('/')[0])) continue;
                try
                {
                    switch (e.op)
                    {
                        case "transform":
                        {
                            var go = SceneQuery.Find(scene, e.path);
                            if (go == null) { problems.Add($"transform: '{e.path}' not found"); break; }
                            SetTransform(go.transform, e);
                            break;
                        }
                        case "delete":
                        {
                            var go = SceneQuery.Find(scene, e.path);
                            if (go == null) { problems.Add($"delete: '{e.path}' not found"); break; }
                            if (go.activeSelf) { go.SetActive(false); Deactivated.Add(go); }
                            break;
                        }
                        case "clone":
                        {
                            // A copy of a copy whose source is packed into this real room (so not built here):
                            // copy that source's own original instead, then give it the source's rotation, scale
                            // and depth edits, as the editor shows it.
                            string from = e.from, fromScene = e.fromScene;
                            var inherited = new List<Op>();
                            for (int guard = 0; guard < 20 && from != null && from.StartsWith("@"); guard++)
                            {
                                string sid = from.Substring(1).Split('/')[0];
                                if (!CustomRooms.IsBaked(sid)) break;
                                var srcOp = room.edits.FirstOrDefault(o => o.op == "clone" && o.id == sid);
                                if (srcOp == null) break;
                                int before = room.edits.IndexOf(e);
                                inherited.InsertRange(0, room.edits.Take(before).Where(o => o.op == "transform" && o.path == "@" + sid && (o.rot != null || o.sx != null || o.sy != null || o.z != null)));
                                if (srcOp.rot != null || srcOp.sx != null || srcOp.sy != null || srcOp.z != null) inherited.Insert(0, srcOp);
                                from = srcOp.from + from.Substring(1 + sid.Length);
                                fromScene = srcOp.fromScene;
                            }
                            bool other = !string.IsNullOrEmpty(fromScene) && fromScene != roomName;
                            var src = other ? FromOtherRoom(fromScene, from) : SceneQuery.Find(scene, from);
                            if (src == null)
                            {
                                if (other) missingHere++;
                                problems.Add(!other ? $"clone: '{e.from}' not found"
                                    : Split(from).preload is string p && LatePreloads.Failed(fromScene, p) ? $"clone: '{e.from}' from {fromScene} couldn't be loaded - restart the game"
                                    : $"clone: '{e.from}' from {fromScene} isn't loaded yet - loading it in the background, the room is built again when it's in");
                                break;
                            }
                            var go = other ? CloneFromOtherRoom(src) : UnityEngine.Object.Instantiate(src, src.transform.parent);
                            go.name = "HHEdit " + e.id;
                            // A copy must not share the original's saved state (broken / opened / collected).
                            foreach (var pbi in go.GetComponentsInChildren<PersistentBoolItem>(true))
                            {
                                pbi.persistentBoolData.id = idPrefix + e.id + " " + pbi.name;
                                pbi.persistentBoolData.sceneName = scene.name;
                            }
                            Spawned.Add(go);
                            if (!string.IsNullOrEmpty(e.id)) { ById[e.id] = go; Sources[e.id] = (from, other ? fromScene : roomName, e.time); }
                            foreach (var t in inherited)
                                SetTransform(go.transform, new Op { rot = t.rot, sx = t.sx, sy = t.sy, z = t.z }, remember: false);
                            SetTransform(go.transform, e, remember: false);
                            go.SetActive(true);
                            break;
                        }
                        case "collider":
                        {
                            var go = SceneQuery.Find(scene, e.path);
                            var cols = go != null ? LogicalColliders(go) : new List<Collider2D>();
                            if (e.index < 0 || e.index >= cols.Count) { problems.Add($"collider: '{e.path}' #{e.index} not found"); break; }
                            var col = cols[e.index];
                            if (Converted.TryGetValue(col, out var converted)) col = converted;
                            if (e.shape == "polygon" && col is BoxCollider2D box)
                            {
                                var pc = box.gameObject.AddComponent<PolygonCollider2D>();
                                pc.isTrigger = box.isTrigger;
                                pc.sharedMaterial = box.sharedMaterial;
                                pc.usedByEffector = box.usedByEffector;
                                pc.enabled = box.enabled;
                                box.enabled = false;
                                Converted[box] = pc;
                                ColliderUndo[box] = () => { if (pc) UnityEngine.Object.DestroyImmediate(pc); if (box) box.enabled = true; };   // gone at once, not at the end of the frame
                                col = pc;
                            }
                            SetCollider(col, e.points);
                            break;
                        }
                        case "split":
                        {
                            var go = SceneQuery.Find(scene, e.path);
                            var cols = go != null ? LogicalColliders(go) : new List<Collider2D>();
                            if (e.index < 0 || e.index >= cols.Count) { problems.Add($"split: '{e.path}' #{e.index} not found"); break; }
                            if (!(cols[e.index] is EdgeCollider2D ec)) { problems.Add("split: only line hitboxes can be split"); break; }
                            var pts = ec.points;
                            if (e.at <= 0 || e.at >= pts.Length - 1) { problems.Add($"split: point {e.at} is an end"); break; }
                            OnUndo(ec, () => { if (ec) ec.points = pts; });
                            ec.points = pts.Take(e.at + 1).ToArray();
                            var ne = go.AddComponent<EdgeCollider2D>();
                            ne.offset = ec.offset; ne.edgeRadius = ec.edgeRadius; ne.sharedMaterial = ec.sharedMaterial;
                            ne.isTrigger = ec.isTrigger; ne.usedByEffector = ec.usedByEffector; ne.enabled = ec.enabled;
                            ne.points = pts.Skip(e.at).ToArray();
                            cols.Add(ne);
                            Added.Add(ne);
                            break;
                        }
                        case "carve":
                            carves.Add(Rect.MinMaxRect(Mathf.Min(e.x0 ?? 0, e.x1 ?? 0), Mathf.Min(e.y0 ?? 0, e.y1 ?? 0), Mathf.Max(e.x0 ?? 0, e.x1 ?? 0), Mathf.Max(e.y0 ?? 0, e.y1 ?? 0)));
                            break;
                        case "shade":
                        case "camera":
                        case "breakable":
                        case "darkness":
                        case "solid":
                            features.Add(e);   // built after the loop
                            break;
                        case "retarget":   // an existing transition leads somewhere else
                        {
                            var go = SceneQuery.Find(scene, e.path);
                            var tp = go != null ? go.GetComponent<TransitionPoint>() : null;
                            if (tp == null) { problems.Add($"retarget: '{e.path}' is not a transition"); break; }
                            // Unity starts fading and locks input before it tries to load the destination.
                            if (!CustomRooms.CanLoadDestination(e.target))
                            {
                                problems.Add($"retarget: '{roomName}/{e.path}' cannot load room '{e.target}', keeping '{tp.targetScene}[{tp.entryPoint}]'");
                                break;
                            }
                            if (!Retargeted.Any(r => r.tp == tp)) Retargeted.Add((tp, tp.targetScene, tp.entryPoint));
                            tp.targetScene = e.target;
                            tp.entryPoint = e.entry;
                            break;
                        }
                        case "gate":
                        {
                            var gate = MakeGate(scene, e);
                            if (gate == null) { problems.Add("gate: this room has no transition to copy"); break; }
                            Spawned.Add(gate);
                            if (!string.IsNullOrEmpty(e.id)) ById[e.id] = gate;
                            break;
                        }
                        default:
                            problems.Add($"unknown op '{e.op}'");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    problems.Add($"{e.op} '{e.path ?? e.from}': {ex.Message}");
                }
            }
            if (carves.Count > 0)
            {
                Carves = carves.ToList();
                try { ApplyCarves(scene, carves); }
                catch (Exception ex) { problems.Add("carve: " + ex.Message); }
            }
            Physics2D.SyncTransforms();
            try { EditorFeatures.Build(scene, features, problems, log); }
            catch (Exception ex) { problems.Add("features: " + ex.Message); }
            LoadMissingSources(scene, missingHere > 0, log);
            string report = $"editor: {room.edits.Count} edits" + (problems.Count > 0 ? " | " + string.Join("; ", problems) : "");
            log.Log(report);
            return report;
        }

        // Copies of copies must be made after their source copy. The edits file can list them earlier (an earlier
        // editor's redo appended entries at the end), so move each source copy's clone op up to just before its first
        // dependant. Everything else keeps its order.
        internal static List<Op> SourcesFirst(List<Op> edits)
        {
            var list = edits.ToList();
            for (int guard = 0; guard < 1000; guard++)
            {
                bool moved = false;
                for (int i = 0; i < list.Count && !moved; i++)
                {
                    var e = list[i];
                    if (e.op != "clone" || e.from == null || !e.from.StartsWith("@")) continue;
                    string sid = e.from.Substring(1).Split('/')[0];
                    int j = list.FindIndex(o => o.op == "clone" && o.id == sid);
                    if (j <= i) continue;
                    var src = list[j];
                    list.RemoveAt(j);
                    list.Insert(i, src);
                    moved = true;
                }
                if (!moved) break;
            }
            return list;
        }

        public static void Revert()
        {
            EditorFeatures.Clear();
            foreach (var kv in AlphaUndo)
            {
                if (!kv.Key) continue;
                if (kv.Key is SpriteRenderer sr) { sr.color = kv.Value; FadeMaterial(sr, 1); }
                else kv.Key.GetType().GetProperty("color")?.SetValue(kv.Key, kv.Value, null);
            }
            AlphaUndo.Clear();
            foreach (var (tp, target, entry) in Retargeted) if (tp) { tp.targetScene = target; tp.entryPoint = entry; }
            Retargeted.Clear();
            foreach (var c in Added) if (c) UnityEngine.Object.DestroyImmediate(c);
            foreach (var undo in ColliderUndo.Values) undo();
            foreach (var kv in MeshUndo)
                if (kv.Key) { var mesh = kv.Key.mesh; for (int s = 0; s < kv.Value.Length; s++) mesh.SetTriangles(kv.Value[s], s); }
            foreach (var kv in Moved)
                if (kv.Key) { kv.Key.position = kv.Value.pos; kv.Key.rotation = kv.Value.rot; kv.Key.localScale = kv.Value.scale; }
            foreach (var go in Deactivated) if (go) go.SetActive(true);
            foreach (var go in Spawned) if (go) UnityEngine.Object.Destroy(go);
            Added.Clear(); Logical.Clear(); MeshUndo.Clear();
            ColliderUndo.Clear(); Converted.Clear(); Moved.Clear(); Deactivated.Clear(); Spawned.Clear(); ById.Clear(); Sources.Clear();
            Carves = new List<Rect>();
        }

        // ---------- gates (transitions) ----------

        private static GameObject MakeGate(UScene scene, Op e)
        {
            var gates = scene.GetRootGameObjects().SelectMany(r => r.GetComponentsInChildren<TransitionPoint>(true))
                .Where(g => !g.isADoor && !g.name.StartsWith("HHEdit")).ToList();
            string side = new[] { "left", "right", "top", "bot" }.FirstOrDefault(s => (e.name ?? "").StartsWith(s)) ?? "left";
            string Bare(string n) => n.StartsWith(CustomRooms.HostGatePrefix) ? n.Substring(CustomRooms.HostGatePrefix.Length) : n;
            var template = gates.FirstOrDefault(g => Bare(g.name).StartsWith(side)) ?? gates.FirstOrDefault();
            // a real room built in Unity has no transitions of the game's own to copy: use a preloaded one
            var templateGo = template != null ? template.gameObject : CustomRooms.GateTemplate;
            if (templateGo == null) return null;
            var go = template != null ? UnityEngine.Object.Instantiate(templateGo, template.transform.parent) : UnityEngine.Object.Instantiate(templateGo);
            go.name = e.name;   // the gate name is what the other room's transition points at
            foreach (var r in go.GetComponentsInChildren<Renderer>(true)) UnityEngine.Object.DestroyImmediate(r);   // no copied fog/art
            foreach (var fsm in go.GetComponents<PlayMakerFSM>()) if (fsm.FsmName == "Delay Collider") UnityEngine.Object.DestroyImmediate(fsm);
            var tp = go.GetComponent<TransitionPoint>();
            tp.targetScene = e.target;
            tp.entryPoint = e.entry;
            tp.isADoor = false;
            float x0 = e.x0 ?? 0, y0 = e.y0 ?? 0, x1 = e.x1 ?? 1, y1 = e.y1 ?? 1;
            go.transform.position = new Vector3((x0 + x1) / 2f, (y0 + y1) / 2f, templateGo.transform.position.z);
            if (go.GetComponent<BoxCollider2D>() is BoxCollider2D box)
            {
                box.enabled = true;   // some gates start with it off and an FSM switches it on later
                var ls = go.transform.lossyScale;
                box.offset = Vector2.zero;
                box.size = new Vector2(Mathf.Abs(x1 - x0) / Mathf.Max(1e-4f, Mathf.Abs(ls.x)), Mathf.Abs(y1 - y0) / Mathf.Max(1e-4f, Mathf.Abs(ls.y)));
            }
            go.SetActive(true);
            return go;
        }

        // ---------- carving ----------

        private static void ApplyCarves(UScene scene, List<Rect> rects)
        {
            bool In(Vector2 p) => rects.Any(r => p.x > r.xMin && p.x < r.xMax && p.y > r.yMin && p.y < r.yMax);
            var solid = DevExport.SolidCells(scene);

            // 1. cut the solid line/polygon hitboxes
            var carveGo = new GameObject("HHEdit Carve") { layer = 8 };
            Spawned.Add(carveGo);
            var cols = scene.GetRootGameObjects().SelectMany(r => r.GetComponentsInChildren<Collider2D>())
                .Where(c => c.enabled && !c.isTrigger && c.gameObject.layer == 8 && (c is EdgeCollider2D || c is PolygonCollider2D) && c.gameObject != carveGo)
                .ToList();
            foreach (var col in cols)
            {
                var segs = HiddenCave.Segments(col).ToList();
                bool Touched((Vector2, Vector2) s) => rects.Any(r => { var p = Cut(s.Item1, s.Item2, r); return p.Count != 1 || (p[0].Item1 - s.Item1).sqrMagnitude > 1e-8f || (p[0].Item2 - s.Item2).sqrMagnitude > 1e-8f; });
                if (!segs.Any(Touched)) continue;
                col.enabled = false;
                var c = col;
                OnUndo(col, () => { if (c) c.enabled = true; });
                var chains = new List<List<Vector2>>();
                foreach (var (a, b) in segs)
                {
                    var pieces = new List<(Vector2, Vector2)> { (a, b) };
                    foreach (var r in rects) pieces = pieces.SelectMany(p => Cut(p.Item1, p.Item2, r)).ToList();
                    foreach (var (pa, pb) in pieces)
                    {
                        var last = chains.LastOrDefault();
                        if (last != null && (last[last.Count - 1] - pa).sqrMagnitude < 1e-6f) last.Add(pb);
                        else chains.Add(new List<Vector2> { pa, pb });
                    }
                }
                foreach (var chain in chains.Where(ch => ch.Count >= 2)) carveGo.AddComponent<EdgeCollider2D>().points = chain.ToArray();
            }

            // 2. new walls where carved tiles meet rock that stays
            var carved = new HashSet<(int, int)>();
            foreach (var r in rects)
                for (int x = Mathf.FloorToInt(r.xMin); x < Mathf.CeilToInt(r.xMax); x++)
                    for (int y = Mathf.FloorToInt(r.yMin); y < Mathf.CeilToInt(r.yMax); y++)
                        if (In(new Vector2(x + 0.5f, y + 0.5f))) carved.Add((x, y));
            bool Rock((int, int) c) => solid.Contains(c) && !carved.Contains(c);
            var horiz = new List<(int y, int x)>(); var vert = new List<(int x, int y)>();
            foreach (var (x, y) in carved)
            {
                if (Rock((x, y + 1))) horiz.Add((y + 1, x));    // ceiling
                if (Rock((x, y - 1))) horiz.Add((y, x));        // floor
                if (Rock((x - 1, y))) vert.Add((x, y));         // left wall
                if (Rock((x + 1, y))) vert.Add((x + 1, y));     // right wall
            }
            foreach (var g in horiz.Distinct().GroupBy(h => h.y))
                foreach (var (from, to) in Runs(g.Select(h => h.x)))
                    carveGo.AddComponent<EdgeCollider2D>().points = new[] { new Vector2(from, g.Key), new Vector2(to + 1, g.Key) };
            foreach (var g in vert.Distinct().GroupBy(v => v.x))
                foreach (var (from, to) in Runs(g.Select(v => v.y)))
                    carveGo.AddComponent<EdgeCollider2D>().points = new[] { new Vector2(g.Key, from), new Vector2(g.Key, to + 1) };

            // 3. remove the rock tiles inside
            var root = scene.GetRootGameObjects().FirstOrDefault(r => r.name.EndsWith("TileMap Render Data"));
            if (root == null) return;
            foreach (var mf in root.GetComponentsInChildren<MeshFilter>(true))
            {
                if (mf.sharedMesh == null) continue;
                var mesh = mf.mesh;
                var v = mesh.vertices;
                if (!MeshUndo.ContainsKey(mf)) MeshUndo[mf] = Enumerable.Range(0, mesh.subMeshCount).Select(mesh.GetTriangles).ToArray();
                for (int s = 0; s < mesh.subMeshCount; s++)
                {
                    var t = mesh.GetTriangles(s);
                    var keep = new List<int>(t.Length);
                    for (int i = 0; i < t.Length; i += 3)
                    {
                        var c = mf.transform.TransformPoint((v[t[i]] + v[t[i + 1]] + v[t[i + 2]]) / 3f);
                        if (In(c)) continue;
                        keep.Add(t[i]); keep.Add(t[i + 1]); keep.Add(t[i + 2]);
                    }
                    if (keep.Count != t.Length) mesh.SetTriangles(keep, s);
                }
            }
        }

        private static IEnumerable<(int, int)> Runs(IEnumerable<int> values)
        {
            var xs = values.Distinct().OrderBy(x => x).ToList();
            if (xs.Count == 0) yield break;
            int start = xs[0], prev = xs[0];
            foreach (var x in xs.Skip(1))
            {
                if (x == prev + 1) { prev = x; continue; }
                yield return (start, prev);
                start = prev = x;
            }
            yield return (start, prev);
        }

        // The parts of segment a-b outside the closed rectangle r.
        private static List<(Vector2, Vector2)> Cut(Vector2 a, Vector2 b, Rect r)
        {
            float lo = 0, hi = 1;
            Vector2 d = b - a;
            bool Clip(float p, float q)
            {
                if (Mathf.Abs(p) < 1e-7f) return q >= -1e-5f;   // closed: lines along the edge go too (new walls replace them)
                float t = q / p;
                if (p < 0) { if (t > hi) return false; if (t > lo) lo = t; }
                else { if (t < lo) return false; if (t < hi) hi = t; }
                return true;
            }
            bool inside = Clip(-d.x, a.x - r.xMin) && Clip(d.x, r.xMax - a.x) && Clip(-d.y, a.y - r.yMin) && Clip(d.y, r.yMax - a.y);
            if (!inside || hi - lo < 1e-5f) return new List<(Vector2, Vector2)> { (a, b) };
            var result = new List<(Vector2, Vector2)>();
            if (lo > 1e-5f) result.Add((a, a + d * lo));
            if (hi < 1f - 1e-5f) result.Add((a + d * hi, b));
            return result;
        }

        // Opacity edits: each renderer's alpha = its own (as built) x the edit. Originals restored on re-apply.
        private static readonly Dictionary<Component, Color> AlphaUndo = new();
        private static void SetAlpha(Transform t, float alpha)
        {
            alpha = Mathf.Clamp01(alpha);
            foreach (var sr in t.GetComponentsInChildren<SpriteRenderer>(true))
            {
                if (!AlphaUndo.ContainsKey(sr)) AlphaUndo[sr] = sr.color;
                var c = AlphaUndo[sr]; sr.color = new Color(c.r, c.g, c.b, c.a * alpha);
                FadeMaterial(sr, alpha);
            }
            foreach (var mb in t.GetComponentsInChildren<MonoBehaviour>(true))
            {
                if (mb == null || !mb.GetType().Name.StartsWith("tk2d") || !mb.GetType().Name.Contains("Sprite")) continue;
                var prop = mb.GetType().GetProperty("color");
                if (prop == null || prop.PropertyType != typeof(Color)) continue;
                if (!AlphaUndo.ContainsKey(mb)) AlphaUndo[mb] = (Color)prop.GetValue(mb, null);
                var c = AlphaUndo[mb]; prop.SetValue(mb, new Color(c.r, c.g, c.b, c.a * alpha), null);
            }
        }

        // Shaders like Sprites/Lit ignore the sprite colour's alpha: also scale the material's _Color alpha, per
        // renderer (property block), so other objects sharing the material stay as they are.
        private static void FadeMaterial(Renderer r, float alpha)
        {
            var m = r.sharedMaterial;
            if (!m || !m.HasProperty("_Color")) return;
            var block = new MaterialPropertyBlock();
            r.GetPropertyBlock(block);
            var c = m.GetColor("_Color");
            if (alpha >= 0.999f) block.Clear(); else block.SetColor("_Color", new Color(c.r, c.g, c.b, c.a * alpha));
            r.SetPropertyBlock(block);
        }

        private static void SetTransform(Transform t, Op e, bool remember = true)
        {
            if (e.alpha is float alpha) SetAlpha(t, alpha);
            if (remember && !Moved.ContainsKey(t)) Moved[t] = (t.position, t.rotation, t.localScale);
            Vector3 p = t.position;
            t.position = new Vector3(e.x ?? p.x, e.y ?? p.y, e.z ?? p.z);
            if (e.rot is float rot) { var a = t.eulerAngles; t.eulerAngles = new Vector3(a.x, a.y, rot); }
            if (e.sx != null || e.sy != null)
            {
                Vector3 lossy = t.lossyScale, parent = t.parent != null ? t.parent.lossyScale : Vector3.one;
                float SafeDiv(float a, float b) => Mathf.Abs(b) < 1e-6f ? a : a / b;
                t.localScale = new Vector3(SafeDiv(e.sx ?? lossy.x, parent.x), SafeDiv(e.sy ?? lossy.y, parent.y), t.localScale.z);
            }
        }

        private static void SetCollider(Collider2D c, float[][] world)
        {
            if (world == null || world.Length == 0) return;
            var t = c.transform;
            Vector2 L(float[] p) => (Vector2)t.InverseTransformPoint(new Vector3(p[0], p[1], t.position.z));
            switch (c)
            {
                case BoxCollider2D b:
                {
                    if (!ColliderUndo.ContainsKey(c)) { var o = b.offset; var s = b.size; ColliderUndo[c] = () => { if (b) { b.offset = o; b.size = s; } }; }
                    var pts = world.Select(L).ToArray();
                    Vector2 min = new(pts.Min(q => q.x), pts.Min(q => q.y)), max = new(pts.Max(q => q.x), pts.Max(q => q.y));
                    b.offset = (min + max) / 2f;
                    b.size = max - min;
                    break;
                }
                case CircleCollider2D ci:
                {
                    if (!ColliderUndo.ContainsKey(c)) { var o = ci.offset; var r = ci.radius; ColliderUndo[c] = () => { if (ci) { ci.offset = o; ci.radius = r; } }; }
                    Vector2 centre = L(world[0]);
                    ci.offset = centre;
                    if (world.Length > 1) ci.radius = Vector2.Distance(centre, L(world[1]));
                    break;
                }
                case PolygonCollider2D pc:
                {
                    if (!ColliderUndo.ContainsKey(c))
                    {
                        var paths = Enumerable.Range(0, pc.pathCount).Select(pc.GetPath).ToArray();
                        ColliderUndo[c] = () => { if (pc) { pc.pathCount = paths.Length; for (int i = 0; i < paths.Length; i++) pc.SetPath(i, paths[i]); } };
                    }
                    pc.pathCount = 1;
                    pc.SetPath(0, world.Select(p => L(p) - pc.offset).ToArray());
                    break;
                }
                case EdgeCollider2D ec:
                {
                    if (!ColliderUndo.ContainsKey(c)) { var pts = ec.points; ColliderUndo[c] = () => { if (ec) ec.points = pts; }; }
                    ec.points = world.Select(p => L(p) - ec.offset).ToArray();
                    break;
                }
            }
        }
    }
}
