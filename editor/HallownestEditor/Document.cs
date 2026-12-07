using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Windows;
using System.Windows.Media;

namespace HallownestEditor
{
    // One room: the exported objects plus the list of edit ops applied on top (in order).
    public class Document
    {
        public SceneFile Scene { get; private set; }
        public List<Node> BaseNodes { get; private set; } = new();
        public List<Node> Nodes { get; private set; } = new();          // base + clones, hierarchy order
        public List<Node> Roots { get; private set; } = new();
        public Dictionary<string, Node> ByPath { get; private set; } = new();
        public List<EditOp> Ops { get; } = new();
        public string SceneName => Scene?.scene;
        public string ExportDir { get; private set; }

        public event Action Changed;

        private record ArtHide(string Path, string From, string FromScene, string CreatedAt, float[] CarveAt);
        private record RoomLayout(List<ArtHide> HideAfterEdits);
        private record LayoutData(Dictionary<string, RoomLayout> Rooms);
        private List<ArtHide> artHides = new();

        // carving
        public HashSet<(int, int)> Solid { get; } = new();                       // solid rock tiles (export)
        public List<Rect> CarveRects { get; } = new();
        public List<EditOp> Features { get; } = new();                           // shades, camera limits, breakables
        public static bool IsBuiltinGroup(string g) => g is "hidden cave" or "secret tunnel";   // King's Pass built-ins (mod: EditorFeatures.BuiltinGroups)
        public static Rect OpRect(EditOp op) => new(new Point(op.x0 ?? 0, op.y0 ?? 0), new Point(op.x1 ?? 0, op.y1 ?? 0));
        public Dictionary<(Node, int), List<Point[]>> CutPieces { get; } = new(); // hitboxes cut by carves
        public List<Point[]> CarveWalls { get; } = new();                       // new walls around carves

        public static Document Load(string scene)
        {
            var dir = Path.Combine(Paths.ExportRoot, scene);
            var file = JsonSerializer.Deserialize<SceneFile>(File.ReadAllText(Path.Combine(dir, "scene.json")), Json.Read);
            if (Paths.OriginalRooms) file.objects = file.objects.Where(n => !Paths.IsModObject(n)).ToList();   // the mod's own objects (platforms, cave, ...)
            var doc = new Document { Scene = file, ExportDir = Paths.ExportRoot };
            int i = 0;
            foreach (var n in file.objects) { n.Order = i++; n.BaseColliders = n.colliders.ToList(); n.ResetState(); }
            doc.BaseNodes = file.objects;
            foreach (var run in file.solid ?? new List<int[]>())
                for (int x = run[1]; x <= run[2]; x++) doc.Solid.Add((x, run[0]));
            doc.LoadOps();
            doc.Rebuild();
            return doc;
        }

        public string ImagePath(Node n)
        {
            if (n.renderer?.image == null) return null;
            // The blurred background screen (BlurPlane) is a snapshot of the original room's background taken at export.
            // In a room reskinned to a style, use the repainted screen editor/assets/generated/<Style>/blur/<room>.png if there is one.
            // the room view draws the installed reskin (reskin.json), so the room's style comes from its rules
            if (IsBlurScreen(n) && SceneName != null && Reskin.File_?.rules?.FirstOrDefault(r => r.style != null && r.AppliesTo(SceneName))?.style is string style)
            {
                string f = BlurScreenFor(style, SceneName);
                if (File.Exists(f)) return f;
            }
            return Path.Combine(ExportDir, n.renderer.image.Replace('/', Path.DirectorySeparatorChar));
        }
        public static bool IsBlurScreen(Node n) => n.name == "BlurPlane" || (n.renderer?.material ?? "").StartsWith("ScreenSpaceBlit");
        public static string BlurScreenFor(string style, string room) =>
            Path.Combine(Path.GetDirectoryName(Library.ImportDir), "generated", style.Replace(" ", ""), "blur", room + ".png");

        // ---------- ops ----------

        private int nextBatch = 1;
        // One entry per user action: ops it added, or ops it removed (with where they were), so undo and
        // redo work the same for adding edits, deleting a clone, "Restore", "Remove selected", ...
        private class HistoryStep
        {
            public List<EditOp> Added = new();
            public List<(int index, EditOp op)> Removed = new();
            public System.Action UndoFn, RedoFn;   // an action outside the room's edits (e.g. moving a room on the map)
        }

        // Puts an action that isn't one of this room's edits (it's already done) into the same undo history.
        public void PushAction(System.Action undoFn, System.Action redoFn)
        {
            undo.Push(new HistoryStep { UndoFn = undoFn, RedoFn = redoFn });
            redo.Clear();
        }
        private readonly Stack<HistoryStep> undo = new();
        private readonly Stack<HistoryStep> redo = new();
        public bool CanUndo => undo.Count > 0 || Ops.Count > 0;
        public bool CanRedo => redo.Count > 0;

        public void LoadOps()
        {
            Ops.Clear();
            redo.Clear();
            artHides = Paths.OriginalRooms ? new() : LoadArtHides();
            var f = ReadEditsFile();
            if (f.rooms.TryGetValue(Scene.scene, out var room) && room?.edits != null)
                foreach (var op in room.edits) { op.Saved = true; op.Batch = nextBatch++; Ops.Add(op); }
            undo.Clear();
        }

