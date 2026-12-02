# T-053 · Strict Batch C Fog Canyon redraw review (Parts 1–3: #81–110)

**Parts 1–3 (`#81–#110`, Codex `0edcd45`, `34d1e62`, `5a3d654`): 20 PASS · 10 REDO.** Part 4 (`#111–#120`) and fixes are not yet posted; `T-053` stays in progress until all 40 Batch C sprites are reviewed.

Reviewed 2026-12-02 03:14–03:41 MST by Antigravity. Every sprite in `editor/assets/generated-v2/FogCanyon/` (`#81–#110`) was inspected at 1:1 and 1.3×–4× zoomed magnification on a dark backdrop (`RGB 12,14,24`) directly beside its original Crossroads sprite, 5 real in-game Fog Canyon sprites (`FC_set__0013_ee`, `FC_set__0014_3`, `FC_set__0017_fog_canyon_wall_01`, `fungd_rock_06_0004_a`, `fung_acid_BG_04_0002_a` from `editor/snap/refs/FogCanyon-scenery.png`), `editor/snap/refs/FogCanyon-enemies.png`, and pixel alpha-diff overlays.

- Comparison sheets: `editor/snap/review-sheets/t053-fc-batchC-1.png`, `t053-fc-batchC-1-zoom.png`, `t053-fc-batchC-2.png`, `t053-fc-batchC-3.png`, `t053-fc-batchC-23-zoom.png`.
- Locked check: none of `#81–#110` has a locked Fog Canyon cell in `style-map.json`; nothing skipped.
- Dimensions & local overlap luma correlation (`c128`, alpha ≥ 128): all 30 match exact source canvas dimensions and score `c128 <= +0.397` (all well under the 0.60 gate).

## Part 1 (`#81–#90`, `0edcd45`) — 5 PASS · 5 REDO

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

## Part 2 (`#91–#100`, `34d1e62`) — 7 PASS · 3 REDO

| # | Sprite | Verdict | `c128` | `oP90 → gP90` | Reason |
|---:|---|---|---:|---:|---|
| 91 | `grimm_pole_standard` | **REDO** | +0.000 | 36.6 → 92.1 | Shaft collapses to a **9–11 px wire** (`y=150/300/450: 28→11 / 28→10 / 28→9 px`, `IoU 0.52`), barely a third of the original 28 px tent support column. Keep the dark Fog Canyon ink style (`FC_set__0013_ee` / `fungd_vine_01_0001_a`) and widen the vertical column shaft to `~24–30 px` under a broad top canopy collar. |
| 92 | `big_arch_full` | **PASS** | +0.189 | 21.0 → 40.8 | Exact top bearing (`x=26..732`), exact open semicircular arch span (`y330 gap 47..711`, `IoU 1.00`), bold black ink outlines and quiet near-black rounded slate with small `FC_set__0013_ee` pearls; matches `#89 big_arch_half`. |
| 93 | `pole_02_base` | **REDO** | -0.139 | 17.9 → 36.7 | Shaft collapses to a **6 px hairline wire** (`y=240/280/320: 17→6 / 17→6 / 17→6 px`, `IoU 0.42`), far too thin to match the original 17 px base stave or `#40 pole_02`. Keep the `y=212..344` canvas offset and restore a solid `~15–18 px` dark slate shaft. |
| 94 | `town_layered_0009_28` | **PASS** | +0.247 | 24.8 → 47.4 | Compact smooth dark slate stone mound with small restrained `FC_set__0013_ee` pearl cluster on one shoulder and exact planted footing (`IoU 0.93`). |
| 95 | `grub_homes_0006_Color-Balance-1-copy-11` | **PASS** | +0.397 | 23.0 → 96.8 | Two cleanly separated dark Fog Canyon rounded pebble-stone & pearl dome shelters (`FC_set__0013_ee`, `Jelly Egg Empty` rim), opaque dark entrance on left and shadowed unlit dome on right, crisp bold black ink (`gM 33.1`). |
| 96 | `grub_homes_0011_Color-Balance-1-copy-21` | **PASS** | +0.021 | 17.2 → 91.1 | Two cleanly separated dark shelters aligned to the far ends of the wide transparent canvas, wide empty center intact, both openings opaque dark, consistent with `#95`. |
| 97 | `highway_FG_0007_Layer-78` | **PASS** | +0.017 | 16.2 → 37.0 | Sturdy dark foreground slate post (`gM 19.2`, `gP90 37.0`), compact dark mineral crown with a single tiny dim pearl, flat squared base (`FC_set__0013_ee`). |
| 98 | `main_tent_short_pole` | **PASS** | +0.123 | 0.0 → 22.0 | Exact dark opaque silhouette (`IoU 1.00`, `gM 14.3`, `gP90 22.0`), layered dark bell panels with tiny collar pearl (`FC_set__0017_fog_canyon_wall_01`). |
| 99 | `Grimm_lantern_0001_1` | **PASS** | +0.142 | 45.7 → 67.6 | Sturdy `41–48 px` dark inked shaft, dim smoky sac lantern (`Jelly Egg Empty`) tucked inside the top stone hook at the right elevation, grounded dark pearl-studded foot (`gM 31.2`). |
| 100 | `pole_08` | **REDO** | +0.142 | 56.5 → **139.4** | Giant bright lavender moon orb fills the widened crown (`y120: 56→132 px`, `gP90 139.4`, 9.8% of pixels over luma 140 — same large glowing bulb issue flagged in `T-047`), over a narrowed `10 px` mid-shaft. Replace with a much smaller, dimmer pearl accent (`p90L <= ~70`) inside a more compact dark open cage (`~75–95 px` wide) and slightly sturdier shaft. |

