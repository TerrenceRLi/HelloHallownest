using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace HallownestEditor
{
    // The user's own categorization for the new Object Library (the user's "Editor Changes", 2026-12-07):
    //   regions          - specific small areas inside an area style (Teacher's Archives in Fog Canyon, Black Egg Temple in
    //                      Crossroads, ...), one per sprite;
    //   object categories - what an object is ("stone walls", "brick walls", "collapse floors", ...), one per sprite.
    // Saved as library.json next to editor-edits.json (the user's work: never committed). Started empty on 2026-12-07;
    // the old categories and mappings are kept for reference (editor/snap/backup-2026-12-07-before-new-library/, identity/).
    public static class ObjectStore
    {
        public class RegionInfo { public string name { get; set; } public string style { get; set; } }   // style: null = automatic
        public class Entry { public string region { get; set; } public string category { get; set; } }
        public class FileData
        {
            public int version { get; set; } = 1;
            public List<RegionInfo> regions { get; set; } = new();
            public List<string> categories { get; set; } = new();
            public Dictionary<string, Entry> sprites { get; set; } = new();
        }

        public static FileData Data = new();
        public static string FilePath => Path.Combine(Paths.DataDir, "library.json");
        public static event Action Changed;

        public static void Load()
        {
            try { Data = File.Exists(FilePath) ? JsonSerializer.Deserialize<FileData>(File.ReadAllText(FilePath)) ?? new() : new(); }
            catch (JsonException) { Data = new(); }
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
        public static string Get(string sprite, Field f) =>
            Data.sprites.TryGetValue(sprite, out var e) ? (f == Field.Region ? e.region : e.category) : null;
        public static List<string> Names(Field f) => f == Field.Region ? Data.regions.Select(r => r.name).ToList() : Data.categories.ToList();
        public static IEnumerable<string> Members(string name, Field f) =>
            Data.sprites.Where(kv => (f == Field.Region ? kv.Value.region : kv.Value.category) == name).Select(kv => kv.Key);

        // One user action (an assignment of several sprites, a drag, a new name). Undo/redo replays the inverse.
        class Step
        {
            public string label;
            public List<(string sprite, Field f, string before, string after)> sets = new();
            public List<(Field f, string name)> addedNames = new();
        }
        static readonly Stack<Step> undo = new(), redo = new();
        public static bool CanUndo => undo.Count > 0;
        public static bool CanRedo => redo.Count > 0;
        public static string UndoLabel => undo.Count > 0 ? undo.Peek().label : null;

        // Assign `name` (null = clear) to each sprite in `field`; a new name is added to its list.
        public static void Assign(IEnumerable<string> sprites, Field f, string name, string label = null)
        {
            name = string.IsNullOrWhiteSpace(name) ? null : name.Trim();
            var step = new Step { label = label ?? $"{(name ?? "clear")} ({f})" };
            if (name != null && !Names(f).Contains(name)) { AddName(f, name); step.addedNames.Add((f, name)); }
            foreach (var s in sprites.Distinct())
            {
                var before = Get(s, f);
                if (before == name) continue;
                Set(s, f, name); step.sets.Add((s, f, before, name));
            }
            if (step.sets.Count == 0 && step.addedNames.Count == 0) return;
            undo.Push(step); redo.Clear(); Save();
        }

        public static void AddCategoryName(Field f, string name)
        {
            name = name?.Trim(); if (string.IsNullOrEmpty(name) || Names(f).Contains(name)) return;
            AddName(f, name); var st = new Step { label = $"new {f}: {name}" }; st.addedNames.Add((f, name)); undo.Push(st); redo.Clear(); Save();
        }

        public static void Undo() { if (undo.Count == 0) return; var s = undo.Pop(); Replay(s, back: true); redo.Push(s); Save(); }
        public static void Redo() { if (redo.Count == 0) return; var s = redo.Pop(); Replay(s, back: false); undo.Push(s); Save(); }
        static void Replay(Step s, bool back)
        {
            if (!back) foreach (var (f, n) in s.addedNames) AddName(f, n);
            foreach (var (sp, f, before, after) in back ? Enumerable.Reverse(s.sets) : s.sets) Set(sp, f, back ? before : after);
            if (back) foreach (var (f, n) in s.addedNames) RemoveName(f, n);
        }

        static void Set(string sprite, Field f, string v)
        {
            if (!Data.sprites.TryGetValue(sprite, out var e)) Data.sprites[sprite] = e = new Entry();
            if (f == Field.Region) e.region = v; else e.category = v;
            if (e.region == null && e.category == null) Data.sprites.Remove(sprite);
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
            return votes.Count == 0 ? "Unassigned" : votes.OrderByDescending(kv => kv.Value).First().Key;
        }
        static Dictionary<string, Library.Picture> pics; static int picsCount = -1;
        public static Library.Picture Pic(string key)
        {
            if (key == null) return null;
            if (pics == null || picsCount != Library.Pictures.Count) { pics = Library.Pictures.GroupBy(p => p.Key).ToDictionary(g => g.Key, g => g.First()); picsCount = Library.Pictures.Count; }
            return pics.GetValueOrDefault(key);
        }
        public static string MainStyle(Library.Picture p) =>
            p.Uses.Where(u => u.visible).GroupBy(u => Library.StyleOf(u.room)).OrderByDescending(g => g.Count()).FirstOrDefault()?.Key;
    }
}