        private List<ArtHide> LoadArtHides()
        {
            try
            {
                var layout = JsonSerializer.Deserialize<LayoutData>(File.ReadAllText(Paths.LayoutFile), Json.Read);
                return layout?.Rooms?.GetValueOrDefault(SceneName)?.HideAfterEdits ?? new();
            }
            catch (IOException) { return new(); }
            catch (JsonException) { return new(); }
            catch (UnauthorizedAccessException) { return new(); }
        }

        public void Save()
        {
            var f = ReadEditsFile();
            f.rooms[Scene.scene] = new RoomEdits { edits = Ops.ToList() };
            if (Ops.Count == 0) f.rooms.Remove(Scene.scene);
            string path = Paths.EditsFile;
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            File.WriteAllText(path, JsonSerializer.Serialize(f, Json.Write));
            MapLayout.Invalidate();
            foreach (var op in Ops) op.Saved = true;
            Changed?.Invoke();
        }

        // Adds a (saved) edit to another room's list - for the arrival gate of a new transition.
        public static void AddOpToRoom(string scene, EditOp op)
        {
            var f = ReadEditsFile();
            if (!f.rooms.TryGetValue(scene, out var room) || room == null) f.rooms[scene] = room = new RoomEdits();
            int k = 1;
            while (room.edits.Any(o => o.id == "g" + k)) k++;
            op.id ??= "g" + k;
            op.time = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            op.summary = Summary(op);
            room.edits.Add(op);
            string path = Paths.EditsFile;
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            File.WriteAllText(path, JsonSerializer.Serialize(f, Json.Write));
            MapLayout.Invalidate();
        }

        public static EditsFile ReadEdits() => ReadEditsFile();

        // Renames a new room everywhere its name is used: its entry and edits, transitions in any room leading to
        // it, copies taken from it, its export folder and its map position. A built (real) room's Unity scene carries
        // the old name, so it's marked unbuilt and its old file removed - returns true if it needs building again.
        public static bool RenameCustomRoom(string oldName, string newName)
        {
            var f = ReadEditsFile();
            if (!f.customRooms.TryGetValue(oldName, out var def)) throw new Exception($"{oldName} is not a new room");
            if (!System.Text.RegularExpressions.Regex.IsMatch(newName, "^[A-Za-z0-9_]+$")) throw new Exception("use letters, digits and _ only");
            if (RoomNames.All.Contains(newName)) throw new Exception($"{newName} is already a room");
            bool wasBuilt = def.bundle;
            f.customRooms.Remove(oldName);
            def.bundle = false; def.baked = null;
            f.customRooms[newName] = def;
            if (f.rooms.TryGetValue(oldName, out var r)) { f.rooms.Remove(oldName); f.rooms[newName] = r; }
            foreach (var room in f.rooms.Values)
                foreach (var op in room?.edits ?? new List<EditOp>())
                {
                    if (op.target == oldName) { op.target = newName; op.summary = Summary(op); }
                    if (op.fromScene == oldName) { op.fromScene = newName; op.summary = Summary(op); }
                }
            File.WriteAllText(Paths.EditsFile, JsonSerializer.Serialize(f, Json.Write));
            MapLayout.Invalidate();

            string from = Path.Combine(Paths.ExportRoot, oldName), to = Path.Combine(Paths.ExportRoot, newName);
            if (Directory.Exists(from) && !Directory.Exists(to))
            {
                Directory.Move(from, to);
                string sj = Path.Combine(to, "scene.json");
                if (File.Exists(sj))
                {
                    var scene = JsonSerializer.Deserialize<SceneFile>(File.ReadAllText(sj), Json.Read);
                    scene.scene = newName;
                    File.WriteAllText(sj, JsonSerializer.Serialize(scene, Json.Write));
                }
                File.Delete(Path.Combine(to, "flat.png"));
            }
            // its overview picture goes with it
            try
            {
                string of = Neighbors.FlatPath(oldName), nf = Neighbors.FlatPath(newName);
                if (File.Exists(of)) { if (File.Exists(nf)) File.Delete(nf); File.Move(of, nf); }
            }
            catch { }
            MapLayout.RenamePin(oldName, newName);
            OtherRooms.Remove(oldName);
            if (File.Exists(RealRoomBuilder.RoomFile(oldName))) File.Delete(RealRoomBuilder.RoomFile(oldName));
            return wasBuilt;
        }

        // After Room > Build as real room: the room loads from its Unity file; `baked` copies are packed in it.
        public static void SetRoomBuilt(string name, List<string> baked)
        {
            var f = ReadEditsFile();
            if (!f.customRooms.TryGetValue(name, out var def)) return;
            def.bundle = true;
            def.baked = baked;
            def.builtAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            File.WriteAllText(Paths.EditsFile, JsonSerializer.Serialize(f, Json.Write));
            MapLayout.Invalidate();
        }
        public static bool IsCustomRoom(string scene) => scene != null && ReadEditsFile().customRooms.ContainsKey(scene);

