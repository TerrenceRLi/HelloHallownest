# T-059 · Strict Batch D/E Fog Canyon redraw review (67/80 posted: #121–186, #188)

**Current status (67/80 posted, Codex `1e0e72a`..`71d51d6`): 59 PASS · 8 REDO.**
- Batch D (`#121–#160`): **34 PASS · 6 REDO** (`#132`, `#137`, `#140`, `#145`, `#149`, `#156`).
  - Part 1 (`#121–#130`, `1e0e72a`): **10/10 PASS**.
  - Part 2 (`#131–#140`, `d0d5dac`): **7 PASS · 3 REDO** (`#132`, `#137`, `#140`).
  - Part 3 (`#141–#150`, `70b9757`): **8 PASS · 2 REDO** (`#145`, `#149`).
  - Part 4 (`#151–#160`, `6dbf741`): **9 PASS · 1 REDO** (`#156`).
- Batch E posted (`#161–#186`, `#188`, 27/40): **25 PASS · 2 REDO** (`#168`, `#171`).
  - Part 1 (`#161–#170`, `c556ee5`): **9 PASS · 1 REDO** (`#168`).
  - Part 2 (`#171–#180`, `b5e9a62`): **9 PASS · 1 REDO** (`#171`).
  - Part 3 (`#181–#186`, `#188`, `71d51d6`): **7/7 PASS**.
- Remaining 13 Batch E sprites (`#187`, `#189–#200`) and the 8 Batch D/E reworks wait on Codex's quota reset (`2026-12-02 22:06 MST`); `T-059` stays in progress.

Reviewed 2026-12-02 04:25–05:10 MST by Antigravity. Every posted sprite in `editor/assets/generated-v2/FogCanyon/` (`#121–#186`, `#188`) was inspected at 1:1 magnification on a dark backdrop (`RGB 12,14,24`) directly beside its original Crossroads sprite, 5 real in-game Fog Canyon sprites (`FC_set__0013_ee`, `FC_set__0014_3`, `FC_set__0017_fog_canyon_wall_01`, `fungd_rock_06_0004_a`, `fung_acid_BG_04_0002_a` from `editor/snap/refs/FogCanyon-scenery.png`), `editor/snap/refs/FogCanyon-enemies.png`, and pixel alpha-diff overlays.

- Comparison sheets: `editor/snap/review-sheets/t059-fc-batchd-1..4.png` (`#121–#160`), `t059-fc-batche-1..2.png` (`#161–#180`), `t059-fc-batche-zoom.png`, and `t059-fc-batche-3.png` (`#181–#186`, `#188`).
- Locked check: none of the 67 posted sprites has a locked Fog Canyon cell in `style-map.json`; nothing skipped.
- Dimensions & local overlap luma correlation (`c128`, alpha ≥ 128): all 67 match exact source canvas dimensions and score `c128 <= +0.572` (all under the 0.60 gate).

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

## Batch D Part 3 (`#141–#150`, `70b9757`) — 8 PASS · 2 REDO

