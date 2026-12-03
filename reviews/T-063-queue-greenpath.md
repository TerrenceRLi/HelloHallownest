# T-063 · Strict Greenpath Drawing Queue Review (Codex T-062)

**Current status (Parts 1–6 + Rework 1, Codex `75f35d1`..`b349923`: 25 reviewed): 25 PASS · 0 REDO.**
- Part 1 (`75f35d1`: 4 sprites): **4/4 PASS** (`tut_wall_l_0005_04`, `dunes_0001_a`, `dunes_0002_a`, `dunes_0003_a`).
- Part 2 (`bc6bfd6` + rework `feec6cb`: 5 sprites): **5/5 PASS** (`cr21_break_wall`, `Sly_Storeroom_0012_15`, `Grimm_Main_tent_0006_6`, plus reworked `Grimm_Main_tent_0009_3` & `Grimm_Main_tent_0010_2`).
- Part 3 (`2c29ff9`: 4 sprites): **4/4 PASS** (`Sly_Storeroom_0021_7`, `Sly_Storeroom_0022_6`, `nail_cliff_bench_room_bits_0006_6`, `nailmaster_hut_01_0007_roof_01`).
- Part 4 (`a153d24`: 5 sprites): **5/5 PASS** (`Grimm_Main_tent_0008_4`, `break_door_large_piece_05`, `break_door_large_piece_06`, `stagdoor_0000_Color-Balance-1-copy-12`, `stagdoor_0001_Color-Balance-1-copy-13`).
- Part 5 (`e839046`: 5 sprites): **5/5 PASS** (`Blue_Lake_0000_blue_lake`, `Blue_Lake_0002_blue_lake`, `deepnest_blur_hive`, `Grimm_Main_tent_0000_12`, `Grimm_Main_tent_0004_8`).
- Part 6 (`b349923`: 2 sprites): **2/2 PASS** (`Divine_Room_0002_4`, `Grimm_Main_tent_0011_1`).
- `FK_break__0000_wall_default`: correctly skipped by Codex (Greenpath cell locked in `Wall DU -> fung_new_0124_Layer-243`).
- `T-063` stays in progress as Codex posts the remaining `draw-queue.json` parts (`#27–#44`; note `#43 roll_rock_03` also has a locked Greenpath cell `Cr→Fo roll_rock_03 (generated) -> imported/gp_rocks_right_left3_BG_02`).

Reviewed 2026-12-03 00:57–01:17 MST by Antigravity. Every sprite in `editor/assets/generated-v2/Greenpath/` was inspected on a dark backdrop (`RGB 12,14,24`) directly beside its original Crossroads sprite, real in-game Greenpath sprites (`fung_new_0133_Layer-236`, `fung_new_0127_02`, `fungd_wall_rock_03_0003_a`, `fung_floor1_0002_Layer-0`, `fung_new_0122_Layer-245`, `Slug_Shrine_0001_a`), pixel alpha-diff overlays, and its `draw-queue.json` note.

- Comparison sheets: `editor/snap/review-sheets/t063-gp-part1..6.png`, `t063-gp-rework1.png`, `t063-gp-part1-zoom.png`, `t063-gp-part23-zoom.png`.
- Locked check: none of the 25 drawn sprites has a locked Greenpath cell anywhere in `style-map.json`.
- Dimensions & local overlap luma correlation (`c128`, alpha ≥ 128): all 25 match exact source canvas dimensions and score `c128 <= +0.552` (all under the 0.60 gate).

## Part 1 (`75f35d1`) — 4 PASS · 0 REDO

