# Sub-area kit: Overgrown Mound (Fog Canyon style)

- **Room:** `Fungus3_44` (Overgrown Mound approach, conservatory ruin gallery, and Shaman hut entrance; the sole room assigned to `Overgrown Mound` in `identity/areas.json`).
- **In-game shot inspected:** [Fungus3_44.png](../../../shots/Fungus3_44.png).
- **Role in equivalences:** Fog Canyon's **Snail Shaman landmark sub-area** — the direct thematic counterpart to **Ancestral Mound** (`Crossroads_06`) via its ribbed shell hut (`Shaman_Hut_Ruin` / `Shaman_Hut_Ruin_Inside`) and foreground skull totems (`wd_pole_02/04`). Architecturally, it also acts as a compact bridge into `queens-gardens.md`, stacking carved royal-stone walls, arches, greenhouse windows, and braided-rim floating piers amidst dense emerald-teal botanical overgrowth and an acid pool.

## Sprites by taxonomy leaf

### Architecture > Landmarks > Overgrown Mound
- **Shaman hut portal (`Fungus3_44.png` row 2 cols 1–2):**
  - `Shaman_Hut_Ruin` (1×, `z=1.49`, `12.5×8.4`): curved ribbed dark chitin-and-stone arched doorway resting on stacked dark pebble footings.
  - `Shaman_Hut_Ruin_Inside` (1×, `z=5.34`, `13.9×12.5`): soft violet-indigo glowing interior cavity backing the doorway recess — the only warm-violet accent in an otherwise emerald-teal room.

### Terrain > Walls > Built walls & Architecture > Supports (Queen's Gardens royal stone kit)
- **Built walls & braided cornice corners:**
  - `fungd_wall_02` (12×, `z=-0.39..6.57`, `8.8×11.7`): vertical carved blue-slate stone pier wall panel accented with oval shell-like carved bosses and stepped horizontal collar moldings.
  - `fungd_wall_03` (1×, `z=-0.3`): double-springing arch spandrel stone wall block.
  - `fungd_corner` (8×, `z=-0.03`, `4.5×1.9`): carved stone cornice L-corner with distinctive braided/rope-molded upper rim capping platforms and drop-offs (`Fungus3_44.png` row 2 col 3–4).
- **Arches (`Fungus3_44.png` row 3 col 3–4 underside arcade):**
  - `fung_separate_arch` (20×, `z=-0.03`, `3.1×3.1`): carved dark stone arch crown with ornate trefoil/acanthus fleur-de-lis keystone relief.
  - `fung_small_arch` (2×, `z=-0.27`, `4.6×3.9`), `single_arch` (2×, `z=-0.23`), `big_arch_full` (1×, `11.9×5.3` broad grand span with central crest), `big_arch_back` (1×, `z=1.57` fluted dark vault soffit), `big_arch_half` (1×).
- **Pillars, columns & jambs:**
  - `fung_separate_support` (19×, `z=-0.19`, `1.4×3.9`): stepped-ring base column shaft paired with `fung_separate_arch`.
  - `left_support` (6×, `z=-0.18`, `1.7×4.1`): thicker vertical carved stone pier with oval bosses.
  - `fungd_greenhouse_door_02` (2×, `z=1.85`, `1.7×8.5`): tall slender stepped stone greenhouse doorway jamb; `arch_bottom_01` (1× capital collar).
- **Greenhouse windows & horizontal filigree frieze (`Fungus3_44.png` row 2 col 3–4):**
  - `fungd_greenhouse_window_01` (9×, `z=2.09`, `3.8×11.3`): tall pointed leaded-glass and wrought-iron conservatory window panel forming the glowing teal rear gallery wall.
  - `hot_spring_layers_0053_01-copy-20` (2×, `z=1.23`, `9.2×2.8`): horizontal wrought-iron floral scrollwork frieze band spanning across the conservatory background.

