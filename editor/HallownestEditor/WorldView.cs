using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace HallownestEditor
{
    // All exported rooms on the world map (MapLayout) with every transition between them:
    //   green line  = two-way (each gate leads to the other)
    //   orange arrow = one-way (the gate over there leads somewhere else)
    //   red stub     = leads to a room that isn't exported, or to a gate that doesn't exist
    // Drag a room to move it on the map; drag from a gate onto another gate to connect them both ways
    // (Shift: one way only); double-click a gate to type its destination, double-click a room to edit it.
    // Changes are saved right away and go into the world map's own undo history (WorldEdits).
    public class WorldView : FrameworkElement
    {
        public event Action<string> Hint;
        public event Action<string> RoomOpened;
        public event Action<string, MapLayout.GateRect> GateEdit;   // MainWindow asks for the destination
        public event Action<string> Changed;                       // a change was made (label)
        public event Action<Rect> RoomDrawn;                       // New room tool: the rectangle drawn (world, whole units)

        // New room tool: drag a rectangle anywhere (whole units) instead of moving rooms / linking gates
        public bool DrawRoom { get => drawRoom; set { drawRoom = value; Cursor = value ? Cursors.Cross : Cursors.Arrow; InvalidateVisual(); } }
        private bool drawRoom;
        private Point? drawFrom, drawTo;   // world

        public bool ShowPictures { get; set; } = true;
        public bool Synchronous;   // tests/screenshots: load existing room pictures at once, make none
        private Point center;
        private double zoom = 1;
        private bool fitted;

        private enum DragKind { None, Pan, Room, Link }
        private DragKind drag;
        private bool dragging;                 // moved past the threshold
        private Point press, last;
        private string dragRoom;
        private Vector dragBy;
        private (string scene, MapLayout.GateRect g) linkFrom;
        private (string scene, MapLayout.GateRect g)? hoverGate;
        private string hoverRoom, hoverRefresh;
        private const double DragThreshold = 5;

        private readonly Dictionary<string, BitmapSource> flats = new();
        private readonly HashSet<string> flatTried = new();
        private readonly Queue<string> flatQueue = new();
        private bool flatBusy;

        public WorldView()
        {
            Focusable = true;
            ClipToBounds = true;
        }

        public double Zoom => zoom;

        // ---------- coordinates (world: y up; screen: y down) ----------

        private Point S(Point w) => new((w.X - center.X) * zoom + ActualWidth / 2, ActualHeight / 2 - (w.Y - center.Y) * zoom);
        private Point Wld(Point s) => new((s.X - ActualWidth / 2) / zoom + center.X, center.Y - (s.Y - ActualHeight / 2) / zoom);

        private Point RoomPos(string scene)
        {
            var p = P.TryGetValue(scene, out var pos) ? pos : new Point();
            return scene == dragRoom && dragging ? p + dragBy : p;
        }

        private Rect RoomWorldRect(string scene)
        {
            var r = R.GetValueOrDefault(scene);
            var p = RoomPos(scene);
            return new Rect(p.X, p.Y, Math.Max(1, r?.w ?? 1), Math.Max(1, r?.h ?? 1));
        }

        private Rect ScreenRect(Rect world) => new(S(new Point(world.Left, world.Bottom)), S(new Point(world.Right, world.Top)));

        private Rect GateWorldRect(string scene, MapLayout.GateRect g)
        {
            var p = RoomPos(scene);
            double cx = p.X + g.Cx, cy = p.Y + g.Cy;
            double w = Math.Max(g.x1 - g.x0, 1.5), h = Math.Max(g.y1 - g.y0, 1.5);
            return new Rect(cx - w / 2, cy - h / 2, w, h);
        }

        private Point GateCenter(string scene, MapLayout.GateRect g)
        {
            var p = RoomPos(scene);
            return new Point(p.X + g.Cx, p.Y + g.Cy);
        }

        // big rooms first, so smaller ones overlapping them stay visible and clickable
        // The map as of the last Reload: asking MapLayout for every room and gate on each frame and mouse move
        // checked all export files each time (675 ms per mouse move with 46 rooms).
        private IReadOnlyDictionary<string, MapLayout.RoomInfo> rooms = new Dictionary<string, MapLayout.RoomInfo>();
        private Dictionary<string, Point> positions = new();
        private List<string> order = new();
        private IReadOnlyDictionary<string, MapLayout.RoomInfo> R { get { if (!loaded) Reload(); return rooms; } }
        private Dictionary<string, Point> P { get { if (!loaded) Reload(); return positions; } }
        private bool loaded;

        // Takes the map again (after a change: a move, a connection, undo/redo, a new room).
        public void Reload()
        {
            MapLayout.Invalidate();
            rooms = MapLayout.Rooms;
            positions = new Dictionary<string, Point>(MapLayout.Positions);
            loaded = true;
            order = rooms.Values.Where(r => positions.ContainsKey(r.scene)).OrderByDescending(r => r.w * r.h).ThenBy(r => r.scene).Select(r => r.scene).ToList();
            hoverGate = null; hoverRoom = null;
        }

        private List<string> DrawOrder() { if (!loaded) Reload(); return order; }

        public void Fit()
        {
            var rooms = DrawOrder();
            if (rooms.Count == 0 || ActualWidth < 10) return;
            var all = rooms.Select(RoomWorldRect).Aggregate(Rect.Union);
            zoom = Math.Max(0.02, Math.Min(ActualWidth / all.Width, ActualHeight / all.Height) * 0.92);
            center = new Point(all.Left + all.Width / 2, all.Top + all.Height / 2);
            fitted = true;
            InvalidateVisual();
        }

        // Look at one room (zoomed so it fills about a third of the view).
        public void Focus(string scene)
        {
            if (!P.ContainsKey(scene) || ActualWidth < 10) return;
            var r = RoomWorldRect(scene);
            center = new Point(r.Left + r.Width / 2, r.Top + r.Height / 2);
            zoom = Math.Max(0.05, Math.Min(ActualWidth / (r.Width * 3), ActualHeight / (r.Height * 3)));
            fitted = true;
            InvalidateVisual();
        }

        public void Refresh() { Reload(); InvalidateVisual(); }

        public void LookAt(Point worldCenter, double pxPerUnit) { center = worldCenter; zoom = pxPerUnit; fitted = true; InvalidateVisual(); }

        // ---------- pictures of the rooms ----------

        private readonly HashSet<string> flatRequested = new(), flatMaking = new();
        private static readonly System.Threading.SemaphoreSlim oneAtATime = new(1, 1);

        // Only pictures that exist are shown (made earlier by the room view, or with a room's ⟳ button); they're
        // loaded off the UI thread, at most 1024 px wide.
        private BitmapSource Flat(string scene)
        {
            if (flats.TryGetValue(scene, out var b)) return b;
            if (Synchronous) return flats[scene] = LoadExisting(scene);
            if (flatRequested.Add(scene))
                System.Threading.Tasks.Task.Run(() => LoadExisting(scene)).ContinueWith(t =>
                    Dispatcher.BeginInvoke(new Action(() => { flats[scene] = t.Result; InvalidateVisual(); })));
            return null;
        }

        private static BitmapSource LoadExisting(string scene)
        {
            if (!Neighbors.HasOverview(scene)) return null;
            var path = Neighbors.FlatPath(scene);
            try
            {
                var bi = new BitmapImage();
                bi.BeginInit();
                bi.CacheOption = BitmapCacheOption.OnLoad;
                bi.CreateOptions = BitmapCreateOptions.IgnoreImageCache;
                bi.UriSource = new Uri(path);
                using (var f = File.OpenRead(path))
                {
                    var frame = BitmapDecoder.Create(f, BitmapCreateOptions.DelayCreation, BitmapCacheOption.None).Frames[0];
                    if (frame.PixelWidth > 1024) bi.DecodePixelWidth = 1024;
                }
                bi.EndInit();
                bi.Freeze();
                return bi;
            }
            catch { return null; }
        }

        // ⟳ on a room: make its picture again (with its saved edits), in a separate process like the room view does.
        public async void RefreshPicture(string scene)
        {
            if (!flatMaking.Add(scene)) return;
            InvalidateVisual();
            Hint?.Invoke($"Waiting to make the picture of {scene}...");
            await oneAtATime.WaitAsync();   // each picture is a whole room loaded in another process: one at a time
            try
            {
                Hint?.Invoke($"Making the picture of {scene}...");
                await Neighbors.RemakeFlat(scene);
                var img = await System.Threading.Tasks.Task.Run(() => LoadExisting(scene));
                flats[scene] = img;
                Hint?.Invoke(img != null ? $"Picture of {scene} updated." : $"Couldn't make the picture of {scene}.");
            }
            finally { oneAtATime.Release(); flatMaking.Remove(scene); InvalidateVisual(); }
        }

        // the ⟳ button in a room's top-right corner (screen), when the room is big enough on screen
        private Rect RefreshButton(Rect roomScreen) => roomScreen.Width < 50 || roomScreen.Height < 24 ? Rect.Empty : new Rect(roomScreen.Right - 20, roomScreen.Top + 2, 18, 18);

        private string RefreshButtonAt(Point s)
        {
            var order = DrawOrder();
            for (int i = order.Count - 1; i >= 0; i--)
            {
                var r = ScreenRect(RoomWorldRect(order[i]));
                if (RefreshButton(r).Contains(s)) return order[i];
                if (r.Contains(s)) return null;
            }
            return null;
        }

        // ---------- drawing ----------

        private static readonly Brush Back = Frozen(new SolidColorBrush(Color.FromRgb(0x15, 0x17, 0x1F)));
        private static readonly Brush RoomFill = Frozen(new SolidColorBrush(Color.FromRgb(0x26, 0x2A, 0x3A)));
        private static readonly Pen RoomPen = FrozenPen(Color.FromRgb(0x55, 0x5A, 0x70), 1);
        private static readonly Pen RoomHoverPen = FrozenPen(Color.FromRgb(0xFF, 0xCC, 0x66), 2);
        private static readonly Pen TwoWayPen = FrozenPen(Color.FromRgb(0x66, 0xDD, 0x66), 2);
        private static readonly Pen OneWayPen = FrozenPen(Color.FromRgb(0xFF, 0x99, 0x44), 2);
        private static readonly Pen BrokenPen = FrozenPen(Color.FromRgb(0xFF, 0x55, 0x55), 2, dashed: true);
        private static readonly Pen LinkPen = FrozenPen(Colors.White, 2, dashed: true);
        private static readonly Brush GateFill = Frozen(new SolidColorBrush(Color.FromRgb(0xFF, 0xCC, 0x44)));
        private static readonly Brush GateEditedFill = Frozen(new SolidColorBrush(Color.FromRgb(0x44, 0xCC, 0xFF)));
        private static readonly Brush GateHoverFill = Brushes.White;
        private static readonly Brush Label = Frozen(new SolidColorBrush(Color.FromRgb(0xDD, 0xDD, 0xEE)));
        private static readonly Brush LabelBack = Frozen(new SolidColorBrush(Color.FromArgb(0xB0, 0x15, 0x17, 0x1F)));
        private static readonly Typeface Font = new("Segoe UI");

        private static Brush Frozen(Brush b) { b.Freeze(); return b; }
        private static Pen FrozenPen(Color c, double w, bool dashed = false)
        {
            var p = new Pen(new SolidColorBrush(c), w);
            if (dashed) p.DashStyle = new DashStyle(new double[] { 3, 2 }, 0);
            p.Freeze();
            return p;
        }

        private FormattedText Text(string s, double size, Brush b) =>
            new(s, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, Font, size, b, 1.0);

        protected override void OnRender(DrawingContext dc)
        {
            var view = new Rect(0, 0, ActualWidth, ActualHeight);
            dc.DrawRectangle(Back, null, view);
            if (!fitted && ActualWidth > 10) Fit();
            var order = DrawOrder();

            // rooms
            foreach (var scene in order)
            {
                var r = ScreenRect(RoomWorldRect(scene));
                if (!r.IntersectsWith(view)) continue;
                dc.DrawRectangle(RoomFill, null, r);
                var img = ShowPictures && r.Width > 40 ? Flat(scene) : null;
                if (img != null) dc.DrawImage(img, r);
                dc.DrawRectangle(null, scene == hoverRoom || scene == dragRoom && dragging ? RoomHoverPen : RoomPen, r);
                var rb = RefreshButton(r);
                if (!rb.IsEmpty)
                {
                    bool making = flatMaking.Contains(scene);
                    dc.DrawRoundedRectangle(LabelBack, RoomPen, rb, 3, 3);
                    var t = Text(making ? "…" : "⟳", 12, scene == hoverRefresh ? Brushes.White : Label);
                    dc.DrawText(t, new Point(rb.X + (rb.Width - t.Width) / 2, rb.Y + (rb.Height - t.Height) / 2));
                    if (ShowPictures && img == null && flats.ContainsKey(scene) && !making && r.Width > 160)
                        Tag(dc, new Point(r.Left + 3, r.Top + 20), "no picture yet - ⟳ makes it", Brushes.Gray, 10);
                }
            }

            // transitions
            var rooms = R;
            foreach (var scene in order)
            {
                foreach (var g in rooms[scene].gates)
                {
                    if (string.IsNullOrEmpty(g.target)) continue;
                    var a = S(GateCenter(scene, g));
                    if (!rooms.TryGetValue(g.target, out var dst) || !P.ContainsKey(g.target))
                    {
                        Stub(dc, a, g, $"→ {g.target}:{g.entry}");
                        continue;
                    }
                    var b = dst.gates.FirstOrDefault(x => x.name == g.entry);
                    if (b == null)
                    {
                        var c = S(new Point(RoomWorldRect(g.target).Left + RoomWorldRect(g.target).Width / 2, RoomWorldRect(g.target).Top + RoomWorldRect(g.target).Height / 2));
                        dc.DrawLine(BrokenPen, a, c);
                        Tag(dc, Mid(a, c), $"{g.target} has no gate '{g.entry}'", Brushes.Salmon);
                        continue;
                    }
                    var bp = S(GateCenter(g.target, b));
                    bool twoWay = b.target == scene && b.entry == g.name;
                    if (twoWay)
                    {
                        // once per pair
                        if (string.CompareOrdinal(scene + ":" + g.name, g.target + ":" + b.name) > 0) continue;
                        dc.DrawLine(TwoWayPen, a, bp);
                    }
                    else
                    {
                        dc.DrawLine(OneWayPen, a, bp);
                        Arrow(dc, a, bp, OneWayPen);
                    }
                }
            }

            // gates (on top)
            foreach (var scene in order)
            {
                foreach (var g in rooms[scene].gates)
                {
                    var r = ScreenRect(GateWorldRect(scene, g));
                    if (r.Width < 6) r.Inflate((6 - r.Width) / 2, 0);
                    if (r.Height < 6) r.Inflate(0, (6 - r.Height) / 2);
                    if (!r.IntersectsWith(view)) continue;
                    bool hover = hoverGate is { } h && h.scene == scene && h.g == g || drag == DragKind.Link && linkFrom.scene == scene && linkFrom.g == g;
                    dc.DrawRectangle(hover ? GateHoverFill : g.Edited ? GateEditedFill : GateFill, null, r);
                    if (zoom > 6) Tag(dc, new Point(r.Right + 2, r.Top - 2), g.name, Label, 10);
                }
            }

            // room names
            foreach (var scene in order)
            {
                var r = ScreenRect(RoomWorldRect(scene));
                if (!r.IntersectsWith(view) || r.Width < 30) continue;
                double size = Math.Clamp(r.Width / 14, 9, 14);
                Tag(dc, new Point(r.Left + 3, r.Top + 2), scene, Label, size);
            }

            // the new room being drawn
            if (DrawnRect() is Rect nr && !nr.IsEmpty)
            {
                var sr = ScreenRect(nr);
                dc.DrawRectangle(new SolidColorBrush(Color.FromArgb(50, 0x66, 0xDD, 0x66)), LinkPen, sr);
                Tag(dc, new Point(sr.Left + 3, sr.Top + 2), $"new room {nr.Width:0} x {nr.Height:0}", Label, 12);
            }

            // the connection being dragged
            if (drag == DragKind.Link && dragging)
            {
                var a = S(GateCenter(linkFrom.scene, linkFrom.g));
                var b = hoverGate is { } h ? S(GateCenter(h.scene, h.g)) : last;
                dc.DrawLine(LinkPen, a, b);
            }

            Legend(dc);
        }

        private void Legend(DrawingContext dc)
        {
            var lines = new (Pen pen, Brush fill, string text)[]
            {
                (TwoWayPen, null, "two-way"), (OneWayPen, null, "one-way"), (BrokenPen, null, "leads nowhere on this map"),
                (null, GateFill, "game's transition"), (null, GateEditedFill, "changed / made in the editor"),
            };
            double y = 8;
            dc.DrawRectangle(LabelBack, null, new Rect(6, 4, 200, lines.Length * 16 + 8));
            foreach (var (pen, fill, text) in lines)
            {
                if (pen != null) dc.DrawLine(pen, new Point(12, y + 8), new Point(36, y + 8));
                else dc.DrawRectangle(fill, null, new Rect(20, y + 4, 8, 8));
                dc.DrawText(Text(text, 11, Label), new Point(42, y));
                y += 16;
            }
        }

        private static Point Mid(Point a, Point b) => new((a.X + b.X) / 2, (a.Y + b.Y) / 2);

        private void Tag(DrawingContext dc, Point at, string s, Brush b, double size = 11)
        {
            var t = Text(s, size, b);
            dc.DrawRectangle(LabelBack, null, new Rect(at.X - 1, at.Y, t.Width + 2, t.Height));
            dc.DrawText(t, at);
        }

        private void Stub(DrawingContext dc, Point a, MapLayout.GateRect g, string text)
        {
            var dir = g.Side switch { "left" => new Vector(-1, 0), "right" => new Vector(1, 0), "top" => new Vector(0, -1), "bot" => new Vector(0, 1), _ => new Vector(1, 0) };
            var b = a + dir * 30;
            dc.DrawLine(BrokenPen, a, b);
            if (zoom > 2 || hoverGate is { } h && h.g == g) Tag(dc, b + new Vector(2, -7), text, Brushes.Salmon, 10);
        }

        private static void Arrow(DrawingContext dc, Point a, Point b, Pen pen)
        {
            var d = b - a;
            if (d.Length < 12) return;
            d.Normalize();
            var tip = b - d * 4;
            var n = new Vector(-d.Y, d.X);
            dc.DrawLine(pen, tip, tip - d * 10 + n * 5);
            dc.DrawLine(pen, tip, tip - d * 10 - n * 5);
        }

        // ---------- hit testing ----------

        private (string scene, MapLayout.GateRect g)? GateAt(Point s)
        {
            var order = DrawOrder();
            for (int i = order.Count - 1; i >= 0; i--)
            {
                foreach (var g in R[order[i]].gates)
                {
                    var r = ScreenRect(GateWorldRect(order[i], g));
                    r.Inflate(Math.Max(4, (8 - r.Width) / 2), Math.Max(4, (8 - r.Height) / 2));
                    if (r.Contains(s)) return (order[i], g);
                }
            }
            return null;
        }

        private string RoomAt(Point s)
        {
            var order = DrawOrder();
            for (int i = order.Count - 1; i >= 0; i--)
                if (ScreenRect(RoomWorldRect(order[i])).Contains(s)) return order[i];
            return null;
        }

        private string Describe(string scene, MapLayout.GateRect g)
        {
            string where = $"{scene}:{g.name} → {g.target}:{g.entry}";
            var rooms = R;
            string kind = !rooms.TryGetValue(g.target ?? "", out var dst) ? "  (room not exported - not on this map)"
                        : dst.gates.FirstOrDefault(x => x.name == g.entry) is not MapLayout.GateRect b ? "  (no such gate there)"
                        : b.target == scene && b.entry == g.name ? "  (two-way)" : $"  (one-way: {g.entry} leads to {b.target}:{b.entry})";
            string changed = g.madeId != null ? " · made in the editor" : g.Edited ? $" · changed (game: {g.baseTarget}:{g.baseEntry})" : "";
            return where + kind + changed;
        }

        // ---------- mouse ----------

        protected override void OnMouseWheel(MouseWheelEventArgs e)
        {
            var s = e.GetPosition(this);
            var before = Wld(s);
            zoom = Math.Clamp(zoom * (e.Delta > 0 ? 1.2 : 1 / 1.2), 0.02, 200);
            var after = Wld(s);
            center += before - after;
            InvalidateVisual();
            e.Handled = true;
        }

        private static Point Whole(Point w) => new(Math.Round(w.X), Math.Round(w.Y));
        private Rect DrawnRect() => drawFrom is Point a && drawTo is Point b ? new Rect(a, b) : Rect.Empty;

        protected override void OnMouseDown(MouseButtonEventArgs e)
        {
            Focus();
            var s = e.GetPosition(this);
            press = last = s;
            dragging = false;
            if (drawRoom && e.ChangedButton == MouseButton.Left)
            {
                drawFrom = drawTo = Whole(Wld(s));
                CaptureMouse();
                e.Handled = true;
                return;
            }
            if (e.ChangedButton == MouseButton.Left && RefreshButtonAt(s) is string refresh) { RefreshPicture(refresh); e.Handled = true; return; }
            var gate = GateAt(s);
            var room = gate == null ? RoomAt(s) : null;
            if (e.ChangedButton == MouseButton.Right && gate == null && room != null)
            {
                ShowRoomMenu(room);
                e.Handled = true;
                return;
            }
            if (e.ChangedButton == MouseButton.Left && e.ClickCount == 2)
            {
                drag = DragKind.None;
                if (gate is { } g2) GateEdit?.Invoke(g2.scene, g2.g);
                else if (room != null) RoomOpened?.Invoke(room);
                e.Handled = true;
                return;
            }
            if (e.ChangedButton == MouseButton.Right && gate is { } gr)
            {
                ShowGateMenu(gr.scene, gr.g);
                e.Handled = true;
                return;
            }
            if (e.ChangedButton == MouseButton.Left && gate is { } g)
            {
                drag = DragKind.Link; linkFrom = g;
                Hint?.Invoke(Describe(g.scene, g.g) + "   ·  drag onto another gate to connect them (Shift: one way)");
            }
            else if (e.ChangedButton == MouseButton.Left && room != null) { drag = DragKind.Room; dragRoom = room; dragBy = new Vector(); }
            else drag = DragKind.Pan;
            CaptureMouse();
            e.Handled = true;
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            var s = e.GetPosition(this);
            if (drawFrom != null)
            {
                drawTo = Whole(Wld(s));
                var r = DrawnRect();
                Hint?.Invoke($"New room {r.Width:0} x {r.Height:0}" + (r.Width < 30 || r.Height < 17 ? "  (at least 30 x 17 - one screen; it will be enlarged)" : "") + "  ·  Esc: cancel");
                InvalidateVisual();
                return;
            }
            if (drag != DragKind.None && !dragging && (s - press).Length >= DragThreshold) dragging = true;
            switch (drag)
            {
                case DragKind.Pan:
                    center -= new Vector((s.X - last.X) / zoom, -(s.Y - last.Y) / zoom);
                    break;
                case DragKind.Room when dragging:
                    dragBy = new Vector((s.X - press.X) / zoom, -(s.Y - press.Y) / zoom);
                    if (Keyboard.Modifiers.HasFlag(ModifierKeys.Shift)) dragBy = new Vector(Math.Round(dragBy.X), Math.Round(dragBy.Y));
                    Hint?.Invoke($"Moving {dragRoom} by ({dragBy.X:0.##}, {dragBy.Y:0.##})  ·  Shift: whole units · Esc: cancel");
                    break;
            }
            last = s;
            var gate = drag is DragKind.Pan or DragKind.Room && dragging ? null : GateAt(s);
            if (drag == DragKind.Link && gate is { } same && same.scene == linkFrom.scene && same.g == linkFrom.g) gate = null;
            string room = gate == null && drag != DragKind.Link ? RoomAt(s) : null;
            string refresh = drag == DragKind.None ? RefreshButtonAt(s) : null;
            bool changed = !Equals(gate, hoverGate) || room != hoverRoom || refresh != hoverRefresh;
            hoverRefresh = refresh;
            hoverGate = gate; hoverRoom = drag == DragKind.Room && dragging ? dragRoom : room;
            if (drag == DragKind.None && changed)
                Hint?.Invoke(refresh != null ? $"Make the picture of {refresh} again (with its saved edits)"
                            : gate is { } h ? Describe(h.scene, h.g) + "   ·  drag to another gate: connect · double-click: type destination · right-click: more"
                            : room != null ? $"{room}  ·  drag: move it on the map · double-click: edit the room · right-click: more" : "");
            if (drag == DragKind.Link && dragging)
                Hint?.Invoke(gate is { } t ? $"Release: {linkFrom.scene}:{linkFrom.g.name} ⇄ {t.scene}:{t.g.name}" + (Keyboard.Modifiers.HasFlag(ModifierKeys.Shift) ? " (one way)" : " (both ways; Shift: one way)")
                                           : "Drop on another gate to connect · Esc: cancel");
            Cursor = drawRoom ? Cursors.Cross : refresh != null ? Cursors.Hand : drag == DragKind.Pan && dragging ? Cursors.ScrollAll : gate != null || drag == DragKind.Link ? Cursors.Cross : room != null || drag == DragKind.Room ? Cursors.SizeAll : Cursors.Arrow;
            if (changed || dragging) InvalidateVisual();   // a still picture needs no redraw
        }

        protected override void OnMouseUp(MouseButtonEventArgs e)
        {
            var s = e.GetPosition(this);
            if (drawFrom != null)
            {
                var r = DrawnRect();
                drawFrom = drawTo = null;
                if (IsMouseCaptured) ReleaseMouseCapture();
                InvalidateVisual();
                if (r.Width >= 1 && r.Height >= 1) RoomDrawn?.Invoke(r);
                e.Handled = true;
                return;
            }
            bool shift = Keyboard.Modifiers.HasFlag(ModifierKeys.Shift);
            if (drag == DragKind.Link && dragging && GateAt(s) is { } to && !(to.scene == linkFrom.scene && to.g == linkFrom.g))
                Changed?.Invoke(WorldEdits.Connect(linkFrom.scene, linkFrom.g, to.scene, to.g, bothWays: !shift));
            else if (drag == DragKind.Room && dragging && dragBy.Length > 1e-6)
            {
                var from = P[dragRoom];
                Changed?.Invoke(WorldEdits.MoveRoom(dragRoom, from + dragBy));
            }
            EndDrag();
            e.Handled = true;
        }

        public void CancelDrag()
        {
            if (drawFrom != null) { drawFrom = drawTo = null; if (IsMouseCaptured) ReleaseMouseCapture(); InvalidateVisual(); Hint?.Invoke("Cancelled."); return; }
            if (drag == DragKind.None) return;
            EndDrag();
            Hint?.Invoke("Cancelled.");
        }

        private void EndDrag()
        {
            drag = DragKind.None; dragging = false; dragRoom = null; dragBy = new Vector();
            if (IsMouseCaptured) ReleaseMouseCapture();
            InvalidateVisual();
        }

        private void ShowRoomMenu(string scene)
        {
            var menu = new ContextMenu();
            menu.Items.Add(new MenuItem { Header = scene, IsEnabled = false });
            menu.Items.Add(new Separator());
            var pic = new MenuItem { Header = "Refresh picture" }; pic.Click += (_, _) => RefreshPicture(scene); menu.Items.Add(pic);
            var open = new MenuItem { Header = "Edit room" }; open.Click += (_, _) => RoomOpened?.Invoke(scene); menu.Items.Add(open);
            menu.IsOpen = true;
        }

        public void MakeMissingPictures()
        {
            foreach (var scene in DrawOrder().Where(sc => !Neighbors.HasOverview(sc)).ToList()) RefreshPicture(scene);
        }

        private void ShowGateMenu(string scene, MapLayout.GateRect g)
        {
            var menu = new ContextMenu();
            var head = new MenuItem { Header = $"{scene}:{g.name} → {g.target}:{g.entry}", IsEnabled = false };
            var edit = new MenuItem { Header = "Change destination…" };
            edit.Click += (_, _) => GateEdit?.Invoke(scene, g);
            var reset = new MenuItem { Header = g.madeId == null ? $"Back to the game's own ({g.baseTarget}:{g.baseEntry})" : "Back to the game's own (made in the editor: none)", IsEnabled = g.madeId == null && g.Edited };
            reset.Click += (_, _) => Changed?.Invoke(WorldEdits.ResetToGame(scene, g));
            var open = new MenuItem { Header = $"Edit room {scene}" };
            open.Click += (_, _) => RoomOpened?.Invoke(scene);
            var go = new MenuItem { Header = $"Go to {g.target}", IsEnabled = P.ContainsKey(g.target ?? "") };
            go.Click += (_, _) => Focus(g.target);
            menu.Items.Add(head); menu.Items.Add(new Separator()); menu.Items.Add(edit); menu.Items.Add(reset); menu.Items.Add(go); menu.Items.Add(open);
            menu.IsOpen = true;
        }

        // ---------- tests ----------

        internal void TestHover(Point s) { var g = GateAt(s); if (g == null) RoomAt(s); }

        public BitmapSource RenderTo(int w, int h)
        {
            Measure(new Size(w, h)); Arrange(new Rect(0, 0, w, h)); UpdateLayout();
            var bmp = new RenderTargetBitmap(w, h, 96, 96, PixelFormats.Pbgra32);
            bmp.Render(this);
            return bmp;
        }
    }
}
