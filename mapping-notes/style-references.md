# Style references (T-034)

Real Hollow Knight art for the redraw, one enemies sheet and one scenery sheet per style.
Sheets: `editor/snap/refs/`. Picture files are in the room export:

`%USERPROFILE%\AppData\LocalLow\Team Cherry\Hollow Knight\HelloHallownest_export`

- Scenery pictures: `sprites/<name>.png` (also `sprites/index.json`: pixel size, pixels per unit).
- Enemy pictures: `img/<hash>.png`. Enemies are tk2d meshes. The exporter only writes an image for an active renderer, so a dead or hidden enemy has no picture.

Rooms, same rule as `mapping-notes/dominant-pictures.md`: Fog Canyon = `mapZone` FOG_CANYON (13 `Fungus3_*` rooms; `Fungus3_34` is Royal Gardens and `Fungus3_archive` is the archive, both left out). Greenpath = `Fungus1_*` except `Fungus1_28`, plus `Room_nailmaster_02` and `Room_Slug_Shrine` (35 rooms). Crossroads = the other exported rooms, including `Fungus1_28` (63 rooms).

Scenery counts are active `SpriteRenderer` placements in that style's own rooms. The 30 are the most-used pictures after leaving out flat fillers that are not scenery to copy: Crossroads `black_solid` (741), Greenpath `greenpath_black_solid` (570), Fog Canyon `greenpath_black_solid` (104). A picture that is pure black (max RGB 0) is a silhouette; its cell on the sheet is light so the shape reads.

## Crossroads

### Enemies

Sheet: `editor/snap/refs/Crossroads-enemies.png` (9 pictures).

Searched `Crossroads_*` for the husk names and the other names in the task. Each row is one living frame. `Spitter Summon v2` draws the same picture as `Spitter`.

| Name | File | What it shows | Example |
|---|---|---|---|
| `Zombie Runner` | `img/322c4ad6fd09d3050db6.png` | Wandering husk. Round grey-blue shell, white mask, orange eyes, small hands. The "Zombie". | Crossroads_39 |
| `Zombie Barger` | `img/97d1ea517c4397a722f5.png` | Husk bully. Rounder shell, white mask, hands held in front. | Crossroads_21 |
| `Zombie Hornhead` | `img/0e3c84dcdd2d84fae7f2.png` | Horned husk. Same shell body with a long white horn on the mask. | Crossroads_37 |
| `Zombie Leaper` | `img/24ab3dbb57ebf0566e7d.png` | Leaping husk. White pointed mask over a short stacked shell, drawn mid-leap. | Crossroads_19 |
| `Zombie Guard` | `img/369495ac9f1bf44226ad.png` | Large husk sentry. Armoured blue shell, horned helm, a dark cape. | Crossroads_21 |
| `Zombie Shield` | `img/7ae500b500a4a9bec167.png` | Husk with a nail. White mask, shell body, a thin blade held out. | Crossroads_15 |
| `Climber` | `img/41ee610197bb47b5e2a4.png` | White spiny shell with a mask, low to the ground. | Crossroads_01 |
| `Crawler` | `img/f5fa071f29f8707f1c80.png` | Segmented blue-grey crawler, plates along the back, a horn at the front. | Crossroads_05 |
| `Spitter` | `img/36c4e8e8a645b4e229f6.png` | Flying bug: white mask, small wings, a round orange sac. | Crossroads_22 |

No image (inactive in every exported room, so the exporter wrote no `img/`): `Bursting Bouncer` (Crossroads_07, Crossroads_25), `Bursting Zombie`, `Spitting Zombie`.

### Scenery and materials

Sheet: `editor/snap/refs/Crossroads-scenery.png` (30 pictures).

