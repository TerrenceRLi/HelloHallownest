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

        public static Document Load(string scene)
        {
            var dir = Path.Combine(Paths.ExportRoot, scene);
            var file = JsonSerializer.Deserialize<SceneFile>(File.ReadAllText(Path.Combine(dir, "scene.json")), Json.Read);
            var doc = new Document { Scene = file, ExportDir = Paths.ExportRoot };
            int i = 0;
            foreach (var n in file.objects) { n.Order = i++; n.ResetState(); }
            doc.BaseNodes = file.objects;
            doc.LoadOps();
            doc.Rebuild();
            return doc;
        }

        public string ImagePath(Node n) => n.renderer?.image == null ? null : Path.Combine(ExportDir, n.renderer.image.Replace('/', Path.DirectorySeparatorChar));

        // ---------- ops ----------

        public void LoadOps()
        {
            Ops.Clear();
            var f = ReadEditsFile();
            if (f.rooms.TryGetValue(Scene.scene, out var room) && room?.edits != null)
                foreach (var op in room.edits) { op.Saved = true; Ops.Add(op); }
        }

        public void Save()
        {
            var f = ReadEditsFile();
            f.rooms[Scene.scene] = new RoomEdits { edits = Ops.ToList() };
            if (Ops.Count == 0) f.rooms.Remove(Scene.scene);
            string path = Paths.EditsFile;
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            File.WriteAllText(path, JsonSerializer.Serialize(f, Json.Write));
            foreach (var op in Ops) op.Saved = true;
            Changed?.Invoke();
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

        public void AddOp(EditOp op)
        {
            op.time = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            // Consecutive moves of the same object while unsaved collapse into one entry.
            var last = Ops.LastOrDefault();
            if (op.op == "transform")
            {
                // the latest unsaved move of this object, if only other objects' moves came after it
                for (int i = Ops.Count - 1; i >= 0 && !Ops[i].Saved && Ops[i].op == "transform"; i--)
                    if (Ops[i].path == op.path) { last = Ops[i]; break; }
            }
            if (op.op == "transform" && last != null && !last.Saved && last.op == "transform" && last.path == op.path)
            {
                last.x = op.x ?? last.x; last.y = op.y ?? last.y; last.z = op.z ?? last.z;
                last.sx = op.sx ?? last.sx; last.sy = op.sy ?? last.sy; last.rot = op.rot ?? last.rot;
                last.time = op.time;
                last.summary = Summary(last);
            }
            else if (op.op == "collider" && last != null && !last.Saved && last.op == "collider" && last.path == op.path && last.index == op.index)
            {
                last.points = op.points;
                last.time = op.time;
                last.summary = Summary(last);
            }
            else
            {
                op.summary = Summary(op);
                Ops.Add(op);
            }
            Rebuild();
        }

        public void Undo()
        {
            if (Ops.Count == 0) return;
            Ops.RemoveAt(Ops.Count - 1);
            Rebuild();
        }

        public void RemoveOps(IEnumerable<EditOp> ops)
        {
            foreach (var op in ops.ToList()) Ops.Remove(op);
            Rebuild();
        }

        public void ClearOps()
        {
            Ops.Clear();
            Rebuild();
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
                    return "moved " + string.Join(", ", parts);
                case "delete": return "deleted";
                case "clone": return $"cloned as @{op.id} at ({F(op.x)}, {F(op.y)})";
                case "collider": return $"hitbox #{op.index} edited ({op.points?.Length ?? 0} points)";
                default: return op.op;
            }
        }

        public string NewCloneId()
        {
            int k = 1;
            while (Ops.Any(o => o.op == "clone" && o.id == "e" + k)) k++;
            return "e" + k;
        }

        // ---------- rebuilding the edited room from the export + ops ----------

        public void Rebuild()
        {
            Nodes = BaseNodes.ToList();
            foreach (var n in Nodes) { n.ResetState(); n.Children.Clear(); n.Parent = null; }
            Index();
            foreach (var op in Ops)
            {
                op.Problem = null;
                try { ApplyOp(op); }
                catch (Exception e) { op.Problem = e.Message; }
            }
            Changed?.Invoke();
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
                    var src = Find(op.from) ?? throw new Exception("source not found");
                    string rootPath = "@" + op.id;
                    var copies = new List<Node>();
                    foreach (var s in Subtree(src))
                    {
                        var c = s.CloneAs(rootPath + s.path.Substring(src.path.Length), op.id);
                        c.parent = s == src ? src.parent : rootPath + s.parent.Substring(src.path.Length);
                        if (s == src) { c.name = "HHEdit " + op.id; c.activeSelf = true; }
                        copies.Add(c);
                    }
                    int at = Nodes.IndexOf(Subtree(src).Last()) + 1;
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
                    var inv = n.Delta; inv.Invert();
                    n.ColliderOverride[op.index] = op.points.Select(p => inv.Transform(new Point(p[0], p[1]))).ToArray();
                    break;
                }
                default:
                    throw new Exception("unknown op " + op.op);
            }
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
                m.Delta = m.Delta * d;
                m.EffZ += dz;
                if (m == n) { m.EffPos = newPos; m.EffRot = newRot; m.EffSx = newSx; m.EffSy = newSy; }
                else { m.EffPos = d.Transform(m.EffPos); m.EffRot += dRot; m.EffSx *= kx; m.EffSy *= ky; }
            }
        }

        // ---------- draw order ----------

        public List<Node> DrawOrder() => Nodes
            .Where(n => n.renderer?.image != null)
            .OrderByDescending(n => Math.Round(n.renderer.z + (n.EffZ - n.pos[2]), 3))
            .ThenBy(n => n.renderer.sortingOrder)
            .ThenBy(n => n.Order)
            .ToList();
    }
}
