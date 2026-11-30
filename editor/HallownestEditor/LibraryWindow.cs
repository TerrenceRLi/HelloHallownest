using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace HallownestEditor
{
    // Library window (top bar "Library"): pictures and special objects of all exported rooms, in
    // categories; export/import pictures; replace a picture by another one (reskin).
    public class LibraryWindow : Window
    {
        public class Row : INotifyPropertyChanged
        {
            public Library.Picture Pic;
            public Library.Special Spec;
            public string ImportedName;                  // a row for an imported picture (picker only)
            public string ImagePath;
            public string Name { get; set; }
            public string Category { get; set; }
            public string Info { get; set; }
            public string Replaced { get; set; }
            BitmapSource thumb; bool loading;
            public BitmapSource Thumb
            {
                get
                {
                    if (thumb != null || loading || ImagePath == null) return thumb;
                    loading = true;
                    string p = ImagePath;
                    Task.Run(() =>
                    {
                        try
                        {
                            var b = new BitmapImage();
                            b.BeginInit(); b.UriSource = new Uri(p); b.DecodePixelHeight = 44; b.CacheOption = BitmapCacheOption.OnLoad; b.EndInit(); b.Freeze();
                            thumb = b;
                        }
                        catch { }
                        Application.Current?.Dispatcher.BeginInvoke(() => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Thumb))));
                    });
                    return null;
                }
            }
            public void Refresh() { foreach (var n in new[] { nameof(Name), nameof(Category), nameof(Info), nameof(Replaced) }) PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(n)); }
            public event PropertyChangedEventHandler PropertyChanged;
        }

        static readonly Brush Bg = new SolidColorBrush(Color.FromRgb(35, 38, 58)), Panel = new SolidColorBrush(Color.FromRgb(28, 30, 46)), Fg = Brushes.Gainsboro;
        const string ItemXaml = @"<DataTemplate xmlns='http://schemas.microsoft.com/winfx/2006/xaml/presentation'>
  <Grid Height='48'>
    <Grid.ColumnDefinitions><ColumnDefinition Width='64'/><ColumnDefinition Width='*'/></Grid.ColumnDefinitions>
    <Border Background='#40000000' Margin='2'><Image Source='{Binding Thumb}' Stretch='Uniform'/></Border>
    <StackPanel Grid.Column='1' Margin='6,2' VerticalAlignment='Center'>
      <TextBlock Text='{Binding Name}' Foreground='White' FontWeight='SemiBold' TextTrimming='CharacterEllipsis'/>
      <TextBlock Foreground='#AAB' FontSize='11' TextTrimming='CharacterEllipsis'><Run Text='{Binding Category, Mode=OneWay}'/><Run Text='  ·  '/><Run Text='{Binding Info, Mode=OneWay}'/><Run Text='{Binding Replaced, Mode=OneWay}' Foreground='#7CF'/></TextBlock>
    </StackPanel>
  </Grid>
