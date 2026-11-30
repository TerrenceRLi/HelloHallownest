using System;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace HallownestEditor
{
    // Tone of a replacement picture (style mapping cells, reskin rules): HSL hue rotation like the HueShifter mod
    // (its Rainbow.cginc: rgb -> hsl, hue += shift, back), a saturation and a brightness factor, and optionally a
    // tint - the SpriteRenderer colour the game multiplies the picture by. Without a tint the replaced object keeps
    // its own colour (Greenpath grass is tinted green, Fog Canyon silhouettes black...).
    // Hue/saturation/brightness are baked into a copy of the PNG (Reskin.Install for the game, TonedPath() for the
    // editor's previews); the tint is set on the renderer by the mod and multiplied in by the previews.
    public static class Tone
    {
        public static bool IsIdentity(float hue, float sat, float light) => Math.Abs(hue) < 0.05 && Math.Abs(sat - 1) < 1e-3 && Math.Abs(light - 1) < 1e-3;
        static bool White(float[] t) => t == null || t.Length < 3 || t.Take(3).All(v => Math.Abs(v - 1) < 1e-3);

        // Bgra32 (straight alpha) pixels, in place
        public static void Apply(byte[] px, float hue, float sat, float light, float[] tint)
        {
            bool hsl = !IsIdentity(hue, sat, light);
            double tr = 1, tg = 1, tb = 1;
            if (!White(tint)) { tr = tint[0]; tg = tint[1]; tb = tint[2]; }
            double shift = hue / 360.0;
            for (int i = 0; i < px.Length; i += 4)
            {
                if (px[i + 3] == 0) continue;
                double b = px[i] / 255.0, g = px[i + 1] / 255.0, r = px[i + 2] / 255.0;
                if (hsl)
                {
                    ToHsl(r, g, b, out double h, out double s, out double l);
                    h = ((h + shift) % 1 + 1) % 1;
                    s = Math.Clamp(s * sat, 0, 1);
                    FromHsl(h, s, l, out r, out g, out b);
                    r *= light; g *= light; b *= light;
                }
                r *= tr; g *= tg; b *= tb;
                px[i] = (byte)Math.Clamp(Math.Round(b * 255), 0, 255);
                px[i + 1] = (byte)Math.Clamp(Math.Round(g * 255), 0, 255);
                px[i + 2] = (byte)Math.Clamp(Math.Round(r * 255), 0, 255);
            }
        }

        public static void ToHsl(double r, double g, double b, out double h, out double s, out double l)
        {
            double max = Math.Max(r, Math.Max(g, b)), min = Math.Min(r, Math.Min(g, b)), c = max - min;
            l = (max + min) / 2;
            if (c < 1e-9) { h = 0; s = 0; return; }
            s = c / (1 - Math.Abs(2 * l - 1) + 1e-10);
            if (max == r) h = ((g - b) / c % 6 + 6) % 6;
            else if (max == g) h = (b - r) / c + 2;
            else h = (r - g) / c + 4;
            h /= 6;
        }
        public static void FromHsl(double h, double s, double l, out double r, out double g, out double b)
        {
            double c = (1 - Math.Abs(2 * l - 1)) * s;
            double hp = h * 6, x = c * (1 - Math.Abs(hp % 2 - 1)), m = l - c / 2;
            (r, g, b) = hp switch { < 1 => (c, x, 0.0), < 2 => (x, c, 0.0), < 3 => (0.0, c, x), < 4 => (0.0, x, c), < 5 => (x, 0.0, c), _ => (c, 0.0, x) };
            r += m; g += m; b += m;
        }

        public static BitmapSource Apply(BitmapSource src, float hue, float sat, float light, float[] tint)
        {
            var conv = new FormatConvertedBitmap(src, PixelFormats.Bgra32, null, 0);
            int w = conv.PixelWidth, h = conv.PixelHeight;
            var px = new byte[w * h * 4];
            conv.CopyPixels(px, w * 4, 0);
            Apply(px, hue, sat, light, tint);
            var o = BitmapSource.Create(w, h, 96, 96, PixelFormats.Bgra32, null, px, w * 4);
            o.Freeze();
            return o;
        }

        static string Id(string src, float hue, float sat, float light, float[] tint)
        {
            string s = FormattableString.Invariant($"{Path.GetFullPath(src)}|{File.GetLastWriteTimeUtc(src).Ticks}|{hue:0.##}|{sat:0.###}|{light:0.###}|{(White(tint) ? "-" : string.Join(",", tint.Take(3).Select(v => v.ToString("0.###", CultureInfo.InvariantCulture))))}");
            return Convert.ToHexString(SHA1.HashData(Encoding.UTF8.GetBytes(s)))[..12].ToLowerInvariant();
        }
        // Short id of a tone (hue/saturation/brightness only), for installed file names
        public static string Suffix(float hue, float sat, float light) =>
            Convert.ToHexString(SHA1.HashData(Encoding.UTF8.GetBytes(FormattableString.Invariant($"{hue:0.##}|{sat:0.###}|{light:0.###}"))))[..8].ToLowerInvariant();

        public static void Bake(string src, string dst, float hue, float sat, float light, float[] tint)
        {
            var bi = new BitmapImage();
            bi.BeginInit(); bi.CacheOption = BitmapCacheOption.OnLoad; bi.CreateOptions = BitmapCreateOptions.IgnoreColorProfile; bi.UriSource = new Uri(src); bi.EndInit(); bi.Freeze();
            var o = Apply(bi, hue, sat, light, tint);
            Directory.CreateDirectory(Path.GetDirectoryName(dst));
            string tmp = dst + ".tmp";
            using (var f = File.Create(tmp)) { var enc = new PngBitmapEncoder(); enc.Frames.Add(BitmapFrame.Create(o)); enc.Save(f); }
            File.Move(tmp, dst, true);
        }

        public static string CacheDir => Path.Combine(Path.GetTempPath(), "HallownestEditor", "tone");
        static readonly object gate = new();
        static readonly System.Collections.Concurrent.ConcurrentDictionary<string, string> memo = new();
        // A toned copy of the picture for previews (cached on disk); the source itself when nothing changes.
        public static string TonedPath(string src, float hue, float sat, float light, float[] tint)
        {
            if (src == null || IsIdentity(hue, sat, light) && White(tint)) return src;
            string memoKey = FormattableString.Invariant($"{src}|{hue}|{sat}|{light}|{(White(tint) ? "-" : $"{tint[0]},{tint[1]},{tint[2]}")}");
            if (memo.TryGetValue(memoKey, out var known)) return known;
            if (!File.Exists(src)) return src;
            string dst = Path.Combine(CacheDir, Id(src, hue, sat, light, tint) + ".png");
            lock (gate)
            {
                if (!File.Exists(dst))
                    try { Bake(src, dst, hue, sat, light, tint); } catch { return src; }
            }
            memo[memoKey] = dst;
            return dst;
        }
    }
}
