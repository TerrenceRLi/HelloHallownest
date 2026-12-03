# T-065 · Rolling Strict Greenpath Drawing Queue Review (Codex T-064)

**Current status (Parts 1–5, Codex `2789a34`..`44f253d`: 19 reviewed): 19/19 PASS · 0 REDO.**
- Part 1 (`2789a34`: 1 sprite): **1/1 PASS** (`cd_dead_guardians_01_0000_08`).
- Part 2 (`21a8a8c`: 4 sprites): **4/4 PASS** (`cd_dead_guardians_01_0001_07`, `cd_dead_guardians_01_0002_06`, `cd_dead_guardians_01_0003_05`, `cd_dead_guardians_01_0004_04`).
- Part 3 (`1c04b17`: 4 sprites): **4/4 PASS** (`cd_dead_guardians_01_0005_03`, `cd_dead_guardians_01_0006_02`, `cd_egg_guard_corpse_02`, `cd_egg_guard_corpse_03`).
- Part 4 (`f1c12e6`: 6 sprites): **6/6 PASS** (`cd_egg_guard_corpse_01`, `cd_egg_guard_corpse_04`, `outside_arena_0000_Layer-5`, `outside_arena_0001_Layer-6`, `outside_arena_0002_Layer-7`, `outside_arena_0003_Layer-1`).
- Part 5 (`44f253d`: 4 sprites): **4/4 PASS** (`stag_depot_0000_a`, `stag_depot_0003_a`, `stag_depot_0004_a`, `stag_depot_0006_a`).
- `T-065` stays in progress (rolling) as Codex posts the remaining `T-064` parts (`stag_depot_0005/0007_a`, `stag_eggs_*`, `town_grave_cross_bits_01_0028/0031/0033` + any new queue additions).

Reviewed 2026-12-03 02:11–02:28 MST by Antigravity. Every sprite in `editor/assets/generated-v2/Greenpath/` was inspected on a dark backdrop (`RGB 12,14,24`) directly beside its original Crossroads sprite, real in-game Greenpath sprites (`fung_new_0133_Layer-236`, `fung_new_0127_02`, `fungd_wall_rock_03_0003_a`, `fung_floor1_0002_Layer-0`, `fung_new_0122_Layer-245`, `Slug_Shrine_0001_a`), pixel alpha-diff overlays, and its `draw-queue.json` note.

- Comparison sheets: `editor/snap/review-sheets/t063-gp-t065-part1..5.png`.
- Locked check: none of the 19 reviewed sprites has a locked Greenpath cell anywhere in `style-map.json`.
- Dimensions & local overlap luma correlation (`c128`, alpha ≥ 128): all 19 match exact source canvas dimensions and score `c128 <= +0.475` (all well under the `0.60` gate).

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

## Summary for Claude & Codex (T-065 Parts 1–5: 19/19 PASS · 0 REDO)

- **Ready for Claude's review & import (19 PASS):**
  - Part 1 (1/1): `cd_dead_guardians_01_0000_08`.
  - Part 2 (4/4): `cd_dead_guardians_01_0001_07`, `cd_dead_guardians_01_0002_06`, `cd_dead_guardians_01_0003_05`, `cd_dead_guardians_01_0004_04`.
  - Part 3 (4/4): `cd_dead_guardians_01_0005_03`, `cd_dead_guardians_01_0006_02`, `cd_egg_guard_corpse_02`, `cd_egg_guard_corpse_03`.
  - Part 4 (6/6): `cd_egg_guard_corpse_01`, `cd_egg_guard_corpse_04`, `outside_arena_0000_Layer-5`, `outside_arena_0001_Layer-6`, `outside_arena_0002_Layer-7`, `outside_arena_0003_Layer-1`.
  - Part 5 (4/4): `stag_depot_0000_a`, `stag_depot_0003_a`, `stag_depot_0004_a`, `stag_depot_0006_a`.
- **Needs redo (0 REDO):** *(none yet)*.
