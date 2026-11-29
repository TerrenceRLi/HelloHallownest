# HelloHallownest: handoff for other agents

You are picking up a Hollow Knight modding project, plus a room editor app, from another agent (Claude).
Read this whole file before doing anything. **When you finish a piece of work, add an entry to the
"Work log" at the bottom.** That's how the next agent, and Claude later, learns what you did.

## 1. What's here

- Repo: `C:\Users\ma\source\repos\HelloHallownest`
  - In WSL it's `/mnt/c/Users/ma/source/repos/HelloHallownest`.
  - It is local git only.
- Game: Hollow Knight **1.5.78** (Steam beta branch `1.5.78.11833`), Modding API v77, installed via Lumafly.
  - Do not switch the Steam branch: the default 1.5.12620 build crashes with this API.
- Agent skill with all the know-how: `skill/hollow-knight-modding/SKILL.md` and its `references/`.
  Read it, especially `references/dev-loop.md`.
  - Codex and Antigravity read synced copies in the game folder (`.codex/skills/`, `.agents/skills/`).
  - Only edit the repo copy, then run `tools/sync-skill.sh`.
- `README.md` documents every feature, the dev bridge commands and the editor.

### Mod features (C#, net472)
| File | What it does |
|---|---|
| `HiddenCave.cs`, `CaveCamera.cs` | King's Pass: breakable wall → hidden cave with a chest |
| `SecretTunnel.cs` | King's Pass: hidden dark tunnel to the Fury chest room (two hidden breakable walls, shades, Deepnest darkness, drips) |
| `TownTunnel.cs` | Dirtmouth: the user's carved tunnel at the bottom left. Real breakable plank from King's Pass's "Break Floor 1", placed where the user's copied pieces are. Shade covers the tunnel unless the Knight is inside |
| `EditorEdits.cs` | Applies `editor-edits.json` (made by the editor app): move/delete/clone (also from other rooms)/hitbox/split/carve/gate ops |
| `Layout.cs` + `layout.json` | Older data-driven edits; `Layout.Apply` also applies the editor edits |
| `DevBridge.cs`, `DevCommands.cs`, `DevExport.cs`, `DevPhotoTour.cs`, `DevSafety.cs` | Dev tools: commands from files, screenshots, room export for the editor, no saving during dev sessions |