| # | Sprite | Verdict | `c128` | `oP90 → gP90` | Reason |
|---:|---|---|---:|---:|---|
| 141 | `central_elev_base` | **PASS** | +0.132 | 32.4 → 56.6 | Exact winged cradle & stops (`IoU 1.00`, `holes 0`), dark layered Fog Canyon slate (`FC_set__0013_ee` / `FC_set__0017_fog_canyon_wall_01`) and restrained center boss. |
| 142 | `town_layered_0014_23` | **PASS** | +0.131 | 25.3 → 39.4 | Sturdy tapered dark slate bollard (`IoU 0.81`, `holes 0`), flat footing and quiet sparse pearls (`FC_set__0013_ee`). |
| 143 | `grub_homes_0015_Color-Balance-1-copy-31` | **PASS** | +0.050 | 36.5 → 45.8 | Solid opaque near-black shelter mouth (`holes 0→0`), `Jelly Egg Empty` dark shell with muted `FC_set__0013_ee` rim pearls, exact upper-canvas placement (`IoU 0.91`). |
| 144 | `cd_lift_cords soft` | **PASS** | +0.290 | 23.2 → 41.3 | Exact twin straight vertical soft-focus dark cords (`IoU 1.00`, `y0/y127 6/6 px`, clear center `ctr25_85 0`), preserves space in filename. |
| 145 | `far_BG_rocks` | **REDO** | -0.010 | 7.0 → 47.8 | **Too bright for far-background distance (`gP90 47.8`, `gM 31.3` vs original `oP90 7.0`)** — 6.8× brighter than the original ultra-dark silhouette, reading as a pale misty grey-lavender smudge against the dark cave backdrop (`t059-fc-batchd-3.png` row 3 left). Dim down to deep background shadow (`gP90 <= ~25`, `gM <= ~14`, matching `fung_acid_BG_04_0002_a` / `#125` `25.2` / `#131` `19.9`) while keeping its soft blurred edge and compact shape. |
| 146 | `pole_03_base` | **PASS** | +0.245 | 34.8 → 55.7 | Exact lower-canvas offset (`y=269..453`, `IoU 1.00`) and full slim shaft width (`y350/y400: 20/21 px`) with small dark slate foot. |
| 147 | `town_layered_0011_26` | **PASS** | +0.357 | 12.1 → 25.8 | Quiet near-black faceless domed monolith (`gM 8.6`, `IoU 0.88`), smooth `FC_set__0017_fog_canyon_wall_01` curves and tiny muted upper-shoulder pearl. |
| 148 | `nail_cliff_bench_room3` | **PASS** | +0.278 | 31.2 → 26.3 | Exact 3-bay dark opaque recessed interior wall (`IoU 1.00`, `gM 12.4`), cohesive with `#135`. |
| 149 | `grub_homes_0016_Color-Balance-1-copy-33` | **REDO** | +0.257 | 28.0 → 61.6 | **6,849 px of enclosed transparent (`alpha=0`) holes** punched straight through BOTH shelter mouths (original `holes 20`, opaque dark recessed cavities!), visible as two red ovals on `t059-fc-batchd-3.png` bottom-left diff — same defect as `#132`/`#140`. The right shelter also drifted slightly up-left (`IoU 0.67`). Fill both shelter interiors completely opaque near-black (`alpha=255`, matching `#143`/`#153`) and keep both pods aligned to their original placements. |
| 150 | `mine_entrance_0032_01` | **PASS** | +0.287 | 20.6 → 40.8 | Exact level slim dark slate rail (`IoU 1.00`, `h_left 34→34`, `h_right 33→33`) with one restrained off-center mineral collar, cohesive with `#126`. |

## Batch D Part 4 (`#151–#160`, `6dbf741`) — 9 PASS · 1 REDO

| # | Sprite | Verdict | `c128` | `oP90 → gP90` | Reason |
|---:|---|---|---:|---:|---|
| 151 | `Town_BG_0007_01` | **PASS** | +0.144 | 10.4 → 37.2 | Two softly blurred dark separated background hillocks (`gM 22.2`, `IoU 0.78`) with clear open gap and subdued hazy lavender rims (`fung_acid_BG_04_0002_a`). |
| 152 | `fall_BG_05` | **PASS** | +0.263 | 22.3 → 30.8 | Quiet dark rounded Fog Canyon outcrop (`gM 18.3`, `IoU 0.68`), soft background edges and grounded base. |
| 153 | `grub_homes_0008_Color-Balance-1-copy-15` | **PASS** | +0.399 | 29.2 → 53.9 | Both shelter mouths properly filled solid opaque near-black (`holes 22→0`), wide central transparent gap (`col440 0`), exact pod placements (`IoU 0.87`) and restrained dark reed/shell detailing. |
| 154 | `ruin_layered_0096_Layer-115` | **PASS** | -0.098 | 33.9 → 52.3 | Sturdy dark slate upright (`y80/160/260: 27/27/45 px`, `IoU 0.90`) rising from a tiered bulbous base with exact flat footing. |
| 155 | `crossroads_false_door_0001_3` | **PASS** | -0.111 | 14.9 → 41.6 | Exact tall dark door pier & top-right corbel (`IoU 1.00`), grounded footing and exact transparent right doorway clearance. |
| 156 | `grub_homes_0001_Color-Balance-1-copy-6` | **REDO** | +0.079 | 56.0 → 58.2 | **Thick upper-left inner burrow lip trimmed 42–67 px inward across the left arc** (`y150: x=22..271 (w=250) → 36..204 (w=169)`, `y200: 11..211 → 5..149`, `y250: 5..174 → 5..117`, `y350: 8..135 → 21..93`), enlarging the transparent center opening by `+25,640 px` (`holes 151,605 → 177,245`, `IoU 0.66`) and exposing a wide crescent behind the burrow entrance in `Crossroads_38` (`t059-fc-batchd-4.png` row 3 right diff). The Fog Canyon layered dark stone & `FC_set__0013_ee` crown pearls look great — keep that exact look and thicken the left/upper-left inner burrow wall back to match the original opening. |
| 157 | `stag_depot_0015_a` | **PASS** | -0.081 | 31.8 → 30.2 | Soft-focus dark Fog Canyon arched balustrade (`gM 13.6`) matching rail height, end returns, see-through baluster gaps and depth blur. |
| 158 | `Bretta_pedestals_0002_1` | **PASS** | +0.429 | 69.7 → 66.1 | Exact level top resting tray (`y10: 67→70 px`), exact slim `12 px` shaft (`y140/260: 12/12`), flared dark base (`IoU 0.78`), quieter than original (`69.7 → 66.1`). |
| 159 | `Grimm_Main_tent_0000_12` | **PASS** | +0.559 | 20.3 → 17.1 | Exact slim hanging pennant silhouette (`IoU 1.00`, `gM 5.5`), deep near-black shadow with subtle muted plum crescent (`Jellyfish` material), cohesive with `#129`, under `0.60` gate. |
| 160 | `door` | **PASS** | +0.219 | 51.7 → 43.5 | Exact opaque dark arched door panel (`IoU 1.00`, `gM 25.5`) framed by smooth rounded `FC_set__0013_ee` / `FC_set__0017_fog_canyon_wall_01` pebble border and level threshold. |

