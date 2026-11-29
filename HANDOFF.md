# HelloHallownest: handoff for other agents

This is the handoff for the HelloHallownest mod and its Windows room editor.
Read this whole file before doing anything. **When you finish a piece of work, add an entry to the
"Work log" at the bottom.** That's how the next agent, and Claude later, learns what you did.

## 1. What's here

- Repo: `C:\Users\ma\source\repos\HelloHallownest`
  - In WSL it's `/mnt/c/Users/ma/source/repos/HelloHallownest`.
  - It is local git only.
- Last test build was Hollow Knight **1.5.78.11833** with Modding API v77, installed via Lumafly.
  The Steam manifest reported build ID `20231655` and beta branch `1.5.78.11833`. ModLog confirmed
  `1.5.78.11833-77`. The user flagged this as an older version after the last test.
  Verify the build the user intends to use before further gameplay verification. Keep Steam on its
  current branch unless the user asks to switch. Build `1.5.12620` previously crashed with API v77.
- Agent skill with all the know-how: `skill/hollow-knight-modding/SKILL.md` and its `references/`.
  Read it, especially `references/dev-loop.md`.
  - Codex and Antigravity read synced copies in the game folder (`.codex/skills/`, `.agents/skills/`).
  - Only edit the repo copy, then run `tools/sync-skill.sh`.
- `README.md` documents every feature, the dev bridge commands and the editor.

### Mod features (C#, net472)
| File | What it does |
|---|---|
| `HiddenCave.cs`, `CaveCamera.cs` | King's Pass breakable wall and cave chest, plus the camera hook shared with Dirtmouth |
| `SecretTunnel.cs` | King's Pass: hidden dark tunnel to the Fury chest room (two hidden breakable walls, shades, Deepnest darkness, drips) |
| `TownTunnel.cs` | Bottom-left Dirtmouth tunnel. The King's Pass breakable plank covers the opening. The shade conceals it from the surface. Inside, darkness is level 1 and the camera stops at the live `left2` gate and the tunnel floor |
| `EditorEdits.cs` | Applies `editor-edits.json` (made by the editor app): move/delete/clone (also from other rooms)/hitbox/split/carve/gate ops |
| `Layout.cs` + `layout.json` | Applies layout and editor edits. `hideAfterEdits` hides specific Dirtmouth rocks by original clone identity or, for a native rock, by a point in the shaft carve |
| `DevBridge.cs`, `DevCommands.cs`, `DevExport.cs`, `DevPhotoTour.cs`, `DevSafety.cs` | Dev tools: commands from files, screenshots, room export for the editor, no saving during dev sessions |

### Room editor app (WPF, .NET 9): `editor/HallownestEditor/`
- Published exe: `editor/dist/HallownestEditor.exe`.
- Reads exported rooms from `%USERPROFILE%\AppData\LocalLow\Team Cherry\Hollow Knight\HelloHallownest_export\<Scene>\`.
- Writes `editor-edits.json` at the repo root; the mod applies it.
- Self-checks with no window:
  - `HallownestEditor.exe --selftest Tutorial_01 OUT.txt` (23 OK checks on the current build)
  - `--snapshot SCENE OUT.png [--hitboxes --neighbors --perspective --view CX CY ZOOM --size W H]`
- Exported so far:
  - Tutorial_01 (King's Pass, exported "fresh", i.e. as in a new game)
  - Town (Dirtmouth)
  - 40 Crossroads rooms

## 2. Rules (the user set these; don't break them)

1. **Never push, and never create a git remote.** Commit locally only. Don't commit `editor-edits.json`:
   it's the user's own work, stage with `git add -A -- . ':!editor-edits.json'`. End commit messages
   with your own attribution line.
2. **Never modify the user's `editor-edits.json` or use it for tests.** Use a separate fixture. For
   cross-room clones, point GlobalSettings `LayoutPath` to the fixture's `layout.json` before startup.
   The sibling fixture `editor-edits.json` supplies preloads. The bridge's `editortest FILE` can apply a
   test file mid-session when its sources are already loaded. Restore settings after quitting.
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
# For tests, start with the isolated LayoutPath described below.
# In the same script, run the dev bridge commands and stop the game in an EXIT trap.
#   screenshots: %LOCALAPPDATA%Low\Team Cherry\Hollow Knight\HelloHallownest_bridge\*.png
#   log:         ...\Hollow Knight\ModLog.txt
#   commands:    tools/hk.sh help   (tp X Y, state, inspect PATH, box X0 Y0 X1 Y1, look X Y ZOOM,
#                tunnel break left|right, townplank break|state, export [fresh], editortest FILE, ...)
# editor: build, check with the isolated LayoutPath, publish
cd editor/HallownestEditor
"/mnt/c/Program Files/dotnet/dotnet.exe" build -nologo -c Release
./bin/Release/net9.0-windows/HallownestEditor.exe --selftest Tutorial_01 "$(wslpath -w ../snap)\\selftest.txt"
"/mnt/c/Program Files/dotnet/dotnet.exe" publish -nologo -c Release -r win-x64 --self-contained false -p:PublishSingleFile=true -o ../dist
# export a whole area for the editor (game runs unattended for a while; FRESH=1 = as in a new game)
tools/export-area.sh PREFIX START_SCENE GATE
```

