using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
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
    // Style mapping (Library > Style mapping): one row per replaceable object - a name the user edits, the object in
    // the Crossroads style (Crossroads, Howling Cliffs, King's Pass, Dirtmouth) and its counterpart in another style
    // (Greenpath for now). Saved in style-map.json next to editor-edits.json (the user's work: never committed).
    // A new file starts with a row for every picture visible in the Crossroads style; its Greenpath cell is filled only
    // where the same picture is visible in a Greenpath room (named by category: "Wall A", ...). The user maps the rest.
    // ("Visible" = Library.InStyle: switched on, renderer enabled, not fully transparent, in at least one room.)
    public static class StyleMap
    {
        public class Row
        {
            public string name { get; set; }
            public string from { get; set; }                                   // sprite name in the Crossroads style
            public Dictionary<string, string> to { get; set; } = new();        // style -> sprite name or "imported/NAME"
        }
        public class FileData
        {
            public int version { get; set; } = 2;   // 1: only objects used in both styles (Claude's first version)
            public List<Row> rows { get; set; } = new();
        }

        public const string Source = "Crossroads";
        public static readonly string[] Targets = { "Greenpath" };
        public static FileData Data = new();
        public static string FilePath => System.IO.Path.Combine(System.IO.Path.GetDirectoryName(System.IO.Path.GetFullPath(Paths.EditsFile)), "style-map.json");

        public static void Load()
        {
            try
            {
                if (File.Exists(FilePath))
                {
                    Data = JsonSerializer.Deserialize<FileData>(File.ReadAllText(FilePath), Json.Read) ?? new();
                    if (Data.version < 2) { Data = Upgrade(Data); Save(); }
                    return;
                }
            }
            catch { }
            Data = Initial();
            Save();
        }
        public static void Save() => File.WriteAllText(FilePath, JsonSerializer.Serialize(Data, Json.Write));

        // Version 1 started with only the objects found in both styles, counting hidden ones. Rebuild the rows the
        // version-2 way, keeping names and the user's own matches; an automatic self-match is kept only if the picture is
        // visible in that style. Rows the user added for pictures not visible in the Crossroads style stay at the end.
        static FileData Upgrade(FileData old)
        {
            var data = Initial();
            var byFrom = old.rows.Where(r => r.from != null).GroupBy(r => r.from).ToDictionary(g => g.Key, g => g.First());
            foreach (var row in data.rows)
                if (byFrom.TryGetValue(row.from, out var o))
                {
                    if (!IsAutoName(o.name)) row.name = o.name;   // automatic names are numbered again
                    foreach (var kv in o.to)
                        if (kv.Value != o.from || Pic(kv.Value) is Library.Picture p && Library.InStyle(p, kv.Key)) row.to[kv.Key] = kv.Value;
                        else row.to.Remove(kv.Key);
                }
            var have = new HashSet<string>(data.rows.Select(r => r.from));
            data.rows.AddRange(old.rows.Where(r => r.from == null || !have.Contains(r.from) && r.to.Any(kv => kv.Value != r.from)));
            return data;
        }

        // Every picture of the Crossroads style; matched to itself where the target style uses it too.
        public static FileData Initial()
        {
            var data = new FileData { version = 2 };
            foreach (var p in Library.AllPictures.Where(p => Library.InStyle(p, Source))
                                              .OrderBy(p => p.Category).ThenByDescending(p => p.Uses.Count(u => u.visible)))
            {
                var row = new Row { from = p.Key, name = NextName(data, p.Category) };
                foreach (var t in Targets.Where(t => Library.InStyle(p, t))) row.to[t] = p.Key;
                data.rows.Add(row);
            }
            return data;
        }

        static readonly Dictionary<string, string> Singular = new()
        {
            ["Walls"] = "Wall", ["Floors & platforms"] = "Floor", ["Roofs & ceilings"] = "Roof", ["Rocks & rubble"] = "Rock",
            ["Pillars & poles"] = "Pillar", ["Plants"] = "Plant", ["Buildings & structures"] = "Building", ["Decorations"] = "Decoration",
            ["Lights & glows"] = "Light", ["Fog & haze"] = "Fog", ["Black fill & shadows"] = "Black fill", ["Water & liquids"] = "Water",
            ["Spikes & hazard art"] = "Spikes", ["Background sets"] = "Background", ["Imported"] = "Imported",
        };
        public static bool IsAutoName(string name) => name == null ||
            System.Text.RegularExpressions.Regex.IsMatch(name, "^(" + string.Join("|", Singular.Values.Append("Object").Select(System.Text.RegularExpressions.Regex.Escape)) + ") [A-Z]+$");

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
        public static string Label(string key) => key == null ? null : key.StartsWith("imported/") ? key[9..] + " (imported)" : key;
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

    // ---------- the table ----------
    public class StyleMapView : DockPanel
    {
        public class RowVM : INotifyPropertyChanged
        {
            public StyleMap.Row Row;
            public StyleMapView View;
            public readonly Thumb FromT = new(), ToT = new();
            public RowVM() { FromT.Changed = () => Raise(nameof(FromImage)); ToT.Changed = () => Raise(nameof(ToImage)); }
            public string Name { get => Row.name; set { if (value == Row.name) return; Row.name = value; StyleMap.Save(); } }
            public string To => Row.to.TryGetValue(View.Style, out var t) ? t : null;
            public BitmapSource FromImage { get { FromT.Path = StyleMap.ImageFor(Row.from); return FromT.Image; } }
            public BitmapSource ToImage { get { ToT.Path = StyleMap.ImageFor(To); return ToT.Image; } }
            public string FromText => Row.from == null ? "Add" : null;
            public string ToText => To == null ? "Add" : null;
            public string FromTip => Row.from == null ? "Pick the Crossroads-style object" : StyleMap.Label(Row.from) + Uses(Row.from) + "\nClick to change";
            public string ToTip => To == null ? $"Pick the {View.Style} object" : StyleMap.Label(To) + Uses(To) + "\nClick to change";
            public string Category => StyleMap.Pic(Row.from)?.Category ?? "";
            public Visibility ClearVisible => To == null ? Visibility.Hidden : Visibility.Visible;
            static string Uses(string key) => StyleMap.Pic(key) is Library.Picture p
                ? (p.SpecialKinds.Count > 0 ? "\nPart of special objects: " + string.Join(", ", p.SpecialKinds) + (p.SpecialKinds.Contains("Animated") ? " - an animation may put its own picture back" : "") : "") + "\n" + string.Join(", ", Library.Styles.Select(s => (s, n: p.Uses.Where(u => u.visible && Library.StyleOf(u.room) == s).Select(u => u.room).Distinct().Count())).Where(x => x.n > 0).Select(x => $"visible in {x.n} {x.s} room{(x.n == 1 ? "" : "s")}")) + $" · {p.Category}"
                : "";
            public void Refresh() { foreach (var n in new[] { nameof(Name), nameof(FromImage), nameof(ToImage), nameof(FromText), nameof(ToText), nameof(FromTip), nameof(ToTip), nameof(Category), nameof(ClearVisible) }) Raise(n); }
            void Raise(string n) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(n));
            public event PropertyChangedEventHandler PropertyChanged;
        }

        const string RowXaml = @"<DataTemplate xmlns='http://schemas.microsoft.com/winfx/2006/xaml/presentation'>
  <Grid Height='86' Margin='0,2'>
    <Grid.ColumnDefinitions><ColumnDefinition Width='210'/><ColumnDefinition Width='190'/><ColumnDefinition Width='16'/><ColumnDefinition Width='190'/><ColumnDefinition Width='34'/><ColumnDefinition Width='*'/></Grid.ColumnDefinitions>
    <StackPanel VerticalAlignment='Center' Margin='4,0'>
      <TextBox Text='{Binding Name, UpdateSourceTrigger=LostFocus}' FontSize='14' Background='#2A2D44' Foreground='White' BorderBrush='#556' ToolTip='The object&apos;s name (click to edit)'/>
      <TextBlock Text='{Binding Category, Mode=OneWay}' Foreground='#99A' FontSize='11' Margin='2,2,0,0'/>
    </StackPanel>
    <Button Grid.Column='1' Tag='from' Background='#464A60' BorderBrush='#889' ToolTip='{Binding FromTip, Mode=OneWay}'>
      <Grid><Image Source='{Binding FromImage, Mode=OneWay}' Stretch='Uniform' Margin='3'/><TextBlock Text='{Binding FromText, Mode=OneWay}' Foreground='#CCD' FontSize='15' TextDecorations='Underline' HorizontalAlignment='Center' VerticalAlignment='Center'/></Grid>
    </Button>
    <TextBlock Grid.Column='2' Text='→' Foreground='#778' HorizontalAlignment='Center' VerticalAlignment='Center'/>
    <Button Grid.Column='3' Tag='to' Background='#3F5248' BorderBrush='#8A9' ToolTip='{Binding ToTip, Mode=OneWay}'>
      <Grid><Image Source='{Binding ToImage, Mode=OneWay}' Stretch='Uniform' Margin='3'/><TextBlock Text='{Binding ToText, Mode=OneWay}' Foreground='#CDC' FontSize='15' TextDecorations='Underline' HorizontalAlignment='Center' VerticalAlignment='Center'/></Grid>
    </Button>
    <Button Grid.Column='4' Tag='clear' Content='✕' Margin='4,28' Visibility='{Binding ClearVisible, Mode=OneWay}' ToolTip='Remove this object from the column'/>
    <Button Grid.Column='5' Tag='remove' Content='Remove row' HorizontalAlignment='Left' VerticalAlignment='Center' Padding='8,2' Margin='8,0'/>
  </Grid>
</DataTemplate>";

        readonly ListBox list = new();
        readonly TextBox search = new() { Width = 180, Margin = new Thickness(4, 0, 12, 0) };
        readonly ComboBox catFilter = new() { Width = 180, Margin = new Thickness(4, 0, 12, 0) };
        readonly ComboBox styleBox = new() { Width = 120, Margin = new Thickness(0) };
        readonly CheckBox onlyEmpty = new() { Content = "Only rows without a match", Foreground = Brushes.Gainsboro, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 12, 0) };
        readonly TextBlock status = new() { Foreground = Brushes.Gainsboro, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(10, 0, 0, 0) };
        List<RowVM> rows = new();
        readonly Window owner;
        public string Style => styleBox.SelectedItem as string ?? StyleMap.Targets[0];
        public Action Changed;

        public StyleMapView(Window owner)
        {
            this.owner = owner;
            Background = new SolidColorBrush(Color.FromRgb(28, 30, 46));
            var bar = new WrapPanel { Margin = new Thickness(8) };
            bar.Children.Add(L("Search")); bar.Children.Add(search);
            bar.Children.Add(L("Category")); bar.Children.Add(catFilter);
            bar.Children.Add(onlyEmpty);
            bar.Children.Add(B("＋ Add row", (_, _) => AddRow()));
            bar.Children.Add(status);
            SetDock(bar, Dock.Top); Children.Add(bar);

            // column headers
            var head = new Grid { Margin = new Thickness(8, 0, 8, 4) };
            foreach (var w in new[] { 210, 190, 16, 190, 34 }) head.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(w) });
            head.ColumnDefinitions.Add(new ColumnDefinition());
            var h1 = Head("Object"); head.Children.Add(h1);
            var h2 = Head("Crossroads"); h2.ToolTip = "Crossroads style: Crossroads, Howling Cliffs, King's Pass, Dirtmouth"; Grid.SetColumn(h2, 1); head.Children.Add(h2);
            styleBox.ItemsSource = StyleMap.Targets; styleBox.SelectedIndex = 0;
            styleBox.ToolTip = "The style to map to (only Greenpath for now)";
            Grid.SetColumn(styleBox, 3); head.Children.Add(styleBox);
            SetDock(head, Dock.Top); Children.Add(head);

            list.ItemTemplate = (DataTemplate)XamlReader.Parse(RowXaml);
            list.Background = Background; list.BorderThickness = new Thickness(0);
            list.HorizontalContentAlignment = HorizontalAlignment.Stretch;
            VirtualizingPanel.SetIsVirtualizing(list, true);
            VirtualizingPanel.SetVirtualizationMode(list, VirtualizationMode.Recycling);
            VirtualizingPanel.SetScrollUnit(list, ScrollUnit.Pixel);
            list.AddHandler(ButtonBase.ClickEvent, new RoutedEventHandler(OnClick));
            Children.Add(list);

            search.TextChanged += (_, _) => Filter();
            catFilter.SelectionChanged += (_, _) => Filter();
            onlyEmpty.Click += (_, _) => Filter();
            styleBox.SelectionChanged += (_, _) => { foreach (var r in rows) r.Refresh(); Filter(); };
        }

        static TextBlock L(string t) => new() { Text = t, Foreground = Brushes.Gainsboro, VerticalAlignment = VerticalAlignment.Center };
        static TextBlock Head(string t) => new() { Text = t, Foreground = Brushes.White, FontSize = 16, FontWeight = FontWeights.SemiBold, HorizontalAlignment = HorizontalAlignment.Center };
        static Button B(string t, RoutedEventHandler h) { var b = new Button { Content = t, Padding = new Thickness(10, 3, 10, 3), Margin = new Thickness(0, 0, 6, 0) }; b.Click += h; return b; }

        public void Reload()
        {
            StyleMap.Load();
            rows = StyleMap.Data.rows.Select(r => new RowVM { Row = r, View = this }).ToList();
            var cats = new[] { "All categories" }.Concat(Library.PictureCategories).ToList();
            catFilter.ItemsSource = cats;
            if (catFilter.SelectedItem == null) catFilter.SelectedIndex = 0;
            Filter();
        }

        void Filter()
        {
            if (catFilter.SelectedItem == null) return;
            string q = search.Text.Trim().ToLowerInvariant(), cat = (string)catFilter.SelectedItem;
            var shown = rows.Where(r =>
                (cat == "All categories" || r.Category == cat) &&
                (q.Length == 0 || (r.Row.name ?? "").ToLowerInvariant().Contains(q) || (r.Row.from ?? "").ToLowerInvariant().Contains(q) || (r.To ?? "").ToLowerInvariant().Contains(q)) &&
                (onlyEmpty.IsChecked != true || r.To == null || r.Row.from == null)).ToList();
            list.ItemsSource = shown;
            int matched = rows.Count(r => r.To != null && r.Row.from != null);
            status.Text = $"{shown.Count} of {rows.Count} rows shown · {matched} matched to {Style} · saved in {System.IO.Path.GetFileName(StyleMap.FilePath)}";
        }

        void OnClick(object sender, RoutedEventArgs e)
        {
            var btn = (e.OriginalSource as DependencyObject) is DependencyObject d ? FindButton(d) : null;
            if (btn?.DataContext is not RowVM vm || btn.Tag is not string tag) return;
            e.Handled = true;
            switch (tag)
            {
                case "from":
                {
                    var key = Pick(StyleMap.Source, vm.Row.from, StyleMap.Pic(vm.Row.from)?.Category);
                    if (key == null) return;
                    vm.Row.from = key;
                    if (string.IsNullOrWhiteSpace(vm.Row.name) || vm.Row.name.StartsWith("Object ")) vm.Row.name = StyleMap.NextName(StyleMap.Data, StyleMap.Pic(key)?.Category);
                    break;
                }
                case "to":
                {
                    var key = Pick(Style, vm.To, StyleMap.Pic(vm.Row.from)?.Category);
                    if (key == null) return;
                    vm.Row.to[Style] = key;
                    break;
                }
                case "clear": vm.Row.to.Remove(Style); break;
                case "remove":
                    if (MessageBox.Show(owner, $"Remove the row \"{vm.Row.name}\"?", "Style mapping", MessageBoxButton.OKCancel) != MessageBoxResult.OK) return;
                    StyleMap.Data.rows.Remove(vm.Row); rows.Remove(vm);
                    StyleMap.Save(); Filter(); Changed?.Invoke();
                    return;
            }
            StyleMap.Save();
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

        void AddRow()
        {
            var key = Pick(StyleMap.Source, null, null);
            if (key == null) return;
            var row = new StyleMap.Row { from = key, name = StyleMap.NextName(StyleMap.Data, StyleMap.Pic(key)?.Category) };
            StyleMap.Data.rows.Add(row);
            StyleMap.Save();
            var vm = new RowVM { Row = row, View = this };
            rows.Add(vm);
            search.Text = ""; catFilter.SelectedIndex = 0; onlyEmpty.IsChecked = false;
            Filter();
            list.SelectedItem = vm; list.ScrollIntoView(vm);
            Changed?.Invoke();
        }

        string Pick(string style, string current, string category)
        {
            var inMap = new HashSet<string>(style == StyleMap.Source ? StyleMap.Data.rows.Select(r => r.from).Where(k => k != null)
                                                                      : StyleMap.Data.rows.Select(r => r.to.TryGetValue(style, out var t) ? t : null).Where(k => k != null));
            var w = new ObjectPicker(owner, style, inMap, current, category, allowImport: style != StyleMap.Source);
            return w.ShowDialog() == true ? w.Picked : null;
        }
    }

    // ---------- choosing an object for a cell ----------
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

        readonly string style;
        readonly HashSet<string> inMap;
        readonly ListBox list = new();
        readonly TextBox search = new() { Width = 170, Margin = new Thickness(4, 0, 10, 0) };
        readonly ComboBox cat = new() { Width = 170, Margin = new Thickness(4, 0, 10, 0) };
        readonly CheckBox notMapped = new() { Content = "Not in the mapping yet", IsChecked = true, Foreground = Brushes.Gainsboro, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 10, 0) };
        readonly ToggleButton regionBtn = new() { Content = "From a region…", Padding = new Thickness(8, 2, 8, 2) };
        readonly TextBlock status = new() { Foreground = Brushes.Gainsboro, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(8, 0, 0, 0), TextWrapping = TextWrapping.Wrap };
        // region
        readonly ComboBox roomBox = new() { Width = 220, Margin = new Thickness(4, 0, 6, 0) };
        readonly Image overview = new() { Stretch = Stretch.Uniform };
        readonly Canvas overlay = new() { Background = Brushes.Transparent };
        readonly Rectangle sel = new() { Stroke = Brushes.Gold, StrokeThickness = 2, Fill = new SolidColorBrush(Color.FromArgb(40, 255, 215, 0)), Visibility = Visibility.Collapsed };
        readonly Border regionPanel = new() { Width = 560, Margin = new Thickness(8, 0, 0, 0), Visibility = Visibility.Collapsed, Background = new SolidColorBrush(Color.FromRgb(20, 22, 32)) };
        Rect? region; Point dragStart; bool dragging;
        List<Item> all = new();
        public string Picked;

        public ObjectPicker(Window owner, string style, HashSet<string> inMap, string current, string category, bool allowImport)
        {
            this.style = style; this.inMap = inMap;
            Owner = owner; Title = $"Pick a {style}-style object"; Width = 1180; Height = 760;
            WindowStartupLocation = WindowStartupLocation.CenterOwner;
            Background = new SolidColorBrush(Color.FromRgb(35, 38, 58));

            var top = new WrapPanel { Margin = new Thickness(8) };
            top.Children.Add(Lbl("Search")); top.Children.Add(search);
            top.Children.Add(Lbl("Category")); top.Children.Add(cat);
            top.Children.Add(notMapped); top.Children.Add(regionBtn);

            list.ItemTemplate = (DataTemplate)XamlReader.Parse(ItemXaml);
            list.Background = new SolidColorBrush(Color.FromRgb(28, 30, 46)); list.BorderThickness = new Thickness(0);
            list.HorizontalContentAlignment = HorizontalAlignment.Stretch;
            VirtualizingPanel.SetIsVirtualizing(list, true);
            VirtualizingPanel.SetVirtualizationMode(list, VirtualizationMode.Recycling);
            list.MouseDoubleClick += (_, _) => Use();

            // region panel: a room's overview picture; drag a rectangle to list only what's in it
            var rp = new DockPanel { Margin = new Thickness(6) };
            var rtop = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 0, 0, 6) };
            rtop.Children.Add(Lbl("Room")); rtop.Children.Add(roomBox);
            var clear = new Button { Content = "Clear region", Padding = new Thickness(8, 2, 8, 2) };
            clear.Click += (_, _) => { region = null; sel.Visibility = Visibility.Collapsed; Filter(); };
            rtop.Children.Add(clear);
            DockPanel.SetDock(rtop, Dock.Top); rp.Children.Add(rtop);
            var hint = Lbl("Drag a rectangle over the part of the room you want to pick from.");
            hint.Margin = new Thickness(0, 6, 0, 0); hint.TextWrapping = TextWrapping.Wrap;
            DockPanel.SetDock(hint, Dock.Bottom); rp.Children.Add(hint);
            var pic = new Grid { VerticalAlignment = VerticalAlignment.Top, HorizontalAlignment = HorizontalAlignment.Left };
            pic.Children.Add(overview); pic.Children.Add(overlay); overlay.Children.Add(sel);
            rp.Children.Add(new ScrollViewer { Content = pic, HorizontalScrollBarVisibility = ScrollBarVisibility.Auto, VerticalScrollBarVisibility = ScrollBarVisibility.Auto });
            regionPanel.Child = rp;
            overlay.MouseLeftButtonDown += (_, e) => { dragStart = e.GetPosition(overlay); dragging = true; overlay.CaptureMouse(); Place(dragStart, dragStart); };
            overlay.MouseMove += (_, e) => { if (dragging) Place(dragStart, e.GetPosition(overlay)); };
            overlay.MouseLeftButtonUp += (_, e) => { if (!dragging) return; dragging = false; overlay.ReleaseMouseCapture(); SetRegion(dragStart, e.GetPosition(overlay)); };
            roomBox.SelectionChanged += (_, _) => ShowRoom();
            regionBtn.Click += (_, _) =>
            {
                regionPanel.Visibility = regionBtn.IsChecked == true ? Visibility.Visible : Visibility.Collapsed;
                if (regionBtn.IsChecked != true) { region = null; sel.Visibility = Visibility.Collapsed; }
                else if (roomBox.SelectedItem == null && roomBox.Items.Count > 0) roomBox.SelectedIndex = 0;
                Filter();
            };

            var bottom = new DockPanel { Margin = new Thickness(8) };
            var buttons = new StackPanel { Orientation = Orientation.Horizontal };
            if (allowImport) buttons.Children.Add(Btn("Import a PNG…", (_, _) =>
            {
                var names = Library.ImportPngs(this, StyleMap.Pic(current)?.Meta, out var problem);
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

            // the objects of this style (pictures used in its rooms), plus imported pictures for target styles
            all = Library.AllPictures.Where(p => Library.InStyle(p, style)).Select(p => new Item
            {
                Key = p.Key, Name = p.Key, Category = p.Category,
                Info = $"{p.Uses.Count(u => u.visible && Library.StyleOf(u.room) == style)}× visible in {p.Uses.Where(u => u.visible && Library.StyleOf(u.room) == style).Select(u => u.room).Distinct().Count()} {style} rooms" + (p.RawImage == null ? " · no sprite file" : ""),
                T = { Path = p.Image },
            }).OrderBy(i => i.Name, StringComparer.OrdinalIgnoreCase).ToList();
            if (allowImport)
                all.AddRange(Library.Imported.Select(kv => new Item { Key = "imported/" + kv.Key, Name = kv.Key + " (imported)", Category = "Imported", Info = $"{kv.Value.w}×{kv.Value.h} px", T = { Path = System.IO.Path.Combine(Library.ImportDir, kv.Value.key + ".png") } }));
            cat.ItemsSource = new[] { "All categories" }.Concat(Library.PictureCategories).ToList();
            cat.SelectedItem = category != null && Library.PictureCategories.Contains(category) ? category : "All categories";
            roomBox.ItemsSource = Library.RoomSizes.Keys.Where(r => Library.StyleOf(r) == style).OrderBy(r => r).ToList();
            search.TextChanged += (_, _) => Filter();
            cat.SelectionChanged += (_, _) => Filter();
            notMapped.Click += (_, _) => Filter();
            Loaded += (_, _) => { Filter(); if (current != null) { var c = all.FirstOrDefault(i => i.Key == current); if (c != null) { list.SelectedItem = c; list.ScrollIntoView(c); } } search.Focus(); };
        }

        static TextBlock Lbl(string t) => new() { Text = t, Foreground = Brushes.Gainsboro, VerticalAlignment = VerticalAlignment.Center };
        static Button Btn(string t, RoutedEventHandler h) { var b = new Button { Content = t, Padding = new Thickness(10, 3, 10, 3), Margin = new Thickness(6, 0, 0, 0) }; b.Click += h; return b; }

        void Use()
        {
            if (list.SelectedItem is Item i) { Picked = i.Key; DialogResult = true; }
        }

        void Filter()
        {
            string q = search.Text.Trim().ToLowerInvariant(), c = cat.SelectedItem as string ?? "All categories", room = roomBox.SelectedItem as string;
            HashSet<string> inRegion = null;
            if (region is Rect r && room != null)
                inRegion = new HashSet<string>(Library.AllPictures.Where(p => p.Uses.Any(u => u.room == room && u.visible && u.rect != null &&
                    new Rect(new Point(u.rect[0], u.rect[1]), new Point(u.rect[2], u.rect[3])).IntersectsWith(r))).Select(p => p.Key));
            var shown = all.Where(i =>
                (c == "All categories" || i.Category == c) &&
                (q.Length == 0 || i.Name.ToLowerInvariant().Contains(q)) &&
                (notMapped.IsChecked != true || !inMap.Contains(i.Key)) &&
                (inRegion == null || inRegion.Contains(i.Key))).ToList();
            list.ItemsSource = shown;
            status.Text = $"{shown.Count} of {all.Count} {style}-style objects" + (inRegion != null ? $" · in the region of {room}" : "") + (notMapped.IsChecked == true ? " · not in the mapping yet" : "") + ". Double-click to use.";
        }

        void ShowRoom()
        {
            region = null; sel.Visibility = Visibility.Collapsed;
            if (roomBox.SelectedItem is not string room) return;
            string f = Neighbors.FlatPath(room);
            if (!File.Exists(f)) { overview.Source = null; status.Text = $"{room} has no overview picture yet (World map > Make missing pictures)"; return; }
            var b = new BitmapImage(); b.BeginInit(); b.UriSource = new Uri(f); b.CacheOption = BitmapCacheOption.OnLoad; b.EndInit(); b.Freeze();
            overview.Source = b;
            double scale = Math.Min(1.0, 540.0 / b.PixelWidth);
            overview.Width = b.PixelWidth * scale; overview.Height = b.PixelHeight * scale;
            overlay.Width = overview.Width; overlay.Height = overview.Height;
            Filter();
        }

        public string ThumbState => $"{all.Count(i => i.T.Requested)} requested, {all.Count(i => i.T.IsLoaded)} loaded; first path {all.FirstOrDefault()?.T.Path}";

        // --pickshot: choose a room and a region (room units) as if dragged
        public void TestRegion(string room, double x0, double y0, double x1, double y1)
        {
            regionBtn.IsChecked = true; regionPanel.Visibility = Visibility.Visible;
            roomBox.SelectedItem = room;
            if (!Library.RoomSizes.TryGetValue(room, out var size) || overlay.Width <= 0) return;
            Point P(double x, double y) => new(x / size[0] * overlay.Width, (1 - y / size[1]) * overlay.Height);
            Place(P(x0, y0), P(x1, y1));
            SetRegion(P(x0, y0), P(x1, y1));
        }

        void Place(Point a, Point b)
        {
            var r = new Rect(a, b);
            Canvas.SetLeft(sel, r.X); Canvas.SetTop(sel, r.Y); sel.Width = r.Width; sel.Height = r.Height;
            sel.Visibility = Visibility.Visible;
        }

        // overview pixels -> room units (the overview shows the whole room, y up)
        void SetRegion(Point a, Point b)
        {
            if (roomBox.SelectedItem is not string room || !Library.RoomSizes.TryGetValue(room, out var size) || overlay.Width <= 0) return;
            Point W(Point p) => new(p.X / overlay.Width * size[0], (1 - p.Y / overlay.Height) * size[1]);
            var r = new Rect(W(a), W(b));
            if (r.Width < 0.2 && r.Height < 0.2) { region = null; sel.Visibility = Visibility.Collapsed; }
            else region = r;
            Filter();
        }
    }
}