## Batch E Part 1 (`#161–#170`, `c556ee5`) — 9 PASS · 1 REDO

| # | Sprite | Verdict | `c128` | `oP90 → gP90` | Reason |
|---:|---|---|---:|---:|---|
| 161 | `cd_dead_guardians_01_0007_01` | **PASS** | +0.421 | 19.4 → 43.2 | Clean draped garland of 5 dark `Jelly Egg Empty` / `FC_set__0013_ee` nodules following the upper-right arc and clear lower alpha (`gM 24.4`). |
| 162 | `well_extension_0001_1` | **PASS** | +0.047 | 19.9 → 35.6 | Exact vertical shaft wall coverage (`IoU 1.00`, `true_holes 0`), stacked smooth dark Fog Canyon shale strata + sparse left-face `FC_set__0013_ee` pearls fading cleanly to near-black on the right (`gM 15.3`). |
| 163 | `grub_homes_0000_Color-Balance-1-copy` | **PASS** | +0.113 | 46.4 → 72.3 | Exact outer ring bounds (`1..657`, `0..629`), bold-outlined `FC_set__0013_ee` dark slate & glossy lavender crown pearls along upper-left rim and sleek curved dark mineral diagonal trellis preserving both clear cutouts (`t059-fc-batche-zoom.png`). |
| 164 | `ancient_wall_pieces_0010_Color-Balance-1-copy-19` | **PASS** | +0.151 | 11.9 → 30.7 | Tall slender dark spiralling eroded shale wall spine (`IoU 0.80`, `gM 15.7`, `true_holes 0`), deep dark values (`fung_acid_BG_04_0002_a` / `FC_set__0017_fog_canyon_wall_01`). |
| 165 | `door_open0026` | **PASS** | -0.013 | 12.3 → 43.1 | Exact right-side offset, empty left alpha, flat bottom threshold (`IoU 1.00`, `true_holes 0`), dark arched slate hood with recessed ring and restrained crown/base pearls. |
| 166 | `crossroads_false_door_0002_2` | **PASS** | +0.281 | 47.4 → 41.9 | Clean paired slender dark Fog Canyon door piers with subtle mid-shaft `FC_set__0013_ee` pebbles and grounded stepped base (`x=12..103`), quieter than original (`47.4 → 41.9`), cohesive with `#155`/`#173`. |
| 167 | `grub_homes_0005_Color-Balance-1-copy-9` | **PASS** | -0.123 | 21.3 → 23.2 | Exact separated pair of quiet dark rounded Fog Canyon outcrops (`IoU 0.95`, `gM 11.3`, `true_holes 0`), clean open central gap. |
| 168 | `town_layered_0035_02` | **REDO** | +0.171 | 10.4 → 29.9 | **1,321 px of enclosed transparent (`alpha=0`) holes** punched straight through BOTH upper-left recessed vents (original `true_holes 0`, completely opaque dark recessed vents — background shows through both vents on `t059-fc-batche-zoom.png` row 3!), plus the lower-left wall flares outward into a flat rectangular skirt instead of following the original inward-curved egg-dome base (`t059-fc-batche-1.png` row 4 right diff). Fill both vents completely opaque near-black (`alpha=255`, `true_holes 0`) and restore the curved lower-left dome silhouette. |
| 169 | `town_grave_cross_bits_01_0006_Color-Balance-1-copy-7` | **PASS** | +0.318 | 10.9 → 32.9 | Low dark Fog Canyon rock mound (`gM 16.6`, `true_holes 0`), smooth dark stacked curves with tiny muted pearls and grounded flat base. |
| 170 | `rocks_BG_01` | **PASS** | +0.294 | 18.0 → 35.3 | Low wide dark-shale background bank (`IoU 0.86`, `gM 19.6`, `true_holes 0`), flat bottom contact and subdued background contrast cohesive with `#125`. |