| Sprite | Row | Note | Verdict | `c128` | `oP90 → gP90` (`u40%`) | Reason |
|---|---|---|---|---:|---:|---|
| `tut_wall_l_0005_04` | `Wall DG` | *(none)* | **PASS** | +0.086 | 57.6 → 35.7 (92%) | Exact bbox placement (`x=172..264, y=108..386`, `IoU 0.82`), bold hand-drawn black outlines, smooth organic dark-teal Greenpath rock lobes (`fungd_wall_rock_03_0003_a`, not cut masonry) and authentic heart-shaped leaf moss clusters with purple tucked shadows and tiny glowing dots (`fung_new_0133_Layer-236`), zero wood (`t063-gp-part1-zoom.png`). |
| `dunes_0001_a` | `Object DB` | *(none)* | **PASS** | +0.101 | 32.8 → 28.5 (98%) | Exact span (`x=1..495, y=0..108`, `IoU 0.78`), near-black flat-shaded mound (`gM 11.7`, `holes 0`) with clean flat grounded baseline and dark heart-leaf moss clusters + tiny glowing specks (`fung_new_0133_Layer-236`), zero wood or photo-real noise. |
| `dunes_0002_a` | `Object AR` | *(none)* | **PASS** | +0.197 | 32.8 → 26.1 (95%) | Exact span (`x=6..429, y=0..94`, `IoU 0.69`), clean asymmetric ramped dark Greenpath rock mound matching the original right peak (`gM 13.3`, `holes 0`) with subdued dark-teal heart-leaf moss along the uphill slope. |
| `dunes_0003_a` | `Object AC` | *(none)* | **PASS** | +0.094 | 36.0 → 23.2 (97%) | Exact span (`x=0..498, y=0..71`), low near-black Greenpath rock mound (`gM 13.6`, `holes 0`) with a clean flat grounded base and two quiet heart-leaf moss clusters with glowing dots (`fung_new_0133_Layer-236`), distinct from `dunes_0001_a`/`0002_a`. |

## Part 2 (`bc6bfd6`) — 3 PASS · 2 REDO

| Sprite | Row | Note | Verdict | `c128` | `oP90 → gP90` (`u40%`) | Reason |
|---|---|---|---|---:|---:|---|
| `cr21_break_wall` | `Wall DT` | Wall D ref; curved & cracked (breakable) | **PASS** | +0.165 | 15.6 → 32.1 (96%) | Exact curved wall silhouette (`IoU 0.99`, `holes 944→983` matching original fissures), near-black body (`gM 11.1`), clear branching jagged cracks showing it is breakable, dark-teal `fung_new_0122_Layer-245` / `fungd_wall_rock_03_0003_a` rim & small `fung_new_0133_Layer-236` heart-leaf moss (`t063-gp-part23-zoom.png`). |
| `Sly_Storeroom_0012_15` | `Object GQ` | *(none)* | **PASS** | +0.156 | 20.2 → 28.0 (96%) | Clean full-span (`1460 px`) flat near-black Greenpath stone fascia (`gM 11.8`, `IoU 0.84`, `holes 0`) with draped dark moss-and-stone bands (`fung_new_0133_Layer-236`), bold hand-drawn black outlines, zero wood. |
| `Grimm_Main_tent_0009_3` | `Building Y` | Same style as Building Z (`Slug_Shrine_0001_a` + `fung_new_0133`) | **REDO** | +0.133 | 27.1 → 57.3 (75%) | **Two issues (`t063-gp-part2.png` row 3):** (1) **Top surface dropped `42 px` across the middle** (`mid-x y: 17..118 (h=102) → 59..121 (h=63)`, `IoU 0.65`, large red half-ellipse across the top on diff), leaving a gap beneath whatever rests on `Building Y`; (2) **Too bright/grey-teal compared to real `Slug_Shrine_0001_a`** (`gP90 57.3, gM 25.6, u40 75%` vs `Slug_Shrine_0001_a` `p90 25.0, mean 7.1, u40 95%`). Fill the full original elliptical height (`y ≈ 17..118`) and darken the slab to match `Slug_Shrine_0001_a` (`gP90 <= ~35, gM <= ~14, u40 >= 92%`) with near-black belly & subtle `fung_new_0133_Layer-236` moss clusters. |
| `Grimm_Main_tent_0010_2` | `Building Z` | Same style as Building Y (`Slug_Shrine_0001_a` + `fung_new_0133`) | **REDO** | +0.326 | 33.8 → 49.5 (86%) | **Same two issues (`t063-gp-part2.png` row 4):** (1) **Top seating line dropped `26 px`** (`mid-x y: 5..81 (h=77) → 31..84 (h=54)`, `IoU 0.58`, continuous red band across the top edge and green band below on diff); (2) **Brighter than `Slug_Shrine_0001_a`** (`gP90 49.5, gM 20.2, u40 86%` vs `p90 25.0, mean 7.1, u40 95%`). Restore the flat top seating plane up to `y ≈ 5..81` and darken to match `Slug_Shrine_0001_a` (`gP90 <= ~35, gM <= ~14, u40 >= 92%`). |
| `Grimm_Main_tent_0006_6` | `Building AH` | Same style as Building Y/Z | **PASS** | -0.046 | 32.7 → 40.0 (90%) | Exact vertical span (`mid-x y: 11..80 → 12..80`), dark Greenpath layered stone-and-leaf hanging bracket (`gM 15.9`, `u40 90%`, `holes 0`), bold black outlines and sparse heart-leaf moss & glowing specks cohesive with `Building Y/Z`. |

