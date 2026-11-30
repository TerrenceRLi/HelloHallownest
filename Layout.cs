using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Newtonsoft.Json;
using UnityEngine;
using UScene = UnityEngine.SceneManagement.Scene;

namespace HelloHallownest
{
    // Data-driven room edits, read from layout.json:
    //
    // {
    //   "rooms": {
    //     "Tutorial_01": {
    //       "clone":   [ { "id": "rock1", "from": "_Scenery/rocks_FG_114", "x": 20, "y": 12,
    //                      "z": -0.3, "scale": 1.2, "flip": true, "order": 50, "colliders": false } ],
    //       "hide":    [ "_Scenery/some_sprite" ],          // turn off its renderers (art only)
    //       "disable": [ "_Props/Geo Rock 3" ],              // deactivate the whole object
    //       "move":    [ { "path": "_Props/Chest", "x": 30, "y": 11 } ]
    //     }
    //   }
    // }
    //
    // x/y place the centre of the object's drawn bounds (or its transform if it draws nothing).
    // "from" is a hierarchy path in the current room - including objects this mod created.
    // Applied on entering a room; with the dev bridge on it's re-applied whenever the file changes
    // (each re-apply first undoes the previous one).
    public static class Layout
    {
        public class File { public Dictionary<string, Room> rooms = new(); }

        public class Room
        {
            public List<Clone> clone = new();
            public List<string> hide = new();
            public List<string> disable = new();
            public List<Move> move = new();
            public List<ArtHide> hideAfterEdits = new();
        }

        public class ArtHide
        {
            public string path, from, fromScene, createdAt;
            public float[] carveAt;
        }

        public class Clone
        {
            public string id;
            public string from;
            public float x, y;
            public float? z;
            public float scale = 1f;
            public bool flip;
            public int? order;
            public bool colliders = true;   // false = art only (strip Collider2Ds)
        }

        public class Move
        {
            public string path;
            public float x, y;
            public float? z;
        }

        // ---- state of the last apply, so it can be undone ----
        private static readonly List<GameObject> Spawned = new();
        private static readonly List<Renderer> Hidden = new();
        private static readonly List<GameObject> Disabled = new();
        private static readonly List<(Transform t, Vector3 pos)> Moved = new();
        private static readonly Dictionary<string, GameObject> ById = new();

        public static DateTime LastLoadedWrite { get; private set; }

        public static string FilePath
        {
            get
            {
                string p = HelloHallownest.Settings.LayoutPath;
                if (!string.IsNullOrEmpty(p)) return p;
                return Path.Combine(Path.GetDirectoryName(typeof(Layout).Assembly.Location), "layout.json");
            }
        }

        public static File Load()
        {
            if (!System.IO.File.Exists(FilePath)) return null;
            return JsonConvert.DeserializeObject<File>(System.IO.File.ReadAllText(FilePath));
        }

        public static void Save(File data)
        {
            var settings = new JsonSerializerSettings { NullValueHandling = NullValueHandling.Ignore, Formatting = Formatting.Indented };
            System.IO.File.WriteAllText(FilePath, JsonConvert.SerializeObject(data, settings));
        }

        public static GameObject GetSpawned(string id) => id != null && ById.TryGetValue(id, out var go) && go ? go : null;

        public static bool FileChanged =>
            (System.IO.File.Exists(FilePath) && System.IO.File.GetLastWriteTimeUtc(FilePath) != LastLoadedWrite) || EditorEdits.FileChanged;

        // Undo the previous apply, then apply the current room's entries. Returns a short report.
        public static string Apply(UScene scene, Modding.Loggable log)
        {
            Revert();
            string report = ApplyLayout(scene, log, out var room);
            string editorReport = EditorEdits.Apply(scene, log);
            foreach (var rule in room?.hideAfterEdits ?? Enumerable.Empty<ArtHide>())
            {
                if (string.IsNullOrEmpty(rule?.path)) continue;
                if (rule.carveAt is { Length: 2 } point && !EditorEdits.Carves.Any(r => r.Contains(new Vector2(point[0], point[1]))))
                    continue;
                string fromScene = string.IsNullOrEmpty(rule.fromScene) ? scene.name : rule.fromScene;
                if (rule.path.StartsWith("@") &&
                    !EditorEdits.IsCloneFrom(rule.path.Substring(1), rule.from, fromScene, rule.createdAt)) continue;
                var go = SceneQuery.Find(scene, rule.path);
                if (go != null) HideArt(go);
            }
            string reskinReport = Reskin.Apply(scene, log);
            return report + " | " + editorReport + " | " + reskinReport;
        }

