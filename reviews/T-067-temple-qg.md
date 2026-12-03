# T-067 & T-069 · Strict Temple Review (Codex T-066 Queen's Gardens + T-068 Original+Moss)

**Current status (ALL 25/25 unlocked temple pieces reviewed): 25/25 PASS · 0 REDO — COMPLETE.**
- **T-069 v2 / T-068 (`87d4600`, direct in-place painted moss superseding `428b67e` per user `06:14` feedback):** **4/4 PASS** (`boss_door`, `boss_door_pieces_0004_boss_door_back_02`, `temple_ext_01`, `temple_ext_BG_0000_03`).
- **T-067 / T-066 Part 1 (`c5606fa`: 4 QG sprites):** **4/4 PASS** *(superseded by `T-068` `87d4600`)*.
- **T-067 / T-066 Part 2 (`2e95275`: 3 QG sprites):** **3/3 PASS** (`temple_ext_BG_0001_02`, `temple_ext_BG_0002_01`, `temple_int_egg_outside2`).
- **T-067 / T-066 Part 3 (`6d1ec8c`: 1 QG sprite):** **1/1 PASS** (`tmpl_left_0000_Layer-0`).
- **T-067 / T-066 Part 4 (`a371c56`: 5 QG sprites):** **5/5 PASS** (`tmpl_left_0001_Layer-1`..`tmpl_left_0005_Layer-5`).
- **T-067 / T-066 Part 5 (`361b2f6`: 4 QG sprites):** **4/4 PASS** (`tmpl_right_0000_Layer-0`..`tmpl_right_0003_Layer-3`).
- **T-067 / T-066 Part 6 (`6aac0ad`: 4 QG sprites):** **4/4 PASS** (`tmpl_right_0004_Layer-4`..`tmpl_right_0007_Layer-6`).
- **T-067 / T-066 Part 7 (`b1be6f2`: 3 QG sprites):** **3/3 PASS** (`boss_door_pieces_0003_boss_door_back_01`, `town_grave_cross_bits_01_0012_Color-Balance-1-copy-6`, `town_grave_cross_bits_01_0014_Color-Balance-1-copy-15`).
- **T-067 / T-066 Part 8 (`4d0f325`: 1 QG sprite):** **1/1 PASS** (`vault_ext_lit`).
- Skipped (locked Crossroads→Greenpath in `style-map.json`, 4 of 29): `roof_top` (`Roof AT`), `temple_ext_floor_01` (`Floor BO`), `temple_ext_floor_02` (`Floor CV`), `temple_plat_wall_01` (`Wall DQ`).
- Remaining unlocked in 29-piece `Crossroads_02` / `Room_temple` list: **0 sprites** (all 25 unlocked passed!).

Reviewed 2026-12-03 06:03–06:29 MST by Antigravity. Every sprite in `editor/assets/generated-v2/Greenpath/` was inspected on a dark backdrop (`RGB 12,14,24`) and a magenta alpha-integrity check (plus 1:1 moss zoom & 4–4.5× brightened inspection on ultra-dark background parallax pieces) directly beside its Crossroads original, real in-game Queen's Gardens sprites (`royal_plat_top`, `royal_plat_thin`, `royal_garden_plat_01` + `_base`, `royal_garden_plat_strut`, `royal_garden_BG_structure_0000_Layer-4`, `bridge_back_royal_garden`, `royal_garden_slide_door`, `fung3_shortwall`, `fungd_wall_06`) and real Greenpath moss sprites (`fung_new_0133_Layer-236`, `fung_new_0127_02`, `fung_floor1_0002_Layer-0`), plus pixel diff overlays.

- Comparison sheets: `editor/snap/review-sheets/t067-qg-part1.png`, `t069-temple-moss-v2.png`, `t067-qg-part2..6.png`, `t067-qg-part78.png`.
- Locked check: none of the 25 reviewed sprites has a locked Crossroads→Greenpath cell in `style-map.json`.
- Dimensions & alpha integrity: all 25 match exact source canvas dimensions with zero interior alpha holes and zero scanline shearing.

## Part 1 (`c5606fa`) — 4 PASS · 0 REDO

