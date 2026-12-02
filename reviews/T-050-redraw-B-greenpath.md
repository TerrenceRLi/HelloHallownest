# T-050 · Batch B Greenpath redraw review (part 1)

**0 PASS · 10 REDO.** Part 1 only, Antigravity's Nano Banana redraws in `a1b8395` (`#41–#50`, posted 2026-12-02 02:47 Phoenix). Parts 2–4 are not posted. They are not in this pass. T-050 stays in progress.

These verdicts are the pixels in `a1b8395`. After this look, the working copies of `#41 cliffs_pole`, `#42 pole_09`, `#43 cd_vert_strut_01`, and `#44 lift_01_layered_0002_Layer-0` changed and are still uncommitted. Those later pixels were not reviewed.

Looked at each redraw beside its original and beside real Greenpath art: `editor/snap/refs/Greenpath-scenery.png`, Antigravity's sheet `editor/snap/review-sheets/t049-gp-part-1.png`, and the export sprites named below. All ten canvases match the original pixel size. None of the ten has a locked Greenpath cell (`imported/gp_<sprite>` is `"locked": false`). Nothing was skipped.

Wood on `#41`, `#42`, `#43`, and `#44` matches `reviews/T-054-no-wood.md` (`ba3a85c`). That file was not edited. A fang, a rock, or a flat plank is allowed. A texture that is not in a real Greenpath sprite is a REDO.

| # | Sprite | Verdict | Reason |
|---:|---|---|---|
| 41 | `cliffs_pole` | **REDO** | Bare twig: thin curved stem, side nodes, curled tip. It is not moss-covered, and it is not a fang or a rock. |
| 42 | `pole_09` | **REDO** | Crown of thin branches with leaves, and root feet. The shaft is a smooth stalk. The floor contact is also narrower (y550: x79–97, original x79–122). |
| 43 | `cd_vert_strut_01` | **REDO** | Two long horizontal branches and a woven branch knot in the middle. A few leaves do not cover the bark. |
| 44 | `lift_01_layered_0002_Layer-0` | **REDO** | Woven branches under the platform. The top board is a flat plank and the uprights are teeth; those parts are fine. The knot is wood. |
| 45 | `tutorial_poles_0008_a` | **REDO** | The curve is a fang, which is allowed, but the texture is not Greenpath's. The horn is a smooth shaded blade with a long highlight. The area's thorn is `fungd_spikes_09_FG`: flat teal, a black outline, orange tips. The base is a stipple of dots, not the heart-shaped leaf clusters in `fung_new_0133_Layer-236`. |
| 46 | `pole_05` | **REDO** | A lotus: broad petals, a closed bud, and four floating petals, on a bare highlighted stalk. Greenpath grass is thin blades (`simple_grass0000`). Its leaves are dark heart-shaped clumps (`fung_new_0133_Layer-236`). Neither is this flower. |
| 47 | `ancient_wall_pieces_0006_a` | **REDO** | A diagonal round trunk with a bright vine spiraling around it. The vine's veined mid-green leaves are not the thin dark strands in `fungd_vine_02_0003_Layer-2`, and they are not `fung_new_0133_Layer-236`. Opaque pixels are bright for this area (p90 luma 89, 45% under luma 40). `fungd_wall_rock_03_0003_a` is p90 luma 39. |
| 48 | `ancient_wall_pieces_0002_a` | **REDO** | The beam is a flat bevel, so a plank would be allowed. The broad veined leaves and the soft stippled moss behind them are not. Grass is `simple_grass0000`. Moss is `fung_new_0133_Layer-236`. The lower tip also stops short of the original mount (y181: x78–105, original x118–132). p90 luma 90. |
| 49 | `cd_pillar_01` | **REDO** | Stacked cobbles with cracks and a separate outline on each stone. Greenpath rock is a near-black mass with a few moss lobes (`fungd_wall_rock_03_0003_a`, `fungd_wall_rock_03_0002_a`). Its column is one soft dark shaft (`fung_new_0065_Layer-293`), not cut masonry. The top bearing is narrower (y2: x11–85, original x1–93). |
| 50 | `left_pillar` | **REDO** | Crisp flutes under bright cloud-shaped moss. The area's column is the near-black soft shaft `fung_new_0065_Layer-293`. Its moss is heart-shaped leaves with a few glowing dots (`fung_new_0133_Layer-236`), not airbrushed clouds. The left wall join at x=0 is kept. |