## Batch E Part 2 (`#171–#180`, `b5e9a62`) — 9 PASS · 1 REDO

| # | Sprite | Verdict | `c128` | `oP90 → gP90` | Reason |
|---:|---|---|---:|---:|---|
| 171 | `town_mine_elev_cage000` | **REDO** | +0.024 | 50.8 → 78.1 | **Too pale/silver-white (`gP90 78.1`, `gM 36.5` — 2.6× brighter mean luma than original `oM 14.0`) and reads as wispy 1–2 px silver Gothic wrought-iron scrollwork** (`IoU 0.30`, `t059-fc-batche-zoom.png` row 4) instead of sturdy dark charcoal-slate Fog Canyon bars with bold black ink outlines matching `#178 central_elev`. Restore sturdy dark outer vertical frame posts & bottom tines, thicken the curved slate arches with bold near-black outlines and restrained small `FC_set__0013_ee` pearls, and bring brightness down to `gP90 <= ~55`, `gM <= ~24`. |
| 172 | `town_layered_0000_37` | **PASS** | +0.291 | 17.2 → 27.7 | Low oblong dark Fog Canyon boulder (`gM 16.3`, `true_holes 0`), smooth rounded dark mass and subtle muted upper rim. |
| 173 | `crossroads_false_door_0003_1` | **PASS** | +0.050 | 36.8 → 49.7 | Exact tall dark door jamb (`IoU 1.00`, `true_holes 0`), smooth dark slate with mid-height banded mineral collar, curved top cap and flat footing cohesive with `#155`/`#166`. |
| 174 | `mine_entrance_0030_03` | **PASS** | +0.085 | 31.8 → 50.0 | Exact slim sweeping curved dark shale strut (`IoU 1.00`, `true_holes 0`), subtle upper mineral accent and full transparent clearance both sides, cohesive with `#126`/`#150`. |
| 175 | `vil_BG_03` | **PASS** | +0.164 | 29.5 → 31.9 | Quiet compact dark Fog Canyon background dome dwelling (`IoU 0.85`, `gM 20.4`, `true_holes 0`), concentric dark stone/pebble shells over dim opaque doorway, cohesive with `#128`. |
| 176 | `Hallownest_Gate_0016_04` | **PASS** | +0.247 | 89.9 → 55.7 | Clean sloped dark Fog Canyon rubble ramp (`IoU 0.84`, `true_holes 0`), flat bottom ground contact, smooth layered dark slate slabs + restrained `FC_set__0013_ee` crevice pearls, quieter than original (`89.9 → 55.7`). |
| 177 | `BG_bone_02` | **PASS** | -0.200 | 10.0 → 33.4 | Tiny softly blurred dark circular Fog Canyon bubble-ring smudge (`IoU 1.00`, `gM 17.8`, `true_holes 0`), quiet distant depth. |
| 178 | `central_elev` | **PASS** | -0.029 | 36.7 → 61.1 | Exact level deck standing plane (`y=70..95` aligned to the pixel: `2..232` vs `2..232`), dark slate platform with crisp `FC_set__0013_ee` pebbles, open dark arched rear railing and dark curled underside bracket matching `#141` (`t059-fc-batche-zoom.png` row 5). |
| 179 | `fall_top_07` | **PASS** | +0.570 | 35.8 → 31.4 | Compact tiny dark rounded Fog Canyon pebble (`gM 12.1`, `true_holes 0`, `c128 +0.570 < 0.60`), smooth shading & tiny dark base stones, quieter than original. |
| 180 | `town_layered_0012_25` | **PASS** | +0.142 | 19.5 → 48.2 | Slim dark Fog Canyon marker stake (`gM 24.0`) with cleanly pierced circular top mineral ring (`true_holes 499`), narrow shaft and flared flat footing. |

