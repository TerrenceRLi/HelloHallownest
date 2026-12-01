---
name: hollow-knight-modding
description: Build, debug and visually verify Hollow Knight mods (C# / Modding API / Lumafly) - project setup, hooks, settings and menus, preloading and cloning game objects, doors and room transitions, terrain and scenery edits, rendering fixes, and the in-game dev loop (bridge commands, photo tour, survey screenshots). Use this whenever the user wants to change Hollow Knight in any way - new features, enemies, platforms, rooms, secrets, chests, camera or visuals - or asks why the modded game crashes, looks wrong, or a mod doesn't load, even if they don't say "mod" or "skill".
---

> **Working on the HelloHallownest project?** First read `C:\Users\ma\source\repos\HelloHallownest\HANDOFF.md` (state, the user's rules, how to test), and add your entry to its Work log when you finish.
> Other agents may be working at the same time: also read `COORDINATION.md` (task board `TASKS.md`, messages `MESSAGES.md`, locks via `tools/lock.sh`).


# Hollow Knight modding

Knowledge from building the HelloHallownest mod (`C:\Users\ma\source\repos\HelloHallownest`, the
reference implementation - read its code when a recipe below needs details). Game 1.5.78 (Unity
2020.2.2) + Modding API v77, managed with Lumafly, developed from WSL.

## Before you start any task

1. **Check the game version first.** Steam's default branch is 1.5.12620 (Unity 6), which the Modding API
   does not support - the game crashes at `MonoManager ReloadAssembly`. The game must be on the Steam beta
   branch `1.5.78.11833`. See `references/setup.md`.
2. **Search Lumafly's catalog for mods that already do it** (libraries, dev tools, existing features) and
   install useful ones: `Lumafly.exe "scarab://download/<Mod1>/<Mod2>"`. See `references/data-sources.md`.
3. **Never test with the user's own data.** Their `editor-edits.json` and saves are their work: copy the
   edits file into a git-ignored fixture and apply it with `editortest FILE keep`. Take sha256 hashes of
   their edits file and save before and after every session. The save can also change because the
   user played in between, so compare per session.
4. **Measure, don't guess.** Room coordinates, object paths, collider shapes and sorting all come from the
   running game: use the dev bridge (`find`, `box`, `inspect`, `pos`) or a startup scene scan. Guessed
   positions put platforms inside walls and caves outside the map.

## Workflow for a feature

1. Find how existing mods did it (ItemChanger, RandomizerMod data, The Glimmering Realm, DebugMod) -
   `references/data-sources.md`.
2. Implement it in the mod (`references/api-patterns.md`, `references/recipes.md`). Placement that is
   pure data (clone/hide/move objects) belongs in `layout.json`, not code.
3. Build: `"/mnt/c/Program Files/dotnet/dotnet.exe" build` in the repo (copies the DLL into
   `Managed\Mods\HelloHallownest\`). The game must be closed or the copy fails.
4. **Verify it yourself in the running game** - don't hand screenshots work to the user:
   - interactive: `tools/hk-start.sh`, then `tools/hk.sh "cmd" ...`, then `tools/hk-stop.sh`
   - unattended visual check: `tools/photo-tour.sh` (screenshots + report), then read the PNGs
   - all-around check: `survey NAME X0 Y0 X1 Y1 [STEP] [ZOOM]` (one contact sheet of many camera
     positions) - problems often only show from other camera positions (e.g. when the Knight jumps)
   Iterate until it looks right; only then report. Details: `references/dev-loop.md`.
5. Commit locally (no remote) with what was verified.

## Rules that save hours (details in `references/rendering.md`)

- The camera is **perspective**: anything not at z ≈ 0 shifts on screen with parallax. Overlays that must
  line up with room geometry (shades, black panels) go at z ≈ -0.02.
- HK sprite shaders (`Crossroads_Material` etc.) don't sort by depth against Unity's default sprite
  material and ignore `SpriteMask`. To draw over everything use a material with `renderQueue = 4000`;
  to order sprites use `sortingOrder`.
- Rooms are framed by four black **border** panels (`ModHooks.DrawBlackBordersHook`); the left one covers
  x -20..0. Solid rock is a black tile **mesh** (`TileMap Render Data/Scenemap/Chunk X Y`), separate from
  its EdgeCollider2D - cutting a passage means editing both.
- The camera never centres left of x = 14.6 / below y = 8.3 (constants in CameraController); override its
  position in an `On.CameraController.LateUpdate` postfix. Camera *zones* (CameraLockArea) compute limits
  on entry.
- `SpriteRenderer.flipX` mirrors around the sprite's pivot, not its bounds. Generated textures must be
  sized in world units with square pixels (`Sprite.Create(tex, rect, pivot, ppu)` - w/ppu by h/ppu units).
- Copied objects keep their `PersistentBoolItem` id: give them your own id (or remove it), or they share
  the original's saved state. When replacing a built-in object with a data-driven one, reuse the old save
  id so the player's broken walls stay broken.
- **Preloaded objects can arrive with children switched off** (King's Pass's breakable floor): activate
  the pieces you need. An inactive collider reports empty `bounds`, so compute size from its Box/Polygon shape.
- **The game camera damps from its current position each frame.** Adding an eased offset on top
  accumulates. To make a camera limit glide, ease the limit's edges (see `references/recipes.md`).
- **New rooms aren't possible as real scenes without Unity.** Borrow an existing room as a host, empty it and
  build inside it (`references/recipes.md`). Existing level editors (Architect) only edit existing rooms.
- **Hit areas can depend on where the Knight is.** King's Pass's breakable floor only takes hits while
  the Knight is in its `Hero Range` box under it, so it breaks from below only. Check the FSM before promising "breakable from above".

## Protect the player's save

The game saves on death **and when it quits**. Unattended dev sessions must run with DevSafety on (the
bridge/photo tour enable it: no `SaveGame`, no damage, no extra enemies). Saves are
`%USERPROFILE%\AppData\LocalLow\Team Cherry\Hollow Knight\user1.dat` (+ `user1_1.5.78.11833.dat`,
`.bak1`); they are AES-encrypted JSON and can be decrypted to check geo/health - see
`references/setup.md`. Fingerprint the save before and after any session that touches gameplay.

## Reference files

| File | Read when |
|---|---|
| `references/setup.md` | New machine/project, game crashes on launch, API install, csproj, logs, saves |
| `references/api-patterns.md` | Writing mod code: Mod class, settings, menus, hooks, preloads, ModTerminal, DebugMod |
| `references/recipes.md` | Spawning enemies, platforms, doors/transitions, breakable walls/floors, chests, carving terrain, terrain of any shape, fading objects, copying scenery, camera limits, shades, darkness, data-driven items, real Unity rooms |
| `references/rendering.md` | Something looks wrong: depth, draw order, masks, borders, parallax, textures |
| `references/dev-loop.md` | Testing: bridge commands, fixtures, real nail swings, camera traces, layout.json, photo tour, survey, room editor CLI, safety |
| `references/data-sources.md` | Finding object paths, gate names, enemy locations, existing mods to reuse |
