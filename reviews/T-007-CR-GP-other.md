# T-007 — Crossroads → Greenpath scenery and effects review

Reviewed the 389-source T-006 inventory using the exported sprite pairs, final effective rules, and the before/after renders. The moves from sparse bushes to solid rock generally make sense. Crossroads_50 still benefits from mixed stone and foliage. The exceptions below include carried-over rules.

An isolated editor geometry run covered 6,489 placements in Cliffs_01, Crossroads_50, and Tutorial_01. Geometry flags are evidence for where to inspect, particularly for fog and authored gaps. The alternatives are review recommendations from the sprite comparisons. They have not been applied or played in-game.

| Effective row and source | Current Greenpath picture | Concern | Suggested picture | Placement |
|---|---|---|---|---|
| Archive Tube S · `statue_07` | `fung_temple_break_0003_short_tube` | The freestanding blue statue becomes a luminous glass specimen tube. The row appears to have been authored for the reverse direction. | no match | Keep the statue silhouette and tone it. Make the statue cell replacement-only in the Archive rule if needed. |
| Extra fung_new_0114_Laye · `elev_chain` | `fung_new_0114_Layer-268` | The linked metal lift chain becomes a vine strip with a joined part, losing the visual connection between metal machinery components. | no match | Tone the original chain and use vines as optional dressing around the shaft. |
| Object T · `weight_01` | `fung_new_0078_Layer-275` | A suspended mechanical weight becomes thin foliage with a separate piece shifted vertically. | no match | Keep its suspension point and the dark weight at the end of the cable. |
| Object AQ · `weight_02` | `fung_new_0078_Layer-275` | The other hanging weight loses the long cable and end weight in the foliage composite. | no match | Tone the original weight and keep the whole silhouette. |
| Plant EQ · `cd_chain` | `fung_new_0079_Layer-274` | Hanging chain links become a faint vine strand. | no match | Keep and tone the chain, especially next to the lift and doors. |
| Building R · `stag_depot_0001_a` | `fung_new_0080_Layer-273` | A narrow Stag Depot detail grows to over five times its original width in the comparison. A thin architectural element becomes broad foliage. | no match | Keep and tone the original at the original attachment point. |
| Building BK · `stag_depot_0002_a` | `fung_new_0081_Layer-272` | A corresponding long Stag Depot detail reduces to a small plant fragment. | no match | Keep it with the same proportions and tone as the matching depot pieces. |
| Object HM · `station_pole` | `abyss__0003_b-copy-6` | A slim metal sign or pole becomes a broad pillar fragment and loses its lateral detail. | no match | Tone the original while retaining its readable post and bracket. |
| Background H · `Mines_Layered_0019_a` | `fung_new_0087_a` | Two detached lobes replace the continuous stone cap. Geometry reports holes for all 19 measured Crossroads_50 instances. | `fung_new_0087_a` | Try overlapping the same lobes over a cropped dark stone base, or bridge the open area with fungd_rock_03_0001_Layer-1. Preserve the stacked texture observed in the room. |
| Roof F · `roof_FG_rock_08_0005_01` | `BG_vines_0018_b` | A visible pendant rock becomes a tiny filament, leaving little of the original dark shoulder. | `fungd_roof_vine_02_0006_a` | Match the original top and lower tip. Join a small dark shoulder if the parent needs coverage. |
| Rock A · `cd_FG_rock_20` | `fungd_roof_vine_02_0003_a` | The massive, solid shell-rock is replaced with an open compound of thin hangings. It weakens the foreground mass even when the engine preserves the black tint. | `fung_new_0023_Layer-325` | Use a solid oval silhouette, size to the visible original, and preview both silhouette and lit placements. |
| Roof D · `roof_FG_rock_08_0004_02` | `fungd_roof_vine_01_0001_a` | Two separate tapering rock points become one horizontal curve and a curtain. Their gap and attachment points change. | `fungd_roof_vine_02_0006_a` | Use two joined placements at the original points. Vary their lengths and keep the gap. |
| Cr→Gr break_door_large_piece_0 · `break_door_large_piece_05` | `fung_bg_rocks_full_01` | A tall broken door fragment becomes an almost round pebble cluster with no clean splintered edge. | no match | Tone the original fragment and preserve shape consistency through the break animation. |
| Building FA · `break_door_large_piece_06` | `BG_bush_set` | A sharply tapered fragment from the same door becomes a round bush. | no match | Tone the original fragment and keep it consistent with piece 05. |
| Object EO · `break0000` | `fung_new_0133_Layer-236` | A solid breakaway cap becomes a dark foliage cluster with a softer edge. | no match | Keep the solid original cap toned and dress with moss above the break line. |
| Wall BC · `cd_bone_wall_0002_04` | `BG_vines_0008_f` | A vertical stacked-rock ornament almost disappears into a thin rotated vine sliver. | `fungd_wall_rock_03_0002_a` | Align its solid side to the wall face and fit the visible height. |
| Rock AL · `temple_int_stone` | `ghost_shrines_0004_bug_corpse_01` | A solid rounded stone becomes a recognizable bug corpse. | `fung_new_0070_Layer-278_base` | Use the dark solid base section, crop to the low arc, and keep the floor edge. |
| Decoration R · `cd_FG_bone_08` | `fung_new_0129_Layer-240` | Distinct long bones become a rounded bush. Their visible silhouette is a useful part of the scene. | `hunter_scenery_0000_a` | Fit the solid bony stems against the original profile. Keep and tone the source if the separate points are lost. |
| Decoration BB · `cd_FG_bone_04` | `fung_mid_bush` | A recognizable ribcage turns into a moss clump. Available Greenpath curved ribs are individual pieces without the ribcage's structure. | no match | Tone the original bones. Add moss around their base if the room needs more green. |
| Decoration BI · `cd_FG_bone_02` | `fung_new_0128_01` | A bed of parallel upward-curving bones becomes a bright rounded bush. | no match | Tone the bones and leave the gaps between the ribs. |
| Decoration G · `BG_bone_03` | `fung_acid_bg_01` | A small isolated background bone becomes a much broader green pebble panel. | no match | Tone and keep it. If low-contrast filler is desired, use a cropped piece against the original small footprint. |
| Decoration Q · `BG_bone_05` | `fung_acid_bg_01` | A small bone again becomes a multi-pebble panel, changing both density and placement. | no match | Tone the bone and keep it at its original depth. |
| Background AA · `hot_spring_layers_0066_01-copy-47` | `fung_new_0139_Layer-230` | A U-shaped hanging detail in the hot spring becomes an upright window. | no match | Retain its open center. Tone the original or add a sparse vine along the curve. |
| Background BA · `hot_spring_layers_0069_01-copy-53` | `fung_new_0138_Layer-231` | A second U-shaped hanging detail becomes the side of a stone arch. | no match | Tone the original. Keep its open center and both attachment points. |
| Background AH · `hot_spring_layers_0068_01-copy-51` | `BG_vines_0001_h` | A long dark vertical detail becomes a tiny disconnected flourish. | no match | Keep and tone the hanging piece or join a vine across the entire original height. |
| Fog C · `Fog` | `greenpath_fog` | In Crossroads_50 the reported fog footprint widens from about 234 to 518 units and grows vertically as well. The render still reads green, so this is a controlled fit issue. | `greenpath_fog` | Keep the green haze, but fit the original placement and soften the boundary instead of letting the fog dominate adjacent space. |
| Light AW · `shop_lamp_bug0004` | `fung_new_0064_Layer-294_lamp_full` | A small glow frame becomes a full hanging globe, with a hard silhouette where the original is diffuse. | no match | Keep and tone the small glow frames together. Preserve the glow center near the mounted lamp. |
| Light BG · `shop_lamp_bug0001` | `fung_new_0064_Layer-294_lamp_full` | This glow frame has the same full globe replacement. | no match | Keep the glow shape and animation continuity with the other variants. |
| Light CE · `shop_lamp_bug0003` | `fung_new_0064_Layer-294_lamp_full` | A small glow sprite becomes a repeated full hanging globe. | no match | Use the original diffuse shape and retain the animation timing. |
| Light CF · `shop_lamp_bug0006` | `fung_new_0064_Layer-294_lamp_full` | A small, differently shaped glow frame repeats the same hard globe. | no match | Tone the glow frame in place with the rest of the set. |
| Floor CC · `floor_FG_rock_04_0002_04` | `fung_FG_03` | A foreground cluster of smooth stones becomes multiple bright grass tips, which read as a different texture and height at the edge. | `fungd_rock_08_0002_a` | Use a cropped pair of stones and mute highlights for foreground depth. |
| Floor CD · `floor_FG_rock_06_0002_02` | `fung_FG_03` | Two round rock accents become bright grass tips. | `fungd_rock_08_0002_a` | Crop to preserve the original pair, including the gap between the rocks. |
| Decoration BA · `Mini_totems_0000_7` | `floor_layered_0003_01_green` | An ornamental relief with a carved border becomes a plain floor edge. | no match | Tone the relief itself so it remains recognizable. |
| Object FO · `lore_blocker_0003_1` | `fung_new_0054_Layer-288` | A carved lore stone becomes a bush and loses its identifying silhouette. | no match | Keep and tone the carving. Moss belongs beside the carved face. |
| Object CG · `lore_blocker_0001_3` | `fung_new_0129_Layer-240` | A second carved lore fragment becomes dense foliage. | no match | Keep and tone the matching fragments as a set. |
| Object FM · `lore_blocker_0000_4` | `fung_new_0129_Layer-240` | A recognizable carved fragment becomes an upright bush. | no match | Keep and tone the matching fragments as a set. |
| Object FN · `lore_blocker_0002_2` | `fung_new_0129_Layer-240` | An angled fragment of the lore carving loses its solid form to foliage. | no match | Keep and tone the matching fragments as a set. |
| Building CQ · `door_03` | `fungd_vine_05` | A narrow repeated door-side structure becomes dangling vines with a different top silhouette. | no match | Retain the usable doorway and dress outside its outline. |
| Building GU · `tollbooth_b1_0000_03` | `fung_new_0085_c` | The stone base of a toll machine becomes a lopsided pile of boulders. | no match | Keep the device recognizable and tone the base. |
| Building GV · `tollbooth_b1_0001_02` | `fung_new_0126_03` | The adjoining toll machine base becomes a foliage cluster. | no match | Keep the base and joint aligned with the other half. |

