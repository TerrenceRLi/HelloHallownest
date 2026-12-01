# T-010 — Crossroads → Fog Canyon structure review

Reviewed T-009’s 233-source structure inventory against the effective rules, exported sprites, and supplied room renders. The fresh fixture geometry measured 3,331 placements in Crossroads_01, _13, _21, and _42. The final fixture’s 20 edited structure cells matched the live definitions checked at the start of review. T-020 covers the remaining scenery categories.

**Floor C is an improvement.** The joined `FC_set__0014_3` supports a continuous walk line in the supplied zoomed previews where the prior round rocks left gaps. Keep the join and test small length and brightness variations on the whole ledge family. The previews in Crossroads_21 and _42 show the white bubble rims repeating strongly. Preserve a darker footing below them and variation between foreground and midground. The newly joined `cd_big_roof_0001_06` also held together in the sampled geometry.

**Roof B needs a directional correction.** Its current unrotated canopy is about 293 × 129 visible pixels against a 140 × 276 downward taper. The recommendation below uses the existing canopy only at the attachment, with a scaled tip from native Fog Canyon art. The exact fits and suggested alternates still need previewing.

| Effective row and source | Current Fog Canyon art | Concern | Suggested picture | Placement |
|---|---|---|---|---|
| Roof B · `roof_FG_rock_08_0001_05` | `FC_set__0015_fog-canyon-roof` | A hanging taper turns sideways into a broad canopy. | `fungd_vine_01` | Match the lower tip. Join a cropped portion of the current roof sprite across the dark upper shoulder. |
| Cr→Fo floor_layered_0001_03 · `floor_layered_0001_03` | `FC_set__0014_3` | The source shows two separated stones with unequal lengths. Two identical nearly joined strips flatten that rhythm. | `FC_set__0014_3` | Keep the material choice. Crop one segment shorter and match the unequal widths and deliberate gap. |
| Roof H · `cd_big_roof_0004_03` | `FC_set__0015_fog-canyon-roof` | The final rule still has 29 loose composites in the sampled rooms and about half the original area. | `FC_set__0015_fog-canyon-roof` | Close the join underneath a dark continuous backing. Recover the original lower envelope before adding small bubble accents. |
| Roof G · `cd_big_roof_0006_01` | `fungd_rock_06_0001_a` | The joined strip has 41 loose and 37 shape flags. It measures only about 46% of the original visible area in the sample. | `FC_set__0015_fog-canyon-roof` | Retain the original dark roof shoulder underneath. Join and overlap two cropped canopy pieces across it. |
| Roof V · `cd_big_roof_0000_07` | `fungd_rock_06_0001_a` | The composite has 21 loose instances and a lower top edge in the Crossroads_01 sample. | `FC_set__0015_fog-canyon-roof` | Top-align to the original roof anchor, with a short second piece where the silhouette tapers. |
| Roof M · `roof_FG_rock_07_0002_04` | `fungd_rock_06_0003_a` | A horizontal pebble mound occupies under half the width of the segmented hanging formation. | `fungd_vine_01` | Use the narrow hanging silhouette for the tip. Join cropped FC_set__0015_fog-canyon-roof pieces only where the dark lobes meet the roof. |
| Roof AC · `roof_02` | `FC_set__0015_fog-canyon-roof` | A shallow dark scalloped cap becomes a bright bubble mass much deeper than its silhouette. | `roof_03` | Align the flat upper edge. Add a few dim bubbles as accents on the lip if needed. |
| Roof AK · `cd_big_roof_0002_05` | `fog_canyon_bush_mid` | A broad hanging roof becomes a round bubble patch, leaving its two ends unsupported. | `FC_set__0015_fog-canyon-roof` | Join pieces along the original roof line with a solid dark backing. |
| Roof W · `cd_big_roof_0005_02` | `fog_canyon_bush_mid` | Distinct downward tips become broad round bubble masses. | `fungd_vine_01` | Fit the longer tip first. Use a second cropped or shortened placement at the other tip, preserving the gap. |
| Roof AG · `roof_FG_rock_10_0002_04` | `station_BG` | A dark, sideways-overhanging stone pair becomes a small upright pile. | `FC_set__0015_fog-canyon-roof` | Crop two short canopy ends with their top edges touching the original shoulder. Preserve the open gap. |
| Building E · `cd_archway_02` | `fungd_wall_03` | One open arch becomes a downward-pointing solid rib with a central boss. | no match | Tone the original opening and dress the outer shoulders only. |
| Building J · `cd_archway_04` | `fungd_wall_03` | A curved arch corner becomes a much taller double-sided vault detail. | no match | Tone the original quarter-arch to preserve its attachment and opening. |
| Building D · `cd_archway_01` | `fungd_wall_03` | The larger repeating open arch becomes a solid vault rib, covering the arch opening shape. | no match | Preserve and tone the original opening with dark slate color. |
| Building I · `cd_archway_03` | `fungd_wall_03` | An open crown becomes a downward projection. The hole and curve are important to the silhouette. | no match | Tone the original crest and keep its interior transparent. |
| Building M · `town_grave_cross_bits_01_0011_Color-Balance-1-copy-11` | `fungd_wall_01` | An open arch top becomes one solid decorated corner, covering part of the opening. | no match | Keep the arch opening and add a cropped accent only where the original is opaque. |
| Building BP · `big_arch_full` | `station_BG` | A full load-bearing looking arch becomes a small rounded background rock patch. | no match | Keep the original and tone the frame. |
| Building FD · `cd_archway_01_broken` | `fungd_wall_03` | A broken arch opening becomes a solid intact rib. | no match | Preserve the negative space and fracture of the original asset. |
| Building BQ · `big_arch_half` | `fungd_arch_back_02` | The quarter arch becomes a tall decorative down-pointing rib. | no match | Keep the quarter curve. Use a small bubble accent along the closed edge. |
| Wall AT · `tut_wall_r_0001_05` | `fungd_rock_06_0002_a` | A tall stone on the wall becomes a wide, shallow ground cluster. | no match | Tone the existing stone to preserve the vertical shell and solid backing. |
| Wall AY · `tut_wall_l_0000s_0001_Color-Balance-1-copy-7` | `fungd_wall_02` | A tapered oval rock becomes a narrow rigid carved column and drops much of the rock's footprint. | no match | Tone the original shell and keep its opacity. |
| Wall BA · `tut_wall_r_0000_06` | `fungd_rock_06_0001_a` | A tall rounded stone becomes a low horizontal strip, so the wall face loses most of its height. | no match | Tone the original visible rock to keep its footprint. |
| Rock G · `rocks_right_left_BG_01` | `FC_set__0024_fog_rock_pillar_01` | A tall continuous wall-side feature becomes a tiny narrow spike. | no match | Tone the original and preserve the continuous attachment along the rock. |
| Rock N · `rocks_right_left_BG_02` | `fog_canyon_plants_0011_2` | A dark wall face is replaced by a translucent plant branch. | `bubble_mid_set_0002_2` | Use as wall dressing over the toned original backing rather than replacing the solid wall face. |
| Wall CF · `tut_wall_l_0003_06` | `fungd_rock_06_0004_a` | The audit flags all four sampled placements as undersized, with about 19% of the original area. This is part of a doorway silhouette. | no match | Keep the doorway's proportions and tone the original in place. |
| Wall CL · `tut_wall_l_0002_07` | `fungd_rock_06_0003_a` | The rock cluster is too shallow to cover the separate original doorway fragments. The sample retains only 27% of the area. | no match | Preserve both original fragments and tint them together. |
| Wall CQ · `tut_wall_l_0008_01` | `fungd_rock_06_0001_a` | The vertical side of the doorway turns into a wide horizontal cluster. The Crossroads_42 sample shifts into the opening. | no match | Tone the original vertical profile. Add bubbles along the outside edge only. |
| Wall R · `tut_wall_r_0005_01` | `fog_canyon_bush_mid` | A relatively dark solid wall shell becomes a round patch of distinct bright bubbles. | `bubble_mid_set_0002_2` | Keep a toned dark shell backing and use cropped, dim bubbles where it meets the wall. |
| Background M · `highway_02_layered_0003_01` | `fungd_rock_05_0000_a` | One short continuous shelf becomes two loose boulders. | `fungd_floor_01` | Crop to the width and align the flat top edge. Use a more organic lip only where the source belongs to natural terrain. |
| Background N · `highway_02_layered_0001_03` | `fungd_rock_06_0004_a` | A small stone cap grows to 3.28× the visible area in the audit and gets a high bubble tip on one side. | `fungd_floor_01` | Crop for the flat cap and match the original attachment. |
| Background Q · `highway_02_layered_0002_02` | `fungd_rock_06_0004_a` | A shallow small tile turns into a longer tilted clump that obscures the tile line. | `fungd_floor_01` | Fit the short cap and keep the neighboring seams. |
| Floor U · `floor_rubble_FG_03` | `fungd_rock_06_0001_a` | A broad continuous rubble cap turns into isolated bright mounds at the ends of the strip. | `FC_set__0014_3` | Join one cropped stretch on each side of the original continuous edge. Reduce highlights on foreground runs. |
| Floor W · `floor_rubble_FG_01` | `fungd_rock_06_0000_a` | A wide dark rubble cap becomes a single larger boulder and a compact bubble patch. | `FC_set__0014_3` | Fit a subdued thin strip over a dark backing and align the top to the original. |
| Floor Y · `plat_float_01` | `fungd_rock_06_0004_a` | A rectangular floating slab becomes a diagonally sloped cluster. The apparent platform surface no longer reads level. | `FC_set__0014_3` | Keep the toned slab as a dark backing. Crop the bubble detail to the top face. |
| Floor AF · `plat_float_05` | `fungd_rock_06_0003_a` | The floating slab's flat lip disappears under two tall glowing bubbles. | `FC_set__0014_3` | Use level ledge art with the original platform depth. Keep the bubble detail below its walk line. |
| Floor AV · `plat_float_03` | `fungd_rock_06_0004_a` | The short flat platform becomes a slanted mound with a pointed end. | `FC_set__0014_3` | Fit a cropped level strip on the original backing. |
| Floor DQ · `plat_float_06` | `fog_canyon_collapser1` | A tall platform block becomes a wide hollow-looking bubble mechanism. | `fog_canyon_collapser1` | Use just the level upper trim, with a toned source body beneath it to preserve the middle. |
| Floor AC · `plat_float_07` | `fog_canyon_collapser1` | A broad low platform becomes a full two-band collapser, making the solid center look empty. | `fog_canyon_collapser1` | Crop and use only the top trim. Retain the original solid base silhouette. |
| Floor BF · `plat_lifts_0004_a` | `fungd_rock_05_0000_a` | An ornate metal lift rail turns into two detached rocks and loses the suspension point. | no match | Tone the rail and retain the metalwork. Place bubbles clear of its moving edge. |
| Building AI · `lift_01_layered_0002_Layer-0` | `fungd_plant_17_0001_a` | A bracket attached to the lift becomes a wide plant that reads as a freestanding prop. | no match | Preserve the dark bracket and its attachment point. |
| Building AJ · `lift_02_layered_0000_Layer-0` | `fungd_plant_17_0001_a` | The matching lift bracket turns into the same freestanding plant. | no match | Tone the bracket and keep it aligned to the other lift pieces. |
| Pillar I · `ruins_struts_0001_ruin_strut` | `FC_set__0024_fog_rock_pillar_01` | A long narrow ornamental strut becomes a thick irregular rock pillar. | no match | Keep the metal profile and attach growth separately nearby. |
| Pillar L · `pole_09` | `fungd_rock_06_0003_a` | The decorative pole loses most of its height. In Crossroads_01 the 8.20-unit source becomes a shape under 2 units high. | `fungd_pole_back` | Fit the whole shaft and top. Keep the original ornament over it where the detail matters. |
| Pillar X · `pole_06` | `fungd_wall_01` | A circular openwork pole ornament turns into a solid quarter arch. | no match | Tone the metalwork and keep the negative space. |
| Pillar M · `cd_vert_strut_01` | `fungd_rock_06_0001_a` | A horizontal rail with a central joint becomes a pile of rocks. | no match | Preserve the rail and joint. Place bubbles as small accents away from the mechanism. |
| Floor CI · `crumble_floor` | `fungd_rock_07_0002_Layer-2` | A broken-floor silhouette becomes a narrow mound of bubbles with a different edge. | no match | Tone the original and check that intact and broken states read distinctly. |
| Object CY · `clif_break_02` | `fungd_plant_17_0005_a` | A cracked solid breakable wall becomes a plant with a thin stalk. | no match | Tone the source while preserving the fracture and solid edge. |
| Wall DU · `FK_break__0000_wall_default` | `fungd_plant_17_0005_a` | A vertical structural breakable turns into the same plant, hiding the intended outline. | no match | Preserve the original breakable clue and dark backing. |
| Wall EB · `sliding_wall0009` | `fungd_plant_17_0005_a` | A narrow sliding wall becomes a distinct freestanding plant silhouette. | no match | Tone the original wall so its cover and moving edge line up. |
| Floor DK · `tut_land_floor_0003_01` | `FC_set__0014_3` | A very long skinny ground strip becomes a single short bubble patch. | `FC_set__0014_3` | Join multiple short repeats into a thin ledge aligned to the original top. |
| Floor DA · `rock__break_floor` | `fungd_plant_17_0004_a` | A solid breakable floor becomes a leafy prop with open space around the stalk. | no match | Tone the original and compare intact and broken silhouettes. |


