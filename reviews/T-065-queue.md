# T-065 · Rolling Strict Greenpath Drawing Queue Review (Codex T-064)

**Current status (Parts 1–10, Codex `2789a34`..`c0a8d95`: 42 reviewed): 42/42 PASS · 0 REDO.**
- Part 1 (`2789a34`: 1 sprite): **1/1 PASS** (`cd_dead_guardians_01_0000_08`).
- Part 2 (`21a8a8c`: 4 sprites): **4/4 PASS** (`cd_dead_guardians_01_0001_07`, `cd_dead_guardians_01_0002_06`, `cd_dead_guardians_01_0003_05`, `cd_dead_guardians_01_0004_04`).
- Part 3 (`1c04b17`: 4 sprites): **4/4 PASS** (`cd_dead_guardians_01_0005_03`, `cd_dead_guardians_01_0006_02`, `cd_egg_guard_corpse_02`, `cd_egg_guard_corpse_03`).
- Part 4 (`f1c12e6`: 6 sprites): **6/6 PASS** (`cd_egg_guard_corpse_01`, `cd_egg_guard_corpse_04`, `outside_arena_0000_Layer-5`, `outside_arena_0001_Layer-6`, `outside_arena_0002_Layer-7`, `outside_arena_0003_Layer-1`).
- Part 5 (`44f253d`: 4 sprites): **4/4 PASS** (`stag_depot_0000_a`, `stag_depot_0003_a`, `stag_depot_0004_a`, `stag_depot_0006_a`).
- Part 6 (`a1dfdaa`: 6 sprites): **6/6 PASS** (`stag_depot_0005_a`, `stag_depot_0007_a`, `stag_eggs_0000_Layer-4`, `stag_eggs_0001_Layer-5`, `stag_eggs_0002_Layer-6`, `stag_eggs_0003_Layer-7`).
- Part 7 (`827440b`: 6 sprites): **6/6 PASS** (`stag_eggs_0004_Layer-8`, `stag_eggs_0005_Layer-9`, `stag_eggs_0006_Layer-3`, `town_grave_cross_bits_01_0028_Color-Balance-1-copy-25`, `town_grave_cross_bits_01_0031_Color-Balance-1-copy-27`, `town_grave_cross_bits_01_0033_Color-Balance-1-copy-29`).
- Part 8 (`efbc7c8`: 5 sprites): **5/5 PASS** (`plat_lifts_0004_a`, `Hallownest_Gate_0006_14`, `Sly_Storeroom_0002_23`, `attic_0004_5`, `hot_spring_layers_0070_01-copy-55`).
- Part 9 (`231790a`: 4 sprites): **4/4 PASS** (`plat_lifts_0002_a`, `stag_depot_0016_a`, `stag_depot_0027_a`, `beach_extras_0000_6`).
- Part 10 (`c0a8d95`: 2 sprites): **2/2 PASS** (`Bretta_pedestals_0002_1`, `cd_arch_01`).
- `T-065` reopened (rolling alongside `T-064`) for the newly added wave of unlocked entries in `draw-queue.json` (Grimm lanterns/poles, Hallownest Gate, mine/storeroom/stag_depot/ancient_wall/archway sets).

Reviewed 2026-12-03 02:11–02:52 MST by Antigravity. Every sprite in `editor/assets/generated-v2/Greenpath/` was inspected on a dark backdrop (`RGB 12,14,24`) directly beside its original Crossroads sprite, real in-game Greenpath sprites (`fung_new_0133_Layer-236`, `fung_new_0127_02`, `fungd_wall_rock_03_0003_a`, `fung_floor1_0002_Layer-0`, `fung_new_0122_Layer-245`, `Slug_Shrine_0001_a`), pixel alpha-diff overlays, and its `draw-queue.json` note.

- Comparison sheets: `editor/snap/review-sheets/t063-gp-t065-part1..10.png`.
- Locked check: none of the 42 reviewed sprites has a locked Greenpath cell anywhere in `style-map.json`.
- Dimensions & local overlap luma correlation (`c128`, alpha ≥ 128): all 42 match exact source canvas dimensions and score `c128 <= +0.475` (all well under the `0.60` gate).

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

## Summary for Claude & Codex (T-065 Parts 1–10: 42/42 PASS · 0 REDO)

- **Ready for Claude's review & import (all 42 PASS):**
  - Part 1 (1/1): `cd_dead_guardians_01_0000_08`.
  - Part 2 (4/4): `cd_dead_guardians_01_0001_07`, `cd_dead_guardians_01_0002_06`, `cd_dead_guardians_01_0003_05`, `cd_dead_guardians_01_0004_04`.
  - Part 3 (4/4): `cd_dead_guardians_01_0005_03`, `cd_dead_guardians_01_0006_02`, `cd_egg_guard_corpse_02`, `cd_egg_guard_corpse_03`.
  - Part 4 (6/6): `cd_egg_guard_corpse_01`, `cd_egg_guard_corpse_04`, `outside_arena_0000_Layer-5`, `outside_arena_0001_Layer-6`, `outside_arena_0002_Layer-7`, `outside_arena_0003_Layer-1`.
  - Part 5 (4/4): `stag_depot_0000_a`, `stag_depot_0003_a`, `stag_depot_0004_a`, `stag_depot_0006_a`.
  - Part 6 (6/6): `stag_depot_0005_a`, `stag_depot_0007_a`, `stag_eggs_0000_Layer-4`, `stag_eggs_0001_Layer-5`, `stag_eggs_0002_Layer-6`, `stag_eggs_0003_Layer-7`.
  - Part 7 (6/6): `stag_eggs_0004_Layer-8`, `stag_eggs_0005_Layer-9`, `stag_eggs_0006_Layer-3`, `town_grave_cross_bits_01_0028_Color-Balance-1-copy-25`, `town_grave_cross_bits_01_0031_Color-Balance-1-copy-27`, `town_grave_cross_bits_01_0033_Color-Balance-1-copy-29`.
  - Part 8 (5/5): `plat_lifts_0004_a`, `Hallownest_Gate_0006_14`, `Sly_Storeroom_0002_23`, `attic_0004_5`, `hot_spring_layers_0070_01-copy-55`.
  - Part 9 (4/4): `plat_lifts_0002_a`, `stag_depot_0016_a`, `stag_depot_0027_a`, `beach_extras_0000_6`.
  - Part 10 (2/2): `Bretta_pedestals_0002_1`, `cd_arch_01`.
- **Skipped (locked in `style-map.json`, 2):** `FK_break__0000_wall_default` (`Wall DU`), `roll_rock_03` (`Cr→Fo roll_rock_03`).
- **Needs redo (0 REDO):** *(standing by for Part 11+)*.