</DataTemplate>";

        readonly bool picker;                 // choose a replacement picture
        readonly TabControl tabs = new();
        readonly ListBox picList = new(), specList = new();
        readonly TextBox search = new() { Width = 200, Margin = new Thickness(4, 0, 12, 0) };
        readonly ComboBox catFilter = new() { Width = 190, Margin = new Thickness(4, 0, 12, 0) }, roomFilter = new() { Width = 200, Margin = new Thickness(4, 0, 12, 0) };
        readonly CheckBox onlyReplaced = new() { Content = "Only replaced", Foreground = Fg, VerticalAlignment = VerticalAlignment.Center };
        readonly StackPanel detail = new() { Margin = new Thickness(10) };
        readonly TextBlock status = new() { Foreground = Fg, Margin = new Thickness(8, 4, 8, 4) };
        List<Row> picRows = new(), specRows = new();
        public string Picked;                  // picker result: sprite name or "imported/NAME"
        public Action Changed;                 // the room view redraws (replacements changed)
        readonly string currentRoom;

        public LibraryWindow(Window owner, string room, bool pick = false, string pickCategory = null)
        {
            picker = pick; currentRoom = room;
            Owner = owner;
            Title = pick ? "Choose the replacement picture" : "Object library";
            Width = pick ? 760 : 1180; Height = pick ? 640 : 760;
            WindowStartupLocation = WindowStartupLocation.CenterOwner;
            Background = Bg;

            var template = (DataTemplate)XamlReader.Parse(ItemXaml);
            foreach (var l in new[] { picList, specList })
            {
                l.ItemTemplate = template;
                l.Background = Panel; l.Foreground = Fg; l.BorderThickness = new Thickness(0);
                l.HorizontalContentAlignment = HorizontalAlignment.Stretch;
                l.SelectionMode = pick ? SelectionMode.Single : SelectionMode.Extended;
                VirtualizingPanel.SetIsVirtualizing(l, true);
                VirtualizingPanel.SetVirtualizationMode(l, VirtualizationMode.Recycling);
                ScrollViewer.SetHorizontalScrollBarVisibility(l, ScrollBarVisibility.Disabled);
                l.SelectionChanged += (_, _) => ShowDetail();
            }
            picList.MouseDoubleClick += (_, _) => { if (picker && Selected().FirstOrDefault() is Row r) { Picked = r.ImportedName != null ? "imported/" + r.ImportedName : r.Pic.Key; DialogResult = true; } };

            var top = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(8) };
            top.Children.Add(Label("Search")); top.Children.Add(search);
            top.Children.Add(Label("Category")); top.Children.Add(catFilter);
            top.Children.Add(Label("Rooms")); top.Children.Add(roomFilter);
            if (!pick) top.Children.Add(onlyReplaced);
            search.TextChanged += (_, _) => Filter();
            catFilter.SelectionChanged += (_, _) => Filter();
            roomFilter.SelectionChanged += (_, _) => Filter();
            onlyReplaced.Click += (_, _) => Filter();

            tabs.Items.Add(new TabItem { Header = "Pictures", Content = picList });
            if (!pick) tabs.Items.Add(new TabItem { Header = "Special objects", Content = specList });
            tabs.SelectionChanged += (s, e) => { if (e.Source == tabs) { FillCategories(); Filter(); ShowDetail(); } };
            tabs.Background = Panel;

            var bottom = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(8, 0, 8, 8) };
            if (pick)
            {
                bottom.Children.Add(Btn("Import a new picture…", (_, _) => { var n = ImportFiles(); if (n.Count > 0) { Picked = "imported/" + n[0]; DialogResult = true; } }));
                bottom.Children.Add(Btn("Use selected", (_, _) => { if (Selected().FirstOrDefault() is Row r) { Picked = r.ImportedName != null ? "imported/" + r.ImportedName : r.Pic.Key; DialogResult = true; } }));
            }
            else
            {
                bottom.Children.Add(Btn("Export selected…", (_, _) => ExportSelected()));
                bottom.Children.Add(Btn("Export shown list…", (_, _) => ExportShown()));
                bottom.Children.Add(Btn("Import pictures…", (_, _) => { var n = ImportFiles(); if (n.Count > 0) { status.Text = $"imported {n.Count}: {string.Join(", ", n)} (category Imported)"; Reload(); } }));
                bottom.Children.Add(Btn("Rescan rooms", (_, _) => Reload(true)));
            }
            bottom.Children.Add(status);

            var grid = new Grid { Background = Bg };
            grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            grid.RowDefinitions.Add(new RowDefinition());
            grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(pick ? 1 : 1.25, GridUnitType.Star) });
            if (!pick) grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            Grid.SetColumnSpan(top, 2); grid.Children.Add(top);
            Grid.SetRow(tabs, 1); grid.Children.Add(tabs);
            if (!pick)
            {
                var sv = new ScrollViewer { Content = detail, VerticalScrollBarVisibility = ScrollBarVisibility.Auto, Background = Panel, Margin = new Thickness(6, 0, 0, 0) };
                Grid.SetRow(sv, 1); Grid.SetColumn(sv, 1); grid.Children.Add(sv);
            }
            Grid.SetRow(bottom, 2); Grid.SetColumnSpan(bottom, 2); grid.Children.Add(bottom);
            Content = grid;

            KeyDown += (_, e) => { if (e.Key == Key.Escape) Close(); };
            Loaded += (_, _) => { Reload(Library.Pictures.Count == 0); if (pickCategory != null) catFilter.SelectedItem = pickCategory; };
        }

        public void ShowTab(int i) { tabs.SelectedIndex = i; }
        public void SelectName(string name)
        {
            var rows = (List.ItemsSource as IEnumerable<Row>)?.ToList();
            var r = rows?.FirstOrDefault(x => x.Name == name || x.Pic?.Key == name || x.Spec?.Name == name);
            if (r == null) { search.Text = name; return; }
            List.SelectedItem = r; List.ScrollIntoView(r);
        }

        static TextBlock Label(string t) => new() { Text = t, Foreground = Fg, VerticalAlignment = VerticalAlignment.Center };
        static Button Btn(string t, RoutedEventHandler h) { var b = new Button { Content = t, Margin = new Thickness(0, 0, 6, 0), Padding = new Thickness(10, 3, 10, 3) }; b.Click += h; return b; }
        bool OnPictures => tabs.SelectedIndex <= 0;
        ListBox List => OnPictures ? picList : specList;
        IEnumerable<Row> Selected() => List.SelectedItems.Cast<Row>();

        void Reload(bool rescan = false)
        {
            Cursor = Cursors.Wait;
            try
            {
                if (rescan || Library.Pictures.Count == 0) Library.Scan();
                else { Library.LoadStore(); Library.LoadSprites(); }
                Reskin.Load();
                picRows = Library.Pictures.Select(p => new Row { Pic = p, ImagePath = p.Image, Name = p.Key }).ToList();
                foreach (var kv in Library.Imported)
                    picRows.Add(new Row { ImportedName = kv.Key, ImagePath = Path.Combine(Library.ImportDir, kv.Value.key + ".png"), Name = kv.Key + "  (imported)" });
                specRows = Library.Specials.Select(s => new Row { Spec = s, ImagePath = s.SampleImage, Name = s.Name }).ToList();
                foreach (var r in picRows.Concat(specRows)) Describe(r);
                var rooms = Library.Pictures.SelectMany(p => p.Rooms).Concat(Library.Specials.SelectMany(s => s.Rooms)).Distinct().OrderBy(x => x).ToList();
                var areas = rooms.Select(Area).Distinct().OrderBy(x => x).Select(a => "area: " + a);
                roomFilter.ItemsSource = new[] { "All rooms" }.Concat(areas).Concat(rooms).ToList();
                roomFilter.SelectedIndex = 0;
                FillCategories();
                Filter();
                status.Text = $"{Library.Pictures.Count} pictures ({Library.Sprites.Count} saved as sprites), {Library.Specials.Count} special objects, {Library.Imported.Count} imported, {Reskin.File_.rules.Count} replacements";
            }
            finally { Cursor = null; }
        }

        public static string Area(string room)
        {
            if (room.StartsWith("Crossroads")) return "Crossroads";
            if (room.StartsWith("Cliffs") || room == "Room_nailmaster" || room == "Fungus1_28") return "Howling Cliffs";
            if (room == "Town" || room.StartsWith("Room_") || room.StartsWith("Grimm_")) return room is "Room_Charm_Shop" or "Room_Mender_House" or "Room_ruinhouse" ? "Crossroads" : "Dirtmouth";
            if (room.StartsWith("Tutorial")) return "King's Pass";
            if (room.StartsWith("Fungus1")) return "Greenpath";
            int u = room.IndexOf('_');
            return u > 0 ? room[..u] : room;
        }

        void Describe(Row r)
        {
            if (r.Pic != null)
            {
                r.Category = r.Pic.Category;
                int rooms = r.Pic.Rooms.Count();
                r.Info = $"{r.Pic.Uses.Count}× in {rooms} room{(rooms == 1 ? "" : "s")} · {r.Pic.Depth}" + (r.Pic.RawImage == null ? " · no sprite file" : "");
                var rules = Reskin.File_.rules.Where(x => x.from == r.Pic.Key).ToList();
                r.Replaced = rules.Count == 0 ? "" : "  → " + string.Join(", ", rules.Select(x => Short(x.to) + (x.rooms?.Count > 0 ? $" ({x.rooms.Count} rooms)" : "")));
            }
            else if (r.Spec != null)
            {
                r.Category = r.Spec.Category;
                int rooms = r.Spec.Rooms.Count();
                r.Info = $"{r.Spec.Uses.Count}× in {rooms} room{(rooms == 1 ? "" : "s")}";
                r.Replaced = "";
            }
            else { r.Category = "Imported"; var m = Library.Imported[r.ImportedName]; r.Info = $"{m.w}×{m.h} px, {m.ppu} px/unit"; r.Replaced = ""; }
            r.Refresh();
        }
        static string Short(string key) => key.StartsWith("imported/") ? key[9..] + " (imported)" : key;

        void FillCategories()
        {
            var cats = OnPictures ? Library.PictureCategories : Library.SpecialCategories;
            var rows = OnPictures ? picRows : specRows;
            var counts = rows.GroupBy(r => r.Category).ToDictionary(g => g.Key ?? "", g => g.Count());
            object keep = catFilter.SelectedItem;
            catFilter.ItemsSource = new[] { "All categories" }.Concat(cats.Select(c => c)).ToList();
            catFilter.ItemTemplate = null;
            catFilter.SelectedItem = keep is string k && cats.Contains(k) ? k : "All categories";
        }

        void Filter()
        {
            if (catFilter.SelectedItem == null || roomFilter.SelectedItem == null) return;
            string q = search.Text.Trim().ToLowerInvariant(), cat = (string)catFilter.SelectedItem, room = (string)roomFilter.SelectedItem;
            bool RoomOk(IEnumerable<string> rooms) => room == "All rooms" || (room.StartsWith("area: ") ? rooms.Any(x => Area(x) == room[6..]) : rooms.Contains(room));
            var rows = (OnPictures ? picRows : specRows).Where(r =>
                (cat == "All categories" || r.Category == cat) &&
                (q.Length == 0 || r.Name.ToLowerInvariant().Contains(q) || (r.Spec?.What.ToLowerInvariant().Contains(q) ?? false)) &&
                (r.ImportedName != null ? room == "All rooms" : RoomOk(r.Pic?.Rooms ?? r.Spec.Rooms)) &&
                (onlyReplaced.IsChecked != true || r.Replaced?.Length > 0)).ToList();
            List.ItemsSource = rows;
            ((TabItem)tabs.Items[0]).Header = $"Pictures ({(OnPictures ? rows.Count : picRows.Count)})";
            if (tabs.Items.Count > 1) ((TabItem)tabs.Items[1]).Header = $"Special objects ({(!OnPictures ? rows.Count : specRows.Count)})";
        }

        // ---------- the detail panel ----------
        void ShowDetail()
        {
            if (picker) return;
            detail.Children.Clear();
            var sel = Selected().ToList();
            if (sel.Count == 0) { detail.Children.Add(Text("Select a picture or object. Ctrl/Shift-click selects several (to change their category together).", 12, "#AAB")); return; }
            var first = sel[0];
            if (sel.Count == 1 && first.ImagePath != null && File.Exists(first.ImagePath))
            {
                try
                {
                    var b = new BitmapImage(); b.BeginInit(); b.UriSource = new Uri(first.ImagePath); b.DecodePixelHeight = 220; b.CacheOption = BitmapCacheOption.OnLoad; b.EndInit();
                    detail.Children.Add(new Border { Background = new SolidColorBrush(Color.FromArgb(255, 70, 74, 96)), Child = new Image { Source = b, MaxHeight = 220, Stretch = Stretch.Uniform }, Margin = new Thickness(0, 0, 0, 8), Padding = new Thickness(4) });
                }
                catch { }
            }
            detail.Children.Add(Text(sel.Count == 1 ? first.Name : $"{sel.Count} selected", 16, "#FFF"));

            if (first.ImportedName != null && sel.Count == 1) { ImportedDetail(first); return; }

            // category
            var cats = first.Pic != null || first.ImportedName != null ? Library.PictureCategories : Library.SpecialCategories;
            var catBox = new ComboBox { ItemsSource = cats, SelectedItem = sel.Select(r => r.Category).Distinct().Count() == 1 ? first.Category : null, Width = 220, HorizontalAlignment = HorizontalAlignment.Left };
            catBox.SelectionChanged += (_, _) =>
            {
                if (catBox.SelectedItem is not string c) return;
                foreach (var r in sel) { if (r.Pic != null) Library.SetCategory(r.Pic, c); else if (r.Spec != null) Library.SetCategory(r.Spec, c); Describe(r); }
                Library.SaveStore();
                status.Text = $"category of {sel.Count} set to {c}";
            };
            detail.Children.Add(Row2("Category", catBox));
            if (sel.Count > 1) return;

            var note = new TextBox { Text = first.Pic?.Note ?? first.Spec?.Note ?? "", Width = 320, HorizontalAlignment = HorizontalAlignment.Left };
            note.LostFocus += (_, _) =>
            {
                var store = first.Pic != null ? Library.Store.pictures : Library.Store.special;
                string key = first.Pic?.Key ?? first.Spec.Key;
                if (!store.TryGetValue(key, out var c)) store[key] = c = new Library.Choice();
                c.note = note.Text.Length == 0 ? null : note.Text;
                Library.SaveStore();
            };
            detail.Children.Add(Row2("Note", note));

            if (first.Spec != null)
            {
                detail.Children.Add(Text("What it is: " + Define(first.Spec), 12, "#DDE"));
                detail.Children.Add(Text("Components: " + string.Join(", ", first.Spec.Components), 11, "#AAB"));
                if (first.Spec.Sprite != null) detail.Children.Add(Text("Picture: " + first.Spec.Sprite, 11, "#AAB"));
                detail.Children.Add(Text("Rooms: " + string.Join(", ", first.Spec.Rooms), 11, "#AAB"));
                return;
            }

            var p = first.Pic;
            var meta = p.Meta;
            detail.Children.Add(Text(meta != null ? $"Sprite {meta.w}×{meta.h} px, {meta.ppu} px/unit, pivot ({meta.pivot[0]:0.##}, {meta.pivot[1]:0.##}), texture {meta.texture}" : "Not saved as a sprite yet: run the game's `sprites` command in its rooms (tools/dump-sprites.sh). Export/replace need it.", 11, "#AAB"));
            detail.Children.Add(Text("Materials: " + string.Join(", ", p.Materials), 11, "#AAB"));
            detail.Children.Add(Text($"Used {p.Uses.Count}× in: " + string.Join(", ", p.Uses.GroupBy(u => u.room).Select(g => g.Count() > 1 ? $"{g.Key} ({g.Count()})" : g.Key)), 11, "#AAB"));

            // replacements
            detail.Children.Add(Text("Replace with another picture", 14, "#FFF", new Thickness(0, 14, 0, 4)));
            var rules = Reskin.File_.rules.Where(x => x.from == p.Key).ToList();
            foreach (var rule in rules) detail.Children.Add(RuleEditor(first, rule));
            var add = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 6, 0, 0) };
            add.Children.Add(Btn("Replace with…", (_, _) => AddRule(first, null)));
            add.Children.Add(Btn("Import a picture as its replacement…", (_, _) => { var n = ImportFiles(meta); if (n.Count > 0) AddRule(first, "imported/" + n[0]); }));
            detail.Children.Add(add);
        }

        void ImportedDetail(Row r)
        {
            var m = Library.Imported[r.ImportedName];
            detail.Children.Add(Text($"{m.w}×{m.h} px · file {Path.Combine(Library.ImportDir, m.key + ".png")}", 11, "#AAB"));
            var ppu = new TextBox { Text = m.ppu.ToString("0.##"), Width = 60 };
            var px = new TextBox { Text = m.pivot[0].ToString("0.###"), Width = 60 };
            var py = new TextBox { Text = m.pivot[1].ToString("0.###"), Width = 60 };
            var sp = new StackPanel { Orientation = Orientation.Horizontal };
            sp.Children.Add(ppu); sp.Children.Add(Label("  pivot x ")); sp.Children.Add(px); sp.Children.Add(Label(" y ")); sp.Children.Add(py);
            detail.Children.Add(Row2("Pixels per unit", sp));
            detail.Children.Add(Text("Pivot: 0..1 from the bottom-left (0.5 0.5 = centre). The game's sprites mostly use 64 pixels per unit.", 11, "#AAB"));
            detail.Children.Add(Btn("Apply", (_, _) =>
            {
                if (float.TryParse(ppu.Text, out var v) && v > 0) m.ppu = v;
                if (float.TryParse(px.Text, out var a)) m.pivot[0] = a;
                if (float.TryParse(py.Text, out var b)) m.pivot[1] = b;
                Library.SaveImported(); SaveRules(); Describe(r);
            }));
            var users = Reskin.File_.rules.Where(x => x.to == "imported/" + r.ImportedName).Select(x => x.from).ToList();
            detail.Children.Add(Text(users.Count > 0 ? "Replaces: " + string.Join(", ", users) : "Not used as a replacement yet.", 11, "#AAB", new Thickness(0, 10, 0, 0)));
        }

        UIElement RuleEditor(Row row, ReskinRule rule)
        {
            var box = new Border { BorderBrush = new SolidColorBrush(Color.FromRgb(80, 90, 130)), BorderThickness = new Thickness(1), Padding = new Thickness(8), Margin = new Thickness(0, 4, 0, 4) };
            var sp = new StackPanel(); box.Child = sp;
            var head = new StackPanel { Orientation = Orientation.Horizontal };
            string img = Reskin.ImagePath(rule.to);
            if (img != null && File.Exists(img))
            {
                var b = new BitmapImage(); b.BeginInit(); b.UriSource = new Uri(img); b.DecodePixelHeight = 60; b.CacheOption = BitmapCacheOption.OnLoad; b.EndInit();
                head.Children.Add(new Border { Background = new SolidColorBrush(Color.FromRgb(70, 74, 96)), Child = new Image { Source = b, Height = 60, MaxWidth = 140, Stretch = Stretch.Uniform }, Margin = new Thickness(0, 0, 8, 0) });
            }
            head.Children.Add(Text("→ " + Short(rule.to) + (Reskin.Meta(rule.to) == null ? "  (picture not found!)" : ""), 13, "#7CF"));
            sp.Children.Add(head);

            var scope = new ComboBox { Width = 260, HorizontalAlignment = HorizontalAlignment.Left };
            var rooms = row.Pic.Rooms.ToList();
            var options = new List<string> { "Every room" };
            options.AddRange(rooms.Select(Area).Distinct().Select(a => "Rooms of " + a));
            if (currentRoom != null && rooms.Contains(currentRoom)) options.Add("Only " + currentRoom);
            string cur = rule.rooms == null || rule.rooms.Count == 0 ? "Every room" : rule.rooms.Count == 1 ? "Only " + rule.rooms[0] : options.FirstOrDefault(o => o.StartsWith("Rooms of ") && rooms.Where(x => Area(x) == o[9..]).OrderBy(x => x).SequenceEqual(rule.rooms.OrderBy(x => x))) ?? $"{rule.rooms.Count} rooms";
            if (!options.Contains(cur)) options.Add(cur);
            scope.ItemsSource = options; scope.SelectedItem = cur;
            scope.SelectionChanged += (_, _) =>
            {
                var s = (string)scope.SelectedItem;
                rule.rooms = s == "Every room" ? null : s.StartsWith("Only ") ? new List<string> { s[5..] } : s.StartsWith("Rooms of ") ? rooms.Where(x => Area(x) == s[9..]).OrderBy(x => x).ToList() : rule.rooms;
                SaveRules(); Describe(row);
            };
            sp.Children.Add(Row2("Where", scope));

            var fit = new ComboBox { ItemsSource = new[] { "box", "keep" }, SelectedItem = rule.fit ?? "box", Width = 80 };
            fit.SelectionChanged += (_, _) => { rule.fit = (string)fit.SelectedItem; SaveRules(); };
            var fitRow = new StackPanel { Orientation = Orientation.Horizontal };
            fitRow.Children.Add(fit); fitRow.Children.Add(Text("  box = stretched into the old picture's rectangle · keep = its own size", 11, "#AAB"));
            sp.Children.Add(Row2("Fit", fitRow));

            TextBox Num(float v, Action<float> set) { var t = new TextBox { Text = v.ToString("0.###"), Width = 56, Margin = new Thickness(0, 0, 6, 0) }; t.LostFocus += (_, _) => { if (float.TryParse(t.Text, out var f)) { set(f); SaveRules(); } }; return t; }
            var adj = new StackPanel { Orientation = Orientation.Horizontal };
            adj.Children.Add(Label("scale x ")); adj.Children.Add(Num(rule.sx, f => rule.sx = f));
            adj.Children.Add(Label("y ")); adj.Children.Add(Num(rule.sy, f => rule.sy = f));
            adj.Children.Add(Label("  move x ")); adj.Children.Add(Num(rule.dx, f => rule.dx = f));
            adj.Children.Add(Label("y ")); adj.Children.Add(Num(rule.dy, f => rule.dy = f));
            sp.Children.Add(Row2("Adjust", adj));
            var flips = new StackPanel { Orientation = Orientation.Horizontal };
            var fx = new CheckBox { Content = "flip x  ", IsChecked = rule.flipX, Foreground = Fg }; fx.Click += (_, _) => { rule.flipX = fx.IsChecked == true; SaveRules(); };
            var fy = new CheckBox { Content = "flip y", IsChecked = rule.flipY, Foreground = Fg }; fy.Click += (_, _) => { rule.flipY = fy.IsChecked == true; SaveRules(); };
            flips.Children.Add(fx); flips.Children.Add(fy);
            sp.Children.Add(Row2("", flips));
            var btns = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 4, 0, 0) };
            btns.Children.Add(Btn("Change picture…", (_, _) => { var k = Pick(row); if (k != null) { rule.to = k; SaveRules(); Describe(row); ShowDetail(); } }));
            btns.Children.Add(Btn("Remove", (_, _) => { Reskin.File_.rules.Remove(rule); SaveRules(); Describe(row); ShowDetail(); }));
            sp.Children.Add(btns);
            return box;
        }

        string Pick(Row row)
        {
            var w = new LibraryWindow(this, currentRoom, true, row.Pic?.Category);
            return w.ShowDialog() == true ? w.Picked : null;
        }

        void AddRule(Row row, string to)
        {
            to ??= Pick(row);
            if (to == null) return;
            Reskin.File_.rules.Add(new ReskinRule { from = row.Pic.Key, to = to, fit = "box" });
            SaveRules(); Describe(row); ShowDetail();
        }

        void SaveRules()
        {
            try { status.Text = Reskin.Save() + " · open rooms show it after the next redraw; the game on the next room entry"; Changed?.Invoke(); }
            catch (Exception e) { status.Text = "couldn't save: " + e.Message; }
        }

        // ---------- export / import ----------
        void ExportSelected()
        {
            var rows = Selected().Where(r => r.Pic != null || r.ImportedName != null).ToList();
            if (rows.Count == 0) { status.Text = "select pictures first (special objects can't be exported as pictures)"; return; }
            Export(rows);
        }
        void ExportShown() => Export(((IEnumerable<Row>)List.ItemsSource ?? Enumerable.Empty<Row>()).Where(r => r.Pic != null || r.ImportedName != null).ToList());

        void Export(List<Row> rows)
        {
            if (rows.Count == 0) { status.Text = "nothing to export"; return; }
            var dlg = new Microsoft.Win32.OpenFolderDialog { Title = $"Export {rows.Count} picture(s) to…" };
            if (dlg.ShowDialog(this) != true) return;
            int n = 0, raw = 0;
            foreach (var r in rows)
            {
                var meta = r.Pic?.Meta ?? (r.ImportedName != null ? Library.Imported[r.ImportedName] : null);
                string src = r.Pic?.RawImage ?? r.Pic?.SampleImage ?? (r.ImportedName != null ? r.ImagePath : null);
                if (src == null || !File.Exists(src)) continue;
                string name = r.ImportedName ?? r.Pic.Key;
                string safe = new string(name.Select(c => Path.GetInvalidFileNameChars().Contains(c) ? '_' : c).ToArray());
                File.Copy(src, Path.Combine(dlg.FolderName, safe + ".png"), true);
                if (meta != null)
                {
                    File.WriteAllText(Path.Combine(dlg.FolderName, safe + ".json"), JsonSerializer.Serialize(new { name, meta.w, meta.h, meta.ppu, meta.pivot, meta.texture, category = r.Category }, Json.Write));
                    raw++;
                }
                n++;
            }
            status.Text = $"exported {n} pictures to {dlg.FolderName}" + (raw < n ? $" ({n - raw} without a sprite file: as captured in the room, with its rotation/scale)" : "") + ". Each .json holds its size, pixels per unit and pivot; keep it next to the PNG for importing.";
        }

        // Import PNGs (with an optional .json from Export next to them). Returns the imported names.
        List<string> ImportFiles(Library.SpriteMeta like = null)
        {
            var dlg = new Microsoft.Win32.OpenFileDialog { Filter = "PNG pictures|*.png", Multiselect = true, Title = "Import pictures" };
            if (dlg.ShowDialog(this) != true) return new();
            Directory.CreateDirectory(Library.ImportDir);
            var names = new List<string>();
            foreach (var f in dlg.FileNames)
            {
                string name = Path.GetFileNameWithoutExtension(f);
                string key = new string(name.Select(c => char.IsLetterOrDigit(c) || c == '_' || c == '-' || c == '.' ? c : '_').ToArray());
                int w = 1, h = 1;
                try { var b = BitmapFrame.Create(new Uri(f), BitmapCreateOptions.DelayCreation, BitmapCacheOption.None); w = b.PixelWidth; h = b.PixelHeight; } catch { status.Text = "not a readable PNG: " + f; continue; }
                var m = new Library.SpriteMeta { key = key, name = name, w = w, h = h, ppu = like?.ppu ?? 64, pivot = like != null ? (float[])like.pivot.Clone() : new[] { 0.5f, 0.5f } };
                string side = Path.ChangeExtension(f, ".json");
                if (File.Exists(side))
                    try
                    {
                        using var doc = JsonDocument.Parse(File.ReadAllText(side));
                        if (doc.RootElement.TryGetProperty("ppu", out var p)) m.ppu = p.GetSingle();
                        if (doc.RootElement.TryGetProperty("pivot", out var pv)) m.pivot = pv.EnumerateArray().Select(x => x.GetSingle()).ToArray();
                        // the picture may have been resized: keep its size in the world
                        if (doc.RootElement.TryGetProperty("w", out var ow) && ow.GetInt32() > 0 && ow.GetInt32() != w) m.ppu = m.ppu * w / ow.GetInt32();
                    }
                    catch { }
                string dst = Path.Combine(Library.ImportDir, key + ".png");
                if (!string.Equals(Path.GetFullPath(f), Path.GetFullPath(dst), StringComparison.OrdinalIgnoreCase)) File.Copy(f, dst, true);
                Library.Imported[name] = m;
                names.Add(name);
            }
            Library.SaveImported();
            if (names.Count > 0) { SaveRules(); Reload(); }
            return names;
        }

        public static string Define(Library.Special s)
        {
            var c = s.Components;
            string d = s.What switch
            {
                "Animated" => c.Contains("tk2dSpriteAnimator") ? "a picture that plays a tk2d animation (flames, flags, creatures)" : "a picture animated by a Unity Animator",
                "Particles & effects" => "a particle system (dust, sparks, falling bits): drawn by the game, no fixed picture",
                "Swaying plants" => "grass/plants that sway and react when the Knight walks through or hits them",
                "Breakables" => "breaks when hit (walls, poles, pots, vines), often remembered in the save",
                "Enemies" => "an enemy (has health)",
                "Hazards" => "hurts the Knight on touch (spikes, acid, thorns)",
                "NPCs & interactive" => "something to talk to or use (NPC, bench, lever, door, shop)",
                "Pickups & chests" => "gives something (geo rock, chest, item)",
                "Transitions & doors" => "leads to another room",
                "Camera & trigger zones" => "an invisible area that does something when the Knight enters (camera lock, events)",
                "Water & drips" => "falling drips or water effects",
                "Text" => "text drawn in the world",
                "Screen blend effects" => "a full-screen blur/blend layer for depth",
                "Mesh art (tk2d)" => "a picture drawn by a tk2d sprite mesh (not a Unity sprite): can't be reskinned like pictures yet",
                "Audio" => "a sound source",
                _ => "an object with scripts (PlayMaker FSMs or game code)",
            };
            return d;
        }

        static TextBlock Text(string t, double size, string color, Thickness? margin = null) =>
            new() { Text = t, FontSize = size, Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString(color)), TextWrapping = TextWrapping.Wrap, Margin = margin ?? new Thickness(0, 2, 0, 2) };
        static UIElement Row2(string label, UIElement e)
        {
            var g = new Grid { Margin = new Thickness(0, 3, 0, 3) };
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(90) });
            g.ColumnDefinitions.Add(new ColumnDefinition());
            g.Children.Add(Label(label));
            Grid.SetColumn(e, 1); g.Children.Add(e);
            return g;
        }
    }
}
