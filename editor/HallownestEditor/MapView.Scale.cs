using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;

namespace HallownestEditor
{
    // Stretch / zoom the selected objects with 8 gold handles around them:
    //   corner = zoom evenly from the opposite corner (Shift: stretch freely), edge = stretch that way only,
    //   Alt = from the centre. One undo step per drag; hitboxes and children scale with the objects.
    public partial class MapView
    {
        private const string ScaleHint = "Drag a corner to zoom (Shift: stretch freely), an edge to stretch one way. Alt: from the centre. Esc cancels.";

        private sealed class ScaleDrag
        {
            public HashSet<Node> Targets;
            public int Handle;                 // 0..7 clockwise from the top-left (screen)
            public Rect Start;                 // selection bounds on screen at the start
            public Point Press;
            public double Kx = 1, Ky = 1;
            public Point AnchorScreen, AnchorWorld;
            public Matrix Transform = Matrix.Identity;   // world, for the preview
        }

        private ScaleDrag scaling;
        public bool IsScaling => scaling != null;

        private (Rect Bounds, List<Node> Targets)? GetScaleControl()
        {
            if (!ShowOverlays || Doc == null || Selected == null || Mode != Tool.Select) return null;
            var targets = SelectionRoots();
            if (targets.Count == 0 || targets.Any(n => !Pickable(n))) return null;
            var bounds = Rect.Empty;
            foreach (var n in targets.SelectMany(Doc.Subtree).Where(Shown)) bounds.Union(ScreenBounds(n, visibleOnly: true));
            if (bounds.IsEmpty || bounds.Width < 4 || bounds.Height < 4) return null;
            return (bounds, targets);
        }

        private static Point[] ScaleHandlePoints(Rect r) => new[]
        {
            r.TopLeft, new Point(r.X + r.Width / 2, r.Top), r.TopRight, new Point(r.Right, r.Y + r.Height / 2),
            r.BottomRight, new Point(r.X + r.Width / 2, r.Bottom), r.BottomLeft, new Point(r.Left, r.Y + r.Height / 2),
        };

        private int ScaleHandleAt(Point screen)
        {
            if (GetScaleControl() is not { } c) return -1;
            var hs = ScaleHandlePoints(c.Bounds);
            for (int i = 0; i < hs.Length; i++) if ((hs[i] - screen).Length <= 6) return i;
            return -1;
        }

        internal bool BeginScale(Point screen)
        {
            if (GetScaleControl() is not { } c) return false;
            int h = ScaleHandleAt(screen);
            if (h < 0) return false;
            scaling = new ScaleDrag { Targets = c.Targets.ToHashSet(), Handle = h, Start = c.Bounds, Press = screen };
            Hint?.Invoke(ScaleHint);
            InvalidateVisual();
            return true;
        }

        internal void UpdateScale(Point screen, bool free, bool fromCentre)
        {
            var s = scaling;
            var r = s.Start;
            var hp = ScaleHandlePoints(r)[s.Handle];
            var anchor = fromCentre ? new Point(r.X + r.Width / 2, r.Y + r.Height / 2) : ScaleHandlePoints(r)[(s.Handle + 4) % 8];
            var cur = hp + (screen - s.Press);
            double Ratio(double c, double h, double a) => Math.Abs(h - a) < 1e-6 ? 1 : (c - a) / (h - a);
            double kx = 1, ky = 1;
            bool corner = s.Handle % 2 == 0;
            if (corner)
            {
                kx = Ratio(cur.X, hp.X, anchor.X); ky = Ratio(cur.Y, hp.Y, anchor.Y);
                if (!free)
                {
                    // even zoom: how far along the diagonal the handle went
                    var d = hp - anchor;
                    double k = d.LengthSquared < 1e-6 ? 1 : Vector.Multiply(cur - anchor, d) / d.LengthSquared;
                    kx = ky = k;
                }
            }
            else if (s.Handle is 1 or 5) ky = Ratio(cur.Y, hp.Y, anchor.Y);
            else kx = Ratio(cur.X, hp.X, anchor.X);
            // no flipping through zero by accident; keep a minimum size
            kx = Math.Max(0.05, kx); ky = Math.Max(0.05, ky);
            s.Kx = Math.Round(kx, 3); s.Ky = Math.Round(ky, 3);
            s.AnchorScreen = anchor;
            s.AnchorWorld = ToWorld(anchor);
            var m = Matrix.Identity;
            m.ScaleAt(s.Kx, s.Ky, s.AnchorWorld.X, s.AnchorWorld.Y);
            s.Transform = m;
            InvalidateVisual();
        }

