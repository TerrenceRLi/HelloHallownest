# T-065 · Rolling Strict Greenpath Drawing Queue Review (Codex T-064)

**Current status (Parts 1–40, Codex `2789a34`..`d73a126`: 180 unique sprites reviewed): ALL 180/180 PASS · 0 REDO!!**
- Parts 1–20-base (`2789a34`..`3fa9729`: 82 unique sprites): **ALL 82/82 PASS · 0 REDO.**
- Parts 22–23 + 23-redo (`f3a11ae`, `d421be8`, `aea5e42`: 13 sprites): **ALL 13/13 PASS** (`pole_01/02/05/06/07/08` all completely redesigned into Greenpath carved stone/fangs/moss with `holes=0` — zero iron scrollwork!).
- Parts 24–27 (`fe40b1f`, `5e529b8`, `53c6b55`, `3ee1efb`, `3f79e14`: 18 sprites): **ALL 18/18 PASS**.
- Parts 28 + 31-elevator + 34-cog (`8adf0bb`, `058260d`, `2b3d29b`: 4 sprites): **ALL 4/4 PASS** (`central_elev` *FIXED*, `central_elev_cog` *FIXED*, `central_elev_base`, `charm_shop_0001_Color-Balance-1-copy-3`).
- Parts 29–33 (`9d7d458`, `80628c9`, `5a32fcb`, `f128e97`, `cc88c75`, `142fa15`: 18 sprites): **ALL 18/18 PASS** (`FG_post_01/02` + all 16 `grub_homes_0003..0020`).
- Parts 34 + 34-balcony (`2b3d29b`, `19aa689`: 5 new sprites): **ALL 5/5 PASS** (`Hallownest_Gate_0005_15`, `0010_10`, `0016_04`, `0017_03` *FIXED in `19aa689`*, `fung_new_0052_Layer-290`).
- Parts 35 + 35-fossils + 35-moss (`9053047`, `6e9d010`, `618f587`: 7 sprites): **ALL 7/7 PASS *(FIXED in `618f587`)*** — `hot_spring_layers_0034..0040` completely redesigned into shaggy overlapping-leaf Greenpath moss creatures (Mosskin / Mossfly style with leafy fern antlers, zero Crossroads husk shells!) while keeping every single spout-mouth aligned dead-on inside original contours (`t063-gp-b39_hs_moss.png`)!
- Parts 36 + 36-wing (`7dd40bd`, `37b23ee`: 6 sprites): **ALL 6/6 PASS** (`Main_tent_entrance`, `Mapper_home_0003_a_02`, `Mighty_Zote_0022_1`, `main_tent_short_pole`, `map_shop_closed_sign`, `mine_entrance_0011_22` *FIXED in `37b23ee`*).
- Parts 37-cogs & 37 (`ec4d637`, `6e826de`: 9 sprites): **ALL 9/9 PASS** (`mine_entrance_0017_16`, `0018_15`, `0012_21`, `0016_17`, `0019_14`, `0021_12`, `0030_03`, `mine_rail_01`, `mine_rail_joint`).
- Part 38 (`ef935ca`: 6 sprites): **ALL 6/6 PASS** (`Ouiji_Cave_0012/0013/0014`, `nail_cliff_bench_room_bits_0000_12bench`, `ouiji_room_door_ext_back`, `outside_arena_0006_Layer-4`).
- Parts 39 & 40 (`163890b`, `d73a126`: 12 sprites): **ALL 12/12 PASS** (`room_in_ext`, `salubra_ext_02`, `shaman_temple_exterior`, `stag_depot_0015_a`, `stag_depot_0023_a`, `stag_door_side_0004_stag_door_outside1`, `stag_station_front`, `station_FG_tunnel_02`, `station_mid_thing`, `tollbooth_bottom_02`, `tollbooth_top2`, `town_bench`).

Reviewed 2026-12-03 02:11–22:37 MST by Antigravity. Every sprite in `editor/assets/generated-v2/Greenpath/` was inspected on a dark backdrop (`RGB 12,14,24`) — plus magenta alpha-hole & mouth/bore-hole contour close-ups on suspect/hole-sensitive sprites — directly beside its original Crossroads sprite, real in-game Greenpath sprites (`fung_new_0133_Layer-236`, `fung_new_0127_02`, `fungd_wall_rock_03_0003_a`, `fung_floor1_0002_Layer-0`, `fung_new_0122_Layer-245`, `Slug_Shrine_0001_a`), pixel alpha-diff overlays, and its `draw-queue.json` note.

- Comparison sheets: `editor/snap/review-sheets/t063-gp-t065-part1..29.png`, `t063-gp-t065-b16-0.png`, `t063-gp-t065-b16-8.png`, `t063-gp-t065-b17-0.png`, `t063-gp-t065-r1-0.png`, `t063-gp-p_f128e97_0.png`, `t063-gp-p_f128e97_zoom.png`, `t063-gp-p_cc88c75_0.png`, `t063-gp-p_142fa15_0.png`, `t063-gp-p32_33_zoom.png`, `t063-gp-p_2b3d29b_0.png`, `t063-gp-p_2b3d29b_zoom.png`, `t063-gp-gate17_check.png`, `t063-gp-b35_0.png`, `t063-gp-b35_1.png`, `t063-gp-b35_hotspring.png`, `t063-gp-b35_mag.png`, `t063-gp-b37_0.png`, `t063-gp-b37_1.png`, `t063-gp-b37_mag.png`, `t063-gp-b38_0.png`, `t063-gp-b38_mag.png`, `t063-gp-b39_0.png`, `t063-gp-b39_1.png`, `t063-gp-b39_2.png`, `t063-gp-b39_hs_moss.png`.
- Locked check: none of the 180 reviewed sprites has a locked Crossroads→Greenpath mapping in `style-map.json`.
- Dimensions & local overlap luma correlation (`c128`, alpha ≥ 128): all 180 match exact source canvas dimensions and score `c128 <= +0.592` (all under the `0.60` gate).

## Part 1 (`2789a34`) — 1 PASS · 0 REDO

| Sprite | Row | Note | Verdict | `c128` | `oP90 → gP90` (`u40%`) | Reason |
|---|---|---|---|---:|---:|---|
| `cd_dead_guardians_01_0000_08` | `Object CU` | More shaded mawleks corpse, moss covered | **PASS** | +0.075 | 8.8 → 31.3 (94%) | Exact three separated Mawlek corpse cluster positions across the `979×390` canvas (`gM 16.8`, `holes 42→0`), deeply shaded mossy Brooding Mawlek shells cohesive with `cd_dead_guardians_01_0007_01`, draped in authentic `fung_new_0133_Layer-236` / `fung_new_0127_02` purple-shadow heart-leaf moss & sparse glowing specks, bold black outlines, grounded bases. |

## Part 2 (`21a8a8c`) — 4 PASS · 0 REDO

| Sprite | Row | Note | Verdict | `c128` | `oP90 → gP90` (`u40%`) | Reason |
|---|---|---|---|---:|---:|---|
| `cd_dead_guardians_01_0001_07` | `Object CV` | More shaded mawleks corpse, moss covered | **PASS** | +0.234 | 12.3 → 25.8 (97%) | Exact far-right placement inside `763×324` (`IoU 0.89`, `gM 8.0`, `holes 11→0`), deeply shaded near-black Mawlek shell with subtle `fung_new_0133_Layer-236` dark moss cap. |
| `cd_dead_guardians_01_0002_06` | `Object CB` | More shaded mawleks corpse, moss covered | **PASS** | +0.324 | 11.3 → 26.0 (99%) | Exact three-body Mawlek cluster placement (`IoU 0.84`, `gM 7.2`, `holes 0`), deep near-black curled Mawlek shells with subtle dark heart-leaf moss caps and grounded bottoms. |
| `cd_dead_guardians_01_0003_05` | `Object CW` | More shaded mawleks corpse, moss covered | **PASS** | +0.183 | 13.3 → 25.8 (97%) | Exact two separated background Mawlek corpses (`IoU 0.85`, `gM 11.6`, `holes 3→0`) in deep shadow with tiny muted moss caps. |
| `cd_dead_guardians_01_0004_04` | `Object CC` | More shaded mawleks corpse, moss covered | **PASS** | +0.400 | 15.8 → 19.3 (100%) | Exact two ultra-dark far-background mossy Mawlek silhouettes (`IoU 0.75`, `gM 5.7`, `u40 100%`, `holes 0`) matching the deep shaded note. |

## Part 3 (`1c04b17`) — 4 PASS · 0 REDO

| Sprite | Row | Note | Verdict | `c128` | `oP90 → gP90` (`u40%`) | Reason |
|---|---|---|---|---:|---:|---|
| `cd_dead_guardians_01_0005_03` | `Object BK` | More shaded mawleks corpse, moss covered | **PASS** | +0.243 | 23.6 → 37.5 (92%) | Tiny pair of deeply shaded moss-capped Mawlek corpses (`gM 17.3`, `holes 2→0`) in the exact upper-left canvas position with clean flat grounded bases. |
| `cd_dead_guardians_01_0006_02` | `Object CD` | More shaded mawleks corpse, moss covered | **PASS** | +0.194 | 20.3 → 37.2 (91%) | Three separated shaded moss-covered Mawlek corpses stepping down across the right side (`IoU 0.75`, `gM 19.1`, `holes 0`), `fung_new_0133_Layer-236` moss & glowing dots. |
| `cd_egg_guard_corpse_02` | `Decoration CL` | More mawlek corpse, moss covered | **PASS** | +0.293 | 39.4 → 53.7 (83%) | Spot-on hunched moss-covered Brooding Mawlek corpse (`IoU 0.83`, `gM 22.8`, `holes 21→0`), bold black hand-drawn outlines, smooth dark-teal segmented shell + folded claws + `fung_new_0127_02` / `fung_new_0133_Layer-236` purple-shadow moss crown, grounded flat base. |
| `cd_egg_guard_corpse_03` | `Decoration BT` | More mawlek corpse, moss covered | **PASS** | +0.042 | 38.6 → 45.9 (79%) | Spot-on 3/4 side-facing hunched Brooding Mawlek corpse (`IoU 0.82`, `gM 22.4`, `holes 252→0`), sweeping curved armored side plate, folded insect legs grounded at floor, authentic dark moss cap & tiny glowing lime dots. |

## Part 4 (`f1c12e6`) — 6 PASS · 0 REDO

| Sprite | Row | Note | Verdict | `c128` | `oP90 → gP90` (`u40%`) | Reason |
|---|---|---|---|---:|---:|---|
| `cd_egg_guard_corpse_01` | `Decoration AO` | More shaded mawleks corpse, moss covered | **PASS** | +0.177 | 7.1 → 26.5 (94%) | Deep ink-black shaded mossy Mawlek corpse (`IoU 0.82`, `gM 6.2`) matching the `"more shaded"` note with subtle dark `fung_new_0127_02` crown moss & grounded base. |
| `cd_egg_guard_corpse_04` | `Decoration BZ` | More mawlek corpse, moss covered | **PASS** | +0.249 | 40.6 → 44.9 (85%) | Hunched moss-covered Mawlek corpse (`IoU 0.83`, `gM 12.3`, `holes 204→0`) with bold black outlines, curled claws & `fung_new_0127_02` / `fung_new_0133_Layer-236` moss clusters cohesive with `02`/`03`. |
| `outside_arena_0000_Layer-5` | `Background EW` | Greenpath tooth style gate | **PASS** | +0.270 | 30.4 → 57.8 (83%) | Authentic `fungd_spikes_09_FG` Greenpath tooth-fang gate (`1012×1051`, `IoU 0.86`, `gM 20.9`, `holes 6→3`) with flat dark-teal carved fangs, bold black outlines, tiny dull-orange thorns, root moss & wide open entrance channel. |
| `outside_arena_0001_Layer-6` | `Background EX` | Tooth gate with `Background EW` | **PASS** | +0.416 | 29.9 → 47.6 (81%) | Exact companion tooth-gate piece (`IoU 0.91`, `holes 0`, wide clear center channel) matching `outside_arena_0000_Layer-5`. |
| `outside_arena_0002_Layer-7` | `Background EY` | Tooth gate with `Background EW` | **PASS** | +0.475 | 32.1 → 49.6 (84%) | Exact companion tooth-gate piece (`IoU 0.95`, `holes 0`, wide clear center channel) matching `outside_arena_0000_Layer-5`. |
| `outside_arena_0003_Layer-1` | `Background EZ` | Tooth gate with `Background EW` | **PASS** | +0.376 | 29.3 → 56.7 (81%) | Exact companion tooth-gate piece (`IoU 0.96`, `holes 4→5`, wide clear center channel) matching `outside_arena_0000_Layer-5`. |

## Part 5 (`44f253d`) — 4 PASS · 0 REDO

