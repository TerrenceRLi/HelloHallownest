using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media.Imaging;

namespace HallownestEditor
{
    // A connected room shown next to the one being edited, lined up through a transition (this room's
    // gate and the gate it arrives at over there end up on top of each other), drawn as one flat picture.
    public class Neighbor
    {
        public string Scene;
        public string ViaGate, ToGate;
        public Vector Offset;          // that room's coordinates + Offset = this room's coordinates
        public Rect Bounds;            // in this room's coordinates
        public BitmapSource Image;     // null while it's being made
        public SceneFile Data;         // that room's objects (no images), for gates
    }

    public static class Neighbors
    {
        public const double FlatPpu = 6;   // pixels per unit of the flat pictures
        public const double NearbyMargin = 120;   // other rooms within this distance on the map are shown too

        // The rooms this room's transitions lead to, plus every other room near it on the world map
        // (e.g. Crossroads_07, right below Dirtmouth but only reachable through Crossroads_01).
        public static List<Neighbor> Find(Document doc)
        {
            var result = new List<Neighbor>();
            var exported = new HashSet<string>(Paths.ExportedScenes);
            foreach (var g in doc.Nodes.Where(n => n.gate?.targetScene is string t && t.Length > 0 && exported.Contains(t) && n.colliders.Count > 0 && !n.Deleted))
            {
                if (g.gate.targetScene == doc.SceneName || result.Any(r => r.Scene == g.gate.targetScene)) continue;
                // positions from the shared world map (see MapLayout); both rooms must be on it
                var map = MapLayout.Positions;
                if (!map.TryGetValue(doc.SceneName, out var here) || !map.TryGetValue(g.gate.targetScene, out var there)) continue;
                var info = MapLayout.Room(g.gate.targetScene);
                var offset = there - here;
                var size = new float[] { (float)info.w, (float)info.h };
                SceneFile data = null;
                result.Add(new Neighbor
                {
                    Scene = g.gate.targetScene, ViaGate = g.name, ToGate = g.gate.entryPoint, Offset = offset, Data = data,
                    Bounds = new Rect(offset.X, offset.Y, Math.Max(1, size[0]), Math.Max(1, size[1])),
                });
            }
            var positions = MapLayout.Positions;
            if (positions.TryGetValue(doc.SceneName, out var me))
            {
                var size = doc.Scene.sceneSize ?? new float[] { 0, 0 };
                var area = new Rect(-NearbyMargin, -NearbyMargin, size[0] + 2 * NearbyMargin, size[1] + 2 * NearbyMargin);
                foreach (var kv in positions.OrderBy(kv => kv.Key))
                {
                    if (kv.Key == doc.SceneName || result.Any(r => r.Scene == kv.Key)) continue;
                    var info = MapLayout.Room(kv.Key);
                    if (info == null) continue;
                    var offset = kv.Value - me;
                    var bounds = new Rect(offset.X, offset.Y, Math.Max(1, info.w), Math.Max(1, info.h));
                    if (!bounds.IntersectsWith(area)) continue;
                    result.Add(new Neighbor { Scene = kv.Key, Offset = offset, Bounds = bounds });
                }
            }
            return result;
        }

        private static Point Center(Point[] pts) =>
            new((pts.Min(p => p.X) + pts.Max(p => p.X)) / 2, (pts.Min(p => p.Y) + pts.Max(p => p.Y)) / 2);

        public static SceneFile Load(string scene)
        {
            try { return JsonSerializer.Deserialize<SceneFile>(File.ReadAllText(Path.Combine(Paths.ExportRoot, scene, "scene.json")), Json.Read); }
            catch { return null; }
        }

        // Every room's overview picture lives in one asset folder (editor/assets/overviews/ROOM.png, not in git: it's the
        // game's art). The world map and the rooms shown around the edited room only read it; nothing remakes it by
        // itself - the world map's ⟳ button (RemakeFlat) or a missing file does. (Pictures used to be in each export
        // folder and were remade after every save, which kept the computer busy.)
        public static string OverviewDir => Path.Combine(RealRoomBuilder.Repo, "editor", "assets", "overviews");
        public static string FlatPath(string scene) => Path.Combine(OverviewDir, scene + ".png");
        private static string OldFlatPath(string scene) => Path.Combine(Paths.ExportRoot, scene, "flat.png");

        // There, or brought over from where older versions kept it.
        public static bool HasOverview(string scene)
        {
            var f = FlatPath(scene);
            if (File.Exists(f)) return true;
            var old = OldFlatPath(scene);
            if (!File.Exists(old)) return false;
            try { Directory.CreateDirectory(OverviewDir); File.Copy(old, f); return true; } catch { return File.Exists(f); }
        }

        private static bool FlatIsCurrent(string scene) => HasOverview(scene);

        // Makes the flat picture again, whatever its age (the world map's refresh button).
        public static async Task RemakeFlat(string scene)
        {
            var psi = new ProcessStartInfo(Environment.ProcessPath, $"--flat \"{scene}\" \"{FlatPath(scene)}\"") { UseShellExecute = false, CreateNoWindow = true };
            using var p = Process.Start(psi);
            await p.WaitForExitAsync().ConfigureAwait(false);
        }

        // Loads the flat picture, making it first (in a separate process of this app) if it's missing or old.
        public static async Task<BitmapSource> FlatImage(string scene)
        {
            if (!FlatIsCurrent(scene))
            {
                var exe = Environment.ProcessPath;
                var psi = new ProcessStartInfo(exe, $"--flat \"{scene}\" \"{FlatPath(scene)}\"") { UseShellExecute = false, CreateNoWindow = true };
                using var p = Process.Start(psi);
                await p.WaitForExitAsync().ConfigureAwait(false);
            }
            if (!File.Exists(FlatPath(scene))) return null;
            var bi = new BitmapImage();
            bi.BeginInit();
            bi.CacheOption = BitmapCacheOption.OnLoad;
            bi.CreateOptions = BitmapCreateOptions.IgnoreImageCache;
            bi.UriSource = new Uri(FlatPath(scene));
            bi.EndInit();
            bi.Freeze();
            return bi;
        }

        // --flat SCENE OUT.png: the whole room (with its saved edits) at FlatPpu, no grid or overlays.
        public static void RenderFlat(string scene, string outPath)
        {
            var doc = Document.Load(scene);
            var size = doc.Scene.sceneSize ?? new float[] { 100, 60 };
            int w = (int)Math.Min(6000, Math.Ceiling(size[0] * FlatPpu)), h = (int)Math.Min(6000, Math.Ceiling(size[1] * FlatPpu));
            var map = new MapView { Doc = doc, ShowGrid = false, ShowHitboxes = false, ShowTriggers = false, ShowOverlays = false, Width = w, Height = h };
            map.Images.Synchronous = true;
            map.RenderTo(w, h);
            map.Refresh();
            map.LookAt(new Point(size[0] / 2.0, size[1] / 2.0), FlatPpu);
            map.RenderTo(w, h);
            var bmp = map.RenderTo(w, h);
            var enc = new PngBitmapEncoder();
            enc.Frames.Add(BitmapFrame.Create(bmp));
            Directory.CreateDirectory(Path.GetDirectoryName(outPath));
            using var f = File.Create(outPath);
            enc.Save(f);
        }
    }
}