| Sprite | Row | Verdict | `c128` | `oP90 → gP90` (`u40%`) | Reason |
|---|---|---|---:|---:|---|
| `boss_door` | `Cr→Fo boss_door` | **PASS** | +0.034 | 49.2 → 67.9 (78%) | Authentic Queen's Gardens royal portal (`1024×900`, `IoU 0.77`, `gM 25.6`): leaf-carved arch frame (`royal_garden_slide_door`), ribbed glasshouse dome & scalloped frieze (`royal_garden_BG_structure_0000_Layer-4`), oval-studded stonework & banded pilasters (`fungd_wall_06` / `royal_garden_plat_01`), pale cool silver-slate highlights on ink-dark stone with subtle dark-green moss tufts. Central oval opening (`96,638 px`) matches original portal cleanly down to the exact floor baseline; zero masonry holes or scanline shear. |
| `boss_door_pieces_0004_boss_door_back_02` | `Cr→Fo boss_door_pieces_0004_bo` | **PASS** | -0.218 | 4.1 → 10.0 (100%) | Deeply shadowed oval Queen's Gardens carved-leaf inner door shutter (`253×478`, `IoU 0.91`, `gM 5.6`, `u40 100%`) matching `boss_door` & `royal_garden_slide_door` seamlessly, with banded top/bottom mouldings & side capsule studs; zero interior holes. |
| `temple_ext_01` | `Cr→Fo temple_ext_01` | **PASS** | +0.152 | 198.6 → 63.1 (76%) | Outstanding Black Egg exterior converted to a Queen's Gardens royal glasshouse pavilion (`1024×808`, `IoU 0.89`, `gM 29.3`): preserves all 6 sweeping horned spires in their exact positions with notched royal stonework & capsule studs, replaces bright Crossroads windows with finely carved dark pale-edged leaf panels (`royal_garden_slide_door`), scalloped frieze arches, oval-studded dome (`fungd_wall_06`), banded base plinth (`royal_plat_top`) & subtle moss tufts. Exact grounded baseline; zero interior holes. |
| `temple_ext_BG_0000_03` | `Cr→Fo temple_ext_BG_0000_03` | **PASS** | +0.533 | 21.2 → 30.4 (93%) | Deep ink-dark rear temple dome (`512×362`, `IoU 0.97`, `gM 8.5`, `u40 93%`) framed cleanly in pale-edged Queen's Gardens stonework with banded plinth bases, twin slender horned finials & tiny moss accents; cohesive with `temple_ext_01`, zero interior holes. |

## T-069 v2 · Direct In-Place Painted Moss on Original Black Egg Temple Sprites (`T-068`, `87d4600`) — 4 PASS · 0 REDO

*(Supersedes `428b67e` per user `2026-12-03 06:14` feedback to paint new Greenpath moss directly in place rather than placing separate clumps. Sheet: `editor/snap/review-sheets/t069-temple-moss-v2.png` + 1:1 zoom.)*

| Sprite | Row | Verdict | Unchanged RGB (`new/lost alpha`) | Changed Area | Reason |
|---|---|---|---:|---:|---|
| `boss_door` | `Cr→Fo boss_door` | **PASS** | 89.4% (`0 / 0`) | 80,799 px (10.6%) | Major upgrade over v1: continuous lush dark heart-leaf moss with soft hanging tufts, black hand-inked outlines & pale-green glowing specks crawling organically along the entire upper-left rib arc, right outer fissure & threshold sill, while leaving the inner ribbed doorway & opening 100% intact and bit-for-bit original outside the growth. |
| `boss_door_pieces_0004_boss_door_back_02` | `Cr→Fo boss_door_pieces_0004_bo` | **PASS** | 91.2% (`0 / 0`) | 8,668 px (8.8%) | Continuous dark creeping moss ribbon tracing the upper crescent & left bevel down to a soft tapering tuft; exact alpha mask and untouched black backing. |
| `temple_ext_01` | `Cr→Fo temple_ext_01` | **PASS** | 89.5% (`0 / 0`) | 42,620 px (10.5%) | Organic hand-painted Greenpath moss rooted seamlessly in the left horn saddle, trailing down the diagonal shell cracks between the triple eyes & tucking into the right horn notches, keeping all horns, triple eyes & all three white stained windows 100% preserved. |
| `temple_ext_BG_0000_03` | `Cr→Fo temple_ext_BG_0000_03` | **PASS** | 93.1% (`0 / 0`) | 10,114 px (6.9%) | Continuous uneven ribbon of dark rounded moss following the inner dome rim from shoulder to shoulder with soft tapering tufts, keeping the pale rim bevel & twin horns intact. |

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

