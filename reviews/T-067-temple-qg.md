# T-067 & T-069 · Strict Temple Review (Codex T-066 Queen's Gardens + T-068 Original+Moss)

**Current status (13/25 unlocked temple pieces reviewed): 13/13 PASS · 0 REDO.**
- **T-069 / T-068 (`428b67e`: 4 original+moss sprites, superseding `c5606fa` per user `06:03` rule):** **4/4 PASS** (`boss_door`, `boss_door_pieces_0004_boss_door_back_02`, `temple_ext_01`, `temple_ext_BG_0000_03`).
- **T-067 / T-066 Part 1 (`c5606fa`: 4 QG sprites):** **4/4 PASS** *(superseded by `T-068` `428b67e` per user request to keep those 4 as original + Greenpath moss only)*.
- **T-067 / T-066 Part 2 (`2e95275`: 3 QG sprites):** **3/3 PASS** (`temple_ext_BG_0001_02`, `temple_ext_BG_0002_01`, `temple_int_egg_outside2`).
- **T-067 / T-066 Part 3 (`6d1ec8c`: 1 QG sprite):** **1/1 PASS** (`tmpl_left_0000_Layer-0`).
- **T-067 / T-066 Part 4 (`a371c56`: 5 QG sprites):** **5/5 PASS** (`tmpl_left_0001_Layer-1`..`tmpl_left_0005_Layer-5`).
- Skipped (locked Crossroads→Greenpath in `style-map.json`, 4 of 29): `roof_top` (`Roof AT`), `temple_ext_floor_01` (`Floor BO`), `temple_ext_floor_02` (`Floor CV`), `temple_plat_wall_01` (`Wall DQ`).
- Remaining unlocked in 29-piece `Crossroads_02` / `Room_temple` list: **12 sprites**.

Reviewed 2026-12-03 06:03–06:19 MST by Antigravity. Every sprite in `editor/assets/generated-v2/Greenpath/` was inspected on a dark backdrop (`RGB 12,14,24`) and a magenta alpha-integrity check (plus 4.5× brightened inspection on ultra-dark background parallax pieces) directly beside its Crossroads original, real in-game Queen's Gardens sprites (`royal_plat_top`, `royal_plat_thin`, `royal_garden_plat_01` + `_base`, `royal_garden_plat_strut`, `royal_garden_BG_structure_0000_Layer-4`, `bridge_back_royal_garden`, `royal_garden_slide_door`, `fung3_shortwall`, `fungd_wall_06`) and real Greenpath moss sprites (`fung_new_0133_Layer-236`, `fung_new_0127_02`, `fung_floor1_0002_Layer-0`), plus pixel diff overlays.

- Comparison sheets: `editor/snap/review-sheets/t067-qg-part1.png`, `t069-temple-moss.png`, `t067-qg-part2..4.png`.
- Locked check: none of the 13 reviewed sprites has a locked Crossroads→Greenpath cell in `style-map.json`.
- Dimensions & alpha integrity: all 13 match exact source canvas dimensions with zero interior alpha holes and zero scanline shearing.

## Part 1 (`c5606fa`) — 4 PASS · 0 REDO

| Sprite | Row | Verdict | `c128` | `oP90 → gP90` (`u40%`) | Reason |
|---|---|---|---:|---:|---|
| `boss_door` | `Cr→Fo boss_door` | **PASS** | +0.034 | 49.2 → 67.9 (78%) | Authentic Queen's Gardens royal portal (`1024×900`, `IoU 0.77`, `gM 25.6`): leaf-carved arch frame (`royal_garden_slide_door`), ribbed glasshouse dome & scalloped frieze (`royal_garden_BG_structure_0000_Layer-4`), oval-studded stonework & banded pilasters (`fungd_wall_06` / `royal_garden_plat_01`), pale cool silver-slate highlights on ink-dark stone with subtle dark-green moss tufts. Central oval opening (`96,638 px`) matches original portal cleanly down to the exact floor baseline; zero masonry holes or scanline shear. |
| `boss_door_pieces_0004_boss_door_back_02` | `Cr→Fo boss_door_pieces_0004_bo` | **PASS** | -0.218 | 4.1 → 10.0 (100%) | Deeply shadowed oval Queen's Gardens carved-leaf inner door shutter (`253×478`, `IoU 0.91`, `gM 5.6`, `u40 100%`) matching `boss_door` & `royal_garden_slide_door` seamlessly, with banded top/bottom mouldings & side capsule studs; zero interior holes. |
| `temple_ext_01` | `Cr→Fo temple_ext_01` | **PASS** | +0.152 | 198.6 → 63.1 (76%) | Outstanding Black Egg exterior converted to a Queen's Gardens royal glasshouse pavilion (`1024×808`, `IoU 0.89`, `gM 29.3`): preserves all 6 sweeping horned spires in their exact positions with notched royal stonework & capsule studs, replaces bright Crossroads windows with finely carved dark pale-edged leaf panels (`royal_garden_slide_door`), scalloped frieze arches, oval-studded dome (`fungd_wall_06`), banded base plinth (`royal_plat_top`) & subtle moss tufts. Exact grounded baseline; zero interior holes. |
| `temple_ext_BG_0000_03` | `Cr→Fo temple_ext_BG_0000_03` | **PASS** | +0.533 | 21.2 → 30.4 (93%) | Deep ink-dark rear temple dome (`512×362`, `IoU 0.97`, `gM 8.5`, `u40 93%`) framed cleanly in pale-edged Queen's Gardens stonework with banded plinth bases, twin slender horned finials & tiny moss accents; cohesive with `temple_ext_01`, zero interior holes. |

