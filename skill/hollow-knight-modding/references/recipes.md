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
