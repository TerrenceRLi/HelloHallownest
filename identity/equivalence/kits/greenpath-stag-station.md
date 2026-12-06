# Sub-area kit: Greenpath Stag station (Greenpath style)

- **Room (1):** `Fungus1_16_alt` (Greenpath Stagway station platform).
- **Shots & renders inspected:** In-game shot [Fungus1_16_alt.png](../../../shots/Fungus1_16_alt.png); full-visibility room render [Fungus1_16_alt.png](../../data/rooms/Fungus1_16_alt.png); plus sprite crops of the station-specific and colonnade pieces.
- **Role in equivalences:** Greenpath's **overgrown royal-garden transit arcade kit** — the direct counterpart for `Crossroads_47` (Crossroads Stag Station) → Greenpath and any calm dressed-stone colonnade / bench alcove in `Crossroads -> Greenpath`. Like `queens-station.md` in Fog Canyon, it shows **how Team Cherry dresses the exact shared Hallownest Stagway skeleton (`station_BG_tunnel`, `stagdoor_*`, `cd_archway_*`, `highway_01_layered_*`, `town_bench`) in Greenpath style**: by replacing bare cavern backing with a **fluted stone arcade (`fungd_arch_back_02` + `fungd_pole_back`)**, **carved garden urns (`fung_new_0053_Layer-289`)**, **hanging lilac-and-green floral garlands (`fung_new_0114/0116/0112`)**, **lush mossy boulder edging (`fungd_rock_03_*`)**, **hollow green reeds & folded leaf-buds**, and **heavy black hanging moss curtains** — zero wood anywhere.

## Sprites by taxonomy leaf

### Architecture > Landmarks > Stag stations (shared Hallownest Stagway shell)
- **Stagway tunnel & foreground track frame:**
  - `station_BG_tunnel` (`18.06×17.82`, `z=3.3`): carved arched dark-stone Stagway tunnel mouth opening.
  - `station_BG_tunnel_02` (`15.78×19.06`, `z=16.27`): deep ribbed dark interior tunnel vault receding behind the portal.
  - `station_FG_tunnel_02` (`17.56×17.82`, `z=-0.11`): foreground arched black portal frame.
  - `tunnel_FG_layers_0000_Layer-1` (`z=-5.55`), `0001_Layer-2` (`z=-3.51`), `0002_Layer-3` (`z=-0.85`), `0003_Layer-4` (`z=-1.75`): silhouetted foreground curb/track tiers and vertical tunnel framing pier.
  - *(Non-sprite interactive/mesh pieces present in scene: `Stag_tunnel_Grate` arched iron gate, `Station Bell`, and `Stag`.)*
- **Right exit Stag doorway surround (`stag_door` assembly):**
  - `stagdoor_0000_Color-Balance-1-copy-3` (hidden/outer jamb, `z=-0.01`), `stagdoor_0002_Color-Balance-1-copy-7` (`z=0.53` curved cheek post), `stagdoor_0003_Color-Balance-1-copy-5` (`z=0.72` carved portal lintel/beam), `stagdoor_0004_Color-Balance-1-copy-9` (`z=0.9` inner arch jamb molding), backed by doorway glow `hot_spring_layers_0005_01-copy-85`.

### Architecture > Supports > Arches & Pillars (Greenpath garden colonnade)
- **Fluted Greenpath station colonnade (primary architectural dress):**
  - `fungd_arch_back_02` (6×, `3.94×3.4`, `z=1.38`): carved fan-fluted dark green-stone arcade spandrel arches spanning the entire platform gallery.
  - `fungd_pole_back` (5×, `1.1×5.82`, `z=1.75`): tall slender turned dark-stone colonnade columns supporting `fungd_arch_back_02`.
- **Shared Hallownest masonry arches & capitals (heavily overgrown with moss):**
  - `cd_archbase_01` (8×, `z=-0.26`), `cd_archway_02` (3×), `cd_archway_03` (3× fluted underside arch), `cd_archway_01` (1×), `cd_wall_01` (3× ribbed pier shaft), `cd_wall_01_solid` (1×).

