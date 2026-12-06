using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Media;

namespace HallownestEditor
{
    // The object library: every object of every exported room, grouped.
    //  - Pictures: plain sprites (a SpriteRenderer, no animation/physics/scripts), one entry per sprite name,
    //    with how often and where it's used. These can be reskinned (replaced by another picture).
    //  - Special objects: everything that isn't a plain picture (animated, particles, swaying grass,
    //    enemies, breakables...), one entry per kind of object (name without its copy number).
    // Categories are guessed from names/components; the user's own choices live in object-library.json
    // next to editor-edits.json (their work: never committed, never used by tests).
    public static class Library
    {
        // the category of an imported picture: its group (by area / version), else "Imported"
        public static string ImportedCategory(string name) => name != null && Imported.TryGetValue(name, out var m) && !string.IsNullOrEmpty(m.group) ? m.group : "Imported";
        // the picture categories plus the imported groups (for filters)
        public static List<string> FilterCategories => PictureCategories.Concat(Imported.Values.Select(m => m.group).Where(g => !string.IsNullOrEmpty(g)).Distinct().OrderBy(g => g)).ToList();
        public static readonly string[] PictureCategories =
        {
            "Walls", "Floors", "Platforms", "Roofs & ceilings", "Rocks & rubble", "Hangings", "Plants", "Bones & shells",
            "Pillars & arches", "Buildings & structures", "Decorations & props", "Lights & glows", "Fog & haze",
            "Water & liquids", "Spikes & hazards", "Backgrounds", "Black fill & shadows", "Imported", "Other",
        };
        public static readonly string[] SpecialCategories =
        {
            "Animated", "Particles & effects", "Swaying plants", "Breakables", "Enemies", "Hazards", "NPCs & interactive",
            "Pickups & chests", "Transitions & doors", "Camera & trigger zones", "Water & drips", "Text", "Screen blend effects",
            "Mesh art (tk2d)", "Audio", "Other scripted",
        };

        // rect: drawn bounds in the room (x0, y0, x1, y1); visible: the object is switched on, its renderer enabled and
        // not fully transparent in the export (pieces shown only when broken/opened, prompts etc. aren't)
        public class Use { public string room, path; public double z; public float[] rect, color; public bool visible; }

        // Map styles: rooms drawn in the same art. "Crossroads" = Crossroads, Howling Cliffs, King's Pass, Dirtmouth.
        public static readonly string[] Styles = { "Crossroads", "Greenpath", "Fog Canyon", "Crystal Peak", "Resting Grounds", "Left City", "Right City",
            "Fungal Wastes", "Royal Waterways", "Kingdom's Edge", "Deepnest", "The Hive", "Ancient Basin", "Abyss" };   // styles that come from rooms
        public static Dictionary<string, string> RoomZones = new();
        public static string StyleOf(string room)
        {
            if (room == null || CustomRoomNames.Contains(room)) return null;
            RoomZones.TryGetValue(room, out var zone);
            // Fog Canyon, and the Teacher's Archives inside it (zone MONOMON_ARCHIVE; the user, 2026-12-05)
            if (zone is "FOG_CANYON" or "MONOMON_ARCHIVE" || room.StartsWith("Fungus3_archive")) return "Fog Canyon";
            // Crystal Peak: map zone MINES plus every Mines_ room (Mines_33, its entrance by the Crossroads, is zone CROSSROADS)
            if (zone == "MINES" || room.StartsWith("Mines_")) return "Crystal Peak";
            // Resting Grounds: map zone RESTING_GROUNDS (also the tram station Crossroads_46b, Room_Mansion, the lift Ruins2_10)
            if (zone == "RESTING_GROUNDS" || room.StartsWith("RestingGrounds_")) return "Resting Grounds";
            // Queen's Gardens counts as Greenpath (the user, 2026-12-02): map zone ROYAL_GARDENS, and the Queen's room
            if (zone == "ROYAL_GARDENS" || room == "Room_Queen") return "Greenpath";
            // City of Tears (the user, 2026-12-02): the rooms right of Ruins1_18 / Ruins1_27 on the map are "Right City",
            // the rest (those two included, and the Soul Sanctum) "Left City"
            if (CityZones.Contains(zone ?? "") || room.StartsWith("Ruins") || room == "Room_nailsmith")
                return RightCity.Contains(room) || room.StartsWith("Ruins2_") || room.StartsWith("Ruins_House") ? "Right City" : "Left City";
            // the user, 2026-12-03: each of these areas is its own style (by the game's map zone; sub-areas by room)
            // Queen's Station is Fog Canyon's Royal Garden building style (the user, 2026-12-06)
            if (zone == "QUEENS_STATION") return "Fog Canyon";
            // Mantis Village is part of the Fungal Wastes style and Isma's Grove of the Royal Waterways style (the user,
            // 2026-12-06); they stay separate area styles inside them (SubAreaOf)
            if (zone is "WASTES" || room.StartsWith("Fungus2_") && zone != "DEEPNEST") return "Fungal Wastes";
            // the two rooms above the Basin (zone WATERWAYS in the game) are Ancient Basin (the user, 2026-12-03)
            if (room is "Abyss_01" or "Abyss_02") return "Ancient Basin";
            if (zone is "WATERWAYS" or "ACID_LAKE" || room.StartsWith("Waterways_") || room == "GG_Pipeway") return "Royal Waterways";
            if (zone is "OUTSKIRTS" or "DEEPNEST_EAST" or "COLOSSEUM" || room.StartsWith("Deepnest_East") || room is "Room_Wyrm" or "Room_nailmaster_03" or "Room_Colosseum_01") return "Kingdom's Edge";
            if (zone is "HIVE" || room.StartsWith("Hive_")) return "The Hive";
            if (zone is "DEEPNEST" or "BEASTS_DEN" || room.StartsWith("Deepnest_") && zone != "ROYAL_GARDENS" || room is "Room_Mask_Maker" or "Room_spider_small") return "Deepnest";
            if (AbyssRooms.Contains(room)) return "Abyss";
            if (zone == "ABYSS" || room.StartsWith("Abyss_")) return "Ancient Basin";
            if (room.StartsWith("Fungus3_")) return null;
            // rooms of areas without a style yet (City of Tears, Queen's Gardens...) stay out of the name rules below
            // (Room_ -> Crossroads, Fungus1_ -> Greenpath), which are meant for the old exports without a zone.
            // Room_nailsmith is in the City but the game files it under CROSSROADS.
            if (OtherAreaZones.Contains(zone ?? "") || room.StartsWith("Ruins") || room == "Room_nailsmith") return null;
            if (room is "Room_nailmaster_02" or "Room_Slug_Shrine" || room.StartsWith("Fungus1_") && room != "Fungus1_28") return "Greenpath";
            if (room.StartsWith("Crossroads") || room.StartsWith("Cliffs") || room.StartsWith("Tutorial") || room == "Town" ||
                room.StartsWith("Room_") || room.StartsWith("Grimm_") || room == "Fungus1_28") return "Crossroads";
            return null;
        }
        // Area styles inside a style (Fog Canyon: Teacher's Archives, Queen's Station, wild Fog Canyon...), from
        // identity/areas.json in the repo (agreed in the identity study, T-080). Rooms not listed: no sub-area.
        public static Dictionary<string, string> SubAreas = new();                    // room -> sub-area
        public static List<(string style, string area, List<string> rooms)> SubAreaList = new();
        public static string AreasFile => Path.Combine(Path.GetDirectoryName(Path.GetFullPath(Paths.LayoutFile)), "identity", "areas.json");
        public static void LoadSubAreas()
        {
            SubAreas = new(); SubAreaList = new();
            try
            {
                if (!File.Exists(AreasFile)) return;
                using var doc = JsonDocument.Parse(File.ReadAllText(AreasFile));
                foreach (var a in doc.RootElement.GetProperty("areas").EnumerateArray())
                {
                    string st = a.GetProperty("style").GetString(), name = a.GetProperty("name").GetString();
                    var rooms = a.GetProperty("rooms").EnumerateArray().Select(r => r.GetString()).ToList();
                    SubAreaList.Add((st, name, rooms));
                }
                // a style that is a single area (not split yet) gets no sub-filter
                SubAreaList.RemoveAll(x => SubAreaList.Count(y => y.style == x.style) == 1 && x.area == x.style);
                foreach (var x in SubAreaList) foreach (var r in x.rooms) SubAreas[r] = x.area;
            }
            catch { SubAreas = new(); SubAreaList = new(); }
        }
        public static string SubAreaOf(string room) => room != null && SubAreas.TryGetValue(room, out var a) ? a : null;