| # | Name | Uses | File | What it shows |
|---|---|---:|---|---|
| 1 | `cd_FG_rock_20` | 1342 | `sprites/cd_FG_rock_20.png` | Hanging cluster of long blue-grey stalactites. 455×357. |
| 2 | `floor_layered_0003_01` | 855 | `sprites/floor_layered_0003_01.png` | Pebble floor edge: a row of smooth dark-blue stones. 297×48. |
| 3 | `floor_layered_0002_02` | 800 | `sprites/floor_layered_0002_02.png` | Another pebble floor edge from the same set. 301×48. |
| 4 | `Mines_Layered_0020_a` | 788 | `sprites/Mines_Layered_0020_a.png` | Mine rock layer: a band of smooth blue stones. 512×212. |
| 5 | `Mines_Layered_0021_a` | 744 | `sprites/Mines_Layered_0021_a.png` | The paired mine layer, a wider pile of the same stones. 512×258. |
| 6 | `roof_FG_rock_08_0001_05` | 682 | `sprites/roof_FG_rock_08_0001_05.png` | One long hanging stalactite from the foreground roof-rock set. 157×279. |
| 7 | `roof_03` | 680 | `sprites/roof_03.png` | Pure-black roof lip. The lower edge drips. 216×68. |
| 8 | `roof_FG_rock_08_0002_04` | 664 | `sprites/roof_FG_rock_08_0002_04.png` | Two hanging blue stalactites from the same roof set. 259×279. |
| 9 | `wall_07_0002_02` | 654 | `sprites/wall_07_0002_02.png` | Wall edge: two dark curved claws, stacked. 103×158. |
| 10 | `floor_layered_0000_04` | 628 | `sprites/floor_layered_0000_04.png` | Shorter pebble floor edge from the same set. 233×41. |
| 11 | `roof_FG_rock_08_0004_02` | 627 | `sprites/roof_FG_rock_08_0004_02.png` | One hanging point from the roof-rock set. 221×279. |
| 12 | `roof_FG_rock_08_0000_06` | 600 | `sprites/roof_FG_rock_08_0000_06.png` | Two narrow hanging points from the roof-rock set. 133×279. |
| 13 | `roof_FG_rock_08_0005_01` | 588 | `sprites/roof_FG_rock_08_0005_01.png` | A broader hanging mass from the roof-rock set. 259×279. |
| 14 | `wall_07_0000_04` | 506 | `sprites/wall_07_0000_04.png` | Another `wall_07` edge, two stacked claws. 103×158. |
| 15 | `town_layered_0027_10` | 464 | `sprites/town_layered_0027_10.png` | Soft dark-blue mist band (the town/Dirtmouth layer). 128×41. |
| 16 | `spikes0001` | 451 | `sprites/spikes0001.png` | A row of thin pale-blue floor spikes. 139×105. |
| 17 | `cd_archbase_01` | 450 | `sprites/cd_archbase_01.png` | Small arch base: two rows of short ribbed segments. 110×45. |
| 18 | `wall_01` | 424 | `sprites/wall_01.png` | Narrow wall edge, a vertical stack of curved rocks. 54×153. |
| 19 | `floor_stone_01` | 412 | `sprites/floor_stone_01.png` | Thin stone floor lip, a shallow row of blue pebbles. 301×21. |
| 20 | `light_effect_v02` | 380 | `sprites/light_effect_v02.png` | Soft pale-blue circular glow. 128×121. |
| 21 | `cliffs_layered_05_0001_a` | 367 | `sprites/cliffs_layered_05_0001_a.png` | Small curved cliff rock, one blue wedge. 62×64. |
| 22 | `cd_big_roof_0006_01` | 333 | `sprites/cd_big_roof_0006_01.png` | Wide dark roof with a fringe of hanging stalactites. 512×229. |
| 23 | `floor_layered_0001_03` | 330 | `sprites/floor_layered_0001_03.png` | Another pebble floor edge. 288×44. |
| 24 | `cliffs_layered_06_0002_a` | 322 | `sprites/cliffs_layered_06_0002_a.png` | Rounded, ridged cliff rock (shell-like). 83×80. |
| 25 | `cd_wall_01` | 307 | `sprites/cd_wall_01.png` | Carved wall column: stacked horizontal slabs. 115×173. |
| 26 | `elev_chain` | 303 | `sprites/elev_chain.png` | A vertical chain of oval links. 25×192. |
| 27 | `Corpse_Candle_0007_a` | 301 | `sprites/Corpse_Candle_0007_a.png` | A pair of ribbed blue shells (the corpse-candle prop). 224×50. |
| 28 | `cliffs_layered_06_0003_a` | 289 | `sprites/cliffs_layered_06_0003_a.png` | Small rounded cliff rock. 77×80. |
| 29 | `cliffs_layered_06_0004_a` | 286 | `sprites/cliffs_layered_06_0004_a.png` | Two small rounded cliff rocks. 268×94. |
| 30 | `cliffs_layered_06_0000_a` | 274 | `sprites/cliffs_layered_06_0000_a.png` | Smooth dark dome, a cliff rock. 66×57. |