### Terrain > Floors & Rock
- **Constructed stone platform capped with lush Greenpath moss:**
  - Shared paved highway slabs `highway_01_layered_0001..0004` (7× each, `z=-0.45..-0.01`) + hidden `highway_02_layered_0000..0003` (1× each), overlaid directly by mossy natural walk strips `fung_floor1_0002_Layer-0` (6×), `0001_Layer-2` (6×), `0000_Layer-1` (5×).
- **Moss-frosted foreground boulders & backdrop coiled stones:**
  - Foreground mossy ledge boulders: `fungd_rock_03_0001_Layer-1` (3×), `0002_Layer-0` (3×), `0003_Layer-3` (2×) — smooth dark rounded boulders dotted with glowing mint-green buds along the bottom edge of the platform.
  - Near/mid-BG coiled spiral stones (`boob_rocks 1`): `fung_new_0020_Layer-328` (2×), `0021_Layer-327` (2×), `0022_Layer-326` (2×), `0023_Layer-325` (2×).
  - Porous honeycombed ceiling discs: `fung_new_0033_Color-Balance-1-copy-6` (7×, `z=-4.75..+6.74`), plus ceiling pebbles `fungd_roof_vine_02_0000..0002_a` (3× each).

### Plants > Hanging growth / Bushes / Stalks and fungi (signature floral garden dressing)
- **Vertical leafy hanging flower garlands (distinctive station gallery drapery):**
  - `fung_new_0114_Layer-268` (8×, `1.54×9.55`), `fung_new_0116_Layer-266` (4×, `1.4×6.6` plum-lilac tinted leafy vertical garland), `fung_new_0112_Layer-270` (1×, `1.18×5.77`).
- **Ceiling moss curtains & looping vine swags:**
  - `fung_FG_hanging_01` (19×), `fungd_roof_vine_01_0005_a` (7× sagging loop) & `0000..0004_a` (6× each), `fungd_roof_vine_02_0003..0009_a` (3× each), `fung_vine_cut000` (3× cuttable), `fung_root_05` (2×), `fungd_vine_01/02` (1× each), `fungd_vine_03` (1×), draped vine loops `fungd_vine_09_0000/0001_a` (1× each) and wide sagging vine swags `fungd_vine_13_0000..0002` (1× each).
- **Moss cushions, grass & breakable hollow reeds (`fung_dressing_set_01`):**
  - Moss mounds: `fung_new_0133_Layer-236` (22×), `0128_01` (10×), `0126_03` (9×), `0127_02` (8×), `0129_Layer-240` (8× broad leafy bush clump), `0132_Layer-237` (7×), `0054_Layer-288` (2× compact leafy cluster).
  - Grass: `simple_grass0000` (20×), `grass_03_idle0000` (4×), `grass_02_idle0000` (3×).
  - Upright reeds & folded leaf-buds: `fung_new_0065_Layer-293` (5× hollow thick reeds), `0071_Layer-277` (3× slender reeds), `0069_Layer-279` (1×), `0070_Layer-278` (1×), `0072_Layer-276` (1×).

### Props > Poles / Lamps / Furnishings (garden planters, Stagway signpost lamp & bench)
- **Carved stone garden planter urns (signature station prop!):**
  - `fung_new_0053_Layer-289` (2×, `2.23×4.17`, `z=2.5`): classic pedestal carved dark stone garden urn overflowing with dark green foliage, standing neatly between the colonnade pillars behind the bench.
- **Breakable Stagway lamp-and-signpost (`station_pole`):**
  - `station_pole` (`1.78×6.78`, `z=0.06`, solid breakable, with shattered fragments `tall_stag_pole_break_01/02` and `stag_pole_tall_break_03..05`, lit by `shop_lamp_bug0000` + `light_effect_v02`): slender dark wrought-iron lamp post topped by a glowing pale round globe with an ornate scroll bracket carrying **three vertical hanging glyph tags**.
