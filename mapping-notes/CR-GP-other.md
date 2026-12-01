# T-006: Crossroads -> Greenpath, everything else (Claude, 2026-12-01 05:04)

Scope: Plants, Hangings, Rocks & rubble, Decorations & props, Lights & glows, Fog & haze, Bones & shells, Backgrounds,
Black fill, Water, Spikes, Other - 389 sources with a rule, 18,477 objects. Same method as T-001; the "job" flags are
mostly noise for decorative rocks (they cross many terrain lines), so decisions are by eye: sheets
`editor/snap/t006/sheet1-3.png` (36 most-used flagged), renders `editor/snap/t006/ba.png` (first try) and
`editor/snap/t006/run3/ba.png` (final: Crossroads_50, Cliffs_01).

## Changed (20; rows "Cr→Gr <source>", one-way, scaled to the visible size)

| source | objects | was | now | how |
|---|---|---|---|---|
| `cliffs_layered_07_0004_a` | 224 | `fung_new_0126_03` | `fungd_rock_12_0000_a` | looked at |
| `cliffs_layered_05_0000_a` | 256 | `fung_new_0054_Layer-288` | `fungd_wall_rock_03_0001_a` | looked at |
| `roof_FG_rock_07_0005_01` | 143 | `fungd_roof_vine_01_0000_a` | `fungd_vine_01_0000_a` | looked at |
| `cliffs_layered_07_0005_a` | 131 | `fung_new_0126_03` | `fungd_rock_01_0001_a` | looked at |
| `cliffs_layered_07_0003_a` | 125 | `fung_new_0085_c` | `fungd_rock_01_0002_a` | looked at |
| `cliffs_layered_03_0003_a` | 89 | `fung_new_0132_Layer-237` | `fungd_rock_12_0000_a` | looked at |
| `cliffs_layered_03_0004_a` | 83 | `fung_new_0132_Layer-237` | `fungd_floor_rock_03_0002_a` | looked at |
| `tut_BG_set_02_0000_06` | 60 | `BG_bush_set` | `fung_new_0020_Layer-328` | looked at |
| `cliffs_layered_02_0005_a` | 108 | `fung_new_0126_03` | `fung_bg_rocks_full_01` | looked at |
| `cliffs_layered_02_0002_a` | 106 | `fung_new_0126_03` | `fung_bg_rocks_full_01` | looked at |
| `cliffs_layered_02_0000_a` | 96 | `fung_new_0129_Layer-240` | `fung_bg_rocks_full_01` | looked at |
| `cliffs_layered_02_0003_a` | 81 | `fung_new_0129_Layer-240` | `fung_bg_rocks_full_01` | looked at |
| `cliffs_layered_02_0006_a` | 76 | `fung_new_0126_03` | `fung_bg_rocks_full_01` | looked at |
| `cliffs_layered_0001_a` | 44 | `fung_new_0054_Layer-288` | `fung_bg_rocks_full_01` | rule: solid rock was a bush |
| `cliffs_layered_04_0001_a` | 42 | `BG_bush_set` | `fung_bg_rocks_full_01` | rule: solid rock was a bush |
| `tut_edge_01_0000_05` | 30 | `fung_new_0054_Layer-288` | `fung_bg_rocks_full_01` | rule: solid rock was a bush |
| `rocks_right_left3_BG_03` | 17 | `BG_bush_set` | `fung_new_0022_Layer-326` | rule: solid rock was a bush |
| `jiji_rock` | 4 | `BG_bush_set` | `fung_bg_rocks_full_01` | rule: solid rock was a bush |
| `break_door_large_piece_05` | 1 | `fung_new_0054_Layer-288` | `fung_bg_rocks_full_01` | rule: solid rock was a bush |
| `rubble_left_02` | 1 | `fung_new_0054_Layer-288` | `fungd_floor_rock_03_0002_a` | rule: solid rock was a bush |

## Tried and reverted

- `Mines_Layered_0020_a` (788) / `Mines_Layered_0019_a` -> `fung_new_0088_a`: by shape a better match, but in the room
  (Crossroads_50) the plain slab loses the busy stone texture the current stacked-stone target keeps. Kept as they were.
