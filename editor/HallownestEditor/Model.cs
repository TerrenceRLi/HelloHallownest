using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Windows;
using System.Windows.Media;

namespace HallownestEditor
{
    // ---------- Exported room (scene.json, written by the HelloHallownest mod's "export" command) ----------

    public class SceneFile
    {
        public string scene, exportedAt, modVersion;
        public string mapZone;                // the game's area (exports from 2026-11-30 on)
        public float[] heroPos, sceneSize;
        public float ppu;
        public List<int[]> solid = new();     // solid rock tiles: runs [y, x0, x1]
        public List<Node> objects = new();
    }

    public class Node
    {
        public string path, name, parent, layer;
        public bool active, activeSelf;
        public int sibling;
        public float[] pos, scale, localScale;
        public float rot;
        public List<string> components = new(), tags = new(), fsms = new();
        public Rend renderer;
        public List<Col> colliders = new();
        public GateInfo gate;                 // transitions: where they lead

        // ---- editor state (rebuilt from the edit ops) ----
        [JsonIgnore] public List<Col> BaseColliders;      // as exported (splits add to `colliders`)
        [JsonIgnore] public bool IsTileMap => path.Contains("TileMap Render Data");
        [JsonIgnore] public Node Parent;
        [JsonIgnore] public List<Node> Children = new();
        [JsonIgnore] public int Order;                 // export order (hierarchy order)
        [JsonIgnore] public string CloneId;            // set on clones made by an op
        [JsonIgnore] public Matrix Delta = Matrix.Identity;   // base world -> current world
        [JsonIgnore] public bool Deleted;
        [JsonIgnore] public bool ArtHiddenByLayout;
        [JsonIgnore] public Point EffPos;
        [JsonIgnore] public double EffZ, EffRot, EffSx, EffSy;
        [JsonIgnore] public double EffAlpha = 1;
        [JsonIgnore] public Dictionary<int, Point[]> ColliderOverride = new();   // in the base frame
        [JsonIgnore] public Dictionary<int, string> ColliderShape = new();       // box hitboxes turned into polygons
        [JsonIgnore] public GateInfo BaseGate;                                    // as exported (a "retarget" op changes `gate`)

        public string ColliderKind(int i) => ColliderShape.TryGetValue(i, out var k) ? k : colliders[i].kind;
        public bool ColliderClosed(int i) => ColliderKind(i) is "PolygonCollider2D" or "BoxCollider2D" || colliders[i].closed;

        [JsonIgnore] public bool IsVisibleInGame
        {
            get
            {
                for (var n = this; n != null; n = n.Parent) if (n.Deleted || !n.activeSelf) return false;
                return true;
            }
        }

        public bool HasTag(string t) => tags.Contains(t);

        public void ResetState()
        {
            BaseGate ??= gate;
            gate = BaseGate;
            Delta = Matrix.Identity;
            Deleted = false;
            ArtHiddenByLayout = false;
            ColliderOverride.Clear();
            ColliderShape.Clear();
            if (BaseColliders != null) colliders = BaseColliders.ToList();
            EffPos = new Point(pos[0], pos[1]);
            EffZ = pos[2];
            EffRot = rot;
            EffSx = scale[0];
            EffSy = scale[1];
            EffAlpha = 1;
        }

        // Current world points of a collider (base export points moved by this node's edits).
        public Point[] ColliderPoints(int i)
        {
            var c = colliders[i];
            Point[] basePts = ColliderOverride.TryGetValue(i, out var o) ? o : c.points.Select(p => new Point(p[0], p[1])).ToArray();
            return basePts.Select(p => Delta.Transform(p)).ToArray();
        }

        public Node CloneAs(string newPath, string cloneId)
        {
            var n = (Node)MemberwiseClone();
            n.path = newPath;
            n.CloneId = cloneId;
            n.Children = new List<Node>();
            n.ColliderOverride = new Dictionary<int, Point[]>(ColliderOverride);
            n.ColliderShape = new Dictionary<int, string>(ColliderShape);
            n.colliders = colliders.ToList();
            n.BaseColliders = colliders.ToList();
            n.tags = tags.Concat(new[] { "modded" }).Distinct().ToList();
            return n;
        }

