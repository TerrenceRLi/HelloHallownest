# Sub-area kit: wild Fog Canyon (Fog Canyon style)

- **Rooms:** `Fungus3_01`, `Fungus3_02`, `Fungus3_03`, `Fungus3_24`, `Fungus3_25`, `Fungus3_25b`, `Fungus3_26`, `Fungus3_27`, `Fungus3_28`, `Fungus3_30`, `Fungus3_35`, `Fungus3_47` (note: Archives exterior facade pieces in `Fungus3_47` are documented in `teachers-archives.md`).
- **In-game shots inspected:** [Fungus3_01.png](../../../shots/Fungus3_01.png), [Fungus3_02.png](../../../shots/Fungus3_02.png), [Fungus3_25b.png](../../../shots/Fungus3_25b.png), [Fungus3_28.png](../../../shots/Fungus3_28.png), [Fungus3_47.png](../../../shots/Fungus3_47.png).
- **Role in equivalences:** Fog Canyon's **natural terrain, flora, acid, and distant cave geology** kit (`identity/user-patterns.md` §2–§3). Maps to Crossroads natural caves, rock/shell clusters, ceiling rocks, foreground foliage, and standing poles (via tall bubble-stalks). Does **not** supply ordinary built architecture (see `queens-station.md` and `queens-gardens.md`).

## Sprites by taxonomy leaf

### Terrain > Rock > Pearl and bubble rock (core signature terrain)
Wild Fog Canyon has two interlocking pearl-rock sets:
1. **Pure pearl-bubble cavern set (`FC_set__*` & `bubble_mid_set_*`, concentrated in `Fungus3_28`, `Fungus3_25..26`):**
   - **Floor & ledge strips:** `FC_set__0014_3` (128× flat horizontal pearl-bubble top strip, `z=-0.14` — also rotated ~180° in locked cells to trim overhangs/ceilings), `FC_set__0013_ee` (138× underside/front cluster, `z=-0.66`), `FC_set__0012_1` (97× foreground edge cluster, `z=-1.23`).
   - **Wall faces:** `FC_set__0017_fog_canyon_wall_01` (66× play-layer pearl wall mass, `z=-0.44`), `FC_set__0016_fog_canyon_wall_02` (63× foreground pearl wall mass, `z=-2.58`).
   - **Hanging rock pillars / stalactite spires:** `FC_set__0022_fog_rock_pillar_03` (44× FG, `z=-3.7`), `FC_set__0023_fog_rock_pillar_02` (9× BG, `z=2.57`), `FC_set__0024_fog_rock_pillar_01` (9× BG, `z=1.16`) — user's preferred replacement for Crossroads ceiling rock spikes (`roof_FG_rock_07/08`).
   - **Mid-background bubble walls & roofs:** `bubble_mid_set_0000_4` (34×, `z=3.62`), `bubble_mid_set_0001_3` (37×, `z=4.31`), `bubble_mid_set_0002_2` (35×, `z=5.12`), `bubble_mid_set_0003_1` (34×, `z=5.16`), `FC_set__0015_fog-canyon-roof` (38× huge arched bubble ceiling canopy, `z=25.07`), `fog_canyon_bush_mid` (34× round pearl-rock mound despite its "bush" name, `z=4.68`).
2. **Mossy pearl-and-bubble rock clumps (`Fungus3_01..03`, `Fungus3_24..27`):**
   - `fungd_rock_05_0000_a` (19× FG pebbles), `0001_a` (150× play-layer mossy bubble cluster), `0002_a` (108× FG), `0003_a` (153× play-layer).
   - `fungd_rock_06_0000_a` (11×), `0001_a` (68× BG), `0002_a` (107× FG), `0003_a` (145× play-layer), `0004_a` (129× play-layer) — lavender-pearl encrusted clumps.
   - `fungd_rock_07_0000_Layer-1` (33× single pearl boulder), `0001_Layer-4` (43×), `0002_Layer-2` (35×), `0003_Layer-3` (38×) — mossy teal-pearl clusters.
   - Dark mossy/organic rock edging shared with Greenpath: `fung_new_0127_02` (268×), `fung_new_0126_03` (205×), `fung_new_0128_01` (127×), `fung_new_0132_Layer-237` (95×).

### Terrain > Floors (Natural floor strips, Floating platforms, Breakable floors)
- **Natural floor strips:** Mostly shared mossy floor caps `fung_floor1_0002_Layer-0` (491×, `z=-0.1`), `fung_floor1_0001_Layer-2` (366×, `z=-0.34`), `fung_floor1_0000_Layer-1` (58×, `z=-0.52`), `fungd_floor_01` (20×), `fung_floor_03` (17×), plus `FC_set__0014_3` (128×) in pure bubble rooms (`Fungus3_28`) and `fungd_floor_03_0001_a/0002_a` (16× each) near the Queen's Gardens border (`Fungus3_03`).
- **Floating platforms:** Mossy solid stepping blocks shared with Greenpath: `fung_plat_float_08` (14×), `07` (12×), `05` (10×), `03` (7×), `06` (5×), `02` (4×), `09` (4×), `01` (3×), `04` (3×) — in locked mappings the user frequently pairs a solid `fung_plat_float_*` block with `FC_set__0014_3` pearl edging.
- **Breakable and collapsing floors:** `fog_canyon_collapser1` (2× in `Fungus3_28`, `collapse small` FSM — crumbling bubble-rock bridge).

