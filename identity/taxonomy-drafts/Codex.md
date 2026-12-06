# Codex taxonomy draft · S1.1

I used the red-boxed placements in `data/sheets/Calibration-1.png`–`Calibration-6.png`, the room renders, and their collider, parenting and state information from `data/sprite-context.json`. The auxiliary examples were checked on `data/sheets/CodexExamples-1.png`. Some exports lack an isolated PNG. The catalog records the evidence gap and confidence for those rows.

Assign the sprite to the narrowest category that its **observed job and object family** support. Use the function field for what that piece does in the sampled placements. Use material for how it is drawn, area for the established sub-area, and set to connect constituent sprites and intact, broken, mirrored or rotated variants. Keep the representative placement when one sprite has multiple uses, and note material alternatives or genuinely different roles in the other placements.

A stepping platform's body and its separate upper lip may have the same silhouette in isolation. Check whether the art belongs to the surface-bearing object or is dressing over it. Similarly, record when a sprite represents a sign, thorn hazard or door as part of an assembly. A sibling collider, trigger or animation can explain that role even though the art itself has none. Check that the component or parent really supplies the behavior before assigning it to a breakable or interactive family.

## Top level

| Category | Definition and inclusion rule | Examples | Common confusion |
|---|---|---|---|
| Terrain | Natural or built routes and their edge treatments. Include pieces whose immediate job is to form or dress the boundary of traversable space. | `plat_float_01`, `floor_layered_0003_01` | A backdrop can look like a solid wall when seen in isolation. |
| Architecture | Pieces of constructed enclosures, supports and fixed machinery. Include art that reads as a component of a larger structure. | `left_pillar`, `cd_archway_01` | A small freestanding fixture can borrow masonry styling. |
| Props | Discrete placed objects or one part of a recognizable fixture. Include furniture, utility objects, signs and interactive or breakable scene objects. | `brk_cart_03`, `soul_totem_06_a` | A major fixed support belongs with its architectural assembly. |
| Organic scenery | Growth, remains and scenic masses. Include separate forms placed in the world, even when they frame a route. | `BG_bush_set`, `fog_canyon_plants_0012_1` | Growth painted as part of a continuous terrain rim can be terrain dressing. |
| Rendering layers | Sprites whose image supplies occlusion, a lighting pass, or atmosphere. Include hard or soft masks, gradients and layered light. | `msk_generic`, `white_light` | Lanterns, glazing frames and glowing plants still have physical object identities. |
| Provisional | A holding category for cases where the sprite or rendered feature cannot be resolved enough for a firm placement. Record a hypothesis, evidence and confidence. | `highlight_023`, `ancient_wall_pieces_0004_Color-Balance-1-copy-7 - Copy` | A category that is unfamiliar can still be classified if its placement and form are clear. |

## Terrain

| Category | Definition and inclusion rule | Examples | Common confusion |
|---|---|---|---|
| Floating platform bodies | Discrete stepping bodies with traversable upper surfaces. Require terrain geometry or clear standing use on the associated object. | `plat_float_01`, `fung_plat_float_09` | A decorative rim may sit exactly on the same top edge. |
| Rounded stone floor trim | Upper-edge strips made of rounded laid stones or rubble. Include repeated strips aligned with a tread. | `floor_layered_0003_01`, `Corpse_Candle_0007_a` | Rounded side-wall infill commonly uses the same palette. |
| Masonry floor trim | Dressed rectangular caps and paving-course units along a walking route. Include the seam pieces that continue the visible built tread. | `highway_01_layered_0004_Layer-5`, `highway_01_layered_0001_Layer-4` | Brick or block faces stacked vertically belong with a wall, even when the same material appears. |
| Rock and shell wall trim | Unshaped rock, shell-like stones, or bank clusters used along terrain sides. Include edge pieces supported by vertical seams or shoreline use. | `wall_07_0002_02`, `tut_wall_r_0005_01` | A distinct carved column or constructed masonry wall is architectural. |
| Bubble and pearl rock trim | Terrain-edge clusters with bubbles, pearl nodules or translucent rounded inclusions embedded in rock. Include ground, side and underside placements of the same set. | `fungd_rock_05_0001_a`, `FC_set__0013_ee` | Free-standing pods and pearls growing on stems have separate identities. |
| Cave roofs and overhangs | Soffits, rock lips and tapered silhouettes hanging from overhead edges or ledges. Include teeth placed around openings for visual framing. | `roof_FG_rock_08_0001_05`, `ruind_roof_02`, `stalactite_01` | A decorative point can resemble a thorn or a damaging spike. |
| Thorn linings | Layered tangles with outward spikes forming the visible lining of a route boundary. Record hazard association separately from carrier collision. | `fungd_spikes_09_FG`, `fungd_spikes_07` | A bare stalactite silhouette and a distinct gameplay hazard may share pointed shapes. |