- A broad rule "solid rock -> bush is wrong" changed 26 more rows (incl. `Mines_Layered_0021_a`, 744): Greenpath's bushes
  are dense (solidity 0.66-0.75, about as solid as the rocks), and Greenpath walls are covered in foliage - the
  Crossroads_50 wall went dark and flat. Narrowed to the see-through bushes (`BG_bush_set`, `fung_new_0054`, 0.59).
- `tut_rocks_0004_05`: a black silhouette in its rooms - Greenpath's foreground silhouettes are bushes; left as is.

## Looked at, kept (sheets 1-3)

Small Cliffs rocks -> small mossy Greenpath rocks (`cliffs_layered_05_0001_a`, `06_0001/0002/0003/0005_a`, `07_0000/0001_a`),
big rock -> rock cluster (`cliffs_layered_03_0002_a` -> `fung_bg_rocks_full_01`), rocks -> spiral/egg/slab rocks
(`cliffs_layered_03_0000/0001_a`, `tut_BG_set_02_0004/0005`, `cliff_mid_wall_main_*`, `cliffs_layered_0003_a`), pebble rows
(`floor_FG_rock_03_0004_01`, `FG_eggs_07_*`), egg rocks -> mossy rock pile (`FG_eggs_10_0000_05`), `tut_BG_set_01_0000_05`,
`cd_spikes_BG` -> `fungd_spikes_09_FG` (hazard for hazard).

## Flagged, not looked at individually

