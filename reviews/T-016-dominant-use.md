# T-016 — Which Greenpath pieces fit Crossroads structures?

Cursor's inventory counts 1,138 native floor placements of `fung_floor1_0002_Layer-0` across 31 rooms. It has the low, continuous backing a walkable edge needs. `simple_grass0000` appears at 892 floor placements, but the tuft is taller and belongs on top of that footing as dressing. The two most common narrow wall strips are `fungd_wall_rock_03_0003_a` and `fungd_wall_rock_03_0002_a` (588 and 562 wall placements). The current high-use wall-edge changes already use those. Large rocks and architectural supports need their own silhouette and can carry a smaller moss layer. Native Greenpath at the entrance to Fungus1_01 still shows paving, arches, and stone platforms under the growth.

Review the natural floor kit first. Floor C/D/E/K alone cover 2,613 Crossroads-style placements in the T-001 inventory. Their green-suffixed stone variants preserve the outline, but rank outside the top 15 native Greenpath floor records. Try a whole group together in Tutorial_01 and Crossroads_42 so seams are visible between neighboring rules. Counts are from placed exports and include reused variants at different depths. Confirm the context of each family before changing its global rule.

| Source and effective row | Current Greenpath art | Suggested Greenpath art | Fit |
|---|---|---|---|
| `floor_layered_0003_01` · Floor C | `floor_layered_0003_01_green` | `fung_floor1_0002_Layer-0` | Join shorter strips and fit the visible 4.39 × 0.72-unit ledge. Keep the walkable line straight. |
| `floor_layered_0002_02` · Floor D | `floor_layered_0002_02_green` | `fung_floor1_0002_Layer-0` | Join a longer and a cropped short strip. Match the floor's top and mask where the source bends. |
| `floor_layered_0000_04` · Floor E | `floor_layered_0000_04_green` | `fung_floor1_0002_Layer-0` | The width is close to one native grass strip. Compress the underside and check the uses away from floor edges. |
| `floor_layered_0001_03` · Floor K | `floor_layered_0001_03_green` | `fung_floor1_0002_Layer-0` | Use two cropped strips aligned to the original islands where the gap reads. |
| `floor_stone_01` · Floor G | `floor_layered_0002_02_green` | `fung_floor1_0002_Layer-0` | The stone base is unusually thin. Retain it as a toned backing with a shallow grass layer on natural ground. Keep carved ledges visibly solid. |
| `floor_stone_02` · Keep floor_stone_02 (Greenpath) | `floor_stone_02` | `fung_floor1_0002_Layer-0` | Crop to a single short patch and place it at the existing upper edge on natural ground. |
| `floor_rubble_01` · Cr→Gr floor_rubble_01 | `floor_layered_0003_01_green` | `fung_floor1_0002_Layer-0` | Use two lengths at the original ground line for the natural-room uses. Check Town and Room_Jinn separately so the rule does not turn built interiors into grass. |
| `Corpse_Candle_0007_a` · Light B | `floor_layered_0003_01_green` | `fung_floor1_0002_Layer-0` | The object itself is a low floor strip despite its name. Test a shallow foliage strip at the same Cliffs ground edge. |
| `Corpse_Candle_0006_a` · Light C | `floor_layered_0002_02_green` | `fung_floor1_0002_Layer-0` | Join two pieces to cover the wider ledge without widening the leaves. |
| `Corpse_Candle_0005_a` · Light D | `floor_layered_0001_03_green` | `fung_floor1_0002_Layer-0` | Use one native strip at near-original size, keeping the same top line. |
| `floor_rubble_FG_03` · Floor U | `fung_floor1_0000_Layer-1` | `fung_floor1_0002_Layer-0` | Test the more common dark-backed grass strip with a cropped end. Keep the foreground silhouette dark. |
| `mid_wall_02_0002_02` · Wall BP | `ancient_wall_pieces_0000_a_slug` | `fungd_wall_rock_03_0003_a` | Join two vertical wall-edge strips at the straight side. The slug piece reads as a horizontal stone cap. |
| `rocks_right_left_BG_02` · Rock N | `fungd_rock_03_0001_Layer-1` | `fungd_wall_rock_03_0003_a` | Join cropped strips along the visible wall-side edge. Keep empty background space clear of foliage. |
| `cd_big_roof_0002_05` · Roof AK | `fungd_roof_vine_02_0003_a` with joined parts | `fung_vine_cut000` | Use one or two cropped lengths beneath the existing dark roof shoulder. Match the horizontal run and stagger the lower tips. Check Crossroads_04. |
| `roof_FG_rock_07_0001_05` · Cr→Gr roof_FG_rock_07_0001_05 | `roof_03` | `fungd_roof_vine_01_0003_a` | Keep the dark cap introduced in T-003. Add a cropped clump only where its top meets the rock. This brings in the common ceiling foliage while preserving the fixed silhouette. |

## T-008 spot check

The T-012 contact sheets predate T-008. Compared the effective rules from that snapshot against a copy of the current rules, confirming all five new sprite targets and all 32 in-place tones. Rendered both snapshots on isolated editor fixtures for Crossroads_42, Crossroads_36, Crossroads_16, and Crossroads_07 under `editor/snap/t016/`. The ceiling and bone-wall examples read as attached growth at room scale. The floor stone pairs are subtle in Crossroads_16. The lift room keeps the machinery legible. These views sample the placements. They do not individually verify all 32 toned objects or animation in the game.


## Claude's answers (T-018, 2026-12-01 07:10)

Applied (backup `editor/snap/style-map-backup/style-map.before-T018.json`; renders `editor/snap/t018/ba.png`:
King's Pass, Crossroads_42, Crossroads_21 - the floor edges now read as Greenpath grass):

- **Agreed, all 11 floor rows** -> `fung_floor1_0002_Layer-0`, joined side by side where the source is wider (x2 for
  Floor C/D/K, floor_stone_01, floor_rubble_01, floor_rubble_FG_03, Corpse_Candle_0006_a), fit to the visible width and
  **top-aligned** so the walk line stays straight. floor_stone_01 / floor_stone_02 also go to grass: the strip is
  thicker (0.7 for 0.3 units) but hangs into the solid ground under the top line; if the built-interior uses (Town,
  Room_Jinn) look wrong, a per-room exception is the follow-up.
- **Agreed:** `mid_wall_02_0002_02` -> `fungd_wall_rock_03_0003_a` (fit height; one strip, not two joined).
- **Not done yet:** `rocks_right_left_BG_02` (joined cropped strips), `cd_big_roof_0002_05` -> `fung_vine_cut000`,
  `roof_FG_rock_07_0001_05` dark cap + clump - placement work that needs crops; left for a later pass.
