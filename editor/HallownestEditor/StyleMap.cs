using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace HallownestEditor
{
    // Style mapping (Library > Style mapping). A row is one object with a picture per style ("Wall A": a Crossroads
    // wall, its Greenpath counterpart, ...). Each cell may carry an edit (rotation, scale, crop) made in the edit
    // screen. Styles that come from rooms (Library.Styles: Crossroads, Greenpath, Fog Canyon) contain the pictures
    // visible in their rooms; the user can add styles, add pictures to a style and delete pictures from one.
    // "Reskin rooms": in the chosen rooms every picture that isn't in the target style becomes the target-style picture
    // of its row (no row / no target picture: unchanged) - written as reskin rules (Reskin.cs, tagged with the style).
    // Saved in style-map.json next to editor-edits.json (the user's work: never committed).
    public static class StyleMap
    {
        public class Cell
        {
            public string key { get; set; }                 // sprite name or "imported/NAME"
            public float rot { get; set; }                  // degrees counter-clockwise around the pivot
            public float sx { get; set; } = 1;
            public float sy { get; set; } = 1;
            public float[] crop { get; set; }               // x0, y0, x1, y1 (0..1 from the bottom-left); null = whole picture
            public float dx { get; set; }                    // move (room units, before the object's own rotation/scale)
            public float dy { get; set; }
            public bool HasEdit => rot != 0 || sx != 1 || sy != 1 || crop != null || dx != 0 || dy != 0;
            public Cell Copy() => new() { key = key, rot = rot, sx = sx, sy = sy, dx = dx, dy = dy, crop = (float[])crop?.Clone() };
        }
        public class Row
        {
            public string name { get; set; }
            public Dictionary<string, Cell> cells { get; set; } = new();   // style -> picture
        }
        public class StyleDef
        {
            public string name { get; set; }
            public bool fromRooms { get; set; }              // its pictures come from its rooms (can't be deleted)
            public List<string> added { get; set; } = new();
            public List<string> removed { get; set; } = new();
        }
        public class Apply { public string style { get; set; } public List<string> rooms { get; set; } = new(); }
        public class FileData
        {
            public int version { get; set; } = 3;            // 1/2: rows {name, from, to:{style:key}} (Crossroads -> others)
            public List<StyleDef> styles { get; set; } = new();
            public List<Row> rows { get; set; } = new();
            public List<Apply> apply { get; set; } = new();
        }
        class OldRow { public string name { get; set; } public string from { get; set; } public Dictionary<string, string> to { get; set; } = new(); }

        public static FileData Data = new();
        public static string FilePath => System.IO.Path.Combine(System.IO.Path.GetDirectoryName(System.IO.Path.GetFullPath(Paths.EditsFile)), "style-map.json");
        static Dictionary<string, HashSet<string>> objects = new();

        public static IEnumerable<string> StyleNames => Data.styles.Select(s => s.name);
        public static StyleDef Def(string style) => Data.styles.FirstOrDefault(s => s.name == style);

        // ---------- load / save ----------
        public static void Load()
        {
            Data = null;
            try
            {
                if (File.Exists(FilePath))
                {
                    var text = File.ReadAllText(FilePath);
                    using var doc = JsonDocument.Parse(text);
                    int version = doc.RootElement.TryGetProperty("version", out var v) ? v.GetInt32() : 1;
                    if (version >= 3) Data = JsonSerializer.Deserialize<FileData>(text, Json.Read);
                    else
                    {
                        var old = doc.RootElement.TryGetProperty("rows", out var r) ? JsonSerializer.Deserialize<List<OldRow>>(r.GetRawText(), Json.Read) : new();
                        Data = FromOld(old);
                    }
                }
            }
            catch { Data = null; }
            Data ??= Initial();
            foreach (var s in Library.Styles) if (Def(s) == null) Data.styles.Add(new StyleDef { name = s, fromRooms = true });
            Rebuild();
            Ensure();
            Save();
        }

        public static void Save()
        {
            File.WriteAllText(FilePath, JsonSerializer.Serialize(Data, Json.Write));
            Changed?.Invoke();
        }
        public static Action Changed;

        // A new file: a row per picture visible in any style that comes from rooms, with a cell in every such style
        // it's visible in (so a picture used unchanged in two styles is one row matched to itself).
        public static FileData Initial()
        {
            var data = new FileData { styles = Library.Styles.Select(s => new StyleDef { name = s, fromRooms = true }).ToList() };
            foreach (var p in Library.AllPictures.Where(p => Library.Styles.Any(s => Library.InStyle(p, s)))
                                                 .OrderBy(p => Array.FindIndex(Library.Styles, s => Library.InStyle(p, s))).ThenBy(p => p.Category).ThenByDescending(p => p.Uses.Count(u => u.visible)))
            {
                var row = new Row { name = NextName(data, p.Category) };
                foreach (var s in Library.Styles.Where(s => Library.InStyle(p, s))) row.cells[s] = new Cell { key = p.Key };
                data.rows.Add(row);
            }
            return data;
        }

        // Versions 1/2 (Crossroads rows with "to" per style): rows keep their names and matches; Ensure() adds the rest.
        static FileData FromOld(List<OldRow> old)
        {
            var data = new FileData { styles = Library.Styles.Select(s => new StyleDef { name = s, fromRooms = true }).ToList() };
            foreach (var o in old.Where(o => o.from != null))
            {
                var row = new Row { name = o.name };
                row.cells["Crossroads"] = new Cell { key = o.from };
                foreach (var kv in o.to ?? new()) if (kv.Value != null) row.cells[kv.Key] = new Cell { key = kv.Value };
                data.rows.Add(row);
            }
            return data;
        }

        // ---------- objects of a style ----------
        public static void Rebuild()
        {
            objects = new();
            foreach (var d in Data.styles)
            {
                var set = new HashSet<string>(d.added);
                if (d.fromRooms) foreach (var p in Library.AllPictures) if (Library.InStyle(p, d.name)) set.Add(p.Key);
                set.ExceptWith(d.removed);
                objects[d.name] = set;
            }
        }
        public static HashSet<string> Objects(string style) => objects.TryGetValue(style, out var s) ? s : new();
        public static bool InStyle(string key, string style) => Objects(style).Contains(key);

        // Every picture of every style has a row with it in that style's cell; rows left empty are dropped.
        public static void Ensure()
        {
            foreach (var d in Data.styles)
            {
                var referenced = new HashSet<string>(Data.rows.Select(r => r.cells.TryGetValue(d.name, out var c) ? c.key : null).Where(k => k != null));
                // the same picture already in a row (in another style): it joins that row, matched to itself
                var byKey = new Dictionary<string, Row>();
                foreach (var r in Data.rows) if (!r.cells.ContainsKey(d.name)) foreach (var c in r.cells.Values) byKey.TryAdd(c.key, r);
                foreach (var key in Objects(d.name).Where(k => !referenced.Contains(k)).OrderBy(k => Pic(k)?.Category).ThenBy(k => k))
                {
                    if (byKey.TryGetValue(key, out var same) && !same.cells.ContainsKey(d.name)) { same.cells[d.name] = new Cell { key = key }; continue; }
                    Data.rows.Add(new Row { name = NextName(Data, Pic(key)?.Category), cells = { [d.name] = new Cell { key = key } } });
                }
            }
            Data.rows.RemoveAll(r => r.cells.Count == 0);
        }

        // ---------- changes (each saves) ----------
        // Puts a picture into a row's cell. A picture from elsewhere joins the style. A row that only held this picture in
        // this style (made by Ensure) is merged away; a picture that was in the cell before gets its own row back.
        public static void SetCell(Row row, string style, Cell cell)
        {
            row.cells[style] = cell;
            var def = Def(style);
            if (def != null && !InStyle(cell.key, style)) { if (!def.added.Contains(cell.key)) def.added.Add(cell.key); def.removed.Remove(cell.key); Rebuild(); }
            Data.rows.RemoveAll(r => r != row && r.cells.Count == 1 && r.cells.TryGetValue(style, out var c) && c.key == cell.key && !c.HasEdit);
            Ensure();
            Save();
        }
        public static void ClearCell(Row row, string style)
        {
            row.cells.Remove(style);
            Ensure();
            Save();
        }
        // Takes a picture out of a style: every cell holding it in that style is emptied.
        public static void DeleteObject(string style, string key)
        {
            var def = Def(style);
            if (def == null) return;
            def.added.Remove(key);
            if (def.fromRooms && !def.removed.Contains(key)) def.removed.Add(key);
            foreach (var r in Data.rows) if (r.cells.TryGetValue(style, out var c) && c.key == key) r.cells.Remove(style);
            Rebuild();
            Ensure();
            Save();
        }
        public static Row AddObject(string style, string key)
        {
            var def = Def(style);
            if (def != null && !InStyle(key, style)) { if (!def.added.Contains(key)) def.added.Add(key); def.removed.Remove(key); Rebuild(); }
            var row = Data.rows.FirstOrDefault(r => r.cells.TryGetValue(style, out var c) && c.key == key);
            if (row == null) { row = new Row { name = NextName(Data, Pic(key)?.Category), cells = { [style] = new Cell { key = key } } }; Data.rows.Add(row); }
            Save();
            return row;
        }
        public static void AddStyle(string name)
        {
            if (Def(name) != null) return;
            Data.styles.Add(new StyleDef { name = name });
            Rebuild();
            Save();
        }
        public static bool DeleteStyle(string name)
        {
            var def = Def(name);
            if (def == null || def.fromRooms) return false;
            Data.styles.Remove(def);
            foreach (var r in Data.rows) r.cells.Remove(name);
            Data.apply.RemoveAll(a => a.style == name);
            Rebuild();
            Ensure();
            Save();
            WriteReskin();
            return true;
        }

        // ---------- reskin rules ----------
        // In the rooms of each Apply: a picture not in the target style, found in a row with a target picture, becomes
        // that picture. The edits of both cells are combined: the target's rotation/scale relative to the source's.
        public static List<ReskinRule> Rules()
        {
            var rules = new List<ReskinRule>();
            foreach (var a in Data.apply.Where(a => a.rooms.Count > 0 && Def(a.style) != null))
            {
                var keep = Objects(a.style);
                var done = new HashSet<string>();
                foreach (var row in Data.rows)
                {
                    if (!row.cells.TryGetValue(a.style, out var to)) continue;
                    foreach (var (style, from) in row.cells)
                    {
                        if (style == a.style || from.key == to.key || keep.Contains(from.key) || from.key.StartsWith("imported/") || !done.Add(from.key)) continue;
                        rules.Add(new ReskinRule
                        {
                            from = from.key, to = to.key, rooms = a.rooms.ToList(), fit = "keep", style = a.style,
                            rot = to.rot - from.rot, sx = to.sx / (from.sx == 0 ? 1 : from.sx), sy = to.sy / (from.sy == 0 ? 1 : from.sy),
                            dx = to.dx - from.dx, dy = to.dy - from.dy,
                            crop = to.crop, note = row.name,
                        });
                    }
                }
            }
            return rules;
        }
        // Replaces the style mapping's rules in reskin.json (hand-made ones stay) and installs them for the game.
        public static string WriteReskin()
        {
            Reskin.Load();
            Reskin.File_.rules.RemoveAll(r => r.style != null);
            Reskin.File_.rules.AddRange(Rules());
            return Reskin.Save();
        }
        public static Apply ApplyFor(string room) => Data.apply.FirstOrDefault(a => a.rooms.Contains(room));
        public const string Original = "Original";

        // The room view's Style list: names and the room's current style straight from the file (no library scan).
        public static List<string> ReadStyleNames()
        {
            try
            {
                using var doc = JsonDocument.Parse(File.ReadAllText(FilePath));
                if (doc.RootElement.TryGetProperty("styles", out var st) && st.ValueKind == JsonValueKind.Array && st.GetArrayLength() > 0)
                    return st.EnumerateArray().Select(x => x.GetProperty("name").GetString()).ToList();
            }
            catch { }
            return Library.Styles.ToList();
        }
        public static string ReadApplied(string room)
        {
            try
            {
                using var doc = JsonDocument.Parse(File.ReadAllText(FilePath));
                if (doc.RootElement.TryGetProperty("apply", out var ap) && ap.ValueKind == JsonValueKind.Array)
                    foreach (var a in ap.EnumerateArray())
                        if (a.TryGetProperty("rooms", out var rs) && rs.EnumerateArray().Any(r => r.GetString() == room)) return a.GetProperty("style").GetString();
            }
            catch { }
            return null;
        }

        // Reskins one room to a style, or back to the original (style = Original). The room's own data (export, edits) is
        // never changed: a reskin is only rules applied on top, so the original is always one choice away.
        public static string ReskinRoom(string room, string style)
        {
            if (Library.AllPictures.Count == 0) Library.Scan();
            Load();
            foreach (var a in Data.apply) a.rooms.Remove(room);
            if (style != Original && Def(style) != null)
            {
                var mine = Data.apply.FirstOrDefault(a => a.style == style);
                if (mine == null) Data.apply.Add(mine = new Apply { style = style });
                mine.rooms.Add(room);
            }
            Data.apply.RemoveAll(a => a.rooms.Count == 0);
            Save();
            WriteReskin();
            int n = Reskin.File_.rules.Count(r => r.style != null && r.rooms != null && r.rooms.Contains(room));
            return style == Original ? $"{room} is back to its original pictures."
                 : $"{room} reskinned to {style}: {n} kinds of pictures replaced (pictures without a {style} counterpart stay). The game shows it on the next room entry.";
        }

        // ---------- helpers ----------
        static readonly Dictionary<string, string> Singular = new()
        {
            ["Walls"] = "Wall", ["Floors & platforms"] = "Floor", ["Roofs & ceilings"] = "Roof", ["Rocks & rubble"] = "Rock",
            ["Pillars & poles"] = "Pillar", ["Plants"] = "Plant", ["Buildings & structures"] = "Building", ["Decorations"] = "Decoration",
            ["Lights & glows"] = "Light", ["Fog & haze"] = "Fog", ["Black fill & shadows"] = "Black fill", ["Water & liquids"] = "Water",
            ["Spikes & hazard art"] = "Spikes", ["Background sets"] = "Background", ["Imported"] = "Imported",
        };
        public static string NextName(FileData data, string category)
        {
            string stem = category != null && Singular.TryGetValue(category, out var s) ? s : "Object";
            var used = new HashSet<string>(data.rows.Select(r => r.name), StringComparer.OrdinalIgnoreCase);
            for (int i = 0; ; i++)
            {
                string letters = "";
                for (int n = i; n >= 0; n = n / 26 - 1) letters = (char)('A' + n % 26) + letters;
                if (!used.Contains(stem + " " + letters)) return stem + " " + letters;
            }
        }
        public static Library.Picture Pic(string key) => key == null || key.StartsWith("imported/") ? null : Library.AllPictures.FirstOrDefault(p => p.Key == key);
        public static string ImageFor(string key)
        {
            if (key == null) return null;
            if (key.StartsWith("imported/")) return Library.Imported.TryGetValue(key[9..], out var m) ? System.IO.Path.Combine(Library.ImportDir, m.key + ".png") : null;
            return Pic(key)?.Image;
        }
        // size and pivot of a picture (sprite file metadata; an export snapshot falls back to its pixel size at 64 px/unit)
        public static Library.SpriteMeta Meta(string key)
        {
            var m = Reskin.Meta(key);
            if (m != null) return m;
            var path = ImageFor(key);
            if (path == null || !File.Exists(path)) return null;
            try { var b = BitmapFrame.Create(new Uri(path), BitmapCreateOptions.DelayCreation, BitmapCacheOption.None); return new Library.SpriteMeta { key = key, name = key, w = b.PixelWidth, h = b.PixelHeight }; }
            catch { return null; }
        }
        public static string Label(string key) => key == null ? null : key.StartsWith("imported/") ? key[9..] + " (imported)" : key;
        public static string CategoryOf(string key) => key == null ? null : key.StartsWith("imported/") ? "Imported" : Pic(key)?.Category;
    }

    // Lazily loaded thumbnail (decoded in the background at 44 px or the given height).
    public class Thumb : INotifyPropertyChanged
    {
        BitmapSource img; string loadedFor; readonly int height;
        public Thumb(int height = 44) { this.height = height; }
        public string Path { get; set; }
        public BitmapSource Image
        {
            get
            {
                if (Path == null) return null;
                if (loadedFor == Path) return img;
                loadedFor = Path; img = null;
                Queue.Enqueue((this, Path));
                if (!pumping) { pumping = true; Application.Current?.Dispatcher.BeginInvoke(System.Windows.Threading.DispatcherPriority.Background, new Action(Pump)); }
                return null;
            }
        }
        // Decoded one at a time on the UI thread at background priority (thread-pool decoding was held up for seconds).
        static readonly Queue<(Thumb t, string path)> Queue = new();
        static bool pumping;
        static void Pump()
        {
            var sw = System.Diagnostics.Stopwatch.StartNew();
            while (Queue.Count > 0 && sw.ElapsedMilliseconds < 30)
            {
                var (t, p) = Queue.Dequeue();
                if (t.loadedFor != p) continue;
                try
                {
                    var b = new BitmapImage(); b.BeginInit(); b.UriSource = new Uri(p); b.DecodePixelHeight = t.height; b.CacheOption = BitmapCacheOption.OnLoad; b.EndInit(); b.Freeze();
                    t.img = b; t.Changed?.Invoke();
                }
                catch { }
            }
            if (Queue.Count > 0) Application.Current?.Dispatcher.BeginInvoke(System.Windows.Threading.DispatcherPriority.Background, new Action(Pump));
            else pumping = false;
        }
        public bool IsLoaded => img != null;
        public bool Requested => loadedFor != null;
        public Action Changed;
        public event PropertyChangedEventHandler PropertyChanged;
        public void Notify() => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Image)));
    }


    // A room's overview picture with rectangles drawn on it (where-used) or dragged by the user (region picking).
    public class RoomOverview : Grid
    {
        readonly Image img = new() { Stretch = Stretch.Fill };
        readonly Canvas overlay = new() { Background = Brushes.Transparent };
        readonly Rectangle sel = new() { Stroke = Brushes.Gold, StrokeThickness = 2, Fill = new SolidColorBrush(Color.FromArgb(40, 255, 215, 0)), Visibility = Visibility.Collapsed };
        float[] size;
        Point dragStart; bool dragging;
        public string Room { get; private set; }
        public bool AllowDrag;
        public Action<Rect?> RegionChanged;   // room units

        public RoomOverview(double maxWidth)
        {
            MaxW = maxWidth;
            HorizontalAlignment = HorizontalAlignment.Left; VerticalAlignment = VerticalAlignment.Top;
            Children.Add(img); Children.Add(overlay); overlay.Children.Add(sel);
            overlay.MouseLeftButtonDown += (_, e) => { if (!AllowDrag) return; dragStart = e.GetPosition(overlay); dragging = true; overlay.CaptureMouse(); Place(dragStart, dragStart); };
            overlay.MouseMove += (_, e) => { if (dragging) Place(dragStart, e.GetPosition(overlay)); };
            overlay.MouseLeftButtonUp += (_, e) =>
            {
                if (!dragging) return;
                dragging = false; overlay.ReleaseMouseCapture();
                var r = new Rect(ToRoom(dragStart), ToRoom(e.GetPosition(overlay)));
                if (r.Width < 0.2 && r.Height < 0.2) { sel.Visibility = Visibility.Collapsed; RegionChanged?.Invoke(null); }
                else RegionChanged?.Invoke(r);
            };
        }
        public double MaxW;

        public bool Show(string room)
        {
            Room = room; ClearMarks(); sel.Visibility = Visibility.Collapsed;
            string f = room == null ? null : Neighbors.FlatPath(room);
            if (f == null || !File.Exists(f) || !Library.RoomSizes.TryGetValue(room, out size)) { img.Source = null; Width = Height = 0; return false; }
            var b = new BitmapImage(); b.BeginInit(); b.UriSource = new Uri(f); b.CacheOption = BitmapCacheOption.OnLoad; b.EndInit(); b.Freeze();
            img.Source = b;
            double scale = Math.Min(4.0, MaxW / b.PixelWidth);   // up to 4x the overview's own resolution
            Width = b.PixelWidth * scale; Height = b.PixelHeight * scale;
            overlay.Width = Width; overlay.Height = Height;
            return true;
        }
        Point ToRoom(Point p) => new(p.X / Width * size[0], (1 - p.Y / Height) * size[1]);
        Point ToPic(double x, double y) => new(x / size[0] * Width, (1 - y / size[1]) * Height);
        void Place(Point a, Point b)
        {
            var r = new Rect(a, b);
            Canvas.SetLeft(sel, r.X); Canvas.SetTop(sel, r.Y); sel.Width = r.Width; sel.Height = r.Height; sel.Visibility = Visibility.Visible;
        }
        public void SetRegion(Rect r) { if (size != null) Place(ToPic(r.Left, r.Top), ToPic(r.Right, r.Bottom)); }
        public void ClearRegion() => sel.Visibility = Visibility.Collapsed;
        public void ClearMarks() { foreach (var m in overlay.Children.OfType<Rectangle>().Where(x => x != sel).ToList()) overlay.Children.Remove(m); }
        public void Mark(float[] rect)
        {
            if (size == null || rect == null) return;
            var a = ToPic(rect[0], rect[3]); var b = ToPic(rect[2], rect[1]);
            var m = new Rectangle { Stroke = Brushes.Red, StrokeThickness = 2, Fill = new SolidColorBrush(Color.FromArgb(60, 255, 60, 60)), Width = Math.Max(3, b.X - a.X), Height = Math.Max(3, b.Y - a.Y), IsHitTestVisible = false };
            Canvas.SetLeft(m, a.X); Canvas.SetTop(m, a.Y);
            overlay.Children.Add(m);
        }
    }

    // ---------- the table ----------
    public class StyleMapView : DockPanel
    {
        public class RowVM : INotifyPropertyChanged
        {
            public StyleMap.Row Row;
            public StyleMapView View;
            public readonly Thumb LT = new(), RT = new();
            public RowVM() { LT.Changed = () => Raise(nameof(LeftImage)); RT.Changed = () => Raise(nameof(RightImage)); }
            public string Name { get => Row.name; set { if (value == Row.name || string.IsNullOrWhiteSpace(value)) return; Row.name = value; StyleMap.Save(); } }
            public StyleMap.Cell Left => Row.cells.TryGetValue(View.LeftStyle, out var c) ? c : null;
            public StyleMap.Cell Right => View.RightStyle != null && Row.cells.TryGetValue(View.RightStyle, out var c) ? c : null;
            public BitmapSource LeftImage { get { LT.Path = StyleMap.ImageFor(Left?.key); return LT.Image; } }
            public BitmapSource RightImage { get { RT.Path = StyleMap.ImageFor(Right?.key); return RT.Image; } }
            public Transform LeftEdit => EditTransform(Left);
            public Transform RightEdit => EditTransform(Right);
            public string RightText => Right == null ? "Add" : null;
            public string LeftTip => Tip(Left, View.LeftStyle);
            public string RightTip => Right == null ? $"Pick the {View.RightStyle} object" : Tip(Right, View.RightStyle);
            public string Category => StyleMap.CategoryOf(Left?.key) ?? "";
            public Visibility ClearVisible => Right == null ? Visibility.Hidden : Visibility.Visible;
            static Transform EditTransform(StyleMap.Cell c) => c == null || c.rot == 0 && c.sx == 1 && c.sy == 1 ? Transform.Identity
                : new TransformGroup { Children = { new ScaleTransform(c.sx, c.sy), new RotateTransform(-c.rot) } };
            static string Tip(StyleMap.Cell c, string style)
            {
                if (c == null) return null;
                var p = StyleMap.Pic(c.key);
                string s = StyleMap.Label(c.key);
                if (c.HasEdit) s += $"\nedited: rotation {c.rot:0.#}°, scale {c.sx:0.##} × {c.sy:0.##}" + (c.dx != 0 || c.dy != 0 ? $", moved {c.dx:0.##}, {c.dy:0.##}" : "") + (c.crop != null ? ", cropped" : "");
                if (p != null)
                {
                    s += "\n" + string.Join(", ", Library.Styles.Select(st => (st, n: p.Uses.Where(u => u.visible && Library.StyleOf(u.room) == st).Select(u => u.room).Distinct().Count())).Where(x => x.n > 0).Select(x => $"visible in {x.n} {x.st} room{(x.n == 1 ? "" : "s")}")) + $" · {p.Category}";
                    if (p.SpecialKinds.Count > 0) s += "\nPart of special objects: " + string.Join(", ", p.SpecialKinds) + (p.SpecialKinds.Contains("Animated") ? " - an animation may put its own picture back" : "");
                }
                if (!StyleMap.InStyle(c.key, style)) s += $"\n(not one of {style}'s own pictures)";
                return s + "\nClick to change";
            }
            public void Refresh() { foreach (var n in new[] { nameof(Name), nameof(LeftImage), nameof(RightImage), nameof(LeftEdit), nameof(RightEdit), nameof(RightText), nameof(LeftTip), nameof(RightTip), nameof(Category), nameof(ClearVisible) }) Raise(n); }
            void Raise(string n) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(n));
            public event PropertyChangedEventHandler PropertyChanged;
        }

        const string RowXaml = @"<DataTemplate xmlns='http://schemas.microsoft.com/winfx/2006/xaml/presentation'>
  <Grid Height='86' Margin='0,2'>
    <Grid.ColumnDefinitions><ColumnDefinition Width='200'/><ColumnDefinition Width='180'/><ColumnDefinition Width='16'/><ColumnDefinition Width='180'/><ColumnDefinition Width='30'/><ColumnDefinition Width='*'/></Grid.ColumnDefinitions>
    <StackPanel VerticalAlignment='Center' Margin='4,0'>
      <TextBox Text='{Binding Name, UpdateSourceTrigger=LostFocus}' FontSize='14' Background='#2A2D44' Foreground='White' BorderBrush='#556' ToolTip='The object&apos;s name (click to edit)'/>
      <TextBlock Text='{Binding Category, Mode=OneWay}' Foreground='#99A' FontSize='11' Margin='2,2,0,0'/>
    </StackPanel>
    <Button Grid.Column='1' Tag='left' Background='#464A60' BorderBrush='#889' ToolTip='{Binding LeftTip, Mode=OneWay}' ClipToBounds='True'>
      <Image Source='{Binding LeftImage, Mode=OneWay}' Stretch='Uniform' Margin='3' RenderTransformOrigin='0.5,0.5' RenderTransform='{Binding LeftEdit, Mode=OneWay}'/>
    </Button>
    <TextBlock Grid.Column='2' Text='→' Foreground='#778' HorizontalAlignment='Center' VerticalAlignment='Center'/>
    <Button Grid.Column='3' Tag='right' Background='#3F5248' BorderBrush='#8A9' ToolTip='{Binding RightTip, Mode=OneWay}' ClipToBounds='True'>
      <Grid><Image Source='{Binding RightImage, Mode=OneWay}' Stretch='Uniform' Margin='3' RenderTransformOrigin='0.5,0.5' RenderTransform='{Binding RightEdit, Mode=OneWay}'/><TextBlock Text='{Binding RightText, Mode=OneWay}' Foreground='#CDC' FontSize='15' TextDecorations='Underline' HorizontalAlignment='Center' VerticalAlignment='Center'/></Grid>
    </Button>
    <Button Grid.Column='4' Tag='clear' Content='✕' Margin='3,28' Visibility='{Binding ClearVisible, Mode=OneWay}' ToolTip='Take this picture out of the row (right column)'/>
    <StackPanel Grid.Column='5' Orientation='Horizontal' VerticalAlignment='Center' Margin='6,0'>
      <Button Tag='where' Content='Where used' Padding='8,2' Margin='0,0,6,0' ToolTip='Show the rooms where the left picture is visible'/>
      <Button Tag='delete' Content='Delete from style' Padding='8,2' ToolTip='Take the left picture out of the left style (it gets reskinned in rooms reskinned to this style)'/>
    </StackPanel>
  </Grid>