        static readonly HashSet<string> CityZones = new() { "CITY", "SOUL_SOCIETY", "LURIENS_TOWER", "LOVE_TOWER", "MAGE_TOWER", "KINGS_STATION" };
        // left edge right of Ruins1_18 (x 1890 + 90) and Ruins1_27 (x 1892 + 80) on the editor's world map, 2026-12-02
        static readonly HashSet<string> RightCity = new()
        {
            "Ruins2_01", "Ruins2_01_b", "Ruins2_Watcher_Room", "Ruins2_03", "Ruins2_03b", "Ruins_Bathhouse", "Ruins2_04", "Ruins_Elevator",
            "Ruins2_10b", "Ruins_House_01", "Ruins_House_02", "Ruins_House_03", "Ruins2_05", "Ruins2_06", "Ruins2_07", "Ruins2_08",
            "Ruins2_09", "Ruins2_11", "Ruins2_11_b",
        };
        // the Abyss proper (zone ABYSS also covers the Ancient Basin): the lift shaft down, the core, the lighthouse, birthplace
        static readonly HashSet<string> AbyssRooms = new() { "Abyss_06_Core", "Abyss_08", "Abyss_09", "Abyss_10", "Abyss_12", "Abyss_15", "Abyss_16", "Abyss_Lighthouse_room" };
        static readonly HashSet<string> OtherAreaZones = new()
        {
            "ROYAL_GARDENS", "CITY", "SOUL_SOCIETY", "LURIENS_TOWER", "LOVE_TOWER", "MAGE_TOWER", "KINGS_STATION", "ROYAL_QUARTER",
            "MONOMON_ARCHIVE", "WASTES", "QUEENS_STATION", "DEEPNEST", "DEEPNEST_EAST", "BEASTS_DEN", "WATERWAYS", "ACID_LAKE", "ABYSS",
            "HIVE", "BONE_FOREST", "COLOSSEUM", "OUTSKIRTS", "WHITE_PALACE", "GODS_GLORY", "GODSEEKER_WASTE", "DREAM_WORLD",
        };
        public static HashSet<string> CustomRoomNames = new();
        public static Dictionary<string, float[]> RoomSizes = new();
        // "used in a style" = visible in at least one room of that style
        public static bool InStyle(Picture p, string style) => p.Uses.Any(u => u.visible && StyleOf(u.room) == style);

