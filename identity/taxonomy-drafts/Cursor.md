# Taxonomy draft (Cursor)

Blind draft for S1.1. Written from the calibration sheets (`identity/data/sheets/Calibration-1.png` through `Calibration-6.png`), the sprite pictures, and the room crops on those sheets. A sprite's file name is not the category.

Split by what the object is and what it does. A fill is not a wall. A glow is not a lamp. A reused trim strip is not the room it was first drawn for.

## Masks

### Masks > Solid fills
Flat black rectangles used to block, darken, or fill. They are not a drawn object.
Include a sprite here when it is a plain black (or near-black) block with no picture of a thing.
Not a secret mask (those are triggered and remember state), and not a glow.
Examples: `black_solid`, `greenpath_black_solid`, `level_tile`.

### Masks > Secret masks
Dark shapes that hide a secret until the player breaks or passes them. They are solid and triggered.
Include a sprite here when it carries a secret-mask role, even if the file name says pipe or generic.
Not a solid fill used only to darken a corner, and not the object the mask is covering.
Examples: `msk_generic`, `pipe_mask_02`.

## Terrain

### Terrain > Floors > Layered floor strips
Thin horizontal strips that draw the line you walk on.
Include the layered floor family when it sits on the ground line. The tilemap may be the collider, so `solid=0` does not kick it out.
Not a floating platform, and not a fog gradient laid over the floor.
Examples: `floor_layered_0003_01`, and the rest of that `floor_layered` strip set in the Crossroads and King's Pass rooms.

### Terrain > Floors > Floating platforms
Small solid platforms hanging in open space, hollow underneath.
Include a sprite here when it is a short deck you land on and it is not the cave floor.
Not a ledge cap (a cap only dresses an edge) and not a floor strip.
Examples: `plat_float_01`. The other small floating decks in the Crossroads and Cliffs rooms are the same set.

### Terrain > Walls > Shell-rock walls
Stacked rounded shell or stone that forms a cave wall face.
Include the big tutorial chunks and the repeating shell columns.
Not a carved arch, not a cliff pebble, and not a foreground silhouette.
Examples: `wall_07_0002_02`, `tut_wall_r_0005_01`.

### Terrain > Walls > Cliff face pieces
The small repeating rocks of the Howling Cliffs faces.
Include a piece only used to build those cliff faces, whatever the set was named.
Not a candle or a light, and not the foreground rock silhouettes.
Examples: `cliffs_layered_05_0001_a`, `Corpse_Candle_0007_a`.

### Terrain > Walls > Rounded stone columns
A vertical stack of rounded stones, used as a pier or a door jamb and often reused as ordinary trim.
Include the stag-door stone segments when they read as a column, including outside any station.
Not the station hall backdrop, and not a shell-rock cave wall.
Examples: `stagdoor_0003_Color-Balance-1-copy-15`. The neighbouring `stagdoor` segments in the same rooms are the rest of the set.

### Terrain > Ceilings > Hanging rock
Rock that hangs from the ceiling: stalactites and the pointed foreground roof rocks.
Include a sprite here when it points down from the roof and is not a built arch.
Not a stalagmite on the floor, and not a chain.
Examples: `stalactite_01`, `roof_FG_rock_08_0001_05`.

### Terrain > Edges > Foreground rock
Dark rock silhouettes placed in front of the play space.
Include the big foreground rock chunks that frame a cave mouth.
Not the wall you collide with, and not a background boulder.
Examples: `cd_FG_rock_20`. The other `cd_FG_rock` chunks in Cliffs and Blue Lake are the same set.

### Terrain > Edges > Ledge caps
A short thin lip on the edge of a platform.
Include a shallow cap whose job is the edge, not the whole floor.
Not a floating platform and not a roof of a building.
Examples: `ruind_roof_02`.

### Terrain > Rubble > Broken chunks
Loose jagged fragments, reused as rubble rather than as one building.
Include broken wall pieces that show up in many areas as scrap.
Not an intact wall face and not a breakable cart.
Examples: `ancient_wall_pieces_0002_a`, `ancient_wall_pieces_0004_Color-Balance-1-copy-7 - Copy`.

