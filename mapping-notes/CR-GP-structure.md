# T-001: Crossroads -> Greenpath, structure (Claude, 2026-12-01)

Scope: the rules the reskin uses for Crossroads pictures in Walls, Floors, Roofs & ceilings, Platforms, Pillars & arches
(210 sources, 12,882 objects in Crossroads-style rooms). Method: for each source and target, its job in the rooms (on top of
a floor line, along a wall line, under a ceiling line - measured on the Terrain colliders), shape (width/height),
solidity, size, tone; flagged rows were looked at side by side at true scale (`editor/snap/t001/sheet1.png`, `sheet2.png`).
Changes are **directional rows** "Cr→Gr <source>" at the top of style-map.json: Crossroads picture -> Greenpath picture
(one-way, uniformly scaled to the source's visible size, centred on it), so only Crossroads -> Greenpath changes.
Renders before/after: `editor/snap/t001/ba.png` (Crossroads_13 wall edges, Crossroads_01 roofs, King's Pass rock walls,
Cliffs_03).

## Changed (21)

| source | objects | was | now | fit | why |
|---|---|---|---|---|---|
| `wall_01` | 424 | `fung_acid_water_BG_02_0003_a` | `fungd_wall_rock_03_0003_a` | height | wall edge strip -> Greenpath wall edge strip (was a bush / pebbles / floor strip on its side) |
| `wall_07_0001_03` | 252 | `fung_acid_water_BG_02_0005_a` | `fungd_wall_rock_03_0003_a` | height | wall edge strip -> Greenpath wall edge strip (was a bush / pebbles / floor strip on its side) |
| `wall_07_0003_01` | 200 | `fung_acid_water_BG_02_0003_a` | `fungd_wall_rock_03_0003_a` | height | wall edge strip -> Greenpath wall edge strip (was a bush / pebbles / floor strip on its side) |
| `wall_08_0002_02` | 171 | `ar_0003_acid_rocks` | `fungd_wall_rock_03_0003_a` | height | wall edge strip -> Greenpath wall edge strip (was a bush / pebbles / floor strip on its side) |
| `wall_08_0000_04` | 146 | `fung_floor1_0002_Layer-0` | `fungd_wall_rock_03_0003_a` | height | wall edge strip -> Greenpath wall edge strip (was a bush / pebbles / floor strip on its side) |
| `wall_02_r` | 93 | `fung_new_0083_c` | `fungd_wall_rock_03_0001_a` | height | small wall rock -> small Greenpath wall rock (was boulders 2.2x too wide) |
| `cd_big_roof_0006_01` | 333 | `fungd_roof_vine_01_0004_a` | `fung_big_roof_0003_a` | width | roof slab with stalactites -> Greenpath big roof with hanging vines (was one vine clump) |
| `cd_big_roof_0004_03` | 202 | `fungd_roof_vine_01_0001_a` | `fung_big_roof_0000_a` | width | roof slab with stalactites -> Greenpath big roof with hanging vines (was one vine clump) |
| `cd_big_roof_0001_06` | 159 | `fungd_roof_vine_01_0001_a` | `fung_big_roof_0000_a` | width | roof slab with stalactites -> Greenpath big roof with hanging vines (was one vine clump) |
| `cd_big_roof_0000_07` | 126 | `fungd_roof_vine_02_0003_a` | `fung_big_roof_0000_a` | width | roof slab with stalactites -> Greenpath big roof with hanging vines (was one vine clump) |
| `tut_wall_l_0000s_0000_Color-Balance-1-copy-9` | 78 | `fung_new_0129_Layer-240` | `fung_new_0020_Layer-328` | area | solid rounded rock wall -> solid Greenpath rock slab (was a see-through bush) |
| `tut_wall_l_0000s_0001_Color-Balance-1-copy-7` | 53 | `fung_new_0133_Layer-236` | `fung_new_0023_Layer-325` | area | solid rounded rock wall -> solid Greenpath rock slab (was a see-through bush) |
| `tut_wall_l_0000s_0002_Color-Balance-1-copy-5` | 70 | `fung_new_0072_Layer-276` | `fung_new_0020_Layer-328` | area | solid rounded rock wall -> solid Greenpath rock slab (was a see-through bush) |
| `tut_wall_l_0000s_0003_Color-Balance-1-copy-3` | 60 | `fung_new_0132_Layer-237` | `fung_new_0020_Layer-328` | area | solid rounded rock wall -> solid Greenpath rock slab (was a see-through bush) |
| `tut_wall_l_0000s_0004_Color-Balance-1-copy` | 66 | `fung_mid_bush` | `fung_new_0020_Layer-328` | area | solid rounded rock wall -> solid Greenpath rock slab (was a see-through bush) |
| `tut_wall_r_0000_06` | 52 | `fung_new_0128_01` | `fung_new_0023_Layer-325` | area | solid rounded rock wall -> solid Greenpath rock slab (was a see-through bush) |
| `tut_wall_r_0002_04` | 51 | `fung_new_0126_03` | `fung_new_0023_Layer-325` | area | solid rounded rock wall -> solid Greenpath rock slab (was a see-through bush) |
| `tut_wall_r_0003_03` | 137 | `fungd_rock_11_0000_Layer-1` | `fung_new_0023_Layer-325` | area | solid rounded rock wall -> solid Greenpath rock slab (was a see-through bush) |
| `tut_wall_r_0004_02` | 34 | `ar_0003_acid_rocks` | `fung_new_0020_Layer-328` | area | solid rounded rock wall -> solid Greenpath rock slab (was a see-through bush) |
| `floor_rubble_01` | 69 | `fungd_rock_03_0001_Layer-1` | `floor_layered_0003_01_green` | width | floor rubble strip -> Greenpath floor strip (was a rock cluster) |
| `town_grave_cross_bits_01_0011_Color-Balance-1-copy-11` | 50 | `fung_new_0085_c` | `fungd_arch_back_02` | width | arch top piece -> Greenpath arch piece (was boulders) |

## Looked at, kept (4)

- `floor_stone_01` -> `floor_layered_0002_02_green` (412): same job (floor edge); Greenpath's floor strip is thicker (x1.7 high) - acceptable.
- `cd_archway_01` / `cd_archway_03` -> `fungus_temple_backwall_small` (126 / 82): architecture for architecture; the "job" flag is noise (big pieces touch several lines).
- `cd_big_roof_0005_02` -> `fungd_roof_vine_02_0003_a` (111): a single hanging piece for a hanging vine clump - fits.

## Flagged, not yet looked at (next pass; flags are partly noise for big pieces)

- `mid_wall_02_0001_03` -> `stagdoor_0002_Color-Balance-1-copy-7` (34): job ceil->floor
- `mid_wall_02_0002_02` -> `ancient_wall_pieces_0000_a_slug` (34): job ceil->floor
- `mid_wall_02_0003_01` -> `fungd_wall_rock_03_0000_a` (32): job ceil->wall
- `roof_02` -> `fungd_roof_vine_02_0005_a` (31): job wall->floor; size 0.47x2.17; shape 3.0->0.6; solid 0.8->0.37
- `rocks_right_left_BG_01` -> `BG_vines_0017_b` (29): job wall->floor
- `cd_archway_04` -> `fungus_temple_backwall_small` (28): job floor->wall; size 2.15x1.02; shape 1.2->2.5
- `cd_floor_highway_05` -> `floor_layered_0002_02_green` (28): job wall->floor
- `stag_door_side_0000_stag_door_outside5` -> `fung_floor_03` (27): job floor->wall
- `stag_door_side_0001_stag_door_outside4` -> `fung_floor1_0001_Layer-2` (27): job ceil->floor
- `town_floor_02` -> `floor_layered_0000_04_green` (23): job floor->free
- `pole_09` -> `fung_bench_pole` (18): job ceil->wall
- `tut_wall_l_0003_06` -> `stone_wall_mid` (18): job floor->ceil
- `pole_02` -> `fung_new_0146_Layer-222` (17): job ceil->floor
- `floor_rubble_02` -> `fung_FG_03` (16): job wall->ceil
- `cd_pillar_01` -> `fung_new_0139_Layer-230` (16): job floor->ceil
- `rocks_right_left_BG_03` -> `fung_new_0132_Layer-237` (16): job wall->ceil
- `left_pillar` -> `fung_new_0138_Layer-231` (15): job wall->ceil
- `pole_05` -> `fung_bench_pole` (13): job ceil->wall
- `ancient_wall_pieces_0000_a` -> `ancient_wall_pieces_0000_a_slug` (12): job wall->floor
- `ancient_wall_pieces_0001_Color-Balance-1-copy` -> `fung_new_0043_Layer-305` (12): job floor->free; size 0.91x1.85; shape 3.7->1.8; solid 0.56->0.25
- `hot_spring_layers_0075_01-copy-64` -> `BG_bush_set` (12): job floor->wall
- `tut_wall_l_0008_01` -> `fung_new_0123_Layer-244` (12): job floor->wall
- `well_bricks_r` -> `floor_layered_0003_01_green` (11): job wall->floor; size 0.54x1.02
- `mines_additions_03_0002_a` -> `fung_plat_float_05` (10): size 1.01x2.10; shape 3.7->1.8; solid 0.86->0.55
- `ancient_wall_pieces_0002_a` -> `fung_new_0085_c` (9): shape 0.8->1.6
- `ancient_wall_pieces_0005_Color-Balance-1-copy-9` -> `stone_wall_mid` (9): job floor->ceil; size 0.39x1.91; shape 2.3->0.5
- `dunes_0000_a` -> `cd_bridge_collapse_02` (9): job floor->free
- `dunes_0005_a` -> `cd_bridge_collapse_02` (9): job wall->free
- `pole_06` -> `fung_pillar_wall_0002_1` (9): job ceil->floor
- `cd_floor_highway_06` -> `slug_floor` (8): job ceil->wall
- `dunes_0002_a` -> `cd_bridge_collapse_02` (8): job wall->free
- `cd_well_brick_l` -> `fung_floor1_0002_Layer-0` (7): job wall->floor
- `pole_08` -> `elev_wall` (6): job ceil->floor
- `town_grave_cross_bits_01_0030_Color-Balance-1-copy-26` -> `fung_new_0070_Layer-278` (6): job wall->ceil
- `wd_floor_02` -> `fung_floor_03` (6): job floor->wall
- `ancient_wall_pieces_0008_Color-Balance-1-copy-15` -> `stone_wall_mid` (5): job wall->ceil
- `big_arch_full` -> `ruin_add_girder` (4): job wall->floor; solid 0.62->0.23
- `big_arch_half` -> `ruind_bridge_roof_02` (4): job wall->floor
- `ruind_roof_02` -> `roof_03` (4): job floor->ceil
- `wd_pole_04` -> `elev_wall` (4): job ceil->floor
- `break_wall_ancient_variant` -> `fungd_wall_rock_03_0003_a` (3): job floor->wall
- `cd_arch_01` -> `fungus_temple_backwall_small` (3): job ceil->wall; size 1.02x0.24; shape 0.6->2.5
- `hot_spring_layers_0073_01-copy-61` -> `fungus_temple_backwall_small` (3): job floor->wall
- `ruin_layered_0096_Layer-115` -> `fung_new_0065_Layer-293` (3): job floor->ceil
- `cd_broken_wall_FG` -> `fung_big_roof_0000_a` (2): job floor->wall
- `dunes_0001_a` -> `cd_bridge_collapse_02` (2): job floor->free
- `rock__break_floor` -> `fung_new_0126_03` (2): job wall->ceil
- `ruind_overhang_l` -> `BG_bush_set` (2): job floor->wall
- `town_grave_cross_bits_01_0006_Color-Balance-1-copy-7` -> `fung_new_0089_a` (2): job floor->wall
- `town_step_01` -> `fung_FG_03` (2): job wall->ceil
- `tut_door_large_0006_05` -> `fung_new_0139_Layer-230_broken` (2): job floor->free
- `tut_land_floor_0000_04` -> `floor_layered_0000_04_green` (2): job floor->free
- `cd_broken_wall` -> `fungd_wall_rock_03_0002_a` (1): job floor->wall
- `cd_archway_01_broken` -> `fungus_temple_backwall_small` (1): job floor->wall
- `hot_spring_layers_0058_01-copy-32` -> `floor_layered_0001_03_green` (1): job wall->floor
- `town_extra_rock` -> `fung_floor1_0000_Layer-1` (1): job ceil->floor
- `town_grave_cross_bits_01_0007_Layer-26` -> `BG_bush_set` (1): job floor->wall
- `town_grave_cross_bits_01_0008_Color-Balance-1-copy-17` -> `BG_bush_set` (1): job floor->wall
- `town_grave_cross_bits_01_0010_Color-Balance-1-copy-12` -> `slug_floor` (1): job floor->wall
- `town_grave_cross_bits_01_0015_Color-Balance-1-copy-16` -> `fung_bench_pole` (1): job floor->wall
- `town_grave_cross_bits_01_0016_Color-Balance-1-copy-10` -> `green_path_lore_tabs_0002_2` (1): job floor->ceil
- `tut_door_large_0006_TOWN` -> `fung_new_0139_Layer-230_broken` (1): job floor->free
- `well_extension_0000_2` -> `crumble_floor_fungus` (1): job floor->wall
- `joni_plinth_02_0000_3` -> `no_eyes_plinth` (1): job floor->ceil
- `town_grave_cross_bits_01_0001_Layer-1` -> `BG_vines_0015_c` (1): size 0.68x2.20; shape 3.8->1.2
- `town_layered_0023_14` -> `BG_vines_0007_g` (1): job wall->floor; size 0.89x2.68; shape 14.3->4.7; solid 0.81->0.51

## No acceptable Greenpath picture (sent to Antigravity, T-004)

Dirtmouth's buildings and other one-off structures stay unchanged in Greenpath rooms (list in MESSAGES.md).

## T-003 (2026-12-01 04:51)

Codex's review applied/answered - see the end of `reviews/T-002-CR-GP-structure.md`.