        // Asks for PNG files and imports them (a .json from Export next to a PNG gives its pixels per unit and pivot;
        // a resized picture keeps its size in the world). Returns the imported names.
        public static List<string> ImportPngs(Window owner, SpriteMeta like, out string problem)
        {
            problem = null;
            var dlg = new Microsoft.Win32.OpenFileDialog { Filter = "PNG pictures|*.png", Multiselect = true, Title = "Import pictures" };
            if (dlg.ShowDialog(owner) != true) return new();
            Directory.CreateDirectory(ImportDir);
            var names = new List<string>();
            foreach (var f in dlg.FileNames)
            {
                string name = Path.GetFileNameWithoutExtension(f);
                string key = new string(name.Select(c => char.IsLetterOrDigit(c) || c == '_' || c == '-' || c == '.' ? c : '_').ToArray());
                int w = 1, h = 1;
                try { var b = System.Windows.Media.Imaging.BitmapFrame.Create(new Uri(f), System.Windows.Media.Imaging.BitmapCreateOptions.DelayCreation, System.Windows.Media.Imaging.BitmapCacheOption.None); w = b.PixelWidth; h = b.PixelHeight; }
                catch { problem = "not a readable PNG: " + f; continue; }
                var m = new SpriteMeta { key = key, name = name, w = w, h = h, ppu = like?.ppu ?? 64, pivot = like != null ? (float[])like.pivot.Clone() : new[] { 0.5f, 0.5f } };
                string side = Path.ChangeExtension(f, ".json");
                if (File.Exists(side))
                    try
                    {
                        using var doc = JsonDocument.Parse(File.ReadAllText(side));
                        if (doc.RootElement.TryGetProperty("ppu", out var p)) m.ppu = p.GetSingle();
                        if (doc.RootElement.TryGetProperty("pivot", out var pv)) m.pivot = pv.EnumerateArray().Select(x => x.GetSingle()).ToArray();
                        if (doc.RootElement.TryGetProperty("w", out var ow) && ow.GetInt32() > 0 && ow.GetInt32() != w) m.ppu = m.ppu * w / ow.GetInt32();
                    }
                    catch { }
                string dst = Path.Combine(ImportDir, key + ".png");
                if (!string.Equals(Path.GetFullPath(f), Path.GetFullPath(dst), StringComparison.OrdinalIgnoreCase)) File.Copy(f, dst, true);
                Imported[name] = m;
                names.Add(name);
            }
            SaveImported();
            return names;
        }

        // Imports a folder of pictures painted over existing sprites (same pixel size): DIR/<sprite>.png becomes
        // "imported/<prefix><sprite>" with the original sprite's pixels-per-unit and pivot, so it lands exactly on it.
        // Returns (original sprite, imported name) pairs; unknown or resized files are reported in `problems`.
        public static List<(string original, string imported)> ImportLike(string dir, string prefix, List<string> problems)
        {
            if (Sprites.Count == 0) LoadSprites();
            Directory.CreateDirectory(ImportDir);
            var done = new List<(string, string)>();
            foreach (var f in Directory.GetFiles(dir, "*.png").OrderBy(x => x))
            {
                string orig = Path.GetFileNameWithoutExtension(f);
                if (!Sprites.TryGetValue(orig, out var like)) { problems.Add($"{orig}: no sprite of that name"); continue; }
                int w, h;
                try { var b = System.Windows.Media.Imaging.BitmapFrame.Create(new Uri(f), System.Windows.Media.Imaging.BitmapCreateOptions.DelayCreation, System.Windows.Media.Imaging.BitmapCacheOption.None); w = b.PixelWidth; h = b.PixelHeight; }
                catch { problems.Add($"{orig}: not a readable PNG"); continue; }
                string name = prefix + orig;
                string key = new string(name.Select(c => char.IsLetterOrDigit(c) || c == '_' || c == '-' || c == '.' ? c : '_').ToArray());
                // a picture at another resolution keeps the original's size in the world
                var m = new SpriteMeta { key = key, name = name, w = w, h = h, ppu = like.ppu * w / Math.Max(1, like.w), pivot = (float[])like.pivot.Clone() };
                if (Math.Abs((float)w / h - (float)like.w / like.h) > 0.02f) problems.Add($"{orig}: {w}x{h} isn't the original's shape {like.w}x{like.h} (imported anyway)");
                File.Copy(f, Path.Combine(ImportDir, key + ".png"), true);
                Imported[name] = m;
                done.Add((orig, name));
            }
            SaveImported();
            return done;
        }

        public class Picture
        {
            public string Key;                 // sprite name (scene.json renderer.sprite)
            public string Auto;                // guessed category
            public List<Use> Uses = new();
            public string SampleImage;         // an export capture of one use (when the raw sprite wasn't saved)
            public HashSet<string> Materials = new();
            public HashSet<string> SpecialKinds = new();      // AllPictures: kinds of special objects it is part of
            public string Category => Store.pictures.TryGetValue(Key, out var o) && o.category != null ? o.category : Auto;
            public string Note => Store.pictures.TryGetValue(Key, out var o) ? o.note : null;
            public IEnumerable<string> Rooms => Uses.Select(u => u.room).Distinct();
            public string Depth
            {
                get
                {
                    int bg = Uses.Count(u => u.z > 0.05), fg = Uses.Count(u => u.z < -0.05), mid = Uses.Count - bg - fg;
                    return bg >= fg && bg >= mid ? "back" : fg >= mid ? "front" : "play";
                }
            }
            public SpriteMeta Meta => Sprites.TryGetValue(Key, out var m) ? m : null;
            public string RawImage => Meta != null && File.Exists(Path.Combine(SpriteDir, Meta.key + ".png")) ? Path.Combine(SpriteDir, Meta.key + ".png") : null;
            public string Image => RawImage ?? SampleImage;
        }

