# Reskin fixes for Antigravity (style mapping v3 review, 2026-11-30)

Claude (Opus 5.5) checked every exported room (117) reskinned into each other style (Crossroads, Greenpath,
Fog Canyon), compared the results with real rooms of the target style, and measured every rule. This file
lists what's wrong and how to fix it in `style-map.json`. **Read section 1 and 2 before changing anything.**
They change how a mapping must be judged.

Owners:
- **Antigravity** (you): everything in sections 3–6 (mapping, tone, tint, placement).
- **Codex**: pictures that have no acceptable match get generated later (section 7). Codex is still in
  training: list them, don't block on them, and don't stretch a bad match to fill the gap.
- **Claude**: engine-side items in section 8 (not mapping problems). Don't work around them in the mapping.

Evidence (git-ignored, under `editor/snap/`):
- `reskin-audit/orig/ROOM.png`: originals.
- `reskin-audit/CR2/`, `GP2/` and `FC2/`: every room reskinned to that style, drawn as the game draws it (with tint).
- `reskin-audit-run/report/reskin-audit.md` + `.json`: the numbers below, per picture and room.
- Handy contact sheets (original | → style | → style, 2 rooms each):
  `/tmp/claude-1000/-mnt-c-Program-Files--x86--Steam-steamapps-common-Hollow-Knight/d41ea97d-5f2b-44ae-a85b-b760b4a53b31/scratchpad/sheets2/p01.png … p57.png`
  (temporary). Re-make them with `tools/reskin-audit.sh … --render` if they're gone.

---

## 1. Why the previews you checked were misleading: renderer colour (tint)

The game draws a sprite as **texture × SpriteRenderer.color**. Many objects rely on that colour:

- **Greenpath** grass/plants: tint `(0.24,0.45,0.31)` and `(0.45,0.67,0.55)`, about 250 objects per room.
  `greenpath_fog` is `(0.19,0.27,0.45)`, and the stone walls are `0.63–0.68` grey.
- **Fog Canyon** silhouettes: tint `(0,0,0)`. `FC_set__0016_fog_canyon_wall_02`, `FC_set__0022_fog_rock_pillar_03`,
  `fungd_plant_11_0000_a` and `fog_canyon_plants_0008/0010/0012` are black shapes in their own rooms.
- **Crossroads**: almost all white `(1,1,1)`. A few are black silhouettes (`cd_FG_rock_20`).

A replacement **keeps the colour of the object it replaces** (the mod's `Reskin.cs` never touched it).
Until today the editor preview ignored the colour and drew the raw texture, so your 226 renders didn't match the
game. Fixed today:
- the room view, `--snapshot` and `--reskinbounds` now draw replacements as the game does: tone, times the
  rule's tint, or else the replaced object's colour;
- the Library mapping table shows each picture **with the colour it has in that column's style** (the tooltip says
  which colour).

Consequences, measured over all rooms (`reskin-audit.md`, "tint conflicts"):

| direction | target pictures shown with the wrong colour | objects |
|---|---|---|
| → Crossroads | 27 | 2,284 |
| → Greenpath | 48 | 2,690 |
| → Fog Canyon | 49 | 11,551 |

Examples you can see in the renders:
- Greenpath grass → `floor_rubble_02` is green rubble in Crossroads (1,259 objects).
- `FC_set__0016_fog_canyon_wall_02` replaces visible Crossroads rock and shows at full brightness as flat light-grey
  panels (Crossroads_25, Crossroads_31; 4,236 objects).
- Black-tinted Crossroads silhouettes swallow the bubbles placed on them.
- `greenpath_fog` at white becomes a bright teal haze (Cliffs_01/02, Crossroads_27, Crossroads_50).

## 2. New tool: tone and tint per cell (use it)

Added to every style-map cell and every joined part (`parts`). Editor: ✎ Edit → **Tone of the selected picture**.

| field | default | meaning |
|---|---|---|
| `hue` | `0` | degrees around the colour wheel (HSL hue rotation, same maths as the HueShifter mod) |
| `sat` | `1` | saturation factor (0 = grey) |
| `light` | `1` | brightness factor |
| `tint` | `null` | `[r,g,b]` 0..1: the renderer colour the replaced object gets. `null` keeps the replaced object's colour |

- Edit window: **Colour it has in <style>** fills `tint` with the picture's most common colour in that style's own
  rooms. **Reset tone** clears all four.
