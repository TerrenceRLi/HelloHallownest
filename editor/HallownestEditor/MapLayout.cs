using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Windows;

namespace HallownestEditor
{
    // One world map for all exported rooms: each room gets a position (where its (0,0) lies), worked out
    // outwards from Dirtmouth through the transitions. A transition's outer edge touches the outer edge
    // the room it leads to touch edge to edge (the room below starts right under a bottom exit), and
    // across the other axis the two gates' centres line up. The first path that reaches a room decides.
    public static class MapLayout
    {
        public class GateRect
        {
            public string name, target, entry;
            public string path;              // hierarchy path in its room (what a "retarget" op names); null for editor-made gates
            public string madeId;            // editor-made gate: its "gate" op id
            public string baseTarget, baseEntry;   // the game's own destination (before retargets)
            public bool door;                // a door (entered by pressing up): its room is drawn above it
            public bool Edited => madeId != null || target != baseTarget || entry != baseEntry;
            public double x0, y0, x1, y1;
            public double Cx => (x0 + x1) / 2;
            public double Cy => (y0 + y1) / 2;
            public GateRect Copy() => (GateRect)MemberwiseClone();
            public string Side => new[] { "left", "right", "top", "bot" }.FirstOrDefault(s => name.StartsWith(s));
        }

        public class RoomInfo
        {
            public string scene; public double w, h; public List<GateRect> gates = new();
            public RoomInfo Copy() => new() { scene = scene, w = w, h = h, gates = gates.Select(g => g.Copy()).ToList() };
        }

        private static Dictionary<string, Point> positions;
        private static Dictionary<string, Point> pins;   // rooms dragged by hand: fixed positions

        private static string PinsFile => Paths.PinsFile;

        private static Dictionary<string, Point> Pins
        {
            get
            {
                if (pins != null) return pins;
                pins = new Dictionary<string, Point>();
                try
                {
                    if (File.Exists(PinsFile))
                        foreach (var kv in JsonSerializer.Deserialize<Dictionary<string, double[]>>(File.ReadAllText(PinsFile)))
                            pins[kv.Key] = new Point(kv.Value[0], kv.Value[1]);
                }
                catch { }
                return pins;
            }
        }

        private static void SavePins()
        {
            File.WriteAllText(PinsFile, JsonSerializer.Serialize(Pins.ToDictionary(kv => kv.Key, kv => new[] { Math.Round(kv.Value.X, 2), Math.Round(kv.Value.Y, 2) }), Json.Write));
            positions = null;
        }

        // Dragged `scene` by `by` while editing `editing`: both get pinned, so the two rooms' positions
        // relative to each other change by exactly that (rooms placed through `scene` follow it).
        public static void MoveRoom(string scene, string editing, Vector by)
        {
            var pos = Positions;
            if (!pos.ContainsKey(scene)) return;
            if (editing != null && pos.TryGetValue(editing, out var e) && !Pins.ContainsKey(editing)) Pins[editing] = e;
            Pins[scene] = pos[scene] + by;
            SavePins();
        }

        public static void ResetPins()
        {
            Pins.Clear();
            SavePins();
        }

        public static int PinCount => Pins.Count;

        public static void RenamePin(string oldName, string newName)
        {
            if (Pins.TryGetValue(oldName, out var p)) { Pins.Remove(oldName); Pins[newName] = p; SavePins(); }
            ResetCache();
        }
        public static bool IsPinned(string scene) => Pins.ContainsKey(scene);

        // For undo/redo of room moves: a copy of the hand-placed positions, and putting such a copy back.
        public static Dictionary<string, Point> PinsSnapshot() => new(Pins);
        public static void RestorePins(Dictionary<string, Point> snapshot)
        {
            pins = new Dictionary<string, Point>(snapshot);
            SavePins();
        }
        // Places one room by hand (rooms placed through it follow).
        public static void SetPin(string scene, Point at) { Pins[scene] = at; SavePins(); }

        public static void ResetCache() { pins = null; positions = null; baseRooms = null; lastCheck = 0; }
        public static void Invalidate() => lastCheck = 0;   // the edits file or exports changed: check them on the next use
        private static long lastCheck;
        private static Dictionary<string, RoomInfo> rooms, baseRooms;
        private static string fingerprint, baseFingerprint;

        public static Dictionary<string, Point> Positions
        {
            get { Ensure(); return positions; }
        }

        public static RoomInfo Room(string scene) { Ensure(); return rooms.GetValueOrDefault(scene); }
        public static IReadOnlyDictionary<string, RoomInfo> Rooms { get { Ensure(); return rooms; } }