        public class Special
        {
            public string Key;                 // name stem | what it is
            public string Name, What, Auto;
            public List<Use> Uses = new();
            public string SampleImage, Sprite;
            public List<string> Components = new();
            public string Category => Store.special.TryGetValue(Key, out var o) && o.category != null ? o.category : Auto;
            public string Note => Store.special.TryGetValue(Key, out var o) ? o.note : null;
            public IEnumerable<string> Rooms => Uses.Select(u => u.room).Distinct();
        }

        // HelloHallownest_export/sprites/index.json (written by the mod's `sprites` command)
        public class SpriteMeta
        {
            public string group { get; set; }     // imported pictures: their category in the Library (e.g. "Imported · Greenpath (version 1)")
            public string key { get; set; }
            public string name { get; set; }
            public string texture { get; set; }
            public string material { get; set; }
            public int w { get; set; }
            public int h { get; set; }
            public float ppu { get; set; } = 64;
            public float[] pivot { get; set; } = { 0.5f, 0.5f };
            public List<string> rooms { get; set; } = new();
        }

        // ---------- the user's library file ----------
        public class Choice { public string category { get; set; } public string note { get; set; } }
        public class StoreFile
        {
            public Dictionary<string, Choice> pictures { get; set; } = new();
            public Dictionary<string, Choice> special { get; set; } = new();
        }
        public static StoreFile Store = new();
        public static string StorePath => Path.Combine(Path.GetDirectoryName(Path.GetFullPath(Paths.EditsFile)), "object-library.json");
        public static string SpriteDir => Path.Combine(Paths.ExportRoot, "sprites");
        public static string ImportDir => Path.Combine(Path.GetDirectoryName(Path.GetFullPath(Paths.EditsFile)), "editor", "assets", "imported");

        public static List<Picture> Pictures = new();
        // Every sprite drawn by a SpriteRenderer, plain or part of a special object (breakable, animated, ...): the style
        // mapping works on these. SpecialKinds says what special objects it's part of.
        public static List<Picture> AllPictures = new();
        public static List<Special> Specials = new();
        public static Dictionary<string, SpriteMeta> Sprites = new();
        public static Dictionary<string, SpriteMeta> Imported = new();    // name -> meta (key "imported/NAME")

        public static void LoadStore()
        {
            try { Store = File.Exists(StorePath) ? JsonSerializer.Deserialize<StoreFile>(File.ReadAllText(StorePath), Json.Read) ?? new() : new(); }
            catch { Store = new(); }
            foreach (var c in Store.pictures.Values)
                if (c.category != null && LibraryCategories.LegacyAliases.TryGetValue(c.category, out var mapped)) c.category = mapped;
        }
        public static void SaveStore()
        {
            Store.pictures = Store.pictures.Where(kv => kv.Value.category != null || !string.IsNullOrEmpty(kv.Value.note)).ToDictionary(kv => kv.Key, kv => kv.Value);
            Store.special = Store.special.Where(kv => kv.Value.category != null || !string.IsNullOrEmpty(kv.Value.note)).ToDictionary(kv => kv.Key, kv => kv.Value);
            File.WriteAllText(StorePath, JsonSerializer.Serialize(Store, Json.Write));
        }
        public static void SetCategory(Picture p, string cat)
        {
            if (!Store.pictures.TryGetValue(p.Key, out var c)) Store.pictures[p.Key] = c = new Choice();
            c.category = cat == p.Auto ? null : cat;
        }
        public static void SetCategory(Special s, string cat)
        {
            if (!Store.special.TryGetValue(s.Key, out var c)) Store.special[s.Key] = c = new Choice();
            c.category = cat == s.Auto ? null : cat;
        }

        public static void LoadSprites()
        {
            Sprites = new();
            try
            {
                string f = Path.Combine(SpriteDir, "index.json");
                if (File.Exists(f))
                    foreach (var m in JsonSerializer.Deserialize<Dictionary<string, SpriteMeta>>(File.ReadAllText(f), Json.Read).Values)
                        if (!Sprites.ContainsKey(m.name) || m.key == m.name) Sprites[m.name] = m;
            }
            catch { }
            Imported = new();
            try
            {
                string f = Path.Combine(ImportDir, "imported.json");
                if (File.Exists(f)) Imported = JsonSerializer.Deserialize<Dictionary<string, SpriteMeta>>(File.ReadAllText(f), Json.Read) ?? new();
            }
            catch { }
        }
        public static void SaveImported()
        {
            Directory.CreateDirectory(ImportDir);
            File.WriteAllText(Path.Combine(ImportDir, "imported.json"), JsonSerializer.Serialize(Imported, Json.Write));
        }

