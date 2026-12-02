# T-047 · pictures that do not pass as Hollow Knight art

Reviewed 2026-12-01 22:52 MST by Cursor. 110 pictures in `editor/assets/generated-v2/` (55 Greenpath, 55 Fog Canyon), each looked at beside `editor/snap/refs/Greenpath-scenery.png`, `Greenpath-enemies.png`, `FogCanyon-scenery.png`, `FogCanyon-enemies.png`, and the matching export sprite where a size or brightness check needed a number.

A picture is listed unless it would pass as Hollow Knight background art: bold dark outlines, flat near-black fills, small area accents (Greenpath leaf edges and moss dots, Fog Canyon glossy pearls), bug-world only, and not too bright beside the real sprite. Distant pieces may stay soft, but they stay dark. Human faces, noses, hair, bodies, and robes are listed. Brightness below is the 90th-percentile luma of pixels with alpha at least 16, on a 0–255 scale.

56 do not pass. 54 would pass; they are named at the end so they stay.

Codex was still adding Batch B during this pass. This file covers the 110 pictures on disk at 22:52 MST. Anything written after that is not in this review.

## Notes checked by looking (Antigravity, 22:44 MST)

These were checked on the pictures. They were not copied onto a sprite that still looked right.

- `FogCanyon/statue_06.png` is a robed figure: hood, shoulders, and a torso under the cap. Not a bug. The paint is also smooth and shaded rather than flat ink.
- The distant Fog Canyon backgrounds are far too bright. Measured p90 against the original: `BG_bone_01` 110 vs 9, `BG_bone_03` 136 vs 11, `BG_bone_05` 75 vs 13, `BG_bone_06` 153 vs 11, `BG_twist` 80 vs 10, `rocks_right_left3_BG_04` 83 vs 17, `bg_highway_bridge_0002_3` 115 vs 36. The Greenpath versions of `BG_bone_01`, `BG_bone_03`, `BG_bone_05`, `BG_twist`, the rocks, and bridge `0002` stay near-black and are not listed. Greenpath `BG_bone_06` is listed on its own.
- `FogCanyon/statue_02.png` is too thin. At 70% of the height the redraw spans 32 px; the original bug idol spans 169 px. It is also too bright (p90 168 vs 30).
- `FogCanyon/pole_01.png` is an 8 px hairline at mid-shaft. The original scrolled pole spans 25 px at 40% of the height and 61 px at 70%.
- `FogCanyon/hot_spring_layers_0050_01-copy-21.png`: the right return’s last opaque row is y=108. The original reaches y=126. That is 17 px short of y=125. The Greenpath redraw of the same sprite reaches y=128.

## Human, or not a bug

- `Greenpath/statue_06.png` — pale face with two eyes, a nose, leafy hair, and a cloaked body. Not a bug mask.
- `Greenpath/statue_08.png` — a face: closed eyes, a nose, and lips under a moss hood.
- `FogCanyon/statue_06.png` — robed human-like figure (hood, shoulders, torso) under the cap.
- `FogCanyon/statue_02.png` — the crown reads as a beast head with an eye and a snout, not a bug mask. Also too thin and too bright, above.
- `FogCanyon/statue_08.png` — the pale upper lobe reads as a small skull with a dark eye hole, not a bug mask or a pearl.

## Greenpath — does not pass

- `BG_bone_06.png` — distant blur may stay soft, but this one is a mid-green cloud (p90 71, mean 43) beside an original that is nearly black (p90 11, mean 3). The other Greenpath bones sit at p90 23–27.
- `bg_highway_bridge_0001_4.png` — the 7×32 distant post is lime and yellow (p90 78, mean 63) against an original of p90 27, mean 14. It would glow in the far layer.
- `pole_01.png` — the seed head is a near-white lamp (p90 194 vs the original pole’s p90 38). A highlight that large is not a moss dot.
- `pole_05.png` — bright yellow flame crown and smoothly shaded stone. Too bright, and not the flat dark columns on the Greenpath sheet.
- `statue_06.png` — human. See above.
- `statue_08.png` — human face. See above.

## Fog Canyon — does not pass

Each of these is smooth, photographic, or airbrushed. They do not have the bold dark outline and flat near-black fill of the Fog Canyon sheets. Pearls, where they appear, are large glowing bulbs rather than small glossy accents. Extra faults are named on that line.

