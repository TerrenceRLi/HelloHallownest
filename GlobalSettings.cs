namespace HelloHallownest
{
    // Saved by the Modding API as JSON in:
    //   %USERPROFILE%\AppData\LocalLow\Team Cherry\Hollow Knight\HelloHallownest.GlobalSettings.json
    // Edit that file (with the game closed) to change MessageText, which the in-game menu can't edit.
    public class GlobalSettings
    {
        public bool ShowRoomMessage = true;
        public bool ShowRoomName = true;
        public float MessageSeconds = 3f;
        public int FontSize = 48;
        public bool LogSwings = true;          // menu label: "Log combat" (swings + soul gains)
        public float SoulMultiplier = 2f;      // 1 = vanilla
        public bool ShowSwingCounter = true;
        public bool SpawnVengefly = true;      // extra Vengefly at the start of King's Pass
        public bool AddPlatforms = true;       // extra floating platforms in King's Pass (applies on next room entry)
        public bool AddSecretRoom = true;      // door on the big platform -> empty Sly's room (needs AddPlatforms)
        public bool AddHiddenCave = true;      // breakable wall left of the geo rock -> cave with a 100-geo chest
        public bool AddSecretTunnel = true;    // hidden tunnel from the high platform room to the Fury chest room
        public bool ResetHiddenCave = false;   // testing: wall unbroken + chest closed again on every visit
        public bool PhotoTour = false;         // dev: scripted screenshot tour of the hidden cave on entering King's Pass
        public int AutoLoadSlot = 0;           // dev: 1-4 = load this save slot automatically at the main menu (0 = off)
        public bool QuitAfterTour = false;     // dev: quit the game (without saving) when the photo tour finishes
        public bool DevBridge = false;         // dev: accept commands from tools (HelloHallownest_bridge folder) + hot-reload layout
        public string LayoutPath = "";         // layout.json to use ("" = the one next to the mod DLL)
        public string MessageText = "Hello Hallownest!";
    }
}
