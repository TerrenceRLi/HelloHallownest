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
            info.Text = $"{room} ({Library.StyleOf(room)}{(Library.SubAreaOf(room) is string a ? " › " + a : "")}): {n} placement{(n == 1 ? "" : "s")} here · used in {rooms} room{(rooms == 1 ? "" : "s")}";
        }

        public MapCanvas Mini => mini;
    }

    // The in-game map: every exported room as a rectangle at its world-map position (MapLayout), rooms that use the
    // selected object highlighted, the previewed room outlined. Used small (thumbnail) and full size (FullMap).
    public class MapCanvas : FrameworkElement
    {
        public HashSet<string> Highlight = new();
        public string Current;
        public bool Labels;
        public event Action<string> RoomClicked;
        Rect world; double scale; Point offset;

        protected override void OnRender(DrawingContext dc)
        {
            dc.DrawRectangle(new SolidColorBrush(Color.FromArgb(220, 16, 18, 28)), new Pen(new SolidColorBrush(Color.FromRgb(80, 90, 130)), 1), new Rect(0, 0, ActualWidth, ActualHeight));
            var pos = MapLayout.Positions; var rooms = MapLayout.Rooms;
            if (pos.Count == 0) return;
            double minX = double.MaxValue, minY = double.MaxValue, maxX = double.MinValue, maxY = double.MinValue;
            foreach (var (s, p) in pos)
            {
                if (!rooms.TryGetValue(s, out var ri)) continue;
                minX = Math.Min(minX, p.X); minY = Math.Min(minY, p.Y); maxX = Math.Max(maxX, p.X + ri.w); maxY = Math.Max(maxY, p.Y + ri.h);
            }
            world = new Rect(minX, minY, maxX - minX, maxY - minY);
            double pad = 6;
            scale = Math.Min((ActualWidth - 2 * pad) / world.Width, (ActualHeight - 2 * pad) / world.Height);
            offset = new Point(pad + (ActualWidth - 2 * pad - world.Width * scale) / 2, pad + (ActualHeight - 2 * pad - world.Height * scale) / 2);
            var dim = new SolidColorBrush(Color.FromRgb(70, 76, 100)); var hi = new SolidColorBrush(Color.FromRgb(255, 140, 60));
            var cur = new Pen(Brushes.White, Labels ? 2.5 : 1.5);
            foreach (var (s, p) in pos)
            {
                if (!rooms.TryGetValue(s, out var ri)) continue;
                var r = ToScreen(new Rect(p.X, p.Y, ri.w, ri.h));
                bool h = Highlight.Contains(s);
                dc.DrawRectangle(h ? hi : dim, s == Current ? cur : null, r);
                if (Labels && h && r.Width > 18)
                    dc.DrawText(new FormattedText(s, System.Globalization.CultureInfo.InvariantCulture, FlowDirection.LeftToRight, new Typeface("Segoe UI"), 10, Brushes.White, 1.0), new Point(r.X + 2, r.Y + 1));
            }
        }
        Rect ToScreen(Rect w) => new(offset.X + (w.X - world.X) * scale, offset.Y + (world.Bottom - w.Bottom) * scale, Math.Max(1, w.Width * scale), Math.Max(1, w.Height * scale));

        public string RoomAt(Point at)
        {
            foreach (var (s, p) in MapLayout.Positions)
                if (MapLayout.Rooms.TryGetValue(s, out var ri) && ToScreen(new Rect(p.X, p.Y, ri.w, ri.h)).Contains(at)) return s;
            return null;
        }
        protected override void OnMouseLeftButtonUp(MouseButtonEventArgs e)
        {
            base.OnMouseLeftButtonUp(e);
            if (RoomAt(e.GetPosition(this)) is string r) RoomClicked?.Invoke(r);
        }
    }

    // The full in-game map, shown over the library window: Esc or the close button closes it; a click on a highlighted
    // room shows that room in the preview and closes the map.
    public class FullMap : Grid
    {
        public readonly MapCanvas Map = new() { Labels = true, Margin = new Thickness(20, 44, 20, 20), Cursor = Cursors.Hand };
        public event Action<string> RoomPicked;
        public FullMap()
        {
            Background = new SolidColorBrush(Color.FromArgb(235, 8, 9, 14));
            Visibility = Visibility.Collapsed; Focusable = true;
            var close = new Button { Content = "✕ Close (Esc)", HorizontalAlignment = HorizontalAlignment.Right, VerticalAlignment = VerticalAlignment.Top, Margin = new Thickness(12), Padding = new Thickness(10, 3, 10, 3) };
            close.Click += (_, _) => Hide();
            Children.Add(Map); Children.Add(close);
            Children.Add(new TextBlock { Text = "Highlighted: the rooms that use this object. Click one to preview it.", Foreground = Brushes.Silver, Margin = new Thickness(20, 16, 0, 0) });
            Map.RoomClicked += r => { if (Map.Highlight.Contains(r)) { RoomPicked?.Invoke(r); Hide(); } };
            KeyDown += (_, e) => { if (e.Key == Key.Escape) { Hide(); e.Handled = true; } };
        }
        public void Show(HashSet<string> highlight, string current)
        {
            Map.Highlight = highlight; Map.Current = current; Visibility = Visibility.Visible; Map.InvalidateVisual(); Focus();
        }
        public void Hide() => Visibility = Visibility.Collapsed;
    }
}
