# T-009: Crossroads -> Fog Canyon, structure (Claude, 2026-12-01 07:05)

Scope: Walls, Floors, Roofs & ceilings, Platforms, Pillars & arches - 233 sources with a rule (155 flagged). Dominant-use
rule (the user): Fog Canyon floor/roof edges are mostly the bubble strip `FC_set__0014_3` (plus Greenpath grass it borrows),
its wall faces are bubble stacks / moss mats - see `mapping-notes/dominant-pictures.md`. Sheets `editor/snap/t009/sheet1-2.png`,
renders `editor/snap/t009/run1/ba.png` (floors, Crossroads_21/42) and `run2/ba.png` (walls, Crossroads_13/01).

## Changed (20 rows "Cr→Fo <source>", one-way; floors joined side by side and top-aligned so the walk line stays)

| source | objects | was | now | how |
|---|---|---|---|---|
| `floor_layered_0003_01` | 855 | `fungd_rock_05_0000_a` | `FC_set__0014_3` | width, joined x2, top-aligned |
| `floor_layered_0002_02` | 800 | `FC_set__0012_1` | `FC_set__0014_3` | width, joined xauto, top-aligned |
| `floor_layered_0001_03` | 330 | `fungd_rock_06_0002_a` | `FC_set__0014_3` | width, joined xauto, top-aligned |
| `floor_layered_0003_01_green` | 127 | `fungd_rock_05_0000_a` | `FC_set__0014_3` | width, joined x2, top-aligned |
| `floor_layered_0002_02_green` | 113 | `FC_set__0012_1` | `FC_set__0014_3` | width, joined xauto, top-aligned |
| `floor_layered_0001_03_green` | 111 | `fungd_rock_06_0002_a` | `FC_set__0014_3` | width, joined xauto, top-aligned |
| `Corpse_Candle_0007_a` | 301 | `fungd_rock_05_0000_a` | `FC_set__0014_3` | width, joined xauto, top-aligned |
| `Corpse_Candle_0006_a` | 262 | `fungd_rock_06_0002_a` | `FC_set__0014_3` | width, joined xauto, top-aligned |
| `Corpse_Candle_0005_a` | 260 | `fungd_floor_01` | `FC_set__0014_3` | width, joined xauto, top-aligned |
| `Corpse_Candle_0004_a` | 169 | `fungd_rock_06_0000_a` | `FC_set__0014_3` | width, joined xauto, top-aligned |
| `cd_big_roof_0001_06` | 159 | `station_BG` | `FC_set__0015_fog-canyon-roof` | width, joined x2 |
| `wall_01` | 424 | `FC_set__0023_fog_rock_pillar_02` | `bubble_mid_set_0002_2` | height |
| `wall_07_0003_01` | 200 | `bubble_mid_set_0002_2` | `bubble_mid_set_0002_2` | height |
| `wall_08_0001_03` | 177 | `FC_set__0024_fog_rock_pillar_01` | `bubble_mid_set_0002_2` | height |
| `wall_08_0000_04` | 146 | `fungd_rock_06_0003_a` | `bubble_mid_set_0002_2` | height |
| `wall_02_r` | 93 | `fungd_rock_05_0000_a` | `bubble_mid_set_0003_1` | area |
| `pole_10` | 143 | `fung_new_0065_Layer-293_base` | `fungd_pole_back` | height |
| `town_grave_cross_bits_01_0009_Color-Balance-1-copy-13` | 100 | `FC_set__0024_fog_rock_pillar_01` | `fungd_pole_back` | height |
| `floor_rubble_01` | 69 | `fungd_rock_06_0002_a` | `FC_set__0014_3` | width, joined xauto, top-aligned |
| `highway_flat_piece` | 64 | `FC_set__0017_fog_canyon_wall_01` | `FC_set__0014_3` | width, joined xauto, top-aligned |

## Kept as the original, toned to Fog Canyon (2)

- `cd_archbase_01` (450): Fog Canyon uses this very picture on its own ceilings (20 uses).
- `tut_wall_l_0000s_0000_Color-Balance-1-copy-9`: a big dark dome silhouette; the rock strip it became lost its shape.

