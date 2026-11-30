# Recipes (all implemented in HelloHallownest - read the named file for full code)

## Spawn a copied enemy - `VengeflySpawner.cs`
Preload it (`("Tutorial_01", "_Enemies/Buzzer 2")`; enemy paths in data-sources.md), remove/re-id its
`PersistentBoolItem` (else killing the copy marks the original dead, or the copy vanishes), and
`Instantiate` + `SetActive(true)` from `On.HeroController.FinishedEnteringScene` (the Knight is placed by then).

## Add platforms / any static scenery - `PlatformPlacer.cs`, `layout.json`
Copy an existing object (`Tutorial_01 "_Scenery/plat_float_17"`, `Crossroads_01 "_Scenery/plat_float_07"`):
it keeps art + collider on the Terrain layer. Position by measuring `Collider2D.bounds` after activation
(`Physics2D.SyncTransforms()`), then shift. For pure placement prefer `layout.json` `clone` entries.

## Door to another room - `SecretRoom.cs`
- Copy a door that is **always open** (`Crossroads_04 "_Transition Gates/door_charmshop"`); Dirtmouth doors
  are gated by save flags (`slyRescued`, `openedTownBuilding`...).
- Name the copy before `SetActive` - the name is the entry gate for the return trip.
- Redirect in `On.GameManager.BeginSceneTransition(orig, self, info)`: rewrite `info.SceneName` /
  `info.EntryGateName` (ItemChanger's approach), e.g. copied door -> `Room_shop[left1]`, and that room's
  exit -> back to your door, only while a flag says the player came through your door.
- Empty a reused room on arrival (Sly's room: destroy `_NPCs`, `Shop Menu`, `Sly Shop`).

## Breakable wall + hidden area - `HiddenCave.cs`
- Wall: `Cliffs_01 "Breakable Wall"` (FSM `breakable_wall_v2`); delete its `Masks`/`Camera Locks`
  children, mirror with negative `localScale.x` if its face points the wrong way, re-id its PBI. It's
  broken when inactive or its collider is disabled; hide its leftover stub sprite afterwards.
- Tunnel: rewrite the room chunk's EdgeCollider2D outline (split into two chains around the gap) and,
  only when the wall breaks, remove the chunk mesh's triangles inside the tunnel.
- Area beyond the map edge: copy another cave's terrain edges (clip segments to a rect, shift), its
  sprites (skip secret-shade sprites: names with "msk"/"mask" or an `unmasker` FSM), and its tile-map
  rock mesh triangles (with uvs) - shifted by one offset so its corridor lines up with your tunnel.
- Hide it: move the left black border out of the way, then add your own black panels (z≈0, queue 4000)
  above/below/left, plus a soft-edged "cave shade" (hidden until the Knight is inside) and an "outside
  shade" over the room (while inside). Two thresholds (reveal/hide) avoid flicker.
- Cover the seam with black foreground drips/spikes and two of the room's foreground rock mounds
  (`_Scenery/rocks_FG_114`, `rocks_FG_112`, high `sortingOrder`).
- Camera: `CaveCamera.cs` eases the camera past the 14.6 limit in a LateUpdate postfix while the Knight
  is in the opened area; add a copy of the room's CameraLockArea over the cave to keep vertical framing.

## Secret tunnel through existing rock - `SecretTunnel.cs`
- Collision, generically: take every Terrain Edge/Polygon collider touching the tunnel rect, disable it,
  and re-add its outline minus the rect as EdgeCollider2D chains; then add the tunnel's own floor and
  ceiling edges. Rebuild from the untouched originals when the opening grows (second wall broken).
  Include the slanted "roof collider" polygons, which sit ~0.5 in front of the tile wall face.
- Hidden walls: scale the breakable wall's collider to exactly fill the tunnel cross-section, flush with
  the rock face, and disable its renderers (keep its debris particles) - nothing to see or stand on.
- "Shade" = the room's own black rock mesh: leave it uncut while the Knight is outside, so the tunnel is
  indistinguishable from rock. On entering: fade black panels in around the tunnel, then cut the mesh,
  enable the tunnel art and hide room sprites overlapping it, then fade an inner black panel out.
  Reverse on leaving.
- Narrow corridor art: copy only the example cave's background layers (z > 0, darkened) and floor stones,
  shifted so its floor matches; skip its foreground rocks (the big root). Add generated drip/spike rows
  in front (sortingOrder 60) for a barely-visible road.
- Camera: a neighbouring room's CameraLockArea can pin the camera far from the Knight - while inside,
  follow the Knight (`CaveCamera.FollowHero`).
- Darkness like Deepnest: copy the room's `_Scenery/Darkness Region (N)` (FSM "Darkness Region", int vars
  `Darkness` = level for inside, `Scene Darkness` = level restored on exit), resize its first BoxCollider2D
  to the area, set `Darkness` = 2. Overlapping regions don't re-apply on exit, so set `Scene Darkness`
  each frame to the level of the side the Knight is leaving to.
- Transitions: open the area the moment the Knight steps in (else the Knight vanishes into the rock
  mesh), then cross-fade ~0.9 s: surroundings to black via soft-edged panels (gradient strips, not hard
  rects), the area's art in from an inner shade. Fade the room's overlapping sprites via their colour
  alpha instead of disabling them (disabling leaves rectangular holes).
- Show an intact breakable wall from inside only: its renderers off outside, on (mirrored to face the
  tunnel) while the tunnel is shown. Scale walls uniformly - non-uniform scale squashes the art.
- Join new floor/ceiling edges to where the cut outlines end (record clip points) so no stubs remain.

## Chest with custom geo - `HiddenCave.MakeGeoChest`
Copy `Tutorial_01 "_Props/Chest"` and **destroy its `Item` children** (it holds Fury of the Fallen). After
activation set `Chest Control` vars `Geo Chest`=true, `Geo Large/Med/Small`, and the `Spawn Items` state's
`FlingObjectsFromGlobalPool.spawnMin/Max` by prefab name. 2 large + 8 medium + 10 small = 100. Place it by
its renderer's bottom (its hitbox reaches lower than the art). Re-id its PBI.

## Gameplay value change - `HelloHallownest.OnSoulGain`
`ModHooks.SoulGainHook += amount => Mathf.RoundToInt(amount * multiplier)` (11 normal, 6 into reserve
vessels, after Soul Catcher/Eater).

## On-screen text / HUD label - `ScreenMessage.cs`, `SwingCounter.cs`
CanvasUtil canvas per element (a CanvasGroup fade affects the whole canvas), `Outline` component for
readability, hide outside gameplay scenes (`Menu_`, `Cinematic_`, `Quit_To_Menu`...).

## Settings page - `ModMenu.cs`, `GlobalSettings.cs`
Bool/choice helpers mapping values to option indexes; call an "apply settings" callback from each saver.

## Breakable floor / plank - `TownTunnel.cs`, `EditorFeatures.cs` (kind `floor`)
- Template: preload `Tutorial_01` / `_Scenery/Break Floor 1` (FSM `break_floor`, PersistentBoolItem on the root).
- Its pieces `floor 1`, `floor 2`, `wood small`, `wood large`, `Solid` come **switched off** in the preload:
  activate them, or the floor exists but is invisible with no solid hitbox.
- It only accepts hits while the Knight is inside its `Hero Range` box, which lies under the plank.
  So it breaks from **below only**: three up-slashes break it, down-slashes from above never do. This is
  the original King's Pass shortcut behaviour.
- To place it where loose copies of its pieces were put: move the root by (copy of Solid − template's
  Solid), then put each piece at its copy's transform and hide the copies.

## Data-driven shades, camera limits, darkness, breakables - `EditorFeatures.cs`
Ops in `editor-edits.json` (rectangle `x0..y1`), built at the end of `EditorEdits.Apply` in any room.

- **Shade:**
  - Rectangles with the same `group` make one generated texture: alpha = max over the rectangles of
    `1 - smoothstep(d / soft)`, with a separate `softTop` above each rectangle. Cap the texture at ~2048 px.
  - Draw it at z −2 with a *normal* `Sprites/Default` material, not queue 5000. The room's foreground
    rocks (z < −2) then stay over it, so it reads as rock rather than a black slab.
  - Sprites nearer than the shade that sit ≥ 40 % inside it are the area's own decorations: fade them
    with the shade.
  - Enter/exit with hysteresis (in at margin 0.2, out at 0.6). Snap the state for the first 0.6 s after
    arriving, so the Knight doesn't appear inside a covered area.
- **Darkness level:**
  - Use `hero.transform.Find("Vignette")`, FSM `Darkness Control`, int `Darkness Level`.
  - Call `hero.SetDarkness(level)`, set the int, then `SendEvent("SCENE RESET")`.
  - Keep the previous level and restore it when the Knight leaves. Levels run −1..2.
- **Camera limit:**
  - View edges: cast `camera.ViewportPointToRay((0,0))` and `((1,1))` onto the z = 0 plane. This
    includes zoom and letterboxing.
  - Because the CameraController damps from the current transform position, **ease the limit, not an
    offset**:
    - entering: start the limit at union(view, rect) and lerp its edges to the rect (rate 2.5/s, about 1.5 s);
    - leaving: move each edge outward by `lerp(edge, edge ± 3, k)`, about 7 units/s, and drop the limit
      once it is 2 units clear of the view.
  - Lock each axis separately (`lockX` / `lockY`). With `follow`, centre on the Knight first.
- **Breakable wall:**
  - The Cliffs_01 wall faces left. For `facing: right` use a negative x scale, then re-align the
    collider bounds to the rectangle.
  - `sides: double` adds mirrored copies of its sprites under a root at the collider centre with
    scale (−1, 1, 1). Sync sprite, colour and enabled state from the originals each frame; hide them when broken.
  - `group` = a secret wall: its art is shown only while that shade is open.
- **Built-in features as settings items:** the cave and secret tunnel keep their art in code but read
  items in reserved groups (rectangle = where it opens, `outside`, `level`, camera `follow`). Their wall
  items keep the old save ids. Compare converted vs built-in in the game with identical steps; the
  states, camera positions and screenshots should match.

## Export a room as in a new game (`export fresh`, `DevExport.RunFresh`)
1. Remove the room's entries from `sceneData.persistentBoolItems`, `persistentIntItems` and `geoRocks`.
2. **First destroy the room's PersistentBoolItem, PersistentIntItem and GeoRock components.** They write
   their state back when the room unloads, so without this the reload reads "broken" again.
3. Reload the room and export it.
4. Put the entries back, destroying the fresh room's components again first, then reload. The save file
   is never written (DevSafety).

## A brand-new room - `CustomRooms.cs`
- The game only loads its built-in scenes. Without a Unity 2020.2.2 asset bundle (the Pale Court way), **borrow a host scene**:
  1. In `On.GameManager.BeginSceneTransition`, if `info.SceneName` is a custom room, remember it and set
     `info.SceneName` to the host. The dev `goto` goes through this too.
  2. On `activeSceneChanged`, switch off every root except the `SceneManager` one and `TileMap` (its colliders off).
     Keep the roots holding TransitionPoints active, with the gates themselves off: `MakeGate` copies one as a template.
  3. Set the size: after `GameManager.RefreshTilemapInfo`, set `sceneWidth`/`sceneHeight`. After
     `CameraController.SceneInit`, set `xLimit = w − 14.6` and `yLimit = h − 8.3` (floats, set via reflection).
  4. Apply the edits stored under the custom name. Prefix save ids with the room name.
- Arrival works with gates made in `activeSceneChanged` (created before the game looks up the entry gate).
- **Coming up through a bottom gate**, the Knight only hops about 2 units and drifts sideways: put ledges on both
  sides about 1 unit above the gate, or he falls straight back out.
- Rock: a BoxCollider2D on layer 8, plus Dirtmouth's `black_solid 413` sprite (Crossroads_Material) scaled to the
  rectangle at z 0. At z 0.05 it disappears behind the Knight's light glow.
- Rerouting an existing transition: set `TransitionPoint.targetScene` / `entryPoint`, and restore them when the edits are re-applied.
- Side effects: the game thinks it's the host (music, map visit, and the shade after a death appears in the host).
- Pick a host from the same area: it sets the music and the map zone.
- The camera needs a room of at least about 30 × 17 (one screen). Smaller than that, the limits cross.
- **Going down through a top gate**, the Knight falls straight down from the gate centre. Leave a gap there, or he lands
  on whatever is under it.
- Check both directions in the game: entering from the top and from the bottom behave differently.

## A real new scene from Unity (asset bundle) - `unity/HHRooms`, `tools/build-room.sh`, `CustomRooms.cs`
- **Unity 2020.2.2f1 can't be activated in 2026:**
  - its licensing helper 1.6.1 can't read entitlement licences;
  - newer helpers fail its signature check ("Code 10");
  - legacy `.ulf` licences aren't issued.

  Build with **2020.3.48f1** instead (batch mode works), then downgrade the bundle.
- **2020.3 bundles in a 2020.2 game:**
  - Header: "Unable to read header from archive file" (UnityFS format 8 / flag 0x200 / 16-byte padding).
  - Then "Failed to decompress data".
  - Fix: repack as format 6, uncompressed, engine string "2020.2.2f1" (`tools/bundle-downgrade.py`, with
    LZ4/LZMA decoding in plain Python). The serialized data inside loads fine.
- **Shaders compiled by 2020.3 fail in 2020.2** ("D3D shader create error", magenta screen). Set
  `RenderSettings.skybox = null` in the builder, and on entry give the scene's sprites `Shader.Find("Sprites/Default")`.
- **Load and finish the scene:**
  - `AssetBundle.LoadFromFile` at startup makes the scene loadable by name; `BeginSceneTransition` just works.
  - On `activeSceneChanged`, add what a game room needs that the bundle can't hold: a copy of a preloaded
    `_SceneManager`, and gates instantiated from a preloaded TransitionPoint.
  - "Failed to find tilemap" is logged but harmless when `sceneWidth/Height` and the camera limits are set.
- **Gate templates:** some gates start with their trigger off and a "Delay Collider" FSM that switches it on in
  their own room (Crossroads_01 `top1`). Pick a plain gate (`top2`) and force `BoxCollider2D.enabled`.
- **A missing bundle makes the transition hang** (the game waits for a scene it doesn't have). Redirect back to the
  current scene through the gate the Knight walked into.
- **Unity background run:** `Unity.exe -batchmode -nographics -quit -projectPath P -executeMethod Class.Method -logFile L`.
  Work out Windows paths *before* `cd /mnt/c` (relative paths otherwise land on C:\).
- **Packing art into a Unity room:**
  - Use the export's per-object PNG (it already includes the object's colour, so leave the sprite white).
  - Import it as a sprite with its pivot at the bottom-left and *uncompressed*.
  - Place it from three world corners (bottom-left, bottom-right, top-left of the renderer rect after the
    object's edits): position = p0, angle = atan2(px − p0), scale = |px − p0| / width and ±|py − p0| / height
    (negative when mirrored), z = the object's depth.
  - Sorting layer ids differ between projects: carry the layer name and order in the GameObject name and set
    them in the mod.
- **Only pack copies that are pictures only.** Anything with colliders, FSMs or animators stays a copy the mod
  builds, so its behaviour survives.
- **Packed art goes stale the moment the user edits it again.** The mod used to skip every edit to a packed copy, so
  moves/scale/opacity made after the build silently did nothing in game (190 ignored edits before anyone noticed).
  - Name each packed sprite with its copy id (`art|LAYER|ORDER|ID`) and record the build time (`builtAt`; else
    the room file's write time - `File.Copy` keeps it).
  - On entry, a packed copy with an edit newer than the build gets its packed sprite switched off and is built
    live like any copy.
- **Copies of packed copies:** the source copy isn't spawned in the bundle room, so `@id` lookups fail
  ("clone: '@e3' not found"). Copy the source's own original instead and apply the source's rot/scale/z edits first.
- **Edit order isn't creation order.** Old files can list a copy before the copy it was made from: sort clone ops
  so each source comes first (in the mod and in the editor), or later copies silently vanish.
- **Keep editable things out of the bundle.** Rock packed into the bundle can't follow later edits; building it
  live from the edits on entry (and switching off an old build's `_Rock` root) avoids rebuilds.
- **Driving Unity from a WPF app:**
  - `await process.WaitForExitAsync().ConfigureAwait(false)`, or a CLI path that blocks on the task deadlocks the UI thread.
  - Unity hands over to another process that keeps the `-logFile` open: wait for "Exiting batchmode" and read
    the log with `FileShare.ReadWrite`.

## Terrain of any shape - `EditorFeatures.BuildRockShape`
- Hitbox: a child on layer 8 (Terrain) with a `PolygonCollider2D` whose `points` are the outline (world
  coordinates, root at the origin). The Knight stands on it like on the game's own terrain (his centre lands
  1.41 above the top edge).
- Art: a `MeshFilter` + `MeshRenderer` with the outline triangulated (ear clipping, either winding; simple
  polygons only), black vertex colours, `Sprites/Default` material, z 0, and the sorting layer/order copied
  from the game's black filler sprite (`Town/black_solid 413`) so foreground art still draws over it.
- In the editor, paint it on the whole-tile grid and merge touching blocks by tracing the tile set's outline
  (edges with the inside on the left; reject a corner shared by two pieces and more than one loop, i.e. holes).
  Keep the bounding box in the op as well, so existing move/resize/select code keeps working.

## Fade an object (opacity) - `EditorEdits.SetAlpha`
- Multiply every `SpriteRenderer.color` alpha under the object (remember the originals to undo), tk2d sprites
  through their `color` property (reflection).
- Also scale the material's `_Color` alpha per renderer with a `MaterialPropertyBlock` (shared materials stay
  untouched): with only the sprite colour, a `Sprites/Lit` platform at alpha 0.3 still looked solid.
- Colliders are untouched: an invisible platform is still solid.

## Reskin: swap one picture for another everywhere - `Reskin.cs`, editor `Library.cs`
- Scenery is SpriteRenderers sharing sprites (60 rooms: ~40k placed pictures, ~1.7k distinct sprites). Swapping
  `sr.sprite` keeps the object's transform, flips, tint and material; only the new texture costs memory.
- Replacement from a PNG: `Texture2D.LoadImage` + `Sprite.Create(tex, rect, pivot01, ppu, 0, SpriteMeshType.FullRect)`.
- Fit "box" (new picture fills the old one's rectangle): k = old.bounds.size / new.bounds.size per axis,
  offset = old.bounds.center - new.bounds.center * k (pivot space); `localScale *= k`,
  `localPosition += localRotation * Scale(offset mirrored by flipX/Y, localScale)`. Keep the originals and undo
  before re-applying (Layout.Revert). Skip sprites you created (`HHReskin ` names) when dumping.
- Not plain pictures (tk2d meshes, animators, particles, swaying grass) need their own handling; list them separately.

## Host rooms: rename the host's own gates - `CustomRooms.Blank`
- The game finds the arrival gate **by name** and still finds a host gate that was only switched off. A new room's
  `left1` in host Crossroads_49 put the Knight at the host's `left1` (160 units up, outside the 35-high room): endless
  fall + hazard respawn, "the transition leads nowhere". Rename host gates (`HHHost left1`) when blanking the host.
- Rooms (`Rooms/*.room`) are loaded at startup; one built while the game runs is loaded on first entry
  (`CustomRooms.LoadLate`). A game started during a Unity build is the usual way to hit that.

## Small real-room bundles - `unity/HHRooms/Assets/Editor/RoomBuilder.cs`, `BundleDowngrade`
- Raw RGBA32 pictures made a 300 MB room. DXT5 (the game's own texture format) needs sizes that are multiples of 4:
  pad the PNG with transparent pixels and keep the real size as the sprite rect (Multiple mode, one rect). Build with
  `BuildAssetBundleOptions.ChunkBasedCompression`; the game's 2020.2 reads LZ4 chunks once the header is format 6
  (copy the compressed blocks unchanged). Result: 4.7 MB, looks the same in game.

- Better still: pack each copy's *original sprite* once and place it per copy (corners from pos/rot/lossy scale
  around the pivot, plus tint as the SpriteRenderer colour) instead of per-copy snapshots: 335 copies -> 36 images,
  301 KB (`RealRoomBuilder.OriginalSprite`).

## Preload objects while the game runs - `LatePreloads.cs`
- The Modding API's preloader uses `Modding.UnitySceneRepacker` (internal, in Assembly-CSharp; native
  `unityscenerepacker.dll`): `Repack(bundleName, Application.dataPath, json {scene: [rootPaths]}, Mode.AssetBundle)`
  returns `(byte[] bundle, RepackStats)`. Call it by reflection in `Task.Run`, `AssetBundle.LoadFromMemoryAsync`,
  `LoadAssetAsync<GameObject>($"{scene}/{path}.prefab")`, instantiate under an inactive parent, `DontDestroyOnLoad`,
  keep inactive, `bundle.Unload(false)`. Bundle names must be unique while loaded. ~0.1 s for a couple of objects;
  nothing of the source room runs.