- A cell's tone applies where the cell is the reskin **target**, like crop and parts.
- The installer bakes hue/sat/light into `Reskin/<key>__tone<id>.png`. The mod sets `tint` on the renderer and
  restores the original colour on revert.
- Verified in game (fixture `editor/snap/reskin-audit/tonefx/`): `fungd_rock_05/06` with `hue: 100` load as toned
  pictures and turn from green to lavender.
- Previews and the Library table show tone and tint as the game does.

JSON example (inside `rows[i].cells["Crossroads"]`):
```json
{ "key": "floor_rubble_02", "rot": 0, "sx": 1, "sy": 1, "dx": 0, "dy": 0,
  "hue": 0, "sat": 1, "light": 1, "tint": [1, 1, 1] }
```

**Default rule from now on:** every target cell whose picture has a non-white colour in its own style gets that
colour as `tint`. Every target picture that is white in its own style gets `tint: [1,1,1]` when it can replace a
tinted object. Then a replacement looks like it does in its home rooms, whatever it replaces. Exceptions must be
deliberate (e.g. a black silhouette that should stay a silhouette: keep `[0,0,0]` only where the source was a
silhouette too). The native colours are in each export's `scene.json` (`renderer.color`), or use the editor
button.

## 3. Tone ranges per style (the user's rule)

**All objects of a style must sit in that style's tone range, as shown in the game (texture × tint).** A
target picture outside the range must be toned (hue/sat/light/tint) or replaced. Ranges, HSV hue in degrees:

| style | allowed | not allowed |
|---|---|---|
| **Crossroads** | dark blue / blue-grey 200–240°, low saturation (≤ 0.5), mostly dark; near-black; neutral grey | any green or teal, lavender/purple, warm colours. Exceptions: native light sources (torches, candles, lumafly lanterns) and the story-state infection orange in Crossroads_21/22 |
| **Greenpath** | moss green / leaf green 90–170°, teal 170–190°, blue-grey stone underneath, dark | lavender/purple/pink, bright blue. Warm only for the native orange thorns |
| **Fog Canyon** | lavender / lilac / pink-purple 250–330°, pale lilac bubbles, dark teal fronds, dark blue-grey | bright or leaf green (only the acid may be green), warm colours |

Measured off-tone targets (as shown, with tint), to fix first:
- **→ Fog Canyon: green rocks.** `fungd_rock_05_0001_a` (154), `fungd_rock_05_0002_a` (98),
  `fungd_rock_05_0003_a` (155), `fungd_rock_07_0001_Layer-4` (32), `fungd_rock_07_0003_Layer-3` (70).
  These are the bright green spheres on the floors of Cliffs_03, Crossroads_05/15/21/48 and Cliffs_01 (right edge).
  Fix: `hue ≈ +100` (tested: turns them lilac/lavender), or map to FC lavender bubble rocks.
- **→ Fog Canyon:** `fungd_plant_17_0006_a` (1,282) and `fungd_plant_16_0003_Layer-3` (226) replace Greenpath
  grass and inherit its green tint. Set `tint`, and preferably pick a Fog Canyon plant (pink-bulb stalks, dark teal
  fronds) instead.
- **→ Crossroads:** every green you see in Crossroads comes from the Greenpath grass tint (above) or from unmapped
  Greenpath pictures (section 4). The Crossroads column itself is clean: only 5 faintly teal water/acid pictures,
  all native.
- **→ Greenpath:** `greenpath_fog` (470) at white → bright teal; set its native tint `(0.19,0.27,0.45)`.

## 4. Tint conflicts to fix (P0): biggest first

Set `tint` on the **target** cell (column = target style). Native colour = "Colour it has in <style>".

**→ Crossroads**
- `floor_rubble_02` (1,259, replaces `grass_01_idle*`, `simple_grass*`) and `FG_eggs_09_0004_02` (397, replaces
  `grass_02/03_idle*`): `tint [1,1,1]`.
  - Better: map Greenpath grass rows to Crossroads grass (`grass1..4_idle_*`, also swaying grass) instead of rubble.
    Grass replaced by rubble removes all ground cover.
- `town_layered_0027_10` (451, replaces `greenpath_fog`): `tint [1,1,1]`.
- The other 24 rows in `reskin-audit.md` are dark-tinted Greenpath/Fog Canyon pieces (0.3–0.7 grey) replaced by
  white Crossroads pictures. They come out too dark, so set `tint [1,1,1]`.

