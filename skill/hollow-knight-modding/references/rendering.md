# Rendering: why things look wrong

Diagnose with the bridge first: `inspect PATH` shows z, sortingOrder, sortingLayer, material and its
renderQueue; `box X0 Y0 X1 Y1 sprites` lists everything drawn in an area. Then survey visually.

| Symptom | Cause | Fix |
|---|---|---|
| Overlay/shade edge is in the wrong place, moves when the camera moves | Perspective camera (at z≈-38): objects off z=0 parallax and scale (z=-11 looked 1.4x bigger, edges shifted several units) | Put overlays that must match geometry at z≈-0.02 |
| Black panel doesn't cover blue background | HK sprite materials (`Crossroads_Material` etc.) draw after/independently of `Sprites-Default` | Overlay material: `new Material(Shader.Find("Sprites/Default")) { renderQueue = 4000 }` |
| Copied art spills outside a SpriteMask | HK shaders ignore stencil masking | Don't rely on masks; crop with black panels or skip sprites by bounds |
| One copied sprite shows through another that's "in front" | Depth doesn't order these materials | Raise `sortingOrder` on the one that must be in front |
| Nothing visible beyond x<0 (or past other edges) | Black border panels (`DrawBlackBordersHook`; left one covers x -20..0) | Move/shrink the border in the hook, then black out what you don't want seen |
| Opened tunnel stays black | Rock is a black tile **mesh** on `TileMap Render Data/Scenemap/Chunk X Y` (z=0), separate from its collider | Remove the mesh triangles inside the opening (`mf.mesh`, per-instance copy) |
| Background visible through an opening before it should be | Mesh carved too early | Carve when the wall breaks |
| Half of a copied cave is black | Copied the example's own secret shade (black while you're outside it) | Skip sprites named `msk`/`mask`/with an `unmasker` FSM |
| Background shows where the example had solid rock | Its rock is tile mesh, not sprites | Also copy its chunk-mesh triangles (with uvs) shifted |
| Mirrored overlay covers the opposite side | `SpriteRenderer.flipX` mirrors around the pivot | Generate a mirrored texture instead (or pivot at centre) |
| Generated sprite paper-thin / squashed / stair-stepped edges | Non-square texture at one ppu, or a fade squeezed into a few texels of a huge stretch | Square textures (1x1 unit) scaled per axis, or size the texture in world units at a fixed ppu; give fades their own strip sprite |
| Drips/overlay invisible after switching material | A copied HK material may not render plain sprites | Use `Sprites-Default` for generated sprites |
| Object renders above/below the Knight wrongly | Knight is at z≈0.004 | z 0.03 = just behind the Knight; small negative = in front |
| Camera won't show an area | CameraController clamps centre >= (14.6, 8.3); CameraLockArea limits are set on entry | Postfix override in `On.CameraController.LateUpdate`; for dev, `look X Y [ZOOM]` |
| Part of a new area black until the Knight reaches some x | A neighbouring secret room's mask (`mask_container/*remask*` trigger + shade sprites at negative z, so their edge also shifts with parallax) | Usually fine (reveals as you go); or move/shrink its trigger |
| A black overlay must darken art but not the Knight | queue-4000 overlays cover everything | Sprites/Default overlay at the normal queue, same sorting layer as the art, `sortingOrder` between the art (shifted down, e.g. -20) and the Knight (0) |
| Hard black edges around a revealed area | Solid rect panels | Solid panels further out + 1-2 unit gradient strips (64x64 fade sprites) at the edges; at open ends put the fade inside the area |
| Darker stacked rectangles while shades fade | Several semi-transparent panels overlap (alpha multiplies where they stack) | One generated texture for the soft area + non-overlapping solid panels around it, all faded by the same colour alpha |
| Square blocks appear while room art fades | The leafy art hides the tile mesh's square corners | Direction-dependent fades: entering, fade the room art late (under the darkness); leaving, bring it back first and fade your own art out first |
| "Darkest" still too bright | Darkness level 2 is the game's maximum and keeps a lit circle | Add a large radial dim disc (Sprites/Default, queue 5000) that follows the Knight, ~55% at the centre |
| A neighbouring secret room's mask darkens part of your area | Its shade sprites overlap it | Disable them only while your area is fully revealed (earlier exposes that room) |
| Sprite with `color.a` 0.3 still looks solid | Some game materials (`Sprites/Lit`, e.g. `Crossroads_Material`) don't fade by the sprite colour alone | Also set `_Color` alpha with a `MaterialPropertyBlock` on that renderer |
| Generated mesh (any shape) should look like the room's rock | — | `Sprites/Default`, black vertex colours, z 0, sorting layer/order copied from the game's black filler sprite |
| `look X Y` screenshot is all black in King's Pass | Unknown - not the room fade-in (still black 12 s after entry, around x 145 y 21) | Teleport the Knight next to the target and shoot with the normal camera |
| Element missing only in some camera positions | You only checked a few fixed shots | `survey` the whole area (contact sheet) |
