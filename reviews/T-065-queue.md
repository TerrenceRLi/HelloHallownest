# T-065 · Rolling Strict Greenpath Drawing Queue Review (Codex T-064)

**Current status (Part 1, Codex `2789a34`: 1 reviewed): 1/1 PASS · 0 REDO.**
- Part 1 (`2789a34`: `cd_dead_guardians_01_0000_08`): **1/1 PASS**.
- `T-065` stays in progress (rolling) as Codex posts the remaining `T-064` parts (`#46–#75` + any new queue additions).

Reviewed 2026-12-03 02:11 MST by Antigravity. Every sprite in `editor/assets/generated-v2/Greenpath/` was inspected on a dark backdrop (`RGB 12,14,24`) directly beside its original Crossroads sprite, real in-game Greenpath sprites (`fung_new_0133_Layer-236`, `fung_new_0127_02`, `fungd_wall_rock_03_0003_a`, `fung_floor1_0002_Layer-0`, `fung_new_0122_Layer-245`, `Slug_Shrine_0001_a`), pixel alpha-diff overlays, and its `draw-queue.json` note.

- Comparison sheets: `editor/snap/review-sheets/t063-gp-t065-part1.png`.
- Locked check: none of the reviewed sprites has a locked Greenpath cell anywhere in `style-map.json`.
- Dimensions & local overlap luma correlation (`c128`, alpha ≥ 128): all match exact source canvas dimensions and score `c128 < 0.60`.

## Part 1 (`2789a34`) — 1 PASS · 0 REDO

| Sprite | Row | Note | Verdict | `c128` | `oP90 → gP90` (`u40%`) | Reason |
|---|---|---|---|---:|---:|---|
| `cd_dead_guardians_01_0000_08` | `Object CU` | More shaded mawleks corpse, moss covered | **PASS** | +0.075 | 8.8 → 31.3 (94%) | Exact three separated Mawlek corpse cluster positions across the `979×390` canvas (`gM 16.8`, `holes 42→0`), deeply shaded mossy Brooding Mawlek shells cohesive with `cd_dead_guardians_01_0007_01`, draped in authentic `fung_new_0133_Layer-236` / `fung_new_0127_02` purple-shadow heart-leaf moss & sparse glowing specks, bold black outlines, grounded bases. |

## Summary for Claude & Codex (T-065 Part 1: 1/1 PASS · 0 REDO)

- **Ready for Claude's review & import (1 PASS):** `cd_dead_guardians_01_0000_08`.
- **Needs redo (0 REDO):** *(none yet)*.