        // ---------- scanning the exports ----------
        public static void Scan(Action<string> progress = null)
        {
            LoadStore();
            LoadSprites();
            var every = new Dictionary<string, Picture>();
            var pics = new Dictionary<string, Picture>();
            var specs = new Dictionary<string, Special>();
            try { CustomRoomNames = new HashSet<string>(Document.ReadEdits().customRooms.Keys); } catch { CustomRoomNames = new(); }
            RoomSizes = new(); RoomZones = new(); LoadSubAreas();
            foreach (var room in Paths.ExportedScenes.ToList())
            {
                progress?.Invoke(room);
                SceneFile scene;
                try { scene = JsonSerializer.Deserialize<SceneFile>(File.ReadAllText(Path.Combine(Paths.ExportRoot, room, "scene.json")), Json.Read); }
                catch { continue; }
                if (scene?.objects == null) continue;
                if (scene.sceneSize != null) RoomSizes[room] = scene.sceneSize;
                if (scene.mapZone != null) RoomZones[room] = scene.mapZone;
                foreach (var n in scene.objects)
                {
                    if (n.path.Contains("TileMap Render Data") || n.tags.Contains("modded")) continue;
                    string img = n.renderer?.image != null ? Path.Combine(Paths.ExportRoot, room, n.renderer.image.Replace('/', Path.DirectorySeparatorChar)) : null;
                    if (img != null && !File.Exists(img)) img = Path.Combine(Paths.ExportRoot, n.renderer.image.Replace('/', Path.DirectorySeparatorChar));
                    var use = new Use { room = room, path = n.path, z = n.pos[2], rect = n.renderer?.rect, color = n.renderer?.color,
                                        visible = n.active && n.renderer != null && n.renderer.enabled && (n.renderer.color is not { Length: 4 } c || c[3] > 0.01f) };
                    string what = SpecialKind(n);
                    if (n.renderer?.kind == "SpriteRenderer" && n.renderer.sprite != null)
                    {
                        if (!every.TryGetValue(n.renderer.sprite, out var ap))
                            every[n.renderer.sprite] = ap = new Picture { Key = n.renderer.sprite, Auto = GuessPicture(n.renderer.sprite, n.renderer.material) };
                        ap.Uses.Add(use);
                        if (n.renderer.material != null) ap.Materials.Add(n.renderer.material);
                        if (!string.IsNullOrEmpty(what)) ap.SpecialKinds.Add(what);
                        if (ap.SampleImage == null && img != null && n.rot == 0 && n.scale[0] > 0 && n.scale[1] > 0) ap.SampleImage = img;
                    }
                    if (what == null)
                    {
                        if (n.renderer?.sprite == null) continue;
                        if (!pics.TryGetValue(n.renderer.sprite, out var p))
                            pics[n.renderer.sprite] = p = new Picture { Key = n.renderer.sprite, Auto = GuessPicture(n.renderer.sprite, n.renderer.material) };
                        p.Uses.Add(use);
                        if (n.renderer.material != null) p.Materials.Add(n.renderer.material);
                        if (p.SampleImage == null && img != null && n.rot == 0 && n.scale[0] > 0 && n.scale[1] > 0) p.SampleImage = img;
                    }
                    else
                    {
                        if (what == "") continue;   // nothing to show (empty holders, plain transforms)
                        string stem = Stem(n.name);
                        string key = stem + " | " + what;
                        if (!specs.TryGetValue(key, out var s))
                            specs[key] = s = new Special { Key = key, Name = stem, What = what, Auto = what, Sprite = n.renderer?.sprite, Components = n.components.Where(c => c != "Transform").ToList() };
                        s.Uses.Add(use);
                        if (s.SampleImage == null && img != null) s.SampleImage = img;
                    }
                }
            }
            foreach (var p in pics.Values) if (p.SampleImage == null) p.SampleImage = null;
            Pictures = pics.Values.OrderBy(p => p.Key, StringComparer.OrdinalIgnoreCase).ToList();
            foreach (var ap in every.Values) if (ap.SampleImage == null && pics.TryGetValue(ap.Key, out var pp)) ap.SampleImage = pp.SampleImage;
            AllPictures = every.Values.OrderBy(p => p.Key, StringComparer.OrdinalIgnoreCase).ToList();
            Specials = specs.Values.OrderBy(s => s.Name, StringComparer.OrdinalIgnoreCase).ToList();
        }

        public static string Stem(string name)
        {
            string s = Regex.Replace(name, @"\(Clone\)", "").Trim();
            for (int i = 0; i < 3; i++) s = Regex.Replace(s, @"(\s*\(\d+\)|\s+\d+|_\d+)$", "").Trim();
            return s.Length == 0 ? name : s;
        }

        static readonly HashSet<string> PlainComps = new() { "Transform", "SpriteRenderer", "SetZ", "SetZRandom", "PlayFromRandomFrameMecanim", "RandomScale", "RandomRotation", "FlipSpriteRandom", "DustyPlatform", "TinkEffect", "NonBouncer", "NonSlider", "SteepSlope" };