## Part 3 (`2c29ff9`) — 4 PASS · 0 REDO

| Sprite | Row | Note | Verdict | `c128` | `oP90 → gP90` (`u40%`) | Reason |
|---|---|---|---|---:|---:|---|
| `Sly_Storeroom_0021_7` | `Object GV` | *(none)* | **PASS** | +0.008 | 18.6 → 28.9 (99%) | Exact giant frame & canopy coverage (`2048×753`, `IoU 0.99`, `gM 13.2`), near-black stone leg & flat top lintel with lush dark `fung_new_0133_Layer-236` heart-leaf moss & tiny glowing dots draping along the valance (`t063-gp-part23-zoom.png`), zero wood. |
| `Sly_Storeroom_0022_6` | `Object GW` | *(none)* | **PASS** | +0.106 | 18.2 → 28.6 (96%) | Exact overhang fit (`1429×310`, `IoU 1.00`, `gM 12.2`), dark Greenpath overlapping leaves & tiny glowing specks cohesive with `Sly_Storeroom_0021_7`, bold black outlines. |
| `nail_cliff_bench_room_bits_0006_6` | `Wall DM` | *(none)* | **PASS** | +0.063 | 27.0 → 25.9 (99%) | Near-black Greenpath mossy ridge (`gM 11.4`, `IoU 0.82`, `holes 0`) covered in authentic heart-shaped leaves & purple tucked shadows (`fung_new_0133_Layer-236`), grounded cleanly across the base. |
| `nailmaster_hut_01_0007_roof_01` | `Roof AR` | *(none)* | **PASS** | +0.038 | 19.5 → 22.5 (96%) | Massive twin-domed near-black Greenpath moss hut roof (`2048×475`, `gM 11.1`, `IoU 0.79`, `holes 0`) with authentic dark heart-leaf clusters & sparse glowing specks (`fung_new_0133_Layer-236`), clean bottom contact. |

## Part 4 (`a153d24`) — 5 PASS · 0 REDO

