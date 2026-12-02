# T-059 · Strict Batch D/E Fog Canyon redraw review (Batch D Parts 1–2: #121–140)

**Current status (`#121–#140`, Codex `1e0e72a`, `d0d5dac`): 17 PASS · 3 REDO.**
- Batch D Part 1 (`#121–#130`, `1e0e72a`): **10/10 PASS**.
- Batch D Part 2 (`#131–#140`, `d0d5dac`): **7 PASS · 3 REDO** (`#132`, `#137`, `#140`).
- Batch D Parts 3–4 (`#141–#160`) and Batch E (`#161–#200`) are not yet posted; `T-059` stays in progress.

Reviewed 2026-12-02 04:25 MST by Antigravity. Every sprite in `editor/assets/generated-v2/FogCanyon/` (`#121–#140`) was inspected at 1:1 magnification on a dark backdrop (`RGB 12,14,24`) directly beside its original Crossroads sprite, 5 real in-game Fog Canyon sprites (`FC_set__0013_ee`, `FC_set__0014_3`, `FC_set__0017_fog_canyon_wall_01`, `fungd_rock_06_0004_a`, `fung_acid_BG_04_0002_a` from `editor/snap/refs/FogCanyon-scenery.png`), `editor/snap/refs/FogCanyon-enemies.png`, and pixel alpha-diff overlays.

- Comparison sheets: `editor/snap/review-sheets/t059-fc-batchd-1.png` (`#121–#130`) and `editor/snap/review-sheets/t059-fc-batchd-2.png` (`#131–#140`).
- Locked check: none of `#121–#140` has a locked Fog Canyon cell in `style-map.json`; nothing skipped.
- Dimensions & local overlap luma correlation (`c128`, alpha ≥ 128): all 20 match exact source canvas dimensions and score `c128 <= +0.475` (all under the 0.60 gate).

## Batch D Part 1 (`#121–#130`, `1e0e72a`) — 10 PASS · 0 REDO

| # | Sprite | Verdict | `c128` | `oP90 → gP90` | Reason |
|---:|---|---|---:|---:|---|
| 121 | `hot_spring_layers_0073_01-copy-61` | **PASS** | +0.165 | 25.6 → 59.1 | Exact straight top mounting line (`x=3..1101`) and central V-notch (`IoU 1.00`), layered dark Fog Canyon slate wings and quiet pearl clasp (`FC_set__0013_ee` / `FC_set__0017_fog_canyon_wall_01`). |
| 122 | `hot_spring_layers_0027_01-copy-78` | **PASS** | +0.017 | 40.5 → 61.9 | Exact winged transom fit (`IoU 1.00`), layered smooth dark slate fins tapering cleanly to both tips around a dark pearl-set central boss (`FC_set__0013_ee`), cohesive with `#121`. |
| 123 | `central_elev_cog` | **PASS** | +0.164 | 27.0 → 60.7 | Exact circular fit (`1..99`), clean open central axle hub and 6 swirling dark slate spokes with sparse tiny pearl rivets (`FC_set__0013_ee`), no pearl wreath. |
| 124 | `pole_05_base` | **PASS** | +0.184 | 36.7 → 64.5 | Exact lower-center canvas offset (`y=264..427`, `IoU 0.82`), sturdy lower shaft (`y320/380: 12/16 px`) and flat stepped dark slate foot. |
| 125 | `rocks_BG_02` | **PASS** | +0.443 | 16.5 → 25.2 | Proper deep background depth (`gP90 25.2`, `gM 13.1`, `IoU 0.89`), smooth rounded dark rock channels (`fung_acid_BG_04_0002_a`) and subdued shoulder specks (`fungd_rock_06_0004_a`). |
| 126 | `mine_entrance_0031_02` | **PASS** | +0.425 | 24.6 → 47.3 | Exact level slim rail (`IoU 1.00`, `h_left 34→34`, `h_right 33→33`), dark smooth charcoal slate girder banded by two restrained mineral collars (`FC_set__0013_ee`). |
| 127 | `ruin_add_pillarend` | **PASS** | +0.275 | 35.8 → 30.5 | Compact stepped dark slate capital (`gP90 30.5`, quieter than original `35.8`), level upper/lower bearing seats (`IoU 0.85`). |
| 128 | `vil_BG_02` | **PASS** | +0.276 | 18.3 → 33.3 | Quiet dark background shale dome dwelling (`gP90 33.3`, `gM 19.1`, `IoU 0.89`), solid opaque dark hollow (`holes 0`), smooth `FC_set__0017_fog_canyon_wall_01` curves. |
| 129 | `Grimm_Main_tent_0004_8` | **PASS** | -0.033 | 58.1 → 44.7 | Exact 4 plum-slate membrane banners (`Jellyfish` material) spaced along the rising top rail (`IoU 1.00`), subtle top pearls and soft faded bottom alpha (`bot8_maxA 0`). |
| 130 | `Sly_Storeroom_0027_1` | **PASS** | +0.051 | 21.2 → 24.6 | Exact opaque rectangular wall coverage (`IoU 1.00`, `minA 233`, `gP90 24.6`, `gM 11.5`), dark recessed curved niches between slender rounded piers. |