## T-069 · Original Black Egg Temple Sprites + Moss Only (`T-068`, `428b67e`) — 4 PASS · 0 REDO

*(User exception `2026-12-03 06:03`: keep original game sprite shape & texture unchanged, add only Greenpath moss; supersedes Part 1 `c5606fa` for these 4 sprites. Sheet: `editor/snap/review-sheets/t069-temple-moss.png`.)*

| Sprite | Row | Verdict | Unchanged RGB (`new/lost alpha`) | Changed Area | Reason |
|---|---|---|---:|---:|---|
| `boss_door` | `Cr→Fo boss_door` | **PASS** | 96.4% (`0 / 0`) | 27,208 px (3.6%) | Bit-for-bit identical original Black Egg doorway outside the moss, exact alpha mask; authentic `fung_new_0133_Layer-236` dark heart-leaf moss with thick matte black outlines & tiny pale mint specks nestled cleanly along the top-left rib seam, upper-right fissure, bottom-right sill, and threshold lip. |
| `boss_door_pieces_0004_boss_door_back_02` | `Cr→Fo boss_door_pieces_0004_bo` | **PASS** | 95.2% (`0 / 0`) | 4,702 px (4.8%) | Bit-for-bit identical original dark shutter oval outside the moss, exact alpha mask; quiet matching dark heart-leaf moss tucked cleanly along top rim, left seam & lower-right edge, zero clipping or halos. |
| `temple_ext_01` | `Cr→Fo temple_ext_01` | **PASS** | 94.6% (`0 / 0`) | 21,748 px (5.4%) | Bit-for-bit identical original Black Egg exterior (horns, triple eyes, white stained windows 100% preserved), exact alpha mask; authentic `fung_new_0133_Layer-236` moss nestled cleanly on the crown crest, horn-root saddles, lower-right horn curve & left shell fissure. |
| `temple_ext_BG_0000_03` | `Cr→Fo temple_ext_BG_0000_03` | **PASS** | 95.1% (`0 / 0`) | 7,171 px (4.9%) | Bit-for-bit identical original dark horned dome outside the moss, exact alpha mask; authentic dark heart-leaf moss hugging the inner dome rim under the specular highlight & left horn root, zero artifacts. |

## T-067 · Part 2 (`2e95275`) — 3 PASS · 0 REDO