        public override string ToString() => name;
    }

    public class GateInfo
    {
        public string targetScene, entryPoint;
        public bool door;
    }

    public class Rend
    {
        public string kind, image, material, sortingLayer, sprite;
        public int sortingOrder, queue;
        public bool enabled;
        public float z;
        public float[] rect, color;
        public bool? flipX, flipY;            // SpriteRenderer mirroring (exports from 2026-11-29 22:30 on)
    }

    public class Col
    {
        public int index;
        public string kind, layer;
        public bool trigger, enabled, closed;
        public float radius;
        public float[][] points;
    }

    // ---------- Edits (editor-edits.json, read by the mod) ----------

    public class EditOp
    {
        public string op { get; set; }
        public string path { get; set; }
        public string from { get; set; }
        public string fromScene { get; set; }              // clone from another room (null = this room)
        public string id { get; set; }
        public string time { get; set; }
        public string summary { get; set; }
        public float? x { get; set; }
        public float? y { get; set; }
        public float? z { get; set; }
        public float? sx { get; set; }
        public float? sy { get; set; }
        public float? rot { get; set; }
        public float? alpha { get; set; }                  // transform: opacity 0..1 (multiplies the object's own, children too)
        public int index { get; set; }
        public int at { get; set; }                        // split: the point where a line hitbox breaks
        public float? x0 { get; set; }                     // carve / gate: the rectangle
        public float? y0 { get; set; }
        public float? x1 { get; set; }
        public float? y1 { get; set; }
        public string name { get; set; }                   // gate: its name (left2, right3, ...)
        public string target { get; set; }                 // gate: the room it leads to
        public string entry { get; set; }                  // gate: the gate it arrives at there
        public string shape { get; set; }                  // "polygon": a box hitbox becomes a polygon
        // shade / camera / breakable (rectangle in x0..y1)
        public string group { get; set; }                  // shade: rectangles with the same group make one shade; camera/breakable: tied to that shade
        public string kind { get; set; }                   // breakable: "wall" or "floor"
        public string sides { get; set; }                  // breakable wall art: "single" or "double"
        public string facing { get; set; }                 // breakable wall: which way its cracked face looks ("left"/"right")
        public float? soft { get; set; }                   // shade: soft edge width
        public float? softTop { get; set; }                // shade: soft edge width at the top (default = soft)
        public int? level { get; set; }                    // shade: darkness level inside (null = unchanged)
        public bool? outside { get; set; }                 // built-in shade (cave / secret tunnel): dark outside while inside
        public bool? follow { get; set; }                  // camera: centre on the Knight while active
        public bool? lockX { get; set; }                   // camera: limit the view sideways (null = yes)
        public bool? lockY { get; set; }                   // camera: limit the view up and down (null = yes)
        public float[][] points { get; set; }

        [JsonIgnore] public bool Saved { get; set; }
        [JsonIgnore] public int Batch { get; set; }        // ops made by one action (undone/redone together)
        [JsonIgnore] public string Kind { get; set; }      // the action: "move", "nudge", "delete", ...
        [JsonIgnore] public string Problem { get; set; }
        [JsonIgnore] public string Target => path ?? from ?? (op == "gate" ? $"{name} → {target}:{entry}" : op == "carve" ? $"[{x0}, {y0}] - [{x1}, {y1}]" : null);
        [JsonIgnore] public string Status => Problem != null ? "⚠ " + Problem : Saved ? "saved" : "unsaved";
    }

    public class RoomEdits { public List<EditOp> edits { get; set; } = new(); }
    // A new room made in the editor: the mod loads `host` and builds the room inside it (CustomRooms.cs).
    public class CustomRoomDef
    {
        public string host { get; set; }
        public float width { get; set; }
        public float height { get; set; }
        public bool bundle { get; set; }                   // built as a real Unity scene (Rooms/NAME.room)
        public List<string> baked { get; set; }            // clone ids whose art is packed into it (the mod skips them)
        public string builtAt { get; set; }                // when it was built ("yyyy-MM-dd HH:mm:ss"): packed copies edited later are built live
    }
    public class EditsFile
    {
        public Dictionary<string, RoomEdits> rooms { get; set; } = new();
        public Dictionary<string, CustomRoomDef> customRooms { get; set; } = new();
    }

