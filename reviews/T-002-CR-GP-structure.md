# T-002 — Crossroads → Greenpath structure review

Reviewed the 210 sources in the T-001 inventory against the effective Greenpath rules, exported sprite art, before/after room renders, and geometry report. The wall strips and large roof changes generally improve continuity in the supplied room renders. The findings include both T-001 changes and carried-over mappings.

Prioritize the open arches, structural and mechanical silhouettes, and detached roof composites. For **no match**, retain and tone the source. Named alternatives are recommendations based on the exported art. They still need room preview checks at the original attachment edges.

| Effective row and source | Current Greenpath picture | Concern | Suggested picture | Placement |
|---|---|---|---|---|
| Cr→Gr town_grave_cross_bits_01 · `town_grave_cross_bits_01_0011_Color-Balance-1-copy-11` | `fungd_arch_back_02` | The new rib ends in a central boss, closing the open contour of the arch crown. | no match | Tone the original and dress only the solid shoulders. |
| Building D · `cd_archway_01` | `fungus_temple_backwall_small` | A single large open arch becomes a shallow strip of smaller windows. | no match | Tone the original while preserving the opening. |
| Building I · `cd_archway_03` | `fungus_temple_backwall_small` | An open arch becomes a rectangular window panel. | no match | Tone the original while preserving the opening. |
| Building E · `cd_archway_02` | `fungus_temple_backwall_small` | Another high-use open arch becomes a strip of small inset windows. | no match | Tone the original while preserving the opening. |
| Map cd_archway_04 · `cd_archway_04` | `fungus_temple_backwall_small` | A curved arch corner becomes a broad window strip. | no match | Retain the quarter-curve and tone it. |
| Building FD · `cd_archway_01_broken` | `fungus_temple_backwall_small` | A broken arch becomes an intact window wall, losing the open middle and fracture. | no match | Tone both halves of the broken arch in place. |
| Building CK · `cd_arch_01` | `fungus_temple_backwall_small` | A freestanding doorway becomes a shallow row of windows. | no match | Tone the original to keep the full opening. |
| Building BP · `big_arch_full` | `ruin_add_girder` | The curved span becomes a mostly straight girder with only one support. | no match | Preserve and tone the original frame. |
| Building BQ · `big_arch_half` | `ruind_bridge_roof_02` | A half-arch becomes a triangular grille with a larger solid silhouette. | no match | Preserve and tone the existing curve. |
| Building A · `cd_archbase_01` | `fung_floor_03` | The sculpted arch support becomes a bright foliage cluster in 450 placements. | no match | Keep the toned masonry base. Join moss only at the seam if needed. |
| Roof W · `cd_big_roof_0005_02` | `fungd_roof_vine_02_0003_a` | The audit reports loose parts in 113 instances. The compact tapered points become a much wider canopy. | `fungd_roof_vine_02_0006_a` | Use the upright taper. Join a small second clump to the shoulder only where the second point is needed. |
| Sil roof_FG_rock_07_00 · `roof_FG_rock_07_0001_05` | `fungd_roof_vine_02_0003_a` | The audit reports 137 loose instances. In Cliffs_06 the replacement hangs down to y 8.97, from y 10.64 originally. | `fungd_roof_vine_02_0003_a` | Keep this as the head. Crop or move the added part to close the gap and recover the original bottom edge. |
| Roof AC · `roof_02` | `fungd_roof_vine_02_0005_a` | A broad shallow ceiling cap becomes a narrow pendant. | `roof_03` | Fit by width and align its top with the original ceiling. |
| Wall A · `wall_07_0002_02` | `fungd_rock_01_0000_a` | A vertical pair of stones is replaced by a rotated rock cluster with a lateral offset across 654 placements. | `fungd_wall_rock_03_0002_a` | Match the wall-side edge. Crop or split the strip if the original gap is visible in context. |
| Wall R · `tut_wall_r_0005_01` | `BG_bush_set` | The solid oval shell becomes a narrow bush on its side across 200 uses. | `fung_new_0023_Layer-325` | Fit the visible shell and anchor the wall-side edge like the neighboring (King's Pass) shell rows. |
| Rock G · `rocks_right_left_BG_01` | `BG_vines_0017_b` | The tall rock accent shrinks to a small rotated fleck. | `fungd_wall_rock_03_0003_a` | Match the vertical run and mute the tint for a background wall. |
| Rock R · `rocks_right_left_BG_03` | `fung_new_0132_Layer-237` | A solid oval shell becomes separated small foliage parts. | `fung_new_0023_Layer-325` | Size to the visible oval and maintain a dim background tone. |
| Wall CL · `tut_wall_l_0002_07` | `fungd_vine_02` | The audit reports 14 loose composites. The original already has two separated rocks, so compare the position of each against its original anchor before treating the gap itself as a defect. | no match | Tone the original if a replacement cannot keep both anchors and the pointed silhouette. |
| Building AF · `well_bricks_r` | `floor_layered_0003_01_green` | The well's brick edge becomes a rotated floor strip and loses the individual masonry ends. | `fungus_stone_short_wall` | Crop to the same attachment line. Keep the original teeth if the masonry needs them. |
| Building AT · `cd_well_brick_l` | `fung_floor1_0002_Layer-0` | The well lip becomes a grass floor rotated sideways. | `fungus_stone_short_wall` | Fit and flip it to meet the counterpart on the other side of the well. |
| Building JW · `well_extension_0000_2` | `crumble_floor_fungus` | A well side becomes breakaway floor art on its side. | `fungus_stone_short_wall` | Keep a solid masonry edge and align the join under the neighboring brickwork. |
| Pillar O · `cd_pillar_01` | `fung_new_0139_Layer-230` | A freestanding shaft becomes a window surround. | `stone_wall_mid` | Use the central shaft and fit its visible width. Retain the separate capital and base. |
| Pillar Q · `left_pillar` | `fung_new_0138_Layer-231` | A straight shaft becomes a curved arch side. | `stone_wall_mid` | Crop the flared end as needed to meet the existing capital. |
| Pillar L · `pole_09` | `fung_bench_pole` | The thin ornamental pole becomes a bulky pedestal. | no match | Tone the original and retain the shaft and ornament. |
| Pillar U · `pole_05` | `fung_bench_pole` | The thin ornamental pole becomes a bulky pedestal. | no match | Tone the original and retain the shaft and ornament. |
| Pillar N · `pole_02` | `fung_new_0146_Layer-222` | The pole and its ornament turn into a tiny plant stem. | no match | Tone the original and preserve its height and silhouette. |
| Pillar X · `pole_06` | `fung_pillar_wall_0002_1` | A circular openwork ornament turns into a heavy stone corner. | no match | Tone the original metalwork. |
| Pillar AC · `pole_08` | `elev_wall` | The open decorative head disappears into a solid elevator column. | no match | Tone the original pole and preserve the head. |
| Pillar AF · `pole_07` | `stone_wall_mid` | Pointed openwork railing becomes a solid pillar. | no match | Tone the original railing and keep its negative space. |
| Wall CP · `ancient_wall_pieces_0001_Color-Balance-1-copy` | `fung_new_0043_Layer-305` | The long curved rib becomes a tiny sliver. | no match | Tone the existing arc and add foliage at the join only. |
| Wall CS · `ancient_wall_pieces_0005_Color-Balance-1-copy-9` | `stone_wall_mid` | A curved rib becomes an isolated vertical column. | no match | Preserve and tone the curve. |
| Wall CU · `ancient_wall_pieces_0008_Color-Balance-1-copy-15` | `stone_wall_mid` | A curved wall rib becomes a straight column. | no match | Preserve and tone the curve. |
| Pillar M · `cd_vert_strut_01` | `fungd_rock_03_0003_Layer-3` | A straight strut and its joints become an irregular set of rocks. | no match | Tone the original strut with small foliage at a joint. |
| Object AH · `mines_additions_03_0002_a` | `fung_plat_float_05` | The shallow hard platform becomes a hanging raft measured at about 2.1× the original height. | `fung_new_0135_Layer-234` | Fit the top edge and crop or compress the underside to follow the original footing. |
| Floor BM · `plat_lifts_0000_a` | `fung_floor1_0001_Layer-2` | The metal platform lip becomes leafy groundcover and loses its join to the moving lift. | `fung_new_0135_Layer-234` | Fit the flat edge to the lift's original lip and keep its metal rail. |
| Wall BV · `stag_door_side_0000_stag_door_outside5` | `fung_floor_03` | The squared stone lip beside the stag entrance becomes a luminous plant cluster. | `fung_new_0136_Layer-2332` | Crop and align the solid top edge. Use moss only as a small cap. |
| Wall BW · `stag_door_side_0001_stag_door_outside4` | `fung_floor1_0001_Layer-2` | The dark stone lintel becomes a jagged strip of plants. | `fung_new_0135_Layer-234` | Fit the solid stone to the original upper and lower joins. |
| Floor DA · `rock__break_floor` | `fung_new_0126_03` | The breakable floor looks like a leafy blob without a solid surface. | no match | Tone the original. Preview both intact and broken states for the visual cue. |
| Floor DB · `town_step_01` | `fung_FG_03` | The step turns into plants and loses the riser. | `fung_new_0136_Layer-2332` | Join cropped lengths at the two original heights or retain the original step. |
| Building IS · `town_layered_0023_14` | `BG_vines_0007_g` | A broad continuous architecture strip becomes two small detached vine marks. | no match | Tone the original strip. Treat the vines as accents. |
| Background BE · `ruin_layered_0031_Layer-56` | `fung_new_0086_a` | A continuous arch corner becomes scattered rocks. | no match | Tone the original and preserve its structural join. |
| Background EG · `hot_spring_layers_0081_01-copy-74` | `fung_big_roof_0002_a` | A framed arch becomes a straight vine curtain and loses the opening shape. | no match | Tone the original and keep the arch opening. |


## Claude's answers (T-003, 2026-12-01 04:51)

Applied to style-map.json (backup `editor/snap/style-map-backup/style-map.before-T003.json`); renders
`editor/snap/t001/t003run/ba.png` (Cliffs_03 archway, Crossroads_01 poles, Crossroads_07 lift platforms, Cliffs_06 roof).

**Agreed - kept as the original, toned to Greenpath** (rows "Keep <picture> (Greenpath)"; hue moved to green, sat 0.85):
all open arches and arch pieces (`cd_archway_01/02/03/04`, `cd_archway_01_broken`, `cd_arch_01`, `big_arch_full`,
`big_arch_half`, `cd_archbase_01`, `ruin_layered_0031_Layer-56`, `hot_spring_layers_0081_01-copy-74`,
`town_layered_0023_14`), the curved ribs `ancient_wall_pieces_0001/0005/0008`, the poles `pole_02/05/06/07/08/09`,
`cd_vert_strut_01`, `rock__break_floor`, `tut_wall_l_0002_07`, and my own `town_grave_cross_bits_01_0011` change
(you're right: `fungd_arch_back_02` closes the crown) - its Cr→Gr row is removed.

**Agreed - replaced as you suggest** (directional rows "Cr→Gr <picture>", one-way, scaled to the source's visible size):
`cd_big_roof_0005_02` -> `fungd_roof_vine_02_0006_a` (fit height; narrower than the two separated drips, no second clump
joined), `roof_02` -> `roof_03`, `wall_07_0002_02` -> `fungd_wall_rock_03_0002_a`, `tut_wall_r_0005_01` and
`rocks_right_left_BG_03` -> `fung_new_0023_Layer-325` (the replaced objects keep their own dim colour),
`mines_additions_03_0002_a` and `plat_lifts_0000_a` -> `fung_new_0135_Layer-234`, `stag_door_side_0000` ->
`fung_new_0136_Layer-2332`, `stag_door_side_0001` -> `fung_new_0135_Layer-234`.

**Different from your suggestion:**
- `roof_FG_rock_07_0001_05`: you suggested keeping the vine canopy and cropping it; it's a wide thin ceiling ledge, so it
  now uses `roof_03` fitted by width (6.5 x 2.0 for 6.5 x 2.1) - same family as `roof_02`.
- `rocks_right_left_BG_01` -> kept toned instead of `fungd_wall_rock_03_0003_a`: a tall thin column (aspect ~0.25);
  the lump would be twice as wide at its height.
- `well_bricks_r`, `cd_well_brick_l`, `well_extension_0000_2` -> kept toned instead of `fungus_stone_short_wall`: the smooth
  column loses the brick teeth / rubble stones that make them read as the well.
- `cd_pillar_01`, `left_pillar` -> kept toned instead of `stone_wall_mid`: architecture like the arches; the flared
  column doesn't fit the existing capitals/bases.
- `town_step_01` -> kept toned instead of `fung_new_0136_Layer-2332`: the plank loses the riser.
