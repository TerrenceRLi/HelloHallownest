using System;
using System.Collections.Generic;
using Modding;

namespace HelloHallownest
{
    // Builds the "Hello Hallownest" page in Options > Mods.
    // Each entry is a row with left/right arrows that cycles through `Values`.
    // Loader: returns the index to show. Saver: called with the index the player picked.
    // The API saves GlobalSettings to disk automatically when the menu closes / game quits.
    internal static class ModMenu
    {
        private static readonly string[] OffOn = { "Off", "On" };

        private static readonly float[] Durations = { 1f, 2f, 3f, 5f, 8f };
        private static readonly string[] DurationNames = { "1s", "2s", "3s", "5s", "8s" };

        private static readonly int[] FontSizes = { 36, 48, 64 };
        private static readonly string[] FontSizeNames = { "Small", "Medium", "Large" };

        private static readonly int[] Slots = { 0, 1, 2, 3, 4 };
        private static readonly string[] SlotNames = { "Off", "1", "2", "3", "4" };

        private static readonly float[] SoulMultipliers = { 1f, 1.5f, 2f, 3f };
        private static readonly string[] SoulNames = { "Normal", "1.5x", "2x", "3x" };

        public static List<IMenuMod.MenuEntry> Build(IMenuMod.MenuEntry? toggleButtonEntry, GlobalSettings gs, Action onChanged)
        {
            var entries = new List<IMenuMod.MenuEntry>();

            // The API's built-in on/off button for ITogglableMod (calls Initialize/Unload).
            if (toggleButtonEntry is IMenuMod.MenuEntry toggle)
                entries.Add(toggle);

            entries.Add(Bool("Room message", "Show a message on screen when entering a room",
                () => gs.ShowRoomMessage, v => gs.ShowRoomMessage = v, onChanged));

            entries.Add(Bool("Show room name", "Show the room's internal name under the message",
                () => gs.ShowRoomName, v => gs.ShowRoomName = v, onChanged));

            entries.Add(Choice("Message duration", "How long the message stays fully visible",
                DurationNames, Durations, 2, () => gs.MessageSeconds, v => gs.MessageSeconds = v, onChanged));

            entries.Add(Choice("Text size", "Size of the on-screen message",
                FontSizeNames, FontSizes, 1, () => gs.FontSize, v => gs.FontSize = v, onChanged));

            entries.Add(Bool("Swing counter", "Show a live nail swing count in the top-right corner",
                () => gs.ShowSwingCounter, v => gs.ShowSwingCounter = v, onChanged));

            entries.Add(Bool("King's Pass Vengefly", "Spawn an extra Vengefly next to you when entering King's Pass",
                () => gs.SpawnVengefly, v => gs.SpawnVengefly = v, onChanged));

            entries.Add(Bool("King's Pass platforms", "Add floating platforms near the start of King's Pass (next time you enter)",
                () => gs.AddPlatforms, v => gs.AddPlatforms = v, onChanged));

            entries.Add(Bool("Secret room door", "Door on the big King's Pass platform leading to an empty room (needs platforms on)",
                () => gs.AddSecretRoom, v => gs.AddSecretRoom = v, onChanged));

            entries.Add(Bool("Hidden cave", "Breakable wall left of the geo rock hiding a cave with a 100-geo chest (next time you enter)",
                () => gs.AddHiddenCave, v => gs.AddHiddenCave = v, onChanged));

            entries.Add(Bool("Secret tunnel", "Hidden breakable walls and a dark tunnel from the high platform room to the Fury chest (next time you enter)",
                () => gs.AddSecretTunnel, v => gs.AddSecretTunnel = v, onChanged));

            entries.Add(Bool("Reset secret walls each visit", "Testing: the cave and tunnel walls are unbroken and the cave chest closed again every time you enter",
                () => gs.ResetHiddenCave, v => gs.ResetHiddenCave = v, onChanged));

            entries.Add(Bool("Dev: photo tour", "On entering King's Pass, auto-tour the hidden cave and save screenshots (takes control for ~20s)",
                () => gs.PhotoTour, v => gs.PhotoTour = v, onChanged));

            entries.Add(Choice("Dev: auto-load save", "At the main menu, load this save slot by itself (once per game launch)",
                SlotNames, Slots, 0, () => gs.AutoLoadSlot, v => gs.AutoLoadSlot = v, onChanged));

            entries.Add(Bool("Dev: quit after tour", "Quit the game (without saving) when the photo tour finishes",
                () => gs.QuitAfterTour, v => gs.QuitAfterTour = v, onChanged));

            entries.Add(Choice("Soul per hit", "Multiplies soul gained from nail hits (stacks with Soul Catcher/Eater)",
                SoulNames, SoulMultipliers, 2, () => gs.SoulMultiplier, v => gs.SoulMultiplier = v, onChanged));

            entries.Add(Bool("Log combat", "Write nail swings and soul gains to ModLog.txt",
                () => gs.LogSwings, v => gs.LogSwings = v, onChanged));

            return entries;
        }

        private static IMenuMod.MenuEntry Bool(string name, string desc, Func<bool> get, Action<bool> set, Action onChanged) =>
            new IMenuMod.MenuEntry(name, OffOn, desc,
                saver: i => { set(i == 1); onChanged(); },
                loader: () => get() ? 1 : 0);

        // A row that maps each label to a stored value. If the saved value isn't in the list
        // (e.g. hand-edited JSON), the row shows `defaultIndex`.
        private static IMenuMod.MenuEntry Choice<T>(string name, string desc, string[] labels, T[] values, int defaultIndex,
                                                   Func<T> get, Action<T> set, Action onChanged)
        {
            return new IMenuMod.MenuEntry(name, labels, desc,
                saver: i => { set(values[i]); onChanged(); },
                loader: () =>
                {
                    int i = Array.IndexOf(values, get());
                    return i >= 0 ? i : defaultIndex;
                });
        }
    }
}