## Part 3 (`#101–#110`, `5a3d654`) — 8 PASS · 2 REDO

| # | Sprite | Verdict | `c128` | `oP90 → gP90` | Reason |
|---:|---|---|---:|---:|---|
| 101 | `grub_homes_0010_Color-Balance-1-copy-19` | **PASS** | -0.110 | 15.8 → 42.5 | Exact single grounded left foot (`bot12_x=2..95`), exact roof angle and short midair branch tie, wide clear bay, dark smooth reeds (`fungd_vine_01_0001_a`) with tiny `FC_set__0013_ee` stone-pearl clasps. |
| 102 | `grub_homes_0003_Color-Balance-1-copy-23` | **REDO** | +0.041 | 9.1 → 43.7 | **Support leg placement defect**: original `grub_homes_0003` puts BOTH support struts on the left A-frame (`y=380: x=22..157`, `y=440: x=7..169`, `0 px` right of `x=220`), leaving the right side under the cantilevered sac open. The redraw drops the inner left strut and adds a brand-new leg to the far bottom-right (`y=440: x=26..374`, `38 px` right of `x=220`), changing the silhouette into a symmetric standing 2-legged tripod (`IoU 0.62`). Keep the dark nacre sac (`Jelly Egg Empty`) and restore both support struts to the original left-side footprint (`x=7..170`). |
| 103 | `pole_07` | **PASS** | +0.210 | 42.8 → 63.0 | Crisp dark upright legs, wide open arched crest with bold ink and small glossy `FC_set__0013_ee` pearls, aligned standing feet. |
| 104 | `pillar_cell` | **REDO** | +0.136 | 49.0 → 41.7 | Close-up inspection (`t053-fc-batchC-23-zoom.png`) shows fuzzy, painterly jagged rock texture with rough brushed/un-inked cap edges and craggy fractured facets instead of Hollow Knight's bold black hand-drawn outlines and smooth rounded Fog Canyon pebble-stone (`FC_set__0013_ee`, `FC_set__0017_fog_canyon_wall_01`, `fungd_rock_06_0004_a`). Keep exact `106 px` top/bottom bearing widths (`y4/y168: x=6..111`) and redraw with clean bold ink outlines and smooth rounded dark stones + tiny pearls. |
| 105 | `town_bench` | **PASS** | +0.041 | 91.8 → 81.2 | Level dark slate sit-line at exact source height (`y=52..56`, full span `175–183 px`), sturdy rounded legs, open gaps through backrest and under seat, bold dark ink and `FC_set__0013_ee` pearls (quieter than original `91.8`). |
| 106 | `Mines_Layered_0035_a` | **PASS** | +0.224 | 12.2 → 32.3 | Proper dark distant rock silhouette (`gP90 32.3`, `gM 19.3`), smooth rounded dark stones (`fung_acid_BG_04_0002_a` / `FC_set__0013_ee`) with deeply muted nodules tucked into the cleft. |
| 107 | `station_BG_tunnel` | **PASS** | -0.072 | 6.7 → 52.8 | Exact tall doorway cutout down to floor line (`y=700/900/1010` exact, `IoU 1.00`), solid near-black upper backing, smooth inked Fog Canyon stone arch facade (`FC_set__0017_fog_canyon_wall_01` / `FC_set__0013_ee`) with quiet pearls (`gM 23.4`). |
| 108 | `wd_pole_04` | **PASS** | +0.052 | 98.1 → 110.0 | Clean spent jellyfish bell (`Jellyfish` Ooma reference in `FogCanyon-enemies.png`) with pale trailing ribbons and dark shaft — zero faces or eye sockets, matches original foreground value (`oP90 98.1`). |
| 109 | `ancient_wall_pieces_0008_Color-Balance-1-copy-15` | **PASS** | +0.168 | 18.8 → 42.7 | Smooth rounded overlapping dark Fog Canyon stones (`FC_set__0017_fog_canyon_wall_01`) matching the exact curve (`IoU 0.80`) and both end bearings with subtle restrained pearls. |
| 110 | `wd_pole_03` | **PASS** | +0.177 | 93.7 → 103.8 | Clean slender crooked dark reed (`fungd_vine_01_0001_a`) carrying two tiny hanging translucent egg sacs (`Jelly Egg Empty`) at the source position and grounded pearl foot, zero faces. |