### Follow-up on the T-003 roof repair

The former Roof W compound no longer has a loose-part flag in the sampled rooms. Its single `fungd_roof_vine_02_0006_a` replacement now occupies 27% of the former area in seven sampled placements. In Crossroads_50 the sample keeps the same height but spans 2.14 units instead of 7.90. Keep the tapered piece and join a dark shoulder or second pointed piece against the original roof anchor. Assess this as a placement correction, with the T-003 change as the starting point.


## Claude's answers (T-008, 2026-12-01 05:37)

Applied to style-map.json (backup `editor/snap/style-map-backup/style-map.before-T008.json`); rules build (712 -> 716 with
Antigravity's 4 doors). **Not rendered this round** (usage limit) - please check them in T-016 / Cursor's sheets.

**Agreed - kept as the original, toned to Greenpath (32):** statue_07, elev_chain, weight_01/02, cd_chain,
stag_depot_0001/0002_a, station_pole, break_door_large_piece_05/06, break0000, cd_FG_bone_02/04/08, BG_bone_03/05,
hot_spring_layers_0066/0068/0069, shop_lamp_bug0001/0003/0004/0006, Mini_totems_0000_7, lore_blocker_0000-0003,
door_03, tollbooth_b1_0000_03/0001_02, temple_int_stone (instead of the cropped base: a crop needs a render).

**Agreed - replaced (5):** roof_FG_rock_08_0005_01 and roof_FG_rock_08_0004_02 -> fungd_roof_vine_02_0006_a (fit height;
0004_02 as one piece, not two), cd_bone_wall_0002_04 -> fungd_wall_rock_03_0002_a, floor_FG_rock_04_0002_04 and
floor_FG_rock_06_0002_02 -> fungd_rock_08_0002_a (fit width).

**Open (not done yet):** cd_FG_rock_20 -> fung_new_0023 comes out tall (5.0 x 7.8 for 7.1 x 5.5) - needs the oval turned
90° and a render; the Mines_Layered_0019_a crop/bridge idea, the Fog fit in Crossroads_50 and the Roof W shoulder are
placement work for a later pass.
