# Reskin deep review (saved for later)

Claude (Opus 5.5), 2026-11-30 17:20. Checked every replaced object in every exported room, reskinned to each of the
other styles. Mapping checked: `style-map.json` `d7cb213873f0` (Antigravity's v3 + fixes, unchanged since 16:37).
Read-only: nothing in the mapping was changed. This complements `ANTIGRAVITY-RESKIN-FIXES.md` (tint, tone, leftovers),
which covers colour; this file covers **shape, placement, gameplay readability and silhouettes**.

## Status after Antigravity's Round 3 (`c11496be06db`, 19:05): mostly NOT resolved

Antigravity's Round 3 worked from `ANTIGRAVITY-RESKIN-FIXES.md` (sections 10 + Round 3) and started from the same mapping
this review measured (`d7cb213873f0`); this file isn't mentioned in its entry. Re-measured with the same tools
(`editor/snap/deep-review-r3/`), counts before → after:

| # | finding | → Crossroads | → Greenpath | → Fog Canyon | status | owner |
|---|---|---|---|---|---|---|
| 1 | spikes/thorns get harmless pictures (hazard) | 0 → 1 → 1 | 107 → 107 → **0** | 926 → 926 → **5** | **fixed** (12-01): each spike/thorn kept as itself, toned to the target style (new "Keep …" rows at the top; self-toned rules allowed). Left: `spikes0002` (no picture saved, 3 objects), `dark_blob_02` (2) | done (Claude) |
| 2 | black silhouettes turned bright | 4,180 → 3,800 → **0** | 1,672 → 37 → **0** | 5,834 → 3,034 → **0** | **fixed in the engine** (20:00): a black object stays black whatever its rule's tint (mod `Reskin.Tinted`, editor preview, audit). Verified in game: 174/174 (Fungus1_01) and 71/71 (Fungus1_25) stay black | done (Claude) |
| 3 | terrain outlines lost (Tutorial_01 → FC, Fungus3_28 → GP, Cliffs_01 → GP) | | Cliffs_01 145 → **3**, Fungus3_28 76 → 39 | Tutorial_01 1,067 → 530 (rest mostly black silhouettes' size) | **fixed** (12-01): the outline strips whose replacement was distorted (wall_07/08, tut_wall, floor_stone, town/vil floors, Greenpath wall rocks, Cliffs edge, Fungus3_28 bubble walls…) kept as themselves, toned | done (Claude) |
| 4 | Greenpath thorn outlines → thin rock (`fung_FG_hanging_01`) | 2,794 → 2,794 | | | **open** | Antigravity |
| 5 | size/shape/shift/loose/outside | size 3,166 → 3,839 | size 2,188 → 4,338; loose 0 → 339 | size 2,586 → 6,233; shift 1,036 → 3,381; loose 348 → 1,625 | **worse** (new rules, below) | Antigravity |
| 6 | hue +95 maroon roofs | | | | fixed per Antigravity (not re-rendered here) | |
| 7 | animated sources | 2,150 → 2,218 | 631 → 631 | 2,672 → 3,081 | **fixed in the engine** (20:00): replaced animated objects get `ReskinKeep`, which puts the replacement back after the animation (own frames / pictures with a rule; cut stubs left alone). Verified in game after 10 s: 75/75 (Fungus1_01), 64/64 (Fungus1_25) show the replacement | done (Claude) |
| 8 | one source in several rows | | | | open (info) | Antigravity |

New regressions from Round 3 (rule: extra flagged objects, main rooms):
- `cd_FG_rock_20` → `fungd_rock_06_0001_a` (FC, size +1,402) and → `fung_new_0085_c` (GP, size +1,365): the silhouette fix
  swapped in much smaller/larger pictures (Tutorial_01, Fungus1_28, Cliffs_03).
- `fung_new_0128_01` → `fungd_plant_16_0001_Layer-2` (FC, shift +1,141), `fung_new_0132_Layer-237` → `fungd_rock_06_0003_a`
  (FC, shift +725) - Cliffs_03, Fungus1_06/10/22.
- `elev_chain` → `fungd_vine_01` (FC) / `fung_new_0114_Layer-268` (GP) and back (`fung_new_0114_Layer-268` → `elev_chain`, CR):
  ~300 each, shifted / outside the room (Crossroads_49, Cliffs_03, Fungus1_13/31).
- `light_effect_v02` ↔ `white_light` (all directions, ~500 size + 130 outside).
- Joined parts that float apart: `floor_stone_01` → `fungd_floor_01` (FC 426), `cd_big_roof_0006_01/0004_03/0000_07` → FC
  roofs (706), `cd_big_roof_0006_01` → `fungd_roof_vine_01_0004_a` (GP 339) - Grimm_Main_Tent, Crossroads_01/04/12, Cliffs_05.

Full per-rule lists of the new mapping: `editor/snap/deep-review-r3/geometry/reskin-geometry.md`. The sections below
describe the original findings (mapping `d7cb213873f0`).

## What was checked

- **Every object:** 143,134 replaced objects (→ Crossroads 41,593 · → Greenpath 35,669 · → Fog Canyon 65,872).
  - Each was measured on the *visible* part of its pictures: transparent margins trimmed, crop and joined parts included.
  - The positions are the editor's own placement, which matches the game within 0.01 units.
  - Tools: `--reskingeom` (new editor command) + `tools/reskin-geometry.py`.
- **Every room:** 228 room renders compared with the originals (`tools/reskin-roomdiff.py`): art lost to black, art in
  empty space, brightness.
- **By eye:** the flagged rooms below, annotated before/after with numbered boxes (`tools/reskin-annotate.py`).

Flags: **hazard** = a spike/thorn picture, or one that hurts, gets a harmless-looking picture; **silhouette** = a black
silhouette (renderer colour 0,0,0, often foreground) turned bright because the rule sets its own tint;
**on-hazard** = art centred on a thorn/spike/acid collider gets harmless art (check); **holes** = solid picture → see-through
one; **size** = visible area ×3+ or under ×0.3; **shape** = width or height ×2.2+ / under ×0.4; **shift** = moved by
more than half its size; **outside** = reaches 3+ units out of the room; **loose** = joined part not touching the rest;
**animated** = has an animation component that may put its own picture back.

## Main findings, most serious first

1. **Spikes become harmless-looking rock (gameplay).** → Fog Canyon: Crossroads `spikes0000/0001/spikes_still` →
   `fungd_rock_06_0000_a` (807 objects) and `cd_spikes_BG` → `fungd_rock_07_0002_Layer-2` (91). The spikes still hurt.
   Seen in Crossroads_22: the white spike pit becomes rounded rock mounds that look like safe floor. Also King's Pass,
   Cliffs_02/04, Fungus1_28/35. → Greenpath: `cd_spikes_BG` → `fungd_rock_03_0001_Layer-1` (82), `927-2@2x` (thorns) →
   vines (23). Fix: map spikes to spike/thorn pictures only (Fog Canyon has no spikes of its own, so this needs Codex art
   or a toned Crossroads/Greenpath spike).
2. **Black silhouettes turned bright (11,686 objects).** Rules with an explicit `tint` override the object's colour, so
   foreground silhouettes (tint 0,0,0) turn bright:
   - `simple_grass0000` → `grass1_idle_00000` makes white fern grass in front of the play area (Fungus1_21/25/32).
   - `fung_new_0133_Layer-236` → Mines rock (2,868) / royal garden plants (2,237).
   - `cd_FG_rock_20` → `fung_new_0086_a` (1,201) and `fungd_rock_06_0001_a` (1,238).

   `tools/reskin-audit.py` doesn't see this: the shown colour equals the target's own colour. Fix: the mod/editor could
   keep a black renderer colour when the source is a silhouette (engine side, Claude), or the cell uses no `tint`.
3. **Terrain outlines lost (walkable shapes unreadable).**
   - **King's Pass → Fog Canyon:** the light edge pieces (`wall_07*`, `wall_08*`, `tut_wall_*`, 70+26+…) become bubble
     clusters; the walls, floors and stair steps lose their edges. The room comparison puts Tutorial_01 at 59% of the
     art lost going to Greenpath.
   - **Fungus3_28 → Greenpath / Crossroads:** the bubble-wall outlines become big black blobs and trunks, and the
     corridors are no longer readable. Its bubbles go to `stagdoor_0002…` building panels (×4.6 area) and
     `FG_eggs_07` (×6.9, shifted).
   - **Cliffs_01 → Greenpath:** cliff faces `cliffs_layered_05/03/04_*` → `fung_new_0085/0086` cover under a third of
     the area, so the cliff becomes mostly black.
4. **Thorn corridors lose their danger look.** In Fungus1_09/13/14/15, Fungus3_03 → Crossroads, the orange thorn
   outlines (`fung_FG_hanging_01` → `roof_FG_rock_08_0000_06`: 2,794 objects at ×0.16 area, 132 over thorn colliders)
   become thin blue rock streaks. Acid-pool backgrounds `fung_acid_BG_*` become rubble and eggs (on-hazard, check).
5. **Size/shape mismatches.** Worst: `fog_canyon_plants_0012/0000_6` → `stalactite_01` (×0.1), `FC_set__0015_fog-canyon-roof` →
   `roof_FG_rock_08_0005_01` (×0.18), `thorn_mid_back` → `spikes0001`, `grass_03_idle0000` → `grass3_idle_00000` (×2.8
   tall). Full lists below.
6. **Hue +95 roofs:** in → Fog Canyon, Crossroads_08's roofs come out as dark maroon curtains (also in the v3 review).
   Mottled grey wall fill (`FC_set__0016…`) covers the Crossroads stone edges, and dark round bubble blobs hang in open
   passages.
7. **Animated objects (5,453, check in the game).** Grass, vines and spikes with `Animator`/`GrassSpriteBehaviour`: if the
   animation sets the sprite, the original picture comes back (or flickers). Antigravity's screenshot
   `editor/snap/v3-reskin-audit/ingame/v3_GP_to_CR_Fungus1_01.png` doesn't settle it. Needs an in-game look at grass in a
   reskinned room (engine side, Claude).
8. **One source in several rows (info).** 191/158/203 sources appear in more than one row that has a target picture.
   Only the first row is used, for example `fungd_rock_06_0002_a` in 31 rows. Intended many-to-one maps are fine one way, but
   the reverse direction silently ignores all rows except the first.

Not a problem: no missing pictures; "outside" and "loose" are few (≤350) and mostly large background pieces.

## Files (git-ignored, `editor/snap/deep-review/`)

- `geometry/reskin-geometry.md` + `.json`: every flagged rule and every flagged object, with world boxes.
- `roomdiff/reskin-roomdiff.md` + `.json`: every room in every direction. `worst_{CR,GP,FC}.png` contact sheets.
- `annotated/STYLE_ROOM.png`: before (red = original) / after (yellow = replacement), numbered per rule, for
  Fungus3_28, Fungus1_09/_Slug/_22/_11 → CR; Tutorial_01, Cliffs_01, Fungus3_28, Fungus1_28, Crossroads_36 → GP;
  Tutorial_01, Fungus1_28, Cliffs_01, Crossroads_36, Fungus1_20_v02 → FC. Plus the crops `spikes_cr22_fc.png`,
  `zoom_tut_fc.png`, `zoom_f109_cr.png`, `roomdiff/z_*.png`.
- `{orig,CR,GP,FC}/ROOM.png`: all renders; `report/reskin-audit.md`: the tint/tone audit of the same mapping.

To re-run on a newer mapping:

```
tools/reskin-audit.sh style-map.json editor/snap/RUN --render        # fixtures + renders (~70 min)
EXE=editor/HallownestEditor/bin/Release/net9.0-windows/HallownestEditor.exe
for k in CR GP FC; do F=$(wslpath -w editor/snap/RUN/fx_$k); $EXE --reskingeom "$F\\geom.json" --edits "$F\\editor-edits.json"; done
python.exe -I tools/reskin-geometry.py EXPORT editor/snap/RUN editor/snap/RUN/geometry
python.exe -I tools/reskin-roomdiff.py editor/snap/RUN editor/snap/RUN/roomdiff
python.exe -I tools/reskin-annotate.py EXE editor/snap/RUN editor/snap/RUN/geometry/reskin-geometry.json OUT CR ROOM...
```
(Windows paths for python.exe: `wslpath -w`; Python is `C:\Users\ma\AppData\Local\Programs\Python\Python311`.)

## Per direction: top rules per flag

### → Crossroads

41,593 replaced objects in 49 flagged rooms. Flags: silhouette 4,180, on-hazard 1,064, holes 130, size 3,166, shape 527, shift 138, outside 78, loose 47, animated 2,150

**silhouette** — top rules:

| source → target (row) | objects | main rooms |
|---|---|---|
| `fung_new_0133_Layer-236` → `Mines_Layered_0021_a` (Extra fung_new_0133_Laye) | 2868 | Fungus1_13, Fungus1_07, Fungus1_31, Fungus1_21 |
| `simple_grass0000` → `grass1_idle_00000` (Plant Z) | 905 | Fungus1_21, Fungus1_25, Fungus1_32, Fungus1_30 |
| `fung_new_0132_Layer-237` → `BG_egg_07_0006_Layer-5` (Decoration S) | 117 | Fungus1_10, Fungus1_30, Fungus1_21, Fungus1_02 |
| `fungd_spikes_09_FG` → `cd_spikes_BG` (Spikes X) | 106 | Fungus1_09, Fungus1_14, Fungus1_15, Fungus1_30 |
| `fung_big_roof_0001_a` → `cd_big_roof_0001_06` (Roof AV) | 38 | Fungus1_34, Fungus1_08, Fungus3_03, Fungus3_24 |
| `fung_new_0114_Layer-268` → `cd_chain` (Pillar AQ) | 31 | Fungus1_01, Fungus1_01b, Fungus1_16_alt |
| `fungd_spikes_08` → `cd_spikes_BG` (Spikes W) | 28 | Fungus1_09, Fungus1_13, Fungus3_24 |
| `fung_big_roof_0000_a` → `cd_big_roof_0004_03` (Roof AU) | 17 | Fungus1_06, Fungus3_47, Fungus1_10, Fungus1_26 |

**on-hazard** — top rules:

| source → target (row) | objects | main rooms |
|---|---|---|
| `fung_new_0133_Layer-236` → `Mines_Layered_0021_a` (Extra fung_new_0133_Laye) | 175 | Fungus1_09, Fungus1_13, Fungus3_03, Fungus1_30 |
| `fung_FG_hanging_01` → `roof_FG_rock_08_0000_06` (Plant B) | 132 | Fungus1_09, Fungus1_14, Fungus1_15, Fungus3_03 |
| `fung_acid_BG_04_0002_a` → `rocks_FG_02` (Water A) | 131 | Fungus1_Slug, Fungus3_28, Fungus3_24, Fungus1_13 |
| `fung_acid_BG_05` → `cliffs_layered_03_0002_a` (Water B) | 57 | Fungus1_Slug, Fungus1_26, Fungus1_12, Fungus3_44 |
| `fung_acid_BG_02_0002_a` → `FG_eggs_09_0001_05` (Water AQ) | 51 | Fungus1_13, Fungus1_07, Fungus1_02, Fungus1_01 |
| `fung_acid_BG_02_0000_a` → `egg_pile_0001_06` (Water G) | 40 | Fungus1_01, Fungus1_13, Fungus1_11, Fungus1_02 |
| `fung_acid_BG_06` → `cliffs_layered_04_0001_a` (Water I) | 40 | Fungus3_24, Fungus1_02, Fungus1_07, Fungus3_44 |
| `fung_acid_BG_02_0001_a` → `FG_eggs_10_0002_03` (Water AP) | 39 | Fungus1_13, Fungus1_11, Fungus1_17, Fungus1_02 |

**holes** — top rules:

| source → target (row) | objects | main rooms |
|---|---|---|
| `slug_floor` → `floor_FG_rock_05_0002_02` (Floor DZ) | 97 | Fungus1_Slug, Fungus1_26 |
| `fung_new_0135_Layer-234` → `FG_eggs_10_0000_05` (Plant GB) | 19 | Fungus1_34, Fungus1_10 |
| `fungd_rock_07_0000_Layer-1` → `floor_FG_rock_05_0002_02` (Floor AT) | 9 | Fungus1_11, Fungus3_02, Fungus3_27, Fungus3_25b |
| `fung_new_0071_Layer-277` → `pole_10` (Plant AB) | 3 | Fungus1_26, Fungus1_22 |
| `green_path_lore_tabs_0001_3` → `FG_eggs_09_0001_05` (Floor DV) | 2 | Fungus1_13, Fungus1_32 |

**size** — top rules:

| source → target (row) | objects | main rooms |
|---|---|---|
| `fung_FG_hanging_01` → `roof_FG_rock_08_0000_06` (Plant B) | 2794 | Fungus1_09, Fungus1_22, Fungus1_13, Fungus1_11 |
| `FC_set__0012_1` → `FG_eggs_07_0000_05` (Decoration AW) | 97 | Fungus3_28 |
| `fog_canyon_plants_0012_1` → `stalactite_01` (Native fog_canyon_plants_) | 54 | Fungus3_26, Fungus3_28, Fungus3_25, Fungus3_27 |
| `FC_set__0015_fog-canyon-roof` → `roof_FG_rock_08_0005_01` (Roof F) | 38 | Fungus3_26, Fungus3_25, Fungus3_28, Fungus3_25b |
| `bubble_mid_set_0001_3` → `stagdoor_0002_Color-Balance-1-copy-7` (Building U) | 37 | Fungus3_28 |
| `thorn_mid_back` → `spikes0001` (Spikes AD) | 29 | Fungus1_14, Fungus3_03 |
| `fog_canyon_plants_0000_6` → `stalactite_01` (Fog D) | 27 | Fungus3_28, Fungus3_26, Fungus3_27, Fungus3_25b |
| `BG_vines_0016_b` → `cd_big_roof_0000_07` (Plant CU) | 13 | Fungus1_10, Fungus3_01, Fungus3_02, Fungus1_08 |

**shape** — top rules:

| source → target (row) | objects | main rooms |
|---|---|---|
| `grass_03_idle0000` → `grass3_idle_00000` (Plant W) | 217 | Fungus1_22, Fungus1_21, Fungus1_13, Fungus1_19 |
| `fungd_roof_vine_02_0001_a` → `roof_FG_rock_08_0000_06` (Roof AZ) | 118 | Fungus1_09, Fungus1_01, Fungus1_19, Fungus1_05 |
| `fungd_vine_09_0000_a` → `roof_FG_rock_07_0002_04` (Roof M) | 31 | Fungus1_30, Fungus3_02, Fungus3_44, Fungus1_11 |
| `fung_fence_02` → `fence_01` (Plant DK) | 25 | Fungus1_01, Fungus1_01b, Fungus3_30, Fungus1_36 |
| `fungd_vine_10` → `cd_lift_cords` (Building AB) | 22 | Fungus3_44, Fungus1_08, Fungus3_01, Fungus3_30 |
| `BG_vines_0019_b` → `cd_big_roof_0006_01` (Plant CX) | 13 | Fungus1_10, Fungus3_01, Fungus1_19, Fungus3_02 |
| `fungd_plant_07` → `FG_eggs_07_0000_06` (Decoration BJ) | 12 | Fungus1_22, Fungus1_05, Fungus1_03, Fungus1_10 |
| `BG_vines_0024_a` → `Mines_Layered_0019_a` (Plant DC) | 12 | Fungus1_11, Fungus1_05, Fungus1_08, Fungus1_31 |

**shift** — top rules:

| source → target (row) | objects | main rooms |
|---|---|---|
| `FC_set__0012_1` → `FG_eggs_07_0000_05` (Decoration AW) | 97 | Fungus3_28 |
| `bubble_mid_set_0001_3` → `stagdoor_0002_Color-Balance-1-copy-7` (Building U) | 37 | Fungus3_28 |
| `BG_vines_0000_h` → `cd_chain` (Plant CJ) | 4 | Fungus1_10, Fungus1_19, Fungus3_02 |

**outside** — top rules:

| source → target (row) | objects | main rooms |
|---|---|---|
| `station_BG` → `Mines_Layered_0020_a` (Extra station_BG) | 23 | Fungus3_47, Fungus3_01, Fungus3_02, Fungus3_30 |
| `BG_bush_set` → `Mines_Layered_0020_a` (Extra BG_bush_set) | 9 | Fungus1_31, Fungus3_34, Fungus1_01b, Fungus1_14 |
| `fog_canyon_FG` → `roof_FG_rock_07_0001_05` (Roof U) | 8 | Fungus3_25, Fungus3_25b, Fungus3_28 |
| `fungd_spikes_0_0003_b` → `cd_spikes_BG` (Spikes N) | 5 | Fungus1_15 |
| `bubble_mid_set_0001_3` → `stagdoor_0002_Color-Balance-1-copy-7` (Building U) | 5 | Fungus3_28 |
| `Spike_BGs_0002_Layer-35` → `cd_spikes_BG` (Spikes AA) | 4 | Fungus1_15, Fungus1_09, Fungus1_14 |
| `FC_set__0017_fog_canyon_wall_01_mid` → `cd_bone_wall_0005_01` (Wall BK) | 4 | Fungus3_26 |
| `fung_new_0021_Layer-327` → `Mines_Layered_0020_a` (Plant DU) | 3 | Fungus1_17, Fungus1_02 |

**loose** — top rules:

| source → target (row) | objects | main rooms |
|---|---|---|
| `BG_vines_0017_b` → `roof_FG_rock_07_0003_03` (Plant CV) | 14 | Fungus1_10, Fungus3_01, Fungus1_19, Fungus3_02 |
| `fung_new_0108_Layer-252` → `floor_rubble_01` (Plant FI) | 11 | Fungus1_32, Fungus1_21, Fungus1_20_v02, Fungus1_19 |
| `fung_new_0107_Layer-253` → `egg_pile_0001_06` (Plant FH) | 9 | Fungus1_31, Fungus1_21, Fungus1_32, Fungus1_04 |
| `fung_new_0095_Layer-262` → `roof_FG_rock_07_0001_05` (Plant EZ) | 4 | Fungus1_13 |
| `fung_new_0028_Layer-320` → `tut_BG_set_01_0003_02` (Plant DY) | 3 | Fungus1_Slug, Fungus1_26 |
| `fung_new_0082_Layer-271` → `roof_FG_rock_07_0003_03` (Plant JN) | 2 | Fungus3_47 |
| `fung_new_0119_Layer-247` → `FG_eggs_02_0000_04` (Plant FR) | 1 | Fungus1_04 |
| `fung_new_0117_Layer-265` → `FG_eggs_10_0004_01` (Plant FP) | 1 | Fungus1_04 |

**animated** — top rules:

| source → target (row) | objects | main rooms |
|---|---|---|
| `simple_grass0000` → `grass1_idle_00000` (Plant Z) | 1131 | Fungus1_13, Fungus1_22, Fungus1_11, Fungus1_31 |
| `fung_vine_cut000` → `roof_FG_rock_08_0001_05` (Plant F) | 492 | Fungus1_13, Fungus1_22, Fungus1_21, Fungus1_06 |
| `grass_03_idle0000` → `grass3_idle_00000` (Plant W) | 237 | Fungus1_22, Fungus1_21, Fungus1_19, Fungus1_25 |
| `grass_02_idle0000` → `grass4_idle_00000` (Plant X) | 161 | Fungus1_21, Fungus1_22, Fungus1_13, Fungus1_06 |
| `grass_01_idle0000` → `grass2_idle_00000` (Plant U) | 111 | Fungus1_01, Fungus1_01b, Fungus1_07, Fungus1_22 |
| `simple_grass0007` → `grass1_idle_00000` (Plant JD) | 10 | Fungus1_05, Fungus1_03, Fungus1_29, Fungus1_01 |
| `grass_03_idle0007` → `grass3_idle_00000` (Plant IZ) | 2 | Fungus1_02, Fungus1_22 |
| `grass_01_idle0007` → `grass2_idle_00000` (Plant IX) | 2 | Fungus1_03, Fungus1_05 |

Rooms that changed most (whole-room render comparison): Fungus1_21 (lost 49%, new 5%, brightness ×1.23); Fungus1_25 (lost 26%, new 2%, brightness ×1.58); Fungus3_28 (lost 31%, new 2%, brightness ×0.55); Fungus1_34 (lost 27%, new 1%, brightness ×1.47); Fungus1_32 (lost 42%, new 4%, brightness ×1.06); Fungus3_44 (lost 36%, new 3%, brightness ×0.82); Fungus1_14 (lost 36%, new 3%, brightness ×1.18); Fungus1_19 (lost 26%, new 2%, brightness ×1.3)

### → Greenpath

35,669 replaced objects in 71 flagged rooms. Flags: hazard 107, silhouette 1,672, on-hazard 240, holes 536, size 2,188, shape 660, shift 956, outside 104, animated 631

**hazard** — top rules:

| source → target (row) | objects | main rooms |
|---|---|---|
| `cd_spikes_BG` → `fungd_rock_03_0001_Layer-1` (Spikes C) | 82 | Cliffs_04, Tutorial_01, Fungus1_28, Crossroads_25 |
| `927-2@2x` → `fungd_vine_02_0001_Layer-4` (Object R) | 23 | Tutorial_01, Fungus1_28, Crossroads_33, Crossroads_08 |
| `dark_blob_02` → `fungd_rock_01_0002_a` (Black fill R) | 2 | Crossroads_22 |

**silhouette** — top rules:

| source → target (row) | objects | main rooms |
|---|---|---|
| `cd_FG_rock_20` → `fung_new_0086_a` (Rock A) | 1201 | Tutorial_01, Fungus1_28, Crossroads_37, Crossroads_42 |
| `cd_big_roof_0006_01` → `fungd_roof_vine_01_0004_a` (Roof G) | 71 | Cliffs_05, Crossroads_12, Crossroads_37, Crossroads_40 |
| `cd_big_roof_0004_03` → `fungd_roof_vine_01_0001_a` (Roof H) | 50 | Crossroads_16, Crossroads_31, Crossroads_43, Crossroads_39 |
| `tut_wall_r_0003_03` → `fungd_wall_rock_03_0003_a` (Wall Y) | 28 | Cliffs_06, Crossroads_52, Tutorial_01 |
| `cliffs_layered_07_0000_a` → `fung_new_0125_Layer-242` (Wall V) | 25 | Cliffs_01, Cliffs_04 |
| `cd_wall_01` → `fungus_stone_short_wall` (Wall D) | 24 | Cliffs_03, Crossroads_07, Crossroads_10, Crossroads_47 |
| `cd_FG_bone_08` → `fung_new_0129_Layer-240` (Decoration R) | 21 | Crossroads_25, Crossroads_36, Crossroads_09 |
| `cliffs_layered_07_0002_a` → `fung_new_0125_Layer-242` (Wall W) | 16 | Cliffs_04, Cliffs_05 |

**on-hazard** — top rules:

| source → target (row) | objects | main rooms |
|---|---|---|
| `cd_FG_rock_20` → `fung_new_0086_a` (Rock A) | 19 | Tutorial_01, Crossroads_13, Crossroads_21, Crossroads_33 |
| `roof_FG_rock_08_0001_05` → `fungd_roof_vine_02_0006_a` (Roof B) | 14 | Crossroads_12, Fungus1_28, Crossroads_08, Crossroads_13 |
| `roof_FG_rock_08_0002_04` → `fungd_roof_vine_02_0005_a` (Roof C) | 10 | Crossroads_12, Fungus1_28, Tutorial_01 |
| `cliffs_layered_05_0001_a` → `fung_new_0086_a` (Wall E) | 9 | Cliffs_04, Cliffs_02 |
| `roof_FG_rock_08_0004_02` → `fungd_roof_vine_01_0001_a` (Roof D) | 9 | Crossroads_12, Crossroads_13, Tutorial_01 |
| `roof_FG_rock_08_0000_06` → `fungd_vine_02_0001_Layer-4` (Roof E) | 8 | Crossroads_12, Fungus1_28, Crossroads_13 |
| `roof_FG_rock_08_0005_01` → `fungd_roof_vine_01_0004_a` (Roof F) | 8 | Crossroads_12, Fungus1_28 |
| `Mines_Layered_0021_a` → `fung_new_0133_Layer-236` (Extra fung_new_0133_Laye) | 8 | Crossroads_22, Crossroads_42 |

**holes** — top rules:

| source → target (row) | objects | main rooms |
|---|---|---|
| `Mines_Layered_0019_a` → `fung_new_0087_a` (Background H) | 134 | Crossroads_50, Crossroads_07, Crossroads_14, Crossroads_01 |
| `cliffs_layered_03_0001_a` → `fung_new_0086_a` (Wall AF) | 107 | Cliffs_01, Cliffs_02, Cliffs_04, Cliffs_05 |
| `cliffs_layered_04_0001_a` → `fung_new_0086_a` (Wall BI) | 42 | Cliffs_01, Cliffs_02 |
| `cd_bone_wall_0005_01` → `fung_new_0087_a` (Wall BK) | 39 | Crossroads_36, Crossroads_25, Crossroads_09 |
| `fog_canyon_bush_mid` → `fung_new_0086_a` (Decoration AB) | 39 | Fungus3_25, Fungus3_26, Fungus3_28, Crossroads_35 |
| `BG_bone_05` → `fung_new_0090_d` (Decoration Q) | 28 | Crossroads_25, Crossroads_31, Crossroads_12, Crossroads_22 |
| `orb_set_0004_17` → `fung_new_0087_a` (Light I) | 27 | Crossroads_02, Crossroads_13, Tutorial_01, Crossroads_01 |
| `BG_egg_07_0005_Layer-0_0` → `fung_new_0090_d` (Decoration X) | 24 | Crossroads_04, Crossroads_19, Crossroads_47, Crossroads_27 |

**size** — top rules:

| source → target (row) | objects | main rooms |
|---|---|---|
| `roof_FG_rock_08_0005_01` → `fungd_roof_vine_01_0004_a` (Roof F) | 608 | Crossroads_42, Fungus1_28, Crossroads_12, Crossroads_50 |
| `cliffs_layered_05_0001_a` → `fung_new_0086_a` (Wall E) | 367 | Cliffs_01, Cliffs_02, Cliffs_04, Cliffs_05 |
| `cliffs_layered_05_0000_a` → `fung_new_0085_c` (Wall L) | 256 | Cliffs_01, Cliffs_02, Cliffs_04, Cliffs_05 |
| `roof_FG_rock_07_0005_01` → `fungd_roof_vine_01_0001_a` (Roof N) | 149 | Crossroads_12, Crossroads_04, Crossroads_42, Crossroads_46 |
| `tut_wall_r_0003_03` → `fungd_wall_rock_03_0003_a` (Wall Y) | 140 | Tutorial_01, Cliffs_06, Crossroads_52, Town |
| `FC_set__0012_1` → `fungd_rock_03_0003_Layer-3` (Decoration AW) | 97 | Fungus3_28 |
| `tut_wall_l_0000s_0000_Color-Balance-1-copy-9` → `fungd_wall_rock_03_0000_a` (Wall AN) | 78 | Fungus1_28, Tutorial_01, Crossroads_37 |
| `tut_wall_r_0001_05` → `fungd_wall_rock_03_0001_a` (Wall AT) | 65 | Tutorial_01, Cliffs_06, Crossroads_52, Town |

**shape** — top rules:

| source → target (row) | objects | main rooms |
|---|---|---|
| `floor_stone_01` → `floor_layered_0002_02_green` (Floor G) | 419 | Crossroads_06, Crossroads_37, Crossroads_02, Crossroads_04 |
| `grass3_idle_00000` → `grass_03_idle0000` (Plant W) | 105 | Tutorial_01, Crossroads_08, Crossroads_09, Crossroads_19 |
| `floor_stone_02` → `fung_floor_03` (Floor R) | 78 | Crossroads_18, Crossroads_19, Crossroads_13, Crossroads_36 |
| `weight_01` → `fung_new_0078_Layer-275` (Object T) | 20 | Crossroads_07, Cliffs_03 |
| `FG_eggs_11_0000_04` → `fungd_plant_08` (Decoration AI) | 12 | Crossroads_05, Crossroads_01, Crossroads_16, Crossroads_1a_custom |
| `fungd_rock_07_0000_Layer-1` → `fung_floor1_0000_Layer-1` (Floor AT) | 8 | Fungus3_02, Fungus3_27, Fungus3_01, Fungus3_03 |
| `FG_eggs_07_0000_06` → `fungd_plant_07` (Decoration BJ) | 6 | Crossroads_10, Crossroads_21, Crossroads_46, Crossroads_47 |
| `fog_canyon_plants_0012_1` → `fung_new_0114_Layer-268` (Native fog_canyon_plants_) | 6 | Fungus3_25, Fungus3_26, Fungus3_28 |

**shift** — top rules:

| source → target (row) | objects | main rooms |
|---|---|---|
| `roof_FG_rock_08_0005_01` → `fungd_roof_vine_01_0004_a` (Roof F) | 600 | Crossroads_42, Fungus1_28, Crossroads_12, Crossroads_50 |
| `FC_set__0012_1` → `fungd_rock_03_0003_Layer-3` (Decoration AW) | 97 | Fungus3_28 |
| `tut_wall_l_0000s_0003_Color-Balance-1-copy-3` → `fungd_wall_rock_03_0001_a` (Wall AV) | 59 | Fungus1_28, Tutorial_01, Crossroads_37 |
| `tut_wall_r_0002_04` → `fungd_wall_rock_03_0002_a` (Wall BB) | 51 | Tutorial_01, Cliffs_06, Crossroads_52 |
| `bubble_mid_set_0001_3` → `stagdoor_0002_Color-Balance-1-copy-7` (Building U) | 37 | Fungus3_28 |
| `tut_wall_r_0004_02` → `fung_new_0085_c` (Wall BQ) | 36 | Tutorial_01, Crossroads_52, Cliffs_06, Town |
| `cd_bone_wall_0004_02` → `fung_bg_rocks_full_01` (Wall BN) | 36 | Crossroads_36, Crossroads_25, Crossroads_09 |
| `FG_eggs_11_0000_04` → `fungd_plant_08` (Decoration AI) | 20 | Crossroads_01, Crossroads_08, Crossroads_05, Crossroads_16 |

**outside** — top rules:

| source → target (row) | objects | main rooms |
|---|---|---|
| `FC_set__0015_fog-canyon-roof` → `fungd_roof_vine_01_0004_a` (Roof F) | 27 | Fungus3_26, Fungus3_28, Fungus3_25b, Fungus3_25 |
| `cliffs_layered_05_0001_a` → `fung_new_0086_a` (Wall E) | 16 | Cliffs_04 |
| `fog_canyon_FG` → `fungd_rock_03_0003_Layer-3` (Roof U) | 12 | Fungus3_25, Fungus3_28, Fungus3_25b, Fungus3_27 |
| `cd_lift_cords` → `fung_new_0079_Layer-274` (Building AB) | 10 | Crossroads_33, Crossroads_07 |
| `FC_set__0017_fog_canyon_wall_01_mid` → `fung_new_0087_a` (Wall BK) | 5 | Fungus3_26 |
| `bubble_mid_set_0001_3` → `stagdoor_0002_Color-Balance-1-copy-7` (Building U) | 5 | Fungus3_28 |
| `BG_bone_02` → `fung_new_0087_a` (Decoration CJ) | 4 | Crossroads_39a_custom, Crossroads_39 |
| `BG_egg_07_0004_Layer-6` → `fung_new_0085_c` (Decoration N) | 3 | Crossroads_47, Crossroads_04 |

**animated** — top rules:

| source → target (row) | objects | main rooms |
|---|---|---|
| `grass2_idle_00000` → `grass_01_idle0000` (Plant U) | 179 | Crossroads_02, Crossroads_19, Crossroads_40, Crossroads_42 |
| `grass3_idle_00000` → `grass_03_idle0000` (Plant W) | 101 | Tutorial_01, Crossroads_08, Crossroads_09, Crossroads_19 |
| `grass4_idle_00000` → `grass_02_idle0000` (Plant X) | 99 | Crossroads_03, Tutorial_01, Crossroads_37, Crossroads_40 |
| `grass5_idle_00000` → `grass_03_idle0000` (Plant Y) | 87 | Crossroads_04, Crossroads_01, Crossroads_02, Crossroads_08 |
| `grass1_idle_00000` → `simple_grass0000` (Plant Z) | 81 | Tutorial_01, Crossroads_04, Crossroads_19, Crossroads_27 |
| `02004` → `simple_grass0000` (Object L) | 28 | Town |
| `01000` → `grass_02_idle0000` (Object W) | 18 | Town |
| `03005` → `grass_03_idle0000` (Object AJ) | 9 | Town |

Rooms that changed most (whole-room render comparison): Crossroads_25 (lost 28%, new 6%, brightness ×1.73); Crossroads_08 (lost 44%, new 4%, brightness ×1.36); Tutorial_01 (lost 59%, new 3%, brightness ×0.93); Cliffs_06 (lost 28%, new 1%, brightness ×1.63); Crossroads_37 (lost 39%, new 3%, brightness ×1.32); Cliffs_03 (lost 52%, new 1%, brightness ×0.89); Crossroads_43 (lost 33%, new 3%, brightness ×1.34); Fungus3_28 (lost 28%, new 3%, brightness ×0.6)

### → Fog Canyon

65,872 replaced objects in 92 flagged rooms. Flags: hazard 926, silhouette 5,834, on-hazard 901, holes 1,671, size 2,586, shape 4,120, shift 1,036, outside 78, loose 348, animated 2,672

**hazard** — top rules:

| source → target (row) | objects | main rooms |
|---|---|---|
| `spikes0001` → `fungd_rock_06_0000_a` (Spikes A) | 577 | Cliffs_04, Fungus1_35, Cliffs_02, Tutorial_01 |
| `spikes0000` → `fungd_rock_06_0000_a` (Spikes B) | 168 | Crossroads_21, Crossroads_25, Crossroads_12, Fungus1_28 |
| `cd_spikes_BG` → `fungd_rock_07_0002_Layer-2` (Spikes C) | 91 | Cliffs_04, Tutorial_01, Fungus1_28, Fungus1_34 |
| `spikes_still` → `fungd_rock_06_0000_a` (Spikes D) | 62 | Fungus1_28, Fungus1_06 |
| `927-2@2x` → `fungd_wall_02` (Object R) | 23 | Tutorial_01, Fungus1_28, Crossroads_33, Crossroads_08 |
| `spikes0002` → `FC_set__0013_ee` (Spikes E) | 3 | Crossroads_21, Fungus1_35 |
| `dark_blob_02` → `fungd_rock_07_0000_Layer-1` (Black fill R) | 2 | Crossroads_22 |

**silhouette** — top rules:

| source → target (row) | objects | main rooms |
|---|---|---|
| `fung_new_0133_Layer-236` → `royal_garden_BG_plants` (Decoration I) | 2237 | Fungus1_13, Fungus1_07, Fungus1_31, Fungus1_21 |
| `cd_FG_rock_20` → `fungd_rock_06_0001_a` (Rock A) | 1238 | Tutorial_01, Fungus1_28, Crossroads_37, Crossroads_42 |
| `simple_grass0000` → `fungd_plant_17_0006_a` (Plant Z) | 772 | Fungus1_21, Fungus1_25, Fungus1_32, Fungus1_30 |
| `fung_new_0128_01` → `fungd_plant_16_0001_Layer-2` (Decoration W) | 333 | Fungus1_06, Fungus1_09, Fungus1_11, Fungus1_22 |
| `fung_new_0126_03` → `fungd_plant_17_0002_a` (Decoration T) | 234 | Fungus1_31, Fungus1_22, Fungus1_21, Fungus1_05 |
| `spikes0001` → `fungd_rock_06_0000_a` (Spikes A) | 185 | Crossroads_22, Fungus1_35, Cliffs_02, Cliffs_04 |
| `fung_new_0127_02` → `fungd_plant_17_0004_a` (Decoration AD) | 145 | Fungus1_11, Fungus1_31, Fungus1_09, Fungus3_34 |
| `fung_new_0132_Layer-237` → `fungd_wall_08` (Decoration S) | 114 | Fungus1_10, Fungus1_30, Fungus1_21, Fungus1_02 |

**on-hazard** — top rules:

| source → target (row) | objects | main rooms |
|---|---|---|
| `fung_new_0133_Layer-236` → `royal_garden_BG_plants` (Decoration I) | 124 | Fungus1_09, Fungus1_13, Fungus1_30, Fungus1_17 |
| `fung_acid_BG_04_0002_a` → `fungd_plant_17_0005_a` (Water A) | 91 | Fungus1_Slug, Crossroads_35, Fungus1_13, Crossroads_11_alt |
| `fung_acid_BG_02_0002_a` → `royal_garden_BG_plants` (Water AQ) | 51 | Fungus1_13, Fungus1_07, Fungus1_02, Fungus1_01 |
| `fung_acid_BG_02_0000_a` → `fungd_plant_15_0003_a` (Water G) | 43 | Fungus1_01, Fungus1_13, Fungus1_11, Fungus1_02 |
| `fung_acid_BG_02_0001_a` → `fungd_plant_16_0001_Layer-2` (Water AP) | 39 | Fungus1_13, Fungus1_11, Fungus1_17, Fungus1_02 |
| `fung_acid_BG_02_0003_a` → `fungd_plant_17_0002_a` (Water AR) | 35 | Fungus1_07, Fungus1_13, Fungus1_02, Fungus1_01 |
| `fung_acid_BG_06` → `fungd_plant_16_0000_Layer-1` (Water I) | 34 | Crossroads_35, Fungus1_02, Fungus1_07, Fungus1_11 |
| `fung_acid_BG_04_0004_a` → `fungd_plant_17_0005_a` (Water E) | 31 | Crossroads_35, Fungus1_01, Fungus1_02, Fungus1_26 |

**holes** — top rules:

| source → target (row) | objects | main rooms |
|---|---|---|
| `fung_mid_bush` → `fungd_plant_17_0000_a` (Background BS) | 248 | Fungus1_01b, Fungus1_13, Fungus1_02, Fungus1_07 |
| `cliffs_layered_07_0000_a` → `bubble_mid_set_0000_4` (Wall V) | 124 | Cliffs_01, Cliffs_04, Cliffs_02, Cliffs_05 |
| `fungd_wall_rock_03_0003_a` → `fungd_plant_17_0002_a` (Wall J) | 106 | Fungus1_32, Fungus1_13, Fungus1_05, Fungus1_07 |
| `cliffs_layered_02_0003_a` → `bubble_mid_set_0000_4` (Wall AM) | 80 | Cliffs_01, Cliffs_02, Cliffs_04, Cliffs_05 |
| `cliffs_layered_07_0005_a` → `fungd_wall_08` (Wall Z) | 79 | Cliffs_01, Cliffs_04, Cliffs_02, Cliffs_05 |
| `cliffs_layered_03_0004_a` → `bubble_mid_set_0000_4` (Wall AL) | 77 | Cliffs_02, Cliffs_01, Cliffs_04, Cliffs_05 |
| `cliffs_layered_02_0001_a` → `bubble_mid_set_0000_4` (Wall AO) | 75 | Cliffs_01, Cliffs_02, Cliffs_04, Cliffs_05 |
| `tut_BG_set_01_0003_02` → `fungd_plant_15_0002_a` (Background R) | 70 | Tutorial_01, Fungus1_28, Crossroads_13, Crossroads_37 |

**size** — top rules:

| source → target (row) | objects | main rooms |
|---|---|---|
| `roof_FG_rock_08_0000_06` → `fungd_vine_08` (Roof E) | 675 | Crossroads_42, Fungus1_20_v02, Fungus1_28, Crossroads_50 |
| `roof_FG_rock_08_0005_01` → `FC_set__0015_fog-canyon-roof` (Roof F) | 659 | Crossroads_42, Fungus1_20_v02, Fungus1_28, Crossroads_12 |
| `roof_FG_rock_07_0005_01` → `FC_set__0015_fog-canyon-roof` (Roof N) | 161 | Fungus1_20_v02, Crossroads_12, Crossroads_04, Crossroads_42 |
| `tut_wall_r_0003_03` → `fungd_rock_06_0004_a` (Wall Y) | 140 | Tutorial_01, Cliffs_06, Crossroads_52, Town |
| `tut_wall_l_0000s_0000_Color-Balance-1-copy-9` → `fungd_rock_06_0001_a` (Wall AN) | 74 | Fungus1_28, Tutorial_01, Crossroads_37 |
| `fung_new_0020_Layer-328` → `fungd_rock_06_0003_a` (Native fung_new_0020_Laye) | 72 | Fungus1_10, Fungus1_26, Fungus1_01, Fungus1_06 |
| `tut_wall_l_0000s_0004_Color-Balance-1-copy` → `fungd_wall_02` (Wall AS) | 66 | Fungus1_28, Tutorial_01, Crossroads_37 |
| `fung_new_0023_Layer-325` → `royal_garden_BG_plants` (Plant DW) | 58 | Fungus1_26, Fungus1_10, Fungus1_01, Fungus1_19 |

**shape** — top rules:

| source → target (row) | objects | main rooms |
|---|---|---|
| `cd_FG_rock_20` → `fungd_rock_06_0001_a` (Rock A) | 1402 | Tutorial_01, Fungus1_28, Crossroads_50, Crossroads_37 |
| `wall_07_0002_02` → `fungd_rock_06_0004_a` (Wall A) | 658 | Tutorial_01, Crossroads_13, Crossroads_03, Crossroads_36 |
| `wall_07_0000_04` → `fungd_rock_06_0000_a` (Wall B) | 345 | Crossroads_36, Crossroads_27, Tutorial_01, Crossroads_18 |
| `elev_chain` → `fungd_vine_01` (Pillar A) | 288 | Cliffs_03, Crossroads_49, Crossroads_45, Room_Town_Stag_Station |
| `fungd_vine_02_0001_Layer-4` → `fungd_vine_08` (Roof E) | 263 | Fungus1_01, Fungus1_31, Fungus1_21, Fungus3_34 |
| `roof_FG_rock_07_0002_04` → `fungd_vine_09_0000_a` (Roof M) | 158 | Fungus1_20_v02, Crossroads_12, Crossroads_04, Crossroads_42 |
| `cd_big_roof_0001_06` → `fung_big_roof_0003_a` (Roof L) | 150 | Crossroads_04, Crossroads_01, Crossroads_22, Cliffs_04 |
| `wall_08_0000_04` → `fungd_rock_06_0003_a` (Wall X) | 145 | Crossroads_22, Fungus1_28, Tutorial_01, Crossroads_36 |

**shift** — top rules:

| source → target (row) | objects | main rooms |
|---|---|---|
| `roof_FG_rock_08_0005_01` → `FC_set__0015_fog-canyon-roof` (Roof F) | 651 | Crossroads_42, Fungus1_20_v02, Fungus1_28, Crossroads_12 |
| `tut_wall_l_0000s_0003_Color-Balance-1-copy-3` → `fungd_rock_06_0002_a` (Wall AV) | 59 | Fungus1_28, Tutorial_01, Crossroads_37 |
| `tut_wall_l_0000s_0001_Color-Balance-1-copy-7` → `fungd_wall_02` (Wall AY) | 53 | Fungus1_28, Tutorial_01, Crossroads_37 |
| `tut_wall_r_0002_04` → `fungd_rock_06_0003_a` (Wall BB) | 51 | Tutorial_01, Cliffs_06, Crossroads_52 |
| `tut_wall_r_0004_02` → `fungd_rock_07_0002_Layer-2` (Wall BQ) | 36 | Tutorial_01, Crossroads_52, Cliffs_06, Town |
| `cd_bone_wall_0004_02` → `fungd_rock_06_0004_a` (Wall BN) | 36 | Crossroads_36, Crossroads_25, Crossroads_09 |
| `tut_edge_01_0000_05` → `fungd_wall_03` (Floor AI) | 30 | Crossroads_18, Fungus1_28, Crossroads_19, Crossroads_06 |
| `tut_BG_set_01_0001_04` → `station_BG` (Background L) | 26 | Tutorial_01, Crossroads_13, Fungus1_28, Crossroads_08 |

**outside** — top rules:

| source → target (row) | objects | main rooms |
|---|---|---|
| `BG_bone_05` → `fungd_rock_06_0002_a` (Decoration Q) | 9 | Crossroads_22, Crossroads_49, Crossroads_01, Crossroads_12 |
| `cd_big_roof_0001_06` → `fung_big_roof_0003_a` (Roof L) | 7 | Crossroads_39a_custom, Tutorial_01, Crossroads_07, Crossroads_25 |
| `cd_big_roof_0005_02` → `station_BG` (Roof W) | 6 | Crossroads_12, Tutorial_01, Crossroads_02, Crossroads_43 |
| `BG_egg_07_0005_Layer-0_0` → `fungd_rock_06_0002_a` (Decoration X) | 6 | Crossroads_19, Crossroads_43, Crossroads_04 |
| `BG_vines_0023_a` → `FC_set__0015_fog-canyon-roof` (Plant DB) | 6 | Fungus1_05, Fungus1_11, Fungus1_08, Fungus1_31 |
| `cd_lift_cords` → `fungd_vine_10` (Building AB) | 4 | Crossroads_07 |
| `BG_egg_07_0003_Layer-4` → `station_BG` (Decoration AR) | 4 | Crossroads_19, Crossroads_47 |
| `BG_vines_0024_a` → `FC_set__0015_fog-canyon-roof` (Plant DC) | 4 | Fungus1_05, Fungus1_08, Fungus1_11, Fungus1_31 |

**loose** — top rules:

| source → target (row) | objects | main rooms |
|---|---|---|
| `floor_FG_rock_03_0002_03` → `FC_set__0012_1` (Floor P) | 104 | Crossroads_37, Tutorial_01, Fungus1_20_v02, Crossroads_45 |
| `town_grave_cross_bits_01_0009_Color-Balance-1-copy-13` → `left_support` (Building G) | 100 | Crossroads_40, Crossroads_21, Crossroads_43, Fungus1_03 |
| `FG_eggs_07_0003_02` → `fungd_rock_06_0001_a` (Decoration C) | 79 | Crossroads_10, Crossroads_21, Crossroads_40, Crossroads_43 |
| `hot_spring_layers_0068_01-copy-51` → `fung_separate_support` (Background AH) | 16 | Crossroads_10, Crossroads_04, Crossroads_07, Crossroads_21 |
| `tut_wall_l_0000s_0002_Color-Balance-1-copy-5` → `royal_garden_BG_plants` (Wall AR) | 16 | Tutorial_01, Fungus1_28, Crossroads_37 |
| `well_extension_0001_1` → `fungd_rock_06_0000_a` (Building ET) | 10 | Crossroads_1a_custom, Crossroads_01 |
| `FG_eggs_07_0001_04` → `FC_set__0012_1` (Decoration BK) | 6 | Crossroads_10, Crossroads_21, Crossroads_46 |
| `tut_edge_01_0003_02` → `FC_set__0017_fog_canyon_wall_01_mid` (Floor AG) | 5 | Fungus1_28, Crossroads_18, Crossroads_19 |

**animated** — top rules:

| source → target (row) | objects | main rooms |
|---|---|---|
| `simple_grass0000` → `fungd_plant_17_0006_a` (Plant Z) | 1006 | Fungus1_13, Fungus1_22, Fungus1_11, Fungus1_31 |
| `spikes0001` → `fungd_rock_06_0000_a` (Spikes A) | 393 | Cliffs_04, Fungus1_35, Crossroads_33, Crossroads_36 |
| `grass_03_idle0000` → `FC_set__0007_white_flower` (Plant W) | 227 | Fungus1_22, Fungus1_21, Fungus1_19, Fungus1_25 |
| `grass2_idle_00000` → `fungd_plant_16_0003_Layer-3` (Plant U) | 179 | Crossroads_02, Crossroads_19, Crossroads_40, Crossroads_42 |
| `spikes0000` → `fungd_rock_06_0000_a` (Spikes B) | 157 | Crossroads_21, Crossroads_25, Crossroads_12, Fungus1_28 |
| `grass_02_idle0000` → `fungd_plant_15_0004_a` (Plant X) | 155 | Fungus1_21, Fungus1_22, Fungus1_13, Fungus1_06 |
| `grass_01_idle0000` → `fungd_plant_16_0003_Layer-3` (Plant U) | 103 | Fungus1_01, Fungus1_01b, Fungus1_07, Fungus1_22 |
| `grass3_idle_00000` → `FC_set__0007_white_flower` (Plant W) | 101 | Tutorial_01, Crossroads_08, Crossroads_09, Crossroads_19 |

Rooms that changed most (whole-room render comparison): Cliffs_06 (lost 26%, new 2%, brightness ×2.71); Fungus1_21 (lost 29%, new 15%, brightness ×2.08); Crossroads_08 (lost 40%, new 6%, brightness ×1.86); Crossroads_43 (lost 27%, new 4%, brightness ×1.91); Crossroads_25 (lost 32%, new 4%, brightness ×1.69); Crossroads_37 (lost 33%, new 3%, brightness ×1.66); Fungus1_37 (lost 11%, new 2%, brightness ×2.05); Cliffs_03 (lost 39%, new 2%, brightness ×1.48)

