using System;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;

namespace HallownestEditor
{
    // Rock items as shapes: filled and outlined along their outline, and the selected rock's outline points
    // ("anchors", yellow like hitbox points) can be dragged (Shift: whole tiles), added (double-click an edge)
    // and removed (right-click or Alt+click). Each change is one edit (RockShapeChanged).
    public partial class MapView
    {
        public event Action<EditOp, Point[]> RockShapeChanged;   // a rock and its new outline (world)

        private int anchorDrag = -1;
        private Point[] anchorPreview;

        private static bool IsRock(EditOp f) => f?.op == "solid";

        // The rock's outline on screen, following a drag in progress (an anchor, or the white handles/outline).
        private Point[] RockWorldOutline(EditOp f)
        {
            if (f == SelectedFeature && anchorDrag >= 0 && anchorPreview != null) return anchorPreview;
            var pts = RockShapes.Outline(f);
            if (f == SelectedFeature && featureDrag >= 0)
            {
                var from = Document.OpRect(f); var to = featurePreview;
                double sx = from.Width > 1e-9 ? to.Width / from.Width : 1, sy = from.Height > 1e-9 ? to.Height / from.Height : 1;
                pts = pts.Select(p => new Point(to.Left + (p.X - from.Left) * sx, to.Top + (p.Y - from.Top) * sy)).ToArray();
            }
            return pts;
        }

        private Point[] RockScreenOutline(EditOp f) => RockWorldOutline(f).Select(ToScreen).ToArray();

        private static StreamGeometry Polygon(Point[] pts)
        {
            var g = new StreamGeometry();
            using (var c = g.Open())
            {
                c.BeginFigure(pts[0], true, true);
                c.PolyLineTo(pts.Skip(1).ToArray(), true, false);
            }
            g.Freeze();
            return g;
        }

        private void DrawRockShapeFill(DrawingContext dc, EditOp f, Brush fill) => dc.DrawGeometry(fill, null, Polygon(RockScreenOutline(f)));

        private void DrawRockOutline(DrawingContext dc, EditOp f, Color col)
        {
            var pts = RockScreenOutline(f);
            if (ShowHitboxes) dc.DrawGeometry(null, new Pen(new SolidColorBrush(col), 1.5), Polygon(pts));
            if (f != SelectedFeature) return;
            dc.DrawGeometry(null, new Pen(Brushes.White, 1.5), Polygon(pts));
            var sr = FeatureScreenRect(f);
            dc.DrawRectangle(null, new Pen(new SolidColorBrush(Color.FromArgb(120, 255, 255, 255)), 1) { DashStyle = DashStyles.Dash }, sr);
            foreach (var hp in HandlePoints(sr)) dc.DrawRectangle(Brushes.White, new Pen(new SolidColorBrush(col), 1.5), new Rect(hp.X - 4, hp.Y - 4, 8, 8));
            var anchor = new SolidColorBrush(Color.FromRgb(255, 220, 60));
            for (int i = 0; i < pts.Length; i++)
                dc.DrawRectangle(i == anchorDrag ? Brushes.White : anchor, new Pen(Brushes.Black, 1), new Rect(pts[i].X - 3.5, pts[i].Y - 3.5, 7, 7));
            var r = Document.OpRect(f);
            string what = f.points != null ? $"rock shape {r.Width:0.##} x {r.Height:0.##}, {pts.Length} points" : $"rock {r.Width:0.##} x {r.Height:0.##}";
            dc.DrawText(Text(what + "  ·  yellow points: drag / double-click edge: add / right-click: remove", 11, Brushes.White), new Point(sr.X + 3, sr.Y - 16));
        }

        private int RockAnchorAt(Point screen)
        {
            if (!IsRock(SelectedFeature) || Doc == null || !Doc.Features.Contains(SelectedFeature)) return -1;
            var pts = RockScreenOutline(SelectedFeature);
            for (int i = 0; i < pts.Length; i++) if ((pts[i] - screen).Length <= 6) return i;
            return -1;
        }

