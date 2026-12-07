# What the user's own mappings teach (ground truth for the study)

Source: the user's **locked** cells in style-map.json (683 Crossroads -> Fog Canyon rows, 2026-12-06), plus what the user
said on 2026-12-06. **The user's words win over the cells:** "my mappings in the editor are not polished" (2026-12-06
09:20). The locked cells show the user's *method* (compose from game sprites, pick by role), but single cells can be
unfinished. When a proposal disagrees with a locked cell:
- say so in the proposal, with the reason;
- follow the user's stated rules (this file) over the cell;
- if neither settles it, keep the locked cell.

**Locks are not rules (the user, 2026-12-06 ~16:45):** "my locks are not the rules, feel free to unlock whenever you
think the mapping was unreasonable." A lock means "the user was happy enough at the time", not "never touch". When the
analysis shows a locked cell is unreasonable (e.g. `temple_int_stone` locked to a Greenpath plant inside the Archives
temple), unlock and remap it, after a backup, and record the cell and the reason in the group record. Drafted by Claude; every agent
checks it in DISCUSSION.md D-002 (add what you see, correct what's wrong).

## 1. Compose from game sprites first, draw last

- Of 1,157 picture placements in the 683 locked Fog Canyon cells, **only 101 are imported drawings** (82 distinct); the
  rest are real game sprites. **199 cells pile several pieces** (`parts`: 474 extra placements, up to 21 in
  `stag_depot_0018_a`) so the pile takes the shape of the original object. (Counts by Codex, Antigravity, Cursor - D-002.) Example: Crossroads gate `Hallownest_Gate_0005_15` = Queen's Gardens sliding floor + `fungd_wall_01_r` +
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
- **Some things keep their own look everywhere** (72 locked Fog Canyon cells map to themselves):
  - Lifeblood / Joni pieces (`abyss_000x_blue_*`, `blue_door_*_blue_vine_*`, `joni_plinth_02_*`, `health_plant_*`);
  - functional signs and markers (`direction_sign_breakable_*`, `Lore_*_blocker_*`, `scatter-maps_*`, `shop_lamp_bug*`, `door_03`);
  - neutral shapes (`vine_01..04`, `large_blob_*`, `small_blob_*`, `sil_break_wall_01`, corpse pieces);
  - roofs `roof_01`, `roof_03..06`, `roof_01_flip`, `roof_top`, `cliff_roof`.

  Not all roofs stay: `roof_02` -> `roof_03`, `roof_07` -> `fungd_roof_vine_01`. `tut_land_floor_0000_04` stays, its
  siblings `0001..0003` become fog rock.
- Sprites may come from **any** style when the role fits: the locked Fog Canyon cells also use Greenpath (`fung_new`,
  `fung_floor_03`), City (`ruin_layered_0035`), Abyss/Ancient Basin and Resting Grounds (`mansion_grave_roots`) pieces.

## 2b. How a piece is fitted (D-002)

- **Fitting is part of the choice.** Of the 683 locked Fog Canyon cells:
  - 79% rotate, scale or move the piece;
  - 32% re-tone it (hue/sat/light - mostly darker and less saturated to match depth, e.g. `fall_top_04` light 0.45);
  - 44 cells crop a slice out of a larger sprite (`edges` -> the top 82% of `fungd_wall_02`, mirrored).

  So a candidate that needs a crop, a rotation and a darker tone is still a match. Only call something "needs drawing"
  when no crop, rotation, tone or pile can make it.
- **The same target piece serves several roles by orientation:** `ruind_roof_02` (a ledge trim) -> `FC_set__0014_3`
  rotated -178°; the same pearl edging trims platform tops elsewhere.
- **The visible shape and the solid shape can come from different pieces:** `plat_float_01` = `fung_plat_float_09` (the
  solid stepping stone) + `FC_set__0014_3` (pearl edging that isn't solid).
- **Object families are judged together.**
  - Standing pole `pole_02` -> `fungd_plant_01` (composed), but its broken base `pole_02_base` -> a drawn
    `fc_pole_02_base`.
  - A family can mix game pieces and a drawing, as long as the intact and broken states fit each other.
- **One-way cells** (170 locked Fog Canyon cells): the replacement must not flow back into the source style.
- **Built look vs landmark look in the numbers:** locked Fog Canyon cells use Queen's Station / Queen's Gardens pieces
  254 times and Teacher's Archives pieces only 3 times (`Mines_Layered_0017/18_a` -> lore machine, `stag_depot_0016_a`
  -> `temple_fence`). The common royal look is for ordinary building; the Archives look is kept for the unique building.
- ~~A landmark's ground is terrain~~ **Withdrawn (the user, 2026-12-06 09:20):** "my mappings in the editor are not
  polished, and I intended to make the black temple to be in teacher's archive style in fog canyon style while the current
  mapping hasn't accomplished that." The locked temple cells are unfinished work, not a rule.
  - **Black Egg Temple -> Fog Canyon = Teacher's Archives style**, for the building as a whole.
  - The surrounding cave rock (ordinary shell rock of `Crossroads_02`) can still follow the wild terrain mapping.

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

## 5. What the user's category moves teach (category editor, 2026-12-06 22:25-23:00; 55 moves)

The user re-sorted sprites by **what they look like and do in the scene**, not by their atlas set. Follow these for
new labels:
- **Breakable walls go with breakable floors.** `ancient_wall_cliffs`, `break0000`, `ancient_wall_pieces_0000_a_slug`
  -> Breakable and collapsing floors. The leaf now means "breakable terrain" (rename pending, D-031).
- **Arched recesses and niches are windows**: `fung_new_0137/0139/0140` (+ `_broken`). The curved jamb
  `fung_new_0138` is an entrance.
- **Carved wall blocks with an arch cut are arches**: `fungd_wall_01`, `fungd_wall_01_r`, `fungd_wall_03`.
- **Room backdrops are distant land, not walls**: `cd_room_BG_01/02`, the well shaft `cd_BG_well_shaft`,
  `well_extension_0001_1`, `fung_acid_bg_01`.
- **Entrances (D-030):** `cd_broken_wall`, `tut_wall_l_0007_02/0008_01`, `queen_0014_a`. **Entrance backgrounds:**
  `cell_BG`, `Ouiji_Cave_0014_ouiji_ext_door_int`.
- **Ribbed shell-like rock lobes are shell and egg clusters**, not loose rock: the `cliffs_layered_02_*` set,
  `roll_rock_04`, `rocks_FG_03`, `tut_rocks_*`.
- **Brick well frames are rock walls** (`cd_well_brick_l/r`, `well_bricks_r`). A tilted masonry slab and a broken
  highway end are loose rock (`Hallownest_Gate_0016_04`, `cd_highway_break_front_01`).
- Smaller fixes: `queen_0013_a` and `ruins_resting_extra_bits_0066` -> cave roofs; `fung_new_0090_d` -> cave roofs;
  `stag_depot_0027_a` -> built floors; the Nightmare Lantern's rubble -> Grimm tent.
- **(23:20-23:28, 100 more moves) Whole building exteriors are Buildings, landmarks included.**
  - The user moved into Buildings > Houses: the Black Egg Temple dome and far copies (`temple_ext_*`), the No Eyes
    temple facade, Unn's shelter dome, the nailmaster hut exterior, the Dirtmouth Stag Station, and all Dirtmouth houses
    and skyline.
  - Interiors split into Interior back walls / Interior foreground frames.
  - The temple's entrance column is an Entrance; its first horn panel is an Entrance background.
  - So D-033 goes further than drafted: a landmark's building shell also goes by its job (a building). The area keeps
    the landmark. Its equivalence group (area x Houses) still maps landmark to landmark (Black Egg Temple -> Teacher's
    Archives / No Eyes temple).
