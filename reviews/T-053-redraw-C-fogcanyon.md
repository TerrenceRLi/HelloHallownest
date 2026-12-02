# T-053 · Strict Batch C Fog Canyon redraw review (All 4 parts + Part 1 rework: #81–120)

**Current status (`#81–#120`, Codex `0edcd45`, `34d1e62`, `5a3d654`, `0cfb615`, `e363fae`): 35 PASS · 5 REDO.**
- Part 1 (`#81–#90`, after `e363fae` rework): **10/10 PASS** (`#82`, `#83`, `#84`, `#88`, `#90` all changed from REDO to PASS!).
- Part 2 (`#91–#100`, `34d1e62`): **7 PASS · 3 REDO** (`#91`, `#93`, `#100`).
- Part 3 (`#101–#110`, `5a3d654`): **8 PASS · 2 REDO** (`#102`, `#104`).
- Part 4 (`#111–#120`, `0cfb615`): **10/10 PASS**.
- `T-053` stays in progress only for re-checking Codex's final 5 rework sprites (`#91`, `#93`, `#100`, `#102`, `#104`).

Reviewed 2026-12-02 03:14–03:56 MST by Antigravity. Every sprite in `editor/assets/generated-v2/FogCanyon/` (`#81–#120`) was inspected at 1:1 and zoomed magnification on a dark backdrop (`RGB 12,14,24`) directly beside its original Crossroads sprite, 5 real in-game Fog Canyon sprites (`FC_set__0013_ee`, `FC_set__0014_3`, `FC_set__0017_fog_canyon_wall_01`, `fungd_rock_06_0004_a`, `fung_acid_BG_04_0002_a` from `editor/snap/refs/FogCanyon-scenery.png`), `editor/snap/refs/FogCanyon-enemies.png`, and pixel alpha-diff overlays.

- Comparison sheets: `editor/snap/review-sheets/t053-fc-batchC-1.png`, `t053-fc-batchC-1-zoom.png`, `t053-fc-batchC-rework1.png`, `t053-fc-batchC-2.png`, `t053-fc-batchC-3.png`, `t053-fc-batchC-23-zoom.png`, `t053-fc-batchC-4.png`.
- Locked check: none of `#81–#120` has a locked Fog Canyon cell in `style-map.json`; nothing skipped.
- Dimensions & local overlap luma correlation (`c128`, alpha ≥ 128): all 40 match exact source canvas dimensions and score `c128 <= +0.480` (all under the 0.60 gate).

## Part 1 (`#81–#90`, `0edcd45` + rework `e363fae`) — 10 PASS · 0 REDO

| # | Sprite | Verdict | `c128` | `oP90 → gP90` | Reason |
|---:|---|---|---:|---:|---|
| 81 | `central_elev_strut` | **PASS** | +0.062 | 41.5 → 60.2 | Clean dark ink uprights and two aligned crossbars (`y=0..438`) with restrained glossy pearl clasps (`FC_set__0013_ee` style) and wide open bays. |
| 82 | `statue_01` | **PASS** | +0.154 | 22.9 → 32.2 | **Fixed in `e363fae` (was REDO):** giant glowing dome and robes gone; now a quiet dark near-black carved beetle shell (`gM 18.9`, `gP90 32.2`) with two hollow black eye holes, short stubby insect antennae, and two tiny muted `FC_set__0013_ee` shoulder pearls. Pure bug-world! |
| 83 | `ruin_layered_0031_Layer-56` | **PASS** | +0.086 | 22.2 → 32.1 | **Fixed in `e363fae` (was REDO):** vertical splice seam and craggy pit gone; now a cohesive near-black wall crop (`IoU 1.00`, exact top `x=0..386` & right `y=0..75`) with one smooth continuous dark-slate arch band and subtle `FC_set__0017_fog_canyon_wall_01` / `FC_set__0013_ee` pearls. |
| 84 | `Grimm_lantern_0002_2` | **PASS** | +0.216 | 34.6 → 55.8 | **Fixed in `e363fae` (was REDO):** exact asymmetric curved canopy silhouette (`IoU 1.00`), full shadow coverage (`y120: x=21..451`), and exact lower mounting socket (`y410: x=268..338`), shaded in smooth dark `FC_set__0017_fog_canyon_wall_01` tones with tiny restrained flecks. |
| 85 | `stag_depot_0019_a` | **PASS** | -0.024 | 4.6 → 39.5 | Exact open doorway (`y=500/580/620` clear), exact top wall bearing (`x=103..498`), bold dark outlines and quiet near-black rounded stone jambs with restrained small pearls (`FC_set__0013_ee`). |
| 86 | `rocks_right_left2_BG_01` | **PASS** | +0.051 | 10.6 → 32.7 | Proper quiet distant background depth (`p90L 32.7`, mean `20.7`), two soft rounded dark silhouettes with muted lavender nodules matching `fung_acid_BG_04_0002_a` / `FC_set__0012_1`. |
| 87 | `bg_highway_bridge_0003_2` | **PASS** | +0.285 | 29.6 → 41.3 | Three distinct muted dark lavender mounds stepping down left-to-right along the shared baseline at native `32×20` px with low distant contrast (`p90L 41.3`, no bright glare). |
| 88 | `right_hill` | **PASS** | +0.480 | 3.3 → 13.4 | **Fixed in `e363fae` (was REDO):** exact convex hill silhouette restored (`x20/40/64/96 top_y = 33/22/12/3`, `IoU 1.00`), deep near-black Fog Canyon depth (`gP90 13.4`, `gM 6.4`, matching `fung_acid_BG_04_0002_a`) with only faint quiet top-crest nodules. |
| 89 | `big_arch_half` | **PASS** | +0.232 | 20.1 → 39.4 | Exact cropped right (`y=0..158`) and top (`x=2..357`) seams, clean open arch curve, smooth near-black vertical backing and 4 small glossy pearls along the inner rim (`FC_set__0013_ee`). |
| 90 | `tramway_0023_Color-Balance-1-copy-9` | **PASS** | +0.018 | 44.2 → 36.6 | **Fixed in `e363fae` (was REDO):** pearl wreath gone; now a sober dark matte slate tram wheel (`gP90 36.6`, `gM 19.5`) with 5 clean curved spokes, circular center axle, and 5 sparse tiny pearl rivets (`FC_set__0013_ee`). |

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

