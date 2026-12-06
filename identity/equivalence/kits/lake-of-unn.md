# Sub-area kit: Lake of Unn / Unn's shelter (Greenpath style)

- **Rooms (3):** `Fungus1_26` (Lake of Unn wide misty shoreline, iron pier, and Unn's shelter exterior), `Fungus1_Slug` (flooded acid cavern beneath/beyond the lake where Unn emerges), `Room_Slug_Shrine` (intimate dark shrine interior where Quirrel rests).
- **Shots & renders inspected:** In-game shots [Fungus1_26.png](../../../shots/Fungus1_26.png), [Fungus1_Slug.png](../../../shots/Fungus1_Slug.png), [Room_Slug_Shrine.png](../../../shots/Room_Slug_Shrine.png); full-visibility room render [Room_Slug_Shrine.png](../../data/rooms/Room_Slug_Shrine.png); plus sprite crops from all 3 rooms.
- **Role in equivalences:** Greenpath's **organic acid-lake, smooth bubble-pebble grotto, porous honeycomb stone, and ancient ribbed-shell shrine kit**. Useful for `Crossroads -> Greenpath` aquatic/grotto rooms (e.g. `Crossroads_30` Hot Spring, watery/acid basins, or organic shrine exterior/interiors) and for the slender wrought-iron lakeside pier (`ruin_add_girder` + `tramway_*`). Reserve the hero ribbed shell dome (`fung_new_0018_Layer-331` + `0043_Layer-305`) and `Slug_Shrine_0000_a` for unique shrines/huts (e.g. Ancestral Mound or Salubra-like sacred grottoes), not ordinary corridors.

## Sprites by taxonomy leaf

### Architecture > Landmarks > Unn's shelter (exterior ribbed shell dome & shrine interior)
- **Exterior shell temple (`Fungus1_26`):**
  - `fung_new_0018_Layer-331` (`16.18×21.86`, `z=1.0`): towering conical horizontally-ribbed dark carved shell/stone dome with a pointed arched entrance cutout.
  - `fung_new_0043_Layer-305` (3×, `16.08×14.73`, `z=3.38`): huge curved horn-like shell-stone spines sprouting diagonally off the temple flank, encrusted in speckled moss.
  - `fung_new_0019_Layer-330` (`4.79×7.52`, `z=0.78`): soft pale doorway edge highlight; `fung_new_0017_Layer-332` (`6.55×8.6`, `z=3.14`): blurred dark indigo-violet arched doorway recess backing.
- **Interior shrine (`Room_Slug_Shrine`):**
  - `Slug_Shrine_0000_a` (`22.25×14.46`, `z=0.85`): full painted interior shrine mural depicting tall dark vertical reeds and a spiralled carved Unn slug-effigy totem bathed in cold blue-green light shafts.
  - `Slug_Shrine_0003_a` (`24.9×16.54`, `z=-0.4`): arched pure-black silhouetted cave-ceiling frame hung with trailing vine loops.
  - `Slug_Shrine_0001_a` (`15.7×1.96`, `z=-0.13`) & `Slug_Shrine_0002_a` (`5.06×1.04`, `z=-0.27`): flat dark cobbled shrine floor strips.

### Architecture > Supports > Pillars and columns / Iron pier girders
- **Colossal spiral-carved lake megaliths (`Fungus1_26` & `Fungus1_Slug` far background):**
  - `fung_new_0027_Layer-321` (3× in `26`, `13.44×34.0`, `z=49.3`) & `fung_new_0028_Layer-320` (3× across `26`/`Slug`, `12.78×34.7`, `z=37.6`): immense weathered spiral-carved mossy stone monolith pillars looming through the lake haze.
- **Slender wrought-iron lakeside pier (`Fungus1_26`):**
  - `ruin_add_girder` (`12.38×4.26`, solid): ornate filigree wrought-iron cantilevered arch-truss deck; `ruin_add_girderpiece` (`4.1×1.1`), `tramway_0003_Color-Balance-1-copy-29` (`23.44×0.6` thin top iron rail), `tramway_0001_Color-Balance-1-copy-33` (3× tall slender vertical iron stanchions), `tramway_0012_Layer-19-copy-3` (2× vertical iron support posts).
- **Breakable one-way barrier (`Fungus1_Slug`):** `ancient_wall_pieces_0000_a_slug` (2× stacked dark smooth-pebble breakable wall), braced by `ancient_wall_pieces_0002_a` / `0006_a` (small diagonal timber planks — the only wood in the sub-area).

### Terrain > Rock / Walls / Floors / Distant land / Liquids (bubble-pebble & honeycomb grotto)
- **Smooth bubble-pebble acid-shore edging & banks (signature Lake of Unn rock grammar):**
  - `slug_floor` (97×: 88 in `Fungus1_Slug`, 9 in `Fungus1_26`, `2.06×3.32`, `z=-0.12`): smooth rounded stacked dark river-pebble wall and floor edging strip.
  - `fung_acid_BG_04_0002_a` (192×: 173 in `Slug`, 19 in `26`), `0004_a` (33×), `0000_a` (32×), `0001_a` (23×), `0003_a` (18×): smooth stacked dark rounded shore boulders lining cliffs, ledges, and submerged overhangs.
  - `ar_0001_acid_rocks` (97×), `0004_acid_rocks` (39×), `0003_acid_rocks` (29×), `0002_acid_rocks` (28×), `0005_acid_rocks` (6×): low rounded dark pebble banks and shoreline ridges rising behind the glowing acid surface.
  - Deep-cave layered pebble ridges (`Fungus1_Slug`): `fung_slug_back` (18× clustered dark pebble mound), `fung_acid_water_BG_02_0001_a` (10×), `0000_a` (5×), `0002_a` (5×), `0003_a` (5×), `0005_a` (3×), `0004_a` (2×), `fung_acid_bg_01` (1×).
- **Porous honeycombed shell-stone domes (`Fungus1_26` background):**
  - `fung_new_0030_Color-Balance-1` (4×), `0033_Color-Balance-1-copy-6` (3×), `0031_Layer-318` (2×), `0032_Color-Balance-1-copy-5` (2×): distinctive lotus-pod-like dark teal/indigo stone domes perforated with circular cavities and mint moss dots.
- **Shared wild Greenpath rock, floors & distant backdrops (`Fungus1_26`):**
  - Coiled spiral stones `fung_new_0023_Layer-325` (15×), `0022` (10×), `0020` (9×), `0021` (5×); mossy boulders `fung_new_0086..0089_a` (4× each), `fung_bg_rocks_full_01` (4×), `fungd_rock_01_0002_a` (1×); cave roofs `fung_big_roof_0001_a` (17×), `0003_a` (11×), `0000_a` (7×), `0002_a` (6×); mossy floors `fung_floor1_0001/0002` (18× each), `floor_layered_0000..0003_green` (3× each); distant backdrops `BG_bush_set` (11×), `fungd_BG_b08_0000..0002` (11× each, `z=75..79`).
- **Liquids > Acid (the glowing lake itself):**
  - `acid_top_version_03_030` (47×: 41 in `Slug`, 6 in `26`) + `003` (1×), bright luminous emerald-mint gradient `hot_spring_layers_0032_Color-Balance-1-copy-3` (8×), plus steam/mist `water_fog` (28×).

### Plants > Vines and roots / Stalks and fungi / Hanging growth / Bushes
- **Acid-shore branching coral roots & kelp shoots (dominant `Fungus1_Slug` silhouette frame):**
  - `fung_acid_BG_05` (138×: 99 in `Slug`, 39 in `26`, `z=-1.9`) & `fung_acid_BG_06` (9×): pure-black silhouetted branching coral-like root tendrils carpeting foreground banks and ceilings.
  - `ar_0006_acid_rocks` (36×: 31 in `Slug`, 5 in `26`, `z=7.0`): curved forked green coral-like underwater-plant tendrils rising behind the acid surface.
- **Cuttable dangling cavern cords & hanging moss:**
  - `cord_01_left0000` (44× + hidden `cord_01_death` 44× in `Slug`): thin vertical swaying dark vine/kelp cords hanging over the acid tunnels.
  - `fung_FG_hanging_01` (78×), `fungd_vine_01/02` (3× each), `fung_root_04` (2×), `fung_root_05` (1×), `fung_vine_cut000` (2× in Shrine), `fungd_vine_04`/`08` (1× each).
- **Moss cushions, ivy, reeds & grass:** `fung_new_0133_Layer-236` (108×), `0126_03` (88×), `0127_02` (53×), `0128_01` (39×), `0132_Layer-237` (39×); broad climbing ivy `ruins_resting_extra_bits_0017..0021` (5–6× each in `Room_Slug_Shrine`); breakable hollow reeds `fung_new_0071_Layer-277` (6× + `_base`/`_top`) & `0065_Layer-293` (2× + `_base`); grass `simple_grass0000` (30×), `grass_03_idle0000` (6×), `grass_02_idle0000` (1×).

### Props > Furnishings & Rendering > Glows / Fog / Secret masks
- **Rest bench (`Room_Slug_Shrine`):** `slug_shrine_bench` (`4.26×1.6`, `z=0.03`): unique leafy mossy carved dark-stone shrine bench (zero wood!).
- **Atmosphere, sunbeams & masks:** `water_fog` (28×), `greenpath_fog` (23×), `white_light` (6× — broad luminous diagonal aqua-mint sunbeams piercing down onto the lake in `Fungus1_26`), `light_effect_v02` (12×), `cd_room_beam_glow` (1× vertical pale beam in `Room_Slug_Shrine`), organic root-edged secret mask `slug_mask_01` (2× in `Slug`), `msk_generic_soft` (6×), `msk_generic` (1×), `greenpath_black_solid` (46×), `level_tile` (12×), `WhiteWave_01` / `ground_plink_000` (2× each).

## How pieces stack in the real rooms
1. **Lake of Unn wide misty shoreline (`Fungus1_26.png`):**
   - **Far background (`z ≈ 15..79`):** Distant spore outcrops (`fungd_BG_b08_*`), colossal spiral-carved stone megaliths (`fung_new_0027/0028`), honeycombed porous stone domes (`fung_new_0030..0033`), coiled spiral boulders (`fung_new_0020..0023`), and huge leafy bush banks (`BG_bush_set`) bathed in thick glowing teal mist (`greenpath_fog`) pierced by wide diagonal aqua-white light beams (`white_light`).
   - **Near background & landmark (`z ≈ 0.5..10`):** To the right of the glowing acid lake rises Unn's tall horizontally-ribbed conical shell temple (`fung_new_0018_Layer-331` + horned spines `0043_Layer-305` + glowing doorway `0019`/`0017`), heavily crusted with speckled moss cushions (`fung_new_0126..0133`) and flanked on the right by hollow reed stalks (`fung_new_0071`/`0065`).
   - **Play layer (`z ≈ -0.4..+0.2`):** Wide luminous glowing mint-cyan acid lake (`acid_top_version_03_030` + `hot_spring_layers_0032_*` + `water_fog`), spanned by a delicate dark wrought-iron pier (`ruin_add_girder` + `tramway_0001/0003/0012`) meeting mossy shorelines (`fung_floor1_*`, `ar_0001..0004_acid_rocks`).
   - **Foreground (`z ≈ -1..-16`):** Heavy pure-black hanging moss curtains (`fung_FG_hanging_01`, `fung_big_roof_*`), sagging mossy roots, and silhouettes of branching shoreline roots (`fung_acid_BG_05`).
2. **Flooded Unn acid cavern (`Fungus1_Slug.png`):**
   - Tight claustrophobic acid-filled tunnels lined wall-to-wall with smooth glossy dark bubble-pebbles (`slug_floor`, `fung_acid_BG_04_*`) and backed by layered dark pebble ridges (`ar_0001..0004`, `fung_acid_water_BG_02_*`, `fung_slug_back`) and curved coral tendrils (`ar_0006`), framed in foreground by dense pure-black branching root thickets (`fung_acid_BG_05`/`06`) and hanging cords (`cord_01_left0000`) over glowing mint-teal acid pools.
3. **Unn's Shrine interior (`Room_Slug_Shrine.png`):**
   - Enclosed curved cave frame (`Slug_Shrine_0003_a`) around the single painted tall-reed & carved-slug totem mural (`Slug_Shrine_0000_a`), lit centrally by a pale vertical beam (`cd_room_beam_glow`), floored with `Slug_Shrine_0001/0002_a`, edged with broad climbing ivy (`ruins_resting_extra_bits_0017..0021`), and furnished with the mossy carved stone bench (`slug_shrine_bench`).

## Colour and tone range
- **Atmosphere & water glow:** Vivid **luminous turquoise-emerald and pale aqua-mint** (`#66fce0`–`#c8fff4` bright acid surface and diagonal light shafts in `Fungus1_26`; `#185860`–`#288682` misty mid-lake haze; `#0b2434` deep cool cerulean-indigo tunnel shadows in `Fungus1_Slug` and `Room_Slug_Shrine`) — noticeably cooler, wetter, and more ethereal aqua-cyan than wild Greenpath's leafy emerald-green.
- **Pebble rock & shell shrine:** Glossy **deep blue-teal and dark slate-emerald** (`#264a4c`–`#46706c` smooth pebble highlights on `slug_floor`, `fung_acid_BG_04_*`, and `ar_0001..0005`; `#2e444a`–`#4e686c` ribbed shell dome `fung_new_0018_Layer-331`; `#2c2444`–`#406868` indigo-tinted porous honeycomb domes `fung_new_0030..0033`).
- **Foreground silhouettes:** Pure **velvet black** (`#030708`) for `fung_acid_BG_05/06`, `cord_01_left0000`, `fung_FG_hanging_01`, and `Slug_Shrine_0003_a`, silhouetting crisp organic coral-root shapes against the bright glowing acid.

## What this kit LACKS
- **No modular built masonry walls, colonnades, arches, windows, or roofs:** The only architecture is the single unique ribbed shell dome (`fung_new_0018_Layer-331`), the single interior shrine mural (`Slug_Shrine_0000_a`), two colossal far-BG spiral monoliths (`fung_new_0027/0028`), and the slender wrought-iron pier (`ruin_add_girder` + `tramway_*`).
- **No lamps, lanterns, signs, fences/railings, or barrels:** Lighting is exclusively natural acid glow (`water_fog` + `hot_spring_layers_0032_*`) and overhead sunbeams (`white_light`, `cd_room_beam_glow`).
- **No floating platforms, thorns, iron spikes, or remains:** Hazards are exclusively the glowing acid lake (`acid_top_version_03_030`).
- **No wooden buildings** (only two small timber braces `ancient_wall_pieces_0002/0006_a` on the breakable pebble shortcut wall — fully compliant with the Greenpath no-wood / planks-OK rule).
