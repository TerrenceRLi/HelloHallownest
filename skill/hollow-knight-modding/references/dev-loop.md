# Dev loop: verify in the running game yourself

All tools live in the repo (`tools/`, `DevBridge.cs`, `DevCommands.cs`, `DevCamera.cs`, `DevSafety.cs`,
`DevPhotoTour.cs`, `Layout.cs`). Run scripts from WSL in the repo root. Each launch takes over the user's
screen for ~1 minute, so batch fixes per run. Never leave a bridge session open while you think or
write code - the user sees a frozen game: query, `tools/hk-stop.sh` in the same command, then work.
The photo tour quits by itself, so prefer it for checking visuals.

## Interactive session (dev bridge)

```bash
tools/hk-start.sh                 # build, DevBridge on, auto-load save 1, wait for a room,
                                  # DebugMod invincibility + hitboxes (HITBOXES=0 to skip)
tools/hk.sh "state" "find 3 11" "inspect \"_Props/Geo Rock 3\""
tools/hk.sh "tp -6 11.4" "shot name"        # screenshots -> LocalLow\...\HelloHallownest_bridge\
tools/hk-survey.sh cave -12 8 6 20 6 1      # contact sheet of a 4x3 grid of camera positions
tools/hk-stop.sh                  # quit + restore the settings hk-start changed
```

Channel: `HelloHallownest_bridge\cmd-<id>.txt` (one command per line) -> `out-<id>.json`; `ready.json` on
room entry. Commands (`help` lists them; `here` = Knight's X Y):
`state`, `pos`, `find X Y [R]`, `box X0 Y0 X1 Y1 [colliders|sprites]`, `inspect PATH` (components,
renderers with material/queue/order, collider points, FSM states, children), `tp X Y`,
`clone PATH X Y [scale] [flip]`, `move PATH X Y [Z]`, `hide|show|disable|enable|delete PATH`, `order PATH N`,
`z PATH Z`, `keep` (save last clone/move to layout.json), `layout reload`, `shot [NAME]`,
`look X Y [ZOOM]` / `look off` / `zoom Z` / `hud on|off`, `survey NAME X0 Y0 X1 Y1 [STEP] [ZOOM]`,
`hitboxes 0|1|2`, `invincible on|off`, `debug <DebugMod BindableFunctions method>`, `pd FIELD [VALUE]`,
`cave break|chest|state`, `tunnel break left|right|state`, `townplank break|state`, `features`,
`goto SCENE GATE`, `export [fresh]`, `editortest FILE [keep]` / `editortest off`,
`attack left|right|up|down [X Y]`, `camtrace SECONDS [X Y]`, `text <cmd>` (what the in-game terminal would print), `quit`.

- **Bridge latency** is a few hundred ms per call, so anything faster must happen inside the game:
  - `attack ... X Y` teleports and swings in the same frame. A separate `tp` lets the Knight land
    before the swing, which ruins a down-slash test.
  - `camtrace` records the view's edges every 0.1 s, for checking camera motion.
- **Real nail swings:** call `HeroController.Attack(AttackDirection)` (non-public, via reflection), after
  `FaceLeft()` / `FaceRight()`. Use these instead of forcing an FSM state when you test whether
  something really breaks.
- **Teleport height:** the Knight's position is his centre, 1.41 above the ground. Teleporting lower puts
  him inside the ground and he falls through into the rock.

## Testing with the user's data (fixtures)
- Copy their `editor-edits.json` into `editor/snap/<name>/` (git-ignored) with Python and add your test ops.
- Start the game normally, run `editortest "<windows path>" keep`, **then** `goto` the room. Built-in
  features build on room entry.
- Cross-room clone preloads come from the user's file at startup; anything else (a fixture's new sources, copies
  the user added after starting the game) is loaded on room entry by `LatePreloads` (log "Late preload: ...").
- One script per session:
  1. hash the user's edits file and save;
  2. `hk-start`, then your steps;
  3. stop the game in an `EXIT` trap;
  4. hash again.
- A fixture with **new cross-room sources or new rooms** must be read at startup: `LAYOUT_WIN="<windows path of the
  fixture's layout.json>" tools/hk-start.sh` (copy the repo's `layout.json` next to the fixture's edits file).
- `inspect PATH` also prints each renderer's `alpha` and `shader` - check those before trusting a screenshot.
- To prove a refactor changed nothing, run the same steps twice (built-in vs data-driven) and diff the
  states, camera numbers and screenshots.
Paths are hierarchy paths in the active room (quote ones with spaces); `@id` = a layout clone.

## layout.json (data-driven edits, hot-reloaded while the bridge is on)