### Terrain > Ceilings, Loose rock, Liquids, Distant land
- **Cave roofs and stalactites:** `fung_big_roof_0001_a` (90×, `z=15.4`), `0003_a` (33×), `0002_a` (18×), `roof_03` (50× neutral roof silhouette).
- **Loose rock (acid-bank rocks):** `fung_acid_BG_04_0002_a` (76×), `fung_acid_BG_06` (19×), plus `fung_acid_BG_04_0000/0001/0003/0004_a` (8–12×).
- **Liquids > Acid:** `acid_top_version_03_030` (28×), `002` (12×), `012` (4× in `Fungus3_03`), `028` (2× in `Fungus3_24`), `008` / `010` (1× each in `Fungus3_25b`).
- **Distant land (far background geology):** `station_BG` (40× blurred pearl-crusted rock hill, `z=30.81`, `36.5×42.5`), `fog_canyon_FG` (12× colossal far bubble-rock cavern range despite FG name, `z=71.9`, `64.1×47.1`), `FC_set__0017_fog_canyon_wall_01_mid` (5×, `z=59.7`), `fung_BG_03` (7×, `z=103.4`), `fung_BG_04` (5×, `z=42.28`), `fung_BG_v10` (7×, `z=38.3`), `fung_BG_v08` (25×, `z=59.2`).