## Greenpath

### Enemies

Sheet: `editor/snap/refs/Greenpath-enemies.png` (12 pictures).

Searched `Fungus1_*` (not `Fungus1_28`) for Mossman, Moss Knight, Moss Walker / Mosscreep, Mossfly, and Acid. `Moss Flyer` is the mossfly: it is not in a `Fungus1_*` room. The captures are in `Fungus3_44` (`mapZone` FOG_CANYON, 5) and `Fungus3_34` (Royal Gardens, 3). It is on this sheet because it is the moss creature.

| Name | File | What it shows | Example |
|---|---|---|---|
| `Mossman_Runner` | `img/bdf283af6fe1aa46bfdc.png` | Mossman. Round moss body, dark shell mask, one leaf on the head. | Fungus1_31 |
| `Mossman_Shaker` | `img/00061aaddef4f8d5115c.png` | Mossman. Same mask and moss, with orange spots on the side. The common frame (the widest capture is a moss lump from the shake, not this). | Fungus1_01 |
| `Moss Knight` | `img/c8d8bbbd938bdf192ab9.png` | Moss knight. Pale shell mask, moss cloak, a nail, antennae. | Fungus1_21 |
| `Moss Knight B` | `img/6bb68298650973f8a641.png` | Moss knight variant. A cloak of overlapping leaves, two feathered antennae. | Fungus1_32 |
| `Moss Walker` | `img/4ec1ee7981164322b3d5.png` | Mosscreep. Small round bush of dark leaves, orange eyes. | Fungus1_10 |
| `Moss Flyer` | `img/7ff7ba67dcb4c4dc7a5f.png` | Mossfly. Round moss body, orange eyes, two leaves on top. | Fungus3_44 |
| `Mosquito` | `img/6fd707bc040de1a60641.png` | Long-beaked flyer. Teal eye, pale wings, a needle snout. In Fungus1 rooms, separate from Moss Flyer. | Fungus1_05 |
| `Fat Fly` | `img/811db52c916a6e93d3bf.png` | Round blue fly. White mask, pink leaf tufts on the shell. | Fungus1_19 |
| `Moss Charger` | `img/3d28d019f1904b17bb56.png` | The charger's only captured pose: a small buried moss tuft. Both frames are this sprig. | Fungus1_10 |
| `Acid Flyer` | `img/fb5632272a2f5c7d9224.png` | Spiked floater. Dark ball, orange eyes, pale spines. | Fungus1_09 |
| `Acid Walker` | `img/5a16905943048a75bfc1.png` | Acid walker. Bell-shaped body, orange eyes, long tendrils. | Fungus1_13 |
| `Plant Turret` | `img/5cc4580f781fdca03a2e.png` | Shooting plant. Pale spotted bulb on a short teal stalk. | Fungus1_11 |

`Moss Knight C` (Fungus1_32) is inactive and has no image. `Pigeon` (a small bird) and `Plant Trap` (a flat ground strip) are in Fungus1 rooms and are not on the sheet.

### Scenery and materials

Sheet: `editor/snap/refs/Greenpath-scenery.png` (30 pictures).

The top of the list is moss and grass, which matches the mapping note: Greenpath floors are grass.