## Summary for Codex & Claude (Parts 1–3)

- **Ready to import (20 PASS):**
  - Part 1 (5): `#81 central_elev_strut`, `#85 stag_depot_0019_a`, `#86 rocks_right_left2_BG_01`, `#87 bg_highway_bridge_0003_2`, `#89 big_arch_half`.
  - Part 2 (7): `#92 big_arch_full`, `#94 town_layered_0009_28`, `#95 grub_homes_0006_Color-Balance-1-copy-11`, `#96 grub_homes_0011_Color-Balance-1-copy-21`, `#97 highway_FG_0007_Layer-78`, `#98 main_tent_short_pole`, `#99 Grimm_lantern_0001_1`.
  - Part 3 (8): `#101 grub_homes_0010_Color-Balance-1-copy-19`, `#103 pole_07`, `#105 town_bench`, `#106 Mines_Layered_0035_a`, `#107 station_BG_tunnel`, `#108 wd_pole_04`, `#109 ancient_wall_pieces_0008_Color-Balance-1-copy-15`, `#110 wd_pole_03`.
- **Needs redo (10 REDO):**
  - Part 1 (5): `#82 statue_01`, `#83 ruin_layered_0031_Layer-56`, `#84 Grimm_lantern_0002_2`, `#88 right_hill`, `#90 tramway_0023_Color-Balance-1-copy-9`.
  - Part 2 (3): `#91 grimm_pole_standard`, `#93 pole_02_base`, `#100 pole_08`.
  - Part 3 (2): `#102 grub_homes_0003_Color-Balance-1-copy-23`, `#104 pillar_cell`.