## Looked at, kept

Already fine: `floor_layered_0000_04` and `highway_01_layered_0001/0002` -> `FC_set__0014_3`; `wall_08_0003_01` -> `bubble_mid_set_0003_1`;
`cd_big_roof_0004_03` -> `FC_set__0015_fog-canyon-roof`; `cd_archway_01/02` -> `fungd_wall_03`; `floor_stone_02`, `attic_0004_5`,
`highway_01_layered_0003/0004` -> `fungd_floor_01`; self-toned edge strips (`wall_07_000x`, `floor_stone_01`) from the hazard/edge fix.

## Flagged, not looked at individually

- `roof_FG_rock_07_0002_04` -> `fungd_rock_06_0003_a` (143): job floor->wall; size 0.45x0.82
- `cd_archway_02` -> `fungd_wall_03` (107): job wall->ceil
- `floor_stone_02` -> `fungd_floor_01` (78): job wall->floor
- `attic_0004_5` -> `fungd_floor_01` (68): job wall->floor
- `tut_wall_r_0001_05` -> `fungd_rock_06_0002_a` (63): size 2.27x0.41; shape 0.6->3.6
- `tut_wall_l_0000s_0001_Color-Balance-1-copy-7` -> `fungd_wall_02` (53): job floor->wall; size 0.50x0.70
- `floor_rubble_FG_03` -> `fungd_rock_06_0001_a` (53): job floor->wall
- `tut_wall_r_0000_06` -> `fungd_rock_06_0001_a` (52): size 2.42x0.33; shape 0.4->3.1
- `town_grave_cross_bits_01_0011_Color-Balance-1-copy-11` -> `fungd_wall_01` (50): job floor->wall
- `floor_rubble_FG_02` -> `fungd_rock_06_0002_a` (45): job floor->wall
- `floor_rubble_FG_01` -> `fungd_rock_06_0000_a` (41): job floor->wall; shape 2.8->1.4
- `plat_float_01` -> `fungd_rock_06_0004_a` (41): job floor->wall
- `highway_02_layered_0003_01` -> `fungd_rock_05_0000_a` (41): job floor->free; solid 0.88->0.5
- `cd_bone_wall_0005_01` -> `fungd_wall_03` (39): job wall->ceil
- `highway_02_layered_0001_03` -> `fungd_rock_06_0004_a` (39): job floor->wall; size 1.94x1.67
- `highway_02_layered_0002_02` -> `fungd_rock_06_0004_a` (36): job floor->wall; size 1.74x1.44
- `mid_wall_02_0001_03` -> `FC_set__0024_fog_rock_pillar_01` (34): job ceil->floor
- `mid_wall_02_0002_02` -> `FC_set__0024_fog_rock_pillar_01` (34): job ceil->floor
- `mid_wall_02_0003_01` -> `bubble_mid_set_0002_2` (32): job ceil->wall
- `plat_float_02` -> `FC_set__0013_ee` (31): job floor->wall
- `plat_float_05` -> `fungd_rock_06_0003_a` (31): job floor->wall
- `roof_02` -> `FC_set__0015_fog-canyon-roof` (31): job wall->floor
- `stagdoor_0003_Color-Balance-1-copy-5` -> `fungd_wall_02` (30): job floor->wall; size 0.64x0.47
- `pole_01` -> `FC_set__0024_fog_rock_pillar_01` (29): job ceil->floor
- `rocks_right_left_BG_01` -> `FC_set__0024_fog_rock_pillar_01` (29): job wall->floor; size 0.52x0.48
- `fung_floor1_0002_Layer-0` -> `fungd_rock_06_0000_a` (28): job floor->wall; shape 3.5->1.4
- `cd_archway_04` -> `fungd_wall_03` (28): job floor->ceil; size 1.96x1.81
- `pole_04` -> `FC_set__0023_fog_rock_pillar_02` (27): job ceil->floor
- `highway_02_layered_0000_04` -> `fungd_floor_01` (27): size 1.43x0.55; shape 1.7->4.4
- `ruins_struts_0001_ruin_strut` -> `FC_set__0024_fog_rock_pillar_01` (25): job ceil->floor; shape 0.1->0.3
- `plat_float_03` -> `fungd_rock_06_0004_a` (23): job floor->wall
- `fung_floor1_0001_Layer-2` -> `fungd_rock_06_0002_a` (22): job floor->wall
- `tutorial_poles_0003_b1` -> `fungd_wall_02` (20): job ceil->wall
- `pole_09` -> `fungd_rock_06_0003_a` (18): job ceil->wall; size 1.09x0.22; shape 0.4->1.8
- `rocks_right_left_BG_02` -> `fog_canyon_plants_0011_2` (18): job wall->ceil; solid 0.75->0.32
- `tut_wall_l_0003_06` -> `fungd_rock_06_0004_a` (18): job floor->wall; size 0.60x0.31
- `pole_02` -> `fungd_wall_02` (17): job ceil->wall; shape 0.2->0.3
- `ancient_wall_pieces_0003_Color-Balance-1-copy-5` -> `fungd_rock_07_0002_Layer-2` (17): job floor->wall
- `stagdoor_0002_Color-Balance-1-copy-7` -> `FC_set__0024_fog_rock_pillar_01` (17): job ceil->floor
- `tut_wall_l_0007_02` -> `fog_canyon_bush_mid` (17): job floor->wall; size 1.73x0.90
- `floor_rubble_02` -> `fungd_floor_01` (16): job wall->floor
- `cd_pillar_01` -> `fungd_wall_02` (16): job floor->wall
- `stagdoor_0004_Color-Balance-1-copy-9` -> `fungd_pole_back` (16): size 0.49x0.83
- `tutorial_poles_0008_a` -> `fungd_wall_02` (16): job ceil->wall
- `ancient_wall_pieces_0004_Color-Balance-1-copy-7` -> `fungd_rock_06_0000_a` (15): job floor->wall; size 0.61x1.83; shape 4.1->1.4
- `left_pillar` -> `FC_set__0024_fog_rock_pillar_01` (15): job wall->floor
- `plat_lifts_0004_a` -> `fungd_rock_05_0000_a` (14): job floor->free; size 0.41x0.53
- `tut_wall_l_0002_07` -> `fungd_rock_06_0003_a` (14): job floor->wall; size 0.86x0.31; shape 0.6->1.8
- `pole_03` -> `FC_set__0024_fog_rock_pillar_01` (13): job ceil->floor
- `pole_05` -> `fungd_wall_02` (13): job ceil->wall
- `ancient_wall_pieces_0001_Color-Balance-1-copy` -> `fungd_rock_06_0001_a` (12): job floor->wall
- `hot_spring_layers_0075_01-copy-64` -> `fungd_rock_06_0001_a` (12): job floor->wall
- `plat_lifts_0001_a` -> `ancient_wall_pieces_0000_a_mushroom` (12): job floor->wall
- `tut_wall_l_0008_01` -> `fungd_rock_06_0001_a` (12): job floor->wall; size 1.83x0.32; shape 0.6->3.1
- `plat_float_06` -> `fog_canyon_collapser1` (11): shape 0.6->1.6
- `dunes_0003_a` -> `FC_set__0013_ee` (11): job floor->wall
- `hot_spring_layers_0076_01-copy-66` -> `station_BG` (11): job wall->floor
- `hot_spring_layers_0074_01-copy-62` -> `fungd_wall_03` (10): job wall->ceil
- `lift_01_layered_0002_Layer-0` -> `fungd_plant_17_0001_a` (10): job floor->ceil
- `lift_02_layered_0000_Layer-0` -> `fungd_plant_17_0001_a` (10): job wall->ceil
- `mines_additions_03_0002_a` -> `fungd_rock_06_0002_a` (10): job floor->wall
- `plat_float_09` -> `fungd_rock_06_0004_a` (10): job floor->wall
- `ancient_wall_pieces_0002_a` -> `fungd_wall_02` (9): shape 0.8->0.3
- `ancient_wall_pieces_0005_Color-Balance-1-copy-9` -> `FC_set__0017_fog_canyon_wall_01` (9): job floor->wall
- `ancient_wall_pieces_0006_a` -> `fungd_wall_02` (9): job floor->wall; size 0.47x0.75
- `dunes_0000_a` -> `fungd_rock_06_0001_a` (9): job floor->wall
- `hot_spring_layers_0070_01-copy-55` -> `fungd_floor_01` (9): job wall->floor
- `pole_06` -> `fungd_wall_01` (9): job ceil->wall
- `elev_wall` -> `FC_set__0024_fog_rock_pillar_01` (8): job wall->floor
- `cd_floor_highway_06` -> `fungd_rock_05_0000_a` (8): job ceil->free; solid 0.8->0.5
- `plat_float_10` -> `fog_canyon_collapser1` (7): shape 0.8->1.6
- `ruin_layered_0031_Layer-56` -> `fungd_wall_03` (7): job wall->ceil
- `pillar_cell` -> `FC_set__0024_fog_rock_pillar_01` (6): job ceil->floor; shape 0.6->0.3
- `cd_big_roof_0002_05` -> `fog_canyon_bush_mid` (6): job floor->wall; size 0.49x1.57; shape 3.4->1.1
- `cd_floor_02` -> `FC_set__0012_1` (6): job floor->wall
- `crumble_floor` -> `fungd_rock_07_0002_Layer-2` (6): job floor->wall
- `pole_08` -> `fungd_wall_02` (6): job ceil->wall; size 0.62x0.51
- `hot_spring_layers_0072_01-copy-59` -> `FC_set__0017_fog_canyon_wall_01` (5): job floor->wall
- `pole_07` -> `FC_set__0023_fog_rock_pillar_02` (5): job ceil->floor; size 0.46x0.96; shape 0.4->0.2
- `wd_pole_03` -> `FC_set__0024_fog_rock_pillar_01` (5): job ceil->floor
- `plat_float_04` -> `fungd_rock_06_0000_a` (4): job floor->wall
- `big_arch_full` -> `station_BG` (4): job wall->floor
- `ancient_wall_cliffs` -> `fungd_wall_03` (4): job floor->ceil
- `wd_pole_02` -> `FC_set__0024_fog_rock_pillar_01` (4): job ceil->floor
- `wd_pole_04` -> `fungd_wall_02` (4): job ceil->wall
- `ancient_wall_pieces_0006_Color-Balance-1-copy-11` -> `fungd_rock_06_0003_a` (3): job floor->wall; size 1.02x0.21; shape 0.4->1.8
- `ancient_wall_pieces_0009_Color-Balance-1-copy-17` -> `fungd_wall_03` (3): job floor->ceil; size 0.55x0.32
- `break_wall_ancient_variant` -> `fungd_wall_02` (3): job floor->wall
- `hot_spring_layers_0027_01-copy-78` -> `ancient_wall_pieces_0000_a_mushroom` (3): job floor->wall
- `hot_spring_layers_0073_01-copy-61` -> `fungd_wall_03` (3): job floor->ceil
- `ruin_layered_0096_Layer-115` -> `fungd_pole_back` (3): job floor->ceil
- `tut_wall_l_0005_04` -> `fungd_rock_07_0002_Layer-2` (3): job floor->wall; size 3.55x0.50; shape 0.3->2.4
- `fung_plat_float_05` -> `fungd_rock_06_0003_a` (2): job floor->wall
- `fung_new_0065_Layer-293` -> `FC_set__0024_fog_rock_pillar_01` (2): job ceil->floor
- `cd_archway_04_r` -> `fungd_wall_01` (2): job floor->wall
- `ancient_wall_pieces_0007_Color-Balance-1-copy-13` -> `fungd_rock_07_0002_Layer-2` (2): job floor->wall; size 0.77x0.18; shape 0.5->2.4
- `ancient_wall_pieces_0010_Color-Balance-1-copy-19` -> `fungd_wall_01` (2): job floor->wall
- `cd_broken_wall_FG` -> `fungd_wall_03` (2): job floor->ceil
- `clif_break_02` -> `fungd_plant_17_0005_a` (2): solid 0.89->0.44
- `dunes_0001_a` -> `fungd_rock_06_0002_a` (2): job floor->wall
- `vessel_plinth_0000_3` -> `FC_set__0013_ee` (2): job floor->wall
- `ruin_village_thing_0002_a` -> `fungd_rock_06_0001_a` (2): job ceil->wall
- `town_step_01` -> `fungd_rock_05_0000_a` (2): job wall->free
- `tut_land_floor_0001_03` -> `FC_set__0014_3` (2): size 0.23x0.43
- `fung_plat_float_07` -> `FC_set__0013_ee` (1): job floor->wall
- `cd_broken_wall` -> `fungd_wall_03` (1): job floor->ceil; size 1.25x0.53; shape 0.5->1.2
- `fung_new_0071_Layer-277` -> `FC_set__0023_fog_rock_pillar_02` (1): job ceil->floor
- `FK_break__0000_wall_default` -> `fungd_plant_17_0005_a` (1): solid 0.9->0.44
- `cd_archway_01_broken` -> `fungd_wall_03` (1): job floor->ceil
- `cd_pillar_03` -> `fungd_rock_06_0001_a` (1): job ceil->wall
- `cell_floor` -> `FC_set__0012_1` (1): job floor->wall
- `cr10_break_wall` -> `fungd_rock_06_0002_a` (1): job floor->wall; size 2.09x0.49; shape 0.8->3.6
- `hot_spring_layers_0054_01-copy-24` -> `FC_set__0014_3` (1): size 0.33x0.72; shape 7.7->3.5
- `hot_spring_layers_0056_01-copy-28` -> `fungd_rock_06_0002_a` (1): job floor->wall
- `hot_spring_layers_0058_01-copy-32` -> `FC_set__0014_3` (1): job wall->floor; size 0.48x0.73
- `overhang_cap` -> `fungd_rock_06_0003_a` (1): job floor->wall
- `pole_01_base` -> `fungd_wall_02` (1): job ceil->wall
- `pole_03_base` -> `FC_set__0024_fog_rock_pillar_01` (1): job ceil->floor; size 2.02x1.72
- `pole_05_base` -> `fungd_wall_02` (1): job ceil->wall
- `sliding_wall0009` -> `fungd_plant_17_0005_a` (1): solid 0.91->0.44
- `town_extra_rock` -> `FC_set__0014_3` (1): job ceil->floor
- `town_grave_cross_bits_01_0007_Layer-26` -> `ancient_wall_pieces_0000_a_mushroom` (1): job floor->wall
- `town_grave_cross_bits_01_0008_Color-Balance-1-copy-17` -> `fung_fence_03` (1): job floor->ceil; solid 0.75->0.37
- `town_grave_cross_bits_01_0010_Color-Balance-1-copy-12` -> `ancient_wall_pieces_0000_a_mushroom` (1): job floor->wall
- `town_grave_cross_bits_01_0012_Color-Balance-1-copy-6` -> `fog_canyon_bush_mid` (1): job floor->wall; size 0.93x0.51
- `town_grave_cross_bits_01_0013_Color-Balance-1-copy-14` -> `fungd_rock_06_0002_a` (1): job floor->wall
- `town_grave_cross_bits_01_0014_Color-Balance-1-copy-15` -> `fungd_wall_03` (1): job floor->ceil; size 0.87x0.42; shape 0.6->1.2
- `town_grave_cross_bits_01_0015_Color-Balance-1-copy-16` -> `fungd_rock_06_0003_a` (1): job floor->wall; size 0.84x0.20; shape 0.4->1.8
- `town_grave_cross_bits_01_0016_Color-Balance-1-copy-10` -> `fungd_wall_01` (1): job floor->wall
- `town_grave_cross_bits_01_0023_Color-Balance-1-copy-23` -> `fung_fence_03` (1): job floor->ceil; solid 0.73->0.37
- `tut_land_floor_0002_02` -> `FC_set__0012_1` (1): job floor->wall; size 0.21x0.69; shape 8.5->2.6
- `tut_land_floor_0003_01` -> `FC_set__0014_3` (1): size 0.20x0.75; shape 12.9->3.5
- `well_extension_0000_2` -> `fungd_wall_02` (1): job floor->wall
