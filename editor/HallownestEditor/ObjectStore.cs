using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace HallownestEditor
{
    // The user's own categorization for the new Object Library (the user's "Editor Changes", 2026-12-07):
    //   regions          - specific small areas inside an area style (Teacher's Archives in Fog Canyon, Black Egg Temple in
    //                      Crossroads, ...), any number per sprite (the user, 2026-12-07: "Wild Crossroads" + "Dirtmouth");
    //   object categories - what an object is ("stone walls", "brick walls", "collapse floors", ...), one per sprite.
    // Saved as library.json next to editor-edits.json (the user's work: never committed). Started empty on 2026-12-07;
    // the old categories and mappings are kept for reference (editor/snap/backup-2026-12-07-before-new-library/, identity/).
    public static class ObjectStore
    {
        public class RegionInfo { public string name { get; set; } public string style { get; set; } }   // style: null = automatic
        public class Entry
        {
            [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string region { get; set; }   // old files: one region (read, then moved into regions)
            [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public List<string> regions { get; set; }
            public string category { get; set; }
        }
        public class FileData
        {
            public int version { get; set; } = 1;
            public List<RegionInfo> regions { get; set; } = new();
            public List<string> categories { get; set; } = new();
            public Dictionary<string, Entry> sprites { get; set; } = new();
            public Dictionary<string, string> categoryGroups { get; set; } = new();   // object category -> its group (2026-12-08)
        }

        public static FileData Data = new();
        public static string FilePath => Path.Combine(Paths.DataDir, "library.json");
        public static event Action Changed;

        public static void Load()
        {
            try { Data = File.Exists(FilePath) ? JsonSerializer.Deserialize<FileData>(File.ReadAllText(FilePath)) ?? new() : new(); }
            catch (JsonException) { Data = new(); }
            foreach (var e in Data.sprites.Values)
                if (e.region != null) { e.regions ??= new(); if (!e.regions.Contains(e.region)) e.regions.Insert(0, e.region); e.region = null; }
            keepEmpty.Clear();
            Prune(null);
            undo.Clear(); redo.Clear();
        }

        static void Save()
        {
            Directory.CreateDirectory(Path.GetDirectoryName(FilePath));
            string tmp = FilePath + ".tmp";
            File.WriteAllText(tmp, JsonSerializer.Serialize(Data, new JsonSerializerOptions { WriteIndented = true }));
            File.Copy(tmp, FilePath, true); File.Delete(tmp);
            Changed?.Invoke();
        }

        // ---- the two fields, read and written through one place so undo covers everything ----
        public enum Field { Region, Category }
        // Get: display text (regions joined with ", "), null when there's none. GetList: the values themselves.
        public static string Get(string sprite, Field f) { var l = GetList(sprite, f); return l.Length == 0 ? null : string.Join(", ", l); }
        public static string[] GetList(string sprite, Field f)
        {
            if (sprite == null || !Data.sprites.TryGetValue(sprite, out var e)) return Array.Empty<string>();
            return f == Field.Region ? (e.regions?.ToArray() ?? Array.Empty<string>()) : (e.category == null ? Array.Empty<string>() : new[] { e.category });
        }
        public static bool Has(string sprite, Field f, string name) => GetList(sprite, f).Contains(name);
        public static List<string> Names(Field f) => f == Field.Region ? Data.regions.Select(r => r.name).ToList() : Data.categories.ToList();
        public static IEnumerable<string> Members(string name, Field f) =>
            Data.sprites.Where(kv => f == Field.Region ? kv.Value.regions?.Contains(name) == true : kv.Value.category == name).Select(kv => kv.Key);

        // One user action (an assignment of several sprites, a drag, a new name). Undo/redo replays the inverse.
        class Step
        {
            public string label;
            public List<(string sprite, Field f, string[] before, string[] after)> sets = new();
            public List<(Field f, string name)> addedNames = new();
            public List<(string region, string before, string after)> styles = new();
            public List<(Field f, string name, string style)> prunedNames = new();   // names left without members, removed
            public List<(Field f, string from, string to)> renames = new();
            public List<(string category, string before, string after)> groups = new();
        }
        static readonly Stack<Step> undo = new(), redo = new();
        public static bool CanUndo => undo.Count > 0;
        public static bool CanRedo => redo.Count > 0;
        public static string UndoLabel => undo.Count > 0 ? undo.Peek().label : null;

        // An existing name in its stored spelling (typing "dirtmouth" picks "Dirtmouth").
        public static string Canon(Field f, string name)
        {
            name = string.IsNullOrWhiteSpace(name) ? null : name.Trim();
            return name == null ? null : Names(f).FirstOrDefault(n => n.Equals(name, StringComparison.OrdinalIgnoreCase)) ?? name;
        }
        // Set exactly `name` (null = clear all) on each sprite.
        public static void Assign(IEnumerable<string> sprites, Field f, string name, string label = null)
        {
            name = Canon(f, name);
            Change(sprites, f, _ => name == null ? Array.Empty<string>() : new[] { name }, name, label ?? $"{(name ?? "clear")} ({f})");
        }
        // Regions: add one / remove one / move from one to another (from null = add, to null = remove).
        public static void AddTo(IEnumerable<string> sprites, Field f, string name, string label = null)
        {
            name = Canon(f, name); if (name == null) return;
            if (f == Field.Category) { Assign(sprites, f, name, label); return; }
            Change(sprites, f, b => b.Contains(name) ? b : b.Append(name).ToArray(), name, label ?? $"+{name}");
        }
        public static void RemoveFrom(IEnumerable<string> sprites, Field f, string name, string label = null) =>
            Change(sprites, f, b => b.Where(x => x != name).ToArray(), null, label ?? $"-{name}");
        public static void Move(IEnumerable<string> sprites, Field f, string from, string to, string label = null)
        {
            to = Canon(f, to);
            if (f == Field.Category) { Assign(sprites, f, to, label); return; }
            Change(sprites, f, b => b.Where(x => x != from).Concat(to == null ? Array.Empty<string>() : new[] { to }).Distinct().ToArray(), to, label ?? $"{from ?? "unassigned"} -> {to ?? "unassigned"}");
        }
        static void Change(IEnumerable<string> sprites, Field f, Func<string[], string[]> edit, string newName, string label)
        {
            var step = new Step { label = label };
            if (newName != null && !Names(f).Contains(newName)) { AddName(f, newName); step.addedNames.Add((f, newName)); }
            foreach (var s in sprites.Distinct())
            {
                var before = GetList(s, f); var after = edit(before).Distinct().ToArray();
                if (before.SequenceEqual(after)) continue;
                Set(s, f, after); step.sets.Add((s, f, before, after));
            }
            if (step.sets.Count == 0 && step.addedNames.Count == 0) return;
            Prune(step);
            undo.Push(step); redo.Clear(); Save();
        }

        // A region or category nothing uses any more disappears from the lists and the suggestions (the user, 2026-12-07:
        // a mistyped "Life" stayed in the Tab options). Names made with "+ New" stay while this session lasts, to drag into.
        static readonly HashSet<(Field, string)> keepEmpty = new();
        static void Prune(Step step)
        {
            foreach (var f in new[] { Field.Region, Field.Category })
                foreach (var n in Names(f).Where(n => !keepEmpty.Contains((f, n)) && !Members(n, f).Any()).ToList())
                {
                    string style = f == Field.Region ? Data.regions.First(r => r.name == n).style : Data.categoryGroups.GetValueOrDefault(n);
                    if (f == Field.Region) Data.regions.RemoveAll(r => r.name == n); else { Data.categories.Remove(n); Data.categoryGroups.Remove(n); }
                    step?.prunedNames.Add((f, n, style));
                }
        }

        // A new (empty) name; a region can be given its style at once (right-click under a style, 2026-12-08). One undo step.
        public static void AddCategoryName(Field f, string name, string style = null)
        {
            name = name?.Trim(); if (string.IsNullOrEmpty(name) || Names(f).Contains(name)) return;
            AddName(f, name); keepEmpty.Add((f, name)); var st = new Step { label = $"new {f}: {name}" }; st.addedNames.Add((f, name));
            if (f == Field.Region && style != null && style != NoStyle) { var rs = CanonStyle(style); Data.regions.Last().style = rs; st.styles.Add((name, null, rs)); }
            if (f == Field.Category && style != null && style != NoGroup) { var g = CanonGroup(style); Data.categoryGroups[name] = g; st.groups.Add((name, null, g)); }
            undo.Push(st); redo.Clear(); Save();
        }

        // A region's area style chosen by the user (null = automatic, from where its objects are used).
        public static void SetRegionStyle(string region, string style)
        {
            style = CanonStyle(style);
            var info = Data.regions.FirstOrDefault(r => r.name == region); if (info == null || info.style == style) return;
            var st = new Step { label = $"{region}: style {style ?? "automatic"}" }; st.styles.Add((region, info.style, style));
            info.style = style; undo.Push(st); redo.Clear(); Save();
        }
        public static string RegionStyleChoice(string region) => Data.regions.FirstOrDefault(r => r.name == region)?.style;
        // The user's own styles (the user, 2026-12-07: a style for objects like the black solids that belong to no area):
        // any region style that isn't one of the game's area styles. One disappears when no region uses it.
        public static List<string> CustomStyles => Data.regions.Select(r => r.style).Where(st => st != null && !Library.Styles.Contains(st)).Distinct().OrderBy(x => x).ToList();
        public static string CanonStyle(string style)
        {
            style = style?.Trim(); if (string.IsNullOrEmpty(style)) return null;
            return Library.Styles.Concat(CustomStyles).FirstOrDefault(x => x.Equals(style, StringComparison.OrdinalIgnoreCase)) ?? style;
        }

        // Rename a region/category (double-click its title, 2026-12-08); every object keeps it, a region keeps its style.
        // Returns the existing name if `to` is already taken by another one (the caller asks, then calls Merge).
        public static string Rename(Field f, string from, string to)
        {
            to = to?.Trim(); if (string.IsNullOrEmpty(to) || to == from || !Names(f).Contains(from)) return null;
            var taken = Names(f).FirstOrDefault(n => n != from && n.Equals(to, StringComparison.OrdinalIgnoreCase));
            if (taken != null) return taken;
            var step = new Step { label = $"rename {from} -> {to}" };
            step.renames.Add((f, from, to)); RenameName(f, from, to);
            foreach (var sp in Members(from, f).ToList())
            {
                var before = GetList(sp, f); var after = before.Select(x => x == from ? to : x).ToArray();
                Set(sp, f, after); step.sets.Add((sp, f, before, after));
            }
            undo.Push(step); redo.Clear(); Save();
            return null;
        }
        // Delete a region/category (2026-12-09): its objects lose just that name (one undo step, brings it all back).
        public static void DeleteName(Field f, string name)
        {
            if (!Names(f).Contains(name)) return;
            keepEmpty.Remove((f, name));
            var step = new Step { label = $"delete {name}" };
            foreach (var sp in Members(name, f).ToList())
            {
                var before = GetList(sp, f); var after = before.Where(x => x != name).ToArray();
                Set(sp, f, after); step.sets.Add((sp, f, before, after));
            }
            Prune(step);
            undo.Push(step); redo.Clear(); Save();
        }
        // Delete a style you made / a group: its regions go back to automatic, its categories to no group.
        public static void DeleteGroup(Field f, string g)
        {
            if (IsAreaStyle(f, g) || g == NoneOf(f)) return;
            var st = new Step { label = $"delete {g}" };
            if (f == Field.Region) foreach (var r in Data.regions.Where(r => r.style == g)) { st.styles.Add((r.name, g, null)); r.style = null; }
            else foreach (var c in Data.categoryGroups.Where(kv => kv.Value == g).Select(kv => kv.Key).ToList()) { st.groups.Add((c, g, null)); Data.categoryGroups.Remove(c); }
            if (st.styles.Count + st.groups.Count == 0) return;
            undo.Push(st); redo.Clear(); Save();
        }
        // Merge: every object of `from` goes to `into`; `from` then has no members and is removed (one undo step).
        public static void Merge(Field f, string from, string into) => Move(Members(from, f).ToList(), f, from, into, $"merge {from} into {into}");
        static void RenameName(Field f, string from, string to)
        {
            if (f == Field.Region) { foreach (var r in Data.regions) if (r.name == from) r.name = to; }
            else
            {
                int i = Data.categories.IndexOf(from); if (i >= 0) Data.categories[i] = to;
                if (Data.categoryGroups.Remove(from, out var gr)) Data.categoryGroups[to] = gr;
            }
            if (keepEmpty.Remove((f, from))) keepEmpty.Add((f, to));
        }

        public static void Undo() { if (undo.Count == 0) return; var s = undo.Pop(); Replay(s, back: true); redo.Push(s); Save(); }
        public static void Redo() { if (redo.Count == 0) return; var s = redo.Pop(); Replay(s, back: false); undo.Push(s); Save(); }
        static void Replay(Step s, bool back)
        {
            foreach (var (f, from, to) in s.renames) RenameName(f, back ? to : from, back ? from : to);
            if (!back) foreach (var (f, n) in s.addedNames) AddName(f, n);
            if (back) foreach (var (f, n, st) in s.prunedNames) { AddName(f, n); if (f == Field.Region) Data.regions.Last().style = st; else if (st != null) Data.categoryGroups[n] = st; }
            foreach (var (sp, f, before, after) in back ? Enumerable.Reverse(s.sets) : s.sets) Set(sp, f, back ? before : after);
            if (back) foreach (var (f, n) in s.addedNames) RemoveName(f, n);
            if (!back) foreach (var (f, n, _) in s.prunedNames) { if (f == Field.Region) Data.regions.RemoveAll(r => r.name == n); else { Data.categories.Remove(n); Data.categoryGroups.Remove(n); } }
            foreach (var (c, before, after) in s.groups) { var v = back ? before : after; if (v == null) Data.categoryGroups.Remove(c); else Data.categoryGroups[c] = v; }
            foreach (var (rg, before, after) in s.styles) if (Data.regions.FirstOrDefault(r => r.name == rg) is RegionInfo ri) ri.style = back ? before : after;
        }

        static void Set(string sprite, Field f, string[] v)
        {
            if (!Data.sprites.TryGetValue(sprite, out var e)) Data.sprites[sprite] = e = new Entry();
            if (f == Field.Region) e.regions = v.Length == 0 ? null : v.ToList(); else e.category = v.FirstOrDefault();
            if ((e.regions == null || e.regions.Count == 0) && e.category == null) Data.sprites.Remove(sprite);
        }
        static void AddName(Field f, string n)
        {
            if (f == Field.Region) Data.regions.Add(new RegionInfo { name = n }); else Data.categories.Add(n);
        }
        static void RemoveName(Field f, string n)
        {
            if (Members(n, f).Any()) return;   // still used: keep it
            if (f == Field.Region) Data.regions.RemoveAll(r => r.name == n); else Data.categories.Remove(n);
        }

        // A region's area style: the user's choice, else the style most of its sprites are used in.
        public const string NoStyle = "No area style yet";
        public const string NoGroup = "No group yet";

        // ---- the level above a name: a region's style, a category's group (one API for both tabs, 2026-12-08) ----
        public static string NoneOf(Field f) => f == Field.Region ? NoStyle : NoGroup;
        public static string GroupOf(Field f, string name) => f == Field.Region ? StyleOfRegion(name) : Data.categoryGroups.GetValueOrDefault(name) ?? NoGroup;
        public static string GroupChoice(Field f, string name) => f == Field.Region ? RegionStyleChoice(name) : Data.categoryGroups.GetValueOrDefault(name);
        public static List<string> CustomGroups(Field f) => f == Field.Region ? CustomStyles : Data.categoryGroups.Values.Distinct().OrderBy(x => x, StringComparer.OrdinalIgnoreCase).ToList();
        static string CanonGroup(string g) { g = g?.Trim(); return string.IsNullOrEmpty(g) ? null : Data.categoryGroups.Values.FirstOrDefault(x => x.Equals(g, StringComparison.OrdinalIgnoreCase)) ?? g; }
        public static void SetGroup(Field f, string name, string group)
        {
            if (f == Field.Region) { SetRegionStyle(name, group); return; }
            if (!Data.categories.Contains(name)) return;
            group = CanonGroup(group); var before = Data.categoryGroups.GetValueOrDefault(name); if (before == group) return;
            var st = new Step { label = $"{name}: group {group ?? "none"}" }; st.groups.Add((name, before, group));
            if (group == null) Data.categoryGroups.Remove(name); else Data.categoryGroups[name] = group;
            undo.Push(st); redo.Clear(); Save();
        }
        // Rename a style of your own / a group: every region / category in it follows (merges into an existing one). One undo step.
        public static bool IsAreaStyle(Field f, string g) => f == Field.Region && Library.Styles.Contains(g);
        public static void RenameGroup(Field f, string from, string to)
        {
            to = to?.Trim(); if (string.IsNullOrEmpty(to) || to == from || IsAreaStyle(f, from) || from == NoneOf(f)) return;
            var st = new Step { label = $"rename {from} -> {to}" };
            if (f == Field.Region)
            {
                to = CanonStyle(to);
                foreach (var r in Data.regions.Where(r => r.style == from)) { st.styles.Add((r.name, from, to)); r.style = to; }
            }
            else
            {
                to = CanonGroup(to);
                foreach (var c in Data.categoryGroups.Where(kv => kv.Value == from).Select(kv => kv.Key).ToList()) { st.groups.Add((c, from, to)); Data.categoryGroups[c] = to; }
            }
            if (st.styles.Count + st.groups.Count == 0) return;
            undo.Push(st); redo.Clear(); Save();
        }
        public static string StyleOfRegion(string region)
        {
            var info = Data.regions.FirstOrDefault(r => r.name == region);
            if (info?.style != null) return info.style;
            var votes = new Dictionary<string, int>();
            foreach (var s in Members(region, Field.Region))
            {
                var p = Pic(s);
                if (p == null) continue;
                var st = MainStyle(p);
                if (st != null) votes[st] = votes.GetValueOrDefault(st) + 1;
            }
            return votes.Count == 0 ? NoStyle : votes.OrderByDescending(kv => kv.Value).First().Key;
        }
        static Dictionary<string, Library.Picture> pics; static int picsCount = -1;
        public static Library.Picture Pic(string key)
        {
            if (key == null) return null;
            if (pics == null || picsCount != Library.Pictures.Count) { pics = Library.Pictures.GroupBy(p => p.Key).ToDictionary(g => g.Key, g => g.First()); picsCount = Library.Pictures.Count; }
            return pics.GetValueOrDefault(key);
        }
        // The style an object is mostly used in. Visible placements count; an object that's only ever hidden in its rooms
        // (a breakable's broken pieces, e.g. 1829-1@2x in Crystal Peak) counts its hidden ones.
        public static string MainStyle(Library.Picture p)
        {
            var uses = p.Uses.Where(u => u.visible && Library.StyleOf(u.room) != null).ToList();
            if (uses.Count == 0) uses = p.Uses.Where(u => Library.StyleOf(u.room) != null).ToList();
            return uses.GroupBy(u => Library.StyleOf(u.room)).OrderByDescending(g => g.Count()).FirstOrDefault()?.Key;
        }
    }
}
