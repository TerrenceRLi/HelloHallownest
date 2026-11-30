using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;

namespace HallownestEditor
{
    // Rock items ("solid" ops) as shapes: a rectangle (x0..y1) or an outline (points, world, counter-clockwise),
    // and merging rock drawn on the tile grid into one outline - like painting tiles.
    public static class RockShapes
    {
        // The outline of a rock (its rectangle's corners when it has no points).
        public static Point[] Outline(EditOp op)
        {
            if (op.points != null && op.points.Length >= 3) return op.points.Select(p => new Point(p[0], p[1])).ToArray();
            var r = Document.OpRect(op);
            return new[] { new Point(r.Left, r.Top), new Point(r.Right, r.Top), new Point(r.Right, r.Bottom), new Point(r.Left, r.Bottom) };
        }

        // Sets the outline and keeps x0..y1 as its bounding box (moving, resizing and hit tests use that).
        public static void SetOutline(EditOp op, IList<Point> pts)
        {
            op.points = pts.Select(p => new[] { MapView.R(p.X), MapView.R(p.Y) }).ToArray();
            op.x0 = MapView.R(pts.Min(p => p.X)); op.x1 = MapView.R(pts.Max(p => p.X));
            op.y0 = MapView.R(pts.Min(p => p.Y)); op.y1 = MapView.R(pts.Max(p => p.Y));
        }

        public static bool Contains(IList<Point> poly, Point p)
        {
            bool inside = false;
            for (int i = 0, j = poly.Count - 1; i < poly.Count; j = i++)
                if ((poly[i].Y > p.Y) != (poly[j].Y > p.Y) &&
                    p.X < (poly[j].X - poly[i].X) * (p.Y - poly[i].Y) / (poly[j].Y - poly[i].Y) + poly[i].X)
                    inside = !inside;
            return inside;
        }

        public static Point[] CounterClockwise(Point[] poly)
        {
            double s = 0;
            for (int i = 0; i < poly.Length; i++) { var a = poly[i]; var b = poly[(i + 1) % poly.Length]; s += a.X * b.Y - b.X * a.Y; }
            return s >= 0 ? poly : poly.Reverse().ToArray();
        }

        private static bool IsWhole(double v) => Math.Abs(v - Math.Round(v)) < 1e-4;

        // The tiles a rock covers, if it lies on the tile grid (whole-unit corners, straight sides); else null.
        public static HashSet<(int x, int y)> Tiles(EditOp op)
        {
            var poly = Outline(op);
            if (!poly.All(p => IsWhole(p.X) && IsWhole(p.Y))) return null;
            for (int i = 0; i < poly.Length; i++)
            {
                var a = poly[i]; var b = poly[(i + 1) % poly.Length];
                if (!(Math.Abs(a.X - b.X) < 1e-4 || Math.Abs(a.Y - b.Y) < 1e-4)) return null;
            }
            int x0 = (int)Math.Round(poly.Min(p => p.X)), x1 = (int)Math.Round(poly.Max(p => p.X));
            int y0 = (int)Math.Round(poly.Min(p => p.Y)), y1 = (int)Math.Round(poly.Max(p => p.Y));
            var cells = new HashSet<(int, int)>();
            for (int x = x0; x < x1; x++)
                for (int y = y0; y < y1; y++)
                    if (Contains(poly, new Point(x + 0.5, y + 0.5))) cells.Add((x, y));
            return cells;
        }

        public static bool Touch(HashSet<(int x, int y)> a, HashSet<(int x, int y)> b) =>
            a.Any(c => b.Contains(c) || b.Contains((c.x + 1, c.y)) || b.Contains((c.x - 1, c.y)) || b.Contains((c.x, c.y + 1)) || b.Contains((c.x, c.y - 1)));

        // The outline of a set of tiles as one counter-clockwise polygon with only its corners; null when the
        // tiles don't make one simple shape (separate pieces, a hole, or two tiles touching only at a corner).
        public static Point[] TraceTiles(HashSet<(int x, int y)> cells)
        {
            if (cells.Count == 0) return null;
            var next = new Dictionary<(int, int), List<(int, int)>>();
            void Edge((int, int) a, (int, int) b) { if (!next.TryGetValue(a, out var l)) next[a] = l = new(); l.Add(b); }
            foreach (var (x, y) in cells)
            {
                if (!cells.Contains((x, y - 1))) Edge((x, y), (x + 1, y));          // bottom, going right
                if (!cells.Contains((x + 1, y))) Edge((x + 1, y), (x + 1, y + 1));  // right, going up
                if (!cells.Contains((x, y + 1))) Edge((x + 1, y + 1), (x, y + 1));  // top, going left
                if (!cells.Contains((x - 1, y))) Edge((x, y + 1), (x, y));          // left, going down
            }
            if (next.Values.Any(l => l.Count != 1)) return null;   // a corner shared by two pieces
            int total = next.Count;
            var start = next.Keys.OrderBy(k => k.Item2).ThenBy(k => k.Item1).First();
            var loop = new List<(int x, int y)> { start };
            var cur = next[start][0];
            while (cur != start)
            {
                loop.Add(cur);
                if (loop.Count > total) return null;
                cur = next[cur][0];
            }
            if (loop.Count != total) return null;                  // more than one loop: a hole or separate pieces
            // keep only the corners
            var corners = new List<Point>();
            for (int i = 0; i < loop.Count; i++)
            {
                var p = loop[(i + loop.Count - 1) % loop.Count]; var c = loop[i]; var n = loop[(i + 1) % loop.Count];
                bool straight = (p.x == c.x && c.x == n.x) || (p.y == c.y && c.y == n.y);
                if (!straight) corners.Add(new Point(c.x, c.y));
            }
            return corners.ToArray();
        }

        // Rock drawn with the Rock tool over or next to tile-grid rock of this room: the rocks it joins and their
        // merged outline. Empty when it joins nothing, or when the result isn't one simple shape.
        public static (List<EditOp> joined, Point[] outline) MergeDrawn(IEnumerable<EditOp> rocks, Rect drawn)
        {
            var add = new HashSet<(int x, int y)>();
            for (int x = (int)Math.Round(drawn.Left); x < (int)Math.Round(drawn.Right); x++)
                for (int y = (int)Math.Round(drawn.Top); y < (int)Math.Round(drawn.Bottom); y++)
                    add.Add((x, y));
            if (add.Count == 0) return (new(), null);
            var joined = new List<EditOp>();
            var all = new HashSet<(int x, int y)>(add);
            // repeat: a rock joined through another joined rock counts too
            var candidates = rocks.Select(r => (r, t: Tiles(r))).Where(c => c.t != null && c.t.Count > 0).ToList();
            bool grew = true;
            while (grew)
            {
                grew = false;
                foreach (var c in candidates.Where(c => !joined.Contains(c.r)).ToList())
                    if (Touch(c.t, all)) { joined.Add(c.r); all.UnionWith(c.t); grew = true; }
            }
            if (joined.Count == 0) return (joined, null);
            var outline = TraceTiles(all);
            return outline == null ? (new(), null) : (joined, outline);
        }

        // Distance from p to the segment a-b.
        public static double SegmentDistance(Point p, Point a, Point b)
        {
            var ab = b - a; double len = ab.LengthSquared;
            double t = len < 1e-12 ? 0 : Math.Clamp(((p - a) * ab) / len, 0, 1);
            return (p - (a + ab * t)).Length;
        }
    }
}