        // A new room: its definition and starting edits (ops per room, including other rooms' transitions
        // rerouted to it) go into the edits file in one write, and an empty "export" is made for it so the
        // editor can open it. A reroute replaces an earlier reroute of the same transition.
        public static void CreateCustomRoom(string name, CustomRoomDef def, List<(string room, EditOp op)> ops)
        {
            var f = ReadEditsFile();
            f.customRooms[name] = def;
            string now = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            foreach (var (room, op) in ops)
            {
                if (!f.rooms.TryGetValue(room, out var r) || r == null) f.rooms[room] = r = new RoomEdits();
                if (op.op == "retarget") r.edits.RemoveAll(o => o.op == "retarget" && o.path == op.path);
                if (op.id == null)
                {
                    string prefix = op.op == "gate" ? "g" : op.op == "solid" ? "r" : "t";
                    int k = 1;
                    while (r.edits.Any(o => o.id == prefix + k)) k++;
                    op.id = prefix + k;
                }
                op.time = now;
                op.summary = Summary(op);
                r.edits.Add(op);
            }
            Directory.CreateDirectory(Path.GetDirectoryName(Paths.EditsFile));
            File.WriteAllText(Paths.EditsFile, JsonSerializer.Serialize(f, Json.Write));
            MapLayout.Invalidate();
            string dir = Path.Combine(Paths.ExportRoot, name);
            Directory.CreateDirectory(dir);
            var scene = new SceneFile { scene = name, exportedAt = now, modVersion = "new room (editor)", sceneSize = new[] { def.width, def.height }, ppu = 64 };
            File.WriteAllText(Path.Combine(dir, "scene.json"), JsonSerializer.Serialize(scene, Json.Write));
        }

        // Empty exports of new rooms that an undo/redo on the world map brought back or took away. Only a folder the
        // editor made for a new room (no objects, nothing but scene.json / flat.png) is ever removed.
        public static void SyncCustomExports(IEnumerable<string> added, IEnumerable<string> removed)
        {
            var defs = ReadEditsFile().customRooms;
            foreach (var name in added)
            {
                if (!defs.TryGetValue(name, out var def)) continue;
                string dir = Path.Combine(Paths.ExportRoot, name);
                if (File.Exists(Path.Combine(dir, "scene.json"))) continue;
                Directory.CreateDirectory(dir);
                var scene = new SceneFile { scene = name, exportedAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), modVersion = "new room (editor)", sceneSize = new[] { def.width, def.height }, ppu = 64 };
                File.WriteAllText(Path.Combine(dir, "scene.json"), JsonSerializer.Serialize(scene, Json.Write));
            }
            foreach (var name in removed)
            {
                string dir = Path.Combine(Paths.ExportRoot, name);
                try
                {
                    if (!File.Exists(Path.Combine(dir, "scene.json"))) continue;
                    var data = JsonSerializer.Deserialize<SceneFile>(File.ReadAllText(Path.Combine(dir, "scene.json")), Json.Read);
                    bool editorMade = data?.modVersion == "new room (editor)" && (data.objects == null || data.objects.Count == 0);
                    bool onlyOurs = Directory.GetFiles(dir).All(f => Path.GetFileName(f) is "scene.json" or "flat.png") && Directory.GetDirectories(dir).Length == 0;
                    if (editorMade && onlyOurs) Directory.Delete(dir, true);
                }
                catch { }
            }
            MapLayout.ResetCache();
        }

        // A room drawn on the world map: rock floor and walls as one shape (a U, 2 thick), open at the top, which
        // can be reshaped with its yellow points.
        public static List<(string room, EditOp op)> DrawnRoomOps(string room, float W, float H)
        {
            var cells = new HashSet<(int x, int y)>();
            int w = (int)Math.Round(W), h = (int)Math.Round(H);
            for (int x = 0; x < w; x++) for (int y = 0; y < h; y++)
                    if (y < 2 || x < 2 || x >= w - 2) cells.Add((x, y));
            var op = new EditOp { op = "solid" };
            RockShapes.SetOutline(op, RockShapes.TraceTiles(cells));
            return new List<(string, EditOp)> { (room, op) };
        }