- **Bench:** `town_bench` + `town_bench_lit` (`2.86×1.4`, `z=0.01..0.02`): ornate wrought-iron scrollwork resting bench lit from behind by soft misty `white_light`.

### Rendering > Fog and mist / Glows / Solid fills
- `greenpath_fog` (9×), `white_light` (5× — soft luminous aqua-cyan shaft lighting the Stag tunnel entrance and bench), `light_effect_v02` (2×), `hot_spring_layers_0005_01-copy-85` (1×), `greenpath_black_solid` (6×), `level_tile` (4×), `white_solid` (1× `Stag Blanker`).

## How pieces stack in the real room (`Fungus1_16_alt.png`)
- **Far/mid background (`z ≈ 1.4..16.3`):** Deep cool cerulean-indigo mist (`greenpath_fog`, `white_light`) behind a continuous fluted stone garden colonnade (`fungd_arch_back_02` atop slender columns `fungd_pole_back`), backed at the lower edge by coiled spiral stones (`fung_new_0020..0023`), mossy urn planters (`fung_new_0053_Layer-289`), hollow reeds (`0065/0071`), folded buds (`0069/0070/0072`), and dangling vertical leafy garlands (`fung_new_0114/0116/0112`). On the left opens the arched Stagway tunnel (`station_BG_tunnel` + `station_BG_tunnel_02` + iron gate `Stag_tunnel_Grate`); on the right opens the carved exit doorway (`stagdoor_0002..0004`).
- **Play layer (`z ≈ -0.6..+0.2`):** Paved stone platform (`highway_01_layered_*` topped by `cd_archway_01..03` / `cd_archbase_01` / `cd_wall_01` structural ribs) overgrown everywhere with mossy floor strips (`fung_floor1_*`) and swaying grass (`simple_grass0000`, `grass_02/03`), furnished with the glowing globe Stagway signpost (`station_pole`), summoning bell (`Station Bell`), and iron bench (`town_bench_lit`).
- **Foreground (`z ≈ -1..-16`):** Dense velvety black hanging moss curtains (`fung_FG_hanging_01`, `fungd_roof_vine_01/02`, `fung_root_05`, `fungd_vine_09/13`), mossy foreground boulder rims (`fungd_rock_03_0001..0003`), silhouetted thick reed posts (`fung_new_0065_Layer-293`), and tunnel curb layers (`tunnel_FG_layers_0000..0003`).

## Colour and tone range
- **Cool tranquil moonlit-garden mood:** Noticeably **cooler and calmer blue-teal** than bright sunny wild Greenpath — deep **midnight cerulean-indigo** (`#10243c`–`#1c3e58`) behind the colonnade, lit by soft **pale cyan-aqua shafts** (`#74d4d8`–`#c0f4f0`) over the Stag tunnel and bench (`white_light`), and **cool weathered teal-slate stone** (`#365658`–`#587c7a`) on the fluted arcade (`fungd_arch_back_02`, `fungd_pole_back`) and tunnel arch (`station_BG_tunnel`).
- **Botanical accents:** Deep evergreen moss (`#143026`) frosted with **pale mint-emerald glow buds (`#88eba4`)** and **soft dusky lilac-violet blossom clusters (`#685c94`)** on `fung_new_0116_Layer-266`, `0126..0133`, and `fungd_rock_03_*`.

## What this kit LACKS
- **No unique non-Stag exterior buildings, walls, or roofs:** Beyond the shared Stagway tunnel (`station_BG_tunnel`) and fluted colonnade (`fungd_arch_back_02` + `fungd_pole_back`), there are no full walls, windows, or roofs (borrow `wild-greenpath.md` niches or `queens-gardens.md` conservatory walls/roofs when needed).
- **No hazards, acid pools, floating platforms, or enemies:** Purely a safe rest-and-transit room.
- **No wood of any kind:** Strictly stone masonry, wrought iron (`station_pole`, `town_bench`, `Stag_tunnel_Grate`), and lush botanical moss/vines/urns.
- **Only one lamp type (`station_pole`):** For non-station road lamps, use wild Greenpath's `fung_new_0063/0064` streetlamps.