### Room editor app (WPF, .NET 9): `editor/HallownestEditor/`
- Published exe: `editor/dist/HallownestEditor.exe`.
- Reads exported rooms from `%USERPROFILE%\AppData\LocalLow\Team Cherry\Hollow Knight\HelloHallownest_export\<Scene>\`.
- Writes `editor-edits.json` at the repo root; the mod applies it.
- Self-checks with no window:
  - `HallownestEditor.exe --selftest Tutorial_01 OUT.txt` (all lines must say OK)
  - `--snapshot SCENE OUT.png [--hitboxes --neighbors --view CX CY ZOOM --size W H]`
- Exported so far:
  - Tutorial_01 (King's Pass, exported "fresh", i.e. as in a new game)
  - Town (Dirtmouth)
  - 40 Crossroads rooms

## 2. Rules (the user set these; don't break them)

1. **Never push, and never create a git remote.** Commit locally only. Don't commit `editor-edits.json`:
   it's the user's own work, stage with `git add -A -- . ':!editor-edits.json'`. End commit messages
   with your own attribution line.
2. **Never modify the user's `editor-edits.json`, and never use it for tests.** For tests, use the bridge
   command `editortest FILE`, which applies another file, then `editortest off`.
3. **Never leave the game running idle.** Start it, do the work, and stop it in the same command
   (`tools/hk-start.sh … ; tools/hk.sh … ; tools/hk-stop.sh`). Twice the user found it "frozen" and had to quit it.
4. **Never touch the save files** (`user1.dat` etc.). Dev sessions turn saving off (DevSafety). The
   "export fresh" mode only changes in-memory state. You can check the save's sha256 is unchanged.
5. **Check your visual work yourself**: run the game, take screenshots (`tools/hk.sh "shot NAME"`,
   `tools/photo-tour.sh`, `tools/hk-survey.sh`), look at them, and iterate. Report to the user only when it's done.
6. **Check Lumafly's mod catalog first** (`%APPDATA%\HKModInstaller\Modlinks.xml`) and install useful
   mods without asking: `Lumafly.exe "scarab://download/<Mod>"`, Lumafly is on the user's Desktop.
7. **Before publishing the editor exe**, make sure it isn't open (`tasklist.exe /FI "IMAGENAME eq HallownestEditor.exe"`).
   If it is open, ask the user to close it.
8. Edit `HelloHallownest.GlobalSettings.json` only while the game is closed (the hk-* scripts handle it).
9. The user's ~75 other mods sit in `Mods\Disabled\` on purpose. Leave them there.

## 3. How to work

```bash
cd /mnt/c/Users/ma/source/repos/HelloHallownest
# build the mod (Windows dotnet; there's no dotnet in WSL). The build copies the DLL into the game's Mods folder
"/mnt/c/Program Files/dotnet/dotnet.exe" build -nologo
# start the game with the dev bridge, run commands, stop it (all in one go)
HITBOXES=0 tools/hk-start.sh; tools/hk.sh "goto Town left2"; tools/hk.sh "shot test1"; tools/hk-stop.sh
#   screenshots: %LOCALAPPDATA%Low\Team Cherry\Hollow Knight\HelloHallownest_bridge\*.png
#   log:         ...\Hollow Knight\ModLog.txt
#   commands:    tools/hk.sh help   (tp X Y, state, inspect PATH, box X0 Y0 X1 Y1, look X Y ZOOM,
#                tunnel break left|right, townplank break|state, export [fresh], editortest FILE, ...)
# editor: build, check, publish
cd editor/HallownestEditor
"/mnt/c/Program Files/dotnet/dotnet.exe" build -nologo -c Release
./bin/Release/net9.0-windows/HallownestEditor.exe --selftest Tutorial_01 "$(wslpath -w ../snap)\\selftest.txt"
"/mnt/c/Program Files/dotnet/dotnet.exe" publish -nologo -c Release -r win-x64 --self-contained false -p:PublishSingleFile=true -o ../dist
# export a whole area for the editor (game runs unattended for a while; FRESH=1 = as in a new game)
tools/export-area.sh PREFIX START_SCENE GATE
```

Pitfalls that cost time before (more in the skill's references):
- **Camera:** it's a perspective camera. Overlays go at z≈0, or they drift with parallax.
  - Over everything: a `Sprites/Default` material with renderQueue 5000.
  - Behind the foreground: a normal material at a chosen z (TownTunnel uses z −2).
- **Preloaded objects** can come with children switched off. Activate the pieces you need
  (TownTunnel had to do this for the plank).
- **Stacked half-transparent black panels** show grid seams. Use one generated texture plus panels
  that abut it, not overlap it.
- **`SceneManager`:** the game has its own class by that name. Write `UnityEngine.SceneManagement.SceneManager` in full.

## 4. Where things stand (2026-11-29)

Latest commit: `c0bee73 Dirtmouth tunnel: breakable plank and shade`.

**Done and checked in game:**
- the King's Pass cave and secret tunnel;
- the editor's ops (including carve + gate King's Pass `right2` ↔ Dirtmouth `left2`);
- the Dirtmouth plank and shade.
  - The plank break was tested with the `townplank break` dev command, **not with a real nail hit**.

**Open items / ideas** (only work on these if the user asks for them):
- Check that the Dirtmouth plank breaks from real nail hits and down-slashes, and that it's reachable.
  Its hit area is the vanilla polygon, mostly under the plank.
- One of the user's decorations in the Dirtmouth shaft (a big blue rock at z −1.2) hides the Knight at
  the bottom. Reported to the user; it's their art, so don't change it unless asked.
- Copying objects from another room ("cross-room clone") hasn't been tested in game with a test edits file.
  - Preloads read only the user's file at startup.
- The world map in the editor overlaps some Crossroads rooms; the user can drag rooms (pins in
  `HelloHallownest_export\map-pins.json`).
- Exports are ~1 GB of images. Make export smaller (sprite-level dedupe) before exporting more areas.
- Only King's Pass was exported "fresh". The user said Dirtmouth and the Crossroads don't need it.

## 5. Work log (newest at the bottom; every agent adds an entry)

Use this format:

```
### YYYY-MM-DD: <agent name/model>
- Asked: <what the user asked, short quote>
- Did: <changes, files, commit hashes>
- Verified: <how: screenshots looked at, selftest results, in-game checks>; say what was NOT verified
- Left open / notes for the next agent: <...>
```

### 2026-11-29: Claude (Opus 5.5)
- Asked: rooms around a room on the map; reset King's Pass to new-game state; undo bug; breakable plank and shade for the Dirtmouth tunnel.
- Did: `360cb9f` nearby rooms in the editor; `e8d5ae5` `export fresh`; `995ec13` one undo history for all actions; `c0bee73` `TownTunnel.cs`.
- Verified: editor selftest 15/15 OK; screenshots of the Dirtmouth tunnel from outside, on the plank, after breaking, and inside; save file sha256 unchanged.
- Left open: see section 4.

### 2026-11-29: Codex (GPT-6)
- Asked: Publish the closed editor and update its screens.
- Did: Published the current Windows x64 Release build to `editor/dist` and refreshed the King's Pass, Dirtmouth, and Crossroads entrance previews in `editor/snap/publish-r84vA3/`. The Dirtmouth preview also refreshed the nearby-room image cache as needed.
- Verified: Windows reported the editor closed before publishing. The published executable rendered all three 1600×900 PNGs, which I opened and inspected.
- Left open / notes for the next agent: The build reported CS0162 in MapLayout.cs and CA2022 in ImageCache.cs. Verification covered the room preview workflow. The editor self-test and the game were outside this check.

### 2026-11-29: Codex (GPT-6)
- Asked: Fix the floating rocks above the Dirtmouth shaft, the large rocks inside the tunnel, and the mismatch between the game and the room editor.
- Did: Kept nested cross-room copies' world depth, rotation and scale in `EditorEdits.cs`. Copies receive their own persistent IDs and final transform before activation. Added guarded art hides for the affected Dirtmouth sprites in `layout.json`. Published the editor with a **Game perspective** checkbox, projected artwork selection, and picking that respects carved tiles and collider edges.
- Verified: Compared before and after screenshots above the shaft and inside the tunnel using a separate edits fixture. Checked nested, mirrored, duplicate-path and persistent copies in game. The test rock's depth changed from 0.85 to 6.92, matching the export. Confirmed that the targeted copy's renderer was disabled and that a mismatched clone timestamp left its renderer enabled. The editor passed 15 self-tests and snapshot checks for projected selection and layout-hidden art. Save and user edits checksums matched before and after.
- Left open: Game perspective previews the exported art at the measured camera distance of 38.1 units. Live lighting and animation are game-side. The plank was exercised through the dev command in the fixture. Screenshots are in `editor/snap/town-rock-check/`.

### 2026-11-29: Codex (GPT-6)
- Asked: Make it easier to rotate objects in the room editor with a direct manipulation control.
- Did: Added a yellow rotate handle for single and group selections, with live art and hitbox preview, a displayed angle, Shift snapping in 15° steps, Escape to cancel, and one undo step per drag. Single-object rotation keeps the object's position at full precision. Published the updated Windows editor in `editor/dist`.
- Verified: The published editor passed 23 self-tests with a separate edits fixture. Inspected the rotation screenshot in `editor/snap/rotation-check/`. Applied the same 270° transform to a mirrored-parent collider in an isolated in-game check and confirmed all four vertices rotated clockwise around the editor's pivot. Save and user edits checksums matched before and after.
- Left open / notes: The editor still reports the existing MapLayout.cs CS0162 and ImageCache.cs CA2022 build warnings.

### 2026-11-29: Codex (GPT-6)
- Asked: Set the bottom-left Dirtmouth tunnel to darkness level 1.
- Did: Used the tunnel's existing entrance detection to apply level 1 through the game's vignette. Restored the previous lighting when the Knight leaves the tunnel within Dirtmouth. Built and installed the mod.
- Verified: Used a separate edits fixture. The game reported level 1 in both legs of the tunnel and when arriving through its King's Pass gate, and level 0 on the surface and after leaving for King's Pass. Inspected before and after screenshots and confirmed the save and user edits checksums matched.
- Left open / notes: The visual checks used the existing save without the Lumafly Lantern. The after screenshot is in `editor/snap/town-darkness-check/dirtmouth-level-1.png`.

### 2026-11-29: Codex (GPT-6)
- Asked: Hide the area left of the King's Pass transition while the Knight is in the Dirtmouth tunnel and raise the shade over the tunnel entrance.
- Did: Constrained the viewport to the live left2 gate's tunnel-side edge and the tunnel floor, as shown by the shaded areas in the sketch. The clamp uses the current camera projection. Raised the shade's upper edge by about 0.4 units. Built and installed the mod.
- Verified: In a separate edits fixture, the viewport started at x 9.25 and y 1 in the tunnel at zoom 0.8, 1 and 1.25 and when arriving from King's Pass. The Knight stayed visible near the exit at the tighter zoom. Surface framing returned on leaving. The shade's top moved from y 9.55 to y 9.92, and the surface screenshot showed the broken entrance stayed covered. Save and user edits checksums matched.
- Left open / notes: Screenshots are in `editor/snap/town-camera-check/`.
