# T-022 — Crossroads → Fog Canyon scenery review

The Mines slabs now hold a solid edge in the Crossroads_50 preview. The kept chain, curtain, and foreground rock preserve their original silhouettes. Cliffs_01 benefits from solid bubble rock in place of detached bubbles. Vary the crops and darker stone among those repetitions. The sampled Crossroads_01 ceiling still reads as a near-continuous pale bubble curtain. Preserve dark gaps and upper attachments when refining the pendants.

Compared T-020 sprite sheets and before/after renders. Isolated editor geometry covered 4,559 placements across Cliffs_01, Crossroads_01, and Crossroads_50. Imported-art metadata was missing in this analysis fixture, so those missing-art flags are outside the review. Proposed alternatives still need room previews.

## Part 1 disagreements

| Effective row and source | Current target | Suggested picture | Finding |
|---|---|---|---|
| Cr→Fo roof_FG_rock_08_0001_05 · `roof_FG_rock_08_0001_05` | `fungd_vine_01` | `fungd_vine_01` | The vertical taper is back, but its broader cap is missing. Join a dark cropped piece of FC_set__0015_fog-canyon-roof at the top. |
| Cr→Fo roof_FG_rock_08_0002_04 · `roof_FG_rock_08_0002_04` | `fungd_vine_01` | `fungd_vine_01` | Two joined rock points become one narrow taper. Duplicate and shorten a second vine, keeping its original tip position. |
| Cr→Fo roof_FG_rock_08_0004_02 · `roof_FG_rock_08_0004_02` | `fungd_vine_01` | `fungd_vine_01` | Two distinct, staggered points become one clump. Preserve the open gap with two separately positioned lengths. |
| Cr→Fo roof_FG_rock_07_0003_03 · `roof_FG_rock_07_0003_03` | `fungd_vine_01` | `fungd_vine_01` | 13 shape flags in the sample. About 38% of the original area, with two tapers replaced by one. Add the shorter second taper at the original anchor. |
| Cr→Fo roof_FG_rock_07_0004_02 · `roof_FG_rock_07_0004_02` | `fungd_vine_01` | `fungd_vine_01` | Keeps the height but only about 30% of the area in the sample. Use a cropped dark shoulder and a shorter second tip. |
| Cr→Fo cliffs_layered_06_0004_a · `cliffs_layered_06_0004_a` | `FC_set__0017_fog_canyon_wall_01_mid` | `FC_set__0017_fog_canyon_wall_01_mid` | Two distinct stones become one round bubble mass. Use two crops or keep and tone the smaller stone to break up the repeated circles. |
| Light Swap 2 · `light_effect_v02` | `white_light` | `white_light` | 18 size flags, one outside flag and about four times the original halo area in the sample. Keep the soft halo but try about half the present width and height for compact sources. |

## Part 2 shortlist (25)

Ranked by the loss of readable interactive or mechanical shapes, then repetition and silhouette. The stag door stone already uses a toned original in the effective rules, so it is outside this list. “No match” means retain and tone the existing sprite.