        // The edge (index of its first point) near the mouse, and the spot on it.
        private (int k, Point at)? RockEdgeAt(EditOp f, Point screen)
        {
            var pts = RockScreenOutline(f);
            for (int i = 0; i < pts.Length; i++)
            {
                var a = pts[i]; var b = pts[(i + 1) % pts.Length];
                if (RockShapes.SegmentDistance(screen, a, b) <= 5)
                {
                    var ab = b - a; double t = ab.LengthSquared < 1e-9 ? 0 : Math.Clamp(((screen - a) * ab) / ab.LengthSquared, 0, 1);
                    return (i, a + ab * t);
                }
            }
            return null;
        }

        private Point SnapAnchor(Point w)
        {
            double step = Keyboard.Modifiers.HasFlag(ModifierKeys.Shift) ? 1 : 0.1;
            return new Point(Math.Round(w.X / step) * step, Math.Round(w.Y / step) * step);
        }

        // Mouse down with the Select tool: true when it was for the selected rock's anchors.
        private bool RockMouseDown(MouseButtonEventArgs e, Point pos, bool alt)
        {
            if (!IsRock(SelectedFeature) || !Doc.Features.Contains(SelectedFeature)) return false;
            var f = SelectedFeature;
            int i = RockAnchorAt(pos);
            var pts = RockShapes.Outline(f);
            if (i >= 0 && (e.ChangedButton == MouseButton.Right || (e.ChangedButton == MouseButton.Left && alt)))
            {
                if (pts.Length <= 3) { Hint?.Invoke("A rock needs at least 3 points."); return true; }
                RockShapeChanged?.Invoke(f, pts.Where((_, k) => k != i).ToArray());
                return true;
            }
            if (i >= 0 && e.ChangedButton == MouseButton.Left)
            {
                anchorDrag = i; anchorPreview = pts.ToArray();
                pressScreen = pos; dragStarted = false;
                CaptureMouse();
                InvalidateVisual();
                return true;
            }
            if (e.ChangedButton == MouseButton.Left && e.ClickCount == 2 && RockEdgeAt(f, pos) is (int k, Point at))
            {
                var w = SnapAnchor(ToWorld(at));
                var list = pts.ToList(); list.Insert(k + 1, w);
                RockShapeChanged?.Invoke(f, list.ToArray());
                return true;
            }
            return false;
        }

        private bool RockMouseMove(MouseEventArgs e, Point pos)
        {
            if (anchorDrag < 0) return false;
            if (e.LeftButton == MouseButtonState.Pressed && DragBegun(pos))
            {
                anchorPreview[anchorDrag] = SnapAnchor(ToWorld(pos));
                var p = anchorPreview[anchorDrag];
                Hint?.Invoke($"point {anchorDrag + 1}: ({p.X:0.##}, {p.Y:0.##})  ·  Shift: whole tiles");
                InvalidateVisual();
            }
            return true;
        }

        private bool RockMouseUp(MouseButtonEventArgs e)
        {
            if (anchorDrag < 0 || e.ChangedButton != MouseButton.Left) return false;
            var f = SelectedFeature; var pts = anchorPreview;
            bool moved = dragStarted;
            anchorDrag = -1; anchorPreview = null; dragStarted = false;
            ReleaseMouseCapture();
            InvalidateVisual();
            if (moved && f != null) RockShapeChanged?.Invoke(f, pts);
            return true;
        }

        // ---- self-test hooks (same paths as the mouse) ----
        internal void TestAnchorDrag(EditOp f, int i, Point toWorld)
        {
            SelectedFeature = f; anchorDrag = i; anchorPreview = RockShapes.Outline(f).ToArray();
            anchorPreview[i] = toWorld;
            var pts = anchorPreview; anchorDrag = -1; anchorPreview = null;
            RockShapeChanged?.Invoke(f, pts);
        }
        internal (int k, Point at)? TestRockEdgeAt(EditOp f, Point screen) => RockEdgeAt(f, screen);
        internal Point TestToScreen(Point w) => ToScreen(w);
    }
}