    public static class Json
    {
        public static readonly JsonSerializerOptions Read = new() { IncludeFields = true, PropertyNameCaseInsensitive = true };
        public static readonly JsonSerializerOptions Write = new()
        {
            IncludeFields = true,
            WriteIndented = true,
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
        };
    }

    // ---------- Where things are ----------

    public static class Paths
    {
        public static string LocalLow => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "AppData", "LocalLow", "Team Cherry", "Hollow Knight");
        public static string ExportRoot => Path.Combine(LocalLow, "HelloHallownest_export");
        public static string Bridge => Path.Combine(LocalLow, "HelloHallownest_bridge");
        public static string ModSettings => Path.Combine(LocalLow, "HelloHallownest.GlobalSettings.json");
        public const string GameModDir = @"C:\Program Files (x86)\Steam\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Mods\HelloHallownest";

        public static string EditsOverride;   // --edits FILE (tests)
        public static string EditsFile => EditsOverride ?? (OriginalRooms ? OriginalEditsFile : Path.Combine(Path.GetDirectoryName(LayoutFile), "editor-edits.json"));
        // The user's "Original rooms" switch (2026-12-07): original-rooms.flag next to layout.json. The mod then loads every
        // room as in the original game. The editor shows the exported rooms without edits, the mod's added objects or
        // the custom rooms, and saves go to an empty scratch file (editor/snap/original-rooms/), never to editor-edits.json.
        // The folder of the user's data files (style-map.json, reskin.json, imported pictures, the new library): next to
        // editor-edits.json, or next to the --edits fixture in tests. Not moved by the Original rooms switch.
        public static string DataDir => Path.GetDirectoryName(Path.GetFullPath(EditsOverride ?? Path.Combine(Path.GetDirectoryName(LayoutFile), "editor-edits.json")));
        public static string OriginalRoomsFlag => Path.Combine(Path.GetDirectoryName(LayoutFile), "original-rooms.flag");
        static bool? originalRooms;
        public static bool OriginalRooms
        {
            get => EditsOverride == null && (originalRooms ??= File.Exists(OriginalRoomsFlag));
            set
            {
                if (value) File.WriteAllText(OriginalRoomsFlag, "The editor's Original rooms switch: the mod loads every room as in the original game.\n");
                else if (File.Exists(OriginalRoomsFlag)) File.Delete(OriginalRoomsFlag);
                if (value) { Directory.CreateDirectory(Path.GetDirectoryName(OriginalEditsFile)); File.WriteAllText(OriginalEditsFile, "{}"); }
                originalRooms = value;
            }
        }
        public static string OriginalEditsFile => Path.Combine(Path.GetDirectoryName(LayoutFile), "editor", "snap", "original-rooms", "editor-edits.json");
        public static bool IsModObject(Node n) => (n.path ?? n.name ?? "").StartsWith("HelloHallownest");
        // map positions of rooms dragged by hand; tests (--edits) keep their own next to the fixture
        public static string PinsFile => EditsOverride != null ? Path.Combine(Path.GetDirectoryName(Path.GetFullPath(EditsOverride)), "map-pins.json") : Path.Combine(ExportRoot, "map-pins.json");

        public static string LayoutFile
        {
            get
            {
                try
                {
                    using var doc = JsonDocument.Parse(File.ReadAllText(ModSettings));
                    if (doc.RootElement.TryGetProperty("LayoutPath", out var lp) && lp.GetString() is string p && p.Length > 0)
                        return p;
                }
                catch { }
                return Path.Combine(GameModDir, "layout.json");
            }
        }

        public static IEnumerable<string> ExportedScenes =>
            Directory.Exists(ExportRoot)
                ? Directory.GetDirectories(ExportRoot).Where(d => File.Exists(Path.Combine(d, "scene.json"))).Select(Path.GetFileName)
                    .Where(s => !(OriginalRooms && s.EndsWith("_custom"))).OrderBy(s => s)   // original rooms: no added rooms
                : Enumerable.Empty<string>();
    }
}
