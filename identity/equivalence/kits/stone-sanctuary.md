# Sub-area kit: Stone Sanctuary / No Eyes temple (Greenpath style)

- **Rooms (3):** `Fungus1_34` (exterior approach & temple entrance), `Fungus1_35` (dark interior multi-tier temple hall & No Eyes monument), `Fungus1_36` (inner sunlit Mask Shard altar room).
- **Shots & renders inspected:** In-game shots [Fungus1_34.png](../../../shots/Fungus1_34.png), [Fungus1_35.png](../../../shots/Fungus1_35.png), [Fungus1_36.png](../../../shots/Fungus1_36.png) (dark unlit/lantern gameplay lighting); full-visibility room renders [Fungus1_34.png](../../data/rooms/Fungus1_34.png), [Fungus1_35.png](../../data/rooms/Fungus1_35.png), [Fungus1_36.png](../../data/rooms/Fungus1_36.png); plus sprite crops from all 3 rooms.
- **Role in equivalences:** Greenpath's **unique sacred temple landmark material** — the **explicit target kit for Black Egg Temple → Greenpath** (`TASKS.md` T-082 / user rule: *"the Black Egg Temple goes to No Eyes temple material"*). Like `teachers-archives.md` in Fog Canyon, reserve the hero No Eyes temple shell, arched-bay backwalls, weeping statues, and altar plinth for Black Egg Temple and sacred monument interiors; ordinary Greenpath rooms use `wild-greenpath.md` (and `queens-gardens.md` where full non-wooden stone rooms/roofs are needed).

## Sprites by taxonomy leaf

### Architecture > Landmarks > No Eyes temple (hero exterior, interior halls & mourning statues)
- **Exterior temple facade (`Fungus1_34`):**
  - `No_eyes_temple_0000_6` (`19.5×10.76`, `z=1.02`): moss-draped sculpted dark stone arched entrance temple shell shaped in flowing hooded folds over a tall arched doorway.
  - `No_eyes_temple_0001_5` (`6.02×11.72`, `z=3.48`): dark blurred arched doorway recess backing behind the temple entrance.
- **Interior temple monumental walls (`Fungus1_35`):**
  - `fungus_temple_backwall_small` (4×, `21.84×8.7`, `z=15.88`): wide horizontal band of dark carved stone arched-lancet bays pierced by narrow vertical slits, stacked in tiers across the background of the sanctuary hall.
  - `back_mid_wall_no_eyes_temple` (3×, `18.91×28.68`, `z=20.67`): tall dark rectangular grid-paneled carved stone interior backdrop wall pierced with rows of narrow vertical window slits.
- **Weeping stone statues & inner altar (`Fungus1_34/35/36`):**
  - `No_eyes_temple_0005_1` (14× across all 3 rooms: 7 in `34`, 5 in `35`, 2 in `36`, `2.66×5.02`, `z=-5.97..+7.69`, 5 solid): carved hollow-eyed hooded weeping stone figure statue with dark tear streaks lining approaches, galleries, and the altar; hidden smashed states `No_eyes_temple_0004_2` (4×) and `No_eyes_temple_0003_3` (1×).
  - `no_eyes_plinth` (1× in `Fungus1_36`, `4.74×2.26`, `z=0.12`): wide stepped dark carved stone altar plinth flanked by dark leafy moss clusters, backing the Mask Shard shrine.

### Architecture > Supports > Pillars and columns / Built stone niches / Fences
- **Carved dark temple columns (`Fungus1_35/36`):**
  - `fung_new_0123_Layer-244` (16×: 15 in `35`, 1 in `36`, `4.24×14.73`, `z=-0.12..+12.12`): tall banded dark carved stone structural temple column with mid-shaft collar molding.
  - `fung_new_0122_Layer-245` (9× in `35`, `3.44×6.08`, `z=-0.14..+4.03`): stepped dark carved stone column section with solid black shadow return.
  - `fung_new_0124_Layer-243` (4×: 3 in `36`, 1 in `35`, `4.53×7.88`, `z=-0.06..+2.08`, 2 solid): wide cracked stepped carved stone column pedestal base.
- **Arched-slit stone temple wall panels (`fung_stone_wall_set`, heavy in `Fungus1_35`):**
  - `fung_new_0139_Layer-230` (29× across all 3 rooms, `4.75×5.7`, `z=1.86`): recessed arched-slit dark stone wall bay.
  - `stone_wall_mid` (19×, `2.74×5.36`, `z=1.24`): flared dark carved stone pilaster divider between niches.
  - `fung_new_0140_Layer-228` (6×), `fung_new_0138_Layer-231` (6× curved jamb), `fung_new_0137_Layer-232` (3× ivy-overgrown recessed niche).
- **Wrought-iron shrine screen (`Fungus1_36`):**
  - `fung_fence_02` (2×, `1.58×4.16`, `z=0.49`): ornate spear-tipped wrought-iron scrollwork screen panels paired directly behind `no_eyes_plinth`.