| # | Name | Uses | File | What it shows |
|---|---|---:|---|---|
| 1 | `fung_new_0133_Layer-236` | 5003 | `sprites/fung_new_0133_Layer-236.png` | The moss mat. A mound of heart-shaped leaves, dark green and purple, with small yellow-green dots. 361×217. |
| 2 | `fung_FG_hanging_01` | 2133 | `sprites/fung_FG_hanging_01.png` | Pure-black hanging mass. Long uneven drips. 173×217. |
| 3 | `simple_grass0000` | 1746 | `sprites/simple_grass0000.png` | A few tall thin green grass blades. 183×160. |
| 4 | `fung_floor1_0002_Layer-0` | 1657 | `sprites/fung_floor1_0002_Layer-0.png` | Grassy floor lip: leaves and blades with yellow-green dots. 206×54. |
| 5 | `fung_new_0127_02` | 1406 | `sprites/fung_new_0127_02.png` | A smaller mound of the same heart-shaped leaves. 235×131. |
| 6 | `fung_floor1_0001_Layer-2` | 1397 | `sprites/fung_floor1_0001_Layer-2.png` | The other piece of that grassy floor lip. 211×58. |
| 7 | `fung_new_0128_01` | 1087 | `sprites/fung_new_0128_01.png` | Another heart-leaf mound. 210×120. |
| 8 | `simple_grass_death0000` | 998 | `sprites/simple_grass_death0000.png` | The short frame of the same grass: small tufts. 173×143. |
| 9 | `fung_new_0126_03` | 954 | `sprites/fung_new_0126_03.png` | Another heart-leaf mound. 205×165. |
| 10 | `fung_new_0132_Layer-237` | 694 | `sprites/fung_new_0132_Layer-237.png` | A pointed bush of the same leaves. 107×128. |
| 11 | `fungd_wall_rock_03_0003_a` | 626 | `sprites/fungd_wall_rock_03_0003_a.png` | Vertical wall edge: round mossy stones and a dotted vine. 80×159. |
| 12 | `fungd_wall_rock_03_0002_a` | 569 | `sprites/fungd_wall_rock_03_0002_a.png` | A darker piece of that wall-rock edge. 64×116. |
| 13 | `fung_vine_cut000` | 396 | `sprites/fung_vine_cut000.png` | Pure-black hanging strands, thinner than `fung_FG_hanging_01`. 214×241. |
| 14 | `fung_new_0089_a` | 384 | `sprites/fung_new_0089_a.png` | Distant mossy rubble: dark stones and a scatter of small leaves. 632×370. |
| 15 | `fung_new_0088_a` | 312 | `sprites/fung_new_0088_a.png` | A wide low mound from the same distant set. 686×301. |
| 16 | `fung_new_0087_a` | 311 | `sprites/fung_new_0087_a.png` | Separate rounded stones from that set. 502×248. |
| 17 | `fung_new_0086_a` | 310 | `sprites/fung_new_0086_a.png` | Smaller stones and leaves from that set. 380×279. |
| 18 | `floor_layered_0003_01_green` | 297 | `sprites/floor_layered_0003_01_green.png` | The pebble floor edge, the green-room version. 297×48. |
| 19 | `fung_new_0114_Layer-268` | 294 | `sprites/fung_new_0114_Layer-268.png` | One long thin hanging vine. 70×512. |
| 20 | `fungd_wall_rock_03_0000_a` | 294 | `sprites/fungd_wall_rock_03_0000_a.png` | A mossy vertical chunk of the wall-rock edge. 61×99. |
| 21 | `highway_01_layered_0004_Layer-5` | 281 | `sprites/highway_01_layered_0004_Layer-5.png` | One smooth dark rounded beam (a highway layer, used in these rooms). 116×48. |
| 22 | `greenpath_fog` | 279 | `sprites/greenpath_fog.png` | A soft teal mist band. 128×41. |
| 23 | `fungd_wall_rock_03_0001_a` | 276 | `sprites/fungd_wall_rock_03_0001_a.png` | Another mossy piece of the wall-rock edge. 59×97. |
| 24 | `fungd_spikes_09_FG` | 273 | `sprites/fungd_spikes_09_FG.png` | A large curved thorny vine, teal, with orange thorn tips. 762×317. |
| 25 | `floor_layered_0002_02_green` | 267 | `sprites/floor_layered_0002_02_green.png` | The other green pebble floor edge. 301×48. |
| 26 | `fung_new_0065_Layer-293` | 265 | `sprites/fung_new_0065_Layer-293.png` | A dark green column, mossy. 76×265. |
| 27 | `cd_archbase_01` | 255 | `sprites/cd_archbase_01.png` | The same small ribbed arch base as in Crossroads. 110×45. |
| 28 | `fungd_vine_01_0001_a` | 250 | `sprites/fungd_vine_01_0001_a.png` | Two long thin green blades, a hanging vine. 40×215. |
| 29 | `fungd_vine_02_0003_Layer-2` | 248 | `sprites/fungd_vine_02_0003_Layer-2.png` | A hanging vine strand, dark green. 68×294. |
| 30 | `fungd_vine_01_0000_a` | 248 | `sprites/fungd_vine_01_0000_a.png` | The other `fungd_vine_01` strand. 73×152. |