For an isolated game test, use `editor/snap/town-camera-check/` as a starting fixture. Point
`LayoutPath` at its Windows `layout.json` while Hollow Knight is closed. `tools/hk-start.sh` normally
sets `LayoutPath` to the main repo, so use the launch and cleanup pattern from that script with the
fixture path. `/tmp/hh-town-camera-check.sh` is the last launcher if it still exists. It enables
DevSafety, checks save and edits hashes, and stops the game in an EXIT trap. The editor resolves its
edits file from the same setting, so isolate it for editor self-tests too.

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

Latest implementation commit is `4eb7754`. The DLL is installed in the Steam game's
`hollow_knight_Data\Managed\Mods\HelloHallownest\` folder. Hollow Knight was closed at handoff.

- **Dirtmouth tunnel.** `c22d873` applied darkness level 1, with normal light restored on exit.
  `4eb7754` constrains the camera inside to the tunnel side of `left2` and to the floor. It uses
  the live viewport projection and the gate collider after GateSnap. The shade's top was raised
  by about 0.4 units. The camera stopped at x 9.25 and floor y 1 in the fixture at 0.8×, 1× and
  1.25× zoom and on arrival from King's Pass. See `editor/snap/town-camera-check/`.
- **Room editor.** `2b463a6` is the published editor build in `editor/dist`. Select one or more
  objects and drag the yellow ↻ to rotate. Shift snaps the drag by 15° and Escape cancels.
  `8b9c95e` fixed cross-room clone depth, rotation and scale and added **Game perspective**.
  **Transform → Z (depth)** moves scenery between depth layers. The Unity collision layer is
  displayed read-only. The editor self-test passed 23 checks with a separate fixture.
- **Verification scope.** The last run used the Steam beta build above and an independent
  Dirtmouth fixture. The user is still editing their real `editor-edits.json`. Screenshots from
  the fixture show its geometry and art. The current user layout and any other intended game build
  still need verification. The save and user edits hashes matched before and after the tests.

**Open items**

- Confirm which game build the user meant when they flagged the older test build. Verify API and
  dependency compatibility for the intended build before using it for tests.
- Plank, tested with real nail swings (`attack up|down|side [X Y]`): up-slashes from inside the shaft
  break it on the 3rd hit. Down-slashes from Dirtmouth above never break it, because the original
  floor only takes hits while the Knight is in its "Hero Range" box under the plank. It's a one-way
  shortcut, as in King's Pass. Making it breakable from above would mean changing that FSM check;
  only do it if the user asks.
- Some Crossroads rooms overlap on the editor map. The user can drag rooms to set map pins.
  Existing exports occupy about 1 GB. King's Pass is the only room exported in fresh mode.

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


### 2026-11-29: Codex (GPT-6)
- Asked: Update the handoff after the user flagged the older game build used in testing.
- Did: Updated the project state, published editor build, and isolated testing instructions in this file.
- Verified: Steam manifest build ID `20231655`, beta `1.5.78.11833`, and ModLog API `1.5.78.11833-77`. Windows reported the game closed.
- Left open: Confirm the user's intended build and verify the tunnel on it using a separate fixture. The last screenshots used the older beta and the fixture in section 4.

### 2026-11-29: Claude (Opus 5.5)
- Asked: "test the tunnel with my current layout in game" (the user's real `editor-edits.json`, read only).
- Did: added the dev command `attack side|up|down [X Y]` (a real nail swing via `HeroController.Attack`; with X Y it teleports and swings in the same frame, because bridge latency means the Knight has always landed before a separate swing).
- Verified with the user's layout: edits and save sha256 unchanged.
  - Screenshots: arriving from King's Pass, mid-tunnel, the shaft, the surface with the plank intact and broken.
  - Up-slash from inside breaks the plank (3rd hit). The Knight falls through into the tunnel. The `left2` exit leads to King's Pass.
  - Down-slash from above: 9 tries, never breaks (vanilla Hero Range check, see section 4).
- Left open: whether the user wants the plank breakable from above too. The user's layout now carves the tunnel further left (x 6..9, past the `left2` gate). The camera hides that part, as the user asked Codex to.

### 2026-11-29: Claude (Opus 5.5)
- Asked: make the breakable walls (single/double-sided), camera and shade editable in the editor.
- Did: new ops `shade` / `camera` / `breakable` (mod: `EditorFeatures.cs`, built at the end of `EditorEdits.Apply`; editor: toolbar tools, an edit dialog opened by double-clicking an outline, label or change-log entry, `Document.ReplaceOp` as one undo step). Added "Built-in tunnel → editable" for Dirtmouth: TownTunnel's shade and darkness step aside when the room has shade items, and its camera clamp when it has camera items; the plank stays in TownTunnel. Editor `--edits FILE` for tests. Dev commands `features`, `attack left|right`.
- Verified with the fixture `editor/snap/features-test/editor-edits.json` (the user's file + converted tunnel + 2 walls) via `editortest ... keep`: shade opens on arrival; camera limit holds the view's left edge at 9.0; the double-sided wall shows its cracked face from both sides and breaks from the right; the secret wall (group "tunnel") is seen inside and breaks. Editor snapshot checked. Selftest 22 OK, 1 WRONG (`maproom`): the user pinned King's Pass on the map, so it no longer follows Town - the test's assumption, not a regression. User edits and save sha256 unchanged.
- Not verified: the secret wall's art being hidden from outside (the shade covers it anyway); a `breakable` of kind floor; resizing items by dragging (the dialog has number fields instead).
- Left open: the King's Pass cave and secret tunnel walls/shades are still code (custom art), not editor items.

### 2026-11-29: Claude (Opus 5.5)
- Asked: convert the King's Pass cave and secret tunnel too. The user chose "walls + settings": their art, terrain cut and chest stay built in.
- Did: the "Built-ins → editable" button in King's Pass adds breakables `cave-wall` / `tunnel-left` / `tunnel-right` (EditorFeatures keeps their old save ids, so broken walls stay broken). It also adds shade and camera items in the groups `hidden cave` / `secret tunnel`: EditorFeatures doesn't draw these, HiddenCave/SecretTunnel read them (rectangle = where it opens, `outside` = dark outside while inside, `level`, camera `follow`; the camera rectangle's left edge = the cave view's left limit). The generic camera items also got `follow`.
- Verified: same steps in game with the user's file (A), the converted fixture `editor/snap/kp-builtins/editor-edits.json` (B), and changed settings (C).
  - A and B: identical states and camera positions; the screenshots match apart from particles.
  - B: the tunnel wall stays invisible from outside.
  - C: cave camera no longer follows (14.6 instead of 2.1); the tunnel shows the room around it at darkness 1, with square rock-cut edges visible as expected (noted in the dialog).
  - Editor selftest 22 OK plus the known `maproom` pin case. User edits and save sha256 unchanged.
- Left open: moving a tunnel wall far from the tunnel won't move the tunnel's terrain cut or art (those stay built in).