### Terrain > Floors / Rock / Ceilings / Distant land / Liquids
- **Natural floor strips (layered moss & stone):** `fung_floor1_0002_Layer-0` (83×, `z=-0.1`) & `0001_Layer-2` (73×, `z=-0.27`), layered green stone `floor_layered_0000..0003_green` (6–9× each), Queen's Gardens smooth stone walkway caps `fungd_floor_03_0001_a` & `0002_a` (17× each), `fung_floor_03` (2×).
- **Floating platforms (`Fungus3_44.png` row 2 col 3, row 3 cols 3–4):** `royal_garden_plat_01` (5×, 2 solid, `2.5×4.1` tall cylindrical carved royal stone pier with braided top rim & oval bosses) and `royal_garden_plat_02` (3×, 2 solid, `2.3×1.7` compact flat carved stone stepping block with braided rim).
- **Breakable one-way wall:** `crumble_floor_fungus` (2×, mossy pale-speckled crumbling plug) backed by timber braces `ancient_wall_pieces_0002_a` / `0006_a` (1× each).
- **Background pearl/moss rocks & acid-shore boulders:** `fung_new_0089_a` (13×) + `0086/0087/0088_a` (5× each, `back_rocks_02` — dark mossy boulders studded with teal & purple glossy pearl clusters), `fung_new_0090/0091/0092_d` (3× each, `back_rocks_01`), `fung_bg_rocks_full_01` (2×), acid-shore boulders `ar_0004_acid_rocks` (2×) & `fung_acid_BG_04_0000/0002/0003/0004_a` (1× each), `wall_black_l` (5×).
- **Ceilings & distant land:** `fung_big_roof_0001_a` (4×), `0003_a` (2×), `0000_a` (1×), `0002_a` (1×) at `z=54..84`; `fung_BG_v08` (4×, `z=115.8`, distant dark spore-dotted cavern wall).
- **Liquids > Acid (`Fungus3_44.png` row 2 col 1):** `acid_top_version_03_030` (6×, `z=-1.65`), `hot_spring_layers_0032_Color-Balance-1-copy-3` (1× acid pool gradient), `acid_waterfall20003` (1×, `z=6.47`) + `waterfall_base_v010005` (1×).

### Plants > Bushes / Hanging growth / Vines and roots / Stalks and fungi
- **Giant Queen's Gardens flowering bushes & exotic stalks (`Fungus3_44.png` row 3 cols 2–4):**
  - `fungd_plant_16_0000_Layer-1` (28×, `10×10` huge lush blue-green floral rosette), `0001_Layer-2` (14× root base), `0002_Layer-0` (14× flanking rosettes), `0003_Layer-3` (14× coiled fern fiddlehead stalk).
  - `fungd_plant_17_0000..0006_a` (3–4× each: broad cupped bushes, tall tulip/vase flower stalks, dotted bud stems, curled fiddleheads).
  - `fungd_plant_01` (3× foreground bulbous branching stalk).
- **Dense mossy edge cushions, grass & climbing ivy:** `fung_new_0133_Layer-236` (201×, `z=-6.5..9.8`), `fung_new_0127_02` (53×), `fung_new_0128_01` (37×), `fung_mid_bush` (19×), `simple_grass0000` (52× swaying dark grass tufts), climbing teal ivy `ruins_resting_extra_bits_0017_v5`..`0021_v1` (12× each).
- **Heavy sinuous hanging vines & ceiling moss (`Fungus3_44.png` row 1 & row 3):** `fung_FG_hanging_01` (105×), `fungd_vine_11_0000..0005` (10–26× each: thick curling sinuous dark ceiling tendrils dominating the upper silhouette!), `fung_vine_cut000` (15× cuttable), `fungd_vine_10` (7× massive 41-unit twisted vertical vines at `z=0.8..45.8`), `fungd_vine_09_0000/0001_a` (3× each looping overhead swags), `fungd_vine_12` (3×), `fungd_vine_13_0000..0002` (1× each).
- **Acid-shore silhouetted roots (`Fungus3_44.png` row 2 col 1):** `fung_acid_BG_05` (9×, `z=-3.5`) and `fung_acid_BG_06` (3×, branching dark coral-like shore tendrils framing the acid pond).

### Props > Lamps / Poles / Shrines and totems
- **Lamps:** `fung_new_0063_Layer-295` (2×) + `fungus_lamp_02_top` (1×) + `fung_new_0064_Layer-294` (2×) + `_lamp_full`/`_lamp_break` + `shop_lamp_bug0000` (3×) — tall Fog Canyon globe streetlamps glowing cool pale mint-white in the lower conservatory hall (`Fungus3_44.png` row 3 cols 3–4).
- **Shaman skull totem poles:** `wd_pole_02` (1×, `z=-7.33`) and `wd_pole_04` (1×, `z=-8.54`) — foreground silhouetted Snail Shaman ritual poles outside the mound.
- **Shade Gate barrier:** `shade_gate_0000_shade_gaate_prongs` (2×), `0001_shadegate_front` (2×), `0002_shadegate_back` (2×), `shadow_gate_tendrils0001` (1×), `black_fader` (1×).

### Rendering > Fog and mist / Glows / Masks & Solid fills
- `greenpath_fog` (6×, wide emerald mist sheets), `water_fog` (2× over acid pool), `light_effect_v02` (7×), `white_light` (4×), `msk_generic` (4× secret reveal masks), `greenpath_black_solid` (2×), `level_tile` (4×).

