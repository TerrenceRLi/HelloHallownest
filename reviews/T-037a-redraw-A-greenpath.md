# T-037a · Batch A Greenpath redraw review

**34 PASS · 6 REDO.** All 40 redraws match the source canvas sizes. I reviewed the assets committed through `1c2a8b5`. See the [Batch A briefs](../mapping-notes/design-briefs-A.md).

I inspected source and redraw at the same magnification on each canvas. The existing editor render (Crossroads_01, Crossroads_04 and Sly’s storeroom) gives room context for some arches, markers and wall pieces. The sprite pairs establish the remaining verdicts. Scores are from Claude’s local report `editor/snap/v2-Greenpath.json`.

| # | Sprite | Verdict | Score | Reason |
|---:|---|---|---:|---|
| 1 | `cd_archbase_01` | **PASS** | -0.105 | Two uneven moss-bound stones retain the flat bearing lip. |
| 2 | `cd_archway_01` | **PASS** | 0.160 | Offset moss-covered masonry replaces the ribbed bands and leaves a clear arch with aligned feet. |
| 3 | `cd_archway_02` | **PASS** | 0.157 | Vine-capped stone shoulders retain the span. The hanging tips read as foliage inside the opening. |
| 4 | `pole_10` | **PASS** | 0.339 | A hooked shoot and small side leaves carry through to a slender planted shaft. |
| 5 | `town_grave_cross_bits_01_0009_Color-Balance-1-copy-13` | **PASS** | 0.117 | A diagonal moss band and stepped stonework retain the column cap and foot. |
| 6 | `cd_archway_03` | **REDO** | 0.199 | The right foot pulls inward about 9 px at its outer edge and leaves exposed space where the original shoulder ties into the wall. Keep the root design and extend its dark backing and bearing contact. |
| 7 | `cd_archway_04` | **PASS** | 0.339 | The stone wedge meets the cropped left join and reaches the same descending foot. |
| 8 | `cd_arch_fence_01` | **PASS** | 0.032 | Forked stakes replace the iron curls while the central opening and side supports stay readable. |
| 9 | `fence_01` | **PASS** | -0.011 | Root lashings and saplings keep the rail span and the viewing gaps. |
| 10 | `hot_spring_layers_0050_01-copy-21` | **PASS** | 0.245 | Root braces replace the iron scrollwork under a straight deck edge. The right return remains covered. |
| 11 | `rocks_right_left3_BG_04` | **REDO** | -0.075 | The sloped backdrop becomes a full-width triangular bank. The source occupies x45–74 near the bottom and the redraw fills the full row there. Restore the narrow diagonal mass so the bank can overlap its adjacent pieces. |
| 12 | `town_grave_cross_bits_01_0011_Color-Balance-1-copy-11` | **REDO** | 0.229 | Thick root legs shrink the clear span near the feet by about 55 px and fill the left spring point. Keep the root design while fitting the original aperture and rebuilding the opaque backing at the joins. |
| 13 | `BG_bone_03` | **PASS** | -0.321 | The blurred moss bud reads as a dark distant accent with a different internal mass. |
| 14 | `bg_highway_bridge_0001_4` | **REDO** | 1.000 | Claude’s gate records 1.000. The candidate is a visible stem-and-sprout redraw and differs at the pixel level. Redraw with a different distribution of light and dark and rescore at native 7×32 resolution before import. |
| 15 | `statue_06` | **PASS** | 0.051 | A low moss mantle and inset stone face turn the segmented statue into a grounded guardian marker. |
| 16 | `statue_08` | **PASS** | 0.029 | The sloping foliage mantle keeps the original lean and the new face reads as carved stone. |
| 17 | `statue_02` | **PASS** | 0.113 | A tall standing stone and leaf mantle preserve the uprights while changing the dominant mass. |
| 18 | `BG_bone_01` | **PASS** | -0.488 | Blurry overlapping leaves preserve the softness and isolated background role. |
| 19 | `storeroom_shrunk_0001_2` | **PASS** | 0.054 | The bundled foliage and larger standing rock preserve both cache heights and their common ground line. |
| 20 | `mine_strut_02` | **PASS** | 0.031 | The root brace fits the original rectangle and preserves both upright feet and open bays. |
| 21 | `storeroom_shrunk_0002_1` | **PASS** | 0.200 | The horizontal bundle and two upright stones retain the three-piece cache and floor line. |
| 22 | `pole_04` | **PASS** | 0.043 | A leaf canopy replaces the sculpted finial and keeps the post foot under the head. |
| 23 | `statue_03` | **PASS** | 0.145 | The oblique moss sweep breaks up the standing stone while preserving its base. |
| 24 | `pole_01` | **PASS** | 0.076 | The seed finial and root foot form a coherent marker with the same tall narrow stance. |
| 25 | `BG_bone_05` | **PASS** | -0.137 | A softer angled leaf clump maintains the subdued background accent. |
| 26 | `orb_set_0018_05` | **PASS** | 0.061 | An off-centre moss cap exposes a new flat stone face within the same compact footprint. |
| 27 | `mine_rail_joint` | **PASS** | 0.285 | The root clamp and curved lashing preserve the flat rail contact. |
| 28 | `BG_twist` | **PASS** | -0.220 | The unfurling leafy shape remains softly blurred and muted at the original depth. |
| 29 | `ruins_struts_0001_ruin_strut` | **PASS** | 0.030 | The twisted wood and small forked centre retain both attachment tips and the narrow body. |
| 30 | `orb_set_0004_17` | **PASS** | 0.512 | A broad dark stone face and asymmetrical moss bank preserve the wide, low footing. |
| 31 | `pillar_FG` | **REDO** | -0.025 | The redraw narrows the cap and foot from roughly 105 px to 80 px and lifts the cap to the canvas edge. Keep the mossy shaft and restore the original contact widths and elevation. |
| 32 | `bg_highway_bridge_0000_5` | **PASS** | 0.293 | Root supports and a continuous deck preserve the four piers and all three open bays. |
| 33 | `mine_rail_01` | **PASS** | 0.324 | Dark timber and small moss pockets fit the rail span and section thickness. |
| 34 | `statue_04` | **PASS** | 0.310 | A recessed standing stone preserves the legible dark opening and sits on the original footing. |
| 35 | `tutorial_poles_0003_b1` | **PASS** | 0.053 | The bent root and low moss mass retain the upward sweep and base. |
| 36 | `roll_rock_02` | **PASS** | 0.245 | The offset moss and two stone faces fit the round rolling envelope. |
| 37 | `storeroom_shrunk_0003_3` | **PASS** | -0.021 | The slim wooden return preserves the wall mount, flat top and clear diagonal underneath. |
| 38 | `grub_homes_0014_Color-Balance-1-copy-29` | **REDO** | 0.104 | The shelter gains a full second ground-reaching foot where the source has a short projecting tie. End the branch near that tie to restore the shelter opening while keeping the solid existing foot. |
| 39 | `bg_highway_bridge_0002_3` | **PASS** | 0.267 | Three soft stone masses preserve the low deck dressing without bright highlights. |
| 40 | `pole_02` | **PASS** | 0.329 | A forked timber tip and bud keep the upper ornament and narrow planted axis. |
