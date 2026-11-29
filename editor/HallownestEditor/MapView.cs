using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace HallownestEditor
{
    // Depth layers, as the game stacks things (larger z = further away).
    public class DepthLayer
    {
        public string Name { get; set; }
        public bool Visible { get; set; } = true;
        public bool Locked { get; set; }
        public int Count { get; set; }
        public Func<Node, bool> Contains;
        public string Label => $"{Name}  ({Count})";

        public static List<DepthLayer> Create() => new()
        {
            // the big background layers start locked, so a drag over them selects an area instead of moving them
            new() { Name = "Far background (z > 10)", Contains = n => Z(n) > 10, Locked = true },
            new() { Name = "Background (z 2 to 10)", Contains = n => Z(n) > 2 && Z(n) <= 10, Locked = true },
            new() { Name = "Near background (z 0.05 to 2)", Contains = n => Z(n) > 0.05 && Z(n) <= 2 },
            new() { Name = "Tile map (solid rock)", Contains = n => n.HasTag("tilemap") },
            new() { Name = "Gameplay plane (z ≈ 0)", Contains = n => !n.HasTag("tilemap") && Math.Abs(Z(n)) <= 0.05 },
            new() { Name = "Foreground (z -2 to -0.05)", Contains = n => Z(n) < -0.05 && Z(n) >= -2 },
            new() { Name = "Near foreground (z < -2)", Contains = n => Z(n) < -2 },
            new() { Name = "Objects without art (hitboxes only)", Contains = n => n.renderer?.image == null },
        };

        public static double Z(Node n) => n.renderer != null ? n.renderer.z + (n.EffZ - n.pos[2]) : n.EffZ;
    }

    public class MapView : FrameworkElement
    {
        public Document Doc;
        public ImageCache Images = new();
        public List<DepthLayer> Layers = DepthLayer.Create();
        public HashSet<string> HiddenTags = new() { "secret-mask" };
        public HashSet<string> HiddenPaths = new();   // objects hidden in the view (with everything under them)
        public HashSet<string> LockedPaths = new();   // objects that clicks ignore (with everything under them)

        public bool IsHidden(Node n) { for (var x = n; x != null; x = x.Parent) if (HiddenPaths.Contains(x.path)) return true; return false; }
        public bool IsLocked(Node n) { for (var x = n; x != null; x = x.Parent) if (LockedPaths.Contains(x.path)) return true; return false; }
        public bool ShowHitboxes = true, ShowTriggers, ShowImages = true, ShowGrid = true;

        public Node Selected;                                  // the primary selection (properties, hitbox points)
        public List<Node> Selection = new();                   // everything selected (area select, Ctrl+click)

        public void SetSelection(IEnumerable<Node> nodes, Node primary = null)
        {
            Selection = nodes.Where(n => n != null).Distinct().ToList();
            Selected = primary != null && Selection.Contains(primary) ? primary : Selection.LastOrDefault();
            SelectionChanged?.Invoke(Selected);
            InvalidateVisual();
        }

        // The selected objects that aren't under another selected object (they move their children along).
        public List<Node> SelectionRoots() => Selection.Where(n => !Selection.Any(o => o != n && IsUnder(n, o))).ToList();

        private bool IsUnderSelection(Node n) => Selection.Any(s => IsUnder(n, s));
        public event Action<Node> SelectionChanged;
        public event Action<Point> CursorMoved;
        public event Action<List<EditOp>, string> OpsRequested;   // one action: (ops, kind)
        public event Action<string> Hint;

        private Point cam = new(100, 40);      // world point at the view centre
        private double zoom = 8;               // pixels per world unit
        private List<Node> drawList = new();

        // drag state
        private Point? panFrom;
        private Point dragStartWorld;
        private Vector dragOffset;             // live preview of a move
        private bool draggingObject;
        private int dragCollider = -1, dragVertex = -1;
        private Point[] dragPoints;            // live preview of a hitbox edit
        private Point? marqueeFrom;            // area selection box (screen)
        private Point marqueeTo;
        private Node pendingCtrlClick;         // Ctrl+click toggles this object unless it turns into a drag
        private Point panStart;
        private (int, int)? pendingRemove;     // right-click on a hitbox point: removed if the mouse doesn't move

        public MapView()
        {
            Focusable = true;
            ClipToBounds = true;
            Images.Loaded = InvalidateVisual;
            RenderOptions.SetBitmapScalingMode(this, BitmapScalingMode.Linear);
        }

        public double Zoom => zoom;

        public void Refresh()
        {
            drawList = Doc?.DrawOrder() ?? new List<Node>();
            foreach (var l in Layers) l.Count = Doc?.Nodes.Count(n => Layer(n) == l) ?? 0;
            InvalidateVisual();
        }

        public void FitRoom()
        {
            if (Doc == null || ActualWidth < 10) return;
            double w = Doc.Scene.sceneSize?[0] ?? 0, h = Doc.Scene.sceneSize?[1] ?? 0;
            if (w <= 0 || h <= 0)
            {
                var rects = Doc.Nodes.Where(n => n.HasTag("tilemap") && n.renderer != null).Select(n => n.renderer.rect).ToList();
                w = rects.Count > 0 ? rects.Max(r => r[2]) : 100; h = rects.Count > 0 ? rects.Max(r => r[3]) : 60;
            }
            cam = new Point(w / 2, h / 2);
            zoom = Math.Min(ActualWidth / (w + 6), ActualHeight / (h + 6));
            InvalidateVisual();
        }

        public void FocusOn(Node n)
        {
            if (n == null) return;
            var r = WorldBounds(n);
            if (r.IsEmpty) cam = n.EffPos;
            else
            {
                cam = new Point(r.X + r.Width / 2, r.Y + r.Height / 2);
                zoom = Math.Clamp(Math.Min(ActualWidth / (r.Width * 3 + 4), ActualHeight / (r.Height * 3 + 4)), 2, 200);
            }
            InvalidateVisual();
        }

        // ---------- coordinates ----------

        private Matrix WorldToScreen()
        {
            var m = Matrix.Identity;
            m.Translate(-cam.X, -cam.Y);
            m.Scale(zoom, -zoom);
            m.Translate(ActualWidth / 2, ActualHeight / 2);
            return m;
        }

        public Point ToWorld(Point screen)
        {
            var m = WorldToScreen(); m.Invert();
            return m.Transform(screen);
        }

        private Point ToScreen(Point world) => WorldToScreen().Transform(world);

        // Image local space (0..w, 0..h, y down, in world units) -> world (base) -> edited world.
        private static Matrix Placement(Node n)
        {
            var r = n.renderer.rect;
            var m = new Matrix(1, 0, 0, -1, r[0], r[3]);
            return m;
        }

        private Matrix ImageToScreen(Node n, bool withDrag)
        {
            var m = Placement(n) * n.Delta;
            if (withDrag && draggingObject && IsUnderSelection(n)) m.Translate(dragOffset.X, dragOffset.Y);
            return m * WorldToScreen();
        }

        private static bool IsUnder(Node n, Node ancestor)
        {
            for (var x = n; x != null; x = x.Parent) if (x == ancestor) return true;
            return false;
        }

        public DepthLayer Layer(Node n) => Layers.FirstOrDefault(l => l.Contains(n));

        public bool Shown(Node n)
        {
            if (!n.IsVisibleInGame || IsHidden(n)) return false;
            if (n.tags.Any(HiddenTags.Contains)) return false;
            var l = Layer(n);
            return l == null || l.Visible;
        }

        public bool Pickable(Node n) => Shown(n) && !(Layer(n)?.Locked ?? false) && !IsLocked(n);

        public Rect WorldBounds(Node n)
        {
            var rect = Rect.Empty;
            if (n.renderer != null)
            {
                var r = n.renderer.rect;
                foreach (var p in new[] { new Point(r[0], r[1]), new Point(r[2], r[1]), new Point(r[2], r[3]), new Point(r[0], r[3]) })
                    rect.Union(n.Delta.Transform(p));
            }
            for (int i = 0; i < n.colliders.Count; i++)
                foreach (var p in n.ColliderPoints(i)) rect.Union(p);
            return rect;
        }

        // ---------- drawing ----------

        protected override void OnRender(DrawingContext dc)
        {
            dc.DrawRectangle(new SolidColorBrush(Color.FromRgb(18, 20, 28)), null, new Rect(0, 0, ActualWidth, ActualHeight));
            if (Doc == null) return;
            var view = new Rect(0, 0, ActualWidth, ActualHeight);

            // room outline
            if (Doc.Scene.sceneSize is float[] ss && ss[0] > 0)
            {
                var a = ToScreen(new Point(0, 0)); var b = ToScreen(new Point(ss[0], ss[1]));
                dc.DrawRectangle(null, new Pen(new SolidColorBrush(Color.FromArgb(90, 255, 255, 255)), 1), new Rect(a, b));
            }
            if (ShowGrid) DrawGrid(dc);

            if (ShowImages)
                foreach (var n in drawList)
                {
                    if (!Shown(n)) continue;
                    var m = ImageToScreen(n, true);
                    var r = n.renderer.rect;
                    double w = r[2] - r[0], h = r[3] - r[1];
                    var sb = new Rect(0, 0, w, h); sb.Transform(m);
                    if (!sb.IntersectsWith(view)) continue;
                    var bmp = Images.For(Doc.ImagePath(n), Math.Max(sb.Width, sb.Height));
                    if (bmp == null) continue;
                    dc.PushTransform(new MatrixTransform(m));
                    dc.DrawImage(bmp, new Rect(0, 0, w, h));
                    dc.Pop();
                }

            if (ShowHitboxes || ShowTriggers)
                foreach (var n in Doc.Nodes)
                {
                    if (n.colliders.Count == 0 || !Shown(n) || !n.active && !n.IsVisibleInGame) continue;
                    for (int i = 0; i < n.colliders.Count; i++)
                    {
                        var c = n.colliders[i];
                        if (c.trigger ? !ShowTriggers : !ShowHitboxes) continue;
                        if (!c.enabled) continue;
                        DrawCollider(dc, n, i, HitboxColor(n, c), 1.2);
                    }
                }

            // the Knight's position at export time
            if (Doc.Scene.heroPos is float[] hp)
            {
                var p = ToScreen(new Point(hp[0], hp[1]));
                dc.DrawEllipse(Brushes.White, new Pen(Brushes.Black, 1), p, 4, 4);
                dc.DrawText(Text("Knight", 11, Brushes.White), new Point(p.X + 6, p.Y - 7));
            }

            foreach (var s in Selection) if (s != Selected) DrawOutline(dc, s);
            if (Selected != null) DrawSelection(dc, Selected, Selection.Count <= 1);

            if (marqueeFrom is Point mf)
            {
                var rect = new Rect(mf, marqueeTo);
                bool touching = marqueeTo.X < mf.X;
                var color = touching ? Color.FromRgb(90, 230, 120) : Color.FromRgb(90, 170, 255);
                var pen = new Pen(new SolidColorBrush(color), 1.2) { DashStyle = touching ? DashStyles.Dash : DashStyles.Solid };
                dc.DrawRectangle(new SolidColorBrush(Color.FromArgb(30, color.R, color.G, color.B)), pen, rect);
                dc.DrawText(Text(touching ? "touching" : "fully inside", 11, new SolidColorBrush(color)), new Point(rect.X + 4, rect.Y + 2));
            }
        }

        private void DrawGrid(DrawingContext dc)
        {
            double step = zoom > 30 ? 1 : zoom > 8 ? 5 : zoom > 2 ? 10 : 50;
            var tl = ToWorld(new Point(0, 0)); var br = ToWorld(new Point(ActualWidth, ActualHeight));
            var pen = new Pen(new SolidColorBrush(Color.FromArgb(28, 255, 255, 255)), 1);
            var labelBrush = new SolidColorBrush(Color.FromArgb(110, 255, 255, 255));
            for (double x = Math.Floor(tl.X / step) * step; x <= br.X; x += step)
            {
                var s = ToScreen(new Point(x, 0));
                dc.DrawLine(pen, new Point(s.X, 0), new Point(s.X, ActualHeight));
                if (step >= 5 || ((int)x) % 5 == 0) dc.DrawText(Text(x.ToString(CultureInfo.InvariantCulture), 9, labelBrush), new Point(s.X + 2, 2));
            }
            for (double y = Math.Floor(br.Y / step) * step; y <= tl.Y; y += step)
            {
                var s = ToScreen(new Point(0, y));
                dc.DrawLine(pen, new Point(0, s.Y), new Point(ActualWidth, s.Y));
                if (step >= 5 || ((int)y) % 5 == 0) dc.DrawText(Text(y.ToString(CultureInfo.InvariantCulture), 9, labelBrush), new Point(2, s.Y + 1));
            }
        }

        public static Color HitboxColor(Node n, Col c)
        {
            if (n.HasTag("hazard") || n.HasTag("enemy")) return Color.FromRgb(255, 70, 70);
            if (n.HasTag("breakable")) return Color.FromRgb(255, 160, 40);
            if (n.HasTag("transition")) return Color.FromRgb(255, 235, 60);
            if (n.HasTag("interactive") || n.HasTag("pickup")) return Color.FromRgb(220, 90, 255);
            if (n.HasTag("camera")) return Color.FromRgb(90, 200, 220);
            if (c.trigger) return Color.FromRgb(110, 130, 255);
            if (c.layer == "Terrain") return Color.FromRgb(60, 230, 90);
            return Color.FromRgb(180, 180, 180);
        }

        private Point[] LivePoints(Node n, int i)
        {
            if (dragPoints != null && n == Selected && i == dragCollider) return dragPoints;
            var pts = n.ColliderPoints(i);
            if (draggingObject && IsUnderSelection(n)) pts = pts.Select(p => p + dragOffset).ToArray();
            return pts;
        }

        private void DrawCollider(DrawingContext dc, Node n, int i, Color color, double width)
        {
            var pts = LivePoints(n, i);
            if (pts.Length == 0) return;
            var pen = new Pen(new SolidColorBrush(color), width);
            if (n.ColliderKind(i) == "CircleCollider2D" && pts.Length > 1)
            {
                double r = (pts[1] - pts[0]).Length * zoom;
                dc.DrawEllipse(null, pen, ToScreen(pts[0]), r, r);
                return;
            }
            var g = new StreamGeometry();
            using (var ctx = g.Open())
            {
                ctx.BeginFigure(ToScreen(pts[0]), false, n.ColliderClosed(i));
                ctx.PolyLineTo(pts.Skip(1).Select(ToScreen).ToList(), true, false);
            }
            g.Freeze();
            dc.DrawGeometry(null, pen, g);
        }

        private void DrawOutline(DrawingContext dc, Node n)
        {
            var pen = new Pen(new SolidColorBrush(Color.FromRgb(255, 200, 60)), 1.2);
            var b = WorldBounds(n);
            if (b.IsEmpty) return;
            if (draggingObject) b.Offset(dragOffset);
            dc.DrawRectangle(new SolidColorBrush(Color.FromArgb(25, 255, 200, 60)), pen, new Rect(ToScreen(b.TopLeft), ToScreen(b.BottomRight)));
        }

        private void DrawSelection(DrawingContext dc, Node n, bool handles)
        {
            var hl = new Pen(new SolidColorBrush(Color.FromRgb(255, 220, 0)), 2) { DashStyle = DashStyles.Dash };
            if (n.renderer != null)
            {
                var r = n.renderer.rect;
                var m = ImageToScreen(n, true);
                var g = new RectangleGeometry(new Rect(0, 0, r[2] - r[0], r[3] - r[1]), 0, 0, new MatrixTransform(m));
                dc.DrawGeometry(null, hl, g);
            }
            var pivot = ToScreen(n.EffPos + (draggingObject ? dragOffset : new Vector()));
            dc.DrawLine(new Pen(Brushes.Yellow, 1.5), pivot - new Vector(6, 0), pivot + new Vector(6, 0));
            dc.DrawLine(new Pen(Brushes.Yellow, 1.5), pivot - new Vector(0, 6), pivot + new Vector(0, 6));

            for (int i = 0; i < n.colliders.Count; i++)
            {
                DrawCollider(dc, n, i, Color.FromRgb(255, 240, 120), 2);
                if (!handles) continue;
                foreach (var p in LivePoints(n, i))
                {
                    var s = ToScreen(p);
                    dc.DrawRectangle(Brushes.Yellow, new Pen(Brushes.Black, 1), new Rect(s.X - 4, s.Y - 4, 8, 8));
                }
            }
            string label = Selection.Count > 1 ? $"{n.name}  (+{Selection.Count - 1} more selected)" : $"{n.name}  [{string.Join(", ", n.tags.Take(6))}]";
            dc.DrawText(Text(label, 12, Brushes.Yellow), new Point(pivot.X + 8, pivot.Y + 6));
        }

        private FormattedText Text(string s, double size, Brush brush) =>
            new(s, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, new Typeface("Segoe UI"), size, brush, 1.0);

        // ---------- picking ----------

        public Node PickAt(Point screen)
        {
            // hitbox vertices/edges of shown colliders first when they're on, then drawn images top-down
            if (ShowHitboxes || ShowTriggers)
            {
                Node best = null; double bestD = 6;
                foreach (var n in Doc.Nodes)
                {
                    if (n.colliders.Count == 0 || !Pickable(n) || !n.IsVisibleInGame) continue;
                    for (int i = 0; i < n.colliders.Count; i++)
                    {
                        var c = n.colliders[i];
                        if (!c.enabled || (c.trigger ? !ShowTriggers : !ShowHitboxes)) continue;
                        var pts = n.ColliderPoints(i).Select(ToScreen).ToArray();
                        int segs = n.ColliderClosed(i) ? pts.Length : pts.Length - 1;
                        for (int k = 0; k < segs; k++)
                        {
                            double d = DistToSegment(screen, pts[k], pts[(k + 1) % pts.Length]);
                            if (d < bestD) { bestD = d; best = n; }
                        }
                    }
                }
                if (best != null) return best;
            }
            for (int i = drawList.Count - 1; i >= 0; i--)
            {
                var n = drawList[i];
                if (!ShowImages || !Pickable(n)) continue;
                var m = ImageToScreen(n, false);
                if (!m.HasInverse) continue;
                m.Invert();
                var p = m.Transform(screen);
                var r = n.renderer.rect;
                double w = r[2] - r[0], h = r[3] - r[1];
                if (p.X < 0 || p.Y < 0 || p.X > w || p.Y > h) continue;
                int a = Images.AlphaAt(Doc.ImagePath(n), p.X / w, p.Y / h);
                if (a > 40 || a < 0) return n;
            }
            return null;
        }

        private static double DistToSegment(Point p, Point a, Point b)
        {
            var ab = b - a; double len = ab.LengthSquared;
            double t = len < 1e-9 ? 0 : Math.Clamp(((p - a) * ab) / len, 0, 1);
            return (p - (a + t * ab)).Length;
        }

        // ---------- input ----------

        protected override void OnMouseWheel(MouseWheelEventArgs e)
        {
            var mouse = e.GetPosition(this);
            var before = ToWorld(mouse);
            zoom = Math.Clamp(zoom * (e.Delta > 0 ? 1.15 : 1 / 1.15), 0.5, 400);
            var after = ToWorld(mouse);
            cam += before - after;
            InvalidateVisual();
        }

        protected override void OnMouseDown(MouseButtonEventArgs e)
        {
            Focus();
            var pos = e.GetPosition(this);
            bool alt = Keyboard.Modifiers.HasFlag(ModifierKeys.Alt);
            var vertex = Selection.Count <= 1 ? VertexAt(pos) : null;
            if (vertex is (int vi, int vk) && (e.ChangedButton == MouseButton.Right || (e.ChangedButton == MouseButton.Left && alt)))
            {
                // right-click (without dragging) or Alt+click a hitbox point: delete it
                if (e.ChangedButton == MouseButton.Left) { RemoveVertex(vi, vk); return; }
                pendingRemove = (vi, vk);
            }
            if (e.ChangedButton == MouseButton.Middle || e.ChangedButton == MouseButton.Right || Keyboard.IsKeyDown(Key.Space))
            {
                panFrom = pos;
                panStart = pos;
                CaptureMouse();
                return;
            }
            if (e.ChangedButton == MouseButton.Left && e.ClickCount == 2 && Selected != null && Selection.Count <= 1 && InsertVertexAt(pos)) return;
            if (e.ChangedButton != MouseButton.Left || Doc == null) return;

            bool ctrl = Keyboard.Modifiers.HasFlag(ModifierKeys.Control);

            // grab a hitbox vertex of the selected object
            if (Selected != null && Selection.Count <= 1 && !ctrl)
                for (int i = 0; i < Selected.colliders.Count; i++)
                {
                    var pts = Selected.ColliderPoints(i);
                    for (int k = 0; k < pts.Length; k++)
                        if ((ToScreen(pts[k]) - pos).Length < 7)
                        {
                            dragCollider = i; dragVertex = k; dragPoints = pts.ToArray();
                            CaptureMouse();
                            return;
                        }
                }

            var hit = PickAt(pos);
            if (ctrl || hit == null)
            {
                // area selection (Ctrl+drag anywhere, or a drag starting on nothing); a plain Ctrl+click
                // toggles the object under the cursor instead
                marqueeFrom = pos; marqueeTo = pos;
                pendingCtrlClick = ctrl ? hit : null;
                CaptureMouse();
                InvalidateVisual();
                return;
            }
            if (!Selection.Contains(hit)) SetSelection(new[] { hit }, hit);
            else if (hit != Selected) { Selected = hit; SelectionChanged?.Invoke(hit); }
            draggingObject = true;
            dragStartWorld = ToWorld(pos);
            dragOffset = new Vector();
            CaptureMouse();
            InvalidateVisual();
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            var pos = e.GetPosition(this);
            CursorMoved?.Invoke(ToWorld(pos));
            if (panFrom is Point from)
            {
                var d = pos - from;
                cam -= new Vector(d.X / zoom, -d.Y / zoom);
                panFrom = pos;
                InvalidateVisual();
                return;
            }
            if (marqueeFrom != null)
            {
                marqueeTo = pos;
                InvalidateVisual();
                return;
            }
            if (dragPoints != null)
            {
                var w = Snap(ToWorld(pos));
                if (Selected.ColliderKind(dragCollider) == "BoxCollider2D")
                {
                    // keep it a rectangle: move this corner, the opposite one stays
                    var opp = dragPoints[(dragVertex + 2) % 4];
                    double x0 = Math.Min(w.X, opp.X), x1 = Math.Max(w.X, opp.X), y0 = Math.Min(w.Y, opp.Y), y1 = Math.Max(w.Y, opp.Y);
                    dragPoints = new[] { new Point(x0, y0), new Point(x1, y0), new Point(x1, y1), new Point(x0, y1) };
                    dragVertex = Array.FindIndex(dragPoints, p => (p - w).Length < 1e-6);
                    if (dragVertex < 0) dragVertex = 0;
                }
                else dragPoints[dragVertex] = w;
                InvalidateVisual();
                return;
            }
            if (draggingObject && e.LeftButton == MouseButtonState.Pressed)
            {
                var w = ToWorld(pos);
                dragOffset = w - dragStartWorld;
                if (Keyboard.Modifiers.HasFlag(ModifierKeys.Shift)) dragOffset = new Vector(Math.Round(dragOffset.X), Math.Round(dragOffset.Y));
                InvalidateVisual();
            }
        }

        private static Point Snap(Point p) =>
            Keyboard.Modifiers.HasFlag(ModifierKeys.Shift) ? new Point(Math.Round(p.X * 2) / 2, Math.Round(p.Y * 2) / 2) : p;

        protected override void OnMouseUp(MouseButtonEventArgs e)
        {
            ReleaseMouseCapture();
            if (panFrom != null)
            {
                panFrom = null;
                if (pendingRemove is (int ri, int rk) && (e.GetPosition(this) - panStart).Length < 4) RemoveVertex(ri, rk);
                pendingRemove = null;
                return;
            }
            if (marqueeFrom is Point mf)
            {
                marqueeFrom = null;
                bool add = Keyboard.Modifiers.HasFlag(ModifierKeys.Shift);
                if ((marqueeTo - mf).Length < 4)
                {
                    // a click, not a drag
                    if (pendingCtrlClick != null)
                    {
                        var sel = Selection.ToList();
                        if (!sel.Remove(pendingCtrlClick)) sel.Add(pendingCtrlClick);
                        SetSelection(sel, sel.Contains(pendingCtrlClick) ? pendingCtrlClick : null);
                    }
                    else if (!add) SetSelection(Array.Empty<Node>());
                }
                else
                {
                    SelectArea(new Rect(ToWorld(mf), ToWorld(marqueeTo)), touching: marqueeTo.X < mf.X,
                               add: add || Keyboard.Modifiers.HasFlag(ModifierKeys.Control));
                }
                pendingCtrlClick = null;
                InvalidateVisual();
                return;
            }
            if (dragPoints != null && Selected != null)
            {
                var op = new EditOp { op = "collider", path = Selected.path, index = dragCollider, points = dragPoints.Select(p => new[] { R(p.X), R(p.Y) }).ToArray() };
                dragPoints = null; dragCollider = dragVertex = -1;
                OpsRequested?.Invoke(new List<EditOp> { op }, "hitbox");
                return;
            }
            if (draggingObject && Selected != null)
            {
                draggingObject = false;
                if (dragOffset.Length > 0.005)
                    OpsRequested?.Invoke(SelectionRoots().Select(n =>
                    {
                        var p = n.EffPos + dragOffset;
                        return new EditOp { op = "transform", path = n.path, x = R(p.X), y = R(p.Y) };
                    }).ToList(), "move");
                dragOffset = new Vector();
                InvalidateVisual();
            }
        }

        public static float R(double v) => (float)Math.Round(v, 2);

        // ---------- adding / removing hitbox points ----------

        private (int, int)? VertexAt(Point screen)
        {
            if (Selected == null) return null;
            for (int i = 0; i < Selected.colliders.Count; i++)
            {
                var pts = Selected.ColliderPoints(i);
                for (int k = 0; k < pts.Length; k++)
                    if ((ToScreen(pts[k]) - screen).Length < 7) return (i, k);
            }
            return null;
        }

        private void RemoveVertex(int i, int k)
        {
            string kind = Selected.ColliderKind(i);
            var pts = Selected.ColliderPoints(i).ToList();
            int min = kind == "EdgeCollider2D" ? 2 : 3;
            if (kind is "BoxCollider2D" or "CircleCollider2D") { Hint?.Invoke("Box and circle hitboxes keep their shape - use \"Convert to polygon\" in the properties first."); return; }
            if (pts.Count <= min) { Hint?.Invoke($"A {(kind == "EdgeCollider2D" ? "line" : "polygon")} hitbox needs at least {min} points."); return; }
            pts.RemoveAt(k);
            OpsRequested?.Invoke(new List<EditOp> { ColliderOp(i, pts) }, "hitbox");
        }

        // Double-click on an edge of the selected object's hitbox: a new point there.
        private bool InsertVertexAt(Point screen)
        {
            for (int i = 0; i < Selected.colliders.Count; i++)
            {
                var pts = Selected.ColliderPoints(i);
                bool closed = Selected.ColliderClosed(i);
                int segs = closed ? pts.Length : pts.Length - 1;
                for (int k = 0; k < segs; k++)
                {
                    Point a = ToScreen(pts[k]), b = ToScreen(pts[(k + 1) % pts.Length]);
                    if (DistToSegment(screen, a, b) > 7) continue;
                    string kind = Selected.ColliderKind(i);
                    if (kind is "BoxCollider2D" or "CircleCollider2D")
                    {
                        Hint?.Invoke("Box and circle hitboxes can't get extra points - use \"Convert to polygon\" in the properties first.");
                        return true;
                    }
                    var list = pts.ToList();
                    list.Insert(k + 1, Snap(ToWorld(screen)));
                    OpsRequested?.Invoke(new List<EditOp> { ColliderOp(i, list) }, "hitbox");
                    return true;
                }
            }
            return false;
        }

        private EditOp ColliderOp(int i, IEnumerable<Point> pts) =>
            new() { op = "collider", path = Selected.path, index = i, points = pts.Select(p => new[] { R(p.X), R(p.Y) }).ToArray() };

        // Area selection in world coordinates: objects fully inside the box, or (touching) any overlap.
        public void SelectArea(Rect box, bool touching, bool add)
        {
            var picked = Doc.Nodes.Where(n => Pickable(n) && (n.renderer?.image != null || n.colliders.Count > 0))
                .Where(n => { var r = WorldBounds(n); return !r.IsEmpty && (touching ? box.IntersectsWith(r) : box.Contains(r)); })
                .ToList();
            SetSelection(add ? Selection.Concat(picked) : picked);
        }

        // ---------- snapshot (for automated checks) ----------

        public BitmapSource RenderTo(int width, int height)
        {
            Measure(new Size(width, height));
            Arrange(new Rect(0, 0, width, height));
            UpdateLayout();
            var rtb = new RenderTargetBitmap(width, height, 96, 96, PixelFormats.Pbgra32);
            rtb.Render(this);
            return rtb;
        }

        public void LookAt(Point center, double pixelsPerUnit)
        {
            cam = center;
            zoom = pixelsPerUnit;
            InvalidateVisual();
        }
    }
}
