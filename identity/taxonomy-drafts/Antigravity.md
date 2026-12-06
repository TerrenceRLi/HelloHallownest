# Taxonomy Draft — Antigravity (Blind, Phase 1 · S1.1)

Design goal: every category states **what the object actually is and what job it does in the scene**, nested cleanly so a mapper looking for a piece (a stone wall, a brick floor, a breakable pole, a hanging plant, a sacred temple facade, or a reveal mask) goes straight to one unambiguous branch instead of hunting across vague top-level buckets.

**Top-level branches (5):**
1. `Terrain` — natural cave ground, walls, ceilings, platforms, rocks, and distant landforms (plus constructed paving/eaves directly forming floor/ceiling surfaces)
2. `Architecture & Buildings` — built structures, structural supports, fences, doors/windows, and unique sacred/monumental buildings
3. `Flora & Organic Growth` — moss, bushes, plants, hanging drapes, roots, thorns, and organic eggs/pods
4. `Props & Furnishings` — discrete objects placed in scenes: poles, lights, signs, machinery, carts, furnishings, and interactive shrines
5. `Atmosphere, Light & Masks` — non-physical rendering/compositing assets: black fill/border blocks, secret reveal masks, fog/mist, and lights/glows

*(Cross-cutting notes for Phase 2/3: sprite names are never trusted over scene evidence — e.g., `Corpse_Candle_0007_a` is a cliff floor edge, `town_layered_0027_10` is atmospheric fog, `hot_spring_layers_0050_01-copy-21` is an elevator gantry strut, and `stagdoor_0003_Color-Balance-1-copy-15` is a pebble wall-edge cluster. Also proposed for a later D-thread: adding `fog/atmosphere` to the function vocabulary so mist/fog doesn't have to share `effect/particle` with bursts/sparks.)*

---

## 1. Terrain

Natural cave/ground surfaces, cliff/wall dressing, ceilings, rock formations, and constructed floor/ceiling trims that define playable room geometry.

### `Terrain > Floors & Ledges > Natural rock & cliff floors`
- **Definition:** Horizontal natural stone, cliff-lip, or rough cave-rock strips laid along the top edge of walkable solid terrain.
- **Inclusion rule:** Non-brick, organic/rocky horizontal edge dressing sitting flush on top of solid floor colliders (`solid=0` dressing, or rocky floor top).
- **Examples:** `floor_layered_0003_01` (`Cliffs_01`, `Cliffs_03`), `Corpse_Candle_0007_a` (`Cliffs_01`, `Cliffs_02`), `ancient_wall_pieces_0004_Color-Balance-1-copy-7 - Copy` (`Fungus1_03`).
- **Not to confuse with:** `Terrain > Floors & Ledges > Built stone & brick floors` (cut rectangular paving blocks/roads); `Terrain > Floors & Ledges > Floating platforms` (self-contained solid midair stepping platforms); `Terrain > Rocks & Boulders > Terrain rock & bubble clusters` (rounded lumpy boulder/egg clusters rather than flat walkable floor lips).

### `Terrain > Floors & Ledges > Built stone & brick floors`
- **Definition:** Cut rectangular paving stones, dressed highway slabs, and flat masonry floor tiles forming constructed road or interior walkable edges.
- **Inclusion rule:** Clearly hewn/squared artificial floor blocks or brick paving laid along horizontal walkable surfaces.
- **Examples:** `highway_01_layered_0004_Layer-5` (`Cliffs_03`, `Crossroads_01`, `Crossroads_10`, `Fungus1_10`), `highway_01_layered_0000_Layer-2` (Crossroads highway paving).
- **Not to confuse with:** `Terrain > Floors & Ledges > Natural rock & cliff floors` (irregular organic cave rock); `Architecture & Buildings > Structural Supports > Beams, struts & timber braces` (suspended structural beams/gantries rather than solid ground paving).

### `Terrain > Floors & Ledges > Floating platforms`
- **Definition:** Self-contained solid horizontal stepping platforms suspended in open space (`solid > 0`, `platform` tag).
- **Inclusion rule:** Complete standalone walkable island/ledge sprite carrying its own platform collider (or forming the primary body of a suspended platform).
- **Examples:** `plat_float_01` (`Cliffs_01`, `Cliffs_02`, `Crossroads_36`), `royal_plat_top` / `royal_garden_plat_01` (Queen's Gardens floating platforms).
- **Not to confuse with:** `Terrain > Floors & Ledges > Natural rock & cliff floors` (continuous non-solid trim strips hugging bulk terrain tiles); `Terrain > Ceilings & Overhangs > Built eaves & ceiling trims` (non-walkable undersides).

### `Terrain > Walls > Natural rock & pebble walls`
- **Definition:** Vertical cave-rock faces, stacked pebble strips, cliff boulders, and rocky edge clusters lining the sides of solid wall terrain.
- **Inclusion rule:** Unhewn/organic rock, stone, or pebble wall dressing placed vertically along solid terrain sides or cliff faces.
- **Examples:** `wall_07_0002_02` (`Cliffs_03`, `Crossroads_01`), `cliffs_layered_05_0001_a` (`Cliffs_01`, `Cliffs_02`), `tut_wall_r_0005_01` (`Cliffs_06`, `Crossroads_52`), `stagdoor_0003_Color-Balance-1-copy-15` (`Abyss_01`, `Abyss_05`).
- **Not to confuse with:** `Terrain > Walls > Built brick & masonry walls` (cut bricks or carved architectural wall panels); `Terrain > Rocks & Boulders > Terrain rock & bubble clusters` (rounded multi-sided boulder piles/bubble clusters rotated freely on floors, ceilings, and foregrounds).

### `Terrain > Walls > Built brick & masonry walls`
- **Definition:** Dressed brick walls, carved stone block panels, and constructed masonry wall faces lining built corridors and chambers.
- **Inclusion rule:** Artificial stonework/brickwork forming vertical wall faces (not free-standing columns or open archways).
- **Examples:** `fungd_wall_01` / `fungd_wall_02` (Queen's Gardens / Queen's Station carved stone walls, seen in `Fungus2_01`), `back_mid_wall_no_eyes_temple` (Stone Sanctuary carved wall).
- **Not to confuse with:** `Terrain > Walls > Natural rock & pebble walls` (natural uncarved rock); `Architecture & Buildings > Structural Supports > Pillars & columns` (narrow free-standing or engaged load-bearing vertical posts).

### `Terrain > Ceilings & Overhangs > Natural rock overhangs & stalactites`
- **Definition:** Jagged hanging cave-rock curtains, ceiling rock teeth, and downward-pointing stalactites framing solid room ceilings and upper foreground edges.
- **Inclusion rule:** Natural downward-hanging cave rock, rocky overhang drapes, or pointed stalactites attached to ceilings/upper ledges.
- **Examples:** `cd_FG_rock_20` (`Cliffs_03`, `Cliffs_06`), `roof_FG_rock_08_0001_05` (`Cliffs_06`, `Crossroads_01`), `stalactite_01` (`Cliffs_02`, `Crossroads_03`).
- **Not to confuse with:** `Terrain > Ceilings & Overhangs > Built eaves & ceiling trims` (constructed carved soffits/cornices); `Flora & Organic Growth > Plants & Stalks > Hanging plants, vines & drapes` (soft hanging foliage/moss/rags).

### `Terrain > Ceilings & Overhangs > Built eaves & ceiling trims`
- **Definition:** Constructed horizontal ceiling undersides, carved stone soffits, scalloped platform aprons, and eaves trimming the bottom of built floors or ceilings.
- **Inclusion rule:** Artificial/architectural horizontal edge trim hanging beneath a constructed ceiling, walkway, or arch soffit.
- **Examples:** `ruind_roof_02` (`Crossroads_05`, `Crossroads_07`), `Fung_Temple_0006_1` (`Fungus3_archive`, `Fungus3_archive_02`).
- **Not to confuse with:** `Terrain > Ceilings & Overhangs > Natural rock overhangs & stalactites` (irregular natural rock/stalactites); `Architecture & Buildings > Structural Supports > Arches & doorways` (spanning curved arches).

### `Terrain > Rocks & Boulders > Terrain rock & bubble clusters`
- **Definition:** Rounded boulder mounds, foreground stalagmite/rock pillars, mossy rubble piles, and Fog Canyon pearl-bubble rock clusters used as versatile terrain dressing or foreground framing.
- **Inclusion rule:** Distinct chunky natural rock/bubble formations (often rotated/flipped across floors, walls, or foreground edges) rather than flat floor lips or vertical wall faces.
- **Examples:** `Mines_Layered_0021_a` (`Cliffs_03`, `Crossroads_01`), `fungd_rock_05_0001_a` (`Fungus1_11`, `Fungus2_02`), `FC_set__0013_ee` (`Fungus3_28`), `fung_acid_BG_03_0000_a` (`Crossroads_35`, `Fungus1_01`).
- **Not to confuse with:** `Terrain > Distant Landforms > Background hills & cave massifs` (giant out-of-focus far-background mountains); `Flora & Organic Growth > Organic Pods & Eggs > Biome eggs, pods & bladders` (standalone individual egg sacs/bubbles).

### `Terrain > Distant Landforms > Background hills & cave massifs`
- **Definition:** Very large, blurred or low-contrast far-background rock hills, distant ridges, and deep cavern silhouettes creating spatial depth behind playable rooms.
- **Inclusion rule:** Large-scale (`~20+` units) far-background geological silhouettes placed deep behind the play layer (`background scenery far`).
- **Examples:** `station_BG` (`Fungus2_01`, `Fungus2_02`, `Fungus3_47`), `Blue_Lake_0000_blue_lake` (distant background massifs in `Crossroads_50`).
- **Not to confuse with:** `Flora & Organic Growth > Bushes & Moss > Background foliage silhouettes` (blurred leafy bush banks); `Atmosphere, Light & Masks > Fog & Mist > Atmospheric fog & water mist` (translucent mist clouds).

---

## 2. Architecture & Buildings

Constructed stonework, timber, metal framing, openings, and complete buildings — separated so common buildings, structural kit pieces, and unique sacred monuments never get mixed during equivalence mapping.

### `Architecture & Buildings > Structural Supports > Pillars & columns`
- **Definition:** Vertical carved-stone or metal load-bearing columns, wall pilasters, flared T-supports, and modular column capitals/bases.
- **Inclusion rule:** Architectural vertical support shafts or column end-moldings (capital/plinth) supporting arches, platforms, booths, or house facades.
- **Examples:** `left_pillar` (`Town`), `tollbooth_bottom_03` (`Crossroads_03`, `Fungus1_31`), `arch_bottom_01` (`Fungus3_04`, `Fungus3_34`).
- **Not to confuse with:** `Props & Furnishings > Poles & Posts > Decorative poles & posts` (slender freestanding posts/lamp standards carrying no architectural load); `Terrain > Walls > Built brick & masonry walls` (broad wall faces).

### `Architecture & Buildings > Structural Supports > Arches & doorways`
- **Definition:** Curved architectural arch lintels, colonnade arch spandrels, and framed passage portals spanning open space between pillars or walls.
- **Inclusion rule:** Constructed arched or portal framing element enclosing an opening (play-layer or background colonnade).
- **Examples:** `cd_archway_01` (`Abyss_01`, `Cliffs_03`, `Crossroads_10`, `Fungus1_10`), `single_arch` / `big_arch_full` (Queen's Station & Crossroads colonnades).
- **Not to confuse with:** `Architecture & Buildings > Architectural Openings > Recessed doorway & alcove backings` (opaque dark shadow backing behind an opening); `Architecture & Buildings > Buildings > Sacred & unique monumental structures` (one-off landmark temple portals like `boss_door`).

### `Architecture & Buildings > Structural Supports > Beams, struts & timber braces`
- **Definition:** Linear horizontal or diagonal structural members: elevator gantry rails, tent rafters, bridge struts, and wooden cross-braces/breakable plank supports.
- **Inclusion rule:** Straight structural beams, scaffolding bars, or timber braces spanning between supports or reinforcing breakable wooden walls/floors.
- **Examples:** `ancient_wall_pieces_0002_a` (`Abyss_08`, `Abyss_17`), `attic_0004_5` (`Grimm_Main_Tent`), `hot_spring_layers_0050_01-copy-21` (`Cliffs_03`, `Crossroads_07`).
- **Not to confuse with:** `Props & Furnishings > Machinery & Apparatus > Chains, cables & counterweights` (flexible hanging chains/cables/weights); `Terrain > Floors & Ledges > Built stone & brick floors` (solid ground paving).

### `Architecture & Buildings > Structural Supports > Fences, railings & grates`
- **Definition:** Openwork protective or decorative railings, wrought-iron balconies, botanical picket fences, and station grates.
- **Inclusion rule:** Repeated picket/bar/scrollwork barriers bounding ledges, gardens, balconies, or town paths (not solid walls).
- **Examples:** `fung_fence_02` (Greenpath botanical fence), `town_layered_0020_17` / `stag_depot_0015_a` (Crossroads wrought-iron railings).
- **Not to confuse with:** `Props & Furnishings > Poles & Posts > Breakable poles & posts` (single isolated vertical posts); `Architecture & Buildings > Architectural Openings > Windows & stained glass` (glazed window panes).

### `Architecture & Buildings > Buildings > Common dwellings & huts`
- **Definition:** Ordinary town houses, shops, personal craftsman huts, and small ruined shelters that represent everyday/individual dwellings rather than supreme sacred temples.
- **Inclusion rule:** Complete or partial exterior/interior building shells for regular residents, merchants, or minor ruins (Dirtmouth houses, Salubra's/Iselda's/Sly's shops, Sheo's hut, Shaman ruin huts).
- **Examples:** `Shaman_Hut_Ruin` (`Fungus3_44`), `nailmaster_fung_hut_01` (`Fungus1_15`), `charm_shop_0001_Color-Balance-1-copy-3` (`Crossroads_04`).
- **Not to confuse with:** `Architecture & Buildings > Buildings > Sacred & unique monumental structures` (singular grand monuments like Black Egg Temple or Teacher's Archives).

### `Architecture & Buildings > Buildings > Sacred & unique monumental structures`
- **Definition:** One-of-a-kind major sacred, sealed, or scholarly landmark structures whose narrative importance demands matching against the target style's equally unique landmark.
- **Inclusion rule:** Architectural shells, monumental doors, walls, and signature domes belonging exclusively to a style's premier unique monument (Black Egg Temple, Teacher's Archives, No Eyes / Stone Sanctuary, Lake of Unn shrine).
- **Examples:** `tmpl_left_0000_Layer-0` (`Room_temple`), `boss_door` (`Room_temple`), `main_tank roof_02` (`Fungus3_archive_02`).
- **Not to confuse with:** `Architecture & Buildings > Buildings > Common dwellings & huts` (ordinary homes/shops); `Architecture & Buildings > Structural Supports > Arches & doorways` (reusable general-purpose colonnade arches).

### `Architecture & Buildings > Architectural Openings > Windows & stained glass`
- **Definition:** Framed glazed or leaded architectural windows, greenhouse/conservatory glass arches, and backlit glass panes built into walls.
- **Inclusion rule:** Distinct framed window pane/arch element (distinct from raw additive light strips).
- **Examples:** `fung temple window arch small` (`Fungus3_archive_02`), `fungd_greenhouse_door_02` (Queen's Gardens conservatory glass in `Fungus3_44`).
- **Not to confuse with:** `Atmosphere, Light & Masks > Light & Glow > Radial lights, beams & window glows` (pure glowing light overlays with no window frame); `Architecture & Buildings > Architectural Openings > Recessed doorway & alcove backings` (unlit dark shadow cutouts).

### `Architecture & Buildings > Architectural Openings > Recessed doorway & alcove backings`
- **Definition:** Opaque dark doorway interiors, pointed arch shadow recesses, and dark niche backings placed behind framed portals or scaffolding to suggest unlit interior depth.
- **Inclusion rule:** Shaped dark interior backing silhouette positioned strictly inside a doorway, alcove, or structural recess.
- **Examples:** `mines_additions_02_0003_a` (`Abyss_01`, `Fungus3_archive_02`), `Ouiji_Cave_0014_ouiji_ext_door_int` (Dirtmouth doorway recess).
- **Not to confuse with:** `Atmosphere, Light & Masks > Masks & Silhouettes > Solid black fill & border tiles` (generic unshaped black rectangles); `Atmosphere, Light & Masks > Masks & Silhouettes > Secret-area & breakable-wall reveal masks` (interactive foreground reveal masks).

---

## 3. Flora & Organic Growth

Living or withered vegetation, moss, foliage backdrops, vines, thorns, and organic pods/eggs.

### `Flora & Organic Growth > Bushes & Moss > Moss clumps & ground bushes`
- **Definition:** Compact, crisp-outlined clumps of rounded moss, small leaf tufts, and shrubby bush clusters used to dress terrain surfaces, edges, and ledges.
- **Inclusion rule:** Play-layer or near foreground/background discrete moss clumps or low bushes (not giant blurred distant backdrops).
- **Examples:** `fung_new_0133_Layer-236` (`Crossroads_11_alt`, `Crossroads_35`, `Fungus1_13`), `fog_canyon_bush_mid` (Fog Canyon moss/bush cluster).
- **Not to confuse with:** `Flora & Organic Growth > Bushes & Moss > Background foliage silhouettes` (huge soft-focus far-background canopy banks); `Terrain > Rocks & Boulders > Terrain rock & bubble clusters` (predominantly stone/rock masses with only minor moss specks).

### `Flora & Organic Growth > Bushes & Moss > Background foliage silhouettes`
- **Definition:** Very large, soft-focused mid/far-background leafy bush banks and mossy canopy masses forming green depth layers behind rooms.
- **Inclusion rule:** Oversized (`~15+` units) blurred foliage/bush backdrop silhouettes placed deep in the background.
- **Examples:** `BG_bush_set` (`Crossroads_11_alt`, `Fungus1_01`, `Fungus1_26`), `royal_garden_BG_plants` (Queen's Gardens background foliage).
- **Not to confuse with:** `Flora & Organic Growth > Bushes & Moss > Moss clumps & ground bushes` (crisp play-layer/edge clumps); `Terrain > Distant Landforms > Background hills & cave massifs` (rocky/geological hills).

### `Flora & Organic Growth > Plants & Stalks > Standing plants & reeds`
- **Definition:** Upright individual stems, grass tufts, leafy stalks, flower vases/shoots, and Fog Canyon vertical reeds/jelly-plants rooted on floors or ledges.
- **Inclusion rule:** Distinct vertical/upward-growing herbaceous plants or tall canyon stalks (not low rounded moss clumps or spiky hazard thorns).
- **Examples:** `fog_canyon_plants_0012_1` (`Fungus3_25b`, `Fungus3_28`), `fog_canyon_plants_0009_4` / `fungd_plant_01` (tall vertical canyon/garden plants).
- **Not to confuse with:** `Flora & Organic Growth > Bushes & Moss > Moss clumps & ground bushes` (rounded mossy clumps); `Flora & Organic Growth > Plants & Stalks > Hanging plants, vines & drapes` (downward-hanging ceiling foliage).

### `Flora & Organic Growth > Plants & Stalks > Hanging plants, vines & drapes`
- **Definition:** Downward-hanging ceiling vines, moss streamers, organic algae curtains, and tattered trailing drapes suspended from rafters or cave ceilings.
- **Inclusion rule:** Soft organic vegetation or tattered moss/algae strips hanging downward from overhead ceilings, beams, or ledges.
- **Examples:** `archive_rag` (`Fungus3_archive`, `Fungus3_archive_02`), `BG_vines_0008_f` (hanging Greenpath vines in `Fungus1_31`).
- **Not to confuse with:** `Terrain > Ceilings & Overhangs > Natural rock overhangs & stalactites` (rigid rock/stalactites); `Props & Furnishings > Machinery & Apparatus > Chains, cables & counterweights` (metal chains/cords); `Flora & Organic Growth > Roots & Tendrils > Creeping vines & infection tendrils` (gnarled branching roots/infection tendrils).

### `Flora & Organic Growth > Roots & Tendrils > Lifeblood roots & glowing flora`
- **Definition:** Glowing blue Lifeblood roots, vines, grass, and buds marking Joni's Blessing / Lifeblood shrines across any region.
- **Inclusion rule:** Visually unmistakable luminous blue Lifeblood vegetation (`abyss_*_blue_*`, `blue_door_*`, `health_plant_*`) — kept separate because the user preserves Lifeblood identity across styles (`keep-same`).
- **Examples:** `abyss_0008_blue_root_08` (`Abyss_08`, `Cliffs_04`, `Cliffs_05`), `abyss_0002_blue_grass_02` / `blue_door_0004_blue_vine_06`.
- **Not to confuse with:** `Flora & Organic Growth > Roots & Tendrils > Creeping vines & infection tendrils` (non-Lifeblood gnarled vines/infection growth); `Flora & Organic Growth > Plants & Stalks > Standing plants & reeds` (normal regional plants).

### `Flora & Organic Growth > Roots & Tendrils > Creeping vines & infection tendrils`
- **Definition:** Twisted woody climbing tendrils, thick organic roots, and gnarled infection vines (including infection blockades that appear in Infected Crossroads).
- **Inclusion rule:** Winding, branching organic vine/root cords (foreground scenery or breakable infection-event tendrils) that are neither hanging moss drapes nor Lifeblood flora.
- **Examples:** `vine_03` (`Abyss_20`, `Crossroads_21`), `vine_01` / `vine_02` (Crossroads creeping/infected vines).
- **Not to confuse with:** `Flora & Organic Growth > Thorns & Hazards > Thorn briars & spiky foliage` (spiky briar hazards); `Flora & Organic Growth > Roots & Tendrils > Lifeblood roots & glowing flora` (blue Lifeblood shrines).

### `Flora & Organic Growth > Thorns & Hazards > Thorn briars & spiky foliage`
- **Definition:** Tangled dark brambles studded with sharp orange-pink or pale thorns framing hazard pits, thorny walls, and spiked vine pillars.
- **Inclusion rule:** Visibly barbed/thorny organic briar masses (whether decorative foreground dressing around spikes or hazard-zone flora).
- **Examples:** `fungd_spikes_09_FG` (`Fungus1_05`, `Fungus1_09`, `Fungus3_22`), `Nailmaster_FG_thorns` (thorn gauntlet framing `Fungus1_15`).
- **Not to confuse with:** `Flora & Organic Growth > Roots & Tendrils > Creeping vines & infection tendrils` (smooth/gnarled thornless tendrils); `Terrain > Ceilings & Overhangs > Natural rock overhangs & stalactites` (stone stalactites).

### `Flora & Organic Growth > Organic Pods & Eggs > Biome eggs, pods & bladders`
- **Definition:** Standalone organic egg sacs, empty or glowing translucent canyon bubbles, grub pods, and biological seedpods/cocoons.
- **Inclusion rule:** Individual organic pods, eggs, or hollow translucent bubble shells (distinct from bulk rock walls embedded with tiny pearl dots).
- **Examples:** `empty` (`Fungus3_28`), `grub_homes_0003_Color-Balance-1-copy-23` (`Crossroads_38`), `fung_pod_01` (Greenpath seedpods).
- **Not to confuse with:** `Terrain > Rocks & Boulders > Terrain rock & bubble clusters` (multi-bubble rock mounds); `Props & Furnishings > Vehicles & Containers > Breakable carts, crates & barrels` (constructed containers).

---

## 4. Props & Furnishings

Discrete constructed or placed objects inside scenes — split strictly by interactive/breakable role and functional identity so poles, lights, signs, machinery, carts, furnishings, and shrines map cleanly to their target-area functional equivalents.

### `Props & Furnishings > Poles & Posts > Breakable poles & posts`
- **Definition:** Standing decorative or road-marker posts, spear-poles, and stag/wayfinding posts that can be struck and shattered by the player (`Break Pole` FSM / `breakable` tag), together with their broken stumps.
- **Inclusion rule:** Slender vertical standing post with breakable interaction (or its matched broken base/top piece) — no lamp globe.
- **Examples:** `pole_10` (`Crossroads_01`, `Crossroads_02`), `pole_02` / `pole_02_base` (`Crossroads_10`, `Crossroads_43`).
- **Not to confuse with:** `Props & Furnishings > Poles & Posts > Decorative poles & posts` (non-breakable background/foreground posts); `Props & Furnishings > Lighting Fixtures > Road lamps, lanterns & braziers` (posts carrying a visible lamp globe or flame); `Props & Furnishings > Signs & Wayfinding > Directional signs & plaques` (posts carrying readable direction signs).

### `Props & Furnishings > Poles & Posts > Decorative poles & posts`
- **Definition:** Non-breakable freestanding ornamental posts, totem posts, gravestones/crosses, and blurred foreground post silhouettes.
- **Inclusion rule:** Vertical freestanding post, totem, or marker with no breakable collider/FSM and no active lamp globe.
- **Examples:** `FG_post_01` / `FG_post_02` (`Crossroads_04` foreground silhouettes), `wd_pole_01` (`Crossroads_06` skull totem post).
- **Not to confuse with:** `Props & Furnishings > Poles & Posts > Breakable poles & posts` (destructible poles); `Architecture & Buildings > Structural Supports > Pillars & columns` (load-bearing structural columns).

### `Props & Furnishings > Lighting Fixtures > Road lamps, lanterns & braziers`
- **Definition:** Standing street lamps, hanging lanterns, foreground lamp silhouettes, wall sconces, and burning fire braziers that serve as physical light-bearing objects.
- **Inclusion rule:** Physical lamp post, hanging lantern body, or brazier fixture (intact or broken), whether illuminated or silhouetted.
- **Examples:** `ruins_resting_extra_bits_0058_Layer-160` (`Crossroads_14`), `Grimm_lantern_0001_1` (`Cliffs_06`), `brazier_top` (`Crossroads_06`).
- **Not to confuse with:** `Atmosphere, Light & Masks > Light & Glow > Radial lights, beams & window glows` (the pure light halo emitted by a lamp); `Props & Furnishings > Poles & Posts > Breakable poles & posts` (unlit ornamental spear-poles).

### `Props & Furnishings > Signs & Wayfinding > Directional signs & plaques`
- **Definition:** Wayfinding signposts, arrow boards, and circular destination icon plaques (Stag, Bank, City, Tramway, Hot Spring, Bench) — intact or breakable.
- **Inclusion rule:** Readable iconic or directional signage guiding the player toward locations or services.
- **Examples:** `direction_sign_breakable_0003_bank` (`Fungus3_02`), `direction_sign_breakable_0004_stag` (`Fungus3_02`, `Crossroads_19`), `map_shop_closed_sign` (`Town`).
- **Not to confuse with:** `Props & Furnishings > Interactive Shrines & Relics > Soul totems, lore tablets & shrines` (carved lore tablets/monuments); `Props & Furnishings > Poles & Posts > Breakable poles & posts` (plain non-sign poles).

### `Props & Furnishings > Machinery & Apparatus > Chains, cables & counterweights`
- **Definition:** Vertical hanging chains, lift cables, counterweight rods, pulleys, and mechanical gears/cogs associated with elevators, mines, and tramways.
- **Inclusion rule:** Mechanical rigging, hanging links/cables, counterweights, or gears forming lift/machinery mechanisms.
- **Examples:** `weight_01` (`Cliffs_03`, `Crossroads_07`), `elev_chain` (`Cliffs_03`, `Crossroads_49`), `central_elev_cog` (`Cliffs_03`).
- **Not to confuse with:** `Architecture & Buildings > Structural Supports > Beams, struts & timber braces` (rigid structural struts/rails); `Flora & Organic Growth > Plants & Stalks > Hanging plants, vines & drapes` (organic hanging vines).

### `Props & Furnishings > Machinery & Apparatus > Scientific tanks & archive vats`
- **Definition:** Illuminated glass specimen cylinders, vertical liquid tubes, and scholarly research apparatus unique to Teacher's Archives (and comparable lab/mechanical vats).
- **Inclusion rule:** Glass containment tubes, specimen tanks, or archive lab machinery (excluding the monumental central dome roof `main_tank roof_02`).
- **Examples:** `Pre-comp 8_007` (`Fungus3_archive`, `Fungus3_archive_02`), `fung_temple_extra_0001_lore_machine1` (Teacher's Archives apparatus).
- **Not to confuse with:** `Architecture & Buildings > Buildings > Sacred & unique monumental structures` (architectural building roofs/walls); `Architecture & Buildings > Architectural Openings > Windows & stained glass` (wall windows).

### `Props & Furnishings > Vehicles & Containers > Breakable carts, crates & barrels`
- **Definition:** Wheeled mine/cargo carts, storage barrels, wooden crates, and destructible vessels placed on play-layer floors (`breakable` tag) plus their broken debris pieces.
- **Inclusion rule:** Movable-looking cargo vehicles or storage containers (intact or shattered).
- **Examples:** `brk_cart_03` (`Crossroads_01`, `Crossroads_05`, `Fungus1_03`), `fung_break_barrel_01` (`Fungus1_30`).
- **Not to confuse with:** `Props & Furnishings > Furniture & Workshop Clutter > Tables, benches & hanging pots` (non-breakable furnishings and hanging pots); `Terrain > Rocks & Boulders > Terrain rock & bubble clusters` (natural boulders).

### `Props & Furnishings > Furniture & Workshop Clutter > Tables, benches & hanging pots`
- **Definition:** Interior and exterior lived-in furnishings and decor: tables, rest benches, hanging planter pots, workshop tools, stacked canvases/scrolls, and decorative clutter.
- **Inclusion rule:** Furnishing, planter, or domestic/workshop prop characterizing an inhabited space or garden corridor (not a breakable crate/cart or soul shrine).
- **Examples:** `guard_table_01` (`Fungus3_25b`), `hang_pot_1` (`Fungus1_24`, `Fungus3_05`), `painting_junk` (`Room_nailmaster_02`), `town_bench` (`Fungus1_01b`, `Town`).
- **Not to confuse with:** `Props & Furnishings > Vehicles & Containers > Breakable carts, crates & barrels` (destructible cargo containers); `Props & Furnishings > Lighting Fixtures > Road lamps, lanterns & braziers` (hanging lanterns whose primary role is lighting).

### `Props & Furnishings > Interactive Shrines & Relics > Soul totems, lore tablets & shrines`
- **Definition:** Interactive monuments, carved Soul Totems, mask/vessel plinths, and inspectable lore tablets/relics that grant Soul, lore, or upgrades.
- **Inclusion rule:** Carved shrine, totem, plinth, or lore stone carrying gameplay interaction (`soul_totem`, `Inspect Region`, shrine relic) or commemorative shrine identity.
- **Examples:** `soul_totem_06_a` (`Cliffs_02`, `Crossroads_45`), `vessel_plinth_0000_3` / `mask_shard_plinth_0000_2` (`Fungus2_01`), `no_eyes_plinth` (`Fungus1_36`).
- **Not to confuse with:** `Props & Furnishings > Signs & Wayfinding > Directional signs & plaques` (practical travel/shop signs); `Props & Furnishings > Poles & Posts > Decorative poles & posts` (non-interactive scenery posts).

---

## 5. Atmosphere, Light & Masks

Non-physical shading, lighting, mist, and blackout/reveal masks. Separating these cleanly is critical because locked mappings heavily reuse masks as shaping tools (`Tut_msk_06`, `msk_generic_soft`) and preserve lights/fog independently of biome stone.

### `Atmosphere, Light & Masks > Masks & Silhouettes > Solid black fill & border tiles`
- **Definition:** Pure-black solid rectangular or square filler blocks used to fill interior solid rock mass, black out arched recesses, or border the outside of room cameras (`level_tile`).
- **Inclusion rule:** Flat unshaded pure-black utility rectangles/squares with no secret-reveal unmasking FSM.
- **Examples:** `black_solid` (`Abyss_01`, `Crossroads_10`, `Fungus2_01`), `greenpath_black_solid` (`Crossroads_11_alt`, `Fungus1_01`), `level_tile` (`Abyss_01`, `Abyss_02`, 333 rooms).
- **Not to confuse with:** `Atmosphere, Light & Masks > Masks & Silhouettes > Secret-area & breakable-wall reveal masks` (foreground shapes that fade away when a secret area is discovered or wall is broken); `Architecture & Buildings > Architectural Openings > Recessed doorway & alcove backings` (architecturally shaped doorway/alcove interiors).

### `Atmosphere, Light & Masks > Masks & Silhouettes > Secret-area & breakable-wall reveal masks`
- **Definition:** Shaped or feathered foreground black occluders attached to `unmasker` / `remasker_inverse` / `Breakable Wall` / `Secret Mask` components that hide secret passages until entered or broken.
- **Inclusion rule:** Foreground black mask carrying `secret-mask`, `Remasker`, `Breakable Wall`, or `unmasker` behavior.
- **Examples:** `msk_generic` (`Abyss_01`, `Abyss_03_c`, `Crossroads_36`), `pipe_mask_02` (`Abyss_09`, `Crossroads_36`, `Fungus1_07`).
- **Not to confuse with:** `Atmosphere, Light & Masks > Masks & Silhouettes > Solid black fill & border tiles` (permanent background/border fills); `Atmosphere, Light & Masks > Fog & Mist > Atmospheric fog & water mist` (semi-transparent atmospheric haze).

### `Atmosphere, Light & Masks > Fog & Mist > Atmospheric fog & water mist`
- **Definition:** Soft semi-transparent cloud wisps, subterranean room haze, and low glowing steam/mist bands floating over water or acid surfaces.
- **Inclusion rule:** Translucent gradient mist/fog/steam sheets adding atmospheric depth or liquid-surface vapor (no solid silhouette).
- **Examples:** `town_layered_0027_10` (`Abyss_01`, `Abyss_02`, `Crossroads_10`), `water_fog` (`Crossroads_03`, `Crossroads_11_alt`, `Fungus1_Slug`).
- **Not to confuse with:** `Atmosphere, Light & Masks > Light & Glow > Radial lights, beams & window glows` (additive/bright light emissions & highlights); `Terrain > Distant Landforms > Background hills & cave massifs` (opaque blurred rock hills).

### `Atmosphere, Light & Masks > Light & Glow > Radial lights, beams & window glows`
- **Definition:** Soft radial light halos, volumetric light shafts, backlit window glow strips, and shimmering water/waterfall light highlights.
- **Inclusion rule:** Pure light/emission/highlight graphics (no solid physical fixture body).
- **Examples:** `white_light` (`Abyss_01`, `Abyss_17`, `Fungus1_13`), `window_glows` (`Fungus3_47`), `highlight_023` (`Fungus3_39`).
- **Not to confuse with:** `Props & Furnishings > Lighting Fixtures > Road lamps, lanterns & braziers` (physical lamp bodies); `Atmosphere, Light & Masks > Fog & Mist > Atmospheric fog & water mist` (drifting haze/fog clouds).