### Terrain > Liquids > Acid pools
The drawn body of an acid pool.
Include the acid graphic even when a separate surface does the damage.
Not a fog gradient, and not a waterfall in the hot spring (that room is water in a cave, and its sprites are the cave).
Examples: `fung_acid_BG_03_0000_a`. The acid shore in `Fungus1_26` is the same liquid.

### Terrain > Fog canyon > Bubble rock
Dark fog-canyon stone with pale bubbles, and the bubbles themselves.
Include a sprite here when the picture is pearl bubbles on navy rock, including a badly named single bubble.
Not a jelly plant (stalks with bubbles on them) and not an archive tank.
Examples: `FC_set__0013_ee`, `empty`, `fungd_rock_05_0001_a`.

## Structures

### Structures > Masonry > Highway blocks
Small cut blocks that stack into the Crossroads highway walls and decks.
Include one block of that repeating masonry.
Not a natural shell wall and not a garden arch course.
Examples: `highway_01_layered_0004_Layer-5`. The other `highway_01_layered` layers are the same wall.

### Structures > Arches > Shell arch crowns
The curved top of a Crossroads shell arch.
Include the decorated arch crown.
Not the underside courses of a garden arch, and not a hut.
Examples: `cd_archway_01`. `cd_archway_02` and `cd_archway_03`, beside it in `Crossroads_10`, are the rest of the arch.

### Structures > Arches > Arch courses
The stacked bars that finish the underside of a garden arch.
Include those short horizontal courses.
Not the shell arch crown and not a floor strip.
Examples: `arch_bottom_01`.

### Structures > Trim > Arched frieze bands
A long decorative band of tiny arches, used as distant trim.
Include the band even when its set name is a room (the hot spring set is reused all over).
Not the hot spring room, and not a walkable floor.
Examples: `hot_spring_layers_0050_01-copy-21`.

## Buildings

### Buildings > Black Egg Temple
Pieces of the one sacred sealed building: the horned shell, the pale door, the inner ribs.
Include a sprite that exists to be that temple.
Not the ordinary shell cave around the dome, and not a stag station.
Examples: `boss_door`, `tmpl_left_0000_Layer-0`.

### Buildings > Dirtmouth
Columns and house parts that belong to the surface town.
Include a piece used for the town's buildings.
Not a cave column reused underground.
Examples: `left_pillar`. The Town crop shows it as a house column.

### Buildings > Grimm tent
Fabric, beams, and lanterns of the traveling tent.
Include a piece that only builds that tent.
Not Crossroads stone.
Examples: `attic_0004_5`. The curtains and lanterns in `Grimm_Main_Tent` are the rest of the tent.

### Buildings > Teacher's Archives
The unique scholarly building: iron galleries, teal glass, hanging strips, tank roofs, small windows.
Include a piece whose picture is that building, including the window glow on the entrance.
Not Queen's Station stone, and not wild fog rock.
Examples: `archive_rag`, `window_glows`, `Fung_Temple_0006_1`, `Pre-comp 8_007`, `main_tank roof_02`, `fung temple window arch small`.

### Buildings > Overgrown Mound
The shell hut on the green mound at the fog side.
Include the hut, not every garden arch placed in that room.
Not wild Fog Canyon bubble rock, and not the whole of Queen's Gardens.
Examples: `Shaman_Hut_Ruin`. `Shaman_Hut_Ruin_Inside` is the interior piece in the same room.

### Buildings > Toll booths
The ornate metal stand of a toll booth.
Include the booth's frame pieces.
Not a direction sign and not a station.
Examples: `tollbooth_bottom_03`. The other `tollbooth` pieces in `Crossroads_03` and `Fungus1_31` are the same booth.

### Buildings > Station backdrops
The large painted hall behind a stag station.
Include that backdrop.
Not one reused stone segment from the door set (those are columns).
Examples: `station_BG`.