        internal void FinishScale()
        {
            var s = scaling;
            scaling = null;
            InvalidateVisual();
            if (s == null || (Math.Abs(s.Kx - 1) < 0.001 && Math.Abs(s.Ky - 1) < 0.001)) return;
            OpsRequested?.Invoke(ScaleOps(s.Targets, s.AnchorWorld, s.Kx, s.Ky), "scale");
        }

        // The transform ops for scaling these objects by (kx, ky) around a world point.
        internal static List<EditOp> ScaleOps(IEnumerable<Node> targets, Point anchor, double kx, double ky) => targets.Select(n =>
        {
            var p = new Point(anchor.X + (n.EffPos.X - anchor.X) * kx, anchor.Y + (n.EffPos.Y - anchor.Y) * ky);
            return new EditOp { op = "transform", path = n.path, x = R(p.X), y = R(p.Y), sx = (float)Math.Round(n.EffSx * kx, 4), sy = (float)Math.Round(n.EffSy * ky, 4) };
        }).ToList();

        public void CancelScale()
        {
            if (scaling == null) return;
            scaling = null;
            ReleaseMouseCapture();
            InvalidateVisual();
        }

        private bool Scaling(Node n)
        {
            if (scaling == null) return false;
            for (var node = n; node != null; node = node.Parent) if (scaling.Targets.Contains(node)) return true;
            return false;
        }

        private void DrawScaleHandles(DrawingContext dc)
        {
            if (Mode != Tool.Select || IsRotating || draggingObject || dragPoints != null || marqueeFrom != null || panFrom != null || featureDrag >= 0) return;
            Rect r;
            if (scaling != null)
            {
                var a = scaling.AnchorScreen;
                r = scaling.Start;
                var m = Matrix.Identity; m.ScaleAt(scaling.Kx, scaling.Ky, a.X, a.Y);
                r.Transform(m);
                var label = Text(Math.Abs(scaling.Kx - scaling.Ky) < 0.001 ? $"× {scaling.Kx:0.##}" : $"× {scaling.Kx:0.##} , {scaling.Ky:0.##}", 13, Brushes.Gold);
                dc.DrawText(label, new Point(r.Right + 8, r.Bottom + 4));
            }
            else if (GetScaleControl() is { } c) r = c.Bounds;
            else return;
            dc.DrawRectangle(null, new Pen(new SolidColorBrush(Color.FromArgb(150, 255, 215, 0)), 1) { DashStyle = DashStyles.Dash }, r);
            foreach (var p in ScaleHandlePoints(r))
                dc.DrawRectangle(Brushes.Gold, new Pen(Brushes.Black, 1), new Rect(p.X - 4, p.Y - 4, 8, 8));
        }

        internal Rect TestScreenBounds(Node n) { var b = Rect.Empty; foreach (var x in Doc.Subtree(n).Where(Shown)) b.Union(ScreenBounds(x, visibleOnly: true)); return b; }

        // self-test hook: the same maths as a drag from handle `h` by `by` (screen)
        internal List<EditOp> TestScale(int h, Vector by, bool free = false, bool fromCentre = false)
        {
            if (!BeginScale(ScaleHandlePoints(GetScaleControl().Value.Bounds)[h])) return null;
            UpdateScale(scaling.Press + by, free, fromCentre);
            var s = scaling; scaling = null;
            return ScaleOps(s.Targets, s.AnchorWorld, s.Kx, s.Ky);
        }
    }
}
