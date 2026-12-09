using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;

namespace HallownestEditor
{
    // The new Object Library (the user's "Editor Changes", 2026-12-07). Its own top-level window: the editor opens it,
    // and it stays open when the editor closes. Four tabs:
    //   Object detail (default)  - list with filters | the picture and its details | the room preview with the map
    //   Regions                  - assign each sprite a region: one by one (type-ahead name field) or as a list (drag)
    //   Object categories        - the same, for what the object is ("stone walls", "planks", ...)
    //   Style mapping            - style > region columns x category rows; each cell lists its sprites
    // Undo/redo: Ctrl+Z / Ctrl+Y (ObjectStore). Double-tap Right arrow: show the previewed room in the editor.
    public class ObjectLibraryWindow : Window
    {
        public static ObjectLibraryWindow Instance;
        static readonly Brush Bg = new SolidColorBrush(Color.FromRgb(30, 33, 48)), Panel = new SolidColorBrush(Color.FromRgb(24, 26, 38)),
                              Bar = new SolidColorBrush(Color.FromRgb(42, 46, 64)), Fg = new SolidColorBrush(Color.FromRgb(221, 221, 238)),
                              Dim = new SolidColorBrush(Color.FromRgb(140, 146, 170)), Accent = new SolidColorBrush(Color.FromRgb(255, 140, 60));

        readonly TabControl tabs = new() { Background = Bg };
        readonly Grid root = new();
        readonly FullMap fullMap = new();
        readonly TextBlock status = new() { Foreground = Dim, Margin = new Thickness(8, 2, 8, 2) };
        DetailTab detail; Categorizer regions, categories; MappingTab mapping;
        DateTime lastRight = DateTime.MinValue;

        public static ObjectLibraryWindow Open()
        {
            if (Instance != null && Instance.IsLoaded) { if (Instance.WindowState == WindowState.Minimized) Instance.WindowState = WindowState.Normal; Instance.Activate(); return Instance; }
            Instance = new ObjectLibraryWindow(); Instance.Show(); return Instance;
        }

        ObjectLibraryWindow()
        {
            Title = "Object Library"; Width = 1500; Height = 920; Background = Bg; WindowState = WindowState.Maximized;
            FontFamily = new FontFamily("Segoe UI"); FontSize = 12; Foreground = Fg;
            var dock = new DockPanel();
            var top = new DockPanel { Background = Bar };
            var undoB = new Button { Content = "↶ Undo", Margin = new Thickness(4), Padding = new Thickness(8, 2, 8, 2), ToolTip = "Ctrl+Z" };
            var redoB = new Button { Content = "↷ Redo", Margin = new Thickness(4), Padding = new Thickness(8, 2, 8, 2), ToolTip = "Ctrl+Y" };
            var editorB = new Button { Content = "Editor ◀", Margin = new Thickness(4), Padding = new Thickness(8, 2, 8, 2), ToolTip = "Show the room editor (it stays open)" };
            undoB.Click += (_, _) => Undo(); redoB.Click += (_, _) => Redo(); editorB.Click += (_, _) => ShowEditor(null, null);
            var left = new StackPanel { Orientation = Orientation.Horizontal };
            left.Children.Add(editorB); left.Children.Add(undoB); left.Children.Add(redoB);
            DockPanel.SetDock(left, Dock.Left); top.Children.Add(left); top.Children.Add(status);
            DockPanel.SetDock(top, Dock.Top); dock.Children.Add(top);
            dock.Children.Add(tabs);
            root.Children.Add(dock); root.Children.Add(fullMap);
            Content = root;
            status.Text = "Loading the pictures of all exported rooms...";
            PreviewKeyDown += OnKey;
            Closed += (_, _) => { if (Instance == this) Instance = null; };
            fullMap.RoomPicked += r => ActivePreview?.ShowRoom(r);
            ObjectStore.Changed += OnStoreChanged;
            Closed += (_, _) => ObjectStore.Changed -= OnStoreChanged;
            Loaded += async (_, _) =>
            {
                if (Library.Pictures.Count == 0) await Task.Run(() => Library.Scan());
                ObjectStore.Load();
                StudyNotes.Load();
                detail = new DetailTab(this); regions = new Categorizer(this, ObjectStore.Field.Region); categories = new Categorizer(this, ObjectStore.Field.Category); mapping = new MappingTab(this);
                tabs.Items.Add(new TabItem { Header = "Object detail", Content = detail });
                tabs.Items.Add(new TabItem { Header = "Regions", Content = regions });
                tabs.Items.Add(new TabItem { Header = "Object categories", Content = categories });
                tabs.Items.Add(new TabItem { Header = "Style mapping", Content = mapping });
                tabs.SelectedIndex = 0;
                tabs.SelectionChanged += (_, e) => { if (e.Source == tabs && tabs.SelectedItem is TabItem { Content: MappingTab m }) m.Rebuild(); };
                status.Text = $"{Library.Pictures.Count} pictures · library.json: {ObjectStore.Data.regions.Count} regions, {ObjectStore.Data.categories.Count} categories, {ObjectStore.Data.sprites.Count} sprites placed";
                if (pending != null) { var p = pending; pending = null; ShowObject(p); }
            };
        }

        public bool Ready => detail != null;
        // tests (--objlib): a tab, a sprite, a mode ("list" = the categorizers' list, "map" = the full map overlay)
        public void TestSetup(int tab, string sprite, string mode)
        {
            tabs.SelectedIndex = tab;
            if (sprite != null && tab == 0) detail.Select(sprite);
            if (mode == "list") (tab == 1 ? regions : categories)?.TestList();
            if (mode == "chips") regions.TestChips();
            if (mode == "listkeys") File.WriteAllText(Path.Combine(Paths.DataDir, "typetest.txt"), (tab == 1 ? regions : categories).TestListKeys());
            if (mode == "regions") File.WriteAllText(Path.Combine(Paths.DataDir, "typetest.txt"), regions.TestRegions());
            if (mode == "search") File.WriteAllText(Path.Combine(Paths.DataDir, "typetest.txt"), (tab == 1 ? regions : categories).TestSearch());
            if (mode == "collapseshot") regions.TestCollapseShot();
            if (mode == "rename") File.WriteAllText(Path.Combine(Paths.DataDir, "typetest.txt"), (tab == 1 ? regions : categories).TestRename());
            if (mode == "delete") File.WriteAllText(Path.Combine(Paths.DataDir, "typetest.txt"), (tab == 1 ? regions : categories).TestDelete());
            if (mode == "walk") File.WriteAllText(Path.Combine(Paths.DataDir, "typetest.txt"), categories.TestRegionWalk());
            if (mode == "groups") File.WriteAllText(Path.Combine(Paths.DataDir, "typetest.txt"), categories.TestGroups());
            if (mode == "collapse") File.WriteAllText(Path.Combine(Paths.DataDir, "typetest.txt"), (tab == 1 ? regions : categories).TestCollapse());
            if (mode == "back") File.WriteAllText(Path.Combine(Paths.DataDir, "typetest.txt"), (tab == 1 ? regions : categories).TestBack());
            if (mode == "history") File.WriteAllText(Path.Combine(Paths.DataDir, "typetest.txt"), (tab == 1 ? regions : categories).TestHistory());
            if (mode == "prune") File.WriteAllText(Path.Combine(Paths.DataDir, "typetest.txt"), regions.TestPrune());
            if (mode == "style") File.WriteAllText(Path.Combine(Paths.DataDir, "typetest.txt"), regions.TestStyle());
            if (mode == "rebuild") File.WriteAllText(Path.Combine(Paths.DataDir, "typetest.txt"), (tab == 1 ? regions : categories).TestRebuild());
            if (mode != null && mode.StartsWith("type:")) File.WriteAllText(Path.Combine(Paths.DataDir, "typetest.txt"), (tab == 1 ? regions : categories).TestType(mode[5..]));
            if (sprite != null && ActivePreview is RoomPreview p) { if (tab != 0) p.ShowSprite(sprite); if (mode == "map") OpenMap(p); }
            if (mode == "hit" && ActivePreview is RoomPreview hp) File.WriteAllText(Path.Combine(Paths.DataDir, "typetest.txt"), TestHits(hp));
        }
        // tests: what a click at the centre of the thumbnail map / the full map would land on
        string TestHits(RoomPreview p)
        {
            UpdateLayout();
            string At(FrameworkElement el)
            {
                var pt = el.TranslatePoint(new Point(el.ActualWidth / 2, el.ActualHeight / 2), this);
                var hit = VisualTreeHelper.HitTest(this, pt)?.VisualHit;
                var chain = new List<string>();
                for (var d = hit as DependencyObject; d != null && chain.Count < 4; d = VisualTreeHelper.GetParent(d)) chain.Add(d.GetType().Name);
                return string.Join(" < ", chain);
            }
            var log = "thumbnail: " + At(p.Mini) + "\n";
            OpenMap(p); UpdateLayout();
            log += "full map: " + At(fullMap.Map) + "\n";
            return log;
        }
        string pending;
        // The editor's double-click: the Object detail tab, on that sprite.
        public void ShowObject(string sprite)
        {
            if (detail == null) { pending = sprite; return; }
            tabs.SelectedIndex = 0; detail.Select(sprite);
        }

        RoomPreview ActivePreview => (tabs.SelectedItem as TabItem)?.Content switch
        {
            DetailTab d => d.Preview, Categorizer c => c.Preview, _ => null
        };
        public void OpenMap(RoomPreview p)
        {
            var p2 = ObjectStore.Pic(p.Sprite);
            fullMap.Show(new HashSet<string>(p2?.Uses.Select(u => u.room) ?? Enumerable.Empty<string>()), p.Room);
        }

        public void SetStatus(string s) => status.Text = s;

        void OnStoreChanged()
        {
            regions?.Refresh(); categories?.Refresh(); detail?.RefreshDetails();
            if (tabs.SelectedItem is TabItem { Content: MappingTab m }) m.Rebuild();
            status.Text = ObjectStore.UndoLabel is string l ? $"Saved · last: {l}" : "Saved";
        }
        void Undo() { if (!ObjectStore.CanUndo) { status.Text = "Nothing to undo"; return; } ObjectStore.Undo(); }
        void Redo() { if (!ObjectStore.CanRedo) { status.Text = "Nothing to redo"; return; } ObjectStore.Redo(); }

        void OnKey(object sender, KeyEventArgs e)
        {
            bool ctrl = Keyboard.Modifiers.HasFlag(ModifierKeys.Control);
            if (fullMap.Visibility == Visibility.Visible && e.Key == Key.Escape) { fullMap.Hide(); e.Handled = true; return; }
            // Left/Right never change a dropdown (a closed ComboBox steps its selection on arrows: that silently changed
            // the Style filter when the user double-tapped Right, 2026-12-07)
            // list view keys (Delete/Backspace, Ctrl+C/V) - not while typing in a field
            if (!(Keyboard.FocusedElement is TextBox) && (tabs.SelectedItem as TabItem)?.Content is Categorizer cz && cz.ListKey(e.Key, ctrl)) { e.Handled = true; return; }
            if (Keyboard.FocusedElement is DependencyObject fo && FindUp<ComboBox>(fo) is ComboBox cb && !cb.IsDropDownOpen && e.Key is Key.Left or Key.Right) e.Handled = true;
            if (Keyboard.FocusedElement is TextBox tb && !ctrl)
            {
                // typing in a name field: Right only counts toward the double-tap with the cursor at the end of the text
                if (e.Key != Key.Right || tb.CaretIndex < tb.Text.Length || tb.SelectionLength > 0) return;
            }
            if (ctrl && e.Key == Key.Z) { Undo(); e.Handled = true; }
            else if (ctrl && e.Key == Key.Y) { Redo(); e.Handled = true; }
            else if (ctrl && e.Key == Key.F)   // quick search (2026-12-09)
            {
                switch ((tabs.SelectedItem as TabItem)?.Content) { case Categorizer c: c.FocusSearch(); break; case DetailTab d: d.FocusSearch(); break; }
                e.Handled = true;
            }
            else if (e.Key == Key.Right && !ctrl)
            {
                if ((DateTime.Now - lastRight).TotalMilliseconds < 400) { ActivePreview?.RequestShowRoom(); lastRight = DateTime.MinValue; e.Handled = true; }
                else lastRight = DateTime.Now;
            }
        }

        static T FindUp<T>(DependencyObject d) where T : DependencyObject
        {
            for (; d != null; d = d is Visual || d is System.Windows.Media.Media3D.Visual3D ? VisualTreeHelper.GetParent(d) : LogicalTreeHelper.GetParent(d))
                if (d is T t) return t;
            return null;
        }

        // ---- the editor link ----
        public void ShowEditor(string room, string sprite)
        {
            var ed = Application.Current.Windows.OfType<MainWindow>().FirstOrDefault();
            if (ed == null) { ed = new MainWindow(room); ed.Show(); }
            if (ed.WindowState == WindowState.Minimized) ed.WindowState = WindowState.Maximized;
            ed.Activate();
            if (room != null) ed.ShowRoomWith(room, sprite);
        }

        public RoomPreview MakePreview()
        {
            var p = new RoomPreview();
            p.MapRequested += () => OpenMap(p);
            p.ShowRoomRequested += (r, s) => ShowEditor(r, s);
            return p;
        }

        // ================= shared bits =================
        // Thumbnails: decoded on the UI thread while it's idle, in small batches (about 2 ms each; background-thread
        // decoding dropped pictures), newest requests first so what's on screen comes in first.
        public static class Thumbs
        {
            static readonly Dictionary<string, BitmapSource> cache = new();
            static readonly LinkedList<(string sprite, Image img, int size)> queue = new();
            static bool pumping;
            public static void Load(string sprite, Image into, int size = 96)
            {
                if (cache.TryGetValue(sprite + "|" + size, out var b)) { into.Source = b; return; }
                queue.AddFirst((sprite, into, size));
                if (!pumping) { pumping = true; into.Dispatcher.BeginInvoke(Pump, DispatcherPriority.Background); }
            }
            static void Pump()
            {
                var until = DateTime.Now.AddMilliseconds(30);
                while (queue.Count > 0 && DateTime.Now < until)
                {
                    var (sprite, img, size) = queue.First.Value; queue.RemoveFirst();
                    if ((string)img.Tag != sprite) continue;                 // a recycled row now shows another sprite
                    string key = sprite + "|" + size;
                    if (!cache.TryGetValue(key, out var bmp))
                    {
                        var path = ObjectStore.Pic(sprite)?.Image;
                        if (path == null || !File.Exists(path)) continue;
                        try
                        {
                            var bi = new BitmapImage(); bi.BeginInit(); bi.UriSource = new Uri(path); bi.DecodePixelWidth = size; bi.CacheOption = BitmapCacheOption.OnLoad; bi.EndInit(); bi.Freeze();
                            cache[key] = bmp = bi;
                        }
                        catch (Exception) { continue; }
                    }
                    img.Source = bmp;
                }
                if (queue.Count > 0) Application.Current.Dispatcher.BeginInvoke(Pump, DispatcherPriority.Background); else pumping = false;
            }
        }