- `ancient_wall_pieces_0002_a.png` — rendered bone strut, smooth shading.
- `ancient_wall_pieces_0006_a.png` — realistic bark and a bright pink crystal seam.
- `BG_bone_01.png` — airbrushed grey blob, p90 110 vs original 9. Two dark holes, not a bug face.
- `BG_bone_03.png` — bright airbrushed lobes, p90 136 vs 11.
- `BG_bone_05.png` — bright soft blob, p90 75 vs 13.
- `BG_bone_06.png` — pale lavender cloud, p90 153 vs 11.
- `BG_egg_07_0003_Layer-4.png` — photographic rock with a glowing lavender core, p90 79 vs 19.
- `bg_highway_bridge_0000_5.png` — painterly stone columns, openings with no ink outline and no pearls.
- `bg_highway_bridge_0001_4.png` — flat grey pixel strip, p90 86 vs 27.
- `bg_highway_bridge_0002_3.png` — bright pearl lumps, p90 115 vs 36.
- `BG_twist.png` — bright hazy blob, p90 80 vs 10.
- `cd_archbase_01.png` — jagged painterly rocks, no outline.
- `cd_archway_01.png` — photographic rock, no outline, no pearls.
- `cd_archway_02.png` — photographic rock, no outline, no pearls.
- `cd_archway_03.png` — photographic rock, no outline, no pearls.
- `cd_archway_04.png` — photographic rock, no outline, no pearls.
- `cd_vert_strut_01.png` — cracked stone texture with pink edge lights, no bold outline.
- `cliffs_pole.png` — smooth rendered twist and a bright pearl. The original pole is a flat dark hairline; thinness alone is not the fault.
- `grub_homes_0014_Color-Balance-1-copy-29.png` — smooth shaded rods, p90 110, not flat ink.
- `hot_spring_layers_0050_01-copy-21.png` — painterly rock deck, and the right return stops 17 px short of y=125 (last opaque row y=108; original y=126).
- `hot_spring_layers_0075_01-copy-64.png` — painterly strata with a bright rim, p90 91 vs 25, no outline.
- `left_pillar.png` — painterly cracked cliff, bright top lip, no outline.
- `lift_01_layered_0002_Layer-0.png` — smooth metal and a large bright core, p90 117.
- `mine_rail_01.png` — stone-texture bar, no outline, p90 108.
- `mine_rail_joint.png` — glossy modelled hook, p90 110.
- `mine_strut_02.png` — rendered scaffold, no flat fill.
- `mine_strut_05.png` — cracked glowing tube, no outline, p90 78 vs 29.
- `orb_set_0004_17.png` — painterly shell, large bright nacre, p90 145.
- `orb_set_0018_05.png` — glossy bubble cluster, p90 140.
- `pillar_FG.png` — realistic rock column, no outline.
- `pole_01.png` — 8 px hairline at mid-shaft (original scrolled shaft 25–61 px) and a smooth gradient, p90 99 vs 38.
- `pole_02.png` — smooth twisted stem and a bright pearl, p90 103.
- `pole_03.png` — modelled metal finial with a large glowing pearl.
- `pole_04.png` — ornate shaded column and a large moon pearl, p90 115.
- `pole_05.png` — jewelry staff, rows of bright pearls, rendered metal, p90 126.
- `pole_09.png` — crescent metal cage and a huge bright pearl, p90 134.
- `rocks_right_left3_BG_04.png` — painterly diagonal rock, p90 83 vs 17.
- `roll_rock_02.png` — faceted modelled boulder, p90 123.
- `ruins_struts_0001_ruin_strut.png` — wispy rendered filament and a bright core.
- `statue_02.png` — too thin, too bright, beast head. See above.
- `statue_03.png` — painterly rock with a stripe, no outline, p90 77.
- `statue_04.png` — glossy organic shell, p90 130, no flat ink.
- `statue_06.png` — robed figure. See above.
- `statue_08.png` — painterly slab with a skull-like lobe. See above.
- `storeroom_shrunk_0001_2.png` — glossy pots, p90 103.
- `storeroom_shrunk_0002_1.png` — glossy pots, p90 101.
- `storeroom_shrunk_0003_3.png` — rendered bracket, p90 109.
- `town_grave_cross_bits_01_0011_Color-Balance-1-copy-11.png` — painterly rock arch, no outline.
- `tutorial_poles_0003_b1.png` — painterly rock spur, p90 107.
- `tutorial_poles_0008_a.png` — painterly horn, p90 104.

## Would pass — leave these

These would pass as Hollow Knight art beside the area sheets. Greenpath contact notes already on T-046 (`cd_archway_03` foot, `rocks_right_left3_BG_04` footprint, `town_grave` 0011 opening, `pillar_FG` width, `grub_homes` extra foot) still look like the area’s ink, so they stay on that list and are not repeated here as style failures.

Greenpath: `ancient_wall_pieces_0002_a`, `ancient_wall_pieces_0006_a`, `BG_bone_01`, `BG_bone_03`, `BG_bone_05`, `BG_egg_07_0003_Layer-4`, `bg_highway_bridge_0000_5`, `bg_highway_bridge_0002_3`, `BG_twist`, `cd_arch_fence_01`, `cd_archbase_01`, `cd_archway_01`, `cd_archway_02`, `cd_archway_03`, `cd_archway_04`, `cd_pillar_01`, `cd_vert_strut_01`, `cliffs_pole`, `fence_01`, `grub_homes_0014_Color-Balance-1-copy-29`, `hot_spring_layers_0050_01-copy-21`, `hot_spring_layers_0075_01-copy-64`, `left_pillar`, `lift_01_layered_0002_Layer-0`, `mine_rail_01`, `mine_rail_joint`, `mine_strut_02`, `mine_strut_05`, `orb_set_0004_17`, `orb_set_0018_05`, `pillar_FG`, `pole_02`, `pole_03`, `pole_04`, `pole_09`, `pole_10`, `rocks_right_left3_BG_04`, `roll_rock_02`, `ruins_struts_0001_ruin_strut`, `statue_02`, `statue_03`, `statue_04`, `storeroom_shrunk_0001_2`, `storeroom_shrunk_0002_1`, `storeroom_shrunk_0003_3`, `town_grave_cross_bits_01_0009_Color-Balance-1-copy-13`, `town_grave_cross_bits_01_0011_Color-Balance-1-copy-11`, `tutorial_poles_0003_b1`, `tutorial_poles_0008_a`.

Fog Canyon: `cd_arch_fence_01`, `cd_pillar_01`, `fence_01`, `pole_10`, `town_grave_cross_bits_01_0009_Color-Balance-1-copy-13`.
