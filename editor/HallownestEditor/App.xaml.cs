using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace HallownestEditor
{
    public partial class App : Application
    {
        // HallownestEditor.exe [SCENE]
        // HallownestEditor.exe --snapshot SCENE OUT.png [--hitboxes] [--triggers] [--noart] [--view CX CY PX_PER_UNIT] [--size W H]
        //   renders the room (with saved edits) to a PNG and exits - for automated checks.
        protected override void OnStartup(StartupEventArgs e)
        {
            // an unexpected error is logged and shown instead of closing the editor (the user lost the session to one, 2026-12-07)
            DispatcherUnhandledException += (_, ex) =>
            {
                try { System.IO.File.AppendAllText(System.IO.Path.Combine(Paths.DataDir, "editor", "crash.log"), $"==== {DateTime.Now:yyyy-MM-dd HH:mm:ss}\n{ex.Exception}\n"); } catch { }
                if (Environment.GetCommandLineArgs().Any(a => a.StartsWith("--"))) return;   // test modes: fail as before
                ex.Handled = true;
                MessageBox.Show("Something went wrong, but the editor kept running (details in editor\\crash.log):\n\n" + ex.Exception.Message, "Hallownest Editor", MessageBoxButton.OK, MessageBoxImage.Warning);
            };
            base.OnStartup(e);
            var a = e.Args;
            // --edits FILE (anywhere): use another edits file (tests never touch the user's)
            int ei = Array.IndexOf(a, "--edits");
            if (ei >= 0 && ei + 1 < a.Length)
            {
                Paths.EditsOverride = a[ei + 1];
                a = a.Take(ei).Concat(a.Skip(ei + 2)).ToArray();
            }
            if (a.Length >= 3 && a[0] == "--snapshot")
            {
                int code = 0;
                try { Snapshot(a); }
                catch (Exception ex) { File.WriteAllText(a[2] + ".error.txt", ex.ToString()); code = 1; }
                Shutdown(code);
                return;
            }
            if (a.Length >= 3 && a[0] == "--flat")
            {
                int code = 0;
                try { Neighbors.RenderFlat(a[1], a[2]); }
                catch (Exception ex) { File.WriteAllText(a[2] + ".error.txt", ex.ToString()); code = 1; }
                Shutdown(code);
                return;
            }
            if (a.Length >= 3 && a[0] == "--selftest")
            {
                SelfTestPng = a[2] + ".png";
                File.WriteAllText(a[2], SelfTest(a[1]));
                Shutdown(0);
                return;
            }
            if (a.Length >= 5 && a[0] == "--newroom")   // --newroom NAME W H HOST [between]: what Room > New room does (use with --edits)
            {
                float W = float.Parse(a[2], CultureInfo.InvariantCulture), H = float.Parse(a[3], CultureInfo.InvariantCulture);
                Document.CreateCustomRoom(a[1], new CustomRoomDef { host = a[4], width = W, height = H }, Document.NewRoomOps(a[1], W, H, a.Contains("between")));
                Shutdown(0);
                return;
            }
            if (a.Length >= 4 && a[0] == "--renameroom")   // --renameroom OLD NEW OUT.txt: what Room > Rename room does (use with --edits)
            {
                string result;
                try
                {
                    bool rebuild = Document.RenameCustomRoom(a[1], a[2]);
                    result = $"renamed {a[1]} -> {a[2]}";
                    if (rebuild) result += "; " + RealRoomBuilder.Build(Document.Load(a[2]), s => { }).GetAwaiter().GetResult();
                }
                catch (Exception ex) { result = "FAILED: " + ex.Message; }
                File.WriteAllText(a[3], result);
                Shutdown(0);
                return;
            }
            if (a.Length >= 3 && a[0] == "--buildroom")   // --buildroom NAME OUT.txt: what Room > Build as real room does (use with --edits)
            {
                string result;
                try { result = RealRoomBuilder.Build(Document.Load(a[1]), s => { }).GetAwaiter().GetResult(); }
                catch (Exception ex) { result = "FAILED: " + ex.Message; }
                File.WriteAllText(a[2], result);
                Shutdown(0);
                return;
            }
            if (a.Length >= 2 && a[0] == "--overviews")   // --overviews OUT.txt [all]: fill editor/assets/overviews (missing ones, or every one again)
            {
                var log = new System.Text.StringBuilder();
                bool all = a.Length >= 3 && a[2] == "all";
                foreach (var scene in Paths.ExportedScenes)
                {
                    var sw = System.Diagnostics.Stopwatch.StartNew();
                    string how = !all && Neighbors.HasOverview(scene) ? "kept" : null;
                    if (how == null)
                    {
                        try { Neighbors.RenderFlat(scene, Neighbors.FlatPath(scene)); how = "made"; }
                        catch (Exception ex) { how = "FAILED " + ex.Message; }
                    }
                    log.AppendLine($"{scene,-24} {how} {sw.Elapsed.TotalSeconds:0.0}s");
                }
                File.WriteAllText(a[1], log.ToString());
                Shutdown(0);
                return;
            }
            if (a.Length >= 2 && a[0] == "--library")   // --library OUT.txt: the object library's categories (pictures and special objects)
            {
                Library.Scan();
                var o = new System.Text.StringBuilder();
                o.AppendLine($"{Library.Pictures.Count} pictures ({Library.Pictures.Sum(p => p.Uses.Count)} uses), {Library.Sprites.Count} sprite files, {Library.Specials.Count} special objects ({Library.Specials.Sum(s => s.Uses.Count)} uses), {Library.Imported.Count} imported");
                foreach (var g in Library.Pictures.GroupBy(p => p.Category).OrderByDescending(g => g.Count()))
                    o.AppendLine($"PICTURES {g.Key}: {g.Count()} — " + string.Join(", ", g.OrderByDescending(p => p.Uses.Count).Take(25).Select(p => p.Key)));
                foreach (var g in Library.Specials.GroupBy(p => p.Category).OrderByDescending(g => g.Count()))
                    o.AppendLine($"SPECIAL {g.Key}: {g.Count()} — " + string.Join(", ", g.OrderByDescending(p => p.Uses.Count).Take(25).Select(p => p.Name)));
                File.WriteAllText(a[1], o.ToString());
                Shutdown(0);
                return;
            }
            if (a.Length >= 2 && a[0] == "--reskin")   // --reskin OUT.txt: install reskin.json (next to the edits file) with its pictures, as the Library does
            {
                Library.LoadSprites();
                Reskin.Load();
                File.WriteAllText(a[1], Reskin.Install() + " -> " + Reskin.InstallDir);
                Shutdown(0);
                return;
            }
            if (a.Length >= 3 && a[0] == "--pickshot")   // --pickshot OUT.png STYLE [ROOM X0 Y0 X1 Y1]: the object picker (with a region; env HH_PICK_FROM = the "From" set)
            {
                Library.Scan(); StyleMap.Load();
                var inMap = new HashSet<string>(StyleMap.Data.rows.Where(r => r.cells.Count > 1).SelectMany(r => r.cells.Values.Select(c => c.key)));
                var w = new ObjectPicker(null, a[2], inMap, null, null) { Width = 1280, Height = 800 };
                if (Environment.GetEnvironmentVariable("HH_PICK_FROM") is string pf && pf.Length > 0) w.Loaded += (_, _) => w.TestFrom(pf);
                if (Environment.GetEnvironmentVariable("HH_PICK_CAT") is string pc && pc.Length > 0) w.Loaded += (_, _) => w.TestCategory(pc);
                w.Show();
                var timer = new System.Windows.Threading.DispatcherTimer { Interval = TimeSpan.FromSeconds(double.TryParse(Environment.GetEnvironmentVariable("HH_SHOT_WAIT"), out var ww) ? ww : 3) };
                int step = 0;
                timer.Tick += (_, _) =>
                {
                    try
                    {
                        if (step++ == 0 && a.Length >= 8) { w.TestRegion(a[3], F(a[4]), F(a[5]), F(a[6]), F(a[7])); return; }
                        timer.Stop();
                        var el = (FrameworkElement)w.Content;
                        el.UpdateLayout();
                        var bmp = new RenderTargetBitmap((int)el.ActualWidth, (int)el.ActualHeight, 96, 96, PixelFormats.Pbgra32);
                        bmp.Render(el);
                        var enc = new PngBitmapEncoder(); enc.Frames.Add(BitmapFrame.Create(bmp));
                        using (var f = File.Create(a[1])) enc.Save(f);
                        File.WriteAllText(a[1] + ".thumbs.txt", w.ThumbState);
                        Shutdown(0);
                    }
                    catch (Exception ex) { File.WriteAllText(a[1] + ".error.txt", ex.ToString()); Shutdown(1); }
                };
                timer.Start();
                return;
                static double F(string x) => double.Parse(x, CultureInfo.InvariantCulture);
            }
            if (a.Length >= 3 && a[0] == "--reskinbounds")   // --reskinbounds ROOM OUT.txt: where the editor draws each replaced picture (cropped part), to compare with the game's bridge "reskin"
            {
                Library.LoadSprites(); Reskin.Load();
                var doc = Document.Load(a[1]);
                var o = new System.Text.StringBuilder();
                foreach (var n in doc.Nodes.Where(n => n.renderer?.sprite != null && n.IsVisibleInGame))
                {
                    var main = Reskin.RuleFor(n.renderer.sprite, a[1]);
                    if (main == null) continue;
                    foreach (var (rule, tag) in new[] { (main, n.path) }.Concat((main.parts ?? new List<ReskinPart>()).Select((p, i) => (main.AsRule(p), $"part {i + 1} of {n.path}"))))
                    {
                    var m0 = Reskin.ImageToWorld(n, rule, out _);
                    var meta = Reskin.Meta(rule.to);
                    if (m0 == null || meta == null) continue;
                    var m = m0.Value * n.Delta;
                    var c = rule.crop ?? new float[] { 0, 0, 1, 1 };
                    var pts = new[] { new Point(c[0] * meta.w, (1 - c[1]) * meta.h), new Point(c[2] * meta.w, (1 - c[1]) * meta.h), new Point(c[2] * meta.w, (1 - c[3]) * meta.h), new Point(c[0] * meta.w, (1 - c[3]) * meta.h) }.Select(m.Transform).ToList();
                    o.AppendLine(FormattableString.Invariant($"{tag} {pts.Min(p => p.X):0.00} {pts.Min(p => p.Y):0.00} {pts.Max(p => p.X):0.00} {pts.Max(p => p.Y):0.00}"));
                    }
                }
                File.WriteAllText(a[2], o.ToString());
                Shutdown(0);
                return;
            }
            if (a.Length >= 2 && a[0] == "--reskingeom")   // --reskingeom OUT.json: every replaced object of every exported room (reskin.json next to the edits file): original and replacement placement as pixel->world matrices, colliders - for tools/reskin-geometry.py
            {
                Library.Scan(); Library.LoadSprites(); Reskin.Load();
                static double[] M(Matrix m) => new[] { m.M11, m.M12, m.M21, m.M22, m.OffsetX, m.OffsetY };
                var outRooms = new List<object>();
                foreach (var dir in Directory.GetDirectories(Paths.ExportRoot).OrderBy(x => x))
                {
                    string room = System.IO.Path.GetFileName(dir);
                    if (!File.Exists(System.IO.Path.Combine(dir, "scene.json")) || !Reskin.File_.rules.Any(r => r.AppliesTo(room))) continue;
                    Document doc;
                    try { doc = Document.Load(room); } catch { continue; }
                    var objs = new List<object>();
                    foreach (var n in doc.Nodes.Where(n => n.renderer?.sprite != null && n.IsVisibleInGame))
                    {
                        var rule = Reskin.RuleFor(n.renderer.sprite, room);
                        if (rule == null) continue;
                        var orig = Reskin.ImageToWorld(n, new ReskinRule { from = n.renderer.sprite, to = n.renderer.sprite, fit = "keep" }, out _);
                        var om = Reskin.Meta(n.renderer.sprite);
                        var pics = new[] { rule }.Concat((rule.parts ?? new List<ReskinPart>()).Select(rule.AsRule)).Select(r =>
                        {
                            var m = Reskin.ImageToWorld(n, r, out _); var me = Reskin.Meta(r.to);
                            return new { to = r.to, cat = StyleMap.CategoryOf(r.to), m = m == null ? null : M(m.Value * n.Delta), w = me?.w ?? 0, h = me?.h ?? 0, file = me?.key, crop = r.crop, rot = r.rot, sx = r.sx, sy = r.sy };
                        }).ToList();
                        var cols = Enumerable.Range(0, n.colliders.Count).Where(i => n.colliders[i].enabled && !n.colliders[i].trigger)
                            .Select(i => n.ColliderPoints(i).Select(pt => new[] { pt.X, pt.Y }).ToArray()).ToList();
                        objs.Add(new
                        {
                            path = n.path, from = n.renderer.sprite, cat = StyleMap.CategoryOf(n.renderer.sprite), file = om?.key, w = om?.w ?? 0, h = om?.h ?? 0,
                            m = orig == null ? null : M(orig.Value * n.Delta),
                            z = n.renderer.z, layer = n.renderer.sortingLayer, order = n.renderer.sortingOrder, color = n.renderer.color,
                            note = rule.note, pics, cols,
                        });
                    }
                    var size = doc.Scene.sceneSize;
                    outRooms.Add(new { room, size, objects = objs });
                }
                File.WriteAllText(a[1], System.Text.Json.JsonSerializer.Serialize(outRooms));
                Shutdown(0);
                return;
            }
            if (a.Length >= 4 && a[0] == "--reskinroom")   // --reskinroom ROOM STYLE|Original OUT.txt: as the room view's Style list
            {
                File.WriteAllText(a[3], StyleMap.ReskinRoom(a[1], a[2]));
                Shutdown(0);
                return;
            }
            if (a.Length >= 4 && a[0] == "--areareskin")   // --areareskin AREA STYLE|Original OUT.txt: what Area... > Apply does for every room of the area
            {
                Library.Scan();
                var rooms = StyleMap.ExportedRooms().Where(r => StyleMap.AreaOf(r) == a[1]).ToList();
                File.WriteAllText(a[3], StyleMap.ReskinRooms(rooms, a[2]) + Environment.NewLine + string.Join(",", rooms));
                Shutdown(0);
                return;
            }
            if (a.Length >= 3 && a[0] == "--areashot")   // --areashot OUT.png ROOM [AREA STYLE]: the Area... window
            {
                var w = new AreaReskinWindow(null, a[2], null);
                if (a.Length >= 5) w.TestSelect(a[3], a[4]);
                w.Show();
                var t = new System.Windows.Threading.DispatcherTimer { Interval = TimeSpan.FromSeconds(1.5) };
                t.Tick += (_, _) =>
                {
                    t.Stop();
                    var el = (FrameworkElement)w.Content; el.UpdateLayout();
                    var bmp = new RenderTargetBitmap((int)el.ActualWidth, (int)el.ActualHeight, 96, 96, PixelFormats.Pbgra32); bmp.Render(el);
                    var enc = new PngBitmapEncoder(); enc.Frames.Add(BitmapFrame.Create(bmp));
                    using (var f = File.Create(a[1])) enc.Save(f);
                    Environment.Exit(0);
                };
                t.Start();
                return;
            }
            if (a.Length >= 4 && a[0] == "--importlike")   // --importlike DIR PREFIX OUT.txt: import pictures painted over sprites (DIR/<sprite>.png -> imported/<PREFIX><sprite>, same ppu/pivot)
            {
                Library.LoadSprites();
                var problems = new List<string>();
                var done = Library.ImportLike(a[1], a[2], problems);
                File.WriteAllText(a[3], string.Join(Environment.NewLine, done.Select(d => $"{d.original}\t{d.imported}").Concat(problems.Select(p => "PROBLEM " + p))));
                Shutdown(0);
                return;
            }
            if (a.Length >= 2 && a[0] == "--pictures")   // --pictures OUT.json: every picture's category and the styles it belongs to (for mapping analysis)
            {
                Library.Scan(); StyleMap.Load();
                var styles = StyleMap.StyleNames.ToList();
                var o = Library.AllPictures.ToDictionary(p => p.Key, p => new { cat = p.Category, styles = styles.Where(st => StyleMap.InStyle(p.Key, st)).ToList() });
                File.WriteAllText(a[1], System.Text.Json.JsonSerializer.Serialize(o));
                Shutdown(0);
                return;
            }
            if (a.Length >= 2 && a[0] == "--mergecopies")   // --mergecopies OUT.txt: merge rows that are true copies (nothing lost) in style-map.json and save
            {
                Library.Scan(); StyleMap.Load();
                int before = StyleMap.Data.rows.Count, n = StyleMap.MergeCopies();
                StyleMap.Save();
                File.WriteAllText(a[1], $"{before} -> {StyleMap.Data.rows.Count} rows ({n} merged after loading)");
                Shutdown(0);
                return;
            }
            if (a.Length >= 2 && a[0] == "--inbox")   // --inbox OUT.txt: what the open editor does with editor-inbox.json (import + map), then refresh
            {
                Library.Scan(); StyleMap.Load();
                var m = Inbox.Process() ?? "Inbox: nothing to do";
                File.WriteAllText(a[1], m + " · " + StyleMap.RefreshReskin());
                Shutdown(0);
                return;
            }
            if (a.Length >= 2 && a[0] == "--refresh")   // --refresh OUT.txt: what the room view's ⟳ Refresh does (rebuild + install the reskin from style-map.json)
            {
                File.WriteAllText(a[1], StyleMap.RefreshReskin());
                Shutdown(0);
                return;
            }
            if (a.Length >= 2 && a[0] == "--stylereskin")   // --stylereskin OUT.txt: style-map.json's "Reskin rooms" -> reskin.json, installed (as the dialog's Apply)
            {
                Library.Scan(); StyleMap.Load();
                var rules = StyleMap.Rules();
                File.WriteAllText(a[1], StyleMap.WriteReskin() + Environment.NewLine + string.Join(Environment.NewLine, rules.Select(r => $"{r.from} -> {r.to} rot {r.rot} scale {r.sx}x{r.sy} crop {(r.crop == null ? "-" : string.Join(",", r.crop))} rooms {string.Join(",", r.rooms)} ({r.note})")));
                Shutdown(0);
                return;
            }
            if (a.Length >= 4 && a[0] == "--editshot")   // --editshot OUT.png KEY [UNDERKEY] [ROT SX SY X0 Y0 X1 Y1]: the edit screen
            {
                Library.Scan(); StyleMap.Load();
                var start = new StyleMap.Cell { key = a[2] };
                StyleMap.Cell under = a.Length > 3 && a[3] != "-" ? new StyleMap.Cell { key = a[3] } : null;
                if (a.Length >= 11) { start.rot = float.Parse(a[4], CultureInfo.InvariantCulture); start.sx = float.Parse(a[5], CultureInfo.InvariantCulture); start.sy = float.Parse(a[6], CultureInfo.InvariantCulture);
                                      start.crop = a.Skip(7).Take(4).Select(x => float.Parse(x, CultureInfo.InvariantCulture)).ToArray(); }
                if (Environment.GetEnvironmentVariable("HH_EDIT_MOVE") is string mv && mv.Contains(',')) { start.dx = float.Parse(mv.Split(',')[0], CultureInfo.InvariantCulture); start.dy = float.Parse(mv.Split(',')[1], CultureInfo.InvariantCulture); }
                if (Environment.GetEnvironmentVariable("HH_EDIT_TONE") is string et && et.Split(',').Length >= 3)   // hue,sat,light[,r,g,b]
                {
                    var q = et.Split(',').Select(x => float.Parse(x, CultureInfo.InvariantCulture)).ToArray();
                    start.hue = q[0]; start.sat = q[1]; start.light = q[2];
                    if (q.Length >= 6) start.tint = q.Skip(3).Take(3).ToArray();
                }
                var w = new PngEditWindow(null, start, Environment.GetEnvironmentVariable("HH_EDIT_STYLE") is string es && es.Length > 0 ? es : "Greenpath", under, "Crossroads") { Width = 1200, Height = 900 };
                if (Environment.GetEnvironmentVariable("HH_EDIT_MODE") is string em && em.Length > 0) w.Loaded += (_, _) => w.TestMode(em);
                // HH_EDIT_FLIP=h|v|hv, HH_EDIT_STRETCH=EDGES,DU,DV (screen px; edges 1 left 2 right 4 bottom 8 top): as the toolbar / a handle drag; the result goes to OUT.png.txt
                if (Environment.GetEnvironmentVariable("HH_EDIT_FLIP") is string ef && ef.Length > 0) w.Loaded += (_, _) => { if (ef.Contains('h')) w.TestFlip(true); if (ef.Contains('v')) w.TestFlip(false); };
                if (Environment.GetEnvironmentVariable("HH_EDIT_STRETCH") is string es2 && es2.Split(',').Length == 3) { var q = es2.Split(','); w.ContentRendered += (_, _) => w.TestStretch(int.Parse(q[0]), double.Parse(q[1], CultureInfo.InvariantCulture), double.Parse(q[2], CultureInfo.InvariantCulture)); }
                if (Environment.GetEnvironmentVariable("HH_EDIT_KEYS") is string ek && ek.Length > 0) w.ContentRendered += (_, _) => w.TestKeys(ek);
                if (Environment.GetEnvironmentVariable("HH_EDIT_PART") is string ep && ep.Split(',').Length == 4) { var q = ep.Split(','); w.Loaded += (_, _) => w.TestAddPart(q[0], double.Parse(q[1], CultureInfo.InvariantCulture), double.Parse(q[2], CultureInfo.InvariantCulture), double.Parse(q[3], CultureInfo.InvariantCulture)); }
                w.Show();
                var timer = new System.Windows.Threading.DispatcherTimer { Interval = TimeSpan.FromSeconds(2) };
                timer.Tick += (_, _) =>
                {
                    timer.Stop();
                    var el = (FrameworkElement)w.Content; el.UpdateLayout();
                    var bmp = new RenderTargetBitmap((int)el.ActualWidth, (int)el.ActualHeight, 96, 96, PixelFormats.Pbgra32); bmp.Render(el);
                    var enc = new PngBitmapEncoder(); enc.Frames.Add(BitmapFrame.Create(bmp));
                    using (var f = File.Create(a[1])) enc.Save(f);
                    File.WriteAllText(a[1] + ".txt", w.TestState() + Environment.NewLine + w.TestBorder() + Environment.NewLine + w.TestLayers() + Environment.NewLine + System.Text.Json.JsonSerializer.Serialize(w.Current()));
                    Shutdown(0);
                };
                timer.Start();
                return;
            }
            if (a.Length >= 2 && a[0] == "--thumbtime")   // --thumbtime OUT.txt: how long 100 library thumbnails take to decode
            {
                var sw = System.Diagnostics.Stopwatch.StartNew(); Library.Scan(); long scan = sw.ElapsedMilliseconds; sw.Restart();
                int n = 0; long big = 0;
                foreach (var p in Library.Pictures.Take(100))
                {
                    var path = p.Image; if (path == null || !File.Exists(path)) continue;
                    var t0 = sw.ElapsedMilliseconds;
                    var bmp = new BitmapImage(); bmp.BeginInit(); bmp.UriSource = new Uri(path); bmp.DecodePixelWidth = 80; bmp.CacheOption = BitmapCacheOption.OnLoad; bmp.EndInit(); bmp.Freeze();
                    big = Math.Max(big, sw.ElapsedMilliseconds - t0); n++;
                }
                File.WriteAllText(a[1], $"scan {scan} ms; {n} thumbs in {sw.ElapsedMilliseconds} ms (slowest {big} ms)");
                Shutdown(0); return;
            }
            if (a.Length >= 2 && (a[0] == "--objlib" || a[0] == "--editorshot"))   // --objlib OUT.png [TAB 0-3] [SPRITE] [list|map]; --editorshot OUT.png [world|room SCENE]
            {
                Window w;
                if (a[0] == "--objlib") { var ow = ObjectLibraryWindow.Open(); ow.WindowState = WindowState.Normal; ow.Width = 1700; ow.Height = 980; w = ow; }
                else { var mw = new MainWindow(a.Length >= 4 ? a[3] : null) { WindowState = WindowState.Normal, Width = 1700, Height = 980 }; mw.Show(); w = mw; }
                var timer = new System.Windows.Threading.DispatcherTimer { Interval = TimeSpan.FromSeconds(a[0] == "--objlib" ? 14 : 12) };
                int stage = 0;
                timer.Tick += (_, _) =>
                {
                    try
                    {
                        if (stage == 0 && w is ObjectLibraryWindow ow0 && !ow0.Ready) return;   // the library is still loading
                        if (stage == 0 && w is ObjectLibraryWindow o)
                        {
                            o.TestSetup(a.Length >= 3 ? int.Parse(a[2]) : 0, a.Length >= 4 && a[3] != "-" ? a[3] : null, a.Length >= 5 ? a[4] : null);
                            stage = 1; timer.Interval = TimeSpan.FromSeconds(double.TryParse(Environment.GetEnvironmentVariable("HH_SHOT_WAIT"), out var sw) ? sw : 4); return;
                        }
                        if (stage == 0 && w is MainWindow m && a.Length >= 3 && a[2] == "room") { m.TestLeaveWorld(); stage = 1; timer.Interval = TimeSpan.FromSeconds(4); return; }
                        timer.Stop();
                        var el = (FrameworkElement)w.Content;
                        var bmp = new RenderTargetBitmap((int)el.ActualWidth, (int)el.ActualHeight, 96, 96, PixelFormats.Pbgra32);
                        bmp.Render(el);
                        var enc = new PngBitmapEncoder(); enc.Frames.Add(BitmapFrame.Create(bmp));
                        using (var f = File.Create(a[1])) enc.Save(f);
                        if (w is MainWindow mm2) File.WriteAllText(a[1] + ".txt", mm2.TestRenderTiming());
                    }
                    catch (Exception ex) { File.WriteAllText(a[1] + ".err.txt", ex.ToString()); }
                    Shutdown(0);
                };
                timer.Start();
                return;
            }
            if (a.Length >= 2 && a[0] == "--libshot")   // --libshot OUT.png [map|pictures|special] [NAME]: the Library window (NAME selected)
            {
                var w = new LibraryWindow(null, null) { Width = 1280, Height = 820 };
                w.Show();
                var timer = new System.Windows.Threading.DispatcherTimer { Interval = TimeSpan.FromSeconds(8) };
                timer.Tick += (_, _) =>
                {
                    timer.Stop();
                    try
                    {
                        string[] tabsNames = { "map", "pictures", "special" };
                        bool named = a.Length >= 3 && tabsNames.Contains(a[2]);
                        w.ShowTab(named ? Array.IndexOf(tabsNames, a[2]) : 1);
                        // map tab test hooks (env): HH_MAP_STYLES=LEFT|RIGHT, HH_MAP_WHERE=row index
                        if (Environment.GetEnvironmentVariable("HH_MAP_STYLES") is string ms && ms.Contains('|')) w.Map?.TestStyles(ms.Split('|')[0], ms.Split('|')[1]);
                        if (int.TryParse(Environment.GetEnvironmentVariable("HH_MAP_WHERE"), out var wi)) w.Map?.TestWhere(wi);
                        if (Environment.GetEnvironmentVariable("HH_MAP_GOTO") is string mg && mg.Contains('|')) w.ShowObject(mg.Split('|')[0], mg.Split('|')[1]);   // KEY|ROOM: as a double-click in the room view
                        if (double.TryParse(Environment.GetEnvironmentVariable("HH_WHERE_ZOOM"), NumberStyles.Float, CultureInfo.InvariantCulture, out var wz)) w.Map?.TestZoom(wz, Environment.GetEnvironmentVariable("HH_WHERE_HIDE") == "1");
                        string pick = a.Length >= 4 ? a[3] : a.Length >= 3 && !named ? a[2] : null;
                        if (pick != null) w.SelectName(pick);
                        var t2 = new System.Windows.Threading.DispatcherTimer { Interval = TimeSpan.FromSeconds(4) };
                        t2.Tick += (_, _) =>
                        {
                            t2.Stop();
                            var el = (FrameworkElement)w.Content;
                            el.UpdateLayout();
                            var bmp = new RenderTargetBitmap((int)el.ActualWidth, (int)el.ActualHeight, 96, 96, PixelFormats.Pbgra32);
                            bmp.Render(el);
                            var enc = new PngBitmapEncoder(); enc.Frames.Add(BitmapFrame.Create(bmp));
                            using (var f = File.Create(a[1])) enc.Save(f);
                            Shutdown(0);
                        };
                        t2.Start();
                    }
                    catch (Exception ex) { File.WriteAllText(a[1] + ".error.txt", ex.ToString()); Shutdown(1); }
                };
                timer.Start();
                return;
            }
            if (a.Length >= 2 && a[0] == "--worldshot")   // --worldshot OUT.png [CX CY ZOOM] [--size W H]: the world map (existing room pictures only)
            {
                try
                {
                    int si = Array.IndexOf(a, "--size");
                    int w = si > 0 ? int.Parse(a[si + 1]) : 1600, h = si > 0 ? int.Parse(a[si + 2]) : 1000;
                    var v = new WorldView { Synchronous = true, Width = w, Height = h };
                    v.RenderTo(w, h);
                    if (a.Length >= 5 && a[2] != "--size") v.LookAt(new Point(double.Parse(a[2], CultureInfo.InvariantCulture), double.Parse(a[3], CultureInfo.InvariantCulture)), double.Parse(a[4], CultureInfo.InvariantCulture));
                    else v.Fit();
                    var enc = new PngBitmapEncoder(); enc.Frames.Add(BitmapFrame.Create(v.RenderTo(w, h)));
                    using (var f = File.Create(a[1])) enc.Save(f);
                    File.WriteAllText(a[1] + ".rooms.txt", string.Join(Environment.NewLine, MapLayout.Positions.OrderBy(kv => kv.Key).Select(kv => $"{kv.Key} {kv.Value.X:0.#} {kv.Value.Y:0.#} {MapLayout.Room(kv.Key)?.w:0.#}x{MapLayout.Room(kv.Key)?.h:0.#}")));
                    if (Array.IndexOf(a, "--bench") > 0)
                    {
                        // frames and mouse moves (hover hit tests) per second, as the app does them
                        var sw = System.Diagnostics.Stopwatch.StartNew();
                        for (int i = 0; i < 20; i++) v.RenderTo(w, h);
                        double frame = sw.Elapsed.TotalMilliseconds / 20;
                        sw.Restart();
                        for (int i = 0; i < 200; i++) v.TestHover(new Point(w * (i % 20) / 20.0, h * (i / 20) / 10.0));
                        double hover = sw.Elapsed.TotalMilliseconds / 200;
                        File.WriteAllText(a[1] + ".bench.txt", $"frame {frame:0.0} ms, mouse move {hover:0.00} ms");
                    }
                }
                catch (Exception ex) { File.WriteAllText(a[1] + ".error.txt", ex.ToString()); }
                Shutdown(0);
                return;
            }
            if (a.Length >= 3 && a[0] == "--uishot")   // --uishot SCENE OUT.png: the whole window (and OUT_view.png: the View menu)
            {
                var w = new MainWindow(a[1]) { Width = 1680, Height = 980 };
                w.Show();
                var timer = new System.Windows.Threading.DispatcherTimer { Interval = TimeSpan.FromSeconds(6) };
                timer.Tick += (_, _) =>
                {
                    timer.Stop();
                    try
                    {
                        void Save(FrameworkElement el, string path)
                        {
                            el.UpdateLayout();
                            var bmp = new RenderTargetBitmap((int)el.ActualWidth, (int)el.ActualHeight, 96, 96, PixelFormats.Pbgra32);
                            bmp.Render(el);
                            var enc = new PngBitmapEncoder(); enc.Frames.Add(BitmapFrame.Create(bmp));
                            using var f = File.Create(path); enc.Save(f);
                        }
                        Save((FrameworkElement)w.Content, a[2]);
                        w.ViewMenuButton.IsChecked = true;
                        w.Dispatcher.Invoke(() => { }, System.Windows.Threading.DispatcherPriority.Render);
                        var popup = LogicalTreeHelper.GetChildren((DependencyObject)LogicalTreeHelper.GetParent(w.ViewMenuButton)).OfType<System.Windows.Controls.Primitives.Popup>().First();
                        Save((FrameworkElement)popup.Child, Path.ChangeExtension(a[2], null) + "_view.png");
                    }
                    catch (Exception ex) { File.WriteAllText(a[2] + ".error.txt", ex.ToString()); }
                    Environment.Exit(0);   // not Shutdown: closing the window could ask "unsaved edits, quit anyway?" with nobody to answer
                };
                timer.Start();
                return;
            }
            new MainWindow(a.Length > 0 ? a[0] : null).Show();
        }

        // Item handles: a click doesn't move anything; the right handle resizes; the outline moves; undo restores.
        private static string ItemDragSelfTest(Document doc)
        {
            var log = new System.Text.StringBuilder();
            var map = new MapView { Doc = doc, Width = 900, Height = 500 };
            map.RenderTo(900, 500); map.Refresh();
            map.LookAt(new Point(100, 30), 40); map.RenderTo(900, 500);
            doc.AddOps(new List<EditOp> { new() { op = "darkness", id = "dtest", level = 2, x0 = 96, y0 = 27, x1 = 104, y1 = 33 } }, "darkness");
            var item = doc.Ops.Last();
            map.FeatureChanged += (f, r) =>
            {
                var c = new EditOp { op = f.op, id = f.id, level = f.level, x0 = MapView.R(r.Left), y0 = MapView.R(r.Top), x1 = MapView.R(r.Right), y1 = MapView.R(r.Bottom) };
                doc.ReplaceOp(f, c); item = c;
            };
            bool small = !map.TestDragBegins(new Point(300, 200), new Point(303, 202)), big = map.TestDragBegins(new Point(300, 200), new Point(308, 200));
            log.AppendLine($"drag threshold: 3 px is a click={small}, 8 px is a drag={big}" + (small && big ? "   OK" : "   WRONG"));

            bool noHandlesUnselected = map.TestHandleAt(map.TestHandles(item)[3]) == -1;
            map.SelectedFeature = item;
            var h = map.TestHandles(item);
            bool found = noHandlesUnselected && map.TestHandleAt(h[3]) == 3 && map.TestFeatureAt(new Point((h[0].X + h[2].X) / 2, h[0].Y + 2)) == item;
            map.TestFeatureDrag(item, 3, h[3], h[3] + new Vector(3, 0));   // a click on the handle
            bool clickKept = item.x1 == 104;
            map.TestFeatureDrag(item, 3, h[3], h[3] + new Vector(80, 0));   // 80 px at 40 px/unit = 2 units
            bool resized = Math.Abs((item.x1 ?? 0) - 106) < 0.01 && item.x0 == 96 && item.y0 == 27 && item.y1 == 33;
            log.AppendLine($"item handle: found={found}, click keeps it={clickKept}, right handle +2 -> x1 {item.x1}" + (found && clickKept && resized ? "   OK" : "   WRONG"));

            var top = map.TestHandles(item)[1];
            map.TestFeatureDrag(item, 1, top, top + new Vector(0, -40));   // top edge up 1 unit
            bool taller = Math.Abs((item.y1 ?? 0) - 34) < 0.01 && item.y0 == 27;
            var mid = map.TestHandles(item)[1] + new Vector(30, 0);
            map.TestFeatureDrag(item, 8, mid, mid + new Vector(-40, 40));   // move: 1 left, 1 down
            bool moved = Math.Abs((item.x0 ?? 0) - 95) < 0.01 && Math.Abs((item.y0 ?? 0) - 26) < 0.01 && Math.Abs((item.x1 ?? 0) - 105) < 0.01;
            log.AppendLine($"item top edge up -> y1 {item.y1}; moved -> ({item.x0}, {item.y0})..({item.x1}, {item.y1})" + (taller && moved ? "   OK" : "   WRONG"));
            doc.Undo(); doc.Undo(); doc.Undo();
            var back = doc.Ops.LastOrDefault(o => o.id == "dtest");
            bool undone = back != null && back.x0 == 96 && back.x1 == 104 && back.y1 == 33;
            log.AppendLine($"item undo x3 -> ({back?.x0}, {back?.y0})..({back?.x1}, {back?.y1})" + (undone ? "   OK" : "   WRONG"));
            doc.ClearOps();
            return log.ToString();
        }

        // Scale handles: a corner zooms evenly from the opposite corner, an edge stretches one way, undo restores.
        // World map: connect two gates of different rooms both ways, undo/redo, reset to the game's own, move a room,
        // and refuse an undo after the file changed elsewhere. Writes only the fixture (--edits) and its map-pins.json.
        private static string WorldSelfTest()
        {
            var log = new System.Text.StringBuilder();
            void Check(string d, bool ok) => log.AppendLine(d + (ok ? "   OK" : "   WRONG"));
            string F() => File.Exists(Paths.EditsFile) ? File.ReadAllText(Paths.EditsFile) : null;
            MapLayout.ResetCache();
            var rooms = MapLayout.Rooms;
            MapLayout.GateRect G(string room, string side) => rooms.TryGetValue(room, out var r) ? r.gates.FirstOrDefault(g => g.madeId == null && g.Side == side && !g.Edited) : null;
            var a = G("Tutorial_01", "right") ?? G("Tutorial_01", "left");
            var b = G("Crossroads_01", "left") ?? G("Crossroads_01", "right");
            if (a == null || b == null) return log.AppendLine("world map: no two unchanged gates found   WRONG").ToString();
            string original = F();
            log.AppendLine($"world: {rooms.Count} rooms, {rooms.Values.Sum(r => r.gates.Count)} gates; test gates Tutorial_01:{a.name} and Crossroads_01:{b.name}");
            WorldEdits.Connect("Tutorial_01", a, "Crossroads_01", b, bothWays: true);
            var a1 = MapLayout.Room("Tutorial_01").gates.First(g => g.path == a.path);
            var b1 = MapLayout.Room("Crossroads_01").gates.First(g => g.path == b.path);
            Check($"world connect: {a.name} -> {a1.target}:{a1.entry}, {b.name} -> {b1.target}:{b1.entry}",
                  a1.target == "Crossroads_01" && a1.entry == b.name && b1.target == "Tutorial_01" && b1.entry == a.name && a1.Edited && b1.Edited);
            string connected = F();
            WorldEdits.Undo();
            Check("world undo: edits file back to the original text", F() == original);
            WorldEdits.Redo();
            Check("world redo: connected again", F() == connected);
            WorldEdits.ResetToGame("Tutorial_01", MapLayout.Room("Tutorial_01").gates.First(g => g.path == a.path));
            WorldEdits.ResetToGame("Crossroads_01", MapLayout.Room("Crossroads_01").gates.First(g => g.path == b.path));
            var a2 = MapLayout.Room("Tutorial_01").gates.First(g => g.path == a.path);
            var ops = Document.ReadEdits();
            bool noRetarget = !(ops.rooms.GetValueOrDefault("Tutorial_01")?.edits ?? new()).Any(o => o.op == "retarget" && o.path == a.path);
            Check($"world reset to game: {a.name} -> {a2.target}:{a2.entry}, reroute removed={noRetarget}", !a2.Edited && noRetarget);
            WorldEdits.Undo(); WorldEdits.Undo(); WorldEdits.Undo();
            Check("world undo x3: original text", F() == original);

            var p0 = MapLayout.Positions["Crossroads_01"];
            WorldEdits.MoveRoom("Crossroads_01", p0 + new Vector(5, -2));
            var p1 = MapLayout.Positions["Crossroads_01"];
            WorldEdits.Undo();
            var p2 = MapLayout.Positions["Crossroads_01"];
            Check($"world move room: ({p0.X:0.##},{p0.Y:0.##}) -> ({p1.X:0.##},{p1.Y:0.##}), undo -> ({p2.X:0.##},{p2.Y:0.##})", (p1 - p0 - new Vector(5, -2)).Length < 0.01 && (p2 - p0).Length < 0.01);
            WorldEdits.Redo();
            Check("world redo move", (MapLayout.Positions["Crossroads_01"] - p1).Length < 0.01);
            WorldEdits.Undo();

            // a room drawn on the map: made at that place with a U of rock, and undo takes it (and its export) away
            {
                string nm = "HH_WorldTest" + DateTime.Now.Ticks % 100000;
                string dir = Path.Combine(Paths.ExportRoot, nm);
                string beforeRoom = F();
                WorldEdits.CreateRoom(nm, new CustomRoomDef { host = "Crossroads_07", width = 40, height = 20 }, Document.DrawnRoomOps(nm, 40, 20), new Point(500, 300));
                var made = Document.ReadEdits();
                var rock = made.rooms.GetValueOrDefault(nm)?.edits?.FirstOrDefault(o => o.op == "solid");
                bool placed = MapLayout.Positions.TryGetValue(nm, out var at) && (at - new Point(500, 300)).Length < 0.01;
                Check($"world new room: defined={made.customRooms.ContainsKey(nm)}, export={Directory.Exists(dir)}, at ({at.X},{at.Y}), rock U with {rock?.points?.Length} points",
                      made.customRooms.ContainsKey(nm) && Directory.Exists(dir) && placed && rock?.points?.Length == 8);
                WorldEdits.Undo();
                Check($"world undo new room: gone from the file={!Document.ReadEdits().customRooms.ContainsKey(nm)}, export removed={!Directory.Exists(dir)}, edits as before={F() == beforeRoom}",
                      !Document.ReadEdits().customRooms.ContainsKey(nm) && !Directory.Exists(dir) && F() == beforeRoom && !MapLayout.Positions.ContainsKey(nm));
                WorldEdits.Redo();
                Check("world redo new room: back with its export", Document.ReadEdits().customRooms.ContainsKey(nm) && Directory.Exists(dir));
                WorldEdits.Undo();
                if (Directory.Exists(dir) && !Document.ReadEdits().customRooms.ContainsKey(nm)) Directory.Delete(dir, true);
            }

            WorldEdits.Connect("Tutorial_01", a, "Crossroads_01", b, bothWays: false);
            File.WriteAllText(Paths.EditsFile, F() + " ");   // changed elsewhere (e.g. a room saved)
            string msg = WorldEdits.Undo();
            Check($"world undo after an outside change refused: \"{msg}\"", msg.StartsWith("Can't undo") && F().EndsWith(" "));
            File.WriteAllText(Paths.EditsFile, original);
            MapLayout.ResetCache();
            return log.ToString();
        }

        // Rock drawn on the tile grid joins the rock it touches into one shape (one undo step); a ring doesn't (it
        // would need a hole); the shape's outline is what selects it; moving one of its points.
        private static string RockSelfTest(Document doc)
        {
            var log = new System.Text.StringBuilder();
            void Check(string d, bool ok) => log.AppendLine(d + (ok ? "   OK" : "   WRONG"));
            int before = doc.Ops.Count;
            var a = new EditOp { op = "solid", id = doc.NewFeatureId("r"), x0 = 100, y0 = 50, x1 = 104, y1 = 52 };
            doc.AddOp(a);
            var (joined, outline) = RockShapes.MergeDrawn(doc.Features.Where(f => f.op == "solid"), new Rect(104, 50, 2, 6));
            Check($"rock merge: joins {joined.Count} rock, outline {outline?.Length} points (an L has 6)", joined.Count == 1 && joined[0] == a && outline?.Length == 6);
            var merged = new EditOp { op = "solid", id = a.id };
            RockShapes.SetOutline(merged, outline);
            doc.ReplaceOps(joined, merged);
            bool one = doc.Features.Count(f => f.op == "solid" && f.id == a.id) == 1 && doc.Features.Contains(merged) && !doc.Features.Contains(a);
            var r = Document.OpRect(merged);
            Check($"rock merged: one item {Document.Summary(merged)}, box ({r.Left},{r.Top})..({r.Right},{r.Bottom})", one && r.Left == 100 && r.Right == 106 && r.Top == 50 && r.Bottom == 56);
            var (far, farOutline) = RockShapes.MergeDrawn(doc.Features.Where(f => f.op == "solid"), new Rect(120, 50, 2, 2));
            Check("rock apart: drawn away from it joins nothing", far.Count == 0 && farOutline == null);
            var ring = new HashSet<(int x, int y)>();
            for (int x = 0; x < 5; x++) for (int y = 0; y < 5; y++) if (x == 0 || y == 0 || x == 4 || y == 4) ring.Add((x, y));
            Check("rock ring: not one shape (would need a hole)", RockShapes.TraceTiles(ring) == null);

            var m = new MapView { Doc = doc, Width = 800, Height = 600 };
            m.RenderTo(800, 600); m.Refresh(); m.LookAt(new Point(103, 53), 40); m.RenderTo(800, 600);
            var edgeMid = m.TestToScreen(new Point(106, 53));   // middle of the L's long right side
            var inside = m.TestToScreen(new Point(101, 51));
            Check($"rock pick: its outline selects it, the inside doesn't", m.TestFeatureAt(edgeMid) == merged && m.TestFeatureAt(inside) != merged);

            EditOp shaped = null;
            m.RockShapeChanged += (f, pts) => { shaped = new EditOp { op = "solid", id = f.id }; RockShapes.SetOutline(shaped, pts); doc.ReplaceOp(f, shaped); };
            var p0 = RockShapes.Outline(merged)[0];
            m.TestAnchorDrag(merged, 0, new Point(p0.X - 1.5, p0.Y - 0.5));
            var q = shaped == null ? new Point(double.NaN, 0) : RockShapes.Outline(shaped)[0];
            Check($"rock point moved: ({p0.X},{p0.Y}) -> ({q.X},{q.Y})", shaped != null && Math.Abs(q.X - (p0.X - 1.5)) < 1e-3 && Math.Abs(q.Y - (p0.Y - 0.5)) < 1e-3);
            doc.Undo();
            Check("rock undo point move", doc.Features.Contains(merged) && !doc.Features.Contains(shaped));
            doc.Undo();
            Check("rock undo merge: the first block is back", doc.Features.Contains(a) && !doc.Features.Contains(merged));
            doc.Redo();
            Check("rock redo merge", doc.Features.Contains(merged) && !doc.Features.Contains(a));
            doc.Undo(); doc.Undo();
            Check("rock cleanup", doc.Ops.Count == before);
            return log.ToString();
        }

        private static string ScaleSelfTest(Document doc)
        {
            var log = new System.Text.StringBuilder();
            var map = new MapView { Doc = doc, Width = 900, Height = 500 };
            map.RenderTo(900, 500); map.Refresh();
            var plat = doc.Find("_Scenery/plat_float_05");
            map.LookAt(plat.EffPos, 60); map.RenderTo(900, 500);
            map.Selected = plat; map.Selection = new List<Node> { plat };
            double sx0 = plat.EffSx, sy0 = plat.EffSy;
            var b0 = map.TestScreenBounds(plat);
            // bottom-right corner dragged outwards by its own diagonal: twice the size, top-left stays put
            var ops = map.TestScale(4, new Vector(b0.Width, b0.Height));
            doc.AddOps(ops, "scale");
            var b1 = map.TestScreenBounds(plat);
            bool even = Math.Abs(plat.EffSx / sx0 - 2) < 0.02 && Math.Abs(plat.EffSy / sy0 - 2) < 0.02;
            bool anchored = Math.Abs(b1.Left - b0.Left) < 1.5 && Math.Abs(b1.Top - b0.Top) < 1.5;
            log.AppendLine($"scale corner: x{plat.EffSx / sx0:0.##} / x{plat.EffSy / sy0:0.##}, top-left moved ({b1.Left - b0.Left:0.#}, {b1.Top - b0.Top:0.#}) px" + (even && anchored ? "   OK" : "   WRONG"));
            // right edge: wider only
            var b2 = map.TestScreenBounds(plat);
            ops = map.TestScale(3, new Vector(-b2.Width / 2, 0));
            doc.AddOps(ops, "scale");
            bool oneWay = Math.Abs(plat.EffSx / sx0 - 1) < 0.02 && Math.Abs(plat.EffSy / sy0 - 2) < 0.02;
            log.AppendLine($"scale edge: x{plat.EffSx / sx0:0.##} / x{plat.EffSy / sy0:0.##}" + (oneWay ? "   OK" : "   WRONG"));
            doc.Undo(); doc.Undo();
            plat = doc.Find("_Scenery/plat_float_05");
            bool back = Math.Abs(plat.EffSx - sx0) < 1e-4 && Math.Abs(plat.EffSy - sy0) < 1e-4;
            log.AppendLine($"scale undo x2: back to ({plat.EffSx:0.###}, {plat.EffSy:0.###})" + (back ? "   OK" : "   WRONG"));
            map.Selected = null; map.Selection = new List<Node>();
            return log.ToString();
        }

        private static string SelfTestPng;
        private static Point? CarveSpot;

        private static void LoadNeighborsSync(MapView map, Document doc)
        {
            map.NeighborRooms = Neighbors.Find(doc);
            foreach (var nb in map.NeighborRooms) nb.Image = Neighbors.FlatImage(nb.Scene).GetAwaiter().GetResult();
        }

        // Undo/redo of grouped actions and hitbox point editing, without saving anything.
        private static string SelfTest(string scene)
        {
            var doc = Document.Load(scene);
            var log = new System.Text.StringBuilder();
            var nodes = new[] { "_Scenery/plat_float_05", "_Scenery/plat_float_09", "_Scenery/plat_float_18" }.Select(doc.Find).ToList();
            string Pos() => string.Join(" ", nodes.Select(n => $"({n.EffPos.X:0.##},{n.EffPos.Y:0.##})"));
            var start = Pos();
            int baseOps = doc.Ops.Count;
            log.AppendLine("start   " + start);
            doc.AddOps(nodes.Select(n => new EditOp { op = "transform", path = n.path, x = (float)n.EffPos.X + 2, y = (float)n.EffPos.Y }).ToList(), "move");
            nodes = nodes.Select(n => doc.Find(n.path)).ToList();
            var moved = Pos();
            log.AppendLine("moved   " + moved + $"   ops {doc.Ops.Count - baseOps}");
            for (int i = 0; i < 2; i++)
            {
                doc.AddOps(nodes.Select(n => new EditOp { op = "transform", path = n.path, x = (float)n.EffPos.X + 0.1f, y = (float)n.EffPos.Y }).ToList(), "nudge");
                nodes = nodes.Select(n => doc.Find(n.path)).ToList();
            }
            log.AppendLine("nudged  " + Pos() + $"   ops {doc.Ops.Count - baseOps}");
            doc.Undo(); nodes = nodes.Select(n => doc.Find(n.path)).ToList();
            log.AppendLine("undo 1  " + Pos() + (Pos() == moved ? "   OK (both nudges undone together)" : "   WRONG"));
            doc.Undo(); nodes = nodes.Select(n => doc.Find(n.path)).ToList();
            log.AppendLine("undo 2  " + Pos() + (Pos() == start ? "   OK (whole group move undone)" : "   WRONG"));
            doc.Redo(); nodes = nodes.Select(n => doc.Find(n.path)).ToList();
            log.AppendLine("redo    " + Pos() + (Pos() == moved ? "   OK (group move back)" : "   WRONG"));
            doc.ClearOps();

            // move a group, delete one, undo: the delete is taken back first, the move stays
            {
                var a = doc.Find("_Scenery/plat_float_05"); var b = doc.Find("_Scenery/plat_float_09");
                var a0 = a.EffPos; var b0 = b.EffPos;
                doc.AddOps(new List<EditOp> {
                    new() { op = "transform", path = a.path, x = (float)a0.X + 3, y = (float)a0.Y },
                    new() { op = "transform", path = b.path, x = (float)b0.X + 3, y = (float)b0.Y } }, "move");
                doc.AddOps(new List<EditOp> { new() { op = "delete", path = b.path } }, "delete");
                doc.Undo();
                a = doc.Find(a.path); b = doc.Find(b.path);
                bool ok1 = !b.Deleted && Math.Abs(b.EffPos.X - (b0.X + 3)) < 0.01 && Math.Abs(a.EffPos.X - (a0.X + 3)) < 0.01;
                log.AppendLine($"del+undo normal: deleted={b.Deleted}, both still moved={ok1}" + (ok1 ? "   OK" : "   WRONG"));
                doc.ClearOps();

                // the same with copies made by edits (deleting one removes its edits - now undoable)
                doc.AddOps(new List<EditOp> {
                    new() { op = "clone", from = a.path, id = "c1", x = 120, y = 30 },
                    new() { op = "clone", from = b.path, id = "c2", x = 124, y = 30 } }, "clone");
                doc.AddOps(new List<EditOp> {
                    new() { op = "transform", path = "@c1", x = 121, y = 31 },
                    new() { op = "transform", path = "@c2", x = 125, y = 31 } }, "move");
                doc.RemoveOps(doc.Ops.Where(o => (o.op == "clone" && o.id == "c2") || (o.path ?? "").StartsWith("@c2")).ToList());
                bool gone = doc.Find("@c2") == null;
                doc.Undo();
                var c1 = doc.Find("@c1"); var c2 = doc.Find("@c2");
                bool ok2 = gone && c2 != null && Math.Abs(c2.EffPos.X - 125) < 0.01 && Math.Abs(c1.EffPos.X - 121) < 0.01;
                log.AppendLine($"del+undo clone: removed={gone}, back after undo at ({c2?.EffPos.X:0.##}), other still moved={Math.Abs(c1.EffPos.X - 121) < 0.01}" + (ok2 ? "   OK" : "   WRONG"));
                doc.Redo();
                bool ok3 = doc.Find("@c2") == null && Math.Abs(doc.Find("@c1").EffPos.X - 121) < 0.01;
                log.AppendLine($"redo clone delete: removed again={doc.Find("@c2") == null}" + (ok3 ? "   OK" : "   WRONG"));
                doc.ClearOps();
            }

            // hitbox: box -> polygon, add a point, remove one, undo
            var plat = doc.Find("_Scenery/plat_float_18");
            float[][] P(IEnumerable<Point> pts) => pts.Select(p => new[] { (float)p.X, (float)p.Y }).ToArray();
            log.AppendLine($"hitbox  {plat.ColliderKind(0)} {plat.ColliderPoints(0).Length} points");
            doc.AddOp(new EditOp { op = "collider", path = plat.path, index = 0, shape = "polygon", points = P(plat.ColliderPoints(0)) });
            plat = doc.Find(plat.path);
            log.AppendLine($"convert {plat.ColliderKind(0)} {plat.ColliderPoints(0).Length} points" + (plat.ColliderKind(0) == "PolygonCollider2D" ? "   OK" : "   WRONG"));
            var pts = plat.ColliderPoints(0).ToList();
            pts.Insert(3, new Point(150.9, 17.6));                     // a peak on the top edge
            doc.AddOp(new EditOp { op = "collider", path = plat.path, index = 0, points = P(pts) });
            plat = doc.Find(plat.path);
            log.AppendLine($"insert  {plat.ColliderPoints(0).Length} points" + (plat.ColliderPoints(0).Length == 5 ? "   OK" : "   WRONG"));
            var map = new MapView { Doc = doc, ShowHitboxes = true, Width = 900, Height = 500 };
            map.Images.Synchronous = true;
            map.RenderTo(900, 500); map.Refresh(); map.Selected = plat; map.Selection = new List<Node> { plat };
            map.LookAt(new Point(151, 17), 120); map.RenderTo(900, 500);
            var enc = new PngBitmapEncoder(); enc.Frames.Add(BitmapFrame.Create(map.RenderTo(900, 500)));
            using (var f = File.Create(SelfTestPng)) enc.Save(f);
            pts.RemoveAt(3);
            doc.AddOp(new EditOp { op = "collider", path = plat.path, index = 0, points = P(pts) });
            plat = doc.Find(plat.path);
            log.AppendLine($"remove  {plat.ColliderPoints(0).Length} points" + (plat.ColliderPoints(0).Length == 4 ? "   OK" : "   WRONG"));
            doc.Undo(); doc.Undo(); doc.Undo();
            plat = doc.Find(plat.path);
            log.AppendLine($"undo x3 {plat.ColliderKind(0)}" + (plat.ColliderKind(0) == "BoxCollider2D" ? "   OK (back to the box)" : "   WRONG"));

            // carve a tunnel into solid rock near the exit to Dirtmouth, add a transition at its end, split a line
            (int, int)? spot = null;
            for (int y = 60; y >= 40 && spot == null; y--)
                for (int x = 185; x >= 160 && spot == null; x--)
                    if (Enumerable.Range(0, 8).All(dx => Enumerable.Range(0, 3).All(dy => doc.Solid.Contains((x + dx, y + dy))))) spot = (x, y);
            if (spot is (int sx, int sy))
            {
                int wallsBefore = doc.CarveWalls.Count;
                doc.AddOp(new EditOp { op = "carve", x0 = sx, y0 = sy, x1 = sx + 8, y1 = sy + 3 });
                log.AppendLine($"carve   at ({sx},{sy}) 8x3: {doc.CutPieces.Count} hitboxes cut, {doc.CarveWalls.Count} new wall pieces" + (doc.CarveWalls.Count > 0 ? "   OK" : "   WRONG (no walls)"));
                doc.AddOp(new EditOp { op = "gate", id = "g1", name = "right2", x0 = sx + 7, y0 = sy, x1 = sx + 8, y1 = sy + 3, target = "Town", entry = "left2" });
                var gate = doc.Find("@g1");
                log.AppendLine($"gate    {gate?.name} -> {gate?.gate?.targetScene}:{gate?.gate?.entryPoint}" + (gate != null ? "   OK" : "   WRONG"));
                CarveSpot = new Point(sx + 4, sy + 1.5);
            }
            else log.AppendLine("carve   no 8x3 solid block found near the exit - skipped");
            var line = doc.Nodes.FirstOrDefault(n => n.colliders.Count > 0 && n.ColliderKind(0) == "EdgeCollider2D" && n.ColliderPoints(0).Length > 4 && n.colliders[0].layer == "Terrain");
            if (line != null)
            {
                int before = line.colliders.Count, len = line.ColliderPoints(0).Length;
                doc.AddOp(new EditOp { op = "split", path = line.path, index = 0, at = 2 });
                line = doc.Find(line.path);
                log.AppendLine($"split   {line.path} #0 ({len} points) -> {line.ColliderPoints(0).Length} + {line.ColliderPoints(line.colliders.Count - 1).Length} points" +
                               (line.colliders.Count == before + 1 && line.ColliderPoints(0).Length == 3 ? "   OK" : "   WRONG"));
                doc.Undo();
            }

            // copy an object from King's Pass into Dirtmouth
            var town = Document.Load("Town");
            int before2 = town.Nodes.Count;
            town.AddOp(new EditOp { op = "clone", from = "_Scenery/cd_FG_rock_20 (155)", fromScene = "Tutorial_01", id = "t1", x = 30, y = 14 });
            var pasted = town.Find("@t1");
            log.AppendLine($"paste   KP rock into Town: {(pasted == null ? "missing" : $"{pasted.name} at ({pasted.EffPos.X:0.##},{pasted.EffPos.Y:0.##}), image {(pasted.renderer?.image != null ? "yes" : "no")}")}" +
                           (pasted?.renderer?.image != null && Math.Abs(pasted.EffPos.X - 30) < 0.01 ? "   OK" : "   WRONG"));
            {
                var m3 = new MapView { Doc = town, ShowHitboxes = false, Width = 1200, Height = 600 };
                m3.Images.Synchronous = true;
                m3.RenderTo(1200, 600); m3.Refresh(); m3.Selected = pasted; m3.Selection = new List<Node> { pasted };
                m3.LookAt(new Point(30, 15), 30); m3.RenderTo(1200, 600);
                var enc3 = new PngBitmapEncoder(); enc3.Frames.Add(BitmapFrame.Create(m3.RenderTo(1200, 600)));
                using var f3 = File.Create(SelfTestPng.Replace(".png", "_paste.png"));
                enc3.Save(f3);
            }

            // drag a room on the map (pins are restored afterwards)
            {
                string pinsFile = Path.Combine(Paths.ExportRoot, "map-pins.json");
                string saved = File.Exists(pinsFile) ? File.ReadAllText(pinsFile) : null;
                var p0 = MapLayout.Positions;
                var rel0 = p0["Town"] - p0["Crossroads_01"];
                MapLayout.MoveRoom("Town", "Crossroads_01", new Vector(3, 10));
                var p1 = MapLayout.Positions;
                var rel1 = p1["Town"] - p1["Crossroads_01"];
                var follow = p1["Tutorial_01"] - p1["Town"] - (p0["Tutorial_01"] - p0["Town"]);
                log.AppendLine($"maproom Town vs Crossroads_01 moved by ({(rel1 - rel0).X:0.##}, {(rel1 - rel0).Y:0.##}); King's Pass follows Town: {follow.Length < 0.01}" +
                               ((rel1 - rel0 - new Vector(3, 10)).Length < 0.01 && follow.Length < 0.01 ? "   OK" : "   WRONG"));
                if (saved != null) File.WriteAllText(pinsFile, saved); else File.Delete(pinsFile);
                MapLayout.ResetCache();
            }

            if (CarveSpot is Point cs)
            {
                var m2 = new MapView { Doc = doc, ShowHitboxes = true, ShowTriggers = true, Width = 1600, Height = 900 };
                m2.Images.Synchronous = true;
                m2.RenderTo(1600, 900); m2.Refresh();
                LoadNeighborsSync(m2, doc);
                m2.LookAt(new Point(cs.X + 6, cs.Y), 30); m2.RenderTo(1600, 900);
                var enc2 = new PngBitmapEncoder(); enc2.Frames.Add(BitmapFrame.Create(m2.RenderTo(1600, 900)));
                using var f2 = File.Create(SelfTestPng.Replace(".png", "_carve.png"));
                enc2.Save(f2);
            }
            log.Append(RotationSelfTest(doc));
            log.Append(ItemDragSelfTest(doc));
            log.Append(ScaleSelfTest(doc));
            log.Append(RockSelfTest(doc));
            if (Paths.EditsOverride != null) log.Append(WorldSelfTest()); else log.AppendLine("world map: skipped (needs --edits: it writes the edits file)");
            {
                bool known = RoomNames.All.Count > 400 && RoomNames.Resolve("crossroads_01") == "Crossroads_01" && RoomNames.Resolve("Crossroads_1") == null && RoomNames.Resolve("Town") == "Town";
                log.AppendLine($"room names: {RoomNames.All.Count} rooms, 'crossroads_01' -> {RoomNames.Resolve("crossroads_01")}, 'Crossroads_1' -> {RoomNames.Resolve("Crossroads_1") ?? "rejected"}" + (known ? "   OK" : "   WRONG"));
            }
            return log.ToString();
        }

        private static string RotationSelfTest(Document doc)
        {
            var a = doc.Find("_Scenery/plat_float_05");
            var b = doc.Find("_Scenery/plat_float_18");
            doc.AddOps(new List<EditOp>
            {
                new() { op = "transform", path = a.path, x = 148.013f, y = 17, rot = 0 },
                new() { op = "transform", path = b.path, x = 154, y = 17, rot = 0 },
            }, "move");
            int before = doc.Ops.Count;
            var map = new MapView { Doc = doc, Width = 900, Height = 500, ShowGrid = false };
            map.Images.Synchronous = true;
            map.LookAt(new Point(151, 17), 50);
            map.SetSelection(new[] { a, b }, a);
            map.OpsRequested += doc.AddOps;
            map.Refresh();
            map.RenderTo(900, 500);
            var log = new System.Text.StringBuilder();
            void Check(string description, bool ok) => log.AppendLine(description + (ok ? "   OK" : "   WRONG"));
            bool At(Node n, double x, double y, double angle) =>
                (n.EffPos - new Point(x, y)).Length < 0.0001 && Math.Abs(n.EffRot - angle) < 0.02;
            Point Sweep((Point WorldPivot, Point ScreenPivot, Point Handle, List<Node> Targets) control, double clockwise)
            {
                var m = Matrix.Identity;
                m.RotateAt(clockwise, control.ScreenPivot.X, control.ScreenPivot.Y);
                return m.Transform(control.Handle);
            }

            if (map.GetRotationControl() is not { } group || !map.BeginRotation(group.Handle))
                return "rotation handle   WRONG (group handle unavailable)";
            map.UpdateRotation(Sweep(group, -87), snap: true);
            Check("rotation preview leaves the document alone", doc.Ops.Count == before && At(a, 148.013, 17, 0) && At(b, 154, 17, 0));
            var enc = new PngBitmapEncoder();
            enc.Frames.Add(BitmapFrame.Create(map.RenderTo(900, 500)));
            using (var f = File.Create(SelfTestPng.Replace(".png", "_rotate.png"))) enc.Save(f);
            map.FinishRotation();
            Check("rotation group snaps to 90 degrees around its center",
                doc.Ops.Count == before + 2 && At(a, 151.0065, 14.0065, 90) && At(b, 151.0065, 19.9935, 90));
            doc.Undo();
            Check("rotation group is undone in one step", doc.Ops.Count == before && At(a, 148.013, 17, 0) && At(b, 154, 17, 0));
            doc.Redo();
            Check("rotation group is redone in one step", doc.Ops.Count == before + 2 && At(a, 151.0065, 14.0065, 90) && At(b, 151.0065, 19.9935, 90));

            var precisePosition = b.EffPos;
            map.SetSelection(new[] { b });
            if (map.GetRotationControl() is not { } single || !map.BeginRotation(single.Handle))
                return log.AppendLine("rotation single handle   WRONG").ToString();
            map.UpdateRotation(Sweep(single, 23.5), snap: false);
            map.FinishRotation();
            Check("rotation single follows the pointer without snapping", b.EffPos == precisePosition && Math.Abs(b.EffRot - 66.5) < 0.02);

            if (map.GetRotationControl() is not { } cancel || !map.BeginRotation(cancel.Handle))
                return log.AppendLine("rotation cancel handle   WRONG").ToString();
            map.UpdateRotation(Sweep(cancel, 45), snap: false);
            map.CancelRotation();
            Check("rotation cancel discards the drag", !map.IsRotating && doc.Ops.Count == before + 3 && b.EffPos == precisePosition && Math.Abs(b.EffRot - 66.5) < 0.02);
            map.LockedPaths.Add(b.path);
            Check("rotation handle respects locks", map.GetRotationControl() == null);

            var mirrored = doc.Find("_Props/Cave Spikes (6)#1/Enemy Msg");
            map.LookAt(mirrored.EffPos, 50);
            map.SetSelection(new[] { mirrored });
            if (map.GetRotationControl() is not { } mirror || !map.BeginRotation(mirror.Handle))
                return log.AppendLine("rotation mirrored handle   WRONG").ToString();
            var relative = mirrored.ColliderPoints(0)[0] - mirrored.EffPos;
            var expected = mirrored.EffPos + new Vector(relative.Y, -relative.X);
            map.UpdateRotation(Sweep(mirror, 90), snap: true);
            map.FinishRotation();
            Check("rotation under a mirrored parent matches the visual direction",
                Math.Abs(mirrored.EffRot - 270) < 0.02 &&
                (mirrored.ColliderPoints(0)[0] - expected).Length < 0.0001);
            return log.ToString();
        }

        private static void Snapshot(string[] a)
        {
            float F(string s) => float.Parse(s, CultureInfo.InvariantCulture);
            var doc = Document.Load(a[1]);
            var map = new MapView { Doc = doc };
            map.Images.Synchronous = true;
            map.ShowHitboxes = a.Contains("--hitboxes");
            map.ShowTriggers = a.Contains("--triggers");
            map.ShowImages = !a.Contains("--noart");
            map.ShowPerspective = a.Contains("--perspective");
            int w = 2400, h = 1200;
            int si = Array.IndexOf(a, "--size");
            if (si > 0) { w = int.Parse(a[si + 1]); h = int.Parse(a[si + 2]); }
            map.Width = w; map.Height = h;
            map.RenderTo(w, h);
            map.Refresh();
            if (a.Contains("--neighbors")) LoadNeighborsSync(map, doc);
            int vi = Array.IndexOf(a, "--view");
            if (vi > 0) map.LookAt(new Point(F(a[vi + 1]), F(a[vi + 2])), F(a[vi + 3]));
            else map.FitRoom();
            int ai = Array.IndexOf(a, "--select-area");   // --select-area X0 Y0 X1 Y1 [touching]
            if (ai > 0)
            {
                map.SelectArea(new Rect(new Point(F(a[ai + 1]), F(a[ai + 2])), new Point(F(a[ai + 3]), F(a[ai + 4]))),
                               touching: a.Length > ai + 5 && a[ai + 5] == "touching", add: false);
                File.WriteAllLines(a[2] + ".selection.txt", map.Selection.Select(n => n.path));
            }
            int ii = Array.IndexOf(a, "--select-item");   // --select-item ID: an item drawn selected, with its handles
            if (ii > 0) map.SelectedFeature = doc.Features.FirstOrDefault(x => x.id == a[ii + 1]);
            map.RenderTo(w, h);                       // first pass requests the images
            var bmp = map.RenderTo(w, h);             // second pass draws them
            var enc = new PngBitmapEncoder();
            enc.Frames.Add(BitmapFrame.Create(bmp));
            using var f = File.Create(a[2]);
            enc.Save(f);
        }
    }
}
