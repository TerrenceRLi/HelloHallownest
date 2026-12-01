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


- **Shades, camera limits, breakables from the editor** (`EditorFeatures.cs`, ops `shade` / `camera` /
  `breakable` in `editor-edits.json`; editor tool panel **Shade**, **Darkness**, **Camera limit**, **Breakable**; a `darkness` area sets the lantern darkness (−1..2) while the Knight is inside; camera limits can lock either axis and glide in/out; double-click
  an outline or its label to edit or delete). Shade rectangles with the same name are one shade (soft edge,
  separate top edge, depth z, darkness level inside). A camera limit keeps the view inside its rectangle while the
  Knight is in it (or its shade is open). Breakable = the game's wall (facing, single/double-sided art, optionally
  only visible while a shade is open) or King's Pass's floor (breaks from below). In Dirtmouth, **Built-in tunnel →
  editable** turns the built-in shade/darkness/camera into these items; once a room has shade (camera) items, the
  built-in ones step aside. In King's Pass the same button turns the hidden cave's and secret tunnel's three walls into
  breakable items (ids `cave-wall`, `tunnel-left`, `tunnel-right`, keeping their save ids) and their shade/camera settings into
  items in the groups `hidden cave` / `secret tunnel` (rectangle = where it opens, dark outside on/off, darkness level, camera
  follow on/off, camera left edge); their art stays built in. Dev: `features`, `attack left|right|up|down [X Y]`. Editor tests: `--edits FILE`.
