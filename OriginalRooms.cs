using System.IO;

namespace HelloHallownest
{
    // The user's "original rooms" switch (2026-12-07): when `original-rooms.flag` exists next to layout.json, every
    // room loads exactly as in the original game. No layout.json or editor edits, no reskin, no added rooms, platforms,
    // hidden cave, secret tunnel, Dirtmouth tunnel or extra Vengefly. The editor's "Original rooms" toggle writes or
    // deletes the file. Checked on every room change (cheap: one File.Exists).
    public static class OriginalRooms
    {
        public static string FlagPath => Path.Combine(Path.GetDirectoryName(Layout.FilePath) ?? ".", "original-rooms.flag");
        public static bool On
        {
            get { try { return File.Exists(FlagPath); } catch { return false; } }
        }
    }
}