**→ Greenpath**
- `fungus_stone_short_wall` (733): `tint [0.68,0.68,0.68]`.
- `fung_new_0125_Layer-242` (732): `[0.63,0.63,0.63]`.
- `greenpath_fog` (470): `[0.19,0.27,0.45]`.
- `grass_01_idle0000` (274), `grass_02_idle0000`, `grass_03_idle0000`: `[0.45,0.67,0.55]`.
- `simple_grass0000` (184): `[0.24,0.45,0.31]`.
- The `fungd_roof_vine_*`, `fung_mid_bush`, `grass_break_wall`, `fungd_wall_rock_*` and `BG_bush_set` targets
  replace dark-tinted sources and come out black: `[1,1,1]`.

**→ Fog Canyon**
- `FC_set__0016_fog_canyon_wall_02` (4,236), `FC_set__0022_fog_rock_pillar_03` (2,979), `fungd_plant_11_0000_a`
  (459), `fog_canyon_plants_0012_1` (264), `_0008_5` (52) and `_0010_3` (19) are black silhouettes in Fog Canyon.
  Either `tint [0,0,0]`, or use them only for sources that are silhouettes too. For lit Crossroads walls
  (`BG_vines_*`, `927-2@2x`, `cd_BG_well_shaft`, `cd_bone_wall_*`, `cliff_mid_wall_main_*`) pick lit Fog Canyon
  rock instead.
- `FC_set__0017_fog_canyon_wall_01_mid` (1,209): `[0.65,0.65,0.65]`.
- `fog_canyon_FG` (164): `[0.72,0.65,0.65]`.
- `fungus_fog` (305): `[1,1,1]`.
- `FC_set__0015_fog-canyon-roof`, `FC_set__0024_fog_rock_pillar_01`, `fungd_wall_*` and `fungd_rock_06_*` replace
  dark-tinted sources and come out black: `[1,1,1]`.

Goal: `tools/reskin-audit.sh` reports **0 tint conflicts and 0 off-tone targets**, or each remaining one is listed
with a reason.

## 5. Things that shouldn't be there: leftovers and structure (P1)

These pictures are visible in reskinned rooms but have **no rule** and aren't in the target style. They're listed
by total area (largest first). Per-picture room lists are in `reskin-audit.json` → `leftovers`.

**Greenpath rooms → Crossroads / Fog Canyon**
- `fung_FG_hanging_01` (2,794 objects!) and `fung_vine_cut000` (492): Greenpath hanging moss and vines.
- Thorns: `fungd_spikes_09_FG`, `fungd_spikes_01/02/03/05/06/07/08`, `Spike_BGs_0000/0002/0004/0005`,
  `fungd_spike_sil_04`, `fungd_spikes_0_000*`, `thorn_mid_back`, `thorn_mid_back_02`.
  - They're the orange-red / green thorn vines still visible in Fungus1_09/14/15/30 and Fungus3_03.
  - They're hazards: keep each shape, but recolour (tone) or swap to the target's spikes (Crossroads `spikes0001`…).
- `fung_acid_BG_05`, `Fung_FG_Silhouettes_*`, `fung_new_0141_Layer-226`, `fung_new_0021/0022/0023_Layer-32x`, `fung_fence_02`.
- `acid_top_version_03_*`: OK to keep (acid surface), but section 6 has hard-edged acid chunks to fix.

**Crossroads / Cliffs / Town rooms → Greenpath / Fog Canyon**
- Big background shapes:
  - `rocks_right_left3_BG_04`, `far_BG_rocks`, `roll_rock_02/03`: the huge blue cliff/boulder backgrounds of Cliffs_01/02 and Town.
  - `BG_bone_03` / `BG_bone_06`: the blue background boulders of Crossroads_05/06/07/14/18/36/38/40.
  - `town_tmp_BG`.
  - `Blue_Lake_0004/0006`, `_0006_blue_shell1`: the blue lake, Crossroads_50.