- `cliffs_layered_04_0002_a` -> `fung_new_0129_Layer-240` (33): job floor->ceil
- `tut_edge_01_0004_01` -> `fung_mid_bush` (33): job floor->wall
- `BG_bone_01` -> `fung_slug_back` (32): job floor->wall
- `tut_BG_set_02_0002_04` -> `fung_new_0128_01` (32): job wall->floor
- `BG_egg_07_0004_Layer-6` -> `fung_new_0070_Layer-278_base` (31): job floor->ceil
- `tut_edge_01_0003_02` -> `fung_new_0084_c` (31): job floor->wall
- `BG_bone_05` -> `fung_acid_bg_01` (28): job wall->floor
- `cd_FG_bone_08` -> `fung_new_0129_Layer-240` (28): job wall->ceil
- `tut_edge_01_0001_04` -> `fung_mid_bush` (28): job floor->wall
- `BG_egg_07_0006_Layer-5` -> `fung_new_0129_Layer-240` (27): job wall->ceil
- `cd_mid_wall_detail_02` -> `fung_new_0129_Layer-240` (27): job wall->ceil
- `floor_FG_rock_03_0001_04` -> `ar_0003_acid_rocks` (27): job floor->wall
- `orb_set_0018_05` -> `fung_mid_bush` (27): job ceil->wall
- `BG_egg_07_0000_Layer-1` -> `fung_new_0072_Layer-276` (26): job floor->ceil
- `stag_depot_0001_a` -> `fung_new_0080_Layer-273` (26): job floor->wall; size 5.10x1.05; shape 0.0->0.2
- `cd_room_beam_glow` -> `white_light` (26): job wall->ceil
- `FG_eggs_01_0001_02` -> `fung_mid_bush` (25): job ceil->wall
- `FG_eggs_09_0002_04` -> `fung_new_0132_Layer-237` (25): job wall->ceil
- `floor_FG_rock_02_0001_Layer-2` -> `fungd_rock_11_0002_Layer-0` (25): job wall->floor
- `orb_set_0004_17` -> `fung_new_0020_Layer-328` (25): job floor->wall
- `BG_egg_07_0002_Layer-3` -> `fung_new_0070_Layer-278_base` (24): job wall->ceil
- `FG_eggs_11_0001_03` -> `fungd_roof_vine_02_0000_a` (24): job wall->ceil
- `BG_egg_07_0005_Layer-0_0` -> `fung_new_0022_Layer-326` (24): job floor->wall
- `cliffs_layered_04_0004_a` -> `fung_new_0070_Layer-278_base` (24): job wall->ceil
- `hot_spring_layers_0066_01-copy-47` -> `fung_new_0139_Layer-230` (24): job floor->ceil
- `927-0@2x_top` -> `fungd_wall_rock_03_0001_a` (23): job floor->wall
- `FG_eggs_09_0000_06` -> `fungd_rock_01_0002_a` (23): job wall->ceil
- `FG_eggs_09_0003_03` -> `fungd_rock_01_0001_a` (23): job wall->floor
- `cd_mid_wall_detail_03` -> `fung_new_0054_Layer-288` (23): job ceil->free
- `egg_pile_0004_03` -> `fung_bg_rocks_full_01` (23): job floor->wall
- `floor_FG_rock_02_0003_Layer-4` -> `fungd_wall_rock_03_0000_a` (23): job floor->wall
- `tut_edge_01_0002_03` -> `fung_mid_bush` (23): job floor->wall
- `FG_eggs_09_0004_02` -> `fungd_roof_vine_02_0000_a` (22): job wall->ceil
- `mid_wall_02_0000_04` -> `fungd_roof_vine_02_0001_a` (22): job floor->free
- `cd_mid_wall_detail_01` -> `fung_new_0083_c` (21): job ceil->wall
- `FG_eggs_01_0002_01` -> `ar_0005_acid_rocks` (21): job floor->free
- `Jinn_room_0004_2` -> `fungd_plant_28` (20): size 3.07x1.21; shape 0.1->0.4; solid 0.7->0.29
- `roll_rock_02` -> `fung_new_0072_Layer-276` (20): job wall->ceil
- `weight_01` -> `fung_new_0078_Layer-275` (20): job floor->wall
- `Jinn_room_0002_4` -> `fungd_roof_vine_02_0001_a` (19): job ceil->free
- `Mines_Layered_0020_a_small` -> `fung_new_0128_01` (19): job wall->floor
- `egg_pile_0003_04` -> `BG_bush_set` (19): job floor->wall
- `egg_pile_0005_02` -> `fung_mid_bush` (19): job floor->wall
- `hot_spring_layers_0018_Layer-20` -> `fungd_rock_03_0001_Layer-1` (19): job floor->wall
- `floor_FG_rock_05_0002_02` -> `ar_0003_acid_rocks` (18): job floor->wall
- `floor_FG_rock_05_0003_01` -> `fungd_rock_01_0002_a` (18): job floor->ceil
- `FG_eggs_11_0002_02` -> `fung_new_0132_Layer-237` (18): job wall->ceil
- `FG_eggs_11_0000_04` -> `fungd_roof_vine_02_0001_a` (18): job wall->free
- `egg_pile_0002_05` -> `fung_new_0086_a` (16): job floor->wall
- `hot_spring_layers_0068_01-copy-51` -> `BG_vines_0001_h` (16): job floor->ceil
- `FG_eggs_02_0002_02` -> `fungd_rock_03_0001_Layer-1` (14): job floor->wall
- `egg_pile_0006_01` -> `fung_new_0086_a` (14): job floor->wall
- `floor_FG_rock_04_0005_01` -> `fungd_rock_01_0002_a` (14): job wall->ceil
- `hot_spring_layers_0016_Layer-18` -> `slug_floor` (14): job floor->wall
- `orb_set_0001_22` -> `fung_new_0070_Layer-278` (14): job floor->ceil
- `tut_edge_02_0002_02` -> `fung_mid_bush` (14): job floor->wall
- `BG_bone_06` -> `fung_slug_back` (14): job floor->wall
- `FG_eggs_11_0003_01` -> `fungd_rock_03_0002_Layer-0` (13): job wall->floor
- `egg_pile_0000_07` -> `fung_new_0126_03` (13): job floor->ceil
- `hot_spring_layers_0012_01-copy-98` -> `fungd_rock_01_0002_a` (13): job wall->ceil
- `hot_spring_layers_0017_Layer-19` -> `fung_new_0127_02` (13): job floor->wall
- `hot_spring_layers_0071_01-copy-57` -> `BG_vines_0024_a` (13): shape 0.4->0.9
- `tut_edge_02_0003_01` -> `fungd_rock_11_0002_Layer-0` (13): size 1.26x0.50; shape 0.8->2.1
- `BG_egg_07_0003_Layer-4` -> `fung_new_0129_Layer-240` (12): job floor->ceil
- `FG_eggs_04_0001_03` -> `fung_new_0132_Layer-237` (12): job floor->ceil
- `hot_spring_layers_0014_Layer-17` -> `ar_0002_acid_rocks` (12): job wall->floor
- `hot_spring_layers_0015_Layer-23` -> `fungd_roof_vine_02_0002_a` (12): job floor->ceil
- `roll_rock_03` -> `fung_new_0020_Layer-328` (12): job ceil->wall
- `FG_eggs_04_0003_01` -> `ar_0003_acid_rocks` (11): job floor->wall
- `FG_eggs_07_0000_05` -> `ar_0002_acid_rocks` (11): job wall->floor
- `Jinn_room_0000_Layer-1` -> `fungd_rock_01_0002_a` (11): job floor->ceil
- `lamp_cave_01_l` -> `fungus_lamp_02_top` (10): job ceil->free
- `orb_set_0003_18` -> `fung_mid_bush` (10): job floor->wall
- `hot_spring_layers_0069_01-copy-53` -> `fung_new_0138_Layer-231` (10): job floor->ceil
- `floor_FG_rock_05_0000_04` -> `fungd_rock_01_0000_a` (9): job floor->wall
- `FG_eggs_04_0000_04` -> `fung_new_0092_d` (9): job floor->wall
- `egg_pile_0001_06` -> `fung_new_0085_c` (9): job floor->wall
- `03005` -> `grass_03_idle0000` (9): size 1.21x1.75
- `FG_bone_pile` -> `fung_new_0133_Layer-236` (9): job floor->wall
- `hot_spring_layers_0005_01-copy-85` -> `white_light` (9): job floor->ceil
- `orb_set_0002_21` -> `fung_mid_bush` (9): job floor->wall
- `orb_set_0005_16` -> `fung_new_0089_a` (9): job ceil->wall
- `town_grave_cross_bits_01_0017_Color-Balance-1-copy-9` -> `fung_new_0133_Layer-236` (9): job ceil->wall
- `weight_02` -> `fung_new_0078_Layer-275` (9): job ceil->wall
- `floor_FG_rock_01_0003_03` -> `fungd_rock_08_0002_a` (8): size 1.75x0.63; shape 1.5->4.1
- `highway_FG_0015_Layer-70` -> `corpse_set_01_0000_dead_bug_06` (8): job ceil->floor
- `town_layered_0009_28` -> `imported/gp_town_layered_0009_28` (7): job ceil->?
- `cd_FG_bone_05` -> `bone_deep_0028_Layer-152` (7): job wall->free
- `cd_FG_bone_06` -> `fungd_plant_04` (7): size 0.39x1.25; shape 1.0->0.3
- `floor_FG_rock_04_0002_04` -> `fung_FG_03` (7): job wall->ceil
- `floor_FG_rock_06_0002_02` -> `fung_FG_03` (7): job floor->ceil
- `highway_FG_0014_Layer-71` -> `ghost_shrines_0005_bug_corpse_02` (7): shape 0.5->1.1
- `mine_entrance_0026_07` -> `fung_new_0022_Layer-326` (7): job floor->wall
- `orb_set_0020_03` -> `fung_mid_bush` (7): job floor->wall
- `tut_edge_02_0000_04` -> `fung_new_0127_02` (7): job floor->wall
- `FG_eggs_07_0000_06` -> `fung_new_0127_02` (6): size 1.92x1.34
- `Mines_Layered_0035_a` -> `fung_bg_rocks_full_01` (6): job floor->wall
- `Mini_totems_0000_7` -> `floor_layered_0003_01_green` (6): job ceil->floor
- `cd_BG_egg_03` -> `fung_bg_rocks_full_01` (6): job floor->wall
- `floor_FG_rock_01_0002_04` -> `fungd_rock_01_0002_a` (6): job floor->ceil
- `fog_canyon_bush_mid` -> `fung_new_0086_a` (5): job floor->wall; solid 0.75->0.37
- `brk_cart_02` -> `fung_break_cart_02` (5): job ceil->free
- `Mines_Layered_0034_a` -> `fung_new_0129_Layer-240` (5): job floor->ceil
- `floor_FG_rock_06_0001_03` -> `fungd_rock_01_0000_a` (5): job floor->wall
- `shop_lamp_bug0004` -> `fung_new_0064_Layer-294_lamp_full` (5): size 1.53x2.04
- `stag_depot_0002_a` -> `fung_new_0081_Layer-272` (5): job floor->?
- `town_grave_cross_bits_01_0022_Color-Balance-1-copy-22` -> `fung_new_0128_01` (5): job wall->floor
- `station_pole` -> `abyss__0003_b-copy-6` (5): job ceil->floor
- `FG_eggs_05_0000_02` -> `fung_new_0126_03` (4): job floor->ceil
- `Fog` -> `greenpath_fog` (4): job floor->wall; size 2.21x1.70
- `Hallownest_Gate_0000_20` -> `fung_new_0022_Layer-326` (4): job floor->wall
- `brk_cart_03` -> `fung_break_cart_02` (4): job ceil->free
- `cd_FG_bone_03` -> `fung_mid_bush` (4): job floor->wall
- `orb_set_0000_23` -> `fung_new_0069_Layer-279` (4): job floor->ceil
- `temple_int_stone` -> `ghost_shrines_0004_bug_corpse_01` (4): shape 2.7->1.2
- `u_chart_0001_2_long` -> `fung_new_0078_Layer-275` (4): job floor->wall
- `windy_fabric_020000` -> `fung_new_0143_Layer-225` (4): job wall->floor
- `Town_BG_0007_01` -> `imported/gp_Town_BG_0007_01` (3): job wall->?
- `town_layered_0011_26` -> `imported/gp_town_layered_0011_26` (3): job floor->?
- `town_layered_0014_23` -> `imported/gp_town_layered_0014_23` (3): job ceil->?
- `fog_canyon_plants_0000_6` -> `fungd_vine_04` (3): size 0.48x0.51
- `Mines_Layered_0017_a` -> `green_path_lore_tabs_0001_3` (3): job wall->ceil
- `attic_0007_8` -> `ruins_resting_extra_bits_0018_v4` (3): job floor->wall
- `cd_FG_bone_01` -> `fung_new_0126_03` (3): job floor->ceil
- `floor_FG_rock_03_0000_05` -> `fungd_rock_03_0000_Layer-2` (3): job wall->floor
- `floor_FG_rock_04_0001_05` -> `fung_floor_03` (3): job floor->wall
- `guard_table_02` -> `vessel_plinth_0002_1` (3): job ceil->free
- `orb_set_0011_12` -> `fung_new_0129_Layer-240` (3): job floor->ceil
- `shop_lamp_bug0001` -> `fung_new_0064_Layer-294_lamp_full` (3): size 1.47x2.30
- `town_grave_cross_bits_01_0020_Color-Balance-1-copy-19` -> `fung_new_0069_Layer-279` (3): job floor->ceil
- `town_layered_0000_37` -> `imported/gp_town_layered_0000_37` (2): job floor->?
- `town_layered_0005_32` -> `imported/gp_town_layered_0005_32` (2): job floor->?
- `town_layered_0012_25` -> `imported/gp_town_layered_0012_25` (2): job ceil->?
- `lamp_cave_01` -> `fungus_lamp_02_top` (2): job ceil->free
- `fog_canyon_plants_0009_4` -> `fung_new_0126_03` (2): job wall->ceil; size 0.80x0.50
- `left_rubble_03` -> `fungd_floor_rock_03_0001_a` (2): job floor->wall
- `left_rubble` -> `fung_mid_bush` (2): job floor->wall
- `BG_bone_02` -> `fung_slug_back` (2): job floor->wall
- `BG_bug_corpse_05` -> `ghost_shrines_0013_no-eyes` (2): job wall->floor
- `Hallownest_Gate_0013_07` -> `fungd_roof_vine_02_0000_a` (2): job floor->ceil
- `Hallownest_Gate_0014_06` -> `fung_new_0083_c` (2): job floor->wall
- `Hallownest_Gate_0018_02` -> `fungd_rock_08_0003_a` (2): job ceil->floor
- `cd_FG_bone_07` -> `fung_mid_bush` (2): job floor->wall
- `cd_highway_break_back` -> `fung_new_0132_Layer-237` (2): job floor->ceil
- `gome_fossil_layered_0003_6` -> `fung_mid_bush` (2): job floor->wall
- `highway_FG_0012_Layer-73` -> `fung_new_0069_Layer-279` (2): job floor->ceil
- `hot_spring_layers_0003_Color-Balance-1-copy-3` -> `fung_new_0085_c` (2): job ceil->wall
- `hot_spring_layers_0005_Color-Balance-1-copy-7` -> `bone_deep_0027_Layer-151` (2): job floor->free
- `rock_02` -> `fungd_roof_vine_02_0001_a` (2): job ceil->free
- `rocks_BG_01` -> `fung_new_0133_Layer-236` (2): job floor->wall
- `roll_rock_04` -> `fung_new_0072_Layer-276` (2): job floor->ceil
- `town_grave_cross_bits_01_0021_Color-Balance-1-copy-21` -> `fung_new_0054_Layer-288` (2): job floor->free
- `wd_string_02` -> `fung_new_0082_Layer-271` (2): job floor->?
- `Town_BG_0000_05_02` -> `imported/gp_Town_BG_0000_05_02` (1): job wall->?
- `Town_BG_0002_04` -> `imported/gp_Town_BG_0002_04` (1): job wall->?
- `Town_BG_0003_03b` -> `imported/gp_Town_BG_0003_03b` (1): job wall->?
- `Town_BG_0005_02b` -> `imported/gp_Town_BG_0005_02b` (1): job wall->?
- `town_layered_0002_35` -> `imported/gp_town_layered_0002_35` (1): job floor->?
- `town_layered_0003_34` -> `imported/gp_town_layered_0003_34` (1): job floor->?
- `town_layered_0004_33` -> `imported/gp_town_layered_0004_33` (1): job wall->?
- `town_layered_0010_27` -> `imported/gp_town_layered_0010_27` (1): job ceil->?
- `town_layered_0013_24` -> `imported/gp_town_layered_0013_24` (1): job ceil->?
- `fog_canyon_plants_0011_2` -> `fungd_plant_09` (1): job floor->ceil; size 0.51x0.40
- `cd_chain` -> `fung_new_0079_Layer-274` (1): job ceil->floor
- `BG_bug_corpse_03` -> `fung_new_0072_Layer-276` (1): job wall->ceil
- `FG_eggs_03_0000_04` -> `fungd_rock_01_0002_a` (1): job floor->ceil
- `FG_eggs_03_0001_03` -> `fung_FG_03` (1): job floor->ceil
- `FG_eggs_03_0002_02` -> `fung_new_0087_a` (1): job floor->wall
- `Hallownest_Gate_0001_19` -> `fung_new_0020_Layer-328` (1): job floor->wall
- `Hallownest_Gate_0003_17` -> `fung_new_0020_Layer-328` (1): job floor->wall
- `Hallownest_Gate_0015_05` -> `fung_new_0133_Layer-236` (1): job ceil->wall
- `break0000` -> `fung_new_0133_Layer-236` (1): job floor->wall
- `break_door_large_piece_04` -> `fungd_floor_rock_03_0002_a` (1): job ceil->wall
- `break_door_large_piece_06` -> `BG_bush_set` (1): job ceil->wall
- `break_door_large_piece_07` -> `fung_bg_rocks_full_01` (1): job ceil->wall
- `cd_BG_bone_01` -> `fung_new_0090_d` (1): job floor->ceil
- `cd_BG_egg_04` -> `fung_mid_bush` (1): job floor->wall
- `door_glow_01` -> `white_light` (1): job wall->ceil
- `gome_fossil_layered_0000_9` -> `fung_new_0129_Layer-240` (1): job floor->ceil
- `gome_fossil_layered_0005_4` -> `BG_bush_set` (1): job ceil->wall
- `grass3_idle_00007` -> `grass_03_idle0000` (1): job wall->ceil; size 0.36x0.96; shape 0.9->0.3
- `guard_clubs` -> `nailmaster_benches_0003_1` (1): job wall->ceil
- `hot_spring_layers_0000_Color-Balance-1-copy-6` -> `bone_deep_0027_Layer-151` (1): job ceil->free
- `hot_spring_layers_0001_Color-Balance-1-copy-5` -> `bone_deep_0029_Layer-153` (1): job ceil->free; size 1.78x1.12; solid 0.55->0.22
- `hot_spring_layers_0002_Color-Balance-1-copy-4` -> `fung_new_0086_a` (1): job ceil->wall
- `hot_spring_layers_0007_Color-Balance-1-copy-8` -> `bone_deep_0028_Layer-152` (1): job floor->free; solid 0.54->0.2
- `hot_spring_layers_0008_01-copy-90` -> `fung_new_0133_Layer-236` (1): job floor->wall
- `hot_spring_layers_0010_Layer-39` -> `fung_new_0054_Layer-288` (1): job floor->free
- `hot_spring_layers_0011_Color-Balance-1-copy-10` -> `fung_new_0085_c` (1): job ceil->wall
- `hot_spring_layers_0024_Layer-25` -> `fung_new_0129_Layer-240` (1): job floor->ceil
- `left_rubble_04` -> `BG_vines_0021_a` (1): job wall->floor
- `left_rubble_05` -> `fung_new_0132_Layer-237` (1): job floor->ceil
- `lore_blocker_0003_1` -> `fung_new_0054_Layer-288` (1): job wall->free
- `outside_arena_0000_Layer-5` -> `bone_deep_0027_Layer-151` (1): job floor->free
- `outside_arena_0001_Layer-6` -> `hunter_scenery_0000_a` (1): job wall->ceil
- `outside_arena_0002_Layer-7` -> `hunter_scenery_0001_a` (1): job wall->ceil
- `outside_arena_0003_Layer-1` -> `bone_deep_0027_Layer-151` (1): job floor->free
- `outside_arena_0004_Layer-8` -> `fungd_vine_12` (1): job ceil->floor; size 2.13x0.97; shape 0.3->0.6
- `rock_03_b` -> `fungd_floor_rock_03_0002_a` (1): job ceil->wall
- `shop_lamp_bug0003` -> `fung_new_0064_Layer-294_lamp_full` (1): size 1.63x2.30
- `shop_lamp_bug0006` -> `fung_new_0064_Layer-294_lamp_full` (1): size 1.79x2.13
- `tollbooth_b1_0000_03` -> `fung_new_0085_c` (1): job floor->wall
- `tollbooth_b1_0001_02` -> `fung_new_0126_03` (1): job floor->ceil
- `town_grave_cross_bits_01_0019_Color-Balance-1-copy-20` -> `fung_mid_bush` (1): job ceil->wall
- `town_grave_cross_bits_01_0034_Color-Balance-1-copy-30` -> `fung_new_0086_a` (1): job floor->wall; solid 0.8->0.37
- `town_layered_0018_19` -> `cd_bridge_collapse_02` (1): job ceil->free
- `windy_fabric_010000` -> `fungd_roof_vine_02_0009_a` (1): size 2.10x1.13
- `nail_cliff_bench_room_bits_0005_7` -> `nailmaster_benches_0003_1` (1): size 2.15x0.99; shape 0.6->1.3
- `rocks_FG_02` -> `Fung_FG_Silhouettes_0004_fv5` (1): job floor->wall
- `rag` -> `archive_rag` (1): job floor->?
- `fog_canyon_plants_0008_5` -> `fungd_plant_08` (1): job floor->ceil
