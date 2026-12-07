# Taxonomy (v1 agreed)

Merged by Cursor on 2026-12-06 08:43 Phoenix from the four S1.1 drafts (`taxonomy-drafts/Claude.md`, `Codex.md`, `Antigravity.md`, `Cursor.md`). **v1 agreed 2026-12-06 09:45**: D-005 to D-013 closed with all four votes; the amendments are applied below (Claude closed them as coordinator while Cursor, the merger, was idle). Changes from here on go through a D-thread.

A leaf says what the object is. Where the user scans by the job, the job is in the leaf name (breakable poles, built floors). The catalog function column still records the job. Depth is that column too: a far bush and a near bush are both bushes (D-005).

## Terrain

Natural ground, the rock and shell around it, and the built strips that are the floor or the ceiling themselves.

### Terrain > Floors > Natural floor strips
Definition: thin rocky or cliff strips laid along the top of solid ground, the line you walk.
Inclusion: a horizontal natural lip on the ground line. `solid=0` does not exclude it when the tilemap is the collider.
Examples: `floor_layered_0003_01`, `Corpse_Candle_0007_a` (a cliff lip; the set name is not a candle).
Not to confuse with: built paving, floating platforms, a fog sheet laid over the floor.

### Terrain > Floors > Built floors
Definition: cut paving and highway blocks that form a constructed walk.
Inclusion: hewn rectangular floor pieces, not a natural lip and not a beam spanning a gap.
Examples: `highway_01_layered_0004_Layer-5`, `highway_01_layered_0001_Layer-4`.
Not to confuse with: natural floor strips, and with beams and rails (D-008).

### Terrain > Floors > Floating platforms
Definition: a small solid deck hanging in open space, with its own top to stand on.
Inclusion: the platform body. A separate lip that only dresses that top stays with the platform's set.
Examples: `plat_float_01`, `fung_plat_float_09`.
Not to confuse with: floor strips that hug a large collider, and with built eaves that you do not stand on.

### Terrain > Floors > Breakable and collapsing floors
Definition: the floor panel of a breakable or collapsing floor, and its broken pieces (D-016).
Inclusion: panels under Break Floor, Quake Floor, or Collapser parents. Edge stones and shadow masks keep their own leaves.
Examples: `crumble_floor`, `crumble_floor_fungus`, `ancient_wall_pieces_0000_a`.
Not to confuse with: floating platforms, and natural floor strips.

### Terrain > Spike banks
Definition: the art of a fixed spike hazard (D-019).
Inclusion: spike strips on an `Enemy_spike`-style hazard. Function `hazard`.
Examples: `spikes_still`.
Not to confuse with: stalactites (cave roofs) and thorns (plants).

### Terrain > Walls > Rock and shell walls
Definition: unhewn rock, shell, or pebble pieces that face the side of solid ground or a cliff.
Inclusion: vertical natural wall dressing, including the tutorial shell chunks and the cliff pebbles.
Examples: `wall_07_0002_02`, `tut_wall_r_0005_01`, `cliffs_layered_05_0001_a`, `stagdoor_0003_Color-Balance-1-copy-15`.
Not to confuse with: a carved column, a built brick wall, and foreground rock that only frames the view.

### Terrain > Walls > Breakable built walls
Definition: a built (dressed or carved stone) wall the player breaks to open a passage (the user, 2026-12-06; D-031).
Inclusion: the intact barricade; its broken pieces share the leaf. Function `breakable (intact)` / `(broken piece)`.
Examples: `FK_break__0000_wall_default`, `cr10_break_wall`. Not to confuse with: built walls that never break.

### Terrain > Walls > Breakable rock walls
Definition: a natural rock, shell or overgrown wall the player breaks (the user, 2026-12-06; D-031).
Inclusion: the intact plug and its broken pieces. Examples: `break0000`, `clif_break_02`, `grass_break_wall`.
Not to confuse with: rock and shell walls that never break, and breakable floors.

### Terrain > Walls > Built walls
Definition: dressed brick or carved stone used as a wall face.
Inclusion: artificial wall panels. A free-standing column is a support, not a wall.
Examples: `fungd_wall_01`, `fungd_wall_02`.
Not to confuse with: rock and shell walls, pillars, and the shell of one landmark.

