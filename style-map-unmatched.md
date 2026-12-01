# Unmatched Objects Review List (v3 Round 3 — Section 10, QG Cleanup & Zero-Green Crossroads Pass)

These objects were intentionally left unmatched (or use temporary non-stretched placeholders where noted) rather than force-stretching or swapping them onto mismatched art (such as Dirtmouth houses or Black Egg Temple seals). Grouped by theme and sprite family so you can review everything quickly without sifting through individual layer filenames.

- **v3 Round 3 Audit Summary (`tools/reskin-audit.sh --render`, all 113 exported rooms inspected)**: **0 off-tone targets** and **0 chromatic tint conflicts** across all three directions:
  - `→ Crossroads`: **481** rules (`5` toned), **0** off-tone, **0** chromatic tint conflicts (`12` dark-grey silhouette-safe skips / 82 objs), **2** kept off-tone (`acid_top_version_03_030` ×97 green [allowed], `rancid_egg_standard_base` ×6 warm), **55** leftovers (364 objs; **0** fixable green leftovers — only green `acid_top_version_03_*` + the unmapped unique landmarks `No_eyes_temple_0000_6` and `window_glows`).
  - `→ Greenpath`: **749** rules (`72` toned), **0** off-tone, **0** chromatic tint conflicts (`19` dark-grey silhouette-safe skips / 139 objs), **5** kept off-tone (`rancid_egg_standard_base` ×6, native orange `fungd_spikes_01..03` ×9, `water_fog` ×1 in `Crossroads_30`), **421** leftovers (1,960 objs).
  - `→ Fog Canyon`: **1,007** rules (`144` toned), **0** off-tone, **0** chromatic tint conflicts (`20` dark-grey silhouette-safe skips / 210 objs), **2** kept off-tone (`acid_top_version_03_030` ×92 & `_002` ×7 green [allowed]), **456** leftovers (2,072 objs). **0** Queen's Gardens-only sprites in Fog Canyon membership or targets.
