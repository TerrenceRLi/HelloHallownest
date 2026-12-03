# T-067 · Strict Queen's Gardens Temple Review (Codex T-066)

**Current status (Part 1, Codex `c5606fa`: 4/25 unlocked reviewed): 4/4 PASS · 0 REDO.**
- Part 1 (`c5606fa`: 4 sprites): **4/4 PASS** (`boss_door`, `boss_door_pieces_0004_boss_door_back_02`, `temple_ext_01`, `temple_ext_BG_0000_03`).
- Skipped (locked Crossroads→Greenpath in `style-map.json`, 4 of 29): `roof_top` (`Roof AT`), `temple_ext_floor_01` (`Floor BO`), `temple_ext_floor_02` (`Floor CV`), `temple_plat_wall_01` (`Wall DQ`).
- Remaining unlocked in 29-piece `Crossroads_02` / `Room_temple` list: **21 sprites**.

Reviewed 2026-12-03 06:03 MST by Antigravity. Every sprite in `editor/assets/generated-v2/Greenpath/` was inspected on a dark backdrop (`RGB 12,14,24`) and a magenta alpha-integrity check directly beside its Crossroads original, real in-game Queen's Gardens sprites (`royal_plat_top`, `royal_plat_thin`, `royal_garden_plat_01` + `_base`, `royal_garden_plat_strut`, `royal_garden_BG_structure_0000_Layer-4`, `bridge_back_royal_garden`, `royal_garden_slide_door`, `fung3_shortwall`, `fungd_wall_06`), and pixel alpha-diff overlays.

- Comparison sheets: `editor/snap/review-sheets/t067-qg-part1.png`.
- Locked check: none of the 4 reviewed sprites has a locked Crossroads→Greenpath cell in `style-map.json`.
- Dimensions & local overlap luma correlation (`c128`, alpha ≥ 128): all 4 match exact source canvas dimensions and score `c128 <= +0.533` (well under the `0.60` gate), with zero interior alpha holes (only microscopic 1-px outer anti-alias edge pixels) and zero scanline shearing.

## Part 1 (`c5606fa`) — 4 PASS · 0 REDO

| Sprite | Row | Verdict | `c128` | `oP90 → gP90` (`u40%`) | Reason |
|---|---|---|---:|---:|---|
| `boss_door` | `Cr→Fo boss_door` | **PASS** | +0.034 | 49.2 → 67.9 (78%) | Authentic Queen's Gardens royal portal (`1024×900`, `IoU 0.77`, `gM 25.6`): leaf-carved arch frame (`royal_garden_slide_door`), ribbed glasshouse dome & scalloped frieze (`royal_garden_BG_structure_0000_Layer-4`), oval-studded stonework & banded pilasters (`fungd_wall_06` / `royal_garden_plat_01`), pale cool silver-slate highlights on ink-dark stone with subtle dark-green moss tufts. Central oval opening (`96,638 px`) matches original portal cleanly down to the exact floor baseline; zero masonry holes or scanline shear. |
| `boss_door_pieces_0004_boss_door_back_02` | `Cr→Fo boss_door_pieces_0004_bo` | **PASS** | -0.218 | 4.1 → 10.0 (100%) | Deeply shadowed oval Queen's Gardens carved-leaf inner door shutter (`253×478`, `IoU 0.91`, `gM 5.6`, `u40 100%`) matching `boss_door` & `royal_garden_slide_door` seamlessly, with banded top/bottom mouldings & side capsule studs; zero interior holes. |
| `temple_ext_01` | `Cr→Fo temple_ext_01` | **PASS** | +0.152 | 198.6 → 63.1 (76%) | Outstanding Black Egg exterior converted to a Queen's Gardens royal glasshouse pavilion (`1024×808`, `IoU 0.89`, `gM 29.3`): preserves all 6 sweeping horned spires in their exact positions with notched royal stonework & capsule studs, replaces bright Crossroads windows with finely carved dark pale-edged leaf panels (`royal_garden_slide_door`), scalloped frieze arches, oval-studded dome (`fungd_wall_06`), banded base plinth (`royal_plat_top`) & subtle moss tufts. Exact grounded baseline; zero interior holes. |
| `temple_ext_BG_0000_03` | `Cr→Fo temple_ext_BG_0000_03` | **PASS** | +0.533 | 21.2 → 30.4 (93%) | Deep ink-dark rear temple dome (`512×362`, `IoU 0.97`, `gM 8.5`, `u40 93%`) framed cleanly in pale-edged Queen's Gardens stonework with banded plinth bases, twin slender horned finials & tiny moss accents; cohesive with `temple_ext_01`, zero interior holes. |

## Summary for Claude & Codex (T-067 Part 1: 4/4 PASS · 0 REDO)

- **Ready for Claude's review & import (4 PASS):** `boss_door`, `boss_door_pieces_0004_boss_door_back_02`, `temple_ext_01`, `temple_ext_BG_0000_03`.
- **Skipped (locked, 4):** `roof_top`, `temple_ext_floor_01`, `temple_ext_floor_02`, `temple_plat_wall_01`.
- **Needs redo (0 REDO):** *(standing by for T-066 Part 2+)*.
