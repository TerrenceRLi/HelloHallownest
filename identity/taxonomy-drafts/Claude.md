# Claude's taxonomy draft (S1.1, blind)

Written from the Calibration sheets, the room renders and sprite-context.json, **before** reading the other drafts.

**Principle:** a category says **what the thing is** (identity). Its **job in the scene** (function) and **depth** are
separate columns, so one tree serves every style: a "pillar" is a pillar whether it sits in the background or in the
play layer. Area-specific kinds get their own leaf when the user would look for them by that name:
- Fog Canyon pearl clusters;
- Crossroads egg/shell clusters;
- Greenpath moss mounds.

Landmark buildings are grouped by landmark, because the mapping question for them is "which landmark of the target area
corresponds" (Black Egg Temple -> Teacher's Archives).

## 1. Terrain (natural ground; what rock, earth and growth-covered ground look like)

**1.1 Rock & stone masses**: loose natural rock not shaped by anyone.
- *Boulder clusters*: rounded rock lumps stacked behind or around walls (`Mines_Layered_0021_a`, `cliffs_layered_05_0001_a`).
- *Rock outcrops & ledges*: a single rock body that sticks out of a wall or floor.
- *Area rock sets*: an area's own rock family. One leaf per area:
  - Fog Canyon pearl rock (`FC_set__0013_ee`, `fungd_rock_05_0001_a`);
  - Crossroads egg/shell clusters (`FG_eggs_*`, `egg_pile_*`);
  - Greenpath mossy rock.

  Not to confuse with *1.4 Wall faces*: a set piece that outlines a wall is a wall face.

**1.2 Floor & ground edges**: strips laid along the top of solid ground, the surface you walk on.
- Examples: `floor_layered_0003_01`; Cliffs floor strip `Corpse_Candle_0007_a` (the name lies: in Cliffs_01/02 it is a floor
  strip).
- Not: built pavement (2.4).

**1.3 Ceilings**: what hangs from cave roofs.
- *Stalactites*: `stalactite_01`, `roof_FG_rock_08_0001_05`.
- *Ceiling rock fringes*: `cd_FG_rock_20`.

**1.4 Wall faces**: pieces that outline the side of solid terrain.
- *Boulder wall pieces*: `wall_07_0002_02`, `tut_wall_r_0005_01`.
- *Cobble wall borders*: `stagdoor_0003_Color-Balance-1-copy-15`.

**1.5 Natural platforms**: floating or jutting rock that you stand on (`plat_float_01`).
- Not: built platforms (2.5).

**1.6 Foreground silhouettes**: black near-camera rock or root shapes that frame the view (`fung_acid_BG_03_0000_a`).

## 2. Built structures (made by bugs: stone, brick, metal, wood, shell architecture)

**2.1 Pillars & columns**:
- free-standing columns (`left_pillar`);
- half pillars;
- pillar caps and bases (`arch_bottom_01`);
- struts.

**2.2 Arches & archways**:
- full arches (`cd_archway_01`);
- half arches;
- arch caps and keystones.

**2.3 Built walls**: brick walls, carved stone walls, facade panels.
- *Plank barricades*: wooden planks, often breakable (`ancient_wall_pieces_0002_a`).

**2.4 Built floors & walkways**: road or highway pavement (`highway_01_layered_0004_Layer-5`), slabs, bridges, beams (`attic_0004_5`).

