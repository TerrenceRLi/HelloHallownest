using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace HallownestEditor
{
    // Style mapping (Library > Style mapping). A row is one object with a picture per style ("Wall A": a Crossroads
    // wall, its Greenpath counterpart, ...). Each cell may carry an edit (rotation, scale, crop) made in the edit
    // screen. Styles that come from rooms (Library.Styles: Crossroads, Greenpath, Fog Canyon) contain the pictures
    // visible in their rooms; the user can add styles, add pictures to a style and delete pictures from one.
    // "Reskin rooms": in the chosen rooms every picture that isn't in the target style becomes the target-style picture
    // of its row (no row / no target picture: unchanged) - written as reskin rules (Reskin.cs, tagged with the style).
    // Saved in style-map.json next to editor-edits.json (the user's work: never committed).
    public static class StyleMap
    {
        public class Cell
        {
            public string key { get; set; }                 // sprite name or "imported/NAME"
            public float rot { get; set; }                  // degrees counter-clockwise around the pivot
            public float sx { get; set; } = 1;
            public float sy { get; set; } = 1;
            public float[] crop { get; set; }               // x0, y0, x1, y1 (0..1 from the bottom-left); null = whole picture
            public float dx { get; set; }                    // move (room units, before the object's own rotation/scale)
            public float dy { get; set; }
            public List<Cell> parts { get; set; }            // more pictures joined to this one (drawn on top in order); null = none
            // tone (Tone.cs): hue rotation in degrees, saturation and brightness factors; tint = the renderer colour
            // (r, g, b 0..1) the replaced object gets - null keeps the object's own colour
            public float hue { get; set; }
            public float sat { get; set; } = 1;
            public float light { get; set; } = 1;
            public float[] tint { get; set; }
            public bool HasTone => !Tone.IsIdentity(hue, sat, light) || tint != null;
            public bool HasEdit => rot != 0 || sx != 1 || sy != 1 || crop != null || dx != 0 || dy != 0 || parts is { Count: > 0 } || HasTone;
            // one way: in this row the picture is only a replacement - its own style's rooms don't turn it into the row's
            // other pictures (e.g. a glow edited small to stand in for Greenpath mist must not become a 10x stretched mist bar)
            public bool oneWay { get; set; }
            // locked by the user: this mapping is final - the editor won't change it and agents' scripts must leave it
            // (and the pictures it uses) alone; in the reskin it wins over any other row mapping the same picture
            public bool locked { get; set; }
            public Cell Copy() => new() { key = key, rot = rot, sx = sx, sy = sy, dx = dx, dy = dy, crop = (float[])crop?.Clone(), parts = parts?.Select(p => p.Copy()).ToList(),
                                          hue = hue, sat = sat, light = light, tint = (float[])tint?.Clone(), oneWay = oneWay, locked = locked };
        }
        public class Row
        {
            public string name { get; set; }
            public Dictionary<string, Cell> cells { get; set; } = new();   // style -> picture
        }
        public class StyleDef
        {
            public string name { get; set; }
            public bool fromRooms { get; set; }              // its pictures come from its rooms (can't be deleted)
            public List<string> added { get; set; } = new();
            public List<string> removed { get; set; } = new();
        }
        public class Apply { public string style { get; set; } public List<string> rooms { get; set; } = new(); }
        public class FileData
        {
            public int version { get; set; } = 3;            // 1/2: rows {name, from, to:{style:key}} (Crossroads -> others)
            public List<StyleDef> styles { get; set; } = new();
            public List<Row> rows { get; set; } = new();
            public List<Apply> apply { get; set; } = new();
        }
        class OldRow { public string name { get; set; } public string from { get; set; } public Dictionary<string, string> to { get; set; } = new(); }

        public static FileData Data = new();
        public static string FilePath => System.IO.Path.Combine(System.IO.Path.GetDirectoryName(System.IO.Path.GetFullPath(Paths.EditsFile)), "style-map.json");
        static Dictionary<string, HashSet<string>> objects = new();

        public static IEnumerable<string> StyleNames => Data.styles.Select(s => s.name);
        public static StyleDef Def(string style) => Data.styles.FirstOrDefault(s => s.name == style);

        // ---------- load / save ----------
        public static void Load()
        {
            Data = null;
            try
            {
                if (File.Exists(FilePath))
                {
                    var text = File.ReadAllText(FilePath);
                    LastText = text;
                    using var doc = JsonDocument.Parse(text);
                    int version = doc.RootElement.TryGetProperty("version", out var v) ? v.GetInt32() : 1;
                    if (version >= 3) Data = JsonSerializer.Deserialize<FileData>(text, Json.Read);
                    else
                    {
                        var old = doc.RootElement.TryGetProperty("rows", out var r) ? JsonSerializer.Deserialize<List<OldRow>>(r.GetRawText(), Json.Read) : new();
                        Data = FromOld(old);
                    }
                }
            }
            catch { Data = null; }
            Data ??= Initial();
            MergeStyles();
            foreach (var s in Library.Styles) if (Def(s) == null) Data.styles.Add(new StyleDef { name = s, fromRooms = true });
            Rebuild();
            Ensure();
            Save();
        }

        // Styles the user merged into another (2026-12-06): Mantis Village -> Fungal Wastes, Isma's Grove -> Royal Waterways
        // (kept as area styles inside them). Moves their cells into the kept style's column (a cell there wins; an
        // edited/locked cell of the old style that would be lost keeps its own row), their added/removed lists and applies.
        public static readonly Dictionary<string, string> Merged = new() { ["Mantis Village"] = "Fungal Wastes", ["Isma's Grove"] = "Royal Waterways" };
        static void MergeStyles()
        {
            foreach (var (old, into) in Merged)
            {
                var od = Def(old);
                if (od == null) continue;
                var nd = Def(into);
                if (nd == null) { od.name = into; nd = od; }
                else
                {
                    foreach (var k in od.added) if (!nd.added.Contains(k)) nd.added.Add(k);
                    foreach (var k in od.removed) if (!nd.removed.Contains(k) && !nd.added.Contains(k)) nd.removed.Add(k);
                    Data.styles.Remove(od);
                }
                var moved = new List<Row>();
                foreach (var r in Data.rows)
                {
                    if (!r.cells.TryGetValue(old, out var c)) continue;
                    r.cells.Remove(old);
                    if (!r.cells.TryGetValue(into, out var c2)) r.cells[into] = c;
                    else if (c2.key != c.key || c.locked || c.HasEdit || c.parts != null)
                        moved.Add(new Row { name = r.name + " (" + old + ")", cells = { [into] = c } });
                }
                Data.rows.AddRange(moved);
                foreach (var a in Data.apply) if (a.style == old) a.style = into;
            }
        }

        // the text last read or written by this editor: a different file on disk means someone else changed it
        public static string LastText;
        public static void Save()
        {
            LastText = JsonSerializer.Serialize(Data, Json.Write);
            File.WriteAllText(FilePath, LastText);
            Changed?.Invoke();
        }
        public static Action Changed;

        // A new file: a row per picture visible in any style that comes from rooms, with a cell in every such style
        // it's visible in (so a picture used unchanged in two styles is one row matched to itself).
        public static FileData Initial()
        {
            var data = new FileData { styles = Library.Styles.Select(s => new StyleDef { name = s, fromRooms = true }).ToList() };
            foreach (var p in Library.AllPictures.Where(p => Library.Styles.Any(s => Library.InStyle(p, s)))
                                                 .OrderBy(p => Array.FindIndex(Library.Styles, s => Library.InStyle(p, s))).ThenBy(p => p.Category).ThenByDescending(p => p.Uses.Count(u => u.visible)))
            {
                var row = new Row { name = NextName(data, p.Category) };
                foreach (var s in Library.Styles.Where(s => Library.InStyle(p, s))) row.cells[s] = new Cell { key = p.Key };
                data.rows.Add(row);
            }
            return data;
        }

        // Versions 1/2 (Crossroads rows with "to" per style): rows keep their names and matches; Ensure() adds the rest.
        static FileData FromOld(List<OldRow> old)
        {
            var data = new FileData { styles = Library.Styles.Select(s => new StyleDef { name = s, fromRooms = true }).ToList() };
            foreach (var o in old.Where(o => o.from != null))
            {
                var row = new Row { name = o.name };
                row.cells["Crossroads"] = new Cell { key = o.from };
                foreach (var kv in o.to ?? new()) if (kv.Value != null) row.cells[kv.Key] = new Cell { key = kv.Value };
                data.rows.Add(row);
            }
            return data;
        }

        // ---------- objects of a style ----------
        public static void Rebuild()
        {
            objects = new();
            foreach (var d in Data.styles)
            {
                var set = new HashSet<string>(d.added);
                if (d.fromRooms) foreach (var p in Library.AllPictures) if (Library.InStyle(p, d.name)) set.Add(p.Key);
                set.ExceptWith(d.removed);
                // a picture used in this style's column belongs to the style (the user, 2026-12-05: a Greenpath picture used
                // for Fog Canyon shows under Fog Canyon in the picker), even if it was once taken out of the style
                foreach (var r in Data.rows) if (r.cells.TryGetValue(d.name, out var c) && c.key != null) set.Add(c.key);
                objects[d.name] = set;
            }
        }
        public static HashSet<string> Objects(string style) => objects.TryGetValue(style, out var s) ? s : new();
        public static bool InStyle(string key, string style) => Objects(style).Contains(key);

        // Every picture of every style has a row with it in that style's cell; rows left empty are dropped.
        public static void Ensure()
        {
            foreach (var d in Data.styles)
            {
                var referenced = new HashSet<string>(Data.rows.Select(r => r.cells.TryGetValue(d.name, out var c) ? c.key : null).Where(k => k != null));
                // the same picture already in a row (in another style): it joins that row, matched to itself
                var byKey = new Dictionary<string, Row>();
                // - only a row that holds nothing but that picture, unedited: joining a row that maps other pictures to it
                // (or where it is a one-way, locked or edited choice) would create mappings nobody made (2026-12-06)
                foreach (var r in Data.rows)
                    if (!r.cells.ContainsKey(d.name) && r.cells.Count > 0 && r.cells.Values.All(c => !c.oneWay && !c.locked && !c.HasEdit) &&
                        r.cells.Values.Select(c => c.key).Distinct().Count() == 1)
                        byKey.TryAdd(r.cells.Values.First().key, r);
                foreach (var key in Objects(d.name).Where(k => !referenced.Contains(k)).OrderBy(k => Pic(k)?.Category).ThenBy(k => k))
                {
                    if (byKey.TryGetValue(key, out var same) && !same.cells.ContainsKey(d.name)) { same.cells[d.name] = new Cell { key = key }; continue; }
                    Data.rows.Add(new Row { name = NextName(Data, Pic(key)?.Category), cells = { [d.name] = new Cell { key = key } } });
                }
            }
            Data.rows.RemoveAll(r => r.cells.Count == 0);
            MergeCopies();
        }

        // ---------- changes (each saves) ----------
        // Puts a picture into a row's cell. A picture from elsewhere joins the style. A row that only held this picture in
        // this style (made by Ensure) is merged away; a picture that was in the cell before gets its own row back.
        public static bool IsLocked(Row row, string style) => row.cells.TryGetValue(style, out var c) && c.locked;
        public static void SetLocked(Row row, string style, bool on)
        {
            if (!row.cells.TryGetValue(style, out var c)) return;
            c.locked = on; Save();
        }
        public static void SetCell(Row row, string style, Cell cell)
        {
            if (IsLocked(row, style)) return;   // locked mappings don't change
            row.cells[style] = cell;
            var def = Def(style);
            if (def != null && !InStyle(cell.key, style)) { if (!def.added.Contains(cell.key)) def.added.Add(cell.key); def.removed.Remove(cell.key); Rebuild(); }
            Data.rows.RemoveAll(r => r != row && r.cells.Count == 1 && r.cells.TryGetValue(style, out var c) && c.key == cell.key && !c.HasEdit);
            Ensure();
            Save();
        }
        // Rows holding the same picture in a style are merged when nothing is lost: every other style has at most one
        // distinct cell among them (same picture and edits) and their cells in this style are identical. Rows that differ
        // are kept - each maps another picture into this one (e.g. two Greenpath pictures that both become one wall).
        public static int MergeCopies()
        {
            int merged = 0;
            foreach (var st in Data.styles.Select(x => x.name).ToList())
                foreach (var g in Data.rows.Where(r => r.cells.ContainsKey(st)).GroupBy(r => r.cells[st].key).Where(g => g.Count() > 1).ToList())
                {
                    var list = g.ToList();
                    if (list.Any(r => r.cells.Values.Any(c => c.locked))) continue;   // locked mappings stay exactly as they are
                    bool ok = list.Skip(1).All(r => SameCell(r.cells[st], list[0].cells[st]));
                    foreach (var o in list.SelectMany(r => r.cells.Keys).Distinct().Where(o => o != st))
                    {
                        var cs = list.Where(r => r.cells.ContainsKey(o)).Select(r => r.cells[o]).ToList();
                        if (cs.Skip(1).Any(c => !SameCell(c, cs[0]))) ok = false;
                    }
                    if (!ok) continue;
                    foreach (var r in list.Skip(1))
                    {
                        foreach (var kv in r.cells) list[0].cells.TryAdd(kv.Key, kv.Value);
                        Data.rows.Remove(r); merged++;
                    }
                }
            return merged;
        }
        static bool SameCell(Cell a, Cell b) => JsonSerializer.Serialize(a) == JsonSerializer.Serialize(b);
        // Removes one mapping (the row's picture in a style); a row left with just one picture that another row also holds goes.
        public static void RemoveMapping(Row row, string style)
        {
            if (IsLocked(row, style)) return;
            row.cells.Remove(style);
            if (row.cells.Count <= 1 && Data.rows.Any(r => r != row && row.cells.All(kv => r.cells.TryGetValue(kv.Key, out var c) && c.key == kv.Value.key))) Data.rows.Remove(row);
            Rebuild();   // a picture only in the style because this cell used it leaves it again
            Ensure();
            Save();
        }
        public static void ClearCell(Row row, string style)
        {
            if (IsLocked(row, style)) return;
            row.cells.Remove(style);
            Rebuild();
            Ensure();
            Save();
        }
        // Takes a picture out of a style: every cell holding it in that style is emptied.
        public static void DeleteObject(string style, string key)
        {
            var def = Def(style);
            if (def == null) return;
            def.added.Remove(key);
            if (def.fromRooms && !def.removed.Contains(key)) def.removed.Add(key);
            foreach (var r in Data.rows) if (r.cells.TryGetValue(style, out var c) && c.key == key) r.cells.Remove(style);
            Rebuild();
            Ensure();
            Save();
        }
        public static Row AddObject(string style, string key)
        {
            var def = Def(style);
            if (def != null && !InStyle(key, style)) { if (!def.added.Contains(key)) def.added.Add(key); def.removed.Remove(key); Rebuild(); }
            var row = Data.rows.FirstOrDefault(r => r.cells.TryGetValue(style, out var c) && c.key == key);
            if (row == null) { row = new Row { name = NextName(Data, Pic(key)?.Category), cells = { [style] = new Cell { key = key } } }; Data.rows.Add(row); }
            Save();
            return row;
        }
        public static void AddStyle(string name)
        {
            if (Def(name) != null) return;
            Data.styles.Add(new StyleDef { name = name });
            Rebuild();
            Save();
        }
        public static bool DeleteStyle(string name)
        {
            var def = Def(name);
            if (def == null || def.fromRooms) return false;
            Data.styles.Remove(def);
            foreach (var r in Data.rows) r.cells.Remove(name);
            Data.apply.RemoveAll(a => a.style == name);
            Rebuild();
            Ensure();
            Save();
            WriteReskin();
            return true;
        }

        // ---------- reskin rules ----------
        // In the rooms of each Apply: a picture not in the target style, found in a row with a target picture, becomes
        // that picture. The edits of both cells are combined: the target's rotation/scale relative to the source's.
        // The target style's pictures that a row from another column may not replace (see Rules). Pictures that are in the
        // style only through an area style joined to it later (Queen's Station joined Fog Canyon, 2026-12-06) don't count:
        // the user's existing mappings of them (station poles, benches, tunnels from Crossroads) keep applying everywhere.
        static readonly Dictionary<string, string[]> JoinedZones = new() { ["Fog Canyon"] = new[] { "QUEENS_STATION" } };
        static HashSet<string> RuleKeep(string style)
        {
            var keep = Objects(style);
            if (!JoinedZones.TryGetValue(style, out var zones)) return keep;
            var def = Def(style);
            bool Joined(string room) => Library.RoomZones.TryGetValue(room, out var z) && zones.Contains(z);
            var pics = Library.AllPictures.GroupBy(p => p.Key).ToDictionary(g => g.Key, g => g.First());
            // pictures the user put in the style's column (a target of another picture, or an edited/locked cell); rows that only
            // hold the picture itself are the editor's own bookkeeping and don't count
            var inColumn = new HashSet<string>(Data.rows.Where(r => r.cells.TryGetValue(style, out var c) &&
                    (c.HasEdit || c.locked || c.oneWay || r.cells.Values.Any(o => o.key != c.key)))
                .Select(r => r.cells[style].key));
            // drop only pictures that are in the style just because a joined area's rooms use them
            var r = new HashSet<string>(keep.Where(k => def?.added.Contains(k) == true || inColumn.Contains(k) || !pics.TryGetValue(k, out var p) ||
                                                       p.Uses.Any(u => u.visible && Library.StyleOf(u.room) == style && !Joined(u.room)) ||
                                                       !p.Uses.Any(u => u.visible && Joined(u.room))));
            return r;
        }
        public static List<ReskinRule> Rules()
        {
            var rules = new List<ReskinRule>();
            foreach (var a in Data.apply.Where(a => a.rooms.Count > 0 && Def(a.style) != null))
            // The rooms are taken per their own style: a picture mapped in several rows uses the row whose source cell is in
            // the room's own style first (a Crossroads room uses the Crossroads column's mapping, not the Fog Canyon one).
            foreach (var group in a.rooms.GroupBy(r => Library.StyleOf(r) ?? ""))
            {
                var keep = RuleKeep(a.style);
                var done = new HashSet<string>();
                // a locked mapping wins: its rows go first, so no newer row can take the same picture
                // (locked rows first, each part own style's column first)
                IEnumerable<(Row row, string style, Cell from)> Part(IEnumerable<Row> rs) =>
                    rs.SelectMany(r => r.cells.Where(kv => kv.Key == group.Key).Select(kv => (row: r, style: kv.Key, from: kv.Value)))
                      .Concat(rs.SelectMany(r => r.cells.Where(kv => kv.Key != group.Key).Select(kv => (row: r, style: kv.Key, from: kv.Value))));
                var cells = Part(Data.rows.Where(r => r.cells.TryGetValue(a.style, out var c) && c.locked).ToList())
                    .Concat(Part(Data.rows.Where(r => !(r.cells.TryGetValue(a.style, out var c) && c.locked)).ToList()));
                foreach (var (row, style, from) in cells)
                {
                    if (!row.cells.TryGetValue(a.style, out var to)) continue;
                    {
                        // A picture mapped to itself stays as it is - unless the row recolours it in place (same picture, with
                        // a tone). A picture that is also in the target style (e.g. fungd_arch_back_02, used in both Crossroads and
                        // Greenpath rooms) is replaced only by a row that maps it in the room's own style's column (the user's
                        // Crossroads -> Greenpath choice), or by a locked mapping - not by another column's row.
                        bool selfTone = from.key == to.key && to.HasTone;
                        if (style == a.style || from.oneWay || from.key == to.key && !to.HasTone || keep.Contains(from.key) && !selfTone && !to.locked && style != group.Key
                            || from.key.StartsWith("imported/") || !done.Add(from.key)) continue;
                        rules.Add(new ReskinRule
                        {
                            from = from.key, to = to.key, rooms = group.ToList(), fit = "keep", style = a.style,
                            rot = to.rot - from.rot, sx = to.sx / (from.sx == 0 ? 1 : from.sx), sy = to.sy / (from.sy == 0 ? 1 : from.sy),
                            dx = to.dx - from.dx, dy = to.dy - from.dy,
                            crop = to.crop, note = row.name,
                            hue = to.hue, sat = to.sat, light = to.light, tint = to.tint,
                            parts = to.parts is { Count: > 0 } ? to.parts.Select(p => new ReskinPart
                            {
                                to = p.key, rot = p.rot - from.rot, sx = p.sx / (from.sx == 0 ? 1 : from.sx), sy = p.sy / (from.sy == 0 ? 1 : from.sy),
                                dx = p.dx - from.dx, dy = p.dy - from.dy, crop = p.crop,
                                hue = p.hue, sat = p.sat, light = p.light, tint = p.tint,
                            }).ToList() : null,
                        });
                    }
                }
            }
            return rules;
        }
        // Replaces the style mapping's rules in reskin.json (hand-made ones stay) and installs them for the game.
        public static string WriteReskin()
        {
            Reskin.Load();
            Reskin.File_.rules.RemoveAll(r => r.style != null);
            Reskin.File_.rules.AddRange(Rules());
            return Reskin.Save();
        }
        public static Apply ApplyFor(string room) => Data.apply.FirstOrDefault(a => a.rooms.Contains(room));
        public const string Original = "Original";
        // The tint (renderer colour) a picture has in a style's own rooms: the most common one among its visible uses
        static readonly Dictionary<string, float[]> nativeTints = new();
        public static float[] NativeTint(string key, string style)
        {
            if (key == null || style == null) return null;
            string ck = style + "|" + key;
            if (nativeTints.TryGetValue(ck, out var known)) return known;
            return nativeTints[ck] = NativeTintOf(key, style);
        }
        static float[] NativeTintOf(string key, string style)
        {
            var p = Library.AllPictures.FirstOrDefault(x => x.Key == key);
            if (p == null) return null;
            var uses = p.Uses.Where(u => u.visible && u.color is { Length: >= 3 } && Library.StyleOf(u.room) == style).ToList();
            if (uses.Count == 0) return null;
            return uses.GroupBy(u => string.Join(",", u.color.Take(3).Select(v => Math.Round(v, 2))))
                       .OrderByDescending(g => g.Count()).First().First().color.Take(3).Select(v => (float)Math.Round(v, 3)).ToArray();
        }
        public static string ToneText(Cell c) =>
            "tone" + (Math.Abs(c.hue) >= 0.05 ? $" hue {c.hue:+0;-0}°" : "") + (Math.Abs(c.sat - 1) >= 1e-3 ? $" sat {c.sat:0.##}" : "") + (Math.Abs(c.light - 1) >= 1e-3 ? $" bright {c.light:0.##}" : "")
            + (c.tint is { Length: >= 3 } t ? $" tint {t[0]:0.##},{t[1]:0.##},{t[2]:0.##}" : "");

        // The room view's Style list: names and the room's current style straight from the file (no library scan).
        public static List<string> ReadStyleNames()
        {
            try
            {
                using var doc = JsonDocument.Parse(File.ReadAllText(FilePath));
                if (doc.RootElement.TryGetProperty("styles", out var st) && st.ValueKind == JsonValueKind.Array && st.GetArrayLength() > 0)
                    return st.EnumerateArray().Select(x => x.GetProperty("name").GetString()).ToList();
            }
            catch { }
            return Library.Styles.ToList();
        }
        // room -> style it is reskinned to (from the file, without loading the whole mapping)
        public static Dictionary<string, string> ReadAppliedAll()
        {
            var d = new Dictionary<string, string>();
            try
            {
                using var doc = JsonDocument.Parse(File.ReadAllText(FilePath));
                if (doc.RootElement.TryGetProperty("apply", out var ap) && ap.ValueKind == JsonValueKind.Array)
                    foreach (var x in ap.EnumerateArray())
                        foreach (var r in x.GetProperty("rooms").EnumerateArray()) d[r.GetString()] = x.GetProperty("style").GetString();
            }
            catch { }
            return d;
        }
        public static string ReadApplied(string room)
        {
            try
            {
                using var doc = JsonDocument.Parse(File.ReadAllText(FilePath));
                if (doc.RootElement.TryGetProperty("apply", out var ap) && ap.ValueKind == JsonValueKind.Array)
                    foreach (var a in ap.EnumerateArray())
                        if (a.TryGetProperty("rooms", out var rs) && rs.EnumerateArray().Any(r => r.GetString() == room)) return a.GetProperty("style").GetString();
            }
            catch { }
            return null;
        }

        // The room view's Refresh: re-read the library and style-map.json (edited in the Library or by another tool), rebuild
        // the reskin rules from them and install them (reskin.json + pictures) - the room view and the game then draw the
        // current mapping (cell edits are saved at once but only turned into rules here or when a room's style changes).
        public static string RefreshReskin()
        {
            Library.Scan();
            Load();
            var msg = WriteReskin();
            int rooms = Data.apply.Sum(x => x.rooms.Count);
            return $"Refreshed from the Library: {Data.rows.Count} mapping rows, {rooms} reskinned room{(rooms == 1 ? "" : "s")}; {msg}";
        }

        // Reskins one room to a style, or back to the original (style = Original). The room's own data (export, edits) is
        // never changed: a reskin is only rules applied on top, so the original is always one choice away.
        // ---------- whole areas ----------
        // the area a room belongs to (Fog Canyon and Queen's Gardens apart by their map zone)
        public static string AreaOf(string room)
        {
            if (Library.RoomZones.TryGetValue(room, out var z))
            {
                if (z == "FOG_CANYON") return "Fog Canyon";
                if (z == "ROYAL_GARDENS") return "Queen's Gardens";
                if (z == "MINES") return "Crystal Peak";
                if (z == "RESTING_GROUNDS") return "Resting Grounds";
                if (z == "CITY") return "City of Tears";
            }
            return LibraryWindow.Area(room);
        }
        public static List<string> ExportedRooms() => Directory.Exists(Paths.ExportRoot)
            ? Directory.GetDirectories(Paths.ExportRoot).Select(System.IO.Path.GetFileName).Where(r => File.Exists(System.IO.Path.Combine(Paths.ExportRoot, r, "scene.json"))).OrderBy(r => r).ToList()
            : new List<string>();
        // Reskins several rooms to a style at once (or back to Original); rooms already of that style stay original.
        public static string ReskinRooms(IEnumerable<string> rooms, string style)
        {
            if (Library.AllPictures.Count == 0) Library.Scan();
            Load();
            int set = 0, own = 0, back = 0;
            var list = rooms.Distinct().ToList();
            foreach (var room in list)
            {
                bool had = Data.apply.Any(x => x.rooms.Contains(room));
                foreach (var x in Data.apply) x.rooms.Remove(room);
                if (style == Original || Def(style) == null) { if (had) back++; continue; }
                if (Library.StyleOf(room) == style) { own++; continue; }
                var mine = Data.apply.FirstOrDefault(x => x.style == style);
                if (mine == null) Data.apply.Add(mine = new Apply { style = style });
                mine.rooms.Add(room); set++;
            }
            Data.apply.RemoveAll(x => x.rooms.Count == 0);
            Save();
            WriteReskin();
            return style == Original || Def(style) == null
                ? $"{list.Count} rooms back to their original pictures ({back} had a reskin)."
                : $"{set} rooms reskinned to {style}" + (own > 0 ? $" ({own} already {style}: left original)" : "") + ". The game shows it on the next room entry.";
        }

        public static string ReskinRoom(string room, string style)
        {
            if (Library.AllPictures.Count == 0) Library.Scan();
            Load();
            foreach (var a in Data.apply) a.rooms.Remove(room);
            if (style != Original && Def(style) != null)
            {
                var mine = Data.apply.FirstOrDefault(a => a.style == style);
                if (mine == null) Data.apply.Add(mine = new Apply { style = style });
                mine.rooms.Add(room);
            }
            Data.apply.RemoveAll(a => a.rooms.Count == 0);
            Save();
            WriteReskin();
            int n = Reskin.File_.rules.Count(r => r.style != null && r.rooms != null && r.rooms.Contains(room));
            return style == Original ? $"{room} is back to its original pictures."
                 : $"{room} reskinned to {style}: {n} kinds of pictures replaced (pictures without a {style} counterpart stay). The game shows it on the next room entry.";
        }

        // ---------- helpers ----------
        static readonly Dictionary<string, string> Singular = new()
        {
            ["Walls"] = "Wall", ["Floors"] = "Floor", ["Platforms"] = "Platform", ["Roofs & ceilings"] = "Roof",
            ["Rocks & rubble"] = "Rock", ["Hangings"] = "Hanging", ["Plants"] = "Plant", ["Bones & shells"] = "Bone",
            ["Pillars & arches"] = "Pillar", ["Buildings & structures"] = "Building", ["Decorations & props"] = "Decoration",
            ["Lights & glows"] = "Light", ["Fog & haze"] = "Fog", ["Water & liquids"] = "Water",
            ["Spikes & hazards"] = "Spikes", ["Backgrounds"] = "Background", ["Black fill & shadows"] = "Black fill",
            ["Imported"] = "Imported",
        };
        public static string NextName(FileData data, string category)
        {
            string stem = category != null && Singular.TryGetValue(category, out var s) ? s : "Object";
            var used = new HashSet<string>(data.rows.Select(r => r.name), StringComparer.OrdinalIgnoreCase);
            for (int i = 0; ; i++)
            {
                string letters = "";
                for (int n = i; n >= 0; n = n / 26 - 1) letters = (char)('A' + n % 26) + letters;
                if (!used.Contains(stem + " " + letters)) return stem + " " + letters;
            }
        }
        public static Library.Picture Pic(string key) => key == null || key.StartsWith("imported/") ? null : Library.AllPictures.FirstOrDefault(p => p.Key == key);
        public static string ImageFor(string key)
        {
            if (key == null) return null;
            if (key.StartsWith("imported/")) return Library.Imported.TryGetValue(key[9..], out var m) ? System.IO.Path.Combine(Library.ImportDir, m.key + ".png") : null;
            return Pic(key)?.Image;
        }
        // size and pivot of a picture (sprite file metadata; an export snapshot falls back to its pixel size at 64 px/unit)
        public static Library.SpriteMeta Meta(string key)
        {
            var m = Reskin.Meta(key);
            if (m != null) return m;
            var path = ImageFor(key);
            if (path == null || !File.Exists(path)) return null;
            try { var b = BitmapFrame.Create(new Uri(path), BitmapCreateOptions.DelayCreation, BitmapCacheOption.None); return new Library.SpriteMeta { key = key, name = key, w = b.PixelWidth, h = b.PixelHeight }; }
            catch { return null; }
        }
        public static string Label(string key) => key == null ? null : key.StartsWith("imported/") ? key[9..] + " (imported)" : key;
        public static string CategoryOf(string key) => key == null ? null : key.StartsWith("imported/") ? Library.ImportedCategory(key.Substring(9)) : Pic(key)?.Category;
    }

    // Lazily loaded thumbnail (decoded in the background at 44 px or the given height).
    public class Thumb : INotifyPropertyChanged
    {
        BitmapSource img; string loadedFor; readonly int height;
        public Thumb(int height = 44) { this.height = height; }
        public string Path { get; set; }
        public BitmapSource Image
        {
            get
            {
                if (Path == null) return null;
                if (loadedFor == Path) return img;
                loadedFor = Path; img = null;
                Queue.Enqueue((this, Path));
                if (!pumping) { pumping = true; Application.Current?.Dispatcher.BeginInvoke(System.Windows.Threading.DispatcherPriority.Background, new Action(Pump)); }
                return null;
            }
        }
        // Decoded one at a time on the UI thread at background priority (thread-pool decoding was held up for seconds).
        static readonly Queue<(Thumb t, string path)> Queue = new();
        static bool pumping;
        static void Pump()
        {
            var sw = System.Diagnostics.Stopwatch.StartNew();
            while (Queue.Count > 0 && sw.ElapsedMilliseconds < 30)
            {
                var (t, p) = Queue.Dequeue();
                if (t.loadedFor != p) continue;
                try
                {
                    var b = new BitmapImage(); b.BeginInit(); b.UriSource = new Uri(p); b.DecodePixelHeight = t.height; b.CacheOption = BitmapCacheOption.OnLoad; b.EndInit(); b.Freeze();
                    t.img = b; t.Changed?.Invoke();
                }
                catch { }
            }
            if (Queue.Count > 0) Application.Current?.Dispatcher.BeginInvoke(System.Windows.Threading.DispatcherPriority.Background, new Action(Pump));
            else pumping = false;
        }
        public bool IsLoaded => img != null;
        public bool Requested => loadedFor != null;
        public Action Changed;
        public event PropertyChangedEventHandler PropertyChanged;
        public void Notify() => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Image)));
    }


    // A room's overview picture with rectangles drawn on it (where-used) or dragged by the user (region picking).
    public class RoomOverview : Grid
    {
        readonly Image img = new() { Stretch = Stretch.Fill };
        readonly Canvas overlay = new() { Background = Brushes.Transparent };
        readonly Rectangle sel = new() { Stroke = Brushes.Gold, StrokeThickness = 2, Fill = new SolidColorBrush(Color.FromArgb(40, 255, 215, 0)), Visibility = Visibility.Collapsed };
        float[] size;
        Point dragStart; bool dragging;
        public string Room { get; private set; }
        public bool AllowDrag;
        public Action<Rect?> RegionChanged;   // room units

        public RoomOverview(double maxWidth)
        {
            MaxW = maxWidth;
            HorizontalAlignment = HorizontalAlignment.Left; VerticalAlignment = VerticalAlignment.Top;
            Children.Add(img); Children.Add(overlay); overlay.Children.Add(sel);
            overlay.MouseLeftButtonDown += (_, e) => { if (!AllowDrag) return; dragStart = e.GetPosition(overlay); dragging = true; overlay.CaptureMouse(); Place(dragStart, dragStart); };
            overlay.MouseMove += (_, e) => { if (dragging) Place(dragStart, e.GetPosition(overlay)); };
            overlay.MouseLeftButtonUp += (_, e) =>
            {
                if (!dragging) return;
                dragging = false; overlay.ReleaseMouseCapture();
                var r = new Rect(ToRoom(dragStart), ToRoom(e.GetPosition(overlay)));
                if (r.Width < 0.2 && r.Height < 0.2) { sel.Visibility = Visibility.Collapsed; RegionChanged?.Invoke(null); }
                else RegionChanged?.Invoke(r);
            };
        }
        public double MaxW;

        public bool Show(string room)
        {
            Room = room; ClearMarks(); sel.Visibility = Visibility.Collapsed;
            string f = room == null ? null : Neighbors.FlatPath(room);
            if (f == null || !File.Exists(f) || !Library.RoomSizes.TryGetValue(room, out size)) { img.Source = null; Width = Height = 0; return false; }
            var b = new BitmapImage(); b.BeginInit(); b.UriSource = new Uri(f); b.CacheOption = BitmapCacheOption.OnLoad; b.EndInit(); b.Freeze();
            img.Source = b;
            double scale = Math.Min(4.0, MaxW / b.PixelWidth);   // up to 4x the overview's own resolution
            Width = b.PixelWidth * scale; Height = b.PixelHeight * scale;
            overlay.Width = Width; overlay.Height = Height;
            return true;
        }
        Point ToRoom(Point p) => new(p.X / Width * size[0], (1 - p.Y / Height) * size[1]);
        Point ToPic(double x, double y) => new(x / size[0] * Width, (1 - y / size[1]) * Height);
        void Place(Point a, Point b)
        {
            var r = new Rect(a, b);
            Canvas.SetLeft(sel, r.X); Canvas.SetTop(sel, r.Y); sel.Width = r.Width; sel.Height = r.Height; sel.Visibility = Visibility.Visible;
        }
        public void SetRegion(Rect r) { if (size != null) Place(ToPic(r.Left, r.Top), ToPic(r.Right, r.Bottom)); }
        public void ClearRegion() => sel.Visibility = Visibility.Collapsed;
        public void ClearMarks() { foreach (var m in overlay.Children.OfType<Rectangle>().Where(x => x != sel).ToList()) overlay.Children.Remove(m); }
        public void Mark(float[] rect)
        {
            if (size == null || rect == null) return;
            var a = ToPic(rect[0], rect[3]); var b = ToPic(rect[2], rect[1]);
            var m = new Rectangle { Stroke = Brushes.Red, StrokeThickness = 2, Fill = new SolidColorBrush(Color.FromArgb(60, 255, 60, 60)), Width = Math.Max(3, b.X - a.X), Height = Math.Max(3, b.Y - a.Y), IsHitTestVisible = false };
            Canvas.SetLeft(m, a.X); Canvas.SetTop(m, a.Y);
            overlay.Children.Add(m);
        }
    }

    // ---------- the table ----------
    public class StyleMapView : DockPanel
    {
        // the other pictures that also turn into a row's left picture (reskinning their style's rooms to the left style)
        public class AlsoVM : INotifyPropertyChanged
        {
            public StyleMap.Row Row;
            public StyleMapView View;
            public readonly Thumb T = new();
            public AlsoVM() { T.Changed = () => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Image))); }
            public StyleMap.Cell Cell => Row.cells.TryGetValue(View.RightStyle, out var c) ? c : null;
            public BitmapSource Image { get { var c = Cell; T.Path = c == null ? null : Tone.TonedPath(StyleMap.ImageFor(c.key), c.hue, c.sat, c.light, c.tint ?? StyleMap.NativeTint(c.key, View.RightStyle)); return T.Image; } }
            public string Tip => $"{StyleMap.Label(Cell?.key)} ({Row.name})\nAlso becomes this {View.LeftStyle} picture when {View.RightStyle} rooms are reskinned to {View.LeftStyle}.\nClick to edit it; ✕ removes this mapping";
            public event PropertyChangedEventHandler PropertyChanged;
        }

        public class RowVM : INotifyPropertyChanged
        {
            public StyleMap.Row Row;                       // the row the reskin uses for this left picture (first with a right picture)
            public List<StyleMap.Row> Group = new();       // every row holding this left picture
            public List<AlsoVM> Also { get; set; } = new();
            public string AlsoText => Also.Count == 0 ? null : $"Also turned into this ({Also.Count}):";
            public Visibility AlsoVisible => Also.Count == 0 ? Visibility.Collapsed : Visibility.Visible;
            public StyleMapView View;
            public readonly Thumb LT = new(), RT = new();
            public RowVM() { LT.Changed = () => Raise(nameof(LeftImage)); RT.Changed = () => Raise(nameof(RightImage)); }
            public string Name { get => Row.name; set { if (value == Row.name || string.IsNullOrWhiteSpace(value)) return; Row.name = value; StyleMap.Save(); } }
            public StyleMap.Cell Left => Row.cells.TryGetValue(View.LeftStyle, out var c) ? c : null;
            public StyleMap.Cell Right => View.RightStyle != null && Row.cells.TryGetValue(View.RightStyle, out var c) ? c : null;
            public BitmapSource LeftImage { get { LT.Path = Toned(Left, View.LeftStyle); return LT.Image; } }
            public BitmapSource RightImage { get { RT.Path = Toned(Right, View.RightStyle); return RT.Image; } }
            // as the picture looks in the game: its tone, and its tint - the cell's own, else the one it has in this style's rooms
            static string Toned(StyleMap.Cell c, string style) => c == null ? null
                : Tone.TonedPath(StyleMap.ImageFor(c.key), c.hue, c.sat, c.light, c.tint ?? StyleMap.NativeTint(c.key, style));
            public Transform LeftEdit => EditTransform(Left);
            public Transform RightEdit => EditTransform(Right);
            public string RightText => Right == null ? "Add" : null;
            public string LeftTip => Tip(Left, View.LeftStyle);
            public string RightTip => Right == null ? $"Pick the {View.RightStyle} object" : (Locked ? "🔒 LOCKED - unlock it (padlock button) to change it.\n" : "") + Tip(Right, View.RightStyle);
            public string Category => StyleMap.CategoryOf(Left?.key) ?? "";
            public Visibility ClearVisible => Right == null || Locked ? Visibility.Hidden : Visibility.Visible;
            public bool Locked => Right?.locked == true;
            public bool Queued => Left != null && View.RightStyle != null && DrawQueue.Contains(Left.key, View.RightStyle);
            public string QueueText => Queued ? "★ Queued to draw" : "☆ Draw later";
            public string QueueTip => Queued ? "In the drawing queue (✎ Drawing queue on the toolbar). Click to take it out."
                                             : "Add this picture to the drawing queue: a drawer redraws it in the right column's style later";
            public Visibility CopyLeftVisible => Right == null && Left != null ? Visibility.Visible : Visibility.Collapsed;
            public Visibility LockVisible => Right == null ? Visibility.Hidden : Visibility.Visible;
            public string LockText => Locked ? "🔒" : "🔓";
            public string LockTip => Locked ? "Locked: this mapping is final - nobody (you, the editor or the agents) changes it. Click to unlock."
                                            : "Lock this mapping when you're satisfied with it: it can't be edited or replaced, the agents leave it alone, and it wins over any other row for the same picture.";
            public System.Windows.Media.Brush RightBorder => Locked ? System.Windows.Media.Brushes.Gold : new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(0x88, 0xAA, 0x99));
            public Visibility LeftEditVisible => Left == null ? Visibility.Collapsed : Visibility.Visible;
            static Transform EditTransform(StyleMap.Cell c) => c == null || c.rot == 0 && c.sx == 1 && c.sy == 1 ? Transform.Identity
                : new TransformGroup { Children = { new ScaleTransform(c.sx, c.sy), new RotateTransform(-c.rot) } };
            static string Tip(StyleMap.Cell c, string style)
            {
                if (c == null) return null;
                var p = StyleMap.Pic(c.key);
                string s = StyleMap.Label(c.key);
                if (c.HasEdit) s += $"\nedited: rotation {c.rot:0.#}°, scale {c.sx:0.##} × {c.sy:0.##}" + (c.dx != 0 || c.dy != 0 ? $", moved {c.dx:0.##}, {c.dy:0.##}" : "") + (c.crop != null ? ", cropped" : "") + (c.HasTone ? ", " + StyleMap.ToneText(c) : "");
                if (p != null)
                {
                    s += "\n" + string.Join(", ", Library.Styles.Select(st => (st, n: p.Uses.Where(u => u.visible && Library.StyleOf(u.room) == st).Select(u => u.room).Distinct().Count())).Where(x => x.n > 0).Select(x => $"visible in {x.n} {x.st} room{(x.n == 1 ? "" : "s")}")) + $" · {p.Category}";
                    if (p.SpecialKinds.Count > 0) s += "\nPart of special objects: " + string.Join(", ", p.SpecialKinds) + (p.SpecialKinds.Contains("Animated") ? " - an animation may put its own picture back" : "");
                }
                if (!StyleMap.InStyle(c.key, style)) s += $"\n(not one of {style}'s own pictures)";
                if (c.oneWay) s += $"\nOne way: only a replacement here - {style} rooms don't turn it into this row's other pictures";
                var shown = c.tint ?? StyleMap.NativeTint(c.key, style);
                if (shown != null) s += $"\nShown with {(c.tint != null ? "its set colour" : $"its colour in {style}")}: {shown[0]:0.##}, {shown[1]:0.##}, {shown[2]:0.##}" + (c.tint == null ? " (in a reskin it keeps the replaced object's colour unless the cell sets one)" : "");
                return s + "\nClick to edit it (move, stretch, rotate, flip, crop, join); ⇄ Replace picks another picture";
            }
            public void Refresh() { foreach (var n in new[] { nameof(Name), nameof(LeftImage), nameof(RightImage), nameof(LeftEdit), nameof(RightEdit), nameof(RightText), nameof(LeftTip), nameof(RightTip), nameof(Category), nameof(ClearVisible), nameof(LeftEditVisible), nameof(CopyLeftVisible), nameof(Queued), nameof(QueueText), nameof(QueueTip), nameof(Locked), nameof(LockVisible), nameof(LockText), nameof(LockTip), nameof(RightBorder), nameof(Also), nameof(AlsoText), nameof(AlsoVisible) }) Raise(n); }
            void Raise(string n) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(n));
            public event PropertyChangedEventHandler PropertyChanged;
        }

        const string RowXaml = @"<DataTemplate xmlns='http://schemas.microsoft.com/winfx/2006/xaml/presentation'>
  <Grid Height='86' Margin='0,2'>
    <Grid.ColumnDefinitions><ColumnDefinition Width='200'/><ColumnDefinition Width='180'/><ColumnDefinition Width='16'/><ColumnDefinition Width='180'/><ColumnDefinition Width='30'/><ColumnDefinition Width='*'/></Grid.ColumnDefinitions>
    <StackPanel VerticalAlignment='Center' Margin='4,0'>
      <TextBox Text='{Binding Name, UpdateSourceTrigger=LostFocus}' FontSize='14' Background='#2A2D44' Foreground='White' BorderBrush='#556' ToolTip='The object&apos;s name (click to edit)'/>
      <TextBlock Text='{Binding Category, Mode=OneWay}' Foreground='#99A' FontSize='11' Margin='2,2,0,0'/>
    </StackPanel>
    <Button Grid.Column='1' Tag='left' Background='#464A60' BorderBrush='#889' ToolTip='{Binding LeftTip, Mode=OneWay}' ClipToBounds='True'>
      <Image Source='{Binding LeftImage, Mode=OneWay}' Stretch='Uniform' Margin='3' RenderTransformOrigin='0.5,0.5' RenderTransform='{Binding LeftEdit, Mode=OneWay}'/>
    </Button>
    <Button Grid.Column='1' Tag='replaceleft' Content='⇄ Replace' FontSize='11' Padding='5,0' HorizontalAlignment='Right' VerticalAlignment='Top' Margin='0,3,3,0' Visibility='{Binding LeftEditVisible, Mode=OneWay}' ToolTip='Pick another picture for this cell (then adjust it in the edit screen)'/>
    <TextBlock Grid.Column='2' Text='→' Foreground='#778' HorizontalAlignment='Center' VerticalAlignment='Center'/>
    <Button Grid.Column='3' Tag='right' Background='#3F5248' BorderBrush='{Binding RightBorder, Mode=OneWay}' BorderThickness='2' ToolTip='{Binding RightTip, Mode=OneWay}' ClipToBounds='True'>
      <Grid><Image Source='{Binding RightImage, Mode=OneWay}' Stretch='Uniform' Margin='3' RenderTransformOrigin='0.5,0.5' RenderTransform='{Binding RightEdit, Mode=OneWay}'/><TextBlock Text='{Binding RightText, Mode=OneWay}' Foreground='#CDC' FontSize='15' TextDecorations='Underline' HorizontalAlignment='Center' VerticalAlignment='Center'/></Grid>
    </Button>
    <Button Grid.Column='3' Tag='copyleft' Content='⇐ Copy left' FontSize='11' Padding='5,1' HorizontalAlignment='Center' VerticalAlignment='Bottom' Margin='0,0,0,4' Visibility='{Binding CopyLeftVisible, Mode=OneWay}' ToolTip='Put the same object as the left column here (it stays itself in this style; edit it afterwards to recolour or adjust it)'/>
    <Button Grid.Column='3' Tag='replaceright' Content='⇄ Replace' FontSize='11' Padding='5,0' HorizontalAlignment='Right' VerticalAlignment='Top' Margin='0,3,3,0' Visibility='{Binding ClearVisible, Mode=OneWay}' ToolTip='Pick another picture for this cell (then adjust it in the edit screen)'/>
    <Button Grid.Column='4' Tag='lock' Content='{Binding LockText, Mode=OneWay}' Margin='3,4,3,0' Height='24' VerticalAlignment='Top' Visibility='{Binding LockVisible, Mode=OneWay}' ToolTip='{Binding LockTip, Mode=OneWay}'/>
    <Button Grid.Column='4' Tag='clear' Content='✕' Margin='3,0,3,4' Height='24' VerticalAlignment='Bottom' Visibility='{Binding ClearVisible, Mode=OneWay}' ToolTip='Take this picture out of the row (right column)'/>
    <StackPanel Grid.Column='5' VerticalAlignment='Center' Margin='6,0'>
      <StackPanel Orientation='Horizontal'>
        <Button Tag='where' Content='Where used' Padding='8,2' Margin='0,0,6,0' ToolTip='Show the rooms where the left picture is visible'/>
        <Button Tag='delete' Content='Delete from style' Padding='8,2' ToolTip='Take the left picture out of the left style (it gets reskinned in rooms reskinned to this style)'/>
      </StackPanel>
      <Button Tag='queue' Content='{Binding QueueText, Mode=OneWay}' Padding='8,2' Margin='0,4,0,0' HorizontalAlignment='Left' ToolTip='{Binding QueueTip, Mode=OneWay}'/>
      <StackPanel Orientation='Horizontal' Margin='0,4,0,0' Visibility='{Binding AlsoVisible, Mode=OneWay}'>
        <TextBlock Text='{Binding AlsoText, Mode=OneWay}' Foreground='#AAB' FontSize='11' VerticalAlignment='Center' Margin='0,0,4,0' ToolTip='Other pictures of the right style that become this left picture when their rooms are reskinned to the left style (each is its own mapping)'/>
        <ItemsControl ItemsSource='{Binding Also, Mode=OneWay}'>
          <ItemsControl.ItemsPanel><ItemsPanelTemplate><StackPanel Orientation='Horizontal'/></ItemsPanelTemplate></ItemsControl.ItemsPanel>
          <ItemsControl.ItemTemplate><DataTemplate>
            <Grid Margin='0,0,3,0'>
              <Button Tag='also' Width='38' Height='34' Padding='1' Background='#3F5248' BorderBrush='#8A9' ToolTip='{Binding Tip, Mode=OneWay}'><Image Source='{Binding Image, Mode=OneWay}' Stretch='Uniform'/></Button>
              <Button Tag='alsoclear' Content='✕' FontSize='8' Padding='2,0' HorizontalAlignment='Right' VerticalAlignment='Top' ToolTip='Remove this mapping'/>
            </Grid>
          </DataTemplate></ItemsControl.ItemTemplate>
        </ItemsControl>
      </StackPanel>
    </StackPanel>
  </Grid>
