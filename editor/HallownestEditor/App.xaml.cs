using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Media.Imaging;

namespace HallownestEditor
{
    public partial class App : Application
    {
        // HallownestEditor.exe [SCENE]
        // HallownestEditor.exe --snapshot SCENE OUT.png [--hitboxes] [--triggers] [--noart] [--view CX CY PX_PER_UNIT] [--size W H]
        //   renders the room (with saved edits) to a PNG and exits - for automated checks.
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            var a = e.Args;
            if (a.Length >= 3 && a[0] == "--snapshot")
            {
                int code = 0;
                try { Snapshot(a); }
                catch (Exception ex) { File.WriteAllText(a[2] + ".error.txt", ex.ToString()); code = 1; }
                Shutdown(code);
                return;
            }
            if (a.Length >= 3 && a[0] == "--selftest")
            {
                SelfTestPng = a[2] + ".png";
                File.WriteAllText(a[2], SelfTest(a[1]));
                Shutdown(0);
                return;
            }
            new MainWindow(a.Length > 0 ? a[0] : null).Show();
        }

        private static string SelfTestPng;

        // Undo/redo of grouped actions and hitbox point editing, without saving anything.
        private static string SelfTest(string scene)
        {
            var doc = Document.Load(scene);
            var log = new System.Text.StringBuilder();
            var nodes = new[] { "_Scenery/plat_float_05", "_Scenery/plat_float_09", "_Scenery/plat_float_18" }.Select(doc.Find).ToList();
            string Pos() => string.Join(" ", nodes.Select(n => $"({n.EffPos.X:0.##},{n.EffPos.Y:0.##})"));
            var start = Pos();
            int baseOps = doc.Ops.Count;
            log.AppendLine("start   " + start);
            doc.AddOps(nodes.Select(n => new EditOp { op = "transform", path = n.path, x = (float)n.EffPos.X + 2, y = (float)n.EffPos.Y }).ToList(), "move");
            nodes = nodes.Select(n => doc.Find(n.path)).ToList();
            var moved = Pos();
            log.AppendLine("moved   " + moved + $"   ops {doc.Ops.Count - baseOps}");
            for (int i = 0; i < 2; i++)
            {
                doc.AddOps(nodes.Select(n => new EditOp { op = "transform", path = n.path, x = (float)n.EffPos.X + 0.1f, y = (float)n.EffPos.Y }).ToList(), "nudge");
                nodes = nodes.Select(n => doc.Find(n.path)).ToList();
            }
            log.AppendLine("nudged  " + Pos() + $"   ops {doc.Ops.Count - baseOps}");
            doc.Undo(); nodes = nodes.Select(n => doc.Find(n.path)).ToList();
            log.AppendLine("undo 1  " + Pos() + (Pos() == moved ? "   OK (both nudges undone together)" : "   WRONG"));
            doc.Undo(); nodes = nodes.Select(n => doc.Find(n.path)).ToList();
            log.AppendLine("undo 2  " + Pos() + (Pos() == start ? "   OK (whole group move undone)" : "   WRONG"));
            doc.Redo(); nodes = nodes.Select(n => doc.Find(n.path)).ToList();
            log.AppendLine("redo    " + Pos() + (Pos() == moved ? "   OK (group move back)" : "   WRONG"));
            doc.ClearOps();

            // hitbox: box -> polygon, add a point, remove one, undo
            var plat = doc.Find("_Scenery/plat_float_18");
            float[][] P(IEnumerable<Point> pts) => pts.Select(p => new[] { (float)p.X, (float)p.Y }).ToArray();
            log.AppendLine($"hitbox  {plat.ColliderKind(0)} {plat.ColliderPoints(0).Length} points");
            doc.AddOp(new EditOp { op = "collider", path = plat.path, index = 0, shape = "polygon", points = P(plat.ColliderPoints(0)) });
            plat = doc.Find(plat.path);
            log.AppendLine($"convert {plat.ColliderKind(0)} {plat.ColliderPoints(0).Length} points" + (plat.ColliderKind(0) == "PolygonCollider2D" ? "   OK" : "   WRONG"));
            var pts = plat.ColliderPoints(0).ToList();
            pts.Insert(3, new Point(150.9, 17.6));                     // a peak on the top edge
            doc.AddOp(new EditOp { op = "collider", path = plat.path, index = 0, points = P(pts) });
            plat = doc.Find(plat.path);
            log.AppendLine($"insert  {plat.ColliderPoints(0).Length} points" + (plat.ColliderPoints(0).Length == 5 ? "   OK" : "   WRONG"));
            var map = new MapView { Doc = doc, ShowHitboxes = true, Width = 900, Height = 500 };
            map.Images.Synchronous = true;
            map.RenderTo(900, 500); map.Refresh(); map.Selected = plat; map.Selection = new List<Node> { plat };
            map.LookAt(new Point(151, 17), 120); map.RenderTo(900, 500);
            var enc = new PngBitmapEncoder(); enc.Frames.Add(BitmapFrame.Create(map.RenderTo(900, 500)));
            using (var f = File.Create(SelfTestPng)) enc.Save(f);
            pts.RemoveAt(3);
            doc.AddOp(new EditOp { op = "collider", path = plat.path, index = 0, points = P(pts) });
            plat = doc.Find(plat.path);
            log.AppendLine($"remove  {plat.ColliderPoints(0).Length} points" + (plat.ColliderPoints(0).Length == 4 ? "   OK" : "   WRONG"));
            doc.Undo(); doc.Undo(); doc.Undo();
            plat = doc.Find(plat.path);
            log.AppendLine($"undo x3 {plat.ColliderKind(0)}" + (plat.ColliderKind(0) == "BoxCollider2D" ? "   OK (back to the box)" : "   WRONG"));
            return log.ToString();
        }

        private static void Snapshot(string[] a)
        {
            float F(string s) => float.Parse(s, CultureInfo.InvariantCulture);
            var doc = Document.Load(a[1]);
            var map = new MapView { Doc = doc };
            map.Images.Synchronous = true;
            map.ShowHitboxes = a.Contains("--hitboxes");
            map.ShowTriggers = a.Contains("--triggers");
            map.ShowImages = !a.Contains("--noart");
            int w = 2400, h = 1200;
            int si = Array.IndexOf(a, "--size");
            if (si > 0) { w = int.Parse(a[si + 1]); h = int.Parse(a[si + 2]); }
            map.Width = w; map.Height = h;
            map.RenderTo(w, h);
            map.Refresh();
            int vi = Array.IndexOf(a, "--view");
            if (vi > 0) map.LookAt(new Point(F(a[vi + 1]), F(a[vi + 2])), F(a[vi + 3]));
            else map.FitRoom();
            int ai = Array.IndexOf(a, "--select-area");   // --select-area X0 Y0 X1 Y1 [touching]
            if (ai > 0)
            {
                map.SelectArea(new Rect(new Point(F(a[ai + 1]), F(a[ai + 2])), new Point(F(a[ai + 3]), F(a[ai + 4]))),
                               touching: a.Length > ai + 5 && a[ai + 5] == "touching", add: false);
                File.WriteAllLines(a[2] + ".selection.txt", map.Selection.Select(n => n.path));
            }
            map.RenderTo(w, h);                       // first pass requests the images
            var bmp = map.RenderTo(w, h);             // second pass draws them
            var enc = new PngBitmapEncoder();
            enc.Frames.Add(BitmapFrame.Create(bmp));
            using var f = File.Create(a[2]);
            enc.Save(f);
        }
    }
}
