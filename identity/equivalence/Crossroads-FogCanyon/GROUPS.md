# Crossroads -> Fog Canyon: source groups (phase 3)

One equivalence record per group (identity/README.md). Every agent writes a blind proposal
`Crossroads-FogCanyon/<Gnn>.<agent>.md`; the judge merges into `Crossroads-FogCanyon.md` with votes and dissent.
Groups come from the agreed catalog (re-run tools/identity/groups.py as more batches are judged; ids and judges stay).
`locked` = how many of the group's sprites the user already locked to something (their method; may be unpolished).

| id | sub-area | leaf | sprites | judge | locked | sprites |
|---|---|---|---|---|---|---|
| G001 | Ancestral Mound | Props > Lamps | 1 | Antigravity | 0 | `torch0000` |
| G002 | Black Egg Temple | Architecture > Landmarks > Black Egg Temple | 5 | Cursor | 1 | `boss_door_pieces_0000_mask_teacher`, `boss_door_pieces_0001_mask_beast`, `boss_door_pieces_0002_mask_watcher`, `roof_top`, `temple_int_FG_wall` |
| G003 | Blue Lake | Plants > Bushes | 1 | Claude | 1 | `beach_extras_0004_2` |
| G004 | Crossroads common | Architecture > Machines > Chains and counterweights | 9 | Codex | 2 | `elev_back`, `grub_homes_0000_Color-Balance-1-copy`, `grub_homes_0001_Color-Balance-1-copy-6`, `lift_01_layered_0000_Layer-2`, `lift_01_layered_0001_Layer-1`, `lift_01_layered_0002_Layer-0`, `lift_02_layered_0000_Layer-0`, `lift_02_layered_0001_Layer-1`, `mine_entrance_0015_18` |
| G005 | Crossroads common | Architecture > Supports > Arches | 7 | Antigravity | 5 | `bg_highway_bridge_0000_5`, `cd_archway_02`, `crossroads_false_door_0001_3`, `town_grave_cross_bits_01_0011_Color-Balance-1-copy-11`, `town_grave_cross_bits_01_0030_Color-Balance-1-copy-26`, `tut_door_large_0006_05`, `tut_door_large_0008_03` |
| G006 | Crossroads common | Architecture > Supports > Beams, rails and planks | 1 | Cursor | 1 | `ancient_wall_pieces_0002_a` |
| G007 | Crossroads common | Architecture > Supports > Fences and railings | 1 | Claude | 0 | `cd_arch_fence_01` |
| G008 | Crossroads common | Architecture > Supports > Pillars and columns | 6 | Codex | 3 | `cd_archbase_01`, `cd_pillar_01`, `cd_wall_01`, `crossroads_false_door_0000_4`, `crossroads_false_door_0002_2`, `town_grave_cross_bits_01_0009_Color-Balance-1-copy-13` |
| G009 | Crossroads common | Plants > Infection growth | 6 | Antigravity | 2 | `floor_goop_01`, `floor_goop_02`, `large_blob_010000`, `orange_drip_010000`, `orange_drip_020000`, `vine_03` |
| G010 | Crossroads common | Plants > Lifeblood | 4 | Cursor | 4 | `health_plant_0001_base2`, `health_plant_0005_base1`, `health_plant_010013`, `health_plant_020007` |
| G011 | Crossroads common | Plants > Pods and eggs | 2 | Claude | 2 | `large_blob_020000`, `large_blob_030000` |
| G012 | Crossroads common | Plants > Vines and roots | 2 | Codex | 2 | `vine_01`, `vine_04` |
| G013 | Crossroads common | Props > Furnishings | 5 | Antigravity | 0 | `Heart_Piece_01`, `Heart_piece_02`, `bg_highway_bridge_0002_3`, `bg_highway_bridge_0003_2`, `bg_highway_bridge_0004_1` |
| G014 | Crossroads common | Props > Lamps | 2 | Cursor | 0 | `candle_flame0000`, `elev_lamp` |
| G015 | Crossroads common | Props > Poles > Breakable poles | 5 | Claude | 5 | `pole_01`, `pole_01_base`, `pole_02_base`, `pole_03_base`, `pole_05_base` |
| G016 | Crossroads common | Props > Poles > Decorative poles | 2 | Codex | 1 | `FG_post_01`, `bg_highway_bridge_0001_4` |
| G017 | Crossroads common | Props > Remains | 6 | Antigravity | 6 | `gome_fossil_layered_0000_9`, `gome_fossil_layered_0002_7`, `gome_fossil_layered_0003_6`, `gome_fossil_layered_0005_4`, `gome_fossil_layered_0006_3`, `gome_fossil_layered_0007_2` |
| G018 | Crossroads common | Props > Shrines and totems | 2 | Cursor | 0 | `statue_06_base`, `statue_07_base` |
| G019 | Crossroads common | Props > Signs | 5 | Claude | 2 | `Grimm_town_signs_0000_2`, `cornifer_card`, `direction_sign_breakable_0005_tramway`, `direction_sign_breakable_0006_Layer-0_hot_spring`, `sign_post_03_base` |
| G020 | Crossroads common | Rendering (masks, fills, glows, fog) | 11 | Codex | 0 | `black_solid`, `break_candle_glow`, `elev_lamp_glow`, `hot_spring_layers_0005_01-copy-85`, `mask_beam`, `msk_generic`, `msk_generic_soft`, `torch_glow_01`, `torch_glow_02`, `torch_glow_03`, `town_layered_0027_10` |
| G021 | Crossroads common | Terrain > Ceilings > Cave roofs and stalactites | 21 | Antigravity | 19 | `cd_FG_rock_20`, `cd_big_roof_0000_07`, `cd_big_roof_0001_06`, `cd_big_roof_0002_05`, `cd_big_roof_0004_03`, `cd_big_roof_0005_02`, `cd_big_roof_0006_01`, `roof_03`, `roof_FG_rock_07_0001_05`, `roof_FG_rock_07_0002_04`, `roof_FG_rock_07_0003_03`, `roof_FG_rock_07_0004_02` ... |
| G022 | Crossroads common | Terrain > Distant land | 15 | Cursor | 6 | `BG_bone_01`, `BG_bone_05`, `BG_twist`, `fall_BG_01`, `fall_BG_04`, `fall_BG_05`, `fall_BG_06`, `fall_BG_07`, `fall_BG_11`, `fall_top_03`, `fall_top_04`, `fall_top_05` ... |
| G023 | Crossroads common | Terrain > Floors > Breakable and collapsing floors | 2 | Claude | 2 | `ancient_wall_pieces_0000_a`, `crumble_floor` |
| G024 | Crossroads common | Terrain > Floors > Built floors | 6 | Codex | 6 | `floor_stone_01`, `floor_stone_02`, `highway_01_layered_0000_Layer-2`, `highway_02_layered_0000_04`, `highway_02_layered_0001_03`, `highway_02_layered_0002_02` |
| G025 | Crossroads common | Terrain > Floors > Natural floor strips | 4 | Antigravity | 4 | `floor_layered_0000_04`, `floor_layered_0001_03`, `floor_layered_0002_02`, `floor_layered_0003_01` |
| G026 | Crossroads common | Terrain > Rock > Loose rock | 34 | Cursor | 33 | `FG_rocks_02`, `floor_FG_rock_01_0001_05`, `floor_FG_rock_01_0002_04`, `floor_FG_rock_01_0003_03`, `floor_FG_rock_01_0004_02`, `floor_FG_rock_01_0005_01`, `floor_FG_rock_02_0000_Layer-1`, `floor_FG_rock_02_0001_Layer-2`, `floor_FG_rock_02_0002_Layer-3`, `floor_FG_rock_02_0003_Layer-4`, `floor_FG_rock_02_0004_Layer-0`, `floor_FG_rock_03_0001_04` ... |
| G027 | Crossroads common | Terrain > Rock > Shell and egg clusters | 22 | Claude | 21 | `BG_egg_07_0000_Layer-1`, `BG_egg_07_0001_Layer-2`, `BG_egg_07_0002_Layer-3`, `BG_egg_07_0003_Layer-4`, `BG_egg_07_0004_Layer-6`, `BG_egg_07_0005_Layer-0_0`, `BG_egg_07_0006_Layer-5`, `FG_eggs_07_0002_03`, `FG_eggs_07_0003_02`, `FG_eggs_07_0004_01`, `FG_eggs_09_0002_04`, `FG_eggs_09_0003_03` ... |
| G028 | Crossroads common | Terrain > Spike banks | 1 | Codex | 1 | `spikes_still` |
| G029 | Crossroads common | Terrain > Walls > Built walls | 2 | Antigravity | 0 | `FK_break__0000_wall_default`, `Hallownest_Gate_0016_04` |
| G030 | Crossroads common | Terrain > Walls > Rock and shell walls | 11 | Cursor | 8 | `break_wall_ancient_variant`, `cd_broken_wall`, `cd_broken_wall_FG`, `hot_spring_layers_0012_01-copy-98`, `mid_wall_02_0000_04`, `mid_wall_02_0001_03`, `mid_wall_02_0002_02`, `mid_wall_02_0003_01`, `rocks_right_left_BG_02`, `rocks_right_left_BG_03`, `stagdoor_0001_Color-Balance-1-copy-13` |
| G031 | Dirtmouth | Architecture > Landmarks > Dirtmouth | 2 | Claude | 0 | `bretta_door_ext`, `room_in_ext` |
| G032 | Dirtmouth | Architecture > Machines > Chains and counterweights | 1 | Codex | 0 | `mine_entrance_0014_19` |
| G033 | Dirtmouth | Architecture > Supports > Arches | 1 | Antigravity | 1 | `Hallownest_Gate_0011_09` |
| G034 | Dirtmouth | Architecture > Supports > Fences and railings | 3 | Cursor | 1 | `Hallownest_Gate_0006_14`, `Hallownest_Gate_0017_03`, `town_grave_cross_bits_01_0002_Color-Balance-1-copy-3` |
| G035 | Dirtmouth | Architecture > Supports > Pillars and columns | 2 | Claude | 2 | `Hallownest_Gate_0005_15`, `Hallownest_Gate_0010_10` |
| G036 | Dirtmouth | Props > Furnishings | 1 | Codex | 0 | `bretta_0005_doll_01` |
| G037 | Dirtmouth | Props > Lamps | 1 | Antigravity | 0 | `break_candles_0004_Layer-7` |
| G038 | Dirtmouth | Props > Poles > Decorative poles | 2 | Cursor | 2 | `FG_post_02`, `pole` |
| G039 | Dirtmouth | Props > Shrines and totems | 3 | Claude | 1 | `town_grave_cross_bits_01_0000_Layer-2`, `town_grave_cross_bits_01_0004_Color-Balance-1-copy-5`, `town_grave_cross_bits_01_0005_Color-Balance-1-copy-8` |
| G040 | Dirtmouth | Terrain > Distant land | 4 | Codex | 4 | `right_hill`, `town_grave_cross_bits_01_0006_Color-Balance-1-copy-7`, `town_grave_cross_bits_01_0007_Layer-26`, `town_grave_cross_bits_01_0008_Color-Balance-1-copy-17` |
| G041 | Dirtmouth | Terrain > Rock > Loose rock | 7 | Antigravity | 7 | `FG_rocks`, `Hallownest_Gate_0013_07`, `Hallownest_Gate_0014_06`, `Hallownest_Gate_0015_05`, `Hallownest_Gate_0018_02`, `Hallownest_Gate_0019_01`, `town_grave_cross_bits_01_0001_Layer-1` |
| G042 | Dirtmouth | Terrain > Walls > Rock and shell walls | 4 | Cursor | 4 | `Hallownest_Gate_0000_20`, `Hallownest_Gate_0001_19`, `Hallownest_Gate_0003_17`, `Hallownest_Gate_0007_13` |
| G043 | Grimm Troupe tent | Architecture > Landmarks > Grimm tent | 2 | Claude | 1 | `Grimm_Main_tent_0004_8`, `Grimm_Main_tent_0011_1` |
| G044 | Grimm Troupe tent | Architecture > Machines > Chains and counterweights | 1 | Codex | 0 | `Main_tent_chain_02` |
| G045 | Grimm Troupe tent | Rendering (masks, fills, glows, fog) | 3 | Antigravity | 0 | `grimm_fader`, `grimm_spotlight`, `grimm_tent_beam` |
| G046 | Grubfather's home | Architecture > Landmarks > Grubfather's home | 13 | Cursor | 2 | `grub_homes_0004_Color-Balance-1-copy-7`, `grub_homes_0005_Color-Balance-1-copy-9`, `grub_homes_0006_Color-Balance-1-copy-11`, `grub_homes_0008_Color-Balance-1-copy-15`, `grub_homes_0011_Color-Balance-1-copy-21`, `grub_homes_0012_Color-Balance-1-copy-25`, `grub_homes_0013_Color-Balance-1-copy-27`, `grub_homes_0015_Color-Balance-1-copy-31`, `grub_homes_0016_Color-Balance-1-copy-33`, `grub_homes_0017_Color-Balance-1-copy-35`, `grub_homes_0018_Color-Balance-1-copy-37`, `grub_homes_0019_Color-Balance-1-copy-39` ... |
| G047 | Grubfather's home | Architecture > Supports > Beams, rails and planks | 2 | Claude | 1 | `grub_homes_0010_Color-Balance-1-copy-19`, `grub_homes_0014_Color-Balance-1-copy-29` |
| G048 | Grubfather's home | Props > Lamps | 1 | Codex | 0 | `grub_homes_0002_Color-Balance-1-copy-5` |
| G049 | Grubfather's home | Terrain > Walls > Rock and shell walls | 4 | Antigravity | 2 | `hot_spring_layers_0003_01-copy-82`, `hot_spring_layers_0004_01-copy-84`, `hot_spring_layers_0006_01-copy-86`, `hot_spring_layers_0008_01-copy-90` |
| G050 | Howling Cliffs | Architecture > Landmarks > Stag stations | 2 | Cursor | 0 | `stag_depot_0020_a`, `stag_depot_0021_a` |
| G051 | Howling Cliffs | Props > Poles > Decorative poles | 4 | Claude | 1 | `cliffs_moths_0019_Layer-10`, `windy_fabric_010000`, `windy_fabric_020000`, `windy_fabric_030000` |
| G052 | Howling Cliffs | Rendering (masks, fills, glows, fog) | 1 | Codex | 0 | `cliff_mask` |
| G053 | Howling Cliffs | Terrain > Distant land | 4 | Antigravity | 4 | `rocks_right_left2_BG_01`, `rocks_right_left3_BG_04`, `roll_rock_02`, `roll_rock_03` |
| G054 | Howling Cliffs | Terrain > Floors > Natural floor strips | 4 | Cursor | 4 | `Corpse_Candle_0004_a`, `Corpse_Candle_0005_a`, `Corpse_Candle_0006_a`, `Corpse_Candle_0007_a` |
| G055 | Howling Cliffs | Terrain > Rock > Loose rock | 7 | Claude | 7 | `cliffs_layered_02_0000_a`, `cliffs_layered_02_0001_a`, `cliffs_layered_02_0002_a`, `cliffs_layered_02_0003_a`, `cliffs_layered_02_0004_a`, `cliffs_layered_02_0005_a`, `cliffs_layered_02_0006_a` |
| G056 | Howling Cliffs | Terrain > Walls > Rock and shell walls | 34 | Codex | 32 | `cliff_mid_wall`, `cliff_mid_wall_main_0000_3`, `cliff_mid_wall_main_0001_2`, `cliffs_layered_0000_a`, `cliffs_layered_0001_a`, `cliffs_layered_0002_a`, `cliffs_layered_0003_a`, `cliffs_layered_0004_a`, `cliffs_layered_03_0000_a`, `cliffs_layered_03_0001_a`, `cliffs_layered_03_0002_a`, `cliffs_layered_03_0003_a` ... |