## Props

### Props > Poles > Breakable poles
A thin standing pole the player can break, including its decorative head and its broken base.
Include the intact pole. The broken base of the same pole stays in this set.
Not a chain, and not a plant that a mapping later substitutes for it.
Examples: `pole_10`. `pole_10_break_base` is the broken piece beside it in `Crossroads_04`.

### Props > Chains > Hanging weights
A chain that ends in a hanging weight, dropped down a shaft.
Include the chain-and-weight as one object.
Not a breakable pole and not a vine.
Examples: `weight_01`.

### Props > Signs
A small sign face on the play layer.
Include the sign picture. Do not call it breakable unless the placed object is tagged breakable.
Not a toll booth and not a lore tablet that stays as itself.
Examples: `direction_sign_breakable_0003_bank`.

### Props > Carts > Breakable carts
A cart you can break: a shell body and a wheel.
Include the intact cart. Broken pieces of the same cart stay in the set.
Not a boulder and not rubble.
Examples: `brk_cart_03`.

### Props > Soul totems
A vessel the player strikes for soul. Interactive, and it remembers being used.
Include that totem.
Not a statue that is only scenery, and not a light.
Examples: `soul_totem_06_a`.

### Props > Slabs
A stone slab or table dressed with loose rocks, sitting in a room as furniture.
Include the slab.
Not a walkable floor strip.
Examples: `guard_table_01`.

### Props > Hanging frames
A tall narrow frame or lattice hung as decoration.
Include the frame.
Not a building window of the Archives (those are part of that building).
Examples: `ruins_resting_extra_bits_0058_Layer-160`.

### Props > Hut clutter
Loose objects piled in a person's room: scrolls, cloth, tools.
Include the pile.
Not the hut's architecture.
Examples: `painting_junk`.

## Plants

### Plants > Vines > Breakable vines
A vine the player can cut.
Include the intact vine. Cut pieces of the same vine stay in the set.
Not a root and not a thorn hazard.
Examples: `vine_03`.

### Plants > Roots
Hanging or creeping roots that are not a cuttable vine and not a thorn.
Include the root picture.
Not blue light, and not a chain.
Examples: `abyss_0008_blue_root_08`.

### Plants > Fog canyon plants
Tall jelly plants: dark stalks with bubbles growing on them.
Include the plant. A loose bubble with no stalk is bubble rock, not this.
Not a greenpath bush.
Examples: `fog_canyon_plants_0012_1`.

### Plants > Hanging pots
A pot of leaves hung from a cord.
Include the planted pot.
Not a bare chain and not a bush sitting on the ground.
Examples: `hang_pot_1`.

### Plants > Bushes
A clump of leaves, either in front of the room or as a distant canopy.
Include leafy masses. A secret-mask tag does not make the drawing a mask if the picture is a bush.
Not a thorn branch and not a single vine.
Examples: `fung_new_0133_Layer-236`, `BG_bush_set`.

### Hazards > Thorn vines
A branch covered in spikes, placed as something that hurts.
Include the thorn picture when that is the job.
Not an ordinary vine and not a bush.
Examples: `fungd_spikes_09_FG`.

## Scenery

### Scenery > Background rock
Large soft rock masses far behind the play space.
Include wide backdrop bands and distant boulder layers.
Not a foreground silhouette and not a wall face.
Examples: `Mines_Layered_0021_a`, `town_layered_0027_10`.

## Lights

### Lights > Glows
A light with no object: a radial glow, a fog sheet, a thin highlight.
Include the light sprite itself.
Not a lamp, a window frame, or the glowing window of a building (that glow belongs to the building).
Examples: `white_light`, `water_fog`, `highlight_023`.

### Lights > Window glows
The coloured light inside a building's windows, with no frame of its own.
Include the glow when it is the windows of one building.
Not a free glow, and not the stone window arch.
Examples: `window_glows` (the archive front, placed in `Fungus3_47`).
