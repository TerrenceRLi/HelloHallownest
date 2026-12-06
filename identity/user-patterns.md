# What the user's own mappings teach (ground truth for the study)

Source: the user's **locked** cells in style-map.json (683 Crossroads -> Fog Canyon rows, 2026-12-06), plus what the user
said on 2026-12-06. Locked = the user is satisfied. When a proposal in this study disagrees with a locked mapping, the
locked mapping wins - write the disagreement down as a question, never as a correction. Drafted by Claude; every agent
checks it in DISCUSSION.md D-002 (add what you see, correct what's wrong).

## 1. Compose from game sprites first, draw last

- Of ~1150 pictures used in the locked Fog Canyon cells, **only ~100 are imported drawings**; the rest are real game
  sprites, very often **several pieces piled into one cell** (`parts`, 473 cells) so the pile takes the shape of the
  original object. Example: Crossroads gate `Hallownest_Gate_0005_15` = Queen's Gardens sliding floor + `fungd_wall_01_r` +
  `fungd_wall_side_01` + mask/shadow pieces (`Tut_msk_06`, `msk_station`, `msk_generic_soft`).
- Black shadow/mask sprites (`msk_*`, `Tut_msk_*`, `black_solid`) are used as **shaping tools**: to darken, cut and
  silhouette a pile so it reads as one object.
- The user discarded most of Codex's Fog Canyon drawings: they did not follow Hollow Knight's own style, nor the object's
  role in the scene. A drawing is only right where composing can't do it: a cracked archway, a broken base, and
  **signature buildings** (Dirtmouth houses) - those must be redrawn.

## 2. Choose by identity and role, not by look

- **Artificial structures -> the target area's most natural building style.** Crossroads pillars and brick walls look
  built, not like random rock, so the user used Fog Canyon's natural building style - the **Queen's Station** look, which
  is the same as **Queen's Gardens** in the Greenpath style. So many Fog Canyon cells use Queen's Gardens pillar/wall
  sprites (`fungd_wall_02`, `single_arch`, `fung_separate_support`, `fung_small_arch`, `arch_cap`, `royal_plat_top`,
  `garden_sliding_floor`) instead of the purple-stone drawings.
  - Example: grave-cross bits `town_grave_cross_bits_01_0012..15` = `fungd_wall_01` x2 + `fungd_wall_02` x3 +
    `fung_mask_01`.
  - Example: stag depot pieces = `single_arch` + `fungd_wall_02_r` + masks.
- **Objects that would not exist in the target area get the target's object with the same job.** Fog Canyon has few
  poles, so the Crossroads poles (`pole_01..09`, lamp posts) became tall **plants and flower vases** of Queen's Gardens
  and Fog Canyon: `fog_canyon_plants_0009_4 / 0010_3 / 0011_2 / 0000_6`, `fungd_plant_01`.
- **Natural terrain -> the target's natural terrain set:**
  - Crossroads rock and egg clusters (`FG_eggs`, `floor_FG_rock`, `cliffs_layered`, `wall_08`) -> the Fog Canyon rock
    and bubble sets (`bubble_mid_set_*`, `FC_set__0012/0014`, `fungd_rock_05/06`, `fung_new_0126..0128`);
  - ceiling rocks (`roof_FG_rock_07/08`) -> the Fog Canyon rock pillars (`FC_set__0022..0024_fog_rock_pillar`);
  - foreground blurred plants and tufts -> `fog_canyon_bush_mid`, `fungd_plant_16/17`.
- **Importance matches importance** (the user's Black Egg Temple reasoning): a unique, important building in the source
  takes the target area's equally unique building style, not the common one.
  - Black Egg Temple -> Fog Canyon: **Teacher's Archives**, not the widespread Queen's Station / Royal Garden style.
  - Black Egg Temple -> Greenpath: the **No Eyes temple**, not Sheo's hut, Unn's shelter or the buildings by the toll
    bench.
- Things that are the same in both areas keep their sprite: `roof_01..06` -> the same roofs, `Lore_0004_blocker_02`,
  `scatter-maps`, `cliff_roof`, `tut_land_floor` stay.
- Sprites may come from **any** style when the role fits: the locked Fog Canyon cells also use Greenpath (`fung_new`,
  `fung_floor_03`), City (`ruin_layered_0035`), Abyss/Ancient Basin and Resting Grounds (`mansion_grave_roots`) pieces.

## 3. The areas inside a style ("area styles")

A style is not one material. Fog Canyon has at least these:
- wild Fog Canyon (bubbles, rock, plants);
- Queen's Station / Royal Garden building style (shared with Queen's Gardens);
- Teacher's Archives (unique, important).

Every style has such sub-areas. A mapping picks the sub-area whose role matches the source sub-area. The user combines
Fungal Wastes + Mantis Village into one style, and Royal Waterways + Isma's Grove into one style, keeping them as
separate area styles inside (identity/areas.md).

## 4. What the categories must do

The user scans many categories (Walls, Floors, Platforms, Roofs, Rocks & rubble, Bones & shells, Pillars & arches,
Buildings, Decorations) to find one wall piece, and near-identical sprites sit in different categories. Categories must
say **what the object is and what it does**, specifically: breakable poles, decoration poles, brick walls, brick floors,
road lights, stone walls, stone floors, hanging plants, plants, bushes, chains/vines, houses, fences, etc. Categories can
be nested and need not be on one level.