| Sprite | Row | Note | Verdict | `c128` | `oP90 → gP90` (`u40%`) | Reason |
|---|---|---|---|---:|---:|---|
| `stag_depot_0000_a` | `Building BY` | Stag's corpse, covered by moss, shaded | **PASS** | +0.338 | 14.9 → 32.5 (92%) | Deeply shaded moss-covered Stag corpse (`IoU 0.82`, `gM 11.1`, `holes 343→1`), unmistakable horned stag silhouette with bold black ink lines & quiet `fung_new_0133_Layer-236` moss & glowing dots. |
| `stag_depot_0003_a` | `Building DY` | Stag's corpse, covered by moss, carrying seats | **PASS** | +0.111 | 46.4 → 49.8 (80%) | Moss-covered Stag corpse carrying twin carved Greenpath stone seats (`IoU 0.86`, `holes 427→401`), leaf-swirl shell ornamentation, `fung_new_0133_Layer-236` heart-leaf moss tufts & grounded legs. |
| `stag_depot_0004_a` | `Building DZ` | Stag's corpse, covered by moss | **PASS** | +0.290 | 36.8 → 35.5 (92%) | Sleek dark-teal moss-covered Stag corpse (`IoU 0.87`, `gM 18.6`, `holes 374→0`, quieter than original) with subtle leaf-swirl shell carving & `fung_new_0133_Layer-236` moss tufts. |
| `stag_depot_0006_a` | `Building CY` | Stag's corpse, covered by moss, carrying seats | **PASS** | +0.195 | 38.5 → 55.0 (82%) | Companion moss-covered Stag corpse carrying twin mossy Greenpath stone seats (`IoU 0.78`, `holes 291→0`), bold black ink lines & matching shell carving cohesive with `stag_depot_0003_a`. |

## Part 6 (`a1dfdaa`) — 6 PASS · 0 REDO

| Sprite | Row | Note | Verdict | `c128` | `oP90 → gP90` (`u40%`) | Reason |
|---|---|---|---|---:|---:|---|
| `stag_depot_0005_a` | `Building BZ` | Stag's corpse, covered by moss | **PASS** | +0.138 | 35.5 → 32.9 (94%) | Sleek near-black moss-covered Stag corpse (`IoU 0.87`, `gM 10.4`, `holes 343→221` leg gaps) matching Part 5 (`stag_depot_0000/0004_a`) seamlessly with subtle `fung_new_0133_Layer-236` moss clusters. |
| `stag_depot_0007_a` | `Building GO` | Stag's corpse, covered by moss | **PASS** | +0.303 | 35.8 → 55.2 (78%) | Front-quarter horned mossy Stag corpse (`IoU 0.87`, `holes 3306→2526` leg gaps), bold black ink lines, splayed bug legs & authentic `fung_new_0133_Layer-236` / `fung_new_0127_02` moss clusters. |
| `stag_eggs_0000_Layer-4` | `Building CC` | Stag's egg | **PASS** | +0.359 | 30.1 → 40.9 (89%) | Spiralled dark-green Greenpath Stag egg (`IoU 0.95`, `holes 0`, `gM 21.0`) with bold hand-drawn outlines and subtle moss tufts. |
| `stag_eggs_0001_Layer-5` | `Building AD` | Stag's egg | **PASS** | +0.149 | 33.5 → 38.9 (91%) | Companion spiralled dark-green Stag egg (`IoU 0.89`, `holes 0`, `gM 17.8`) cohesive with `stag_eggs_0000`. |
| `stag_eggs_0002_Layer-6` | `Building AX` | Stag's egg, shaded | **PASS** | +0.171 | 32.8 → 29.9 (94%) | Properly darker shaded Stag egg (`"shaded"` note nailed: `gP90 29.9`, `gM 14.6`, `u40 94%`, `IoU 0.89`, `holes 0`). |
| `stag_eggs_0003_Layer-7` | `Building AN` | Stag's egg | **PASS** | +0.082 | 31.5 → 32.2 (94%) | Companion spiralled dark-green Stag egg leaning right (`IoU 0.92`, `holes 0`, `gM 17.3`). |

## Part 7 (`827440b`) — 6 PASS · 0 REDO

| Sprite | Row | Note | Verdict | `c128` | `oP90 → gP90` (`u40%`) | Reason |
|---|---|---|---|---:|---:|---|
| `stag_eggs_0004_Layer-8` | `Building GQ` | Stag's cracked egg piece | **PASS** | -0.057 | 27.8 → 49.0 (79%) | Clean curved cracked dark-green Stag eggshell shard (`63×30`, `holes 0`) matching `stag_eggs_0000..0003`. |
| `stag_eggs_0005_Layer-9` | `Building GR` | Stag's cracked egg piece | **PASS** | +0.283 | 26.5 → 53.9 (68%) | Exact broken dark-green Stag eggshell shard (`85×59`, `IoU 0.98`, `holes 0`) with tiny muted moss edge. |
| `stag_eggs_0006_Layer-3` | `Building GS` | Stag's cracked egg piece | **PASS** | +0.355 | 26.4 → 37.5 (90%) | Hatched hollow spiralled Greenpath Stag eggshell (`155×124`, `IoU 0.89`, `holes 0`, `gM 19.1`) matching the intact eggs seamlessly. |
| `town_grave_cross_bits_01_0028_Color-Balance-1-copy-25` | `Building IB` | House in Dirtmouth, Greenpath style | **PASS** | +0.200 | 42.2 → 47.2 (87%) | Authentic Greenpath Dirtmouth dome house (`IoU 0.89`, `holes 283→1`, `gM 21.1`) built from smooth near-black carved stone bands, bold black outlines, zero wood, topped with `fung_new_0133_Layer-236` dark heart-leaf moss & glowing specks. |
| `town_grave_cross_bits_01_0031_Color-Balance-1-copy-27` | `Building ID` | Part of a house in Dirtmouth, Greenpath style | **PASS** | +0.065 | 30.9 → 42.8 (88%) | Exact cropped arched house-wall piece (`IoU 0.88`, `holes 0`) preserving the exact concave lower-left cutout & bottom-right join, seamlessly matching `0028`. |
| `town_grave_cross_bits_01_0033_Color-Balance-1-copy-29` | `Building IE` | Part of a house in Dirtmouth, Greenpath style | **PASS** | +0.209 | 39.1 → 43.3 (89%) | Exact upright domed house-cap piece (`IoU 0.86`, solid opaque wall `holes 1`) matching `0028`/`0031` seamlessly with subtle `fung_new_0133_Layer-236` crown moss. |

## Part 8 (`efbc7c8`) — 5 PASS · 0 REDO

| Sprite | Row | Note | Verdict | `c128` | `oP90 → gP90` (`u40%`) | Reason |
|---|---|---|---|---:|---:|---|
| `plat_lifts_0004_a` | `Keep plat_lifts_0004_a (Fog Canyon)` | *(none)* | **PASS** | +0.070 | 26.8 → 54.2 (79%) | Clean concave dark Greenpath stone/leaf lift cradle (`holes 2023→3835` open bracket cutouts), aligned top seating rail, upturned ends & central pendant with tiny `fung_new_0133_Layer-236` moss accents, zero Crossroads filigree or wood. |
| `Hallownest_Gate_0006_14` | `Building FT` | *(none)* | **PASS** | +0.241 | 31.2 → 32.6 (94%) | Exact deck line & lower keyhole cutout row (`IoU 0.85`, `gM 10.4`, `holes 9681→11560`), dark curved-blade Greenpath balcony railing replacing Crossroads ironwork, ink-dark stone underside with subtle moss. |
| `Sly_Storeroom_0002_23` | `Object BQ` | *(none)* | **PASS** | +0.007 | 16.8 → 27.8 (96%) | Clean full-span (`904 px`) flat near-black Greenpath stone fascia beam (`IoU 0.90`, `gM 10.8`, `holes 0`) matching `Sly_Storeroom_0012_15` seamlessly, bold black outlines & small heart-leaf moss accents. |
| `attic_0004_5` | `Object D` | *(none)* | **PASS** | +0.453 | 23.0 → 49.6 (85%) | Exact slim flat dark Greenpath plank/stone beam (`IoU 0.93`, `holes 0`, flat plank allowed — zero bark/branches), bold black outlines & subtle moss specks. |
| `hot_spring_layers_0070_01-copy-55` | `Background AQ` | *(none)* | **PASS** | +0.300 | 45.2 → 46.4 (83%) | Exact full-span (`IoU 1.00`, `holes 0`) slender dark Greenpath stone rail matching original brightness (`45.2 → 46.4`) with tiny `fung_new_0133_Layer-236` moss & glowing specks. |

## Part 9 (`231790a`) — 4 PASS · 0 REDO

| Sprite | Row | Note | Verdict | `c128` | `oP90 → gP90` (`u40%`) | Reason |
|---|---|---|---|---:|---:|---|
| `plat_lifts_0002_a` | `Floor BE` | *(none)* | **PASS** | +0.184 | 38.6 → 30.6 (92%) | Exact flat dark Greenpath lift floor slab (`IoU 0.99`, `holes 0→1`, quieter than original `38.6 → 30.6`) built from smooth dark-teal stone blocks matching `plat_lifts_0004_a`. |
| `stag_depot_0016_a` | `Building ED` | *(none)* | **PASS** | +0.381 | 23.8 → 26.1 (94%) | Exact platform deck & open dark blade railing (`IoU 0.81`, `gM 7.3`, `holes 3732→3543`), ink-dark backing mass & organic rounded `fungd_wall_rock_03_0003_a` right-edge stones with tiny moss accents. |
| `stag_depot_0027_a` | `Building GP` | *(none)* | **PASS** | +0.424 | 25.6 → 24.4 (97%) | Exact squared lintel & opaque ink-dark backing (`IoU 0.95`, `gM 7.5`, `holes 0`) framed in smooth dark Greenpath stone (`fungd_wall_rock_03_0003_a` / `Slug_Shrine_0001_a`) cohesive with `stag_depot_0016_a`. |
| `beach_extras_0000_6` | `Platform F` | Lake shore | **PASS** | +0.358 | 120.0 → 29.6 (100%) | Exact sloping lakeside bank (`IoU 0.99`, `gM 12.0`, `u40 99.5%`, `holes 0`), seamless match to `Blue_Lake_0000_blue_lake` & `Blue_Lake_0002_blue_lake` with smooth near-black lakeside rock & dark `fung_new_0133_Layer-236` moss rim. |

## Part 10 (`c0a8d95`) — 2 PASS · 0 REDO

| Sprite | Row | Note | Verdict | `c128` | `oP90 → gP90` (`u40%`) | Reason |
|---|---|---|---|---:|---:|---|
| `Bretta_pedestals_0002_1` | `Cr→Fo Bretta_pedestals_0002_1` | *(none)* | **PASS** | -0.003 | 75.1 → 46.5 (83%) | Exact flat top load-bearing plate, slim vertical shaft (`IoU 0.94`, `holes 0→2`), dark smooth Greenpath slate foot (`fung_new_0065_Layer-293` / `fung_new_0122_Layer-245`) with tiny `fung_new_0133_Layer-236` moss sprig, much quieter than original (`75.1 → 46.5`), zero wood/iron. |
| `cd_arch_01` | `Cr→Fo cd_arch_01` | *(none)* | **PASS** | +0.180 | 52.8 → 48.6 (80%) | Clean slender dark Greenpath carved-stone arch (`IoU 0.72`, `holes 0`), smooth dark uprights (`fung_new_0065_Layer-293`), stepped capitals/feet (`fung_new_0122_Layer-245`), open passage down to grounded feet, subtle `fung_new_0133_Layer-236` crest moss & glowing specks, zero wood/cobbles. |

## Part 11 (`7cfe6ff`) — 2 PASS · 3 REDO

