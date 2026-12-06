# Style guide for redrawn pictures (the user, 2026-12-01)

The first round of generated pictures (T-004..T-033) were mostly **recolours** of the Crossroads originals, sometimes with
existing objects (moss clumps, bubbles) stamped on top. The user rejected that. Every picture is to be **redrawn** so it
belongs to the target area: its own materials, its own shapes and details - not the Crossroads picture in green or purple.

## What each style is made of

| style | motifs | materials | palette |
|---|---|---|---|
| **Crossroads** (the originals) | shells and bones, husk-like shapes | mostly stone and bricks | dark blue-grey |
| **Greenpath** | lots of moss, leaves, vines, mossy creatures | moss-covered ground and stones | deep greens, dark teal, bright leaf highlights |
| **Fog Canyon** | bubbles / pearls, soft moss, jellyfish-like forms | stone | lavender, pink-white pearls, dark teal |

## How to redesign (think by analogy with real Hollow Knight art)

- Ask "what would this object BE in that area?" and look at existing art from that area first:
  - a husk-shaped shell/head (Crossroads) -> **Greenpath**: a creature or mound smothered in moss, like Greenpath's mossy
    enemies (Mosscreep, Moss Knight, Mossfly) and its moss-covered stones; -> **Fog Canyon**: a jellyfish-like dome with
    tendrils and pearls (Ooma, Uoma) or a pearl-studded stone.
  - a brick pillar -> Greenpath: a stone trunk overgrown and rounded by moss and leaves, roots at the base; Fog Canyon:
    a stone column with pearls set into it and soft moss.
  - background shells/bones -> Greenpath: mossy boulders, leaf clusters; Fog Canyon: clusters of pearls/bubbles in haze.
- Reference sheets of in-game art (enemies + scenery per area) are in `mapping-notes/style-references.md` (Cursor).
- Per-picture design briefs (what it becomes, which reference to follow) are in `mapping-notes/design-briefs-<batch>.md` (Codex).

## The Hollow Knight look (must match the real sprites - put yours next to them)

Compare every picture side by side with the real sprites of the target area (`editor/snap/refs/<Style>-scenery.png`,
`-enemies.png`, and the sprites in `<export>/sprites/`). It must be indistinguishable in technique:
- bold, dark, slightly wobbly hand-drawn **outlines** around shapes;
- **flat, very dark fills** (near black, dark teal/blue) with simple soft shading - NOT painterly, photographic or
  realistic rock/stone texture, NOT noise, NOT 3D rendering, NOT airbrushed gradients over the whole shape;
- highlights only as small accents: Fog Canyon = glossy **lavender/white pearls** with a sharp white highlight, small
  glowing specks in moss; Greenpath = bright leaf edges and glowing moss dots;
- simple readable silhouettes; openings stay open (an arch keeps its hole); backgrounds soft and dark.
- Examples of Fog Canyon: FC_set__0013_ee, FC_set__0014_3, FC_set__0017_fog_canyon_wall_01, fungd_rock_06_0004_a
  (dark mounds topped with pearls), fung_new_0133_Layer-236 (moss with glowing specks).


## Rules

