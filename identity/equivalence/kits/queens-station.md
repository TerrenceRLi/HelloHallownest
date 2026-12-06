# Sub-area kit: Queen's Station (Fog Canyon style)

- **Rooms:** `Fungus2_01` (main multi-tier transit concourse), `Fungus2_02` (Queen's Station Stag station), `Fungus2_34` (Willoh's upper-right loft alcove).
- **In-game shots inspected:** [Fungus2_01.png](../../../shots/Fungus2_01.png), [Fungus2_02.png](../../../shots/Fungus2_02.png), [Fungus2_34.png](../../../shots/Fungus2_34.png).
- **Role in equivalences:** Fog Canyon's **built transit/civic architecture** (`identity/user-patterns.md` §2). Crucially, Queen's Station's load-bearing skeleton reuses shared Hallownest/Crossroads dark carved masonry (`cd_wall_01`, `cd_archway_*`, `highway_*`), then transforms it into a misty royal garden conservatory through **hanging rune tablets, pointed lancet wall bays, wrought-iron filigree railings, fluted colonnades, swagged dark drapes, glowing pink-white globe streetlamps, purple-speckled moss, and climbing ivy**. Use alongside `queens-gardens.md` when translating Crossroads built structures into Fog Canyon style.

## Sprites by taxonomy leaf

### Architecture > Supports > Pillars and columns / Arches / Beams / Fences
- **Queen's Station signature supports:**
  - `fung_station_bits_0000_a` (36× across all 3 rooms, `z=2.94..9.82`, `3.2×8.9`): tall carved slate-blue gothic pointed-arch wall bay / lancet recess lining every rear gallery wall (`Fungus2_02.png` behind the bench & bell; `Fungus2_01.png` top & mid-right).
  - `fungd_arch_back_02` (31×, `z=0.67..1.84`, `3.9×3.4`) + `fungd_pole` (20×, `z=1.86..2.11`, `1.1×6.1`): fluted blue-grey double-springing stone arcade capital seated atop a slender turned stone column, building the elevated near-background colonnade (`Fungus2_01.png` top row).
  - `fung_new_0134_Layer-235` (51× in `Fungus2_01`, `z=0.15..6.62`, `2.2×3.4`): ornate dark wrought-iron scrollwork balustrade panel crowned with a pointed fleur-de-lis finial, forming continuous station deck railings (`Fungus2_01.png` rows 1–3).
- **Shared Hallownest/Crossroads masonry skeleton (heavy reuse):**
  - **Pillars & capitals:** `cd_wall_01` (90×, `z=-0.07`), `cd_wall_01_solid` (2×), `cd_archbase_01` (78×, `z=-0.14`), and far-background `back_arches` shafts `town_grave_cross_bits_01_0009_Color-Balance-1-copy-13` (18×, `z=5.92..10.2`).
  - **Arches:** `cd_archway_01` (38×, `z=-0.1`), `cd_archway_02` (24×, `z=5.87..9.96`), `cd_archway_03` (3× in `Fungus2_02`), `cd_archway_04` (6×).
  - **Horizontal bridge trusses / beams:** `hot_spring_layers_0050_01-copy-21` (6×, `z=3.68`) + `cd_vert_strut_01` (3×, `z=3.7`, ornate horizontal iron-and-stone truss beam with central floral boss spanning the open atrium in `Fungus2_01.png` row 2).

### Architecture > Landmarks > Stag stations (and Willoh's loft)
- **Stag portal & station bay (`Fungus2_02`, entrance in `Fungus2_01`):** `stagdoor_0000..0004` carved doorway jambs/lintels (2–5× each), `station_BG_tunnel` + `station_BG_tunnel_02` + `station_FG_tunnel_02` arched tunnel portal, `tunnel_FG_layers_0000..0003` foreground track curb layers, `town_bench` / `town_bench_lit` wrought-iron bench (plus tk2d `Stag_tunnel_Grate` iron portcullis & `Station Bell`).
- **Willoh's loft camp (`Fungus2_34`):** `giraffe_camp` (2× ragged cloth canopy on pole, `z=-2.3`), `giraffe_pack` (2× lashed canvas traveler's pack, `z=1.31`), hidden behind `giraffe_masks_0000/0001_fung_new_0133_Layer-236` reveal masks.