## Fog Canyon

### Enemies

Sheet: `editor/snap/refs/FogCanyon-enemies.png` (6 pictures).

Searched `Fungus3_*` rooms whose `mapZone` is FOG_CANYON. There is no object named Charged Lumafly, Ooma, or Uoma. Ooma is `Jellyfish`, Uoma is `Jellyfish Baby`, the zap is `Zap Cloud`. The lumafly in these rooms is `Lamp_Bug`, and its picture is the sprite `shop_lamp_bug0000` (a `SpriteRenderer` child, not a tk2d mesh). The exported Uoma frames are drawn with lightning, so the charged look is that frame plus `Zap Cloud`.

| Name | File | What it shows | Example |
|---|---|---|---|
| `Jellyfish` | `img/4b223f433cf267bc9df4.png` | Ooma. A pale bell, an orange core with a small cross, many long tentacles. | Fungus3_02 |
| `Jellyfish Baby` | `img/81b6abdb6b734f104c1f.png` | Uoma. A small bell, a pearl core, short tentacles, drawn with white lightning. | Fungus3_01 |
| `Zap Cloud` | `img/67e47fc96dde20f405d8.png` | Zap. A burst of blue-white lightning around a bright core. It damages the knight. | Fungus3_24 |
| `Lamp_Bug` | `sprites/shop_lamp_bug0000.png` | Lumafly. A tiny bright white winged bug. Used by `Lamp_Bug` in Fungus3_02 and Fungus3_35. This is the captured lumafly; nothing in the export is named Charged Lumafly. | Fungus3_02 |
| `Jelly Egg Empty` | `img/e63247548b0dc0b82f3a.png` | An empty egg sac. A translucent pearl shell, dark inside. A prop, very common in these rooms (87 placed). | Fungus3_25 |
| `Jelly Egg Bomb` | `img/06ff373a0c6f8b0bf003.png` | An egg with a glowing orange core inside the same pearl shell. | Fungus3_28 |

### Scenery and materials

Sheet: `editor/snap/refs/FogCanyon-scenery.png` (30 pictures).

Fog Canyon's own rooms use a lot of Greenpath pictures. The native Fog Canyon pictures in this 30 are the `FC_set__*` bubble pieces and `FC_set__0017_fog_canyon_wall_01`. The rest are the moss, grass, vines, and rocks those rooms actually place most.

