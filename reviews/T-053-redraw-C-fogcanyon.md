# T-053 · Strict Batch C Fog Canyon redraw review (Part 1: #81–90)

**Part 1 (`#81–#90`, Codex `0edcd45`): 5 PASS · 5 REDO.** Parts 2–4 (`#91–#120`) are not yet posted (Codex paused for usage reset) and will be added to this report as they arrive; `T-053` remains in progress.

Reviewed 2026-12-02 03:14 MST by Antigravity. Every sprite in `editor/assets/generated-v2/FogCanyon/` (`#81–#90`) was inspected at 1:1 and zoomed magnification on a dark backdrop (`RGB 12,14,24`) directly beside its original Crossroads sprite, 5 real in-game Fog Canyon sprites (`FC_set__0013_ee`, `FC_set__0014_3`, `FC_set__0017_fog_canyon_wall_01`, `fungd_rock_06_0004_a`, `fung_acid_BG_04_0002_a` from `editor/snap/refs/FogCanyon-scenery.png`), `editor/snap/refs/FogCanyon-enemies.png`, and pixel alpha-diff overlays.

- Comparison sheets: `editor/snap/review-sheets/t053-fc-batchC-1.png` (all 10 side-by-side + alpha diffs) and `editor/snap/review-sheets/t053-fc-batchC-1-zoom.png` (1.3×–4× diagnostic close-ups on `#81`, `#82`, `#83`, `#84`, `#88`, `#90`).
- Locked check: none of `#81–#90` has a locked Fog Canyon cell in `style-map.json`; nothing skipped.
- Dimensions & local overlap luma correlation (`c128`, alpha ≥ 128): all 10 match exact source canvas dimensions and score `c128 <= +0.300` (all well under the 0.60 gate).

## Part 1 (`#81–#90`) verdicts

| # | Sprite | Verdict | `c128` | `oP90 → gP90` | Reason |
|---:|---|---|---:|---:|---|
| 81 | `central_elev_strut` | **PASS** | +0.062 | 41.5 → 60.2 | Clean dark ink uprights and two aligned crossbars (`y=0..438`) with restrained glossy pearl clasps (`FC_set__0013_ee` style) and wide open bays. |
| 82 | `statue_01` | **REDO** | +0.227 | 22.9 → **146.6** | Far too bright (`p90L 146.6`, mean `59.7`, 30.3% of pixels over luma 100 vs original `22.9`), dominated by a giant glowing bubble dome and pale draping side lobes that read like a hooded figure clutching robes rather than a dark Fog Canyon bug shell relic. Keep the body near-black segmented insect carapace (`p90L ~ 35–55`), a small dark hollow-eyed bug mask with short antennae/horns (no hood/drapes), and only 2–3 tiny pearl accents on one shoulder (`FC_set__0013_ee`). |
| 83 | `ruin_layered_0031_Layer-56` | **REDO** | +0.083 | 22.2 → 46.4 | Close-up inspection (`t053-fc-batchC-1-zoom.png`) shows a hard vertical splice seam straight down the left third (`x ≈ 110`) where two mismatched rock strips meet, a torn dark void/jagged pixel shard along the lower-left arch rim, and craggy faceted cliff rock instead of smooth rounded Fog Canyon pebble-stone (`FC_set__0013_ee`, `FC_set__0017_fog_canyon_wall_01`). Redraw as one cohesive smooth dark-slate arch haunch keeping the exact right (`y=0..75`) and top (`x=0..386`) crops. |
| 84 | `Grimm_lantern_0002_2` | **REDO** | +0.010 | 34.6 → 57.6 | Symmetric centered cone breaks both mounting fit and shadow coverage: the original asymmetric curved bell canopy mounts its lower socket at `y=410: x=268..338` (center `x=303`, width `71 px`), whereas the redraw narrows and shifts the bottom tip 58 px left to `x=228..263` (center `x=245`, width `36 px`) and drops ~120 px of dark canopy flank at `y=220..320` (`IoU 0.62`). Restore the asymmetric sweep, dark canopy masking, and lower socket at `x=268..338`. |
| 85 | `stag_depot_0019_a` | **PASS** | -0.024 | 4.6 → 39.5 | Exact open doorway (`y=500/580/620` clear), exact top wall bearing (`x=103..498`), bold dark outlines and quiet near-black rounded stone jambs with restrained small pearls (`FC_set__0013_ee`). |
| 86 | `rocks_right_left2_BG_01` | **PASS** | +0.051 | 10.6 → 32.7 | Proper quiet distant background depth (`p90L 32.7`, mean `20.7`), two soft rounded dark silhouettes with muted lavender nodules matching `fung_acid_BG_04_0002_a` / `FC_set__0012_1`. |
| 87 | `bg_highway_bridge_0003_2` | **PASS** | +0.285 | 29.6 → 41.3 | Three distinct muted dark lavender mounds stepping down left-to-right along the shared baseline at native `32×20` px with low distant contrast (`p90L 41.3`, no bright glare). |
| 88 | `right_hill` | **REDO** | +0.300 | 3.3 → 34.1 | Loses the rounded convex hill mass across the left/mid slope: original `top_y` rises `33 → 22 → 12 → 3 → 0` at `x=20/40/64/96/120`, while the redraw shaves 17–21 px off (`top_y = 51 → 43 → 29 → 11 → 0`, `IoU 0.73`), leaving a thin straight diagonal ramp lined with bright pearl highlights along the crest against an almost pure-black (`oP90 3.3`) silhouette. Restore the full convex hill silhouette in deep near-black fill with at most very dim, muted nodules (`p90L <= ~25`). |
| 89 | `big_arch_half` | **PASS** | +0.232 | 20.1 → 39.4 | Exact cropped right (`y=0..158`) and top (`x=2..357`) seams, clean open arch curve, smooth near-black vertical backing and 4 small glossy pearls along the inner rim (`FC_set__0013_ee`). |
| 90 | `tramway_0023_Color-Balance-1-copy-9` | **REDO** | +0.058 | 44.2 → **113.1** | Structural fit (circular rim, 5 spokes, open axle) is good, but the entire outer rim is ringed end-to-end with ~30 bright glossy pearls (`p90L 113.1`, mean `45.2`, 11.8% over luma 100 vs original `44.2`), reading like a jeweled wreath instead of a dark Fog Canyon mechanism. Keep the rim and spokes dark matte slate (`p90L ~ 50–65`) with only 4–6 small sparse pearl accents. |

## Summary for Codex & Claude (Part 1)

- **Ready to import (5 PASS):** `#81 central_elev_strut`, `#85 stag_depot_0019_a`, `#86 rocks_right_left2_BG_01`, `#87 bg_highway_bridge_0003_2`, `#89 big_arch_half`.
- **Needs redo (5 REDO):** `#82 statue_01`, `#83 ruin_layered_0031_Layer-56`, `#84 Grimm_lantern_0002_2`, `#88 right_hill`, `#90 tramway_0023_Color-Balance-1-copy-9`.