| Sprite | Row | Note | Verdict | `c128` | `oP90 → gP90` (`u40%`) | Reason |
|---|---|---|---|---:|---:|---|
| `Grimm_lantern_0001_1` | `Cr→Fo Grimm_lantern_0001_1` | *(none)* | **PASS** | +0.483 | 46.0 → 40.6 (87%) | Clean slender dark Greenpath carved-leaf/stone lantern post (`175×858`, `IoU 0.99`, `gM 18.1`, quieter than original). Minor advisory: per-row fit left two small horizontal edge slivers (`44 px` at `y=5..11`, `42 px` at `y=108..114`), virtually invisible on dark backdrop — avoid per-row scanline warping going forward. |
| `Grimm_lantern_0001_1_broken` | `Cr→Fo Grimm_lantern_0001_1_bro` | upper half piece of `Cr→Fo Grimm_lantern_0001_1 (generated)` | **PASS** | +0.401 | 49.3 → 41.0 (85%) | Pixel-identical upper half (`y=0..440`) of `Grimm_lantern_0001_1` (`IoU 0.96`, `gM 18.7`, clean horizontal break matching original `y=440` cutoff), directly fulfilling the user note. |
| `Grimm_Main_tent_0005_7` | `Cr→Fo Grimm_Main_tent_0005_7` | *(none)* | **REDO** | +0.096 | 66.7 → 49.4 (85%) | **`532 px` enclosed `alpha=0` holes (`142+141+54+18 px`) punched clean through the solid neck (`y=186..223`)**, turning the original's 100% solid finial collar into spindly root/tendril strands! Redo 100% solid opaque (`holes 0`) carved dark Greenpath stone finial + solid collar/shaft, zero spindly tendrils or interior holes. |
| `Grimm_lantern_0002_2` | `Cr→Fo Grimm_lantern_0002_2` | *(none)* | **REDO** | +0.336 | 35.0 → 42.4 (87%) | **Aggressive per-row horizontal scanline warping** visibly shredded the upper-left dome rim (`x=20..220, y=0..40`) into jagged horizontal streaks, tore a ~100 px notch out of the dome crest, zig-zag sheared the highlight band (`y=55..130`), and ripped transparent slits (`x=420..430, y=99`) through the right rim (`holes 0→57`). Redo without per-row scanline warping: smooth dark Greenpath stone/leaf hood with crisp hand-inked outer rim, un-sheared curved shading, and subtle tucked moss collar at bottom. |
| `grimm_pole_bit` | `Cr→Fo grimm_pole_bit` | *(none)* | **REDO** | -0.010 | 17.3 → 41.1 (90%) | **Wrong silhouettes & misaligned anchor (`IoU 0.57`, `holes 3→229`):** top piece replaced the original's wide asymmetric swooping tent-canopy flap with a symmetrical Victorian fleur-de-lis/acanthus fan capital (losing upper-left & upper-right sweep); bottom piece turned the original's left-anchored diagonal pole wrap (`x≈85..210`) into a right-aligned wall corbel bracket shifted ~60 px right with a `73 px` enclosed cutout (will float off the pole in-game). Redo both pieces matching exact footprints & anchors (`IoU >= 0.80`, `holes 0`): wide asymmetric dark Greenpath swooping leaf/stone awning hood (top) + left-anchored diagonal overlapping leaf/stone-band pole wrap (bottom). |

## Part 12 (`a21d906`) — 2 PASS · 2 REDO

| Sprite | Row | Note | Verdict | `c128` | `oP90 → gP90` (`u40%`) | Reason |
|---|---|---|---|---:|---:|---|
| `Hallownest_Gate_0010_10` | `Cr→Fo Hallownest_Gate_0010_10` | *(none)* | **PASS** | +0.106 | 28.5 → 49.4 (84%) | Clean tall dark Greenpath carved-stone gate jamb (`634×1263`, `IoU 0.99`, `gM 18.4`, `holes 0→50` tiny tip-moss recess invisible at 1:1 on dark backdrop), matching straight mounting edge & curved upper beak with subtle `fung_new_0133_Layer-236` moss accents. |
| `mine_entrance_0030_03` | `Cr→Fo mine_entrance_0030_03` | *(none)* | **PASS** | +0.014 | 31.8 → 48.2 (81%) | Clean slender curved dark Greenpath carved-stone support rib (`237×512`, `IoU 0.99`, `gM 20.3`, `holes 0→19` microscopic only), zero horizontal shear, subtle heart-leaf moss along dark stone. |
| `Hallownest_Gate_0011_09` | `Cr→Fo Hallownest_Gate_0011_09` | *(none)* | **REDO** | +0.019 | 24.6 → 49.9 (82%) | **Catastrophic per-row horizontal scanline tearing across the curved upper stone knee:** **`2,535 px`** of enclosed `alpha=0` horizontal gashes sliced straight through the solid stone bend + smeared horizontal razor streaks across the whole elbow! Redo without per-row scanline warping so the curved stone jamb is 100% solid (`holes 0`) with clean curved hand-inked contours matching `Hallownest_Gate_0010_10`. |
| `grimm_pole_standard` | `Cr→Fo grimm_pole_standard` | *(none)* | **REDO** | +0.121 | 37.0 → 51.1 (79%) | **Floating 2-px horizontal black bar spanning the entire `y=0` top edge**, connecting the left & right tips of the flared capital and trapping **`831 px`** of enclosed `alpha=0` holes across the V-notches, plus horizontal shear notches along the neck. Redo cleanly with open top V-silhouettes (zero `y=0` stray bar) and smooth solid neck (`holes 0`). |

## Part 13 (`2f8c7ed`) — 3 PASS · 2 REDO

| Sprite | Row | Note | Verdict | `c128` | `oP90 → gP90` (`u40%`) | Reason |
|---|---|---|---|---:|---:|---|
| `Sly_Storeroom_0020_75` | `Cr→Fo Sly_Storeroom_0020_75` | *(none)* | **PASS** | +0.177 | 27.7 → 31.1 (95%) | Clean near-black Greenpath carved stone vertical post (`116×798`, `IoU 0.99`, `gM 14.6`, `u40 95%`, `holes 0`) with tiny quiet moss accents. |
| `pole_02_base` | `Cr→Fo pole_02_base` | broken poles | **PASS** | +0.309 | 18.1 → 58.9 (83%) | Crisp slanted broken top edge on a slim dark Greenpath carved-stone pole base (`59×347`, `IoU 0.95`, `gM 25.3`, `u40 83%`, `holes 0`), tiny heart-leaf moss band, directly fulfills `broken poles` note. |
| `ruin_add_pillarend` | `Cr→Fo ruin_add_pillarend` | *(none)* | **PASS** | +0.118 | 36.5 → 48.2 (88%) | Clean miniature stepped dark Greenpath stone pillar end cap (`80×29`, `IoU 0.89`, `gM 18.3`, `holes 0`) with tiny quiet moss flecks. |
| `mine_strut_02` | `Cr→Fo mine_strut_02` | *(none)* | **REDO** | -0.001 | 29.0 → 58.9 (72%) | **Two failures:** (1) **Wood + rope material violation** (`mapping-notes/style-guide.md` forbids wood/bark/timber posts): drawn as split-grain wooden fence posts with splintered wooden bottoms lashed with rope coils; (2) **Beam/brace geometry mismatch (`IoU 0.59`, `u40 72%`)**: top rail shifted well above original, bottom rail slopes the wrong way, diagonal brace shifted off original position. Redo as **dark Greenpath carved stone beams / slate struts** (zero wood grain, zero splintered logs, zero rope wrappings) with subtle heart-leaf moss tucked into joints, matching original rail & diagonal brace positions (`IoU >= 0.80`, `u40 >= 80%`). |
| `nail_cliff_bench_room_bits_0004_8` | `Cr→Fo nail_cliff_bench_room_bi` | *(none)* | **REDO** | +0.214 | 44.7 → 47.2 (80%) | **Per-row horizontal scanline warping** right across the curved stone elbow (`y≈250..360`): smears the curved rock ribs into stretched horizontal stripe bands and tears **`146 px`** of transparent horizontal slits straight through the solid stone arm! Redo without per-row scanline warping so the bent stone beam has clean continuous curved contours and `holes 0`. |

## Part 14 (`e5ab413`) — 5 PASS · 0 REDO

| Sprite | Row | Note | Verdict | `c128` | `oP90 → gP90` (`u40%`) | Reason |
|---|---|---|---|---:|---:|---|
| `stag_depot_0013_a` | `Cr→Fo stag_depot_0013_a` | *(none)* | **PASS** | +0.143 | 18.9 → 56.3 (81%) | Clean double-vaulted dark Greenpath carved-stone arch lintel (`878×323`, `IoU 1.00`, `holes 580→580` exact open pendant ring), smooth crisp arch rims, mossy boulders & `fung_new_0133_Layer-236` leaves crowning spandrels, zero scanline shear. |
| `stag_depot_0017_a` | `Cr→Fo stag_depot_0017_a` | *(none)* | **PASS** | +0.139 | 17.4 → 43.5 (89%) | Companion double-vaulted dark Greenpath carved-stone arch lintel (`914×419`, `IoU 1.00`, `holes 580→580` exact open pendant ring), quieter (`gM 15.4`, `u40 89%`), cohesive with `0013_a` and preserving jagged left & right contact profiles. |
| `stag_depot_0018_a` | `Cr→Fo stag_depot_0018_a` | *(none)* | **PASS** | +0.074 | 5.3 → 40.8 (90%) | Massive double-arch dark Greenpath carved-stone arcade (`1416×880`, `IoU 1.00`, `gM 18.4`, `u40 90%`, `holes 2→2`), both archways 100% open to ground, subtle `fung_new_0133_Layer-236` crown moss cohesive with `0013_a`/`0017_a`. |
| `stag_depot_0019_a` | `Cr→Fo stag_depot_0019_a` | *(none)* | **PASS** | +0.013 | 4.6 → 38.1 (91%) | Single dark Greenpath carved-stone arch wall (`568×628`, `IoU 1.00`, `gM 13.5`, `u40 91%`, `holes 0`), deep quiet stone tones matching `0018_a` seamlessly, clean open archway. |
| `stag_door_side_0002_stag_door_outside3` | `Cr→Fo stag_door_side_0002_stag` | *(none)* | **PASS** | +0.293 | 16.6 → 45.7 (85%) | Slim dark curved Greenpath carved-stone & bud-finial frame rib (`230×875`, `IoU 0.98`, `gM 18.2`, `holes 0→4`), zero alpha gashes and crisp 1:1 dark-backdrop read (minor 1-row step seam at `y≈93` on magenta zoom only, acceptable at game scale). |

## Part 15 (`0562fa9`) — 5 PASS · 0 REDO

| Sprite | Row | Note | Verdict | `c128` | `oP90 → gP90` (`u40%`) | Reason |
|---|---|---|---|---:|---:|---|
| `ancient_wall_pieces_0006_Color-Balance-1-copy-11` | `Cr→Fo ancient_wall_pieces_0006` | an entrance | **PASS** | +0.351 | 13.4 → 49.6 (87%) | Deep pitch-black arched doorway opening backing (`gM 10.4`, `u40 87%`, `IoU 0.81`, `holes 0`) framed cleanly on the left by a dark Greenpath carved-stone entrance jamb with stepped mouldings & tiny `fung_new_0133_Layer-236` moss clusters, flat grounded base, directly fulfills `an entrance`. |
| `ancient_wall_pieces_0008_Color-Balance-1-copy-15` | `Cr→Fo ancient_wall_pieces_0008` | *(none)* | **PASS** | +0.064 | 18.9 → 58.1 (79%) | Smooth curved dark Greenpath carved-stone arch rib (`174×352`, `IoU 0.83`, `holes 0`) cohesive with `0006`, bold black outlines, quiet dark-teal stone segments & subtle heart-leaf moss on outer curve/crest, zero scanline shear. |
| `stag_door_side_0003_stag_door_outside2` | `Cr→Fo stag_door_side_0003_stag` | *(none)* | **PASS** | +0.116 | 10.0 → 49.1 (83%) | Clean razor-slim curved dark Greenpath carved-stone jamb (`150×857`, `gM 19.3`, `holes 0`; `IoU 0.68` solely from thin ~35px stem — DIFF tracks full vertical & top-left arc cleanly) with banded stone collar & tiny moss specks, zero scanline shear. |
| `store_room_0000_a` | `Cr→Fo store_room_0000_a` | *(none)* | **PASS** | -0.085 | 49.9 → 58.2 (77%) | Clean dark Greenpath carved-stone corner arch bracket (`208×329`, `IoU 0.79`, `holes 0`) preserving exact flat top & left mounting edges with tucked heart-leaf moss, zero iron filigree/wood. |
| `store_room_0001_a` | `Cr→Fo store_room_0001_a` | *(none)* | **PASS** | +0.126 | 59.3 → 49.4 (84%) | Clean slender wide dark Greenpath carved-stone segmented arch (`848×341`, quieter than original `59.3 → 49.4`, `u40 84%`, `holes 0`; `IoU 0.60` solely from thin ~20px arc — both grounded feet & full curve match exact anchors) with tiny top moss leaves, zero wood/shear. |

## Part 16 (`c10c043`) — 4 PASS · 1 REDO (3 REDOs FIXED + 1 NEW PASS; 1 REDO open)