        private static void HideArt(GameObject go)
        {
            foreach (var r in go.GetComponentsInChildren<Renderer>(true).Where(r => r.enabled))
            {
                r.enabled = false;
                Hidden.Add(r);
            }
        }

        private static string ApplyLayout(UScene scene, Modding.Loggable log, out Room room)
        {
            room = null;
            if (!System.IO.File.Exists(FilePath)) return $"no layout file at {FilePath}";

            File data;
            try
            {
                LastLoadedWrite = System.IO.File.GetLastWriteTimeUtc(FilePath);
                data = JsonConvert.DeserializeObject<File>(System.IO.File.ReadAllText(FilePath)) ?? new File();
            }
            catch (Exception e)
            {
                string msg = $"layout.json error: {e.Message}";
                log.LogWarn(msg);
                return msg;
            }

            if (!data.rooms.TryGetValue(scene.name, out room) || room == null) return $"no entries for {scene.name}";

            var problems = new List<string>();
            foreach (var path in room.hide)
            {
                var go = SceneQuery.Find(scene, path);
                if (go == null) { problems.Add($"hide: '{path}' not found"); continue; }
                HideArt(go);
            }
            foreach (var path in room.disable)
            {
                var go = SceneQuery.Find(scene, path);
                if (go == null) { problems.Add($"disable: '{path}' not found"); continue; }
                if (go.activeSelf) { go.SetActive(false); Disabled.Add(go); }
            }
            foreach (var m in room.move)
            {
                var go = SceneQuery.Find(scene, m.path);
                if (go == null) { problems.Add($"move: '{m.path}' not found"); continue; }
                Moved.Add((go.transform, go.transform.position));
                Place(go, m.x, m.y, m.z);
            }
            foreach (var c in room.clone)
            {
                var src = SceneQuery.Find(scene, c.from);
                if (src == null) { problems.Add($"clone: '{c.from}' not found"); continue; }
                var go = CloneObject(src, c);
                Spawned.Add(go);
                if (!string.IsNullOrEmpty(c.id)) ById[c.id] = go;
            }

            string report = $"layout: {room.clone.Count} clone, {room.hide.Count} hide, {room.disable.Count} disable, {room.move.Count} move" +
                            (problems.Count > 0 ? " | " + string.Join("; ", problems) : "");
            log.Log(report);
            return report;
        }

        public static void Revert()
        {
            Reskin.Revert();
            EditorEdits.Revert();
            foreach (var go in Spawned) if (go) UnityEngine.Object.Destroy(go);
            foreach (var r in Hidden) if (r) r.enabled = true;
            foreach (var go in Disabled) if (go) go.SetActive(true);
            foreach (var (t, pos) in Moved) if (t) t.position = pos;
            Spawned.Clear(); Hidden.Clear(); Disabled.Clear(); Moved.Clear(); ById.Clear();
        }

        public static GameObject CloneObject(GameObject src, Clone c)
        {
            var go = UnityEngine.Object.Instantiate(src);
            go.name = "HHLayout " + (c.id ?? src.name);
            go.SetActive(true);
            if (!c.colliders) foreach (var col in go.GetComponentsInChildren<Collider2D>(true)) UnityEngine.Object.Destroy(col);

            var s = src.transform.lossyScale;
            go.transform.localScale = new Vector3((c.flip ? -1 : 1) * s.x * c.scale, s.y * c.scale, s.z);
            if (c.order is int order)
                foreach (var r in go.GetComponentsInChildren<Renderer>(true)) r.sortingOrder = order;
            Place(go, c.x, c.y, c.z);
            return go;
        }

        // Put the centre of the object's drawn bounds (or its transform) at (x, y).
        public static void Place(GameObject go, float x, float y, float? z)
        {
            var t = go.transform;
            float zz = z ?? t.position.z;
            t.position = new Vector3(t.position.x, t.position.y, zz);
            if (SceneQuery.DrawnBounds(go) is Bounds b)
                t.position += new Vector3(x - b.center.x, y - b.center.y, 0);
            else
                t.position = new Vector3(x, y, zz);
        }
    }
}