## How pieces stack in the real room (`Fungus3_44.png`)
1. **Far background (`z ≈ 6..119`):** Distant dark spore walls (`fung_BG_v08`) and deep mossy cave roofs (`fung_big_roof_*`) layered behind huge twisted vertical vines (`fungd_vine_10`, `12`) and pearl-moss boulder clusters (`back_rocks_02`: `fung_new_0086..0089_a`), washed in bright emerald-viridian mist (`greenpath_fog`, `white_light`).
2. **Conservatory mid-background (`z ≈ 0.5..5.5`):** Tall leaded-glass greenhouse windows (`fungd_greenhouse_window_01`, `z=2.09`) crossed by ornate horizontal wrought-iron filigree (`hot_spring_layers_0053_01-copy-20`, `z=1.23`), overgrown with huge flowering rosette bushes (`fungd_plant_16_*`, `17_*`, `fung_mid_bush`) and tall glowing streetlamps (`fung_new_0063/0064`). On the upper-left cliff (`row 2 cols 1–2`), `Shaman_Hut_Ruin` sits at `z=1.49` over the violet-glowing `Shaman_Hut_Ruin_Inside` (`z=5.34`), facing an acid pool (`acid_top_version_03_030` + `acid_waterfall20003`) rimmed with silhouetted roots (`fung_acid_BG_05/06`).
3. **Play layer (`z ≈ -0.4..+0.2`):** Solid black platforms capped by braided stone corners (`fungd_corner`), smooth garden slabs (`fungd_floor_03_*`), and lush mossy floor strips (`fung_floor1_*`, `floor_layered_*_green`), edged vertically by `fungd_wall_02` and underpinned by repeating carved stone arcades (`fung_separate_arch` + `fung_separate_support` + `left_support`, visible along the bottom strip of `row 3 cols 3–4`). Tall and short carved royal piers (`royal_garden_plat_01/02`) act as stepping blocks.
4. **Foreground (`z ≈ -1..-8.5`):** Heavy dark canopy of curling thick vines (`fungd_vine_11_*`) and ragged curtains (`fung_FG_hanging_01`) framing the top of every chamber, dense speckled moss rims (`fung_new_0133/0127/0128`), climbing ivy (`ruins_resting_extra_bits_0017..0021`), swaying black grass (`simple_grass0000`), and foreground skull totems (`wd_pole_02/04`).

## Colour and tone range
- **Ambient mist & botanical backdrop:** Saturated **emerald-jade and viridian teal** (`#3cc496`–`#72ebb8` backlit fog & acid surface, `#185848`–`#287c66` midground greenhouse & giant rosettes, `#0a2622` deep shadowed canopy) — noticeably greener and richer than wild Fog Canyon's lavender-cyan mist, closer to Queen's Gardens.
- **Carved stone & ironwork:** Cool **pale silver-slate and steel-blue** (`#7a92a4`–`#a4bccb` braided rims & fleur-de-lis highlights, `#263440`–`#3f5260` shadowed stone ribs) that pops cleanly against the emerald glow.
- **Foreground silhouettes:** Pure **velvet black / deep pine-charcoal** (`#030807`–`#0c1614`) for curling overhead vine masses, grass tufts, and skull poles.
- **Landmark accent:** Soft **twilight lavender-violet** (`#5a56a4`–`#9a94e6`) reserved solely for `Shaman_Hut_Ruin_Inside`, visually flagging the Shaman mound doorway.

## What this kit LACKS
- **No wrought-iron fences/railings or hanging rune signs:** Unlike Queen's Station and Queen's Gardens, `Fungus3_44` has no balustrades (`fung_new_0134_Layer-235` / `fungd_wall_fence_01`) and no hanging signs.
- **No domed greenhouse roofs, gothic church roofs, or benches/stag/civic furnishings:** It only uses the tall flat greenhouse window (`fungd_greenhouse_window_01`), horizontal filigree (`hot_spring_layers_0053_*`), and lower stone arcades; full exterior roofs/domes and benches come from `queens-gardens.md` or `queens-station.md`.
- **No barbed thorns or spike banks:** Hazard here is acid (`acid_top_version_03_030`), not Queen's Gardens briars (`fungd_spikes_*`).
- **No glass tanks, machines, carts, chains, or breakable non-shaman poles:** Only the two silhouetted Snail Shaman skull totems (`wd_pole_02/04`) and two globe lamps (`fung_new_0063/0064`).
- **No wild Fog Canyon translucent jellyfish bubbles or pearl-rock cliffs:** Only mossy pearl boulders (`fung_new_0086..0092`) tucked into the background — wild Fog Canyon canyon cliffs come from `wild-fog-canyon.md`.