- **Complete-black fill sprites** are skipped automatically across all styles.
- **Unique landmarks awaiting self-toning support (Claude)** are listed in [Needs self-toning support (Claude — `StyleMap.cs:248`)](#needs-self-toning-support-claude--stylemapcs248).
- **Generated art candidates for Codex** are listed in [Needs generated art (Codex)](#needs-generated-art-codex) at the bottom.

## 1. Unmatched in Both Greenpath and Fog Canyon

### Infected Crossroads orange infection (17 sprites in 5 families)
- `small_blob_*` — 7 pieces (Crossroads_22)
- `vine_*` — 4 pieces (Crossroads_21, Crossroads_22)
- `large_blob_*` — 3 pieces (Crossroads_21, Crossroads_22)
- `floor_goop_*` — 2 pieces (Crossroads_22)
- `orange_drip_020000` (Crossroads_22)

### Black Egg Temple & Dreamer seals (30 sprites in 12 families)
- `tmpl_right_*` — 6 pieces (Room_temple)
- `outside_arena_*` — 5 pieces (Crossroads_06)
- `tmpl_left_*` — 4 pieces (Room_temple)
- `boss_door_pieces_*` — 3 pieces (Room_temple)
- `temple_ext_BG_*` — 3 pieces (Crossroads_02)
- `temple_ext_floor_*` — 2 pieces (Room_temple)
- `temple_int_*` — 2 pieces (Room_temple)
- `boss_door` (Room_temple)
- `templ_lamp_01` (Room_temple)
- `temple_ext_01` (Crossroads_02)
- `temple_lamp_03` (Room_temple)
- `temple_plat_wall_01` (Room_temple)

### Grimm Troupe tent & props (35 sprites in 17 families)
- `Grimm_Main_tent_*` — 8 pieces (Grimm_Main_Tent)
- `Grimm_lantern_*` — 6 pieces (Cliffs_01, Cliffs_06)
- `Divine_Room_*` — 4 pieces (Grimm_Divine)
- `Main_tent_*` — 2 pieces (Grimm_Main_Tent)
- `grimm_curtain_*` — 2 pieces (Grimm_Main_Tent)
- `grimm_pole_*` — 2 pieces (Grimm_Main_Tent)
- `Grimm_sleep_heartbeat0002` (Grimm_Main_Tent)
- `Grimm_town_signs_0000_2` (Room_Town_Stag_Station)
- `Grimm_u_chart_extra` (Grimm_Main_Tent)
- `Main_tent_chain_02` (Grimm_Main_Tent)
- `grimm_curtain` (Grimm_Main_Tent)
- `grimm_fader` (Grimm_Main_Tent)
- `grimm_lantern_rag` (Cliffs_06)
- `grimm_rag_main_tent` (Grimm_Main_Tent)
- `grimm_sycophant` (Cliffs_06)
- `grimm_tent_beam` (Grimm_Main_Tent)
- `grimm_wallpaper` (Grimm_Main_Tent)

### Unique Dirtmouth buildings, Town skyline, Mine Entrance & King's Pass gates (117 sprites in 25 families)
- `town_*` — 28 pieces (Town)
- `Hallownest_Gate_*` — 15 pieces (Room_Town_Stag_Station, Town)
- `mine_entrance_*` — 13 pieces (Cliffs_03, Crossroads_07, Town)
- `windy_fabric_*` — 7 pieces (Cliffs_01)
- `fall_BG_*` — 6 pieces (Tutorial_01)
- `Town_BG_*` — 5 pieces (Town)
- `fall_top_*` — 5 pieces (Tutorial_01)
- `break_door_large_piece_*` — 4 pieces (Town)
- `crossroads_false_door_*` — 4 pieces (Crossroads_03, Crossroads_21)
- `roll_rock_*` — 3 pieces (Cliffs_01, Cliffs_02)
- `town_buildings_left_*` — 3 pieces (Town)
- `town_well_*` — 3 pieces (Town)
- `tramway_*` — 3 pieces (Cliffs_03, Crossroads_37, Crossroads_46 (+2))
- `tunnel_FG_*` — 3 pieces (Cliffs_03, Crossroads_47, Room_Town_Stag_Station)
- `tut_door_large_*` — 3 pieces (Town, Tutorial_01)
- `caustic_small_*` — 2 pieces (Crossroads_30, Crossroads_50)
- `cd_room_BG_*` — 2 pieces (Crossroads_04, Crossroads_10)
- `1505-0@2x` (Town)
- `room_in_ext` (Town)
- `station_BG_tunnel` (Cliffs_03, Crossroads_47, Room_Town_Stag_Station)
- `station_BG_tunnel_02` (Cliffs_03, Crossroads_47, Room_Town_Stag_Station)
- `station_FG_tunnel_02` (Cliffs_03, Crossroads_47, Room_Town_Stag_Station)
- `town_MID_left_02` (Town)
- `town_mine_elev_cage000` (Town)
- `town_tmp_BG` (Town)

### Unique NPC, shop, boss, lifeblood & shrine interiors/props (219 sprites in 57 families)
- `Sly_Storeroom_*` — 25 pieces (Room_Sly_Storeroom)
- `stag_depot_*` — 25 pieces (Cliffs_03)
- `grub_homes_*` — 19 pieces (Cliffs_03, Crossroads_07, Crossroads_38)
- `Ouiji_Cave_*` — 11 pieces (Room_Jinn, Room_Ouiji, Town)
- `cd_dead_guardians_*` — 8 pieces (Crossroads_09)
- `nail_cliff_bench_room_bits_*` — 8 pieces (Room_nailmaster)
- `stag_eggs_*` — 7 pieces (Cliffs_03)
- `u_chart_*` — 7 pieces (Grimm_Main_Tent)
- `Mighty_Zote_*` — 6 pieces (Room_Bretta_Basement)
- `abyss_*` — 6 pieces (Cliffs_04, Cliffs_05)
- `gome_fossil_*` — 6 pieces (Crossroads_52)
- `stag_door_side_*` — 5 pieces (Cliffs_02, Cliffs_03)
- `Corpse_Candle_*` — 4 pieces (Cliffs_01, Cliffs_02, Cliffs_04 (+1))
- `Jinn_room_*` — 4 pieces (Room_Jinn)
- `Mapper_home_*` — 4 pieces (Room_mapper)
- `break_candles_*` — 4 pieces (Room_Ouiji, Room_Sly_Storeroom)
- `bretta_*` — 4 pieces (Room_Bretta)
- `cd_egg_guard_corpse_*` — 4 pieces (Crossroads_09, Crossroads_36)
- `storeroom_shrunk_*` — 4 pieces (Crossroads_10)
- `BG_bug_corpse_*` — 3 pieces (Cliffs_01)
- `blue_door_*` — 3 pieces (Cliffs_04, Cliffs_05)
- `cd_lift_*` — 3 pieces (Crossroads_07, Crossroads_33)
- `central_elev_*` — 3 pieces (Cliffs_03, Room_Town_Stag_Station)
- `health_plant_*` — 3 pieces (Cliffs_04)
- `joni_plinth_*` — 3 pieces (Cliffs_05)
- *...and 32 more single-room interior/prop pieces*

### Lights, glows, flames & ambient effects (20 sprites in 19 families)
- `torch_glow_*` — 2 pieces (Crossroads_06, Grimm_Divine, Grimm_Main_Tent)
- `brazier_flame0000` (Crossroads_06)
- `break_candle_glow` (Room_Ouiji, Room_Sly_Storeroom)
- `candle_flame0000` (Room_Ouiji, Room_Sly_Storeroom)
- `candle_flame0001` (Room_Ouiji)
- `candle_flame0002` (Room_Ouiji)
- `candle_flame0003` (Room_Ouiji)
- `candle_flame0004` (Room_Ouiji)
- `candle_flame0005` (Room_Ouiji)
- `central light` (Room_Town_Stag_Station)
- `cliffs_moths_0019_Layer-10` (Cliffs_01)
- `door_glow_01` (Tutorial_01)
- `hot_spring_layers_0033_water_glow` (Crossroads_30)
- `incense_083` (Grimm_Divine)
- `torch0000` (Crossroads_06)
- `torch0001` (Crossroads_06)
- `torch0003` (Crossroads_06)
- `torch0005` (Crossroads_06)
- `white_fader` (Cliffs_05, Crossroads_22)

## 2. Fog Canyon-Only Unmatched (Matched in Greenpath, No Clean Fog Canyon Counterpart)

### Unique NPC, shop, boss, lifeblood & shrine interiors/props (21 sprites)
- `nailmaster_hut_*` — 7 pieces (Room_nailmaster)
- `vessel_plinth_*` — 3 pieces (Crossroads_13, Crossroads_37)
- `ghost_shrines_*` — 2 pieces (Cliffs_01, Cliffs_02, Crossroads_01)
- `nailmaster_hut_EXT_*` — 2 pieces (Cliffs_02)
- `blue_door_0004_blue_vine_06` (Cliffs_05)
- `direction_sign_breakable_0003_ciity` (Crossroads_18, Crossroads_43)
- `health_plant_separate000` (Cliffs_05)
- `nail_cliff_bench_room1` (Room_nailmaster)
- `nailmaster_03_cloth` (Room_Sly_Storeroom, Room_nailmaster)
- `tollbooth_b3_0000_03` (Crossroads_03)
- `tollbooth_bottom_03` (Crossroads_03)

### No clean no-stretch Fog Canyon match (8 sprites)
- `shop_lamp_*` — 2 pieces (Crossroads_03, Crossroads_14, Crossroads_38 (+1))
- `03005` (Town)
- `cd_arch_01` (Crossroads_01)
- `cliffs_pole` (Cliffs_01)
- `hot_spring_layers_0026_Layer-13` (Crossroads_30)
- `pole_02_base` (Crossroads_43)
- `stagdoor_0004_Color-Balance-1-copy-16` (Crossroads_06)

### Crossroads props without Fog Canyon equivalent (carts, barrels, benches, signs) (7 sprites)
- `sign_post_*` — 4 pieces (Crossroads_01, Crossroads_03, Crossroads_10 (+3))
- `brk_cart_*` — 2 pieces (Crossroads_01, Crossroads_04, Crossroads_05 (+2))
- `brk_barrel_04` (Cliffs_03, Crossroads_04, Crossroads_05 (+7))

## 3. Greenpath-Only Unmatched (Could Not Fit Without Ugly Stretching)

### No clean no-stretch Greenpath match (22 sprites)
- `hot_spring_*` — 11 pieces (Cliffs_03, Crossroads_03, Crossroads_04 (+6))
- `ancient_wall_pieces_*` — 2 pieces (Cliffs_02, Crossroads_36, Crossroads_45)
- `927-0@2x_top` (Crossroads_08, Crossroads_16, Crossroads_25 (+5))
- `bell0000` (Cliffs_03)
- `bg_highway_bridge_0002_3` (Crossroads_01, Crossroads_05, Crossroads_10 (+2))
- `cd_pillar_03` (Crossroads_21)
- `rocks_right_left3_BG_04` (Cliffs_01, Cliffs_02, Town)
- `rocks_right_left_BG_02` (Cliffs_02, Town)
- `ruins_resting_extra_bits_0058_Layer-160` (Crossroads_14)
- `town_grave_cross_bits_01_0029_Layer-25` (Town)
- `vil_floor_01` (Crossroads_04)

### Unique NPC, shop, boss, lifeblood & shrine interiors/props (1 sprites)
- `health_plant_0005_base1` (Cliffs_04, Cliffs_05)

## 4. Style-Specific Unique Landmarks (Greenpath / Fog Canyon Rooms)

Kept unchanged by design when reskinning Greenpath, Queen's Gardens, or Fog Canyon/Archive rooms into Crossroads (replaceable green scenery — Hunter's lair teeth, green bug corpses, Sheo's hut exterior/awning, `thorn_plinth`/`no_eyes_plinth`, `acid_waterfall2000*`, `archive_rag`, green Archive tanks/tubes/basins/glows — is now mapped to dark-blue Crossroads counterparts in Round 3):
- **Greenpath**: green acid surfaces (`acid_top_version_03_*`, intentionally kept green), Sheo's interior paintings & table (`painting_*`, `nailmaster_hut_01_*`, `modelling_table`), Mothwing Cloak corpse (`dash_cloak_corpse0000`), and the 3 unique shrine backdrops awaiting self-toning below (`No_eyes_temple_0000_6`, `ghost_shrines_0013_no-eyes`, `Slug_Shrine_0000_a`).
- **Fog Canyon / Archive / Queen's Gardens**: Teacher's Archives warm bronze structural architecture (`Fung_Temple_0008/0009/0011/0012/0014/0019/0021/0022/0029/0034/0035/0036/0037/0038/0040_*`, `Fung_Temple2_0001_2`, `temple_fence`, `Fung_temple_corner`, `fung_temple_bench`, `fung_temple_plat_float`), Overgrown Mound (`Shaman_Hut_Ruin`, `Shaman_Hut_Ruin_Inside`), Shade Gate (`shade_gate_*`), Queen's Gardens corpses (`royal_corpse_*`, `fung_cross_guard_corpse*`), Millibelle's bank sign (`direction_sign_breakable_0003_bank`), Geo/UI props (`HUD_coin_v020004`), and `window_glows` (awaiting self-toning below).

---

## Needs self-toning support (Claude — `StyleMap.cs:248`)

In `editor/HallownestEditor/StyleMap.cs:248`, `StyleMap.Rules()` unconditionally skips `from.key == to.key`, even when `to.HasTone` (`hue`/`sat`/`light`/`tint`) is set (whereas `Reskin.Install()`, `MapView.DrawReplacement()`, and mod `Reskin.Apply()` already support baking and applying toned copies of the same sprite). Changing line 248 from `from.key == to.key` to `(from.key == to.key && !to.HasTone)` unlocks clean in-place toning for these **4 unique hand-drawn cutout/shrine landmarks** that cannot be swapped onto generic geometry without losing their silhouette:

1. **`No_eyes_temple_0000_6`** (`19.50 × 10.76 u`, `Fungus1_34` ×1, raw green `rgb=[0.05, 0.08, 0.06]`, `h=143°`): unique Stone Sanctuary facade with doorway cutout. Recommended Crossroads cell tone: `hue: +75, sat: 0.60`.
2. **`ghost_shrines_0013_no-eyes`** (`15.91 × 8.44 u`, `Fungus1_35` ×1, raw dark slate-teal `rgb=[0.04, 0.07, 0.08]`, `h=199°`): unique giant No Eyes shrine statue head. Recommended Crossroads cell tone: `hue: +25, sat: 0.65`.
3. **`Slug_Shrine_0000_a`** (`22.25 × 14.47 u`, `Room_Slug_Shrine` ×1, raw `rgb=[0.05, 0.08, 0.09]`, `h=200°` with green sunbeams on top): unique Lake of Unn shrine backdrop. Recommended Crossroads cell tone: `hue: +30, sat: 0.65`.
4. **`window_glows`** (`13.35 × 8.53 u`, `Fungus3_47` ×1, raw bright green `rgb=[0.19, 0.42, 0.34]`, `h=160°`): exact multi-window cutout aligned to the `Fung_Temple_0040_35` Archive exterior tower. Recommended Crossroads cell tone: `hue: +60, sat: 0.70`.

---

## Needs generated art (Codex)

Sprites that have no native counterpart of the right **kind, shape, size, and tone** in the target style. Never force-stretch a small sprite onto these; generate dedicated style-matched art once Codex is ready. Tone ranges follow `ANTIGRAVITY-RESKIN-FIXES.md` section 3:
- **Crossroads**: dark blue / blue-grey 200–240° (low saturation ≤ 0.5), near-black, neutral grey.
- **Greenpath**: moss green / leaf green 90–170°, teal 170–190°, dark blue-grey stone underneath.
- **Fog Canyon**: lavender / lilac / pink-purple 250–330°, pale muted lilac bubbles, dark teal fronds, dark blue-grey slate.

### 1. Giant Cliffs & Crossroads Background Cliffs / Rolling Boulders (unmapped to avoid 3–4× stretching)
- **Rows**: `Rock D`, `Rock K`, `Rock X`, `Building EP`
- **Source keys**: `rocks_right_left3_BG_04` (22.6 × 14.6 u), `roll_rock_02` (17.2 × 17.0 u), `roll_rock_03` (16.7 × 15.8 u), `town_tmp_BG` (8.3 × 10.2 u)
- **Styles that need it**: **Greenpath**, **Fog Canyon**
- **Description**: Massive, soft-edged far-background rock silhouettes and towering curved cliff faces used in `Cliffs_01`, `Cliffs_02`, and `Town`. Must stay very dark and low-contrast (brightness matching Cliffs silhouettes) with rounded organic silhouettes so they sit behind the playable foreground without glowing:
  - *Greenpath*: dark mossy stone cliff / oversized overgrown mossy boulder silhouettes (90–170° deep moss highlights over dark 200–220° stone, low brightness).
  - *Fog Canyon*: dark slate-blue / deep indigo canyon boulder & spire silhouettes with subtle sparse lilac bubble ridges along upper rims (250–310° muted lavender + dark blue-grey).

### 2. Large Crossroads Background Boulders (currently dark foliage placeholders; custom sculpted BG rocks preferred)
- **Rows**: `Decoration G`, `Decoration AK`
- **Source keys**: `BG_bone_03` (5.4 × 5.5 u, scaled 3–4× in rooms), `BG_bone_06` (7.0 × 6.8 u)
- **Styles that need it**: **Greenpath**, **Fog Canyon**
- **Description**: Rounded ribbed far-background fossil/boulder domes visible behind `Crossroads_05`, `Crossroads_06`, `Crossroads_07`, `Crossroads_14`, `Crossroads_18`, `Crossroads_36`, `Crossroads_38`, `Crossroads_40`, `Crossroads_42`. Should have soft low-contrast painted edges matching their compact square bounding box (5.4 × 5.5 u and 7.0 × 6.8 u) so scaling 3–4× in deep background stays smooth:
  - *Greenpath*: soft-painted dark mossy dome boulders with draped fern silhouettes (90–170° dark moss + dark stone).
  - *Fog Canyon*: soft-painted dark indigo canyon mounds with faint pale-lilac rim glow and a few muted bubbles (250–320° lavender/dark slate).

### 3. Crossroads Arch Colonnade & Ceiling Fan Capitals (currently mapped to temple friezes/stone blocks)
- **Rows**: `Building D`, `Building E`, `Building I`, `Building A`, `Plant T`
- **Source keys**: `cd_archway_01` (3.7 × 2.2 u), `cd_archway_02` (3.7 × 2.3 u), `cd_archway_03` (3.8 × 2.2 u), `cd_archway_04`, `cd_archbase_01` (1.7 × 0.7 u), `fungd_arch_back_02` (3.9 × 3.4 u fan capital)
- **Styles that need it**: **Greenpath**, **Fog Canyon**
- **Description**: Wide hollow semicircular stonework arches (`~3.7 × 2.2 u`), symmetric flat horizontal capitals (`1.7 × 0.7 u`), and fluted fan-shaped vault brackets (`3.9 × 3.4 u`) forming the colonnades of `Crossroads_01`, `Crossroads_05`, `Crossroads_07`, `Crossroads_21`, `Crossroads_40`, `Crossroads_43`, `Crossroads_48`.
  - *Greenpath*: weathered mossy temple arches, mossy flat lintel caps, and vine-draped stone fan capitals (90–170° moss draping over dark blue-grey stone, matching `fungus_stone_short_wall` darkness).
  - *Fog Canyon*: dark blue-grey carved canyon arches with sparse muted lilac bubble clusters along the upper arch curve, and dark teal vine-wrapped fan capitals (250–320° muted lilac + dark slate/teal).

### 4. Greenpath Thorn Hazard Sets (currently mapped to Crossroads spikes / Fog Canyon silhouettes for clean gameplay readability)
- **Rows**: `Spikes P`–`Spikes X`, `Spikes Z`, `Spikes AD`, `Spikes AE` (plus `Spike_BGs_*`, `fungd_spikes_0_000*`, `fungd_spike_13`)
- **Source keys**: `fungd_spikes_09_FG` (11.9 × 5.0 u), `fungd_spikes_08` (10.7 × 4.3 u), `fungd_spikes_01` (3.6 × 2.4 u), `fungd_spikes_02` (2.9 × 2.1 u), `fungd_spikes_03` (2.3 × 2.2 u), `fungd_spikes_05` (4.6 × 4.5 u), `fungd_spikes_06` (4.3 × 3.5 u), `fungd_spikes_07` (2.2 × 3.3 u), `fungd_spike_13` (2.3 × 7.3 u), `Spike_BGs_0000_Layer-33` (5.5 × 1.5 u), `Spike_BGs_0002_Layer-35` (3.8 × 1.6 u), `Spike_BGs_0004_Layer-37` (5.6 × 1.9 u), `Spike_BGs_0005_Layer-32` (6.0 × 2.1 u), `thorn_mid_back` (4.1 × 5.1 u), `thorn_mid_back_02` (3.4 × 4.5 u), `fungd_spikes_0_0000_e` through `0004_a` (4.2–7.7 × 4.3–15.1 u)
- **Styles that need it**: **Crossroads**, **Fog Canyon**
- **Description**: Dense hazard bands and curved thorn brambles used in `Fungus1_09`, `Fungus1_14`, `Fungus1_15`, `Fungus1_30`, and `Fungus3_03`. Must preserve each sprite's exact silhouette and hazard footprint so player colliders match visually:
  - *Crossroads*: jagged dark iron-blue spikes, barbed fossil spines, and tangled dark grey-blue metal/bone brambles (200–240° dark blue-grey + near-black, zero orange or green).
  - *Fog Canyon*: barbed dark teal-indigo vine tangles with sharp pale-lilac crystalline thorns (250–320° muted lilac tips + dark teal/slate stems, zero warm orange or leaf green).

### 5. Crossroads Blue Lake Panoramic Backdrop & Shore Props (unmapped in Crossroads_50)
- **Rows**: *(not yet in style-map rows — unique to `Crossroads_50`)* + `Light L`
- **Source keys**: `Blue_Lake_0000_blue_lake` (8.6 × 2.5 u), `Blue_Lake_0002_blue_lake` (5.3 × 1.5 u), `Blue_Lake_0004_blue_lake` (17.0 × 16.2 u), `Blue_Lake_0005_blue_lake` (13.3 × 15.3 u), `Blue_Lake_0006_blue_lake` (19.4 × 15.3 u), `_0000_blue_shell1` through `_0006_blue_shell1` (1.2 × 1.2 u to 10.5 × 13.1 u), `beach_extras_0000_6` through `0005_1` (1.1–5.6 × 1.2–1.6 u), `caustic_small_000`
- **Styles that need it**: **Greenpath**, **Fog Canyon**
- **Description**: Vast underground lake cavern dome layers (13–19 × 15–16 u), giant ribbed shell rocks on the far shore (`10.5 × 13.1 u`), and small shoreline pebbles/shells (`~1.5 × 1.5 u`) in `Crossroads_50`.
  - *Greenpath*: serene underground mossy emerald lake cavern domes, overgrown moss-covered shoreline boulders, and emerald-teal water caustics (90–190° moss green/teal + dark blue-grey stone).
  - *Fog Canyon*: misty lilac-indigo underground cavern lake domes, dark slate shoreline rocks with sparse muted lavender bubbles, and soft violet caustics (250–330° lavender/indigo + dark teal-slate).

### 6. Fog Canyon Painted Lavender Background Panels (Section 10 Item 6 — for Fog Canyon → Crossroads / Greenpath)
- **Rows**: `Roof F`, `Roof N`, `Wall BK` (where `FC_set__0015_fog-canyon-roof`, `FC_set__0017_fog_canyon_wall_01_mid`, and `fog_canyon_FG` are scaled 6–10× as deep painted backdrops in `Fungus3_01`, `Fungus3_02`, `Fungus3_24`, `Fungus3_25`, `Fungus3_25b`, `Fungus3_26`, `Fungus3_27`, `Fungus3_28`, `Fungus3_30`, `Fungus3_35`)
- **Source keys**: `FC_set__0015_fog-canyon-roof` (4.6 × 2.1 u native, scaled up to 32 × 14 u in BG), `FC_set__0017_fog_canyon_wall_01_mid` (4.1 × 3.7 u native, scaled up to 20 × 18 u in BG), `fog_canyon_FG` (5.0 × 2.8 u, scaled up to 48 × 27 u in BG)
- **Styles that need it**: **Crossroads**, **Greenpath**
- **Description**: Soft-focus painted background rock canopies and distant foggy cavern masses that Fog Canyon scales up heavily in deep parallax (`z = 14–60`). Dedicated soft-painted background cloud/rock masses without sharp foreground pebbles will look smoother than repurposed foreground rocks:
  - *Crossroads*: soft dark blue-grey vaulted cavern arches and blurred fossil rock shelves (200–240° low-sat dark blue, near-black edges).
  - *Greenpath*: soft deep moss-green & dark teal distant overgrown foliage canopies and blurred mossy cliffs (90–190° dark moss/teal).

### 7. Crossroads_07 Ornate Elevator Framing & Wide Lintels (currently using mossy roof/arch placeholders)
- **Rows**: `Building CM`, `Building BI`, `Background BJ` (and `hot_spring_layers_0073/0075/0080/0081`)
- **Source keys**: `cd_lift_top` (12.3 × 13.2 u), `elev_mid_back` (7.1 × 8.0 u), `hot_spring_layers_0072_01-copy-59` (11.4 × 5.0 u), `hot_spring_layers_0073_01-copy-61` (17.3 × 3.5 u), `hot_spring_layers_0075_01-copy-64` (8.2 × 2.9 u), `hot_spring_layers_0080_01-copy-72` (17.2 × 13.6 u), `hot_spring_layers_0081_01-copy-74` (12.5 × 5.4 u)
- **Styles that need it**: **Greenpath**, **Fog Canyon**
- **Description**: Wide horizontal elevator shaft beams, arched suspension frames, and tall stone lift-shaft backdrops unique to `Crossroads_07`.
  - *Greenpath*: carved overgrown stone temple suspension frames draped in hanging vines and moss (90–170° moss + dark 0.65 grey stone).
  - *Fog Canyon*: dark carved slate elevator lintels and hanging vine-entangled archways accented with subtle muted lavender bubbles (250–320° muted lilac + dark slate/teal).
