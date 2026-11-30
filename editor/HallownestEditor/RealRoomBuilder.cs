using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows;

namespace HallownestEditor
{
    // Room > Build as real room: turns a new room into a real Unity scene the game loads by its own name.
    //  1. collects the room's rock ("solid" items) and the art of copies that are only pictures
    //     (no hitboxes, scripts or animation - those stay copies the mod builds in the game);
    //  2. runs Unity 2020.3 in the background (unity/HHRooms, RoomBuilder.Build);
    //  3. rewrites the bundle header for the game's Unity 2020.2 (format 6; LZ4 chunks kept) and installs it as
    //     Mods/HelloHallownest/Rooms/NAME.room;
    //  4. marks the room built in the edits file, with the copies that were packed (the mod skips those).
    public static class RealRoomBuilder
    {
        public static string UnityExe = @"C:\Program Files\Unity\Hub\Editor\2020.3.48f1\Editor\Unity.exe";
        private static readonly HashSet<string> PictureComponents = new()
        {
            "Transform", "SpriteRenderer", "MeshRenderer", "MeshFilter", "tk2dSprite", "tk2dSlicedSprite", "tk2dClippedSprite", "tk2dTiledSprite",
        };

        public static string Repo => Path.GetDirectoryName(Paths.LayoutFile);
        public static string RoomFile(string name) => Path.Combine(Paths.GameModDir, "Rooms", name.ToLowerInvariant() + ".room");

        private class Spec
        {
            public string name { get; set; }
            public float width { get; set; }
            public float height { get; set; }
            public List<Dictionary<string, float>> rocks { get; set; } = new();
            public List<Art> sprites { get; set; } = new();
        }
        private class Art
        {
            public string png { get; set; }
            public float[] p0 { get; set; }
            public float[] px { get; set; }
            public float[] py { get; set; }
            public float z { get; set; }
            public string layer { get; set; }
            public int order { get; set; }
            public float alpha { get; set; } = 1;
            public string id { get; set; }                 // the copy it belongs to (the mod hides it if the copy was edited later)
            public float[] color { get; set; }             // tint (rgba) for an original sprite; snapshots have it baked in
        }

        // Where the corners of a node's original sprite land in the world: its bottom-left, bottom-right and top-left
        // (as the game draws it: pivot at the node, then the node's scale, rotation, position, then the editor's
        // edits). Null if the sprite wasn't saved (`sprites` bridge command) - the export snapshot is packed instead.
        private static (string png, Point p0, Point px, Point py)? OriginalSprite(Node n)
        {
            if (n.renderer?.kind != "SpriteRenderer" || n.renderer.sprite == null || n.scale == null || n.pos == null) return null;
            if (!Library.Sprites.TryGetValue(n.renderer.sprite, out var m)) return null;
            string png = Path.Combine(Library.SpriteDir, m.key + ".png");
            if (!File.Exists(png) || m.w <= 0 || m.h <= 0 || m.ppu <= 0) return null;
            double w = m.w / m.ppu, h = m.h / m.ppu;
            double l = -m.pivot[0] * w, b = -m.pivot[1] * h, r = l + w, t = b + h;
            if (n.renderer.flipX == true) { l = -l; r = -r; }   // mirrored around the pivot
            if (n.renderer.flipY == true) { b = -b; t = -t; }
            var world = new System.Windows.Media.Matrix();
            world.Scale(n.scale[0], n.scale[1]);
            world.Rotate(n.rot);
            world.Translate(n.pos[0], n.pos[1]);
            world *= n.Delta;
            return (png, world.Transform(new Point(l, b)), world.Transform(new Point(r, b)), world.Transform(new Point(l, t)));
        }

        // Copies whose whole object tree is pictures only.
        public static List<string> PackableClones(Document doc)
        {
            var ids = new List<string>();
            foreach (var op in doc.Ops.Where(o => o.op == "clone" && o.Problem == null))
            {
                var root = doc.Find("@" + op.id);
                if (root == null || root.Deleted) continue;
                var all = Subtree(root).ToList();
                if (all.All(n => n.colliders.Count == 0 && n.fsms.Count == 0 && n.components.All(PictureComponents.Contains))) ids.Add(op.id);
            }
            return ids;
        }

        private static string ReadShared(string path)
        {
            try
            {
                using var f = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
                using var r = new StreamReader(f);
                return r.ReadToEnd();
            }
            catch (IOException) { return ""; }
        }

        private static IEnumerable<Node> Subtree(Node n)
        {
            yield return n;
            foreach (var c in n.Children) foreach (var x in Subtree(c)) yield return x;
        }