        public static Border Tile(string sprite, int size = 96)
        {
            var img = new Image { Width = size, Height = size, Stretch = Stretch.Uniform, Tag = sprite };
            Thumbs.Load(sprite, img, size);
            var name = new TextBlock { Text = sprite, Foreground = Dim, FontSize = 10, Width = size, TextTrimming = TextTrimming.CharacterEllipsis, TextAlignment = TextAlignment.Center };
            var sp = new StackPanel(); sp.Children.Add(new Border { Background = Checker, Child = img }); sp.Children.Add(name);
            return new Border { Child = sp, Margin = new Thickness(3), Padding = new Thickness(2), Tag = sprite, BorderThickness = new Thickness(2), BorderBrush = Brushes.Transparent, ToolTip = sprite, Cursor = Cursors.Hand };
        }
        static readonly Brush Checker = MakeChecker();
        static Brush MakeChecker()
        {
            var d = new DrawingGroup();
            d.Children.Add(new GeometryDrawing(new SolidColorBrush(Color.FromRgb(150, 153, 162)), null, new RectangleGeometry(new Rect(0, 0, 16, 16))));
            d.Children.Add(new GeometryDrawing(new SolidColorBrush(Color.FromRgb(170, 173, 182)), null, new GeometryGroup { Children = { new RectangleGeometry(new Rect(0, 0, 8, 8)), new RectangleGeometry(new Rect(8, 8, 8, 8)) } }));
            var b = new DrawingBrush(d) { TileMode = TileMode.Tile, Viewport = new Rect(0, 0, 16, 16), ViewportUnits = BrushMappingMode.Absolute }; b.Freeze(); return b;
        }

        public static IEnumerable<string> AllSprites => Library.Pictures.Select(p => p.Key).Distinct().OrderBy(k => k, StringComparer.OrdinalIgnoreCase);

        // ================= Object detail =================
        public class DetailTab : Grid
        {
            readonly ObjectLibraryWindow w;
            public readonly RoomPreview Preview;
            readonly ListBox list = new() { Background = Panel, Foreground = Fg, BorderThickness = new Thickness(0) };
            readonly TextBox search = new() { Margin = new Thickness(4) };
            public void FocusSearch() { search.Focus(); search.SelectAll(); }
            readonly ComboBox styleF = new() { Margin = new Thickness(4, 0, 4, 4) }, regionF = new() { Margin = new Thickness(4, 0, 4, 4) }, catF = new() { Margin = new Thickness(4, 0, 4, 4) };
            readonly Image big = new() { Stretch = Stretch.Uniform, MaxHeight = 520, Margin = new Thickness(10) };
            readonly TextBlock title = new() { FontSize = 18, FontWeight = FontWeights.SemiBold, Foreground = Fg, Margin = new Thickness(10, 8, 10, 0), TextWrapping = TextWrapping.Wrap };
            readonly StackPanel facts = new() { Margin = new Thickness(10, 0, 10, 10) };
            readonly ColumnDefinition leftCol = new() { Width = new GridLength(300) }, rightCol = new() { Width = new GridLength(560) };
            string current;

            public DetailTab(ObjectLibraryWindow w)
            {
                this.w = w; Preview = w.MakePreview();
                ColumnDefinitions.Add(leftCol); ColumnDefinitions.Add(new ColumnDefinition()); ColumnDefinitions.Add(rightCol);
                // left: list + filters
                var lp = new DockPanel { Background = Panel };
                var fl = new StackPanel();
                fl.Children.Add(search);
                foreach (var (label, box) in new[] { ("Style", styleF), ("Region", regionF), ("Category", catF) })
                { fl.Children.Add(new TextBlock { Text = label, Foreground = Dim, Margin = new Thickness(6, 2, 0, 0) }); fl.Children.Add(box); }
                DockPanel.SetDock(fl, Dock.Top); lp.Children.Add(fl);
                VirtualizingPanel.SetIsVirtualizing(list, true); VirtualizingPanel.SetVirtualizationMode(list, VirtualizationMode.Recycling);
                list.ItemTemplate = ItemTemplate();
                lp.Children.Add(list);
                SetColumn(lp, 0); Children.Add(lp);
                // centre
                var c = new DockPanel();
                var cbar = new DockPanel { Background = Bar };
                var hideL = new ToggleButton { Content = "◧ List", IsChecked = true, Margin = new Thickness(4), Padding = new Thickness(6, 1, 6, 1) };
                var hideR = new ToggleButton { Content = "Room ◨", IsChecked = true, Margin = new Thickness(4), Padding = new Thickness(6, 1, 6, 1) };
                hideL.Click += (_, _) => { leftCol.Width = new GridLength(hideL.IsChecked == true ? 300 : 0); };
                hideR.Click += (_, _) => { rightCol.Width = new GridLength(hideR.IsChecked == true ? 560 : 0); };
                DockPanel.SetDock(hideL, Dock.Left); DockPanel.SetDock(hideR, Dock.Right); cbar.Children.Add(hideL); cbar.Children.Add(hideR); cbar.Children.Add(new TextBlock());
                DockPanel.SetDock(cbar, Dock.Top); c.Children.Add(cbar);
                var cs = new StackPanel();
                cs.Children.Add(title); cs.Children.Add(new Border { Background = Checker, Child = big, HorizontalAlignment = HorizontalAlignment.Center, Margin = new Thickness(10) }); cs.Children.Add(facts);
                c.Children.Add(new ScrollViewer { Content = cs, VerticalScrollBarVisibility = ScrollBarVisibility.Auto });
                SetColumn(c, 1); Children.Add(c);
                SetColumn(Preview, 2); Children.Add(Preview);
                // filters
                styleF.ItemsSource = new[] { "All styles" }.Concat(Library.Styles).ToList(); styleF.SelectedIndex = 0;
                FillFilterBoxes();
                search.TextChanged += (_, _) => Filter(); styleF.SelectionChanged += (_, _) => Filter(); regionF.SelectionChanged += (_, _) => Filter(); catF.SelectionChanged += (_, _) => Filter();
                list.SelectionChanged += (_, _) => { if (list.SelectedItem is string s) Show(s); };
                Filter();
            }

            void FillFilterBoxes()
            {
                string r = regionF.SelectedItem as string, k = catF.SelectedItem as string;
                regionF.ItemsSource = new[] { "All regions", "(no region)" }.Concat(ObjectStore.Names(ObjectStore.Field.Region).OrderBy(x => x)).ToList();
                catF.ItemsSource = new[] { "All categories", "(no category)" }.Concat(ObjectStore.Names(ObjectStore.Field.Category).OrderBy(x => x)).ToList();
                regionF.SelectedItem = r != null && ((List<string>)regionF.ItemsSource).Contains(r) ? r : "All regions";
                catF.SelectedItem = k != null && ((List<string>)catF.ItemsSource).Contains(k) ? k : "All categories";
            }

            static DataTemplate ItemTemplate()
            {
                var sp = new FrameworkElementFactory(typeof(StackPanel)); sp.SetValue(StackPanel.OrientationProperty, Orientation.Horizontal);
                var im = new FrameworkElementFactory(typeof(SpriteThumb)); im.SetBinding(SpriteThumb.SpriteProperty, new System.Windows.Data.Binding());
                var tb = new FrameworkElementFactory(typeof(TextBlock)); tb.SetBinding(TextBlock.TextProperty, new System.Windows.Data.Binding()); tb.SetValue(TextBlock.MarginProperty, new Thickness(6, 0, 0, 0)); tb.SetValue(TextBlock.VerticalAlignmentProperty, VerticalAlignment.Center);
                sp.AppendChild(im); sp.AppendChild(tb);
                return new DataTemplate { VisualTree = sp };
            }

            void Filter()
            {
                string q = search.Text.Trim(); string st = styleF.SelectedItem as string, rg = regionF.SelectedItem as string, ct = catF.SelectedItem as string;
                var items = AllSprites.Where(s =>
                {
                    if (q.Length > 0 && s.IndexOf(q, StringComparison.OrdinalIgnoreCase) < 0) return false;
                    if (st != null && st != "All styles" && !(ObjectStore.Pic(s) is Library.Picture p && Library.InStyle(p, st))) return false;
                    var rs = ObjectStore.GetList(s, ObjectStore.Field.Region); var c = ObjectStore.Get(s, ObjectStore.Field.Category);
                    if (rg == "(no region)" ? rs.Length > 0 : rg != null && rg != "All regions" && !rs.Contains(rg)) return false;
                    if (ct == "(no category)" ? c != null : ct != null && ct != "All categories" && c != ct) return false;
                    return true;
                }).ToList();
                list.ItemsSource = items;
                w.SetStatus($"{items.Count} objects shown");
            }

            public void Select(string sprite)
            {
                if (!(list.ItemsSource as List<string>)?.Contains(sprite) ?? true) { search.Text = ""; styleF.SelectedIndex = 0; regionF.SelectedIndex = 0; catF.SelectedIndex = 0; Filter(); }
                list.SelectedItem = sprite; list.ScrollIntoView(sprite); Show(sprite);
            }

            public void RefreshDetails() { FillFilterBoxes(); if (current != null) Show(current); }

            void Show(string s)
            {
                current = s; title.Text = s;
                big.Tag = s; big.Source = null;
                var p = ObjectStore.Pic(s);
                if (p?.Image is string img && File.Exists(img))
                {
                    var b = new BitmapImage(); b.BeginInit(); b.UriSource = new Uri(img); b.CacheOption = BitmapCacheOption.OnLoad; b.EndInit(); b.Freeze(); big.Source = b;
                    big.Width = Math.Min(560, b.PixelWidth); big.Height = double.NaN;
                }
                facts.Children.Clear();
                void Row(string k, string v) { var g = new DockPanel { Margin = new Thickness(0, 2, 0, 2) }; var kb = new TextBlock { Text = k, Width = 150, Foreground = Dim }; DockPanel.SetDock(kb, Dock.Left); g.Children.Add(kb); g.Children.Add(new TextBlock { Text = v, Foreground = Fg, TextWrapping = TextWrapping.Wrap }); facts.Children.Add(g); }
                var meta = p?.Meta;
                if (meta != null) Row("Size", $"{meta.w} x {meta.h} px · {meta.w / meta.ppu:0.##} x {meta.h / meta.ppu:0.##} units (ppu {meta.ppu:0})");
                Row("Regions", ObjectStore.Get(s, ObjectStore.Field.Region) ?? "-");
                Row("Object category", ObjectStore.Get(s, ObjectStore.Field.Category) ?? "-");
                if (p != null)
                {
                    var byStyle = p.Uses.GroupBy(u => Library.StyleOf(u.room)).OrderByDescending(g => g.Count()).Select(g => $"{g.Key} {g.Count()}");
                    Row("Uses", $"{p.Uses.Count} placements in {p.Rooms.Count()} rooms · " + string.Join(", ", byStyle));
                    Row("Depth", p.Depth + (p.Materials.Count > 0 ? " · material " + string.Join(", ", p.Materials) : ""));
                }
                if (StudyNotes.For(s) is StudyNotes.Note n)
                {
                    facts.Children.Add(new TextBlock { Text = "From the identity study (reference, set aside 2026-12-07)", Foreground = Accent, Margin = new Thickness(0, 10, 0, 2), FontWeight = FontWeights.SemiBold });
                    Row("Identity", n.identity); Row("Function", n.function); Row("Study category", n.category); Row("Sub-area", n.area);
                    if (!string.IsNullOrWhiteSpace(n.material)) Row("Material", n.material);
                    if (!string.IsNullOrWhiteSpace(n.set)) Row("Set", n.set);
                }
                Preview.ShowSprite(s);
            }
        }

        // A list-row thumbnail that loads its picture lazily (virtualized lists recycle these).
        public class SpriteThumb : Image
        {
            public static readonly DependencyProperty SpriteProperty = DependencyProperty.Register(nameof(Sprite), typeof(string), typeof(SpriteThumb),
                new PropertyMetadata(null, (d, e) => { var t = (SpriteThumb)d; t.Source = null; t.Tag = e.NewValue; if (e.NewValue is string s) Thumbs.Load(s, t, 40); }));
            public string Sprite { get => (string)GetValue(SpriteProperty); set => SetValue(SpriteProperty, value); }
            public SpriteThumb() { Width = 40; Height = 40; Stretch = Stretch.Uniform; }
        }