## Architecture

| Category | Definition and inclusion rule | Examples | Common confusion |
|---|---|---|---|
| Landmark enclosure pieces | Large walls, skins and canopy pieces that visibly form a particular landmark. Include pieces whose enclosing silhouette is characteristic of one structure. | `tmpl_left_0000_Layer-0`, `Shaman_Hut_Ruin` | A frequently repeated generic support can appear inside a landmark and still belong to its standard support family. |
| Arches, windows and thresholds | Curved architectural frames that bound a visible opening or recess. Include the frame part when the closure or glow is a separate sprite. | `boss_door`, `cd_archway_01`, `station_BG_tunnel` | A column collar is a support detail. A painted glow inside the opening is a rendering layer. |
| Pillars, caps and supports | Vertical built supports and the pieces at their joints and feet. Include fluted posts and repeating collars that are attached to an enclosure or larger structure. | `left_pillar`, `tollbooth_bottom_03`, `arch_bottom_01` | A breakable roadside pole is a discrete prop. |
| Beams, rails and bracing | Long framing and bracing members. Include beams, narrow rails and planks held as structural runs or boards across openings. | `attic_0004_5`, `ancient_wall_pieces_0002_a`, `hot_spring_layers_0050_01-copy-21` | A moving platform body is terrain, while hanging counterweights belong with discrete props. |
| Tank and machinery casings | Shells and physical inserts that form a vessel or fixed machine. Include the vessel caps and integrated glass or display segments. | `main_tank roof_02`, `Pre-comp 8_007` | A free overlay on a machine is a lighting or atmosphere layer. |

## Props

| Category | Definition and inclusion rule | Examples | Common confusion |
|---|---|---|---|
| Breakable posts | Upright road fixtures with a demonstrated breakable use or a member of the corresponding broken set. Label cosmetic reuse in the notes. | `pole_10`, `pole_02` | A plain decoration pole, stand-alone sign face or fixed structural pillar may look similar. |
| Breakable carts | Intact or broken wheeled props with an associated break state. Use scene behavior and matching intact/broken geometry to keep the family together. | `brk_cart_03`, `brk_cart_01` | A non-interactive heap of shells can resemble a load without being a cart. |
| Wayfinding sign faces | Graphic pieces mounted on physical direction signs. Include attached icons and faces even when the sign chassis owns the behavior. | `direction_sign_breakable_0003_bank`, `direction_sign_breakable_0004_stag` | The icon is in-world scenery, while a UI icon belongs to the interface. |
| Resource fixtures | Recognizable objects that provide a resource through interaction. Require gameplay behavior or a resolved component of that resource assembly. | `soul_totem_06_a`, `soul_totem_04_a` | A monument with similar carving can lack the resource behavior. |
| Lamp fixtures | Recognizable lamp housings, hung bulbs and attached supports. Include the visible physical object held in a room or passage. | `cd_tollbooth_lamp`, `ruins_resting_extra_bits_0058_Layer-160` (provisional) | Light gradients and an unlit decorative post can mimic parts of a lamp. |
| Hanging furnishings and loads | Discrete suspended objects, fabric pieces, planters or gear. Include pieces whose attachment and hanging clearance matter to their placement. | `weight_01`, `hang_pot_1`, `archive_rag` | Continuous organic growth belongs with vines, and a beam holding the load belongs with architecture. |
| Work surfaces and supplies | Freestanding furniture and material bundles used in a workspace or furnished set. Require a discrete shape or placement associated with that use. | `guard_table_01`, `painting_junk` | A ledge made from terrain may be table-shaped. |

