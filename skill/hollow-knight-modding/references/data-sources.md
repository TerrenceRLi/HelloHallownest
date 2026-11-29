# Where to find paths, names and existing solutions

## Lumafly catalog (check first, install freely)

`%APPDATA%\HKModInstaller\Modlinks.xml` lists every published mod (name, description, repository,
dependencies, tags). Search names + descriptions with Python's ElementTree. Install with
`"/mnt/c/Users/ma/OneDrive/Desktop/Lumafly.exe" "scarab://download/<Mod1>/<Mod2>"` (handles
dependencies, registers in `InstalledMods.json`; may re-enable a dependency from `Mods\Disabled`). Verify
the folder exists afterwards. Disable a problem mod by moving it to `Mods\Disabled\` and setting
`Enabled: false` in `InstalledMods.json`.

Installed dev mods: DebugMod (hitboxes F-keys, noclip, zoom, invincibility, save states), ModTerminal
(+MagicUI), Unity Explorer (F7, live hierarchy/inspector), FsmMaster (PlayMaker FSM viewer/editor),
Game Object Dump (sprite extraction). BetterScreenShot is disabled - its keyboard hook crashed the game
on exit.

What catalog mods can and can't do (checked, so you don't re-check):
- **Architect** (level editor) and DecorationMaster edit *existing* rooms only. Architect's tile tool "is limited to
  the normal size of the room". Neither adds rooms.
- Whole new areas in published mods (Pale Court) come from Unity asset bundles built with Unity 2020.2.2. Without
  that, borrow a host scene (`references/recipes.md`, "A brand-new room").
- SFCore and Satchel are general libraries; nothing in their catalog entries adds scenes.

## Object paths and room data

| Need | Source |
|---|---|
| Enemy locations (`Buzzer` = Vengefly...) | Kerr1291/EnemyRandomizer `EnemyRandomizerDll/EnemyRandomizerDB/Library/XMLResources/EnemyRandomizerDatabase.xml` (`SceneData name` -> `SceneObject path`) |
| Door/transition gate names, vanilla targets, door vs walk-through | homothetyhk/RandomizerMod `RandomizerMod/Resources/Data/transitions.json` (`Room_shop[left1]` -> `Town[door_sly]`) |
| Shops, chests, shinies, transition overrides, save-flag fixes | homothetyhk/HollowKnight.ItemChanger (`Resources/locations.json`, `Util/ChestUtility.cs`, `Events.cs` TransitionHook, `Modules/TransitionFixes.cs`, `Internal/ObjectCache.cs`) |
| Platforms, doors, mushrooms, levers used as prefabs | ToboterXP/HollowKnight.TheGlimmeringRealm `Prefabs.cs`, `Room.cs` |
| DebugMod functions | TheMulhima/HollowKnight.DebugMod `Source/BindableFunctions/*.cs` |
| Gate positions per room | sirbrialliance/TangledMapView `Web/mapData.js` |
| Anything in a live room | the bridge: `find`, `box`, `inspect` |
| Whole rooms at startup without playing | `DevDump.cs` (`PreloadSceneHooks`; objects inactive -> use transforms/points) |

`gh search code` works (authenticated) but is rate-limited (~10/min). Shallow-clone repos into a
scratch folder to grep them.

## King's Pass (Tutorial_01) facts

Map 201 x 80 units; camera centre clamped >= (14.6, 8.3). Knight arrives at ~(35.5, 11.4) on a loaded
save. Geo-rock secret room: floor y=10, left wall x=4, solid rock x 0..4 to the map edge (rock outline =
EdgeCollider2D on `TileMap Render Data/Scenemap/Chunk 0 0`). Example small cave near (110, 54). Room's own
chest `_Props/Chest` holds Fury of the Fallen. Foreground rock silhouettes `_Scenery/rocks_FG_*`.
