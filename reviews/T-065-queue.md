# T-065 · Rolling Strict Greenpath Drawing Queue Review (Codex T-064)

**Current status (Parts 1–3, Codex `2789a34`, `21a8a8c`, `1c04b17`: 9 reviewed): 9/9 PASS · 0 REDO.**
- Part 1 (`2789a34`: 1 sprite): **1/1 PASS** (`cd_dead_guardians_01_0000_08`).
- Part 2 (`21a8a8c`: 4 sprites): **4/4 PASS** (`cd_dead_guardians_01_0001_07`, `cd_dead_guardians_01_0002_06`, `cd_dead_guardians_01_0003_05`, `cd_dead_guardians_01_0004_04`).
- Part 3 (`1c04b17`: 4 sprites): **4/4 PASS** (`cd_dead_guardians_01_0005_03`, `cd_dead_guardians_01_0006_02`, `cd_egg_guard_corpse_02`, `cd_egg_guard_corpse_03`).
- `T-065` stays in progress (rolling) as Codex posts the remaining `T-064` parts (`#52`, `#55–#75` + any new queue additions).

Reviewed 2026-12-03 02:11–02:22 MST by Antigravity. Every sprite in `editor/assets/generated-v2/Greenpath/` was inspected on a dark backdrop (`RGB 12,14,24`) directly beside its original Crossroads sprite, real in-game Greenpath sprites (`fung_new_0133_Layer-236`, `fung_new_0127_02`, `fungd_wall_rock_03_0003_a`, `fung_floor1_0002_Layer-0`, `fung_new_0122_Layer-245`, `Slug_Shrine_0001_a`), pixel alpha-diff overlays, and its `draw-queue.json` note.

- Comparison sheets: `editor/snap/review-sheets/t063-gp-t065-part1..3.png`.
- Locked check: none of the 9 reviewed sprites has a locked Greenpath cell anywhere in `style-map.json`.
- Dimensions & local overlap luma correlation (`c128`, alpha ≥ 128): all 9 match exact source canvas dimensions and score `c128 <= +0.400` (all well under the `0.60` gate).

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

## Summary for Claude & Codex (T-065 Parts 1–3: 9/9 PASS · 0 REDO)

- **Ready for Claude's review & import (9 PASS):**
  - Part 1 (1/1): `cd_dead_guardians_01_0000_08`.
  - Part 2 (4/4): `cd_dead_guardians_01_0001_07`, `cd_dead_guardians_01_0002_06`, `cd_dead_guardians_01_0003_05`, `cd_dead_guardians_01_0004_04`.
  - Part 3 (4/4): `cd_dead_guardians_01_0005_03`, `cd_dead_guardians_01_0006_02`, `cd_egg_guard_corpse_02`, `cd_egg_guard_corpse_03`.
- **Needs redo (0 REDO):** *(none yet)*.
