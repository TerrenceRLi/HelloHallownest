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
            // hidden panels aren't updated on every selection (the user's lag report, 2026-12-07): they catch up when shown
            Map.SelectionChanged += n => { if (RightPanelButton.IsChecked == true) ShowProps(n); if (LeftPanelButton.IsChecked == true) SelectInTree(n); };
            Map.CursorMoved += p => CursorText.Text = $"x {p.X:0.00}   y {p.Y:0.00}   zoom {Map.Zoom:0.#} px/unit";
            Map.OpsRequested += AddOps;
            Map.Hint += h => StatusText.Text = h;
            Map.RectDrawn += OnRectDrawn;
            Map.FeatureOpened += EditFeature;
            Map.GateOpened += EditGateTarget;
            Map.ObjectOpened += OpenInLibrary;
            ApplyPanels();
            if (Paths.EditsOverride == null && !File.Exists(Paths.OriginalRoomsFlag) && !File.Exists(Path.Combine(Path.GetDirectoryName(Paths.OriginalRoomsFlag), "original-rooms.off")))
                Paths.OriginalRooms = true;   // the user (2026-12-07): start with the original rooms
            OriginalRoomsButton.IsChecked = Paths.OriginalRooms;
            WatchMapFiles();
            Map.FeatureChanged += (f, r) =>
            {
                if (doc == null || !doc.Ops.Contains(f)) return;
                var moved = CopyOp(f);
                if (f.op == "solid" && f.points != null)
                {
                    // a rock shape: its points move/stretch with its box
                    var from = Document.OpRect(f);
                    double sx = from.Width > 1e-9 ? r.Width / from.Width : 1, sy = from.Height > 1e-9 ? r.Height / from.Height : 1;
                    RockShapes.SetOutline(moved, RockShapes.Outline(f).Select(p => new Point(r.Left + (p.X - from.Left) * sx, r.Top + (p.Y - from.Top) * sy)).ToList());
                }
                else { moved.x0 = MapView.R(r.Left); moved.y0 = MapView.R(r.Top); moved.x1 = MapView.R(r.Right); moved.y1 = MapView.R(r.Bottom); }
                doc.ReplaceOp(f, moved);
                Map.SelectedFeature = moved;
                StatusText.Text = Document.Summary(moved) + "  (not saved yet · Ctrl+Z to undo)";
            };
            Map.RockShapeChanged += (f, pts) =>
            {
                if (doc == null || !doc.Ops.Contains(f)) return;
                var shaped = CopyOp(f);
                RockShapes.SetOutline(shaped, pts);
                doc.ReplaceOp(f, shaped);
                Map.SelectedFeature = shaped;
                StatusText.Text = Document.Summary(shaped) + "  (not saved yet · Ctrl+Z to undo)";
            };
            Map.FeatureSelected += f => StatusText.Text = $"{MapView.FeatureLabel(f)} selected · drag the white handles to resize, the outline to move (Shift: half units) · arrows nudge · Del removes · double-click for settings";
            Map.NeighborOpened += s => { if (ConfirmLeave()) SceneBox.SelectedItem = s; };
            Map.RoomMoved += (scene, by) =>
            {
                var before = MapLayout.PinsSnapshot();
                MapLayout.MoveRoom(scene, doc?.SceneName, by);
                var after = MapLayout.PinsSnapshot();
                // undo/redo like any other action of this room
                doc?.PushAction(() => { MapLayout.RestorePins(before); RefreshNeighborPositions(); StatusText.Text = $"Undone: moved {scene} on the map"; },
                                () => { MapLayout.RestorePins(after); RefreshNeighborPositions(); StatusText.Text = $"Redone: moved {scene} on the map"; });
                RefreshNeighborPositions();
                StatusText.Text = $"Moved {scene} on the map by ({by.X:0.##}, {by.Y:0.##}). {MapLayout.PinCount} room(s) placed by hand - 'Reset map positions' forgets them.";
            };
            PreviewKeyDown += OnKeys;
            World.Hint += h => StatusText.Text = h;
            World.Changed += label => { StatusText.Text = label + "  (saved)"; World.Refresh(); };
            World.RoomOpened += s => LeaveWorld(s);
            World.RoomDrawn += NewRoomDrawn;
            World.GateEdit += (scene, g) =>
            {
                if (AskDestination(this, $"{scene}: transition {g.name}", $"{g.name} in {scene} now leads to {g.target} : {g.entry}", scene, g.target, g.entry) is (string t, string en))
                    StatusText.Text = WorldEdits.SetOne(scene, g, t, en) + "  (saved)";
                World.Refresh();
            };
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
                FillStyleBox();
                Dispatcher.BeginInvoke(new Action(Map.FitRoom), System.Windows.Threading.DispatcherPriority.Loaded);
                StatusText.Text = $"{scene}: {doc.Nodes.Count} objects, exported {doc.Scene.exportedAt}";
                ShowProps(null);
                if (!startedInWorld) { startedInWorld = true; Dispatcher.BeginInvoke(new Action(EnterWorld), System.Windows.Threading.DispatcherPriority.ApplicationIdle); }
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
                l.Count = l.IsRock ? doc.Features.Count(f => f.op == "solid") : doc.Nodes.Count(n => Map.Layer(n) == l);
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
            if (Map.SelectedFeature != null && !Map.FeatureShown(Map.SelectedFeature)) Map.SelectedFeature = null;   // hidden with the hitboxes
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
            // opacity: live preview while dragging, one edit when released
            var opRow = new DockPanel { Margin = new Thickness(0, 4, 0, 2) };
            var opLabel = new TextBlock { Text = $"Opacity {Math.Round(n.EffAlpha * 100)}%", Width = 90, VerticalAlignment = VerticalAlignment.Center };
            var slider = new Slider { Minimum = 0, Maximum = 100, Value = Math.Round(n.EffAlpha * 100), SmallChange = 1, LargeChange = 10, IsSnapToTickEnabled = true, TickFrequency = 1,
                                      ToolTip = "Opacity of this object (and what's under it) - e.g. to tone down scenery lights" };
            DockPanel.SetDock(opLabel, Dock.Left);
            opRow.Children.Add(opLabel); opRow.Children.Add(slider);
            Props.Children.Add(opRow);
            double startAlpha = n.EffAlpha;
            slider.ValueChanged += (_, _) =>
            {
                opLabel.Text = $"Opacity {slider.Value:0}%";
                foreach (var m in doc.Subtree(n)) m.EffAlpha = slider.Value / 100.0;
                Map.InvalidateVisual();
            };
            void CommitAlpha()
            {
                float a = (float)Math.Round(slider.Value / 100.0, 2);
                if (Math.Abs(a - startAlpha) < 0.005) return;
                startAlpha = a;
                AddOp(new EditOp { op = "transform", path = n.path, alpha = a });
            }
            slider.PreviewMouseLeftButtonUp += (_, _) => Dispatcher.BeginInvoke(new Action(CommitAlpha));
            slider.KeyUp += (_, _) => CommitAlpha();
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
                StatusText.Text = $"Pasted {ops.Count} object(s) from {ops.First(o => o.fromScene != null).fromScene}. After saving, the game loads them from that room on the next room entry (no restart needed).";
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
            bool ctl = Keyboard.Modifiers.HasFlag(ModifierKeys.Control), shf = Keyboard.Modifiers.HasFlag(ModifierKeys.Shift);
            if (InWorld)
            {
                if (ctl && (e.Key == Key.Y || (shf && e.Key == Key.Z))) Redo_Click(null, null);
                else if (ctl && e.Key == Key.Z) Undo_Click(null, null);
                else if (e.Key == Key.Escape) { World.CancelDrag(); if (DrawRoomTool.IsChecked == true) { DrawRoomTool.IsChecked = false; DrawRoomTool_Click(null, null); } }
                else if (e.Key == Key.F) World.Fit();
                else if (e.Key == Key.N) { DrawRoomTool.IsChecked = DrawRoomTool.IsChecked != true; DrawRoomTool_Click(null, null); }
                else if (e.Key == Key.W) LeaveWorld(null);
                else return;
                e.Handled = true;
                return;
            }
            if (e.Key == Key.W && !ctl && Keyboard.Modifiers == ModifierKeys.None) { EnterWorld(); e.Handled = true; return; }
            if (Map.IsScaling)
            {
                if (e.Key == Key.Escape) Map.CancelScale();
                e.Handled = true;
                return;
            }
            if (Map.IsRotating)
            {
                if (e.Key == Key.Escape) Map.CancelRotation();
                e.Handled = true;
                return;
            }
            bool ctrl = Keyboard.Modifiers.HasFlag(ModifierKeys.Control), shift = Keyboard.Modifiers.HasFlag(ModifierKeys.Shift);
            // a focused, closed dropdown (Room, Style) would step its selection on Left/Right: never let it
            if (e.Key is Key.Left or Key.Right && Keyboard.FocusedElement is FrameworkElement fe
                && (fe as ComboBox ?? fe.TemplatedParent as ComboBox ?? ItemsControl.ItemsControlFromItemContainer(fe) as ComboBox) is ComboBox cbx && !cbx.IsDropDownOpen)
            {
                if (e.Key == Key.Left && (DateTime.Now - lastLeft).TotalMilliseconds < 400) { lastLeft = DateTime.MinValue; BackToLibrary(); }
                else if (e.Key == Key.Left) lastLeft = DateTime.Now;
                e.Handled = true; return;
            }
            if (e.Key == Key.Left && !ctrl && !(Keyboard.FocusedElement is TextBox))
            {
                if ((DateTime.Now - lastLeft).TotalMilliseconds < 400) { lastLeft = DateTime.MinValue; BackToLibrary(); e.Handled = true; return; }
                lastLeft = DateTime.Now;
            }
            if (Map.PickOnly && Map.Mode == MapView.Tool.Select && e.Key is Key.Left or Key.Right or Key.Up or Key.Down) { e.Handled = true; return; }   // selector: never moves
            var n = Map.Selected;
            var item = Map.SelectedFeature != null && doc != null && doc.Ops.Contains(Map.SelectedFeature) ? Map.SelectedFeature : null;
            if (item != null && e.Key == Key.Delete) { doc.RemoveOps(new[] { item }); Map.SelectedFeature = null; StatusText.Text = "Item removed (Ctrl+Z to undo)."; e.Handled = true; return; }
            if (item != null && e.Key is Key.Left or Key.Right or Key.Up or Key.Down && !ctrl)
            {
                float s = shift ? 1f : 0.1f;
                float dx = e.Key == Key.Left ? -s : e.Key == Key.Right ? s : 0, dy = e.Key == Key.Down ? -s : e.Key == Key.Up ? s : 0;
                var moved = CopyOp(item);
                moved.x0 = MapView.R((item.x0 ?? 0) + dx); moved.x1 = MapView.R((item.x1 ?? 0) + dx); moved.y0 = MapView.R((item.y0 ?? 0) + dy); moved.y1 = MapView.R((item.y1 ?? 0) + dy);
                doc.ReplaceOp(item, moved);
                Map.SelectedFeature = moved;
                e.Handled = true; return;
            }
            if (item != null && e.Key == Key.Escape) { Map.SelectedFeature = null; Map.InvalidateVisual(); }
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
            else if (!ctrl && e.Key == Key.R) { SetTool(Map.Mode == MapView.Tool.Rock ? MapView.Tool.Select : MapView.Tool.Rock); e.Handled = true; }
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
            SetTool(sender == CarveTool ? MapView.Tool.Carve : sender == GateTool ? MapView.Tool.Gate : sender == ShadeTool ? MapView.Tool.Shade
                  : sender == CameraTool ? MapView.Tool.Camera : sender == BreakableTool ? MapView.Tool.Breakable
                  : sender == DarknessTool ? MapView.Tool.Darkness : sender == RockTool ? MapView.Tool.Rock : MapView.Tool.Select);

        private void SetTool(MapView.Tool t)
        {
            Map.CancelRotation();
            Map.Mode = t;
            SelectTool.IsChecked = t == MapView.Tool.Select;
            CarveTool.IsChecked = t == MapView.Tool.Carve;
            GateTool.IsChecked = t == MapView.Tool.Gate;
            ShadeTool.IsChecked = t == MapView.Tool.Shade;
            CameraTool.IsChecked = t == MapView.Tool.Camera;
            BreakableTool.IsChecked = t == MapView.Tool.Breakable;
            DarknessTool.IsChecked = t == MapView.Tool.Darkness;
            RockTool.IsChecked = t == MapView.Tool.Rock;
            Map.Cursor = t == MapView.Tool.Select ? null : Cursors.Cross;
            Map.ToolTip = null;
            Map.InvalidateVisual();
            StatusText.Text = t switch
            {
                MapView.Tool.Carve => "Carve: drag a rectangle through the rock (snaps to whole tiles). Esc to stop.",
                MapView.Tool.Gate => "Transition: drag a rectangle where the Knight should leave the room. Esc to stop.",
                MapView.Tool.Shade => "Shade: drag a rectangle to hide until the Knight is inside. Same name = one shade. Esc to stop.",
                MapView.Tool.Camera => "Camera limit: drag the area the view must stay inside while the Knight is in it. Esc to stop.",
                MapView.Tool.Rock => "Rock: drag over whole tiles like Carve - touching rock joins into one shape (Alt: separate). Select a rock's outline to drag its yellow points (double-click an edge: add, right-click: remove). Esc to stop.",
                MapView.Tool.Darkness => "Darkness: drag the area where the lantern darkness changes (level -1 to 2). Esc to stop.",
                MapView.Tool.Breakable => "Breakable: drag the rectangle the wall's or floor's hitbox should fill. Esc to stop.",
                _ => "",
            };
        }

        // Rock tool: whole tiles. Drawn over or next to rock on the tile grid, it becomes one shape with it
        // (Alt: a separate block). Rocks whose points were moved off the grid stay separate.
        private void DrawRock(Rect r, bool separate)
        {
            if (r.Width < 1 || r.Height < 1) { StatusText.Text = "Rock: drag at least one whole tile."; return; }
            var (joined, outline) = separate ? (new List<EditOp>(), null) : RockShapes.MergeDrawn(doc.Features.Where(f => f.op == "solid"), r);
            if (outline == null)
            {
                AddOp(new EditOp { op = "solid", id = doc.NewFeatureId("r"), x0 = (float)r.Left, y0 = (float)r.Top, x1 = (float)r.Right, y1 = (float)r.Bottom });
                return;
            }
            var merged = new EditOp { op = "solid", id = joined.Select(j => j.id).FirstOrDefault(id => id != null) ?? doc.NewFeatureId("r") };
            RockShapes.SetOutline(merged, outline);
            doc.ReplaceOps(joined, merged);
            Map.SelectedFeature = merged;
            StatusText.Text = $"Rock joined with {joined.Count} rock(s): one shape of {outline.Length} points (Alt while drawing: keep it separate). Ctrl+Z undoes it.";
        }

        private void OnRectDrawn(MapView.Tool tool, Rect r)
        {
            if (tool == MapView.Tool.Carve)
                AddOp(new EditOp { op = "carve", x0 = (float)r.Left, y0 = (float)r.Top, x1 = (float)r.Right, y1 = (float)r.Bottom });
            else if (tool == MapView.Tool.Gate)
                ShowGateDialog(r);
            else if (tool == MapView.Tool.Rock) DrawRock(r, separate: Keyboard.Modifiers.HasFlag(ModifierKeys.Alt));
            else if (tool is MapView.Tool.Shade or MapView.Tool.Camera or MapView.Tool.Breakable or MapView.Tool.Darkness)
            {
                string op = tool switch { MapView.Tool.Shade => "shade", MapView.Tool.Camera => "camera", MapView.Tool.Darkness => "darkness", _ => "breakable" };
                var shades = doc.Features.Where(f => f.op == "shade").Select(f => f.group).Distinct().ToList();
                var fresh = new EditOp
                {
                    op = op, id = doc.NewFeatureId(op switch { "shade" => "s", "camera" => "cam", "darkness" => "d", _ => "b" }),
                    level = op == "darkness" ? 1 : null,
                    x0 = (float)r.Left, y0 = (float)r.Top, x1 = (float)r.Right, y1 = (float)r.Bottom,
                    group = op == "shade" ? (shades.FirstOrDefault() ?? "tunnel") : null,
                    soft = op == "shade" ? 1.2f : null, z = op == "shade" ? -2f : null,
                    kind = op == "breakable" ? "wall" : null, sides = op == "breakable" ? "double" : null, facing = op == "breakable" ? "right" : null,
                };
                if (FeatureDialog(fresh, isNew: true) is EditOp made) AddOp(made);
            }
        }

        // ---------- shades, camera limits, breakables ----------

        private static EditOp CopyOp(EditOp f)
        {
            var copy = new EditOp();
            foreach (var p in typeof(EditOp).GetProperties().Where(p => p.CanWrite)) p.SetValue(copy, p.GetValue(f));
            return copy;
        }

        private void EditFeature(EditOp f)
        {
            if (doc == null || !doc.Ops.Contains(f)) return;
            var copy = CopyOp(f);
            var result = FeatureDialog(copy, isNew: false);
            if (result == null) return;
            if (result.op == "delete-feature") { doc.RemoveOps(new[] { f }); StatusText.Text = "Removed (Ctrl+Z to undo)."; return; }
            doc.ReplaceOp(f, result);
            Map.SelectedFeature = result;
            StatusText.Text = Document.Summary(result) + "  (not saved yet)";
        }

        // Settings of a shade / camera limit / breakable. Returns the edited op, null for Cancel, or an op
        // named "delete-feature" for Delete.
        private EditOp FeatureDialog(EditOp f, bool isNew)
        {
            string title = f.op switch { "shade" => "Shade", "camera" => "Camera limit", "darkness" => "Darkness area", "solid" => "Rock", _ => "Breakable wall / floor" };
            var win = new Window { Title = (isNew ? "New " : "Edit ") + title.ToLower(), Width = 480, SizeToContent = SizeToContent.Height, Owner = this, WindowStartupLocation = WindowStartupLocation.CenterOwner, Background = new SolidColorBrush(Color.FromRgb(35, 38, 58)), ResizeMode = ResizeMode.NoResize };
            var panel = new StackPanel { Margin = new Thickness(12) };
            TextBlock L(string t) => new() { Text = t, Foreground = Brushes.Gainsboro, Margin = new Thickness(0, 8, 0, 2), TextWrapping = TextWrapping.Wrap };
            TextBlock Note(string t) => new() { Text = t, Foreground = Brushes.Gray, Margin = new Thickness(0, 2, 0, 0), TextWrapping = TextWrapping.Wrap };
            string N(float? v) => v?.ToString("0.##", CultureInfo.InvariantCulture) ?? "";
            float? P(TextBox t) => float.TryParse(t.Text.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out var v) ? v : null;

            panel.Children.Add(L("Rectangle (left, bottom, right, top):"));
            var row = new StackPanel { Orientation = Orientation.Horizontal };
            var bx = new[] { f.x0, f.y0, f.x1, f.y1 }.Select(v => new TextBox { Text = N(v), Width = 70, Margin = new Thickness(0, 0, 6, 0) }).ToArray();
            foreach (var b in bx) row.Children.Add(b);
            panel.Children.Add(row);

            var shadeNames = doc.Features.Where(x => x.op == "shade").Select(x => x.group).Where(g => !string.IsNullOrEmpty(g)).Distinct().ToList();
            ComboBox group = null, level = null, kind = null, facing = null, sides = null;
            TextBox soft = null, softTop = null, depth = null;
            CheckBox outside = null, follow = null, lockX = null, lockY = null;
            if (f.op == "shade" && Document.IsBuiltinGroup(f.group))
            {
                panel.Children.Add(Note($"Built-in '{f.group}': its shading and art stay as made; the rectangle is where the Knight must be for it to open."));
                group = new ComboBox { IsEditable = false, ItemsSource = new[] { f.group }, SelectedIndex = 0 };
                outside = new CheckBox { Content = "Dark outside while inside (the rest of the room fades to black)", IsChecked = f.outside ?? true, Foreground = Brushes.Gainsboro, Margin = new Thickness(0, 10, 0, 0) };
                panel.Children.Add(outside);
                panel.Children.Add(Note("Off: the room stays visible around it, but the square edges where the rock is cut open show."));
                panel.Children.Add(L("Darkness inside:"));
                var levels = new[] { "unchanged", "-1 (brighter)", "0 (normal)", "1 (dark)", "2 (darkest, like Deepnest)" };
                level = new ComboBox { ItemsSource = levels, SelectedIndex = f.level is int lv ? Math.Clamp(lv + 2, 1, 4) : 0 }; panel.Children.Add(level);
            }
            else if (f.op == "shade")
            {
                panel.Children.Add(L("Shade name (rectangles with the same name are one shade; it opens when the Knight is in any of them):"));
                group = new ComboBox { IsEditable = true, ItemsSource = shadeNames, Text = f.group ?? "tunnel" }; panel.Children.Add(group);
                panel.Children.Add(L("Soft edge (units) - sides and bottom / top:"));
                var r2 = new StackPanel { Orientation = Orientation.Horizontal };
                soft = new TextBox { Text = N(f.soft ?? 1.2f), Width = 70, Margin = new Thickness(0, 0, 6, 0) };
                softTop = new TextBox { Text = N(f.softTop), Width = 70 };
                r2.Children.Add(soft); r2.Children.Add(softTop); panel.Children.Add(r2);
                panel.Children.Add(Note("Leave the top empty to use the same width. A small top value keeps the ground above sharp."));
                panel.Children.Add(L("Depth (z): decorations nearer the camera than this stay visible over the shade:"));
                depth = new TextBox { Text = N(f.z ?? -2f), Width = 70, HorizontalAlignment = HorizontalAlignment.Left }; panel.Children.Add(depth);
                panel.Children.Add(Note("-2 = just in front of the rock. Your decorations in front of it that sit mostly inside the shade fade with it."));
                panel.Children.Add(L("Darkness inside (the game's lantern darkness while the Knight is in the shade):"));
                var levels = new[] { "unchanged", "-1 (brighter)", "0 (normal)", "1 (dark)", "2 (darkest, like Deepnest)" };
                level = new ComboBox { ItemsSource = levels, SelectedIndex = f.level is int lv ? Math.Clamp(lv + 2, 1, 4) : 0 }; panel.Children.Add(level);
            }
            else if (f.op == "camera")
            {
                panel.Children.Add(L("Active while the Knight is inside this rectangle, or while this shade is open:"));
                group = new ComboBox { IsEditable = true, ItemsSource = new[] { "" }.Concat(shadeNames).ToList(), Text = f.group ?? "" }; panel.Children.Add(group);
                panel.Children.Add(Note(Document.IsBuiltinGroup(f.group)
                    ? $"Built-in '{f.group}': active while it is open. The rectangle's left edge is how far left the view may go."
                    : "Empty = while the Knight is inside the rectangle. The view never shows anything outside it (if the rectangle is smaller than the view, it's centred)."));
                follow = new CheckBox { Content = "Follow the Knight (centre on them, ignoring the room's own camera zones)", IsChecked = f.follow ?? false, Foreground = Brushes.Gainsboro, Margin = new Thickness(0, 10, 0, 0) };
                panel.Children.Add(follow);
                if (!Document.IsBuiltinGroup(f.group))
                {
                    lockX = new CheckBox { Content = "Limit left / right (the view stays between the rectangle's sides)", IsChecked = f.lockX ?? true, Foreground = Brushes.Gainsboro, Margin = new Thickness(0, 8, 0, 0) };
                    lockY = new CheckBox { Content = "Limit up / down (the view stays between its top and bottom)", IsChecked = f.lockY ?? true, Foreground = Brushes.Gainsboro, Margin = new Thickness(0, 4, 0, 0) };
                    panel.Children.Add(lockX); panel.Children.Add(lockY);
                    panel.Children.Add(Note("The view glides into and out of the limit over about a second."));
                }
            }
            else if (f.op == "solid")
                panel.Children.Add(Note("Solid rock: a terrain hitbox drawn with the game's black filler. Draw art over its edges by copying rocks from other rooms."));
            else if (f.op == "darkness")
            {
                panel.Children.Add(L("Lantern darkness while the Knight is inside this area:"));
                var levels = new[] { "-1 (brighter)", "0 (normal)", "1 (dark)", "2 (darkest, like Deepnest)" };
                level = new ComboBox { ItemsSource = levels, SelectedIndex = Math.Clamp((f.level ?? 1) + 1, 0, 3) }; panel.Children.Add(level);
                panel.Children.Add(Note("Leaving the area brings back the room's own darkness. A shade with its own darkness wins where they overlap."));
            }
            else
            {
                panel.Children.Add(L("Kind:"));
                kind = new ComboBox { ItemsSource = new[] { "wall", "floor" }, SelectedItem = f.kind ?? "wall" }; panel.Children.Add(kind);
                panel.Children.Add(Note("wall = the game's breakable wall (hit from either side); floor = King's Pass's breakable plank (it only breaks when hit from below)."));
                panel.Children.Add(L("Wall: cracked face looks to the"));
                facing = new ComboBox { ItemsSource = new[] { "right", "left" }, SelectedItem = f.facing ?? "right" }; panel.Children.Add(facing);
                panel.Children.Add(L("Wall art:"));
                sides = new ComboBox { ItemsSource = new[] { "single", "double" }, SelectedItem = f.sides ?? "single" }; panel.Children.Add(sides);
                panel.Children.Add(Note("double = cracked face on both sides (no plain back showing from the other side)."));
                panel.Children.Add(L("Secret: show its art only while this shade is open (empty = always visible):"));
                group = new ComboBox { IsEditable = true, ItemsSource = new[] { "" }.Concat(shadeNames).ToList(), Text = f.group ?? "" }; panel.Children.Add(group);
            }

            var buttons = new DockPanel { Margin = new Thickness(0, 14, 0, 0), LastChildFill = false };
            bool deleted = false;
            if (!isNew)
            {
                var del = new Button { Content = "Delete", Padding = new Thickness(10, 2, 10, 2) };
                del.Click += (_, _) => { deleted = true; win.DialogResult = true; };
                DockPanel.SetDock(del, Dock.Left); buttons.Children.Add(del);
            }
            var ok = new Button { Content = isNew ? "Create" : "Apply", IsDefault = true, Padding = new Thickness(10, 2, 10, 2) };
            var cancel = new Button { Content = "Cancel", IsCancel = true, Padding = new Thickness(10, 2, 10, 2), Margin = new Thickness(6, 0, 0, 0) };
            DockPanel.SetDock(cancel, Dock.Right); DockPanel.SetDock(ok, Dock.Right);
            buttons.Children.Add(cancel); buttons.Children.Add(ok);
            panel.Children.Add(buttons);
            ok.Click += (_, _) =>
            {
                if (bx.Any(b => P(b) == null)) { MessageBox.Show(win, "The rectangle needs four numbers."); return; }
                if (f.op == "shade" && string.IsNullOrWhiteSpace(group.Text)) { MessageBox.Show(win, "Give the shade a name."); return; }
                win.DialogResult = true;
            };
            win.Content = panel;
            if (win.ShowDialog() != true) return null;
            if (deleted) return new EditOp { op = "delete-feature" };

            float a0 = P(bx[0]).Value, b0 = P(bx[1]).Value, a1 = P(bx[2]).Value, b1 = P(bx[3]).Value;
            f.x0 = Math.Min(a0, a1); f.x1 = Math.Max(a0, a1); f.y0 = Math.Min(b0, b1); f.y1 = Math.Max(b0, b1);
            string G() => string.IsNullOrWhiteSpace(group?.Text) ? null : group.Text.Trim();
            if (f.op == "shade" && outside != null)
            {
                f.outside = outside.IsChecked == true;
                f.level = level.SelectedIndex <= 0 ? null : level.SelectedIndex - 2;
            }
            else if (f.op == "shade")
            {
                f.group = G(); f.soft = P(soft) ?? 1.2f; f.softTop = P(softTop); f.z = P(depth) ?? -2f;
                f.level = level.SelectedIndex <= 0 ? null : level.SelectedIndex - 2;
            }
            else if (f.op == "camera")
            {
                f.group = G(); f.follow = follow.IsChecked == true ? true : null;
                if (lockX != null) { f.lockX = lockX.IsChecked == true ? null : false; f.lockY = lockY.IsChecked == true ? null : false; }
            }
            else if (f.op == "darkness") f.level = level.SelectedIndex - 1;
            else
            {
                f.kind = (string)kind.SelectedItem; f.facing = (string)facing.SelectedItem; f.sides = (string)sides.SelectedItem; f.group = G();
            }
            return f;
        }

        // Dirtmouth's tunnel shade, darkness and camera limit were built in (TownTunnel): add the same
        // as items. Once Town has any shade item, the mod's built-in shade, darkness and camera step aside.
        private void Builtin_Click(object sender, RoutedEventArgs e)
        {
            if (doc == null) return;
            if (doc.SceneName == "Tutorial_01") { BuiltinKingsPass(); return; }
            if (doc.SceneName != "Town" || doc.CarveRects.Count == 0) { StatusText.Text = "Only Dirtmouth (Town) has a built-in tunnel, and it needs its carves."; return; }
            if (doc.Features.Any(f => f.op == "shade")) { StatusText.Text = "This room already has shade items - edit those (double-click their outline)."; return; }
            var ops = new List<EditOp>();
            float cap = 9.6f;   // just under the plank's top, as the built-in shade
            int k = 1;
            foreach (var r in doc.CarveRects)
                ops.Add(new EditOp { op = "shade", id = "s" + k++, group = "tunnel", x0 = (float)r.Left, y0 = (float)r.Top, x1 = (float)r.Right, y1 = (float)Math.Min(r.Bottom, cap),
                                     soft = 1.2f, softTop = r.Bottom > cap ? 0.3f : null, z = -2f, level = 1 });
            var gate = doc.Nodes.FirstOrDefault(n => n.gate != null && n.name == "left2" && n.colliders.Count > 0);
            float left = gate != null ? (float)Math.Round(gate.ColliderPoints(0).Max(p => p.X), 2) : (float)doc.CarveRects.Min(r => r.Left);
            float floor = (float)doc.CarveRects.Min(r => r.Top);
            ops.Add(new EditOp { op = "camera", id = "cam1", group = "tunnel", x0 = left, y0 = floor, x1 = left + 60, y1 = floor + 40, lockY = false });
            AddOps(ops, "built-in tunnel");
            StatusText.Text = $"Added the tunnel's shade ({ops.Count - 1} rectangles, darkness 1) and camera limit as items - double-click an outline to edit. Not saved yet.";
        }

        // King's Pass: the hidden cave's and secret tunnel's walls become breakable items (same save ids, so
        // a broken wall stays broken), and their shade and camera settings become items. Their art stays built in.
        private void BuiltinKingsPass()
        {
            if (doc.Ops.Any(o => o.id is "cave-wall" or "tunnel-left" or "tunnel-right" || Document.IsBuiltinGroup(o.group)))
            { StatusText.Text = "King's Pass's built-ins are already items - double-click their outlines to edit them."; return; }
            EditOp Wall(string id, string path, string facing, float x0, float y0, float x1, float y1)
            {
                var n = doc.Find(path);
                if (n != null && n.colliders.Count > 0)
                {
                    var pts = n.ColliderPoints(0);
                    (x0, y0, x1, y1) = ((float)pts.Min(p => p.X), (float)pts.Min(p => p.Y), (float)pts.Max(p => p.X), (float)pts.Max(p => p.Y));
                }
                return new EditOp { op = "breakable", id = id, kind = "wall", sides = "single", facing = facing,
                                    x0 = (float)Math.Round(x0, 2), y0 = (float)Math.Round(y0, 2), x1 = (float)Math.Round(x1, 2), y1 = (float)Math.Round(y1, 2) };
            }
            var ops = new List<EditOp>
            {
                Wall("cave-wall", "HelloHallownest Cave Wall", "right", 2.3f, 10f, 4.3f, 14.23f),
                Wall("tunnel-left", "HelloHallownest Tunnel Wall L", "right", 153f, 19f, 154.42f, 22f),
                Wall("tunnel-right", "HelloHallownest Tunnel Wall R", "left", 164.58f, 19f, 166f, 22f),
                new() { op = "shade", id = "cave-shade", group = "hidden cave", x0 = -14f, y0 = 9f, x1 = 3.8f, y1 = 17f, outside = true },
                new() { op = "shade", id = "tunnel-shade", group = "secret tunnel", x0 = 153.05f, y0 = 19.6f, x1 = 169.1f, y1 = 23f, outside = true, level = 2 },
                new() { op = "camera", id = "cave-camera", group = "hidden cave", x0 = -12.5f, y0 = 0f, x1 = 40f, y1 = 40f, follow = true },
                new() { op = "camera", id = "tunnel-camera", group = "secret tunnel", x0 = 140f, y0 = 10f, x1 = 180f, y1 = 35f, follow = true },
            };
            AddOps(ops, "built-in cave and tunnel");
            StatusText.Text = "Added the cave's and tunnel's walls, shade settings and camera as items - double-click an outline to edit. Not saved yet.";
        }

        // ---------- transitions: where they lead ----------

        // Only existing rooms: the typed name must be a room of the game or a new room (exact spelling is filled in
        // when only the case differs). When the room's gates are known, the arrival gate must be one of them
        // (or the one about to be created there).
        private static bool CheckDestination(Window owner, ComboBox target, ComboBox entry, bool allowNewGate)
        {
            string typed = target.Text.Trim();
            var room = RoomNames.Resolve(typed);
            if (room == null)
            {
                MessageBox.Show(owner, $"There is no room called '{typed}'. {RoomNames.Suggest(typed)}", "Unknown room", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }
            target.Text = room;
            string gate = entry.Text.Trim();
            if (gate.Length == 0) { MessageBox.Show(owner, "Pick the gate the Knight arrives at.", "Arrival gate", MessageBoxButton.OK, MessageBoxImage.Warning); return false; }
            var gates = RoomNames.Gates(room);
            if (!allowNewGate && gates != null && gates.Count > 0 && !gates.Contains(gate))
            {
                MessageBox.Show(owner, $"{room} has no gate '{gate}'. Its gates: {string.Join(", ", gates)}.", "Unknown gate", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }
            return true;
        }

        private void EditGateTarget(Node g)
        {
            if (doc == null || g.gate == null) return;
            if (AskDestination(this, $"Transition {g.name}", $"{g.name} in {doc.SceneName} now leads to {g.gate.targetScene} : {g.gate.entryPoint}", doc.SceneName, g.gate.targetScene, g.gate.entryPoint) is not (string t, string en)) return;
            var made = g.CloneId != null ? doc.Ops.FirstOrDefault(o => o.op == "gate" && o.id == g.CloneId) : null;
            if (made != null)
            {
                var c = CopyOp(made); c.target = t; c.entry = en;
                doc.ReplaceOp(made, c);
            }
            else if (doc.Ops.FirstOrDefault(o => o.op == "retarget" && o.path == g.path) is EditOp old)
            {
                var c = CopyOp(old); c.target = t; c.entry = en;
                doc.ReplaceOp(old, c);
            }
            else AddOp(new EditOp { op = "retarget", path = g.path, target = t, entry = en });
            StatusText.Text = $"{g.name} now leads to {t} : {en}  (not saved yet)";
        }

        // The "where does this transition lead" dialog (room view and world map): only existing rooms and gates.
        internal static (string target, string entry)? AskDestination(Window owner, string title, string info, string fromScene, string curTarget, string curEntry)
        {
            var win = new Window { Title = title, Width = 440, SizeToContent = SizeToContent.Height, Owner = owner, WindowStartupLocation = WindowStartupLocation.CenterOwner, Background = new SolidColorBrush(Color.FromRgb(35, 38, 58)), ResizeMode = ResizeMode.NoResize };
            var panel = new StackPanel { Margin = new Thickness(12) };
            TextBlock L(string t) => new() { Text = t, Foreground = Brushes.Gainsboro, Margin = new Thickness(0, 8, 0, 2), TextWrapping = TextWrapping.Wrap };
            var rooms = RoomNames.All.Where(s => s != fromScene).ToList();
            var target = new ComboBox { IsEditable = true, ItemsSource = rooms, Text = curTarget ?? "" };
            var entry = new ComboBox { IsEditable = true, Text = curEntry ?? "" };
            void Gates()
            {
                var names = Neighbors.Load(target.Text)?.objects.Where(o => o.gate != null).Select(o => o.name).ToList() ?? new List<string>();
                if (Document.ReadEdits().rooms.TryGetValue(target.Text, out var re) && re?.edits != null)
                    names.AddRange(re.edits.Where(o => o.op == "gate").Select(o => o.name));
                entry.ItemsSource = names.Distinct().OrderBy(x => x).ToList();
            }
            target.SelectionChanged += (_, _) => win.Dispatcher.BeginInvoke(new Action(Gates));
            target.LostFocus += (_, _) => Gates();
            Gates();
            panel.Children.Add(new TextBlock { Text = info, Foreground = Brushes.Gray, TextWrapping = TextWrapping.Wrap });
            panel.Children.Add(L("Leads to room (every room of the game, and your new rooms - type to search):")); panel.Children.Add(target);
            panel.Children.Add(L("Arrives at gate there:")); panel.Children.Add(entry);
            var ok = new Button { Content = "Apply", IsDefault = true, HorizontalAlignment = HorizontalAlignment.Right, Margin = new Thickness(0, 12, 0, 0), Padding = new Thickness(10, 2, 10, 2) };
            ok.Click += (_, _) => { if (CheckDestination(win, target, entry, allowNewGate: false)) win.DialogResult = true; };
            panel.Children.Add(ok);
            win.Content = panel;
            if (win.ShowDialog() != true || string.IsNullOrWhiteSpace(target.Text)) return null;
            return (target.Text.Trim(), entry.Text.Trim());
        }

        // ---------- new rooms ----------

        private async void BuildRoom_Click(object sender, RoutedEventArgs e)
        {
            RoomMenuButton.IsChecked = false;
            if (doc == null) return;
            if (!Document.IsCustomRoom(doc.SceneName)) { StatusText.Text = "Only new rooms (Room > New room) can be built as real rooms."; return; }
            if (doc.Ops.Any(o => !o.Saved))
            {
                if (MessageBox.Show(this, "Save the room first?", "Build as real room", MessageBoxButton.OKCancel) != MessageBoxResult.OK) return;
                Save_Click(null, null);
            }
            BuildRoomButton.IsEnabled = false;
            try { StatusText.Text = await RealRoomBuilder.Build(doc, s => Dispatcher.Invoke(() => StatusText.Text = s)); }
            catch (Exception ex) { StatusText.Text = "Build failed: " + ex.Message; }
            finally { BuildRoomButton.IsEnabled = true; }
        }

        private async void RenameRoom_Click(object sender, RoutedEventArgs e)
        {
            RoomMenuButton.IsChecked = false;
            if (doc == null) return;
            string old = doc.SceneName;
            if (!Document.IsCustomRoom(old)) { StatusText.Text = "Only new rooms (Room > New room) can be renamed - the game's rooms keep their names."; return; }
            if (!ConfirmLeave()) return;
            var win = new Window { Title = "Rename room", Width = 400, SizeToContent = SizeToContent.Height, Owner = this, WindowStartupLocation = WindowStartupLocation.CenterOwner, Background = new SolidColorBrush(Color.FromRgb(35, 38, 58)), ResizeMode = ResizeMode.NoResize };
            var panel = new StackPanel { Margin = new Thickness(12) };
            var name = new TextBox { Text = old };
            panel.Children.Add(new TextBlock { Text = $"New name for {old}:", Foreground = Brushes.Gainsboro, Margin = new Thickness(0, 0, 0, 4) });
            panel.Children.Add(name);
            var ok = new Button { Content = "Rename", IsDefault = true, HorizontalAlignment = HorizontalAlignment.Right, Margin = new Thickness(0, 12, 0, 0), Padding = new Thickness(10, 2, 10, 2) };
            ok.Click += (_, _) =>
            {
                string n = name.Text.Trim();
                if (n == old) { win.DialogResult = false; return; }
                if (!System.Text.RegularExpressions.Regex.IsMatch(n, "^[A-Za-z0-9_]+$")) { MessageBox.Show(win, "Use letters, digits and _ only."); return; }
                if (RoomNames.All.Contains(n)) { MessageBox.Show(win, $"{n} is already a room."); return; }
                win.DialogResult = true;
            };
            panel.Children.Add(ok);
            win.Content = panel;
            if (win.ShowDialog() != true) return;
            string nn = name.Text.Trim();
            bool rebuild;
            try { rebuild = Document.RenameCustomRoom(old, nn); }
            catch (Exception ex) { StatusText.Text = "Rename failed: " + ex.Message; return; }
            var scenes = Paths.ExportedScenes.ToList();
            SceneBox.ItemsSource = scenes;
            SceneBox.SelectedItem = nn;
            StatusText.Text = $"Renamed {old} to {nn}.";
            if (rebuild && doc != null && doc.SceneName == nn)
            {
                try { StatusText.Text = $"Renamed {old} to {nn}. " + await RealRoomBuilder.Build(doc, s => Dispatcher.Invoke(() => StatusText.Text = s)); }
                catch (Exception ex) { StatusText.Text = $"Renamed {old} to {nn}, but building it as a real room failed: {ex.Message} - use Room > Build as real room."; }
            }
        }

        private void NewRoom_Click(object sender, RoutedEventArgs e)
        {
            RoomMenuButton.IsChecked = false;
            if (!ConfirmLeave()) return;
            var existing = Paths.ExportedScenes.ToList();
            var win = new Window { Title = "New room", Width = 470, SizeToContent = SizeToContent.Height, Owner = this, WindowStartupLocation = WindowStartupLocation.CenterOwner, Background = new SolidColorBrush(Color.FromRgb(35, 38, 58)), ResizeMode = ResizeMode.NoResize };
            var panel = new StackPanel { Margin = new Thickness(12) };
            TextBlock L(string t) => new() { Text = t, Foreground = Brushes.Gainsboro, Margin = new Thickness(0, 8, 0, 2), TextWrapping = TextWrapping.Wrap };
            TextBlock Note(string t) => new() { Text = t, Foreground = Brushes.Gray, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 2, 0, 0) };
            int n = 1; while (existing.Contains("HH_Room" + n)) n++;
            var name = new TextBox { Text = "HH_Room" + n };
            var w = new TextBox { Text = "40", Width = 70, Margin = new Thickness(0, 0, 6, 0) };
            var h = new TextBox { Text = "30", Width = 70 };
            var host = new ComboBox { ItemsSource = existing.Where(s => !Document.IsCustomRoom(s)).ToList(), SelectedItem = existing.Contains("Crossroads_07") ? "Crossroads_07" : existing.FirstOrDefault() };
            var between = new CheckBox { Content = "Put it between Dirtmouth's well and Crossroads_01:\nDirtmouth bot1 leads into its top, its bottom leads into Crossroads_01 (top1, top2),\nand a 6-wide shaft runs between them.", IsChecked = existing.Contains("Town") && existing.Contains("Crossroads_01"), Foreground = Brushes.Gainsboro, Margin = new Thickness(0, 12, 0, 0) };
            panel.Children.Add(L("Name (must not be a room of the game):")); panel.Children.Add(name);
            panel.Children.Add(L("Size in units (width, height; at least 30 x 17, one screen):"));
            var row = new StackPanel { Orientation = Orientation.Horizontal }; row.Children.Add(w); row.Children.Add(h); panel.Children.Add(row);
            panel.Children.Add(L("Host room (the game loads it and the mod empties it):")); panel.Children.Add(host);
            panel.Children.Add(Note("The room plays the host's music, counts as the host on the map, and a shade from dying there appears in the host. Pick a room from the same area."));
            panel.Children.Add(between);
            var ok = new Button { Content = "Create", IsDefault = true, HorizontalAlignment = HorizontalAlignment.Right, Margin = new Thickness(0, 12, 0, 0), Padding = new Thickness(10, 2, 10, 2) };
            ok.Click += (_, _) =>
            {
                string nm = name.Text.Trim();
                if (!System.Text.RegularExpressions.Regex.IsMatch(nm, "^[A-Za-z0-9_]+$")) { MessageBox.Show(win, "Use letters, digits and _ only."); return; }
                if (existing.Contains(nm)) { MessageBox.Show(win, "That name is already a room."); return; }
                if (!float.TryParse(w.Text, NumberStyles.Float, CultureInfo.InvariantCulture, out var ww) || !float.TryParse(h.Text, NumberStyles.Float, CultureInfo.InvariantCulture, out var hh) || ww < 30 || hh < 17)
                { MessageBox.Show(win, "The size must be at least 30 x 17."); return; }
                win.DialogResult = true;
            };
            panel.Children.Add(ok);
            win.Content = panel;
            if (win.ShowDialog() != true) return;

            string room = name.Text.Trim();
            float W = float.Parse(w.Text, CultureInfo.InvariantCulture), H = float.Parse(h.Text, CultureInfo.InvariantCulture);
            var ops = Document.NewRoomOps(room, W, H, between.IsChecked == true);
            Document.CreateCustomRoom(room, new CustomRoomDef { host = (string)host.SelectedItem, width = W, height = H }, ops);
            MapLayout.ResetCache();
            // on the map, Crossroads_01 (if placed by hand) moves down by the new room's height to make room for it
            if (between.IsChecked == true && MapLayout.IsPinned("Crossroads_01")) MapLayout.MoveRoom("Crossroads_01", null, new Vector(0, -H));
            var scenes = Paths.ExportedScenes.ToList();
            SceneBox.ItemsSource = scenes;
            SceneBox.SelectedItem = room;
            StatusText.Text = $"Created {room} ({W} x {H}, inside {host.SelectedItem})" + (between.IsChecked == true ? " between Dirtmouth's well and Crossroads_01" : "") +
                              ". Saved. Draw rock with R, copy art from other rooms (Ctrl+C / Ctrl+V), drag rooms on the map to line them up.";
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
            var target = new ComboBox { IsEditable = true, ItemsSource = RoomNames.All.Where(s => s != doc.SceneName).ToList(), Text = nb?.Scene ?? "" };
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
            ok.Click += (_, _) => { if (CheckDestination(win, target, entry, allowNewGate: pair.IsChecked == true)) win.DialogResult = true; };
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

        private void Undo_Click(object sender, RoutedEventArgs e)
        {
            if (InWorld) { StatusText.Text = WorldEdits.Undo(); World.Refresh(); return; }
            doc?.Undo();
        }
        private void Redo_Click(object sender, RoutedEventArgs e)
        {
            if (InWorld) { StatusText.Text = WorldEdits.Redo(); World.Refresh(); return; }
            doc?.Redo();
        }

        // ---------- world map mode ----------

        private bool InWorld => World.Visibility == Visibility.Visible;
        private string worldStamp;
        private string HintRoom;
        private const string HintWorld = "Wheel: zoom · drag empty space / right-drag: pan · drag a room: move it on the map (Shift: whole units) · drag from a gate onto another: connect both ways (Shift: one way) · double-click a gate: type its destination · right-click a gate: reset / go to · double-click a room: edit it · Ctrl+Z / Ctrl+Y: undo / redo · F: fit · Esc: cancel a drag · W or the World map button: back to the room";

        private static string Stamp(string path) => File.Exists(path) ? File.GetLastWriteTimeUtc(path).Ticks + ":" + new FileInfo(path).Length : "-";
        private static string WorldStamp() => Stamp(Paths.EditsFile) + "|" + Stamp(Paths.PinsFile);

        // ---------- reskin this room to a style ----------
        private bool fillingStyle;
        private void FillStyleBox()
        {
            fillingStyle = true;
            StyleBox.ItemsSource = new[] { StyleMap.Original }.Concat(StyleMap.ReadStyleNames()).ToList();
            StyleBox.SelectedItem = StyleMap.ReadApplied(doc?.SceneName) ?? StyleMap.Original;
            fillingStyle = false;
        }
        private void StyleBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (fillingStyle || doc == null || StyleBox.SelectedItem is not string style) return;
            Cursor = Cursors.Wait;
            try
            {
                StatusText.Text = StyleMap.ReskinRoom(doc.SceneName, style);
                Reskin.Load();
                Map.InvalidateVisual();
            }
            catch (Exception ex) { StatusText.Text = "Couldn't reskin: " + ex.Message; }
            finally { Cursor = null; }
        }

        private LibraryWindow library;
        private void Library_Click(object sender, RoutedEventArgs e) => ObjectLibraryWindow.Open();
        private void OldLibrary_Click(object sender, RoutedEventArgs e) => ShowLibrary();   // the old library: reference for the old categories
        DateTime lastLeft = DateTime.MinValue;
        private void Back_Click(object sender, RoutedEventArgs e) => BackToLibrary();
        public void TestLeaveWorld() => LeaveWorld(null);
        public string TestRenderTiming()
        {
            var t = new List<double>();
            for (int i = 0; i < 5; i++) { Map.InvalidateVisual(); Map.UpdateLayout(); Dispatcher.Invoke(() => { }, System.Windows.Threading.DispatcherPriority.Render); t.Add(MapView.LastRenderMs); }
            return $"{doc?.SceneName}: {doc?.Nodes.Count} objects; full redraw ms: {string.Join(", ", t.Select(x => x.ToString("0")))}";
        }
        private void BackToLibrary() => ObjectLibraryWindow.Open();

        // From the new library ("Show room" / double-tap Right): open `room` with every placement of `sprite` selected.
        public void ShowRoomWith(string room, string sprite)
        {
            if (InWorld) LeaveWorld(room);
            if (doc?.SceneName != room)
            {
                if (!ConfirmLeave()) return;
                SceneBox.SelectedItem = room;
            }
            if (doc?.SceneName != room) { StatusText.Text = $"{room} isn't an exported room"; return; }
            var hits = doc.Nodes.Where(n => n.renderer?.sprite == sprite).ToList();
            if (hits.Count == 0) { StatusText.Text = $"{sprite} isn't placed in {room}"; return; }
            Map.SetSelection(hits, hits[0]);
            Dispatcher.BeginInvoke(new Action(() => Map.FocusOn(hits[0])), System.Windows.Threading.DispatcherPriority.Loaded);
            StatusText.Text = $"{room}: {hits.Count} placement{(hits.Count == 1 ? "" : "s")} of {sprite} selected · Back (or double-tap Left) returns to the Library";
        }
        private void AreaReskin_Click(object sender, RoutedEventArgs e)
        {
            var w = new AreaReskinWindow(this, doc?.SceneName, StyleBox.SelectedItem as string == StyleMap.Original ? null : StyleBox.SelectedItem as string);
            if (w.ShowDialog() != true) return;
            Cursor = Cursors.Wait;
            try
            {
                StatusText.Text = StyleMap.ReskinRooms(w.Rooms, w.Style);
                Reskin.Load();
                FillStyleBox();
                if (library != null && library.IsLoaded) library.Map?.Reload();
                Map.InvalidateVisual();
            }
            catch (Exception ex) { StatusText.Text = "Couldn't reskin the area: " + ex.Message; }
            finally { Cursor = null; }
        }
        // Agents change the mapping while the editor is open only through editor-inbox.json (the editor imports + maps it
        // itself); and if style-map.json changes on disk anyway, the editor reloads it instead of later saving over it.
        System.IO.FileSystemWatcher mapWatcher;
        System.Windows.Threading.DispatcherTimer watchTimer;
        bool inboxPending, mapPending;
        void WatchMapFiles()
        {
            try
            {
                string dir = System.IO.Path.GetDirectoryName(StyleMap.FilePath);
                mapWatcher = new System.IO.FileSystemWatcher(dir) { NotifyFilter = System.IO.NotifyFilters.LastWrite | System.IO.NotifyFilters.FileName | System.IO.NotifyFilters.Size };
                void Hit(string name)
                {
                    if (name == "editor-inbox.json") inboxPending = true;
                    else if (name == "style-map.json") mapPending = true;
                    else return;
                    Dispatcher.BeginInvoke(() => { watchTimer.Stop(); watchTimer.Start(); });   // wait until the writer is done
                }
                mapWatcher.Changed += (_, e) => Hit(e.Name); mapWatcher.Created += (_, e) => Hit(e.Name); mapWatcher.Renamed += (_, e) => Hit(e.Name);
                watchTimer = new System.Windows.Threading.DispatcherTimer { Interval = TimeSpan.FromSeconds(1.5) };
                watchTimer.Tick += (_, _) => { watchTimer.Stop(); OnMapFilesChanged(); };
                mapWatcher.EnableRaisingEvents = true;
                if (System.IO.File.Exists(Inbox.FilePath)) { inboxPending = true; watchTimer.Start(); }   // left from while the editor was closed
            }
            catch { }
        }
        void OnMapFilesChanged()
        {
            try
            {
                if (mapPending)
                {
                    mapPending = false;
                    string disk = System.IO.File.Exists(StyleMap.FilePath) ? System.IO.File.ReadAllText(StyleMap.FilePath) : null;
                    if (disk != null && disk != StyleMap.LastText) { Refresh_Click(null, null); StatusText.Text = "style-map.json changed on disk - reloaded. " + StatusText.Text; }
                }
                if (inboxPending)
                {
                    inboxPending = false;
                    var msg = Inbox.Process();
                    if (msg != null) { Refresh_Click(null, null); StatusText.Text = msg + " · " + StatusText.Text; }
                }
            }
            catch (Exception ex) { StatusText.Text = "Couldn't apply the inbox: " + ex.Message; }
        }

        private void Refresh_Click(object sender, RoutedEventArgs e)
        {
            Cursor = Cursors.Wait;
            try
            {
                var msg = StyleMap.RefreshReskin();
                Reskin.Load();
                Map.Images.Clear();          // pictures re-read (re-imported PNGs, new tones)
                FillStyleBox();
                if (library != null && library.IsLoaded) library.Map?.Reload();
                Map.InvalidateVisual();
                StatusText.Text = msg;
            }
            catch (Exception ex) { StatusText.Text = "Couldn't refresh: " + ex.Message; }
            finally { Cursor = null; }
        }
        private LibraryWindow ShowLibrary()
        {
            if (library != null && library.IsLoaded) { library.Activate(); return library; }
            library = new LibraryWindow(this, doc?.Scene?.scene);
            library.Changed = () => { Reskin.Load(); Map.InvalidateVisual(); };
            library.Show();
            return library;
        }

        // double-click on an object: the Library's style mapping, at that object's row
        private void OpenInLibrary(Node n)
        {
            string key = n.renderer?.sprite;
            if (string.IsNullOrEmpty(key))   // a group (special object): its first picture
                key = Descendants(n).Select(c => c.renderer?.sprite).FirstOrDefault(k => !string.IsNullOrEmpty(k));
            if (string.IsNullOrEmpty(key)) { StatusText.Text = $"{n.name} has no picture, so it isn't in the style mapping"; return; }
            ObjectLibraryWindow.Open().ShowObject(key);
            StatusText.Text = $"Library: {key}";
        }
        static IEnumerable<Node> Descendants(Node n) { foreach (var c in n.Children) { yield return c; foreach (var d in Descendants(c)) yield return d; } }

        // ---------- layout (the user's "Editor Changes", 2026-12-07) ----------
        bool startedInWorld;
        private void Panels_Click(object sender, RoutedEventArgs e)
        {
            ApplyPanels();
            if (sender == RightPanelButton && RightPanelButton.IsChecked == true) ShowProps(Map.Selected);
            if (sender == LeftPanelButton && LeftPanelButton.IsChecked == true && Map.Selected != null) SelectInTree(Map.Selected);
        }
        private void ApplyPanels()
        {
            bool l = LeftPanelButton.IsChecked == true, r = RightPanelButton.IsChecked == true, b = BottomPanelButton.IsChecked == true;
            LeftCol.Width = new GridLength(l ? 320 : 0); LeftSplitCol.Width = new GridLength(l ? 4 : 0);
            LeftPanel.Visibility = LeftSplitter.Visibility = ToolsPanel.Visibility = l ? Visibility.Visible : Visibility.Collapsed;
            RightCol.Width = new GridLength(r ? 340 : 0); RightSplitCol.Width = new GridLength(r ? 4 : 0);
            RightPanel.Visibility = RightSplitter.Visibility = r ? Visibility.Visible : Visibility.Collapsed;
            BottomRow.Height = new GridLength(b ? 190 : 0); BottomSplitRow.Height = new GridLength(b ? 4 : 0);
            BottomPanel.Visibility = BottomSplitter.Visibility = StatusBarPanel.Visibility = b ? Visibility.Visible : Visibility.Collapsed;
        }
        private void OriginalRooms_Click(object sender, RoutedEventArgs e)
        {
            bool want = OriginalRoomsButton.IsChecked == true;
            if (!ConfirmLeave()) { OriginalRoomsButton.IsChecked = !want; return; }   // unsaved edits: save or drop them first
            Paths.OriginalRooms = want;
            string off = Path.Combine(Path.GetDirectoryName(Paths.OriginalRoomsFlag), "original-rooms.off");
            if (want) { if (File.Exists(off)) File.Delete(off); } else File.WriteAllText(off, "The user turned Original rooms off in the editor.\n");
            MapLayout.Invalidate();
            var scenes = Paths.ExportedScenes.ToList();
            string cur = doc?.SceneName;
            SceneBox.ItemsSource = scenes;
            SceneBox.SelectedItem = cur != null && scenes.Contains(cur) ? cur : scenes.FirstOrDefault();
            if (SceneBox.SelectedItem is string sc && sc == cur) OpenScene(sc);
            if (InWorld) World.Refresh();
            StatusText.Text = want ? "Original rooms: every room as in the original game (editor and game). Your edits are kept, not shown."
                                   : "Your room edits are shown and applied again.";
        }
        private void PickMode_Click(object sender, RoutedEventArgs e)
        {
            Map.PickOnly = PickModeButton.IsChecked == true;
            StatusText.Text = Map.PickOnly ? "Selector: click selects, nothing moves; double-click opens the object in the Library"
                                           : "Select tool: drag to move objects";
        }
        private void Background_Click(object sender, RoutedEventArgs e)
        {
            Map.BackgroundOpacity = Map.BackgroundOpacity > 0.9 ? 0.3 : Map.BackgroundOpacity > 0.1 ? 0 : 1;
            BackgroundButton.Content = Map.BackgroundOpacity > 0.9 ? "BG 100%" : Map.BackgroundOpacity > 0.1 ? "BG 30%" : "BG hidden";
            Map.InvalidateVisual();
        }

        private void World_Click(object sender, RoutedEventArgs e)
        {
            if (WorldButton.IsChecked == true) EnterWorld(); else LeaveWorld(null);
        }

        private void EnterWorld()
        {
            if (InWorld) return;
            if (!ConfirmLeave()) { WorldButton.IsChecked = false; return; }   // the room's unsaved edits: save or drop them first
            WorldButton.IsChecked = true;
            worldStamp = WorldStamp();
            HintRoom ??= HintText.Text;
            HintText.Text = HintWorld;
            World.Visibility = Visibility.Visible;
            WorldTools.Visibility = Visibility.Visible;
            World.Refresh();
            bool first = World.Tag == null;
            World.Tag = "seen";
            Dispatcher.BeginInvoke(new Action(() => { if (first && doc != null) World.Focus(doc.SceneName); World.Focus(); }), System.Windows.Threading.DispatcherPriority.Loaded);
            StatusText.Text = $"World map: {MapLayout.Rooms.Count} rooms. Changes here are saved right away (undo with Ctrl+Z).";
        }

        // Back to the room editor; `open` = a room to edit (else the one that was open). The room is loaded again if
        // the world map changed the edits or positions, so its view and its next save include those changes.
        private void DrawRoomTool_Click(object sender, RoutedEventArgs e)
        {
            World.DrawRoom = DrawRoomTool.IsChecked == true;
            StatusText.Text = World.DrawRoom ? "New room: drag a rectangle on the map where the room should be (whole units, at least 30 x 17). Esc: stop." : "";
        }

        private void WorldFit_Click(object sender, RoutedEventArgs e) => World.Fit();
        private void WorldPictures_Click(object sender, RoutedEventArgs e) => World.MakeMissingPictures();

        // A rectangle drawn with the New room tool: name, host and size, then the room is made there.
        private void NewRoomDrawn(Rect r)
        {
            var existing = Paths.ExportedScenes.ToList();
            var all = RoomNames.All;
            float W = (float)Math.Max(30, Math.Round(r.Width)), H = (float)Math.Max(17, Math.Round(r.Height));
            var win = new Window { Title = "New room", Width = 440, SizeToContent = SizeToContent.Height, Owner = this, WindowStartupLocation = WindowStartupLocation.CenterOwner, Background = new SolidColorBrush(Color.FromRgb(35, 38, 58)), ResizeMode = ResizeMode.NoResize };
            var panel = new StackPanel { Margin = new Thickness(12) };
            TextBlock L(string t) => new() { Text = t, Foreground = Brushes.Gainsboro, Margin = new Thickness(0, 8, 0, 2), TextWrapping = TextWrapping.Wrap };
            int n = 1; while (all.Contains("HH_Room" + n) || existing.Contains("HH_Room" + n)) n++;
            var name = new TextBox { Text = "HH_Room" + n };
            var w = new TextBox { Text = W.ToString(CultureInfo.InvariantCulture), Width = 70, Margin = new Thickness(0, 0, 6, 0) };
            var h = new TextBox { Text = H.ToString(CultureInfo.InvariantCulture), Width = 70 };
            // the host: the room nearest to where it was drawn, from the same area
            var hosts = existing.Where(s => !Document.IsCustomRoom(s)).ToList();
            var c = new Point(r.Left + r.Width / 2, r.Top + r.Height / 2);
            string near = hosts.Where(s => MapLayout.Positions.ContainsKey(s) && MapLayout.Room(s) != null)
                               .OrderBy(s => (MapLayout.Positions[s] + new Vector(MapLayout.Room(s).w / 2, MapLayout.Room(s).h / 2) - c).Length).FirstOrDefault();
            var host = new ComboBox { ItemsSource = hosts, SelectedItem = near ?? hosts.FirstOrDefault() };
            var rock = new CheckBox { Content = "Start with rock floor and walls (one shape - reshape it with its yellow points)", IsChecked = true, Foreground = Brushes.Gainsboro, Margin = new Thickness(0, 10, 0, 0) };
            panel.Children.Add(new TextBlock { Text = $"Drawn at ({r.Left:0}, {r.Top:0}) on the map, {r.Width:0} x {r.Height:0}" + (r.Width < 30 || r.Height < 17 ? " - enlarged to the minimum (one screen, 30 x 17)" : ""), Foreground = Brushes.Gray, TextWrapping = TextWrapping.Wrap });
            panel.Children.Add(L("Name (letters, digits, _; not a room of the game):")); panel.Children.Add(name);
            panel.Children.Add(L("Size in units (width, height):"));
            var row = new StackPanel { Orientation = Orientation.Horizontal }; row.Children.Add(w); row.Children.Add(h); panel.Children.Add(row);
            panel.Children.Add(L("Host room (the game loads it and the mod empties it; its music and map area are used):")); panel.Children.Add(host);
            panel.Children.Add(rock);
            var ok = new Button { Content = "Create", IsDefault = true, HorizontalAlignment = HorizontalAlignment.Right, Margin = new Thickness(0, 12, 0, 0), Padding = new Thickness(10, 2, 10, 2) };
            ok.Click += (_, _) =>
            {
                string nm = name.Text.Trim();
                if (!System.Text.RegularExpressions.Regex.IsMatch(nm, "^[A-Za-z0-9_]+$")) { MessageBox.Show(win, "Use letters, digits and _ only."); return; }
                if (existing.Contains(nm) || all.Contains(nm)) { MessageBox.Show(win, "That name is already a room."); return; }
                if (!float.TryParse(w.Text, NumberStyles.Float, CultureInfo.InvariantCulture, out var ww) || !float.TryParse(h.Text, NumberStyles.Float, CultureInfo.InvariantCulture, out var hh) || ww < 30 || hh < 17)
                { MessageBox.Show(win, "The size must be at least 30 x 17."); return; }
                if (host.SelectedItem == null) { MessageBox.Show(win, "Pick a host room."); return; }
                win.DialogResult = true;
            };
            panel.Children.Add(ok);
            win.Content = panel;
            if (win.ShowDialog() != true) return;
            string room = name.Text.Trim();
            W = (float)Math.Round(float.Parse(w.Text, CultureInfo.InvariantCulture)); H = (float)Math.Round(float.Parse(h.Text, CultureInfo.InvariantCulture));
            var ops = rock.IsChecked == true ? Document.DrawnRoomOps(room, W, H) : new List<(string, EditOp)>();
            StatusText.Text = WorldEdits.CreateRoom(room, new CustomRoomDef { host = (string)host.SelectedItem, width = W, height = H }, ops, r.TopLeft) +
                              " - saved. It has no transitions yet: double-click it to edit it and add some (T), then connect them here. Ctrl+Z removes it again.";
            DrawRoomTool.IsChecked = false; World.DrawRoom = false;
            World.Refresh();
        }

        private void LeaveWorld(string open)
        {
            if (!InWorld) return;
            World.CancelDrag();
            World.Visibility = Visibility.Collapsed;
            WorldTools.Visibility = Visibility.Collapsed;
            DrawRoomTool.IsChecked = false; World.DrawRoom = false;
            WorldButton.IsChecked = false;
            var scenes = Paths.ExportedScenes.ToList();
            if (!scenes.SequenceEqual(SceneBox.ItemsSource?.Cast<string>() ?? Enumerable.Empty<string>()))
            {
                string keep = doc?.SceneName;
                SceneBox.SelectionChanged -= SceneBox_SelectionChanged;
                SceneBox.ItemsSource = scenes;
                SceneBox.SelectedItem = keep != null && scenes.Contains(keep) ? keep : null;
                SceneBox.SelectionChanged += SceneBox_SelectionChanged;
            }
            if (HintRoom != null) HintText.Text = HintRoom;
            bool changed = WorldStamp() != worldStamp;
            if (open != null && open != doc?.SceneName) SceneBox.SelectedItem = open;
            else if (changed && doc != null) OpenScene(doc.SceneName);
            Map.Focus();
        }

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
            if (LogList.SelectedItem is EditOp fop && fop.op is "shade" or "camera" or "breakable" or "darkness" or "solid") { EditFeature(fop); return; }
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
            if (Document.IsCustomRoom(doc.SceneName)) { StatusText.Text = $"{doc.SceneName} is a new room made here - there's nothing to export from the game."; return; }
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
