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
        public string MessageText = "Hello Hallownest!";
    }
}