        // A new room's starting edits: rock on both sides of a 6-wide shaft. "between": transitions at the
        // shaft's top (to Dirtmouth's well) and bottom (to Crossroads_01), and those rooms' transitions
        // rerouted into it. Otherwise a floor at the bottom of the shaft.
        public static List<(string room, EditOp op)> NewRoomOps(string room, float W, float H, bool between)
        {
            float cx = (float)Math.Round(W / 2);
            var ops = new List<(string, EditOp)>
            {
                (room, new EditOp { op = "solid", x0 = 0, y0 = 0, x1 = cx - 3, y1 = H }),
                (room, new EditOp { op = "solid", x0 = cx + 3, y0 = 0, x1 = W, y1 = H }),
            };
            if (between)
            {
                ops.Add((room, new EditOp { op = "gate", name = "top1", target = "Town", entry = "bot1", x0 = cx - 3, y0 = H - 0.5f, x1 = cx + 3, y1 = H }));
                ops.Add((room, new EditOp { op = "gate", name = "bot1", target = "Crossroads_01", entry = "top1", x0 = cx - 3, y0 = 0, x1 = cx + 3, y1 = 0.5f }));
                ops.Add(("Town", new EditOp { op = "retarget", path = "_Transition Gates/bot1", target = room, entry = "top1" }));
                ops.Add(("Crossroads_01", new EditOp { op = "retarget", path = "_Transition Gates/top1", target = room, entry = "bot1" }));
                ops.Add(("Crossroads_01", new EditOp { op = "retarget", path = "_Transition Gates/top2", target = room, entry = "bot1" }));
                // zig-zag ledges every 4 units, a 1-unit gap in the middle: drop straight through from the top,
                // climb up from Crossroads_01 below
                // the first level on both sides: arriving from below, the Knight hops out to one side
                ops.Add((room, new EditOp { op = "solid", x0 = cx - 3, y0 = 1, x1 = cx - 0.5f, y1 = 1.5f }));
                ops.Add((room, new EditOp { op = "solid", x0 = cx + 0.5f, y0 = 1, x1 = cx + 3, y1 = 1.5f }));
                bool left = true;
                for (float y = 5; y <= H - 4; y += 4, left = !left)
                    ops.Add((room, left ? new EditOp { op = "solid", x0 = cx - 3, y0 = y, x1 = cx - 0.5f, y1 = y + 0.5f }
                                        : new EditOp { op = "solid", x0 = cx + 0.5f, y0 = y, x1 = cx + 3, y1 = y + 0.5f }));
            }
            else ops.Add((room, new EditOp { op = "solid", x0 = cx - 3, y0 = 0, x1 = cx + 3, y1 = 2 }));
            return ops;
        }

        private static EditsFile ReadEditsFile()
        {
            try
            {
                if (File.Exists(Paths.EditsFile))
                    return JsonSerializer.Deserialize<EditsFile>(File.ReadAllText(Paths.EditsFile), Json.Read) ?? new EditsFile();
            }
            catch { }
            return new EditsFile();
        }

        public void AddOp(EditOp op, string kind = null) => AddOps(new List<EditOp> { op }, kind ?? op.op);

        // One user action (a drag of a group, a nudge, deleting several objects, ...): its ops are undone
        // and redone together. Consecutive arrow-key nudges of the same objects merge into one action.
        public void AddOps(List<EditOp> ops, string kind)
        {
            if (ops.Count == 0) return;
            string now = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            var last = Ops.LastOrDefault();
            if (kind == "nudge" && last != null && !last.Saved && last.Kind == "nudge")
            {
                var prev = Ops.Where(o => o.Batch == last.Batch).ToList();
                if (prev.Select(o => o.path).OrderBy(x => x).SequenceEqual(ops.Select(o => o.path).OrderBy(x => x)))
                {
                    foreach (var op in ops)
                    {
                        var p = prev.First(o => o.path == op.path);
                        p.x = op.x ?? p.x; p.y = op.y ?? p.y;
                        p.time = now;
                        p.summary = Summary(p) + Group(prev.Count);
                    }
                    redo.Clear();
                    Rebuild();
                    return;
                }
            }
            int batch = nextBatch++;
            foreach (var op in ops)
            {
                op.time = now;
                op.Batch = batch;
                op.Kind = kind;
                op.summary = Summary(op) + Group(ops.Count);
                Ops.Add(op);
            }
            undo.Push(new HistoryStep { Added = ops.ToList() });
            redo.Clear();
            Rebuild();
        }

        // Replace one op with another as one undo step (editing a shade, camera limit or breakable).
        public void ReplaceOp(EditOp old, EditOp neu)
        {
            int i = Ops.IndexOf(old);
            if (i < 0) return;
            neu.time = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            neu.Batch = nextBatch++;
            neu.Kind = neu.op;
            neu.summary = Summary(neu);
            Ops.RemoveAt(i);
            Ops.Insert(i, neu);
            // undo puts the old one back at its place; redo removes it again and puts the new one there
            undo.Push(new HistoryStep { Added = new List<EditOp> { neu }, Removed = new List<(int, EditOp)> { (i, old) } });
            redo.Clear();
            Rebuild();
        }

        // Several entries become one (rock merged with the rocks it was drawn next to): one undo step.
        public void ReplaceOps(List<EditOp> olds, EditOp neu)
        {
            var removed = olds.Distinct().Select(o => (Ops.IndexOf(o), o)).Where(x => x.Item1 >= 0).OrderBy(x => x.Item1).ToList();
            if (removed.Count == 0) { AddOp(neu); return; }
            neu.time = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            neu.Batch = nextBatch++;
            neu.Kind = neu.op;
            neu.summary = Summary(neu);
            foreach (var (_, o) in removed) Ops.Remove(o);
            Ops.Insert(Math.Min(removed[0].Item1, Ops.Count), neu);
            undo.Push(new HistoryStep { Added = new List<EditOp> { neu }, Removed = removed.Select(x => (x.Item1, x.o)).ToList() });
            redo.Clear();
            Rebuild();
        }

        public string NewFeatureId(string prefix)
        {
            int k = 1;
            while (Ops.Any(o => o.id == prefix + k)) k++;
            return prefix + k;
        }

        private static string Group(int n) => n > 1 ? $"  · group of {n}" : "";

        public void Undo()
        {
            HistoryStep act;
            if (undo.Count > 0) act = undo.Pop();
            else
            {
                // edits loaded from the file (an earlier session): take them back one action at a time
                if (Ops.Count == 0) return;
                int b = Ops[Ops.Count - 1].Batch;
                act = new HistoryStep { Added = Ops.Where(o => o.Batch == b).ToList() };
            }
            Revert(act);
            redo.Push(act);
            Rebuild();
        }

