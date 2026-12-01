# Dominant floors, walls, and roofs (T-013)

Read-only inventory for Claude's mapping. Counts are placements of visible `SpriteRenderer` sprites in each style's **own** rooms (the editor's style rule: Fog Canyon = `mapZone` FOG_CANYON; Greenpath = `Fungus1_*` except `Fungus1_28`, plus `Room_nailmaster_02` and `Room_Slug_Shrine`; everything else exported, including `Fungus1_28`, is Crossroads). `Fungus3_*` rooms that are not Fog Canyon are left out.

A placement counts when an edge sits on the tile-map solid (`scene.json` `solid` runs `[y, x0, x1]`):

- **Floor** — the picture's bottom is within 0.6 units of a walkable top (solid tile with air above), and at least 35% of its width rests on that top. Tall pieces (placed height > 1.8× width and > 2.5 units) are not called floors.
- **Wall** — a side is within 0.6 units of a vertical solid face, over at least 35% of the picture's height. Flat strips (placed width > 1.8× height and > 2.5 units) are not called walls.
- **Ceiling / roof** — the picture's top is within 0.6 units of the underside of solid, over at least 35% of its width. Same tall-piece exclusion as floors.

If a picture meets two jobs about equally and its shape does not pick one, it is skipped (room-sized backdrops). The same sprite can still appear in more than one list when different placements do different jobs. Sizes: **native** is the saved sprite (`w`×`h` at `ppu`, usually 64 px per unit); **placed** is the median world rectangle of the counted uses. Spikes, grass tufts, and candles that sit on the ground are included with the floor strips.

Rooms: Crossroads 63, Greenpath 35, Fog Canyon 13. Visible sprites: 40656, 36467, 10124. Classified: 13167, 12614, 3132.

## Crossroads

### Floors

443 pictures, 3374 placements. Top 15:

| # | picture | uses | rooms | native | placed (median) |
|---|---|---:|---:|---|---|
| 1 | `floor_stone_01` | 406 | 26 | 301×21 px (4.70×0.33 u) | 5.06×0.36 u |
| 2 | `Corpse_Candle_0007_a` | 266 | 4 | 224×50 px (3.50×0.78 u) | 3.10×0.70 u |
| 3 | `spikes0001` | 241 | 13 | 139×105 px (2.17×1.64 u) | 2.18×1.64 u |
| 4 | `grass2_idle_00000` | 129 | 30 | 211×179 px (3.30×2.80 u) | 3.30×2.80 u |
| 5 | `Corpse_Candle_0004_a` | 87 | 4 | 96×30 px (1.50×0.47 u) | 1.33×0.42 u |
| 6 | `grass4_idle_00000` | 78 | 26 | 147×179 px (2.30×2.80 u) | 2.30×2.80 u |
| 7 | `floor_stone_02` | 70 | 17 | 120×18 px (1.88×0.28 u) | 2.20×0.40 u |
| 8 | `spikes0000` | 65 | 10 | 139×105 px (2.17×1.64 u) | 2.18×1.64 u |
| 9 | `grass3_idle_00000` | 64 | 25 | 211×179 px (3.30×2.80 u) | 3.30×2.80 u |
| 10 | `grass1_idle_00000` | 61 | 22 | 159×179 px (2.48×2.80 u) | 2.48×2.80 u |
| 11 | `grass5_idle_00000` | 59 | 27 | 211×179 px (3.30×2.80 u) | 3.30×2.80 u |
| 12 | `level_tile` | 53 | 53 | 64×64 px (1.00×1.00 u) | 110.00×20.00 u |
| 13 | `highway_02_layered_0003_01` | 41 | 10 | 94×33 px (1.47×0.52 u) | 1.46×0.52 u |
| 14 | `fence_01` | 41 | 11 | 188×89 px (2.94×1.39 u) | 3.39×1.64 u |
| 15 | `Corpse_Candle_0005_a` | 39 | 3 | 236×52 px (3.69×0.81 u) | 3.20×0.63 u |

### Walls

479 pictures, 7781 placements. Top 15:

| # | picture | uses | rooms | native | placed (median) |
|---|---|---:|---:|---|---|
| 1 | `wall_07_0002_02` | 650 | 29 | 103×158 px (1.61×2.47 u) | 1.60×2.56 u |
| 2 | `wall_01` | 411 | 27 | 54×153 px (0.84×2.39 u) | 1.00×2.40 u |
| 3 | `wall_07_0000_04` | 358 | 29 | 103×158 px (1.61×2.47 u) | 1.60×2.56 u |
| 4 | `cliffs_layered_05_0001_a` | 313 | 4 | 62×64 px (0.97×1.00 u) | 1.01×1.03 u |
| 5 | `cliffs_layered_05_0002_a` | 240 | 4 | 65×167 px (1.02×2.61 u) | 1.03×2.49 u |
| 6 | `cliffs_layered_05_0000_a` | 240 | 4 | 43×71 px (0.67×1.11 u) | 0.66×1.07 u |
| 7 | `cd_wall_01` | 234 | 19 | 115×173 px (1.80×2.70 u) | 1.62×2.78 u |
| 8 | `wall_07_0003_01` | 196 | 14 | 103×158 px (1.61×2.47 u) | 1.61×2.53 u |
| 9 | `wall_08_0003_01` | 188 | 7 | 81×152 px (1.27×2.38 u) | 1.34×2.38 u |
| 10 | `wall_07_0001_03` | 186 | 13 | 103×158 px (1.61×2.47 u) | 1.63×2.55 u |
| 11 | `wall_08_0001_03` | 171 | 7 | 71×146 px (1.11×2.28 u) | 1.17×2.28 u |
| 12 | `wall_black_l` | 170 | 19 | 44×126 px (0.69×1.97 u) | 0.69×1.97 u |
| 13 | `wall_08_0002_02` | 170 | 7 | 81×152 px (1.27×2.38 u) | 1.32×2.38 u |
| 14 | `wall_08_0000_04` | 143 | 6 | 81×152 px (1.27×2.38 u) | 1.40×2.40 u |
| 15 | `Mines_Layered_0021_a` | 135 | 18 | 512×258 px (9.89×4.98 u) | 4.84×4.97 u |

### Ceilings and roofs

262 pictures, 2012 placements. Top 15:

| # | picture | uses | rooms | native | placed (median) |
|---|---|---:|---:|---|---|
| 1 | `roof_03` | 469 | 26 | 216×68 px (3.38×1.06 u) | 3.32×1.06 u |
| 2 | `cd_archbase_01` | 143 | 23 | 110×45 px (1.72×0.70 u) | 1.72×0.70 u |
| 3 | `black_solid` | 105 | 19 | 32×32 px (0.53×0.53 u) | 1.06×1.79 u |
| 4 | `roof_FG_rock_08_0002_04` | 66 | 15 | 259×279 px (4.05×4.36 u) | 3.96×4.09 u |
| 5 | `roof_FG_rock_08_0001_05` | 59 | 14 | 157×279 px (2.45×4.36 u) | 2.29×3.54 u |
| 6 | `level_tile` | 56 | 56 | 64×64 px (1.00×1.00 u) | 112.50×20.00 u |
| 7 | `roof_FG_rock_08_0004_02` | 47 | 13 | 221×279 px (3.45×4.36 u) | 3.31×3.82 u |
| 8 | `Mines_Layered_0021_a` | 37 | 15 | 512×258 px (9.89×4.98 u) | 6.00×7.21 u |
| 9 | `town_grave_cross_bits_01_0011_Color-Balance-1-copy-11` | 28 | 3 | 225×147 px (3.52×2.30 u) | 4.30×2.85 u |
| 10 | `cliffs_layered_07_0005_a` | 27 | 4 | 147×103 px (2.30×1.61 u) | 2.06×1.62 u |
| 11 | `roof_FG_rock_08_0000_06` | 27 | 10 | 133×279 px (2.08×4.36 u) | 1.87×2.80 u |
| 12 | `cd_archway_01` | 23 | 8 | 236×143 px (3.69×2.23 u) | 3.68×2.24 u |
| 13 | `roof_02` | 21 | 5 | 181×64 px (2.83×1.00 u) | 2.83×1.00 u |
| 14 | `roof_01` | 21 | 8 | 116×57 px (1.81×0.89 u) | 1.81×0.89 u |
| 15 | `fungd_arch_back_02` | 18 | 5 | 252×218 px (3.94×3.41 u) | 3.94×3.40 u |

## Greenpath

### Floors

180 pictures, 3829 placements. Top 15:

| # | picture | uses | rooms | native | placed (median) |
|---|---|---:|---:|---|---|
| 1 | `fung_floor1_0002_Layer-0` | 1138 | 31 | 206×54 px (3.22×0.84 u) | 3.22×0.84 u |
| 2 | `simple_grass0000` | 892 | 33 | 183×160 px (2.86×2.50 u) | 2.98×2.05 u |
| 3 | `grass_02_idle0000` | 147 | 27 | 105×135 px (1.64×2.11 u) | 1.64×2.11 u |
| 4 | `fung_new_0133_Layer-236` | 146 | 29 | 361×217 px (5.64×3.39 u) | 5.39×5.43 u |
| 5 | `grass_03_idle0000` | 128 | 30 | 61×149 px (0.95×2.33 u) | 0.96×2.32 u |
| 6 | `fung_new_0127_02` | 109 | 24 | 235×131 px (3.67×2.05 u) | 3.72×2.58 u |
| 7 | `grass_01_idle0000` | 91 | 24 | 133×155 px (2.08×2.42 u) | 2.08×2.48 u |
| 8 | `spikes0001` | 70 | 4 | 139×105 px (2.17×1.64 u) | 2.18×1.64 u |
| 9 | `fung_new_0132_Layer-237` | 62 | 18 | 107×128 px (2.36×2.83 u) | 2.51×2.65 u |
| 10 | `highway_01_layered_0003_Layer-0` | 53 | 9 | 275×47 px (4.30×0.73 u) | 4.24×0.74 u |
| 11 | `fung_new_0128_01` | 44 | 18 | 210×120 px (3.28×1.88 u) | 3.66×2.88 u |
| 12 | `fung_floor_03` | 41 | 14 | 106×46 px (1.66×0.72 u) | 1.66×0.76 u |
| 13 | `fung_floor1_0001_Layer-2` | 37 | 13 | 211×58 px (3.30×0.91 u) | 3.30×0.90 u |
| 14 | `fung_new_0134_Layer-235` | 35 | 2 | 129×205 px (2.02×3.20 u) | 1.86×2.94 u |
| 15 | `highway_02_layered_0003_01` | 34 | 7 | 94×33 px (1.47×0.52 u) | 1.49×0.60 u |

### Walls

245 pictures, 6955 placements. Top 15:

| # | picture | uses | rooms | native | placed (median) |
|---|---|---:|---:|---|---|
| 1 | `fung_new_0133_Layer-236` | 1161 | 31 | 361×217 px (5.64×3.39 u) | 4.93×4.91 u |
| 2 | `fungd_wall_rock_03_0003_a` | 588 | 20 | 80×159 px (1.25×2.48 u) | 1.32×2.52 u |
| 3 | `fungd_wall_rock_03_0002_a` | 562 | 20 | 64×116 px (1.00×1.81 u) | 1.05×1.84 u |
| 4 | `fung_floor1_0002_Layer-0` | 334 | 25 | 206×54 px (3.22×0.84 u) | 0.94×3.16 u |
| 5 | `fung_new_0127_02` | 312 | 27 | 235×131 px (3.67×2.05 u) | 3.36×2.93 u |
| 6 | `fung_FG_hanging_01` | 305 | 32 | 173×217 px (2.70×3.39 u) | 2.62×5.26 u |
| 7 | `fung_floor1_0001_Layer-2` | 276 | 23 | 211×58 px (3.30×0.91 u) | 1.02×3.19 u |
| 8 | `fungd_wall_rock_03_0001_a` | 272 | 19 | 59×97 px (0.92×1.52 u) | 1.01×1.57 u |
| 9 | `fungd_wall_rock_03_0000_a` | 271 | 18 | 61×99 px (0.95×1.55 u) | 1.02×1.59 u |
| 10 | `fung_new_0128_01` | 232 | 26 | 210×120 px (3.28×1.88 u) | 3.53×3.52 u |
| 11 | `fung_new_0126_03` | 169 | 16 | 205×165 px (3.20×2.58 u) | 2.94×2.89 u |
| 12 | `fung_new_0132_Layer-237` | 144 | 19 | 107×128 px (2.36×2.83 u) | 2.52×2.60 u |
| 13 | `stagdoor_0003_Color-Balance-1-copy-15` | 124 | 10 | 96×206 px (1.50×3.22 u) | 1.56×2.37 u |
| 14 | `simple_grass0000` | 72 | 22 | 183×160 px (2.86×2.50 u) | 3.49×2.73 u |
| 15 | `fungd_floor_rock_03_0002_a` | 66 | 16 | 92×127 px (1.44×1.98 u) | 1.44×1.98 u |

### Ceilings and roofs

159 pictures, 1830 placements. Top 15:

| # | picture | uses | rooms | native | placed (median) |
|---|---|---:|---:|---|---|
| 1 | `fung_FG_hanging_01` | 169 | 23 | 173×217 px (2.70×3.39 u) | 2.40×3.02 u |
| 2 | `fung_vine_cut000` | 143 | 25 | 214×241 px (3.34×3.77 u) | 3.28×5.06 u |
| 3 | `fung_new_0133_Layer-236` | 123 | 27 | 361×217 px (5.64×3.39 u) | 5.27×5.49 u |
| 4 | `fung_new_0127_02` | 103 | 21 | 235×131 px (3.67×2.05 u) | 3.66×2.80 u |
| 5 | `cd_archbase_01` | 88 | 14 | 110×45 px (1.72×0.70 u) | 1.72×0.70 u |
| 6 | `fungd_roof_vine_01_0003_a` | 76 | 17 | 137×138 px (2.14×2.16 u) | 2.14×2.16 u |
| 7 | `fungd_roof_vine_02_0005_a` | 63 | 17 | 96×158 px (1.50×2.47 u) | 1.50×2.46 u |
| 8 | `fung_floor1_0002_Layer-0` | 54 | 10 | 206×54 px (3.22×0.84 u) | 3.24×0.93 u |
| 9 | `fungd_roof_vine_01_0005_a` | 50 | 19 | 253×162 px (3.95×2.53 u) | 4.06×2.64 u |
| 10 | `fungd_roof_vine_02_0003_a` | 44 | 16 | 228×187 px (3.56×2.92 u) | 3.56×2.92 u |
| 11 | `fung_new_0128_01` | 39 | 16 | 210×120 px (3.28×1.88 u) | 3.71×3.16 u |
| 12 | `greenpath_black_solid` | 36 | 13 | 32×32 px (0.53×0.53 u) | 1.08×1.62 u |
| 13 | `fungd_roof_vine_02_0001_a` | 36 | 13 | 51×48 px (0.80×0.75 u) | 0.80×0.75 u |
| 14 | `fung_mid_bush` | 33 | 16 | 330×316 px (5.16×4.94 u) | 6.96×6.80 u |
| 15 | `fung_new_0132_Layer-237` | 30 | 14 | 107×128 px (2.36×2.83 u) | 2.47×2.64 u |

## Fog Canyon

### Floors

116 pictures, 835 placements. Top 15:

| # | picture | uses | rooms | native | placed (median) |
|---|---|---:|---:|---|---|
| 1 | `fung_floor1_0002_Layer-0` | 238 | 11 | 206×54 px (3.22×0.84 u) | 3.22×0.85 u |
| 2 | `simple_grass0000` | 130 | 9 | 183×160 px (2.86×2.50 u) | 3.17×2.38 u |
| 3 | `fung_new_0133_Layer-236` | 48 | 12 | 361×217 px (5.64×3.39 u) | 5.26×5.43 u |
| 4 | `fung_new_0134_Layer-235` | 35 | 4 | 129×205 px (2.02×3.20 u) | 2.02×3.20 u |
| 5 | `FC_set__0014_3` | 34 | 1 | 191×55 px (2.98×0.86 u) | 2.98×0.90 u |
| 6 | `fungd_floor_03_0002_a` | 32 | 2 | 272×36 px (4.25×0.56 u) | 4.23×0.56 u |
| 7 | `fung_new_0127_02` | 22 | 7 | 235×131 px (3.67×2.05 u) | 3.92×2.57 u |
| 8 | `fungd_rock_05_0002_a` | 11 | 5 | 271×124 px (4.23×1.94 u) | 5.00×3.97 u |
| 9 | `grass_03_idle0000` | 11 | 2 | 61×149 px (0.95×2.33 u) | 0.96×2.32 u |
| 10 | `fungd_rock_06_0004_a` | 10 | 5 | 160×108 px (2.50×1.69 u) | 2.71×2.06 u |
| 11 | `fungd_rock_06_0003_a` | 10 | 4 | 193×109 px (3.02×1.70 u) | 3.71×2.44 u |
| 12 | `level_tile` | 10 | 10 | 64×64 px (1.00×1.00 u) | 127.50×20.00 u |
| 13 | `grass_01_idle0000` | 9 | 6 | 133×155 px (2.08×2.42 u) | 2.08×2.42 u |
| 14 | `fung_acid_BG_04_0002_a` | 8 | 3 | 136×246 px (2.12×3.84 u) | 3.05×3.51 u |
| 15 | `fungd_rock_05_0003_a` | 7 | 4 | 214×98 px (3.34×1.53 u) | 4.14×2.30 u |

### Walls

160 pictures, 1853 placements. Top 15:

| # | picture | uses | rooms | native | placed (median) |
|---|---|---:|---:|---|---|
| 1 | `fung_new_0133_Layer-236` | 351 | 12 | 361×217 px (5.64×3.39 u) | 4.91×5.11 u |
| 2 | `fung_floor1_0002_Layer-0` | 247 | 11 | 206×54 px (3.22×0.84 u) | 0.97×3.03 u |
| 3 | `fung_floor1_0001_Layer-2` | 176 | 9 | 211×58 px (3.30×0.91 u) | 1.03×3.05 u |
| 4 | `fung_new_0127_02` | 77 | 9 | 235×131 px (3.67×2.05 u) | 3.52×3.32 u |
| 5 | `fung_FG_hanging_01` | 77 | 11 | 173×217 px (2.70×3.39 u) | 2.28×5.70 u |
| 6 | `fungd_rock_06_0003_a` | 53 | 7 | 193×109 px (3.02×1.70 u) | 3.27×3.45 u |
| 7 | `fungd_rock_06_0004_a` | 48 | 6 | 160×108 px (2.50×1.69 u) | 3.00×2.97 u |
| 8 | `FC_set__0013_ee` | 46 | 1 | 178×86 px (2.78×1.34 u) | 1.98×3.24 u |
| 9 | `FC_set__0014_3` | 43 | 1 | 191×55 px (2.98×0.86 u) | 0.96×3.01 u |
| 10 | `fung_new_0128_01` | 42 | 6 | 210×120 px (3.28×1.88 u) | 3.37×3.40 u |
| 11 | `fung_new_0126_03` | 35 | 5 | 205×165 px (3.20×2.58 u) | 3.79×3.77 u |
| 12 | `FC_set__0012_1` | 34 | 1 | 186×73 px (2.91×1.14 u) | 1.65×2.99 u |
| 13 | `fungd_rock_05_0001_a` | 29 | 8 | 325×146 px (5.08×2.28 u) | 5.09×5.28 u |
| 14 | `fungd_rock_05_0003_a` | 28 | 6 | 214×98 px (3.34×1.53 u) | 3.06×3.53 u |
| 15 | `fungd_rock_06_0002_a` | 19 | 5 | 349×98 px (5.45×1.53 u) | 3.70×5.71 u |

### Ceilings and roofs

96 pictures, 444 placements. Top 15:

| # | picture | uses | rooms | native | placed (median) |
|---|---|---:|---:|---|---|
| 1 | `FC_set__0014_3` | 29 | 1 | 191×55 px (2.98×0.86 u) | 3.00×1.25 u |
| 2 | `fung_new_0133_Layer-236` | 28 | 11 | 361×217 px (5.64×3.39 u) | 5.33×6.06 u |
| 3 | `fung_vine_cut000` | 22 | 7 | 214×241 px (3.34×3.77 u) | 3.60×5.62 u |
| 4 | `fung_new_0127_02` | 20 | 6 | 235×131 px (3.67×2.05 u) | 3.39×3.34 u |
| 5 | `cd_archbase_01` | 20 | 5 | 110×45 px (1.72×0.70 u) | 1.72×0.70 u |
| 6 | `fung_FG_hanging_01` | 20 | 6 | 173×217 px (2.70×3.39 u) | 2.70×3.39 u |
| 7 | `fungd_rock_06_0003_a` | 18 | 6 | 193×109 px (3.02×1.70 u) | 3.22×3.34 u |
| 8 | `fungd_rock_05_0003_a` | 18 | 7 | 214×98 px (3.34×1.53 u) | 3.58×1.84 u |
| 9 | `fungd_roof_vine_02_0005_a` | 18 | 7 | 96×158 px (1.50×2.47 u) | 1.64×2.49 u |
| 10 | `roof_03` | 17 | 1 | 216×68 px (3.38×1.06 u) | 3.38×1.06 u |
| 11 | `fungd_roof_vine_02_0003_a` | 12 | 6 | 228×187 px (3.56×2.92 u) | 3.92×2.92 u |
| 12 | `fung_big_roof_0001_a` | 11 | 5 | 717×529 px (11.20×8.27 u) | 12.83×8.98 u |
| 13 | `fungd_rock_06_0004_a` | 9 | 4 | 160×108 px (2.50×1.69 u) | 2.69×2.34 u |
| 14 | `fungd_roof_vine_01_0003_a` | 9 | 6 | 137×138 px (2.14×2.16 u) | 2.14×2.16 u |
| 15 | `fungd_roof_vine_02_0000_a` | 8 | 4 | 102×61 px (1.59×0.95 u) | 1.79×0.98 u |

## Reading the tops

- Crossroads floors are led by the thin edge strip `floor_stone_01` (406). Grass, corpse candles, and spikes also sit on the walkable top, so they share this list. `level_tile` is a 1×1 u helper stretched across the room (median placed about 110×20 u on floors); it is not a scenery picture to copy.
- Crossroads walls are the `wall_07` / `wall_08` / `wall_01` edge strips, then Cliffs wall pieces and `cd_wall_01`. Roofs are led by `roof_03` (469).
- Greenpath floors are mostly grass: `fung_floor1_0002_Layer-0` (1138) and `simple_grass0000` (892), then the idle grass tufts. That matches the mapping rule that Greenpath floors are grass, not rock.
- Greenpath walls are led by the moss mat `fung_new_0133_Layer-236` (also high on floors and roofs — it is used as a broad filler) and then the `fungd_wall_rock_03_*` edge strips.
- Fog Canyon's own rooms still contain a lot of Greenpath floor and moss art. The Fog Canyon floor-edge strip `FC_set__0014_3` is 5th among floors (34 uses, 2.98×0.86 u native).

