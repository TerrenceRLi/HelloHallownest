using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Windows;

namespace HallownestEditor
{
    // Changes made on the world map (all rooms at once): where transitions lead, and where rooms sit on the map.
    // They are written straight to the edits file / map positions (no "Save" step), and each one can be undone:
    // a step keeps both files as they were before and after it.
    public static class WorldEdits
    {
        private record Snap(string Edits, Dictionary<string, Point> Pins);
        private record Step(string Label, Snap Before, Snap After);
        private static readonly Stack<Step> undo = new(), redo = new();

        public static bool CanUndo => undo.Count > 0;
        public static bool CanRedo => redo.Count > 0;

        private static Snap Capture() => new(File.Exists(Paths.EditsFile) ? File.ReadAllText(Paths.EditsFile) : null, MapLayout.PinsSnapshot());

        private static bool Same(Snap a, Snap b) =>
            a.Edits == b.Edits && a.Pins.Count == b.Pins.Count && a.Pins.All(kv => b.Pins.TryGetValue(kv.Key, out var p) && (p - kv.Value).Length < 1e-6);

        private static void Restore(Snap s)
        {
            var had = Document.ReadEdits().customRooms.Keys.ToList();
            if (s.Edits == null) { if (File.Exists(Paths.EditsFile)) File.Delete(Paths.EditsFile); }
            else File.WriteAllText(Paths.EditsFile, s.Edits);
            MapLayout.Invalidate();
            MapLayout.RestorePins(s.Pins);
            // a room created (or undone) by this step: its empty export comes and goes with it
            var has = Document.ReadEdits().customRooms.Keys.ToList();
            Document.SyncCustomExports(added: has.Except(had), removed: had.Except(has));
        }

        // A new room drawn on the map: `at` = where its bottom-left corner goes on the map.
        public static string CreateRoom(string name, CustomRoomDef def, List<(string room, EditOp op)> ops, Point at) =>
            Do($"new room {name} ({def.width} x {def.height})", () =>
            {
                Document.CreateCustomRoom(name, def, ops);
                MapLayout.ResetCache();
                MapLayout.SetPin(name, at);
            });

        private static string Do(string label, Action change)
        {
            var before = Capture();
            change();
            var after = Capture();
            if (Same(before, after)) return "Nothing changed.";
            undo.Push(new Step(label, before, after));
            redo.Clear();
            return label;
        }

        // Undo/redo only when nothing else changed the files since (e.g. saving a room in the room view):
        // putting an old copy back would throw those changes away.
        public static string Undo()
        {
            if (undo.Count == 0) return "Nothing to undo on the world map.";
            var s = undo.Peek();
            if (!Same(Capture(), s.After)) { undo.Clear(); redo.Clear(); return "Can't undo: the edits changed outside the world map since (history cleared)."; }
            undo.Pop();
            Restore(s.Before);
            redo.Push(s);
            return "Undone: " + s.Label;
        }

        public static string Redo()
        {
            if (redo.Count == 0) return "Nothing to redo on the world map.";
            var s = redo.Peek();
            if (!Same(Capture(), s.Before)) { undo.Clear(); redo.Clear(); return "Can't redo: the edits changed outside the world map since (history cleared)."; }
            redo.Pop();
            Restore(s.After);
            undo.Push(s);
            return "Redone: " + s.Label;
        }

        // ---------- rooms ----------

        public static string MoveRoom(string scene, Point to) =>
            Do($"moved {scene} on the map", () => MapLayout.SetPin(scene, new Point(Math.Round(to.X, 2), Math.Round(to.Y, 2))));

        // ---------- transitions ----------

        // Gate `a` (in sceneA) leads to gate `b` (in sceneB); with bothWays, b leads back to a too.
        public static string Connect(string sceneA, MapLayout.GateRect a, string sceneB, MapLayout.GateRect b, bool bothWays)
        {
            string label = bothWays ? $"connected {sceneA}:{a.name} ⇄ {sceneB}:{b.name}" : $"{sceneA}:{a.name} → {sceneB}:{b.name} (one way)";
            return Do(label, () =>
            {
                var f = Document.ReadEdits();
                SetDestination(f, sceneA, a, sceneB, b.name);
                if (bothWays) SetDestination(f, sceneB, b, sceneA, a.name);
                Write(f);
            });
        }

        public static string SetOne(string scene, MapLayout.GateRect g, string target, string entry) =>
            Do($"{scene}:{g.name} → {target}:{entry}", () =>
            {
                var f = Document.ReadEdits();
                SetDestination(f, scene, g, target, entry);
                Write(f);
            });

        // Back to where the game's own transition led (removes the reroute).
        public static string ResetToGame(string scene, MapLayout.GateRect g) =>
            g.madeId != null ? "This transition was made in the editor - it has no game destination to go back to."
                             : SetOne(scene, g, g.baseTarget, g.baseEntry).Replace("→", "back to");

        private static void Write(EditsFile f)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(Paths.EditsFile)));
            File.WriteAllText(Paths.EditsFile, JsonSerializer.Serialize(f, Json.Write));
            MapLayout.Invalidate();
        }

        private static EditOp Clone(EditOp op) => JsonSerializer.Deserialize<EditOp>(JsonSerializer.Serialize(op, Json.Write), Json.Read);

        // The same ops the room view makes: an editor-made gate's own entry is changed; a game transition gets a
        // "retarget" (replacing an earlier one), and none at all when it's back to its own destination.
        internal static void SetDestination(EditsFile f, string scene, MapLayout.GateRect g, string target, string entry)
        {
            if (!f.rooms.TryGetValue(scene, out var room) || room == null) f.rooms[scene] = room = new RoomEdits();
            room.edits ??= new List<EditOp>();
            string now = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            if (g.madeId != null)
            {
                int i = room.edits.FindIndex(o => o.op == "gate" && o.id == g.madeId);
                if (i < 0) return;
                var c = Clone(room.edits[i]);
                c.target = target; c.entry = entry; c.time = now; c.summary = Document.Summary(c);
                room.edits[i] = c;
                return;
            }
            int k = room.edits.FindIndex(o => o.op == "retarget" && o.path == g.path);
            if (target == g.baseTarget && entry == g.baseEntry)
            {
                if (k >= 0) room.edits.RemoveAt(k);
            }
            else if (k >= 0)
            {
                var c = Clone(room.edits[k]);
                c.target = target; c.entry = entry; c.time = now; c.summary = Document.Summary(c);
                room.edits[k] = c;
            }
            else
            {
                var op = new EditOp { op = "retarget", path = g.path, target = target, entry = entry, time = now };
                op.summary = Document.Summary(op);
                room.edits.Add(op);
            }
            if (room.edits.Count == 0) f.rooms.Remove(scene);
        }
    }
}