### Terrain > Floors / Walls / Ceilings / Distant land
- **Carved stone built floor lintels & stepping slabs (workhorse interior platforms):**
  - `fung_new_0136_Layer-233` (94×: 88 in `35`, 6 in `36`, `3.82×0.84`, `z=-0.06`): long flat dark beveled carved stone lintel slab capping interior floors and suspended stone platforms.
  - `fung_new_0135_Layer-234` (16× in `34`, `4.92×1.06`, `z=-0.07`): longer carved dark stone plinth/lintel strip along the temple approach.
  - `fung_new_0136_Layer-2332` (7× in `35`, `2.16×1.1`, `z=-0.05`): compact rectangular carved dark stone stepping platform block.
- **Natural mossy floor strips (approach & edges):** `fung_floor1_0002_Layer-0` (62×), `fung_floor1_0001_Layer-2` (44×), `fung_floor_03` (19×), `fung_floor1_0000_Layer-1` (6×).
- **Built stone walls & mossy cave ceilings:**
  - `fungus_stone_short_wall` (11× in `35`, `1.3×3.7`, `z=-0.08`): vertical dark carved stone wall-edge slab block lining solid temple masonry walls.
  - `fung_big_roof_0001_a` (26×), `0000_a` (9×), `0002_a` (2×), `0003_a` (1×); `fung_new_0084_c` (3×), `0083_c` (2×), `0085_c` (2×) (`back_rocks_03` in `36`).
- **Distant backdrops:** `BG_bush_set` (7×, `z=15.3`), `fung_BG_v08` (7×, `z=25.1`).

### Hazards & Props > Spike banks / Shrines and totems / Remains / Collectibles
- **Dense metallic spike beds (dominant Stone Sanctuary hazard, no thorns!):**
  - `spikes0001` (97×: 78 in `35`, 19 in `34`, `2.16×1.64`, `z=-0.32`), `spikes0000` (14×), `spikes0002` (1×): cold steel-grey/lavender-tinted jagged iron spike beds lining floor pits, walls, and platform undersides.
  - `cd_spikes_BG` (9× in `34`, `7.56×2.34`, `z=3.1`): wide dark silhouetted background spike bank adding depth behind spike pits.
- **Hero sanctuary monument (`Fungus1_35`):**
  - `ghost_shrines_0013_no-eyes` (`15.9×8.44`, `z=0.5`): massive cracked dark blue-slate carved hooded stone monument of No Eyes resting at the bottom center of the sanctuary hall.
- **Slumped mossy bug remains (`Fungus1_35` floor & ledges — signature ossuary dressing):**
  - `ghost_shrines_0007_bug_corpse_04` (6× pure-black silhouetted foreground horned husk, `z=-2.04`), `ghost_shrines_0004_bug_corpse_01` (5× small slumped green-shelled husk), `ghost_shrines_0006_bug_corpse_03` (4× horned hunched corpse), `ghost_shrines_0005_bug_corpse_02` (3× small hollow-eyed green shell), `ghost_shrines_0008_bug_corpse_05` (3× outstretched pale-masked horned corpse).
- **Inner altar reward (`Fungus1_36`):** `Heart_piece_02` / `Heart_Piece_01/03` + `WhiteWave_01` (Mask Shard pickup).

### Plants > Bushes / Hanging growth / Climbing ivy
- **Heavy dark moss clumps & hanging curtains:** `fung_new_0133_Layer-236` (416× across all 3 rooms — edges every temple stone block and platform!), `fung_FG_hanging_01` (153×), `fung_vine_cut000` (32× cuttable), `fungd_vine_01_0000/0001_a` & `fungd_vine_02_0000..0003` (9× each in `35`), `fung_new_0127_02` (7×), `fung_new_0128_01` (1×).
- **Floor grass & broad climbing ivy:** `simple_grass0000` (85×), `grass_03_idle0000` (11×), `grass_01_idle0000` (8×); broad dark-green climbing ivy leaves `ruins_resting_extra_bits_0017_v5`..`0021_v1` (2× each in `36` framing the shaft).

### Rendering > Fog and mist / Glows / Solid fills & Masks
- `greenpath_fog` (12×), `water_fog` (1×), `light_effect_v02` (8×), `cd_room_beam_glow` (4×: dramatic pale shafts in `Fungus1_35` and directly over the `Fungus1_36` altar), `white_light` (4×), `mask_beam` (1× secret reveal in `36`), `greenpath_black_solid` (27×), `level_tile` (12×).