| Sprite | Row | Note | Verdict | `c128` | `oP90 → gP90` (`u40%`) | Reason |
|---|---|---|---|---:|---:|---|
| `Grimm_Main_tent_0005_7` | `Cr→Fo Grimm_Main_tent_0005_7` | *(none)* | **PASS** *(FIXED)* | -0.098 | 66.7 → 39.2 (92%) | Part 11 REDO completely fixed! 100% solid opaque dark carved Greenpath stone finial, neck & shaft (`0` `alpha=0` holes, zero spindly tendrils), quieter (`gP90 39.2`, `u40 92%`), exact top finial & bottom contact, subtle moss flecks. |
| `Hallownest_Gate_0011_09` | `Cr→Fo Hallownest_Gate_0011_09` | *(none)* | **PASS** *(FIXED)* | +0.114 | 24.6 → 39.8 (90%) | Part 12 REDO completely fixed! Zero scanline tearing (`0` `alpha=0` holes), crisp dark Greenpath carved-stone jamb matching `Hallownest_Gate_0010_10`, exact left vertical mounting edge (`x=117` to the pixel), top contact (`mid=452` vs `449`), and right wall contact (`y=18`), subtle moss accents. |
| `grimm_pole_standard` | `Cr→Fo grimm_pole_standard` | *(none)* | **PASS** *(FIXED)* | -0.104 | 37.0 → 41.4 (88%) | Part 12 REDO completely fixed! Floating `y=0` bar gone (`0` `alpha=0` holes), clean flared dark Greenpath stone capital & solid dark shaft (`u40 88%`), exact top & bottom contacts. |
| `storeroom_shrunk_0003_3` | `Cr→Fo storeroom_shrunk_0003_3` | *(none)* | **PASS** | -0.012 | 30.1 → 58.0 (84%) | Clean miniature dark Greenpath carved-stone corner bracket post (`65×234`, `0` `alpha=0` holes, `gM 23.2`, `u40 84%`) with exact flat top contact, straight left post edge, and subtle tucked heart-leaf moss; zero wood/filigree. |
| `Grimm_lantern_0002_2` | `Cr→Fo Grimm_lantern_0002_2` | *(none)* | **REDO** | +0.470 | 35.0 → 39.9 (90%) | Scanline tearing is fixed (smooth dark style & `0` `alpha=0` holes), **but geometry flipped into a symmetrical upright funnel centered at `x=230`**: the bottom mounting socket shifted **`73 px` to the LEFT** (`x=[191..271]`, mid `229.8` vs original `x=[260..339]`, mid `302.7`), so the hood will hang off the side of the lantern post in-game! Redo keeping the clean un-warped dark Greenpath stone/leaf look, **but** restore the asymmetric left-leaning crescent sweep with the bottom mounting collar centered at `x≈303` (`[260..340]`). |

## Part 17 (`64a8be1`) — 6 PASS · 0 REDO (2 REDOs FIXED + 4 NEW PASS)

| Sprite | Row | Note | Verdict | `c128` | `oP90 → gP90` (`u40%`) | Reason |
|---|---|---|---|---:|---:|---|
| `ancient_wall_pieces_0010_Color-Balance-1-copy-19` | `Cr→Fo ancient_wall_pieces_0010` | *(none)* | **PASS** | +0.364 | 11.9 → 33.1 (95%) | Deep quiet carved dark Greenpath stone pillar (`193×830`, `IoU 0.84`, `gM 12.9`, `u40 95%`, zero interior holes) with diagonal overlapping leaf/slate bands & bold hand-inked outlines. |
| `big_arch_full` | `Cr→Fo big_arch_full` | *(none)* | **PASS** | +0.081 | 21.1 → 31.3 (96%) | Clean wide dark Greenpath arched lintel (`759×337`, `IoU 1.00`, `holes 0`, `u40 96%`): smooth carved dark-teal stone arch rim with subtle `fung_new_0133_Layer-236` moss clusters, deep shadowed vertical rock wall behind, 100% open archway. |
| `big_arch_half` | `Cr→Fo big_arch_half` | *(none)* | **PASS** | +0.149 | 20.1 → 36.0 (91%) | Exact matching half-arch companion to `big_arch_full` (`358×321`, `IoU 1.00`, `holes 0`, `u40 91%`), seamless curve, moss accents & dark backing. |
| `grimm_pole_bit` | `Cr→Fo grimm_pole_bit` | *(none)* | **PASS** *(FIXED)* | +0.112 | 17.3 → 40.5 (90%) | Part 11 REDO completely fixed (`289×813`, `IoU 1.00`, `a==0 holes 0`)! Both pieces match the exact original swooping canopy-hood top & left-anchored diagonal pole wrap bottom with zero right-shifted corbel or Victorian fan; smooth dark Greenpath leaf-wrap & tiny moss flecks. |
| `nail_cliff_bench_room_bits_0004_8` | `Cr→Fo nail_cliff_bench_room_bi` | *(none)* | **PASS** *(FIXED)* | -0.195 | 44.7 → 38.5 (91%) | Part 13 REDO completely fixed (`607×846`, `IoU 1.00`, `holes 0`, quieter than original `44.7 → 38.5`)! Zero scanline shearing, smooth ink-dark Greenpath bent stone beam with subtle `fung_new_0133_Layer-236` moss along the outer knee. |
| `roll_rock_03` | `Cr→Fo roll_rock_03` | *(none)* | **PASS** | +0.229 | 32.3 → 41.0 (89%) | User unlocked `roll_rock_03` (`lock=[]`); authentic `fungd_wall_rock_03_0003_a` smooth rounded dark Greenpath boulder (`128×121`, `IoU 0.87`, zero interior holes) with bold black hand-drawn outlines & tiny heart-leaf moss tufts. |

## Parts 18 & 19-lantern (`43d1269`, `9cc9f2d`) — 7 PASS · 0 REDO (Final 2 REDOs FIXED + 5 NEW PASS)

| Sprite | Row | Note | Verdict | `c128` | `oP90 → gP90` (`u40%`) | Reason |
|---|---|---|---|---:|---:|---|
| `Grimm_lantern_0002_2` | `Cr→Fo Grimm_lantern_0002_2` | *(none)* | **PASS** *(FIXED)* | +0.329 | 35.0 → 39.4 (91%) | Part 11/16 REDO completely fixed! Smooth un-warped asymmetric left-leaning dark Greenpath stone/leaf hood (`IoU 0.83`, zero interior holes, `u40 91%`) with bottom mounting socket centered at `x=302.8` (`[264..344]`) vs original `x=302.7` (`[260..339]`) — within `0.1 px`! |
| `mine_strut_02` | `Cr→Fo mine_strut_02` | *(none)* | **PASS** *(FIXED)* | +0.118 | 29.0 → 46.0 (85%) | Part 13 REDO completely fixed! Zero wood or rope — now built from dark Greenpath carved stone beams & stone joint collars (`IoU 1.00`, `holes 36615→36615` exact open strut frames, `u40 85%`) with subtle heart-leaf moss tucked into joints. |
| `cd_archway_01` | `Cr→Gr cd_archway_01` | *(none)* | **PASS** | -0.015 | 27.8 → 36.6 (94%) | Clean dark Greenpath carved-stone arch (`236×143`, `IoU 1.00`, `holes 0`, `u40 94%`), smooth dark-teal curved arch rib, `fung_new_0133_Layer-236` moss tufts, deep vertical shadowed rock wall behind, 100% open archway. |
| `cd_archway_01_broken` | `Cr→Fo cd_archway_01_broken` | *(none)* | **PASS** | +0.022 | 25.0 → 36.9 (94%) | Exact matching cracked/broken companion to `cd_archway_01` (`236×143`, `IoU 1.00`, `holes 0`, `u40 94%`) preserving the jagged central breach cleanly. |
| `cd_archway_02` | `Cr→Gr cd_archway_02` | *(none)* | **PASS** | +0.010 | 26.8 → 36.2 (93%) | Matching cohesive Greenpath carved-stone arch (`235×149`, `IoU 1.00`, `holes 0`, `u40 93%`) with bold hand-drawn outlines & subtle crest moss. |
| `cd_archway_03` | `Cr→Fo cd_archway_03` | *(none)* | **PASS** | +0.029 | 27.1 → 34.6 (96%) | Matching cohesive Greenpath carved-stone arch (`242×142`, `IoU 1.00`, `holes 0`, `u40 96%`). |
| `cd_archway_04` | `Cr→Gr cd_archway_04` | *(none)* | **PASS** | +0.017 | 32.3 → 38.2 (92%) | Matching cohesive Greenpath carved-stone half-arch (`116×98`, `IoU 1.00`, `holes 0`, `u40 92%`). |

## Part 20 (`163d110`) — 5 PASS · 1 REDO

| Sprite | Row | Note | Verdict | `c128` | `oP90 → gP90` (`u40%`) | Reason |
|---|---|---|---|---:|---:|---|
| `highway_FG_0007_Layer-78` | `Cr→Fo highway_FG_0007_Layer-78` | *(none)* | **PASS** | +0.113 | 17.7 → 47.8 (81%) | Sleek near-black Greenpath carved-stone spiked post (`76×455`, `IoU 0.72`, zero interior holes — 1-px outer line only) with banded collar & tiny moss flecks, exact vertical axis & finial tip. |
| `hot_spring_layers_0027_01-copy-78` | `Cr→Fo hot_spring_layers_0027_0` | *(none)* | **PASS** | +0.155 | 40.5 → 54.1 (85%) | Clean Greenpath winged carved-stone lintel crest (`790×171`, `IoU 0.83`, zero interior holes) with dark oval central stone, tucked `fung_new_0133_Layer-236` moss clusters & exact flat top contact. |
| `hot_spring_layers_0072_01-copy-59` | `Cr→Fo hot_spring_layers_0072_0` | *(none)* | **PASS** | +0.172 | 19.8 → 38.0 (92%) | Seamless Greenpath carved-stone arch (`728×319`, `IoU 1.00`, `holes 0`, `u40 92%`) matching `big_arch_full` & `cd_archway_01..04`. |
| `hot_spring_layers_0073_01-copy-61` | `Cr→Fo hot_spring_layers_0073_0` | *(none)* | **PASS** | +0.267 | 25.9 → 42.1 (86%) | Cohesive wide winged dark Greenpath carved-stone frieze (`1105×225`, `IoU 1.00`, `holes 0`, `u40 86%`) matching `hot_spring_layers_0027`. |
| `hot_spring_layers_0076_01-copy-66` | `Cr→Fo hot_spring_layers_0076_0` | *(none)* | **PASS** | -0.173 | 15.0 → 33.7 (94%) | Exact half-arch companion (`256×146`, `IoU 1.00`, `holes 0`, `u40 94%`) with subtle `fung_new_0122_Layer-245` pilaster on right edge & crest moss. |
| `cd_pillar_03` | `Cr→Fo cd_pillar_03` | broken base of `Cr→Fo cd_pillar_01 (generated)` | **REDO** | +0.302 | 26.8 → 35.9 (92%) | **Does not match `Cr→Fo cd_pillar_01 (generated)` (`editor/assets/imported/gp2_cd_pillar_01.png`):** Codex drew a ribbed/fluted classical domed pedestal with a jagged splintered stump, whereas `gp2_cd_pillar_01` has a **chunky flat rectangular dark-teal stone plinth + stepped bevel collar supporting smooth stacked rounded Greenpath boulders with moss**. Redo `cd_pillar_03` (`128×72`) with `gp2_cd_pillar_01`'s exact chunky rectangular stone plinth + stepped collar topped by 1–2 broken/cracked smooth rounded boulders & small moss tuft! |

## Part 20-base (`3fa9729`) — 1 PASS · 0 REDO (`cd_pillar_03` REDO FIXED)

| Sprite | Row | Note | Verdict | `c128` | `oP90 → gP90` (`u40%`) | Reason |
|---|---|---|---|---:|---:|---|
| `cd_pillar_03` | `Cr→Fo cd_pillar_03` | broken base of `Cr→Fo cd_pillar_01 (generated)` | **PASS** *(FIXED)* | +0.202 | 26.8 → 49.6 (86%) | Part 20 REDO completely fixed (`128×72`, `IoU 0.87`, `holes 0`, `u40 86%`)! Spot-on twin to `imported/gp2_cd_pillar_01.png`: chunky flat rectangular dark-teal stone plinth with corner crack, stepped rectangular bevel collar, and two smooth rounded Greenpath boulders nestled on top with tiny heart-leaf moss! |

## Parts 22–23 (`f3a11ae`, `d421be8`) — 7 PASS · 6 REDO (Crossroads Wrought-Iron Alpha-Clipping Alert!)