        public void Redo()
        {
            if (redo.Count == 0) return;
            var act = redo.Pop();
            Apply(act);
            undo.Push(act);
            Rebuild();
        }

        // Undo an action: remove what it added, put back what it removed (at the same places).
        private void Revert(HistoryStep act)
        {
            if (act.UndoFn != null) { act.UndoFn(); return; }
            foreach (var op in act.Added) Ops.Remove(op);
            foreach (var (index, op) in act.Removed.OrderBy(r => r.index)) Ops.Insert(Math.Min(index, Ops.Count), op);
        }

        private void Apply(HistoryStep act)
        {
            if (act.RedoFn != null) { act.RedoFn(); return; }
            // a replaced entry (edited item) goes back where the old one was, not to the end
            int at = act.Removed.Count == 1 && act.Added.Count == 1 ? Ops.IndexOf(act.Removed[0].op) : -1;
            foreach (var (_, op) in act.Removed) Ops.Remove(op);
            if (at >= 0 && !Ops.Contains(act.Added[0])) { Ops.Insert(Math.Min(at, Ops.Count), act.Added[0]); return; }
            Ops.AddRange(act.Added.Where(o => !Ops.Contains(o)));
        }

        public void RemoveOps(IEnumerable<EditOp> ops)
        {
            var act = new HistoryStep { Removed = ops.Distinct().Select(op => (Ops.IndexOf(op), op)).Where(x => x.Item1 >= 0).OrderBy(x => x.Item1).ToList() };
            if (act.Removed.Count == 0) return;
            foreach (var (_, op) in act.Removed) Ops.Remove(op);
            undo.Push(act);
            redo.Clear();
            Rebuild();
        }

        public void ClearOps() => RemoveOps(Ops.ToList());