        // ================= Regions / Object categories =================
        public class Categorizer : Grid
        {
            readonly ObjectLibraryWindow w; readonly ObjectStore.Field field;
            public readonly RoomPreview Preview;
            readonly ToggleButton oneMode = new() { Content = "One by one", IsChecked = true, Margin = new Thickness(4), Padding = new Thickness(8, 2, 8, 2) };
            readonly ToggleButton listMode = new() { Content = "List", Margin = new Thickness(4), Padding = new Thickness(8, 2, 8, 2) };
            readonly CheckBox unassignedOnly = new() { Content = "Only unassigned", IsChecked = true, Foreground = Fg, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(8, 0, 8, 0) };
            readonly ComboBox styleF = new() { Margin = new Thickness(4), MinWidth = 130 };
            // object categories: go region by region (2026-12-09)
            readonly ComboBox regionF = new() { Margin = new Thickness(4), MinWidth = 170, MaxDropDownHeight = 600 };
            const string AllRegions = "All regions (region by region)", NoRegion = "(objects without a region)";
            void FillRegions()
            {
                var cur = regionF.SelectedItem as string;
                var items = new List<string> { AllRegions };
                items.AddRange(ObjectStore.Names(ObjectStore.Field.Region).OrderBy(r => ObjectStore.StyleOfRegion(r) == ObjectStore.NoStyle ? 1 : 0).ThenBy(r => ObjectStore.StyleOfRegion(r), StringComparer.OrdinalIgnoreCase).ThenBy(r => r, StringComparer.OrdinalIgnoreCase));
                items.Add(NoRegion);
                fillingRegions = true; regionF.ItemsSource = items; regionF.SelectedItem = cur != null && items.Contains(cur) ? cur : AllRegions; fillingRegions = false;
            }
            bool fillingRegions;
            // the order to go through objects: region by region (styles, then regions, alphabetical); no region last
            Dictionary<string, int> regionRank;
            string FirstRegion(string s) => ObjectStore.GetList(s, ObjectStore.Field.Region).OrderBy(r => regionRank.GetValueOrDefault(r, int.MaxValue)).FirstOrDefault();
            readonly Grid body = new();
            // one by one
            readonly Image big = new() { Stretch = Stretch.Uniform, Margin = new Thickness(10) };
            readonly TextBlock name = new() { FontSize = 16, FontWeight = FontWeights.SemiBold, Foreground = Fg, HorizontalAlignment = HorizontalAlignment.Center, Margin = new Thickness(0, 6, 0, 0), TextWrapping = TextWrapping.Wrap };
            readonly TextBlock pos = new() { Foreground = Dim, HorizontalAlignment = HorizontalAlignment.Center };
            readonly TextBox entry = new() { FontSize = 15, Padding = new Thickness(4), MinWidth = 380 };
            readonly Popup suggest = new() { StaysOpen = false, AllowsTransparency = true, Placement = PlacementMode.Top };
            readonly ListBox suggestList = new() { MaxHeight = 260, MinWidth = 380, Background = Bar, Foreground = Fg };
            List<string> queue = new(); int index;
            // regions: several per sprite, shown as chips in front of the name field (the user, 2026-12-07)
            bool Multi => field == ObjectStore.Field.Region;
            string Grp => Multi ? "style" : "group";   // the level above a name: a region's style, a category's group
            string NoGrp => ObjectStore.NoneOf(field);
            readonly WrapPanel chips = new() { VerticalAlignment = VerticalAlignment.Center };
            DateTime lastEnter = DateTime.MinValue;
            // Up arrow in the name field: the names submitted before, newest first (Down goes back) (the user, 2026-12-07)
            readonly List<string> history = new(); int historyAt = -1; bool fromHistory;
            // progress over every sprite of the current style filter; Left arrow goes back through the sprites done (the user, 2026-12-07)
            readonly TextBlock progress = new() { FontSize = 15, FontWeight = FontWeights.SemiBold, Foreground = Accent, HorizontalAlignment = HorizontalAlignment.Center };
            List<string> poolList = new();
            readonly List<string> doneList = new();
            string prefill;
            // list
            readonly ListBox menu = new() { Background = Panel, Foreground = Fg, BorderThickness = new Thickness(0) };
            readonly ScrollViewer listScroll = new() { VerticalScrollBarVisibility = ScrollBarVisibility.Auto };
            readonly StackPanel sections = new();
            readonly HashSet<string> extended = new();
            readonly Dictionary<string, string> selected = new();   // list view: sprite -> the section it was selected in ("" = Unassigned)
            string activeSection;   // list view: the section picked by its title or by selecting one of its objects (paste target)
            List<string> clip = new();   // regions: Ctrl+C
            string pinned;   // one by one: a sprite opened from the list (shown even when it already has a name)
            string selectedSprite;

            string Noun => field == ObjectStore.Field.Region ? "region" : "object category";

            public Categorizer(ObjectLibraryWindow w, ObjectStore.Field field)
            {
                this.w = w; this.field = field; Preview = w.MakePreview();
                ColumnDefinitions.Add(new ColumnDefinition()); ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(540) });
                var left = new DockPanel();
                var bar = new StackPanel { Orientation = Orientation.Horizontal, Background = Bar };
                // one by one always shows the sprites without a name yet (the user, 2026-12-07); a sprite double-clicked in the
                // list is opened there too, to change it by hand
                bar.Children.Add(oneMode); bar.Children.Add(listMode);
                bar.Children.Add(new TextBlock { Text = "Style", Foreground = Dim, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(8, 0, 2, 0) }); bar.Children.Add(styleF);
                if (!Multi)
                {
                    bar.Children.Add(new TextBlock { Text = "Region", Foreground = Dim, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(8, 0, 2, 0) }); bar.Children.Add(regionF);
                    FillRegions();
                    regionF.DropDownOpened += (_, _) => FillRegions();
                    regionF.SelectionChanged += (_, _) => { if (!fillingRegions) { pinned = null; index = 0; Build(); } };
                    regionF.ToolTip = "Go through the objects region by region (your regions), or one region only";
                }
                bar.Children.Add(new TextBlock { Text = field == ObjectStore.Field.Region ? "  Regions: the specific small areas inside a style (e.g. Teacher's Archives in Fog Canyon)." : "  Object categories: what the object is (e.g. stone walls, planks, collapse floors).", Foreground = Dim, VerticalAlignment = VerticalAlignment.Center });
                DockPanel.SetDock(bar, Dock.Top); left.Children.Add(bar);
                left.Children.Add(body);
                SetColumn(left, 0); Children.Add(left);
                SetColumn(Preview, 1); Children.Add(Preview);
                styleF.ItemsSource = new[] { "All styles" }.Concat(Library.Styles).ToList(); styleF.SelectedIndex = 0;
                oneMode.Click += (_, _) => { oneMode.IsChecked = true; listMode.IsChecked = false; Build(); };
                listMode.Click += (_, _) => { listMode.IsChecked = true; oneMode.IsChecked = false; Build(); };
                unassignedOnly.Click += (_, _) => Build(); styleF.SelectionChanged += (_, _) => Build();
                suggest.Child = new Border { BorderBrush = Dim, BorderThickness = new Thickness(1), Child = suggestList };
                suggestList.MouseUp += (_, _) => PickSuggestion();
                entry.TextChanged += (_, _) => UpdateSuggestions();
                entry.PreviewKeyDown += EntryKey;
                searchTimer = new System.Windows.Threading.DispatcherTimer { Interval = TimeSpan.FromMilliseconds(250) };
                searchTimer.Tick += (_, _) => { searchTimer.Stop(); if (listMode.IsChecked == true) BuildList(); };
                listSearch.TextChanged += (_, _) => { searchTimer.Stop(); searchTimer.Start(); };
                listSearch.PreviewKeyDown += (_, e) => { if (e.Key == Key.Escape && listSearch.Text.Length > 0) { listSearch.Text = ""; e.Handled = true; } };
                Build();
            }