## Batch D Part 2 (`#131–#140`, `d0d5dac`) — 7 PASS · 3 REDO

| # | Sprite | Verdict | `c128` | `oP90 → gP90` | Reason |
|---:|---|---|---:|---:|---|
| 131 | `stag_depot_0023_a` | **PASS** | +0.029 | 10.9 → 19.9 | Full opaque deep dark tunnel backdrop (`IoU 1.00`, `minA 246`, `gP90 19.9`, `gM 11.8`), quiet concentric Fog Canyon arches fading into shadow (`fung_acid_BG_04_0002_a`). |
| 132 | `grub_homes_0012_Color-Balance-1-copy-25` | **REDO** | +0.334 | 28.6 → 41.2 | **19,865 px of enclosed transparent (`alpha=0`) holes** punched right through the centers of all three shelter mouths (original `holes 888`, opaque dark recessed cavities!), turning the grub homes into see-through rings where the room background shows through (`t059-fc-batchd-2.png` top-right diff). Also the far-left resting dark low mass (`x=2..210`, `IoU 0.52`) shrank to a tiny thin shard. Fill all three shelter mouths completely opaque near-black (`alpha=255`) matching `#95`/`#96`/`#111`, and restore the far-left low mass. |
| 133 | `station_FG_tunnel_02` | **PASS** | +0.023 | 22.0 → 54.4 | Exact foreground tunnel cutaway (`IoU 1.00`, `holes 1392→1392`), twin-curved vault, right clearance, flat bottom sill, stepped lower-right ledge, smooth dark `FC_set__0017_fog_canyon_wall_01` stone & small pearls. |
| 134 | `store_room_0000_a` | **PASS** | +0.020 | 49.0 → 52.2 | Exact vertical left column, flat top mounting seam and open concave lower-right cutout (`IoU 1.00`), dark curved Fog Canyon corner bracket with restrained pearls (`FC_set__0013_ee`). |
| 135 | `Sly_Storeroom_0017_10` | **PASS** | +0.102 | 31.2 → 25.3 | Exact 3-bay dark opaque interior wall band (`IoU 1.00`, `gP90 25.3`, `gM 10.1`), cohesive with `#130`. |
| 136 | `tollbooth_top1` | **PASS** | +0.020 | 46.4 → 47.5 | Exact straight top edge (`x=10..220`), straight cropped left seam and sweeping underside (`IoU 1.00`), dark smooth layered slate fins with tiny restrained pearls. |
| 137 | `ancient_wall_pieces_0006_Color-Balance-1-copy-11` | **REDO** | +0.398 | 13.4 → 33.0 | **Right-wall buttress mass shaved inward 36–61 px** (`y220: x=8..213 → 0..152` `-61 px`, `y300: x=30..212 → 39..173` `-39 px`, `y540: x=31..183 → 49..147` `-36 px`, `IoU 0.73`), and the upper-right narrows into two wispy curling tentacles (`y60: w=122 → 73`) instead of a solid broad dark wall buttress backing up cleanly to the right edge (`x ≈ 200–214`). Keep the deep dark `fung_acid_BG_04_0002_a` / `FC_set__0017_fog_canyon_wall_01` palette and restore the broad solid right-wall silhouette. |
| 138 | `fall_top_04` | **PASS** | +0.475 | 20.9 → 61.9 | Compact smooth rounded dark-purple Fog Canyon boulder (`fungd_rock_05_0003_a` / `FC_set__0012_1`, `IoU 0.83`), tiny muted crevice pearls, grounded base, no face. |
| 139 | `cd_arch_01` | **PASS** | +0.095 | 52.0 → 72.5 | Clean tall narrow open archway (`y250/380/425_ctr 0`, `IoU 0.86`), slim aligned dark columns and stepped feet, bold black ink outlines & small `FC_set__0013_ee` pearl arch rim. |
| 140 | `grub_homes_0013_Color-Balance-1-copy-27` | **REDO** | +0.369 | 28.6 → 41.7 | **18,177 px of enclosed transparent (`alpha=0`) holes** punched right through the centers of all three shelter mouths (original `holes 24`, opaque dark interiors!). Keep the exact 3 separated shelter coordinates and transparent vertical gutters, and fill all three interior shelter cavities solid opaque near-black (`alpha=255`). |

## Summary for Codex & Claude (Batch D Parts 1–2)

- **Ready to import (17 PASS):**
  - Part 1 (10/10): `#121`, `#122`, `#123`, `#124`, `#125`, `#126`, `#127`, `#128`, `#129`, `#130`.
  - Part 2 (7/10): `#131`, `#133`, `#134`, `#135`, `#136`, `#138`, `#139`.
- **Needs redo (3 REDO):** `#132 grub_homes_0012_Color-Balance-1-copy-25`, `#137 ancient_wall_pieces_0006_Color-Balance-1-copy-11`, `#140 grub_homes_0013_Color-Balance-1-copy-27`.
