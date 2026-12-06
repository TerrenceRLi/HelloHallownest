# Sub-area kit: Sheo's hut (Greenpath style)

- **Rooms (2):** `Fungus1_15` (thorny briar platforming gauntlet & Sheo's hut exterior), `Room_nailmaster_02` (Nailmaster Sheo's artist studio interior).
- **In-game shots inspected:** [Fungus1_15.png](../../../shots/Fungus1_15.png), [Room_nailmaster_02.png](../../../shots/Room_nailmaster_02.png); plus sprite crops of all unique exterior, thorn, and interior studio sprites. (Note: the static render [Room_nailmaster_02.png](../../data/rooms/Room_nailmaster_02.png) is occluded by a hidden `black_solid` plate at `z=-4.0`; sprite crops + in-game shot show the full interior.)
- **Role in equivalences:** Greenpath's **thorn-briar gauntlet + hermit shell-hut & artist studio kit**. Two distinct uses in `Crossroads -> Greenpath`:
  1. **Thorn briar hazard & background thorn-pillar set (`Fungus1_15`)** — dense coral-tipped thorny vines and colossal background thorn columns (shared with Queen's Gardens border rooms).
  2. **Hermit curved-shell hut exterior & studio interior** — useful only for specialized hermit/shop/workshop rooms (e.g. Salubra's hut or Sly's shop if adapted), NOT general Greenpath architecture. **User rule reminder ("no wood in Greenpath; planks/braces OK"):** Sheo's exterior shell (`nailmaster_fung_hut_01/02`) is curved ribbed teal-slate shell/chitin wrapped in thorny vines (not wood), whereas studio props (`painting_01` easel, `modelling_table`) are bespoke craftsman furnishings — never spread wooden furniture or timber hut walls into ordinary Greenpath rooms.

## Sprites by taxonomy leaf

### Architecture > Landmarks > Sheo's hut (exterior ribbed-shell hut & interior studio shell)
- **Exterior hut facade & bench canopy (`Fungus1_15`):**
  - `nailmaster_fung_hut_02` (`19.19×10.74`, `z=1.83`): wide domed curved-rib dark teal-slate shell exterior thickly wrapped in thorny vines.
  - `nailmaster_fung_hut_01` (`9.17×9.55`, `z=1.03`): tall arched ribbed shell doorway facade flanked by twin sweeping curved horn-ribs.
  - `nailmaster_hut_EXT_0001_2` (`3.48×4.3`, `z=2.61`): dark shredded vertical reed/cloth doorway curtain; `nailmaster_hut_EXT_0001_3` (`9.4×9.12`, `z=3.9`): blurred cool blue-grey recessed arched doorway backing.
  - `nailmaster_benches_0003_1` (`5.98×5.0`, `z=0.58`): curved horn-ribbed shelter frame holding a stretched dark tattered cloth awning over the outdoor bench.
- **Interior studio enclosure (`Room_nailmaster_02` — shared Nailmaster hut architecture):**
  - `nailmaster_hut_01_0004_room_FG` (`41.62×20.28`, `z=-0.05`, solid): complete arched dark interior hut frame pierced by a circular leaded-glass roof oculus skylight.
  - `nailmaster_hut_01_0007_roof_01` (`43.44×9.5`, `z=2.56`): huge double-vaulted draped dark plum-black cloth interior ceiling canopy.
  - `nailmaster_hut_01_0002_a` (`35.34×10.38`, `z=3.82`): wide dark vertically ribbed interior studio back wall lined with hanging fabrics and tools.
  - `nailmaster_hut_01_0005_door_left` (`6.6×11.62`, `z=0.71`) & `nailmaster_hut_01_0010_right` (`5.3×8.74`, `z=1.28`): bundled vertical dark curved jamb/corner columns framing the left doorway and right wall.
  - `nailmaster_hut_01_0001_floor` (`42.5×2.72`, `z=-0.26`) & `nail_cliff_bench_room1` (`12.0×1.38`, `z=-0.07`): flat dark interior floor strips.

### Plants > Thorns & Terrain > Distant land (the thorn-briar gauntlet in `Fungus1_15`)
- **Play-layer & near-edge coral-tipped barbed briars:**
  - `fungd_spikes_09_FG` (44×, `13.39×9.32`, `z=-2.26` foreground/overhead thorny arches), `fungd_spikes_08` (26×, `8.33×11.86`, `z=3.79` tall vertical near-BG briar tangles), `fungd_spikes_01` (24× horizontal thorn bed), `fungd_spikes_02` (22× curved thorn strip), `fungd_spikes_05` (20× corner thorn curl), `fungd_spikes_06` (15× arching thicket), `fungd_spikes_03` (5× C-hooked corner cluster), `fungd_spikes_07` (5× vertical wall strip), `fungd_spikes_04` (1× wide arched bed).
  - Pure-black backing thorn silhouettes: `fungd_spike_sil_03` (10×), `fungd_spike_sil_02` (9×), `fungd_spike_sil_04` (4×); interior silhouetted foreground briars `Nailmaster_FG_thorns` (6× in `Room_nailmaster_02`).
- **Colossal background thorn-briar pillars & ridges (`Fungus1_15`):**
  - `fungd_spikes_0_0000_e` (7×, `9.8×18.4`), `0001_d` (7×, `12.2×30.4`), `0002_c` (7×, `12.7×11.0`), `0003_b` (7×, `17.9×32.7`), `0004_a` (7×, `11.2×9.6`): towering gnarled vertical thorny briar columns forming the misty forest backdrop (`z=18..29`).
  - `fungd_spike_13` (6× vertical near-BG thorn column, `z=3.1`), `Spike_BGs_0002_Layer-35` (4×, `z=36.8`) & `Spike_BGs_0004_Layer-37` (3×, `z=49.6`) distant hazy thorny cavern ridges.

### Shared wild Greenpath terrain & plants (`Fungus1_15`)
- **Floors, cliffs & rocks:** `fung_floor1_0002_Layer-0` (20×), `0001_Layer-2` (18×), `0000_Layer-1` (15×), `fung_floor_03` (10×), `floor_layered_0000..0003_green` (7–9× each), `floor_stone_02` (2×), `fung_plat_float_01` (1×); cliff walls `fungd_wall_rock_03_0000..0003_a` (13–20× each), `fungd_floor_rock_03_0000..0002_a` (4–6× each), `stalactite_01` (1×).
- **Moss, vines, grass & reeds:** `fung_FG_hanging_01` (49×), `fung_new_0133_Layer-236` (42×), `0128_01` (27×), `0127_02` (22×), `0126_03` (15×), `fung_mid_bush` (1×), `simple_grass0000` (26×), `grass_03_idle0000` (6×), `grass_02_idle0000` (3×), `grass_01_idle0000` (2×), `fung_vine_cut000` (7×), `fungd_roof_vine_02_0000..0009_a` (2× each), `fungd_vine_01/02` (2–3×), breakable hollow reeds `fung_new_0065_Layer-293` (5×), `0071_Layer-277` (1×), folded bud `0069_Layer-279` (1×).

### Props > Furnishings & Artist studio clutter (`Room_nailmaster_02` + exterior bench)
- **Bench:** `nailmaster_benches_0002_2` (`4.4×2.18`, solid, outside hut in `Fungus1_15`): dark cloth-draped carved bench under the horned awning.
- **Sheo's painting & sculpting clutter (`Room_nailmaster_02` — studio-specific):**
  - `painting_01` (`6.66×5.72`) + hidden `painting_nailsmith_0001_paint2`: wooden artist easel with painted canvas beside a pale sculpted bug bust on a pedestal.
  - `painting_junk` (2×, `5.41×2.7`): clustered rolled canvases, paint pots, and brushes.
  - `modelling_table` (`5.48×1.24`): low curved-legged dark sculptor's table draped with a mauve cloth.
  - `nailmaster_hut_01_0001_b` (`24.8×2.6`): horizontal lineup of Sheo's painted clay bug sculptures/figurines.
  - `nailmaster_hut_01_0009_back` (`9.44×6.3`): large cracked pale bug-skull/shell dummy mound in the back of the studio.
- **Draped textiles & foreground silhouettes (`Room_nailmaster_02`):**
  - `nailmaster_hut_01_0000_c` (`4.72×5.18` draped dusty-violet studio curtain), `nailmaster_03_cloth` (4× tattered dark crimson-plum ceiling rags).
  - Pure-black foreground framing silhouettes: `Nailmasters_FG_pieces_0004_Layer-54` (7× tattered cloth drapes), `Nailmasters_FG_pieces_0008_Layer-51` (4× hanging U-rope loops), `Nailmasters_FG_pieces_0006_Layer-49` (3× smooth dark floor mound), `Nailmasters_FG_pieces_0001_Layer-45` (2× hanging ornate censer), `nailmaster_hut_01_0006_mid_FG` (2× suspended nails on cords), `Nailmasters_FG_pieces_0009_Layer-52` (1× hanging teardrop weight), `nailmaster_FG_nail` (1× upright nail blade).
- **Exterior pickup base (`Fungus1_15`):** `rancid_egg_standard_base` (3× pale golden-ochre egg cluster base on the lower-left cliff), `WhiteWave_01`, `ground_plink_000`.

### Rendering > Glows / Fog / Solid fills
- `greenpath_fog` (9× in `Fungus1_15`), `nailmaster_hut_01_0002_glow` (1× wide diagonal warm-pale oculus skylight beam inside `Room_nailmaster_02`), `light_effect_v02` (5×), `white_light` (3×), `msk_generic_soft` (1×), `level_tile` (8×), `black_solid` (1× hidden in `Room_nailmaster_02`).

## How pieces stack in the real rooms
1. **Thorny gauntlet & Sheo's hut exterior (`Fungus1_15.png`):**
   - **Far background (`z ≈ 18..51`):** Forest of towering gnarled thorn columns (`fungd_spikes_0_0000..0004`) and distant misty thorn ridges (`Spike_BGs_0002/0004`) glowing softly in cool cyan-teal haze (`greenpath_fog`).
   - **Near background (`z ≈ 1..8`):** At the upper-right clearing sits Sheo's domed curved-shell hut (`nailmaster_fung_hut_02` + twin-horned entrance `nailmaster_fung_hut_01` + shredded reed curtain `nailmaster_hut_EXT_0001_2` + blurred interior backing `0001_3`), paired beside the curved-horn awning (`nailmaster_benches_0003_1`) and cloth-draped bench (`0002_2`), backed everywhere else by sprawling thorn walls (`fungd_spikes_08`, `fungd_spike_13`).
   - **Play layer (`z ≈ -0.6..+0.2`):** Narrow mossy stone pillars and ledges (`fung_floor1_*`, `floor_layered_*_green`, `fungd_wall_rock_03_*`, `fung_plat_float_01`) completely armored on sides, floors, and ceilings with dense coral-red barbed thorn patches (`fungd_spikes_01..07`, backed by `fungd_spike_sil_02..04`).
   - **Foreground (`z ≈ -1..-10`):** Heavy dark hanging moss (`fung_FG_hanging_01`) and large foreground thorny vine arches (`fungd_spikes_09_FG`).
2. **Sheo's artist studio interior (`Room_nailmaster_02.png` + sprite composition):**
   - Enclosed inside the arched oculus shell (`nailmaster_hut_01_0004_room_FG` + double-vaulted dark cloth ceiling `0007_roof_01` + ribbed back wall `0002_a` + corner jambs `0005`/`0010`). A warm-cool skylight beam (`nailmaster_hut_01_0002_glow`) slants down across the draped plum curtains (`0000_c`, `nailmaster_03_cloth`), clay sculpture row (`0001_b`), easel (`painting_01`), sculptor's table (`modelling_table`), and canvas piles (`painting_junk`), all tightly framed in pure-black silhouettes of hanging rags, cords, thorns, censers, and suspended nails (`Nailmasters_FG_pieces_*`, `Nailmaster_FG_thorns`, `nailmaster_hut_01_0006_mid_FG`).

## Colour and tone range
- **Exterior gauntlet (`Fungus1_15.png`):** High-contrast **cool aquamarine-teal mist** (`#288088`–`#58c4c0`) and **deep evergreen-teal briar stems** (`#163a38`–`#285852`) punctured violently by **bright salmon-coral / orange-red thorn spikes** (`#d8685a`–`#f49c88`), with Sheo's shell hut in calm weathered **sage-slate green** (`#3e5e5a`–`#62827c`).
- **Interior studio (`Room_nailmaster_02.png`):** Warm-meets-cool **dusty plum, muted burgundy-violet, and dark slate-indigo** (`#5a4258`–`#8a6a82` curtains & pink-tinted skylight glow on the vaulted cloth canopy; `#1e2432`–`#3a4658` shadowed ribs & sculptures; crisp **ivory-white** accents on sculpted bug masks `painting_01`, `0001_b`, `0009_back`).

## What this kit LACKS
- **No modular stone masonry walls, arches, columns, fences, or carved floors:** The exterior has zero stonework beyond wild Greenpath moss ledges; the hut itself is a single monolithic curved-shell dome (`nailmaster_fung_hut_01/02`) and a single monolithic Nailmaster studio room (`nailmaster_hut_01_0004_room_FG`).
- **No lamps, glowing globes, acid pools, water, or iron spikes:** Hazards are exclusively organic red-tipped thorns (`fungd_spikes_*`); interior lighting is strictly the single oculus skylight beam (`nailmaster_hut_01_0002_glow`).
- **Not a general Greenpath architectural donor:** Studio props (`painting_01`, `modelling_table`, `painting_junk`, `nailmaster_hut_01_0001_b`) belong exclusively to an artist/workshop interior, and wooden furniture pieces must never be repurposed into general Greenpath rooms under the no-wood rule.