- `roof_FG_rock_08_0005_01` (579) and `roof_FG_rock_07_0005_01` (142): Crossroads ceiling rock, still blue.
- `Corpse_Candle_0007_a` (301, Cliffs), `brk_barrel_02/03/04`, `bg_highway_bridge_0001_4`, `927-0@2x_top`, `beach_extras_*`, `mine_rail_*`.
- Crossroads architecture still visible under the new art: `cd_archway_*` colonnades and the "fan" ceiling pieces
  in Crossroads_01/05/21/40/43/48, and the white segmented spine pillars in Crossroads_13/42.
  - Check whether those are SpriteRenderers missing from a row, or special objects (platforms) that need a row.
  - In Crossroads_01 → Greenpath the arches become odd green pillar fragments: wrong row match.
- Crossroads_07, **the room the user has reskinned to Greenpath right now**: the big lit blue back wall, its
  pillars and the light shaft stay, so the room still reads as Crossroads. Fix this room first and check it in the
  game.

**Fog Canyon rooms → Crossroads / Greenpath**
- The lavender painted backgrounds and haze stay (Fungus3_01/02/25/26/27). Check which are sprites
  (likely `fungus_fog` and big `FC_set__*` BG pieces) and map them to the target's BG/fog.
- Orange Fog Canyon eggs stay in Fungus3_28 → Crossroads (warm, off-tone).

Unique, story or NPC art stays unmatched **by design**. Don't force a match:
- the Black Egg Temple;
- the Grimm tent and Grimm_Divine;
- Dirtmouth buildings and the Stag station;
- NPC and shop interiors;
- the Teacher's Archive tanks;
- infected Crossroads 21/22;
- mines crystals (Crossroads_45).

## 6. Placement, scale and look (P2): room by room

General problems seen in many rooms:
1. **Fog Canyon bubble wallpaper.** Every rock edge in → Fog Canyon rooms is outlined by the same chain of small
   white bubbles, plus bubble "curtains" hanging from every ceiling (Cliffs_04/05, Crossroads_01/03/12/30/36/39/40/43/46).
   - Real Fog Canyon has sparse lilac bubbles in clusters, dark rock edges, and teal fronds.
   - Vary the targets (rows with many sources all point to the same 2–3 bubble pictures).
   - Leave some edge pieces as dark rock, and add fronds.
   - Bubbles must not be brighter than in real Fog Canyon: use `light`/`tint`.
2. **Oversized replacements.** Giant bubbles 2–3× (Cliffs_05, Crossroads_30), giant snail shells
   (Crossroads_47 → GP), giant teal fern leaves (Crossroads_08/33 → FC), huge black hat-shaped silhouettes
   (Crossroads_15 → FC), huge black diagonal slabs/trunks across the room (Fungus3_28 → GP/CR).
3. **Floating or outside the room.**
   - Bubble "canopies" hanging in the air with no rock behind them (Crossroads_46, Crossroads_01, Room_Town_Stag_Station → FC).
   - Bubbles below the floor in the void (Crossroads_12 → FC).
   - Green blobs below or right of the room (Crossroads_39a_custom → GP, Crossroads_10 → GP, Cliffs_01 near `right4`).
   - Black twigs floating mid-air (Fungus3_26 → CR/GP).
   - These are often objects that were invisible before (black-tinted, or behind the black tile mesh). Their
     replacement must stay just as invisible (tint) or stay inside the rock.
4. **Rotated pieces.** Dark brick slabs jutting out at odd angles (Crossroads_38 → FC). Scattered rotated green
   brick/lattice strips floating like debris (Cliffs_06 → GP). Green lattice "ladder" strips covering rock walls
   (Cliffs_04 → GP).
5. **Wrong kind of object.**
   - Green wire-cage globes in mid-air (Crossroads_10 → GP).
   - Tilted dish/shell shapes standing on the floor (Crossroads_39 → GP).
   - Black squares stamped with white dots along the floor (Fungus3_34 → FC).
   - White glowing orb cluster (Crossroads_16 → FC).
   - Hundreds of bright green sparkle specks (Crossroads_36 → GP).
   - A dashed chain line extending far above the stag tower (Cliffs_03; parts tiled past the original length).
6. **Acid edges.** The bumpy silhouettes along acid pools become rows of round black blobs sitting on or floating
   over the acid (Fungus1_17, Fungus3_03/24/25/25b → CR). Hard-edged bright green acid chunks appear (Fungus3_25
   → CR, bottom-left; Fungus3_44 → CR, mid-air left).