## Claude's answers (T-011, 2026-12-01 07:38)

Applied (backup `editor/snap/style-map-backup/style-map.before-T011.json`; renders `editor/snap/t011/ba.png`:
Crossroads_01/04/09 reskinned to Fog Canyon).

**Agreed - kept as the original, toned to Fog Canyon (33):** all "no match" rows - cd_archway_01/02/03/04,
cd_archway_01_broken, big_arch_full, big_arch_half, the grave-cross arch top, the tut_wall doorway/shell rocks (r_0000_06,
r_0001_05, r_0005_01, l_0000s_0001, l_0002_07, l_0003_06, l_0008_01), rocks_right_left_BG_01 and _02 (no bubble overlay -
needs a second layer), lift rail and brackets, ruin strut, pole_06, cd_vert_strut_01, all breakables (crumble_floor,
clif_break_02, FK_break wall, sliding_wall0009, rock__break_floor). **Also the floating platforms** plat_float_01/03/05/06/07
kept toned (a bubble trim on top needs a second layer; the level slab matters more for gameplay).

**Agreed - replaced (15):** roof_02 -> roof_03 (top-aligned); highway_02_layered_0001/0002/0003 -> fungd_floor_01;
floor_rubble_FG_01/03 and tut_land_floor_0003_01 -> FC_set__0014_3 joined (x1/x2/x6) top-aligned; pole_09 ->
fungd_pole_back (full height); roof_FG_rock_08_0001_05 -> fungd_vine_01; cd_big_roof_0006_01/0000_07/0002_05/0005_02,
roof_FG_rock_07_0002_04, roof_FG_rock_10_0002_04 -> FC_set__0015_fog-canyon-roof joined along the roof line, top-aligned.
**Answered differently:** cd_big_roof_0005_02 and roof_FG_rock_07_0002_04 are 5.9 / 7.0 units wide - a single
fungd_vine_01 would be 1 unit wide, so they got the joined canopy instead of a vine tip.

**Open:** floor_layered_0001_03 unequal crop + gap; cd_big_roof_0004_03 dark backing; tip + canopy combos (vine tip under a
canopy) and bubble trims on top of kept slabs - all need two-layer cells with crops.