| Source | Uses | Current target | Suggested picture | Reason or placement |
|---|---:|---|---|---|
| `bg_highway_bridge_0001_4` | 39 | `FC_set__0023_fog_rock_pillar_02` | no match | Preserve and tone the narrow ornamental support. The rock pillar loses its shape. |
| `weight_02` | 9 | `fungd_vine_01` | no match | Preserve the mechanical weight and the cable. Match the decision already made for elev_chain. |
| `lamp_01` | 15 | `FC_set__0023_fog_rock_pillar_02` | no match | Keep the mounted three-light fixture and its glow positions. A rock pillar loses the light source. |
| `statue_07` | 52 | `fungd_wall_02` | no match | Tone the original to keep the head and body recognizable. The carved pillar has a different role. |
| `brk_barrel_04` | 59 | `fungd_rock_06_0000_a` | no match | Keep the intact barrel shell and breaking silhouette. Tone the entire family consistently. |
| `brk_barrel_03` | 48 | `fungd_rock_06_0003_a` | no match | Preserve and tone the original barrel. The landscape rocks have a different outline. |
| `brk_barrel_02` | 37 | `fungd_rock_06_0000_a` | no match | Retain the tall banded barrel silhouette and tone it to slate. |
| `floor_FG_rock_03_0004_01` | 98 | `fungd_rock_06_0002_a` | `fungd_rock_06_0002_a` | Crop individual smaller stones into the original positions and leave the original dark gaps open. |
| `floor_FG_rock_03_0003_02` | 92 | `fungd_rock_06_0002_a` | `fungd_rock_06_0004_a` | Use cropped pieces on the separate stones. Keep the highlights muted for foreground depth. |
| `floor_FG_rock_03_0002_03` | 86 | `FC_set__0012_1` | `FC_set__0012_1` | Crop this same sprite to separate sparse pebbles at the existing intervals, leaving gaps. |
| `cliffs_layered_07_0005_a` | 131 | `fungd_rock_06_0003_a` | `fungd_rock_06_0000_a` | Fit the dark rounded main rock. Place its foliage at the landward edge. |
| `cliffs_layered_07_0003_a` | 125 | `bubble_mid_set_0000_4` | `fungd_rock_06_0000_a` | Preserve the dark solid body in place of detached brightly edged bubbles. |
| `cliffs_layered_03_0000_a` | 122 | `fungd_rock_06_0000_a` | `FC_set__0017_fog_canyon_wall_01_mid` | Fit a compact crop to the dark oval and mute the highlight rims. |
| `cliffs_layered_07_0001_a` | 121 | `bubble_mid_set_0000_4` | `fungd_rock_06_0000_a` | Fit the dark round body on the original shell edge and use its small bubbles as accents. |
| `cliffs_layered_03_0001_a` | 107 | `fungd_rock_06_0004_a` | `FC_set__0017_fog_canyon_wall_01_mid` | Use a solid compact crop instead of the shallow pile to keep the shape beside neighboring shells. |
| `cliffs_layered_02_0002_a` | 106 | `fungd_rock_06_0001_a` | `fungd_rock_06_0000_a` | One rounded stone replaces the long strip. Match the darker exposed side. |
| `cliffs_layered_02_0000_a` | 96 | `bubble_mid_set_0000_4` | `FC_set__0017_fog_canyon_wall_01_mid` | Choose a lower contrast crop at the round shell edge. Vary the crop relative to 03_0000. |
| `cliffs_layered_03_0004_a` | 83 | `bubble_mid_set_0000_4` | `FC_set__0017_fog_canyon_wall_01_mid` | Use a compact vertical crop with a dark base instead of three loose bubbles. |
| `rocks_right_left3_BG_04` | 52 | `fog_canyon_bush_mid` | `fungd_rock_06_0002_a` | Fit and rotate the long dark slab to the original rising diagonal. Keep it solid. |
| `tut_BG_set_02_0004_02` | 90 | `station_BG` | `FC_set__0017_fog_canyon_wall_01_mid` | Apply a dim oval crop in place of the small flat mound. |
| `tut_BG_set_01_0000_05` | 67 | `fungd_plant_17_0001_a` | `fungd_rock_06_0000_a` | Angle the solid crop to match the oblong shell instead of the open leaves. |
| `tut_BG_set_02_0000_06` | 60 | `fungd_plant_17_0000_a` | `FC_set__0017_fog_canyon_wall_01_mid` | Use a fitted substantial rock behind the route, with restrained highlights. |
| `grass3_idle_00000` | 101 | `FC_set__0007_white_flower` | `fungd_plant_15_0004_a` | A three-stem sprig matches the tuft silhouette and width better than one conspicuous white flower. |
| `grass4_idle_00000` | 99 | `fungd_plant_15_0004_a` | `fungd_plant_15_0004_a` | Keep the stem family. Bring the two bases closer together at the original root. |
| `grass1_idle_00000` | 81 | `fungd_plant_17_0006_a` | `fungd_plant_16_0003_Layer-3` | Fit a narrow-stem pair at the original root, keeping its height and open outline. |


## Claude's answers (T-023, 2026-12-01 08:15)

Applied (backup `editor/snap/style-map-backup/style-map.before-T023.json`; renders `editor/snap/t023/ba.png`: Cliffs_01,
King's Pass, Crossroads_01 reskinned to Fog Canyon).

**Part 1:** the four paired pendants (roof_FG_rock_08_0002_04/0004_02, 07_0003_03/0004_02) now get two `fungd_vine_01`
spread across the original width (same length - a shorter second tip needs a crop); light_effect_v02 -> white_light fit to
the original halo area (x0.50). cliffs_layered_06_0004_a: kept as the original, toned. roof_FG_rock_08_0001_05 cap: open.

**Part 2 - kept toned (7):** bg_highway_bridge_0001_4, weight_02, lamp_01, statue_07, brk_barrel_02/03/04.
**Part 2 - replaced (13):** cliffs_layered_07_0005/0003/0001_a, 02_0002_a, tut_BG_set_01_0000_05 -> fungd_rock_06_0000_a;
cliffs_layered_03_0000/0001/0004_a, 02_0000_a, tut_BG_set_02_0004_02 / _0000_06 -> FC_set__0017_fog_canyon_wall_01_mid
(fit area); grass3_idle -> fungd_plant_15_0004_a, grass1_idle -> fungd_plant_16_0003_Layer-3.
**Answered differently / open:** floor_FG_rock_03_0003_02 -> fungd_rock_06_0004_a would be 4.5 units tall for a 1.9
pebble row - left as is; rocks_right_left3_BG_04 needs a rotated slab; the three floor_FG_rock_03 pebble crops and
grass4 base spacing need cropped / two-piece cells.