| Sprite | Row | Note | Verdict | `c128` | `oP90 → gP90` (`u40%`) | Reason |
|---|---|---|---|---:|---:|---|
| `hot_spring_layers_0081_01-copy-74` | `Cr→Fo hot_spring_layers_0081_0` | *(none)* | **PASS** | +0.133 | 31.6 → 38.6 (91%) | Completely redesigned interior: dark Greenpath carved-stone arch, mossy leaf clusters (`fung_new_0133_Layer-236`) & smooth carved central pod-stone keeping exact room-fit crop & archway clearance. |
| `left_pillar` | `Cr→Fo left_pillar` | *(none)* | **PASS** | +0.221 | 28.6 → 34.9 (95%) | Authentic `fung_new_0122_Layer-245` / `fung_new_0065_Layer-293` smooth dark Greenpath carved-stone pillar (`IoU 1.00`, `holes 0`, `u40 95%`) with subtle moss leaves. |
| `pole_03` | `Cr→Fo pole_03` | *(none)* | **PASS** | +0.007 | 52.8 → 50.3 (81%) | Clean straight dark Greenpath carved-stone post with banded stone collar & 3 tooth/fang tips (reads as Greenpath stone/fangs, not iron scrollwork) matching `pole_03_base` cleanly. |
| `pole_03_base` | `Cr→Fo pole_03_base` | broken pole bottom | **PASS** | +0.136 | 36.5 → 45.0 (82%) | Clean broken dark Greenpath carved-stone pole stump (`holes 0`) matching `pole_03` seamlessly; fulfills user note. |
| `pole_05_base` | `Cr→Fo pole_05_base` | broken poll bottom | **PASS** | +0.013 | 38.6 → 36.3 (92%) | Clean broken dark Greenpath stone pole stump (`holes 0`, `u40 92%`); fulfills user note. |
| `pole` | `Cr→Fo pole` | *(none)* | **PASS** | +0.124 | 38.3 → 54.2 (82%) | Redesigned dark Greenpath carved-stone post topped with rounded `fung_new_0133_Layer-236` moss leaves & tooth tips (`holes 0`), reads 100% Greenpath. |
| `pole_10` | `Cr→Fo pole_10` | *(none)* | **PASS** | +0.338 | 58.3 → 42.8 (88%) | Slim solid dark Greenpath carved-stone spear-post (`31×210`, `holes 0`, quieter than original `58.3 → 42.8`) with leaf-shaped tip & subtle moss. |
| `pole_01` | `Cr→Fo pole_01` | *(none)* | **REDO** | +0.360 | 40.0 → 48.9 (83%) | **Alpha-clipped to pixel-exact Crossroads wrought-iron scrollwork silhouette (`IoU 1.00`, `holes 628→628`):** keeps exact curled iron side-ears & twin teardrop iron cutouts! Redraw WITHOUT clipping to Crossroads iron alpha: make a solid dark Greenpath carved-stone / moss-wrapped / fang-crowned post keeping only grounded base & overall height/width. |
| `pole_02` | `Cr→Gr pole_02` | *(none)* | **REDO** | +0.049 | 62.1 → 52.9 (86%) | **Alpha-clipped to pixel-exact Crossroads pierced wrought-iron spade scrollwork finial (`IoU 1.00`, `holes 538→538`)!** Redraw WITHOUT clipping to Crossroads iron alpha: solid dark Greenpath carved-stone / fang-tipped / moss-tufted post matching `pole_02_base`'s stone shaft. |
| `pole_05` | `Cr→Fo pole_05` | *(none)* | **REDO** | +0.071 | 67.2 → 39.0 (90%) | **Alpha-clipped to pixel-exact Crossroads wrought-iron scrollwork lantern crest (`IoU 1.00`, `holes 5,098→5,098`)!** Reads as green-tinted Crossroads ironwork. Redraw WITHOUT clipping to Crossroads iron alpha: redesign the crown into Greenpath carved-stone tooth/fang prongs + mossy stone pod/leaves (zero iron curls!), keeping grounded stone shaft matching `pole_05_base`. |
| `pole_06` | `Cr→Fo pole_06` | *(none)* | **REDO** | +0.143 | 68.1 → 52.0 (82%) | **Alpha-clipped to pixel-exact Crossroads wrought-iron scrollwork medallion (`IoU 1.00`, `holes 23,127→23,127`)!** Literally the exact Crossroads iron filigree crest darkened green with a few moss dots. Redraw WITHOUT clipping to Crossroads iron alpha: redesign as a Greenpath carved dark-stone & fang-ribbed crest / mossy stone ornament (keeping overall proportions & bottom attachment, zero iron scrollwork!). |
| `pole_07` | `Cr→Fo pole_07` | *(none)* | **REDO** | +0.251 | 52.3 → 37.9 (91%) | **Alpha-clipped to pixel-exact Crossroads trident wrought-iron scrollwork fence (`IoU 1.00`, `holes 5,623→5,623`)!** Redraw WITHOUT clipping to Crossroads iron alpha: redesign as Greenpath carved-stone / `fungd_spikes_09_FG` fang spikes & solid dark mossy stone frame (keeping grounded feet & overall height/width, zero iron spiral scrollwork!). |
| `pole_08` | `Cr→Fo pole_08` | *(none)* | **REDO** | +0.044 | 59.6 → 40.7 (90%) | **Alpha-clipped to pixel-exact Crossroads Hallownest-seal wrought-iron scrollwork scepter (`IoU 1.00`, `holes 7,574→7,574`)!** Redraw WITHOUT clipping to Crossroads iron alpha: redesign as a Greenpath dark carved-stone / fang-crowned / moss-covered post (keeping grounded base & overall height/width, zero iron filigree!). |

## Part 24 (`fe40b1f`) — 5 PASS · 0 REDO

| Sprite | Row | Note | Verdict | `c128` | `oP90 → gP90` (`u40%`) | Reason |
|---|---|---|---|---:|---:|---|
| `ruin_layered_0031_Layer-56` | `Cr→Fo ruin_layered_0031_Layer-` | *(none)* | **PASS** | +0.319 | 22.4 → 40.3 (90%) | Clean dark Greenpath carved-stone spandrel arch (`388×286`, `IoU 1.00`, `holes 0`, `u40 90%`) with smooth rounded `fungd_wall_rock_03_0003_a` stones & heart-leaf moss tucked along curve. |
| `ruin_layered_0096_Layer-115` | `Cr→Fo ruin_layered_0096_Layer-` | *(none)* | **PASS** | +0.287 | 34.5 → 48.0 (80%) | Clean dark Greenpath carved-stone post (`80×322`, `IoU 0.82`, `holes 0`) with banded stone base & tiny moss accents. |
| `ruind_overhang_l` | `Cr→Fo ruind_overhang_l` | *(none)* | **PASS** | -0.017 | 19.2 → 44.8 (88%) | Crisp dark Greenpath carved-stone overhang arch (`498×294`, `IoU 1.00`, `holes 0`, `u40 88%`) with smooth `fung_new_0122_Layer-245` pilaster foot & subtle moss. |
| `ruins_struts_0001_ruin_strut` | `Cr→Gr ruins_struts_0001_ruin_s` | *(none)* | **PASS** | +0.314 | 49.0 → 44.3 (86%) | Sleek dark carved-stone tooth/fang spire strut (`58×430`, `IoU 0.86`, `holes 11→0`, quieter than original) with tiny moss band, zero iron filigree. |
| `spa_pole` | `Cr→Fo spa_pole` | *(none)* | **PASS** | +0.342 | 41.6 → 46.3 (87%) | Clean compact dark Greenpath carved-stone hook post (`55×140`, `u40 87%`) with small mossy leaf-bud finial (simple single hook silhouette reads cleanly at 1:1). |

## Parts 25, 25-back & 27 (`5e529b8`, `53c6b55`, `3f79e14`) — 9 PASS · 0 REDO

| Sprite | Row | Note | Verdict | `c128` | `oP90 → gP90` (`u40%`) | Reason |
|---|---|---|---|---:|---:|---|
| `ruind_overhang` | `Object BB` | *(none)* | **PASS** | +0.247 | 19.7 → 38.1 (94%) | Exact mirror-mate to `ruind_overhang_l` (`498×294`, `IoU 1.00`, `holes 0`, `u40 94%`), smooth dark Greenpath carved-stone overhang arch with `fung_new_0122_Layer-245` pilaster foot & tucked moss. |
| `town_grave_cross_bits_01_0009_Color-Balance-1-copy-13` | `Cr→Fo town_grave_cross_bits_01` | *(none)* | **PASS** | -0.084 | 50.8 → 45.3 (88%) | Slim dark Greenpath carved-stone column (`88×487`, `IoU 1.00`, `holes 0`, quieter than original) with stepped stone base & tiny moss leaves. |
| `town_grave_cross_bits_01_0011_Color-Balance-1-copy-11` | `Cr→Fo town_grave_cross_bits_01` | *(none)* | **PASS** | +0.005 | 24.8 → 40.0 (90%) | Clean Greenpath carved-stone arch lintel (`225×147`, `IoU 1.00`, `holes 0`, `u40 90%`) with `fung_new_0133_Layer-236` moss & deep dark backing rock. |
| `town_grave_cross_bits_01_0030_Color-Balance-1-copy-26` | `Cr→Fo town_grave_cross_bits_01` | *(none)* | **PASS** | -0.040 | 40.3 → 39.2 (91%) | Crisp corner arch & `fung_new_0122_Layer-245` pilaster foot (`164×250`, `IoU 1.00`, `holes 0`, `u40 91%`) matching `0011` seamlessly. |
| `fungd_arch_back_02` | `Plant T` | *(none)* | **PASS** | -0.028 | 29.7 → 48.5 (86%) | Gorgeous twin-springing Greenpath carved-stone arch pier (`252×218`, `IoU 1.00`, `holes 0`, `u40 86%`) with smooth dark stones & tucked moss. |
| `bretta_door_ext` | `Cr→Fo bretta_door_ext` | *(none)* | **PASS** | +0.280 | 19.5 → 31.9 (93%) | Charming dark Greenpath mossy carved-stone cottage door (`70×205`, `IoU 1.00`, `holes 0`, `u40 93%`) matching Dirtmouth Greenpath houses. |
| `stagdoor_0003_Color-Balance-1-copy-5` | `Building O` | entrance background | **PASS** | +0.047 | 13.5 → 31.2 (94%) | Deep quiet shadowed entrance backing framed in a dark `fung_new_0122_Layer-245` Greenpath carved-stone jamb (`145×576`, `IoU 1.00`, `holes 0`, `u40 94%`), directly fulfills `entrance background`. |
| `stagdoor_0004_Color-Balance-1-copy-9` | `Building W` | *(none)* | **PASS** | +0.211 | 32.8 → 48.5 (83%) | Exact companion Greenpath botanical-carved entrance jamb (`180×567`, `IoU 0.99`, `holes 0`) matching `stagdoor_0003` seamlessly. |
| `tollbooth_bottom_03` | `Building CE` | *(none)* | **PASS** | -0.068 | 25.2 → 37.1 (94%) | Crisp dark Greenpath carved-stone pedestal T-brace (`346×347`, `IoU 1.00`, `holes 0`, `u40 94%`) with smooth rounded top stones & tiny moss. |

## Parts 28 & 29-pods (`8adf0bb`, `9d7d458`) — 6 PASS · 1 REDO

| Sprite | Row | Note | Verdict | `c128` | `oP90 → gP90` (`u40%`) | Reason |
|---|---|---|---|---:|---:|---|
| `central_elev_base` | `Cr→Fo central_elev_base` | *(none)* | **PASS** | +0.114 | 33.5 → 47.3 (84%) | Clean flat dark Greenpath carved-stone elevator cradle (`471×106`, `IoU 1.00`, `holes 0`, `u40 84%`) with subtle moss accents. |
| `central_elev_cog` | `Cr→Fo central_elev_cog` | *(none)* | **PASS** | +0.350 | 28.6 → 38.9 (92%) | Clean dark carved-stone spiral wheel cog (`101×101`, `IoU 1.00`, `u40 92%`, functional curved stone blades — not decorative filigree). |
| `charm_shop_0001_Color-Balance-1-copy-3` | `Cr→Fo charm_shop_0001_Color-Ba` | *(none)* | **PASS** | +0.282 | 32.7 → 54.4 (84%) | Gorgeous Greenpath overlapping-leaf domed sanctuary (`858×608`, `IoU 1.00`, `u40 84%`) with carved stone archway columns, exact lower-left doorway opening, grounded baseline & restrained moss, zero wood/cobbles. |
| `grub_homes_0004_Color-Balance-1-copy-7` | `Cr→Fo grub_homes_0004_Color-Ba` | grub's house | **PASS** | +0.084 | 25.0 → 37.3 (94%) | Cohesive pair of segmented dark Greenpath mossy grub pods (`781×320`, `IoU 1.00`, `holes 0`, `u40 94%`) with `fung_pod_01`/`02` & `stag_eggs` styling. |
| `grub_homes_0005_Color-Balance-1-copy-9` | `Cr→Fo grub_homes_0005_Color-Ba` | grub's house | **PASS** | +0.209 | 21.3 → 44.2 (87%) | Exact matching companion pair of closed mossy Greenpath grub pods (`603×294`, `IoU 1.00`, `holes 0`, `u40 87%`). |
| `grub_homes_0006_Color-Balance-1-copy-11` | `Cr→Fo grub_homes_0006_Color-Ba` | grub's house, make sure the hole is in the same position as original | **PASS** | +0.304 | 23.0 → 40.9 (89%) | Exact bore hole position at upper center of the left pod matching the original pixel-for-pixel, right pod properly closed (`565×308`, `IoU 1.00`, `holes 0`, `u40 89%`), clean dark mossy Greenpath pod facets & leaf buds. |
| `central_elev` | `Cr→Fo central_elev` | *(none)* | **REDO** | +0.080 | 36.7 → 41.8 (89%) | **Alpha-clipped to pixel-exact Crossroads wrought-iron railing & spiral scroll bracket (`IoU 1.00`, `holes 5,144→5,144`):** reads as green-tinted Crossroads wrought ironwork! Redraw WITHOUT clipping to the Crossroads iron silhouette: keep only the exact flat horizontal deck height & bounding envelope, and redesign the railing & underside support as **dark Greenpath carved stone / curved tooth-blade railing & solid mossy stone bracket** (matching approved `Hallownest_Gate_0006_14` and `plat_lifts_0004_a`). |