7. **Brightness.** Cliffs art is dark silhouette art. Reskins replace it with full-brightness pictures and the
   rooms suddenly glow (Cliffs_05/06). Brightness must match the source room's level: use `light`.

## 7. For Codex: pictures that need generating (no acceptable match exists)

When a source has no target of the right **kind, shape and tone** (even after toning), don't stretch or
substitute. Add it to a new section **"Needs generated art (Codex)"** in `style-map-unmatched.md`:
- the row name;
- the source keys;
- the style that needs it;
- a short description (shape, size in units, what it must look like, tone range from section 3).

Codex is still training, so these can wait. Likely candidates found in this review:
- Crossroads versions of the Greenpath thorn sets (`fungd_spikes_*`, `Spike_BGs_*`, `thorn_mid_back*`);
- Fog Canyon / Greenpath versions of the huge Crossroads/Cliffs background boulders (`BG_bone_03/06`,
  `rocks_right_left3_BG_04`, `roll_rock_02/03`, `far_BG_rocks`);
- Crossroads / Greenpath versions of the lavender Fog Canyon painted backgrounds;
- a Greenpath / Fog Canyon equivalent of the Crossroads arch colonnade and ceiling fans;
- Greenpath / Fog Canyon versions of the Crossroads blue lake (Crossroads_50).

## 8. Not mapping problems (Claude): don't work around them

- **Scene lighting and atmosphere.** Ambient light, hero light, saturation, the camera BlurPlane and scene particles
  still follow the original area: Greenpath → Crossroads stays teal-lit with green particles, Crossroads → Fog
  Canyon stays blue-lit. Seen in the game, 2026-11-30.
  - Needs a per-style lighting/atmosphere setting in the mod, like HueShifter's `SceneManager.SetLighting` hook.
- **Meshes and particles.** Tile meshes (`Chunk x y`), `AcidWater`, `BlurPlane`, tk2d and particle effects aren't
  SpriteRenderers, so the reskin can't touch them (`reskin-audit.json` → `notReskinnable`).
- **Room_nailmaster / Room_nailmaster_02.** The exports draw a big white panel (a fader); that's an export issue, not a reskin.

## 9. How to work and check

1. Rules: read `HANDOFF.md` section 2.
   - **Back up** the user's `style-map.json` first (`editor/snap/style-map-backup/`) and record its sha256.
   - Don't touch `editor-edits.json`, saves or `reskin.json`'s hand-made rules.
   - Close the editor/game before publishing.
2. Make the changes. The ✎ Edit window and the **Colour it has in…** button are fine for single cells. For bulk
   tint fixes, script `style-map.json` with the native colours from `reskin-audit.json` / the exports'
   `renderer.color`.
3. Measure: `tools/reskin-audit.sh [STYLE_MAP] [OUT_DIR]`. It works on copies and writes `OUT_DIR/report/reskin-audit.md`.
   - Target: 0 tint conflicts and 0 off-tone targets per direction.
   - The leftover count should drop, except for the by-design unique art.
4. Look at the result: `tools/reskin-audit.sh STYLE_MAP OUT_DIR --render` (~20 min) makes `orig/`, `CR/`, `GP/`
   and `FC/` snapshots. They now include tint, so they match the game.
   - Compare each room with a real room of the target style, not just with its original.
   - Reference rooms: Crossroads_01/05/07, Fungus1_01/22/26, Fungus3_25/26/28.
5. Check at least one room per direction **in the game** (`tools/hk-start.sh`, `editortest FIXTURE keep`,
   `goto ROOM GATE`, `shot NAME`, `tools/hk-stop.sh`).
   - Start with Crossroads_07 → Greenpath, which the user has applied.
6. Add your Work log entry to `HANDOFF.md`, and commit locally (never push).

---

## 10. Round 2: review of the v3 fixes (Claude, 2026-11-30 evening)

Checked: `style-map.json` `402d8543200e` (the 16:10 version), audit rerun, every room rendered again
(`editor/snap/review-v3/{CR3,GP3,FC3}/`, originals in `editor/snap/reskin-audit/orig/`), and your in-game shots.

**Confirmed good:**
- 0 tint conflicts and 0 off-tone targets in all three directions (422 / 725 / 943 rules).
- The Codex list in `style-map-unmatched.md` is complete and well specified.
- Big improvements:
  - Greenpath → Crossroads now reads as Crossroads (Fungus1_09/21/22: blue rock, Crossroads grass and spikes, no thorns).
  - The green spheres in the Fog Canyon reskins are gone.
  - Cliffs_04/05/06 → Fog Canyon lost the giant bubbles and the bright panels.