*(Queen's Gardens look per `T-066`. Sheet: `editor/snap/review-sheets/t067-qg-part2.png`.)*

| Sprite | Row | Verdict | `c128` | `oP90 → gP90` (`u40%`) | Reason |
|---|---|---|---:|---:|---|
| `temple_ext_BG_0001_02` | `Cr→Fo temple_ext_BG_0001_02` | **PASS** | -0.040 | 22.1 → 25.3 (96%) | Quiet far-background Queen's Gardens horned glasshouse dome (`256×170`, `IoU 0.90`, `gM 13.8`, `u40 96%`): dark pale-edged ribbed dome & subtle oval-studded arcade (`royal_garden_BG_structure_0000_Layer-4` / `fungd_wall_06`) keeping original twin horns & grounded flat base; zero interior holes (max edge speck `6 px`). |
| `temple_ext_BG_0002_01` | `Cr→Fo temple_ext_BG_0002_01` | **PASS** | +0.338 | 0.0 → 20.1 (96%) | Deepest far-background Queen's Gardens dome silhouette (`256×158`, `IoU 0.96`, `gM 10.1`, `u40 96%`) with subtle dark pale-edged dome ribs & studded piers; zero interior holes (max edge speck `7 px`). |
| `temple_int_egg_outside2` | `Cr→Fo temple_int_egg_outside2` | **PASS** | +0.237 | 0.0 → 28.1 (94%) | Crisp dark Queen's Gardens conservatory dome (`511×420`, `IoU 0.97`, `gM 12.4`, `u40 94%`) combining ribbed glasshouse vault & leafy arches (`royal_garden_BG_structure_0000_Layer-4`) with oval-studded wall & corner pilaster (`fungd_wall_06`) inside the exact circular dome envelope; zero interior holes. *(Passes `T-066` QG look cleanly; if the user later decides these 3 egg domes should also be original+moss like `T-068`, we can re-verify easily.)* |

## T-067 · Part 3 (`6d1ec8c`) — 1 PASS · 0 REDO

*(Queen's Gardens look per `T-066`. Sheet: `editor/snap/review-sheets/t067-qg-part3.png`.)*

| Sprite | Row | Verdict | `c128` | `oP90 → gP90` (`u40%`) | Reason |
|---|---|---|---:|---:|---|
| `tmpl_left_0000_Layer-0` | `Cr→Fo tmpl_left_0000_Layer-0` | **PASS** | +0.287 | 137.4 → 120.1 (53%) | Stunning Queen's Gardens royal temple wing (`664×901`, `IoU 0.82`, quieter than original's bright lit temple wall `137.4 → 120.1`): sweeping botanical leaf-carved arch panel (`royal_garden_slide_door`), stepped horizontal braided cap ledges (`royal_plat_top`/`thin`), vertical oval-studded column with banded plinth & tucked moss (`royal_garden_plat_01`), pale cool lit left arch matching exact outer edge & grounded floor baseline; zero interior holes. |

## T-067 · Part 4 (`a371c56`) — 5 PASS · 0 REDO

*(Queen's Gardens look per `T-066`, verified on dark backdrop, magenta & 4.5× brightened zoom. Sheet: `editor/snap/review-sheets/t067-qg-part4.png`.)*

| Sprite | Row | Verdict | `c128` | `oP90 → gP90` (`u40%`) | Reason |
|---|---|---|---:|---:|---|
| `tmpl_left_0001_Layer-1` | `Cr→Fo tmpl_left_0001_Layer-1` | **PASS** | +0.213 | 12.0 → 15.7 (100%) | Deep atmospheric Queen's Gardens curved temple colonnade wing (`273×773`, `IoU 0.70`, `gM 7.5`, `u40 100%`): ribbed glasshouse vault crown, slender arched bays with hanging leaf garlands (`royal_garden_BG_structure_0000_Layer-4`) & crisp pale inner arch trim; exact grounded base & top tip, zero interior holes. |
| `tmpl_left_0002_Layer-2` | `Cr→Fo tmpl_left_0002_Layer-2` | **PASS** | +0.302 | 7.1 → 13.4 (100%) | Matching deeply shadowed curved QG botanical-carved temple rib (`38×128`, `IoU 0.86`, `gM 7.5`, `u40 100%`) with banded stone mouldings & subtle leaf relief (`royal_garden_slide_door` / `royal_garden_plat_01`); zero interior holes. |
| `tmpl_left_0003_Layer-3` | `Cr→Fo tmpl_left_0003_Layer-3` | **PASS** | +0.121 | 6.0 → 11.4 (100%) | Matching deeply shadowed slender curved QG botanical-carved rib (`34×128`, `IoU 0.67`, `gM 6.4`, `u40 100%`), crisp base & upper tip; zero interior holes. |
| `tmpl_left_0004_Layer-4` | `Cr→Fo tmpl_left_0004_Layer-4` | **PASS** | +0.110 | 5.3 → 14.0 (100%) | Exact silhouette (`43×128`, `IoU 1.00`, `holes 0`, `gM 8.3`, `u40 100%`), banded QG pillar & botanical carved panel in atmospheric depth matching `0001..0003`. |
| `tmpl_left_0005_Layer-5` | `Cr→Fo tmpl_left_0005_Layer-5` | **PASS** | -0.182 | 0.9 → 12.8 (100%) | Exact distant spire silhouette (`20×64`, `IoU 1.00`, `holes 0`, `gM 7.2`, `u40 100%`), subtle banded QG tip completing the `tmpl_left` parallax stack. |

## Summary for Claude & Codex (T-069 + T-067 Parts 2–4: 13/13 PASS · 0 REDO)

- **Ready for Claude's review & import (13 PASS):**
  - `T-069` / `T-068` original+moss (`428b67e`, 4/4): `boss_door`, `boss_door_pieces_0004_boss_door_back_02`, `temple_ext_01`, `temple_ext_BG_0000_03`.
  - `T-067` / `T-066` Part 2 QG (`2e95275`, 3/3): `temple_ext_BG_0001_02`, `temple_ext_BG_0002_01`, `temple_int_egg_outside2`.
  - `T-067` / `T-066` Part 3 QG (`6d1ec8c`, 1/1): `tmpl_left_0000_Layer-0`.
  - `T-067` / `T-066` Part 4 QG (`a371c56`, 5/5): `tmpl_left_0001_Layer-1`, `tmpl_left_0002_Layer-2`, `tmpl_left_0003_Layer-3`, `tmpl_left_0004_Layer-4`, `tmpl_left_0005_Layer-5`.
- **Skipped (locked, 4):** `roof_top`, `temple_ext_floor_01`, `temple_ext_floor_02`, `temple_plat_wall_01`.
- **Needs redo (0 REDO):** *(standing by for `T-066` Part 5+)*.