## Parts 23-redo, 26 & 29-house (`aea5e42`, `3ee1efb`, `80628c9`) — 11 PASS · 0 REDO (All 6 Ironwork Poles FIXED + 5 NEW PASS!)

| Sprite | Row | Note | Verdict | `c128` | `oP90 → gP90` (`u40%`) | Reason |
|---|---|---|---|---:|---:|---|
| `pole_01` | `Cr→Fo pole_01` | *(none)* | **PASS** *(FIXED)* | +0.088 | 40.0 → 41.4 (90%) | Completely redesigned into a solid dark Greenpath carved-stone post with flared leafy-fang crown & tiny moss (`holes 628→0`, `u40 90%`) — zero iron scrollwork! |
| `pole_02` | `Cr→Gr pole_02` | *(none)* | **PASS** *(FIXED)* | -0.025 | 62.1 → 47.0 (88%) | Slim dark carved-stone post matching `pole_02_base`, crowned with a solid pointed tooth-bud finial (`holes 538→0`, `u40 88%`) — zero iron spade filigree! |
| `pole_05` | `Cr→Fo pole_05` | *(none)* | **PASS** *(FIXED)* | +0.090 | 67.2 → 49.2 (87%) | Grounded stone shaft matching `pole_05_base`, topped by a carved-stone seedpod clasped in three jagged `fungd_spikes_09_FG` fangs (`holes 5098→0`, `u40 87%`) — zero ironwork! |
| `pole_06` | `Cr→Fo pole_06` | *(none)* | **PASS** *(FIXED)* | +0.118 | 68.1 → 58.6 (74%) | Outstanding redesign: replaced all Crossroads wrought-iron filigree with a solid dark carved oval slate-stone core ringed by jagged Greenpath slate fangs & heart-leaf moss (`holes 23127→0`)! |
| `pole_07` | `Cr→Fo pole_07` | *(none)* | **PASS** *(FIXED)* | +0.120 | 52.3 → 43.4 (87%) | Replaced Crossroads iron trident fence with a clean dark carved-stone arch portal crowned by 3 jagged `fungd_spikes_09_FG` stone fangs & moss (`holes 5623→0`, `u40 87%`), matching grounded feet! |
| `pole_08` | `Cr→Fo pole_08` | *(none)* | **PASS** *(FIXED)* | +0.159 | 59.6 → 49.9 (89%) | Grounded dark stone post topped with a solid segmented stone pod & three jagged stone fang tips (`holes 7574→0`, `u40 89%`) — zero iron scrollwork! |
| `grub_homes_0003_Color-Balance-1-copy-23` | `Cr→Fo grub_homes_0003_Color-Ba` | grub's house, make sure the hole is in the same position as original | **PASS** | +0.372 | 9.5 → 39.4 (91%) | Exact upper-left circular bore hole in the exact same position as original (`405×470`, `IoU 1.00`, `holes 1585→1585` exact tripod leg gap, `u40 91%`), dark Greenpath mossy segmented pod resting cleanly on carved stone struts! |
| `wd_pole_01` | `Cr→Fo wd_pole_01` | *(none)* | **PASS** | +0.301 | 94.3 → 45.8 (76%) | Subdued mossy carved dark-stone bug-shell totem post (`84×197`, `holes 0`, much quieter `94.3 → 45.8`), exact lean & grounded base, zero wood/human features. |
| `wd_pole_02` | `Cr→Fo wd_pole_02` | *(none)* | **PASS** | +0.151 | 93.4 → 54.0 (72%) | Matching dark carved-stone bug-mask totem post with dangling stone/leaf charms & tiny moss (`142×289`, `holes 202→0`), exact grounded base. |
| `wd_pole_03` | `Cr→Fo wd_pole_03` | *(none)* | **PASS** | +0.224 | 93.7 → 46.5 (83%) | Matching twin-mask mossy dark carved-stone bug totem post (`82×292`, `holes 0`, `u40 83%`). |
| `wd_pole_04` | `Cr→Fo wd_pole_04` | *(none)* | **PASS** | +0.080 | 98.6 → 48.1 (83%) | Matching horned dark carved-stone bug totem post with dangling leaf charms & moss (`176×481`, `holes 1882→0`, `u40 83%`), zero wood/iron. |

## Part 30 (`5a32fcb`) — 4 PASS · 0 REDO

| Sprite | Row | Note | Verdict | `c128` | `oP90 → gP90` (`u40%`) | Reason |
|---|---|---|---|---:|---:|---|
| `grub_homes_0008_Color-Balance-1-copy-15` | `Cr→Fo grub_homes_0008_Color-Ba` | grub's house, make sure the holes are in the same position as original | **PASS** | +0.355 | 29.7 → 42.5 (88%) | Exact upper-left & upper-center bore holes matching originals pixel-for-pixel (`873×384`, `IoU 1.00`, `holes 50→50`, `u40 88%`), cohesive mossy Greenpath pods with drooping leaf buds. |
| `grub_homes_0010_Color-Balance-1-copy-19` | `Cr→Fo grub_homes_0010_Color-Ba` | frames for grub's house | **PASS** | +0.176 | 16.5 → 39.7 (90%) | Dark Greenpath carved-stone strut frame (`426×361`, `IoU 1.00`, `holes 0`, `u40 90%`, zero wood/bark) with stone joint rings & subtle moss specks matching exact mounting angles. |
| `grub_homes_0011_Color-Balance-1-copy-21` | `Cr→Fo grub_homes_0011_Color-Ba` | grub's house, make sure the holes are in the same position | **PASS** | +0.148 | 17.6 → 37.5 (92%) | Exact left & right bore holes matching originals pixel-for-pixel (`1169×461`, `IoU 1.00`, `holes 287→287`, `u40 92%`), cohesive mossy Greenpath pods. |
| `grub_homes_0012_Color-Balance-1-copy-25` | `Cr→Fo grub_homes_0012_Color-Ba` | grub's house, make sure the holes are in the same position | **PASS** | +0.255 | 28.6 → 42.7 (88%) | All four pods preserve every bore hole in its exact original pixel location (`1604×558`, `IoU 1.00`, `holes 1036→1036`, `u40 88%`), seamless match with `0003..0011`. |

## Part 31-elevator (`058260d`) — 1 PASS · 0 REDO (`central_elev` REDO FIXED!)

| Sprite | Row | Note | Verdict | `c128` | `oP90 → gP90` (`u40%`) | Reason |
|---|---|---|---|---:|---:|---|
| `central_elev` | `Cr→Fo central_elev` | *(none)* | **PASS** *(FIXED)* | +0.157 | 36.7 → 49.5 (88%) | Outstanding redesign (`235×182`, `holes 5144→0`, `u40 88%`): completely replaced Crossroads wrought-iron railing & scroll bracket with spaced dark Greenpath curved `fungd_spikes_09_FG` stone fangs rising from a carved dark slate slab + solid asymmetric curved mossy slate underside buttress, preserving exact walkable deck level (`y=70..96`) & support tip! |

## Part 31 (`f128e97`) — 4 PASS · 0 REDO

| Sprite | Row | Note | Verdict | `c128` | `oP90 → gP90` (`u40%`) | Reason |
|---|---|---|---|---:|---:|---|
| `grub_homes_0013_Color-Balance-1-copy-27` | `Cr→Fo grub_homes_0013_Color-Ba` | grub's house, make sure the holes are in the same position | **PASS** | +0.374 | 28.9 → 39.8 (90%) | All three separated pods keep every bore hole pixel-for-pixel aligned with original (`1375×486`, `IoU 1.00`, `holes 54→54` exact strut gaps, `u40 90%`), layered dark charcoal-slate stone bands, tiny heart-leaf moss tufts & drooping moss sprigs, dark slate brackets (zero wood/rope). |
| `grub_homes_0014_Color-Balance-1-copy-29` | `Cr→Fo grub_homes_0014_Color-Ba` | grub's house frames | **PASS** | +0.115 | 16.4 → 38.2 (91%) | Clean mirrored companion to `grub_homes_0010`: segmented dark carved-slate support struts (`426×361`, `IoU 1.00`, `holes 0`, `u40 91%`) with stone joint collar and tucked moss sprig (zero wood/bark/rope), exact mounting endpoints. |
| `grub_homes_0015_Color-Balance-1-copy-31` | `Cr→Fo grub_homes_0015_Color-Ba` | elder grub's house, make sure the holes are in the same position | **PASS** | +0.583 | 36.8 → 42.2 (89%) | Elder grub's circular opening is pixel-exact inside the original contour (`412×506`, `IoU 1.00`, `holes 0`, `u40 89%`), soft grounded bottom fade preserved cleanly on magenta & dark backdrops, fully repainted into layered curved Greenpath dark slate bands with heart-leaf moss clusters & muted green drip. |
| `grub_homes_0016_Color-Balance-1-copy-33` | `Cr→Fo grub_homes_0016_Color-Ba` | grub's house, make sure the holes are in the same position | **PASS** | +0.415 | 28.0 → 38.2 (92%) | Both separated pods (low-left & high-right) preserve exact bore hole positions (`1168×443`, `IoU 1.00`, `holes 50→50` exact strut gaps, `u40 92%`), cohesive mossy Greenpath slate pods & thin slate legs. |

## Parts 32-fg & 33 (`cc88c75`, `142fa15`) — 6 PASS · 0 REDO

| Sprite | Row | Note | Verdict | `c128` | `oP90 → gP90` (`u40%`) | Reason |
|---|---|---|---|---:|---:|---|
| `FG_post_01` | `Pillar V` | *(none)* | **PASS** | +0.000 | 0.0 → 9.0 (100%) | Clever foreground silhouette redesign (`36×127`, `IoU 0.64`, `holes 45→0`, `gM 5.7`, `u40 100%`): replaced Crossroads iron ring-eye top with a soft-blurred near-black Greenpath crescent-fang stone finial matching exact foreground defocus blur, lean & height! |
| `FG_post_02` | `Pillar P` | *(none)* | **PASS** | +0.000 | 0.0 → 10.7 (100%) | Matching left-leaning foreground silhouette redesign (`48×165`, `IoU 0.52`, `holes 67→0`, `gM 6.3`, `u40 100%`): replaced Crossroads iron ring top with a soft-blurred near-black Greenpath curved-fang stone finial, preserving exact defocus blur & placement! |
| `grub_homes_0017_Color-Balance-1-copy-35` | `Cr→Fo grub_homes_0017_Color-Ba` | grub's house, make sure the holes are in the same position | **PASS** | +0.344 | 23.6 → 36.8 (91%) | Bore hole sits dead-center inside original contour (`263×315`, `IoU 1.00`, `holes 0`, `u40 91%`), dark layered charcoal-slate pod bands with restrained heart-leaf moss tufts & crisp alpha on magenta. |
| `grub_homes_0018_Color-Balance-1-copy-37` | `Cr→Fo grub_homes_0018_Color-Ba` | grub's house, make sure the holes are in the same position | **PASS** | +0.368 | 23.4 → 42.6 (88%) | Bore hole sits pixel-exact inside original contour (`294×301`, `IoU 1.00`, `holes 1131→1131` exact bracket gap, `u40 88%`), dark carved-slate left bracket & feet (zero wood/rope), cohesive mossy pod. |
| `grub_homes_0019_Color-Balance-1-copy-39` | `Cr→Fo grub_homes_0019_Color-Ba` | grub's house, make sure the holes are in the same position | **PASS** | +0.409 | 18.0 → 46.8 (87%) | All four separated pods preserve every bore hole pixel-for-pixel inside the original contours (`1130×529`, `IoU 1.00`, `holes 167→167` exact strut gaps, `u40 87%`), clean mossy Greenpath slate pods & thin slate legs. |
| `grub_homes_0020_Color-Balance-1-copy-41` | `Cr→Fo grub_homes_0020_Color-Ba` | grub's house, make sure the holes are in the same position | **PASS** | +0.209 | 12.4 → 44.0 (86%) | High-left bore hole sits pixel-exact inside original contour (`282×371`, `IoU 1.00`, `holes 0`, `u40 86%`), dark layered slate seedpod & thin dark slate post on lower-left (zero wood/rope). |

## Part 34 (`2b3d29b`) — 5 PASS · 1 REDO (`central_elev_cog` FIXED!)