        // exports only (the slow part, cached in map-rooms.json); the edits are laid over it each time they change
        private static string BaseFingerprint() => "v3|" + string.Join("|", Paths.ExportedScenes.Select(s =>
            s + ":" + File.GetLastWriteTimeUtc(Path.Combine(Paths.ExportRoot, s, "scene.json")).Ticks));
        private static string Fingerprint() => BaseFingerprint()
            + "|edits:" + Paths.EditsFile + ":" + (File.Exists(Paths.EditsFile) ? File.GetLastWriteTimeUtc(Paths.EditsFile).Ticks + ":" + new FileInfo(Paths.EditsFile).Length : "0");

        private static string CacheFile => Path.Combine(Paths.ExportRoot, "map-rooms.json");

        private static void Ensure()
        {
            // checking the files means a timestamp per exported room: at most once a second (writes made through this app
            // call Invalidate, so they show at once)
            if (positions != null && rooms != null && Environment.TickCount64 - lastCheck < 1000) return;
            lastCheck = Environment.TickCount64;
            string fp = Fingerprint();
            if (positions != null && rooms != null && fp == fingerprint) return;
            if (fp != fingerprint || rooms == null)
            {
                string bfp = BaseFingerprint();
                if (baseRooms == null || bfp != baseFingerprint) { baseRooms = LoadRooms(bfp); baseFingerprint = bfp; }
                rooms = WithEdits(baseRooms);
            }
            positions = Compute(rooms);
            fingerprint = fp;
        }

        // Room sizes and gates, cached so the big scene files are only read again when they change.
        private static Dictionary<string, RoomInfo> LoadRooms(string fp)
        {
            try
            {
                if (File.Exists(CacheFile))
                {
                    using var doc = JsonDocument.Parse(File.ReadAllText(CacheFile));
                    if (doc.RootElement.GetProperty("fingerprint").GetString() == fp)
                        return JsonSerializer.Deserialize<List<RoomInfo>>(doc.RootElement.GetProperty("rooms").GetRawText(), Json.Read).ToDictionary(r => r.scene);
                }
            }
            catch { }
            var result = new Dictionary<string, RoomInfo>();
            foreach (var scene in Paths.ExportedScenes)
            {
                var data = Neighbors.Load(scene);
                if (data == null) continue;
                var info = new RoomInfo { scene = scene, w = data.sceneSize?[0] ?? 0, h = data.sceneSize?[1] ?? 0 };
                // doors too: some (Dirtmouth's houses) have no destination of their own - their FSM picks it; it's
                // filled in below from the room whose exit leads back to the door
                foreach (var o in data.objects.Where(o => o.gate != null && o.colliders.Count > 0 && (!string.IsNullOrEmpty(o.gate.targetScene) || o.gate.door)))
                {
                    var pts = o.colliders[0].points;
                    info.gates.Add(new GateRect
                    {
                        name = o.name, path = o.path, target = o.gate.targetScene, entry = o.gate.entryPoint, door = o.gate.door,
                        baseTarget = o.gate.targetScene, baseEntry = o.gate.entryPoint,
                        x0 = pts.Min(p => p[0]), y0 = pts.Min(p => p[1]), x1 = pts.Max(p => p[0]), y1 = pts.Max(p => p[1]),
                    });
                }
                result[scene] = info;
            }
            foreach (var info in result.Values)
                foreach (var g in info.gates.Where(g => !string.IsNullOrEmpty(g.target)))
                    if (result.TryGetValue(g.target, out var other) && other.gates.FirstOrDefault(x => x.name == g.entry) is GateRect back && string.IsNullOrEmpty(back.target))
                    { back.target = back.baseTarget = info.scene; back.entry = back.baseEntry = g.name; }
            foreach (var info in result.Values) info.gates.RemoveAll(g => string.IsNullOrEmpty(g.target));
            try { File.WriteAllText(CacheFile, JsonSerializer.Serialize(new { fingerprint = fp, rooms = result.Values.ToList() }, Json.Write)); } catch { }
            return result;
        }

        // The exported rooms with the saved transitions made or rerouted in the editor laid over them
        // (new rooms have only these).
        private static Dictionary<string, RoomInfo> WithEdits(Dictionary<string, RoomInfo> exported)
        {
            var result = exported.ToDictionary(kv => kv.Key, kv => kv.Value.Copy());
            var edits = Document.ReadEdits();
            foreach (var (scene, room) in edits.rooms)
            {
                if (room?.edits == null || !result.TryGetValue(scene, out var info)) continue;
                foreach (var op in room.edits)
                {
                    if (op.op == "gate" && !string.IsNullOrEmpty(op.target))
                        info.gates.Add(new GateRect { name = op.name, madeId = op.id, target = op.target, entry = op.entry,
                            x0 = Math.Min(op.x0 ?? 0, op.x1 ?? 0), y0 = Math.Min(op.y0 ?? 0, op.y1 ?? 0), x1 = Math.Max(op.x0 ?? 0, op.x1 ?? 0), y1 = Math.Max(op.y0 ?? 0, op.y1 ?? 0) });
                    else if (op.op == "retarget" && info.gates.FirstOrDefault(g => g.madeId == null && (g.path == op.path || (g.path == null && g.name == op.path?.Split('/').Last()))) is GateRect g)
                    { g.target = op.target; g.entry = op.entry; }
                }
            }
            return result;
        }