## How pieces stack in the real rooms
1. **Exterior sanctuary approach (`Fungus1_34.png`):**
   - Low mossy tunnel carpeted in iron spikes (`spikes0001`, `cd_spikes_BG`) and moss-capped stone plinths (`fung_new_0135_Layer-234`, `fung_floor1_*`), framed overhead by dense black hanging curtains (`fung_FG_hanging_01`, `fung_big_roof_*`) and guarded by weeping statues (`No_eyes_temple_0005_1`). At the right end rises the monumental hooded arched entrance facade (`No_eyes_temple_0000_6` backed by dark `No_eyes_temple_0001_5`) flanked by two weeping statues.
2. **Dark interior temple nave (`Fungus1_35.png`):**
   - **Far background (`z ≈ 15..21`):** Stacked horizontal tiers of arched-bay carved stone walls (`fungus_temple_backwall_small`) and tall slit-windowed stone grid walls (`back_mid_wall_no_eyes_temple`) fading into cold dark slate-teal mist (`greenpath_fog`).
   - **Near background (`z ≈ 0.5..5`):** Multi-storey colonnades built from tall banded columns (`fung_new_0123/0122/0124`) alternating with arched-slit stone wall niches (`fung_new_0139/0137/0140`, `stone_wall_mid`), with the giant cracked hooded statue (`ghost_shrines_0013_no-eyes`) anchored at bottom center amid weeping statues (`No_eyes_temple_0005_1`).
   - **Play layer (`z ≈ -0.4..+0.2`):** Solid black wall masses edged by `fungus_stone_short_wall` and capped by flat carved stone lintel slabs (`fung_new_0136_Layer-233`, `0136_Layer-2332`), thickly rimmed with speckled moss (`fung_new_0133_Layer-236`), iron spike strips (`spikes0001`/`0000`), and slumped dead bug husks (`ghost_shrines_0004..0008`).
   - **Foreground (`z ≈ -1..-16`):** Heavy black hanging vine curtains (`fung_FG_hanging_01`, `fung_vine_cut000`, `fungd_vine_*`) and silhouetted bug corpses (`ghost_shrines_0007`).
3. **Inner sunlit shrine (`Fungus1_36.png`):**
   - A tall narrow vertical shaft illuminated by a dramatic pale beam (`cd_room_beam_glow`) falling through `fung_FG_hanging_01` onto the stepped altar (`no_eyes_plinth`) backed by paired wrought-iron grilles (`fung_fence_02`), flanked by a weeping statue (`No_eyes_temple_0005_1`), stone column pedestals (`fung_new_0124_Layer-243`), and broad ivy (`ruins_resting_extra_bits_0017..0021`).

## Colour and tone range
- **Stonework & carved monuments:** Austere, sombre **deep slate-teal and cold moss-charcoal** (`#2c4440`–`#4e6860` carved stone edges on `No_eyes_temple_*`, `fung_new_0122..0124`, `fung_new_0136`, and `fungus_temple_backwall_small`; `#101c1c`–`#1a2c2a` recessed bays; `#3e565e` cooler blue-grey stone on `ghost_shrines_0013_no-eyes`) — noticeably colder, darker, and grimmer than sunny emerald wild Greenpath.
- **Moss & accent specks:** Dark pine-green moss cushions (`#12241c`) pinpricked with muted **pale sage-mint (`#82d896`) and dusky violet (`#6c5c94`)** specks, plus cool **steel-lavender** glint on iron spikes (`spikes0000..0002`) and pale greenish-ivory masks on fallen husks (`ghost_shrines_0004..0008`).
- **Lighting:** Intentionally pitch-dark in gameplay (dark-room vignette requiring Lumafly Lantern in `Fungus1_34`/`35`), broken only by cold pale-sage vertical light shafts (`cd_room_beam_glow` in `Fungus1_36`).

## What this kit LACKS
- **No lamps, glowing globes, braziers, or lanterns:** Stone Sanctuary is deliberately unlit; any illuminated temple fixture needed inside a Black Egg Temple adaptation must either rely on `cd_room_beam_glow` shafts or borrow Greenpath streetlamps (`fung_new_0063/0064`) / Queen's Gardens fixtures sparingly.
- **No wood of any kind** (matches the Greenpath no-wood rule 100%: strictly carved dark stone + wrought iron + moss).
- **No chains, ropes, hanging banners, bells, or mechanical devices:** For Black Egg Temple chains/seals (`Hollow_Knight_chain*`, bells/vessels), pair Stone Sanctuary carved stone with wrought-iron details or custom-composed Greenpath stone/vine equivalents.
- **No acid pools, water, thorn briars, breakable reed stalks, or benches:** Hazards here are strictly metallic iron spikes (`spikes0000..0002`), not thorns or acid; no rest bench exists in Stone Sanctuary.
- **No wide open arches, vaulted glass domes, or bright windows:** Openings are exclusively narrow carved vertical lancet slits (`fungus_temple_backwall_small`, `back_mid_wall_no_eyes_temple`, `fung_new_0139_Layer-230`) plus the single sculpted exterior doorway (`No_eyes_temple_0000_6`).