        public static async Task<string> Build(Document doc, Action<string> progress)
        {
            string name = doc.SceneName;
            var def = Document.ReadEdits().customRooms.GetValueOrDefault(name) ?? throw new Exception($"{name} is not a new room (Room > New room)");
            if (!File.Exists(UnityExe)) throw new Exception("Unity 2020.3.48f1 not found at " + UnityExe);
            if (Process.GetProcessesByName("hollow_knight").Length > 0) throw new Exception("Close Hollow Knight first - it keeps the room file open.");
            if (doc.Ops.Any(o => !o.Saved)) throw new Exception("Save the room first.");

            var spec = new Spec { name = name, width = def.width, height = def.height };
            // rock isn't packed: the mod builds it from the edits on entry, like in any room (shapes, later edits)
            var baked = PackableClones(doc);
            Library.LoadSprites();
            int originals = 0, snapshots = 0;
            foreach (var id in baked)
                foreach (var n in Subtree(doc.Find("@" + id)))
                {
                    if (!n.IsVisibleInGame || n.renderer?.image == null || !n.renderer.enabled || n.renderer.rect == null) continue;
                    // the original sprite, placed with the copy's own transform: stored once however many copies use it,
                    // and sharp at any rotation/scale (the export snapshot is that copy's picture already transformed)
                    if (OriginalSprite(n) is var (png, q0, qx, qy))
                    {
                        var c = n.renderer.color is { Length: 4 } col ? col : new float[] { 1, 1, 1, 1 };
                        spec.sprites.Add(new Art
                        {
                            id = id, png = png, z = (float)n.EffZ, alpha = (float)n.EffAlpha, layer = n.renderer.sortingLayer ?? "Default", order = n.renderer.sortingOrder,
                            p0 = new[] { (float)q0.X, (float)q0.Y }, px = new[] { (float)qx.X, (float)qx.Y }, py = new[] { (float)qy.X, (float)qy.Y },
                            color = c,
                        });
                        originals++;
                        continue;
                    }
                    snapshots++;
                    var r = n.renderer.rect;
                    Point P(double x, double y) => n.Delta.Transform(new Point(x, y));
                    var p0 = P(r[0], r[1]); var px = P(r[2], r[1]); var py = P(r[0], r[3]);
                    spec.sprites.Add(new Art
                    {
                        id = id, png = doc.ImagePath(n), z = (float)n.EffZ, alpha = (float)n.EffAlpha, layer = n.renderer.sortingLayer ?? "Default", order = n.renderer.sortingOrder,
                        p0 = new[] { (float)p0.X, (float)p0.Y }, px = new[] { (float)px.X, (float)px.Y }, py = new[] { (float)py.X, (float)py.Y },
                    });
                }

            string outDir = Path.Combine(Repo, "unity", "build");
            Directory.CreateDirectory(outDir);
            string specPath = Path.Combine(outDir, name + ".spec.json");
            File.WriteAllText(specPath, JsonSerializer.Serialize(spec));
            string log = Path.Combine(outDir, name + ".log");
            progress($"Building {name} in Unity (in the background): {spec.rocks.Count} rocks, {spec.sprites.Count} pictures from {baked.Count} copies...");

            var psi = new ProcessStartInfo(UnityExe,
                $"-batchmode -nographics -quit -projectPath \"{Path.Combine(Repo, "unity", "HHRooms")}\" -executeMethod RoomBuilder.Build " +
                $"-spec \"{specPath}\" -out \"{outDir}\" -logFile \"{log}\"") { UseShellExecute = false, CreateNoWindow = true };
            using (var p = Process.Start(psi)) await p.WaitForExitAsync().ConfigureAwait(false);   // not back on the UI thread: the command-line build blocks it
            string built = Path.Combine(outDir, name.ToLowerInvariant() + ".room");
            // Unity hands over to another process that keeps writing the log: wait for its exit line
            string logText = "";
            for (int i = 0; i < 1200; i++)
            {
                logText = ReadShared(log);
                if (logText.Contains("Application will terminate") || logText.Contains("Exiting batchmode")) break;
                await Task.Delay(500).ConfigureAwait(false);
            }
            if (!logText.Contains("RoomBuilder: done") || !File.Exists(built))
            {
                var err = logText.Split('\n').Where(l => l.Contains("error", StringComparison.OrdinalIgnoreCase) || l.Contains("Exception")).Take(5);
                throw new Exception("Unity build failed: " + string.Join(" | ", err).Trim() + $"  (log: {log})");
            }
            progress("Converting the room file for the game...");
            BundleDowngrade.Rewrite(built);
            Directory.CreateDirectory(Path.GetDirectoryName(RoomFile(name)));
            // The game may have been started while Unity was building (the check above was minutes ago). A running game
            // loads a new room file when the room is first entered; a room file it already loaded stays in use.
            bool running = Process.GetProcessesByName("hollow_knight").Length > 0;
            bool existed = File.Exists(RoomFile(name));
            try { File.Copy(built, RoomFile(name), true); }
            catch (IOException) when (running)
            {
                throw new Exception("Hollow Knight was started during the build and is using the old room file. Close it and build again.");
            }
            Document.SetRoomBuilt(name, baked);
            return $"Built {name} as a real room: {spec.sprites.Count} pictures packed ({baked.Count} copies; {originals} as their original sprite, {snapshots} as export snapshots, {spec.sprites.Select(s => s.png).Distinct().Count()} different images); " +
                   $"{new FileInfo(RoomFile(name)).Length / 1024} KB installed. " +
                   (!running ? "Start the game to use it." : existed ? "Restart the game: it still has the previous build loaded." : "The running game loads it when you enter the room.");
        }
    }