            public void TestList() { listMode.IsChecked = true; oneMode.IsChecked = false; Build(); }
            public void FocusSearch()
            {
                if (listMode.IsChecked != true) TestList();
                Dispatcher.BeginInvoke(() => { listSearch.Focus(); listSearch.SelectAll(); }, DispatcherPriority.Input);
            }
            // double-click in the list: open that sprite one by one
            public void OpenOne(string sprite) { pinned = sprite; oneMode.IsChecked = true; listMode.IsChecked = false; Build(); }
            public void TestChips() { foreach (var t in new[] { "Black Egg Temple", "Dirtmouth" }) { entry.Text = t; lastEnter = DateTime.MinValue; HandleKey(Key.Enter); } entry.Text = "Teach"; UpdateSuggestions(); }
            public string TestRegions()
            {
                var log = new System.Text.StringBuilder(); string L(string x) => string.Join("|", ObjectStore.GetList(x, field));
                string first = Current; entry.Focus();
                entry.Text = "black"; UpdateSuggestions(); HandleKey(Key.Tab); lastEnter = DateTime.MinValue; HandleKey(Key.Enter);
                log.AppendLine($"Tab+Enter: {first} -> [{L(first)}], showing {Current}, field='{entry.Text}', chips {chips.Children.Count}");
                lastEnter = DateTime.MinValue; entry.Text = "dirtmouth"; HandleKey(Key.Enter);
                log.AppendLine($"Enter 'dirtmouth': [{L(first)}], showing {Current}, chips {chips.Children.Count}");
                lastEnter = DateTime.MinValue; HandleKey(Key.Back); log.AppendLine($"Backspace: [{L(first)}], chips {chips.Children.Count}");
                ObjectStore.Undo(); log.AppendLine($"undo: [{L(first)}], chips {chips.Children.Count}");
                lastEnter = DateTime.MinValue; HandleKey(Key.Enter); log.AppendLine($"one Enter on empty: showing {Current}");
                HandleKey(Key.Enter); log.AppendLine($"second Enter: showing {Current} (first was {first}); field='{entry.Text}'");
                log.AppendLine($"members Dirtmouth: {string.Join(",", ObjectStore.Members("Dirtmouth", field))}");
                ObjectStore.Move(new[] { first }, field, "Dirtmouth", "Teacher's Archives"); log.AppendLine($"move Dirtmouth->Teacher's: [{L(first)}]");
                ObjectStore.Move(new[] { first }, field, "Teacher's Archives", null); log.AppendLine($"move to unassigned: [{L(first)}]");
                log.AppendLine($"migrated old file: temple_ext_01 [{L("temple_ext_01")}] cat {ObjectStore.Get("temple_ext_01", ObjectStore.Field.Category)}");
                TestList(); log.AppendLine("list built");
                return log.ToString();
            }
            public string TestListKeys()
            {
                var log = new System.Text.StringBuilder(); string L(string x) => ObjectStore.Get(x, field) ?? "-";
                TestList();
                string a = ObjectStore.Members(ObjectStore.Names(field)[0], field).First(), sec = ObjectStore.Names(field)[0];
                selected.Clear(); selected[a] = sec; ListKey(Key.Delete, false); log.AppendLine($"Delete {a} in {sec}: now {L(a)}");
                ObjectStore.Undo(); log.AppendLine($"undo: {L(a)}");
                if (Multi)
                {
                    string b = ObjectStore.Members("Teacher's Archives", field).First();
                    selected.Clear(); selected[b] = "Teacher's Archives"; ListKey(Key.C, true);
                    activeSection = "Dirtmouth"; ListKey(Key.V, true); log.AppendLine($"copy {b} -> paste Dirtmouth: {L(b)}");
                    selected.Clear(); selected[b] = "Dirtmouth"; ListKey(Key.Back, false); log.AppendLine($"Backspace {b} in Dirtmouth: {L(b)}");
                }
                OpenOne(a); log.AppendLine($"double-click {a}: one by one shows {Current} ({L(a)}), queue {queue.Count}");
                if (Multi) Confirm(); else { entry.Text = "Domes"; Submit(); }
                log.AppendLine($"after confirm/submit: {a} {L(a)}, showing {Current}, still queued: {queue.Contains(a)}");
                return log.ToString();
            }
            public string TestSearch()
            {
                var log = new System.Text.StringBuilder();
                string Menu() => string.Join(" | ", ((List<ListBoxItem>)menu.ItemsSource).Select(i => (i.Tag is StyleTag ? "#" : "") + i.Content));
                TestList(); log.AppendLine("all: " + Menu());
                foreach (var q in new[] { "fog", "temple", "town_layered", "zzz" })
                { listSearch.Text = q; BuildList(); log.AppendLine($"'{q}': " + Menu() + $"  · sections {AllSections().Count()}, tiles {FindTiles().Count()}"); }
                listSearch.Text = ""; BuildList();
                return log.ToString();
            }
            public void TestCollapseShot() { TestList(); listCollapsedStyles.Add("Abyss"); listCollapsedStyles.Add("Ancient Basin"); collapsedSections.Add("Baulder's Habitat"); menuCollapsedStyles.Add("Abyss"); menuCollapsedStyles.Add("Crossroads"); BuildList(); }
            public string TestRename()
            {
                var log = new System.Text.StringBuilder(); string N() => string.Join("|", ObjectStore.Names(field));
                TestList();
                var m = ObjectStore.Members("Black Egg Temple", field).ToList();
                ObjectStore.SetRegionStyle("Black Egg Temple", "Greenpath");
                ObjectStore.Rename(field, "Black Egg Temple", "Egg Temple"); RenameViewState("Black Egg Temple", "Egg Temple");
                log.AppendLine($"rename: {N()}; members {ObjectStore.Members("Egg Temple", field).Count()}/{m.Count}; style {ObjectStore.StyleOfRegion("Egg Temple")}; {m[0]} -> {ObjectStore.Get(m[0], field)}");
                ObjectStore.Undo(); log.AppendLine($"undo: {N()}; {m[0]} -> {ObjectStore.Get(m[0], field)}; style {ObjectStore.StyleOfRegion("Black Egg Temple")}");
                ObjectStore.Redo(); log.AppendLine($"redo: {N()}");
                log.AppendLine($"rename to an existing (dirtmouth): returns {ObjectStore.Rename(field, "Egg Temple", "dirtmouth")}");
                int before = ObjectStore.Members("Dirtmouth", field).Count();
                ObjectStore.Merge(field, "Egg Temple", "Dirtmouth"); log.AppendLine($"merge: {N()}; Dirtmouth {before} -> {ObjectStore.Members("Dirtmouth", field).Count()}");
                ObjectStore.Undo(); log.AppendLine($"undo merge: {N()}; Dirtmouth {ObjectStore.Members("Dirtmouth", field).Count()}, Egg Temple {ObjectStore.Members("Egg Temple", field).Count()}");
                ObjectStore.Rename(field, "Egg Temple", "egg temple"); log.AppendLine($"case-only rename: {N()}");
                BuildList(); log.AppendLine($"menu ok: {((List<ListBoxItem>)menu.ItemsSource).Count} items");
                return log.ToString();
            }
            public string TestDelete()
            {
                var log = new System.Text.StringBuilder(); string N() => string.Join("|", ObjectStore.Names(field));
                string victim = Multi ? "Black Egg Temple" : "Stone walls", other = Multi ? "Dirtmouth" : "Domes";
                var m = ObjectStore.Members(victim, field).ToList();
                if (Multi) ObjectStore.AddTo(new[] { m[0] }, field, other);
                ObjectStore.DeleteName(field, victim);
                log.AppendLine($"delete {victim}: {N()}; {m[0]} -> {ObjectStore.Get(m[0], field) ?? "unassigned"}; {m[1]} -> {ObjectStore.Get(m[1], field) ?? "unassigned"}");
                ObjectStore.Undo(); log.AppendLine($"undo: {N()}; {m[1]} -> {ObjectStore.Get(m[1], field)}");
                ObjectStore.AddCategoryName(field, "Fresh"); ObjectStore.DeleteName(field, "Fresh"); log.AppendLine($"delete an empty new one: {N()}");
                ObjectStore.SetGroup(field, other, "Mine"); ObjectStore.DeleteGroup(field, "Mine");
                log.AppendLine($"delete {Grp} Mine: {other} {ObjectStore.GroupOf(field, other)}, custom [{string.Join(",", ObjectStore.CustomGroups(field))}]");
                ObjectStore.Undo(); log.AppendLine($"undo: {other} {ObjectStore.GroupOf(field, other)}");
                FocusSearch(); log.AppendLine($"Ctrl+F: list mode {listMode.IsChecked}");
                return log.ToString();
            }
            public string TestRegionWalk()
            {
                var log = new System.Text.StringBuilder();
                log.AppendLine($"regions combo: {string.Join(" | ", (List<string>)regionF.ItemsSource)}");
                log.AppendLine($"first in queue: {string.Join(", ", queue.Take(8).Select(x => $"{x}[{FirstRegion(x) ?? "-"}]"))}");
                log.AppendLine($"progress: {progress.Text}; {pos.Text}");
                var one = ((List<string>)regionF.ItemsSource)[3]; regionF.SelectedItem = one; log.AppendLine($"only {one}: queue {queue.Count} (members {ObjectStore.Members(one, ObjectStore.Field.Region).Count()}), progress {progress.Text}");
                regionF.SelectedItem = NoRegion; log.AppendLine($"no region: queue {queue.Count}");
                regionF.SelectedItem = AllRegions; TestList(); log.AppendLine($"list: {AllSections().Count()} sections");
                return log.ToString();
            }
            public string TestGroups()
            {
                var log = new System.Text.StringBuilder();
                string Menu() => string.Join(" | ", ((List<ListBoxItem>)menu.ItemsSource).Select(i => i.Tag is StyleTag t ? "#" + t.Style : (string)i.Content));
                TestList(); log.AppendLine("start: " + Menu());
                ObjectStore.SetGroup(field, "Domes", "Roofs"); ObjectStore.SetGroup(field, "Stone walls", "Terrain"); BuildList(); log.AppendLine("grouped: " + Menu());
                ObjectStore.AddCategoryName(field, "Brick walls", "terrain"); ObjectStore.Assign(new[] { "02" }, field, "Brick walls"); BuildList(); log.AppendLine("new in Terrain: " + Menu());
                ObjectStore.RenameGroup(field, "Terrain", "Walls & floors"); BuildList(); log.AppendLine("group renamed: " + Menu());
                ObjectStore.Undo(); BuildList(); log.AppendLine("undo: " + Menu());
                ObjectStore.Rename(field, "Domes", "Dome roofs"); BuildList(); log.AppendLine("category renamed keeps group: " + Menu());
                listSearch.Text = "roof"; BuildList(); log.AppendLine("search 'roof': " + Menu()); listSearch.Text = ""; 
                ObjectStore.Assign(ObjectStore.Members("Dome roofs", field).ToList(), field, null); BuildList(); log.AppendLine($"emptied Dome roofs: {Menu()}; groups {string.Join(",", ObjectStore.Data.categoryGroups.Select(kv => kv.Key + "=" + kv.Value))}");
                ObjectStore.Undo(); BuildList(); log.AppendLine("undo: " + Menu());
                var blk = sections.Children.OfType<StackPanel>().First(b => b.Tag is StyleTag); log.AppendLine($"right-click under a group: {(blk.ContextMenu?.Items[0] as MenuItem)?.Header}");
                return log.ToString();
            }
            public string TestCollapse()
            {
                var log = new System.Text.StringBuilder();
                string Menu() => string.Join(" | ", ((List<ListBoxItem>)menu.ItemsSource).Select(i => i.Tag is StyleTag t ? "#" + t.Style : (string)i.Content));
                TestList(); log.AppendLine($"start: sections {AllSections().Count()}, tiles {FindTiles().Count()}");
                listCollapsedStyles.Add("Crossroads"); BuildList(); log.AppendLine($"list: Crossroads collapsed: sections {AllSections().Count()}, tiles {FindTiles().Count()}");
                collapsedSections.Add("Teacher's Archives"); BuildList(); log.AppendLine($"+ section Teacher's Archives collapsed: sections {AllSections().Count()}, tiles {FindTiles().Count()}");
                menuCollapsedStyles.Add("Fog Canyon"); BuildList(); log.AppendLine("menu, Fog Canyon collapsed: " + Menu());
                menu.SelectedItem = ((List<ListBoxItem>)menu.ItemsSource).First(i => i.Tag is string t && t == "Black Egg Temple");
                log.AppendLine($"jump to Black Egg Temple: Crossroads collapsed in list now {listCollapsedStyles.Contains("Crossroads")}");
                ObjectStore.AddCategoryName(field, "New In Fog", "Fog Canyon"); BuildList();
                log.AppendLine($"new region in Fog Canyon: style {ObjectStore.StyleOfRegion("New In Fog")}, in menu {Menu().Contains("New In Fog")}");
                ObjectStore.Undo(); log.AppendLine($"undo: exists {ObjectStore.Names(field).Contains("New In Fog")}");
                var blk = sections.Children.OfType<StackPanel>().First(b => b.Tag is StyleTag); log.AppendLine($"style block right-click menu: {(blk.ContextMenu?.Items[0] as MenuItem)?.Header}; outside: {(sections.ContextMenu?.Items[0] as MenuItem)?.Header}");
                listCollapsedStyles.Clear(); collapsedSections.Clear(); menuCollapsedStyles.Clear(); BuildList();
                return log.ToString();
            }
            public string TestBack()
            {
                var log = new System.Text.StringBuilder(); string G(string x) => ObjectStore.Get(x, field) ?? "-";
                log.AppendLine($"progress: {progress.Text}; pos: {pos.Text}");
                var did = new List<string>();
                foreach (var n in new[] { "Dirtmouth", "Black Egg Temple" })
                {
                    did.Add(Current); entry.Text = n; lastEnter = DateTime.MinValue; HandleKey(Key.Enter);
                    if (Multi) Confirm();
                }
                string here = Current;
                log.AppendLine($"did {did[0]} -> {G(did[0])}, {did[1]} -> {G(did[1])}; now at {here}; progress: {progress.Text}");
                GoBack(); log.AppendLine($"Left: {Current} ({pos.Text.Split('·')[0].Trim()}), field '{entry.Text}', chips {chips.Children.Count}");
                GoBack(); log.AppendLine($"Left: {Current}, field '{entry.Text}'");
                GoBack(); log.AppendLine($"Left again (first one): {Current}");
                if (Multi) { entry.Text = "Teacher's Archives"; lastEnter = DateTime.MinValue; HandleKey(Key.Enter); Confirm(); }
                else { entry.Text = "Domes"; HandleKey(Key.Enter); }
                log.AppendLine($"edited {did[0]} -> {G(did[0])}; back at {Current} (was {here}): {Current == here}; queue has {did[0]}: {queue.Contains(did[0])}, {did[1]}: {queue.Contains(did[1])}");
                return log.ToString();
            }
            public string TestHistory()
            {
                var log = new System.Text.StringBuilder();
                foreach (var n in new[] { "Black Egg Temple", "Dirtmouth", "Teacher's Archives" }) { entry.Text = n; lastEnter = DateTime.MinValue; HandleKey(Key.Enter); }
                HandleKey(Key.Up); log.Append($"Up: '{entry.Text}' "); HandleKey(Key.Up); log.Append($"Up: '{entry.Text}' "); HandleKey(Key.Up); log.Append($"Up: '{entry.Text}' ");
                HandleKey(Key.Up); log.Append($"Up (oldest stays): '{entry.Text}' "); HandleKey(Key.Down); log.Append($"Down: '{entry.Text}' ");
                HandleKey(Key.Down); HandleKey(Key.Down); log.AppendLine($"Down x2: '{entry.Text}'");
                HandleKey(Key.Up); lastEnter = DateTime.MinValue; HandleKey(Key.Enter); log.AppendLine($"Up + Enter on {Current}: {ObjectStore.Get(Current, field)}; dropdown open {suggest.IsOpen}");
                return log.ToString();
            }
            public string TestPrune()
            {
                var log = new System.Text.StringBuilder(); string N() => string.Join("|", ObjectStore.Names(field));
                log.AppendLine($"start: {N()}");
                string sp = Current; entry.Text = "Life"; lastEnter = DateTime.MinValue; HandleKey(Key.Enter);
                log.AppendLine($"typed Life + Enter on {sp}: {N()}");
                HandleKey(Key.Back); log.AppendLine($"Backspace (removes Life from it): {N()}");
                ObjectStore.Undo(); log.AppendLine($"undo: {N()}; {sp} -> {ObjectStore.Get(sp, field)}");
                ObjectStore.Redo(); log.AppendLine($"redo: {N()}");
                ObjectStore.AddCategoryName(field, "Empty on purpose"); ObjectStore.AddTo(new[] { "02" }, field, "Dirtmouth");
                log.AppendLine($"+ New 'Empty on purpose', then another change: {N()}");
                var only = ObjectStore.Members("Teacher's Archives", field).ToList();
                ObjectStore.RemoveFrom(only, field, "Teacher's Archives"); log.AppendLine($"removed all of Teacher's Archives: {N()}");
                ObjectStore.Undo(); log.AppendLine($"undo: {N()}");
                return log.ToString();
            }
            public string TestStyle()
            {
                var log = new System.Text.StringBuilder();
                ObjectStore.AddTo(new[] { "1829-1@2x" }, field, "Mine Shaft");
                log.AppendLine($"Mine Shaft (only 1829-1@2x, hidden uses): {ObjectStore.StyleOfRegion("Mine Shaft")}");
                ObjectStore.SetRegionStyle("Mine Shaft", "Greenpath"); log.AppendLine($"set Greenpath: {ObjectStore.StyleOfRegion("Mine Shaft")}");
                ObjectStore.Undo(); log.AppendLine($"undo: {ObjectStore.StyleOfRegion("Mine Shaft")}");
                ObjectStore.SetRegionStyle("Mine Shaft", "Shared"); ObjectStore.SetRegionStyle("Dirtmouth", "shared");
                log.AppendLine($"new style: Mine Shaft {ObjectStore.StyleOfRegion("Mine Shaft")}, Dirtmouth {ObjectStore.StyleOfRegion("Dirtmouth")}, custom [{string.Join("|", ObjectStore.CustomStyles)}]");
                ObjectStore.Undo(); ObjectStore.Undo(); log.AppendLine($"undo both: Mine Shaft {ObjectStore.StyleOfRegion("Mine Shaft")}, custom [{string.Join("|", ObjectStore.CustomStyles)}]");
                ObjectStore.Redo(); ObjectStore.Redo();
                ObjectStore.RenameGroup(field, "Shared", "Common"); log.AppendLine($"rename style Shared -> Common: Mine Shaft {ObjectStore.StyleOfRegion("Mine Shaft")}, Dirtmouth {ObjectStore.StyleOfRegion("Dirtmouth")}");
                ObjectStore.RenameGroup(field, "Crossroads", "X"); log.AppendLine($"area style rename refused: {ObjectStore.CustomStyles.Contains("X") == false}");
                ObjectStore.Undo(); log.AppendLine($"undo: Mine Shaft {ObjectStore.StyleOfRegion("Mine Shaft")}");
                var cm0 = StyleMenu("Dirtmouth"); cm0.IsOpen = true; log.AppendLine($"menu has: {string.Join(", ", cm0.Items.OfType<MenuItem>().Skip(15).Select(m => m.Header))}"); cm0.IsOpen = false;
                TestList(); var cm = StyleMenu("Mine Shaft"); cm.IsOpen = true; log.AppendLine($"menu items: {cm.Items.Count}"); cm.IsOpen = false;
                UpdateLayout();
                // what a right-click on the region's title lands on, and the menu it would open
                var head = AllSections().Where(b => (string)b.Tag == "Mine Shaft").Select(b => b.Children[0] as FrameworkElement).FirstOrDefault();
                if (head == null) log.AppendLine("no Mine Shaft section");
                else
                {
                    var win = Window.GetWindow(this); var pt = head.TranslatePoint(new Point(30, head.ActualHeight / 2), win);
                    var hit = VisualTreeHelper.HitTest(win, pt)?.VisualHit as DependencyObject; var chain = new List<string>(); ContextMenu found = null;
                    for (var d = hit; d != null && chain.Count < 6; d = VisualTreeHelper.GetParent(d)) { chain.Add(d.GetType().Name); if (found == null && d is FrameworkElement fe && fe.ContextMenu != null) found = fe.ContextMenu; }
                    log.AppendLine($"right-click on title hits: {string.Join(" < ", chain)}; context menu: {(found != null ? "yes" : "NO")}");
                    if (found != null) { found.PlacementTarget = head; found.IsOpen = true; UpdateLayout(); log.AppendLine($"opened with {found.Items.Count} items, first: {(found.Items[0] as MenuItem)?.Header}"); found.IsOpen = false; }
                }
                return log.ToString();
            }
            public string TestRebuild()
            {
                for (int i = 0; i < 3; i++) { styleF.SelectedIndex = (styleF.SelectedIndex + 1) % 4; Build(); }
                TestList(); Build(); styleF.SelectedIndex = 2; Refresh();
                oneMode.IsChecked = true; listMode.IsChecked = false; Build(); TestList(); styleF.SelectedIndex = 0;
                return "rebuilds ok";
            }
            // tests: type `text`, take the first suggestion with Tab, Enter; then undo and redo
            public string TestType(string text)
            {
                var log = new System.Text.StringBuilder();
                string first = Current;
                entry.Focus(); entry.Text = text; UpdateSuggestions();
                log.AppendLine($"sprite {first}; typed '{text}'; dropdown open={suggest.IsOpen} items={string.Join("|", (suggestList.ItemsSource as List<string>) ?? new())}");
                HandleKey(Key.Tab);
                log.AppendLine($"after Tab: field='{entry.Text}', still {first} -> {ObjectStore.Get(first, field) ?? "(none)"}");
                HandleKey(Key.Enter);
                log.AppendLine($"after Enter: {first} -> {ObjectStore.Get(first, field)}; now showing {Current}; field='{entry.Text}'");
                ObjectStore.Undo(); log.AppendLine($"after undo: {first} -> {ObjectStore.Get(first, field) ?? "(none)"}");
                ObjectStore.Redo(); log.AppendLine($"after redo: {first} -> {ObjectStore.Get(first, field) ?? "(none)"}");
                entry.Text = "Brand new region"; Submit(); log.AppendLine($"new name: {Current} ... names now {string.Join("|", ObjectStore.Names(field))}");
                ObjectStore.Undo(); log.AppendLine($"undo new: names {string.Join("|", ObjectStore.Names(field))}");
                return log.ToString();
            }
            public void Refresh()
            {
                if (listMode.IsChecked == true) BuildList(); else ShowCurrent();
            }