        private static Dictionary<string, Point> Compute(Dictionary<string, RoomInfo> rooms)
        {
            var pos = new Dictionary<string, Point>();
            var inside = new HashSet<string>();   // rooms behind a door (houses) and rooms beyond them: kept apart from others
            // moves a room up until it doesn't overlap a placed room
            Point FreeAbove(Point at, string scene, RoomInfo me)
            {
                bool Taken(Point p) => pos.Any(kv => kv.Key != scene && rooms.TryGetValue(kv.Key, out var r) &&
                    p.X < kv.Value.X + r.w && p.X + me.w > kv.Value.X && p.Y < kv.Value.Y + r.h && p.Y + me.h > kv.Value.Y);
                for (int i = 0; i < 300 && Taken(at); i++) at.Y += 4;
                return at;
            }
            var order = rooms.Keys.OrderBy(k => k == "Town" ? 0 : k == "Tutorial_01" ? 1 : 2).ThenBy(k => k).ToList();
            foreach (var start in order)
            {
                if (pos.ContainsKey(start)) continue;   // another group of rooms not linked to the first: own origin
                pos[start] = Pins.TryGetValue(start, out var pinnedStart) ? pinnedStart : AboveDoorLeadingIn(start) ?? new Point(pos.Count == 0 ? 0 : pos.Values.Max(p => p.X) + 400, 0);
                var queue = new Queue<string>();
                queue.Enqueue(start);
                // a room only linked by its own exit to a door that leads elsewhere (Grimm's tent, Jinn's room)
                Point? AboveDoorLeadingIn(string scene)
                {
                    var me = rooms[scene];
                    foreach (var g in me.gates)
                        if (pos.TryGetValue(g.target, out var tp) && rooms.TryGetValue(g.target, out var tr) && tr.gates.FirstOrDefault(x => x.name == g.entry) is GateRect d && d.door)
                        { inside.Add(scene); return FreeAbove(tp + new Vector(d.Cx - g.Cx, Math.Max(d.y1, 0) + 3), scene, me); }
                    return null;
                }
                while (queue.Count > 0)
                {
                    var s = queue.Dequeue();
                    foreach (var g in rooms[s].gates)
                    {
                        if (pos.ContainsKey(g.target) || !rooms.TryGetValue(g.target, out var dst)) continue;
                        var d = dst.gates.FirstOrDefault(x => x.name == g.entry);
                        if (d == null) continue;
                        if (g.Side == null)
                        {
                            if (!g.door) continue;
                            // a door: the room it opens into goes just above it (higher up if that place is taken)
                            if (Pins.TryGetValue(g.target, out var pin)) pos[g.target] = pin;
                            else
                            {
                                pos[g.target] = FreeAbove(pos[s] + new Vector(g.Cx - d.Cx, Math.Max(g.y1, 0) + 3), g.target, dst);
                                inside.Add(g.target);
                            }
                            queue.Enqueue(g.target);
                            continue;
                        }
                        double cxs = (g.x0 + g.x1) / 2, cys = (g.y0 + g.y1) / 2, cxd = (d.x0 + d.x1) / 2, cyd = (d.y0 + d.y1) / 2;
                        // the next room starts where this room (or its exit, if that sticks out) ends; gates can
                        // sit inside a room (Crossroads_01's top1 is half way down its shaft), so room edges
                        // decide the stacking and only the other axis follows the gates
                        var src = rooms[s];
                        var off = g.Side switch
                        {
                            "right" => new Vector(Math.Max(src.w, g.x1), cys - cyd),
                            "left" => new Vector(Math.Min(0, g.x0) - dst.w, cys - cyd),
                            "bot" => new Vector(cxs - cxd, Math.Min(0, g.y0) - dst.h),
                            _ => new Vector(cxs - cxd, Math.Max(src.h, g.y1)),   // top
                        };
                        if (Pins.TryGetValue(g.target, out var pinned)) pos[g.target] = pinned;
                        else if (inside.Contains(s)) { pos[g.target] = FreeAbove(pos[s] + off, g.target, dst); inside.Add(g.target); }
                        else pos[g.target] = pos[s] + off;
                        queue.Enqueue(g.target);
                    }
                }
            }
            return pos;
        }
    }
}