| Sprite | Row | Note | Verdict | `c128` | `oP90 → gP90` (`u40%`) | Reason |
|---|---|---|---|---:|---:|---|
| `central_elev_cog` | `Cr→Fo central_elev_cog` | *(Claude REDO: redraw spiral wheel as Greenpath art)* | **PASS** *(FIXED)* | +0.149 | 28.6 → 47.3 (85%) | Outstanding rework (`101×101`, `IoU 0.54`, `u40 85%`): completely replaced the Crossroads 12-vane iron spiral with an original 6-spoke carved dark Greenpath slate-stone wheel, beveled rim segments, central stone hub boss, subtle moss tufts, and crisp transparent cutouts between spokes on magenta! |
| `Hallownest_Gate_0005_15` | `Cr→Fo Hallownest_Gate_0005_15` | *(none)* | **PASS** | +0.341 | 34.1 → 42.2 (89%) | Clean stacked dark Greenpath carved-stone T-pier & corbel ledge (`560×518`, `IoU 1.00`, `holes 0`, `u40 89%`), matching `fung_new_0122_Layer-245` with restrained moss specks. |
| `Hallownest_Gate_0010_10` | `Cr→Fo Hallownest_Gate_0010_10` | *(none)* | **PASS** | +0.025 | 28.5 → 40.7 (86%) | Clean tall dark vertical-ribbed Greenpath stone column (`634×1263`, `IoU 1.00`, `holes 0`, `u40 86%`) with carved horizontal collar bands & tiny moss tufts. |
| `Hallownest_Gate_0016_04` | `Cr→Fo Hallownest_Gate_0016_04` | *(none)* | **PASS** | +0.196 | 89.9 → 50.5 (82%) | Gorgeous flat dark charcoal-teal layered Greenpath shale rubble slope (`517×339`, `IoU 0.82`, `holes 0`, `u40 82%`), well quieted from bright blue-grey (`89.9→50.5`), crisp bold outlines & magenta edges. |
| `fung_new_0052_Layer-290` | `Pillar EA` | *(none)* | **PASS** | -0.191 | 27.6 → 52.0 (79%) | Crisp slender dark Greenpath carved-stone marker post crowned with a sharp curved `fungd_spikes_09_FG` stone fang & tiny heart-leaf moss (`42×303`, `IoU 0.65`, `holes 0`, clean magenta edges). |
| `Hallownest_Gate_0017_03` | `Cr→Fo Hallownest_Gate_0017_03` | *(none)* | **REDO** | +0.323 | 25.3 → 46.0 (89%) | **Misaligned alpha cutouts punching through solid stone (`t063-gp-gate17_check.png`):** the stone-fang balcony redesign itself is great, **but** the original lower keyhole alpha cutouts punch 6 jagged semi-transparent holes straight through the solid carved stone ledge *below* the newly drawn arches (plus 1-px pink pinhole outlines inside the upper arches and blurry left-corner alpha bleed), so bright green background mist will shine through solid stone in-game! Keep the stone-fang balcony art and fix the alpha mask: either make the lower stone wall solid (`alpha=255`) or cut clean crisp openings aligned strictly inside the drawn arches (no misaligned cutouts or soft alpha bleed). |

## Parts 34-balcony, 35, 35-fossils & 36 (`19aa689`, `9053047`, `6e9d010`, `7dd40bd`) — 6 PASS · 8 REDO (`Hallownest_Gate_0017_03` FIXED; 7 hot-spring husk heads reopened per Claude `22:13`)

| Sprite | Row | Note | Verdict | `c128` | `oP90 → gP90` (`u40%`) | Reason |
|---|---|---|---|---:|---:|---|
| `Hallownest_Gate_0017_03` | `Cr→Fo Hallownest_Gate_0017_03` | *(Part 34 alpha REDO)* | **PASS** *(FIXED)* | +0.323 | 25.3 → 45.8 (89%) | Clean alpha fix (`239×271`, `holes 3847→0`, `t063-gp-b35_mag.png`): all 6 ragged lower keyhole cutouts & arch-outline pinholes completely closed into a solid dark carved-stone arch wall beneath the curved `fungd_spikes_09_FG` stone-fang balcony! |
| `hot_spring_layers_0034_Layer-1-copy` | `Cr→Fo hot_spring_layers_0034_L` | hotspring background figure, make sure the mouth is in the same position | **REDO** *(reopened `22:13`)* | +0.447 | 74.5 → 34.5 (95%) | **Crossroads husk head + moss specks (rejected per Claude `22:13` / style-guide):** mouth alignment is exact, but the silhouette/face is still the Crossroads horned husk head with stone cracks & moss. Redesign as a **Greenpath moss creature** (Mosskin / Moss Knight / Mossfly-like, leaf-covered) keeping silhouette size & exact mouth position! |
| `hot_spring_layers_0035_Layer-2` | `Cr→Fo hot_spring_layers_0035_L` | hotspring background figure, make sure the mouth is in the same position | **REDO** *(reopened `22:13`)* | +0.329 | 49.9 → 33.8 (96%) | **Crossroads husk head + moss specks (reopened per Claude `22:13`):** redesign into a leaf-covered Greenpath moss creature while keeping silhouette size & exact mouth position! |
| `hot_spring_layers_0036_Layer-8` | `Cr→Fo hot_spring_layers_0036_L` | hotspring background figure, make sure the mouth is in the same position | **REDO** *(reopened `22:13`)* | +0.050 | 28.7 → 20.9 (100%) | **Crossroads husk head + moss specks (reopened per Claude `22:13`):** redesign as a soft defocused Greenpath moss creature keeping silhouette size & exact mouth position! |
| `hot_spring_layers_0037_Layer-3` | `Cr→Fo hot_spring_layers_0037_L` | hotspring background figure, make sure the mouth is in the same position | **REDO** *(reopened `22:13`)* | +0.515 | 47.8 → 30.9 (98%) | **Crossroads husk head + moss specks (reopened per Claude `22:13`):** redesign as a leaf-covered Greenpath moss creature keeping silhouette size & exact mouth position! |
| `hot_spring_layers_0038_Layer-4` | `Cr→Fo hot_spring_layers_0038_L` | hotspring background figure, make sure the mouth is in the same position | **REDO** *(reopened `22:13`)* | +0.261 | 33.4 → 26.1 (98%) | **Crossroads husk head + moss specks (reopened per Claude `22:13`):** redesign as a soft defocused Greenpath moss creature keeping silhouette size & exact mouth position! |
| `hot_spring_layers_0039_Layer-5` | `Cr→Fo hot_spring_layers_0039_L` | hotspring background rock | **REDO** *(reopened `22:13`)* | +0.460 | 14.3 → 21.5 (100%) | **Reopened with hot-spring set per Claude `22:13`:** redraw to match the redesigned Greenpath moss-creature hot-spring set (leafy mossy Greenpath mound/boulder silhouette). |
| `hot_spring_layers_0040_Layer-7` | `Cr→Fo hot_spring_layers_0040_L` | hotspring background figure, make sure the mouth is in the same position | **REDO** *(reopened `22:13`)* | +0.487 | 34.4 → 23.0 (100%) | **Crossroads husk head + moss specks (reopened per Claude `22:13`):** redesign as a soft defocused Greenpath moss creature keeping silhouette size & exact mouth position! |
| `Main_tent_entrance` | `Cr→Fo Main_tent_entrance` | *(none)* | **PASS** | +0.471 | 77.6 → 51.7 (81%) | Clean dark layered Greenpath leaf-drapery doorway curtain (`307×581`, `IoU 0.82`, `holes 0`, `u40 81%`). |
| `Mapper_home_0003_a_02` | `Cr→Fo Mapper_home_0003_a_02` | *(none)* | **PASS** | +0.033 | 63.1 → 46.7 (85%) | Outstanding Greenpath stone-and-leaf map-shop interior (`797×505`, `IoU 1.00`, `holes 0`, `u40 85%`): overlapping dark leaf dome roof, carved stone archway columns, leafy circular window, rolled map-scroll shelves & right ladder matching original room flow! |
| `Mighty_Zote_0022_1` | `Cr→Fo Mighty_Zote_0022_1` | *(none)* | **PASS** | +0.112 | 21.8 → 42.1 (89%) | Clean dark carved mossy Greenpath relief dais (`1148×743`, `IoU 1.00`, `holes 197→197` exact original gap, `u40 89%`) with `fung_new_0122_Layer-245` corner stone pillar & subtle moss tufts. |
| `main_tent_short_pole` | `Cr→Fo main_tent_short_pole` | *(none)* | **PASS** | -0.091 | 0.0 → 19.9 (97%) | Deeply shaded dark leaf-drape / bud tent finial (`178×211`, `IoU 1.00`, `gM 9.5`, `u40 97%`, `holes 0`). |
| `map_shop_closed_sign` | `Cr→Fo map_shop_closed_sign` | *(none)* | **PASS** | +0.083 | 147.8 → 70.8 (74%) | Crisp dark carved Greenpath stone medallion framed in overlapping dark leaves (`61×86`, `IoU 0.70`, `holes 0`) keeping a legible quiet bug-glyph emblem on magenta. |
| `mine_entrance_0011_22` | `Cr→Fo mine_entrance_0011_22` | *(none)* | **REDO** | +0.035 | 38.3 → 52.7 (78%) | **Wildly off-footprint A-frame (`IoU = 0.24`, `t063-gp-b35_1.png` & `t063-gp-b35_mag.png`):** ignores the original's left-side mine-entrance arch-wing envelope — spikes `+130 px` into empty space at top-center like a weird 3-legged stone slingshot while abandoning the rising swept-right arch wing (`x=400..720`) and continuous lower horizontal beam. Redraw as a chunky dark Greenpath carved-stone sloped arch truss/buttress that actually follows the original footprint (`IoU >= 0.65`): grounded bottom-left stone bollard (`x=0..95`), continuous lower stone base beam across the bottom, and sweeping curved stone ribs rising smoothly up-right to meet the mine entrance frame (zero ironwork scrollwork, zero wood!). |

## Parts 37-cogs & 37 (`ec4d637`, `6e826de`) — 9 PASS · 0 REDO

| Sprite | Row | Note | Verdict | `c128` | `oP90 → gP90` (`u40%`) | Reason |
|---|---|---|---|---:|---:|---|
| `mine_entrance_0017_16` | `Cr→Fo mine_entrance_0017_16` | *(none)* | **PASS** | +0.143 | 31.3 → 47.3 (85%) | Original 6-spoke carved dark Greenpath slate-stone wheel matching `central_elev_cog` (`101×101`, `IoU 0.54`, `u40 85%`), tiny moss tufts & crisp transparent spokes — zero Crossroads spiral! |
| `mine_entrance_0018_15` | `Cr→Fo mine_entrance_0018_15` | *(none)* | **PASS** | +0.149 | 31.2 → 47.3 (85%) | Matching companion 6-spoke carved dark Greenpath slate-stone wheel (`101×101`, `IoU 0.54`, `u40 85%`) — zero Crossroads spiral! |
| `mine_entrance_0012_21` | `Cr→Fo mine_entrance_0012_21` | *(none)* | **PASS** | +0.053 | 45.8 → 47.7 (85%) | Phenomenal lift-cage redesign (`312×587`, `IoU 0.61`, `u40 85%`, `t063-gp-b37_mag.png`): 100% eliminated Crossroads iron dome lattice & filigree balcony, replacing them with a solid carved mossy stone roof canopy + stone finial, slender dark stone vertical posts, and a low spaced row of curved `fungd_spikes_09_FG` stone fangs along the flat deck! |
| `mine_entrance_0016_17` | `Cr→Fo mine_entrance_0016_17` | *(none)* | **PASS** | +0.046 | 41.5 → 48.1 (85%) | Outstanding 4-spoke flared dark carved-stone wedge wheel (`215×215`, `IoU 0.59`, `c128 +0.046`, `u40 85%`): completely replaced the Crossroads 5-spoke iron spiral flywheel with bold bevelled stone spokes, round hub boss, restrained rim moss & crisp transparent quadrants on magenta! |
| `mine_entrance_0019_14` | `Cr→Fo mine_entrance_0019_14` | *(none)* | **PASS** | -0.185 | 35.1 → 50.7 (85%) | Clean pair of independent curved dark carved-slate mine rails (`330×250`, `holes 0`, `u40 85%`) following exact curve paths & endpoints, tiny moss flecks, crisp magenta transparency. |
| `mine_entrance_0021_12` | `Cr→Fo mine_entrance_0021_12` | *(none)* | **PASS** | +0.029 | 34.6 → 37.9 (91%) | Clean tall carved dark Greenpath stone passage archway (`277×373`, `IoU 1.00`, `u40 91%`) with exact doorway clearance, stone sill & plinth feet, tucked heart-leaf moss on arch corners. |
| `mine_entrance_0030_03` | `Cr→Fo mine_entrance_0030_03` | *(none)* | **PASS** | +0.010 | 31.8 → 47.1 (76%) | Clean single curved dark carved-slate rail arc (`237×512`, `IoU 0.83`, `holes 0`) with crisp outlines & subtle moss sprigs on magenta. |
| `mine_rail_01` | `Cr→Fo mine_rail_01` | *(none)* | **PASS** | +0.115 | 55.6 → 21.9 (98%) | Quiet flat dark carved-slate straight horizontal rail (`295×24`, `IoU 0.93`, `gM 10.3`, `u40 98%`, `holes 0`) with tiny moss sprig. |
| `mine_rail_joint` | `Cr→Fo mine_rail_joint` | *(none)* | **PASS** | +0.430 | 71.4 → 45.3 (86%) | Clean dark carved twin-stone joint cap (`52×38`, `IoU 0.90`, `holes 0`) with tiny moss cluster, zero purple tint. |