### Terrain > Ceilings > Cave roofs and stalactites
Definition: rock that hangs from a cave roof or frames an opening from above.
Inclusion: stalactites, pointed roof rocks, and the foreground rock teeth around a cave mouth.
Examples: `stalactite_01`, `roof_FG_rock_08_0001_05`, `cd_FG_rock_20`.
Not to confuse with: a built eave, a thorn, and a chain.

### Terrain > Ceilings > Built ceilings
Definition: the inside ceiling of a built space: vaults, roof domes seen from inside, beams and canopies over a room
(the user, 2026-12-06; D-035).
Examples: `nailmaster_hut_01_0007_roof_01`, `Fung_Temple2_0002_1`.
Not to confuse with: built eaves (exterior overhangs and corbels), cave roofs, interior back walls.

### Terrain > Ceilings > Built eaves
Definition: a constructed lip under a floor, roof, or platform.
Inclusion: short architectural caps and soffits, not natural stalactites.
Examples: `ruind_roof_02`.
Not to confuse with: cave roofs, and with the roof of one landmark (that landmark's leaf).

### Terrain > Rock > Loose rock
Definition: rounded boulder masses and scrap rock that are not a flat lip and not a wall face.
Inclusion: background boulder layers and loose chunks used as rubble.
Examples: `Mines_Layered_0021_a`, `fung_acid_BG_03_0000_a` (foreground framing, D-011).
Not to confuse with: pearl-and-bubble rock, a distant hill painting, and plank braces (D-008).

### Terrain > Rock > Pearl and bubble rock
Definition: Fog Canyon's own rock, dark stone with pale bubbles worked into it.
Inclusion: that area's rock set, on the floor, the side, or the underside. A single loose bubble with no rock is a pod (D-007).
Examples: `FC_set__0013_ee`, `fungd_rock_05_0001_a`.
Not to confuse with: a jelly plant (stalks with bubbles on them), an archive tank, and a lone egg.

### Terrain > Rock > Shell and egg clusters
Definition: Crossroads' clustered shell and egg rock, as distinct from ordinary loose rock.
Inclusion: the egg and shell piles that read as that area's ground, not one grub jar used as a nest prop.
Examples: `FG_eggs` pieces, the shell piles around the Crossroads floors.
Not to confuse with: pearl and bubble rock, and with the Black Egg Temple's built shell.

### Terrain > Liquids > Acid
Definition: the drawn body of an acid pool.
Inclusion: the pool graphic. The damaging surface may be a separate collider. See D-011.
Examples: `acid_top_version_03_002` (the drawn acid edge of `Crossroads_11_alt`), the acid waterfall frames.
Not to confuse with: a fog sheet, a rock cluster (`fung_acid_BG_03_0000_a` is the dark rock-and-root mass standing in front of a pool: Loose rock, D-011), and a waterfall carved as cave rock.

### Terrain > Liquids > Water
Definition: a drawn body or surface of water that does no damage: pools, lakes, streams (D-023).
Inclusion: the water graphic; waterfalls carved as rock stay rock.
Examples: `hot_spring_layers_0030_Layer-9` (hot-spring pool surface), the Blue Lake surface.
Not to confuse with: acid (hurts), fog over water (Rendering > Fog and mist).

### Terrain > Frames > Interior foreground frames
Definition: the dark enclosure drawn at or in front of the play layer that frames an interior room: its arched walls,
ceiling and floor edge cut out around the space (the user, 2026-12-06; D-034). The counterpart of an interior back
wall, which closes the room from behind.
Examples: `Mighty_Zote_0016_6` (Bretta's basement frame).
Not to confuse with: interior back walls, entrances, and black silhouette fills.

### Terrain > Backdrops > Interior back walls
Definition: the built wall that closes an enclosed space right behind the play area: a hall, shaft, shop, cell or
room interior (the user, 2026-12-06; D-032). Near background (about z 1-5), little parallax.
Examples: `cd_room_BG_01`, `cd_room_BG_02`, `cd_BG_well_shaft`, `well_extension_0001_1`.
Not to confuse with: distant land (far geology seen through the room), and entrance backgrounds.

### Terrain > Backdrops > Cave back walls
Definition: the natural rock layer that closes a cave behind the play area, nearer than distant land (the user,
2026-12-06; D-032). Examples: `fung_acid_bg_01`.
Not to confuse with: distant land, and loose rock in front of it.

### Terrain > Distant land
Definition: a large far rock hill or cave mass, the geology behind the room.
Inclusion: a geological silhouette with no separate object in it. A painted building interior is a landmark backdrop, not this.
Examples: `station_BG` (a blurred pearl-crusted rock hill, mostly in wild Fog Canyon; D-006), the far shore masses in `Crossroads_50`.
Not to confuse with: fog, a background bush, and a painted building interior (a landmark).

## Architecture

Built supports, openings, machines, and the shells of particular buildings.

### Architecture > Supports > Pillars and columns
Definition: a vertical built support, including its capital and base when they belong to the column.
Inclusion: fluted posts and column moldings that hold up a building or an arch.
Examples: `left_pillar`.
Not to confuse with: a breakable pole, a pebble wall strip, and a toll-booth stand (a machine).

### Architecture > Supports > Arches
Definition: a curved frame over an opening, and the courses that finish that arch.
Inclusion: the crown and the stacked underside bars of an arch, and arched portal frames. The glow inside the opening is a light, not the arch.
Examples: `cd_archway_01`, `arch_bottom_01`, `ruins_resting_extra_bits_0058_Layer-160` (timber and iron mine-portal frame in `Crossroads_14`, D-012).
Not to confuse with: a pillar, a landmark door that exists only for one building, and a dark backing behind the arch.

### Architecture > Supports > Beams, rails and planks
Definition: a long straight member: a rafter, a gantry rail, or a plank brace.
Inclusion: beams and rails that span or brace. See D-008 for the hot-spring rail and the plank pieces.
Examples: `attic_0004_5`, `hot_spring_layers_0050_01-copy-21`, `ancient_wall_pieces_0002_a`.
Not to confuse with: built floor paving, a hanging chain, and loose rubble.

### Architecture > Supports > Fences and railings
Definition: an openwork barrier of bars or pickets, not a solid wall.
Inclusion: fences, balcony rails, and grates.
Examples: `fung_fence_02`, the Crossroads iron rails on the stag depot.
Not to confuse with: a single pole, and a window.

### Architecture > Buildings > Building exteriors
Definition: the outside of a whole building: houses, huts, shops, temples, stations (renamed from Houses by the user,
2026-12-06, D-035; was D-024). A landmark's own building shell belongs here too; its `area` keeps the landmark (D-033).
Inclusion: whole building shells, domes and facades in the background or play layer.
Examples: `vil_BG_01..07` (the abandoned village huts in `Crossroads_04`).
Not to confuse with: Dirtmouth's own houses (Landmarks > Dirtmouth), and built walls.

### Architecture > Buildings > Conservatories and pavilions
Definition: a whole greenhouse, arcade or garden pavilion shell that is not one particular landmark (D-027).
Inclusion: substantial whole-building silhouettes, open or glazed. Single posts, arches, roof panels and glazing keep
their part leaves (record the shared set on each).
Examples: `royal_garden_BG_structure_0000_Layer-4` (open arcade), `royal_garden_BG_structure_0000_Layer-4_cage`
(glazed), `royal_garden_BG_structure_0001_Group-1` (roofed entry pavilion); `Fungus1_23`, `Deepnest_43`.
Not to confuse with: Houses (dwellings), and the White Lady's cocoon (a landmark).

### Architecture > Landmarks
Pieces that exist as one particular building. A generic pillar reused inside that building stays under Pillars. The `area` column still records the place. One leaf per landmark, because equivalence matches a unique building to a unique building (D-006).
**The user, 2026-12-06 (D-033):** a landmark leaf holds the building itself: its shell, dome, facade, the silhouette
that makes it that place. An ordinary job inside it (a back wall, floor, lamp, window, doorway backing) goes in the job's
leaf, e.g. `Mapper_home_0003_a_02` -> Interior back walls. The `area` column keeps the landmark, and equivalence groups
split by area, so the piece still gets that landmark's own mapping.

### Architecture > Landmarks > Black Egg Temple
Definition: the sacred sealed shell: the horned dome, the pale door, the inner ribs.
Inclusion: pieces that are that temple, not the ordinary cave around it.
Examples: `boss_door`, `tmpl_left_0000_Layer-0`.
Not to confuse with: shell and egg clusters, and a stag station.

### Architecture > Landmarks > Teacher's Archives
Definition: the scholarly building's own shell: tank roofs, iron gallery, the archive window arch.
Inclusion: the building. A glass tube that is a machine, and hanging moss, are not the shell.
Examples: `main_tank roof_02`, `fung temple window arch small`, `Fung_Temple_0006_1`.
Not to confuse with: Queen's Station stone, wild bubble rock, and Rendering > Glows (`window_glows` is the light, not the frame).

### Architecture > Landmarks > Dirtmouth
Definition: the surface town's houses and their columns when the column is part of a house.
Inclusion: Dirtmouth building parts.
Examples: `left_pillar` is the town column; house fronts join this leaf as they are catalogued.
Not to confuse with: a cave pillar of the same shape used underground (that one stays a pillar, area shared).

### Architecture > Landmarks > Grimm tent
Definition: the traveling tent: cloth, rafters, lanterns that belong to the tent.
Inclusion: pieces used to build that tent.
Examples: `attic_0004_5` is the beam; the curtains in `Grimm_Main_Tent` are the cloth.
Not to confuse with: Crossroads stone, and a lamp that is only a light prop.

### Architecture > Landmarks > Grubfather's home
Definition: the nest cells and mound layers around the Grubfather in `Crossroads_38` (D-020).
Inclusion: the burrow shells. Braces, lamps, and poles there stay in their own leaves.
Examples: `grub_homes_0018_Color-Balance-1-copy-37`, `grub_homes_0019_Color-Balance-1-copy-39`.
Not to confuse with: shell and egg clusters, and lift wheels (`grub_homes_0000/0001` are a lift drive, D-015).

### Architecture > Landmarks > White Lady's cocoon
Definition: the woven root enclosure around the White Lady, outside in `Fungus3_48` and inside `Room_Queen` (D-026).
Inclusion: the exterior shell `queen_0009_a` and recess `queen_0008_a`, the chamber shells `queen_0013_a` /
`queen_0014_a`, the ribbed shaft and entrance `queen_0015_a` / `queen_entrance_bit`, the floor rim and rear recess.
Freestanding pale floor roots go under Vines and roots (set: the cocoon kit).
Not to confuse with: the bound body and crown (Creatures), and the hanging weighted strands (Chains and counterweights).

### Architecture > Landmarks > Ancestral Mound
Definition: the horned gate of the shaman temple in `Crossroads_06` and its layers (D-022).
Inclusion: the giant curved horns and the arched gate. Braziers, skull poles and floors keep their own leaves.
Examples: `outside_arena_0000_Layer-5`, `outside_arena_0006_Layer-4`.
Not to confuse with: generic arches, and Black Egg Temple horns.

### Architecture > Landmarks > Overgrown Mound
Definition: the shell hut on the green mound.
Inclusion: the hut. Garden arches placed in the same room stay arches. Hanging plants stay plants.
Examples: `Shaman_Hut_Ruin`, `Shaman_Hut_Ruin_Inside`.
Not to confuse with: Queen's Gardens as a whole, and wild Fog Canyon bubble rock.

### Architecture > Landmarks > Stag stations
Definition: the station hall as a place: the big interior backdrop and the parts that are only the station.
Inclusion: the hall itself: facade, tunnel and hall pieces. A pebble segment from the door set, reused as ordinary wall trim, stays a rock wall.
Examples: `station_BG_tunnel`, `station_FG_tunnel_02`, `stag_station_front` (`station_BG` is distant land, D-006).
Not to confuse with: distant geology, and `stagdoor` pieces used as pebble trim.

### Architecture > Landmarks > No Eyes temple
Definition: the Stone Sanctuary's own carved temple shell and its plinth.
Inclusion: pieces that are that temple.
Examples: `No_eyes_temple` pieces, `no_eyes_plinth`.
Not to confuse with: ordinary Greenpath moss caves, and the toll-bench houses.

### Architecture > Landmarks > Unn's shelter
Definition: the small root shrine at the lake, not the lake water.
Inclusion: the shrine shell.
Examples: the shrine carving in `Room_Slug_Shrine`.
Not to confuse with: the acid shore (Terrain > Liquids) and Sheo's hut.

### Architecture > Landmarks > Nailmaster huts
Definition: the nailmasters' huts (Mato, Sheo, Oro share one kit; D-025), a person's house, not a temple.
Inclusion: the hut shell. The scrolls and cloth inside are furnishings.
Examples: `nailmaster_fung_hut` pieces. `painting_junk` is furnishings, not the hut.
Not to confuse with: No Eyes, and with workshop clutter.

### Architecture > Openings > Entrances
Definition: the frame around a room-edge transition, where the player walks or drops out of the room into the next
one (the user, 2026-12-06; D-030). Not a door: no door opens, it's the mouth of the passage at the map's border.
Inclusion: the rock, shell or built pieces that shape that mouth at or in front of the play layer.
Examples: `hot_spring_layers_0004_01-copy-84` (the tall shell-rock column flanking the tunnel to the Grubfather).
Not to confuse with: doors and gates (interactive), doorway backings, and ordinary wall dressing away from exits.

### Architecture > Openings > Entrance backgrounds
Definition: the layer behind an entrance that gives the passage depth: the tunnel wall or recess seen through the
mouth (the user, 2026-12-06; D-030).
Inclusion: pieces layered directly behind an entrance, behind the play layer.
Examples: `hot_spring_layers_0006_01-copy-86` (the pleated strip behind the Grubfather tunnel entrance).
Not to confuse with: doorway backings (behind a door or alcove), and distant land.

### Architecture > Openings > Windows
Definition: a framed window, including glass arches. The light in the glass is a glow.
Inclusion: the frame or the pane as an object.
Examples: `fung temple window arch small`.
Not to confuse with: `window_glows`, and a dark doorway backing.

### Architecture > Openings > Building doors
Definition: the door of a building: the door leaf, its frame or surround as part of a house, shop, hut, temple or
station (the user, 2026-12-06; D-036). Link it to its building in the category editor.
Examples: `bretta_door_ext`, `door`, `Ouiji_Cave_0012_ouiji_ext_door`.
Not to confuse with: doorway backings (the dark recess behind), entrances (room-edge exits), building exteriors.

### Architecture > Openings > Doorway backings
Definition: a shaped dark interior set behind a door or alcove so the opening reads as deep.
Inclusion: a backing cut to the opening, not a plain black rectangle and not a secret mask.
Examples: `mines_additions_02_0003_a`.
Not to confuse with: solid fills, and secret masks.

### Architecture > Machines > Glass tanks
Definition: a specimen tube or vat that is equipment, not the building's roof.
Inclusion: the vessel. The archive's great tank roof stays on the Archives leaf.
Examples: `Pre-comp 8_007`.
Not to confuse with: the Archives shell, and a window.

### Architecture > Machines > Toll booths
Definition: the toll booth's stand and housing.
Inclusion: the booth frame. A sign stuck to a post is a sign.
Examples: `tollbooth_bottom_03`.
Not to confuse with: a pillar, and a direction sign.

### Architecture > Machines > Chains and counterweights
Definition: lift and hoist rigging: wheels, cogs, rims, chains, cables, and the weights on them (widened by D-015).
Inclusion: the rigging, including hanging chains that are not a lift. A rigid rail is a beam. A vine is a plant.
Examples: `weight_01`, `grub_homes_0000_Color-Balance-1-copy` (open wheel), `mine_entrance_0015_18` (ribbed wheel), `Main_tent_chain_02`.
Not to confuse with: beams, and hanging plants.

## Props

Discrete objects placed in a room.

### Props > Poles > Breakable poles
Definition: a slender standing pole the player can break, and the broken pieces of that same pole.
Inclusion: the intact pole and its base or stump. A mapping that later swaps it for a plant does not change what it is.
Examples: `pole_10`, `pole_02` with `pole_02_base`.
Not to confuse with: decorative poles, lamp posts, and columns.

### Props > Poles > Decorative poles
Definition: a standing post that is not breakable and does not carry a lamp or a sign.
Inclusion: ornament posts and totem poles with no break state.
Examples: `FG_post_01`, the skull posts in `Crossroads_06`.
Not to confuse with: breakable poles, and columns.

### Props > Signs
Definition: a wayfinding sign face.
Inclusion: the sign picture. Call it breakable in the function column only when the placed object is breakable.
Examples: `direction_sign_breakable_0003_bank`, `direction_sign_breakable_0004_stag`.
Not to confuse with: a bare pole, a lore tablet, and UI.

### Props > Lamps
Definition: the physical lamp, lantern, or brazier. The halo it casts is a glow.
Inclusion: the housing or the flame object.
Examples: `cd_tollbooth_lamp` (`Crossroads_03`), `mine_globe_02` (`Crossroads_14`), `Grimm_lantern_0001_1`, `brazier_top` / braziers in `Crossroads_06`.
Not to confuse with: glows, and unlit decorative poles.

### Props > Carts > Breakable carts
Definition: a wheeled cart you can break, and the pieces of that cart.
Inclusion: the intact cart and its broken set.
Examples: `brk_cart_03`, `brk_cart_01`.
Not to confuse with: a heap of shells, and a crate that is only furniture.

### Props > Furnishings
Definition: tables, benches, hanging pots, and the clutter of a lived-in room.
Inclusion: the furniture or the pile. Not a breakable cart and not a shrine.
Examples: `guard_table_01`, `hang_pot_1`, `painting_junk`.
Not to confuse with: a terrain ledge, and lamps.

### Props > Shrines and totems
Definition: a monument you use: soul totems, lore tablets, plinths that grant something.
Inclusion: the interactive shrine. A statue that is only scenery can share this leaf when it is the same kind of carving; say so in notes.
Examples: `soul_totem_06_a`.
Not to confuse with: signs, and decorative poles.

### Props > Remains
Definition: a discrete corpse, husk, skull, or loose giant bone (D-017).
Inclusion: a recognizable body or bone at any depth. Bone built into a wall or rock mass is terrain (material bone).
Examples: `cd_dead_guardians_01_*` (`Crossroads_09`), `BG_bug_corpse_03` (`Cliffs_01`), `corpse_set_01_*`, `gome_fossil_layered_*`.
Not to confuse with: `cd_bone_wall_*` (Shell and egg clusters), living creatures, and shrines.

### Props > Collectible rewards
Definition: a world object the player collects (D-021).
Inclusion: mask shards, vessel fragments, and other pickups. Function `interactive`. The stand stays furnishing.
Examples: `Heart_Piece_01`, `Heart_piece_02`.
Not to confuse with: UI icons (Rendering > UI), and furnishings.

### Props > Creatures
Definition: a part of an enemy, an NPC, or a boss.
Inclusion: creature art. Scenery bones used as rocks stay terrain or remains, noted on the sprite.
Examples: none in the calibration batch. The leaf is here so later batches have a home.
Not to confuse with: statues, and shell clusters.

## Plants

### Plants > Bushes
Definition: a mass of leaves or moss, near or far. Distance goes in the function column.
Inclusion: the foliage clump.
Examples: `fung_new_0133_Layer-236`, `BG_bush_set`.
Not to confuse with: a thorn branch, a single vine, and a rock with a little moss on it.

### Plants > Hanging growth
Definition: moss, vines, or ragged growth hanging down from a ceiling or a beam.
Inclusion: the hanging plant. A pot on a cord is furniture. See D-012.
Examples: `archive_rag`.
Not to confuse with: stalactites, chains, and the Archives building.

### Plants > Vines and roots
Definition: a creeping or climbing vine or root that is not Lifeblood and not a thorn.
Inclusion: the vine, including a breakable one. Breakable stays in the function column and in the set (intact and cut).
Examples: `vine_03`.
Not to confuse with: Lifeblood, thorns, and chains.

### Plants > Lifeblood
Definition: the blue Lifeblood roots, grass, and buds. They stay themselves in every area (D-002 keep-same).
Inclusion: that blue growth, wherever it is placed.
Examples: `abyss_0008_blue_root_08`.
Not to confuse with: ordinary roots, and a blue glow with no plant.

### Plants > Stalks and fungi
Definition: an upright plant or mushroom, including Fog Canyon stalks that carry bubbles.
Inclusion: the stalk. Loose bubbles with no stalk are pods. Bubble rock is the rock leaf.
Examples: `fog_canyon_plants_0012_1`.
Not to confuse with: bushes, and pearl rock.

### Plants > Infection growth
Definition: the Infection's orange growth: sacs, tendrils, drips, and floor deposits (D-018).
Inclusion: art that belongs to the infected state. It stays the same in every area (keep-same).
Examples: `large_blob_010000`, `large_blob_020000`, `vine_01`, `vine_03`, `floor_goop_01`, `orange_drip_010000`.
Not to confuse with: ordinary vines and roots, and Lifeblood.

### Plants > Thorns
Definition: a branch or briar whose picture is the spikes.
Inclusion: the thorny plant. The function is hazard when it hurts; the leaf is still the plant.
Examples: `fungd_spikes_09_FG`.
Not to confuse with: a bare stalactite, and a smooth vine.

### Plants > Pods and eggs
Definition: one bounded egg, pod, or bubble, not a cluster built into rock.
Inclusion: the single sac. See D-007.
Examples: `empty` (a glossy bubble; the file name is not the object).
Not to confuse with: pearl and bubble rock, and a cart.

## Rendering

Sprites that are light, dark, or air, not a physical object. Lanterns, window frames, and glowing plants stay with those objects.

### Rendering > Solid fills
Definition: a flat black rectangle used to block, fill, or border.
Inclusion: unshaped black fills with no secret-unmask behavior.
Examples: `black_solid`, `greenpath_black_solid`, `level_tile`.
Not to confuse with: secret masks, soft masks, and a shaped doorway backing.

### Rendering > Secret masks
Definition: a dark shape that hides a secret until the player breaks a wall or enters.
Inclusion: masks with secret-mask behavior.
Examples: `msk_generic`, `pipe_mask_02`.
Not to confuse with: solid fills, and soft shaping masks (D-013).

### Rendering > Soft masks
Definition: a feathered dark shape used to shade or to sculpt a pile, not to hide a secret.
Inclusion: the soft mask. The locked mappings use these as silhouette tools.
Examples: `msk_generic_soft`, `Tut_msk_06`.
Not to confuse with: secret masks, and fog.

### Rendering > Glows
Definition: light with no fixture: a halo, a beam, a window's glow, a thin highlight.
Inclusion: the light sprite. The lamp or the window frame is a different leaf.
Examples: `white_light`, `window_glows`, `highlight_023`.
Not to confuse with: lamps, and fog.

### Rendering > Fog and mist
Definition: a haze, gradient, or mist with no hard object outline.
Inclusion: fog sheets and mist over water. See D-010 for the function word.
Examples: `town_layered_0027_10`, `water_fog`.
Not to confuse with: a glow, a distant hill, and a solid fill.

### Rendering > UI
Definition: menu, shop, bank, and HUD interface graphics (icons, window masks/borders, UI frames).
Inclusion: interface sprites parented to UI/menu containers (`Shop Menu`, `Bank Menu`, `Window`). Mappings skip this leaf: UI is never reskinned (D-014).
Examples: `HUD_coin_v020004`, `shop_mask_top`, `shop_mask_bottom`.
Not to confuse with: world secret masks, soft silhouette masks, and world glows.

### Rendering > Effects and particles
Definition: transient animated cues, sparkles, dust puffs, and pickup plinks rather than persistent scenery.
Inclusion: short-lived gameplay or pickup effect frames (`ground_plink_*`, impact sparks, transient particle bursts; D-014).
Examples: `ground_plink_000`.
Not to confuse with: persistent room glows (`Rendering > Glows`), fog sheets, and lamps.
