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
    //     { "op": "collider",  "path": "@e1", "index": 0, "points": [[39,13.7],[41,13.7],[41,14.3],[39,14.3]] }
    // ] } } }
    //
    // Ops apply in order. Positions are world coordinates of the object's transform; sx/sy are its world
    // (lossy) scale; rot is its z rotation in degrees. Collider points are world coordinates (a box takes
    // the rectangle around them; a circle takes [centre, a point on the rim]). Paths are unique hierarchy
    // paths ("name#k" = k-th sibling of that name); "@id" is a clone made by an earlier op.
    // Applied with layout.json (on entering a room, and live when the file changes with the dev bridge
    // on); every apply first undoes the previous one.
    public static class EditorEdits
    {
        public class FileData { public Dictionary<string, RoomEdits> rooms = new(); }
        public class RoomEdits { public List<Op> edits = new(); }

        public class Op
        {
            public string op, path, from, id, time, summary;
            public float? x, y, z, sx, sy, rot;
            public int index;
            public float[][] points;
        }

        // ---- undo state ----
        private static readonly List<GameObject> Spawned = new();
        private static readonly Dictionary<string, GameObject> ById = new();
        private static readonly Dictionary<Transform, (Vector3 pos, Quaternion rot, Vector3 scale)> Moved = new();
        private static readonly List<GameObject> Deactivated = new();
        private static readonly Dictionary<Collider2D, Action> ColliderUndo = new();

        public static DateTime LastLoadedWrite { get; private set; }

        public static string FilePath => Path.Combine(Path.GetDirectoryName(Layout.FilePath) ?? ".", "editor-edits.json");

        public static bool FileChanged =>
            File.Exists(FilePath) ? File.GetLastWriteTimeUtc(FilePath) != LastLoadedWrite : LastLoadedWrite != default;

        public static GameObject GetSpawned(string id) => id != null && ById.TryGetValue(id, out var go) && go ? go : null;

        public static string Apply(UScene scene, Modding.Loggable log)
        {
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
            if (!data.rooms.TryGetValue(scene.name, out var room) || room?.edits == null || room.edits.Count == 0)
                return "editor: no edits for " + scene.name;

            var problems = new List<string>();
            foreach (var e in room.edits)
            {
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
                            var src = SceneQuery.Find(scene, e.from);
                            if (src == null) { problems.Add($"clone: '{e.from}' not found"); break; }
                            var go = UnityEngine.Object.Instantiate(src, src.transform.parent);
                            go.name = "HHEdit " + e.id;
                            // A copy must not share the original's saved state (broken / opened / collected).
                            foreach (var pbi in go.GetComponentsInChildren<PersistentBoolItem>(true))
                            {
                                pbi.persistentBoolData.id = "HHEdit " + e.id + " " + pbi.name;
                                pbi.persistentBoolData.sceneName = scene.name;
                            }
                            go.SetActive(true);
                            Spawned.Add(go);
                            if (!string.IsNullOrEmpty(e.id)) ById[e.id] = go;
                            SetTransform(go.transform, e, remember: false);
                            break;
                        }
                        case "collider":
                        {
                            var go = SceneQuery.Find(scene, e.path);
                            var cols = go != null ? go.GetComponents<Collider2D>() : new Collider2D[0];
                            if (e.index < 0 || e.index >= cols.Length) { problems.Add($"collider: '{e.path}' #{e.index} not found"); break; }
                            SetCollider(cols[e.index], e.points);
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
            Physics2D.SyncTransforms();
            string report = $"editor: {room.edits.Count} edits" + (problems.Count > 0 ? " | " + string.Join("; ", problems) : "");
            log.Log(report);
            return report;
        }

        public static void Revert()
        {
            foreach (var undo in ColliderUndo.Values) undo();
            foreach (var kv in Moved)
                if (kv.Key) { kv.Key.position = kv.Value.pos; kv.Key.rotation = kv.Value.rot; kv.Key.localScale = kv.Value.scale; }
            foreach (var go in Deactivated) if (go) go.SetActive(true);
            foreach (var go in Spawned) if (go) UnityEngine.Object.Destroy(go);
            ColliderUndo.Clear(); Moved.Clear(); Deactivated.Clear(); Spawned.Clear(); ById.Clear();
        }

        private static void SetTransform(Transform t, Op e, bool remember = true)
        {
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
