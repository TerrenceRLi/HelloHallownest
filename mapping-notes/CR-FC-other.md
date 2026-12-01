# T-020: Crossroads -> Fog Canyon, everything else (Claude, 2026-12-01 07:42)

Scope: Plants, Hangings, Rocks & rubble, Decorations & props, Lights & glows, Fog & haze, Bones & shells, Backgrounds, Black
fill, Water, Spikes, Other - 479 sources, 359 flagged. Part 1 = the 26 most-used (sheets `editor/snap/t020/sheet1-2.png`),
renders `editor/snap/t020/ba.png` (Crossroads_50, Cliffs_01, Crossroads_01).

## Changed (19 rows "Cr→Fo <source>")

| source | objects | was | now | how |
|---|---|---|---|---|
| `Mines_Layered_0020_a` | 788 | `station_BG` | `fungd_rock_06_0002_a` | width |
| `Mines_Layered_0021_a` | 744 | `fog_canyon_bush_mid` | `fungd_rock_06_0002_a` | width |
| `Mines_Layered_0019_a` | 133 | `fog_canyon_bush_mid` | `fungd_rock_06_0002_a` | width |
| `roof_FG_rock_08_0002_04` | 664 | `fungd_rock_06_0003_a` | `fungd_vine_01` | height, top-aligned |
| `roof_FG_rock_08_0004_02` | 627 | `fungd_rock_06_0001_a` | `fungd_vine_01` | height, top-aligned |
| `roof_FG_rock_08_0005_01` | 588 | `FC_set__0015_fog-canyon-roof` | `fungd_vine_01` | height, top-aligned |
| `roof_FG_rock_07_0003_03` | 159 | `fungd_rock_06_0001_a` | `fungd_vine_01` | height, top-aligned |
| `roof_FG_rock_07_0004_02` | 157 | `fungd_vine_01` | `fungd_vine_01` | height, top-aligned |
| `roof_FG_rock_07_0005_01` | 143 | `FC_set__0015_fog-canyon-roof` | `fungd_vine_01` | height, top-aligned |
| `cliffs_layered_06_0002_a` | 322 | `bubble_mid_set_0000_4` | `FC_set__0017_fog_canyon_wall_01_mid` | area |
| `cliffs_layered_06_0003_a` | 289 | `bubble_mid_set_0000_4` | `FC_set__0017_fog_canyon_wall_01_mid` | area |
| `cliffs_layered_06_0005_a` | 255 | `bubble_mid_set_0000_4` | `FC_set__0017_fog_canyon_wall_01_mid` | area |
| `cliffs_layered_07_0000_a` | 164 | `bubble_mid_set_0000_4` | `FC_set__0017_fog_canyon_wall_01_mid` | area |
| `cliffs_layered_07_0002_a` | 147 | `bubble_mid_set_0000_4` | `FC_set__0017_fog_canyon_wall_01_mid` | area |
| `cliffs_layered_05_0000_a` | 256 | `fungd_rock_06_0000_a` | `FC_set__0017_fog_canyon_wall_01_mid` | area |
| `cliffs_layered_06_0001_a` | 232 | `bubble_mid_set_0003_1` | `FC_set__0017_fog_canyon_wall_01_mid` | area |
| `cliffs_layered_06_0004_a` | 286 | `bubble_mid_set_0003_1` | `FC_set__0017_fog_canyon_wall_01_mid` | area |
| `cliffs_layered_03_0002_a` | 267 | `fungd_rock_06_0003_a` | `FC_set__0017_fog_canyon_wall_01_mid` | area |
| `mines_additions_02_0001_a` | 160 | `fungd_rock_07_0002_Layer-2` | `FC_set__0017_fog_canyon_wall_01_mid` | area |

