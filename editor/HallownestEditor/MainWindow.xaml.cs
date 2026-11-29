using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace HallownestEditor
{
    public partial class MainWindow : Window
    {
        private Document doc;
        private bool syncingSelection;

        public MainWindow(string scene = null)
        {
            InitializeComponent();
            Map.SelectionChanged += n => { ShowProps(n); SelectInTree(n); };
            Map.CursorMoved += p => CursorText.Text = $"x {p.X:0.00}   y {p.Y:0.00}   zoom {Map.Zoom:0.#} px/unit";
            Map.OpsRequested += AddOps;
            Map.Hint += h => StatusText.Text = h;
            Map.RectDrawn += OnRectDrawn;
            Map.NeighborOpened += s => { if (ConfirmLeave()) SceneBox.SelectedItem = s; };
            Map.RoomMoved += (scene, by) =>
            {
                MapLayout.MoveRoom(scene, doc?.SceneName, by);
                RefreshNeighborPositions();
                StatusText.Text = $"Moved {scene} on the map by ({by.X:0.##}, {by.Y:0.##}). {MapLayout.PinCount} room(s) placed by hand - 'Reset map positions' forgets them.";
            };
            PreviewKeyDown += OnKeys;
            Loaded += (_, _) =>
            {
                var scenes = Paths.ExportedScenes.ToList();
                SceneBox.ItemsSource = scenes;
                EditsPathText.Text = "Saves to: " + Paths.EditsFile;
                if (scenes.Count == 0) { StatusText.Text = "No exported rooms yet - export one from the game first."; return; }
                SceneBox.SelectedItem = scene != null && scenes.Contains(scene) ? scene : scenes.Contains("Tutorial_01") ? "Tutorial_01" : scenes[0];
            };
            Closing += (_, e) =>
            {
                if (doc != null && doc.Ops.Any(o => !o.Saved) &&
                    MessageBox.Show("There are unsaved edits. Quit anyway?", "Hallownest Room Editor", MessageBoxButton.YesNo) != MessageBoxResult.Yes)
                    e.Cancel = true;
            };
        }

        // ---------- loading ----------

        private void SceneBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (SceneBox.SelectedItem is string s) OpenScene(s);
        }

        private void OpenScene(string scene)
        {
            try
            {
                StatusText.Text = $"Loading {scene}...";
                Map.Images.Clear();
                doc = Document.Load(scene);
                doc.Changed += OnDocChanged;
                Map.Doc = doc;
                Map.Selected = null;
                LoadViewState();
                BuildTree();
                BuildLayers();
                BuildTags();
                OnDocChanged();
                LoadNeighbors();
                Dispatcher.BeginInvoke(new Action(Map.FitRoom), System.Windows.Threading.DispatcherPriority.Loaded);
                StatusText.Text = $"{scene}: {doc.Nodes.Count} objects, exported {doc.Scene.exportedAt}";
                ShowProps(null);
            }
            catch (Exception ex)
            {
                StatusText.Text = "Could not open " + scene + ": " + ex.Message;
            }
        }

        private void OnDocChanged()
        {
            Map.Refresh();
            LogList.ItemsSource = null;
            LogList.ItemsSource = doc.Ops.AsEnumerable().Reverse().ToList();
            int unsaved = doc.Ops.Count(o => !o.Saved);
            Title = $"Hallownest Room Editor - {doc.SceneName}" + (unsaved > 0 ? $"  ({unsaved} unsaved)" : "");
            if (Map.Selected != null || Map.Selection.Count > 0)
            {
                // nodes are rebuilt after an edit (clones are new objects): re-find the selection by path
                var prim = Map.Selected != null ? doc.Find(Map.Selected.path) : null;
                Map.Selection = Map.Selection.Select(x => doc.Find(x.path)).Where(x => x != null).Distinct().ToList();
                Map.Selected = prim ?? Map.Selection.LastOrDefault();
                ShowProps(Map.Selected);
            }
        }

        // ---------- object tree (children created when expanded) ----------

        private void BuildTree()
        {
            Tree.Items.Clear();
            foreach (var n in doc.Roots) Tree.Items.Add(MakeItem(n));
        }

        private TreeViewItem MakeItem(Node n)
        {
            var item = new TreeViewItem { Header = Header(n), Tag = n, Foreground = n.IsVisibleInGame ? Brushes.Gainsboro : Brushes.Gray };
            if (n.Children.Count > 0)
            {
                item.Items.Add("…");
                item.Expanded += (_, _) =>
                {
                    if (item.Items.Count == 1 && item.Items[0] is string)
                    {
                        item.Items.Clear();
                        foreach (var c in n.Children) item.Items.Add(MakeItem(c));
                    }
                };
            }
            return item;
        }

        // Tree row: [eye] [lock] name [tags]
        private object Header(Node n)
        {
            var row = new StackPanel { Orientation = Orientation.Horizontal };
            row.Children.Add(Toggle(n, hide: true));
            row.Children.Add(Toggle(n, hide: false));
            row.Children.Add(new TextBlock { Text = Label(n), Foreground = n.IsVisibleInGame ? Brushes.Gainsboro : Brushes.Gray, Margin = new Thickness(4, 0, 0, 0) });
            return row;
        }

        private TextBlock Toggle(Node n, bool hide)
        {
            var set = hide ? Map.HiddenPaths : Map.LockedPaths;
            var t = new TextBlock { Width = 18, TextAlignment = TextAlignment.Center, Cursor = Cursors.Hand, ToolTip = hide ? "Hide / show in the view (H)" : "Lock / unlock against clicks (L)" };
            void Paint()
            {
                bool on = set.Contains(n.path);
                t.Text = hide ? (on ? "◌" : "👁") : (on ? "🔒" : "·");
                t.Foreground = on ? Brushes.Orange : new SolidColorBrush(Color.FromRgb(110, 115, 140));
            }
            Paint();
            t.MouseLeftButtonDown += (_, e) => { ToggleFlag(n, hide); Paint(); e.Handled = true; };
            return t;
        }

        private void ToggleFlag(Node n, bool hide)
        {
            if (n == null) return;
            var set = hide ? Map.HiddenPaths : Map.LockedPaths;
            if (!set.Remove(n.path)) set.Add(n.path);
            SaveViewState();
            UpdateViewButtons();
            if (n == Map.Selected) ShowProps(n);
            Map.InvalidateVisual();
        }

        private void ShowAll_Click(object sender, RoutedEventArgs e)
        {
            Map.HiddenPaths.Clear();
            SaveViewState(); UpdateViewButtons(); BuildTree(); ShowProps(Map.Selected); Map.InvalidateVisual();
        }

        private void UnlockAll_Click(object sender, RoutedEventArgs e)
        {
            Map.LockedPaths.Clear();
            SaveViewState(); UpdateViewButtons(); BuildTree(); ShowProps(Map.Selected); Map.InvalidateVisual();
        }

        private void UpdateViewButtons()
        {
            ShowAllButton.Content = $"Show all hidden ({Map.HiddenPaths.Count})";
            UnlockAllButton.Content = $"Unlock all ({Map.LockedPaths.Count})";
        }

        // Hidden/locked objects are a view setting of this app (not a game edit), remembered per room.
        private static string ViewStateFile(string scene) =>
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "HallownestEditor", $"view-{scene}.json");

        private class ViewState { public List<string> hidden { get; set; } = new(); public List<string> locked { get; set; } = new(); }

        private void LoadViewState()
        {
            Map.HiddenPaths.Clear(); Map.LockedPaths.Clear();
            try
            {
                var f = ViewStateFile(doc.SceneName);
                if (File.Exists(f))
                {
                    var v = System.Text.Json.JsonSerializer.Deserialize<ViewState>(File.ReadAllText(f));
                    foreach (var p in v.hidden) Map.HiddenPaths.Add(p);
                    foreach (var p in v.locked) Map.LockedPaths.Add(p);
                }
            }
            catch { }
            UpdateViewButtons();
        }

        private void SaveViewState()
        {
            if (doc == null) return;
            try
            {
                var f = ViewStateFile(doc.SceneName);
                Directory.CreateDirectory(Path.GetDirectoryName(f));
                File.WriteAllText(f, System.Text.Json.JsonSerializer.Serialize(new ViewState { hidden = Map.HiddenPaths.ToList(), locked = Map.LockedPaths.ToList() }));
            }
            catch { }
        }

        private static string Label(Node n)
        {
            var key = n.tags.Where(t => t is not ("scenery" or "background" or "foreground" or "gameplay-plane" or "inactive")).Take(3);
            string tags = string.Join(", ", key);
            return n.name + (tags.Length > 0 ? $"   [{tags}]" : "") + (n.Deleted ? "   (deleted)" : "");
        }

        private void SelectInTree(Node n)
        {
            if (n == null || syncingSelection) return;
            syncingSelection = true;
            try
            {
                if (SearchList.Visibility == Visibility.Visible) { SearchList.SelectedItem = SearchList.Items.Cast<object>().FirstOrDefault(i => (i as ListBoxItem)?.Tag == n); return; }
                var chain = new List<Node>();
                for (var x = n; x != null; x = x.Parent) chain.Insert(0, x);
                ItemsControl parent = Tree;
                TreeViewItem item = null;
                foreach (var x in chain)
                {
                    item = parent.Items.OfType<TreeViewItem>().FirstOrDefault(i => i.Tag == x);
                    if (item == null) return;
                    if (x != n) { item.IsExpanded = true; item.UpdateLayout(); }
                    parent = item;
                }
                if (item != null) { item.IsSelected = true; item.BringIntoView(); }
            }
            finally { syncingSelection = false; }
        }

        private void Tree_SelectedItemChanged(object sender, RoutedPropertyChangedEventArgs<object> e)
        {
            if (syncingSelection || (Tree.SelectedItem as TreeViewItem)?.Tag is not Node n) return;
            Select(n, focus: true);
        }

        private void Search_TextChanged(object sender, TextChangedEventArgs e)
        {
            string q = SearchBox.Text.Trim();
            if (q.Length == 0 || doc == null) { SearchList.Visibility = Visibility.Collapsed; Tree.Visibility = Visibility.Visible; return; }
            SearchList.Items.Clear();
            foreach (var n in doc.Nodes.Where(n => n.path.Contains(q, StringComparison.OrdinalIgnoreCase) || n.tags.Contains(q)).Take(800))
                SearchList.Items.Add(new ListBoxItem { Content = n.path + (n.tags.Count > 0 ? "   [" + string.Join(", ", n.tags.Take(4)) + "]" : ""), Tag = n, Foreground = Brushes.Gainsboro });
            SearchList.Visibility = Visibility.Visible; Tree.Visibility = Visibility.Collapsed;
        }

        private void SearchList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (syncingSelection || (SearchList.SelectedItem as ListBoxItem)?.Tag is not Node n) return;
            Select(n, focus: true);
        }

        private void Select(Node n, bool focus)
        {
            Map.SetSelection(new[] { n }, n);
            if (focus) Map.FocusOn(n);
        }

        private List<Node> Targets() => Map.Selection.Count > 0 ? Map.SelectionRoots() : Map.Selected != null ? new List<Node> { Map.Selected } : new List<Node>();

        // ---------- layers and tags ----------

        private void BuildLayers()
        {
            LayersPanel.Children.Clear();
            LayersPanel.Children.Add(new TextBlock { Text = "Depth layers (as the game stacks them, far to near).\nUntick to hide; lock to stop clicks picking them (the two background layers start locked).", TextWrapping = TextWrapping.Wrap, Foreground = Brushes.Gray, Margin = new Thickness(0, 0, 0, 8) });
            foreach (var l in Map.Layers)
            {
                var row = new DockPanel { Margin = new Thickness(0, 2, 0, 2) };
                var lockBox = new CheckBox { Content = "lock", IsChecked = l.Locked };
                lockBox.Click += (_, _) => { l.Locked = lockBox.IsChecked == true; Map.InvalidateVisual(); };
                DockPanel.SetDock(lockBox, Dock.Right);
                row.Children.Add(lockBox);
                l.Count = doc.Nodes.Count(n => Map.Layer(n) == l);
                var vis = new CheckBox { Content = l.Label, IsChecked = l.Visible };
                vis.Click += (_, _) => { l.Visible = vis.IsChecked == true; Map.InvalidateVisual(); };
                row.Children.Add(vis);
                LayersPanel.Children.Add(row);
            }
        }

        private void BuildTags()
        {
            TagsPanel.Children.Clear();
            TagsPanel.Children.Add(new TextBlock { Text = "Untick a tag to hide everything that has it.\n(secret-mask is hidden by default so you can see inside secret areas.)", TextWrapping = TextWrapping.Wrap, Foreground = Brushes.Gray, Margin = new Thickness(0, 0, 0, 8) });
            var counts = doc.Nodes.SelectMany(n => n.tags).GroupBy(t => t).OrderBy(g => g.Key);
            foreach (var g in counts)
            {
                string tag = g.Key;
                var box = new CheckBox { Content = $"{tag}  ({g.Count()})", IsChecked = !Map.HiddenTags.Contains(tag) };
                box.Click += (_, _) =>
                {
                    if (box.IsChecked == true) Map.HiddenTags.Remove(tag); else Map.HiddenTags.Add(tag);
                    Map.InvalidateVisual();
                };
                TagsPanel.Children.Add(box);
            }
        }

        private void View_Click(object sender, RoutedEventArgs e)
        {
            Map.ShowImages = ImagesBox.IsChecked == true;
            Map.ShowPerspective = PerspectiveBox.IsChecked == true;
            Map.ShowHitboxes = HitboxBox.IsChecked == true;
            Map.ShowTriggers = TriggerBox.IsChecked == true;
            Map.ShowGrid = GridBox.IsChecked == true;
            if (NeighborBox.IsChecked == true) LoadNeighbors(); else Map.NeighborRooms = new List<Neighbor>();
            Map.InvalidateVisual();
        }

        private void Fit_Click(object sender, RoutedEventArgs e) => Map.FitRoom();

        // ---------- properties ----------

        private void ShowProps(Node n)
        {
            Props.Children.Clear();
            if (n == null)
            {
                Props.Children.Add(new TextBlock { Text = "Click an object in the room or the tree.\nDrag on empty space or Ctrl+drag to select an area\n(left→right: fully inside, right→left: touching; Shift adds).", Foreground = Brushes.Gray, TextWrapping = TextWrapping.Wrap });
                return;
            }
            if (Map.Selection.Count > 1) { ShowMultiProps(); return; }
            void Head(string s) => Props.Children.Add(new TextBlock { Text = s, Style = (Style)FindResource("Head") });
            void Line(string s, Brush b = null) => Props.Children.Add(new TextBox { Text = s, IsReadOnly = true, BorderThickness = new Thickness(0), Background = Brushes.Transparent, Foreground = b ?? Brushes.Gainsboro, TextWrapping = TextWrapping.Wrap });

            Props.Children.Add(new TextBlock { Text = n.name, FontSize = 15, FontWeight = FontWeights.Bold, Foreground = Brushes.White, TextWrapping = TextWrapping.Wrap });
            Line(n.path, Brushes.Gray);
            if (n.Deleted) Line("DELETED (by an edit)", Brushes.OrangeRed);
            else if (!n.IsVisibleInGame) Line("inactive in the game", Brushes.Gray);
            if (n.CloneId != null) Line($"clone @{n.CloneId}", Brushes.LightGreen);
            if (n.ArtHiddenByLayout) Line("Art hidden by layout.json", Brushes.Orange);
            if (Map.IsHidden(n)) Line("hidden in the view" + (Map.HiddenPaths.Contains(n.path) ? "" : " (a parent is hidden)"), Brushes.Orange);
            if (Map.IsLocked(n)) Line("locked against clicks" + (Map.LockedPaths.Contains(n.path) ? "" : " (a parent is locked)"), Brushes.Orange);

            Head("Tags");
            Line(string.Join(", ", n.tags));

            Head("Transform (world)");
            var grid = new Grid();
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(70) });
            grid.ColumnDefinitions.Add(new ColumnDefinition());
            var fields = new Dictionary<string, TextBox>();
            void Field(string key, string label, double value)
            {
                int row = grid.RowDefinitions.Count;
                grid.RowDefinitions.Add(new RowDefinition());
                var t = new TextBlock { Text = label, VerticalAlignment = VerticalAlignment.Center };
                var box = new TextBox { Text = value.ToString("0.###", CultureInfo.InvariantCulture), Margin = new Thickness(2) };
                box.KeyDown += (_, e) => { if (e.Key == Key.Enter) ApplyFields(n, fields); };
                Grid.SetRow(t, row); Grid.SetRow(box, row); Grid.SetColumn(box, 1);
                grid.Children.Add(t); grid.Children.Add(box);
                fields[key] = box;
            }
            Field("x", "X", n.EffPos.X);
            Field("y", "Y", n.EffPos.Y);
            Field("z", "Z (depth)", n.EffZ);
            Field("sx", "Scale X", n.EffSx);
            Field("sy", "Scale Y", n.EffSy);
            Field("rot", "Rotation°", n.EffRot);
            Props.Children.Add(grid);
            var buttons = new WrapPanel();
            var apply = new Button { Content = "Apply (Enter)" }; apply.Click += (_, _) => ApplyFields(n, fields);
            var flip = new Button { Content = "Flip X" }; flip.Click += (_, _) => AddOp(new EditOp { op = "transform", path = n.path, sx = MapView.R(-n.EffSx) });
            var clone = new Button { Content = "Clone (Ctrl+D)" }; clone.Click += (_, _) => CloneSelected();
            var del = new Button { Content = n.Deleted ? "Restore" : "Delete (Del)" }; del.Click += (_, _) => DeleteSelected();
            var revert = new Button { Content = "Undo all edits of this object" }; revert.Click += (_, _) => doc.RemoveOps(doc.Ops.Where(o => o.path == n.path || o.from == n.path || (n.CloneId != null && o.op == "clone" && o.id == n.CloneId)));
            var hideBtn = new Button { Content = Map.HiddenPaths.Contains(n.path) ? "Show in view (H)" : "Hide in view (H)" }; hideBtn.Click += (_, _) => { ToggleFlag(n, true); BuildTree(); SelectInTree(n); };
            var lockBtn = new Button { Content = Map.LockedPaths.Contains(n.path) ? "Unlock (L)" : "Lock (L)" }; lockBtn.Click += (_, _) => { ToggleFlag(n, false); BuildTree(); SelectInTree(n); };
            buttons.Children.Add(apply); buttons.Children.Add(flip); buttons.Children.Add(clone); buttons.Children.Add(del);
            buttons.Children.Add(hideBtn); buttons.Children.Add(lockBtn); buttons.Children.Add(revert);
            Props.Children.Add(buttons);

            if (n.colliders.Count > 0)
            {
                Head($"Hitboxes ({n.colliders.Count})");
                for (int i = 0; i < n.colliders.Count; i++)
                {
                    var c = n.colliders[i];
                    string kind = n.ColliderKind(i);
                    Line($"#{i} {kind.Replace("2D", "")}{(kind != c.kind ? " (converted from box)" : "")}  layer {c.layer}{(c.trigger ? "  trigger" : "")}{(c.enabled ? "" : "  (disabled)")}", Brushes.LightSkyBlue);
                    if (kind == "BoxCollider2D")
                    {
                        int bi = i;
                        var conv = new Button { Content = $"Convert #{i} to polygon (any shape)", HorizontalAlignment = HorizontalAlignment.Left };
                        conv.Click += (_, _) => AddOp(new EditOp
                        {
                            op = "collider", path = n.path, index = bi, shape = "polygon",
                            points = n.ColliderPoints(bi).Select(p => new[] { MapView.R(p.X), MapView.R(p.Y) }).ToArray(),
                        });
                        Props.Children.Add(conv);
                    }
                    var pts = n.ColliderPoints(i);
                    var box = new TextBox
                    {
                        Text = string.Join("\n", pts.Select(p => $"{p.X.ToString("0.##", CultureInfo.InvariantCulture)}, {p.Y.ToString("0.##", CultureInfo.InvariantCulture)}")),
                        AcceptsReturn = true, MaxHeight = 160, VerticalScrollBarVisibility = ScrollBarVisibility.Auto, FontFamily = new FontFamily("Consolas"), Margin = new Thickness(0, 2, 0, 2),
                    };
                    int index = i;
                    var set = new Button { Content = $"Apply hitbox #{i} points", HorizontalAlignment = HorizontalAlignment.Left };
                    set.Click += (_, _) =>
                    {
                        try
                        {
                            var pts2 = box.Text.Split('\n', StringSplitOptions.RemoveEmptyEntries)
                                .Select(l => l.Split(',').Select(v => float.Parse(v.Trim(), CultureInfo.InvariantCulture)).ToArray())
                                .Where(a => a.Length == 2).ToArray();
                            AddOp(new EditOp { op = "collider", path = n.path, index = index, points = pts2 });
                        }
                        catch (Exception ex) { StatusText.Text = "Bad points: " + ex.Message; }
                    };
                    Props.Children.Add(box);
                    Props.Children.Add(set);
                }
            }

            if (n.renderer != null)
            {
                Head("Art");
                var r = n.renderer;
                Line($"{r.kind}  sprite {r.sprite ?? "-"}\nmaterial {r.material}  queue {r.queue}\nsorting {r.sortingLayer} / {r.sortingOrder}  z {DepthLayer.Z(n):0.###}{(r.enabled ? "" : "  (renderer off)")}");
            }
            Head("Game object");
            Line($"Unity layer: {n.layer}");
            if (n.fsms.Count > 0) Line("FSMs: " + string.Join(", ", n.fsms));
            Line("Components: " + string.Join(", ", n.components));
        }

        private void ShowMultiProps()
        {
            var sel = Map.Selection;
            Props.Children.Add(new TextBlock { Text = $"{sel.Count} objects selected", FontSize = 15, FontWeight = FontWeights.Bold, Foreground = Brushes.White });
            Props.Children.Add(new TextBlock { Text = "Ctrl+click adds/removes one · Esc clears · Ctrl+A selects all shown", Foreground = Brushes.Gray, TextWrapping = TextWrapping.Wrap });

            Props.Children.Add(new TextBlock { Text = "Move all by", Style = (Style)FindResource("Head") });
            var row = new StackPanel { Orientation = Orientation.Horizontal };
            var dx = new TextBox { Width = 60, Text = "0", Margin = new Thickness(2) };
            var dy = new TextBox { Width = 60, Text = "0", Margin = new Thickness(2) };
            var go = new Button { Content = "Move" };
            go.Click += (_, _) =>
            {
                if (double.TryParse(dx.Text, NumberStyles.Float, CultureInfo.InvariantCulture, out var x) && double.TryParse(dy.Text, NumberStyles.Float, CultureInfo.InvariantCulture, out var y) && (x != 0 || y != 0))
                    MoveSelectedBy(new Vector(x, y));
            };
            row.Children.Add(new TextBlock { Text = "dx", VerticalAlignment = VerticalAlignment.Center }); row.Children.Add(dx);
            row.Children.Add(new TextBlock { Text = "dy", VerticalAlignment = VerticalAlignment.Center }); row.Children.Add(dy);
            row.Children.Add(go);
            Props.Children.Add(row);

            var buttons = new WrapPanel { Margin = new Thickness(0, 6, 0, 0) };
            void B(string text, Action a) { var b = new Button { Content = text }; b.Click += (_, _) => a(); buttons.Children.Add(b); }
            B("Delete all (Del)", DeleteSelected);
            B("Clone all (Ctrl+D)", CloneSelected);
            B("Hide all (H)", () => ToggleSelected(true));
            B("Lock / unlock all (L)", () => ToggleSelected(false));
            B("Clear selection (Esc)", () => Map.SetSelection(Array.Empty<Node>()));
            Props.Children.Add(buttons);

            Props.Children.Add(new TextBlock { Text = "Selected", Style = (Style)FindResource("Head") });
            var list = new ListBox { MaxHeight = 420, Background = Brushes.Transparent, Foreground = Brushes.Gainsboro, BorderThickness = new Thickness(0) };
            foreach (var x in sel.Take(500)) list.Items.Add(new ListBoxItem { Content = x.path, Tag = x, Foreground = Brushes.Gainsboro });
            list.MouseDoubleClick += (_, _) => { if ((list.SelectedItem as ListBoxItem)?.Tag is Node x) Select(x, focus: true); };
            list.ToolTip = "Double-click to select only that object";
            Props.Children.Add(list);
        }

        private void ApplyFields(Node n, Dictionary<string, TextBox> f)
        {
            float? Val(string k, double cur)
            {
                if (!float.TryParse(f[k].Text, NumberStyles.Float, CultureInfo.InvariantCulture, out var v)) return null;
                return Math.Abs(v - cur) > 1e-4 ? v : null;
            }
            var op = new EditOp
            {
                op = "transform", path = n.path,
                x = Val("x", n.EffPos.X), y = Val("y", n.EffPos.Y), z = Val("z", n.EffZ),
                sx = Val("sx", n.EffSx), sy = Val("sy", n.EffSy), rot = Val("rot", n.EffRot),
            };
            if (op.x == null && op.y == null && op.z == null && op.sx == null && op.sy == null && op.rot == null) return;
            AddOp(op);
        }

        // ---------- edits ----------

        private void AddOp(EditOp op) => AddOps(new List<EditOp> { op }, op.op);

        private void AddOps(List<EditOp> ops, string kind)
        {
            if (doc == null || ops.Count == 0) return;
            doc.AddOps(ops, kind);
            StatusText.Text = ops.Count == 1 ? $"{ops[0].op}: {ops[0].Target}  (not saved yet)" : $"{kind}: {ops.Count} objects  (not saved yet)";
        }

        private void DeleteSelected()
        {
            var targets = Targets();
            if (targets.Count == 0) return;
            bool restore = targets.All(n => n.Deleted);
            var deletes = new List<EditOp>();
            foreach (var n in targets.Select(t => t.path).ToList().Select(p => doc.Find(p)).Where(n => n != null))
            {
                if (restore) doc.RemoveOps(doc.Ops.Where(o => o.op == "delete" && o.path == n.path));
                else if (n.Deleted) continue;
                else if (n.CloneId != null && n.path == "@" + n.CloneId) doc.RemoveOps(doc.Ops.Where(o => (o.op == "clone" && o.id == n.CloneId) || (o.path ?? "").StartsWith("@" + n.CloneId)));
                else deletes.Add(new EditOp { op = "delete", path = n.path });
            }
            AddOps(deletes, "delete");
        }

        private void CloneSelected()
        {
            var targets = Targets();
            if (targets.Count == 0) return;
            var ids = new List<string>();
            var ops = new List<EditOp>();
            foreach (var n in targets)
            {
                string id = doc.NewCloneId(ids);
                ops.Add(new EditOp { op = "clone", from = n.path, id = id, x = MapView.R(n.EffPos.X + 1), y = MapView.R(n.EffPos.Y + 1) });
                ids.Add(id);
            }
            AddOps(ops, "clone");
            Map.SetSelection(ids.Select(id => doc.Find("@" + id)));
        }

        // ---------- copy / paste (also between rooms) ----------

        private static readonly List<(string scene, string path, Point pos)> clipboard = new();
        private static Point clipboardCenter;

        private void CopySelected()
        {
            var targets = Targets();
            if (targets.Count == 0) return;
            clipboard.Clear();
            foreach (var n in targets) clipboard.Add((doc.SceneName, n.path, n.EffPos));
            clipboardCenter = new Point(targets.Average(n => n.EffPos.X), targets.Average(n => n.EffPos.Y));
            StatusText.Text = $"Copied {targets.Count} object(s) from {doc.SceneName} - Ctrl+V pastes at the mouse (in any room).";
        }

        private void Paste()
        {
            if (clipboard.Count == 0 || doc == null) return;
            var at = Map.MouseWorld ?? Map.ViewCenter;
            var ids = new List<string>();
            var ops = new List<EditOp>();
            foreach (var (scene, path, pos) in clipboard)
            {
                if (scene != doc.SceneName && path.StartsWith("@")) { StatusText.Text = "Copies made by edits can only be pasted in their own room."; continue; }
                string id = doc.NewCloneId(ids);
                ids.Add(id);
                var p = pos + (at - clipboardCenter);
                ops.Add(new EditOp { op = "clone", from = path, fromScene = scene == doc.SceneName ? null : scene, id = id, x = MapView.R(p.X), y = MapView.R(p.Y) });
            }
            AddOps(ops, "paste");
            Map.SetSelection(ids.Select(id => doc.Find("@" + id)));
            if (ops.Any(o => o.fromScene != null))
                StatusText.Text = $"Pasted {ops.Count} object(s) from {ops.First(o => o.fromScene != null).fromScene}. After saving, restart the game once: objects from other rooms are loaded when it starts.";
        }

        private void MoveSelectedBy(Vector d, string kind = "move")
        {
            AddOps(Targets().Select(n =>
            {
                var p = n.EffPos + d;
                return new EditOp { op = "transform", path = n.path, x = MapView.R(p.X), y = MapView.R(p.Y) };
            }).ToList(), kind);
        }

        private void ToggleSelected(bool hide)
        {
            var targets = Targets();
            if (targets.Count == 0) return;
            var set = hide ? Map.HiddenPaths : Map.LockedPaths;
            bool allOn = targets.All(t => set.Contains(t.path));
            foreach (var t in targets) { if (allOn) set.Remove(t.path); else set.Add(t.path); }
            SaveViewState(); UpdateViewButtons(); BuildTree();
            if (hide && !allOn) Map.SetSelection(Array.Empty<Node>());
            else ShowProps(Map.Selected);
            Map.InvalidateVisual();
        }

        private void OnKeys(object sender, KeyEventArgs e)
        {
            if (e.OriginalSource is TextBox) return;
            if (Map.IsRotating)
            {
                if (e.Key == Key.Escape) Map.CancelRotation();
                e.Handled = true;
                return;
            }
            bool ctrl = Keyboard.Modifiers.HasFlag(ModifierKeys.Control), shift = Keyboard.Modifiers.HasFlag(ModifierKeys.Shift);
            var n = Map.Selected;
            if (ctrl && (e.Key == Key.Y || (shift && e.Key == Key.Z))) { doc?.Redo(); e.Handled = true; }
            else if (ctrl && e.Key == Key.Z) { doc?.Undo(); e.Handled = true; }
            else if (ctrl && e.Key == Key.S) { Save_Click(null, null); e.Handled = true; }
            else if (ctrl && e.Key == Key.D) { CloneSelected(); e.Handled = true; }
            else if (ctrl && e.Key == Key.C) { CopySelected(); e.Handled = true; }
            else if (ctrl && e.Key == Key.V) { Paste(); e.Handled = true; }
            else if (e.Key == Key.Delete) { DeleteSelected(); e.Handled = true; }
            else if (!ctrl && e.Key == Key.H && n != null) { ToggleSelected(hide: true); e.Handled = true; }
            else if (!ctrl && e.Key == Key.L && n != null) { ToggleSelected(hide: false); e.Handled = true; }
            else if (ctrl && e.Key == Key.A && doc != null) { Map.SetSelection(doc.Nodes.Where(x => Map.Shown(x) && !Map.IsLocked(x) && (x.renderer?.image != null || x.colliders.Count > 0))); e.Handled = true; }
            else if (e.Key == Key.Escape) { SetTool(MapView.Tool.Select); Map.SetSelection(Array.Empty<Node>()); e.Handled = true; }
            else if (!ctrl && e.Key == Key.C) { SetTool(Map.Mode == MapView.Tool.Carve ? MapView.Tool.Select : MapView.Tool.Carve); e.Handled = true; }
            else if (!ctrl && e.Key == Key.T) { SetTool(Map.Mode == MapView.Tool.Gate ? MapView.Tool.Select : MapView.Tool.Gate); e.Handled = true; }
            else if (!ctrl && e.Key == Key.S && n != null) { SplitAtHover(); e.Handled = true; }
            else if (n != null && e.Key is Key.Left or Key.Right or Key.Up or Key.Down)
            {
                double s = shift ? 1 : 0.1;
                MoveSelectedBy(e.Key switch { Key.Left => new Vector(-s, 0), Key.Right => new Vector(s, 0), Key.Up => new Vector(0, s), _ => new Vector(0, -s) }, "nudge");
                e.Handled = true;
            }
        }

        // ---------- tools: carve, transition, split ----------

        private void Tool_Click(object sender, RoutedEventArgs e) =>
            SetTool(sender == CarveTool ? MapView.Tool.Carve : sender == GateTool ? MapView.Tool.Gate : MapView.Tool.Select);

        private void SetTool(MapView.Tool t)
        {
            Map.CancelRotation();
            Map.Mode = t;
            SelectTool.IsChecked = t == MapView.Tool.Select;
            CarveTool.IsChecked = t == MapView.Tool.Carve;
            GateTool.IsChecked = t == MapView.Tool.Gate;
            Map.Cursor = t == MapView.Tool.Select ? null : Cursors.Cross;
            Map.ToolTip = null;
            Map.InvalidateVisual();
            StatusText.Text = t switch
            {
                MapView.Tool.Carve => "Carve: drag a rectangle through the rock (snaps to whole tiles). Esc to stop.",
                MapView.Tool.Gate => "Transition: drag a rectangle where the Knight should leave the room. Esc to stop.",
                _ => "",
            };
        }

        private void OnRectDrawn(MapView.Tool tool, Rect r)
        {
            if (tool == MapView.Tool.Carve)
                AddOp(new EditOp { op = "carve", x0 = (float)r.Left, y0 = (float)r.Top, x1 = (float)r.Right, y1 = (float)r.Bottom });
            else if (tool == MapView.Tool.Gate)
                ShowGateDialog(r);
        }

        private void SplitAtHover()
        {
            var n = Map.Selected;
            if (n == null || Map.HoverVertex() is not (int i, int k)) { StatusText.Text = "Split: hold the mouse over a point of the selected object's line hitbox and press S."; return; }
            if (n.ColliderKind(i) != "EdgeCollider2D") { StatusText.Text = "Only line hitboxes can be split (this one is a " + n.ColliderKind(i).Replace("Collider2D", "").ToLower() + ")."; return; }
            if (k == 0 || k == n.ColliderPoints(i).Length - 1) { StatusText.Text = "That's an end point - pick a point in the middle of the line."; return; }
            AddOp(new EditOp { op = "split", path = n.path, index = i, at = k });
        }

        // New transition: name, where it leads, and optionally the matching gate in that room.
        private void ShowGateDialog(Rect r)
        {
            var size = doc.Scene.sceneSize ?? new float[] { 0, 0 };
            double cx = r.X + r.Width / 2, cy = r.Y + r.Height / 2;
            var dist = new (string side, double d)[] { ("left", cx), ("right", size[0] - cx), ("bot", cy), ("top", size[1] - cy) };
            string side = dist.OrderBy(d => d.d).First().side;
            string NextName(IEnumerable<string> taken, string s) { int k = 1; while (taken.Contains(s + k)) k++; return s + k; }
            var takenHere = doc.Nodes.Where(x => x.gate != null).Select(x => x.name).ToList();
            var nb = Map.NeighborRooms.FirstOrDefault(x => x.Bounds.IntersectsWith(r) || x.Bounds.Contains(new Point(cx, cy)));
            string opposite = side switch { "left" => "right", "right" => "left", "top" => "bot", _ => "top" };

            var win = new Window { Title = "New transition", Width = 470, SizeToContent = SizeToContent.Height, Owner = this, WindowStartupLocation = WindowStartupLocation.CenterOwner, Background = new SolidColorBrush(Color.FromRgb(35, 38, 58)), ResizeMode = ResizeMode.NoResize };
            var panel = new StackPanel { Margin = new Thickness(12) };
            TextBlock L(string t) => new() { Text = t, Foreground = Brushes.Gainsboro, Margin = new Thickness(0, 8, 0, 2) };
            var name = new TextBox { Text = NextName(takenHere, side) };
            var target = new ComboBox { IsEditable = true, ItemsSource = Paths.ExportedScenes.Where(s => s != doc.SceneName).ToList(), Text = nb?.Scene ?? "" };
            var entry = new ComboBox { IsEditable = true };
            var pair = new CheckBox { Foreground = Brushes.Gainsboro, IsChecked = true, Margin = new Thickness(0, 10, 0, 0) };
            void RefreshTarget()
            {
                var data = Neighbors.Load(target.Text);
                var gates = data?.objects.Where(o => o.gate != null).Select(o => o.name).ToList() ?? new List<string>();
                string fresh = NextName(gates, opposite);
                entry.ItemsSource = new[] { fresh }.Concat(gates).ToList();
                entry.Text = fresh;
                var nbr = Map.NeighborRooms.FirstOrDefault(x => x.Scene == target.Text);
                pair.IsEnabled = nbr != null;
                pair.Content = nbr != null
                    ? $"Also create '{fresh}' in {target.Text} at the matching spot, leading back here\n(placed using the room shown next to this one; you can move it there)"
                    : "Also create the arrival gate (only for a room shown next to this one)";
                if (nbr == null) pair.IsChecked = false;
            }
            target.SelectionChanged += (_, _) => Dispatcher.BeginInvoke(new Action(RefreshTarget));
            target.LostFocus += (_, _) => RefreshTarget();
            RefreshTarget();
            panel.Children.Add(new TextBlock { Text = $"Rectangle {r.Left:0.#}, {r.Top:0.#}  to  {r.Right:0.#}, {r.Bottom:0.#}", Foreground = Brushes.Gray });
            panel.Children.Add(L("Name in this room (its side - left / right / top / bot - sets how the Knight arrives here):")); panel.Children.Add(name);
            panel.Children.Add(L("Leads to room:")); panel.Children.Add(target);
            panel.Children.Add(L("Arrives at gate there:")); panel.Children.Add(entry);
            panel.Children.Add(pair);
            var ok = new Button { Content = "Create", IsDefault = true, HorizontalAlignment = HorizontalAlignment.Right, Margin = new Thickness(0, 12, 0, 0) };
            ok.Click += (_, _) => win.DialogResult = true;
            panel.Children.Add(ok);
            win.Content = panel;
            if (win.ShowDialog() != true) return;

            string id = "g1";
            for (int k = 1; doc.Ops.Any(o => o.id == "g" + k); k++) id = "g" + (k + 1);
            AddOp(new EditOp { op = "gate", id = id, name = name.Text.Trim(), x0 = (float)r.Left, y0 = (float)r.Top, x1 = (float)r.Right, y1 = (float)r.Bottom, target = target.Text.Trim(), entry = entry.Text.Trim() });

            var there = Map.NeighborRooms.FirstOrDefault(x => x.Scene == target.Text.Trim());
            if (pair.IsChecked == true && there != null)
            {
                var o = there.Offset;
                var back = new EditOp
                {
                    op = "gate", name = entry.Text.Trim(), target = doc.SceneName, entry = name.Text.Trim(),
                    x0 = (float)(r.Left - o.X), y0 = (float)(r.Top - o.Y), x1 = (float)(r.Right - o.X), y1 = (float)(r.Bottom - o.Y),
                };
                Document.AddOpToRoom(there.Scene, back);
                StatusText.Text = $"Transition {name.Text} → {there.Scene}:{entry.Text} added (unsaved here); the arrival gate was saved into {there.Scene}'s edits - double-click {there.Scene} to adjust it.";
            }
        }

        // ---------- connected rooms ----------

        private async void LoadNeighbors()
        {
            if (doc == null || NeighborBox.IsChecked != true) { Map.NeighborRooms = new List<Neighbor>(); return; }
            var list = Neighbors.Find(doc);
            Map.NeighborRooms = list;
            Map.InvalidateVisual();
            foreach (var nb in list)
            {
                try { nb.Image = await Neighbors.FlatImage(nb.Scene); }
                catch { }
                Map.InvalidateVisual();
            }
        }

        // New positions without reloading the rooms' pictures.
        private void RefreshNeighborPositions()
        {
            if (doc == null) return;
            var old = Map.NeighborRooms.ToDictionary(n => n.Scene, n => n.Image);
            var list = Neighbors.Find(doc);
            foreach (var nb in list) if (old.TryGetValue(nb.Scene, out var img)) nb.Image = img;
            Map.NeighborRooms = list;
            Map.InvalidateVisual();
            if (list.Any(n => n.Image == null)) LoadNeighbors();
        }

        private void ResetMap_Click(object sender, RoutedEventArgs e)
        {
            if (MapLayout.PinCount == 0) { StatusText.Text = "No rooms were moved by hand."; return; }
            if (MessageBox.Show($"Forget the positions of the {MapLayout.PinCount} room(s) you placed by hand?", "Reset map positions", MessageBoxButton.YesNo) != MessageBoxResult.Yes) return;
            MapLayout.ResetPins();
            RefreshNeighborPositions();
            StatusText.Text = "Map positions back to the automatic layout.";
        }

        private bool ConfirmLeave()
        {
            if (doc == null || !doc.Ops.Any(o => !o.Saved)) return true;
            var r = MessageBox.Show($"Save the edits of {doc.SceneName} before switching rooms?", "Switch room", MessageBoxButton.YesNoCancel);
            if (r == MessageBoxResult.Cancel) return false;
            if (r == MessageBoxResult.Yes) doc.Save();
            return true;
        }

        private void Undo_Click(object sender, RoutedEventArgs e) => doc?.Undo();
        private void Redo_Click(object sender, RoutedEventArgs e) => doc?.Redo();

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (doc == null) return;
            try
            {
                doc.Save();
                StatusText.Text = $"Saved {doc.Ops.Count} edits for {doc.SceneName} - the game applies them when you enter the room (live with the dev bridge on).";
            }
            catch (Exception ex) { StatusText.Text = "Save failed: " + ex.Message; }
        }

        private void Discard_Click(object sender, RoutedEventArgs e)
        {
            if (doc == null) return;
            doc.LoadOps();
            doc.Rebuild();
            StatusText.Text = "Unsaved edits discarded.";
        }

        private void Reset_Click(object sender, RoutedEventArgs e)
        {
            if (doc == null) return;
            if (MessageBox.Show($"Remove ALL edits for {doc.SceneName} (also the saved ones), so the room is exactly as the game builds it?",
                    "Reset room to game", MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes) return;
            doc.ClearOps();
            doc.Save();
            StatusText.Text = "Room reset: all edits removed (saved).";
        }

        private void RemoveOps_Click(object sender, RoutedEventArgs e)
        {
            if (doc == null) return;
            doc.RemoveOps(LogList.SelectedItems.Cast<EditOp>());
        }

        private void LogList_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (LogList.SelectedItem is EditOp op)
            {
                var n = doc.Find(op.op == "clone" ? "@" + op.id : op.path);
                if (n != null) { Select(n, focus: true); SelectInTree(n); }
            }
        }

        // Asks the running game (dev bridge on) to export the room again, then reloads it.
        private async void Reexport_Click(object sender, RoutedEventArgs e)
        {
            if (doc == null) return;
            string ready = Path.Combine(Paths.Bridge, "ready.json");
            if (!File.Exists(ready) || Process.GetProcessesByName("hollow_knight").Length == 0)
            {
                MessageBox.Show("The game needs to be running with the HelloHallownest dev bridge on (Mods > HelloHallownest > Dev bridge),\nwith the Knight in the room you want to export.", "Re-export from game");
                return;
            }
            string id = DateTime.Now.Ticks.ToString();
            string tmp = Path.Combine(Paths.Bridge, $"cmd-{id}.tmp");
            File.WriteAllText(tmp, "export\n");
            File.Move(tmp, Path.Combine(Paths.Bridge, $"cmd-{id}.txt"));
            string outFile = Path.Combine(Paths.Bridge, $"out-{id}.json");
            StatusText.Text = "Exporting from the game (about a minute for a big room)...";
            for (int i = 0; i < 600 && !File.Exists(outFile); i++) await Task.Delay(500);
            if (!File.Exists(outFile)) { StatusText.Text = "No answer from the game (is the dev bridge on?)."; return; }
            string result = File.ReadAllText(outFile);
            File.Delete(outFile);
            StatusText.Text = "Export done: " + result.Replace("\n", " ").Substring(0, Math.Min(200, result.Length));
            var scenes = Paths.ExportedScenes.ToList();
            string current = doc.SceneName;
            SceneBox.ItemsSource = scenes;
            SceneBox.SelectedItem = null;
            SceneBox.SelectedItem = scenes.Contains(current) ? current : scenes.FirstOrDefault();
        }
    }
}
