using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace HallownestEditor
{
    // A room has thousands of exported images (several GB decoded at full size), so each is decoded at
    // the level the current zoom needs - 256 px, 1024 px or full - in the background, with a memory
    // budget for the larger levels. The 256 px level also serves alpha hit-testing.
    public class ImageCache
    {
        public static readonly int[] Levels = { 256, 1024, 4096 };
        private const long BigBudgetBytes = 450L * 1024 * 1024;   // the 256 px level for every image comes on top

        private class Entry
        {
            public int Width, Height;              // full PNG size
            public BitmapSource[] Level = new BitmapSource[3];
            public bool[] Loading = new bool[3];
            public byte[] Alpha;                    // level-0 alpha channel
            public int AlphaW, AlphaH;
            public long LastUse;
        }

        private readonly ConcurrentDictionary<string, Entry> entries = new();
        private readonly SemaphoreSlim gate = new(Math.Max(2, Environment.ProcessorCount - 1));
        private long clock, bigBytes;
        public Action Loaded;       // called on the UI thread when an image finished loading
        public bool Synchronous;    // for snapshots: decode on the calling thread

        private Entry Get(string path)
        {
            return entries.GetOrAdd(path, p =>
            {
                var e = new Entry();
                try
                {
                    using var f = File.OpenRead(p);
                    var h = new byte[24];
                    f.Read(h, 0, 24);
                    e.Width = (h[16] << 24) | (h[17] << 16) | (h[18] << 8) | h[19];
                    e.Height = (h[20] << 24) | (h[21] << 16) | (h[22] << 8) | h[23];
                }
                catch { e.Width = e.Height = 1; }
                return e;
            });
        }

        // Best image available for drawing at `screenPixels` (the larger on-screen side); starts loading
        // the right level if it isn't there yet.
        public BitmapSource For(string path, double screenPixels)
        {
            if (path == null) return null;
            var e = Get(path);
            e.LastUse = Interlocked.Increment(ref clock);
            int want = screenPixels <= Levels[0] * 1.2 ? 0 : screenPixels <= Levels[1] * 1.2 ? 1 : 2;
            int max = Math.Max(e.Width, e.Height);
            if (max <= Levels[0]) want = 0;                  // small images: level 0 is full size
            else if (max <= Levels[1] && want > 1) want = 1;
            if (e.Level[want] == null) Load(path, e, want);
            for (int l = want; l >= 0; l--) if (e.Level[l] != null) return e.Level[l];
            for (int l = want + 1; l < 3; l++) if (e.Level[l] != null) return e.Level[l];
            if (want > 0 && e.Level[0] == null) Load(path, e, 0);
            return null;
        }

        // Alpha (0..255) at a relative position (0..1, top-left origin) or -1 if unknown.
        public int AlphaAt(string path, double u, double v)
        {
            var e = Get(path);
            if (e.Alpha == null)
            {
                var bmp = e.Level[0];
                if (bmp == null) { Load(path, e, 0); return -1; }
                var conv = new FormatConvertedBitmap(bmp, PixelFormats.Bgra32, null, 0);
                int w = conv.PixelWidth, h = conv.PixelHeight;
                var px = new byte[w * h * 4];
                conv.CopyPixels(px, w * 4, 0);
                var a = new byte[w * h];
                for (int i = 0; i < a.Length; i++) a[i] = px[i * 4 + 3];
                e.Alpha = a; e.AlphaW = w; e.AlphaH = h;
            }
            int x = (int)(u * e.AlphaW), y = (int)(v * e.AlphaH);
            if (x < 0 || y < 0 || x >= e.AlphaW || y >= e.AlphaH) return 0;
            return e.Alpha[y * e.AlphaW + x];
        }

        private void Load(string path, Entry e, int level)
        {
            if (e.Loading[level]) return;
            e.Loading[level] = true;
            if (Synchronous) { e.Level[level] = Decode(path, e, level); Account(e, level); return; }
            Task.Run(async () =>
            {
                await gate.WaitAsync();
                try { e.Level[level] = Decode(path, e, level); }
                finally { gate.Release(); }
                Account(e, level);
                Application.Current?.Dispatcher.BeginInvoke(new Action(() => Loaded?.Invoke()));
            });
        }

        private static BitmapSource Decode(string path, Entry e, int level)
        {
            try
            {
                var bi = new BitmapImage();
                bi.BeginInit();
                bi.CacheOption = BitmapCacheOption.OnLoad;
                bi.CreateOptions = BitmapCreateOptions.IgnoreColorProfile;
                bi.UriSource = new Uri(path);
                int cap = Levels[level];
                if (Math.Max(e.Width, e.Height) > cap)
                {
                    if (e.Width >= e.Height) bi.DecodePixelWidth = cap; else bi.DecodePixelHeight = cap;
                }
                bi.EndInit();
                bi.Freeze();
                return bi;
            }
            catch { return null; }
        }

        private void Account(Entry e, int level)
        {
            if (level == 0 || e.Level[level] == null) return;
            Interlocked.Add(ref bigBytes, (long)e.Level[level].PixelWidth * e.Level[level].PixelHeight * 4);
            if (Interlocked.Read(ref bigBytes) > BigBudgetBytes) Trim();
        }

        // Drop the least recently drawn large levels until under budget.
        private void Trim()
        {
            lock (this)
            {
                foreach (var e in entries.Values.OrderBy(x => x.LastUse))
                {
                    if (Interlocked.Read(ref bigBytes) < BigBudgetBytes * 0.7) break;
                    for (int l = 2; l >= 1; l--)
                    {
                        var b = e.Level[l];
                        if (b == null) continue;
                        Interlocked.Add(ref bigBytes, -(long)b.PixelWidth * b.PixelHeight * 4);
                        e.Level[l] = null;
                        e.Loading[l] = false;
                    }
                }
            }
        }

        public void Clear()
        {
            entries.Clear();
            bigBytes = 0;
        }
    }
}
