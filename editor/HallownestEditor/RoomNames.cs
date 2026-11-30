using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace HallownestEditor
{
    // Every room a transition can lead to: the game's own scenes (listed in its globalgamemanagers file, which
    // holds the build's scene paths "Assets/Scenes/.../NAME.unity") plus the user's new rooms.
    public static class RoomNames
    {
        private static List<string> gameRooms;
        public static string GameData => Path.GetFullPath(Path.Combine(Paths.GameModDir, "..", "..", ".."));   // ...\hollow_knight_Data

        public static IReadOnlyList<string> GameRooms
        {
            get
            {
                if (gameRooms != null) return gameRooms;
                try
                {
                    var text = Encoding.ASCII.GetString(File.ReadAllBytes(Path.Combine(GameData, "globalgamemanagers")));
                    gameRooms = Regex.Matches(text, @"Assets/[A-Za-z0-9_/ \-]*?\.unity").Select(m => Path.GetFileNameWithoutExtension(m.Value))
                                     .Where(n => !n.StartsWith("Menu_") && n != "Pre_Menu_Intro" && n != "Quit_To_Menu").Distinct().OrderBy(n => n).ToList();
                }
                catch { gameRooms = new List<string>(); }
                if (gameRooms.Count == 0) gameRooms = Paths.ExportedScenes.Where(s => !Document.IsCustomRoom(s)).ToList();   // no game data: what was exported
                return gameRooms;
            }
        }

        public static List<string> All => GameRooms.Concat(Document.ReadEdits().customRooms.Keys).Distinct().OrderBy(n => n).ToList();

        // The exact room name for typed text (ignoring case and spaces), or null if there's no such room.
        public static string Resolve(string text)
        {
            text = (text ?? "").Trim();
            if (text.Length == 0) return null;
            var all = All;
            return all.FirstOrDefault(n => n == text) ?? all.FirstOrDefault(n => string.Equals(n, text, StringComparison.OrdinalIgnoreCase));
        }

        // Gate names known for a room (its export and its saved edits), or null if the room wasn't exported.
        public static List<string> Gates(string room)
        {
            var data = Neighbors.Load(room);
            var edits = Document.ReadEdits().rooms.GetValueOrDefault(room)?.edits;
            if (data == null && edits == null) return null;
            var names = data?.objects.Where(o => o.gate != null).Select(o => o.name).ToList() ?? new List<string>();
            if (edits != null) names.AddRange(edits.Where(o => o.op == "gate").Select(o => o.name));
            return names.Distinct().OrderBy(n => n).ToList();
        }

        // Suggestions for a wrong name: rooms that contain what was typed (or start like it).
        public static string Suggest(string text)
        {
            text = (text ?? "").Trim();
            var all = All;
            var close = all.Where(n => n.IndexOf(text, StringComparison.OrdinalIgnoreCase) >= 0).Take(6).ToList();
            if (close.Count == 0 && text.Length > 3) close = all.Where(n => n.StartsWith(text.Substring(0, 4), StringComparison.OrdinalIgnoreCase)).Take(6).ToList();
            return close.Count > 0 ? "Did you mean: " + string.Join(", ", close) + "?" : "Pick a room from the list.";
        }
    }
}
