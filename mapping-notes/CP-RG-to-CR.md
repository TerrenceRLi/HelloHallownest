# Crystal Peak + Resting Grounds -> Crossroads (Claude, 2026-12-02 06:20-06:35)

Each Crystal Peak / Resting Grounds picture without a Crossroads cell got one in its own row (renamed `CP→Cr <picture>` /
`RG→Cr <picture>`). The Crossroads cell is **one-way** (never a source), so these rows act only when a Crystal Peak or
Resting Grounds room is reskinned to Crossroads; existing Crossroads -> Greenpath / Fog Canyon reskins are untouched.

Method: same category (`LibraryCategories.cs`), among Crossroads pictures used ≥4 times in Crossroads rooms, the closest in
shape, favouring the most used (the user's rule: what the target style mostly uses for that job). Scale (sx = sy) fits the
source's native size: width for floors/platforms/roofs, height for walls/pillars, area otherwise. All 512 pairs were
looked at on contact sheets (source | target at the fitted size).

Result: **471 matched** (Crystal Peak + Resting Grounds), 41 left without a match on purpose,
10 skipped (no use, no size, or category Other/Fog). Locked cells: unchanged.

## Rules applied on top of the automatic choice

| rule | why |
|---|---|
| conveyor cogs, wheels -> `central_elev_cog` | the automatic pick was an iron fence |
| dream catchers, ropes -> `elev_chain` | picked stalactites |
| crystal clusters / shards -> `cd_FG_rock_20` | Crossroads has no crystals; picks were sacks, a bell, an orange blob, 5x spikes |
| `grimm_wallpaper` -> `BG_twist` | Grimm's red tent wallpaper in caves |
| `candle_flame0000` for a lamp -> `cd_tollbooth_lamp` | a bare flame for lamp shapes |
| `FG_eggs_*` -> `stag_eggs_0003_Layer-7` | the FG_eggs egg is tiny inside a big canvas, masks shrank to specks |
| graves -> `statue_07`; breakable walls -> `cr21_break_wall` | same job |

## Hand fixes (from the sheets)

| source | uses | automatic | now |
|---|---:|---|---|
| `mines_floor_rocks_0001_Layer-2` | 337 | `highway_01_layered_0004_Layer-5` | `Corpse_Candle_0006_a` s0.438 |
| `mine_spike_02` | 333 | `spikes0001` | `cd_FG_rock_20` s1.484 |
| `crystal_spike_shadow` | 330 | `msk_generic_soft` | `cd_FG_rock_20` s0.553 |
| `Mines_Layered_0066_a` | 306 | `tutorial_poles_0003_b1` | `pole_10` s0.735 |
| `conveyor_cog_010002` | 244 | `cd_arch_fence_01` | `central_elev_cog` s0.975 |
| `conveyor_cog_020003` | 215 | `cd_arch_fence_01` | `central_elev_cog` s0.782 |
| `mine_spike_02_bg` | 100 | `large_blob_030000` | `cd_FG_rock_20` s0.469 |
| `summit_crystals_0003_1` | 72 | `storeroom_shrunk_0001_2` | `cd_FG_rock_20` s0.347 |
| `summit_crystals_0002_2` | 70 | `storeroom_shrunk_0001_2` | `cd_FG_rock_20` s0.347 |
| `mine_strut_07_BG` | 47 | `grub_homes_0006_Color-Balance-1-copy-11` | `grub_homes_0014_Color-Balance-1-copy-29` s1.252 |
| `mines_flip_platform_BG` | 44 | `BG_twist` | `central_elev_cog` s1.684 |
| `mine_globe_01_base` | 40 | `roof_FG_rock_08_0001_05` | `elev_chain` s0.24 |
| `dream_catcher_0003_a` | 40 | `roof_FG_rock_08_0001_05` | `elev_chain` s0.573 |
| `laer_bug_scenery_bit` | 39 | `storeroom_shrunk_0001_2` | `cd_FG_rock_20` s0.251 |
| `ruins_resting_extra_bits_0085_Layer-187` | 39 | `statue_07` | `cd_arch_fence_01` s3.809 |
| `rg_bits_02_0008_a-` | 30 | `grub_homes_0020_Color-Balance-1-copy-41` | `cd_arch_fence_01` s2.975 |
| `shelf_tall` | 24 | `grub_homes_0020_Color-Balance-1-copy-41` | `storeroom_shrunk_0001_2` s2.297 |
| `dream_catcher_0004_a` | 23 | `roof_FG_rock_08_0004_02` | `elev_chain` s0.35 |
| `wd_wall_12` | 19 | `stag_depot_0023_a` | `grub_homes_0014_Color-Balance-1-copy-29` s1.434 |
| `wd_wall_02_0001_Layer-2` | 18 | `FG_eggs_11_0001_03` | `pole_10` s1.162 |
| `rest_grounds_break_wall` | 17 | `wall_07_0002_02` | `cr21_break_wall` s0.41 |
| `mines_metal_additions_0002_a` | 15 | `wall_07_0002_02` | `wall_01` s1.707 |
| `mine_globe_02` | 14 | `candle_flame0000` | `cd_tollbooth_lamp` s1.151 |
| `Mines_Layered_0051_a` | 14 | `wall_07_0002_02` | `wall_01` s2.628 |
| `ruins_resting_extra_bits_0060_Layer-162` | 9 | `wall_07_0002_02` | `wall_01` s2.916 |
| `mines_additions_02_0002_a` | 7 | `wall_07_0002_02` | `wall_01` s2.439 |
| `dream_graves_0003_1` | 6 | `storeroom_shrunk_0001_2` | `statue_07` s0.818 |
| `shop_lamp_bug0007` | 5 | `candle_flame0000` | `shop_lamp_bug0001` s1.0 |
| `dream_graves_0000_4` | 5 | `storeroom_shrunk_0001_2` | `statue_07` s0.677 |
| `dream_graves_0001_3` | 5 | `storeroom_shrunk_0002_1` | `statue_07` s0.901 |
| `Mines_Layered_0081_a` | 4 | `stag_depot_0021_a` | `cd_FG_rock_20` s0.2 |
| `ruind_dressing_light_03` | 3 | `break_candles_0002_Layer-3` | `cd_tollbooth_lamp` s1.34 |
| `golems_0000_ropes` | 3 | `roof_FG_rock_08_0000_06` | `elev_chain` s2.147 |
| `2189-0@2x` | 2 | `stag_depot_0021_a` | `cd_FG_rock_20` s0.2 |
| `Mines_Layered_0073_a` | 2 | `brk_barrel_04` | `cd_FG_rock_20` s0.211 |
| `Mines_Layered_0075_a` | 2 | `brk_barrel_04` | `cd_FG_rock_20` s0.2 |
| `Mines_Layered_0077_a` | 2 | `statue_07` | `cd_FG_rock_20` s0.381 |
| `wd_FG_pole_02` | 2 | `tutorial_poles_0003_b1` | `pole_10` s0.939 |
| `elev_plat_l` | 2 | `plat_float_08` | `plat_lifts_0002_a` s1.312 |
| `straight_pipe` | 1 | `cd_arch_fence_01` | `pole_10` s1.457 |
| `2189-1@2x` | 1 | `lift_02_layered_0001_Layer-1` | `cd_FG_rock_20` s0.2 |
| `2189-2@2x` | 1 | `scatter-maps_0002_1` | `cd_FG_rock_20` s0.2 |
| `cryst_cave_0000_Layer-8` | 1 | `brk_barrel_03` | `cd_FG_rock_20` s0.225 |
| `Mines_Layered_0069_a` | 1 | `stag_depot_0021_a` | `cd_FG_rock_20` s0.2 |
| `Mines_Layered_0070_a` | 1 | `stag_depot_0021_a` | `cd_FG_rock_20` s0.2 |
| `Mines_Layered_0072_a` | 1 | `stag_depot_0021_a` | `cd_FG_rock_20` s0.2 |
| `Mines_Layered_0079_a` | 1 | `storeroom_shrunk_0001_2` | `cd_FG_rock_20` s0.331 |
| `Mines_Layered_0080_a` | 1 | `direction_sign_breakable_0006_Layer-0` | `cd_FG_rock_20` s0.33 |
| `ore_thing` | 1 | `statue_08` | `cd_FG_rock_20` s0.351 |
| `Mines_20_extras_0001_1` | 1 | `fungd_arch_back_02` | `stag_depot_0019_a` s0.391 |
| `Mines_Layered_0003_a` | 1 | `fungd_arch_back_02` | `stag_depot_0019_a` s0.72 |
| `Mines_Layered_0004_a` | 1 | `fungd_arch_back_02` | `stag_depot_0019_a` s0.815 |
| `Mines_Layered_0058_a` | 1 | `fungd_arch_back_02` | `stag_depot_0019_a` s0.822 |
| `Mines_Layered_0059_a` | 1 | `fungd_arch_back_02` | `stag_depot_0019_a` s0.634 |
| `Mines_Layered_0090_a` | 1 | `fungd_arch_back_02` | `stag_depot_0019_a` s0.537 |
| `corpse_resting_ground_crypt` | 1 | `cd_mid_wall_detail_03` | `ghost_shrines_0008_bug_corpse_05` s0.877 |
| `cliffs_moths_0007_Layer-4` | 1 | `storeroom_shrunk_0000_4` | `statue_07` s2.283 |
| `rg_mansion_floor_01` | 1 | `Grimm_Main_tent_0009_3` | `floor_stone_01` s4.498 |
| `elev_lamp_glow` | 1 | `hot_spring_layers_0005_01-copy-85` | `grimm_fader` s5.0 |
| `tramway_0016_Color-Balance-1-copy-15` | 1 | `hot_spring_layers_0005_01-copy-85` | `grimm_fader` s5.0 |
| `rg_wall_break_02` | 1 | `wall_07_0002_02` | `cr21_break_wall` s0.75 |

## No Crossroads match (left as they are)

`cd_room_beam_glow`, `Mines_Layered_0010_a`, `Mines_Layered_0042_a`, `mines_metal_thin_floors_0003_a`, `floor_corner1_0000_Layer-1-copy`, `floor_corner2_0000_Layer-1`, `floor_corner2_0001_Layer-0`, `Mines_Layered_0016_a`, `snail_shaman_plinth_0000_fg2`, `toll_booth_front_small`, `summit beam`, `ruins_resting_extra_bits_0098_Layer-198`, `tramway_0025_Color-Balance-1-copy`, `Mansion_0002_a`, `Mines_Layered_0054_c`, `cd_miner_cave2`, `direction_sign_breakable_0003_town`, `ruind_bridge_roof_spike`, `ruin_layered_0055_w`, `ruind_bridge_roof_02`, `cliffs_moths_0008_Layer-5`, `elev_lift`, `rg_bits_02_0052_a`, `rg_bits_02_0057_a`, `rg_bits_02_0058_a`, `tram_box_dark`, `tram_box_lit`, `tramway_0013_Color-Balance-1-copy-3`, `tramway_0018_Color-Balance-1-copy-16`, `tramway_0019_Color-Balance-1-copy-8`, `tramway_0021_Color-Balance-1-copy-12`, `cornifer_card`, `elev_symbol`, `rg_bits_02_0029_a`, `rg_coffin_break_back`, `rg_bits_02_0000_a_beam`, `rg_bits_02_0002_a`, `rg_bits_02_0003_a`, `rg_bits_02_0004_a`, `tramway_0014_Color-Balance-1-copy-17`, `ruin_add_doorbg`

## Known leftovers

- Mines_02 reskinned to Crossroads keeps a soft dark haze under the crystal field and the big pink glow (blur planes /
  special objects, not pictures). Small pink crystals that are breakable/special objects stay pink.
- Tram (Crossroads_46b) and mansion building pieces have no Crossroads counterpart (unmatched above).
- Weak but kept: RG masks -> Crossroads eggs/bones, ornaments -> bell/statues, tram parts -> railings.

Fixtures: `editor/snap/match-cp-rg/` (before/after style-map, renders Mines_02 / RestingGrounds_05 / Mines_18 reskinned
to Crossroads in a test copy). Sheets were in the session scratchpad.
