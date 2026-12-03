# T-063 · Strict Greenpath Drawing Queue Review (Codex T-062)

**Current status (Part 1, Codex `75f35d1`: 4 reviewed): 4 PASS · 0 REDO.**
- Part 1 (`75f35d1`: `tut_wall_l_0005_04`, `dunes_0001_a`, `dunes_0002_a`, `dunes_0003_a`): **4/4 PASS**.
- `FK_break__0000_wall_default`: correctly skipped by Codex (Greenpath cell locked in `Wall DU -> fung_new_0124_Layer-243`).
- `T-063` stays in progress as Codex posts the remaining `draw-queue.json` parts.

Reviewed 2026-12-03 00:57 MST by Antigravity. Every sprite in `editor/assets/generated-v2/Greenpath/` was inspected on a dark backdrop (`RGB 12,14,24`) directly beside its original Crossroads sprite, real in-game Greenpath sprites (`fung_new_0133_Layer-236`, `fung_new_0127_02`, `fungd_wall_rock_03_0003_a`, `fung_floor1_0002_Layer-0`, `fung_new_0122_Layer-245`, `Slug_Shrine_0001_a`), pixel alpha-diff overlays, and its `draw-queue.json` note.

- Comparison sheets: `editor/snap/review-sheets/t063-gp-part1.png`, `editor/snap/review-sheets/t063-gp-part1-zoom.png`.
- Locked check: none of the 4 drawn sprites has a locked Greenpath cell anywhere in `style-map.json`.
- Dimensions & local overlap luma correlation (`c128`, alpha ≥ 128): all 4 match exact source canvas dimensions and score `c128 <= +0.197` (well under the 0.60 gate), with cave-dark exposure (`gP90 23.2–35.7`, `u40 92.1–98.0%`).

## Part 1 (`75f35d1`) — 4 PASS · 0 REDO

| Sprite | Row | Note | Verdict | `c128` | `oP90 → gP90` (`u40%`) | Reason |
|---|---|---|---|---:|---:|---|
| `tut_wall_l_0005_04` | `Wall DG` | *(none)* | **PASS** | +0.086 | 57.6 → 35.7 (92%) | Exact bbox placement (`x=172..264, y=108..386`, `IoU 0.82`), bold hand-drawn black outlines, smooth organic dark-teal Greenpath rock lobes (`fungd_wall_rock_03_0003_a`, not cut masonry) and authentic heart-shaped leaf moss clusters with purple tucked shadows and tiny glowing dots (`fung_new_0133_Layer-236`), zero wood (`t063-gp-part1-zoom.png`). |
| `dunes_0001_a` | `Object DB` | *(none)* | **PASS** | +0.101 | 32.8 → 28.5 (98%) | Exact span (`x=1..495, y=0..108`, `IoU 0.78`), near-black flat-shaded mound (`gM 11.7`, `holes 0`) with clean flat grounded baseline and dark heart-leaf moss clusters + tiny glowing specks (`fung_new_0133_Layer-236`), zero wood or photo-real noise. |
| `dunes_0002_a` | `Object AR` | *(none)* | **PASS** | +0.197 | 32.8 → 26.1 (95%) | Exact span (`x=6..429, y=0..94`, `IoU 0.69`), clean asymmetric ramped dark Greenpath rock mound matching the original right peak (`gM 13.3`, `holes 0`) with subdued dark-teal heart-leaf moss along the uphill slope. |
| `dunes_0003_a` | `Object AC` | *(none)* | **PASS** | +0.094 | 36.0 → 23.2 (97%) | Exact span (`x=0..498, y=0..71`), low near-black Greenpath rock mound (`gM 13.6`, `holes 0`) with a clean flat grounded base and two quiet heart-leaf moss clusters with glowing dots (`fung_new_0133_Layer-236`), distinct from `dunes_0001_a`/`0002_a`. |

## Summary for Claude & Codex (Part 1)

- **Ready for Claude's review & import (4 PASS):** `tut_wall_l_0005_04`, `dunes_0001_a`, `dunes_0002_a`, `dunes_0003_a`.
- **Needs redo (0 REDO):** *(none yet)*.