Why: Mines slabs had become a light bush blob / bubble patch (Crossroads_50 showed a hard black cutout) -> the dark
Fog Canyon rock strip; small solid Cliffs rocks had become see-through bubble triplets -> the solid bubble rock
`FC_set__0017_fog_canyon_wall_01_mid` (Fog Canyon's own darker mid-layer tint); hanging pendant rocks -> the hanging
`fungd_vine_01` instead of horizontal pebble mounds.

## Kept as the original, toned (4)

`cd_FG_rock_20` (1342; the big foreground stalactite rock had become a carved vault), `elev_chain`, the stag door stone,
`hot_spring_layers_0067` (stalactite curtain).

## Looked at, kept

`town_layered_0027_10` -> `fungus_fog`, `light_effect_v02` -> `white_light`, `grass2_idle_00000` -> `fungd_plant_16_0003`,
`roof_FG_rock_08_0001_05` / `0000_06` -> `fungd_vine_01`, `cliffs_layered_05_0002_a`/`06_0000_a` -> Fog Canyon rocks,
`cliffs_layered_07_0004_a` -> fog canyon wall, spikes kept as themselves.

## Not looked at individually (part 2, later)

- `stagdoor_0003_Color-Balance-1-copy-15` -> `fungd_rock_06_0003_a` (134): size 1.71x0.44; shape 0.5->1.8
- `cliffs_layered_07_0005_a` -> `fungd_rock_06_0003_a` (131): job floor->wall
- `cliffs_layered_07_0003_a` -> `bubble_mid_set_0000_4` (125): job ceil->wall; solid 0.77->0.43
- `cliffs_layered_03_0000_a` -> `fungd_rock_06_0000_a` (122): size 0.66x0.53
- `cliffs_layered_07_0001_a` -> `bubble_mid_set_0000_4` (121): job ceil->wall; solid 0.79->0.43
- `cliffs_layered_03_0001_a` -> `fungd_rock_06_0004_a` (107): job ceil->wall; size 0.75x0.54
- `cliffs_layered_02_0002_a` -> `fungd_rock_06_0001_a` (106): job floor->wall; shape 1.3->3.1
- `grass3_idle_00000` -> `FC_set__0007_white_flower` (101): job ceil->wall; size 0.42x1.11; shape 0.9->0.3
- `grass4_idle_00000` -> `fungd_plant_15_0004_a` (99): job ceil->free
- `floor_FG_rock_03_0004_01` -> `fungd_rock_06_0002_a` (98): job floor->wall
- `cliffs_layered_02_0000_a` -> `bubble_mid_set_0000_4` (96): solid 0.78->0.43
- `floor_FG_rock_03_0003_02` -> `fungd_rock_06_0002_a` (92): job floor->wall
- `tut_BG_set_02_0004_02` -> `station_BG` (90): size 0.96x0.43; shape 1.0->2.1
- `floor_FG_rock_03_0002_03` -> `FC_set__0012_1` (86): job floor->wall
- `cliffs_layered_03_0004_a` -> `bubble_mid_set_0000_4` (83): solid 0.8->0.43
- `grass1_idle_00000` -> `fungd_plant_17_0006_a` (81): job ceil->free
- `cliffs_layered_02_0003_a` -> `bubble_mid_set_0000_4` (81): solid 0.76->0.43
- `cliffs_layered_02_0001_a` -> `bubble_mid_set_0000_4` (77): solid 0.76->0.43
- `FG_eggs_07_0002_03` -> `fungd_rock_06_0001_a` (76): job floor->wall
- `FG_eggs_07_0003_02` -> `fungd_rock_06_0001_a` (76): job floor->wall
- `cliff_mid_wall_main_0000_3` -> `fungd_rock_06_0001_a` (75): shape 1.1->3.1
- `tut_BG_set_01_0002_03` -> `FC_set__0015_fog-canyon-roof` (68): job wall->floor; size 0.54x0.60
- `tut_BG_set_01_0000_05` -> `fungd_plant_17_0001_a` (67): job floor->ceil
- `tut_BG_set_01_0003_02` -> `fungd_plant_15_0002_a` (63): solid 0.77->0.4
- `FG_eggs_07_0004_01` -> `FC_set__0012_1` (61): job floor->wall
- `cliffs_layered_0002_a` -> `fungd_rock_06_0001_a` (61): size 1.27x0.39; shape 1.0->3.1
- `tut_BG_set_02_0000_06` -> `fungd_plant_17_0000_a` (60): job floor->wall; solid 0.85->0.4
- `brk_barrel_04` -> `fungd_rock_06_0000_a` (59): job ceil->wall; shape 0.6->1.4
- `cliffs_layered_0003_a` -> `fungd_rock_06_0002_a` (56): size 0.88x0.22; shape 0.9->3.6
- `roof_FG_rock_10_0003_03` -> `fungd_rock_06_0001_a` (54): job floor->wall; size 1.05x0.50; shape 1.5->3.1
- `cliff_mid_wall_main_0001_2` -> `fungd_rock_06_0003_a` (52): job floor->wall; size 0.85x0.34; shape 0.7->1.8
- `rocks_right_left3_BG_04` -> `fog_canyon_bush_mid` (52): size 0.34x0.38
- `statue_07` -> `fungd_wall_02` (52): job ceil->wall
- `brk_barrel_03` -> `fungd_rock_06_0003_a` (48): job ceil->wall; shape 0.9->1.8
- `tut_BG_set_02_0001_05` -> `fungd_plant_15_0003_a` (47): job floor->free; solid 0.78->0.47
- `FG_eggs_10_0001_04` -> `fog_canyon_plants_0009_4` (45): job wall->ceil; size 1.57x2.12; solid 0.76->0.29
- `cliffs_layered_0001_a` -> `fungd_rock_06_0003_a` (44): size 0.93x0.49
- `cliffs_layered_0004_a` -> `fungd_rock_07_0002_Layer-2` (44): size 1.34x0.49; shape 0.9->2.4
- `cliffs_layered_04_0003_a` -> `FC_set__0023_fog_rock_pillar_02` (43): job wall->floor; size 0.30x1.18; shape 0.8->0.2
- `cliffs_layered_04_0001_a` -> `fungd_rock_06_0003_a` (42): job ceil->wall; size 0.73x0.48
- `tut_BG_set_02_0003_03` -> `fungd_rock_06_0001_a` (41): job floor->wall
- `statue_06` -> `imported/fc_statue_06` (39): job ceil->?
- `bg_highway_bridge_0001_4` -> `FC_set__0023_fog_rock_pillar_02` (39): size 1.72x1.87
- `fung_FG_hanging_01` -> `fungd_vine_01` (39): size 0.41x0.81
- `FG_eggs_10_0004_01` -> `fungd_plant_15_0000_a` (38): job wall->ceil
- `brk_barrel_02` -> `fungd_rock_06_0000_a` (37): job ceil->wall
- `simple_grass0000` -> `fungd_plant_17_0006_a` (37): job ceil->free
- `cliffs_layered_04_0000_a` -> `fungd_rock_06_0001_a` (37): job ceil->wall; size 1.37x0.41; shape 0.9->3.1
- `roof_FG_rock_09_0001_01` -> `fungd_wall_02` (37): job floor->wall
- `statue_08` -> `imported/fc_statue_08` (35): job ceil->?
- `cliffs_layered_04_0002_a` -> `fungd_rock_06_0004_a` (33): job floor->wall; size 0.53x0.39
- `hot_spring_layers_0003_01-copy-82` -> `fungd_rock_06_0003_a` (33): job ceil->wall; size 1.04x0.36; shape 0.6->1.8
- `tut_edge_01_0004_01` -> `fungd_wall_03` (33): job floor->ceil
- `BG_bone_01` -> `station_BG` (32): shape 1.1->2.1
- `BG_egg_07_0004_Layer-6` -> `fungd_plant_17_0001_a` (31): job floor->ceil; size 1.81x1.08; solid 0.83->0.48
- `cd_bone_wall_0001_05` -> `fungd_plant_17_0001_a` (31): job wall->ceil
- `tut_edge_01_0003_02` -> `fungd_wall_03` (31): job floor->ceil
- `statue_03` -> `imported/fc_statue_03` (30): job ceil->?
- `tut_edge_01_0000_05` -> `fungd_wall_01` (30): job floor->wall; size 0.86x1.71
- `statue_02` -> `imported/fc_statue_02` (29): job ceil->?
- `02004` -> `fungd_plant_16_0003_Layer-3` (28): job ceil->wall; size 0.83x1.74; shape 1.0->0.5
- `BG_bone_05` -> `fungd_rock_06_0002_a` (28): size 1.86x0.47; shape 0.9->3.6
- `cd_FG_bone_08` -> `fungd_plant_15_0003_a` (28): job wall->free
- `tut_edge_01_0001_04` -> `fungd_rock_06_0000_a` (28): job floor->wall
- `floor_FG_rock_03_0001_04` -> `fungd_rock_06_0001_a` (27): job floor->wall
- `orb_set_0018_05` -> `fog_canyon_bush_mid` (27): job ceil->wall
- `fung_acid_BG_03_0000_a` -> `fungd_plant_17_0005_a` (27): job wall->floor
- `rocks_FG_03` -> `fungd_plant_17_0001_a` (27): job floor->ceil; solid 0.79->0.48
- `BG_egg_07_0000_Layer-1` -> `fungd_plant_17_0001_a` (26): job floor->ceil; solid 0.83->0.48
- `stagdoor_0002_Color-Balance-1-copy-14` -> `fungd_wall_02` (26): job floor->wall
- `cd_room_beam_glow` -> `white_light` (26): job wall->floor
- `FG_eggs_01_0001_02` -> `fog_canyon_collapser1` (25): job ceil->floor
- `floor_FG_rock_02_0001_Layer-2` -> `fungd_rock_06_0001_a` (25): size 1.85x1.36
- `orb_set_0004_17` -> `fungd_plant_17_0001_a` (25): job floor->ceil; size 0.58x0.47; solid 0.8->0.48
- `fung_new_0128_01` -> `fungd_plant_16_0001_Layer-2` (24): job floor->free
- `BG_egg_07_0002_Layer-3` -> `fungd_plant_16_0001_Layer-2` (24): job wall->free
- `FG_eggs_11_0001_03` -> `fungd_plant_15_0004_a` (24): job wall->free
- `BG_egg_07_0005_Layer-0_0` -> `fungd_rock_06_0002_a` (24): job floor->wall; size 2.00x0.50; shape 0.9->3.6
- `cliffs_layered_04_0004_a` -> `bubble_mid_set_0000_4` (24): solid 0.76->0.43
- `hot_spring_layers_0066_01-copy-47` -> `FC_set__0024_fog_rock_pillar_01` (24): size 0.32x0.57
- `greenpath_fog` -> `fungus_fog` (23): job wall->floor
- `927-0@2x_top` -> `FC_set__0023_fog_rock_pillar_02` (23): size 0.98x4.86; shape 1.0->0.2
- `FG_eggs_01_0000_03` -> `fungd_rock_06_0001_a` (23): job floor->wall
- `FG_eggs_09_0000_06` -> `FC_set__0013_ee` (23): size 1.76x0.91
- `egg_pile_0004_03` -> `fog_canyon_bush_mid` (23): job floor->wall
- `floor_FG_rock_02_0002_Layer-3` -> `fungd_rock_06_0001_a` (23): job floor->wall
- `floor_FG_rock_02_0003_Layer-4` -> `FC_set__0014_3` (23): size 3.23x1.12; shape 1.2->3.5
- `tut_edge_01_0002_03` -> `fungd_wall_02` (23): job floor->wall; size 0.41x1.10; shape 0.9->0.3
- `statue_04` -> `imported/fc_statue_04` (22): job ceil->?
- `BG_egg_07_0001_Layer-2` -> `fungd_plant_17_0004_a` (22): solid 0.84->0.43
- `mid_wall_02_0000_04` -> `bubble_mid_set_0003_1` (22): job floor->wall
- `fung_new_0127_02` -> `fungd_plant_17_0004_a` (21): job ceil->wall
- `FG_eggs_09_0005_01` -> `FC_set__0013_ee` (21): size 4.76x1.72; shape 0.8->2.1
- `bg_highway_bridge_0000_5` -> `fungd_wall_03` (21): job wall->ceil
- `cd_mid_wall_detail_01` -> `fungd_rock_06_0000_a` (21): job ceil->wall
- `FG_eggs_01_0002_01` -> `fog_canyon_bush_mid` (21): job floor->wall; size 0.84x2.13; shape 2.7->1.1
- `egg_pile_0003_04` -> `fungd_rock_06_0001_a` (19): job floor->wall
- `egg_pile_0005_02` -> `fog_canyon_bush_mid` (19): job floor->wall
- `hot_spring_layers_0018_Layer-20` -> `ancient_wall_pieces_0000_a_mushroom` (19): job floor->wall
- `roof_FG_rock_10_0004_02` -> `fungd_rock_06_0001_a` (19): job floor->wall; size 1.86x0.49; shape 0.8->3.1
- `fung_acid_BG_04_0004_a` -> `fungd_plant_17_0005_a` (19): job wall->floor
- `fung_acid_BG_06` -> `fungd_plant_16_0001_Layer-2` (19): job wall->free
- `floor_FG_rock_05_0002_02` -> `fungd_rock_06_0003_a` (18): job floor->wall
- `floor_FG_rock_05_0003_01` -> `fungd_plant_17_0006_a` (18): job floor->free
- `FG_eggs_11_0002_02` -> `fungd_plant_17_0005_a` (18): job wall->floor
- `FG_eggs_11_0000_04` -> `FC_set__0007_white_flower` (18): size 0.93x2.88; shape 1.0->0.3; solid 0.71->0.3
- `01000` -> `fungd_plant_17_0006_a` (18): job ceil->free; size 1.84x1.24
- `egg_pile_0002_05` -> `fog_canyon_bush_mid` (16): job floor->wall
- `floor_FG_rock_04_0004_02` -> `fungd_rock_06_0000_a` (16): job floor->wall
- `hot_spring_layers_0068_01-copy-51` -> `FC_set__0024_fog_rock_pillar_01` (16): shape 0.1->0.3
- `hot_spring_layers_0019_Layer-16` -> `fungd_rock_06_0003_a` (15): job ceil->wall
- `lamp_01` -> `FC_set__0023_fog_rock_pillar_02` (15): job ceil->floor; size 0.47x1.11; shape 0.5->0.2
- `tut_rocks_0004_05` -> `fungd_plant_17_0000_a` (15): job floor->wall; solid 0.75->0.4
- `FG_eggs_02_0000_04` -> `fungd_rock_06_0003_a` (14): job floor->wall
- `FG_eggs_02_0002_02` -> `fungd_rock_06_0002_a` (14): job floor->wall
- `Lore_0005_blocker_01` -> `fungd_rock_06_0003_a` (14): job ceil->wall
- `cd_FG_bone_09` -> `fungd_plant_16_0000_Layer-1` (14): job wall->floor
- `egg_pile_0006_01` -> `fungd_rock_06_0001_a` (14): job floor->wall
- `floor_FG_rock_04_0003_03` -> `fungd_rock_06_0003_a` (14): job floor->wall
- `floor_FG_rock_04_0005_01` -> `FC_set__0014_3` (14): job wall->floor; size 3.46x0.79; shape 0.8->3.5
- `hot_spring_layers_0016_Layer-18` -> `fungd_rock_06_0002_a` (14): job floor->wall
- `orb_set_0001_22` -> `fungd_plant_15_0002_a` (14): job floor->wall; solid 0.79->0.4
- `stagdoor_0000_Color-Balance-1-copy-12` -> `fungd_rock_06_0000_a` (14): job floor->wall
- `tut_edge_02_0002_02` -> `fungd_rock_06_0001_a` (14): job floor->wall; size 1.06x0.37; shape 1.1->3.1
- `BG_bone_06` -> `station_BG` (14): size 0.96x0.47; shape 1.0->2.1
- `FG_eggs_11_0003_01` -> `FC_set__0024_fog_rock_pillar_01` (13): job wall->floor
- `egg_pile_0000_07` -> `fungd_rock_06_0001_a` (13): job floor->wall; size 2.60x1.01; shape 1.2->3.1
- `floor_FG_rock_02_0004_Layer-0` -> `fungd_rock_06_0003_a` (13): job floor->wall
- `hot_spring_layers_0012_01-copy-98` -> `fungd_rock_06_0004_a` (13): size 1.08x0.48; shape 0.7->1.5
- `hot_spring_layers_0017_Layer-19` -> `fungd_rock_06_0003_a` (13): job floor->wall
- `tut_edge_02_0003_01` -> `fog_canyon_bush_mid` (13): job floor->wall
- `floor_FG_rock_05_0001_03` -> `fungd_rock_06_0004_a` (12): job floor->wall; size 1.18x1.97
- `BG_egg_07_0003_Layer-4` -> `station_BG` (12): size 2.59x1.36
- `FG_eggs_04_0001_03` -> `fungd_rock_06_0004_a` (12): job floor->wall
- `cd_lift_cords` -> `fungd_vine_01` (12): size 0.20x0.44; shape 0.8->0.3
- `hot_spring_layers_0014_Layer-17` -> `fungd_rock_05_0000_a` (12): job wall->free; size 0.46x0.83
- `hot_spring_layers_0015_Layer-23` -> `fungd_wall_02` (12): job floor->wall; size 0.58x1.71; shape 1.0->0.3
- `lamp_02` -> `fungd_wall_02` (12): job ceil->wall
- `fung_acid_BG_04_0000_a` -> `fungd_rock_06_0002_a` (12): size 2.35x0.43; shape 0.6->3.6
- `fung_acid_BG_04_0001_a` -> `fungd_plant_17_0001_a` (12): job wall->ceil; size 1.72x0.79; shape 0.8->1.8
- `FG_eggs_04_0002_02` -> `fungd_rock_07_0002_Layer-2` (11): job floor->wall
- `FG_eggs_04_0003_01` -> `ancient_wall_pieces_0000_a_mushroom` (11): job floor->wall; size 0.73x1.77; shape 4.7->1.9
- `hot_spring_layers_0065_01-copy-45` -> `fungd_vine_01` (11): size 0.22x0.61; shape 0.9->0.3
- `orb_set_0019_04` -> `fungd_plant_17_0000_a` (11): solid 0.75->0.4
- `tut_edge_02_0001_03` -> `fungd_wall_03` (11): job floor->ceil; size 1.86x3.05
- `floor_FG_rock_06_0003_01` -> `fungd_rock_06_0004_a` (10): job floor->wall
- `lamp_cave_01_l` -> `fungd_plant_17_0006_a` (10): job ceil->free; size 1.72x1.01
- `storeroom_shrunk_0000_4` -> `imported/fc_storeroom_shrunk_0000_4` (9): job ceil->?
- `floor_FG_rock_05_0000_04` -> `fungd_rock_06_0004_a` (9): job floor->wall; shape 2.9->1.5
- `FG_eggs_04_0000_04` -> `fungd_rock_06_0003_a` (9): job floor->wall
- `03005` -> `fungd_plant_15_0004_a` (9): job ceil->free; size 3.49x1.64; shape 0.5->1.1
- `FG_bone_pile` -> `fungd_rock_06_0002_a` (9): job floor->wall
- `floor_FG_rock_01_0004_02` -> `fungd_rock_06_0004_a` (9): job floor->wall
- `orb_set_0002_21` -> `fungd_plant_17_0000_a` (9): job floor->wall; solid 0.8->0.4
- `orb_set_0005_16` -> `fungd_plant_16_0001_Layer-2` (9): job ceil->free; size 0.63x0.49
- `town_grave_cross_bits_01_0017_Color-Balance-1-copy-9` -> `fungd_wall_01` (9): job ceil->wall
- `weight_02` -> `fungd_vine_01` (9): job ceil->floor
- `floor_FG_rock_01_0003_03` -> `fungd_rock_06_0004_a` (8): job floor->wall
- `grub_homes_0002_Color-Balance-1-copy-5` -> `FC_set__0024_fog_rock_pillar_01` (8): job ceil->floor; size 0.67x0.40
- `highway_FG_0015_Layer-70` -> `fungd_wall_02` (8): job ceil->wall; shape 0.8->0.3
- `stagdoor_0006_Color-Balance-1-copy-18` -> `fungd_rock_06_0001_a` (8): job floor->wall
- `town_layered_0009_28` -> `imported/fc_town_layered_0009_28` (7): job ceil->?
- `white_light` -> `light_effect_v02` (7): size 0.48x0.52
- `FG_eggs_02_0003_01` -> `fungd_rock_06_0002_a` (7): job floor->wall
- `bg_highway_bridge_0003_2` -> `fungd_rock_06_0003_a` (7): job ceil->wall
- `cd_FG_bone_05` -> `fungd_plant_17_0005_a` (7): job wall->floor
- `cd_FG_bone_06` -> `fungd_plant_17_0000_a` (7): job floor->wall
- `deepnest_spider_pieces_0013_f` -> `fungd_rock_07_0002_Layer-2` (7): job floor->wall
- `floor_FG_rock_02_0000_Layer-1` -> `fungd_rock_06_0001_a` (7): size 3.13x1.11; shape 1.1->3.1
- `floor_FG_rock_04_0002_04` -> `fungd_rock_05_0000_a` (7): job wall->free
- `floor_FG_rock_06_0002_02` -> `FC_set__0012_1` (7): job floor->wall
- `highway_FG_0014_Layer-71` -> `FC_set__0023_fog_rock_pillar_02` (7): job ceil->floor; shape 0.5->0.2
- `orb_set_0020_03` -> `fungd_plant_17_0000_a` (7): job floor->wall; solid 0.79->0.4
- `tut_edge_02_0000_04` -> `fungd_rock_06_0001_a` (7): job floor->wall
- `fung_vine_cut000` -> `fungd_vine_01` (7): job wall->floor
- `statue_01` -> `imported/fc_statue_01` (6): job ceil->?
- `FG_eggs_07_0000_06` -> `fog_canyon_plants_0011_2` (6): size 0.89x3.67; shape 1.3->0.3; solid 0.8->0.32
- `fungd_vine_02_0002_Layer-3` -> `fungd_vine_01` (6): shape 0.2->0.3
- `Mines_Layered_0035_a` -> `fungd_plant_17_0000_a` (6): job floor->wall; solid 0.79->0.4
- `fung_bg_rocks_full_01` -> `fungd_plant_17_0000_a` (6): job floor->wall
- `Mini_totems_0000_7` -> `fungd_floor_01` (6): job ceil->floor
- `brk_bottle` -> `fungd_rock_06_0004_a` (6): job floor->wall
- `cd_BG_egg_03` -> `fungd_plant_17_0000_a` (6): job floor->wall; solid 0.75->0.4
- `cd_FG_bone_02` -> `fungd_rock_06_0001_a` (6): job floor->wall
- `cd_tollbooth_lamp` -> `fungd_plant_17_0006_a` (6): job floor->free; size 2.39x0.75; shape 0.3->0.9
- `cliffs_lamp` -> `fungd_rock_06_0002_a` (6): job ceil->wall; size 1.56x0.28; shape 0.6->3.6
- `floor_FG_rock_01_0002_04` -> `fungd_rock_06_0000_a` (6): job floor->wall
- `highway_FG_0011_Layer-74` -> `fungd_wall_02` (6): job ceil->wall
- `rocks_right_left2_BG_02` -> `fungd_wall_02` (6): size 0.29x0.46
- `vil_lamp_02` -> `FC_set__0024_fog_rock_pillar_01` (6): job ceil->floor
- `sign_post_02` -> `imported/fc_sign_post_02` (5): job ceil->?
- `brk_cart_02` -> `fungd_rock_06_0004_a` (5): job ceil->wall; size 0.65x0.51
- `Mines_Layered_0033_a` -> `fungd_plant_16_0000_Layer-1` (5): job wall->floor
- `Mines_Layered_0034_a` -> `fungd_rock_06_0004_a` (5): job floor->wall
- `floor_FG_rock_06_0001_03` -> `FC_set__0013_ee` (5): job floor->wall
- `station_pole` -> `fungd_wall_02` (5): job ceil->wall
- `fung_acid_BG_03_0001_a` -> `FC_set__0024_fog_rock_pillar_01` (5): job wall->floor
- `FG_eggs_05_0000_02` -> `fungd_rock_06_0002_a` (4): job floor->wall; size 2.13x0.69; shape 1.2->3.6
- `FG_eggs_05_0001_01` -> `fungd_rock_06_0004_a` (4): job floor->wall
- `Fog` -> `fungus_fog` (4): size 2.23x1.70
- `Lore_0004_blocker_02` -> `fungd_wall_01` (4): job ceil->wall
- `cd_FG_bone_03` -> `fog_canyon_bush_mid` (4): job floor->wall
- `orb_set_0000_23` -> `fungd_plant_17_0001_a` (4): job floor->ceil; solid 0.79->0.48
- `vil_lamp_01` -> `FC_set__0023_fog_rock_pillar_02` (4): job ceil->floor; size 0.54x1.08; shape 0.4->0.2
- `Town_BG_0007_01` -> `imported/fc_Town_BG_0007_01` (3): job wall->?
- `town_layered_0011_26` -> `imported/fc_town_layered_0011_26` (3): job floor->?
- `town_layered_0014_23` -> `imported/fc_town_layered_0014_23` (3): job ceil->?
- `grass_01_idle0000` -> `fungd_plant_16_0003_Layer-3` (3): job ceil->wall
- `grass_03_idle0000` -> `FC_set__0007_white_flower` (3): job ceil->wall
- `Mines_Layered_0017_a` -> `fungd_plant_17_0000_a` (3): solid 0.75->0.4
- `Mini_totems_0005_2` -> `FC_set__0024_fog_rock_pillar_01` (3): job ceil->floor
- `Mini_totems_0006_1` -> `FC_set__0023_fog_rock_pillar_02` (3): job ceil->floor; size 0.51x1.29; shape 0.5->0.2
- `attic_0003_4` -> `fungd_rock_06_0004_a` (3): job ceil->wall
- `cd_FG_bone_01` -> `fungd_rock_06_0003_a` (3): job floor->wall
- `cd_lift_cords soft` -> `fungd_vine_01` (3): size 0.19x0.44; shape 0.8->0.3
- `floor_FG_rock_01_0001_05` -> `fungd_rock_06_0004_a` (3): job floor->wall
- `floor_FG_rock_04_0001_05` -> `FC_set__0013_ee` (3): job floor->wall
- `guard_table_02` -> `fungd_rock_06_0004_a` (3): job ceil->wall
- `lore_blocker_0001_3` -> `FC_set__0024_fog_rock_pillar_01` (3): job ceil->floor; size 0.51x1.95; shape 1.1->0.3
- `nail` -> `FC_set__0014_3` (3): job ceil->floor
- `orb_set_0011_12` -> `fungd_plant_15_0003_a` (3): job floor->free; solid 0.79->0.47
- `rancid_egg_standard_base` -> `FC_set__0014_3` (3): job ceil->floor
- `stagdoor_0001_Color-Balance-1-copy-13` -> `fungd_wall_02` (3): job ceil->wall; shape 0.7->0.3
- `town_grave_cross_bits_01_0020_Color-Balance-1-copy-19` -> `FC_set__0024_fog_rock_pillar_01` (3): shape 0.7->0.3
- `tut_rocks_0007_02` -> `fungd_wall_01` (3): job ceil->wall
- `ar_0004_acid_rocks` -> `fungd_plant_16_0001_Layer-2` (3): job wall->free
- `fung_acid_BG_02_0000_a` -> `fungd_plant_15_0003_a` (3): job ceil->free
- `far_BG_rocks` -> `station_BG` (3): job wall->floor
- `town_layered_0000_37` -> `imported/fc_town_layered_0000_37` (2): job floor->?
- `town_layered_0005_32` -> `imported/fc_town_layered_0005_32` (2): job floor->?
- `town_layered_0012_25` -> `imported/fc_town_layered_0012_25` (2): job ceil->?
- `fung_new_0086_a` -> `fog_canyon_bush_mid` (2): job floor->wall
- `fung_new_0089_a` -> `fungd_plant_15_0002_a` (2): job floor->wall
- `lamp_cave_01` -> `fungd_rock_06_0002_a` (2): job ceil->wall; size 4.36x0.64; shape 0.5->3.6
- `left_rubble_03` -> `fog_canyon_plants_0009_4` (2): job floor->ceil; solid 0.62->0.29
- `left_rubble` -> `fog_canyon_plants_0009_4` (2): job floor->ceil; solid 0.75->0.29
- `BG_bone_02` -> `fog_canyon_bush_mid` (2): job floor->wall
- `Mini_Soul_Orb_Collect` -> `fungd_rock_06_0004_a` (2): size 1.91x1.29
- `attic_0006_7` -> `fungd_rock_06_0002_a` (2): job floor->wall
- `cd_FG_bone_07` -> `fungd_plant_17_0000_a` (2): job floor->wall
- `cd_highway_break_back` -> `fungd_wall_02` (2): job floor->wall
- `deepnest_blur_hive` -> `fog_canyon_bush_mid` (2): job floor->wall
- `cd_bridge_collapse_02` -> `fungd_rock_06_0001_a` (2): job floor->wall
- `grass4_idle_00007` -> `fungd_plant_15_0004_a` (2): job ceil->free
- `highway_FG_0012_Layer-73` -> `fungd_wall_01` (2): job floor->wall
- `hot_spring_layers_0003_Color-Balance-1-copy-3` -> `fungd_wall_01` (2): job ceil->wall
- `hot_spring_layers_0004_01-copy-84` -> `fungd_wall_03` (2): job floor->ceil
- `hot_spring_layers_0005_Color-Balance-1-copy-7` -> `fungd_pole_back` (2): job floor->ceil
- `hot_spring_layers_0006_01-copy-86` -> `fungd_wall_01` (2): job floor->wall
- `hot_spring_layers_0025_Layer-14` -> `ancient_wall_pieces_0000_a_mushroom` (2): job floor->wall
- `mine_table_01` -> `fungd_rock_06_0003_a` (2): job ceil->wall
- `mine_table_02` -> `fungd_rock_06_0003_a` (2): job ceil->wall
- `soul_totem_06_b` -> `fungd_plant_17_0005_a` (2): job ceil->floor
- `statue_07_base` -> `FC_set__0024_fog_rock_pillar_01` (2): job ceil->floor; size 0.76x2.30; shape 0.9->0.3
- `town_grave_cross_bits_01_0021_Color-Balance-1-copy-21` -> `fungd_wall_01` (2): job floor->wall
- `well_extension_02` -> `fungd_wall_02` (2): size 1.10x0.36; shape 0.1->0.3
- `fungd_vine_03` -> `fungd_vine_01` (2): size 0.40x1.19; shape 1.0->0.3
- `Town_BG_0000_05_02` -> `imported/fc_Town_BG_0000_05_02` (1): job wall->?
- `Town_BG_0002_04` -> `imported/fc_Town_BG_0002_04` (1): job wall->?
- `Town_BG_0003_03b` -> `imported/fc_Town_BG_0003_03b` (1): job wall->?
- `Town_BG_0005_02b` -> `imported/fc_Town_BG_0005_02b` (1): job wall->?
- `town_layered_0002_35` -> `imported/fc_town_layered_0002_35` (1): job floor->?
- `town_layered_0003_34` -> `imported/fc_town_layered_0003_34` (1): job floor->?
- `town_layered_0004_33` -> `imported/fc_town_layered_0004_33` (1): job wall->?
- `town_layered_0010_27` -> `imported/fc_town_layered_0010_27` (1): job ceil->?
- `town_layered_0013_24` -> `imported/fc_town_layered_0013_24` (1): job ceil->?
- `fung_FG_03` -> `fungd_floor_01` (1): job ceil->floor
- `fungd_roof_vine_01_0001_a` -> `fungd_rock_06_0001_a` (1): size 1.53x0.46; shape 0.9->3.1
- `fungd_roof_vine_01_0004_a` -> `fungd_rock_06_0001_a` (1): size 1.36x0.41; shape 0.9->3.1
- `fungd_floor_rock_03_0001_a` -> `fog_canyon_plants_0009_4` (1): job floor->ceil; solid 0.72->0.29
- `cd_chain` -> `fungd_vine_01` (1): job ceil->floor; size 0.54x0.26; shape 0.2->0.3
- `fungd_roof_vine_01_0000_a` -> `FC_set__0015_fog-canyon-roof` (1): size 4.01x0.48; shape 0.3->2.3
- `02005` -> `fungd_plant_17_0006_a` (1): job ceil->free
- `FG_eggs_03_0000_04` -> `FC_set__0013_ee` (1): job floor->wall; size 2.07x1.02; shape 1.0->2.1
- `FG_eggs_03_0001_03` -> `fungd_rock_05_0000_a` (1): job floor->free
- `FG_eggs_03_0002_02` -> `fungd_rock_06_0000_a` (1): job floor->wall
- `FG_eggs_03_0003_01` -> `fungd_rock_06_0004_a` (1): job floor->wall
- `ar_0005_acid_rocks` -> `FC_set__0012_1` (1): job floor->wall
- `Heart_Piece_01` -> `fungd_rock_06_0003_a` (1): size 1.97x0.97; shape 0.9->1.8
- `Heart_piece_02` -> `FC_set__0013_ee` (1): size 2.94x0.87; shape 0.6->2.1
- `Lore_0003_blocker_03` -> `fungd_wall_03` (1): job floor->ceil
- `Mines_Layered_0018_a` -> `fungd_plant_17_0000_a` (1): job ceil->wall; solid 0.76->0.4
- `attic_0008_9` -> `fungd_wall_01` (1): job ceil->wall
- `bell0000` -> `fungd_rock_06_0004_a` (1): job ceil->wall; size 2.16x0.98; shape 0.7->1.5
- `bell_appear_broken` -> `fungd_rock_06_0003_a` (1): job ceil->wall
- `break0000` -> `fungd_plant_16_0001_Layer-2` (1): job floor->free
- `cd_BG_bone_01` -> `fungd_rock_06_0003_a` (1): job floor->wall
- `cd_BG_egg_04` -> `fungd_plant_17_0000_a` (1): job floor->wall; solid 0.83->0.4
- `cd_BG_well_shaft` -> `fungd_pole_back` (1): job wall->ceil; size 0.26x0.72; shape 0.5->0.2; solid 0.86->0.39
- `cell_BG` -> `fungd_plant_17_0000_a` (1): job floor->wall; solid 0.78->0.4
- `fungd_floor_rock_03_0002_a` -> `bubble_mid_set_0000_4` (1): job floor->wall; solid 0.74->0.43
- `door_glow_01` -> `white_light` (1): job wall->floor
- `floor_FG_rock_04_0000_06` -> `FC_set__0013_ee` (1): job floor->wall
- `grass2_idle_00008` -> `fungd_plant_16_0003_Layer-3` (1): job ceil->wall
- `grass3_idle_00007` -> `FC_set__0007_white_flower` (1): size 0.41x1.13; shape 0.9->0.3
- `guard_table_03` -> `fungd_rock_06_0001_a` (1): job ceil->wall
- `vessel_plinth_0001_2` -> `fungd_rock_06_0001_a` (1): job ceil->wall; shape 1.4->3.1
- `hot_spring_layers_0000_Color-Balance-1-copy-6` -> `FC_set__0024_fog_rock_pillar_01` (1): job ceil->floor
- `hot_spring_layers_0002_Color-Balance-1-copy-4` -> `ancient_wall_pieces_0000_a_mushroom` (1): job ceil->wall
- `hot_spring_layers_0006_Layer-37` -> `fungd_wall_03` (1): job floor->ceil
- `hot_spring_layers_0007_Color-Balance-1-copy-8` -> `fungd_pole_back` (1): job floor->ceil
- `hot_spring_layers_0008_01-copy-90` -> `fungd_wall_01` (1): job floor->wall
- `hot_spring_layers_0010_Layer-39` -> `fungd_wall_02` (1): job floor->wall; size 0.45x0.74
- `hot_spring_layers_0011_Color-Balance-1-copy-10` -> `fungd_wall_01` (1): job ceil->wall
- `hot_spring_layers_0024_Layer-25` -> `FC_set__0024_fog_rock_pillar_01` (1): shape 0.8->0.3
- `hot_spring_layers_0028_Layer-11` -> `ancient_wall_pieces_0000_a_mushroom` (1): job floor->wall
- `hot_spring_layers_0034_Layer-1-copy` -> `fog_canyon_bush_mid` (1): job floor->wall
- `hot_spring_layers_0035_Layer-2` -> `fungd_wall_03` (1): job floor->ceil; size 0.72x0.32; shape 0.5->1.2
- `hot_spring_layers_0036_Layer-8` -> `fungd_wall_01` (1): job floor->wall
- `hot_spring_layers_0037_Layer-3` -> `fungd_wall_03` (1): job floor->ceil
- `hot_spring_layers_0038_Layer-4` -> `fog_canyon_bush_mid` (1): job floor->wall
- `hot_spring_layers_0039_Layer-5` -> `fungd_wall_01` (1): job floor->wall
- `hot_spring_layers_0040_Layer-7` -> `fungd_rock_06_0002_a` (1): job floor->wall
- `left_rubble_05` -> `fungd_rock_06_0003_a` (1): job floor->wall
- `lift_01_layered_0000_Layer-2` -> `FC_set__0014_3` (1): shape 1.4->3.5
- `lore_blocker_0000_4` -> `FC_set__0024_fog_rock_pillar_01` (1): job ceil->floor; size 0.51x1.95; shape 1.1->0.3
- `lore_blocker_0002_2` -> `FC_set__0024_fog_rock_pillar_01` (1): job ceil->floor; shape 0.9->0.3
- `lore_blocker_0003_1` -> `FC_set__0024_fog_rock_pillar_01` (1): job wall->floor; size 0.49x1.98; shape 1.2->0.3
- `mask_shard_plinth_0000_2` -> `fungd_plant_17_0005_a` (1): job ceil->floor
- `rocks_FG_05` -> `station_BG` (1): job wall->floor
- `ruins_resting_extra_bits_0058_Layer-160` -> `fungd_wall_03` (1): job floor->ceil; size 1.32x0.39; shape 0.4->1.2
- `sleep_grimm_bg` -> `fungd_wall_02` (1): job floor->wall
- `soul_totem_04_a` -> `fungd_plant_17_0005_a` (1): job ceil->floor
- `stagdoor_0001_Layer-7` -> `fungd_pole_back` (1): job wall->ceil
- `statue_06_base` -> `fungd_wall_02` (1): job ceil->wall; size 0.72x2.50; shape 1.2->0.3
- `town_grave_cross_bits_01_0018_Color-Balance-1-copy-18` -> `fungd_wall_02` (1): job ceil->wall; shape 0.7->0.3
- `town_grave_cross_bits_01_0028_Color-Balance-1-copy-25` -> `fog_canyon_bush_mid` (1): job floor->wall
- `town_grave_cross_bits_01_0029_Layer-25` -> `station_BG` (1): job wall->floor
- `town_grave_cross_bits_01_0033_Color-Balance-1-copy-29` -> `fungd_wall_01` (1): job floor->wall
- `town_grave_cross_bits_01_0034_Color-Balance-1-copy-30` -> `fungd_wall_01` (1): job floor->wall
- `ar_0001_acid_rocks` -> `FC_set__0015_fog-canyon-roof` (1): size 0.37x0.50
- `rocks_FG_02` -> `fungd_plant_17_0005_a` (1): size 0.78x1.79; shape 1.5->0.7; solid 0.77->0.44
- `pilgrim_path_sign` -> `fungd_wall_02` (1): job ceil->wall; size 0.58x0.49
- `fungd_roof_vine_01_0003_a` -> `fungd_vine_01` (1): job wall->floor; size 0.47x1.07; shape 1.0->0.4