        // A copy of a copy is applied after its source copy even if the list has it earlier (same rule as the mod's
        // EditorEdits.SourcesFirst).
        public static List<EditOp> SourcesFirst(List<EditOp> ops)
        {
            var list = ops.ToList();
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

        public static string Summary(EditOp op)
        {
            string F(float? v) => v?.ToString("0.##", CultureInfo.InvariantCulture);
            switch (op.op)
            {
                case "transform":
                    var parts = new List<string>();
                    if (op.x != null || op.y != null) parts.Add($"to ({F(op.x)}, {F(op.y)})");
                    if (op.z != null) parts.Add($"z {F(op.z)}");
                    if (op.sx != null || op.sy != null) parts.Add($"scale ({F(op.sx)}, {F(op.sy)})");
                    if (op.rot != null) parts.Add($"rotation {F(op.rot)}°");
                    if (op.alpha != null) parts.Add($"opacity {Math.Round(op.alpha.Value * 100)}%");
                    return "moved " + string.Join(", ", parts);
                case "delete": return "deleted";
                case "clone": return string.IsNullOrEmpty(op.fromScene) ? $"cloned as @{op.id} at ({F(op.x)}, {F(op.y)})" : $"copied from {op.fromScene} as @{op.id} at ({F(op.x)}, {F(op.y)})";
                case "split": return $"hitbox #{op.index} split at point {op.at}";
                case "carve": return $"tunnel carved {F(op.x1 - op.x0)} x {F(op.y1 - op.y0)}";
                case "shade": return $"shade '{op.group}' {F(op.x1 - op.x0)} x {F(op.y1 - op.y0)}" + (op.level != null ? $", darkness {op.level}" : "");
                case "retarget": return $"now leads to {op.target} : {op.entry}";
                case "solid": return op.points != null && op.points.Length >= 3 ? $"rock shape, {op.points.Length} points, {F(op.x1 - op.x0)} x {F(op.y1 - op.y0)}" : $"rock {F(op.x1 - op.x0)} x {F(op.y1 - op.y0)}";
                case "darkness": return $"darkness {op.level ?? 1} area {F(op.x1 - op.x0)} x {F(op.y1 - op.y0)}";
                case "camera": return $"camera limit {F(op.x1 - op.x0)} x {F(op.y1 - op.y0)}" + (string.IsNullOrEmpty(op.group) ? "" : $" while shade '{op.group}' is open");
                case "breakable": return $"breakable {op.kind ?? "wall"} {F(op.x1 - op.x0)} x {F(op.y1 - op.y0)}" + (op.kind == "floor" ? "" : $", faces {op.facing ?? "right"}, {op.sides ?? "single"}-sided") + (string.IsNullOrEmpty(op.group) ? "" : $", art only inside '{op.group}'");
                case "gate": return $"transition '{op.name}' to {op.target} : {op.entry}";
                case "collider": return op.shape == "polygon" ? $"hitbox #{op.index} converted to polygon" : $"hitbox #{op.index} edited ({op.points?.Length ?? 0} points)";
                default: return op.op;
            }
        }

        public string NewCloneId(IEnumerable<string> alsoTaken = null)
        {
            var taken = new HashSet<string>(Ops.Where(o => o.op == "clone").Select(o => o.id).Concat(alsoTaken ?? Enumerable.Empty<string>()));
            int k = 1;
            while (taken.Contains("e" + k)) k++;
            return "e" + k;
        }

        // ---------- rebuilding the edited room from the export + ops ----------

        public void Rebuild()
        {
            Nodes = BaseNodes.ToList();
            foreach (var n in Nodes) { n.ResetState(); n.Children.Clear(); n.Parent = null; }
            Index();
            CarveRects.Clear();
            Features.Clear();
            foreach (var op in SourcesFirst(Ops))
            {
                op.Problem = null;
                try { ApplyOp(op); }
                catch (Exception e) { op.Problem = e.Message; }
            }
            ApplyArtHides();
            ComputeCarves();
            Changed?.Invoke();
        }

        private void ApplyArtHides()
        {
            string SourceScene(string scene) => string.IsNullOrEmpty(scene) ? SceneName : scene;
            foreach (var rule in artHides)
            {
                if (rule == null || Find(rule.Path) is not Node root) continue;
                if (rule.CarveAt is { Length: 2 } point && !IsCarved(new Point(point[0], point[1]))) continue;
                if (rule.Path.StartsWith("@"))
                {
                    var clone = Ops.LastOrDefault(op => op.op == "clone" && op.id == root.CloneId);
                    if (clone == null || clone.from != rule.From || SourceScene(clone.fromScene) != SourceScene(rule.FromScene) ||
                        (rule.CreatedAt != null && clone.time != rule.CreatedAt))
                        continue;
                }
                foreach (var node in Subtree(root)) node.ArtHiddenByLayout = true;
            }
        }

        private void Index()
        {
            ByPath = new Dictionary<string, Node>();
            foreach (var n in Nodes) ByPath[n.path] = n;
            Roots = new List<Node>();
            foreach (var n in Nodes)
            {
                n.Children.Clear();
                n.Parent = null;
            }
            foreach (var n in Nodes)
            {
                if (n.parent != null && ByPath.TryGetValue(n.parent, out var p)) { n.Parent = p; p.Children.Add(n); }
                else Roots.Add(n);
            }
        }

        public Node Find(string path) => path != null && ByPath.TryGetValue(path, out var n) ? n : null;

        private void ApplyOp(EditOp op)
        {
            switch (op.op)
            {
                case "transform":
                {
                    var n = Find(op.path) ?? throw new Exception("object not found");
                    SetTransform(n, op);
                    break;
                }
                case "delete":
                {
                    var n = Find(op.path) ?? throw new Exception("object not found");
                    n.Deleted = true;
                    break;
                }
                case "clone":
                {
                    bool other = !string.IsNullOrEmpty(op.fromScene) && op.fromScene != SceneName;
                    var src = (other ? OtherRoom(op.fromScene)?.GetValueOrDefault(op.from) : Find(op.from))
                              ?? throw new Exception(other ? $"not found in {op.fromScene} (exported?)" : "source not found");
                    string rootPath = "@" + op.id;
                    var copies = new List<Node>();
                    foreach (var s in Subtree(src))
                    {
                        var c = s.CloneAs(rootPath + s.path.Substring(src.path.Length), op.id);
                        c.parent = s == src ? (other ? null : src.parent) : rootPath + s.parent.Substring(src.path.Length);
                        if (other) { c.ResetState(); c.Order = int.MaxValue - 1; }
                        if (s == src) { c.name = "HHEdit " + op.id; c.activeSelf = true; }
                        copies.Add(c);
                    }
                    int at = other ? Nodes.Count : Nodes.IndexOf(Subtree(src).Last()) + 1;
                    Nodes.InsertRange(at, copies);
                    foreach (var c in copies) { ByPath[c.path] = c; c.Children = new List<Node>(); }
                    foreach (var c in copies)
                    {
                        var p = Find(c.parent);
                        c.Parent = p;
                        if (p != null) p.Children.Add(c); else Roots.Add(c);
                    }
                    SetTransform(copies[0], op);
                    break;
                }
                case "collider":
                {
                    var n = Find(op.path) ?? throw new Exception("object not found");
                    if (op.index < 0 || op.index >= n.colliders.Count) throw new Exception("no such hitbox");
                    if (op.shape == "polygon")
                    {
                        if (n.ColliderKind(op.index) != "BoxCollider2D") throw new Exception("only box hitboxes can be converted");
                        n.ColliderShape[op.index] = "PolygonCollider2D";
                    }
                    var inv = n.Delta; inv.Invert();
                    n.ColliderOverride[op.index] = op.points.Select(p => inv.Transform(new Point(p[0], p[1]))).ToArray();
                    break;
                }
                case "split":
                {
                    var n = Find(op.path) ?? throw new Exception("object not found");
                    if (op.index < 0 || op.index >= n.colliders.Count) throw new Exception("no such hitbox");
                    if (n.ColliderKind(op.index) != "EdgeCollider2D") throw new Exception("only line hitboxes can be split");
                    var pts = n.ColliderPoints(op.index);
                    if (op.at <= 0 || op.at >= pts.Length - 1) throw new Exception("can't split at an end");
                    var inv = n.Delta; inv.Invert();
                    var c = n.colliders[op.index];
                    n.ColliderOverride[op.index] = pts.Take(op.at + 1).Select(inv.Transform).ToArray();
                    n.colliders.Add(new Col
                    {
                        index = n.colliders.Count, kind = "EdgeCollider2D", layer = c.layer, trigger = c.trigger, enabled = c.enabled, closed = false,
                        points = pts.Skip(op.at).Select(inv.Transform).Select(p => new[] { (float)p.X, (float)p.Y }).ToArray(),
                    });
                    break;
                }
                case "retarget":
                {
                    var g = Find(op.path) ?? throw new Exception("transition not found");
                    if (g.gate == null) throw new Exception("not a transition");
                    g.gate = new GateInfo { targetScene = op.target, entryPoint = op.entry, door = g.gate.door };
                    break;
                }
                case "shade":
                case "camera":
                case "breakable":
                case "darkness":
                case "solid":
                    if (OpRect(op).Width <= 0 || OpRect(op).Height <= 0) throw new Exception("empty rectangle");
                    if (op.points != null && op.points.Length < 3) throw new Exception("an outline needs at least 3 points");
                    Features.Add(op);
                    break;
                case "carve":
                    CarveRects.Add(new Rect(new Point(op.x0 ?? 0, op.y0 ?? 0), new Point(op.x1 ?? 0, op.y1 ?? 0)));
                    break;
                case "gate":
                {
                    var r = new Rect(new Point(op.x0 ?? 0, op.y0 ?? 0), new Point(op.x1 ?? 0, op.y1 ?? 0));
                    var g = new Node
                    {
                        path = "@" + op.id, name = op.name, layer = "TransitionGates", active = true, activeSelf = true,
                        pos = new[] { (float)(r.X + r.Width / 2), (float)(r.Y + r.Height / 2), 0f }, scale = new[] { 1f, 1f }, localScale = new[] { 1f, 1f },
                        components = new List<string> { "TransitionPoint", "BoxCollider2D" }, tags = new List<string> { "transition", "trigger", "modded" },
                        gate = new GateInfo { targetScene = op.target, entryPoint = op.entry },
                        colliders = new List<Col> { new() { kind = "BoxCollider2D", layer = "TransitionGates", trigger = true, enabled = true, closed = true,
                            points = new[] { new[] { (float)r.Left, (float)r.Top }, new[] { (float)r.Right, (float)r.Top }, new[] { (float)r.Right, (float)r.Bottom }, new[] { (float)r.Left, (float)r.Bottom } } } },
                        CloneId = op.id, Order = int.MaxValue,
                    };
                    g.BaseColliders = g.colliders.ToList();
                    g.ResetState();
                    Nodes.Add(g); ByPath[g.path] = g; Roots.Add(g);
                    break;
                }
                default:
                    throw new Exception("unknown op " + op.op);
            }
        }

        // ---------- carving (same rules as the mod's EditorEdits.ApplyCarves) ----------

        private void ComputeCarves()
        {
            CutPieces.Clear();
            CarveWalls.Clear();
            if (CarveRects.Count == 0) return;
            bool In(Point p) => CarveRects.Any(r => p.X > r.Left && p.X < r.Right && p.Y > r.Top && p.Y < r.Bottom);

            foreach (var n in Nodes)
            {
                if (n.Deleted || !n.IsVisibleInGame) continue;
                for (int i = 0; i < n.colliders.Count; i++)
                {
                    var pieces = ClipCollider(n, i);
                    if (pieces != null) CutPieces[(n, i)] = pieces;
                }
            }

            var carved = new HashSet<(int, int)>();
            foreach (var r in CarveRects)
                for (int x = (int)Math.Floor(r.Left); x < (int)Math.Ceiling(r.Right); x++)
                    for (int y = (int)Math.Floor(r.Top); y < (int)Math.Ceiling(r.Bottom); y++)
                        if (In(new Point(x + 0.5, y + 0.5))) carved.Add((x, y));
            bool Rock((int, int) c) => Solid.Contains(c) && !carved.Contains(c);
            var horiz = new HashSet<(int y, int x)>(); var vert = new HashSet<(int x, int y)>();
            foreach (var (x, y) in carved)
            {
                if (Rock((x, y + 1))) horiz.Add((y + 1, x));
                if (Rock((x, y - 1))) horiz.Add((y, x));
                if (Rock((x - 1, y))) vert.Add((x, y));
                if (Rock((x + 1, y))) vert.Add((x + 1, y));
            }
            foreach (var g in horiz.GroupBy(h => h.y))
                foreach (var (a, b) in Runs(g.Select(h => h.x))) CarveWalls.Add(new[] { new Point(a, g.Key), new Point(b + 1, g.Key) });
            foreach (var g in vert.GroupBy(v => v.x))
                foreach (var (a, b) in Runs(g.Select(v => v.y))) CarveWalls.Add(new[] { new Point(g.Key, a), new Point(g.Key, b + 1) });
        }

        // The same cut is used during a rotation preview and when the edit is committed.
        internal List<Point[]> ClipCollider(Node n, int i, Point[] points = null)
        {
            var c = n.colliders[i];
            if (CarveRects.Count == 0 || c.trigger || !c.enabled || c.layer != "Terrain" ||
                n.ColliderKind(i) is not ("EdgeCollider2D" or "PolygonCollider2D")) return null;

            points ??= n.ColliderPoints(i);
            var chains = new List<List<Point>>();
            bool touched = false;
            int segments = n.ColliderClosed(i) ? points.Length : points.Length - 1;
            for (int k = 0; k < segments; k++)
            {
                var start = points[k];
                var end = points[(k + 1) % points.Length];
                var pieces = new List<(Point, Point)> { (start, end) };
                foreach (var r in CarveRects) pieces = pieces.SelectMany(p => Cut(p.Item1, p.Item2, r)).ToList();
                if (pieces.Count != 1 || pieces[0].Item1 != start || pieces[0].Item2 != end) touched = true;
                foreach (var (a, b) in pieces)
                {
                    var last = chains.LastOrDefault();
                    if (last != null && (last[^1] - a).LengthSquared < 1e-8) last.Add(b);
                    else chains.Add(new List<Point> { a, b });
                }
            }
            return touched ? chains.Where(ch => ch.Count >= 2).Select(ch => ch.ToArray()).ToList() : null;
        }

        public bool IsCarved(Point p) => CarveRects.Any(r => p.X > r.Left && p.X < r.Right && p.Y > r.Top && p.Y < r.Bottom);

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

        private static List<(Point, Point)> Cut(Point a, Point b, Rect r)
        {
            double lo = 0, hi = 1;
            Vector d = b - a;
            bool Clip(double p, double q)
            {
                if (Math.Abs(p) < 1e-9) return q >= -1e-5;
                double t = q / p;
                if (p < 0) { if (t > hi) return false; if (t > lo) lo = t; }
                else { if (t < lo) return false; if (t < hi) hi = t; }
                return true;
            }
            bool inside = Clip(-d.X, a.X - r.Left) && Clip(d.X, r.Right - a.X) && Clip(-d.Y, a.Y - r.Top) && Clip(d.Y, r.Bottom - a.Y);
            if (!inside || hi - lo < 1e-5) return new List<(Point, Point)> { (a, b) };
            var result = new List<(Point, Point)>();
            if (lo > 1e-5) result.Add((a, a + d * lo));
            if (hi < 1 - 1e-5) result.Add((a + d * hi, b));
            return result;
        }

        // Other rooms' objects (for copies), loaded once per app run.
        private static readonly Dictionary<string, Dictionary<string, Node>> OtherRooms = new();

        public static Dictionary<string, Node> OtherRoom(string scene)
        {
            if (OtherRooms.TryGetValue(scene, out var map)) return map;
            var data = Neighbors.Load(scene);
            if (data == null) return null;
            map = new Dictionary<string, Node>();
            int i = 0;
            foreach (var n in data.objects) { n.Order = i++; n.BaseColliders = n.colliders.ToList(); n.ResetState(); map[n.path] = n; }
            foreach (var n in data.objects)
                if (n.parent != null && map.TryGetValue(n.parent, out var p)) { n.Parent = p; p.Children.Add(n); }
            return OtherRooms[scene] = map;
        }

        public IEnumerable<Node> Subtree(Node n)
        {
            yield return n;
            foreach (var c in n.Children) foreach (var d in Subtree(c)) yield return d;
        }

        public static Matrix TRS(Point pos, double rot, double sx, double sy)
        {
            var m = Matrix.Identity;
            m.Scale(sx == 0 ? 1e-4 : sx, sy == 0 ? 1e-4 : sy);
            m.Rotate(rot);
            m.Translate(pos.X, pos.Y);
            return m;
        }

        // Move/rotate/scale an object (and everything under it, like Unity does).
        public void SetTransform(Node n, EditOp op)
        {
            var cur = TRS(n.EffPos, n.EffRot, n.EffSx, n.EffSy);
            var newPos = new Point(op.x ?? n.EffPos.X, op.y ?? n.EffPos.Y);
            double newRot = op.rot ?? n.EffRot, newSx = op.sx ?? n.EffSx, newSy = op.sy ?? n.EffSy;
            var target = TRS(newPos, newRot, newSx, newSy);
            var inv = cur; inv.Invert();
            var d = inv * target;   // row vectors: undo current, apply target
            double dRot = newRot - n.EffRot;
            double kx = Math.Abs(n.EffSx) > 1e-6 ? newSx / n.EffSx : 1, ky = Math.Abs(n.EffSy) > 1e-6 ? newSy / n.EffSy : 1;
            double dz = (op.z ?? n.EffZ) - n.EffZ;
            foreach (var m in Subtree(n))
            {
                if (op.alpha != null) m.EffAlpha = Math.Clamp(op.alpha.Value, 0, 1);
                m.Delta = m.Delta * d;
                m.EffZ += dz;
                if (m == n) { m.EffPos = newPos; m.EffRot = newRot; m.EffSx = newSx; m.EffSy = newSy; }
                else { m.EffPos = d.Transform(m.EffPos); m.EffRot += dRot; m.EffSx *= kx; m.EffSy *= ky; }
            }
        }

        // ---------- draw order ----------

        public List<Node> DrawOrder() => Nodes
            .Where(n => n.renderer?.image != null && !n.ArtHiddenByLayout)
            .OrderByDescending(n => Math.Round(n.renderer.z + (n.EffZ - n.pos[2]), 3))
            .ThenBy(n => n.renderer.sortingOrder)
            .ThenBy(n => n.Order)
            .ToList();
    }
}