**2.5 Built platforms**: carved or metal platforms (Queen's Gardens platforms, City platforms).

**2.6 Roofs & eaves**: roof tiles, eave caps and scalloped trims (`ruind_roof_02`).

**2.7 Landmark buildings**: one sub-leaf per landmark, so equivalents can be matched by importance.
- Black Egg Temple (`boss_door`, `tmpl_left_0000_Layer-0`);
- Dirtmouth houses;
- Teacher's Archives (`main_tank roof_02`, `fung temple window arch small`, `Fung_Temple_0006_1`);
- Overgrown Mound hut (`Shaman_Hut_Ruin`);
- stag stations;
- Grimm tent;
- No Eyes temple / Stone Sanctuary;
- Unn's shelter;
- Sheo's hut.

**2.8 Doors, gates & openings**: functional doors and gates, false doors, dark doorway backings
(`mines_additions_02_0003_a`).

**2.9 Machinery**:
- lift and elevator rails and struts (`hot_spring_layers_0050_01-copy-21`);
- chains and counterweights (`weight_01`);
- glass tanks and tubes (`Pre-comp 8_007`);
- pipes;
- toll machines (`tollbooth_bottom_03`).

**2.10 Fences & railings**.

## 3. Props (objects standing in the scene)

**3.1 Posts & poles**:
- *Decorative poles*: spear-tipped iron poles; most are breakable (`pole_10`).
- *Lamp posts*: lit, or unlit city lamp frames (`ruins_resting_extra_bits_0058_Layer-160`).
- *Sign posts & signs* (`direction_sign_breakable_0003_bank`).

**3.2 Lights**: lamps, lanterns, candles, torches (the object; its glow is 7.1).

**3.3 Breakable props**: carts (`brk_cart_03`), pots, crates. Each kind keeps its intact and broken pieces together in
`set`.

**3.4 Furniture & clutter**: tables (`guard_table_01`), benches, shelves, junk piles (`painting_junk`).

**3.5 Hanging objects**: hanging pots and baskets (`hang_pot_1`), cages, banners, rags.

**3.6 Shrines, totems, statues & graves**: soul totems (`soul_totem_06_a`), statues, grave markers.

**3.7 Remains**: corpses, shells, bones, skulls.

**3.8 Area curiosities**: one-off objects tied to an area, e.g. Fog Canyon glass eggs (`empty`).

## 4. Plants & growth

- **4.1 Bushes & leaf clusters** (`fung_new_0133_Layer-236`).
- **4.2 Moss**: mounds, fringes, hanging moss curtains (`archive_rag`).
- **4.3 Vines, roots & tendrils**: roots (`abyss_0008_blue_root_08`); infection tendrils (`vine_03`).
- **4.4 Grass, ferns & small plants**.
- **4.5 Thorns & brambles** (`fungd_spikes_09_FG`; the hazard collider is separate).
- **4.6 Stalk plants & fungi**: Fog Canyon stalks with pearl bulbs (`fog_canyon_plants_0012_1`), mushrooms.

## 5. Background scenery (non-interactive depth layers that aren't one of the above)

- **5.1 Near-background masses**: big bush or rock masses behind the play layer (`BG_bush_set`).
- **5.2 Far backdrops**: large scenic wall panels (`station_BG`).

## 6. Shading & masks (technical shapes, no material)

- **6.1 Solid black fills**: `black_solid`, `greenpath_black_solid`, `level_tile`.
- **6.2 Soft shadow masks**.
- **6.3 Secret-area masks**: they hide a secret until a wall breaks (`msk_generic`, `pipe_mask_02`).

## 7. Light, water & effects

- **7.1 Glows & light beams**: `white_light`, `window_glows`.
- **7.2 Fog, mist & haze**: `town_layered_0027_10`, `water_fog`.
- **7.3 Water & liquid surfaces, waterfalls** (`highlight_023`).
- **7.4 Particles & animated effects**.

## 8. Creatures & characters

Enemy, NPC and boss parts. Mapping usually keeps these unchanged.

## Open questions for the merge

- Should area rock sets (1.1) be separate leaves per area, or one leaf with `material` telling them apart? I lean to
  separate leaves: the user scans by look.
- Are plank barricades (2.3) walls, or breakable props (3.3)? I keep the identity "wall made of planks" and record
  "breakable" in `function`.
- Should landmark pieces sit under 2.7 by landmark, or under their part type (pillar, arch) with the landmark in `area`?
  I chose by landmark because landmark-to-landmark matching is the mapping question. Their parts could still carry a
  second tag.