            IEnumerable<string> Pool()
            {
                string st = styleF.SelectedItem as string;
                var pool = AllSprites.Where(s => st == null || st == "All styles" || (ObjectStore.Pic(s) is Library.Picture p && Library.InStyle(p, st)));
                if (Multi) return pool;
                string rg = regionF.SelectedItem as string;
                if (rg == NoRegion) return pool.Where(s => ObjectStore.GetList(s, ObjectStore.Field.Region).Length == 0);
                if (rg != null && rg != AllRegions) return pool.Where(s => ObjectStore.Has(s, ObjectStore.Field.Region, rg));
                return pool;
            }

            void Build() { if (listMode.IsChecked == true) BuildList(); else BuildOne(); }

            // The fields (entry, picture, menu, list) are reused across rebuilds; WPF won't add an element that still has
            // its old (detached) parent, so take it out of that first. (Crash 2026-12-07 03:34: a style-filter change
            // rebuilt the one-by-one view.)
            static T Free<T>(T e) where T : FrameworkElement
            {
                switch (e.Parent)
                {
                    case Panel p: p.Children.Remove(e); break;
                    case Decorator d: d.Child = null; break;
                    case ContentControl c: c.Content = null; break;
                    case ItemsControl i: i.Items.Remove(e); break;
                }
                return e;
            }