</DataTemplate>";

        readonly ListBox list = new();
        readonly TextBox search = new() { Width = 160, Margin = new Thickness(4, 0, 10, 0) };
        readonly ComboBox catFilter = new() { Width = 170, Margin = new Thickness(4, 0, 10, 0) };
        readonly ComboBox mappedFilter = new() { Width = 170, Margin = new Thickness(4, 0, 10, 0) };
        readonly ComboBox leftBox = new() { Width = 150 }, rightBox = new() { Width = 150 };
        readonly TextBlock status = new() { Foreground = Brushes.Gainsboro, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(10, 0, 0, 0), TextWrapping = TextWrapping.Wrap };
        // where used
        readonly StackPanel wherePanel = new() { Margin = new Thickness(8) };
        readonly TreeView whereRooms = new() { MaxHeight = 260, Margin = new Thickness(0, 6, 0, 6) };
        readonly RoomOverview whereMap = new(360);
        readonly ScrollViewer whereScroll = new() { Height = 330, HorizontalScrollBarVisibility = ScrollBarVisibility.Auto, VerticalScrollBarVisibility = ScrollBarVisibility.Auto, Background = Brushes.Black };
        readonly CheckBox hideMarks = new() { Content = "Hide the red boxes", Foreground = Brushes.Gainsboro, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(10, 0, 0, 0) };
        readonly TextBlock zoomText = new() { Foreground = Brushes.Gainsboro, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(6, 0, 0, 0) };
        double whereZoom = 1;
        string whereRoom;
        readonly TextBlock whereTitle = new() { Foreground = Brushes.White, FontSize = 14, FontWeight = FontWeights.SemiBold, TextWrapping = TextWrapping.Wrap };
        string whereKey;
        List<RowVM> rows = new();
        readonly Window owner;
        public string LeftStyle => leftBox.SelectedItem as string ?? "Crossroads";
        public string RightStyle => rightBox.SelectedItem as string;
        public Action Changed;

        public StyleMapView(Window owner)
        {
            this.owner = owner;
            Background = new SolidColorBrush(Color.FromRgb(28, 30, 46));
            var bar = new WrapPanel { Margin = new Thickness(8) };
            bar.Children.Add(L("Search")); bar.Children.Add(search);
            bar.Children.Add(L("Category")); bar.Children.Add(catFilter);
            bar.Children.Add(L("Show")); bar.Children.Add(mappedFilter);
            bar.Children.Add(B("＋ Add object", (_, _) => AddObject()));
            bar.Children.Add(B("＋ New style…", (_, _) => NewStyle()));
            bar.Children.Add(B("Delete style…", (_, _) => DeleteStyle()));
            bar.Children.Add(B("✎ Drawing queue", (_, _) => { new DrawQueueWindow(owner).ShowDialog(); Filter(); }));
            SetDock(bar, Dock.Top); Children.Add(bar);
            SetDock(status, Dock.Bottom); status.Margin = new Thickness(10, 4, 10, 6); Children.Add(status);

            var head = new Grid { Margin = new Thickness(8, 0, 8, 4) };
            foreach (var w in new[] { 200, 180, 16, 180, 30 }) head.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(w) });
            head.ColumnDefinitions.Add(new ColumnDefinition());
            var h1 = new TextBlock { Text = "Object", Foreground = Brushes.White, FontSize = 16, FontWeight = FontWeights.SemiBold, HorizontalAlignment = HorizontalAlignment.Center };
            head.Children.Add(h1);
            leftBox.ToolTip = "The style whose pictures are listed (one row each)"; rightBox.ToolTip = "The style to compare and map to";
            leftBox.HorizontalAlignment = rightBox.HorizontalAlignment = HorizontalAlignment.Center;
            Grid.SetColumn(leftBox, 1); head.Children.Add(leftBox);
            Grid.SetColumn(rightBox, 3); head.Children.Add(rightBox);
            SetDock(head, Dock.Top); Children.Add(head);

            // where-used panel on the right
            var side = new ScrollViewer { Content = wherePanel, Width = 420, VerticalScrollBarVisibility = ScrollBarVisibility.Auto, Background = new SolidColorBrush(Color.FromRgb(22, 24, 36)) };
            wherePanel.Children.Add(whereTitle);
            wherePanel.Children.Add(whereRooms);
            var zoomBar = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 0, 0, 4) };
            Button Z(string t, string tip, Action a) { var b = new Button { Content = t, Width = 30, ToolTip = tip, Margin = new Thickness(0, 0, 4, 0) }; b.Click += (_, _) => a(); return b; }
            zoomBar.Children.Add(Z("＋", "Zoom in", () => SetWhereZoom(whereZoom * 1.5)));
            zoomBar.Children.Add(Z("－", "Zoom out", () => SetWhereZoom(whereZoom / 1.5)));
            zoomBar.Children.Add(Z("⤢", "Fit the room in the panel", () => SetWhereZoom(1)));
            zoomBar.Children.Add(zoomText);
            zoomBar.Children.Add(hideMarks);
            hideMarks.Click += (_, _) => ShowWhereRoom();
            wherePanel.Children.Add(zoomBar);
            whereScroll.Content = whereMap;
            wherePanel.Children.Add(whereScroll);
            whereTitle.Text = "Click \"Where used\" on a row (or select a row) to see the rooms where its picture is visible.";
            whereRooms.SelectedItemChanged += (_, e) => { if (e.NewValue is TreeViewItem t && t.Tag is string room) { whereRoom = room; ShowWhereRoom(); } };
            SetDock(side, Dock.Right); Children.Add(side);

            list.ItemTemplate = (DataTemplate)XamlReader.Parse(RowXaml);
            list.Background = Background; list.BorderThickness = new Thickness(0);
            list.HorizontalContentAlignment = HorizontalAlignment.Stretch;
            VirtualizingPanel.SetIsVirtualizing(list, true);
            VirtualizingPanel.SetVirtualizationMode(list, VirtualizationMode.Recycling);
            VirtualizingPanel.SetScrollUnit(list, ScrollUnit.Pixel);
            list.AddHandler(ButtonBase.ClickEvent, new RoutedEventHandler(OnClick));
            list.SelectionChanged += (_, _) => { if (list.SelectedItem is RowVM vm && vm.Left != null) ShowWhere(vm.Left.key, vm.Row.name); };
            Children.Add(list);

            mappedFilter.ItemsSource = new[] { "All rows", "Rows with a match", "Rows without a match" };
            mappedFilter.SelectedIndex = 0;
            search.TextChanged += (_, _) => Filter();
            catFilter.SelectionChanged += (_, _) => Filter();
            mappedFilter.SelectionChanged += (_, _) => Filter();
            leftBox.SelectionChanged += (_, _) => StylesChanged(true);
            rightBox.SelectionChanged += (_, _) => StylesChanged(false);
        }

        static TextBlock L(string t) => new() { Text = t, Foreground = Brushes.Gainsboro, VerticalAlignment = VerticalAlignment.Center };
        static Button B(string t, RoutedEventHandler h) { var b = new Button { Content = t, Padding = new Thickness(10, 3, 10, 3), Margin = new Thickness(0, 0, 6, 0) }; b.Click += h; return b; }

        bool filling;
        public void Reload()
        {
            StyleMap.Load();
            FillStyles(LeftStyle, RightStyle);
            catFilter.ItemsSource = new[] { "All categories" }.Concat(Library.FilterCategories).ToList();
            if (catFilter.SelectedItem == null) catFilter.SelectedIndex = 0;
            Rows();
        }
        void FillStyles(string left, string right)
        {
            filling = true;
            var names = StyleMap.StyleNames.ToList();
            leftBox.ItemsSource = names;
            leftBox.SelectedItem = names.Contains(left) ? left : names.FirstOrDefault();
            var others = names.Where(n => n != LeftStyle).ToList();
            rightBox.ItemsSource = others;
            rightBox.SelectedItem = others.Contains(right) ? right : others.Contains("Greenpath") ? "Greenpath" : others.FirstOrDefault();
            filling = false;
        }
        void StylesChanged(bool left)
        {
            if (filling) return;
            if (left) FillStyles(LeftStyle, RightStyle);
            Rows();
        }
        void Rows()
        {
            // one table row per left picture: the row the reskin uses (first with a right picture), the other rows that map a
            // right picture into it listed as "also turned into this"
            rows = StyleMap.Data.rows.Where(r => r.cells.ContainsKey(LeftStyle)).GroupBy(r => r.cells[LeftStyle].key).Select(g =>
            {
                var group = g.ToList();
                // main = what the left picture really becomes (as the reskin: first row with a right picture, the left one not one-way)
                var main = RightStyle != null ? group.FirstOrDefault(r => r.cells.ContainsKey(RightStyle) && !r.cells[LeftStyle].oneWay) ?? group[0] : group[0];
                var vm = new RowVM { Row = main, Group = group, View = this };
                if (RightStyle != null) vm.Also = group.Where(r => r != main && r.cells.TryGetValue(RightStyle, out var rc) && !rc.oneWay).Select(r => new AlsoVM { Row = r, View = this }).ToList();
                return vm;
            }).ToList();
            Filter();
        }

        void Filter()
        {
            if (catFilter.SelectedItem == null) return;
            string q = search.Text.Trim().ToLowerInvariant(), cat = (string)catFilter.SelectedItem;
            int mode = mappedFilter.SelectedIndex;
            var shown = rows.Where(r =>
                (cat == "All categories" || r.Category == cat) &&
                (q.Length == 0 || r.Group.Any(g => (g.name ?? "").ToLowerInvariant().Contains(q) || g.cells.Values.Any(c => c.key.ToLowerInvariant().Contains(q)))) &&
                (mode == 0 || (mode == 1) == (r.Right != null))).ToList();
            list.ItemsSource = shown;
            UpdateStatus(shown.Count);
        }
        void UpdateStatus(int? shown = null)
        {
            int matched = rows.Count(r => r.Right != null);
            string applied = string.Join("; ", StyleMap.Data.apply.Where(a => a.rooms.Count > 0).Select(a => $"{a.rooms.Count} room{(a.rooms.Count == 1 ? "" : "s")} reskinned to {a.style}"));
            status.Text = $"{shown ?? (list.ItemsSource as IEnumerable<RowVM>)?.Count() ?? 0} of {rows.Count} {LeftStyle} objects shown · {matched} have a {RightStyle} picture"
                          + (applied.Length > 0 ? " · " + applied : "") + $" · saved in {System.IO.Path.GetFileName(StyleMap.FilePath)}";
        }

        void OnClick(object sender, RoutedEventArgs e)
        {
            var btn = e.OriginalSource is DependencyObject d ? FindButton(d) : null;
            if (btn?.DataContext is AlsoVM also && btn.Tag is string atag)
            {
                e.Handled = true;
                if (also.Cell?.locked == true)
                {
                    MessageBox.Show(owner, "This mapping is locked (in its own row). Unlock it there first.", "Locked", MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }
                if (atag == "alsoclear")
                {
                    if (MessageBox.Show(owner, $"Remove the mapping {StyleMap.Label(also.Cell?.key)} ({RightStyle}) → {StyleMap.Label(also.Row.cells.GetValueOrDefault(LeftStyle)?.key)} ({LeftStyle})?\n\n{RightStyle} rooms reskinned to {LeftStyle} then keep that picture (unless another row maps it).", "Remove mapping", MessageBoxButton.OKCancel) != MessageBoxResult.OK) return;
                    StyleMap.RemoveMapping(also.Row, RightStyle);
                }
                else
                {
                    var cell = also.Cell; if (cell == null) return;
                    var edit = new PngEditWindow(owner, cell.Copy(), RightStyle, also.Row.cells.GetValueOrDefault(LeftStyle), LeftStyle);
                    string rs = RightStyle; var row = also.Row;
                    edit.Saved = c => { StyleMap.SetCell(row, rs, c); Changed?.Invoke(); };
                    if (edit.ShowDialog() == true) StyleMap.SetCell(row, rs, edit.Result); else if (!edit.SavedOnce) return;
                }
                Rows(); Changed?.Invoke();
                return;
            }
            if (btn?.DataContext is not RowVM vm || btn.Tag is not string tag) return;
            e.Handled = true;
            if (tag == "copyleft")
            {
                if (vm.Left == null || vm.Right != null || RightStyle == null) return;
                var c = vm.Left.Copy(); c.locked = false; c.oneWay = false;
                StyleMap.SetCell(vm.Row, RightStyle, c);
                vm.Refresh(); Filter(); Changed?.Invoke();
                return;
            }
            if (tag == "lock") { StyleMap.SetLocked(vm.Row, RightStyle, !vm.Locked); vm.Refresh(); Changed?.Invoke(); return; }
            if (vm.Locked && tag != "where" && tag != "delete" && tag != "queue")   // the left picture's edits are part of the mapping too
            {
                MessageBox.Show(owner, "This mapping is locked. Click the padlock next to it to unlock it first.", "Locked", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            switch (tag)
            {
                case "left":
                case "right":
                case "replaceleft":
                case "replaceright":
                {
                    bool right = tag.EndsWith("right");
                    if (!tag.StartsWith("replace") && (right ? vm.Right : vm.Left) != null) { if (EditCell(vm, right)) return; break; }   // a click on the picture: edit it
                    // ⇄ Replace (or an empty cell): pick a picture, then the edit screen
                    string style = right ? RightStyle : LeftStyle;
                    if (style == null) return;
                    var cur = right ? vm.Right : vm.Left;
                    var other = right ? vm.Left : vm.Right;
                    var key = Pick(style, cur?.key, StyleMap.CategoryOf(other?.key ?? cur?.key));
                    if (key == null) return;
                    var start = cur != null && cur.key == key ? cur.Copy() : new StyleMap.Cell { key = key };
                    var edit = new PngEditWindow(owner, start, style, other, right ? LeftStyle : RightStyle);
                    edit.Saved = c => { StyleMap.SetCell(vm.Row, style, c); vm.Refresh(); Changed?.Invoke(); };
                    if (edit.ShowDialog() != true) { if (edit.SavedOnce) { if (!right) Rows(); else Filter(); } return; }
                    StyleMap.SetCell(vm.Row, style, edit.Result);
                    if (!right) { Rows(); return; }   // the left picture changed: rows may have merged
                    break;
                }
                case "clear": StyleMap.ClearCell(vm.Row, RightStyle); break;
                case "where": if (vm.Left != null) ShowWhere(vm.Left.key, vm.Row.name); return;
                case "queue":
                {
                    if (vm.Left == null || RightStyle == null) return;
                    if (vm.Queued) { DrawQueue.Toggle(vm.Left.key, LeftStyle, RightStyle, vm.Row.name); vm.Refresh(); return; }   // take it out
                    // an optional message for the drawer (empty is fine; Cancel doesn't queue)
                    var msg = Ask("Draw later", $"Queue \"{StyleMap.Label(vm.Left.key)}\" to be drawn in {RightStyle}.\n\nMessage for the drawer (optional - e.g. what it should become, which in-game picture to follow):", "");
                    if (msg == null) return;
                    DrawQueue.Toggle(vm.Left.key, LeftStyle, RightStyle, vm.Row.name, msg.Trim());
                    vm.Refresh();
                    return;
                }
                case "delete":
                    if (vm.Left == null) return;
                    if (MessageBox.Show(owner, $"Take \"{StyleMap.Label(vm.Left.key)}\" out of the {LeftStyle} style?\n\nIt's no longer counted as a {LeftStyle} picture: in rooms reskinned to {LeftStyle} it is replaced by its row's {LeftStyle} picture (if the row gets one).",
                                        "Delete from style", MessageBoxButton.OKCancel) != MessageBoxResult.OK) return;
                    StyleMap.DeleteObject(LeftStyle, vm.Left.key);
                    Rows(); Changed?.Invoke();
                    return;
            }
            vm.Refresh();
            Filter();
            Changed?.Invoke();
        }

        // edit the picture already in the cell, over the other column's picture - no picker, no replacing.
        // True when the rows were rebuilt (the caller stops there).
        bool EditCell(RowVM vm, bool right)
        {
            string style = right ? RightStyle : LeftStyle;
            var cur = right ? vm.Right : vm.Left;
            if (style == null || cur == null) return true;
            var edit = new PngEditWindow(owner, cur.Copy(), style, right ? vm.Left : vm.Right, right ? LeftStyle : RightStyle);
            edit.Saved = c => { StyleMap.SetCell(vm.Row, style, c); vm.Refresh(); Changed?.Invoke(); };   // Ctrl+S: saved, screen stays open
            if (edit.ShowDialog() != true) { if (edit.SavedOnce) { if (!right && edit.Result?.key != cur.key) { Rows(); return true; } Filter(); } return true; }
            StyleMap.SetCell(vm.Row, style, edit.Result);
            if (!right && edit.Result.key != cur.key) { Rows(); Changed?.Invoke(); return true; }
            return false;
        }

        static Button FindButton(DependencyObject d)
        {
            for (; d != null; d = d is Visual || d is System.Windows.Media.Media3D.Visual3D ? VisualTreeHelper.GetParent(d) : LogicalTreeHelper.GetParent(d))
                if (d is Button b && b.Tag is string) return b;
            return null;
        }

        // Shows the row holding this picture: in the room's style when it's one of that style's objects, else in the
        // first style that has it (left column), filters cleared, row selected and scrolled to, where-used shown.
        public bool GoTo(string key, string room)
        {
            if (string.IsNullOrEmpty(key)) { status.Text = "That object has no picture of its own, so it isn't in the style mapping."; return false; }
            string roomStyle = room != null ? Library.StyleOf(room) : null;
            var names = StyleMap.StyleNames.ToList();
            var order = new[] { roomStyle, LeftStyle }.Concat(names).Where(n => n != null && names.Contains(n)).Distinct();
            string style = order.FirstOrDefault(st => StyleMap.Data.rows.Any(r => r.cells.TryGetValue(st, out var c) && c.key == key));
            if (style == null)
            {
                // only joined as a part, or not mapped at all
                var host = StyleMap.Data.rows.SelectMany(r => r.cells).FirstOrDefault(kv => kv.Value.parts?.Any(pt => pt.key == key) == true);
                status.Text = host.Value != null
                    ? $"\"{StyleMap.Label(key)}\" isn't an object of any style; it's only joined into a {host.Key} cell"
                    : $"\"{StyleMap.Label(key)}\" isn't in the style mapping (\"＋ Add object\" adds it to the left style)";
                if (host.Value == null) return false;
                style = host.Key;
            }
            if (style != LeftStyle) { leftBox.SelectedItem = style; }   // StylesChanged refills the rows
            // the right column: the style this room is reskinned to (the user, 2026-12-04), when it isn't the left one
            var applied = room != null ? StyleMap.ApplyFor(room)?.style : null;
            if (applied != null && applied != style && names.Contains(applied) && applied != RightStyle) rightBox.SelectedItem = applied;
            search.Text = ""; catFilter.SelectedIndex = 0; mappedFilter.SelectedIndex = 0;
            Filter();
            var vm = rows.FirstOrDefault(r => r.Left?.key == key) ?? rows.FirstOrDefault(r => r.Left?.parts?.Any(pt => pt.key == key) == true);
            if (vm == null) return false;
            preferRoom = room;
            if (list.SelectedItem == vm) ShowWhere(vm.Left.key, vm.Row.name);
            list.SelectedItem = vm;
            preferRoom = null;
            list.UpdateLayout();
            list.ScrollIntoView(vm);
            Dispatcher.BeginInvoke(new Action(() => { list.ScrollIntoView(vm); (list.ItemContainerGenerator.ContainerFromItem(vm) as ListBoxItem)?.Focus(); }), System.Windows.Threading.DispatcherPriority.Loaded);
            // say whether the room uses the right column at all (the user, 2026-12-04: a mapping that "doesn't match" the room view)
            string roomNote = room == null ? null
                : applied == null ? $"{room} isn't reskinned: it shows its own {roomStyle ?? "original"} pictures, so the {RightStyle} column isn't used there. Reskin it (room view Style box, or Area…) to see it."
                : applied == RightStyle ? $"{room} is reskinned to {applied}: it shows the {applied} column."
                : $"{room} is reskinned to {applied}, not {RightStyle}.";
            if (roomNote != null) Dispatcher.BeginInvoke(new Action(() => status.Text = roomNote), System.Windows.Threading.DispatcherPriority.ApplicationIdle);
            return true;
        }

        void AddObject()
        {
            var key = Pick(LeftStyle, null, null);
            if (key == null) return;
            var row = StyleMap.AddObject(LeftStyle, key);
            Rows();
            search.Text = ""; catFilter.SelectedIndex = 0; mappedFilter.SelectedIndex = 0;
            var vm = rows.FirstOrDefault(r => r.Group.Contains(row));
            if (vm != null) { list.SelectedItem = vm; list.ScrollIntoView(vm); }
            Changed?.Invoke();
        }

        void NewStyle()
        {
            var name = Ask("New style", "Name of the new style (e.g. \"My Crossroads\"):", "");
            if (string.IsNullOrWhiteSpace(name)) return;
            name = name.Trim();
            if (StyleMap.Def(name) != null) { MessageBox.Show(owner, $"There is already a style called {name}."); return; }
            StyleMap.AddStyle(name);
            FillStyles(LeftStyle, name);
            Rows();
        }

        void DeleteStyle()
        {
            var deletable = StyleMap.Data.styles.Where(s => !s.fromRooms).Select(s => s.name).ToList();
            if (deletable.Count == 0) { MessageBox.Show(owner, "Only styles you added can be deleted (Crossroads, Greenpath and Fog Canyon come from the rooms)."); return; }
            var name = Ask("Delete style", "Style to delete (" + string.Join(", ", deletable) + "):", deletable[0]);
            if (name == null || !deletable.Contains(name.Trim())) return;
            if (MessageBox.Show(owner, $"Delete the style {name}, its pictures in every row and its reskinned rooms?", "Delete style", MessageBoxButton.OKCancel) != MessageBoxResult.OK) return;
            StyleMap.DeleteStyle(name.Trim());
            FillStyles(LeftStyle == name ? "Crossroads" : LeftStyle, RightStyle == name ? null : RightStyle);
            Rows(); Changed?.Invoke();
        }

        string Ask(string title, string prompt, string value)
        {
            var w = new Window { Title = title, Width = 420, SizeToContent = SizeToContent.Height, Owner = owner, WindowStartupLocation = WindowStartupLocation.CenterOwner, Background = new SolidColorBrush(Color.FromRgb(35, 38, 58)), ResizeMode = ResizeMode.NoResize };
            var sp = new StackPanel { Margin = new Thickness(12) };
            sp.Children.Add(new TextBlock { Text = prompt, Foreground = Brushes.Gainsboro, TextWrapping = TextWrapping.Wrap });
            var tb = new TextBox { Text = value, Margin = new Thickness(0, 8, 0, 8) };
            sp.Children.Add(tb);
            var ok = new Button { Content = "OK", IsDefault = true, Padding = new Thickness(16, 3, 16, 3), Margin = new Thickness(0, 0, 6, 0) };
            ok.Click += (_, _) => w.DialogResult = true;
            var cancel = new Button { Content = "Cancel", IsCancel = true, Padding = new Thickness(12, 3, 12, 3) };
            var buttons = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right };
            buttons.Children.Add(ok); buttons.Children.Add(cancel);
            sp.Children.Add(buttons);
            w.Content = sp;
            w.Loaded += (_, _) => { tb.Focus(); tb.SelectAll(); };
            return w.ShowDialog() == true ? tb.Text : null;
        }

        string Pick(string style, string current, string category)
        {
            var inMap = new HashSet<string>(StyleMap.Data.rows.Where(r => r.cells.Count > 1 || style != LeftStyle).Select(r => r.cells.TryGetValue(style, out var c) ? c.key : null).Where(k => k != null));
            if (style == LeftStyle) inMap = new HashSet<string>(StyleMap.Objects(style));   // the left column already lists them all
            var w = new ObjectPicker(owner, style, inMap, current, category);
            return w.ShowDialog() == true ? w.Picked : null;
        }

        // ---------- where used ----------
        string preferRoom;   // GoTo: the room double-clicked in, shown first in where-used
        void ShowWhere(string key, string rowName)
        {
            whereKey = key;
            var p = StyleMap.Pic(key);
            var uses = p?.Uses.Where(u => u.visible).ToList() ?? new();
            whereTitle.Text = $"{rowName}: {StyleMap.Label(key)}\n" + (uses.Count == 0 ? "not visible in any exported room" : $"visible {uses.Count}× in {uses.Select(u => u.room).Distinct().Count()} rooms - open a region and pick a room:");
            whereRooms.Items.Clear();
            TreeViewItem first = null;
            // folders by region (the left style's regions first), rooms inside with their count
            foreach (var region in uses.GroupBy(u => LibraryWindow.Area(u.room)).OrderBy(g => g.Any(u => Library.StyleOf(u.room) == LeftStyle) ? 0 : 1).ThenByDescending(g => g.Count()))
            {
                var rooms = region.GroupBy(u => u.room).OrderByDescending(g => g.Count()).ThenBy(g => g.Key).ToList();
                var folder = new TreeViewItem { Header = $"{region.Key} ({rooms.Count} room{(rooms.Count == 1 ? "" : "s")}, {region.Count()}×)", FontWeight = FontWeights.SemiBold };
                foreach (var g in rooms)
                {
                    var item = new TreeViewItem { Header = $"{g.Key}  ({g.Count()})", Tag = g.Key, FontWeight = FontWeights.Normal };
                    folder.Items.Add(item);
                    if (first == null || g.Key == preferRoom && (string)first.Tag != preferRoom) first = item;
                }
                whereRooms.Items.Add(folder);
            }
            if (first != null) { ((TreeViewItem)first.Parent).IsExpanded = true; first.IsSelected = true; }
            else { whereRoom = null; whereMap.Show(null); }
        }
        void SetWhereZoom(double z)
        {
            whereZoom = Math.Clamp(z, 1, 12);
            ShowWhereRoom();
        }
        void ShowWhereRoom()
        {
            if (whereRoom == null || whereKey == null) return;
            whereMap.MaxW = 380 * whereZoom;
            if (!whereMap.Show(whereRoom)) { zoomText.Text = $"{whereRoom} has no overview picture yet"; return; }
            zoomText.Text = $"{whereZoom * 100:0}%";
            if (hideMarks.IsChecked != true)
                foreach (var u in StyleMap.Pic(whereKey)?.Uses.Where(u => u.visible && u.room == whereRoom) ?? Enumerable.Empty<Library.Use>()) whereMap.Mark(u.rect);
        }
        public void TestWhere(int rowIndex) { if (list.Items.Count > rowIndex && list.Items[rowIndex] is RowVM vm && vm.Left != null) { list.SelectedItem = vm; ShowWhere(vm.Left.key, vm.Row.name); } }
        public void TestZoom(double z, bool hide) { hideMarks.IsChecked = hide; SetWhereZoom(z); }
        public void TestStyles(string left, string right) { FillStyles(left, right); Rows(); }
    }

    // ---------- choosing a picture for a cell ----------
    public class ObjectPicker : Window
    {
        public class Item : INotifyPropertyChanged
        {
            public string Key, Name, Category, Info;
            public readonly Thumb T = new();
            public Item() { T.Changed = () => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Image))); }
            public BitmapSource Image => T.Image;
            public string Title => Name;
            public string Sub => $"{Category}  ·  {Info}";
            public event PropertyChangedEventHandler PropertyChanged;
        }
        const string ItemXaml = @"<DataTemplate xmlns='http://schemas.microsoft.com/winfx/2006/xaml/presentation'>
  <Grid Height='48'><Grid.ColumnDefinitions><ColumnDefinition Width='70'/><ColumnDefinition Width='*'/></Grid.ColumnDefinitions>
    <Border Background='#464A60' Margin='2'><Image Source='{Binding Image, Mode=OneWay}' Stretch='Uniform' Margin='2'/></Border>
    <StackPanel Grid.Column='1' Margin='6,2' VerticalAlignment='Center'>
      <TextBlock Text='{Binding Title, Mode=OneWay}' Foreground='White' FontWeight='SemiBold' TextTrimming='CharacterEllipsis'/>
      <TextBlock Text='{Binding Sub, Mode=OneWay}' Foreground='#AAB' FontSize='11' TextTrimming='CharacterEllipsis'/>
    </StackPanel></Grid></DataTemplate>";
        const string AllStyles = "All styles", ImportedSet = "Imported pictures";
        // area styles inside a style (Library.SubAreaList, from identity/areas.json): "Fog Canyon › Teacher's Archives"
        public const string SubSep = " › ";
        static (string style, string area) SubOf(string set) { int i = set?.IndexOf(SubSep) ?? -1; return i > 0 ? (set[..i], set[(i + SubSep.Length)..]) : (null, null); }
        static readonly Dictionary<string, HashSet<string>> subPics = new();
        static HashSet<string> SubAreaPictures(string style, string area)
        {
            string k = style + SubSep + area;
            if (subPics.TryGetValue(k, out var hs)) return hs;
            var rooms = new HashSet<string>(Library.SubAreaList.Where(x => x.style == style && x.area == area).SelectMany(x => x.rooms));
            return subPics[k] = new HashSet<string>(Library.AllPictures.Where(p => p.Uses.Any(u => u.visible && rooms.Contains(u.room))).Select(p => p.Key));
        }

        readonly string style;
        readonly HashSet<string> inMap;
        readonly ListBox list = new();
        readonly TextBox search = new() { Width = 160, Margin = new Thickness(4, 0, 10, 0) };
        readonly ComboBox from = new() { Width = 290, Margin = new Thickness(4, 0, 10, 0) };
        readonly ComboBox cat = new() { Width = 170, Margin = new Thickness(4, 0, 10, 0) };
        readonly CheckBox notMapped = new() { Content = "Not in the mapping yet", IsChecked = false, Foreground = Brushes.Gainsboro, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 10, 0) };
        readonly ToggleButton regionBtn = new() { Content = "From a region…", Padding = new Thickness(8, 2, 8, 2) };
        readonly TextBlock status = new() { Foreground = Brushes.Gainsboro, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(8, 0, 0, 0), TextWrapping = TextWrapping.Wrap };
        readonly ComboBox roomBox = new() { Width = 220, Margin = new Thickness(4, 0, 6, 0) };
        readonly RoomOverview overview = new(540) { AllowDrag = true };
        readonly Border regionPanel = new() { Width = 560, Margin = new Thickness(8, 0, 0, 0), Visibility = Visibility.Collapsed, Background = new SolidColorBrush(Color.FromRgb(20, 22, 32)) };
        Rect? region;
        List<Item> all = new();
        public string Picked;

        public ObjectPicker(Window owner, string style, HashSet<string> inMap, string current, string category)
        {
            this.style = style; this.inMap = inMap;
            Owner = owner; Title = $"Pick a picture for the {style} column"; Width = 1180; Height = 760;
            WindowStartupLocation = WindowStartupLocation.CenterOwner;
            Background = new SolidColorBrush(Color.FromRgb(35, 38, 58));

            var top = new WrapPanel { Margin = new Thickness(8) };
            top.Children.Add(Lbl("Search")); top.Children.Add(search);
            top.Children.Add(Lbl("From")); top.Children.Add(from);
            top.Children.Add(Lbl("Category")); top.Children.Add(cat);
            top.Children.Add(notMapped); top.Children.Add(regionBtn);

            list.ItemTemplate = (DataTemplate)XamlReader.Parse(ItemXaml);
            list.Background = new SolidColorBrush(Color.FromRgb(28, 30, 46)); list.BorderThickness = new Thickness(0);
            list.HorizontalContentAlignment = HorizontalAlignment.Stretch;
            VirtualizingPanel.SetIsVirtualizing(list, true);
            VirtualizingPanel.SetVirtualizationMode(list, VirtualizationMode.Recycling);
            list.MouseDoubleClick += (_, _) => Use();

            var rp = new DockPanel { Margin = new Thickness(6) };
            var rtop = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 0, 0, 6) };
            rtop.Children.Add(Lbl("Room")); rtop.Children.Add(roomBox);
            var clear = new Button { Content = "Clear region", Padding = new Thickness(8, 2, 8, 2) };
            clear.Click += (_, _) => { region = null; overview.ClearRegion(); Filter(); };
            rtop.Children.Add(clear);
            DockPanel.SetDock(rtop, Dock.Top); rp.Children.Add(rtop);
            var hint = Lbl("Drag a rectangle over the part of the room you want to pick from.");
            hint.Margin = new Thickness(0, 6, 0, 0); hint.TextWrapping = TextWrapping.Wrap;
            DockPanel.SetDock(hint, Dock.Bottom); rp.Children.Add(hint);
            rp.Children.Add(new ScrollViewer { Content = overview, HorizontalScrollBarVisibility = ScrollBarVisibility.Auto, VerticalScrollBarVisibility = ScrollBarVisibility.Auto });
            regionPanel.Child = rp;
            overview.RegionChanged = r => { region = r; Filter(); };
            roomBox.SelectionChanged += (_, _) => { region = null; overview.Show(roomBox.SelectedItem as string); Filter(); };
            regionBtn.Click += (_, _) =>
            {
                regionPanel.Visibility = regionBtn.IsChecked == true ? Visibility.Visible : Visibility.Collapsed;
                if (regionBtn.IsChecked != true) { region = null; overview.ClearRegion(); }
                else if (roomBox.SelectedItem == null && roomBox.Items.Count > 0) roomBox.SelectedIndex = 0;
                Filter();
            };

            var bottom = new DockPanel { Margin = new Thickness(8) };
            var buttons = new StackPanel { Orientation = Orientation.Horizontal };
            buttons.Children.Add(Btn("Import a PNG…", (_, _) =>
            {
                var names = Library.ImportPngs(this, StyleMap.Meta(current), out var problem);
                if (problem != null) status.Text = problem;
                if (names.Count > 0) { Picked = "imported/" + names[0]; DialogResult = true; }
            }));
            buttons.Children.Add(Btn("Use selected", (_, _) => Use()));
            buttons.Children.Add(Btn("Cancel", (_, _) => DialogResult = false));
            DockPanel.SetDock(buttons, Dock.Right); bottom.Children.Add(buttons);
            bottom.Children.Add(status);

            var grid = new Grid { Background = Background };
            grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            grid.RowDefinitions.Add(new RowDefinition());
            grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            grid.ColumnDefinitions.Add(new ColumnDefinition());
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            Grid.SetColumnSpan(top, 2); grid.Children.Add(top);
            Grid.SetRow(list, 1); grid.Children.Add(list);
            Grid.SetRow(regionPanel, 1); Grid.SetColumn(regionPanel, 1); grid.Children.Add(regionPanel);
            Grid.SetRow(bottom, 2); Grid.SetColumnSpan(bottom, 2); grid.Children.Add(bottom);
            Content = grid;
            KeyDown += (_, e) => { if (e.Key == Key.Escape) DialogResult = false; if (e.Key == Key.Enter) Use(); };

            // every picture once; which set is shown is chosen in "From" (default: this column's style)
            all = Library.AllPictures.Select(p => new Item
            {
                Key = p.Key, Name = p.Key, Category = p.Category,
                Info = string.Join(", ", StyleMap.StyleNames.Where(s => StyleMap.InStyle(p.Key, s))) is var ss && ss.Length > 0 ? ss : "in no style",
                T = { Path = p.Image },
            }).OrderBy(i => i.Name, StringComparer.OrdinalIgnoreCase).ToList();
            all.AddRange(Library.Imported.Select(kv => new Item { Key = "imported/" + kv.Key, Name = kv.Key + " (imported)", Category = Library.ImportedCategory(kv.Key), Info = $"{kv.Value.w}×{kv.Value.h} px", T = { Path = System.IO.Path.Combine(Library.ImportDir, kv.Value.key + ".png") } }));
            subPics.Clear();
            from.ItemsSource = StyleMap.StyleNames.SelectMany(st => new[] { st }.Concat(Library.SubAreaList.Where(x => x.style == st).Select(x => st + SubSep + x.area)))
                                                  .Concat(new[] { AllStyles, ImportedSet }).ToList();
            from.SelectedItem = style;
            cat.ItemsSource = new[] { "All categories" }.Concat(Library.FilterCategories).ToList();
            cat.SelectedItem = category != null && Library.FilterCategories.Contains(category) ? category : "All categories";
            search.TextChanged += (_, _) => Filter();
            cat.SelectionChanged += (_, _) => Filter();
            notMapped.Click += (_, _) => Filter();
            from.SelectionChanged += (_, _) => { FillRooms(); Filter(); };
            FillRooms();
            Loaded += (_, _) => { Filter(); if (current != null) { var c = all.FirstOrDefault(i => i.Key == current); if (c != null && list.Items.Contains(c)) { list.SelectedItem = c; list.ScrollIntoView(c); } } search.Focus(); };
        }

        static TextBlock Lbl(string t) => new() { Text = t, Foreground = Brushes.Gainsboro, VerticalAlignment = VerticalAlignment.Center };
        static Button Btn(string t, RoutedEventHandler h) { var b = new Button { Content = t, Padding = new Thickness(10, 3, 10, 3), Margin = new Thickness(6, 0, 0, 0) }; b.Click += h; return b; }

        void FillRooms()
        {
            string set = from.SelectedItem as string ?? style;
            var sub = SubOf(set);
            roomBox.ItemsSource = Library.RoomSizes.Keys.Where(r => set == AllStyles || set == ImportedSet || (sub.area != null ? Library.SubAreaOf(r) == sub.area && Library.StyleOf(r) == sub.style : Library.StyleOf(r) == set)).OrderBy(r => r).ToList();
            if (regionBtn.IsChecked == true && roomBox.Items.Count > 0) roomBox.SelectedIndex = 0;
        }

        void Use()
        {
            if (list.SelectedItem is not Item i) return;
            // a picture the export has no sprite file for (e.g. an animation frame other than the first) can't be installed:
            // the reskin would skip it ("missing") - say so before it's used
            if (!i.Key.StartsWith("imported/"))
            {
                if (Library.Sprites.Count == 0) Library.LoadSprites();
                if (!Library.Sprites.ContainsKey(i.Key))
                {
                    var frame0 = System.Text.RegularExpressions.Regex.Replace(i.Key, @"\d+$", m => new string('0', m.Value.Length));
                    string hint = frame0 != i.Key && Library.Sprites.ContainsKey(frame0) ? $"\n\n\"{frame0}\" (the first frame) has a file - use that instead?" : "";
                    var r = MessageBox.Show(this, $"\"{i.Key}\" has no sprite file in the export (only seen in a room - often an animation frame), so the reskin can't install it: the replacement would not show in the game or the room view.{hint}\n\n{(hint.Length > 0 ? "Yes = use the first frame · No = use it anyway · Cancel = pick another" : "OK = use it anyway · Cancel = pick another")}",
                                            "No sprite file", hint.Length > 0 ? MessageBoxButton.YesNoCancel : MessageBoxButton.OKCancel, MessageBoxImage.Warning);
                    if (r == MessageBoxResult.Cancel) return;
                    if (r == MessageBoxResult.Yes && hint.Length > 0) { Picked = frame0; DialogResult = true; return; }
                }
            }
            Picked = i.Key; DialogResult = true;
        }

        void Filter()
        {
            string q = search.Text.Trim().ToLowerInvariant(), c = cat.SelectedItem as string ?? "All categories", room = roomBox.SelectedItem as string, set = from.SelectedItem as string ?? style;
            HashSet<string> inRegion = null;
            if (region is Rect r && room != null && regionBtn.IsChecked == true)
                inRegion = new HashSet<string>(Library.AllPictures.Where(p => p.Uses.Any(u => u.room == room && u.visible && u.rect != null &&
                    new Rect(new Point(u.rect[0], u.rect[1]), new Point(u.rect[2], u.rect[3])).IntersectsWith(r))).Select(p => p.Key));
            var subArea = SubOf(set) is (string sst, string sa) ? SubAreaPictures(sst, sa) : null;   // pictures seen in that area's rooms
            var shown = all.Where(i =>
                (set == AllStyles || (set == ImportedSet ? i.Key.StartsWith("imported/") : subArea != null ? subArea.Contains(i.Key) : StyleMap.InStyle(i.Key, set)) || c.StartsWith("Imported") && i.Key.StartsWith("imported/")) &&   // the Imported category: every imported picture, whatever "From" says (they belong to no style)
                (c == "All categories" || i.Category == c || c == "Imported" && i.Key.StartsWith("imported/")) &&   // "Imported": every group
                (q.Length == 0 || i.Name.ToLowerInvariant().Contains(q)) &&
                (notMapped.IsChecked != true || !inMap.Contains(i.Key)) &&
                (inRegion == null || inRegion.Contains(i.Key))).ToList();
            list.ItemsSource = shown;
            status.Text = $"{shown.Count} pictures from {set}" + (inRegion != null ? $" · in the region of {room}" : "") + (notMapped.IsChecked == true ? " · not in the mapping yet" : "") + ". Double-click to use.";
        }

        public string ThumbState => $"{all.Count(i => i.T.Requested)} requested, {all.Count(i => i.T.IsLoaded)} loaded; from: {string.Join(" | ", from.Items.Cast<string>())}; selected: {from.SelectedItem}; areas file: {Library.AreasFile} ({Library.SubAreaList.Count} area styles)";
        public void TestRegion(string room, double x0, double y0, double x1, double y1)
        {
            regionBtn.IsChecked = true; regionPanel.Visibility = Visibility.Visible;
            roomBox.SelectedItem = room;
            var r = new Rect(new Point(x0, y0), new Point(x1, y1));
            overview.SetRegion(r); region = r; Filter();
        }
        public void TestFrom(string set) { from.SelectedItem = from.Items.Cast<string>().FirstOrDefault(x => x == set) ?? from.Items.Cast<string>().FirstOrDefault(x => x.EndsWith(SubSep + set)) ?? set; }
        public void TestCategory(string c) { cat.SelectedItem = c; }
    }

    // ---------- the edit screen after picking ----------
    // The picked picture over the other column's picture (if any). All are drawn with their pivot at the origin, as the
    // game places them (reskin "keep"). A cell can join several pictures ("Pictures in this cell": add, remove, order);
    // the selected one is moved, rotated, scaled and cropped with the mouse (click another picture to select it):
    //   Move (M): drag · Rotate (R): drag around its pivot (Shift: 15° steps) · Scale (S): drag away from / towards the
    //   pivot (unlocked x/y: along the picture's own axes) · Crop (C): drag the crop box's edges or corners.
    //   Wheel: zoom at the cursor · right/middle drag: pan · arrows: nudge (Shift: 10x) · sliders and numbers too.
    public class PngEditWindow : Window
    {
        class Layer
        {
            public string key; public Library.SpriteMeta meta;
            public Image img = new(), ghost = new() { Opacity = 0.25, IsHitTestVisible = false };
            public double rot, sx = 1, sy = 1, dx, dy, x0, y0, x1 = 1, y1 = 1;   // sx, sy: size (> 0); fx, fy: mirrored (saved as a negative scale)
            public bool fx, fy;
            public double SX => fx ? -sx : sx;
            public double SY => fy ? -sy : sy;
            public double hue, sat = 1, light = 1;
            public double[] tint;                     // null = keeps the replaced object's colour
            public BitmapSource raw;                  // the picture as decoded (at most 1024 px), toned for display
            public double W => meta.w / Math.Max(1, meta.ppu);
            public double H => meta.h / Math.Max(1, meta.ppu);
        }

        public StyleMap.Cell Result;
        readonly string style;
        readonly Canvas canvas = new() { ClipToBounds = true };
        readonly Image under = new() { IsHitTestVisible = false };
        readonly Polygon cropBox = new() { Stroke = Brushes.Gold, StrokeThickness = 1.5, StrokeDashArray = new DoubleCollection { 4, 3 }, IsHitTestVisible = false };
        readonly Polygon selBox = new() { Stroke = Brushes.DeepSkyBlue, StrokeThickness = 1, IsHitTestVisible = false };
        readonly Ellipse pivotMark = new() { Width = 9, Height = 9, Stroke = Brushes.White, StrokeThickness = 1.5, Fill = Brushes.OrangeRed, IsHitTestVisible = false };
        readonly List<Rectangle> handles = new();
        // stretch handles (edges: one axis, corners: both; the opposite side stays put) and the rotate knob, in every mode but crop
        readonly List<Rectangle> sHandles = new();
        readonly Ellipse knob = new() { Width = 13, Height = 13, Fill = Brushes.Gold, Stroke = Brushes.Black, StrokeThickness = 1, IsHitTestVisible = false };
        readonly Line knobLine = new() { Stroke = Brushes.Gold, StrokeThickness = 1.2, IsHitTestVisible = false };
        readonly ToggleButton flipH = new() { Content = "⇋ Flip (H)", ToolTip = "Mirror the selected picture left-right", Padding = new Thickness(10, 3, 10, 3), Margin = new Thickness(8, 0, 4, 0) },
                              flipV = new() { Content = "⇵ Flip (V)", ToolTip = "Mirror the selected picture upside down", Padding = new Thickness(10, 3, 10, 3), Margin = new Thickness(0, 0, 4, 0) };
        int stretchEdges; double su0, sv0, sAu, sAv; Point sAnchor;
        // undo/redo: the whole cell (every picture + which one is selected) as JSON, committed after each change
        readonly Stack<string> undo = new(), redo = new();
        string committed;
        readonly System.Windows.Threading.DispatcherTimer commitTimer = new() { Interval = TimeSpan.FromMilliseconds(400) };   // slider drags / nudges: one step
        static List<StyleMap.Cell> clipboard = new();   // Ctrl+C / Ctrl+V between pictures and between cells (edit screens)
        public Action<StyleMap.Cell> Saved;              // Ctrl+S: saves into the mapping, the screen stays open
        public bool SavedOnce;
        bool listSync;
        readonly List<Polygon> pickBoxes = new();
        List<double[]> moveStarts;
        // group edits: every selected picture follows the main (selected) one's rotation, scale and flip around its
        // pivot, and takes its tone - so a joined group is turned, sized, mirrored and recoloured as one
        List<double[]> groupStart; double[] mainStart;
        List<double[]> SnapGroup() => Picked().Where(i => i != sel && i < layers.Count).Select(i => new[] { i, layers[i].rot, layers[i].sx, layers[i].sy, layers[i].dx, layers[i].dy }).ToList();
        double[] SnapMain() => new[] { L.rot, L.sx, L.sy, L.dx, L.dy };
        void GroupFollow(List<double[]> starts, double[] m0)
        {
            if (starts == null || m0 == null || starts.Count == 0) return;
            double kx = Math.Abs(m0[1]) > 1e-9 ? L.sx / m0[1] : 1, ky = Math.Abs(m0[2]) > 1e-9 ? L.sy / m0[2] : 1, dr = L.rot - m0[0];
            double a0 = -m0[0] * Math.PI / 180, a1 = L.rot * Math.PI / 180;
            foreach (var st in starts)
            {
                var l = layers[(int)st[0]];
                double ox = st[4] - m0[3], oy = st[5] - m0[4];
                double lx = ox * Math.Cos(a0) - oy * Math.Sin(a0), ly = ox * Math.Sin(a0) + oy * Math.Cos(a0);   // into the main picture's frame
                lx *= kx; ly *= ky;
                l.dx = L.dx + lx * Math.Cos(a1) - ly * Math.Sin(a1); l.dy = L.dy + lx * Math.Sin(a1) + ly * Math.Cos(a1);
                l.rot = st[1] + dr; l.sx = Math.Max(0.02, st[2] * kx); l.sy = Math.Max(0.02, st[3] * ky);
            }
        }
        void GroupTone()
        {
            foreach (var i in Picked().Where(i => i != sel && i < layers.Count))
            {
                var l = layers[i]; l.hue = L.hue; l.sat = L.sat; l.light = L.light; l.tint = (double[])L.tint?.Clone(); Retone(l);
            }
        }
        readonly Slider opacity = S(0, 1, 0.6), rot = S(-180, 180, 0), sx = S(0.05, 8, 1), sy = S(0.05, 8, 1),
                        cl = S(0, 1, 0), cr = S(0, 1, 1), cb = S(0, 1, 0), ct = S(0, 1, 1);
        readonly Slider shx = S(-20, 20, 0), shy = S(-20, 20, 0);   // x / y shift = the picture's move (dx, dy), room units
        readonly Slider hueS = S(-180, 180, 0), satS = S(0, 3, 1), lightS = S(0, 3, 1), tr = S(0, 1, 1), tg = S(0, 1, 1), tb = S(0, 1, 1);
        readonly CheckBox useTint = new() { Content = "Set its colour (tint)", ToolTip = "Off: the picture keeps the colour of the object it replaces (Greenpath grass is tinted green, Fog Canyon silhouettes black...)", Foreground = Brushes.Gainsboro, Margin = new Thickness(0, 4, 0, 0) };
        readonly Border swatch = new() { Width = 40, Height = 16, BorderBrush = Brushes.Gray, BorderThickness = new Thickness(1), Margin = new Thickness(6, 0, 0, 0) };
        readonly System.Windows.Threading.DispatcherTimer toneTimer = new() { Interval = TimeSpan.FromMilliseconds(120) };
        readonly CheckBox lockScale = new() { Content = "same x and y", IsChecked = true, Foreground = Brushes.Gainsboro };
        readonly CheckBox oneWayBox = new() { Foreground = Brushes.Gainsboro, Margin = new Thickness(0, 8, 0, 0) };
        readonly TextBlock hint = new() { Foreground = Brushes.Gainsboro, Margin = new Thickness(10, 0, 0, 0), VerticalAlignment = VerticalAlignment.Center };
        readonly ListBox layerList = new() { Height = 110, Margin = new Thickness(0, 4, 0, 4) };
        readonly Dictionary<string, ToggleButton> modeButtons = new();
        readonly List<Layer> layers = new();
        int sel;
        Layer L => layers[sel];
        readonly Library.SpriteMeta underMeta;
        readonly StyleMap.Cell underCell;
        double zoom = 1;                // screen pixels per room unit = 64 * zoom
        Vector pan;
        string mode = "move";
        bool syncing;
        enum Drag { None, Pan, Move, Rotate, Scale, Crop, Stretch }
        Drag drag; Point dragStart; double startA, startB, startC, startD; int cropEdge;   // edges: 1 left, 2 right, 4 bottom, 8 top

        static Slider S(double min, double max, double v) => new() { Minimum = min, Maximum = max, Value = v, Width = 200, Margin = new Thickness(4, 0, 4, 0) };

        public PngEditWindow(Window owner, StyleMap.Cell start, string style, StyleMap.Cell other, string otherStyle)
        {
            this.style = style;
            Owner = owner; Title = $"{style}: {StyleMap.Label(start.key)}" + (other != null ? $"  (over {otherStyle}: {StyleMap.Label(other.key)})" : "");
            Width = 1240; Height = 820; WindowStartupLocation = WindowStartupLocation.CenterOwner;
            Background = new SolidColorBrush(Color.FromRgb(35, 38, 58));
            underCell = other; underMeta = other != null ? StyleMap.Meta(other.key) : null;
            canvas.Background = Checker();
            canvas.Children.Add(under);
            if (other != null && underMeta != null) Load(under, StyleMap.ImageFor(other.key));
            foreach (var c in new[] { start }.Concat(start.parts ?? new List<StyleMap.Cell>())) AddLayer(c);
            canvas.Children.Add(selBox); canvas.Children.Add(cropBox); canvas.Children.Add(pivotMark);
            for (int i = 0; i < 8; i++) { var h = new Rectangle { Width = 9, Height = 9, Fill = Brushes.Gold, Stroke = Brushes.Black, IsHitTestVisible = false }; handles.Add(h); canvas.Children.Add(h); }
            canvas.Children.Add(knobLine); canvas.Children.Add(knob);
            for (int i = 0; i < 8; i++) { var h = new Rectangle { Width = 9, Height = 9, Fill = Brushes.White, Stroke = Brushes.Black, IsHitTestVisible = false }; sHandles.Add(h); canvas.Children.Add(h); }
            canvas.SizeChanged += (_, _) => Draw();
            canvas.MouseDown += Down; canvas.MouseMove += MoveMouse; canvas.MouseUp += Up; canvas.MouseWheel += Wheel;
            canvas.Focusable = true;
            FitView();

            // toolbar
            var bar = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(10, 8, 10, 0) };
            foreach (var (m, label, tip) in new[] { ("move", "Move (M)", "Drag the selected picture"), ("rotate", "Rotate (R)", "Drag around the red pivot; Shift: 15° steps"),
                                                    ("scale", "Scale (S)", "Drag away from / towards the pivot"), ("crop", "Crop (C)", "Drag the edges or corners of the gold box") })
            {
                var b = new ToggleButton { Content = label, ToolTip = tip, Padding = new Thickness(10, 3, 10, 3), Margin = new Thickness(0, 0, 4, 0) };
                b.Click += (_, _) => SetMode(m);
                modeButtons[m] = b; bar.Children.Add(b);
            }
            flipH.Click += (_, _) => Flip(true); flipV.Click += (_, _) => Flip(false);
            bar.Children.Add(flipH); bar.Children.Add(flipV);
            var fit = new Button { Content = "Fit view", Padding = new Thickness(10, 3, 10, 3), Margin = new Thickness(8, 0, 0, 0) };
            fit.Click += (_, _) => { FitView(); Draw(); };
            bar.Children.Add(fit); bar.Children.Add(hint);

            // side panel
            var panel = new StackPanel { Margin = new Thickness(10), Width = 330 };
            void Row(string label, FrameworkElement e) { var sp = new StackPanel { Margin = new Thickness(0, 3, 0, 3) }; sp.Children.Add(new TextBlock { Text = label, Foreground = Brushes.Gainsboro }); sp.Children.Add(e); panel.Children.Add(sp); }
            panel.Children.Add(new TextBlock { Text = other != null ? $"Underneath: the {otherStyle} picture of this row" : $"Nothing underneath (the {otherStyle} cell is empty)", Foreground = Brushes.White, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 0, 0, 6) });
            if (other != null) Row("Opacity of the pictures on top", opacity);
            panel.Children.Add(new TextBlock { Text = "Pictures in this cell (joined; later ones drawn on top)", Foreground = Brushes.White, Margin = new Thickness(0, 8, 0, 0), TextWrapping = TextWrapping.Wrap });
            panel.Children.Add(layerList);
            var lb = new WrapPanel();
            Button LB(string t, string tip, Action a) { var b = new Button { Content = t, ToolTip = tip, Padding = new Thickness(8, 2, 8, 2), Margin = new Thickness(0, 0, 4, 4) }; b.Click += (_, _) => a(); lb.Children.Add(b); return b; }
            LB("＋ Add picture…", "Join another picture to this cell (pick it, then move it into place)", AddPicture);
            LB("Remove", "Take the selected picture out of the cell", RemovePicture);
            LB("▲", "Draw the selected picture later (on top)", () => MoveLayer(+1));
            LB("▼", "Draw the selected picture earlier (underneath)", () => MoveLayer(-1));
            panel.Children.Add(lb);
            layerList.SelectionMode = SelectionMode.Extended;   // Ctrl/Shift+click: several pictures (copy, move, delete together)
            layerList.SelectionChanged += (_, e) =>
            {
                if (listSync) return;
                var labels = (List<string>)layerList.ItemsSource;
                if (e.AddedItems.Count > 0) sel = labels.IndexOf((string)e.AddedItems[e.AddedItems.Count - 1]);
                else if (layerList.SelectedItems.Count == 0) { listSync = true; layerList.SelectedIndex = sel; listSync = false; }
                else if (!layerList.SelectedItems.Contains(labels[sel])) sel = labels.IndexOf((string)layerList.SelectedItems[0]);
                ShowSel(); Draw();
            };
            panel.Children.Add(new TextBlock { Text = "Selected picture (with several selected: rotate, scale, flip and tone act on all of them)", Foreground = Brushes.White, Margin = new Thickness(0, 8, 0, 0) });
            Row("X shift (room units; dragging the picture moves it too)", WithValue(shx, "0.00"));
            Row("Y shift (room units)", WithValue(shy, "0.00"));
            Row("Rotate (degrees)", WithValue(rot, "0.#"));
            Row("Scale x", WithValue(sx, "0.00")); Row("Scale y", WithValue(sy, "0.00")); panel.Children.Add(lockScale);
            Row("Crop left / right", Pair(WithValue(cl, "0.00", 90), WithValue(cr, "0.00", 90)));
            Row("Crop bottom / top", Pair(WithValue(cb, "0.00", 90), WithValue(ct, "0.00", 90)));
            var reset = new Button { Content = "Reset the selected picture", Padding = new Thickness(10, 3, 10, 3), Margin = new Thickness(0, 6, 0, 0), HorizontalAlignment = HorizontalAlignment.Left };
            reset.Click += (_, _) => { L.rot = 0; L.sx = L.sy = 1; L.fx = L.fy = false; L.x0 = L.y0 = 0; L.x1 = L.y1 = 1; L.dx = L.dy = 0; ShowSel(); Draw(); Commit(); };
            panel.Children.Add(reset);
            oneWayBox.Content = new TextBlock { Text = $"One way: this picture only replaces the other pictures of this row ({style} rooms keep it - the row isn't used backwards, where its edits would be inverted)", TextWrapping = TextWrapping.Wrap, Width = 300 };
            oneWayBox.IsChecked = start.oneWay;
            oneWayBox.Click += (_, _) => Commit();
            panel.Children.Add(oneWayBox);

            // tone (Tone.cs): hue / saturation / brightness of the picture, and the colour (tint) the object gets
            panel.Children.Add(new TextBlock { Text = "Tone of the selected picture", Foreground = Brushes.White, Margin = new Thickness(0, 10, 0, 0) });
            Row("Hue (degrees around the colour wheel)", WithValue(hueS, "0"));
            Row("Saturation", WithValue(satS, "0.00")); Row("Brightness", WithValue(lightS, "0.00"));
            panel.Children.Add(useTint);
            Row("Colour red / green / blue", Pair(Pair(WithValue(tr, "0.00", 55), WithValue(tg, "0.00", 55)), Pair(WithValue(tb, "0.00", 55), swatch)));
            var toneBtns = new WrapPanel { Margin = new Thickness(0, 4, 0, 0) };
            var own = new Button { Content = $"Colour it has in {style}", ToolTip = $"The tint this picture has in {style}'s own rooms (most common)", Padding = new Thickness(8, 2, 8, 2), Margin = new Thickness(0, 0, 4, 4) };
            own.Click += (_, _) =>
            {
                var t = StyleMap.NativeTint(L.key, style);
                if (t == null) { hint.Text = $"{StyleMap.Label(L.key)} isn't used in {style}'s rooms: no colour of its own"; return; }
                L.tint = t.Select(v => (double)v).ToArray(); ShowSel(); Retone(L); Commit();
                hint.Text = $"Colour from {style}: {t[0]:0.##}, {t[1]:0.##}, {t[2]:0.##}";
            };
            var resetTone = new Button { Content = "Reset tone", Padding = new Thickness(8, 2, 8, 2), Margin = new Thickness(0, 0, 4, 4) };
            resetTone.Click += (_, _) => { L.hue = 0; L.sat = L.light = 1; L.tint = null; ShowSel(); Retone(L); Commit(); };
            toneBtns.Children.Add(own); toneBtns.Children.Add(resetTone);
            panel.Children.Add(toneBtns);
            panel.Children.Add(new TextBlock { Text = "Ctrl+S save · Ctrl+C / Ctrl+V copy / paste pictures (also into another cell) · Ctrl+Z / Ctrl+Y undo / redo · Ctrl+click: select several · Delete: remove · White squares: stretch (edges one way, corners both; Shift or \"same x and y\": keep the shape) · gold knob: rotate · H / V: flip · Click a picture to select it · wheel: zoom · right/middle drag: pan · arrows: nudge (Shift: 10x) · Esc: cancel · Enter: OK",
                                                Foreground = Brushes.Gray, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 8, 0, 0) });
            var okRow = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right, Margin = new Thickness(0, 12, 0, 0) };
            var ok = new Button { Content = "OK", IsDefault = true, Padding = new Thickness(18, 3, 18, 3), Margin = new Thickness(0, 0, 6, 0) };
            ok.Click += (_, _) => { Result = Current(); DialogResult = true; };
            var saveBtn = new Button { Content = "Save (Ctrl+S)", ToolTip = "Save into the mapping and keep editing", Padding = new Thickness(10, 3, 10, 3), Margin = new Thickness(0, 0, 6, 0) };
            saveBtn.Click += (_, _) => SaveNow();
            var cancel = new Button { Content = "Cancel", IsCancel = true, Padding = new Thickness(12, 3, 12, 3) };
            okRow.Children.Add(saveBtn); okRow.Children.Add(ok); okRow.Children.Add(cancel);
            panel.Children.Add(okRow);

            // the sliders edit the selected picture
            void Bind(Slider s, Action<double> set) => s.ValueChanged += (_, _) => { if (!syncing) { set(s.Value); Draw(); ScheduleCommit(); } };
            void GBind(Slider s2, Action<double> set) => s2.ValueChanged += (_, _) => { if (!syncing) { var g = SnapGroup(); var m = SnapMain(); set(s2.Value); GroupFollow(g, m); Draw(); ScheduleCommit(); } };
            GBind(rot, v => L.rot = v); Bind(cl, v => L.x0 = v); Bind(cr, v => L.x1 = v); Bind(cb, v => L.y0 = v); Bind(ct, v => L.y1 = v);
            GBind(sx, v => { L.sx = v; if (lockScale.IsChecked == true) { L.sy = v; syncing = true; sy.Value = v; syncing = false; } });
            GBind(sy, v => { L.sy = v; if (lockScale.IsChecked == true) { L.sx = v; syncing = true; sx.Value = v; syncing = false; } });
            opacity.ValueChanged += (_, _) => Draw();
            Bind(shx, v => L.dx = v); Bind(shy, v => L.dy = v);
            void ToneBind(Slider s, Action<double> set) => s.ValueChanged += (_, _) => { if (!syncing) { set(s.Value); toneTimer.Stop(); toneTimer.Start(); } };
            ToneBind(hueS, v => L.hue = v); ToneBind(satS, v => L.sat = v); ToneBind(lightS, v => L.light = v);
            ToneBind(tr, v => { if (L.tint != null) L.tint[0] = v; }); ToneBind(tg, v => { if (L.tint != null) L.tint[1] = v; }); ToneBind(tb, v => { if (L.tint != null) L.tint[2] = v; });
            useTint.Click += (_, _) => { L.tint = useTint.IsChecked == true ? new[] { tr.Value, tg.Value, tb.Value } : null; ShowSel(); Retone(L); GroupTone(); Commit(); };
            toneTimer.Tick += (_, _) => { toneTimer.Stop(); ShowSwatch(); Retone(L); GroupTone(); Commit(); };
            commitTimer.Tick += (_, _) => Commit();

            var grid = new Grid { Background = Background };
            grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            grid.RowDefinitions.Add(new RowDefinition());
            grid.ColumnDefinitions.Add(new ColumnDefinition());
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            grid.Children.Add(bar);
            var border = new Border { Child = canvas, Margin = new Thickness(10), BorderBrush = Brushes.Gray, BorderThickness = new Thickness(1) };
            Grid.SetRow(border, 1); grid.Children.Add(border);
            var sv = new ScrollViewer { Content = panel, VerticalScrollBarVisibility = ScrollBarVisibility.Auto };
            Grid.SetRow(sv, 0); Grid.SetRowSpan(sv, 2); Grid.SetColumn(sv, 1); grid.Children.Add(sv);
            Content = grid;
            PreviewKeyDown += Key_;
            RefreshList();
            Select(0);
            SetMode("move");
            committed = Snapshot();   // the starting point of undo
        }

        static BitmapSource Decode(string path)
        {
            if (path == null || !File.Exists(path)) return null;
            try
            {
                var b = new BitmapImage(); b.BeginInit(); b.UriSource = new Uri(path); b.CacheOption = BitmapCacheOption.OnLoad; b.CreateOptions = BitmapCreateOptions.IgnoreColorProfile;
                var probe = BitmapFrame.Create(new Uri(path), BitmapCreateOptions.DelayCreation, BitmapCacheOption.None);
                if (Math.Max(probe.PixelWidth, probe.PixelHeight) > 1024) { if (probe.PixelWidth >= probe.PixelHeight) b.DecodePixelWidth = 1024; else b.DecodePixelHeight = 1024; }
                b.EndInit(); b.Freeze();
                return b;
            }
            catch { return null; }
        }
        // shows the layer's picture with its tone (and tint, when it sets one)
        void Retone(Layer l)
        {
            if (l.raw == null) return;
            var t = l.tint?.Select(v => (float)v).ToArray();
            l.img.Source = Tone.IsIdentity((float)l.hue, (float)l.sat, (float)l.light) && t == null ? l.raw : Tone.Apply(l.raw, (float)l.hue, (float)l.sat, (float)l.light, t);
            l.img.Stretch = Stretch.Fill;
        }
        void ShowSwatch() => swatch.Background = L.tint != null
            ? new SolidColorBrush(Color.FromRgb((byte)(255 * Math.Clamp(L.tint[0], 0, 1)), (byte)(255 * Math.Clamp(L.tint[1], 0, 1)), (byte)(255 * Math.Clamp(L.tint[2], 0, 1))))
            : Brushes.Transparent;
        static FrameworkElement Pair(FrameworkElement a, FrameworkElement b) { var sp = new StackPanel { Orientation = Orientation.Horizontal }; sp.Children.Add(a); sp.Children.Add(b); return sp; }
        static double Size(Library.SpriteMeta m) => m == null ? 0 : Math.Max(m.w, m.h) / Math.Max(1, m.ppu);
        static void Load(Image img, string path)
        {
            if (path == null || !File.Exists(path)) return;
            var b = new BitmapImage(); b.BeginInit(); b.UriSource = new Uri(path); b.CacheOption = BitmapCacheOption.OnLoad; b.EndInit(); b.Freeze();
            img.Source = b; img.Stretch = Stretch.Fill;
        }
        static FrameworkElement WithValue(Slider s, string fmt, double width = 200)
        {
            s.Width = width;
            var tb = new TextBox { Width = 50, Text = s.Value.ToString(fmt) };
            s.ValueChanged += (_, _) => { if (!tb.IsFocused) tb.Text = s.Value.ToString(fmt); };
            tb.LostFocus += (_, _) => { if (double.TryParse(tb.Text, out var v)) s.Value = Math.Clamp(v, s.Minimum, s.Maximum); };
            tb.KeyDown += (_, e) => { if (e.Key == Key.Enter && double.TryParse(tb.Text, out var v)) s.Value = Math.Clamp(v, s.Minimum, s.Maximum); };
            var sp = new StackPanel { Orientation = Orientation.Horizontal };
            sp.Children.Add(s); sp.Children.Add(tb);
            return sp;
        }
        static Brush Checker()
        {
            var g = new DrawingGroup();
            g.Children.Add(new GeometryDrawing(new SolidColorBrush(Color.FromRgb(90, 94, 112)), null, new RectangleGeometry(new Rect(0, 0, 20, 20))));
            g.Children.Add(new GeometryDrawing(new SolidColorBrush(Color.FromRgb(110, 114, 132)), null, new GeometryGroup { Children = { new RectangleGeometry(new Rect(0, 0, 10, 10)), new RectangleGeometry(new Rect(10, 10, 10, 10)) } }));
            return new DrawingBrush(g) { TileMode = TileMode.Tile, Viewport = new Rect(0, 0, 20, 20), ViewportUnits = BrushMappingMode.Absolute };
        }

        // ---------- layers ----------
        void AddLayer(StyleMap.Cell c, int at = -1)
        {
            var l = new Layer { key = c.key, meta = StyleMap.Meta(c.key) ?? new Library.SpriteMeta { key = c.key, w = 64, h = 64 }, rot = c.rot, sx = Math.Abs(c.sx), sy = Math.Abs(c.sy), fx = c.sx < 0, fy = c.sy < 0, dx = c.dx, dy = c.dy,
                                hue = c.hue, sat = c.sat, light = c.light, tint = c.tint is { Length: >= 3 } t ? t.Take(3).Select(v => (double)v).ToArray() : null };
            if (c.crop is { Length: 4 } k) { l.x0 = k[0]; l.y0 = k[1]; l.x1 = k[2]; l.y1 = k[3]; }
            Load(l.img, StyleMap.ImageFor(c.key)); Load(l.ghost, StyleMap.ImageFor(c.key));
            l.raw = Decode(StyleMap.ImageFor(c.key));
            Retone(l);
            if (at < 0) at = layers.Count;
            layers.Insert(at, l);
            ReorderVisuals();
        }
        // canvas order: underneath picture, then each layer's ghost + picture in layer order, then the overlays
        void ReorderVisuals()
        {
            foreach (var l in layers) { canvas.Children.Remove(l.ghost); canvas.Children.Remove(l.img); }
            int i = canvas.Children.IndexOf(under) + 1;
            foreach (var l in layers) { canvas.Children.Insert(i++, l.ghost); canvas.Children.Insert(i++, l.img); }
        }
        void RefreshList()
        {
            listSync = true;
            layerList.ItemsSource = layers.Select((l, i) => $"{i + 1}. {StyleMap.Label(l.key)}" + (i == 0 ? "  (main)" : "")).ToList();
            layerList.SelectedIndex = sel;
            listSync = false;
        }
        void Select(int i)
        {
            sel = Math.Clamp(i, 0, layers.Count - 1);
            listSync = true;
            layerList.SelectedItems.Clear(); layerList.SelectedIndex = sel;
            listSync = false;
            ShowSel();
            Draw();
        }
        // the selected pictures (Ctrl/Shift+click), in layer order; always includes the current one
        List<int> Picked()
        {
            var labels = layerList.ItemsSource as List<string>;
            var idx = labels == null ? new List<int>() : layerList.SelectedItems.Cast<string>().Select(x => labels.IndexOf(x)).Where(i => i >= 0).ToList();
            if (!idx.Contains(sel)) idx.Add(sel);
            return idx.Distinct().OrderBy(i => i).ToList();
        }
        void SelectMany(IEnumerable<int> idx, int current)
        {
            sel = current;
            var labels = (List<string>)layerList.ItemsSource;
            listSync = true;
            layerList.SelectedItems.Clear();
            foreach (var i in idx) layerList.SelectedItems.Add(labels[i]);
            listSync = false;
            ShowSel(); Draw();
        }

        // ---------- undo / redo / clipboard / save ----------
        string Snapshot() => JsonSerializer.Serialize(new { sel, cells = layers.Select(CellOf).ToList() });
        void Commit()
        {
            commitTimer.Stop();
            var cur = Snapshot();
            if (cur == committed) return;
            if (committed != null) { undo.Push(committed); redo.Clear(); }
            committed = cur;
        }
        void ScheduleCommit() { commitTimer.Stop(); commitTimer.Start(); }
        void Restore(string json)
        {
            using var doc = JsonDocument.Parse(json);
            var cells = JsonSerializer.Deserialize<List<StyleMap.Cell>>(doc.RootElement.GetProperty("cells").GetRawText(), Json.Read);
            foreach (var l in layers) { canvas.Children.Remove(l.img); canvas.Children.Remove(l.ghost); }
            layers.Clear();
            foreach (var c in cells) AddLayer(c);
            sel = Math.Clamp(doc.RootElement.GetProperty("sel").GetInt32(), 0, layers.Count - 1);
            RefreshList(); Select(sel);
        }
        void Undo()
        {
            Commit();
            if (undo.Count == 0) { hint.Text = "Nothing to undo"; return; }
            redo.Push(committed); committed = undo.Pop(); Restore(committed);
            hint.Text = $"Undone ({undo.Count} more)";
        }
        void Redo()
        {
            Commit();
            if (redo.Count == 0) { hint.Text = "Nothing to redo"; return; }
            undo.Push(committed); committed = redo.Pop(); Restore(committed);
            hint.Text = "Redone";
        }
        void CopyPictures()
        {
            var idx = Picked();
            clipboard = idx.Select(i => CellOf(layers[i])).ToList();
            hint.Text = $"Copied {clipboard.Count} picture{(clipboard.Count == 1 ? "" : "s")} - Ctrl+V pastes them into this or another cell (joined)";
        }
        void PastePictures()
        {
            if (clipboard.Count == 0) { hint.Text = "Nothing copied yet (Ctrl+C copies the selected pictures)"; return; }
            // pasted where they were copied from; on top of an identical picture here: nudged so both can be seen
            bool overlap = clipboard.Any(c => layers.Any(l => l.key == c.key && Math.Abs(l.dx - c.dx) < 1e-3 && Math.Abs(l.dy - c.dy) < 1e-3));
            int first = layers.Count;
            foreach (var c in clipboard)
            {
                var copy = c.Copy(); copy.parts = null;
                if (overlap) { copy.dx += 0.25f; copy.dy -= 0.25f; }
                AddLayer(copy);
            }
            RefreshList();
            SelectMany(Enumerable.Range(first, layers.Count - first), layers.Count - 1);
            Commit();
            hint.Text = $"Pasted {layers.Count - first} picture{(layers.Count - first == 1 ? "" : "s")} (joined to this cell)";
        }
        void DeletePictures()
        {
            var idx = Picked();
            if (idx.Count >= layers.Count) { hint.Text = "A cell needs at least one picture (use the ✕ in the table to empty it)"; return; }
            foreach (var i in idx.OrderByDescending(i => i)) { canvas.Children.Remove(layers[i].img); canvas.Children.Remove(layers[i].ghost); layers.RemoveAt(i); }
            sel = Math.Min(idx[0], layers.Count - 1);
            RefreshList(); Select(sel); Commit();
            hint.Text = $"Removed {idx.Count} picture{(idx.Count == 1 ? "" : "s")} (Ctrl+Z brings them back)";
        }
        void SaveNow()
        {
            Commit();
            Result = Current();
            if (Saved == null) { hint.Text = "Saved"; return; }
            Saved(Result); SavedOnce = true;
            hint.Text = $"Saved to the mapping at {DateTime.Now:HH:mm:ss} (the screen stays open; Cancel keeps what was saved)";
        }
        void ShowSel()
        {
            syncing = true;
            rot.Value = L.rot; sx.Value = L.sx; sy.Value = L.sy; cl.Value = L.x0; cr.Value = L.x1; cb.Value = L.y0; ct.Value = L.y1;
            lockScale.IsChecked = Math.Abs(L.sx - L.sy) < 1e-4;
            flipH.IsChecked = L.fx; flipV.IsChecked = L.fy;
            hueS.Value = L.hue; satS.Value = L.sat; lightS.Value = L.light;
            useTint.IsChecked = L.tint != null;
            if (L.tint != null) { tr.Value = L.tint[0]; tg.Value = L.tint[1]; tb.Value = L.tint[2]; }
            tr.IsEnabled = tg.IsEnabled = tb.IsEnabled = L.tint != null;
            ShowSwatch();
            syncing = false;
        }
        void AddPicture()
        {
            var w = new ObjectPicker(this, style, new HashSet<string>(), null, StyleMap.CategoryOf(L.key));
            if (w.ShowDialog() != true || w.Picked == null) return;
            AddLayer(new StyleMap.Cell { key = w.Picked, dx = (float)(L.dx + 0.5), dy = (float)L.dy });   // next to the selected one, to be dragged into place
            RefreshList(); Select(layers.Count - 1); Commit();
        }
        void RemovePicture()
        {
            if (layers.Count <= 1) { MessageBox.Show(this, "A cell needs at least one picture (use the ✕ in the table to empty it)."); return; }
            var l = L;
            canvas.Children.Remove(l.img); canvas.Children.Remove(l.ghost);
            layers.RemoveAt(sel);
            RefreshList(); Select(Math.Min(sel, layers.Count - 1)); Commit();
        }
        void MoveLayer(int by)
        {
            int to = sel + by;
            if (to < 0 || to >= layers.Count) return;
            var l = L; layers.RemoveAt(sel); layers.Insert(to, l); sel = to;
            ReorderVisuals(); RefreshList(); Draw(); Commit();
        }
        void FitView()
        {
            double units = Math.Max(layers.Select(l => Size(l.meta) * Math.Max(l.sx, l.sy) + Math.Abs(l.dx) + Math.Abs(l.dy)).DefaultIfEmpty(1).Max(), Size(underMeta));
            pan = default; zoom = Math.Clamp(520 / Math.Max(0.5, units * 64), 0.05, 40);
        }

        void SetMode(string m)
        {
            mode = m;
            foreach (var kv in modeButtons) kv.Value.IsChecked = kv.Key == m;
            hint.Text = m switch
            {
                "move" => "Drag a picture to move it (click one to select it)",
                "rotate" => "Drag around the red pivot to turn the selected picture (Shift: 15° steps)",
                "scale" => lockScale.IsChecked == true ? "Drag away from / towards the red pivot" : "Drag: x and y along the picture's own axes",
                _ => "Drag the gold box's edges or corners (the cut-off part is shown faintly)",
            };
            canvas.Cursor = m switch { "move" => Cursors.SizeAll, "crop" => Cursors.Cross, _ => Cursors.Hand };
            Draw();
        }

        static StyleMap.Cell CellOf(Layer l)
        {
            var c = new StyleMap.Cell { key = l.key, rot = (float)Math.Round(l.rot, 1), sx = (float)Math.Round(l.SX, 3), sy = (float)Math.Round(l.SY, 3), dx = (float)Math.Round(l.dx, 3), dy = (float)Math.Round(l.dy, 3),
                                        hue = (float)Math.Round(l.hue, 1), sat = (float)Math.Round(l.sat, 3), light = (float)Math.Round(l.light, 3),
                                        tint = l.tint?.Select(v => (float)Math.Round(v, 3)).ToArray() };
            double x0 = Math.Min(l.x0, l.x1), x1 = Math.Max(l.x0, l.x1), y0 = Math.Min(l.y0, l.y1), y1 = Math.Max(l.y0, l.y1);
            if (x0 > 0.001 || y0 > 0.001 || x1 < 0.999 || y1 < 0.999) c.crop = new[] { (float)Math.Round(x0, 4), (float)Math.Round(y0, 4), (float)Math.Round(x1, 4), (float)Math.Round(y1, 4) };
            return c;
        }
        public StyleMap.Cell Current()
        {
            var main = CellOf(layers[0]);
            if (layers.Count > 1) main.parts = layers.Skip(1).Select(CellOf).ToList();
            main.oneWay = oneWayBox.IsChecked == true;
            return main;
        }

        // ---------- geometry ----------
        double Ppu => 64 * zoom;
        Point Origin => new(canvas.ActualWidth / 2 + pan.X, canvas.ActualHeight / 2 + pan.Y);
        Point ToScreen(double x, double y) => new(Origin.X + x * Ppu, Origin.Y - y * Ppu);
        Vector ToUnits(Vector screen) => new(screen.X / Ppu, -screen.Y / Ppu);
        Point ScreenToRoom(Point s) => new((s.X - Origin.X) / Ppu, -(s.Y - Origin.Y) / Ppu);
        // a point of a picture (u, v = 0..1 from its bottom-left) in room units, and back
        static Point PicToRoom(Layer l, double u, double v)
        {
            double x = (u - l.meta.pivot[0]) * l.W * l.SX, y = (v - l.meta.pivot[1]) * l.H * l.SY;
            double a = l.rot * Math.PI / 180, c = Math.Cos(a), s = Math.Sin(a);
            return new Point(x * c - y * s + l.dx, x * s + y * c + l.dy);
        }
        static Point RoomToPic(Layer l, Point p)
        {
            double a = -l.rot * Math.PI / 180, c = Math.Cos(a), s = Math.Sin(a);
            double x = p.X - l.dx, y = p.Y - l.dy;
            double rx = x * c - y * s, ry = x * s + y * c;
            return new Point(rx / (l.W * l.SX) + l.meta.pivot[0], ry / (l.H * l.SY) + l.meta.pivot[1]);
        }
        static bool Hit(Layer l, Point room)
        {
            var p = RoomToPic(l, room);
            return p.X >= Math.Min(l.x0, l.x1) && p.X <= Math.Max(l.x0, l.x1) && p.Y >= Math.Min(l.y0, l.y1) && p.Y <= Math.Max(l.y0, l.y1);
        }

        void Draw()
        {
            if (canvas.ActualWidth <= 0 || layers.Count == 0) return;
            foreach (var l in layers)
            {
                Place(l.img, l.meta, CellOf(l), true);
                l.img.Opacity = underCell != null && underMeta != null ? opacity.Value : 1;
                bool ghost = mode == "crop" && l == L && CellOf(l).crop != null;
                l.ghost.Visibility = ghost ? Visibility.Visible : Visibility.Collapsed;
                if (ghost) Place(l.ghost, l.meta, new StyleMap.Cell { key = l.key, rot = (float)l.rot, sx = (float)l.SX, sy = (float)l.SY, dx = (float)l.dx, dy = (float)l.dy }, false);
            }
            if (underCell != null && underMeta != null) Place(under, underMeta, underCell, true);
            var pv = ToScreen(L.dx, L.dy);
            Canvas.SetLeft(pivotMark, pv.X - 4.5); Canvas.SetTop(pivotMark, pv.Y - 4.5);
            double x0 = Math.Min(L.x0, L.x1), x1 = Math.Max(L.x0, L.x1), y0 = Math.Min(L.y0, L.y1), y1 = Math.Max(L.y0, L.y1);
            var corners = new[] { PicToRoom(L, x0, y0), PicToRoom(L, x1, y0), PicToRoom(L, x1, y1), PicToRoom(L, x0, y1) }.Select(p => ToScreen(p.X, p.Y)).ToList();
            cropBox.Points = new PointCollection(corners);
            cropBox.Visibility = mode == "crop" ? Visibility.Visible : Visibility.Collapsed;
            selBox.Points = new PointCollection(corners);
            selBox.Visibility = layers.Count > 1 && mode != "crop" ? Visibility.Visible : Visibility.Collapsed;   // which picture is selected
            // the other selected pictures (Ctrl+click): dashed outlines
            foreach (var b in pickBoxes) canvas.Children.Remove(b);
            pickBoxes.Clear();
            foreach (var i in Picked().Where(i => i != sel && i < layers.Count))
            {
                var l = layers[i];
                double a0 = Math.Min(l.x0, l.x1), a1 = Math.Max(l.x0, l.x1), b0 = Math.Min(l.y0, l.y1), b1 = Math.Max(l.y0, l.y1);
                var pb = new Polygon { Stroke = Brushes.DeepSkyBlue, StrokeThickness = 1, StrokeDashArray = new DoubleCollection { 3, 3 }, IsHitTestVisible = false,
                                       Points = new PointCollection(new[] { PicToRoom(l, a0, b0), PicToRoom(l, a1, b0), PicToRoom(l, a1, b1), PicToRoom(l, a0, b1) }.Select(q => ToScreen(q.X, q.Y))) };
                pickBoxes.Add(pb); canvas.Children.Add(pb);
            }
            var hp = HandlePoints(x0, x1, y0, y1);
            for (int i = 0; i < 8; i++)
            {
                handles[i].Visibility = mode == "crop" ? Visibility.Visible : Visibility.Collapsed;
                Canvas.SetLeft(handles[i], hp[i].pt.X - 4.5); Canvas.SetTop(handles[i], hp[i].pt.Y - 4.5);
            }
            bool showS = mode != "crop";
            for (int i = 0; i < 8; i++)
            {
                sHandles[i].Visibility = showS ? Visibility.Visible : Visibility.Collapsed;
                Canvas.SetLeft(sHandles[i], hp[i].pt.X - 4.5); Canvas.SetTop(sHandles[i], hp[i].pt.Y - 4.5);
            }
            var (kp, top) = KnobPoint();
            knob.Visibility = knobLine.Visibility = showS ? Visibility.Visible : Visibility.Collapsed;
            Canvas.SetLeft(knob, kp.X - 6.5); Canvas.SetTop(knob, kp.Y - 6.5);
            knobLine.X1 = top.X; knobLine.Y1 = top.Y; knobLine.X2 = kp.X; knobLine.Y2 = kp.Y;
            // the shift sliders follow every move (drag, nudge, stretch, flip); their range grows when needed
            syncing = true;
            foreach (var (sl, v) in new[] { (shx, L.dx), (shy, L.dy) })
            {
                double r = Math.Max(20, Math.Ceiling(Math.Abs(v) / 10) * 10);
                sl.Minimum = -r; sl.Maximum = r; sl.Value = v;
            }
            syncing = false;
        }
        List<(Point pt, int edges)> HandlePoints(double x0, double x1, double y0, double y1)
        {
            double xm = (x0 + x1) / 2, ym = (y0 + y1) / 2;
            var list = new (double u, double v, int e)[] { (x0, y0, 1 | 4), (x1, y0, 2 | 4), (x1, y1, 2 | 8), (x0, y1, 1 | 8), (xm, y0, 4), (x1, ym, 2), (xm, y1, 8), (x0, ym, 1) };
            return list.Select(t => { var p = PicToRoom(L, t.u, t.v); return (ToScreen(p.X, p.Y), t.e); }).ToList();
        }
        // the rotate knob: 28 px beyond the middle of the picture's top edge (as drawn)
        (Point knob, Point top) KnobPoint()
        {
            double x0 = Math.Min(L.x0, L.x1), x1 = Math.Max(L.x0, L.x1), y0 = Math.Min(L.y0, L.y1), y1 = Math.Max(L.y0, L.y1);
            var c = PicToRoom(L, (x0 + x1) / 2, (y0 + y1) / 2); var t = PicToRoom(L, (x0 + x1) / 2, y1);
            Point cs = ToScreen(c.X, c.Y), ts = ToScreen(t.X, t.Y);
            var d = ts - cs; if (d.Length < 1e-6) d = new Vector(0, -1); d.Normalize();
            return (ts + d * 28, ts);
        }
        // mirror the selected picture, keeping its visible middle where it is
        void Flip(bool horizontal)
        {
            double xm = (L.x0 + L.x1) / 2, ym = (L.y0 + L.y1) / 2;
            var before = PicToRoom(L, xm, ym);
            // the rest of the group: mirrored across the main picture's own axis (its vertical axis for H, horizontal for V)
            double phi = (L.rot + (horizontal ? 90 : 0)) * Math.PI / 180, c2 = Math.Cos(2 * phi), s2 = Math.Sin(2 * phi);
            foreach (var i in Picked().Where(i => i != sel && i < layers.Count))
            {
                var l = layers[i];
                double vx = l.dx - before.X, vy = l.dy - before.Y;
                l.dx = before.X + c2 * vx + s2 * vy; l.dy = before.Y + s2 * vx - c2 * vy;
                if (horizontal) l.fx = !l.fx; else l.fy = !l.fy;
                l.rot = 2 * L.rot - l.rot;
            }
            if (horizontal) L.fx = !L.fx; else L.fy = !L.fy;
            var after = PicToRoom(L, xm, ym);
            L.dx += before.X - after.X; L.dy += before.Y - after.Y;
            ShowSel(); Draw(); Commit();
        }
        void Place(Image img, Library.SpriteMeta m, StyleMap.Cell c, bool clip)
        {
            if (m == null || img.Source == null) return;
            double px = Ppu / Math.Max(1, m.ppu);
            double w = m.w * px, h = m.h * px;
            img.Width = w; img.Height = h;
            double pivX = m.pivot[0] * w, pivY = (1 - m.pivot[1]) * h;
            img.Clip = clip && c.crop is { Length: 4 } k ? new RectangleGeometry(new Rect(k[0] * w, (1 - k[3]) * h, (k[2] - k[0]) * w, (k[3] - k[1]) * h)) : null;
            var at = ToScreen(c.dx, c.dy);
            img.RenderTransform = new TransformGroup { Children = { new TranslateTransform(-pivX, -pivY), new ScaleTransform(c.sx, c.sy), new RotateTransform(-c.rot), new TranslateTransform(at.X, at.Y) } };
        }

        // ---------- mouse ----------
        void Down(object sender, MouseButtonEventArgs e)
        {
            canvas.Focus();
            dragStart = e.GetPosition(canvas);
            if (e.ChangedButton is MouseButton.Right or MouseButton.Middle) { drag = Drag.Pan; startA = pan.X; startB = pan.Y; }
            else if (e.ChangedButton == MouseButton.Left && mode != "crop" && (KnobPoint().knob - dragStart).Length <= 10)
            {
                var pv0 = ToScreen(L.dx, L.dy);
                drag = Drag.Rotate; startA = L.rot; startB = Math.Atan2(-(dragStart.Y - pv0.Y), dragStart.X - pv0.X);
            }
            else if (e.ChangedButton == MouseButton.Left && mode != "crop" && OnBorder(dragStart, out stretchEdges))
            {
                // stretch: the dragged handle follows the mouse, the opposite side/corner stays where it is
                double x0 = Math.Min(L.x0, L.x1), x1 = Math.Max(L.x0, L.x1), y0 = Math.Min(L.y0, L.y1), y1 = Math.Max(L.y0, L.y1);
                su0 = (stretchEdges & 1) != 0 ? x0 : (stretchEdges & 2) != 0 ? x1 : (x0 + x1) / 2;
                sv0 = (stretchEdges & 4) != 0 ? y0 : (stretchEdges & 8) != 0 ? y1 : (y0 + y1) / 2;
                sAu = (stretchEdges & 1) != 0 ? x1 : (stretchEdges & 2) != 0 ? x0 : su0;
                sAv = (stretchEdges & 4) != 0 ? y1 : (stretchEdges & 8) != 0 ? y0 : sv0;
                sAnchor = PicToRoom(L, sAu, sAv);
                drag = Drag.Stretch; startA = L.SX; startB = L.SY;
            }
            else if (e.ChangedButton == MouseButton.Left)
            {
                // a click on another picture (topmost first) selects it, except on the crop handles
                if (mode != "crop" || !NearHandle(dragStart, out _))
                {
                    var room = ScreenToRoom(dragStart);
                    int hit = -1;
                    for (int i = layers.Count - 1; i >= 0; i--) if (Hit(layers[i], room)) { hit = i; break; }
                    if (hit >= 0 && Keyboard.Modifiers.HasFlag(ModifierKeys.Control))
                    {
                        // Ctrl+click: add / take out of the selection (no drag)
                        var picked = Picked();
                        if (picked.Contains(hit) && picked.Count > 1) { picked.Remove(hit); SelectMany(picked, hit == sel ? picked.Last() : sel); }
                        else { picked.Add(hit); SelectMany(picked, hit); }
                        return;
                    }
                    if (hit >= 0 && hit != sel && !Picked().Contains(hit)) Select(hit);
                    else if (hit >= 0 && hit != sel) { sel = hit; ShowSel(); Draw(); }   // inside the group: keep the group
                }
                var pv = ToScreen(L.dx, L.dy);
                switch (mode)
                {
                    case "move": drag = Drag.Move; startA = L.dx; startB = L.dy; moveStarts = Picked().Select(i => new[] { i, layers[i].dx, layers[i].dy }).ToList(); break;
                    case "rotate": drag = Drag.Rotate; startA = L.rot; startB = Math.Atan2(-(dragStart.Y - pv.Y), dragStart.X - pv.X); break;
                    case "scale":
                    {
                        drag = Drag.Scale; startA = L.SX; startB = L.SY;
                        var local = RoomToPic(L, ScreenToRoom(dragStart));
                        startC = local.X - L.meta.pivot[0]; startD = local.Y - L.meta.pivot[1];
                        break;
                    }
                    case "crop":
                        if (!NearHandle(dragStart, out cropEdge)) return;
                        drag = Drag.Crop;
                        break;
                }
            }
            if (drag != Drag.None) { groupStart = SnapGroup(); mainStart = SnapMain(); canvas.CaptureMouse(); }
        }
        // Stretching starts only on the selected picture's border line (within a few pixels of it, along the whole edge;
        // near a corner: both edges); anywhere inside it moves the picture. On a small picture the band shrinks so the
        // middle always moves.
        bool OnBorder(Point p, out int edges)
        {
            edges = 0;
            double x0 = Math.Min(L.x0, L.x1), x1 = Math.Max(L.x0, L.x1), y0 = Math.Min(L.y0, L.y1), y1 = Math.Max(L.y0, L.y1);
            var uv = RoomToPic(L, ScreenToRoom(p));
            double pxU = L.W * Math.Abs(L.SX) * Ppu, pxV = L.H * Math.Abs(L.SY) * Ppu;   // screen pixels per 1.0 of u / v
            double w = (x1 - x0) * pxU, h = (y1 - y0) * pxV;
            double band = Math.Max(2, Math.Min(5, Math.Min(w, h) / 5));
            double dl = Math.Abs(uv.X - x0) * pxU, dr = Math.Abs(uv.X - x1) * pxU, db = Math.Abs(uv.Y - y0) * pxV, dt = Math.Abs(uv.Y - y1) * pxV;
            bool inU = uv.X * pxU >= x0 * pxU - band && uv.X * pxU <= x1 * pxU + band, inV = uv.Y * pxV >= y0 * pxV - band && uv.Y * pxV <= y1 * pxV + band;
            if (inV) { if (dl <= band && dl <= dr) edges |= 1; else if (dr <= band) edges |= 2; }
            if (inU) { if (db <= band && db <= dt) edges |= 4; else if (dt <= band) edges |= 8; }
            return edges != 0;
        }
        bool NearHandle(Point p, out int edges)
        {
            double x0 = Math.Min(L.x0, L.x1), x1 = Math.Max(L.x0, L.x1), y0 = Math.Min(L.y0, L.y1), y1 = Math.Max(L.y0, L.y1);
            var near = HandlePoints(x0, x1, y0, y1).OrderBy(h => (h.pt - p).Length).First();
            edges = near.edges;
            return (near.pt - p).Length <= 14;
        }

        void MoveMouse(object sender, MouseEventArgs e)
        {
            if (drag == Drag.None)
            {
                var hp0 = e.GetPosition(canvas);
                if (mode != "crop" && (KnobPoint().knob - hp0).Length <= 10) canvas.Cursor = Cursors.Hand;
                else if (mode != "crop" && OnBorder(hp0, out int he)) canvas.Cursor = (he & 3) != 0 && (he & 12) != 0 ? Cursors.SizeNESW : (he & 3) != 0 ? Cursors.SizeWE : Cursors.SizeNS;
                else canvas.Cursor = mode switch { "move" => Cursors.SizeAll, "crop" => Cursors.Cross, _ => Cursors.Hand };
                return;
            }
            var p = e.GetPosition(canvas);
            var d = p - dragStart;
            switch (drag)
            {
                case Drag.Pan: pan = new Vector(startA + d.X, startB + d.Y); break;
                case Drag.Stretch: StretchTo(p); GroupFollow(groupStart, mainStart); ShowSel(); break;
                case Drag.Move: { var u = ToUnits(d); foreach (var m in moveStarts) { var l = layers[(int)m[0]]; l.dx = m[1] + u.X; l.dy = m[2] + u.Y; } break; }   // every selected picture
                case Drag.Rotate:
                {
                    var pv = ToScreen(L.dx, L.dy);
                    double a = Math.Atan2(-(p.Y - pv.Y), p.X - pv.X);
                    double r = startA + (a - startB) * 180 / Math.PI;
                    r = ((r + 180) % 360 + 360) % 360 - 180;
                    if (Keyboard.Modifiers.HasFlag(ModifierKeys.Shift)) r = Math.Round(r / 15) * 15;
                    L.rot = r; GroupFollow(groupStart, mainStart); ShowSel();
                    break;
                }
                case Drag.Scale:
                {
                    var room = ScreenToRoom(p);
                    double a = -L.rot * Math.PI / 180, c = Math.Cos(a), s = Math.Sin(a);
                    double x = room.X - L.dx, y = room.Y - L.dy, rx = x * c - y * s, ry = x * s + y * c;
                    double fx = Math.Abs(startC) > 1e-3 ? rx / (startC * L.W * startA) : 1, fy = Math.Abs(startD) > 1e-3 ? ry / (startD * L.H * startB) : 1;
                    if (lockScale.IsChecked == true)
                    {
                        double f = Math.Max(0.02, Math.Abs(startC * L.W) >= Math.Abs(startD * L.H) ? fx : fy);
                        L.sx = Math.Abs(startA * f); L.sy = Math.Abs(startB * f);
                    }
                    else { L.sx = Math.Abs(startA * Math.Max(0.02, fx)); L.sy = Math.Abs(startB * Math.Max(0.02, fy)); }
                    GroupFollow(groupStart, mainStart);
                    ShowSel();
                    break;
                }
                case Drag.Crop:
                {
                    var pic = RoomToPic(L, ScreenToRoom(p));
                    double u = Math.Clamp(pic.X, 0, 1), v = Math.Clamp(pic.Y, 0, 1);
                    if ((cropEdge & 1) != 0) L.x0 = Math.Min(u, Math.Max(L.x0, L.x1) - 0.01);
                    if ((cropEdge & 2) != 0) L.x1 = Math.Max(u, Math.Min(L.x0, L.x1) + 0.01);
                    if ((cropEdge & 4) != 0) L.y0 = Math.Min(v, Math.Max(L.y0, L.y1) - 0.01);
                    if ((cropEdge & 8) != 0) L.y1 = Math.Max(v, Math.Min(L.y0, L.y1) + 0.01);
                    ShowSel();
                    break;
                }
            }
            Draw();
        }

        void StretchTo(Point p)
        {
            var room = ScreenToRoom(p);
            double a = -L.rot * Math.PI / 180, c = Math.Cos(a), s = Math.Sin(a);
            double mx0 = room.X - sAnchor.X, my0 = room.Y - sAnchor.Y, mx = mx0 * c - my0 * s, my = mx0 * s + my0 * c;
            bool hx = (stretchEdges & 3) != 0, hy = (stretchEdges & 12) != 0;
            double ex = (su0 - sAu) * L.W, ey = (sv0 - sAv) * L.H;   // handle - anchor, in picture units at scale 1
            double nx = hx && Math.Abs(ex) > 1e-6 ? mx / ex : startA, ny = hy && Math.Abs(ey) > 1e-6 ? my / ey : startB;
            if (hx && hy && (lockScale.IsChecked == true || Keyboard.Modifiers.HasFlag(ModifierKeys.Shift)))
            {
                // corner with "same x and y" (or Shift): one factor, along the corner's diagonal
                double dxs = ex * startA, dys = ey * startB;
                double f = (mx * dxs + my * dys) / Math.Max(1e-9, dxs * dxs + dys * dys);
                nx = startA * f; ny = startB * f;
            }
            double Keep(double v, double start) => Math.Sign(v) == Math.Sign(start) && Math.Abs(v) >= 0.02 ? v : Math.Sign(start) * 0.02;
            L.sx = Math.Abs(Keep(nx, startA)); L.sy = Math.Abs(Keep(ny, startB));
            var moved = PicToRoom(L, sAu, sAv);
            L.dx += sAnchor.X - moved.X; L.dy += sAnchor.Y - moved.Y;
        }

        void Up(object sender, MouseButtonEventArgs e) { if (drag == Drag.None) return; drag = Drag.None; canvas.ReleaseMouseCapture(); Draw(); Commit(); }

        void Wheel(object sender, MouseWheelEventArgs e)
        {
            var m = e.GetPosition(canvas);
            var room = ScreenToRoom(m);
            zoom = Math.Clamp(zoom * (e.Delta > 0 ? 1.2 : 1 / 1.2), 0.05, 60);
            pan += m - ToScreen(room.X, room.Y);
            Draw();
        }

        void Key_(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.S && Keyboard.Modifiers.HasFlag(ModifierKeys.Control)) { SaveNow(); e.Handled = true; return; }   // also while typing a value
            if (e.OriginalSource is TextBox) return;
            if (Shortcut(e.Key == Key.System ? e.SystemKey : e.Key, Keyboard.Modifiers)) { e.Handled = true; return; }
            double step = Keyboard.Modifiers.HasFlag(ModifierKeys.Shift) ? 10 : 1;
            int hx = e.Key == Key.Left ? -1 : e.Key == Key.Right ? 1 : 0, hy = e.Key == Key.Down ? -1 : e.Key == Key.Up ? 1 : 0;
            if (hx != 0 || hy != 0)
            {
                switch (mode)
                {
                    case "move": foreach (var i in Picked()) { layers[i].dx += hx * step / 64; layers[i].dy += hy * step / 64; } break;   // one game pixel, every selected picture
                    case "rotate": L.rot = Math.Clamp(L.rot + (hx + hy) * step * 0.5, -180, 180); break;
                    case "scale": { double f = Math.Pow(1.01, (hx + hy) * step); L.sx *= f; L.sy *= f; break; }
                }
                ShowSel(); Draw(); ScheduleCommit(); e.Handled = true; return;
            }
            switch (e.Key)
            {
                case Key.M: SetMode("move"); e.Handled = true; break;
                case Key.R: SetMode("rotate"); e.Handled = true; break;
                case Key.S: SetMode("scale"); e.Handled = true; break;
                case Key.C: SetMode("crop"); e.Handled = true; break;
                case Key.H: Flip(true); e.Handled = true; break;
                case Key.V: Flip(false); e.Handled = true; break;
            }
        }

        // Ctrl+S save, Ctrl+C / Ctrl+V copy and paste pictures (joined), Ctrl+Z / Ctrl+Y (Ctrl+Shift+Z) undo / redo, Delete
        bool Shortcut(Key k, ModifierKeys mods)
        {
            bool ctrl = mods.HasFlag(ModifierKeys.Control), shift = mods.HasFlag(ModifierKeys.Shift);
            if (ctrl && k == Key.S) { SaveNow(); return true; }
            if (ctrl && k == Key.C) { CopyPictures(); return true; }
            if (ctrl && k == Key.V) { PastePictures(); return true; }
            if (ctrl && k == Key.Z && !shift) { Undo(); return true; }
            if (ctrl && (k == Key.Y || k == Key.Z && shift)) { Redo(); return true; }
            if (ctrl && k == Key.A) { SelectMany(Enumerable.Range(0, layers.Count), sel); return true; }
            if (!ctrl && k == Key.Delete) { DeletePictures(); return true; }
            return ctrl;   // other Ctrl+keys: not the single-letter tools (Ctrl+C isn't Crop)
        }

        // --editshot hooks
        // HH_EDIT_KEYS="ctrl+c,ctrl+v,ctrl+z,...": as typed (plus "pick:N" = Ctrl+click picture N, "nudge:DX,DY" = arrows in px)
        public void TestKeys(string seq)
        {
            foreach (var t in seq.Split(',', StringSplitOptions.RemoveEmptyEntries))
            {
                var x = t.Trim().ToLowerInvariant();
                if (x.StartsWith("pick:")) { var p = Picked(); p.Add(int.Parse(x[5..])); SelectMany(p, int.Parse(x[5..])); continue; }
                if (x.StartsWith("rot:")) { rot.Value = double.Parse(x[4..], System.Globalization.CultureInfo.InvariantCulture); continue; }      // group tests: sliders as the user moves them
                if (x.StartsWith("scale:")) { sx.Value = double.Parse(x[6..], System.Globalization.CultureInfo.InvariantCulture); continue; }
                if (x.StartsWith("hue:")) { hueS.Value = double.Parse(x[4..], System.Globalization.CultureInfo.InvariantCulture); toneTimer.Stop(); ShowSwatch(); Retone(L); GroupTone(); Commit(); continue; }
                if (x == "fliph") { Flip(true); continue; }
                if (x.StartsWith("nudge:")) { var q = x[6..].Split('/'); foreach (var i in Picked()) { layers[i].dx += double.Parse(q[0], System.Globalization.CultureInfo.InvariantCulture) / 64; layers[i].dy += double.Parse(q[1], System.Globalization.CultureInfo.InvariantCulture) / 64; } Draw(); Commit(); continue; }
                var mods = x.Contains("ctrl+") ? ModifierKeys.Control : ModifierKeys.None;
                if (x.Contains("shift+")) mods |= ModifierKeys.Shift;
                var key = (Key)Enum.Parse(typeof(Key), x.Split('+').Last(), true);
                Shortcut(key, mods);
            }
        }
        public string TestLayers() => string.Join(" | ", layers.Select((l, i) => $"{i}:{l.key}@{l.dx:0.##},{l.dy:0.##} r{l.rot:0.#} s{l.SX:0.##}/{l.SY:0.##} h{l.hue:0}" + (Picked().Contains(i) ? "*" : "")));
        public void TestMode(string m) => SetMode(m);
        public void TestFlip(bool h) => Flip(h);
        // drags stretch handle (edges bitmask) by (du, dv) screen px, as the mouse would
        public void TestStretch(int edges, double du, double dv)
        {
            Draw();
            var h = HandlePoints(Math.Min(L.x0, L.x1), Math.Max(L.x0, L.x1), Math.Min(L.y0, L.y1), Math.Max(L.y0, L.y1)).First(x => x.edges == edges).pt;
            dragStart = h; stretchEdges = edges;
            double x0 = Math.Min(L.x0, L.x1), x1 = Math.Max(L.x0, L.x1), y0 = Math.Min(L.y0, L.y1), y1 = Math.Max(L.y0, L.y1);
            su0 = (edges & 1) != 0 ? x0 : (edges & 2) != 0 ? x1 : (x0 + x1) / 2; sv0 = (edges & 4) != 0 ? y0 : (edges & 8) != 0 ? y1 : (y0 + y1) / 2;
            sAu = (edges & 1) != 0 ? x1 : (edges & 2) != 0 ? x0 : su0; sAv = (edges & 4) != 0 ? y1 : (edges & 8) != 0 ? y0 : sv0;
            sAnchor = PicToRoom(L, sAu, sAv); drag = Drag.Stretch; startA = L.SX; startB = L.SY;
            var target = h + new Vector(du, dv);
            StretchTo(target); ShowSel();
            drag = Drag.None; Draw();
        }
        // where a press would start a stretch: the middle, 2 / 4 / 12 px inside the right edge's middle, the top-right corner
        public string TestBorder()
        {
            Draw();
            double x0 = Math.Min(L.x0, L.x1), x1 = Math.Max(L.x0, L.x1), y0 = Math.Min(L.y0, L.y1), y1 = Math.Max(L.y0, L.y1);
            Point S(double u, double v) { var r = PicToRoom(L, u, v); return ToScreen(r.X, r.Y); }
            var mid = S((x0 + x1) / 2, (y0 + y1) / 2); var right = S(x1, (y0 + y1) / 2); var inward = mid - right; inward.Normalize();
            string T(string n, Point q) => $"{n}={(OnBorder(q, out int e) ? e.ToString() : "move")}";
            return string.Join(" ", T("middle", mid), T("right-2px", right + inward * 2), T("right-4px", right + inward * 4), T("right-12px", right + inward * 12), T("corner", S(x1, y1)));
        }
        public string TestState() => $"sx {L.SX:0.###} sy {L.SY:0.###} rot {L.rot:0.#} dx {L.dx:0.###} dy {L.dy:0.###}";
        public void TestAddPart(string key, double dx, double dy, double rot) { AddLayer(new StyleMap.Cell { key = key, dx = (float)dx, dy = (float)dy, rot = (float)rot }); RefreshList(); Select(layers.Count - 1); Commit(); }
    }

    // Room view > Area...: reskin every room of an area (or some of them) at once
    public class AreaReskinWindow : Window
    {
        readonly ComboBox areaBox = new() { Width = 330, Margin = new Thickness(6, 0, 12, 0) }, styleBox = new() { Width = 160, Margin = new Thickness(6, 0, 0, 0) };
        readonly ListBox roomList = new() { Height = 330, Margin = new Thickness(0, 8, 0, 8) };
        readonly TextBlock note = new() { Foreground = Brushes.Gainsboro, TextWrapping = TextWrapping.Wrap };
        readonly Dictionary<string, List<string>> areas;
        public List<string> Rooms = new();
        public string Style;
        const string StylePrefix = "★ ";

        public AreaReskinWindow(Window owner, string room, string style)
        {
            Owner = owner; Title = "Reskin a whole area or style"; Width = 720; Height = 580; WindowStartupLocation = WindowStartupLocation.CenterOwner;
            Background = new SolidColorBrush(Color.FromRgb(35, 38, 58));
            if (Library.AllPictures.Count == 0) Library.Scan();
            // whole styles first (the user, 2026-12-04: e.g. Crossroads style = King's Pass, Dirtmouth, Howling Cliffs, Crossroads),
            // then the single map areas
            var exported = StyleMap.ExportedRooms().ToList();
            areas = new Dictionary<string, List<string>>();
            foreach (var st in Library.Styles)
            {
                var rs = exported.Where(r => Library.StyleOf(r) == st).OrderBy(r => r).ToList();
                if (rs.Count > 0) areas[StylePrefix + st + " style (all its areas)"] = rs;
            }
            foreach (var g in exported.GroupBy(StyleMap.AreaOf).OrderBy(g => g.Key)) areas[g.Key] = g.ToList();
            var panel = new StackPanel { Margin = new Thickness(12), Background = Background };
            var top = new StackPanel { Orientation = Orientation.Horizontal };
            top.Children.Add(new TextBlock { Text = "Area", Foreground = Brushes.White, VerticalAlignment = VerticalAlignment.Center });
            top.Children.Add(areaBox);
            top.Children.Add(new TextBlock { Text = "Style", Foreground = Brushes.White, VerticalAlignment = VerticalAlignment.Center });
            top.Children.Add(styleBox);
            panel.Children.Add(top);
            var all = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 8, 0, 0) };
            Button B(string t, Action a) { var b = new Button { Content = t, Padding = new Thickness(8, 2, 8, 2), Margin = new Thickness(0, 0, 6, 0) }; b.Click += (_, _) => a(); all.Children.Add(b); return b; }
            B("All", () => SetAll(true)); B("None", () => SetAll(false));
            panel.Children.Add(all);
            panel.Children.Add(roomList);
            panel.Children.Add(note);
            var row = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right, Margin = new Thickness(0, 10, 0, 0) };
            var ok = new Button { Content = "Apply", IsDefault = true, Padding = new Thickness(18, 3, 18, 3), Margin = new Thickness(0, 0, 6, 0) };
            ok.Click += (_, _) => { Rooms = Checked(); Style = styleBox.SelectedItem as string; if (Rooms.Count > 0 && Style != null) DialogResult = true; };
            var cancel = new Button { Content = "Cancel", IsCancel = true, Padding = new Thickness(12, 3, 12, 3) };
            row.Children.Add(ok); row.Children.Add(cancel);
            panel.Children.Add(row);
            Content = panel;

            areaBox.ItemsSource = areas.Select(kv => $"{kv.Key} ({kv.Value.Count} rooms)").ToList();
            var mine = room != null && Library.StyleOf(room) is string rs0 && areas.ContainsKey(StylePrefix + rs0 + " style (all its areas)")
                ? StylePrefix + rs0 + " style (all its areas)" : room != null ? StyleMap.AreaOf(room) : areas.Keys.FirstOrDefault();
            areaBox.SelectedIndex = Math.Max(0, areas.Keys.ToList().IndexOf(mine));
            var styles = new[] { StyleMap.Original }.Concat(StyleMap.ReadStyleNames()).ToList();
            styleBox.ItemsSource = styles;
            styleBox.SelectedItem = style != null && styles.Contains(style) ? style : styles.FirstOrDefault(x => x != StyleMap.Original && x != Library.StyleOf(room ?? "")) ?? styles[0];
            areaBox.SelectionChanged += (_, _) => FillRooms();
            styleBox.SelectionChanged += (_, _) => Describe();
            FillRooms();
        }
        string AreaName => areas.Keys.ElementAtOrDefault(areaBox.SelectedIndex);
        void FillRooms()
        {
            var applied = StyleMap.ReadAppliedAll();
            roomList.Items.Clear();
            foreach (var r in areas.TryGetValue(AreaName ?? "", out var l) ? l : new List<string>())
            {
                var cb = new CheckBox { Content = new TextBlock { Text = $"{r}    ({Library.StyleOf(r) ?? "no style"}" + (applied.TryGetValue(r, out var st) ? $", now reskinned to {st})" : ", original)") }, Tag = r, IsChecked = true, Foreground = Brushes.Black };   // TextBlock: "_" isn't an access key
                cb.Click += (_, _) => Describe();
                roomList.Items.Add(cb);
            }
            Describe();
        }
        void SetAll(bool on) { foreach (CheckBox cb in roomList.Items) cb.IsChecked = on; Describe(); }
        List<string> Checked() => roomList.Items.Cast<CheckBox>().Where(c => c.IsChecked == true).Select(c => (string)c.Tag).ToList();
        void Describe()
        {
            var st = styleBox.SelectedItem as string;
            var rooms = Checked();
            int own = rooms.Count(r => Library.StyleOf(r) == st);
            note.Text = st == StyleMap.Original
                ? $"{rooms.Count} room(s) go back to their original pictures."
                : $"{rooms.Count - own} room(s) will be reskinned to {st}" + (own > 0 ? $"; {own} already {st} stay original" : "") + ". Undo any time: Area… > Original (or each room's Style list).";
        }
        // --areashot
        public void TestSelect(string area, string style) { var ks = areas.Keys.ToList(); int i = ks.IndexOf(area); if (i < 0) i = ks.FindIndex(k => k.StartsWith(StylePrefix + area + " style")); areaBox.SelectedIndex = Math.Max(0, i); if (style != null) styleBox.SelectedItem = style; }
        public string TestSummary() => $"{AreaName}: {Checked().Count} rooms -> {styleBox.SelectedItem} | {note.Text}";
    }
}
