# Hello Hallownest

Minimal Hollow Knight mod (Modding API v77, game 1.5.78).

- Logs "Hello Hallownest!" when it loads
- Logs every nail swing and every scene change
- Shows "Hello Hallownest!" + the room name on screen for 3 seconds whenever you enter a room (`ScreenMessage.cs`)
- Multiplies soul gained per nail hit (`OnSoulGain`, default 2x)
- Live "Swings: N" counter in the top-right corner, resets on save load (`SwingCounter.cs`)
- Spawns an extra Vengefly next to the Knight on entering King's Pass, via preloading (`VengeflySpawner.cs`)
- Adds 2 small floating platforms and a big one near the start of King's Pass (`PlatformPlacer.cs`)
- A door on the big platform leads to an empty copy of Sly's room; its exit leads back to the door (`SecretRoom.cs`)
- Hidden cave: a breakable wall left of the geo rock opens a tunnel to a cave beyond the room's edge with a 100-geo chest; the camera follows you in and the cave is shaded when you leave (`HiddenCave.cs`, `CaveCamera.cs`)
- Press P to show the Knight's position
- `DevDump.cs`: developer scene scanner (off by default)
- `DevPhotoTour.cs`: "Dev: photo tour" menu option - on entering King's Pass, auto-tours the hidden cave and saves screenshots + tour.txt to `%USERPROFILE%\AppData\LocalLow\Team Cherry\Hollow Knight\HelloHallownest_tour\`
- Settings page under Options > Mods > Hello Hallownest (`ModMenu.cs`, `GlobalSettings.cs`)

## Settings

In-game: mod on/off, room message on/off, show room name, message duration (1-8s),
text size, swing counter on/off, King's Pass Vengefly on/off, King's Pass platforms on/off, secret room door on/off, hidden cave on/off, soul per hit (Normal/1.5x/2x/3x, default 2x), log combat. Saved to
`%USERPROFILE%\AppData\LocalLow\Team Cherry\Hollow Knight\HelloHallownest.GlobalSettings.json`.
To change the message text, edit `MessageText` in that file while the game is closed.

## Build & test

    dotnet build

The build copies `HelloHallownest.dll`/`.pdb` into
`Hollow Knight\hollow_knight_Data\Managed\Mods\HelloHallownest\`.
Close the game before building. Then launch the game and check
`%USERPROFILE%\AppData\LocalLow\Team Cherry\Hollow Knight\ModLog.txt`.