```json
{ "rooms": { "Tutorial_01": {
    "clone":   [ { "id": "rock1", "from": "_Scenery/rocks_FG_114", "x": 20, "y": 11, "z": -0.3,
                   "scale": 1.0, "flip": false, "order": 50, "colliders": false } ],
    "hide":    [ "_Scenery/some_sprite" ],
    "disable": [ "_Props/Geo Rock 3" ],
    "move":    [ { "path": "_Props/Chest", "x": 30, "y": 11 } ] } } }
```
x/y = centre of drawn bounds. The `LayoutPath` setting points at the repo's file (edits persist and are
versioned). The user can edit in-game: `/` opens ModTerminal, `hh clone PATH here`, `hh keep`.

## Unattended photo tour

`tools/photo-tour.sh`: build, launch, the mod auto-loads slot 1, tours the hidden cave (8 shots + a
survey contact sheet `09_survey_cave.png`), writes `tour.txt` (positions, shade/camera state), quits;
the script restores settings and prints the report + ModLog errors + crash count. Screenshots:
`LocalLow\...\HelloHallownest_tour\`. Extend `DevPhotoTour.cs` with shots for new areas.

## Safety (never skip)

DevSafety is on whenever `DevBridge` or `PhotoTour` is set: all `GameManager.SaveGame` overloads are
skipped, the Knight takes no damage, the extra Vengefly isn't spawned. Reason: an unattended session let
a Vengefly kill the idle Knight; the game saved the death (and also saves on quit). Check the save
fingerprint (`sha256sum user1.dat`) before/after; the dev scripts restore settings from
`HelloHallownest.dev-settings-backup.json` (kept outside the bridge folder, which the bridge cleans).

## Known script pitfalls

- `tasklist | grep -q` + `pipefail` = false "not running"; read the output first.
- `[[ cond ]] && cmd` as a script's last line makes it exit 1; use `if`.
- No PIL/ImageMagick/pip in WSL - build images in-game (`survey`) or with plain Python.
- `sleep` in the foreground may be blocked by the harness; use `python3 -c "import time; time.sleep(n)"`
  inside a command, or run long scripts in the background and wait for completion.

## Room editor app (editor/HallownestEditor, WPF .NET 9)

- Export a room: `tools/hk.sh "goto SCENE GATE"` then `tools/hk.sh "export"` (TIMEOUT=400 for big rooms).
- Rooms with mixed names (Dirtmouth's houses, `Grimm_*`, `Fungus1_28`): `tools/export-rooms.sh ROOM:GATE[,GATE2] ...`
  (`ROOM+fresh:GATE` = fresh for that room; `SPRITES=1` also runs `sprites` per room, visiting already exported rooms).
  **The Knight can fall or walk into the next room during the wait before the export** (Cliffs_02 via right1 dropped
  into King's Pass and overwrote *its* export): the script checks the scene right before and after and refuses; retry
  through another gate. Big fresh exports can take > 600 s of bridge timeout only if the export coroutine died: check
  Player.log - an object destroyed while the coroutine yielded (`t.gameObject` on a dead Transform) used to kill it.
- Dirtmouth's house doors have **no targetScene** (their FSM picks it): the destination only shows on the house side
  (`Room_shop left1 -> Town:door_sly`). Room names: `Room_shop, Room_Sly_Storeroom (top1), Room_Bretta (right1),
  Room_Bretta_Basement (top1), Room_Town_Stag_Station, Room_mapper, Room_Ouiji, Room_Jinn, Room_temple, Grimm_Divine,
  Grimm_Main_Tent` (left1); Howling Cliffs: `Cliffs_01..06, Room_nailmaster, Fungus1_28` (Cliffs_02 via left1).
- `sprites` (bridge): every SpriteRenderer's sprite once, drawn alone with its material and white tint at its own pixel
  size -> `HelloHallownest_export/sprites/<name>.png` + `index.json` (texture, w, h, ppu, pivot, rooms). Exports
  record `flipX/flipY`. The editor's Library (`--library OUT.txt`, `--libshot OUT.png`) groups pictures and special
  objects; `--reskin OUT.txt` installs reskin.json next to the (test) edits file.
- **Reskins keep the replaced object's renderer colour** (SpriteRenderer.color) unless the rule sets `tint`. Greenpath plants
  are tinted green, Fog Canyon silhouettes black - a picture judged by its raw texture looks different in the game. Rules
  and style-map cells carry `hue/sat/light` (baked into an installed copy, `<key>__tone<id>.png`) and `tint`. Measure a
  mapping with `tools/reskin-audit.sh` (tint conflicts, off-tone targets, leftovers; `--render` = snapshots of every room).
  Shape/gameplay check on top of it: editor `--reskingeom OUT.json` per fixture + `tools/reskin-geometry.py` (spikes
  turned harmless, silhouettes turned bright, holes, size/shift, art on hazard colliders, animated sources),
  `tools/reskin-roomdiff.py` (art lost/gained per room render), `tools/reskin-annotate.py` (before/after with boxes).
  Recipe in `RESKIN-DEEP-REVIEW.md`.
  The Windows Python (`%LOCALAPPDATA%\Programs\Python\Python311\python.exe`) has Pillow + numpy; WSL's has neither.
  Env vars reach the Windows editor only through `WSLENV=VAR1:VAR2`.
  Per renderer, a spare-layer orthographic camera renders just that object to a PNG (works for
  SpriteRenderer, tk2d and tile-map meshes alike); scene.json has unique paths (`name#k`), transforms,
  tags, colliders (world points), FSMs. King's Pass: 4167 objects, 2851 images, ~150 MB.
