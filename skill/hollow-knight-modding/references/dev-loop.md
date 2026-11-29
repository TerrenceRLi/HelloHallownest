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
`cave break|chest|state`, `text <cmd>` (what the in-game terminal would print), `quit`.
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
  Per renderer, a spare-layer orthographic camera renders just that object to a PNG (works for
  SpriteRenderer, tk2d and tile-map meshes alike); scene.json has unique paths (`name#k`), transforms,
  tags, colliders (world points), FSMs. King's Pass: 4167 objects, 2851 images, ~150 MB.
- The app overlays `editor-edits.json` ops (transform / delete / clone / collider, world coordinates) on
  the export; the mod's `EditorEdits` applies the same ops in game (with layout.json, undone on re-apply).
- Check rendering without clicking: `HallownestEditor.exe --snapshot SCENE OUT.png --hitboxes --view CX CY ZOOM`.
- Decoded art is several GB per room: the app loads 256/1024/full levels on demand with a memory budget.

