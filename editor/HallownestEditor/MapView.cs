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
        public bool IsRock;   // the Rock tool's blocks (items, not objects of the room)
        public string Label => $"{Name}  ({Count})";

        public static List<DepthLayer> Create() => new()
        {
            // the big background layers start locked, so a drag over them selects an area instead of moving them
            new() { Name = "Far background (z > 10)", Contains = n => Z(n) > 10, Locked = true },
            new() { Name = "Background (z 2 to 10)", Contains = n => Z(n) > 2 && Z(n) <= 10, Locked = true },
            new() { Name = "Near background (z 0.05 to 2)", Contains = n => Z(n) > 0.05 && Z(n) <= 2 },
            // the user (2026-12-07): the Rock tool's blocks share the tile map's layer (one switch for all solid rock)
            new() { Name = "Tile map & rock (solid rock)", Contains = n => n.IsTileMap, IsRock = true },
            new() { Name = "Gameplay plane (z ≈ 0)", Contains = n => !n.IsTileMap && Math.Abs(Z(n)) <= 0.05 },
            new() { Name = "Foreground (z -2 to -0.05)", Contains = n => Z(n) < -0.05 && Z(n) >= -2 },
            new() { Name = "Near foreground (z < -2)", Contains = n => Z(n) < -2 },
            new() { Name = "Objects without art (hitboxes only)", Contains = n => n.renderer?.image == null },
        };

        public static double Z(Node n) => n.renderer != null ? n.renderer.z + (n.EffZ - n.pos[2]) : n.EffZ;
    }

    public partial class MapView : FrameworkElement
    {
        public Document Doc;
        public ImageCache Images = new();
        public List<DepthLayer> Layers = DepthLayer.Create();
        public HashSet<string> HiddenTags = new() { "secret-mask" };
        public HashSet<string> HiddenPaths = new();   // objects hidden in the view (with everything under them)
        public HashSet<string> LockedPaths = new();   // objects that clicks ignore (with everything under them)

        public bool IsHidden(Node n) { for (var x = n; x != null; x = x.Parent) if (HiddenPaths.Contains(x.path)) return true; return false; }
        public bool IsLocked(Node n) { for (var x = n; x != null; x = x.Parent) if (LockedPaths.Contains(x.path)) return true; return false; }
        public bool ShowHitboxes = false, ShowTriggers, ShowImages = true, ShowGrid = true, ShowOverlays = true;

        public bool ShowPerspective;

        public enum Tool { Select, Carve, Gate, Shade, Camera, Breakable, Darkness, Rock }
        // Selector mode (the user, 2026-12-07; on by default): clicks select but never move, scale or rotate anything;
        // double-click opens the object in the Library.
        public bool PickOnly = true;
        // Opacity of the background layers (z > 2), the blurry backdrop: 1, 0.3, or 0 (hidden). The user's toggle.
        public double BackgroundOpacity = 1;
        public DepthLayer RockLayer => Layers.FirstOrDefault(l => l.IsRock);

        // Rock blocks, black like the game's rock, at depth 0: drawn in the art pass between what's behind z 0 and
        // what's in front of it, so foreground decorations show over them (as in the game).
        private void DrawRockFill(DrawingContext dc)
        {
            if (RockLayer?.Visible == false) return;
            var fill = new SolidColorBrush(Color.FromArgb(240, 6, 6, 9));
            foreach (var f in Doc.Features.Where(x => x.op == "solid")) DrawRockShapeFill(dc, f, fill);
        }
        public event Action<Node> GateOpened;               // double-click on a transition
        public event Action<EditOp> FeatureOpened;          // double-click on a shade / camera limit / breakable
        public event Action<EditOp> FeatureSelected;        // click on an item's outline or label
        public Tool Mode = Tool.Select;
        public event Action<Tool, Rect> RectDrawn;          // a carve / transition rectangle (world)
        public event Action<string> NeighborOpened;         // double-click on a neighbouring room
        public event Action<Node> ObjectOpened;             // double-click on an object with a picture (Library: its style mapping row)
        public event Action<string, Vector> RoomMoved;      // a neighbouring room dragged on the map
        private Neighbor draggingRoom;
        private Point roomDragStart;
        private Vector roomDragOffset;
        public List<Neighbor> NeighborRooms = new();
        private Point lastMouse;

        public (int, int)? HoverVertex() => VertexAt(lastMouse);
        public Point? MouseWorld => IsMouseOver ? ToWorld(lastMouse) : null;
        public Point ViewCenter => cam;

        public Node Selected;                                  // the primary selection (properties, hitbox points)
        public List<Node> Selection = new();                   // everything selected (area select, Ctrl+click)

        public void SetSelection(IEnumerable<Node> nodes, Node primary = null)
        {
            CancelRotation();
            Selection = nodes.Where(n => n != null).Distinct().ToList();
            Selected = primary != null && Selection.Contains(primary) ? primary : Selection.LastOrDefault();
            SelectionChanged?.Invoke(Selected);
            InvalidateVisual();
        }

        // The selected objects that aren't under another selected object (they move their children along).
        public List<Node> SelectionRoots()
        {
            var selected = Selection.ToHashSet();
            return Selection.Where(n =>
            {
                for (var parent = n.Parent; parent != null; parent = parent.Parent)
                    if (selected.Contains(parent)) return false;
                return true;
            }).ToList();
        }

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
        private double dragProjection = 1;
        private Vector dragOffset;             // live preview of a move
        private bool draggingObject;
        private int dragCollider = -1, dragVertex = -1;
        private Point[] dragPoints;            // live preview of a hitbox edit
        private Point? marqueeFrom;            // area selection box (screen)
        private Point marqueeTo;
        private Node pendingCtrlClick;         // Ctrl+click toggles this object unless it turns into a drag
        // A press only turns into a drag after the mouse moves this far (screen pixels), so a click
        // never nudges what it lands on.
        private const double DragThreshold = 6;
        private Point pressScreen;
        private bool dragStarted;
        private bool DragBegun(Point pos) => dragStarted || (dragStarted = (pos - pressScreen).Length >= DragThreshold);

        // ---- selected item (shade / camera / breakable / darkness): handles to resize, outline to move ----
        public EditOp SelectedFeature { get; set; }
        public event Action<EditOp, Rect> FeatureChanged;   // the item and its new rectangle (world)
        private int featureDrag = -1;          // 0..7 = handle, 8 = move the whole item
        private Rect featureStart, featurePreview;
        private Point featureGrab;
        private Point panStart;
        private Point? mode2From;              // carve / transition rectangle being drawn (screen)

        // Carves snap to whole tiles (the rock is made of 1x1 tiles); transitions to half units.
        private Point SnapTool(Point w) => Mode is Tool.Carve or Tool.Rock
            ? new Point(Math.Round(w.X), Math.Round(w.Y))
            : new Point(Math.Round(w.X * 2) / 2, Math.Round(w.Y * 2) / 2);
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

        // The game camera looks down +Z. Project each artwork plane around the view center.
        // Grid, terrain edits and 2D colliders use the gameplay plane.
        private double ArtProjection(Node n)
        {
            if (!ShowPerspective) return 1;
            const double cameraDistance = 38.1;
            double distance = cameraDistance + DepthLayer.Z(n);
            return distance > 0.01 ? cameraDistance / distance : 0;
        }

        // Reskin preview: a picture replaced in the library (reskin.json) is drawn as its replacement.
        public bool ShowReskin = true;
        private bool DrawReskinned(DrawingContext dc, Node n, Rect view)
        {
            if (n.renderer?.sprite == null || Doc == null || n.CloneId != null && n.renderer.sprite == null) return false;
            var rule = Reskin.RuleFor(n.renderer.sprite, Doc.Scene.scene);
            if (rule == null) return false;
            if (!DrawReplacement(dc, n, rule, view)) return false;
            foreach (var p in rule.parts ?? new List<ReskinPart>()) DrawReplacement(dc, n, rule.AsRule(p), view);   // joined pictures, on top
            return true;
        }
        private bool DrawReplacement(DrawingContext dc, Node n, ReskinRule rule, Rect view)
        {
            var placed = Reskin.ImageToWorld(n, rule, out string img);
            if (placed == null) return false;
            var to = Reskin.Meta(rule.to);
            var m = placed.Value * n.Delta * DragTransform(n);
            double projection = ArtProjection(n);
            m.ScaleAt(projection, projection, cam.X, cam.Y);
            m *= WorldToScreen();
            var sb = new Rect(0, 0, to.w, to.h); sb.Transform(m);
            if (!sb.IntersectsWith(view)) return true;
            // as in the game: the rule's tone, multiplied by its tint or else by the replaced object's own colour
            // (a black silhouette keeps its black whatever the rule's tint: same as the mod's Reskin.Tinted)
            var own = n.renderer.color is { Length: >= 3 } oc ? oc : null;
            bool silhouette = own != null && own[0] + own[1] + own[2] < 0.15f;
            var tint = rule.tint is { Length: >= 3 } && !silhouette ? rule.tint : own;
            img = Tone.TonedPath(img, rule.hue, rule.sat, rule.light, tint);
            var bmp = Images.For(img, Math.Max(sb.Width, sb.Height));
            if (bmp == null) return true;
            dc.PushTransform(new MatrixTransform(m));
            double a = n.EffAlpha * (n.renderer.color is float[] c && c.Length > 3 ? c[3] : 1);
            if (a < 0.999) dc.PushOpacity(a);
            bool cropped = rule.crop is { Length: 4 } cr;
            if (cropped) dc.PushClip(new RectangleGeometry(new Rect(rule.crop[0] * to.w, (1 - rule.crop[3]) * to.h, (rule.crop[2] - rule.crop[0]) * to.w, (rule.crop[3] - rule.crop[1]) * to.h)));
            dc.DrawImage(bmp, new Rect(0, 0, to.w, to.h));
            if (cropped) dc.Pop();
            if (a < 0.999) dc.Pop();
            dc.Pop();
            return true;
        }

        private Matrix ImageToScreen(Node n, bool withDrag)
        {
            var m = Placement(n) * n.Delta;
            if (withDrag) m *= DragTransform(n);
            double projection = ArtProjection(n);
            m.ScaleAt(projection, projection, cam.X, cam.Y);
            return m * WorldToScreen();
        }

        private static bool IsUnder(Node n, Node ancestor)
        {
            for (var x = n; x != null; x = x.Parent) if (x == ancestor) return true;
            return false;
        }

        // One object's art (split out of OnRender so the background layers can be faded as a group, the user 2026-12-07)
        void DrawArt(DrawingContext dc, Node n, Rect view, Geometry carveClip)
        {
            if (ShowReskin && DrawReskinned(dc, n, view)) return;
            var m = ImageToScreen(n, true);
            var r = n.renderer.rect;
            double w = r[2] - r[0], h = r[3] - r[1];
            var sb = new Rect(0, 0, w, h); sb.Transform(m);
            if (!sb.IntersectsWith(view)) return;
            var bmp = Images.For(Doc.ImagePath(n), Math.Max(sb.Width, sb.Height));
            if (bmp == null) return;
            bool clip = n.IsTileMap && carveClip != null;
            if (clip) dc.PushClip(carveClip);
            dc.PushTransform(new MatrixTransform(m));
            bool faded = n.EffAlpha < 0.999;
            if (faded) dc.PushOpacity(n.EffAlpha);
            dc.DrawImage(bmp, new Rect(0, 0, w, h));
            if (faded) dc.Pop();
            dc.Pop();
            if (clip) dc.Pop();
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

        private bool HasVisibleArt(Node n) =>
            n.renderer?.image != null && !n.ArtHiddenByLayout &&
            (!ShowPerspective || (n.renderer.enabled && ArtProjection(n) > 0));

        private Rect ScreenBounds(Node n, bool visibleOnly = false)
        {
            var bounds = Rect.Empty;
            if (HasVisibleArt(n) && (!visibleOnly || ShowImages))
            {
                var r = n.renderer.rect;
                bounds = new Rect(0, 0, r[2] - r[0], r[3] - r[1]);
                bounds.Transform(ImageToScreen(n, true));
            }
            for (int i = 0; i < n.colliders.Count; i++)
            {
                var c = n.colliders[i];
                if (visibleOnly && (!c.enabled || (c.trigger ? !ShowTriggers : !ShowHitboxes))) continue;
                if (visibleOnly && Doc.CutPieces.TryGetValue((n, i), out var pieces))
                {
                    foreach (var piece in pieces)
                        foreach (var p in piece) bounds.Union(ToScreen(p));
                }
                else foreach (var p in LivePoints(n, i)) bounds.Union(ToScreen(p));
            }
            return bounds;
        }

        // ---------- shades, camera limits, breakables ----------

        public static Color ToolColor(Tool t) => t switch
        {
            Tool.Carve => Color.FromRgb(255, 170, 80),
            Tool.Gate => Color.FromRgb(255, 235, 60),
            Tool.Shade => Color.FromRgb(190, 130, 255),
            Tool.Camera => Color.FromRgb(80, 220, 255),
            Tool.Darkness => Color.FromRgb(150, 160, 185),
            Tool.Rock => Color.FromRgb(90, 200, 110),
            _ => Color.FromRgb(255, 120, 70),
        };

        // shade / camera limit / darkness outlines go with the Hitboxes switch (still shown while their own tool is on)
        public bool FeatureShown(EditOp f) => !(f.op is "shade" or "camera" or "darkness") || ShowHitboxes || Mode == FeatureTool(f);
        private static Tool FeatureTool(EditOp f) => f.op switch { "shade" => Tool.Shade, "camera" => Tool.Camera, "darkness" => Tool.Darkness, "solid" => Tool.Rock, _ => Tool.Breakable };

        public static string FeatureLabel(EditOp f) => f.op switch
        {
            "shade" => (Document.IsBuiltinGroup(f.group) ? $"built-in shade '{f.group}' opens here" : $"shade '{f.group}'") + (f.level != null ? $"  darkness {f.level}" : "")
                       + (Document.IsBuiltinGroup(f.group) && f.outside == false ? "  (no dark outside)" : ""),
            "darkness" => $"darkness {f.level ?? 1}",
            "solid" => "rock",
            "camera" => (Document.IsBuiltinGroup(f.group) ? $"built-in camera '{f.group}'" : "camera limit") + (f.follow == true ? "  follows the Knight" : "")
                        + (f.lockX == false ? "  (up/down only)" : f.lockY == false ? "  (sideways only)" : "")
                        + (string.IsNullOrEmpty(f.group) || Document.IsBuiltinGroup(f.group) ? "" : $"  (while '{f.group}' is open)"),
            _ => f.kind == "floor" ? "breakable floor (breaks from below)"
                 : $"breakable wall {((f.facing ?? "right") == "left" ? "◀" : "▶")} {f.sides ?? "single"}-sided" + (string.IsNullOrEmpty(f.group) ? "" : $"  (seen inside '{f.group}')"),
        };

        private Rect FeatureScreenRect(EditOp f)
        {
            var r = f == SelectedFeature && featureDrag >= 0 ? featurePreview : Document.OpRect(f);
            return new Rect(ToScreen(r.TopLeft), ToScreen(r.BottomRight));
        }

        private void DrawFeature(DrawingContext dc, EditOp f)
        {
            var col = ToolColor(FeatureTool(f));
            var sr = FeatureScreenRect(f);
            if (f.op == "solid")
            {
                // solid rock: filled in the art pass (DrawRockFill); here its hitbox outline and handles
                if (RockLayer?.Visible == false) return;
                DrawRockOutline(dc, f, col);
                return;
            }
            byte fill = f.op == "shade" ? (byte)60 : f.op == "breakable" ? (byte)55 : f.op == "darkness" ? (byte)(25 + 25 * Math.Clamp((f.level ?? 1) + 1, 0, 3)) : (byte)0;
            var fillBrush = f.op is "shade" or "darkness" ? new SolidColorBrush(Color.FromArgb(fill, 0, 0, 0)) : new SolidColorBrush(Color.FromArgb(fill, col.R, col.G, col.B));
            var pen = new Pen(new SolidColorBrush(col), f.op == "camera" ? 2 : 1.5);
            if (f.op != "breakable") pen.DashStyle = DashStyles.Dash;
            dc.DrawRectangle(fillBrush, pen, sr);
            if (f == SelectedFeature)
            {
                dc.DrawRectangle(null, new Pen(Brushes.White, 1.5), sr);
                foreach (var h in HandlePoints(sr))
                    dc.DrawRectangle(Brushes.White, new Pen(new SolidColorBrush(col), 1.5), new Rect(h.X - 4, h.Y - 4, 8, 8));
                if (featureDrag >= 0 && dragStarted)
                    dc.DrawText(Text($"{featurePreview.Left:0.##}, {featurePreview.Top:0.##}  →  {featurePreview.Right:0.##}, {featurePreview.Bottom:0.##}   ({featurePreview.Width:0.##} x {featurePreview.Height:0.##})", 11, Brushes.White), new Point(sr.X, sr.Bottom + 4));
            }
            if (f.op == "shade" && !Document.IsBuiltinGroup(f.group) && (f.soft ?? 1.2f) > 0)
            {
                // where its soft edge ends
                double s = (f.soft ?? 1.2f) * Zoom, st = (f.softTop ?? f.soft ?? 1.2f) * Zoom;
                var outer = new Rect(sr.X - s, sr.Y - st, sr.Width + 2 * s, sr.Height + s + st);
                dc.DrawRectangle(null, new Pen(new SolidColorBrush(Color.FromArgb(90, col.R, col.G, col.B)), 1) { DashStyle = DashStyles.Dot }, outer);
            }
            // one label per shade (on its biggest rectangle); breakables labelled above them
            if (f.op == "shade" && Doc.Features.Where(x => x.op == "shade" && x.group == f.group).OrderByDescending(x => Document.OpRect(x).Width * Document.OpRect(x).Height).First() != f) return;
            var at = f.op == "breakable" ? new Point(sr.X, sr.Y - 15) : new Point(sr.X + 3, sr.Y + 2);
            dc.DrawText(Text(FeatureLabel(f), 11, new SolidColorBrush(col)), at);
        }

        // Corners and edge middles, clockwise from the top-left (screen).
        private static Point[] HandlePoints(Rect sr) => new[]
        {
            sr.TopLeft, new Point(sr.X + sr.Width / 2, sr.Top), sr.TopRight, new Point(sr.Right, sr.Y + sr.Height / 2),
            sr.BottomRight, new Point(sr.X + sr.Width / 2, sr.Bottom), sr.BottomLeft, new Point(sr.Left, sr.Y + sr.Height / 2),
        };

        private int HandleAt(Point screen)
        {
            if (SelectedFeature == null || Doc == null || !Doc.Features.Contains(SelectedFeature)) return -1;
            var hs = HandlePoints(FeatureScreenRect(SelectedFeature));
            for (int i = 0; i < hs.Length; i++) if ((hs[i] - screen).Length <= 7) return i;
            return -1;
        }

        private static Cursor HandleCursor(int h) => h switch { 0 or 4 => Cursors.SizeNWSE, 2 or 6 => Cursors.SizeNESW, 1 or 5 => Cursors.SizeNS, 3 or 7 => Cursors.SizeWE, _ => Cursors.SizeAll };

        // The item's rectangle while a handle (or the whole item) is dragged; snapped to 0.1 units (Shift: 0.5).
        private Rect DraggedFeatureRect(Point world)
        {
            double step = Keyboard.Modifiers.HasFlag(ModifierKeys.Shift) ? 0.5 : 0.1;
            double S(double v) => Math.Round(v / step) * step;
            double x0 = featureStart.Left, y0 = featureStart.Top, x1 = featureStart.Right, y1 = featureStart.Bottom;   // y0 = bottom (world)
            if (featureDrag == 8)
            {
                double dx = S(world.X - featureGrab.X), dy = S(world.Y - featureGrab.Y);
                return new Rect(new Point(x0 + dx, y0 + dy), new Point(x1 + dx, y1 + dy));
            }
            // screen top = world y1 (higher y), screen bottom = world y0
            if (featureDrag is 0 or 6 or 7) x0 = S(world.X);
            if (featureDrag is 2 or 3 or 4) x1 = S(world.X);
            if (featureDrag is 0 or 1 or 2) y1 = S(world.Y);
            if (featureDrag is 4 or 5 or 6) y0 = S(world.Y);
            const double min = 0.2;
            if (x1 - x0 < min) { if (featureDrag is 0 or 6 or 7) x0 = x1 - min; else x1 = x0 + min; }
            if (y1 - y0 < min) { if (featureDrag is 4 or 5 or 6) y0 = y1 - min; else y1 = y0 + min; }
            return new Rect(new Point(x0, y0), new Point(x1, y1));
        }

        // ---- self-test hooks: the same code paths as the mouse handlers ----
        internal bool TestDragBegins(Point press, Point to) { pressScreen = press; dragStarted = false; return DragBegun(to); }
        internal Point[] TestHandles(EditOp f) => HandlePoints(FeatureScreenRect(f));
        internal int TestHandleAt(Point screen) => HandleAt(screen);
        internal EditOp TestFeatureAt(Point screen) => FeatureAt(screen);
        internal void TestFeatureDrag(EditOp f, int handle, Point from, Point to)
        {
            SelectedFeature = f; featureDrag = handle;
            featureStart = featurePreview = Document.OpRect(f);
            featureGrab = ToWorld(from); pressScreen = from; dragStarted = false;
            if (DragBegun(to)) featurePreview = DraggedFeatureRect(ToWorld(to));
            bool moved = dragStarted && featurePreview != featureStart;
            var r = featurePreview; featureDrag = -1; dragStarted = false;
            if (moved) FeatureChanged?.Invoke(f, r);
        }

        // A transition under the mouse: its rectangle or the label under it.
        public Node GateAt(Point screen)
        {
            if (Doc == null) return null;
            foreach (var g in Doc.Nodes.Where(x => x.gate != null && x.colliders.Count > 0 && x.IsVisibleInGame && !x.gate.door))
            {
                var b = WorldBounds(g);
                var sr = new Rect(ToScreen(b.TopLeft), ToScreen(b.BottomRight));
                var label = new Rect(sr.X, sr.Bottom, 260, 18);
                sr.Inflate(3, 3);
                if (sr.Contains(screen) || label.Contains(screen)) return g;
            }
            return null;
        }

        // A feature under the mouse: on its label or within a few pixels of its outline.
        public EditOp FeatureAt(Point screen)
        {
            if (Doc == null) return null;
            foreach (var f in Doc.Features.AsEnumerable().Reverse())
            {
                if (!FeatureShown(f)) continue;   // hidden: not clickable either
                if (f.op == "solid" && (RockLayer?.Visible == false || RockLayer?.Locked == true)) continue;
                if (f.op == "solid") { if (RockEdgeAt(f, screen) != null) return f; continue; }   // along its outline
                var sr = FeatureScreenRect(f);
                var label = f.op == "solid" ? Rect.Empty : f.op == "breakable" ? new Rect(sr.X, sr.Y - 15, 260, 15) : new Rect(sr.X, sr.Y, Math.Min(Math.Max(sr.Width, 120), 300), 16);
                var outer = sr; outer.Inflate(5, 5);
                var inner = sr; inner.Inflate(-5, -5);
                bool onEdge = outer.Contains(screen) && (inner.Width <= 0 || inner.Height <= 0 || !inner.Contains(screen));
                if (label.Contains(screen) || onEdge) return f;
            }
            return null;
        }

        // ---------- drawing ----------

        public static double LastRenderMs;   // timing for tests (--editorshot writes it)
        protected override void OnRender(DrawingContext dc)
        {
            var renderClock = System.Diagnostics.Stopwatch.StartNew();
            try { RenderAll(dc); } finally { LastRenderMs = renderClock.Elapsed.TotalMilliseconds; }
        }
        void RenderAll(DrawingContext dc)
        {
            dc.DrawRectangle(new SolidColorBrush(Color.FromRgb(18, 20, 28)), null, new Rect(0, 0, ActualWidth, ActualHeight));
            if (Doc == null) return;
            if (ShowReskin) Reskin.Load();
            var view = new Rect(0, 0, ActualWidth, ActualHeight);

            // room outline
            if (ShowOverlays && Doc.Scene.sceneSize is float[] ss && ss[0] > 0)
            {
                var a = ToScreen(new Point(0, 0)); var b = ToScreen(new Point(ss[0], ss[1]));
                dc.DrawRectangle(null, new Pen(new SolidColorBrush(Color.FromArgb(90, 255, 255, 255)), 1), new Rect(a, b));
            }
            if (ShowGrid) DrawGrid(dc);

            // carved tunnels remove the rock tiles inside them
            Geometry carveClip = null;
            if (Doc.CarveRects.Count > 0)
            {
                Geometry holes = Geometry.Empty;
                foreach (var r in Doc.CarveRects)
                    holes = new CombinedGeometry(GeometryCombineMode.Union, holes, new RectangleGeometry(new Rect(ToScreen(r.TopLeft), ToScreen(r.BottomRight))));
                carveClip = new CombinedGeometry(GeometryCombineMode.Exclude, new RectangleGeometry(view), holes);
            }

            bool rocksDrawn = !ShowImages;
            if (ShowImages)
                foreach (var n in drawList)
                {
                    if (!rocksDrawn && DepthLayer.Z(n) < -0.001) { DrawRockFill(dc); rocksDrawn = true; }   // only art nearer than z 0 covers rock
                    if (!Shown(n) || !HasVisibleArt(n)) continue;
                    bool bgFade = BackgroundOpacity < 0.999 && DepthLayer.Z(n) > 2;
                    if (bgFade && BackgroundOpacity < 0.01) continue;
                    if (bgFade) dc.PushOpacity(BackgroundOpacity);
                    try { DrawArt(dc, n, view, carveClip); } finally { if (bgFade) dc.Pop(); }
                }
            if (!rocksDrawn) DrawRockFill(dc);

            // Connected rooms, on top of this room's black border panels (the game frames every room with
            // black just outside its edges), but never over the room itself.
            Geometry outside = null;
            if (NeighborRooms.Count > 0 && Doc.Scene.sceneSize is float[] rs && rs[0] > 0)
                outside = new CombinedGeometry(GeometryCombineMode.Exclude, new RectangleGeometry(view),
                    new RectangleGeometry(new Rect(ToScreen(new Point(0, 0)), ToScreen(new Point(rs[0], rs[1])))));
            if (outside != null) dc.PushClip(outside);
            foreach (var nb in NeighborRooms)
            {
                var nbBounds = nb.Bounds;
                if (nb == draggingRoom) nbBounds.Offset(roomDragOffset);
                var a = ToScreen(nbBounds.BottomLeft); var b = ToScreen(nbBounds.TopRight);
                var sr = new Rect(a, b);
                if (!sr.IntersectsWith(view)) continue;
                if (nb.Image != null)
                {
                    dc.PushOpacity(0.8);
                    dc.DrawImage(nb.Image, sr);
                    dc.Pop();
                }
                dc.DrawRectangle(nb.Image == null ? new SolidColorBrush(Color.FromArgb(40, 120, 140, 200)) : null,
                                 new Pen(new SolidColorBrush(Color.FromArgb(160, 140, 170, 255)), 1.5) { DashStyle = DashStyles.Dash }, sr);
                string label = nb.ViaGate != null ? $"{nb.Scene}  ← {nb.ViaGate}" : nb.Scene;
                if (nb.Image == null) label += "  (drawing...)";
                dc.DrawText(Text(label, 12, new SolidColorBrush(Color.FromRgb(170, 190, 255))), new Point(sr.X + 6, sr.Y + 4));
            }
            if (outside != null) dc.Pop();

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

            if (ShowHitboxes)
            {
                var wallPen = new Pen(new SolidColorBrush(Color.FromRgb(60, 230, 90)), 1.6);
                foreach (var w in Doc.CarveWalls) dc.DrawLine(wallPen, ToScreen(w[0]), ToScreen(w[1]));
            }
            if (ShowOverlays)
            {
                var carvePen = new Pen(new SolidColorBrush(Color.FromArgb(120, 255, 170, 80)), 1) { DashStyle = DashStyles.Dot };
                foreach (var r in Doc.CarveRects) dc.DrawRectangle(null, carvePen, new Rect(ToScreen(r.TopLeft), ToScreen(r.BottomRight)));

                // transitions: always outlined and labelled with where they lead
                var gateBrush = new SolidColorBrush(Color.FromRgb(255, 235, 60));
                foreach (var g in Doc.Nodes.Where(x => x.gate != null && x.colliders.Count > 0 && x.IsVisibleInGame && !x.gate.door))
                {
                    var b = WorldBounds(g);
                    var sr = new Rect(ToScreen(b.TopLeft), ToScreen(b.BottomRight));
                    dc.DrawRectangle(new SolidColorBrush(Color.FromArgb(35, 255, 235, 60)), new Pen(gateBrush, 1.5), sr);
                    string to = string.IsNullOrEmpty(g.gate.targetScene) ? "(nowhere)" : $"{g.gate.targetScene} : {g.gate.entryPoint}";
                    dc.DrawText(Text($"{g.name} → {to}", 12, gateBrush), new Point(sr.X + 2, sr.Bottom + 2));
                }
            }

            // rock is part of the room's look (also in the flat pictures of neighbouring rooms); other items are overlays
            if (ShowOverlays)
                foreach (var f in Doc.Features.Where(FeatureShown).OrderBy(x => x.op == "solid" ? 0 : 1)) DrawFeature(dc, f);

            if (mode2From is Point rf)
            {
                var rr = new Rect(ToScreen(SnapTool(ToWorld(rf))), ToScreen(SnapTool(ToWorld(lastMouse))));
                var col = ToolColor(Mode);
                dc.DrawRectangle(new SolidColorBrush(Color.FromArgb(50, col.R, col.G, col.B)), new Pen(new SolidColorBrush(col), 1.5), rr);
                var wr = new Rect(SnapTool(ToWorld(rf)), SnapTool(ToWorld(lastMouse)));
                string what = Mode switch { Tool.Carve => "carve", Tool.Gate => "transition", Tool.Shade => "shade", Tool.Camera => "camera limit", Tool.Darkness => "darkness area", Tool.Rock => "rock", _ => "breakable" };
                dc.DrawText(Text($"{what} {wr.Width:0.#} x {wr.Height:0.#}", 12, new SolidColorBrush(col)), new Point(rr.X + 4, rr.Y - 16));
            }

            // the Knight's position at export time
            if (ShowOverlays && Doc.Scene.heroPos is float[] hp)
            {
                var p = ToScreen(new Point(hp[0], hp[1]));
                dc.DrawEllipse(Brushes.White, new Pen(Brushes.Black, 1), p, 4, 4);
                dc.DrawText(Text("Knight", 11, Brushes.White), new Point(p.X + 6, p.Y - 7));
            }

            foreach (var s in Selection) if (s != Selected) DrawOutline(dc, s);
            if (Selected != null) DrawSelection(dc, Selected, Selection.Count <= 1);
            DrawScaleHandles(dc);
            DrawRotationHandle(dc);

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
            var transform = DragTransform(n);
            if (!transform.IsIdentity) transform.Transform(pts);
            return pts;
        }

        private void DrawCollider(DrawingContext dc, Node n, int i, Color color, double width)
        {
            var pen = new Pen(new SolidColorBrush(color), width);
            Point[] pts = null;
            var pieces = Rotating(n) && !rotation.Transform.IsIdentity
                ? Doc.ClipCollider(n, i, pts = LivePoints(n, i))
                : Doc.CutPieces.GetValueOrDefault((n, i));
            if (pieces != null)
            {
                foreach (var piece in pieces)
                    for (int k = 0; k + 1 < piece.Length; k++) dc.DrawLine(pen, ToScreen(piece[k]), ToScreen(piece[k + 1]));
                return;
            }
            pts ??= LivePoints(n, i);
            if (pts.Length == 0) return;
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
            var b = ScreenBounds(n);
            if (!b.IsEmpty) dc.DrawRectangle(new SolidColorBrush(Color.FromArgb(25, 255, 200, 60)), pen, b);
        }

        private void DrawSelection(DrawingContext dc, Node n, bool handles)
        {
            var hl = new Pen(new SolidColorBrush(Color.FromRgb(255, 220, 0)), 2) { DashStyle = DashStyles.Dash };
            if (HasVisibleArt(n))
            {
                var r = n.renderer.rect;
                var m = ImageToScreen(n, true);
                var g = new RectangleGeometry(new Rect(0, 0, r[2] - r[0], r[3] - r[1]), 0, 0, new MatrixTransform(m));
                dc.DrawGeometry(null, hl, g);
            }
            var pivot = SelectionPivot(n, DragTransform(n).Transform(n.EffPos));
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

        private Node PickAt(Point screen, out double projection)
        {
            projection = 1;
            // hitbox vertices/edges of shown colliders first when they're on, then drawn images top-down
            if (ShowHitboxes || ShowTriggers)
            {
                Node best = null; double bestD = 6;
                void CheckEdges(Node n, Point[] points, bool closed)
                {
                    var pts = points.Select(ToScreen).ToArray();
                    int segments = closed ? pts.Length : pts.Length - 1;
                    for (int k = 0; k < segments; k++)
                    {
                        double d = DistToSegment(screen, pts[k], pts[(k + 1) % pts.Length]);
                        if (d < bestD) { bestD = d; best = n; }
                    }
                }

                foreach (var n in Doc.Nodes)
                {
                    if (n.colliders.Count == 0 || !Pickable(n) || !n.IsVisibleInGame) continue;
                    for (int i = 0; i < n.colliders.Count; i++)
                    {
                        var c = n.colliders[i];
                        if (!c.enabled || (c.trigger ? !ShowTriggers : !ShowHitboxes)) continue;
                        if (Doc.CutPieces.TryGetValue((n, i), out var pieces))
                        {
                            foreach (var piece in pieces) CheckEdges(n, piece, false);
                        }
                        else CheckEdges(n, n.ColliderPoints(i), n.ColliderClosed(i));
                    }
                }
                if (best != null) return best;
            }
            bool inCarve = Doc.IsCarved(ToWorld(screen));
            for (int i = drawList.Count - 1; i >= 0; i--)
            {
                var n = drawList[i];
                if (!ShowImages || !Pickable(n) || !HasVisibleArt(n) || (inCarve && n.IsTileMap)) continue;
                var m = ImageToScreen(n, false);
                if (!m.HasInverse) continue;
                m.Invert();
                var p = m.Transform(screen);
                var r = n.renderer.rect;
                double w = r[2] - r[0], h = r[3] - r[1];
                if (p.X < 0 || p.Y < 0 || p.X > w || p.Y > h) continue;
                int a = Images.AlphaAt(Doc.ImagePath(n), p.X / w, p.Y / h);
                if (a > 40 || a < 0)
                {
                    projection = ArtProjection(n);
                    return n;
                }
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
            if (IsRotating) { e.Handled = true; return; }
            var mouse = e.GetPosition(this);
            var before = ToWorld(mouse);
            zoom = Math.Clamp(zoom * (e.Delta > 0 ? 1.15 : 1 / 1.15), 0.5, 400);
            var after = ToWorld(mouse);
            cam += before - after;
            InvalidateVisual();
        }

        protected override void OnMouseDown(MouseButtonEventArgs e)
        {
            if (Doc == null) return;
            if (IsRotating) { e.Handled = true; return; }
            Focus();
            var pos = e.GetPosition(this);
            bool alt = Keyboard.Modifiers.HasFlag(ModifierKeys.Alt);
            if (Mode == Tool.Select && ShowOverlays && RockMouseDown(e, pos, alt)) { e.Handled = true; return; }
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
            if (e.ChangedButton == MouseButton.Left && Mode != Tool.Select)
            {
                mode2From = pos;
                CaptureMouse();
                return;
            }
            // Selector mode: select only (click), area-select (drag on nothing / Ctrl), open in the Library (double-click)
            if (e.ChangedButton == MouseButton.Left && PickOnly && Mode == Tool.Select && Doc != null)
            {
                var wp = ToWorld(pos); var sz = Doc.Scene.sceneSize;
                bool inR = sz != null && wp.X >= 0 && wp.Y >= 0 && wp.X <= sz[0] && wp.Y <= sz[1];
                if (e.ClickCount == 2)
                {
                    var nb2 = NeighborRooms.FirstOrDefault(r => r.Bounds.Contains(wp));
                    if (nb2 != null && !inR) { NeighborOpened?.Invoke(nb2.Scene); return; }
                    if (PickAt(pos, out _) is Node o2 && ObjectOpened != null)
                    {
                        if (!Selection.Contains(o2)) SetSelection(new[] { o2 }, o2);
                        ObjectOpened(o2);
                    }
                    return;
                }
                bool ctrl1 = Keyboard.Modifiers.HasFlag(ModifierKeys.Control);
                var hit1 = PickAt(pos, out _);
                if (hit1 == null || ctrl1)
                {
                    marqueeFrom = pos; marqueeTo = pos; pendingCtrlClick = ctrl1 ? hit1 : null;
                    CaptureMouse(); InvalidateVisual(); return;
                }
                SetSelection(new[] { hit1 }, hit1);
                InvalidateVisual();
                return;
            }
            if (e.ChangedButton == MouseButton.Left && e.ClickCount == 1 && !Keyboard.Modifiers.HasFlag(ModifierKeys.Control) && BeginScale(pos))
            {
                CaptureMouse();
                e.Handled = true;
                return;
            }
            if (e.ChangedButton == MouseButton.Left && !alt && !Keyboard.Modifiers.HasFlag(ModifierKeys.Control) && BeginRotation(pos))
            {
                if (CaptureMouse()) Cursor = Cursors.Hand;
                else CancelRotation();
                e.Handled = true;
                return;
            }
            if (e.ChangedButton == MouseButton.Left && e.ClickCount == 2 && Selected != null && Selection.Count <= 1 && InsertVertexAt(pos)) return;
            pressScreen = pos; dragStarted = false;
            // the selected item's handles, then an item's outline or label: select it (and drag to move)
            if (e.ChangedButton == MouseButton.Left && e.ClickCount == 1 && ShowOverlays && !Keyboard.Modifiers.HasFlag(ModifierKeys.Control))
            {
                int h = HandleAt(pos);
                var f = h >= 0 ? SelectedFeature : FeatureAt(pos);
                if (f != null)
                {
                    if (f != SelectedFeature) { SelectedFeature = f; FeatureSelected?.Invoke(f); }
                    featureDrag = h >= 0 ? h : 8;
                    featureStart = featurePreview = Document.OpRect(f);
                    featureGrab = ToWorld(pos);
                    CaptureMouse();
                    InvalidateVisual();
                    return;
                }
            }
            if (e.ChangedButton == MouseButton.Left && e.ClickCount == 1 && SelectedFeature != null) { SelectedFeature = null; InvalidateVisual(); }
            // drag a neighbouring room (outside this room) to move it on the map
            if (e.ChangedButton == MouseButton.Left && e.ClickCount == 1 && !Keyboard.Modifiers.HasFlag(ModifierKeys.Control))
            {
                var w = ToWorld(pos);
                var size = Doc.Scene.sceneSize;
                bool inRoom = size != null && w.X >= 0 && w.Y >= 0 && w.X <= size[0] && w.Y <= size[1];
                var nb = inRoom ? null : NeighborRooms.LastOrDefault(r => r.Bounds.Contains(w));
                if (nb != null)
                {
                    draggingRoom = nb; roomDragStart = w; roomDragOffset = new Vector();
                    CaptureMouse();
                    Hint?.Invoke($"Moving {nb.Scene} on the map (Shift: whole units). Double-click it to edit it.");
                    return;
                }
            }
            if (e.ChangedButton == MouseButton.Left && e.ClickCount == 2 && ShowOverlays && GateAt(pos) is Node gateNode)
            {
                GateOpened?.Invoke(gateNode);
                return;
            }
            if (e.ChangedButton == MouseButton.Left && e.ClickCount == 2 && ShowOverlays && FeatureAt(pos) is EditOp feature)
            {
                FeatureOpened?.Invoke(feature);
                return;
            }
            if (e.ChangedButton == MouseButton.Left && e.ClickCount == 2)
            {
                var w = ToWorld(pos);
                var size = Doc.Scene.sceneSize;
                bool inRoom = size != null && w.X >= 0 && w.Y >= 0 && w.X <= size[0] && w.Y <= size[1];
                var nb = NeighborRooms.FirstOrDefault(r => r.Bounds.Contains(w));
                if (nb != null && !inRoom) { NeighborOpened?.Invoke(nb.Scene); return; }
                if (inRoom && !Keyboard.Modifiers.HasFlag(ModifierKeys.Control) && PickAt(pos, out _) is Node obj && ObjectOpened != null)
                {
                    if (!Selection.Contains(obj)) SetSelection(new[] { obj }, obj);
                    ObjectOpened(obj);
                    return;
                }
            }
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

            var hit = PickAt(pos, out double projection);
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
            dragProjection = projection;
            dragOffset = new Vector();
            CaptureMouse();
            InvalidateVisual();
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            var pos = e.GetPosition(this);
            lastMouse = pos;
            CursorMoved?.Invoke(ToWorld(pos));
            if (IsScaling)
            {
                UpdateScale(pos, Keyboard.Modifiers.HasFlag(ModifierKeys.Shift), Keyboard.Modifiers.HasFlag(ModifierKeys.Alt));
                return;
            }
            if (IsRotating)
            {
                UpdateRotation(pos, Keyboard.Modifiers.HasFlag(ModifierKeys.Shift));
                return;
            }
            if (mode2From != null) { InvalidateVisual(); return; }
            if (RockMouseMove(e, pos)) return;
            if (featureDrag >= 0)
            {
                if (e.LeftButton != MouseButtonState.Pressed || !DragBegun(pos)) return;
                featurePreview = DraggedFeatureRect(ToWorld(pos));
                InvalidateVisual();
                return;
            }
            if (draggingRoom != null)
            {
                roomDragOffset = ToWorld(pos) - roomDragStart;
                if (Keyboard.Modifiers.HasFlag(ModifierKeys.Shift)) roomDragOffset = new Vector(Math.Round(roomDragOffset.X), Math.Round(roomDragOffset.Y));
                InvalidateVisual();
                return;
            }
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
                if (!DragBegun(pos)) return;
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
                if (!DragBegun(pos)) return;   // a click doesn't move the object
                var w = ToWorld(pos);
                dragOffset = (w - dragStartWorld) / dragProjection;
                if (Keyboard.Modifiers.HasFlag(ModifierKeys.Shift)) dragOffset = new Vector(Math.Round(dragOffset.X), Math.Round(dragOffset.Y));
                InvalidateVisual();
                return;
            }
            if (Mode == Tool.Select && !IsRotating && ShowOverlays && ScaleHandleAt(pos) is int sh && sh >= 0)
            {
                Cursor = sh is 0 or 4 ? Cursors.SizeNWSE : sh is 2 or 6 ? Cursors.SizeNESW : sh is 1 or 5 ? Cursors.SizeNS : Cursors.SizeWE;
                ToolTip = ScaleHint;
                return;
            }
            if (Mode == Tool.Select && !IsRotating && ShowOverlays)
            {
                int h = HandleAt(pos);
                if (h >= 0) { Cursor = HandleCursor(h); return; }
                if (FeatureAt(pos) != null) { Cursor = Cursors.SizeAll; return; }
                if (Cursor == Cursors.SizeAll || Cursor == Cursors.SizeNS || Cursor == Cursors.SizeWE || Cursor == Cursors.SizeNWSE || Cursor == Cursors.SizeNESW) Cursor = null;
            }
            SetRotationCursor(pos);
        }

        protected override void OnMouseLeave(MouseEventArgs e)
        {
            base.OnMouseLeave(e);
            if (Mode == Tool.Select && !IsRotating) { Cursor = null; ToolTip = null; }
        }

        protected override void OnLostMouseCapture(MouseEventArgs e)
        {
            base.OnLostMouseCapture(e);
            CancelRotation();
        }

        private static Point Snap(Point p) =>
            Keyboard.Modifiers.HasFlag(ModifierKeys.Shift) ? new Point(Math.Round(p.X * 2) / 2, Math.Round(p.Y * 2) / 2) : p;

        protected override void OnMouseUp(MouseButtonEventArgs e)
        {
            if (RockMouseUp(e)) { e.Handled = true; return; }
            if (IsScaling && e.ChangedButton == MouseButton.Left)
            {
                FinishScale();
                ReleaseMouseCapture();
                e.Handled = true;
                return;
            }
            if (IsRotating)
            {
                if (e.ChangedButton == MouseButton.Left)
                {
                    UpdateRotation(e.GetPosition(this), Keyboard.Modifiers.HasFlag(ModifierKeys.Shift));
                    FinishRotation();
                    ReleaseMouseCapture();
                }
                e.Handled = true;
                return;
            }
            ReleaseMouseCapture();
            if (featureDrag >= 0)
            {
                bool moved = dragStarted && featurePreview != featureStart;
                var f = SelectedFeature; var r = featurePreview;
                featureDrag = -1; dragStarted = false;
                InvalidateVisual();
                if (moved && f != null) FeatureChanged?.Invoke(f, r);
                return;
            }
            if (draggingRoom != null)
            {
                var nb = draggingRoom; var by = roomDragOffset;
                draggingRoom = null; roomDragOffset = new Vector();
                if (by.Length > 0.05) RoomMoved?.Invoke(nb.Scene, new Vector(Math.Round(by.X, 2), Math.Round(by.Y, 2)));
                InvalidateVisual();
                return;
            }
            if (mode2From is Point from2)
            {
                mode2From = null;
                var r = new Rect(SnapTool(ToWorld(from2)), SnapTool(ToWorld(e.GetPosition(this))));
                InvalidateVisual();
                if (r.Width >= 0.5 && r.Height >= 0.5) RectDrawn?.Invoke(Mode, r);
                return;
            }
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
            if (dragPoints != null && Selected != null && !dragStarted)
            {
                dragPoints = null; dragCollider = dragVertex = -1;   // just a click on the point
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
            var screenBox = new Rect(ToScreen(box.TopLeft), ToScreen(box.BottomRight));
            var picked = Doc.Nodes.Where(Pickable)
                .Where(n => { var r = ScreenBounds(n, visibleOnly: ShowPerspective); return !r.IsEmpty && (touching ? screenBox.IntersectsWith(r) : screenBox.Contains(r)); })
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