### Props > Signs / Lamps / Furnishings / Shrines / Poles / Remains
- **Signature hanging rune tablets (`fung_station_signs` parent — Queen's Station's #1 visual motif):**
  - `fung_station_bits_0003_a` (229× across all 3 rooms, `z=-1.7..4.04`, `0.07×5.2`): slender vertical black suspension wire/rod hanging from ceilings and arch soffits.
  - `fung_station_bits_0006_a` (35×, `0.45×1.9`, narrow rounded glyph tag), `0002_a` (31×, `1.0×5.0`, tall carved tablet with twin bottom pendants), `0007_a` (28×, `0.48×2.8`, tall narrow rune strip), `0005_a` (25×, `1.2×5.7`, gable-topped broad glyph tablet). Pale luminous slate-blue/white glyphs readable against misty dark bays.
  - **Stag wayfinding signs:** `stagdoor_0001_Layer-7` (4×) + breakable `stag_sign_breakable_0000..0002` (2× each).
- **Lamps (distinctive pink-white glowing streetlamps & wall sconces):**
  - `fung_new_0063_Layer-295` (5×, `1.4×8.3`, breakable `_lamp_break`) crowned by `fungus_lamp_02_top` (3× stacked double luminous frosted glass globes); `fung_new_0064_Layer-294` (2× curved-crook streetlamp post + `_lamp_full`/`_lamp_break`); `cd_mid_wall_detail_lamp_l` (8× in `Fungus2_01`, `z=0.52..2.89`, curved iron wall bracket with single glowing pearl bulb). Lit by animated `shop_lamp_bug0000/0004/0006` and warm pink-tinted `light_effect_v02` (24×).
- **Draped dark banners & swags (arch soffit dressings):** `hot_spring_layers_0067_01-copy-49` (15× tattered hanging curtain, `z=0.67`), `0068_01-copy-51` (2× slender torn ribbon), `0069_01-copy-53` (3× deep U-shaped swag under arches, `z=1.09`), `0065_01-copy-45` (1× wide U-swag, `Fungus2_01.png` row 2 center).
- **Poles (Stag station only):** `station_pole` (1× in `Fungus2_02`, breakable `tall_stag_pole_break_01/02`, `stag_pole_tall_break_03..05`).
- **Shrines, collectibles & remains:** Mask shard plinth (`mask_shard_plinth_0000_2`/`0001_1`, `vessel_plinth_0000_3`, `Heart_Piece_01/02/03`), `left_rubble` (2× carved broken block), bug corpses (`corpse_set_01_0002_dead_bug_05` 3×, `0001_dead_bug_04` 2×, `ghost_shrines_0007_bug_corpse_04` 1×).

### Terrain > Floors / Rock / Ceilings / Distant land
- **Built floors:** Heavy shared Crossroads highway stone decking — `highway_01_layered_0001..0004` (58–62× each, `z=-0.45..-0.01`), `highway_02_layered_0000..0003` (11–18× each), `cd_floor_highway_05` (5×).
- **Natural floor strips (`Fungus2_02` & `Fungus2_34` edges):** `fung_floor1_0002_Layer-0` (10×), `0000_Layer-1` (4×), `0001_Layer-2` (4×).
- **Floating platforms (`Fungus2_01`):** `plat_float_02` (3× small dark carved stone stepping blocks in left shaft), `fung_plat_float_02/05/07` (1× each mossy stone stepping platforms).
- **Rock & pearl rock:** `stagdoor_0003_Color-Balance-1-copy-15` (46× stacked dark pebbles along undersides/corners); wild Fog Canyon pearl-rock clusters `fungd_rock_05_0000..0003_a` (3–4× each at `Fungus2_02` / `Fungus2_34` tunnel borders); `wall_black_r` (2×).
- **Moss-draped overhead cave roofs:** `fung_big_roof_0001_a` (13× hanging floral-dotted moss braids), `0000_a` (7×), `0003_a` (4×), `0002_a` (3×), `z=3.15..50.46`.
- **Distant land / backdrop:** `station_BG` (9×, `z=19.85..56.44`, `41×28`, hazy out-of-focus arched distant massifs & bokeh light orbs).

### Plants > Bushes / Hanging growth / Vines and roots / Thorns / Stalks and fungi
- **Purple-and-cyan speckled moss cushions (distinctive Queen's Station flora):** `fung_new_0133_Layer-236` (155×, `z=-11.85..6.19`), `fung_new_0127_02` (34× dark purple-white dotted mound), `fung_new_0128_01` (34× cool blue-white dotted mound), `fung_new_0132_Layer-237` (24× conical purple-blue bud cluster), `fung_new_0129_Layer-240` (3× black FG bush), `Fung_FG_Silhouettes_0004_fv5` (4× blurred black FG fern).
- **Ground grass & stalks:** `simple_grass0000` (38× black FG/play tufts, `z=-9.68..0.35`), `grass_01..03_idle0000` (1× each), `fung_new_0065_Layer-293` (4×) / `0071_Layer-277` (1×) / `0072_Layer-276` (1×).
- **Climbing leafy ivy (`fung_ivy` parent):** `ruins_resting_extra_bits_0017_v5`..`0021_v1` (9–10× each, `z=-1.9..3.29`) — deep teal-green broad pointed leaves climbing the thick right-hand vertical stone piers (`Fungus2_01.png` right column).
- **Hanging growth:** `fung_FG_hanging_01` (52×, `z=-20.5..-0.45`), `fungd_vine_01_0000/0001_a` & `fungd_vine_02_0000..0003` (17× each), `fung_vine_cut000` (13× cuttable), `fung_root_05` (4×), `Fung_FG_Silhouettes_0001_fb3` (3×), `fungd_vine_03` (2× drooping root swag with moss fringe), `fungd_vine_04` (1×).
- **Red-tipped barbed thorns (`Fungus2_01` lower-right secret shard passage):** `fungd_spikes_03` (14×), `01` (11×), `02` (5×), `05` (5×), `04/06/07` (1× each), black backings `fungd_spike_sil_01/03` (2–3×) and `thorns_wall` (6×).
- **Glowing Fungal-transition mushrooms (`Fungus2_34` Willoh's loft only):** `giraffe_mush_0002_mush` (41×), `0003_mush` (23×), `giraffe_mush_animated0000` (15× glowing spotted spore stalks), `0006/0000/0005/0008_mush` (1–4×), `mid_mush__giraffe_back` (2× large glowing teal mushroom cluster).

### Rendering > Fog and mist / Glows / Solid fills / Soft masks
- **Atmosphere & light:** `white_solid` (2× pale hazy luminous background backdrop), `town_layered_0027_10` (5× wide translucent mist bands), `greenpath_fog` (9× in `Fungus2_02`/`34`), `white_light` (5× wide soft pale-pink/white vertical light shafts), `light_effect_v02` (24× lamp & spore blooms), `hot_spring_layers_0005_01-copy-85` (3× doorway glow).
- **Fills & masks:** `black_solid` (127×), `fungus_black_solid` (12×), `level_tile` (12×), `msk_generic_soft` (5×), `waterway_pipe_mask_01` (2×).

## How pieces stack in the real rooms
1. **Main multi-tier transit atrium (`Fungus2_01.png` rows 1–3):**
   - **Far backdrop (`z ≈ 13..56`):** Soft luminous mist wall (`white_solid`, `station_BG`, `white_light`, `town_layered_0027_10`) with hazy pale pink-lavender and cyan-blue light shafts, far moss ceilings (`fung_big_roof_0000..0003_a`), and recessed gothic lancets (`fung_station_bits_0000_a`) + `back_arches` (`cd_archway_02`, `town_grave_cross_bits_01_0009_*`).
   - **Near background (`z ≈ 0.5..4`):** Horizontal iron truss spans (`hot_spring_layers_0050_*`, `cd_vert_strut_01`), fluted stone colonnades (`fungd_arch_back_02` + `fungd_pole`), wrought-iron scrollwork balconies (`fung_new_0134_Layer-235`), tattered drapes & U-swags under arches (`hot_spring_layers_0065/0067/0068/0069`), and **dense cascades of hanging rune tablets** (`fung_station_bits_0002/0005/0006/0007_a` on `0003_a` cords) filling every bay.
   - **Play layer (`z ≈ -0.5..+0.2`):** Solid black platforms capped with layered cut stone (`highway_01/02_layered_*`, `cd_floor_highway_05`), supported underneath by `cd_archway_01`, `cd_archbase_01`, `cd_wall_01`, and `stagdoor_0003_Color-Balance-1-copy-15` rubble; lit by tall pink-glowing double-globe streetlamps (`fung_new_0063/0064` + `fungus_lamp_02_top`) and bracket lamps (`cd_mid_wall_detail_lamp_l`). Right-side piers are wrapped with climbing teal ivy (`ruins_resting_extra_bits_0017..0021`) and lower passages lined with red-tipped briars (`fungd_spikes_*`).
   - **Foreground (`z ≈ -1..-20`):** Heavy black hanging moss curtains (`fung_FG_hanging_01`, `fungd_vine_*`), purple-white speckled moss rims (`fung_new_0127/0128/0132/0133`), and dark swaying grass silhouettes (`simple_grass0000`).
2. **Stag station chamber (`Fungus2_02.png`):**
   - Pointed gothic lancets (`fung_station_bits_0000_a`), backlit conservatory foliage, and hanging rune tablets frame the wrought-iron bench (`town_bench`), ornate Stag bell, arched Stag gate (`station_BG_tunnel` + `Stag_tunnel_Grate`), and pink-glowing Stag lamp post, bounded on the left by wild Fog Canyon pearl rock (`fungd_rock_05_*`) and foreground black fern/moss silhouettes (`Fung_FG_Silhouettes_*`, `fung_root_05`).
3. **Willoh's loft (`Fungus2_34.png`):**
   - Hidden behind dark mossy reveal masks (`giraffe_masks_*`), the loft blends Queen's Station rune tablets & stone arches with bright cyan-green spotted Fungal Wastes mushrooms (`mid_mush__giraffe_back`, `giraffe_mush_*`) and Willoh's ragged awning (`giraffe_camp`).

## Colour and tone range
- **Stone & wrought iron:** Cool **blue-slate and silver-indigo charcoal** (`#4a5c78`–`#7b94b4` carved highlights, `#1c2434`–`#2c384e` mid-stone, `#070a12` near-black ironwork and foreground silhouettes).
- **Atmospheric mist & backlit haze:** Ethereal **pale glacier-cyan (`#78b8d0`–`#b4e4f2`)** washed with **soft rose-lavender / dusty orchid light shafts (`#c89ec0`–`#f0cde0`)** — noticeably airier and more lavender-pink than Crossroads' cold grey-blue or Greenpath's emerald-olive.
- **Accent glows:** Warm **blush-pink / pearl-white** lamp globes (`#ffd4e8`–`#ffffff`) and cool **pale ice-blue** rune-tablet inscriptions (`#a8cce4`–`#e2f4ff`).
- **Botanical accents:** Deep **blue-violet and teal-moss** cushions dotted with tiny lilac/white buds (`#58427a`, `#3c6e6a`), rich **forest-teal** climbing ivy leaves, and sharp **crimson-orange** thorn tips (`#d45848`) in the lower-right alcove; bright **emerald-cyan** glowing fungi strictly in Willoh's `Fungus2_34` loft.

## What this kit LACKS
- **No unique dressed-stone wall panels (`Built walls`) or custom roofs/eaves:** Queen's Station relies on shared Crossroads masonry (`cd_wall_01`, `cd_archway_*`, `highway_*`) rather than its own wall blocks or greenhouse gables/windows. For full conservatory roofs, carved royal stone walls (`fungd_wall_*`), and glass domes/windows, pair with `queens-gardens.md`.
- **No glass tanks, acid pools, or water:** Unlike Teacher's Archives and wild Fog Canyon, Queen's Station is dry and contains no liquid hazards or specimen vats.
- **No non-Stag breakable poles, carts, chains/counterweights, or mine machinery:** Only the Stag station pole (`station_pole`) and streetlamp posts (`fung_new_0063/0064`) exist as standing verticals (`user-patterns.md`: Crossroads poles become plants/vases or lamps rather than bare posts).
- **No tall natural rock walls or Fog Canyon pearl-rock cliffs:** Only small tunnel-edge pearl clusters (`fungd_rock_05_*`) in `Fungus2_02`/`34`; natural cliffs must come from `wild-fog-canyon.md`.
- **No ordinary flowering bushes or tall trees:** Only low purple/blue-speckled moss cushions (`fung_new_0127..0133`), climbing ivy, thorns, and hanging curtains (Willoh's glowing mushrooms are Fungal Wastes transition props specific to `Fungus2_34`).