</DataTemplate>";

        readonly ListBox list = new();
        readonly TextBox search = new() { Width = 160, Margin = new Thickness(4, 0, 10, 0) };
        readonly ComboBox catFilter = new() { Width = 170, Margin = new Thickness(4, 0, 10, 0) };
        readonly ComboBox mappedFilter = new() { Width = 170, Margin = new Thickness(4, 0, 10, 0) };
        readonly ComboBox leftBox = new() { Width = 150 }, rightBox = new() { Width = 150 };
        readonly TextBlock status = new() { Foreground = Brushes.Gainsboro, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(10, 0, 0, 0), TextWrapping = TextWrapping.Wrap };
        // where used
        readonly StackPanel wherePanel = new() { Margin = new Thickness(8) };
        readonly TreeView whereRooms = new() { MaxHeight = 260, Margin = new Thickness(0, 6, 0, 6) };
        readonly RoomOverview whereMap = new(360);
        readonly ScrollViewer whereScroll = new() { Height = 330, HorizontalScrollBarVisibility = ScrollBarVisibility.Auto, VerticalScrollBarVisibility = ScrollBarVisibility.Auto, Background = Brushes.Black };
        readonly CheckBox hideMarks = new() { Content = "Hide the red boxes", Foreground = Brushes.Gainsboro, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(10, 0, 0, 0) };
        readonly TextBlock zoomText = new() { Foreground = Brushes.Gainsboro, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(6, 0, 0, 0) };
        double whereZoom = 1;
        string whereRoom;
        readonly TextBlock whereTitle = new() { Foreground = Brushes.White, FontSize = 14, FontWeight = FontWeights.SemiBold, TextWrapping = TextWrapping.Wrap };
        string whereKey;
        List<RowVM> rows = new();
        readonly Window owner;
        public string LeftStyle => leftBox.SelectedItem as string ?? "Crossroads";
        public string RightStyle => rightBox.SelectedItem as string;
        public Action Changed;

        public StyleMapView(Window owner)
        {
            this.owner = owner;
            Background = new SolidColorBrush(Color.FromRgb(28, 30, 46));
            var bar = new WrapPanel { Margin = new Thickness(8) };
            bar.Children.Add(L("Search")); bar.Children.Add(search);
            bar.Children.Add(L("Category")); bar.Children.Add(catFilter);
            bar.Children.Add(L("Show")); bar.Children.Add(mappedFilter);
            bar.Children.Add(B("＋ Add object", (_, _) => AddObject()));
            bar.Children.Add(B("＋ New style…", (_, _) => NewStyle()));
            bar.Children.Add(B("Delete style…", (_, _) => DeleteStyle()));
            SetDock(bar, Dock.Top); Children.Add(bar);
            SetDock(status, Dock.Bottom); status.Margin = new Thickness(10, 4, 10, 6); Children.Add(status);

            var head = new Grid { Margin = new Thickness(8, 0, 8, 4) };
            foreach (var w in new[] { 200, 180, 16, 180, 30 }) head.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(w) });
            head.ColumnDefinitions.Add(new ColumnDefinition());
            var h1 = new TextBlock { Text = "Object", Foreground = Brushes.White, FontSize = 16, FontWeight = FontWeights.SemiBold, HorizontalAlignment = HorizontalAlignment.Center };
            head.Children.Add(h1);
            leftBox.ToolTip = "The style whose pictures are listed (one row each)"; rightBox.ToolTip = "The style to compare and map to";
            leftBox.HorizontalAlignment = rightBox.HorizontalAlignment = HorizontalAlignment.Center;
            Grid.SetColumn(leftBox, 1); head.Children.Add(leftBox);
            Grid.SetColumn(rightBox, 3); head.Children.Add(rightBox);
            SetDock(head, Dock.Top); Children.Add(head);

            // where-used panel on the right
            var side = new ScrollViewer { Content = wherePanel, Width = 420, VerticalScrollBarVisibility = ScrollBarVisibility.Auto, Background = new SolidColorBrush(Color.FromRgb(22, 24, 36)) };
            wherePanel.Children.Add(whereTitle);
            wherePanel.Children.Add(whereRooms);
            var zoomBar = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 0, 0, 4) };
            Button Z(string t, string tip, Action a) { var b = new Button { Content = t, Width = 30, ToolTip = tip, Margin = new Thickness(0, 0, 4, 0) }; b.Click += (_, _) => a(); return b; }
            zoomBar.Children.Add(Z("＋", "Zoom in", () => SetWhereZoom(whereZoom * 1.5)));
            zoomBar.Children.Add(Z("－", "Zoom out", () => SetWhereZoom(whereZoom / 1.5)));
            zoomBar.Children.Add(Z("⤢", "Fit the room in the panel", () => SetWhereZoom(1)));
            zoomBar.Children.Add(zoomText);
            zoomBar.Children.Add(hideMarks);
            hideMarks.Click += (_, _) => ShowWhereRoom();
            wherePanel.Children.Add(zoomBar);
            whereScroll.Content = whereMap;
            wherePanel.Children.Add(whereScroll);
            whereTitle.Text = "Click \"Where used\" on a row (or select a row) to see the rooms where its picture is visible.";
            whereRooms.SelectedItemChanged += (_, e) => { if (e.NewValue is TreeViewItem t && t.Tag is string room) { whereRoom = room; ShowWhereRoom(); } };
            SetDock(side, Dock.Right); Children.Add(side);

            list.ItemTemplate = (DataTemplate)XamlReader.Parse(RowXaml);
            list.Background = Background; list.BorderThickness = new Thickness(0);
            list.HorizontalContentAlignment = HorizontalAlignment.Stretch;
            VirtualizingPanel.SetIsVirtualizing(list, true);
            VirtualizingPanel.SetVirtualizationMode(list, VirtualizationMode.Recycling);
            VirtualizingPanel.SetScrollUnit(list, ScrollUnit.Pixel);
            list.AddHandler(ButtonBase.ClickEvent, new RoutedEventHandler(OnClick));
            list.SelectionChanged += (_, _) => { if (list.SelectedItem is RowVM vm && vm.Left != null) ShowWhere(vm.Left.key, vm.Row.name); };
            Children.Add(list);

            mappedFilter.ItemsSource = new[] { "All rows", "Rows with a match", "Rows without a match" };
            mappedFilter.SelectedIndex = 0;
            search.TextChanged += (_, _) => Filter();
            catFilter.SelectionChanged += (_, _) => Filter();
            mappedFilter.SelectionChanged += (_, _) => Filter();
            leftBox.SelectionChanged += (_, _) => StylesChanged(true);
            rightBox.SelectionChanged += (_, _) => StylesChanged(false);
        }

        static TextBlock L(string t) => new() { Text = t, Foreground = Brushes.Gainsboro, VerticalAlignment = VerticalAlignment.Center };
        static Button B(string t, RoutedEventHandler h) { var b = new Button { Content = t, Padding = new Thickness(10, 3, 10, 3), Margin = new Thickness(0, 0, 6, 0) }; b.Click += h; return b; }

        bool filling;
        public void Reload()
        {
            StyleMap.Load();
            FillStyles(LeftStyle, RightStyle);
            catFilter.ItemsSource = new[] { "All categories" }.Concat(Library.PictureCategories).ToList();
            if (catFilter.SelectedItem == null) catFilter.SelectedIndex = 0;
            Rows();
        }
        void FillStyles(string left, string right)
        {
            filling = true;
            var names = StyleMap.StyleNames.ToList();
            leftBox.ItemsSource = names;
            leftBox.SelectedItem = names.Contains(left) ? left : names.FirstOrDefault();
            var others = names.Where(n => n != LeftStyle).ToList();
            rightBox.ItemsSource = others;
            rightBox.SelectedItem = others.Contains(right) ? right : others.Contains("Greenpath") ? "Greenpath" : others.FirstOrDefault();
            filling = false;
        }
        void StylesChanged(bool left)
        {
            if (filling) return;
            if (left) FillStyles(LeftStyle, RightStyle);
            Rows();
        }
        void Rows()
        {
            rows = StyleMap.Data.rows.Where(r => r.cells.ContainsKey(LeftStyle)).Select(r => new RowVM { Row = r, View = this }).ToList();
            Filter();
        }

        void Filter()
        {
            if (catFilter.SelectedItem == null) return;
            string q = search.Text.Trim().ToLowerInvariant(), cat = (string)catFilter.SelectedItem;
            int mode = mappedFilter.SelectedIndex;
            var shown = rows.Where(r =>
                (cat == "All categories" || r.Category == cat) &&
                (q.Length == 0 || (r.Row.name ?? "").ToLowerInvariant().Contains(q) || r.Row.cells.Values.Any(c => c.key.ToLowerInvariant().Contains(q))) &&
                (mode == 0 || (mode == 1) == (r.Right != null))).ToList();
            list.ItemsSource = shown;
            UpdateStatus(shown.Count);
        }
        void UpdateStatus(int? shown = null)
        {
            int matched = rows.Count(r => r.Right != null);
            string applied = string.Join("; ", StyleMap.Data.apply.Where(a => a.rooms.Count > 0).Select(a => $"{a.rooms.Count} room{(a.rooms.Count == 1 ? "" : "s")} reskinned to {a.style}"));
            status.Text = $"{shown ?? (list.ItemsSource as IEnumerable<RowVM>)?.Count() ?? 0} of {rows.Count} {LeftStyle} objects shown · {matched} have a {RightStyle} picture"
                          + (applied.Length > 0 ? " · " + applied : "") + $" · saved in {System.IO.Path.GetFileName(StyleMap.FilePath)}";
        }

        void OnClick(object sender, RoutedEventArgs e)
        {
            var btn = e.OriginalSource is DependencyObject d ? FindButton(d) : null;
            if (btn?.DataContext is not RowVM vm || btn.Tag is not string tag) return;
            e.Handled = true;
            switch (tag)
            {
                case "left":
                case "right":
                {
                    bool right = tag == "right";
                    string style = right ? RightStyle : LeftStyle;
                    if (style == null) return;
                    var cur = right ? vm.Right : vm.Left;
                    var other = right ? vm.Left : vm.Right;
                    var key = Pick(style, cur?.key, StyleMap.CategoryOf(other?.key ?? cur?.key));
                    if (key == null) return;
                    var start = cur != null && cur.key == key ? cur.Copy() : new StyleMap.Cell { key = key };
                    var edit = new PngEditWindow(owner, start, style, other, right ? LeftStyle : RightStyle);
                    if (edit.ShowDialog() != true) return;
                    StyleMap.SetCell(vm.Row, style, edit.Result);
                    if (!right) { Rows(); return; }   // the left picture changed: rows may have merged
                    break;
                }
                case "clear": StyleMap.ClearCell(vm.Row, RightStyle); break;
                case "where": if (vm.Left != null) ShowWhere(vm.Left.key, vm.Row.name); return;
                case "delete":
                    if (vm.Left == null) return;
                    if (MessageBox.Show(owner, $"Take \"{StyleMap.Label(vm.Left.key)}\" out of the {LeftStyle} style?\n\nIt's no longer counted as a {LeftStyle} picture: in rooms reskinned to {LeftStyle} it is replaced by its row's {LeftStyle} picture (if the row gets one).",
                                        "Delete from style", MessageBoxButton.OKCancel) != MessageBoxResult.OK) return;
                    StyleMap.DeleteObject(LeftStyle, vm.Left.key);
                    Rows(); Changed?.Invoke();
                    return;
            }
            vm.Refresh();
            Filter();
            Changed?.Invoke();
        }

        static Button FindButton(DependencyObject d)
        {
            for (; d != null; d = d is Visual || d is System.Windows.Media.Media3D.Visual3D ? VisualTreeHelper.GetParent(d) : LogicalTreeHelper.GetParent(d))
                if (d is Button b && b.Tag is string) return b;
            return null;
        }

        void AddObject()
        {
            var key = Pick(LeftStyle, null, null);
            if (key == null) return;
            var row = StyleMap.AddObject(LeftStyle, key);
            Rows();
            search.Text = ""; catFilter.SelectedIndex = 0; mappedFilter.SelectedIndex = 0;
            var vm = rows.FirstOrDefault(r => r.Row == row);
            if (vm != null) { list.SelectedItem = vm; list.ScrollIntoView(vm); }
            Changed?.Invoke();
        }

        void NewStyle()
        {
            var name = Ask("New style", "Name of the new style (e.g. \"My Crossroads\"):", "");
            if (string.IsNullOrWhiteSpace(name)) return;
            name = name.Trim();
            if (StyleMap.Def(name) != null) { MessageBox.Show(owner, $"There is already a style called {name}."); return; }
            StyleMap.AddStyle(name);
            FillStyles(LeftStyle, name);
            Rows();
        }

        void DeleteStyle()
        {
            var deletable = StyleMap.Data.styles.Where(s => !s.fromRooms).Select(s => s.name).ToList();
            if (deletable.Count == 0) { MessageBox.Show(owner, "Only styles you added can be deleted (Crossroads, Greenpath and Fog Canyon come from the rooms)."); return; }
            var name = Ask("Delete style", "Style to delete (" + string.Join(", ", deletable) + "):", deletable[0]);
            if (name == null || !deletable.Contains(name.Trim())) return;
            if (MessageBox.Show(owner, $"Delete the style {name}, its pictures in every row and its reskinned rooms?", "Delete style", MessageBoxButton.OKCancel) != MessageBoxResult.OK) return;
            StyleMap.DeleteStyle(name.Trim());
            FillStyles(LeftStyle == name ? "Crossroads" : LeftStyle, RightStyle == name ? null : RightStyle);
            Rows(); Changed?.Invoke();
        }

        string Ask(string title, string prompt, string value)
        {
            var w = new Window { Title = title, Width = 420, SizeToContent = SizeToContent.Height, Owner = owner, WindowStartupLocation = WindowStartupLocation.CenterOwner, Background = new SolidColorBrush(Color.FromRgb(35, 38, 58)), ResizeMode = ResizeMode.NoResize };
            var sp = new StackPanel { Margin = new Thickness(12) };
            sp.Children.Add(new TextBlock { Text = prompt, Foreground = Brushes.Gainsboro, TextWrapping = TextWrapping.Wrap });
            var tb = new TextBox { Text = value, Margin = new Thickness(0, 8, 0, 8) };
            sp.Children.Add(tb);
            var ok = new Button { Content = "OK", IsDefault = true, Padding = new Thickness(16, 3, 16, 3), HorizontalAlignment = HorizontalAlignment.Right };
            ok.Click += (_, _) => w.DialogResult = true;
            sp.Children.Add(ok);
            w.Content = sp;
            w.Loaded += (_, _) => { tb.Focus(); tb.SelectAll(); };
            return w.ShowDialog() == true ? tb.Text : null;
        }

        string Pick(string style, string current, string category)
        {
            var inMap = new HashSet<string>(StyleMap.Data.rows.Where(r => r.cells.Count > 1 || style != LeftStyle).Select(r => r.cells.TryGetValue(style, out var c) ? c.key : null).Where(k => k != null));
            if (style == LeftStyle) inMap = new HashSet<string>(StyleMap.Objects(style));   // the left column already lists them all
            var w = new ObjectPicker(owner, style, inMap, current, category);
            return w.ShowDialog() == true ? w.Picked : null;
        }

        // ---------- where used ----------
        void ShowWhere(string key, string rowName)
        {
            whereKey = key;
            var p = StyleMap.Pic(key);
            var uses = p?.Uses.Where(u => u.visible).ToList() ?? new();
            whereTitle.Text = $"{rowName}: {StyleMap.Label(key)}\n" + (uses.Count == 0 ? "not visible in any exported room" : $"visible {uses.Count}× in {uses.Select(u => u.room).Distinct().Count()} rooms - open a region and pick a room:");
            whereRooms.Items.Clear();
            TreeViewItem first = null;
            // folders by region (the left style's regions first), rooms inside with their count
            foreach (var region in uses.GroupBy(u => LibraryWindow.Area(u.room)).OrderBy(g => g.Any(u => Library.StyleOf(u.room) == LeftStyle) ? 0 : 1).ThenByDescending(g => g.Count()))
            {
                var rooms = region.GroupBy(u => u.room).OrderByDescending(g => g.Count()).ThenBy(g => g.Key).ToList();
                var folder = new TreeViewItem { Header = $"{region.Key} ({rooms.Count} room{(rooms.Count == 1 ? "" : "s")}, {region.Count()}×)", FontWeight = FontWeights.SemiBold };
                foreach (var g in rooms)
                {
                    var item = new TreeViewItem { Header = $"{g.Key}  ({g.Count()})", Tag = g.Key, FontWeight = FontWeights.Normal };
                    folder.Items.Add(item);
                    first ??= item;
                }
                whereRooms.Items.Add(folder);
            }
            if (first != null) { ((TreeViewItem)first.Parent).IsExpanded = true; first.IsSelected = true; }
            else { whereRoom = null; whereMap.Show(null); }
        }
        void SetWhereZoom(double z)
        {
            whereZoom = Math.Clamp(z, 1, 12);
            ShowWhereRoom();
        }
        void ShowWhereRoom()
        {
            if (whereRoom == null || whereKey == null) return;
            whereMap.MaxW = 380 * whereZoom;
            if (!whereMap.Show(whereRoom)) { zoomText.Text = $"{whereRoom} has no overview picture yet"; return; }
            zoomText.Text = $"{whereZoom * 100:0}%";
            if (hideMarks.IsChecked != true)
                foreach (var u in StyleMap.Pic(whereKey)?.Uses.Where(u => u.visible && u.room == whereRoom) ?? Enumerable.Empty<Library.Use>()) whereMap.Mark(u.rect);
        }
        public void TestWhere(int rowIndex) { if (list.Items.Count > rowIndex && list.Items[rowIndex] is RowVM vm && vm.Left != null) { list.SelectedItem = vm; ShowWhere(vm.Left.key, vm.Row.name); } }
        public void TestZoom(double z, bool hide) { hideMarks.IsChecked = hide; SetWhereZoom(z); }
        public void TestStyles(string left, string right) { FillStyles(left, right); Rows(); }
    }

    // ---------- choosing a picture for a cell ----------
    public class ObjectPicker : Window
    {
        public class Item : INotifyPropertyChanged
        {
            public string Key, Name, Category, Info;
            public readonly Thumb T = new();
            public Item() { T.Changed = () => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Image))); }
            public BitmapSource Image => T.Image;
            public string Title => Name;
            public string Sub => $"{Category}  ·  {Info}";
            public event PropertyChangedEventHandler PropertyChanged;
        }
        const string ItemXaml = @"<DataTemplate xmlns='http://schemas.microsoft.com/winfx/2006/xaml/presentation'>
  <Grid Height='48'><Grid.ColumnDefinitions><ColumnDefinition Width='70'/><ColumnDefinition Width='*'/></Grid.ColumnDefinitions>
    <Border Background='#464A60' Margin='2'><Image Source='{Binding Image, Mode=OneWay}' Stretch='Uniform' Margin='2'/></Border>
    <StackPanel Grid.Column='1' Margin='6,2' VerticalAlignment='Center'>
      <TextBlock Text='{Binding Title, Mode=OneWay}' Foreground='White' FontWeight='SemiBold' TextTrimming='CharacterEllipsis'/>
      <TextBlock Text='{Binding Sub, Mode=OneWay}' Foreground='#AAB' FontSize='11' TextTrimming='CharacterEllipsis'/>
    </StackPanel></Grid></DataTemplate>";
        const string AllStyles = "All styles", ImportedSet = "Imported pictures";

        readonly string style;
        readonly HashSet<string> inMap;
        readonly ListBox list = new();
        readonly TextBox search = new() { Width = 160, Margin = new Thickness(4, 0, 10, 0) };
        readonly ComboBox from = new() { Width = 150, Margin = new Thickness(4, 0, 10, 0) };
        readonly ComboBox cat = new() { Width = 170, Margin = new Thickness(4, 0, 10, 0) };
        readonly CheckBox notMapped = new() { Content = "Not in the mapping yet", IsChecked = true, Foreground = Brushes.Gainsboro, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 10, 0) };
        readonly ToggleButton regionBtn = new() { Content = "From a region…", Padding = new Thickness(8, 2, 8, 2) };
        readonly TextBlock status = new() { Foreground = Brushes.Gainsboro, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(8, 0, 0, 0), TextWrapping = TextWrapping.Wrap };
        readonly ComboBox roomBox = new() { Width = 220, Margin = new Thickness(4, 0, 6, 0) };
        readonly RoomOverview overview = new(540) { AllowDrag = true };
        readonly Border regionPanel = new() { Width = 560, Margin = new Thickness(8, 0, 0, 0), Visibility = Visibility.Collapsed, Background = new SolidColorBrush(Color.FromRgb(20, 22, 32)) };
        Rect? region;
        List<Item> all = new();
        public string Picked;

        public ObjectPicker(Window owner, string style, HashSet<string> inMap, string current, string category)
        {
            this.style = style; this.inMap = inMap;
            Owner = owner; Title = $"Pick a picture for the {style} column"; Width = 1180; Height = 760;
            WindowStartupLocation = WindowStartupLocation.CenterOwner;
            Background = new SolidColorBrush(Color.FromRgb(35, 38, 58));

            var top = new WrapPanel { Margin = new Thickness(8) };
            top.Children.Add(Lbl("Search")); top.Children.Add(search);
            top.Children.Add(Lbl("From")); top.Children.Add(from);
            top.Children.Add(Lbl("Category")); top.Children.Add(cat);
            top.Children.Add(notMapped); top.Children.Add(regionBtn);

            list.ItemTemplate = (DataTemplate)XamlReader.Parse(ItemXaml);
            list.Background = new SolidColorBrush(Color.FromRgb(28, 30, 46)); list.BorderThickness = new Thickness(0);
            list.HorizontalContentAlignment = HorizontalAlignment.Stretch;
            VirtualizingPanel.SetIsVirtualizing(list, true);
            VirtualizingPanel.SetVirtualizationMode(list, VirtualizationMode.Recycling);
            list.MouseDoubleClick += (_, _) => Use();

            var rp = new DockPanel { Margin = new Thickness(6) };
            var rtop = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 0, 0, 6) };
            rtop.Children.Add(Lbl("Room")); rtop.Children.Add(roomBox);
            var clear = new Button { Content = "Clear region", Padding = new Thickness(8, 2, 8, 2) };
            clear.Click += (_, _) => { region = null; overview.ClearRegion(); Filter(); };
            rtop.Children.Add(clear);
            DockPanel.SetDock(rtop, Dock.Top); rp.Children.Add(rtop);
            var hint = Lbl("Drag a rectangle over the part of the room you want to pick from.");
            hint.Margin = new Thickness(0, 6, 0, 0); hint.TextWrapping = TextWrapping.Wrap;
            DockPanel.SetDock(hint, Dock.Bottom); rp.Children.Add(hint);
            rp.Children.Add(new ScrollViewer { Content = overview, HorizontalScrollBarVisibility = ScrollBarVisibility.Auto, VerticalScrollBarVisibility = ScrollBarVisibility.Auto });
            regionPanel.Child = rp;
            overview.RegionChanged = r => { region = r; Filter(); };
            roomBox.SelectionChanged += (_, _) => { region = null; overview.Show(roomBox.SelectedItem as string); Filter(); };
            regionBtn.Click += (_, _) =>
            {
                regionPanel.Visibility = regionBtn.IsChecked == true ? Visibility.Visible : Visibility.Collapsed;
                if (regionBtn.IsChecked != true) { region = null; overview.ClearRegion(); }
                else if (roomBox.SelectedItem == null && roomBox.Items.Count > 0) roomBox.SelectedIndex = 0;
                Filter();
            };

            var bottom = new DockPanel { Margin = new Thickness(8) };
            var buttons = new StackPanel { Orientation = Orientation.Horizontal };
            buttons.Children.Add(Btn("Import a PNG…", (_, _) =>
            {
                var names = Library.ImportPngs(this, StyleMap.Meta(current), out var problem);
                if (problem != null) status.Text = problem;
                if (names.Count > 0) { Picked = "imported/" + names[0]; DialogResult = true; }
            }));
            buttons.Children.Add(Btn("Use selected", (_, _) => Use()));
            buttons.Children.Add(Btn("Cancel", (_, _) => DialogResult = false));
            DockPanel.SetDock(buttons, Dock.Right); bottom.Children.Add(buttons);
            bottom.Children.Add(status);

            var grid = new Grid { Background = Background };
            grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            grid.RowDefinitions.Add(new RowDefinition());
            grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            grid.ColumnDefinitions.Add(new ColumnDefinition());
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            Grid.SetColumnSpan(top, 2); grid.Children.Add(top);
            Grid.SetRow(list, 1); grid.Children.Add(list);
            Grid.SetRow(regionPanel, 1); Grid.SetColumn(regionPanel, 1); grid.Children.Add(regionPanel);
            Grid.SetRow(bottom, 2); Grid.SetColumnSpan(bottom, 2); grid.Children.Add(bottom);
            Content = grid;
            KeyDown += (_, e) => { if (e.Key == Key.Escape) DialogResult = false; if (e.Key == Key.Enter) Use(); };

            // every picture once; which set is shown is chosen in "From" (default: this column's style)
            all = Library.AllPictures.Select(p => new Item
            {
                Key = p.Key, Name = p.Key, Category = p.Category,
                Info = string.Join(", ", StyleMap.StyleNames.Where(s => StyleMap.InStyle(p.Key, s))) is var ss && ss.Length > 0 ? ss : "in no style",
                T = { Path = p.Image },
            }).OrderBy(i => i.Name, StringComparer.OrdinalIgnoreCase).ToList();
            all.AddRange(Library.Imported.Select(kv => new Item { Key = "imported/" + kv.Key, Name = kv.Key + " (imported)", Category = "Imported", Info = $"{kv.Value.w}×{kv.Value.h} px", T = { Path = System.IO.Path.Combine(Library.ImportDir, kv.Value.key + ".png") } }));
            from.ItemsSource = StyleMap.StyleNames.Concat(new[] { AllStyles, ImportedSet }).ToList();
            from.SelectedItem = style;
            cat.ItemsSource = new[] { "All categories" }.Concat(Library.PictureCategories).ToList();
            cat.SelectedItem = category != null && Library.PictureCategories.Contains(category) ? category : "All categories";
            search.TextChanged += (_, _) => Filter();
            cat.SelectionChanged += (_, _) => Filter();
            notMapped.Click += (_, _) => Filter();
            from.SelectionChanged += (_, _) => { FillRooms(); Filter(); };
            FillRooms();
            Loaded += (_, _) => { Filter(); if (current != null) { var c = all.FirstOrDefault(i => i.Key == current); if (c != null && list.Items.Contains(c)) { list.SelectedItem = c; list.ScrollIntoView(c); } } search.Focus(); };
        }

        static TextBlock Lbl(string t) => new() { Text = t, Foreground = Brushes.Gainsboro, VerticalAlignment = VerticalAlignment.Center };
        static Button Btn(string t, RoutedEventHandler h) { var b = new Button { Content = t, Padding = new Thickness(10, 3, 10, 3), Margin = new Thickness(6, 0, 0, 0) }; b.Click += h; return b; }

        void FillRooms()
        {
            string set = from.SelectedItem as string ?? style;
            roomBox.ItemsSource = Library.RoomSizes.Keys.Where(r => set == AllStyles || set == ImportedSet || Library.StyleOf(r) == set).OrderBy(r => r).ToList();
            if (regionBtn.IsChecked == true && roomBox.Items.Count > 0) roomBox.SelectedIndex = 0;
        }

        void Use() { if (list.SelectedItem is Item i) { Picked = i.Key; DialogResult = true; } }

        void Filter()
        {
            string q = search.Text.Trim().ToLowerInvariant(), c = cat.SelectedItem as string ?? "All categories", room = roomBox.SelectedItem as string, set = from.SelectedItem as string ?? style;
            HashSet<string> inRegion = null;
            if (region is Rect r && room != null && regionBtn.IsChecked == true)
                inRegion = new HashSet<string>(Library.AllPictures.Where(p => p.Uses.Any(u => u.room == room && u.visible && u.rect != null &&
                    new Rect(new Point(u.rect[0], u.rect[1]), new Point(u.rect[2], u.rect[3])).IntersectsWith(r))).Select(p => p.Key));
            var shown = all.Where(i =>
                (set == AllStyles || (set == ImportedSet ? i.Key.StartsWith("imported/") : StyleMap.InStyle(i.Key, set))) &&
                (c == "All categories" || i.Category == c) &&
                (q.Length == 0 || i.Name.ToLowerInvariant().Contains(q)) &&
                (notMapped.IsChecked != true || !inMap.Contains(i.Key)) &&
                (inRegion == null || inRegion.Contains(i.Key))).ToList();
            list.ItemsSource = shown;
            status.Text = $"{shown.Count} pictures from {set}" + (inRegion != null ? $" · in the region of {room}" : "") + (notMapped.IsChecked == true ? " · not in the mapping yet" : "") + ". Double-click to use.";
        }

        public string ThumbState => $"{all.Count(i => i.T.Requested)} requested, {all.Count(i => i.T.IsLoaded)} loaded";
        public void TestRegion(string room, double x0, double y0, double x1, double y1)
        {
            regionBtn.IsChecked = true; regionPanel.Visibility = Visibility.Visible;
            roomBox.SelectedItem = room;
            var r = new Rect(new Point(x0, y0), new Point(x1, y1));
            overview.SetRegion(r); region = r; Filter();
        }
        public void TestFrom(string set) { from.SelectedItem = set; }
    }

    // ---------- the edit screen after picking ----------
    // The picked picture over the other column's picture (if any). Both are drawn with their pivot at the origin, as the
    // game places them (reskin "keep"); the picked one can be moved, rotated, scaled and cropped with the mouse:
    //   Move (M): drag it · Rotate (R): drag around its pivot (Shift: 15° steps) · Scale (S): drag away from / towards
    //   the pivot (unlocked x/y: along the picture's own axes) · Crop (C): drag the crop box's edges or corners.
    //   Wheel: zoom at the cursor · right/middle drag: pan · arrows: nudge (Shift: 10x) · sliders and numbers too.
    public class PngEditWindow : Window
    {
        public StyleMap.Cell Result;
        readonly string key;
        readonly Canvas canvas = new() { ClipToBounds = true };
        readonly Image top = new(), ghost = new() { Opacity = 0.25, IsHitTestVisible = false }, under = new() { IsHitTestVisible = false };
        readonly Polygon cropBox = new() { Stroke = Brushes.Gold, StrokeThickness = 1.5, StrokeDashArray = new DoubleCollection { 4, 3 }, IsHitTestVisible = false };
        readonly Ellipse pivotMark = new() { Width = 9, Height = 9, Stroke = Brushes.White, StrokeThickness = 1.5, Fill = Brushes.OrangeRed, IsHitTestVisible = false };
        readonly List<Rectangle> handles = new();
        readonly Slider opacity = S(0, 1, 0.6), rot = S(-180, 180, 0), sx = S(0.05, 8, 1), sy = S(0.05, 8, 1),
                        cl = S(0, 1, 0), cr = S(0, 1, 1), cb = S(0, 1, 0), ct = S(0, 1, 1);
        readonly TextBox dxBox = new() { Width = 60 }, dyBox = new() { Width = 60 };
        readonly CheckBox lockScale = new() { Content = "same x and y", IsChecked = true, Foreground = Brushes.Gainsboro };
        readonly TextBlock hint = new() { Foreground = Brushes.Gainsboro, Margin = new Thickness(10, 0, 0, 0), VerticalAlignment = VerticalAlignment.Center };
        readonly Dictionary<string, ToggleButton> modeButtons = new();
        readonly Library.SpriteMeta meta, underMeta;
        readonly StyleMap.Cell underCell;
        double dx, dy;                  // offset in room units
        double zoom = 1;                // screen pixels per room unit = 64 * zoom
        Vector pan;                     // screen offset of the origin from the canvas centre
        string mode = "move";
        bool syncing;
        // dragging
        enum Drag { None, Pan, Move, Rotate, Scale, Crop }
        Drag drag; Point dragStart; double startA, startB, startC, startD; int cropEdge;   // edges: bit 1 left, 2 right, 4 bottom, 8 top

        static Slider S(double min, double max, double v) => new() { Minimum = min, Maximum = max, Value = v, Width = 200, Margin = new Thickness(4, 0, 4, 0) };

        public PngEditWindow(Window owner, StyleMap.Cell start, string style, StyleMap.Cell other, string otherStyle)
        {
            Owner = owner; Title = $"{style}: {StyleMap.Label(start.key)}" + (other != null ? $"  (over {otherStyle}: {StyleMap.Label(other.key)})" : "");
            Width = 1200; Height = 800; WindowStartupLocation = WindowStartupLocation.CenterOwner;
            Background = new SolidColorBrush(Color.FromRgb(35, 38, 58));
            key = start.key;
            meta = StyleMap.Meta(key) ?? new Library.SpriteMeta { key = key, w = 64, h = 64 };
            underCell = other; underMeta = other != null ? StyleMap.Meta(other.key) : null;
            Load(top, StyleMap.ImageFor(key)); Load(ghost, StyleMap.ImageFor(key));
            if (other != null && underMeta != null) Load(under, StyleMap.ImageFor(other.key));
            canvas.Background = Checker();
            canvas.Children.Add(under); canvas.Children.Add(ghost); canvas.Children.Add(top); canvas.Children.Add(cropBox); canvas.Children.Add(pivotMark);
            for (int i = 0; i < 8; i++) { var h = new Rectangle { Width = 9, Height = 9, Fill = Brushes.Gold, Stroke = Brushes.Black, IsHitTestVisible = false }; handles.Add(h); canvas.Children.Add(h); }
            canvas.SizeChanged += (_, _) => Draw();
            canvas.MouseDown += Down; canvas.MouseMove += MoveMouse; canvas.MouseUp += Up; canvas.MouseWheel += Wheel;
            canvas.Focusable = true;

            rot.Value = start.rot; sx.Value = start.sx; sy.Value = start.sy; dx = start.dx; dy = start.dy;
            if (start.crop is { Length: 4 } c) { cl.Value = c[0]; cb.Value = c[1]; cr.Value = c[2]; ct.Value = c[3]; }
            lockScale.IsChecked = Math.Abs(start.sx - start.sy) < 1e-4;
            double units = Math.Max(Size(meta) * Math.Max(start.sx, start.sy), Size(underMeta));
            zoom = Math.Clamp(520 / Math.Max(0.5, units * 64), 0.05, 40);

            // toolbar
            var bar = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(10, 8, 10, 0) };
            foreach (var (m, label, tip) in new[] { ("move", "Move (M)", "Drag the picture"), ("rotate", "Rotate (R)", "Drag around the red pivot; Shift: 15° steps"),
                                                    ("scale", "Scale (S)", "Drag away from / towards the pivot"), ("crop", "Crop (C)", "Drag the edges or corners of the gold box") })
            {
                var b = new ToggleButton { Content = label, ToolTip = tip, Padding = new Thickness(10, 3, 10, 3), Margin = new Thickness(0, 0, 4, 0) };
                b.Click += (_, _) => SetMode(m);
                modeButtons[m] = b; bar.Children.Add(b);
            }
            var fit = new Button { Content = "Fit view", Padding = new Thickness(10, 3, 10, 3), Margin = new Thickness(8, 0, 0, 0) };
            fit.Click += (_, _) => { pan = default; zoom = Math.Clamp(520 / Math.Max(0.5, Math.Max(Size(meta) * Math.Max(sx.Value, sy.Value), Size(underMeta)) * 64), 0.05, 40); Draw(); };
            bar.Children.Add(fit); bar.Children.Add(hint);

            // side panel: exact values
            var panel = new StackPanel { Margin = new Thickness(10), Width = 320 };
            void Row(string label, FrameworkElement e) { var sp = new StackPanel { Margin = new Thickness(0, 3, 0, 3) }; sp.Children.Add(new TextBlock { Text = label, Foreground = Brushes.Gainsboro }); sp.Children.Add(e); panel.Children.Add(sp); }
            panel.Children.Add(new TextBlock { Text = other != null ? $"Underneath: the {otherStyle} picture of this row" : $"Nothing underneath (the {otherStyle} cell is empty)", Foreground = Brushes.White, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 0, 0, 6) });
            if (other != null) Row("Opacity of the picture on top", opacity);
            var move = new StackPanel { Orientation = Orientation.Horizontal };
            move.Children.Add(new TextBlock { Text = "x ", Foreground = Brushes.Gainsboro, VerticalAlignment = VerticalAlignment.Center }); move.Children.Add(dxBox);
            move.Children.Add(new TextBlock { Text = "  y ", Foreground = Brushes.Gainsboro, VerticalAlignment = VerticalAlignment.Center }); move.Children.Add(dyBox);
            Row("Move (room units)", move);
            Row("Rotate (degrees)", WithValue(rot, "0.#"));
            Row("Scale x", WithValue(sx, "0.00")); Row("Scale y", WithValue(sy, "0.00")); panel.Children.Add(lockScale);
            panel.Children.Add(new TextBlock { Text = "Crop (part of the picture kept, 0..1)", Foreground = Brushes.White, Margin = new Thickness(0, 10, 0, 0) });
            Row("Left edge", WithValue(cl, "0.00")); Row("Right edge", WithValue(cr, "0.00")); Row("Bottom edge", WithValue(cb, "0.00")); Row("Top edge", WithValue(ct, "0.00"));
            var reset = new Button { Content = "Reset", Padding = new Thickness(10, 3, 10, 3), Margin = new Thickness(0, 8, 0, 0), HorizontalAlignment = HorizontalAlignment.Left };
            reset.Click += (_, _) => { syncing = true; rot.Value = 0; sx.Value = sy.Value = 1; cl.Value = cb.Value = 0; cr.Value = ct.Value = 1; dx = dy = 0; syncing = false; Draw(); };
            panel.Children.Add(reset);
            panel.Children.Add(new TextBlock { Text = "Mouse wheel: zoom · right or middle drag: pan · arrow keys: nudge in the current mode (Shift: 10x) · Esc: cancel · Enter: OK",
                                                Foreground = Brushes.Gray, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 10, 0, 0) });
            var okRow = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right, Margin = new Thickness(0, 14, 0, 0) };
            var ok = new Button { Content = "OK", IsDefault = true, Padding = new Thickness(18, 3, 18, 3), Margin = new Thickness(0, 0, 6, 0) };
            ok.Click += (_, _) => { Result = Current(); DialogResult = true; };
            var cancel = new Button { Content = "Cancel", IsCancel = true, Padding = new Thickness(12, 3, 12, 3) };
            okRow.Children.Add(ok); okRow.Children.Add(cancel);
            panel.Children.Add(okRow);

            foreach (var s in new[] { opacity, rot, cl, cr, cb, ct }) s.ValueChanged += (_, _) => Draw();
            sx.ValueChanged += (_, _) => { if (!syncing && lockScale.IsChecked == true) { syncing = true; sy.Value = sx.Value; syncing = false; } Draw(); };
            sy.ValueChanged += (_, _) => { if (!syncing && lockScale.IsChecked == true) { syncing = true; sx.Value = sy.Value; syncing = false; } Draw(); };
            void Num(TextBox tb, Action<double> set) { void Apply() { if (double.TryParse(tb.Text, out var v)) { set(v); Draw(); } } tb.LostFocus += (_, _) => Apply(); tb.KeyDown += (_, e) => { if (e.Key == Key.Enter) Apply(); }; }
            Num(dxBox, v => dx = v); Num(dyBox, v => dy = v);

            var grid = new Grid { Background = Background };
            grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            grid.RowDefinitions.Add(new RowDefinition());
            grid.ColumnDefinitions.Add(new ColumnDefinition());
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            grid.Children.Add(bar);
            var border = new Border { Child = canvas, Margin = new Thickness(10), BorderBrush = Brushes.Gray, BorderThickness = new Thickness(1) };
            Grid.SetRow(border, 1); grid.Children.Add(border);
            var sv = new ScrollViewer { Content = panel, VerticalScrollBarVisibility = ScrollBarVisibility.Auto };
            Grid.SetRow(sv, 0); Grid.SetRowSpan(sv, 2); Grid.SetColumn(sv, 1); grid.Children.Add(sv);
            Content = grid;
            PreviewKeyDown += Key_;
            SetMode("move");
        }

        static double Size(Library.SpriteMeta m) => m == null ? 0 : Math.Max(m.w, m.h) / Math.Max(1, m.ppu);
        static void Load(Image img, string path)
        {
            if (path == null || !File.Exists(path)) return;
            var b = new BitmapImage(); b.BeginInit(); b.UriSource = new Uri(path); b.CacheOption = BitmapCacheOption.OnLoad; b.EndInit(); b.Freeze();
            img.Source = b; img.Stretch = Stretch.Fill;
        }
        static FrameworkElement WithValue(Slider s, string fmt)
        {
            var tb = new TextBox { Width = 60, Text = s.Value.ToString(fmt) };
            s.ValueChanged += (_, _) => { if (!tb.IsFocused) tb.Text = s.Value.ToString(fmt); };
            tb.LostFocus += (_, _) => { if (double.TryParse(tb.Text, out var v)) s.Value = Math.Clamp(v, s.Minimum, s.Maximum); };
            tb.KeyDown += (_, e) => { if (e.Key == Key.Enter && double.TryParse(tb.Text, out var v)) s.Value = Math.Clamp(v, s.Minimum, s.Maximum); };
            var sp = new StackPanel { Orientation = Orientation.Horizontal };
            sp.Children.Add(s); sp.Children.Add(tb);
            return sp;
        }
        static Brush Checker()
        {
            var g = new DrawingGroup();
            g.Children.Add(new GeometryDrawing(new SolidColorBrush(Color.FromRgb(90, 94, 112)), null, new RectangleGeometry(new Rect(0, 0, 20, 20))));
            g.Children.Add(new GeometryDrawing(new SolidColorBrush(Color.FromRgb(110, 114, 132)), null, new GeometryGroup { Children = { new RectangleGeometry(new Rect(0, 0, 10, 10)), new RectangleGeometry(new Rect(10, 10, 10, 10)) } }));
            return new DrawingBrush(g) { TileMode = TileMode.Tile, Viewport = new Rect(0, 0, 20, 20), ViewportUnits = BrushMappingMode.Absolute };
        }

        void SetMode(string m)
        {
            mode = m;
            foreach (var kv in modeButtons) kv.Value.IsChecked = kv.Key == m;
            hint.Text = m switch
            {
                "move" => "Drag the picture to move it",
                "rotate" => "Drag around the red pivot to turn it (Shift: 15° steps)",
                "scale" => lockScale.IsChecked == true ? "Drag away from / towards the red pivot" : "Drag: x and y along the picture's own axes",
                _ => "Drag the gold box's edges or corners (the cut-off part is shown faintly)",
            };
            canvas.Cursor = m switch { "move" => Cursors.SizeAll, "crop" => Cursors.Cross, _ => Cursors.Hand };
            Draw();
        }

        public StyleMap.Cell Current()
        {
            var c = new StyleMap.Cell { key = key, rot = (float)Math.Round(rot.Value, 1), sx = (float)Math.Round(sx.Value, 3), sy = (float)Math.Round(sy.Value, 3), dx = (float)Math.Round(dx, 3), dy = (float)Math.Round(dy, 3) };
            float x0 = (float)Math.Min(cl.Value, cr.Value), x1 = (float)Math.Max(cl.Value, cr.Value), y0 = (float)Math.Min(cb.Value, ct.Value), y1 = (float)Math.Max(cb.Value, ct.Value);
            if (x0 > 0.001 || y0 > 0.001 || x1 < 0.999 || y1 < 0.999) c.crop = new[] { (float)Math.Round(x0, 4), (float)Math.Round(y0, 4), (float)Math.Round(x1, 4), (float)Math.Round(y1, 4) };
            return c;
        }

        // ---------- geometry ----------
        double Ppu => 64 * zoom;
        Point Origin => new(canvas.ActualWidth / 2 + pan.X, canvas.ActualHeight / 2 + pan.Y);
        Point ToScreen(double x, double y) => new(Origin.X + x * Ppu, Origin.Y - y * Ppu);
        Vector ToUnits(Vector screen) => new(screen.X / Ppu, -screen.Y / Ppu);
        // a point of the picked picture (u, v = 0..1 from its bottom-left) in room units
        Point PicToRoom(double u, double v)
        {
            double w = meta.w / Math.Max(1, meta.ppu), h = meta.h / Math.Max(1, meta.ppu);
            double x = (u - meta.pivot[0]) * w * sx.Value, y = (v - meta.pivot[1]) * h * sy.Value;
            double a = rot.Value * Math.PI / 180, c = Math.Cos(a), s = Math.Sin(a);
            return new Point(x * c - y * s + dx, x * s + y * c + dy);
        }
        Point RoomToPic(Point p)
        {
            double w = meta.w / Math.Max(1, meta.ppu), h = meta.h / Math.Max(1, meta.ppu);
            double a = -rot.Value * Math.PI / 180, c = Math.Cos(a), s = Math.Sin(a);
            double x = p.X - dx, y = p.Y - dy;
            double rx = x * c - y * s, ry = x * s + y * c;
            return new Point(rx / (w * sx.Value) + meta.pivot[0], ry / (h * sy.Value) + meta.pivot[1]);
        }
        Point ScreenToRoom(Point s) => new((s.X - Origin.X) / Ppu, -(s.Y - Origin.Y) / Ppu);

        void Draw()
        {
            if (canvas.ActualWidth <= 0) return;
            var c = Current();
            Place(top, meta, c, true);
            ghost.Visibility = mode == "crop" && c.crop != null ? Visibility.Visible : Visibility.Collapsed;
            if (ghost.Visibility == Visibility.Visible) Place(ghost, meta, new StyleMap.Cell { key = key, rot = c.rot, sx = c.sx, sy = c.sy, dx = c.dx, dy = c.dy }, false);
            if (underCell != null && underMeta != null) { Place(under, underMeta, underCell, true); top.Opacity = opacity.Value; }
            var pv = ToScreen(dx, dy);
            Canvas.SetLeft(pivotMark, pv.X - 4.5); Canvas.SetTop(pivotMark, pv.Y - 4.5);
            // crop box and its handles (always shown in crop mode; elsewhere only the box when cropped)
            double x0 = Math.Min(cl.Value, cr.Value), x1 = Math.Max(cl.Value, cr.Value), y0 = Math.Min(cb.Value, ct.Value), y1 = Math.Max(cb.Value, ct.Value);
            var corners = new[] { PicToRoom(x0, y0), PicToRoom(x1, y0), PicToRoom(x1, y1), PicToRoom(x0, y1) }.Select(p => ToScreen(p.X, p.Y)).ToList();
            cropBox.Points = new PointCollection(corners);
            cropBox.Visibility = mode == "crop" || c.crop != null ? Visibility.Visible : Visibility.Collapsed;
            var hp = HandlePoints(x0, x1, y0, y1);
            for (int i = 0; i < 8; i++)
            {
                handles[i].Visibility = mode == "crop" ? Visibility.Visible : Visibility.Collapsed;
                Canvas.SetLeft(handles[i], hp[i].pt.X - 4.5); Canvas.SetTop(handles[i], hp[i].pt.Y - 4.5);
            }
            if (!dxBox.IsFocused) dxBox.Text = dx.ToString("0.00");
            if (!dyBox.IsFocused) dyBox.Text = dy.ToString("0.00");
        }
        // crop handles: corners and edge middles with the edges they move
        List<(Point pt, int edges)> HandlePoints(double x0, double x1, double y0, double y1)
        {
            double xm = (x0 + x1) / 2, ym = (y0 + y1) / 2;
            var list = new (double u, double v, int e)[] { (x0, y0, 1 | 4), (x1, y0, 2 | 4), (x1, y1, 2 | 8), (x0, y1, 1 | 8), (xm, y0, 4), (x1, ym, 2), (xm, y1, 8), (x0, ym, 1) };
            return list.Select(t => { var p = PicToRoom(t.u, t.v); return (ToScreen(p.X, p.Y), t.e); }).ToList();
        }

        // the picture's pivot at the offset point, then its scale and rotation, cropped
        void Place(Image img, Library.SpriteMeta m, StyleMap.Cell c, bool clip)
        {
            if (m == null || img.Source == null) return;
            double px = Ppu / Math.Max(1, m.ppu);
            double w = m.w * px, h = m.h * px;
            img.Width = w; img.Height = h;
            double pivX = m.pivot[0] * w, pivY = (1 - m.pivot[1]) * h;
            img.Clip = clip && c.crop is { Length: 4 } k ? new RectangleGeometry(new Rect(k[0] * w, (1 - k[3]) * h, (k[2] - k[0]) * w, (k[3] - k[1]) * h)) : null;
            var at = ToScreen(c.dx, c.dy);
            img.RenderTransform = new TransformGroup { Children = { new TranslateTransform(-pivX, -pivY), new ScaleTransform(c.sx, c.sy), new RotateTransform(-c.rot), new TranslateTransform(at.X, at.Y) } };
        }

        // ---------- mouse ----------
        void Down(object sender, MouseButtonEventArgs e)
        {
            canvas.Focus();
            dragStart = e.GetPosition(canvas);
            if (e.ChangedButton is MouseButton.Right or MouseButton.Middle) { drag = Drag.Pan; startA = pan.X; startB = pan.Y; }
            else if (e.ChangedButton == MouseButton.Left)
            {
                var pv = ToScreen(dx, dy);
                switch (mode)
                {
                    case "move": drag = Drag.Move; startA = dx; startB = dy; break;
                    case "rotate": drag = Drag.Rotate; startA = rot.Value; startB = Math.Atan2(-(dragStart.Y - pv.Y), dragStart.X - pv.X); break;
                    case "scale":
                    {
                        drag = Drag.Scale; startA = sx.Value; startB = sy.Value;
                        var local = RoomToPic(ScreenToRoom(dragStart));
                        startC = (local.X - meta.pivot[0]); startD = (local.Y - meta.pivot[1]);   // picture-relative offsets from the pivot at the start
                        break;
                    }
                    case "crop":
                    {
                        double x0 = Math.Min(cl.Value, cr.Value), x1 = Math.Max(cl.Value, cr.Value), y0 = Math.Min(cb.Value, ct.Value), y1 = Math.Max(cb.Value, ct.Value);
                        var near = HandlePoints(x0, x1, y0, y1).OrderBy(h => (h.pt - dragStart).Length).First();
                        if ((near.pt - dragStart).Length > 14) return;   // only from a handle
                        drag = Drag.Crop; cropEdge = near.edges;
                        break;
                    }
                }
            }
            if (drag != Drag.None) canvas.CaptureMouse();
        }

        void MoveMouse(object sender, MouseEventArgs e)
        {
            if (drag == Drag.None) return;
            var p = e.GetPosition(canvas);
            var d = p - dragStart;
            switch (drag)
            {
                case Drag.Pan: pan = new Vector(startA + d.X, startB + d.Y); break;
                case Drag.Move: { var u = ToUnits(d); dx = startA + u.X; dy = startB + u.Y; break; }
                case Drag.Rotate:
                {
                    var pv = ToScreen(dx, dy);
                    double a = Math.Atan2(-(p.Y - pv.Y), p.X - pv.X);
                    double r = startA + (a - startB) * 180 / Math.PI;
                    r = ((r + 180) % 360 + 360) % 360 - 180;
                    if (Keyboard.Modifiers.HasFlag(ModifierKeys.Shift)) r = Math.Round(r / 15) * 15;
                    rot.Value = r;
                    break;
                }
                case Drag.Scale:
                {
                    // the picture point under the mouse at the start should stay under the mouse
                    double w = meta.w / Math.Max(1, meta.ppu), h = meta.h / Math.Max(1, meta.ppu);
                    var room = ScreenToRoom(p);
                    double a = -rot.Value * Math.PI / 180, c = Math.Cos(a), s = Math.Sin(a);
                    double x = room.X - dx, y = room.Y - dy, rx = x * c - y * s, ry = x * s + y * c;
                    double fx = Math.Abs(startC) > 1e-3 ? rx / (startC * w * startA) : 1, fy = Math.Abs(startD) > 1e-3 ? ry / (startD * h * startB) : 1;
                    if (lockScale.IsChecked == true)
                    {
                        double f = Math.Abs(startC * w) >= Math.Abs(startD * h) ? fx : fy;   // the longer axis decides
                        f = Math.Max(0.02, f);
                        syncing = true; sx.Value = startA * f; sy.Value = startB * f; syncing = false;
                    }
                    else { syncing = true; sx.Value = startA * Math.Max(0.02, fx); sy.Value = startB * Math.Max(0.02, fy); syncing = false; }
                    break;
                }
                case Drag.Crop:
                {
                    var pic = RoomToPic(ScreenToRoom(p));
                    double u = Math.Clamp(pic.X, 0, 1), v = Math.Clamp(pic.Y, 0, 1);
                    syncing = true;
                    if ((cropEdge & 1) != 0) cl.Value = Math.Min(u, Math.Max(cl.Value, cr.Value) - 0.01);
                    if ((cropEdge & 2) != 0) cr.Value = Math.Max(u, Math.Min(cl.Value, cr.Value) + 0.01);
                    if ((cropEdge & 4) != 0) cb.Value = Math.Min(v, Math.Max(cb.Value, ct.Value) - 0.01);
                    if ((cropEdge & 8) != 0) ct.Value = Math.Max(v, Math.Min(cb.Value, ct.Value) + 0.01);
                    syncing = false;
                    break;
                }
            }
            Draw();
        }

        void Up(object sender, MouseButtonEventArgs e) { if (drag == Drag.None) return; drag = Drag.None; canvas.ReleaseMouseCapture(); Draw(); }

        void Wheel(object sender, MouseWheelEventArgs e)
        {
            // zoom at the cursor: the room point under it stays put
            var m = e.GetPosition(canvas);
            var room = ScreenToRoom(m);
            zoom = Math.Clamp(zoom * (e.Delta > 0 ? 1.2 : 1 / 1.2), 0.05, 60);
            var now = ToScreen(room.X, room.Y);
            pan += m - now;
            Draw();
        }

        void Key_(object sender, KeyEventArgs e)
        {
            if (e.OriginalSource is TextBox) return;
            double step = Keyboard.Modifiers.HasFlag(ModifierKeys.Shift) ? 10 : 1;
            int hx = e.Key == Key.Left ? -1 : e.Key == Key.Right ? 1 : 0, hy = e.Key == Key.Down ? -1 : e.Key == Key.Up ? 1 : 0;
            if (hx != 0 || hy != 0)
            {
                switch (mode)
                {
                    case "move": dx += hx * step / 64; dy += hy * step / 64; break;          // one game pixel (1/64 unit)
                    case "rotate": rot.Value = Math.Clamp(rot.Value + (hx + hy) * step * 0.5, -180, 180); break;
                    case "scale": sx.Value *= Math.Pow(1.01, (hx + hy) * step); if (lockScale.IsChecked != true) sy.Value *= 1; break;
                    case "crop": break;
                }
                Draw(); e.Handled = true; return;
            }
            switch (e.Key)
            {
                case Key.M: SetMode("move"); e.Handled = true; break;
                case Key.R: SetMode("rotate"); e.Handled = true; break;
                case Key.S: SetMode("scale"); e.Handled = true; break;
                case Key.C: SetMode("crop"); e.Handled = true; break;
            }
        }

        // --editshot: show a mode
        public void TestMode(string m) => SetMode(m);
    }
}