        // null = plain picture; "" = nothing to list; else the special kind (its category).
        public static string SpecialKind(Node n)
        {
            var c = n.components;
            bool Has(string t) => c.Contains(t);
            bool Any(string part) => c.Any(x => x.Contains(part));
            string mat = n.renderer?.material ?? "";
            if (Has("HealthManager")) return "Enemies";
            if (Has("TransitionPoint")) return "Transitions & doors";
            if (Has("CameraLockArea")) return "Camera & trigger zones";
            if (n.tags.Contains("pickup") || Any("Chest") || Has("GeoRock")) return "Pickups & chests";
            if (Any("Breakable") || n.tags.Contains("breakable")) return "Breakables";
            if (Has("DamageHero") || n.tags.Contains("hazard")) return "Hazards";
            if (Has("GrassBehaviour") || Has("TownGrass") || Has("GrassCut") || mat.StartsWith("Swaying")) return "Swaying plants";
            if (n.tags.Contains("interactive"))
            {
                string ln = n.name.ToLowerInvariant();
                bool talk = n.fsms.Any(f => Regex.IsMatch(f, "npc|conversation|shop|bench|lever|door|inspect|dialogue|travel|stag|toll", RegexOptions.IgnoreCase));
                if (!talk && (n.fsms.Any(f => f.IndexOf("break", StringComparison.OrdinalIgnoreCase) >= 0) || ln.Contains("pole") || ln.Contains("statue") || ln.Contains("break"))) return "Breakables";
                if (talk || n.layer == "Interactive Object" && n.renderer == null) return "NPCs & interactive";
                if (n.renderer != null && (Has("Animator") || Has("tk2dSpriteAnimator"))) return "Animated";
                return "NPCs & interactive";
            }
            if (Has("ParticleSystem")) return "Particles & effects";
            if (Has("WaterDrip") || Has("Drip")) return "Water & drips";
            if (Has("TextMeshPro") || Has("TextContainer")) return "Text";
            if (Has("tk2dSpriteAnimator") || Has("Animator") && !Has("PlayFromRandomFrameMecanim") || Has("Animation")) return "Animated";
            if (Has("tk2dSprite")) return "Mesh art (tk2d)";
            if (Has("BlurPlane") || mat.StartsWith("ScreenSpaceBlit") || mat == "Blur") return "Screen blend effects";
            if (n.renderer?.kind == "MeshRenderer") return "Mesh art (tk2d)";
            if (n.renderer != null && n.renderer.kind == "SpriteRenderer")
            {
                if (n.colliders.Count == 0 && c.All(PlainComps.Contains)) return null;
                if (n.colliders.Count > 0 && n.colliders.All(x => x.trigger)) return "Camera & trigger zones";
                if (c.All(x => PlainComps.Contains(x) || x.Contains("Collider") || x == "NonBouncer" || x == "NonSlider" || x == "SteepSlope" || x == "Rigidbody2D")) return null;   // a picture with a hitbox
                return "Other scripted";
            }
            if (Has("AudioSource") && n.renderer == null) return "Audio";
            if (n.colliders.Count > 0 && n.colliders.All(x => x.trigger)) return "Camera & trigger zones";
            if (Has("PlayMakerFSM") && n.renderer == null && n.colliders.Count == 0) return "";
            if (c.Count <= 1) return "";
            return n.renderer != null || n.colliders.Count > 0 || Has("PlayMakerFSM") ? "Other scripted" : "";
        }

        static readonly (string cat, string[] words)[] Rules =
        {
            ("Black fill & shadows", new[] { "black", "shadow", "msk", "fader" }),
            ("Spikes & hazards", new[] { "spike", "spikes", "thorn", "thorns", "infected", "blob" }),
            ("Hangings", new[] { "chain", "rope", "cord", "stalact", "curtain", "rag", "hanging", "vine", "weight", "ribbon", "fabric" }),
            ("Platforms", new[] { "plat", "plank", "collapser", "bridge", "ledge" }),
            ("Roofs & ceilings", new[] { "roof", "ceiling", "ceil" }),
            ("Floors", new[] { "floor", "ground", "step", "stair", "dune", "hill" }),
            ("Walls", new[] { "wall" }),
            ("Lights & glows", new[] { "glow", "light", "shine", "ray", "flame", "torch", "candle", "lamp", "lantern", "brazier", "beam" }),
            ("Fog & haze", new[] { "haze", "mist", "dust", "steam", "cloud", "smoke" }),
            ("Water & liquids", new[] { "water", "waterfall", "drip", "goop", "puddle", "liquid", "caustic", "spatter" }),
            ("Bones & shells", new[] { "bone", "skull", "shell", "corpse", "egg", "fossil", "chitin", "claw" }),
            ("Plants", new[] { "grass", "mush", "moss", "plant", "leaf", "leaves", "fern", "bush", "tree", "root", "flower", "weed", "shroom", "pod" }),
            ("Rocks & rubble", new[] { "rock", "stone", "rubble", "boulder", "chunk", "pebble", "crystal", "debris", "bubble" }),
            ("Pillars & arches", new[] { "pole", "pillar", "column", "post", "arch", "archway", "strut", "girder", "support", "overhang" }),
            ("Decorations & props", new[] { "statue", "grave", "totem", "plinth", "sign", "pot", "jar", "chair", "table", "book", "shelf", "barrel", "box", "crate", "cart", "bell", "bottle", "painting", "trophy", "lever", "key", "pin" }),
            ("Buildings & structures", new[] { "house", "home", "door", "gate", "tent", "shop", "station", "elev", "lift", "tram", "tollbooth", "build", "window", "well", "fence", "tower", "tunnel", "railing", "rail", "bench", "temple", "hut", "shrine", "cage" }),
            ("Backgrounds", new[] { "bg", "back", "far", "silhouette", "wallpaper", "scenery" }),
        };

        public static string GuessPicture(string sprite, string material)
        {
            if (sprite != null && LibraryCategories.Map.TryGetValue(sprite, out var known)) return known;
            if (material != null && (material.StartsWith("UIBlend") || material.Contains("Additive"))) return "Lights & glows";
            string lower = sprite.ToLowerInvariant();
            var words = Regex.Split(lower, @"[^a-z]+").Where(w => w.Length > 0).ToList();
            if (words.Contains("fog") && !lower.Contains("fog_canyon") && !lower.Contains("fog-canyon") && !lower.Contains("fog_rock"))
                return "Fog & haze";
            if (words.Contains("mask") && !words.Contains("plinth") && !words.Contains("head") && !words.Contains("teacher") && !words.Contains("beast") && !words.Contains("watcher"))
                return "Black fill & shadows";
            if (words.Contains("solid") && !words.Contains("wall"))
                return "Black fill & shadows";
            foreach (var (cat, keys) in Rules)
                if (words.Any(w => keys.Any(k => w == k || w == k + "s" || w.StartsWith(k) && k.Length >= 4))) return cat;
            return "Other";
        }
    }

