using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Rectangle = System.Windows.Shapes.Rectangle;

namespace HallownestEditor
{
    // The right pane of the new Object Library (the user's "Editor Changes", 2026-12-07):
    // - the room image (the original room, as rendered for the study: identity/data/rooms/<Room>.png) with the selected
    //   sprite's placements boxed;
    // - a small in-game map at the top right; clicking it opens the full map (FullMap) with every room that uses the
    //   sprite highlighted;
    // - "Show room" (or a double tap on Right arrow) opens that room in the editor with the sprite selected.
    public class RoomPreview : Grid
    {
        public static string RoomsDir => Path.Combine(Path.GetDirectoryName(Path.GetFullPath(Paths.LayoutFile)), "identity", "data", "rooms");
        static Dictionary<string, double> ppu;
        static double PpuOf(string room)
        {
            if (ppu == null)
            {
                ppu = new();
                var f = Path.Combine(RoomsDir, "ppu.txt");
                if (File.Exists(f))
                    foreach (var l in File.ReadAllLines(f))
                    {
                        var p = l.Split(' ');
                        if (p.Length == 2 && double.TryParse(p[1], System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out var v)) ppu[p[0]] = v;
                    }
            }
            return ppu.TryGetValue(room, out var x) ? x : 0;
        }

        public string Sprite { get; private set; }
        public string Room { get; private set; }
        public event Action<string, string> ShowRoomRequested;   // room, sprite
        public event Action MapRequested;

        readonly ComboBox roomBox = new() { MinWidth = 180, Margin = new Thickness(4) };
        readonly TextBlock info = new() { Foreground = Brushes.Silver, Margin = new Thickness(6, 2, 6, 2), TextWrapping = TextWrapping.Wrap };
        readonly Grid stage = new() { ClipToBounds = true, Background = new SolidColorBrush(Color.FromRgb(12, 13, 20)) };
        readonly Image roomImage = new() { Stretch = Stretch.Uniform };
        readonly Canvas boxes = new();
        readonly Grid picture = new();
        readonly MapCanvas mini = new() { Width = 190, Height = 130, Margin = new Thickness(6), HorizontalAlignment = HorizontalAlignment.Right, VerticalAlignment = VerticalAlignment.Top, Cursor = Cursors.Hand };

        public RoomPreview()
        {
            RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            var bar = new DockPanel { Background = new SolidColorBrush(Color.FromRgb(42, 46, 64)) };
            var show = new Button { Content = "Show room ▶", Margin = new Thickness(4), Padding = new Thickness(8, 2, 8, 2), FontWeight = FontWeights.SemiBold, ToolTip = "Open this room in the editor with the object selected (or double-tap Right arrow)" };
            show.Click += (_, _) => RequestShowRoom();
            DockPanel.SetDock(show, Dock.Right); bar.Children.Add(show);
            bar.Children.Add(new TextBlock { Text = "Room", Foreground = Brushes.Silver, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(6, 0, 2, 0) });
            bar.Children.Add(roomBox);
            roomBox.SelectionChanged += (_, _) => { if (roomBox.SelectedItem is string r && r != Room) ShowRoom(r); };
            SetRow(bar, 0); Children.Add(bar);

            picture.Children.Add(roomImage); picture.Children.Add(boxes);
            var view = new Viewbox { Stretch = Stretch.Uniform, Child = picture };
            stage.Children.Add(view);
            stage.Children.Add(mini);
            mini.MouseLeftButtonUp += (_, e) => { MapRequested?.Invoke(); e.Handled = true; };
            mini.ToolTip = "The in-game map: rooms using this object are highlighted. Click to open the full map.";
            SetRow(stage, 1); Children.Add(stage);
            SetRow(info, 2); Children.Add(info);
        }

        public void RequestShowRoom() { if (Room != null && Sprite != null) ShowRoomRequested?.Invoke(Room, Sprite); }