| # | Name | Uses | File | What it shows |
|---|---|---:|---|---|
| 1 | `fung_new_0133_Layer-236` | 1540 | `sprites/fung_new_0133_Layer-236.png` | The same Greenpath heart-leaf moss mat. 361×217. |
| 2 | `fung_floor1_0002_Layer-0` | 574 | `sprites/fung_floor1_0002_Layer-0.png` | The grassy floor lip. 206×54. |
| 3 | `fung_FG_hanging_01` | 570 | `sprites/fung_FG_hanging_01.png` | The pure-black hanging mass. 173×217. |
| 4 | `fung_floor1_0001_Layer-2` | 438 | `sprites/fung_floor1_0001_Layer-2.png` | The other grassy floor lip. 211×58. |
| 5 | `fung_new_0127_02` | 317 | `sprites/fung_new_0127_02.png` | A smaller heart-leaf mound. 235×131. |
| 6 | `simple_grass0000` | 295 | `sprites/simple_grass0000.png` | Tall thin grass blades. 183×160. |
| 7 | `fung_new_0126_03` | 205 | `sprites/fung_new_0126_03.png` | Another heart-leaf mound. 205×165. |
| 8 | `greenpath_fog` | 178 | `sprites/greenpath_fog.png` | The soft teal mist band. 128×41. |
| 9 | `fung_new_0128_01` | 164 | `sprites/fung_new_0128_01.png` | Another heart-leaf mound. 210×120. |
| 10 | `fungd_rock_05_0003_a` | 153 | `sprites/fungd_rock_05_0003_a.png` | Rounded green moss stones with a cluster of tiny leaves. 214×98. |
| 11 | `fungd_rock_05_0001_a` | 150 | `sprites/fungd_rock_05_0001_a.png` | A larger piece of that moss-rock set, with pale round stones. 325×146. |
| 12 | `fungd_rock_06_0003_a` | 145 | `sprites/fungd_rock_06_0003_a.png` | Moss and pale round stones, the `fungd_rock_06` set. 193×109. |
| 13 | `simple_grass_death0000` | 143 | `sprites/simple_grass_death0000.png` | The short grass tufts. 173×143. |
| 14 | `FC_set__0013_ee` | 138 | `sprites/FC_set__0013_ee.png` | Native. Pale lilac bubbles sitting on dark rounded stones. 178×86. |
| 15 | `fungd_rock_06_0004_a` | 129 | `sprites/fungd_rock_06_0004_a.png` | Another moss-and-stone piece from `fungd_rock_06`. 160×108. |
| 16 | `FC_set__0014_3` | 128 | `sprites/FC_set__0014_3.png` | Native. A row of pale lilac bubbles, the Fog Canyon floor edge. 191×55. |
| 17 | `fungd_rock_05_0002_a` | 108 | `sprites/fungd_rock_05_0002_a.png` | Another `fungd_rock_05` moss-rock piece. 271×124. |
| 18 | `fungd_rock_06_0002_a` | 107 | `sprites/fungd_rock_06_0002_a.png` | A long low piece of `fungd_rock_06`. 349×98. |
| 19 | `FC_set__0012_1` | 97 | `sprites/FC_set__0012_1.png` | Native. Loose pale-lilac bubbles and dark stone caps. 186×73. |
| 20 | `fung_big_roof_0001_a` | 94 | `sprites/fung_big_roof_0001_a.png` | A large canvas (717×529) whose visible art is thin hanging vines. |
| 21 | `fung_vine_cut000` | 90 | `sprites/fung_vine_cut000.png` | The pure-black hanging strands. 214×241. |
| 22 | `fungd_vine_02_0003_Layer-2` | 90 | `sprites/fungd_vine_02_0003_Layer-2.png` | A dark green hanging vine. 68×294. |
| 23 | `fungd_vine_02_0002_Layer-3` | 89 | `sprites/fungd_vine_02_0002_Layer-3.png` | A thinner hanging vine from the same set. 45×267. |
| 24 | `fungd_vine_02_0000_Layer-1` | 89 | `sprites/fungd_vine_02_0000_Layer-1.png` | A wider dark vine strand. 86×245. |
| 25 | `fungd_vine_01_0001_a` | 89 | `sprites/fungd_vine_01_0001_a.png` | Two long thin green blades. 40×215. |
| 26 | `fungd_vine_02_0001_Layer-4` | 88 | `sprites/fungd_vine_02_0001_Layer-4.png` | Another hanging vine strand. 49×190. |
| 27 | `fungd_vine_01_0000_a` | 88 | `sprites/fungd_vine_01_0000_a.png` | The other `fungd_vine_01` strand. 73×152. |
| 28 | `fung_acid_BG_04_0002_a` | 77 | `sprites/fung_acid_BG_04_0002_a.png` | Stacked rounded rocks with a green light on the upper ones. Acid-cavern background. 136×246. |
| 29 | `fungd_rock_06_0001_a` | 68 | `sprites/fungd_rock_06_0001_a.png` | A low strip of the `fungd_rock_06` stones. 350×112. |
| 30 | `FC_set__0017_fog_canyon_wall_01` | 66 | `sprites/FC_set__0017_fog_canyon_wall_01.png` | Native. An arch of large pearly bubbles, the Fog Canyon bubble wall. 388×221. |