## Organic scenery

| Category | Definition and inclusion rule | Examples | Common confusion |
|---|---|---|---|
| Vines, roots and hanging stalks | Narrow branching plants or tendrils attached at one or more points. Include leafy, pearl-bearing and infected forms that read as growth. | `fog_canyon_plants_0012_1`, `abyss_0008_blue_root_08`, `vine_03` | Cables, suspension lines and chains can share the vertical placement. |
| Bushes and moss masses | Clusters whose principal visible volume is foliage. Include individual clumps or repeated moss masses between rocks. | `fung_new_0133_Layer-236`, `BG_bush_set` | Moss integrated into a terrain rim can belong with the rock family. |
| Pods and husks | Clearly bounded organic casings and remains. Include a discrete shell or membrane with evidence of a contained form or a discarded body. | `empty`, `BG_bug_corpse_03` | Small pearls, ordinary round rocks and active creatures can have a similar silhouette. |
| Distant scenery masses | Distinct volumetric forms that fill depth behind the scene, including dark background hill and cluster silhouettes. Include masses with no contact function in the sampled scene. | `station_BG`, `BG_bush_set` (by distant placement) | A smooth unbounded haze has no painted volume. A foliage clump remains searchable with bushes. |

## Rendering layers

| Category | Definition and inclusion rule | Examples | Common confusion |
|---|---|---|---|
| Opaque silhouette fills | Hard-edged flat blackout art used to fill gaps, mask boundaries or unify the silhouette of a construction. | `black_solid`, `greenpath_black_solid`, `Fung_Temple_0006_1` | A fill can sit on a solid GameObject. The layer need not be the colliding geometry. |
| Soft shadow and reveal masks | Feathered shapes used to obscure or darken a specific region. Check bounds, activation, and association with reveals or occluders. | `msk_generic`, `pipe_mask_02` | A low-contrast scenic wash may have a similarly soft edge. |
| Atmospheric washes | Haze, gradients, and diffuse tone used across scene depth or liquid surfaces. Include overlays with no distinct physical outline. | `water_fog`, `town_layered_0027_10` | A precise reveal mask follows a particular occlusion region, while a distant mass has a readable volume. |
| Light textures and lit inserts | Luminous or specialized highlight elements whose job is the visible light treatment. Include a soft bloom or the separately rendered lit portion of a fixture. | `white_light`, `window_glows` | A lamp housing or tank vessel gives the object its structure. |

## Provisional

| Category | Definition and inclusion rule | Examples | Common confusion |
|---|---|---|---|
| Identity unresolved | Use when the visible sprite or its placement is too indistinct for a confirmed subtype. Preserve the room, evidence limitation and leading hypothesis so another agent can reproduce the check. | `highlight_023`, `ancient_wall_pieces_0004_Color-Balance-1-copy-7 - Copy` | Low contrast can still permit identification when the exact contour or role is visible elsewhere. |

## Points for the merge

- Keep intact and broken parts together through the `set` field. A free-standing decoration reused inside a breakable assembly needs a note about context. Compare the actual silhouette left after the object's state changes before proposing an equivalence.
- Add categories for built wall types once calibration shows consistent examples of a masonry wall face and a trim block used in an actual wall. An area-specific building set can reuse ordinary pillars and still retain distinctive panels and thresholds.
- Distinguish the room's dominant area from the object set to which a sprite belongs. The Archives entrance and its window glows can sit within wild Fog Canyon. Match that local set and its significance during equivalence.
- Reserve confidence 1 for a hypothesis with limited or conflicting evidence, 2 for a clear likely identity with a component or usage question, and 3 where the room and the relevant object evidence agree.