        public void ShowSprite(string sprite)
        {
            Sprite = sprite;
            var p = ObjectStore.Pic(sprite);
            var rooms = p?.Uses.Select(u => u.room).Distinct().OrderByDescending(r => p.Uses.Count(u => u.room == r)).ToList() ?? new();
            roomBox.ItemsSource = rooms;
            mini.Highlight = new HashSet<string>(rooms); mini.InvalidateVisual();
            if (rooms.Count == 0) { Room = null; roomImage.Source = null; boxes.Children.Clear(); info.Text = sprite == null ? "" : "Not placed in any exported room."; return; }
            ShowRoom(Room != null && rooms.Contains(Room) ? Room : rooms[0]);
        }

        public void ShowRoom(string room)
        {
            Room = room;
            if (roomBox.SelectedItem as string != room) roomBox.SelectedItem = room;
            mini.Current = room; mini.InvalidateVisual();
            boxes.Children.Clear(); roomImage.Source = null;
            string file = Path.Combine(RoomsDir, room + ".png");
            double k = PpuOf(room);
            var size = Library.RoomSizes.TryGetValue(room, out var sz) ? sz : null;
            if (!File.Exists(file) || k <= 0 || size == null)
            {
                info.Text = $"{room}: no room image yet (tools/identity/render-rooms.sh renders them).";
                return;
            }
            double fullW = size[0] * k, fullH = size[1] * k;
            int decodeW = (int)Math.Min(1800, fullW);
            var bmp = new BitmapImage();
            bmp.BeginInit(); bmp.UriSource = new Uri(file); bmp.DecodePixelWidth = decodeW; bmp.CacheOption = BitmapCacheOption.OnLoad; bmp.EndInit(); bmp.Freeze();
            roomImage.Source = bmp;
            double f = decodeW / fullW;                                   // decoded pixels per full-render pixel
            picture.Width = decodeW; picture.Height = fullH * f;
            boxes.Width = picture.Width; boxes.Height = picture.Height;
            var p = ObjectStore.Pic(Sprite);
            int n = 0;
            double stroke = Math.Max(2, picture.Width / 260);
            foreach (var u in p?.Uses.Where(u => u.room == room && u.rect != null) ?? Enumerable.Empty<Library.Use>())
            {
                double x0 = u.rect[0] * k * f, x1 = u.rect[2] * k * f, y0 = (size[1] - u.rect[3]) * k * f, y1 = (size[1] - u.rect[1]) * k * f;
                var r = new Rectangle { Width = Math.Max(4, x1 - x0), Height = Math.Max(4, y1 - y0), Stroke = Brushes.OrangeRed, StrokeThickness = stroke, Fill = new SolidColorBrush(Color.FromArgb(40, 255, 80, 40)) };
                Canvas.SetLeft(r, x0); Canvas.SetTop(r, y0); boxes.Children.Add(r); n++;
            }
            int rooms = p?.Uses.Select(u => u.room).Distinct().Count() ?? 0;
            string mapNote = MapCanvas.HasMap && !MapCanvas.OnMap(room) ? " · not on the game's map" : "";
            info.Text = $"{RoomTitles.Label(room)} ({Library.StyleOf(room)}{(Library.SubAreaOf(room) is string a ? " › " + a : "")}): {n} placement{(n == 1 ? "" : "s")} here · used in {rooms} room{(rooms == 1 ? "" : "s")}{mapNote}";
        }

        public MapCanvas Mini => mini;
    }

    // The in-game map: the game's own painted world map (mod dev command `exportmap` ->
    // HelloHallownest_export/map/map.png + map.json), the rooms that use the selected object tinted and outlined, the
    // previewed room outlined in white. Used small (thumbnail) and full size (FullMap: any room clickable, hover shows its
    // name). (The user, 2026-12-07: "do the game's painted map"; "the game map is not clickable".)
    public class MapCanvas : FrameworkElement
    {
        public HashSet<string> Highlight = new();
        public string Current;
        public bool Labels;
        public string Hover { get; private set; }
        public event Action<string> RoomClicked;
        public event Action<string> HoverChanged;