## T-067 · Part 5 (`361b2f6`) — 4 PASS · 0 REDO

*(Queen's Gardens look per `T-066`, verified on dark backdrop & 4× brightened strip. Sheet: `editor/snap/review-sheets/t067-qg-part5.png`.)*

| Sprite | Row | Verdict | `c128` | `oP90 → gP90` (`u40%`) | Reason |
|---|---|---|---:|---:|---|
| `tmpl_right_0000_Layer-0` | `Cr→Fo tmpl_right_0000_Layer-0` | **PASS** | -0.059 | 9.4 → 20.2 (100%) | Exact silhouette (`460×901`, `IoU 1.00`, `holes 128→128` unchanged original alpha), sleek dark QG banded curved temple rib with crisp pale cool left bevel (`u40 100%`, `gM 11.5`). |
| `tmpl_right_0001_Layer-1` | `Cr→Fo tmpl_right_0001_Layer-1` | **PASS** | +0.249 | 15.0 → 18.2 (100%) | Exact silhouette (`387×900`, `IoU 1.00`, `holes 5→5`), finely detailed QG arched bays with oval capsule studs & ribbed glasshouse crown in deep atmospheric shadow (`u40 100%`, `gM 9.6`). |
| `tmpl_right_0002_Layer-2` | `Cr→Fo tmpl_right_0002_Layer-2` | **PASS** | +0.384 | 15.0 → 16.3 (100%) | Exact silhouette (`342×901`, `IoU 1.00`, `holes 0`), QG lancet arcade tracery with pale cool left bevel edge (`u40 100%`, `gM 10.9`). |
| `tmpl_right_0003_Layer-3` | `Cr→Fo tmpl_right_0003_Layer-3` | **PASS** | +0.349 | 15.0 → 14.3 (100%) | Exact silhouette (`257×819`, `IoU 1.00`, `holes 0`), matching stacked QG arched bays receding cleanly into deep shadow (`u40 100%`, `gM 8.5`). |

## T-067 · Part 6 (`6aac0ad`) — 4 PASS · 0 REDO

*(Queen's Gardens look per `T-066`, verified on dark backdrop & 4× brightened strip. Sheet: `editor/snap/review-sheets/t067-qg-part6.png`.)*

| Sprite | Row | Verdict | `c128` | `oP90 → gP90` (`u40%`) | Reason |
|---|---|---|---:|---:|---|
| `tmpl_right_0004_Layer-4` | `Cr→Fo tmpl_right_0004_Layer-4` | **PASS** | -0.031 | 8.9 → 15.6 (100%) | Exact silhouette (`68×128`, `IoU 1.00`, `holes 0`, `u40 100%`), subtle banded QG curved rib matching `tmpl_right_0000..0003`. |
| `tmpl_right_0005_Layer-5` | `Cr→Fo tmpl_right_0005_Layer-5` | **PASS** | -0.089 | 8.9 → 15.2 (100%) | Exact silhouette (`33×128`, `IoU 1.00`, `holes 0`, `u40 100%`), matching thin banded QG parallax rib. |
| `tmpl_right_0006_Layer-7` | `Cr→Fo tmpl_right_0006_Layer-7` | **PASS** | +0.022 | 2.6 → 16.3 (100%) | Exact silhouette (`40×128`, `IoU 1.00`, `holes 0`, `u40 100%`), subtle QG carved-arch parallax fin. |
| `tmpl_right_0007_Layer-6` | `Cr→Fo tmpl_right_0007_Layer-6` | **PASS** | +0.198 | 7.0 → 13.4 (100%) | Exact silhouette (`38×127`, `IoU 1.00`, `holes 0`, `u40 100%`), subtle ribbed glasshouse parallax tip completing the `tmpl_right` stack. |

## T-067 · Parts 7–8 (`b1be6f2`, `4d0f325`) — 4 PASS · 0 REDO

*(Queen's Gardens look per `T-066`, verified on dark backdrop & magenta check. Sheet: `editor/snap/review-sheets/t067-qg-part78.png`.)*

| Sprite | Row | Verdict | `c128` | `oP90 → gP90` (`u40%`) | Reason |
|---|---|---|---:|---:|---|
| `boss_door_pieces_0003_boss_door_back_01` | `Cr→Fo boss_door_pieces_0003_bo` | **PASS** | -0.127 | 7.5 → 31.2 (94%) | Exact open oval doorway frame (`370×528`, `IoU 1.00`, `holes 0`, `u40 94%`), finely built dark Queen's Gardens oval-studded arch rim with creeping dark moss matching `boss_door` & `boss_door_pieces_0004`. |
| `town_grave_cross_bits_01_0012_Color-Balance-1-copy-6` | `Cr→Fo town_grave_cross_bits_01` | **PASS** | +0.116 | 102.9 → 66.7 (77%) | Exact silhouette (`394×684`, `IoU 1.00`, `holes 0`), gorgeous QG royal pillar & winged arch capital (`royal_garden_plat_01` oval-studded shaft + banded plinth/capital + `royal_garden_slide_door` leaf-carved arch & braided top ledge), quieter than original; fulfills `use queen's garder style` note. |
| `town_grave_cross_bits_01_0014_Color-Balance-1-copy-15` | `Cr→Fo town_grave_cross_bits_01` | **PASS** | +0.161 | 103.8 → 86.6 (54%) | Exact matching companion QG royal pillar & winged arch capital to `0012` (`377×646`, `IoU 0.82`, zero interior holes — 1-px outer outline edge only), oval-studded column + leaf-carved spandrel + tucked moss; fulfills `use queen's garder style` note. |
| `vault_ext_lit` | *(temple exterior lit overlay)* | **PASS** | +0.533 | 206.2 → 212.3 (33%) | Luminous pale-jade / warm-ivory Queen's Gardens botanical stained-glass conservatory windows (`1050×386`, `IoU 0.89`, zero interior holes) framed in pale-edged oval-studded QG stonework (`fungd_wall_06` / `royal_garden_plat_01`) with creeping moss along outer arch rims; aligns cleanly with all 3 original lit window cutouts & grounded baseline. |

## Final Summary for Claude & Codex (T-069 v2 + T-067 Parts 2–8: ALL 25/25 PASS · 0 REDO — COMPLETE)

- **Ready for Claude's review & import (all 25 unlocked PASS):**
  - `T-069` v2 / `T-068` direct-painted moss (`87d4600`, 4/4): `boss_door`, `boss_door_pieces_0004_boss_door_back_02`, `temple_ext_01`, `temple_ext_BG_0000_03`.
  - `T-067` / `T-066` Part 2 QG (`2e95275`, 3/3): `temple_ext_BG_0001_02`, `temple_ext_BG_0002_01`, `temple_int_egg_outside2`.
  - `T-067` / `T-066` Part 3 QG (`6d1ec8c`, 1/1): `tmpl_left_0000_Layer-0`.
  - `T-067` / `T-066` Part 4 QG (`a371c56`, 5/5): `tmpl_left_0001_Layer-1`..`tmpl_left_0005_Layer-5`.
  - `T-067` / `T-066` Part 5 QG (`361b2f6`, 4/4): `tmpl_right_0000_Layer-0`..`tmpl_right_0003_Layer-3`.
  - `T-067` / `T-066` Part 6 QG (`6aac0ad`, 4/4): `tmpl_right_0004_Layer-4`..`tmpl_right_0007_Layer-6`.
  - `T-067` / `T-066` Part 7 QG (`b1be6f2`, 3/3): `boss_door_pieces_0003_boss_door_back_01`, `town_grave_cross_bits_01_0012_Color-Balance-1-copy-6`, `town_grave_cross_bits_01_0014_Color-Balance-1-copy-15`.
  - `T-067` / `T-066` Part 8 QG (`4d0f325`, 1/1): `vault_ext_lit`.
- **Skipped (locked Crossroads→Greenpath in `style-map.json`, 4):** `roof_top`, `temple_ext_floor_01`, `temple_ext_floor_02`, `temple_plat_wall_01`.
- **Needs redo (0 REDO):** **T-067 & T-069 COMPLETE!**