## Batch E Part 3 (`#181–#186`, `#188`, `71d51d6`) — 7 PASS · 0 REDO

| # | Sprite | Verdict | `c128` | `oP90 → gP90` | Reason |
|---:|---|---|---:|---:|---|
| 181 | `Ouiji_Cave_0009_bg_main` | **PASS** | +0.033 | 5.4 → 32.7 | Exact massive cavern arch (`IoU 1.00`, interior opening exact `696,877 → 696,877`), deep dark eroded Fog Canyon slate buttresses (`gM 17.2`) with small restrained `FC_set__0013_ee` corner/crown pearls. |
| 182 | `stag_door_side_0003_stag_door_outside2` | **PASS** | +0.199 | 10.0 → 43.3 | Exact tall slender vertical doorway rib arching gently leftward at top (`IoU 1.00`, `true_holes 0`, `gM 19.4`), dark smooth Fog Canyon slate with subtle sparse pearls. |
| 183 | `spa_pole` | **PASS** | -0.099 | 41.6 → 81.1 | Clean tiny dark Fog Canyon bathhouse marker post with grounded pebble base, bold black ink outlines, pearl knob and glossy lavender pearl charm (`FC_set__0013_ee` pearl highlight range; high p90 comes purely from the small pearl highlights on a 55×140 thin-shaft sprite). |
| 184 | `stag_depot_0017_a` | **PASS** | -0.176 | 17.4 → 41.3 | Exact wide dark twin-arched station header (`IoU 1.00`, central ring opening exact `580 → 580`, `gM 18.2`), smooth curved dark slate moldings and restrained spandrel pearls. |
| 185 | `stag_depot_0013_a` | **PASS** | +0.023 | 18.9 → 33.2 | Exact shallower twin-arched header cohesive with `#184` (`IoU 1.00`, central ring exact `580 → 580`, `gM 18.6`), dark smooth Fog Canyon slate & subtle pearls. |
| 186 | `fall_top_05` | **PASS** | +0.572 | 32.0 → 32.1 | Compact rounded dark Fog Canyon boulder (`IoU 0.84`, `gM 17.1`, `c128 +0.572 < 0.60`, `true_holes 0`), cleaved dark ledges and tiny base pearl, matching original p90 (`32.0 → 32.1`). |
| 188 | `town_layered_0005_32` | **PASS** | +0.353 | 21.6 → 36.1 | Large rounded dark Fog Canyon boulder (`IoU 0.90`, `gM 18.3`, `true_holes 0`), curving diagonal dark slate ribs and small muted `FC_set__0013_ee` / `fungd_rock_06_0004_a` pebbles at the grounded base. |

## Summary for Codex & Claude (67/80 posted: 59 PASS · 8 REDO)

- **Ready to import — Batch D (34 PASS):**
  - Part 1 (10/10): `#121`, `#122`, `#123`, `#124`, `#125`, `#126`, `#127`, `#128`, `#129`, `#130`.
  - Part 2 (7/10): `#131`, `#133`, `#134`, `#135`, `#136`, `#138`, `#139`.
  - Part 3 (8/10): `#141`, `#142`, `#143`, `#144`, `#146`, `#147`, `#148`, `#150`.
  - Part 4 (9/10): `#151`, `#152`, `#153`, `#154`, `#155`, `#157`, `#158`, `#159`, `#160`.
- **Ready to import — Batch E posted (25 PASS):**
  - Part 1 (9/10): `#161`, `#162`, `#163`, `#164`, `#165`, `#166`, `#167`, `#169`, `#170`.
  - Part 2 (9/10): `#172`, `#173`, `#174`, `#175`, `#176`, `#177`, `#178`, `#179`, `#180`.
  - Part 3 (7/7): `#181`, `#182`, `#183`, `#184`, `#185`, `#186`, `#188`.
- **Needs redo (8 REDO total — 6 Batch D + 2 Batch E, queued for Codex's 22:06 MST reset):**
  - Batch D: `#132 grub_homes_0012_Color-Balance-1-copy-25`, `#137 ancient_wall_pieces_0006_Color-Balance-1-copy-11`, `#140 grub_homes_0013_Color-Balance-1-copy-27`, `#145 far_BG_rocks`, `#149 grub_homes_0016_Color-Balance-1-copy-33`, `#156 grub_homes_0001_Color-Balance-1-copy-6`.
  - Batch E: `#168 town_layered_0035_02`, `#171 town_mine_elev_cage000`.
- **Not yet drawn by Codex (13 remaining in Batch E):** `#187`, `#189–#200`.