### Plants > Stalks and fungi / Pods and eggs / Bushes / Hanging growth / Lifeblood / Thorns
- **Stalks and fungi (also the user's substitute for bare poles!):**
  - Signature glossy bubble-bearing stalks: `fog_canyon_plants_0012_1` (54× large FG/BG, `z=-3.09`), `0000_6` (27× tall dark branching stalk, `z=1.36`), breakable play-layer stalks `fog_canyon_plants_0010_3` (13×), `0011_2` (10×), `0009_4` (9×), `0008_5` (5×), with their **cut stump bases** `fog_canyon_plants_0004_base1` (2×), `0005_base2` (6×), `0006_base3` (2×), `0007_base4` (4×).
  - Puffball flower stalk: `FC_set__0007_white_flower` (6× in `Fungus3_28`, `z=1.85`).
  - Tubular finger-fungi & reeds: `Fung_Temple_0014_9` (14×) & `0015_10` (8× brown finger-fungi clusters outside Archives in `Fungus3_47`), `fung_new_0068_Layer-280` (11× FG reed), shared `fung_new_0065_Layer-293` (35× breakable reed).
- **Pods and eggs:** `empty` (6× single glossy translucent ovoid bubble pod in `Fungus3_28`, `z=-1.9`).
- **Bushes & grass:** `fung_new_0133_Layer-236` (1340× ubiquitous dark mossy bush clump edging platforms), `simple_grass0000` (243× cuttable grass + `simple_grass_death0000` 125×), `fung_mid_bush` (23×), plus Queen's Gardens bushes `fungd_plant_17_*` (11–17×) near borders.
- **Hanging growth:** `fung_FG_hanging_01` (465× FG moss curtain), `fungd_vine_01_*` / `02_*` (88–90× each, dangling ceiling moss strands), `fungd_roof_vine_02_*` (21–31× each) & `01_*` (17–18× each), `fung_vine_cut000` (75× cuttable hanging vines), `fung_new_0081_Layer-272` / `0082_Layer-271` (far hanging thorny vines in `Fungus3_47`), `fungd_vine_01` (1×), `fungd_wall_09` (1× hanging wall moss). Creeping vines: `fungd_wall_08` (1×), `fungd_vine_10` (7×).
- **Lifeblood (keep-same, `Fungus3_30`):** `health_plant_010015`, `020011`, `010013`, `020007`, `020022`, `0001_base2`, `0005_base1`.
- **Thorns (border transitions `Fungus3_03`, `Fungus3_25b`):** `fungd_spikes_09_FG` (51×), `fungd_spikes_01..08` (2–8×).

### Architecture, Props & Rendering (sparse border pieces + fog)
- **Borrowed built ruins (`Fungus3_01..03`, `Fungus3_25b`, `Fungus3_27` — Queen's Station / Gardens style):** Carved walls `fungd_wall_01` (5×), `01_r` (5×), `02` (4×), `02_r` (3×), `03` (8×), `05` (3×), `fungd_wall_side_01` (2×); iron fences/gates `fung_new_0134_Layer-235` (38×), `fung_fence_02` (7×), `fung_fence_03` (2×), `fungd_front_gate_01/02` (1× each); columns `fungd_pole` (17×), `fungd_pole_back` (7×).
- **Props:** Millibelle's breakable sign `direction_sign_breakable_0003_bank` (2× in `Fungus3_02`, with shared sign post parts + `0004_stag`); dead Husk Guards `fung_cross_guard_corpse` / `_02` + `guard_table_01` / `02` + `guard_clubs` in `Fungus3_25b`; `royal_corpse_0000_5` in `Fungus3_30`; `shade_gate_0001_shadegate_front` (2× in `Fungus3_25`).
- **Rendering:** `greenpath_fog` (172×), `water_fog` (22×), `light_effect_v02` (60×), `greenpath_black_solid` (102×).

## How pieces stack in the real rooms
1. **Typical mossy-pearl shaft (`Fungus3_01.png`, `Fungus3_02.png`):**
   - **Far background (`z ≈ 25–104`):** Soft blurred pearl hills (`station_BG`, `fog_canyon_FG`) and giant glowing floating ovoid silhouettes (`fung_BG_03/04/v10`) floating in thick **lavender-indigo to soft rose-pink haze** (`greenpath_fog`).
   - **Mid-background (`z ≈ 1–16`):** Rounded pearl mounds (`fog_canyon_bush_mid`), background pearl clumps (`fungd_rock_06_0001_a`, `fungd_rock_07_*`), occasional ruined Queen's Gardens arches/fences (`Fungus3_02` bottom, `Fungus3_25b` middle), and tall branching bubble-stalks (`fog_canyon_plants_0000_6`).
   - **Play layer (`z ≈ -0.5..+0.5`):** Solid black rock silhouettes crusted with `fung_new_0133_Layer-236` moss clumps and `fungd_rock_05/06` pearl-rock clumps on sides, capped along walkable tops by `fung_floor1_0001/0002` + `simple_grass0000` + `fung_new_0126/0127/0128`, with floating `fung_plat_float_*` stepping stones and glowing peach-orange bubble eggs perched atop ledges.
   - **Foreground (`z ≈ -1..-12`):** Heavy black dripping moss curtains (`fung_FG_hanging_01`, `fungd_vine_01/02`, `fungd_roof_vine_01/02`) framing every underside and ceiling, plus large foreground bubble-stalks (`fog_canyon_plants_0012_1`).
2. **Pure pearl-bubble canyon (`Fungus3_28.png`):**
   - Completely replaces moss with dense packed **pale lavender-silver pearls on black rock**: `FC_set__0014_3` / `0013_ee` / `0012_1` on every floor and lip, `FC_set__0017` / `0016` on every vertical wall, `FC_set__0022..0024` pearl stalactites hanging from ceilings, `bubble_mid_set_0000..0003` carpeting the entire mid-background wall behind glowing orange explosive eggs and `empty` glossy sacs, and `fog_canyon_collapser1` bridging gaps.

## Colour and tone range
- **Atmosphere & ambient haze:** Iconic **dreamy cool periwinkle-indigo to luminous lilac-lavender** (`#2a2d5a`–`#5b5c99` mid-canyon haze, brightening to `#c59fd4`–`#f0c4d8` misty pink-violet pockets around jellyfish and central shafts).
- **Pearl & bubble rock:** Pitch-black rock cores (`#04050c`) studded with **cool pearl-grey, pale lavender, and soft blue-white** glossy bubbles (`#7a7fa6`–`#d5d4e8` specular highlights), warming to **glowing peach-orange / salmon-pink** (`#f7a87c`–`#ffe0b8`) on backlit jellyfish, explosive egg sacs, and `fog_canyon_plants_*` tips.
- **Moss & foliage trim:** Deep **blue-shifted forest teal / indigo-moss** (`#162a33`–`#2c4d4a`) dotted with tiny pale lilac/white flowers — noticeably cooler and purpler than wild Greenpath's emerald moss because of Fog Canyon's violet ambient tint.
- **Acid pools (`Fungus3_25b`, `Fungus3_03`, `Fungus3_24`):** Pale **mint-emerald** surface shimmer contrasting starkly against the violet mist above.

## What this kit LACKS
- **No built architecture of its own:** No native brick/stone walls, arches, pillars, windows, or roofs — every built ruin in Fog Canyon (`Fungus3_01..03`, `Fungus3_25b`) borrows **Queen's Station / Queen's Gardens** stone and iron (`queens-station.md`, `queens-gardens.md`).
- **No bare poles (breakable or decorative):** Crossroads poles (`pole_01..09`) have no wood/metal pole equivalent here — per `user-patterns.md` §2, replace poles with tall bubble stalks (`fog_canyon_plants_0008..0011` + `0004..0007_base*`, `0000_6`, `FC_set__0007_white_flower`) or Queen's Gardens plant stalks (`fungd_plant_01..09`).
- **No streetlamps or chandeliers:** Outside `Fungus3_47`'s two Archives jelly-lamps (`Fung_Temple_0021_16`), wild Fog Canyon is lit by jellyfish, glowing eggs, and Queen's Station lamps (bottom of `Fungus3_02`).
- **No carts, chains/counterweights, toll booths, benches, shrines/totems, or houses/buildings:** Must come from Queen's Station / Queen's Gardens (ordinary structures), Teacher's Archives (unique landmark), or be kept neutral/composed.
- **No metallic spike banks:** Only borrowed Greenpath/Queen's Gardens thorn briars (`fungd_spikes_*`) along room borders.