- The app overlays `editor-edits.json` ops (transform / delete / clone / collider, world coordinates) on
  the export; the mod's `EditorEdits` applies the same ops in game (with layout.json, undone on re-apply).
- Check rendering without clicking: `HallownestEditor.exe --snapshot SCENE OUT.png --hitboxes --view CX CY ZOOM`.
- Decoded art is several GB per room: the app loads 256/1024/full levels on demand with a memory budget.
- CLI checks (no clicking):
  - `--snapshot SCENE OUT.png [--hitboxes --neighbors --perspective --view CX CY ZOOM --size W H --select-item ID]`
  - `--selftest Tutorial_01 OUT.txt` (all lines OK; `maproom` fails when the user has pinned King's Pass on the map, which is expected)
  - `--uishot SCENE OUT.png`: the whole window and its View menu, for layout changes
  - `--edits FILE` (with any of them): use a fixture instead of the user's file. **Always pass it in tests.**
- Mouse interaction can't be driven from scripts. Give `MapView` small `Test…` hooks that call the same
  code as the mouse handlers (drag threshold, handle drags) and check them in the self-test.
- WPF pitfall: a nested class named `Action` hides `System.Action` and breaks `event Action` declarations.
- **The editor rewrites the whole edits file on save.** A top-level section its model doesn't have (e.g.
  `customRooms`) is silently dropped. Add every new section to `EditsFile` in `Model.cs` *and* the mod's
  `FileData`/readers in the same change.
- Anything the map or neighbour list derives from the edits file must include it in a cache fingerprint
  (`MapLayout.Fingerprint`), or the map keeps showing stale transitions.
- Dialog actions can't be clicked from scripts. Put the action in a shared static method (e.g.
  `Document.NewRoomOps` + `CreateCustomRoom`) and add a CLI switch (`--newroom NAME W H HOST [between]`, with
  `--edits`) that calls it. Remove anything a test writes outside the fixture afterwards: `--newroom` also creates
  `HelloHallownest_export/NAME`, which would show up in the user's room list.
- Writing C# through a Python script: write `\\n` in the Python source so the C# file gets `\n` inside strings. A real line break in a C# string
  is a compile error.
- `--worldshot OUT.png [CX CY ZOOM] [--size W H]` renders the world map (all rooms and transitions).
- With `--edits FILE`, room map positions (`map-pins.json`) live next to FILE too (`Paths.PinsFile`). Anything else a
  test creates outside the fixture (an export folder for a new room) must be removed by the test, and cleanup code
  must only touch what *that* step made: a "delete editor-made exports not in the file" sweep would delete the
  user's own new rooms when run against a fixture.
- **Undo for actions outside a room's edits** (moving rooms on the map): a history step with undo/redo callbacks
  (`Document.PushAction`). **Undo for changes written straight to files** (world map): keep before/after copies of
  the files, and refuse (clear the history) if the current files don't match the step's "after" - something else
  saved in between, and restoring would throw it away.
- Derived data over many big files (gates of every exported room): cache the slow part keyed by the exports'
  timestamps, and lay the small, often-changing edits over it each time, or every edit rereads everything.
- In mod files, `using System;` next to `using UnityEngine;` makes `Object` ambiguous: alias just what you need
  (`using DateTime = System.DateTime;`).
- Before publishing (`dotnet publish ... -o ../dist`), check the exe isn't running. If it is, ask the user to close it.
- Preload lists from several features can repeat a (scene, path): return `names.Distinct()`.

## The settings file is the user's too
- `HelloHallownest.GlobalSettings.json` `LayoutPath` tells the mod AND the editor where the user's files are (layout,
  editor-edits.json, style-map.json, overviews). A test script that "restores defaults" emptied it once, and the user's
  editor silently switched to `Mods/HelloHallownest/` (an empty mapping, no edits). `hk-stop.sh` now only undoes a session
  `hk-start.sh` started (its settings backup); check LayoutPath before and after sessions.