        static string Dir => System.IO.Path.Combine(Paths.ExportRoot, "map");
        static BitmapSource small, big; static double mapW, mapH; static List<(string room, Rect r)> pieces;
        static bool loaded;
        static void Load()
        {
            if (loaded) return; loaded = true; pieces = new();
            try
            {
                var j = System.Text.Json.JsonDocument.Parse(File.ReadAllText(System.IO.Path.Combine(Dir, "map.json"))).RootElement;
                mapW = j.GetProperty("width").GetDouble(); mapH = j.GetProperty("height").GetDouble();
                foreach (var r in j.GetProperty("rooms").EnumerateArray())
                {
                    string n = r.GetProperty("name").GetString();
                    // the map's own markers (arrows, pins, pop-up backboards) aren't rooms
                    if (n == "Map_Arrow" || n.StartsWith("pin_", StringComparison.OrdinalIgnoreCase) || n.StartsWith("pop_up")) continue;
                    double x0 = r.GetProperty("x0").GetDouble(), y0 = r.GetProperty("y0").GetDouble(), x1 = r.GetProperty("x1").GetDouble(), y1 = r.GetProperty("y1").GetDouble();
                    pieces.Add((RoomOf(n), new Rect(x0, y0, Math.Max(1, x1 - x0), Math.Max(1, y1 - y0))));
                }
                BitmapSource Decode(int w) { var b = new BitmapImage(); b.BeginInit(); b.UriSource = new Uri(System.IO.Path.Combine(Dir, "map.png")); b.DecodePixelWidth = w; b.CacheOption = BitmapCacheOption.OnLoad; b.EndInit(); b.Freeze(); return b; }
                small = Decode(700); big = Decode(3200);
            }
            catch (Exception) { pieces = new(); small = big = null; }
        }
        // Some rooms are drawn in several map pieces (Cliffs_01 + Cliffs_01_b, Fungus3_48_top/_bot/_left, ...): a piece
        // that isn't a room itself belongs to the room its name starts with.
        static string RoomOf(string piece)
        {
            if (Library.RoomSizes.ContainsKey(piece)) return piece;
            var m = System.Text.RegularExpressions.Regex.Match(piece, @"^(.*?)(_(b|c|d|bot|top|left|right|part_b))+(_\d+)?$");
            return m.Success && Library.RoomSizes.ContainsKey(m.Groups[1].Value) ? m.Groups[1].Value : piece;
        }
        public static bool HasMap { get { Load(); return big != null; } }
        public static bool OnMap(string room) { Load(); return pieces.Any(p => p.room == room); }

        double scale; Point offset;
        protected override void OnRender(DrawingContext dc)
        {
            Load();
            dc.DrawRectangle(new SolidColorBrush(Color.FromRgb(16, 17, 24)), new Pen(new SolidColorBrush(Color.FromRgb(80, 90, 130)), 1), new Rect(0, 0, ActualWidth, ActualHeight));
            if (big == null)
            {
                dc.DrawText(new FormattedText("The game's map hasn't been exported yet (tools/identity/exportmap.py).", System.Globalization.CultureInfo.InvariantCulture,
                    FlowDirection.LeftToRight, new Typeface("Segoe UI"), 11, Brushes.Silver, 1.0), new Point(6, 6));
                return;
            }
            double pad = 4;
            scale = Math.Min((ActualWidth - 2 * pad) / mapW, (ActualHeight - 2 * pad) / mapH);
            offset = new Point((ActualWidth - mapW * scale) / 2, (ActualHeight - mapH * scale) / 2);
            dc.DrawImage(Labels ? big : small, new Rect(offset.X, offset.Y, mapW * scale, mapH * scale));
            var fill = new SolidColorBrush(Color.FromArgb(110, 255, 120, 40)); var hi = new Pen(new SolidColorBrush(Color.FromRgb(255, 140, 60)), Labels ? 2.5 : 1.5);
            var cur = new Pen(Brushes.White, Labels ? 3 : 2); var hov = new Pen(new SolidColorBrush(Color.FromRgb(120, 220, 255)), 2);
            var labelled = new HashSet<string>();
            foreach (var (n, r) in pieces)
            {
                bool h = Highlight.Contains(n);
                if (!h && n != Current && n != Hover) continue;
                var sr = ToScreen(r);
                if (h) dc.DrawRectangle(fill, hi, sr);
                if (n == Hover) dc.DrawRectangle(null, hov, Inflate(sr, 1));
                if (n == Current) dc.DrawRectangle(null, cur, Inflate(sr, 2));
                if (Labels && h && labelled.Add(n))
                    dc.DrawText(new FormattedText(RoomTitles.NameOf(n) ?? n, System.Globalization.CultureInfo.InvariantCulture, FlowDirection.LeftToRight, new Typeface("Segoe UI"), 11, Brushes.White, 1.0), new Point(sr.X + 2, sr.Bottom + 1));
            }
        }
        static Rect Inflate(Rect r, double d) { r.Inflate(d, d); return r; }
        Rect ToScreen(Rect m) => new(offset.X + m.X * scale, offset.Y + m.Y * scale, Math.Max(2, m.Width * scale), Math.Max(2, m.Height * scale));