    // ---------- Reskin: pictures replaced by other pictures (reskin.json next to editor-edits.json) ----------
    // The mod reads the installed copy (Mods/HelloHallownest/Reskin/reskin.json) with the replacement PNGs.
    public class ReskinRule
    {
        public string from { get; set; }          // sprite name being replaced
        public string to { get; set; }            // sprite name from the library, or "imported/NAME"
        public List<string> rooms { get; set; }   // null/empty = every room
        public string fit { get; set; } = "box";  // "box" = stretch into the old picture's box, "keep" = same scale
        public float sx { get; set; } = 1;   // extra scale
        public float sy { get; set; } = 1;
        public float dx { get; set; }        // extra offset (the object's own units)
        public float dy { get; set; }
        public bool flipX { get; set; }
        public bool flipY { get; set; }
        public float rot { get; set; }           // extra rotation (degrees, counter-clockwise) around the picture's pivot
        public float[] crop { get; set; }        // part of the new picture used: x0, y0, x1, y1 as 0..1 from its bottom-left
        public string style { get; set; }        // made by the style mapping's "Reskin rooms" (regenerated with it); null = by hand
        public List<ReskinPart> parts { get; set; }   // more pictures joined to the replacement (style mapping), drawn on top in order
        public IEnumerable<string> Targets => new[] { to }.Concat(parts?.Select(p => p.to) ?? Enumerable.Empty<string>());
        // a part drawn like a rule of its own (same object, keep fit)
        public ReskinRule AsRule(ReskinPart p) => new() { from = from, to = p.to, rooms = rooms, fit = "keep", sx = p.sx, sy = p.sy, dx = p.dx, dy = p.dy, rot = p.rot, crop = p.crop, flipX = flipX, flipY = flipY,
                                                          hue = p.hue, sat = p.sat, light = p.light, tint = p.tint };
        public string note { get; set; }
        // tone (Tone.cs): hue/saturation/brightness baked into the installed picture, tint = renderer colour (null = keep the object's)
        public float hue { get; set; }
        public float sat { get; set; } = 1;
        public float light { get; set; } = 1;
        public float[] tint { get; set; }
        public bool AppliesTo(string room) => rooms == null || rooms.Count == 0 || rooms.Contains(room);
    }
    public class ReskinPart
    {
        public string to { get; set; }
        public float rot { get; set; }
        public float sx { get; set; } = 1;
        public float sy { get; set; } = 1;
        public float dx { get; set; }
        public float dy { get; set; }
        public float[] crop { get; set; }
        public float hue { get; set; }
        public float sat { get; set; } = 1;
        public float light { get; set; } = 1;
        public float[] tint { get; set; }
    }
    public class ReskinFile
    {
        public List<ReskinRule> rules { get; set; } = new();
        public Dictionary<string, Library.SpriteMeta> sprites { get; set; }   // installed copy only: meta of every picture involved
    }

    public static class Reskin
    {
        public static ReskinFile File_ = new();
        public static string FilePath => Path.Combine(Path.GetDirectoryName(Path.GetFullPath(Paths.EditsFile)), "reskin.json");
        public static string InstallDir => Paths.EditsOverride != null
            ? Path.Combine(Path.GetDirectoryName(Path.GetFullPath(Paths.EditsOverride)), "Reskin")
            : Path.Combine(Paths.GameModDir, "Reskin");
        static DateTime loadedAt;

        public static void Load()
        {
            try
            {
                if (!File.Exists(FilePath)) { File_ = new(); return; }
                var t = File.GetLastWriteTimeUtc(FilePath);
                if (t == loadedAt) return;
                if (Library.Sprites.Count == 0) Library.LoadSprites();
                File_ = JsonSerializer.Deserialize<ReskinFile>(File.ReadAllText(FilePath), Json.Read) ?? new();
                loadedAt = t;
            }
            catch { File_ = new(); }
        }

        public static ReskinRule RuleFor(string sprite, string room)
        {
            if (sprite == null) return null;
            // a rule for this room wins over one for every room
            ReskinRule best = null;
            foreach (var r in File_.rules)
                if (r.from == sprite && r.AppliesTo(room) && (best == null || (r.rooms?.Count ?? 0) > 0)) best = r;
            return best;
        }

        public static Library.SpriteMeta Meta(string key) =>
            key == null ? null : key.StartsWith("imported/") ? (Library.Imported.TryGetValue(key[9..], out var i) ? i : null) : Library.Sprites.TryGetValue(key, out var m) ? m : null;
        public static string ImagePath(string key)
        {
            var m = Meta(key);
            if (m == null) return null;
            return key.StartsWith("imported/") ? Path.Combine(Library.ImportDir, m.key + ".png") : Path.Combine(Library.SpriteDir, m.key + ".png");
        }

        // Saves reskin.json and installs it with every replacement picture for the game.
        public static string Save()
        {
            File.WriteAllText(FilePath, JsonSerializer.Serialize(new ReskinFile { rules = File_.rules }, Json.Write));
            loadedAt = File.GetLastWriteTimeUtc(FilePath);
            return Install();
        }

