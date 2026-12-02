# T-050 · Batch B Greenpath redraw review

**20 PASS · 20 REDO.** All 40 sprites in `64aad2e` (2026-12-02 03:08 Phoenix), judged 2026-12-02 03:14 Phoenix. Sheets: `editor/snap/review-sheets/t049-gp-part-1.png` through `t049-gp-part-4.png`. T-050 stays in progress.

Each redraw was looked at beside its original and beside real Greenpath art (`editor/snap/refs/Greenpath-scenery.png` and the export sprites named below). Every canvas matches the original pixel size. The worktree bytes of these 40 files match `64aad2e`. None of the 40 has a locked Greenpath cell (`imported/gp_<sprite>` is `"locked": false`). Nothing was skipped.

`#41`–`#44` were re-checked. They are not the `a1b8395` pixels. All four change from REDO to PASS. `#45`–`#50` are the same bytes as `a1b8395` and stay REDO. A later redraw of those six is not in this pass.

Wood is a REDO. A flat plank is allowed. A fang, a rock, or a fully moss-covered form is allowed. A texture that is not in a real Greenpath sprite is a REDO.

| # | Sprite | Verdict | Reason |
|---:|---|---|---|
| 41 | `cliffs_pole` | **PASS** | Was a bare twig. Now two smooth horns around a dark bud with a few glowing dots, on a smooth dark rod. Horns like `fungd_spikes_09_FG`, dots like `fung_new_0133_Layer-236`, rod like `fung_new_0065_Layer-293`. Verdict changes from REDO. |
| 42 | `pole_09` | **PASS** | The thin branch crown and root feet are gone. An open diamond of smooth dark ribs, a heart-shaped moss cap (`fung_new_0133_Layer-236`), and a dark column (`fung_new_0065_Layer-293`). Verdict changes from REDO. |
| 43 | `cd_vert_strut_01` | **PASS** | The woven branch knot is gone. Two straight planks, smooth arches, a dark shield, and heart-shaped moss (`fung_new_0133_Layer-236`). Verdict changes from REDO. |
| 44 | `lift_01_layered_0002_Layer-0` | **PASS** | The woven branches are gone. A flat plank deck, round end mounts, and a solid dark bracket. Moss dots like `fung_new_0133_Layer-236`. Verdict changes from REDO. |
| 45 | `tutorial_poles_0008_a` | **REDO** | Same pixels as `a1b8395`. The curve is a fang, which is allowed, but the horn is a smooth shaded blade with a long highlight. The area's thorn is `fungd_spikes_09_FG`: flat teal, a black outline, orange tips. The base is a stipple of dots, not the heart-shaped leaf clusters in `fung_new_0133_Layer-236`. |
| 46 | `pole_05` | **REDO** | Same pixels as `a1b8395`. A lotus: broad petals, a closed bud, and four floating petals, on a bare highlighted stalk. Greenpath grass is thin blades (`simple_grass0000`). Its leaves are dark heart-shaped clumps (`fung_new_0133_Layer-236`). |
| 47 | `ancient_wall_pieces_0006_a` | **REDO** | Same pixels as `a1b8395`. A diagonal round trunk with a bright vine spiraling around it. The veined mid-green leaves are not the thin dark strands in `fungd_vine_02_0003_Layer-2`, and they are not `fung_new_0133_Layer-236`. p90 luma 89. |
| 48 | `ancient_wall_pieces_0002_a` | **REDO** | Same pixels as `a1b8395`. The beam is a flat bevel, so a plank would be allowed. The broad veined leaves and the soft stippled moss behind them are not. Grass is `simple_grass0000`. Moss is `fung_new_0133_Layer-236`. The lower tip also stops short of the original mount (y181: x78–105, original x118–132). |
| 49 | `cd_pillar_01` | **REDO** | Same pixels as `a1b8395`. Stacked cobbles with cracks and a separate outline on each stone. Greenpath rock is a near-black mass (`fungd_wall_rock_03_0003_a`, `fungd_wall_rock_03_0002_a`). Its column is one soft dark shaft (`fung_new_0065_Layer-293`). The top bearing is narrower (y2: x11–85, original x1–93). |
| 50 | `left_pillar` | **REDO** | Same pixels as `a1b8395`. Crisp flutes under bright cloud-shaped moss. The area's column is `fung_new_0065_Layer-293`. Its moss is heart-shaped leaves (`fung_new_0133_Layer-236`), not airbrushed clouds. The left wall join at x=0 is kept. |
| 51 | `BG_egg_07_0003_Layer-4` | **PASS** | Distant dark stones and a moss bank, held in the corner of the wide canvas. `fung_new_0089_a` for the soft dark stones, `fung_new_0133_Layer-236` for the moss. p90 luma 35, 97% of opaque pixels under luma 40. |
| 52 | `BG_bone_06` | **PASS** | A soft dark crescent, blurred like a distant leaf mass. `fung_new_0089_a`. p90 luma 27, fully under luma 40. |
| 53 | `hot_spring_layers_0075_01-copy-64` | **REDO** | Courses of outlined blocks with cracks. Greenpath rock is one near-black mass (`fungd_wall_rock_03_0003_a`), not cut masonry. |
| 54 | `mine_strut_05` | **PASS** | A flat dark beam, which is an allowed plank, with a moss line along the top. The dark slab is `highway_01_layered_0004_Layer-5`. The moss is `fung_new_0133_Layer-236`. It is not a log. |
| 55 | `pole_03` | **REDO** | The side pieces are Crossroads iron scrolls. Greenpath has no filigree. Its grass is thin blades (`simple_grass0000`). |
| 56 | `hot_spring_layers_0053_01-copy-20` | **PASS** | The twisting branch railing is gone. Smooth dark ribs and a heart-shaped moss cap (`fung_new_0133_Layer-236`). |
| 57 | `lift_01_layered_0001_Layer-1` | **PASS** | A small dark shell with moss clumps. `fungd_wall_rock_03_0003_a` and `fung_new_0133_Layer-236`. |
| 58 | `hot_spring_layers_0076_01-copy-66` | **REDO** | The braided root is gone. The arch is a row of separate outlined blocks. That course is not `fungd_wall_rock_03_0003_a`. |
| 59 | `roll_rock_03` | **REDO** | Cracked facets and a stipple of dots. `fungd_wall_rock_03_0003_a` is a smooth near-black mass. Moss is heart-shaped clumps in `fung_new_0133_Layer-236`, not noise. |
| 60 | `vil_fence_02` | **REDO** | The tall curves can be fangs (`fungd_spikes_09_FG`). The S-scrolls between them are iron filigree, which Greenpath does not have. |
| 61 | `town_grave_cross_bits_01_0030_Color-Balance-1-copy-26` | **REDO** | Cobblestone courses and rectangular voussoirs. Not `fungd_wall_rock_03_0003_a`. |
| 62 | `orb_set_0019_04` | **REDO** | The moss is a blocky stipple, not the heart-shaped leaves in `fung_new_0133_Layer-236`. The stone face is a smooth gradient, not the flat near-black mass. |
| 63 | `mine_entrance_0015_18` | **PASS** | The iron curls are gone. A dark stone wheel with open spokes and moss on the rim. `fung_new_0065_Layer-293` for the dark stone, `fung_new_0133_Layer-236` for the rim. |
| 64 | `orb_set_0020_03` | **PASS** | A heart-shaped leaf cap over a dark stone face. `fung_new_0133_Layer-236` and `fungd_wall_rock_03_0003_a`. p90 luma 27. |
| 65 | `hot_spring_layers_0074_01-copy-62` | **PASS** | Layered fangs with moss in the gaps. `fungd_spikes_09_FG` and `fung_new_0133_Layer-236`. |
| 66 | `pole_01_base` | **PASS** | A smooth horn, a moss cap, and a stepped stone base. `fungd_spikes_09_FG` and `fung_new_0133_Layer-236`. Not a root flare. |
| 67 | `town_grave_cross_bits_01_0004_Color-Balance-1-copy-5` | **PASS** | A tiny dark stone with moss on one side. `fungd_wall_rock_03_0003_a` and `fung_new_0133_Layer-236`. |
| 68 | `edges` | **REDO** | Crisp flutes and cloud-like stippled moss, the same miss as `left_pillar`. The area's column is the soft near-black shaft `fung_new_0065_Layer-293`. Its moss is heart-shaped leaves in `fung_new_0133_Layer-236`. |
| 69 | `rocks_right_left3_BG_02` | **PASS** | A distant simple dark boulder with a moss edge. `fung_new_0089_a` and `fung_new_0133_Layer-236`. p90 luma 31. |
| 70 | `pole_04_FG` | **PASS** | Two horns over a dark shaft, with a moss patch. `fungd_spikes_09_FG`, `fung_new_0065_Layer-293`, and `fung_new_0133_Layer-236`. |
| 71 | `lift_02_layered_0000_Layer-0` | **REDO** | The deck is a flat plank, which is fine. The bracket underneath is still the iron fleur-de-lis. That ornament is not in Greenpath. |
| 72 | `cd_lift_top` | **REDO** | The Crossroads lift machinery recolored teal, with moss laid on the beam and the weights. The scrolls and wheel tracery are not a Greenpath texture. |
| 73 | `ancient_wall_pieces_0005_Color-Balance-1-copy-9` | **PASS** | A curved fang with moss and glowing dots along the back. `fungd_spikes_09_FG` and `fung_new_0133_Layer-236`. |
| 74 | `grimm_wallpaper` | **REDO** | The repeat is the Grimm curl motif in green. It is not the heart-shaped leaf clusters in `fung_new_0133_Layer-236`. |
| 75 | `orb_set_0005_16` | **REDO** | The moss is a field of square bright pixels, not heart-shaped leaves (`fung_new_0133_Layer-236`). Two small leaves do not fix the stipple. |
| 76 | `mine_strut_01` | **PASS** | A square frame of flat beams, moss clumps at the corners, and one fang under the lintel. Planks are allowed. `fung_new_0133_Layer-236` and `fungd_spikes_09_FG`. The wooden posts are gone. |
| 77 | `storeroom_shrunk_0000_4` | **REDO** | The original carved spandrels recolored teal, with moss stuffed in the corners. That shelf carving is not a Greenpath texture. |
| 78 | `dunes_0005_a` | **PASS** | A soft dark distant mound. `fung_new_0089_a`. p90 luma 32, 97% of opaque pixels under luma 40. |
| 79 | `pole_06` | **REDO** | Iron scrolls with a few leaves in the middle. The curls are not in Greenpath. |
| 80 | `bg_highway_bridge_0004_1` | **PASS** | Three tiny dark lumps on the deck line. `fung_new_0089_a`. Fully under luma 40. |