        public string RoomAt(Point at)
        {
            Load();
            // the smallest piece under the cursor (rooms overlap their area's background art)
            return pieces.Where(p => ToScreen(p.r).Contains(at)).OrderBy(p => p.r.Width * p.r.Height).Select(p => p.room).FirstOrDefault();
        }
        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            if (!Labels) return;
            var r = RoomAt(e.GetPosition(this));
            if (r != Hover) { Hover = r; HoverChanged?.Invoke(r); InvalidateVisual(); }
        }
        protected override void OnMouseLeave(MouseEventArgs e)
        {
            base.OnMouseLeave(e);
            if (Hover != null) { Hover = null; HoverChanged?.Invoke(null); InvalidateVisual(); }
        }
        protected override void OnMouseLeftButtonUp(MouseButtonEventArgs e)
        {
            base.OnMouseLeftButtonUp(e);
            if (RoomAt(e.GetPosition(this)) is string r) RoomClicked?.Invoke(r);
        }
    }

    // The full in-game map, shown over the library window. Any room can be clicked to preview it (highlighted: the rooms
    // that use the object). On the right, the rooms that aren't drawn on the game's map (houses, dreams, arenas) with
    // their readable names. Esc or the close button closes it.
    public class FullMap : Grid
    {
        public readonly MapCanvas Map = new() { Labels = true, Margin = new Thickness(20, 44, 10, 20), Cursor = Cursors.Hand };
        public event Action<string> RoomPicked;
        readonly TextBlock hover = new() { Foreground = new SolidColorBrush(Color.FromRgb(120, 220, 255)), FontSize = 14, Margin = new Thickness(20, 14, 0, 0), IsHitTestVisible = false, VerticalAlignment = VerticalAlignment.Top, HorizontalAlignment = HorizontalAlignment.Left };
        readonly StackPanel offList = new();
        public FullMap()
        {
            Background = new SolidColorBrush(Color.FromArgb(235, 8, 9, 14));
            Visibility = Visibility.Collapsed; Focusable = true;
            ColumnDefinitions.Add(new ColumnDefinition()); ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(330) });
            var close = new Button { Content = "✕ Close (Esc)", HorizontalAlignment = HorizontalAlignment.Right, VerticalAlignment = VerticalAlignment.Top, Margin = new Thickness(12), Padding = new Thickness(10, 3, 10, 3) };
            close.Click += (_, _) => Hide();
            Children.Add(Map);
            hover.Text = HintText; Children.Add(hover);   // never takes clicks (it used to cover the whole map)
            var side = new DockPanel { Margin = new Thickness(0, 44, 12, 20), Background = new SolidColorBrush(Color.FromRgb(20, 22, 32)) };
            var head = new TextBlock { Text = "Rooms not on the game's map", Foreground = Brushes.White, FontWeight = FontWeights.SemiBold, FontSize = 14, Margin = new Thickness(10, 8, 10, 4) };
            DockPanel.SetDock(head, Dock.Top); side.Children.Add(head);
            side.Children.Add(new ScrollViewer { VerticalScrollBarVisibility = ScrollBarVisibility.Auto, Content = offList });
            SetColumn(side, 1); Children.Add(side);
            SetColumn(close, 1); Children.Add(close);
            Map.RoomClicked += Pick;
            Map.HoverChanged += r => hover.Text = r == null ? HintText : RoomTitles.Label(r) + $"  ·  {Library.StyleOf(r)}" + (Map.Highlight.Contains(r) ? "  ·  uses this object" : "");
            KeyDown += (_, e) => { if (e.Key == Key.Escape) { Hide(); e.Handled = true; } };
        }
        const string HintText = "Orange: the rooms that use this object. Click any room to preview it.";
        void Pick(string room) { RoomPicked?.Invoke(room); Hide(); }

        public void Show(HashSet<string> highlight, string current)
        {
            Map.Highlight = highlight; Map.Current = current; Visibility = Visibility.Visible; Map.InvalidateVisual();
            BuildOffList(); Focus();
        }
        public void Hide() => Visibility = Visibility.Collapsed;

        void BuildOffList()
        {
            offList.Children.Clear();
            var rooms = Library.RoomSizes.Keys.Where(r => !MapCanvas.OnMap(r) && !(Paths.OriginalRooms && r.EndsWith("_custom"))).ToHashSet();
            var groups = RoomTitles.All.Where(x => rooms.Contains(x.scene)).GroupBy(x => x.group).Select(g => (g.Key, g.Select(x => x.scene).ToList())).ToList();
            var other = rooms.Where(r => RoomTitles.NameOf(r) == null).OrderBy(r => r).ToList();
            if (other.Count > 0) groups.Add(("Other", other));
            var used = rooms.Where(Map.Highlight.Contains).ToList();
            if (used.Count > 0) groups.Insert(0, ($"Use this object ({used.Count})", used.OrderBy(r => RoomTitles.NameOf(r) ?? r).ToList()));
            else offList.Children.Add(new TextBlock { Text = "None of these rooms use this object.", Foreground = Brushes.Gray, Margin = new Thickness(10, 2, 10, 6), FontStyle = FontStyles.Italic });
            foreach (var (g, list) in groups)
            {
                offList.Children.Add(new TextBlock { Text = g, Foreground = new SolidColorBrush(Color.FromRgb(255, 170, 80)), FontWeight = FontWeights.SemiBold, Margin = new Thickness(10, 10, 10, 2) });
                foreach (var r in list) offList.Children.Add(Row(r));
            }
        }
        FrameworkElement Row(string room)
        {
            bool h = Map.Highlight.Contains(room);
            var sp = new StackPanel { Orientation = Orientation.Horizontal };
            sp.Children.Add(new TextBlock { Text = (h ? "● " : "") + (RoomTitles.NameOf(room) ?? room), Foreground = h ? new SolidColorBrush(Color.FromRgb(255, 150, 70)) : Brushes.Gainsboro, FontWeight = h ? FontWeights.SemiBold : FontWeights.Normal });
            if (RoomTitles.NameOf(room) != null) sp.Children.Add(new TextBlock { Text = "  " + room, Foreground = Brushes.Gray, FontSize = 10, VerticalAlignment = VerticalAlignment.Center });
            var b = new Border { Child = sp, Padding = new Thickness(14, 2, 8, 2), Background = Brushes.Transparent, Cursor = Cursors.Hand, ToolTip = "Preview " + room,
                BorderBrush = room == Map.Current ? Brushes.White : Brushes.Transparent, BorderThickness = new Thickness(1) };
            b.MouseEnter += (_, _) => b.Background = new SolidColorBrush(Color.FromRgb(45, 50, 75));
            b.MouseLeave += (_, _) => b.Background = Brushes.Transparent;
            b.MouseLeftButtonUp += (_, _) => Pick(room);
            return b;
        }
    }
}