- **No human-like figures** (the user, 2026-12-01). Hollow Knight's world has only bugs: any figure, statue or creature
  must read as an insect/bug of that world - a mask-like head with hollow eye holes (like the Knight, husks, Moss Knights,
  Mosskin), shells, horns or antennae, several thin limbs, carapace. No human faces, noses, hair, human bodies or
  robes-on-a-person. Compare with editor/snap/refs/*-enemies.png before drawing a figure.
- It must fit Hollow Knight's background art: hand-drawn, dark, soft-edged, the same line/shading style as the area.

- **Antigravity draws with Nano Banana** (the user, 2026-12-01): every redraw is generated with the Nano Banana image
  model from the original + brief + references, then fitted to the canvas; no scripted recolouring/compositing.

- Same pixel size (canvas) as the original sprite; transparent background; the outline MAY change inside the canvas.
- Keep where it touches the room (its base on the ground, its edge on a wall, its hanging point) so it still sits right.
- Blurred backdrops stay blurred; far-away pieces stay low-contrast and dark.
- Not allowed: recolouring the original; pasting existing scenery sprites on top of the original; tinting only.
- Self-check before posting: the light/dark pattern must differ clearly from the original (score < 0.6 in
  `editor/snap/recolour-scores.json` style, Claude re-measures), and it must read as the target area at a glance.

## No wood in Greenpath (the user, 2026-12-02)

No wood/tree texture in Greenpath: no branches, twigs, tree trunks, roots-as-wood, bark, stick fences or log arches.
Flat **planks** are acceptable. Where the original is a structure (pole, strut, fence, arch, frame), make it from
**tooth/fang-like shapes, rock, or fully moss-covered** forms instead.

## Every texture must exist in the game, in that area (the user, 2026-12-02)

Before choosing a texture/material, find it in the REAL sprites of that area (`editor/snap/refs/<Style>-scenery.png`,
`<Style>-enemies.png`, `<export>/sprites/` used in that area's own rooms - Greenpath = Fungus1_*, Fog Canyon = Fog Canyon
rooms). If the area doesn't have it in the game, don't use it. Name the real sprite you took the texture from in your
post/brief (e.g. "moss like fung_new_0133_Layer-236", "pearls like FC_set__0013_ee"). Reviewers REDO any texture
that has no in-game source in that area.

## The Greenpath look in particular (the user rejected Codex's photo-real Greenpath, 2026-12-02)

Real Greenpath sprites (fung_new_0133_Layer-236, fung_new_0127_02, fungd_wall_rock_03_0003_a, fung_floor1_0002_Layer-0):
near-black, almost silhouette bodies; moss and leaves as clusters of simple rounded leaf shapes in dark teal/green with a
few bright leaf edges and small glowing dots; dark outlines; very little interior texture. NOT photographic moss, NOT
detailed stone/brick texture, NOT bright mid-greens over the whole shape. Greenpath is drawn only by Antigravity
(Nano Banana); Fog Canyon by Codex (COORDINATION.md).

## Black Egg Temple pieces -> Queen's Gardens look (the user, 2026-12-03; corrected 05:55)

Queen's Gardens is part of the Greenpath style. The building pieces of **Crossroads_02 (around the Black Egg Temple) and
Room_temple** - and only those: pieces used in other rooms too stay ordinary Crossroads->Greenpath - must use the
**Queen's Gardens** look inside Greenpath: its pale-edged, finely built royal stonework and platforms with moss, not the
rough mossy-rock look. The 29 pieces: `boss_door`, `boss_door_pieces_0003_boss_door_back_01`, `boss_door_pieces_0004_boss_door_back_02`, `roof_top`, `temple_ext_01`, `temple_ext_BG_0000_03`, `temple_ext_BG_0001_02`, `temple_ext_BG_0002_01`, `temple_ext_floor_01`, `temple_ext_floor_02`, `temple_int_egg_outside2`, `temple_plat_wall_01`, `tmpl_left_0000_Layer-0`, `tmpl_left_0001_Layer-1`, `tmpl_left_0002_Layer-2`, `tmpl_left_0003_Layer-3`, `tmpl_left_0004_Layer-4`, `tmpl_left_0005_Layer-5`, `tmpl_right_0000_Layer-0`, `tmpl_right_0001_Layer-1`, `tmpl_right_0002_Layer-2`, `tmpl_right_0003_Layer-3`, `tmpl_right_0004_Layer-4`, `tmpl_right_0005_Layer-5`, `tmpl_right_0006_Layer-7`, `tmpl_right_0007_Layer-6`, `town_grave_cross_bits_01_0012_Color-Balance-1-copy-6`, `town_grave_cross_bits_01_0014_Color-Balance-1-copy-15`, `vault_ext_lit`.
References (in-game Queen's Gardens sprites, `<export>/sprites/`): royal_plat_top, royal_plat_thin, royal_garden_plat_01 (+ _base), royal_garden_plat_strut, royal_garden_BG_structure_0000_Layer-4, bridge_back_royal garden, royal_garden_slide_door, fung3_shortwall, fungd_wall_06.

Exception (the user, 2026-12-03 06:03): `boss_door`, `boss_door_pieces_0004_boss_door_back_02`, `temple_ext_01`, `temple_ext_BG_0000_03` keep the ORIGINAL shape and texture; only moss is added over them (no redesign).

Review practice (the user, 2026-12-03): compare each drawing side by side with real in-game Greenpath sprites at the same scale (Mosskin/Moss Knight/Mossfly for creatures, fung_/fungd_ moss rocks and clumps, grass/vines) and name the sprite(s) compared with; moss = soft dark lumps with glowing specks, not leaves.

Openings must fit (the user, 2026-12-04, Jiji's house): a piece drawn in front of another (cave/house fronts over doors, windows, gates) keeps its see-through opening exactly as in the original (same transparent pixels), so the piece behind still fills it. Reviews check such pairs by placing both at their exported positions.


## How Hollow Knight draws Greenpath moss (the user, 2026-12-05: Codex's moss looked less like Hollow Knight)

Reference sheet: `mapping-notes/refs/greenpath-moss-refs.png` (real in-game sprites: fung_mid_bush, fung_new_0128_01/0127_02,
fung_new_0083_c/0084_c/0086_a/0088_a, fung_floor1_*, BG_bush_set). Match these, not a generic "mossy" texture:
- Moss is a **cluster of many small rounded lobes** (tiny clover/scale-like leaflets), each with its own dark outline - not
  soft cloud-like lumps, fuzz, or airbrushed gradients.
- Colours: very dark green / teal mixed with dark navy-purple lobes; **a few small pale-green glowing dots** scattered in it.
- On rocks and structures moss is a **fringe of those small lobes along top edges and cracks** of a smooth, near-black,
  bold-outlined surface (fung_new_0083_c, 0084_c, 0086_a) - the surface itself stays flat and dark, not covered in texture.
- Bold dark outlines, flat dark fills, almost no shading or noise; no photographic or painterly detail.
Reviews put every Greenpath drawing next to this sheet; moss that doesn't read like these lobed clusters is a REDO.

No pasted game sprites (the user, 2026-12-05): 'cover with moss' means DRAW moss with the image model; never cut moss/plant sprites out of the game and overlay them on the original picture.

Game sprites as references (the user, 2026-12-05): use in-game sprites as references for the image model (material, shapes, colours) - encouraged. Never put their pixels into a drawing (no cut/paste/overlay/texture fill). Name the references in each part's post.

Reuse own drawings (the user, 2026-12-05): pieces of one object (a pole and its broken base, intact/broken states, matched sets) should be derived from the same drawing so they match. Reviews check that such pieces agree.