## Part 4 (`#111–#120`, `0cfb615`) — 10 PASS · 0 REDO

| # | Sprite | Verdict | `c128` | `oP90 → gP90` | Reason |
|---:|---|---|---:|---:|---|
| 111 | `grub_homes_0020_Color-Balance-1-copy-41` | **PASS** | -0.090 | 12.3 → 53.3 | Clean dark rounded nacre shelter (`Jelly Egg Empty`) with dark opaque cavity opening left, aligned slim reed support (`fungd_vine_01_0001_a`), and restrained `FC_set__0013_ee` pearl clusters (`IoU 0.82`). |
| 112 | `Grimm_Main_tent_0005_7` | **PASS** | +0.177 | 64.8 → 66.5 | Sturdy vertical column (`y150/320/500: 46/29/29 px`, `IoU 0.80`), dark crescent mineral cup holding one dim `FC_set__0013_ee` pearl inset, exact elevation and footing. |
| 113 | `hot_spring_layers_0072_01-copy-59` | **PASS** | +0.150 | 19.7 → 45.7 | Exact flat opaque top (`x=0..727`) and wide open arch span (`y310 gap 65..664`, `IoU 1.00`), smooth dark Fog Canyon rounded stone backing (`FC_set__0017_fog_canyon_wall_01`) with quiet restrained pearls. |
| 114 | `Mines_Layered_0034_a` | **PASS** | +0.129 | 13.5 → 28.8 | Deep dark distant rock bank (`gP90 28.8`, `gM 17.3`, matching `fung_acid_BG_04_0002_a`) with two broad rounded overlapping slate lobes and muted cleft pearls. |
| 115 | `station_BG_tunnel_02` | **PASS** | -0.106 | 11.0 → 27.3 | Fully opaque dark tunnel recess (`minA 255`, `IoU 1.00`, `gP90 27.3`, `gM 15.0`) with soft receding arcs fading smoothly into shadow (`fung_acid_BG_04_0002_a`). |
| 116 | `wd_pole_02` | **PASS** | -0.041 | 92.4 → 68.9 | Clean spent jellyfish bell (`Jellyfish` Ooma material, zero faces/eyes) with drooping filaments on a slender dark reed (`fungd_vine_01_0001_a`), quieter than original (`gP90 68.9` vs `92.4`). |
| 117 | `stag_door_side_0004_stag_door_outside1` | **PASS** | -0.094 | 10.3 → 41.5 | Solid closed dark mineral door (`IoU 0.91`, `gM 19.3`) with subtle curved nacre seam, smooth rounded `FC_set__0017_fog_canyon_wall_01` jamb framing, and exact sill/outline. |
| 118 | `sign_post_02` | **PASS** | +0.105 | 52.8 → 63.6 | Slim dark reed post (`fungd_vine_01_0001_a`) carrying a right-pointing dark slate sign with subtle non-text directional mark, aligned height and grounded foot (`IoU 0.69`). |
| 119 | `elev_mid_back` | **PASS** | +0.121 | 17.6 → 35.3 | Exact opaque top (`x=0..113`) and right (`y=0..127`) mounting seams (`IoU 1.00`), clean lower-left opening, smooth rounded dark `FC_set__0017_fog_canyon_wall_01` stones with dim pearls. |
| 120 | `Mines_Layered_0033_a` | **PASS** | +0.382 | 19.1 → 28.4 | Deep dark low background slab (`gP90 28.4`, `gM 20.7`, matching `fung_acid_BG_04_0002_a`), muted slope nodules, grounded bottom line cohesive with `#106` and `#114`. |

## Summary for Codex & Claude (All 40 Batch C sprites)

- **Ready to import (35 PASS):**
  - Part 1 (10/10): `#81`, `#82`, `#83`, `#84`, `#85`, `#86`, `#87`, `#88`, `#89`, `#90`.
  - Part 2 (7/10): `#92`, `#94`, `#95`, `#96`, `#97`, `#98`, `#99`.
  - Part 3 (8/10): `#101`, `#103`, `#105`, `#106`, `#107`, `#108`, `#109`, `#110`.
  - Part 4 (10/10): `#111`, `#112`, `#113`, `#114`, `#115`, `#116`, `#117`, `#118`, `#119`, `#120`.
- **Remaining REDO (5 total):** `#91 grimm_pole_standard`, `#93 pole_02_base`, `#100 pole_08`, `#102 grub_homes_0003_Color-Balance-1-copy-23`, `#104 pillar_cell`.