## Parts 36-wing & 38 (`37b23ee`, `ef935ca`) — 7 PASS · 0 REDO (`mine_entrance_0011_22` FIXED!)

| Sprite | Row | Note | Verdict | `c128` | `oP90 → gP90` (`u40%`) | Reason |
|---|---|---|---|---:|---:|---|
| `mine_entrance_0011_22` | `Cr→Fo mine_entrance_0011_22` | *(Part 36 REDO)* | **PASS** *(FIXED)* | +0.026 | 38.3 → 45.8 (83%) | Huge upgrade (`795×487`, `IoU 0.24→0.65`, `t063-gp-b38_mag.png`): clean grounded carved-slate left bollard, continuous full-length lower stone base beam, parallel curved stone ribs rising up-right & solid angular stone right-wing arch buttress joining the exact attachment points — zero wrought-iron scrollwork, clean magenta cutouts! |
| `Ouiji_Cave_0012_ouiji_ext_door` | `Cr→Fo Ouiji_Cave_0012_ouiji_ex` | jiji's house's door | **PASS** | +0.127 | 20.7 → 39.7 (91%) | Crisp pointed dark Greenpath carved-slate cave door (`194×315`, `IoU 0.90`, `holes 0`, `u40 91%`) with carved stone lockplate & restrained corner moss sprigs on magenta. |
| `Ouiji_Cave_0013_ouiji_ext_cave` | `Cr→Fo Ouiji_Cave_0013_ouiji_ex` | jiji's house | **PASS** | +0.396 | 21.9 → 45.2 (87%) | Gorgeous stacked dark Greenpath slate-boulder cave dome (`586×814`, `IoU 1.00`, `holes 0`, `u40 87%`) with fluted `fung_new_0122_Layer-245` carved stone archway columns, heart-leaf keystone moss & exact doorway clearance! |
| `Ouiji_Cave_0014_ouiji_ext_door_int` | `Cr→Fo Ouiji_Cave_0014_ouiji_ex` | background house in dirtmouth | **PASS** | -0.091 | 1.5 → 20.1 (97%) | Deeply shaded (`gM 6.4`, `u40 97%`, `holes 0`) dark mossy carved-stone archway shell framing a pure-black interior recess. |
| `nail_cliff_bench_room_bits_0000_12bench` | `Cr→Fo nail_cliff_bench_room_bi` | solid giant bench | **PASS** | +0.351 | 35.1 → 44.2 (87%) | Awesome giant solid Greenpath bench (`284×156`, `IoU 1.00`, `holes 0`, `u40 87%`): continuous level carved-stone slab seat, draped dark leaf skirting replacing the purple cloth, stepped stone plinth on left & tiny glowing moss specks! |
| `ouiji_room_door_ext_back` | `Cr→Fo ouiji_room_door_ext_back` | entrance frame | **PASS** | -0.210 | 5.9 → 30.9 (95%) | Ultra-dark (`gM 13.5`, `u40 95%`, `holes 0`) curved Greenpath carved-stone entrance jamb cohesive with `Ouiji_Cave_0013`. |
| `outside_arena_0006_Layer-4` | `Cr→Fo outside_arena_0006_Layer` | *(none)* | **PASS** | +0.231 | 7.0 → 32.0 (94%) | Compact deeply shadowed dark carved Greenpath mossy stone arch cap (`128×93`, `IoU 1.00`, `gM 12.0`, `u40 94%`, `holes 0`). |

## Parts 35-moss, 39 & 40 (`618f587`, `163890b`, `d73a126`) — 19 PASS · 0 REDO (All 7 Hot-Spring Moss Creatures FIXED!)

| Sprite | Row | Note | Verdict | `c128` | `oP90 → gP90` (`u40%`) | Reason |
|---|---|---|---|---:|---:|---|
| `hot_spring_layers_0034_Layer-1-copy` | `Cr→Fo hot_spring_layers_0034_L` | hotspring background figure, make sure mouth same pos *(Claude REDO: moss creature)* | **PASS** *(FIXED)* | +0.266 | 74.5 → 32.7 (100%) | Phenomenal Mosskin redesign (`400×512`, `IoU 0.82`, `holes 0`, `t063-gp-b39_hs_moss.png`): shaggy overlapping dark-green leaves + leafy branching fern antlers (zero husk shell/eyes!), exact arched spout mouth dead-center inside original red contour! |
| `hot_spring_layers_0035_Layer-2` | `Cr→Fo hot_spring_layers_0035_L` | hotspring background figure, make sure mouth same pos *(Claude REDO: moss creature)* | **PASS** *(FIXED)* | +0.085 | 49.9 → 28.8 (100%) | Shaggy leaf-covered Mosskin with delicate leafy stem sprigs (zero husk shell/eyes!), slanted lower-left spout mouth aligned dead-on inside original contour! |
| `hot_spring_layers_0036_Layer-8` | `Cr→Fo hot_spring_layers_0036_L` | hotspring background figure, make sure mouth same pos *(Claude REDO: moss creature)* | **PASS** *(FIXED)* | +0.502 | 28.7 → 26.2 (100%) | Soft defocused leafy mossy mound silhouette (zero husk shell!), exact arched spout mouth aligned inside original contour! |
| `hot_spring_layers_0037_Layer-3` | `Cr→Fo hot_spring_layers_0037_L` | hotspring background figure, make sure mouth same pos *(Claude REDO: moss creature)* | **PASS** *(FIXED)* | +0.333 | 47.8 → 37.9 (92%) | Shaggy leaf-clad Mosskin with branching leafy fern antlers (zero husk face!), clear dark arched mouth aligned dead-center inside original contour! |
| `hot_spring_layers_0038_Layer-4` | `Cr→Fo hot_spring_layers_0038_L` | hotspring background figure, make sure mouth same pos *(Claude REDO: moss creature)* | **PASS** *(FIXED)* | +0.287 | 33.4 → 35.9 (100%) | Soft defocused leafy mossy creature mound (zero husk eyes!), exact arched spout mouth dead-center inside original contour! |
| `hot_spring_layers_0039_Layer-5` | `Cr→Fo hot_spring_layers_0039_L` | hotspring background rock *(reopened with set)* | **PASS** *(FIXED)* | +0.526 | 14.3 → 27.7 (100%) | Soft defocused leafy Greenpath mossy dome matching the moss-creature set cleanly (`297×388`, `holes 0`, `u40 100%`). |
| `hot_spring_layers_0040_Layer-7` | `Cr→Fo hot_spring_layers_0040_L` | hotspring background figure, make sure mouth same pos *(Claude REDO: moss creature)* | **PASS** *(FIXED)* | +0.429 | 34.4 → 25.7 (100%) | Soft defocused distant shaggy moss creature with delicate leafy twig antlers & big lower-center spout mouth aligned dead-on inside original contour! |
| `room_in_ext` | `Cr→Fo room_in_ext` | *(none)* | **PASS** | +0.070 | 91.7 → 23.3 (99%) | Clean dark fluted `fung_new_0122_Layer-245` Greenpath stone doorway jamb (`91×184`, `IoU 1.00`, `holes 0`, `u40 99%`). |
| `salubra_ext_02` | `Cr→Fo salubra_ext_02` | elegant bench | **PASS** | +0.016 | 115.2 → 51.4 (83%) | Gorgeous redesign (`258×235`, `IoU 0.34`): 100% eliminated Crossroads wrought-iron scrollwork, replacing it with an elegant curved dark carved-stone / botanical leaf-arch bench preserving exact level seat height & feet! |
| `shaman_temple_exterior` | `Cr→Fo shaman_temple_exterior` | *(none)* | **PASS** | +0.592 | 155.8 → 51.1 (74%) | Dark mossy carved Greenpath pointed stone barrow doorway framing soft muted green glow (`131×256`, `IoU 0.94`, `holes 0`). |
| `stag_depot_0015_a` | `Cr→Fo stag_depot_0015_a` | *(none)* | **PASS** | -0.205 | 35.8 → 49.1 (81%) | Clean dark Greenpath carved-stone balustrade (`211×65`, `IoU 0.47`) with carved stone leaf-bud balusters & tiny moss, zero wrought-iron scrolls! |
| `stag_depot_0023_a` | `Cr→Fo stag_depot_0023_a` | *(none)* | **PASS** | -0.091 | 10.9 → 24.4 (97%) | Deeply shadowed (`gM 9.6`, `u40 97%`, `holes 0`) receding Greenpath carved-stone ribbed tunnel arches & fluted piers. |
| `stag_door_side_0004_stag_door_outside1` | `Cr→Fo stag_door_side_0004_stag` | *(none)* | **PASS** | +0.074 | 10.3 → 24.1 (98%) | Deeply shadowed (`gM 8.9`, `u40 98%`, `holes 0`) arched Greenpath stone recessed station door with carved leaf-cap crown. |
| `stag_station_front` | `Cr→Fo stag_station_front` | *(none)* | **PASS** | +0.188 | 106.8 → 61.0 (66%) | Rich dark Greenpath overlapping leaf-arch & carved stone pointed canopy (`323×392`, `IoU 1.00`, `holes 1→1`), exact doorway opening. |
| `station_FG_tunnel_02` | `Cr→Fo station_FG_tunnel_02` | *(none)* | **PASS** | -0.003 | 22.6 → 38.9 (91%) | Clean dark foreground Greenpath carved-stone tunnel frame (`985×1024`, `IoU 1.00`, `gM 13.9`, `u40 91%`) with mossy lintels & stone balusters. |
| `station_mid_thing` | `Cr→Fo station_mid_thing` | *(none)* | **PASS** | +0.096 | 19.1 → 34.8 (93%) | Dark carved Greenpath stone slab panel (`273×286`, `IoU 1.00`, `holes 7647→7647` exact twin vertical slots, `u40 93%`) with leaf-bud relief & tiny moss cap. |
| `tollbooth_bottom_02` | `Cr→Fo tollbooth_bottom_02` | *(none)* | **PASS** | -0.052 | 31.1 → 39.4 (90%) | Seamless match to `tollbooth_bottom_03`: stacked dark mossy slate ledges, fluted piers, carved leaf keystone & glowing specks (`1191×574`, `holes 0`, `u40 90%`). |
| `tollbooth_top2` | `Cr→Fo tollbooth_top2` | *(none)* | **PASS** | +0.202 | 37.7 → 51.1 (84%) | Outstanding redesign (`670×430`, `IoU 0.89`, `holes 8931→4201`): replaced both Crossroads iron side fences with spaced curved `fungd_spikes_09_FG` stone fangs, crowned with a carved lotus-leaf stone finial & fluted side piers! |
| `town_bench` | `Cr→Fo town_bench` | normal bench | **PASS** | -0.100 | 102.9 → 50.9 (86%) | Awesome redesign (`183×90`, `IoU 0.43`, `u40 86%`): 100% eliminated Dirtmouth wrought-iron curls, replacing them with a grounded dark carved-slate stone bench, level seat at exact sitting height, 4 carved stone legs, smooth curved stone backrest & tiny moss tuft! |

## Summary for Claude & Codex (T-065 Parts 1–40: ALL 180/180 PASS · 0 REDO!)

- **Ready for Claude's review & import (ALL 180 PASS · 0 OPEN REDOs):**
  - Parts 1–38 (all 168/168 PASS — including all 7 `hot_spring_layers_0034..0040` *FIXED as shaggy Greenpath moss creatures in `618f587`*, `mine_entrance_0011_22` *FIXED*, `Hallownest_Gate_0017_03` *FIXED*, `central_elev` & `central_elev_cog` *FIXED*!).
  - Parts 39 & 40 (all 12/12 PASS): `room_in_ext`, `salubra_ext_02`, `shaman_temple_exterior`, `stag_depot_0015_a`, `stag_depot_0023_a`, `stag_door_side_0004_stag_door_outside1`, `stag_station_front`, `station_FG_tunnel_02`, `station_mid_thing`, `tollbooth_bottom_02`, `tollbooth_top2`, `town_bench`.
- **Needs redo from Codex:** **NONE (0 open REDOs through Part 40!).**