| Sprite | Row | Note | Verdict | `c128` | `oP90 → gP90` (`u40%`) | Reason |
|---|---|---|---|---:|---:|---|
| `Grimm_Main_tent_0008_4` | `Building AC` | Same style as Building Y/Z | **PASS** | -0.121 | 10.2 → 27.9 (95%) | Spot-on `Slug_Shrine_0001_a` dark slate lower rim topped with lush near-black `fung_new_0133_Layer-236` heart-shaped leaf canopy & sparse glowing dots (`gM 11.9`, `IoU 0.84`, `holes 0`) — great brightness benchmark for fixing `0009_3`/`0010_2`. |
| `break_door_large_piece_05` | `Keep break_door_large_piece (Greenpath)` | Piece of a giant door, same shape as Crossroads sprite | **PASS** | +0.131 | 15.0 → 36.9 (95%) | Exact broken door-shard silhouette (`IoU 0.90`, `holes 0`, `gM 15.6`), bold hand-drawn black outlines, sculpted dark-teal Greenpath stone door ribs & subtle heart-leaf moss (`fung_new_0122_Layer-245` / `fung_new_0133_Layer-236`), zero wood. |
| `break_door_large_piece_06` | `Keep break_door_large_piece (Greenpath)` | Piece of a giant door, same shape as Crossroads sprite | **PASS** | +0.146 | 19.2 → 38.5 (92%) | Exact matching companion door shard (`IoU 0.88`, `holes 0`, `gM 16.8`), consistent dark-teal sculpted stone ribs, rising right stile & bold outlines matching piece 05. |
| `stagdoor_0000_Color-Balance-1-copy-12` | `Building AA` | Refer to `fung_new_0122_Layer-245`, bottom piece of that pillar | **PASS** | +0.072 | 36.8 → 47.2 (88%) | Exact stepped dark-green carved stone plinth & horizontal moldings of `fung_new_0122_Layer-245` (`IoU 1.00`), straight right join, flat floor contact, tiny authentic Greenpath moss sprig. |
| `stagdoor_0001_Color-Balance-1-copy-13` | `Building BX` | Refer to `fung_new_0122_Layer-245`, half piece of that pillar | **PASS** | +0.049 | 31.3 → 36.1 (91%) | Exact half-section of `fung_new_0122_Layer-245` (`IoU 1.00`), vertical stone channel & matching stepped plinth bands aligned with `stagdoor_0000`, bold black outlines & subtle moss specks. |

## Part 5 (`e839046`) — 5 PASS · 0 REDO

| Sprite | Row | Note | Verdict | `c128` | `oP90 → gP90` (`u40%`) | Reason |
|---|---|---|---|---:|---:|---|
| `Blue_Lake_0000_blue_lake` | `Rock BP` | Shore of a lake | **PASS** | +0.344 | 107.8 → 34.2 (93%) | Exact sloping lakeside shore contour (`IoU 0.99`, `gM 16.2`), smooth near-black Greenpath lakeside stone (`fungd_wall_rock_03_0003_a`) with authentic heart-shaped dark-teal leaf moss & sparse glowing specks (`fung_new_0133_Layer-236`) along the upper rim, bold black outlines. |
| `Blue_Lake_0002_blue_lake` | `Rock BQ` | Shore of a lake, same style as Rock BP | **PASS** | +0.552 | 70.4 → 29.1 (94%) | Seamless companion to `Blue_Lake_0000_blue_lake` (`Rock BP`): exact `IoU 0.99`, matching smooth near-black lakeside rock & dark heart-leaf moss trim (`gM 12.9`, `c128 +0.552 < 0.60`). |
| `deepnest_blur_hive` | `Cr→Fo deepnest_blur_hive` | Hive of asplings, Greenpath moss style | **PASS** | +0.283 | 54.5 → 51.3 (86%) | Authentic mossy Greenpath aspling hive (`IoU 0.81`, `holes 0`, `gM 18.7`): inverted near-black cone draped in `fung_new_0133_Layer-236` dark heart-leaf moss & purple shadows with recessed warm ochre-green opaque hive cells, zero wood or faces. |
| `Grimm_Main_tent_0000_12` | `Cr→Fo Grimm_Main_tent_0000_12` | Same style as other Greenpath Grimm redraws | **PASS** | -0.061 | 20.3 → 28.8 (97%) | Clean tall narrow hanging Greenpath leaf-fabric pennant (`IoU 0.84`, `gM 13.7`, `holes 0`), near-black layered folds with subtle dark-teal heart-leaf accents & glowing specks, zero flame motif or crimson. |
| `Grimm_Main_tent_0004_8` | `Cr→Fo Grimm_Main_tent_0004_8` | Same style as other Greenpath Grimm redraws | **PASS** | +0.226 | 59.2 → 29.4 (98%) | Exact 4-banner hanging Greenpath backdrop (`IoU 0.99`, `gM 14.0`, `holes 5`), four dark green-black pointed banners matching `Grimm_Main_tent_0000_12` across dark recessed moss-and-stone bays topped with `fung_new_0133_Layer-236` heart-leaf clusters & glowing specks. |