            // ---- one by one ----
            void BuildOne()
            {
                body.Children.Clear();
                poolList = Pool().ToList();
                queue = poolList.Where(s => unassignedOnly.IsChecked != true || ObjectStore.Get(s, field) == null).ToList();
                if (!Multi)
                {
                    int i = 0; regionRank = new();
                    foreach (var r in ObjectStore.Names(ObjectStore.Field.Region).Select(r => (st: ObjectStore.StyleOfRegion(r), r)).OrderBy(x => x.st == ObjectStore.NoStyle ? 1 : 0).ThenBy(x => x.st, StringComparer.OrdinalIgnoreCase).ThenBy(x => x.r, StringComparer.OrdinalIgnoreCase)) regionRank[r.r] = i++;
                    queue = queue.OrderBy(s => FirstRegion(s) is string r ? regionRank[r] : int.MaxValue).ThenBy(s => s, StringComparer.OrdinalIgnoreCase).ToList();
                }
                index = Math.Min(index, Math.Max(0, queue.Count - 1));
                if (pinned != null) { if (!queue.Contains(pinned)) queue.Insert(index, pinned); index = queue.IndexOf(pinned); }
                var d = new DockPanel();
                var bottom = new StackPanel { Background = Bar };
                var row = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Center, Margin = new Thickness(8) };
                var prev = new Button { Content = "◀ Prev", Margin = new Thickness(4), Padding = new Thickness(8, 2, 8, 2), ToolTip = "Back to the last sprite you did, to change it (again: further back). Page Up." };
                var next = new Button { Content = "Next ▶", Margin = new Thickness(4), Padding = new Thickness(8, 2, 8, 2), ToolTip = "Page Down" };
                var submit = new Button { Content = Multi ? "Add (Enter)" : "Submit (Enter)", Margin = new Thickness(4), Padding = new Thickness(10, 2, 10, 2), FontWeight = FontWeights.SemiBold };
                var clear = new Button { Content = Multi ? "Clear all" : "Clear", Margin = new Thickness(4), Padding = new Thickness(8, 2, 8, 2), ToolTip = $"Remove this sprite's {Noun}{(Multi ? "s" : "")}" };
                prev.Click += (_, _) => GoBack(); next.Click += (_, _) => Step(1); submit.Click += (_, _) => Submit();
                clear.Click += (_, _) => { if (Current != null) ObjectStore.Assign(new[] { Current }, field, null, $"clear {Noun} of {Current}"); };
                row.Children.Add(prev); row.Children.Add(new TextBlock { Text = $"{char.ToUpper(Noun[0])}{Noun[1..]}{(Multi ? "s" : "")}:", Foreground = Fg, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(8, 0, 6, 0) });
                if (Multi)
                {
                    // [Wild Crossroads ×] [Dirtmouth ×] [type here...] in one box that looks like a text field
                    entry.BorderThickness = new Thickness(0); entry.MinWidth = 220; entry.Background = Brushes.White; entry.VerticalAlignment = VerticalAlignment.Center;
                    var inner = new WrapPanel { VerticalAlignment = VerticalAlignment.Center };
                    inner.Children.Add(Free(chips)); inner.Children.Add(Free(entry));
                    var tagBox = new Border { Background = Brushes.White, BorderBrush = Dim, BorderThickness = new Thickness(1), Padding = new Thickness(3), Width = 640, Child = inner, Cursor = Cursors.IBeam };
                    tagBox.MouseLeftButtonDown += (_, _) => entry.Focus();
                    row.Children.Add(tagBox); row.Children.Add(next);
                    var row2 = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Center, Margin = new Thickness(0, 0, 0, 4) };
                    var confirm = new Button { Content = "Confirm ▶  (Enter twice)", Margin = new Thickness(4), Padding = new Thickness(10, 2, 10, 2), FontWeight = FontWeights.SemiBold, ToolTip = "Done with this sprite: go to the next one" };
                    confirm.Click += (_, _) => Confirm();
                    row2.Children.Add(submit); row2.Children.Add(confirm); row2.Children.Add(clear);
                    bottom.Children.Add(row); bottom.Children.Add(row2);
                    bottom.Children.Add(new TextBlock { Text = "Type a region: matching ones drop down (click, scroll, or Tab to take the highlighted one). Enter or Add puts it on this sprite and empties the field for the next one; × or Backspace in the empty field removes one. Confirm, or Enter twice, goes to the next sprite. Up arrow brings back the names you entered before; ◀ Prev reopens the last sprite you did. A new name becomes a new region.", Foreground = Dim, HorizontalAlignment = HorizontalAlignment.Center, TextAlignment = TextAlignment.Center, TextWrapping = TextWrapping.Wrap, MaxWidth = 900, Margin = new Thickness(0, 0, 0, 6) });
                }
                else
                {
                    row.Children.Add(Free(entry)); row.Children.Add(submit); row.Children.Add(clear); row.Children.Add(next);
                    bottom.Children.Add(row);
                    bottom.Children.Add(new TextBlock { Text = "Type a name: matching ones drop down (click, scroll, or Tab to take the highlighted one). Enter or Submit assigns it and moves to the next sprite. Up arrow brings back the names you entered before; ◀ Prev reopens the last sprite you did. A new name becomes a new " + Noun + ".", Foreground = Dim, HorizontalAlignment = HorizontalAlignment.Center, TextAlignment = TextAlignment.Center, TextWrapping = TextWrapping.Wrap, MaxWidth = 900, Margin = new Thickness(0, 0, 0, 6) });
                }
                suggest.PlacementTarget = entry;
                DockPanel.SetDock(bottom, Dock.Bottom); d.Children.Add(bottom);
                var c = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
                c.Children.Add(Free(progress)); c.Children.Add(Free(name)); c.Children.Add(Free(pos));
                c.Children.Add(new Border { Background = Checker, Child = Free(big), HorizontalAlignment = HorizontalAlignment.Center, Margin = new Thickness(10), MaxHeight = 560 });
                d.Children.Add(c);
                body.Children.Add(d);
                ShowCurrent();
                Dispatcher.BeginInvoke(() => entry.Focus(), DispatcherPriority.Input);
            }

            // regions: done with this sprite (Confirm / Enter twice). With "Only unassigned" it leaves the queue once it has one.
            void Confirm()
            {
                var s = Current; if (s == null) return;
                if (ObjectStore.GetList(s, field).Length > 0) MarkDone(s);
                prefill = null;
                if (s == pinned || (unassignedOnly.IsChecked == true && ObjectStore.GetList(s, field).Length > 0)) { if (s == pinned) pinned = null; queue.RemoveAt(index); if (index >= queue.Count) index = Math.Max(0, queue.Count - 1); }
                else index = Math.Min(index + 1, queue.Count - 1);
                ShowCurrent(); entry.Clear(); suggest.IsOpen = false; entry.Focus();
            }

            string Current => index >= 0 && index < queue.Count ? queue[index] : null;
            void Step(int by) { if (queue.Count == 0) return; index = Math.Clamp(index + by, 0, queue.Count - 1); ShowCurrent(); }

            void ShowCurrent()
            {
                if (listMode.IsChecked == true) return;
                var s = Current;
                chips.Children.Clear();
                int done = poolList.Count(x => ObjectStore.Get(x, field) != null);
                string sf = styleF.SelectedItem as string;
                progress.Text = $"Done: {done:N0} / {poolList.Count:N0}" + (poolList.Count > 0 ? $"  ({100.0 * done / poolList.Count:0.#}%)" : "") + (sf != null && sf != "All styles" ? $"  in {sf}" : "");
                if (!Multi && regionF.SelectedItem is string rsel && rsel != AllRegions) progress.Text += rsel == NoRegion ? "  (objects without a region)" : $"  in {rsel}";
                else if (!Multi && s != null && regionRank != null && FirstRegion(s) is string fr)
                {
                    var inR = poolList.Where(x => ObjectStore.Has(x, ObjectStore.Field.Region, fr)).ToList();
                    progress.Text += $"   ·   {fr}: {inR.Count(x => ObjectStore.Get(x, field) != null)} / {inR.Count}";
                }
                if (s == null) { name.Text = unassignedOnly.IsChecked == true ? $"Every sprite here has a {Noun}." : "No sprites."; big.Source = null; pos.Text = ""; return; }
                name.Text = s;
                var have = ObjectStore.Get(s, field);
                if (Multi) foreach (var r in ObjectStore.GetList(s, field)) chips.Children.Add(Chip(s, r));
                pos.Text = string.Join(" · ", new[] { s == pinned ? "reopened to edit" : $"{index + 1} of {queue.Count} left", have != null && !Multi ? $"now: {have}" : null, !Multi ? $"regions: {ObjectStore.Get(s, ObjectStore.Field.Region) ?? "none"}" : null, StudyNotes.For(s) is StudyNotes.Note n ? $"study: {n.identity}" : null }.Where(x => x != null));
                big.Source = null;
                if (ObjectStore.Pic(s)?.Image is string img && File.Exists(img))
                {
                    var b = new BitmapImage(); b.BeginInit(); b.UriSource = new Uri(img); b.CacheOption = BitmapCacheOption.OnLoad; b.EndInit(); b.Freeze(); big.Source = b;
                    big.MaxWidth = Math.Min(700, Math.Max(160, b.PixelWidth * 2)); big.MaxHeight = 480;
                }
                Preview.ShowSprite(s);
            }

            FrameworkElement Chip(string sprite, string region)
            {
                var sp = new StackPanel { Orientation = Orientation.Horizontal };
                sp.Children.Add(new TextBlock { Text = region, Foreground = Brushes.White, VerticalAlignment = VerticalAlignment.Center, FontSize = 14 });
                var x = new Button { Content = "×", Margin = new Thickness(6, 0, 0, 0), Padding = new Thickness(4, -2, 4, 0), Background = Brushes.Transparent, Foreground = Brushes.White, BorderThickness = new Thickness(0), FontSize = 14, Cursor = Cursors.Hand, ToolTip = $"Remove {region}" };
                x.Click += (_, _) => { ObjectStore.RemoveFrom(new[] { sprite }, field, region, $"{sprite} -{region}"); w.SetStatus($"{sprite}: removed {region} (Ctrl+Z to undo)"); entry.Focus(); };
                sp.Children.Add(x);
                return new Border { Child = sp, Background = new SolidColorBrush(Color.FromRgb(70, 90, 150)), CornerRadius = new CornerRadius(3), Padding = new Thickness(7, 2, 3, 2), Margin = new Thickness(0, 1, 4, 1) };
            }

            void MarkDone(string s) { doneList.Remove(s); doneList.Add(s); }
            // ◀ Prev / Page Up: reopen the sprite done before the one shown (again: further back); before anything is done,
            // the previous sprite in the queue (the user, 2026-12-07: not the Left arrow, it's needed in the name field)
            void GoBack()
            {
                int at = Current != null ? doneList.LastIndexOf(Current) : -1;
                int target = (at >= 0 ? at : doneList.Count) - 1;
                if (target < 0)
                {
                    if (doneList.Count == 0) { Step(-1); return; }
                    w.SetStatus("That's the first one you did in this session."); return;
                }
                var s = doneList[target];
                // leave a reopened sprite that still has its name; one left empty stays in the queue
                if (pinned != null && Current == pinned && ObjectStore.Get(pinned, field) != null) { queue.RemoveAt(index); if (index > queue.Count) index = queue.Count; }
                pinned = s; if (!queue.Contains(s)) queue.Insert(Math.Min(index, queue.Count), s); index = queue.IndexOf(s);
                ShowCurrent();
                fromHistory = true; entry.Text = Multi ? "" : ObjectStore.Get(s, field) ?? ""; fromHistory = false; suggest.IsOpen = false;
                entry.SelectAll(); prefill = Multi ? null : entry.Text; entry.Focus();
                w.SetStatus($"Reopened {s} ({doneList.Count - target} back). {(Multi ? "Change its regions, then Confirm" : "Type a new name and Enter")} to return; Prev again goes further back.");
            }
            void Remember(string v) { history.Remove(v); history.Insert(0, v); historyAt = -1; }
            void FromHistory(int at)
            {
                historyAt = at; fromHistory = true;
                entry.Text = at < 0 ? "" : history[at]; entry.CaretIndex = entry.Text.Length;
                fromHistory = false; suggest.IsOpen = false;
                w.SetStatus(at < 0 ? "" : $"Earlier name {at + 1} of {history.Count} (Up: older, Down: newer, Enter: use it)");
            }
            void UpdateSuggestions()
            {
                if (fromHistory) return;
                if (prefill != null && entry.Text != prefill) prefill = null;
                historyAt = -1;
                string q = entry.Text.Trim();
                var names = ObjectStore.Names(field);
                if (q.Length == 0 || names.Count == 0) { suggest.IsOpen = false; return; }
                var m = names.Where(n => n.IndexOf(q, StringComparison.OrdinalIgnoreCase) >= 0)
                             .OrderBy(n => n.StartsWith(q, StringComparison.OrdinalIgnoreCase) ? 0 : 1).ThenBy(n => n).ToList();
                if (m.Count == 0 || (m.Count == 1 && m[0].Equals(q, StringComparison.OrdinalIgnoreCase))) { suggest.IsOpen = false; return; }
                suggestList.ItemsSource = m; suggestList.SelectedIndex = 0; suggest.IsOpen = true;
            }
            void PickSuggestion()
            {
                if (suggestList.SelectedItem is string s) { entry.Text = s; entry.CaretIndex = s.Length; }
                suggest.IsOpen = false; entry.Focus();
            }
            void EntryKey(object sender, KeyEventArgs e) { if (HandleKey(e.Key)) e.Handled = true; }
            bool HandleKey(Key k)
            {
                var e = new KeyState { Key = k };
                EntryKeyCore(e); return e.Handled;
            }
            class KeyState { public Key Key; public bool Handled; }
            void EntryKeyCore(KeyState e)
            {
                if (e.Key == Key.Tab && suggest.IsOpen) { PickSuggestion(); e.Handled = true; }
                else if (e.Key == Key.Down && suggest.IsOpen) { suggestList.SelectedIndex = Math.Min(suggestList.Items.Count - 1, suggestList.SelectedIndex + 1); suggestList.ScrollIntoView(suggestList.SelectedItem); e.Handled = true; }
                else if (e.Key == Key.Up && suggest.IsOpen) { suggestList.SelectedIndex = Math.Max(0, suggestList.SelectedIndex - 1); suggestList.ScrollIntoView(suggestList.SelectedItem); e.Handled = true; }
                else if (e.Key == Key.Up) { if (historyAt + 1 < history.Count) FromHistory(historyAt + 1); e.Handled = true; }
                else if (e.Key == Key.Down && historyAt >= 0) { FromHistory(historyAt - 1); e.Handled = true; }
                else if (e.Key == Key.Enter && Multi)
                {
                    // Enter adds the typed region and stays; a second Enter right after goes to the next sprite
                    suggest.IsOpen = false; e.Handled = true;
                    bool twice = (DateTime.Now - lastEnter).TotalMilliseconds < 500;
                    lastEnter = twice ? DateTime.MinValue : DateTime.Now;
                    if (entry.Text.Trim().Length > 0) Submit();
                    if (twice) Confirm();
                }
                else if (e.Key == Key.Back && Multi && entry.Text.Length == 0 && ObjectStore.GetList(Current, field) is { Length: > 0 } have)
                { var last = have[^1]; ObjectStore.RemoveFrom(new[] { Current }, field, last, $"{Current} -{last}"); w.SetStatus($"{Current}: removed {last} (Ctrl+Z to undo)"); e.Handled = true; }
                else if (e.Key == Key.Enter) { suggest.IsOpen = false; Submit(); e.Handled = true; }
                else if (e.Key == Key.Escape && suggest.IsOpen) { suggest.IsOpen = false; e.Handled = true; }
                else if (e.Key == Key.PageDown) { Step(1); e.Handled = true; }
                else if (e.Key == Key.PageUp) { GoBack(); e.Handled = true; }
            }
            void Submit()
            {
                var s = Current; string v = entry.Text.Trim();
                if (s == null || v.Length == 0) return;
                Remember(ObjectStore.Canon(field, v));
                if (Multi)
                {
                    v = ObjectStore.Canon(field, v);
                    ObjectStore.AddTo(new[] { s }, field, v, $"{s} +{v}");
                    w.SetStatus($"{s}: +{v} (Ctrl+Z to undo) · Confirm or Enter twice for the next sprite");
                    entry.Clear(); suggest.IsOpen = false; entry.Focus();
                    return;
                }
                // the user's case for an existing name
                v = ObjectStore.Names(field).FirstOrDefault(n => n.Equals(v, StringComparison.OrdinalIgnoreCase)) ?? v;
                bool unassigned = unassignedOnly.IsChecked == true;
                ObjectStore.Assign(new[] { s }, field, v, $"{s} -> {v}");
                w.SetStatus($"{s} -> {v} (Ctrl+Z to undo)");
                MarkDone(s); prefill = null;
                if (s == pinned) pinned = null;
                if (unassigned) { queue.RemoveAt(index); if (index >= queue.Count) index = Math.Max(0, queue.Count - 1); }
                else index = Math.Min(index + 1, queue.Count - 1);
                // the field is emptied after a submit, ready for the next name (the user, 2026-12-07)
                ShowCurrent(); entry.Clear(); suggest.IsOpen = false; entry.Focus();
            }

            // ---- list ----
            // list search (the user, 2026-12-08): a style, a region/category, or part of an object's name
            readonly TextBox listSearch = new() { Padding = new Thickness(3, 2, 3, 2), FontSize = 13 };
            System.Windows.Threading.DispatcherTimer searchTimer;
            sealed class StyleTag { public string Style; }
            System.Windows.Threading.DispatcherTimer pendingToggle;
            // collapsed in the list: styles and sections (regions/categories; "" = Unassigned); collapsed in the menu: styles
            readonly HashSet<string> listCollapsedStyles = new(), collapsedSections = new(), menuCollapsedStyles = new();
            static TextBlock Glyph(bool collapsed, double size = 13) => new() { Text = collapsed ? "▸" : "▾", Width = 16, FontSize = size, Foreground = Dim, VerticalAlignment = VerticalAlignment.Center, Cursor = Cursors.Hand, ToolTip = collapsed ? "Expand" : "Collapse" };
            // right-click on empty space: a new region in that style / a new category
            ContextMenu NewNameMenu(string style)
            {
                var cm = new ContextMenu();
                bool inG = style != null && style != NoGrp;
                var mi = new MenuItem { Header = inG ? $"New {Noun} in {style}…" : $"New {Noun}…" };
                mi.Click += (_, _) =>
                {
                    if (AskText($"New {Noun}", inG ? $"Name of the new {Noun} in {style}:" : $"Name of the new {Noun}:", "") is not string nm || nm.Trim().Length == 0) return;
                    nm = nm.Trim();
                    if (ObjectStore.Names(field).FirstOrDefault(x => x.Equals(nm, StringComparison.OrdinalIgnoreCase)) is string ex) { w.SetStatus($"{ex} already exists."); return; }
                    ObjectStore.AddCategoryName(field, nm, style);
                    activeSection = nm; listCollapsedStyles.Remove(style ?? ""); BuildList();
                    w.SetStatus($"New {Noun} {nm}{(inG ? " in " + style : "")}: drag objects onto it, or pick it (it's selected) and Ctrl+V. An empty one is cleared when the editor restarts. (Ctrl+Z to undo)");
                };
                cm.Items.Add(mi);
                if (style != null && style != NoGrp && !ObjectStore.IsAreaStyle(field, style))
                {
                    cm.Items.Add(new Separator());
                    var rn = new MenuItem { Header = $"Rename {Grp} {style}… (or double-click)" }; rn.Click += (_, _) => RenameGroupDialog(style); cm.Items.Add(rn);
                    var dl = new MenuItem { Header = $"Delete {Grp} {style}…", Foreground = new SolidColorBrush(Color.FromRgb(200, 60, 60)) }; dl.Click += (_, _) => DeleteGroupDialog(style); cm.Items.Add(dl);
                }
                return cm;
            }
            string SearchQ => listSearch.Text.Trim();
            static bool Has(string text, string q) => q.Length == 0 || (text ?? "").Contains(q, StringComparison.OrdinalIgnoreCase);
            // regions: grouped by style, styles and regions alphabetical ("No area style yet" last); categories: alphabetical
            List<(string style, string name)> OrderedNames()
            {
                var names = ObjectStore.Names(field);
                return names.Select(n => (style: ObjectStore.GroupOf(field, n), name: n))
                            .OrderBy(x => x.style == NoGrp ? 1 : 0).ThenBy(x => x.style, StringComparer.OrdinalIgnoreCase)
                            .ThenBy(x => x.name, StringComparer.OrdinalIgnoreCase).ToList();
            }

            void BuildList()
            {
                bool searching = listSearch.IsKeyboardFocusWithin;
                body.Children.Clear();
                var g = new Grid(); g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(260) }); g.ColumnDefinitions.Add(new ColumnDefinition());
                string q = SearchQ;
                var pool = new HashSet<string>(Pool());
                // what each region/category shows: everything when its style or name matches, else the objects whose name matches
                var shown = new List<(string style, string name, List<string> members, int total)>();
                foreach (var (st, n) in OrderedNames())
                {
                    var all = ObjectStore.Members(n, field).Where(pool.Contains).OrderBy(x => x, StringComparer.OrdinalIgnoreCase).ToList();
                    if (q.Length == 0 || Has(n, q) || (st != null && Has(st, q))) shown.Add((st, n, all, all.Count));
                    else if (all.Where(x => Has(x, q)).ToList() is { Count: > 0 } hits) shown.Add((st, n, hits, all.Count));
                }
                var unassigned = pool.Where(x => ObjectStore.Get(x, field) == null).ToList();
                var unShown = q.Length == 0 || Has("Unassigned", q) ? unassigned : unassigned.Where(x => Has(x, q)).ToList();

                // the menu: style headers (click: jump to the style), then its regions
                var items = new List<ListBoxItem>(); string lastMenuStyle = null;
                foreach (var x in shown)
                {
                    if (x.style != null && x.style != lastMenuStyle)
                    {
                        string stl = x.style; bool mc = menuCollapsedStyles.Contains(stl);
                        var hp = new StackPanel { Orientation = Orientation.Horizontal };
                        var gl = Glyph(mc); gl.Foreground = Accent;
                        gl.PreviewMouseLeftButtonDown += (_, e) => { if (!menuCollapsedStyles.Remove(stl)) menuCollapsedStyles.Add(stl); BuildList(); e.Handled = true; };
                        hp.Children.Add(gl); hp.Children.Add(new TextBlock { Text = mc ? $"{stl}  ({shown.Count(y => y.style == stl)})" : stl });
                        items.Add(new ListBoxItem { Content = hp, Tag = new StyleTag { Style = stl }, Foreground = Accent, FontWeight = FontWeights.Bold, Margin = new Thickness(0, items.Count == 0 ? 0 : 6, 0, 0), ToolTip = $"Click: jump to this {Grp} · arrow: collapse/expand it here · double-click: rename" });
                        lastMenuStyle = x.style;
                    }
                    if (x.style != null && menuCollapsedStyles.Contains(x.style)) continue;
                    string count = x.members.Count == x.total ? $"{x.total}" : $"{x.members.Count} of {x.total}";
                    items.Add(new ListBoxItem { Content = $"{x.name}  ({count})", Tag = x.name, Padding = new Thickness(x.style != null ? 14 : 4, 1, 4, 1) });
                }
                if (q.Length == 0 || unShown.Count > 0)
                    items.Add(new ListBoxItem { Content = q.Length == 0 ? $"Unassigned  ({unassigned.Count})" : $"Unassigned  ({unShown.Count} of {unassigned.Count})", Tag = "", Foreground = Dim, Margin = new Thickness(0, 6, 0, 0) });
                menu.ItemsSource = items;
                menu.SelectionChanged -= MenuJump; menu.SelectionChanged += MenuJump;
                menu.PreviewMouseRightButtonUp -= MenuRight; menu.PreviewMouseRightButtonUp += MenuRight;
                menu.MouseDoubleClick -= MenuDouble; menu.MouseDoubleClick += MenuDouble;

                var mp = new DockPanel { Background = Panel };
                var head = new TextBlock { Text = "Jump to · drop here", Foreground = Dim, Margin = new Thickness(6, 4, 6, 2) }; DockPanel.SetDock(head, Dock.Top); mp.Children.Add(head);
                // search box with a hint and a clear button
                var sGrid = new Grid { Margin = new Thickness(4, 0, 4, 4) };
                sGrid.ColumnDefinitions.Add(new ColumnDefinition()); sGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
                var hint = new TextBlock { Text = Multi ? "Search styles, regions, objects…" : "Search groups, categories, objects…", Foreground = Brushes.Gray, Margin = new Thickness(6, 3, 0, 0), IsHitTestVisible = false, Visibility = q.Length == 0 ? Visibility.Visible : Visibility.Collapsed };
                var clearS = new Button { Content = "✕", Padding = new Thickness(5, 0, 5, 0), Margin = new Thickness(2, 0, 0, 0), ToolTip = "Clear the search (Esc)" };
                clearS.Click += (_, _) => { listSearch.Text = ""; listSearch.Focus(); };
                sGrid.Children.Add(Free(listSearch)); sGrid.Children.Add(hint); Grid.SetColumn(clearS, 1); sGrid.Children.Add(clearS);
                DockPanel.SetDock(sGrid, Dock.Top); mp.Children.Add(sGrid);
                if (q.Length > 0)
                {
                    var res = new TextBlock { Text = $"{shown.Count} {Noun}{(shown.Count == 1 ? "" : "s")}, {shown.Sum(x => x.members.Count) + unShown.Count} objects", Foreground = Accent, Margin = new Thickness(6, 0, 6, 4) };
                    DockPanel.SetDock(res, Dock.Top); mp.Children.Add(res);
                }
                var add = new DockPanel { Margin = new Thickness(4) }; var addBox = new TextBox(); var addB = new Button { Content = "+ New", Padding = new Thickness(6, 1, 6, 1) };
                DockPanel.SetDock(addB, Dock.Right); add.Children.Add(addB); add.Children.Add(addBox);
                addB.Click += (_, _) => { ObjectStore.AddCategoryName(field, addBox.Text); addBox.Text = ""; };
                DockPanel.SetDock(add, Dock.Bottom); mp.Children.Add(add);
                mp.Children.Add(Free(menu));
                menu.AllowDrop = true; menu.DragOver -= MenuDragOver; menu.DragOver += MenuDragOver; menu.Drop -= MenuDrop; menu.Drop += MenuDrop;
                Grid.SetColumn(mp, 0); g.Children.Add(mp);

                sections.Children.Clear();
                sections.Background = Brushes.Transparent; sections.ContextMenu = NewNameMenu(null);   // empty space outside a style
                var allBar = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(6, 4, 0, 0) };
                var colAll = new Button { Content = "Collapse all", Padding = new Thickness(6, 0, 6, 0), Margin = new Thickness(0, 0, 4, 0) };
                var expAll = new Button { Content = "Expand all", Padding = new Thickness(6, 0, 6, 0) };
                colAll.Click += (_, _) => { foreach (var x in shown) listCollapsedStyles.Add(x.style); collapsedSections.Add(""); BuildList(); };
                expAll.Click += (_, _) => { listCollapsedStyles.Clear(); collapsedSections.Clear(); BuildList(); };
                allBar.Children.Add(colAll); allBar.Children.Add(expAll);
                allBar.Children.Add(new TextBlock { Text = $"   Right-click empty space under a {Grp}: new {Noun} there. Double-click a title to rename it.", Foreground = Dim, VerticalAlignment = VerticalAlignment.Center });
                sections.Children.Add(allBar);
                StackPanel block = null; string lastStyle = null;
                foreach (var x in shown)
                {
                    if (x.style != null && x.style != lastStyle)
                    {
                        string stl = x.style; bool lc = listCollapsedStyles.Contains(stl);
                        block = new StackPanel { Background = Brushes.Transparent, Tag = new StyleTag { Style = stl }, ContextMenu = NewNameMenu(stl), Margin = new Thickness(0, 0, 0, 6) };
                        var sh = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(6, 14, 0, 0), Cursor = Cursors.Hand, Background = Brushes.Transparent, ToolTip = Multi ? "Click: collapse/expand · double-click: rename (styles you made) · right-click: new region here. Each region's style comes from where its objects are used; right-click a region's title to choose it yourself." : "Click: collapse/expand · double-click: rename · right-click: new category here. Right-click a category's title to choose its group." };
                        var sg = Glyph(lc, 15); sg.MouseLeftButtonDown += (_, e) => { if (!listCollapsedStyles.Remove(stl)) listCollapsedStyles.Add(stl); BuildList(); e.Handled = true; };
                        sh.Children.Add(sg); sh.Children.Add(new TextBlock { Text = stl, FontSize = 16, FontWeight = FontWeights.Bold, Foreground = Accent });
                        if (lc) { var inStyle = shown.Where(y => y.style == stl).ToList(); sh.Children.Add(new TextBlock { Text = $"   {inStyle.Count} {Noun}{(inStyle.Count == 1 ? "" : "s")}, {inStyle.Sum(y => y.members.Count)} objects", Foreground = Dim, VerticalAlignment = VerticalAlignment.Center }); }
                        sh.MouseLeftButtonDown += (_, e) =>
                        {
                            if (e.ClickCount == 2) { pendingToggle?.Stop(); RenameGroupDialog(stl); return; }
                            pendingToggle?.Stop();
                            pendingToggle = new System.Windows.Threading.DispatcherTimer { Interval = TimeSpan.FromMilliseconds(450) };
                            pendingToggle.Tick += (_, _) => { pendingToggle.Stop(); if (!listCollapsedStyles.Remove(stl)) listCollapsedStyles.Add(stl); BuildList(); };
                            pendingToggle.Start();
                        };
                        block.Children.Add(sh);
                        sections.Children.Add(block); lastStyle = x.style;
                    }
                    if (x.style != null && listCollapsedStyles.Contains(x.style)) continue;
                    (x.style != null ? block.Children : sections.Children).Add(Section(x.name, x.members));
                }
                if (q.Length == 0 || unShown.Count > 0) sections.Children.Add(Section(null, unShown));
                if (shown.Count == 0 && unShown.Count == 0) sections.Children.Add(new TextBlock { Text = $"Nothing matches \"{q}\".", Foreground = Dim, Margin = new Thickness(10), FontSize = 14 });
                listScroll.Content = sections;
                listScroll.AllowDrop = true; listScroll.Focusable = true; listScroll.FocusVisualStyle = null;
                listScroll.PreviewDragOver -= AutoScroll; listScroll.PreviewDragOver += AutoScroll;
                Grid.SetColumn(listScroll, 1); g.Children.Add(Free(listScroll));
                body.Children.Add(g);
                if (searching) Dispatcher.BeginInvoke(() => { listSearch.Focus(); listSearch.CaretIndex = listSearch.Text.Length; }, DispatcherPriority.Input);
            }

            FrameworkElement Section(string n, List<string> members)
            {
                string key = n ?? "\u0001unassigned";
                var box = new StackPanel { Margin = new Thickness(6, 6, 6, 2), Tag = n ?? "" };
                var head = new DockPanel { Tag = n ?? "", Cursor = Cursors.Hand, Background = (n ?? "") == activeSection ? ActiveHead : Brushes.Transparent, ToolTip = Multi && n != null ? "Click to pick this region: Ctrl+V pastes copied objects here" : null };
                bool sc = collapsedSections.Contains(n ?? "");
                var gl = Glyph(sc); gl.MouseLeftButtonDown += (_, e) => { if (!collapsedSections.Remove(n ?? "")) collapsedSections.Add(n ?? ""); BuildList(); e.Handled = true; };
                DockPanel.SetDock(gl, Dock.Left); head.Children.Add(gl);
                head.Children.Add(new TextBlock { Text = (n ?? "Unassigned") + $":  ({members.Count})", FontSize = 14, FontWeight = FontWeights.SemiBold, Foreground = n == null ? Dim : Fg, Padding = new Thickness(2, 1, 4, 1) });
                head.MouseLeftButtonDown += (_, e) =>
                {
                    if (e.ClickCount == 2 && n != null) { RenameDialog(n); e.Handled = true; return; }
                    activeSection = n ?? ""; selected.Clear(); HighlightList(); Keyboard.Focus(listScroll);
                };
                if (n != null) head.ToolTip = (Multi ? "Click to pick this region (Ctrl+V pastes here). " : "") + $"Double-click to rename. Right-click: its {Grp}.";
                if (n != null) head.ContextMenu = StyleMenu(n);
                box.Children.Add(head);
                if (sc)
                {
                    box.AllowDrop = true; box.Drop += (_, e) => DropOn(n, e); box.DragOver += (_, e) => { e.Effects = DragDropEffects.Move; e.Handled = true; };
                    return box;
                }
                var wrap = new WrapPanel { Tag = n ?? "", Background = Brushes.Transparent, MinHeight = 30 };
                int limit = extended.Contains(key) ? int.MaxValue : (n == null ? 60 : 24);
                foreach (var s in members.Take(limit)) wrap.Children.Add(ListTile(s, n ?? ""));
                box.Children.Add(wrap);
                if (members.Count > limit)
                {
                    var more = new Button { Content = $"(Extend) +{members.Count - limit} more", HorizontalAlignment = HorizontalAlignment.Left, Margin = new Thickness(4), Padding = new Thickness(8, 1, 8, 1) };
                    more.Click += (_, _) => { extended.Add(key); BuildList(); };
                    box.Children.Add(more);
                }
                else if (extended.Contains(key) && members.Count > 24)
                {
                    var less = new Button { Content = "(Show less)", HorizontalAlignment = HorizontalAlignment.Left, Margin = new Thickness(4), Padding = new Thickness(8, 1, 8, 1) };
                    less.Click += (_, _) => { extended.Remove(key); BuildList(); };
                    box.Children.Add(less);
                }
                box.AllowDrop = true; box.Drop += (_, e) => DropOn(n, e); box.DragOver += (_, e) => { e.Effects = DragDropEffects.Move; e.Handled = true; };
                return box;
            }

            string dragSection;   // the region section a drag started in (null = Unassigned)
            Border ListTile(string s, string section)
            {
                var t = Tile(s, 80);
                if (selected.TryGetValue(s, out var sec0) && sec0 == section) t.BorderBrush = Accent;
                t.MouseLeftButtonDown += (_, e) =>
                {
                    bool here = selected.TryGetValue(s, out var sc) && sc == section;
                    if (Keyboard.Modifiers.HasFlag(ModifierKeys.Control)) { if (here) selected.Remove(s); else selected[s] = section; }
                    else if (!here) { selected.Clear(); selected[s] = section; }
                    activeSection = section; Keyboard.Focus(listScroll);
                    selectedSprite = s; Preview.ShowSprite(s);
                    HighlightList();
                    if (e.ClickCount == 2) { OpenOne(s); return; }
                    dragFrom = e.GetPosition(listScroll);
                };
                t.MouseMove += (_, e) =>
                {
                    if (e.LeftButton != MouseButtonState.Pressed || dragFrom == null) return;
                    if ((e.GetPosition(listScroll) - dragFrom.Value).Length < 6) return;
                    dragFrom = null;
                    var items = selected.ContainsKey(s) ? selected.Keys.ToList() : new List<string> { s };
                    dragSection = section == "" ? null : section;
                    DragDrop.DoDragDrop(t, new DataObject("sprites", items), DragDropEffects.Move | DragDropEffects.Copy);
                };
                return t;
            }
            Point? dragFrom;
            // regions: right-click a region (its title or its jump-menu entry) to choose its area style
            // right-click a region/category (title or menu entry): choose its style/group
            ContextMenu StyleMenu(string name)
            {
                var cm = new ContextMenu();
                cm.Opened += (_, _) =>
                {
                    cm.Items.Clear();
                    string chosen = ObjectStore.GroupChoice(field, name);
                    void Pick(string g) { ObjectStore.SetGroup(field, name, g); w.SetStatus($"{name}: {Grp} {ObjectStore.GroupOf(field, name)} (Ctrl+Z to undo)"); }
                    cm.Items.Add(new MenuItem { Header = Multi ? $"Area style of {name}" : $"Group of {name}", IsEnabled = false, FontWeight = FontWeights.SemiBold });
                    var auto = new MenuItem { Header = Multi ? "Automatic (from where its objects are used)" : "No group", IsCheckable = true, IsChecked = chosen == null };
                    auto.Click += (_, _) => Pick(null);
                    cm.Items.Add(auto); cm.Items.Add(new Separator());
                    if (Multi)
                        foreach (var st in Library.Styles)
                        { var mi = new MenuItem { Header = st, IsCheckable = true, IsChecked = chosen == st }; mi.Click += (_, _) => Pick(st); cm.Items.Add(mi); }
                    var custom = ObjectStore.CustomGroups(field);
                    if (custom.Count > 0)
                    {
                        if (Multi) { cm.Items.Add(new Separator()); cm.Items.Add(new MenuItem { Header = "Your styles", IsEnabled = false, FontWeight = FontWeights.SemiBold }); }
                        foreach (var st in custom)
                        { var mi = new MenuItem { Header = st, IsCheckable = true, IsChecked = chosen == st }; mi.Click += (_, _) => Pick(st); cm.Items.Add(mi); }
                        cm.Items.Add(new Separator());
                    }
                    var del = new MenuItem { Header = $"Delete {name}…", Foreground = new SolidColorBrush(Color.FromRgb(200, 60, 60)) };
                    del.Click += (_, _) => DeleteDialog(name);
                    var ren = new MenuItem { Header = "Rename… (or double-click)" }; ren.Click += (_, _) => RenameDialog(name);
                    cm.Items.Insert(1, ren); cm.Items.Insert(2, del); cm.Items.Insert(3, new Separator());
                    var add = new MenuItem { Header = $"New {Grp}…", ToolTip = Multi ? "A style of your own, e.g. for objects that belong to no area (black solids)" : "A group of categories, e.g. Terrain, Props" };
                    add.Click += (_, _) => { if (AskText($"New {Grp}", $"A name for the new {Grp} (for {name}):", "") is string nm && nm.Trim().Length > 0) Pick(nm.Trim()); };
                    cm.Items.Add(add);
                };
                return cm;
            }
            void DeleteDialog(string name)
            {
                int n = ObjectStore.Members(name, field).Count();
                string what = n == 0 ? "It has no objects." : Multi ? $"Its {n} object{(n == 1 ? "" : "s")} lose this region (their other regions stay; ones left without any go back to Unassigned)." : $"Its {n} object{(n == 1 ? "" : "s")} go back to Unassigned.";
                if (MessageBox.Show(Window.GetWindow(this), $"Delete {Noun} {name}?\n\n{what}\n\nCtrl+Z undoes it.", $"Delete {Noun}", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes) return;
                ObjectStore.DeleteName(field, name);
                if (activeSection == name) activeSection = null;
                foreach (var k in selected.Where(kv => kv.Value == name).Select(kv => kv.Key).ToList()) selected.Remove(k);
                w.SetStatus($"Deleted {name} (Ctrl+Z to undo)");
            }
            void DeleteGroupDialog(string g)
            {
                if (MessageBox.Show(Window.GetWindow(this), Multi ? $"Delete style {g}?\n\nIts regions go back to an automatic style (from where their objects are used). Ctrl+Z undoes it." : $"Delete group {g}?\n\nIts categories go to \"{NoGrp}\". Ctrl+Z undoes it.", $"Delete {Grp}", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes) return;
                ObjectStore.DeleteGroup(field, g); w.SetStatus($"Deleted {Grp} {g} (Ctrl+Z to undo)");
            }
            // double-click a style/group title: rename it (the game's area styles keep their names)
            void RenameGroupDialog(string g)
            {
                if (g == NoGrp) { w.SetStatus($"\"{g}\" holds the {Noun}s without a {Grp}: right-click a {Noun}'s title to give it one."); return; }
                if (ObjectStore.IsAreaStyle(field, g))
                {
                    MessageBox.Show(Window.GetWindow(this), $"{g} is one of the game's area styles, so it keeps its name (the reskin uses it).\n\nStyles you made yourself can be renamed: right-click a region's title and choose New style… to make one.", "Rename style", MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }
                if (AskText($"Rename {Grp}", $"New name for {g}:", g) is not string nm || nm.Trim().Length == 0 || nm.Trim() == g) return;
                ObjectStore.RenameGroup(field, g, nm.Trim());
                if (listCollapsedStyles.Remove(g)) listCollapsedStyles.Add(nm.Trim());
                if (menuCollapsedStyles.Remove(g)) menuCollapsedStyles.Add(nm.Trim());
                w.SetStatus($"Renamed {Grp} {g} to {nm.Trim()} (Ctrl+Z to undo)");
            }
            // a small "type a name" dialog
            string AskText(string title, string prompt, string initial)
            {
                var win = new Window { Title = title, Owner = Window.GetWindow(this), SizeToContent = SizeToContent.WidthAndHeight, WindowStartupLocation = WindowStartupLocation.CenterOwner, ResizeMode = ResizeMode.NoResize, Background = Bar };
                var sp = new StackPanel { Margin = new Thickness(14) };
                var box = new TextBox { Text = initial, MinWidth = 320, Margin = new Thickness(0, 6, 0, 10), FontSize = 14 };
                var ok = new Button { Content = "OK", IsDefault = true, MinWidth = 80, Margin = new Thickness(0, 0, 8, 0) };
                var cancel = new Button { Content = "Cancel", IsCancel = true, MinWidth = 80 };
                var row = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right }; row.Children.Add(ok); row.Children.Add(cancel);
                sp.Children.Add(new TextBlock { Text = prompt, Foreground = Fg }); sp.Children.Add(box); sp.Children.Add(row);
                win.Content = sp; ok.Click += (_, _) => win.DialogResult = true;
                win.Loaded += (_, _) => { box.Focus(); box.SelectAll(); };
                return win.ShowDialog() == true ? box.Text : null;
            }
            // double-click a title (list or menu): rename; an existing name merges after asking
            void RenameDialog(string old)
            {
                if (AskText($"Rename {Noun}", $"New name for {old}:", old) is not string nm || nm.Trim().Length == 0 || nm.Trim() == old) return;
                nm = nm.Trim();
                if (ObjectStore.Rename(field, old, nm) is string taken)
                {
                    if (MessageBox.Show(Window.GetWindow(this), $"{taken} already exists.\n\nMerge {old} into {taken}? All of {old}'s objects go to {taken} (Ctrl+Z undoes it).", $"Merge {Noun}s", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes) return;
                    ObjectStore.Merge(field, old, taken); nm = taken;
                    w.SetStatus($"Merged {old} into {taken} (Ctrl+Z to undo)");
                }
                else w.SetStatus($"Renamed {old} to {nm} (Ctrl+Z to undo)");
                RenameViewState(old, nm);
            }
            void RenameViewState(string old, string nm)
            {
                if (activeSection == old) activeSection = nm;
                if (collapsedSections.Remove(old)) collapsedSections.Add(nm);
                if (extended.Remove(old)) extended.Add(nm);
                foreach (var k in selected.Where(kv => kv.Value == old).Select(kv => kv.Key).ToList()) selected[k] = nm;
                if (listMode.IsChecked == true) BuildList();
            }
            static readonly Brush ActiveHead = new SolidColorBrush(Color.FromRgb(60, 75, 125));
            void HighlightList()
            {
                foreach (var box in AllSections())
                {
                    if (box.Children.Count > 0 && box.Children[0] is DockPanel h) h.Background = (string)h.Tag == activeSection ? ActiveHead : Brushes.Transparent;
                    foreach (var wp in box.Children.OfType<WrapPanel>())
                        foreach (var b in wp.Children.OfType<Border>())
                            b.BorderBrush = selected.TryGetValue((string)b.Tag, out var sc) && sc == (string)wp.Tag ? Accent : Brushes.Transparent;
                }
            }

            // list view keys: Delete/Backspace take the selected objects out of the section they're selected in;
            // regions: Ctrl+C copies them, Ctrl+V adds them to the picked region (the user, 2026-12-07)
            public bool ListKey(Key k, bool ctrl)
            {
                if (listMode.IsChecked != true) return false;
                if (!ctrl && k is Key.Delete or Key.Back)
                {
                    var groups = selected.Where(kv => kv.Value != "").GroupBy(kv => kv.Value).ToList();
                    if (groups.Count == 0) { w.SetStatus("Select objects in a " + Noun + " first (Unassigned ones have nothing to remove)."); return true; }
                    int n = 0;
                    foreach (var g in groups)
                    {
                        var items = g.Select(kv => kv.Key).ToList(); n += items.Count;
                        if (Multi) ObjectStore.RemoveFrom(items, field, g.Key, $"{items.Count} -{g.Key}");
                        else ObjectStore.Assign(items, field, null, $"{items.Count} -> unassigned");
                    }
                    w.SetStatus($"Removed {n} from {string.Join(", ", groups.Select(g => g.Key))} (Ctrl+Z to undo)");
                    selected.Clear(); return true;
                }
                if (ctrl && Multi && k == Key.C)
                {
                    if (selected.Count == 0) { w.SetStatus("Select objects to copy first."); return true; }
                    clip = selected.Keys.ToList();
                    w.SetStatus($"Copied {clip.Count}: pick a region (its title or one of its objects), then Ctrl+V");
                    return true;
                }
                if (ctrl && Multi && k == Key.V)
                {
                    if (clip.Count == 0) { w.SetStatus("Nothing copied yet (select objects, Ctrl+C)."); return true; }
                    if (string.IsNullOrEmpty(activeSection)) { w.SetStatus("Pick a region to paste into: click its title or one of its objects."); return true; }
                    ObjectStore.AddTo(clip, field, activeSection, $"{clip.Count} +{activeSection}");
                    w.SetStatus($"Pasted {clip.Count} into {activeSection} (Ctrl+Z to undo)");
                    return true;
                }
                return false;
            }
            // the section boxes (regions/categories, Unassigned), also those inside style blocks
            IEnumerable<StackPanel> AllSections() => sections.Children.OfType<StackPanel>().SelectMany(b => b.Tag is StyleTag ? b.Children.OfType<StackPanel>().Where(c => c.Tag is string) : b.Tag is string ? new[] { b } : Enumerable.Empty<StackPanel>());
            IEnumerable<Border> FindTiles() => AllSections().SelectMany(b => b.Children.OfType<WrapPanel>()).SelectMany(wp => wp.Children.OfType<Border>());

            void DropOn(string target, DragEventArgs e)
            {
                if (e.Data.GetData("sprites") is not List<string> items) return;
                if (Multi)
                {
                    // regions: a drag moves the sprites from the section it started in; holding Ctrl adds the region instead
                    bool add = e.KeyStates.HasFlag(DragDropKeyStates.ControlKey);
                    if (target == dragSection) return;
                    if (add && target != null) ObjectStore.AddTo(items, field, target, $"{items.Count} +{target}");
                    else ObjectStore.Move(items, field, dragSection, target, $"{items.Count}: {dragSection ?? "unassigned"} -> {target ?? "unassigned"}");
                    w.SetStatus($"{(add ? "Added" : "Moved")} {items.Count} {(add ? "to" : "from " + (dragSection ?? "Unassigned") + " to")} {target ?? "Unassigned"} (Ctrl+Z to undo)");
                    selected.Clear(); e.Handled = true; return;
                }
                ObjectStore.Assign(items, field, target, $"{items.Count} -> {target ?? "unassigned"}");
                w.SetStatus($"Moved {items.Count} to {target ?? "Unassigned"} (Ctrl+Z to undo)");
                selected.Clear(); e.Handled = true;
            }
            void MenuDragOver(object sender, DragEventArgs e) { e.Effects = DragDropEffects.Move; e.Handled = true; }
            void MenuDrop(object sender, DragEventArgs e)
            {
                var item = (e.OriginalSource as DependencyObject) is DependencyObject d ? ItemsControl.ContainerFromElement(menu, d) as ListBoxItem : null;
                if (item?.Tag is not string n) return;   // style headers aren't drop targets
                DropOn(n == "" ? null : n, e);
            }
            void MenuDouble(object sender, MouseButtonEventArgs e)
            {
                var item = (e.OriginalSource as DependencyObject) is DependencyObject d ? ItemsControl.ContainerFromElement(menu, d) as ListBoxItem : null;
                if (item?.Tag is string n && n != "") { RenameDialog(n); e.Handled = true; }
                else if (item?.Tag is StyleTag stg) { RenameGroupDialog(stg.Style); e.Handled = true; }
            }
            void MenuRight(object sender, MouseButtonEventArgs e)
            {
                var item = (e.OriginalSource as DependencyObject) is DependencyObject d ? ItemsControl.ContainerFromElement(menu, d) as ListBoxItem : null;
                if (item?.Tag is StyleTag stg) { var gm = NewNameMenu(stg.Style); gm.PlacementTarget = item; gm.IsOpen = true; e.Handled = true; return; }
                if (item?.Tag is not string n || n == "") return;
                var cm = StyleMenu(n); cm.PlacementTarget = item; cm.IsOpen = true; e.Handled = true;
            }
            void MenuJump(object sender, SelectionChangedEventArgs e)
            {
                if (menu.SelectedItem is ListBoxItem { Tag: StyleTag stg })
                {
                    var hd = sections.Children.OfType<StackPanel>().FirstOrDefault(b => b.Tag is StyleTag t && t.Style == stg.Style);
                    hd?.BringIntoView(new Rect(0, 0, 10, listScroll.ViewportHeight)); return;
                }
                if ((menu.SelectedItem as ListBoxItem)?.Tag is not string n) return;
                activeSection = n;
                // a region inside a collapsed style or a collapsed section opens first
                bool opened = collapsedSections.Remove(n) | (n != "" && listCollapsedStyles.Remove(ObjectStore.GroupOf(field, n)));
                if (opened) { BuildList(); Dispatcher.BeginInvoke(() => AllSections().FirstOrDefault(b => (string)b.Tag == n)?.BringIntoView(new Rect(0, 0, 10, listScroll.ViewportHeight)), DispatcherPriority.Loaded); return; }
                HighlightList();
                var sec = AllSections().FirstOrDefault(b => (string)b.Tag == n);
                sec?.BringIntoView(new Rect(0, 0, 10, listScroll.ViewportHeight));
            }
            // dragging near the top or bottom edge scrolls the list
            void AutoScroll(object sender, DragEventArgs e)
            {
                var p = e.GetPosition(listScroll); double edge = 50;
                if (p.Y < edge) listScroll.ScrollToVerticalOffset(listScroll.VerticalOffset - (edge - p.Y) * 0.6);
                else if (p.Y > listScroll.ViewportHeight - edge) listScroll.ScrollToVerticalOffset(listScroll.VerticalOffset + (p.Y - (listScroll.ViewportHeight - edge)) * 0.6);
            }
        }

        // ================= Style mapping (display only for now) =================
        public class MappingTab : ScrollViewer
        {
            readonly ObjectLibraryWindow w;
            readonly HashSet<string> extended = new();
            public MappingTab(ObjectLibraryWindow w) { this.w = w; HorizontalScrollBarVisibility = ScrollBarVisibility.Auto; VerticalScrollBarVisibility = ScrollBarVisibility.Auto; Rebuild(); }
            public void Rebuild()
            {
                var regs = ObjectStore.Names(ObjectStore.Field.Region).Select(r => (style: ObjectStore.StyleOfRegion(r), region: r))
                    .OrderBy(x => Array.IndexOf(Library.Styles, x.style) is int i && i >= 0 ? i : 999).ThenBy(x => x.region).ToList();
                var cats = ObjectStore.Names(ObjectStore.Field.Category).OrderBy(c => c).ToList();
                var g = new Grid { Margin = new Thickness(8) };
                g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(170) });
                foreach (var _ in regs) g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(230) });
                for (int i = 0; i < cats.Count + 2; i++) g.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
                Border Cell(UIElement c, int row, int col, int span = 1, Brush bg = null)
                {
                    var b = new Border { Child = c, BorderBrush = new SolidColorBrush(Color.FromRgb(70, 76, 100)), BorderThickness = new Thickness(0.5), Background = bg, Padding = new Thickness(4) };
                    Grid.SetRow(b, row); Grid.SetColumn(b, col); Grid.SetColumnSpan(b, span); g.Children.Add(b); return b;
                }
                TextBlock T(string s, bool bold = false, Brush fg = null) => new() { Text = s, Foreground = fg ?? Fg, FontWeight = bold ? FontWeights.SemiBold : FontWeights.Normal, TextWrapping = TextWrapping.Wrap };
                Cell(T("Style", true, Dim), 0, 0, 1, Bar); Cell(T("Region", true, Dim), 1, 0, 1, Bar);
                int col = 1;
                foreach (var grp in regs.GroupBy(x => x.style))
                {
                    int n = grp.Count();
                    Cell(T(grp.Key, true, Accent), 0, col, n, Bar);
                    foreach (var x in grp) { Cell(T(x.region, true), 1, col, 1, Bar); col++; }
                }
                for (int r = 0; r < cats.Count; r++)
                {
                    Cell(T(cats[r], true), r + 2, 0, 1, Bar);
                    for (int c = 0; c < regs.Count; c++)
                    {
                        var members = ObjectStore.Data.sprites.Where(kv => kv.Value.category == cats[r] && kv.Value.regions?.Contains(regs[c].region) == true).Select(kv => kv.Key).OrderBy(k => k).ToList();
                        if (members.Count == 0) { Cell(T("-", false, Dim), r + 2, c + 1); continue; }
                        string key = cats[r] + "|" + regs[c].region;
                        var wp = new WrapPanel();
                        int lim = extended.Contains(key) ? int.MaxValue : 6;
                        foreach (var s in members.Take(lim))
                        {
                            var t = Tile(s, 60); t.MouseLeftButtonDown += (_, e) => { if (e.ClickCount == 2) w.ShowObject(s); };
                            t.ToolTip = s + " (double-click: details)"; wp.Children.Add(t);
                        }
                        var sp = new StackPanel(); sp.Children.Add(wp);
                        if (members.Count > lim) { var more = new Button { Content = $"(extend) +{members.Count - lim}", HorizontalAlignment = HorizontalAlignment.Left, Padding = new Thickness(6, 0, 6, 0) }; more.Click += (_, _) => { extended.Add(key); Rebuild(); }; sp.Children.Add(more); }
                        Cell(sp, r + 2, c + 1);
                    }
                }
                if (regs.Count == 0 || cats.Count == 0)
                    Content = new TextBlock { Text = "The grid fills in as you add regions (Regions tab) and object categories (Object categories tab): columns are area styles and their regions, rows are object categories, and each cell lists the sprites with that region and category.", Foreground = Dim, Margin = new Thickness(20), TextWrapping = TextWrapping.Wrap, MaxWidth = 700, HorizontalAlignment = HorizontalAlignment.Left };
                else Content = g;
            }
        }
    }

    // The identity study's labels (identity/catalog/<batch>.tsv), shown as reference in the Object detail tab: the user
    // set the study aside on 2026-12-07 but wants it for the object descriptions.
    public static class StudyNotes
    {
        public class Note { public string category, identity, function, area, material, set; }
        static Dictionary<string, Note> notes;
        public static void Load()
        {
            notes = new();
            try
            {
                var dir = Path.Combine(Path.GetDirectoryName(Path.GetFullPath(Paths.LayoutFile)), "identity", "catalog");
                if (!Directory.Exists(dir)) return;
                foreach (var f in Directory.GetFiles(dir, "*.tsv"))
                {
                    if (Path.GetFileName(f).Count(c => c == '.') > 1) continue;   // <batch>.<agent>.tsv: blind labels
                    var lines = File.ReadAllLines(f); if (lines.Length < 2) continue;
                    var h = lines[0].Split('\t').ToList();
                    int I(string c) => h.IndexOf(c);
                    foreach (var l in lines.Skip(1))
                    {
                        var c = l.Split('\t'); string G(string k) => I(k) >= 0 && I(k) < c.Length ? c[I(k)] : "";
                        notes[G("sprite").Trim()] = new Note { category = G("category"), identity = G("identity"), function = G("function"), area = G("area"), material = G("material"), set = G("set") };
                    }
                }
            }
            catch (IOException) { }
        }
        public static Note For(string sprite) => sprite != null && notes != null && notes.TryGetValue(sprite, out var n) ? n : null;
    }
}