- **Real new rooms (Unity scenes).** In the editor, **Room ▾ → Build as real room (Unity)** (new rooms only; close
  the game first):
  - The editor saves the room and collects its rock plus the art of copies that are pictures only (no hitboxes,
    scripts or animation).
  - It runs Unity 2020.3.48f1 in the background (`RealRoomBuilder.cs` → `RoomBuilder.Build`, about 10 s once the
    project exists), rewrites the bundle for the game (`BundleDowngrade`, the C# twin of `tools/bundle-downgrade.py`)
    and installs `Mods/HelloHallownest/Rooms/NAME.room`.
  - It then sets `customRooms[NAME].bundle = true` and `baked = [clone ids]`. The mod skips building those copies
    (and their edits) in the real room. Other copies (with hitboxes etc.) and all items are still built by the mod.
  - Packed sprites are named `art|LAYER|ORDER`; the mod sets the sorting layer and order and the game's
    Sprites/Default material.
  - Pictures are stored uncompressed (the game's Unity reads them as-is): expect a few MB per room.
  - The room is used only while `bundle` is true. With a host set, a missing file falls back to the host room.
- **Real new rooms: the details.**
  - **Build:** `tools/build-room.sh NAME [EDITS]` builds `customRooms[NAME]` with `"bundle": true` (its size and
    `solid` ops) in Unity 2020.3.48f1 in the background (`unity/HHRooms`, `RoomBuilder.Build`).
    `tools/bundle-downgrade.py` then rewrites the bundle so the game's Unity 2020.2.2 can read it: format 6,
    uncompressed. The result is copied to `Mods/HelloHallownest/Rooms/NAME.room`. Close the game first.
  - **In the game:** the mod loads `Rooms/*.room` at startup.
    - Transitions to NAME load the real scene.
    - On entry the mod adds a copied `_SceneManager`, the game's sprite material and the room's size. Its
      transitions come from the room's `gate` ops, copied from Crossroads_01's plain `top2`.
    - If the bundle is missing, the Knight is sent back through the transition he took.
  - **Why 2020.3 and not 2020.2.2:** 2020.2.2 can't be licensed any more. Its licensing helper is too old for
    current licences, and newer helpers fail its signature check (`tools/unity-licensing.sh` documents this).
- **New rooms** (`CustomRooms.cs`; editor **Room ▾ → New room…**).
  - **How it works:** the game can only load its own scenes, so a new room borrows a *host* room.
    - A transition to the new room's name loads the host instead.
    - The mod switches off everything in the host (except its scene manager and tile-map object) and sets the room's
      own size (camera limits and black borders, via `RefreshTilemapInfo` and `CameraController.SceneInit`).
    - It then applies the edits stored under the new room's name.
  - **Data:** `editor-edits.json` gets `"customRooms": { NAME: { host, width, height } }`. The editor writes an empty
    `HelloHallownest_export/NAME/scene.json` so it can open the room.
  - **New ops:** `solid` (rock: a Terrain box hitbox plus Dirtmouth's `black_solid 413` sprite stretched over it; editor
    **Rock** tool, R) and `retarget` (an existing transition leads elsewhere; double-click a transition in the editor).
  - **"Between Dirtmouth's well and Crossroads_01":**
    - Town `bot1` → NEW:`top1`, and Crossroads_01 `top1`/`top2` → NEW:`bot1`.
    - The starting shaft is 6 wide, with ledges on both sides at y 1 (where the Knight hops out coming up) and
      zig-zag ledges every 4 units, leaving a 1-unit gap to drop through.
  - **Side effects of borrowing:** to the game it's the host room (its music, its map entry, and a shade from dying
    there appears in the host).
- **Dirtmouth tunnel** (`TownTunnel.cs`): the plank pieces copied from King's Pass's breakable floor
  (`_Scenery/Break Floor 1/...`) are replaced by the real breakable floor, lined up with them. A shade
  covers the room's carved tunnel unless the Knight is inside; decorations in front of the shade that
  sit mostly in the tunnel fade with it. Inside, the Knight uses darkness level 1, and the camera
  stops at the King's Pass exit and the tunnel floor.
  Dev: `townplank break|state`.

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

## Developer tools

- **`layout.json`**: data-driven room edits (`clone`, `hide`, `disable`, `move` per room), applied on
  room entry; reloaded live while the dev bridge is on. Format documented in `Layout.cs`.
- **Dev bridge** (`DevBridge.cs`, `DevCommands.cs`): with the `DevBridge` setting on, tools send text
  commands through `%USERPROFILE%\AppData\LocalLow\Team Cherry\Hollow Knight\HelloHallownest_bridge\`.
  From WSL:
  - `tools/hk-start.sh` – build, launch the game with the bridge on, auto-load save 1, wait for a room,
    turn on DebugMod invincibility + hitboxes (`HITBOXES=0` to skip). `LayoutPath` points at this repo's
    `layout.json`, so edits apply live.
  - `tools/hk.sh "cmd" ["cmd" ...]` – run commands, print results (`tools/hk.sh help`):
    `state`, `find X Y [R]`, `box X0 Y0 X1 Y1 [colliders|sprites]`, `inspect PATH`, `tp X Y`,
    `clone PATH X Y [scale] [flip]`, `move`, `hide`/`show`, `disable`/`enable`, `delete`, `order`, `z`,
    `layout reload`, `shot [NAME]`, `hitboxes 0|1|2`, `invincible on|off`, `debug DEBUGMOD_FUNCTION`,
    `pd FIELD [VALUE]`, `quit`. Paths are hierarchy paths; `@id` = a layout clone.
  - `tools/hk-stop.sh` – quit and restore the settings.
  - `tools/photo-tour.sh` – unattended photo tour of the hidden cave.
- **In-game commands** (`TerminalCommands.cs`, needs the ModTerminal mod): press **/** (DebugMod's
  "Toggle Terminal" bind) and type `hh <command>` - the same commands as the bridge, plus:
  `hh pos` (Knight's position), `here` instead of X Y (e.g. `hh clone _Scenery/rocks_FG_114 here`,
  `hh find here`), and `hh keep` to save the last clone/move into `layout.json` (the `LayoutPath`
  setting points at this repo's file, so in-game edits persist and are version-controlled).
- **Looking around**: `look X Y [ZOOM]`, `look off`, `hud on|off`, and
  `survey NAME X0 Y0 X1 Y1 [STEP] [ZOOM]` - the game tiles a grid of views into one contact sheet
  (`tools/hk-survey.sh`). The photo tour includes one of the hidden cave (`09_survey_cave.png`).
- **Dev safety** (`DevSafety.cs`): while the bridge or photo tour is on, the game never saves and the
  Knight takes no damage (an unattended session once let a Vengefly kill the Knight and the death was saved).

## Agent skill

`skill/hollow-knight-modding/` is an agent skill with what was learned building this mod (setup,
API patterns, recipes, rendering fixes, the dev loop). This repo holds the main version; after editing
it, run `tools/sync-skill.sh` to copy it into the game folder for Claude Code (`.claude/skills/`),
Codex (`.codex/skills/`) and Antigravity (`.agents/skills/`).

## Hallownest Room Editor (editor/)

A Windows app to view and edit rooms outside the game: `editor/dist/HallownestEditor.exe`.

- **Rooms come from the game:** with the dev bridge on, `tools/hk.sh "export"` (or the app's
  *Re-export from game* button) saves the current room to
  `%USERPROFILE%\AppData\LocalLow\Team Cherry\Hollow Knight\HelloHallownest_export\<Scene>\scene.json`
  plus one PNG per drawn object, captured with the game's own textures and shaders. `tools/hk.sh "goto
  Tutorial_01 right1"` travels to a room first. Exports capture the room without the editor's edits.
  `tools/hk.sh "export fresh"` exports the room as in a new game (broken planks/walls, opened chests and
  mined geo rocks are reset in memory only - the save file is never touched); `FRESH=1
  tools/export-area.sh ...` does that for a whole area.
- **View:** zoom with the wheel, pan with right/middle drag, depth layers (far background ... near
  foreground, tile-map rock) and tags (terrain, breakable, interactive, enemy, hazard, transition,
  camera, darkness, secret-mask, pickup, platform, modded, ...) can be hidden or locked; hitboxes and
  trigger zones as overlays. Turn on **Game perspective** to see how foreground and background art
  shifts as you pan. You can select artwork where it appears, and the grid and hitboxes stay on the
  gameplay plane.
- **Edit:** select by clicking the art or a hitbox, drag to move (Shift snaps), arrows nudge, Del deletes,
  Ctrl+D clones, drag the yellow points to reshape a hitbox, or type values in the properties panel.
  Drag the yellow ↻ handle to rotate the selection. Hold Shift to snap in 15° steps or press Esc
  to cancel the drag. A group rotates around its center as one undoable action.
  Area selection: drag on empty space or Ctrl+drag (left→right: fully inside, right→left: touching,
  Shift adds), Ctrl+click adds/removes one, Ctrl+A all shown, Esc clears; moves, nudges, delete, clone,
  hide and lock apply to the whole selection. The two background layers start locked.
  Per-object eye/lock toggles (H / L) hide objects in the view or make clicks ignore them.
  Hitbox points: double-click an edge to add, Alt+click / right-click to remove, S over a line point
  splits the line, "Convert to polygon" for boxes.
  **Carve tunnel (C):** drag a rectangle (whole tiles) - solid hitboxes are cut, floor/ceiling/walls are
  added where rock remains, and the rock tiles inside disappear.
  **Rock (R):** drag over whole tiles like Carve to paint black rock; rock it touches joins into one
  shape (Alt: keep separate). Select a rock by its outline: drag its yellow points (Shift: whole tiles),
  double-click an edge to add a point, right-click / Alt+click a point to remove it; the white handles
  move and stretch the whole shape. In the game it's a polygon hitbox with black art of the same shape.
  **Add transition (T):** drag where the Knight leaves; name it (left/right/top/bot + number), pick the
  room and gate it leads to; optionally the matching arrival gate is created in that room.
  **Connected rooms:** rooms reachable through this room's transitions are drawn next to it (one flat
  picture each, lined up through the transition); double-click one to edit it.
  **World map (W):** every exported room at its map position with all transitions: green = two-way,
  orange arrow = one-way, red = leads to a room that isn't exported or a gate that doesn't exist; blue
  gates are changed or made in the editor. Drag a room to move it (Shift: whole units); drag from one
  gate onto another to connect them both ways (Shift: one way); double-click a gate to type its
  destination; right-click a gate to put back the game's own destination or jump to where it leads;
  double-click a room to edit it. Every room has an overview picture in `editor/assets/overviews/ROOM.png`
  (not in git), used by the world map and the rooms shown around the edited room. Nothing remakes them by
  itself: a room's ⟳ button (top-right corner, or right-click → Refresh picture) remakes just that file;
  *Make missing pictures* or `HallownestEditor.exe --overviews OUT.txt [all]` fills the folder. **＋ Draw new room (N):** drag a rectangle on the map - pick a name and
  host room - and a new room of that size is made right there (with a rock floor and walls as one shape,
  if you like). Changes are saved right away and have their own undo/redo (Ctrl+Z /
  Ctrl+Y). Moving a room next to the room you edit (in the room view) can be undone too.
  Every change is listed in the change log (undo, remove entries); *Save to game* writes
  `editor-edits.json` next to `layout.json`, and the mod applies it on entering the room (live with
  the dev bridge on). *Reset room to game* removes all edits of the room.
  **Library (top bar), Style mapping tab:** one row per object with its picture in each style (Crossroads =
  Crossroads, Howling Cliffs, King's Pass, Dirtmouth; Greenpath; Fog Canyon by map zone; plus styles you add). Choose
  the left style (its pictures are the rows) and the right style; a picture used in two styles is one row matched to
  itself. Click a cell to pick a picture (from the column's style by default, or any style / imported; filters for
  category, "not in the mapping yet", a region of a room; Import a PNG), then the edit screen shows it over the other
  column's picture (opacity slider): modes Move (M), Rotate (R), Scale (S), Crop (C) - drag on the picture (rotate/scale
  around the red pivot, Shift: 15° steps; crop by the gold box's edges/corners); wheel zooms at the cursor, right/middle
  drag pans, arrows nudge; sliders and numbers for exact values. **Pictures in this cell**: ＋ Add picture… joins more
  pictures (each with its own move/rotate/scale/crop; click one to select it; ▲/▼ drawing order) - the cell refers to
  the original pictures, and in the game the extra ones are added as companion sprites of the replaced object. **Tone of the selected picture** (edit screen): Hue (degrees around the colour wheel, like the HueShifter mod), Saturation, Brightness, and **Set its colour (tint)** - the renderer colour the replaced object gets (off: it keeps the replaced object's own colour, e.g. Greenpath grass is tinted green, Fog Canyon silhouettes black); **Colour it has in <style>** copies the picture's colour from that style's rooms. Hue/saturation/brightness are baked into a copy of the picture when it's installed; the mod sets the tint. The table shows each picture as in the game: its tone and its colour (the cell's, else the one it has in that style's rooms). Click a picture in the table to open the edit screen on it (over its counterpart); the **⇄ Replace** button in its corner picks another picture first (an empty cell opens the picker). In the edit screen, its border stretches the selected picture (press within a few pixels of an edge: one direction, near a corner: both - anywhere inside moves it; the opposite side stays put; Shift or "same x and y": keep its shape), the gold knob above it rotates it, Keys: **Ctrl+S** saves into the mapping and keeps the screen open, **Ctrl+C / Ctrl+V** copy and paste the selected pictures (joined; also into another cell's edit screen, same position and edits), **Ctrl+Z / Ctrl+Y** (or Ctrl+Shift+Z) undo / redo every change, **Ctrl+click** or Ctrl+A selects several pictures (moved, nudged, copied and deleted together), **Delete** removes them. **X shift** / **Y shift** (sliders, room units) move it - dragging the picture changes them too - and **⇋ Flip (H)** / **⇵ Flip (V)** mirror it in place (saved as a negative scale; the game mirrors it the same way). Black silhouettes stay black whatever a cell's tint, and replacements on animated objects (swaying grass...) stay after the animation. In the game a reskinned room also takes its style's lighting (saturation, colour curves, ambient and Knight light of Crossroads_01 / Fungus1_01 / Fungus3_26; its grade markers off). **Area…** (next to the room view's Style list) reskins a whole area at once - pick the area (Crossroads, Greenpath, Fog Canyon, King's Pass, Dirtmouth, Howling Cliffs...), untick rooms to leave out, pick a style or Original; rooms already of that style stay original. A cell can be **one way** (edit screen checkbox): it is then only a replacement in its row and never used backwards (where its edits would be inverted). Mapping edits are saved at once; the room view's **⟳ Refresh** (next to Library) rebuilds the reskin from the Library's current mapping and pictures, redraws the room and installs it for the game (also after another tool changed `style-map.json`). The table shows each left picture once - the row the reskin uses; other pictures of the right style that also turn into it (reskinning their rooms to the left style) are listed in that row under **Also turned into this** (click one to edit it, ✕ removes that mapping). Rows that are exact copies are merged automatically. Double-click an object in the room view to open the Library at its row (in the room's style, or the first style that has it; that room shown first in *Where used*). *Where used* lists the rooms where the left picture is
  visible, in region folders ("Crossroads (18 rooms, 212×)"), and marks it on the room's overview (zoom ＋/－/fit, hide
  the red boxes). *Delete from style* takes a picture out of the left style; *New style* / *Delete style* (added styles
  only); *Show* filters rows with / without a right-hand picture.
  **Style (top bar of the room view):** Original or a style. A style reskins the room: every picture that isn't in that
  style becomes its row's picture in it (none: unchanged), with the cell edits - written as reskin rules (tagged with
  the style) and installed for the game. Switching styles or back to Original never touches the room's export or your
  edits: the reskin is a layer on top.
  Saved in `style-map.json` (version 3) next to `editor-edits.json`.
  **Library, Pictures / Special objects tabs:** every object of all exported rooms. *Pictures* are plain sprites, one entry per
  sprite however often it's placed (with uses, rooms and depth); *Special objects* are everything else
  (animated, particles, swaying grass, breakables, enemies, NPCs, triggers...), one entry per kind with
  what it is. Both are sorted into categories (guessed from names/components; change them, several at
  once, and add a note - saved in `object-library.json` next to `editor-edits.json`). *Export selected* /
  *Export shown list* write the sprites as PNGs at their own size (plus a `.json` with size, pixels per
  unit and pivot); *Import pictures* adds PNGs (with that `.json` if it's next to them; a resized picture
  keeps its size in the world). **Replace with…** (reskin) swaps a picture for another one from the library
  or an imported one, in every room, one area or one room: `box` stretches it into the old picture's
  rectangle, `keep` uses its own size; extra scale/offset/flip. Every placed copy keeps its position,
  rotation, scaling, mirroring and tint. Rules go to `reskin.json` (next to `editor-edits.json`) and are
  installed with the pictures in `Mods/HelloHallownest/Reskin/`; the room view shows them, the game on
  the next room entry. The room view draws replacements as the game does: the rule's tone, times its tint or else the replaced object's colour.
  **`tools/reskin-audit.sh [STYLE_MAP] [OUT_DIR] [--render]`** measures a style mapping without touching your files: every room reskinned to each other style -> tint conflicts, off-tone targets (each style's tone range), leftover pictures (`OUT_DIR/report/reskin-audit.md`); `--render` also snapshots every room (orig/CR/GP/FC). The raw sprites come from the mod's `sprites` bridge command
  (`SPRITES=1 tools/export-rooms.sh ROOM:GATE ...`), stored in `HelloHallownest_export/sprites/`.
- `HallownestEditor.exe --library OUT.txt` lists the library's categories; `--libshot OUT.png [special] [NAME]`
  is a picture of the Library window.
- `HallownestEditor.exe --snapshot SCENE OUT.png [--hitboxes] [--perspective] [--view CX CY ZOOM]`
  renders a room to a PNG; `--worldshot OUT.png [CX CY ZOOM] [--size W H]` renders the world map.