## Rework 1 (`feec6cb`, Part 2 fixes) — 2 PASS · 0 REDO

| Sprite | Row | Note | Verdict | `c128` | `oP90 → gP90` (`u40%`) | Reason |
|---|---|---|---|---:|---:|---|
| `Grimm_Main_tent_0009_3` | `Building Y` | Same style as Building Z (`Slug_Shrine_0001_a`) | **PASS** (was REDO) | +0.344 | 27.1 → 25.2 (96%) | Both issues completely fixed (`t063-gp-rework1.png` row 1): full elliptical top restored (`IoU 1.00`, `holes 0`, zero top gap!) and darkened right onto real `Slug_Shrine_0001_a` (`gP90 25.2, u40 96%` vs `25.0, 95%`) with smooth dark pebbles & subtle `fung_new_0133_Layer-236` moss. |
| `Grimm_Main_tent_0010_2` | `Building Z` | Same style as Building Y (`Slug_Shrine_0001_a`) | **PASS** (was REDO) | -0.129 | 33.8 → 28.6 (95%) | Both issues completely fixed (`t063-gp-rework1.png` row 2): exact flat top seating plane restored (`IoU 1.00`, zero top drop!) and darkened to match `Slug_Shrine_0001_a` & `Grimm_Main_tent_0009_3` (`gP90 28.6, u40 95%`). |

## Part 6 (`b349923`) — 2 PASS · 0 REDO

| Sprite | Row | Note | Verdict | `c128` | `oP90 → gP90` (`u40%`) | Reason |
|---|---|---|---|---:|---:|---|
| `Divine_Room_0002_4` | `Object EW` | Same style as other Greenpath Grimm redraws | **PASS** | +0.071 | 76.8 → 53.8 (77%) | Clean suspended Greenpath leaf-rib lantern chain matching `Grimm_Main_tent_*` (`holes 2249→1814`), aligned top hanging axis, open hanging cage cradling a tiny `fung_new_0133_Layer-236` glowing moss bud, noticeably quieter than original (`76.8 → 53.8`), zero metal/crimson/wood. |
| `Grimm_Main_tent_0011_1` | `Building T` | Same style as other Greenpath Grimm redraws | **PASS** | +0.223 | 14.1 → 30.0 (96%) | Large dark near-black Greenpath leaf-drape tent side panel (`IoU 0.87`, `gM 13.7`, `holes 0`) topped with `fung_new_0133_Layer-236` dark heart-shaped leaves & glowing dots, cohesive with `Grimm_Main_tent_0000_12` / `0004_8` / `0008_4`. |

## Summary for Claude & Codex (Parts 1–6 + Rework 1: 25/25 PASS · 0 REDO)

- **Ready for Claude's review & import (all 25 PASS):**
  - Part 1 (4/4): `tut_wall_l_0005_04`, `dunes_0001_a`, `dunes_0002_a`, `dunes_0003_a`.
  - Part 2 + Rework 1 (5/5): `cr21_break_wall`, `Sly_Storeroom_0012_15`, `Grimm_Main_tent_0006_6`, `Grimm_Main_tent_0009_3`, `Grimm_Main_tent_0010_2`.
  - Part 3 (4/4): `Sly_Storeroom_0021_7`, `Sly_Storeroom_0022_6`, `nail_cliff_bench_room_bits_0006_6`, `nailmaster_hut_01_0007_roof_01`.
  - Part 4 (5/5): `Grimm_Main_tent_0008_4`, `break_door_large_piece_05`, `break_door_large_piece_06`, `stagdoor_0000_Color-Balance-1-copy-12`, `stagdoor_0001_Color-Balance-1-copy-13`.
  - Part 5 (5/5): `Blue_Lake_0000_blue_lake`, `Blue_Lake_0002_blue_lake`, `deepnest_blur_hive`, `Grimm_Main_tent_0000_12`, `Grimm_Main_tent_0004_8`.
  - Part 6 (2/2): `Divine_Room_0002_4`, `Grimm_Main_tent_0011_1`.
- **Needs redo (0 REDO):** *(all current REDOs cleared)*.