    // Unity 2020.3 writes UnityFS format 8 (blocks info padded, flag 0x200); the game's 2020.2 can't read it
    // ("Unable to read header", then "Failed to decompress data"). Rewrite as format 6. The data blocks (LZ4 chunks
    // when built with ChunkBasedCompression, which 2020.2 reads) are kept as they are; only the header and the
    // blocks info are rewritten (blocks info uncompressed).
    public static class BundleDowngrade
    {
        public static void Rewrite(string path, string version = "2020.2.2f1")
        {
            var b = File.ReadAllBytes(path);
            int p = 0;
            string CStr() { int e = Array.IndexOf(b, (byte)0, p); var s = System.Text.Encoding.ASCII.GetString(b, p, e - p); p = e + 1; return s; }
            uint U32(int at) => (uint)(b[at] << 24 | b[at + 1] << 16 | b[at + 2] << 8 | b[at + 3]);
            if (CStr() != "UnityFS") throw new Exception("not a UnityFS bundle");
            uint fmt = U32(p); p += 4;
            string player = CStr(); CStr();
            p += 8;   // total size
            uint csize = U32(p), usize = U32(p + 4), flags = U32(p + 8); p += 12;
            if ((flags & 0x80) != 0) throw new Exception("blocks info at the end is not handled");
            if (fmt >= 7 || (flags & 0x200) != 0) p = (p + 15) / 16 * 16;
            var info = Unpack(b.AsSpan(p, (int)csize).ToArray(), (int)(flags & 0x3F), (int)usize); p += (int)csize;
            if ((flags & 0x200) != 0) p = (p + 15) / 16 * 16;
            int q = 16;
            int Be32(byte[] a, int at) => a[at] << 24 | a[at + 1] << 16 | a[at + 2] << 8 | a[at + 3];
            int nblocks = Be32(info, q); q += 4;
            var data = new MemoryStream();
            var blocks = new List<(int u, int c, int f)>();
            for (int i = 0; i < nblocks; i++)
            {
                int bu = Be32(info, q), bc = Be32(info, q + 4), bf = info[q + 8] << 8 | info[q + 9]; q += 10;
                int kind = bf & 0x3F;
                if (kind != 0 && kind != 2 && kind != 3) throw new Exception($"compression {kind} not handled (build uncompressed or LZ4)");
                if (kind != 0) Unpack(b.AsSpan(p, bc).ToArray(), kind, bu);   // checks the block decodes; kept compressed
                data.Write(b, p, bc); p += bc;
                blocks.Add((bu, bc, bf));
            }
            var nodes = info.AsSpan(q).ToArray();
            var newInfo = new MemoryStream();
            newInfo.Write(info, 0, 16);
            void W32(Stream s, long v) { s.WriteByte((byte)(v >> 24)); s.WriteByte((byte)(v >> 16)); s.WriteByte((byte)(v >> 8)); s.WriteByte((byte)v); }
            W32(newInfo, blocks.Count);
            foreach (var (bu, bc, bf) in blocks) { W32(newInfo, bu); W32(newInfo, bc); newInfo.WriteByte((byte)(bf >> 8)); newInfo.WriteByte((byte)bf); }
            newInfo.Write(nodes);
            var head = new MemoryStream();
            head.Write(System.Text.Encoding.ASCII.GetBytes("UnityFS\0"));
            W32(head, 6);
            head.Write(System.Text.Encoding.ASCII.GetBytes(player + "\0" + version + "\0"));
            long total = head.Length + 20 + newInfo.Length + data.Length;
            W32(head, total >> 32); W32(head, total & 0xFFFFFFFF);
            W32(head, newInfo.Length); W32(head, newInfo.Length); W32(head, 0x40);
            using var f = File.Create(path);
            head.WriteTo(f); newInfo.WriteTo(f); data.WriteTo(f);
        }

        private static byte[] Unpack(byte[] src, int kind, int usize) => kind switch
        {
            0 => src.Length == usize ? src : src.AsSpan(0, usize).ToArray(),
            2 or 3 => Lz4(src, usize),
            _ => throw new Exception($"compression {kind} not handled (build uncompressed)"),
        };

        private static byte[] Lz4(byte[] src, int usize)
        {
            var o = new byte[usize]; int i = 0, n = 0;
            while (i < src.Length)
            {
                int token = src[i++], lit = token >> 4;
                if (lit == 15) { int x; do { x = src[i++]; lit += x; } while (x == 255); }
                Array.Copy(src, i, o, n, lit); i += lit; n += lit;
                if (i >= src.Length) break;
                int off = src[i] | src[i + 1] << 8; i += 2;
                int ml = token & 15;
                if (ml == 15) { int x; do { x = src[i++]; ml += x; } while (x == 255); }
                ml += 4;
                for (int k = 0; k < ml; k++) o[n + k] = o[n - off + k];
                n += ml;
            }
            if (n != usize) throw new Exception($"lz4: {n} != {usize}");
            return o;
        }
    }
}