        public static string Install()
        {
            Directory.CreateDirectory(InstallDir);
            var metas = new Dictionary<string, Library.SpriteMeta>();
            int copied = 0; var missing = new List<string>();
            foreach (var r in File_.rules)
            {
                foreach (var key in new[] { r.from }.Concat(r.Targets))
                {
                    if (metas.ContainsKey(key)) continue;
                    var m = Meta(key);
                    if (m == null) { if (key != r.from) missing.Add(key); continue; }
                    metas[key] = m;
                }
                foreach (var to in r.Targets)
                {
                    var src = ImagePath(to);
                    if (src == null || !File.Exists(src)) continue;
                    string dst = Path.Combine(InstallDir, FileName(to));
                    if (!File.Exists(dst) || File.GetLastWriteTimeUtc(dst) != File.GetLastWriteTimeUtc(src) || new FileInfo(dst).Length != new FileInfo(src).Length)
                    { File.Copy(src, dst, true); File.SetLastWriteTimeUtc(dst, File.GetLastWriteTimeUtc(src)); copied++; }
                }
            }
            var wanted = new HashSet<string>(File_.rules.SelectMany(r => r.Targets).Select(FileName), StringComparer.OrdinalIgnoreCase) { "reskin.json" };
            // toned pictures (hue/saturation/brightness): a baked copy each, "<key>__tone<id>", that the installed rule points to
            int toned = 0;
            string Toned(string to, float hue, float sat, float light)
            {
                if (Tone.IsIdentity(hue, sat, light) || !metas.TryGetValue(to, out var m)) return to;
                string src = ImagePath(to);
                if (src == null || !File.Exists(src)) return to;
                string id = (to.StartsWith("imported/") ? "imported_" + m.key : m.key) + "__tone" + Tone.Suffix(hue, sat, light);
                string dst = Path.Combine(InstallDir, id + ".png");
                wanted.Add(id + ".png");
                if (!File.Exists(dst) || File.GetLastWriteTimeUtc(dst) != File.GetLastWriteTimeUtc(src))
                { Tone.Bake(src, dst, hue, sat, light, null); File.SetLastWriteTimeUtc(dst, File.GetLastWriteTimeUtc(src)); toned++; }
                if (!metas.ContainsKey(id))
                    metas[id] = new Library.SpriteMeta { key = id, name = m.name, texture = m.texture, material = m.material, w = m.w, h = m.h, ppu = m.ppu, pivot = m.pivot };
                return id;
            }
            var installed = File_.rules.Select(r =>
            {
                var c = JsonSerializer.Deserialize<ReskinRule>(JsonSerializer.Serialize(r, Json.Write), Json.Read);
                c.to = Toned(c.to, c.hue, c.sat, c.light);
                foreach (var p in c.parts ?? new List<ReskinPart>()) p.to = Toned(p.to, p.hue, p.sat, p.light);
                return c;
            }).ToList();
            foreach (var f in Directory.GetFiles(InstallDir)) if (!wanted.Contains(Path.GetFileName(f))) File.Delete(f);
            File.WriteAllText(Path.Combine(InstallDir, "reskin.json"), JsonSerializer.Serialize(new ReskinFile { rules = installed, sprites = metas }, Json.Write));
            return $"{File_.rules.Count} replacements, {copied} pictures copied to the game" + (toned > 0 ? $", {toned} toned" : "") + (missing.Count > 0 ? $", missing: {string.Join(", ", missing)}" : "");
        }

        public static string FileName(string key) => key.StartsWith("imported/") ? "imported_" + Library.Imported.GetValueOrDefault(key[9..])?.key + ".png" : Meta(key)?.key + ".png";

        // Where the replacement picture goes, as a matrix from its pixels to the world (before the node's
        // own edits, `Delta`). Same maths as the mod's Reskin.cs. Null if the metadata isn't known.
        public static Matrix? ImageToWorld(Node n, ReskinRule r, out string image)
        {
            image = ImagePath(r.to);
            var to = Meta(r.to);
            var from = Meta(r.from);
            if (to == null || image == null || !File.Exists(image)) return null;
            // the new picture in its own units, pivot at 0
            double w = to.w / to.ppu, h = to.h / to.ppu;
            double left = -to.pivot[0] * w, bottom = -to.pivot[1] * h;
            double kx = 1, ky = 1, ox = 0, oy = 0;
            if (r.fit == "box" && from != null)
            {
                double fw = from.w / from.ppu, fh = from.h / from.ppu;
                kx = fw / w; ky = fh / h;
                // centre of the old picture vs centre of the new one (pivot space)
                double fcx = (0.5 - from.pivot[0]) * fw, fcy = (0.5 - from.pivot[1]) * fh;
                double tcx = (0.5 - to.pivot[0]) * w * kx, tcy = (0.5 - to.pivot[1]) * h * ky;
                ox = fcx - tcx; oy = fcy - tcy;
            }
            kx *= r.sx; ky *= r.sy;
            var m = new Matrix(1.0 / to.w * w, 0, 0, -1.0 / to.h * h, left, bottom + h);   // pixels -> units (y up)
            // Same order as the mod (Reskin.cs): the picture is scaled (k), mirrored, scaled by the object, turned by the
            // extra rotation (added to the object's own; mirrored objects turn the other way so the picture itself turns
            // counter-clockwise, as in the edit screen); the offset moves the object in its own frame (mirrored and scaled
            // like the picture, turned only by the object's rotation).
            bool fx = r.flipX ^ (n.renderer?.flipX ?? false), fy = r.flipY ^ (n.renderer?.flipY ?? false);
            m.Scale(kx, ky);
            m.Scale(fx ? -1 : 1, fy ? -1 : 1);
            m.Scale(n.scale[0], n.scale[1]);
            m.Rotate(r.rot * Math.Sign(n.scale[0] * n.scale[1] == 0 ? 1 : n.scale[0] * n.scale[1]));
            m.Translate((ox + r.dx) * (fx ? -1 : 1) * n.scale[0], (oy + r.dy) * (fy ? -1 : 1) * n.scale[1]);
            m.Rotate(n.rot);
            m.Translate(n.pos[0], n.pos[1]);
            return m;
        }
    }
}