**Still to fix (in order):**

1. **Greenpath pictures added to Fog Canyon's membership are now kept unchanged in Greenpath rooms → Fog Canyon.**
   - The 14 entries added to Fog Canyon `added`: `fung_FG_hanging_01`, `fung_vine_cut000`, `fung_big_roof_0000/0002/0003_a`,
     `fungd_vine_08/09/10/11/12/13*`, `fungd_spike_sil_04`, `fungd_wall_fence_01`.
   - A member of the target style gets **no rule** in rooms of other styles. So in Greenpath rooms reskinned to Fog Canyon,
     ~3,300 Greenpath moss/vine objects stay as they are, with their green Greenpath tint (e.g. the big green hanging
     fronds at the top of Fungus1_01b → FC). They also drop out of the leftover count.
   - Fix: take them out of Fog Canyon's `added`. To use them as Fog Canyon *targets*, a cell can point to any picture
     without the picture being a style member.
2. **`hue +95` on Greenpath roofs gives dark maroon curtains, not lavender.** `fung_big_roof_0000/0002/0003_a` at
   `hue +95, sat 0.65, light 0.72` cover whole ceilings as dense red-brown drapes in Crossroads_01/16/46/47, Cliffs_04
   and Fungus1_08 → FC.
   - Pick the hue by looking at the result in the edit window: green (~120°) + 95 lands at ~215–240° only for the
     pure-green pixels; the olive/brown pixels land at magenta/maroon.
   - Better: use real Fog Canyon ceiling pieces, and fewer of them. A whole ceiling of curtains isn't Fog Canyon either.
3. **New floating / outside-the-room pieces:**
   - Fungus1_01 and Fungus1_01b → CR: rows of black spear/arrow tips and dashed chains stick up **above the ceiling**:
     `fung_new_0084_c → tut_BG_set_02_0003_03` (16 in Fungus1_01) and `fung_new_0114_Layer-268 → cd_chain` (18 in Fungus1_01b).
   - Fungus3_27 → CR: large black triangular shards floating mid-air. → GP: black twig/creature silhouettes in mid-air.
   - Crossroads_46 → GP: big green pods hanging from the ceiling (`cd_FG_rock_20 → fung_new_0086_a`, oversized).
   - Crossroads_47 → GP: a boulder cluster below the room, bottom-left.
   - Fungus1_08 → CR: tall pillars leaning at angles on the floor, like debris (`fungd_BG_b08_0002_a → tut_BG_set_01_0000_05`).
   - Cliffs_05 → GP: big dark caps above the ceiling (`cd_big_roof_0006_01 → fungd_roof_vine_01_0004_a`).
4. **Crossroads_07 → Greenpath** (the user's applied room) still reads as Crossroads. The lit blue back wall, the vertical
   pillar lines and the light shaft remain; only the edges got vines. The back wall is `town_layered_0027_10` → `greenpath_fog`
   with the blue native tint, so the room stays blue. Consider a greener fog for *this* use (a cell `tint`/`hue`), and
   map the pillar/backwall pieces.
5. **Kept off-tone pictures (new audit section).** `tools/reskin-audit.sh` now also reports pictures that are *members*
   of the target style, are left unchanged, and fall outside the range:
   - → CR: `water_fog` (green, 72), `hot_spring_layers_0032…` (teal), `light_effect_v02` (green), `cd_room_beam_glow`
     (green) in Greenpath rooms. Acid tops are fine.
   - → FC: `water_fog` (green, 52), `fungd_pole` (green, 49), `light_effect_v02` (green), `Fung_Temple_0013_8`, and the
     green `fungd_rock_05/07` that are still members and stay green in Fungus1_11.
   - Fix by giving them a cell tone/tint or removing them from the style.
6. **Fog Canyon → Crossroads/Greenpath and Crossroads → Greenpath/FC** still keep the big painted backgrounds
   (lavender FC, blue Crossroads `BG_bone_*`). That's expected until Codex art exists, but mention the rooms when the
   Codex list is handed over.

Check again with `tools/reskin-audit.sh` (now reports "kept off-tone") and `--render`, and verify Crossroads_07 →
Greenpath in the game.
