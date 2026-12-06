# T-065 (continued by Claude from 2026-12-03 22:56) · Greenpath drawing-queue reviews

Compared side by side with the original and in-game Greenpath sprites (moss rocks/clumps, Mosskin/Moss Knight/Mossfly, grass/vines);
also the automatic recolour check (luminance correlation < 0.6) and size/outline check.

| Sprite | Compared with | Verdict | Notes |
|---|---|---|---|
| `town_buildings_left_0000_a` | original + fung_*/fungd_* moss rocks | **PASS** | redrawn in mossy stone, dark fills, no recolour |
| `town_buildings_left_0001_a` | original + fung_*/fungd_* moss rocks | **PASS** | redrawn in mossy stone, dark fills, no recolour |
| `town_buildings_left_0002_a` | original + fung_*/fungd_* moss rocks | **PASS** | redrawn in mossy stone, dark fills, no recolour |
| `town_buildings_left_0003_a` | original + fung_*/fungd_* moss rocks | **PASS** | redrawn in mossy stone, dark fills, no recolour |
| `town_layered_0008_29` | original + fung_*/fungd_* moss rocks | **PASS** | redrawn in mossy stone, dark fills, no recolour |
| `town_layered_0034_03` | original + fung_*/fungd_* moss rocks | **PASS** | redrawn in mossy stone, dark fills, no recolour |
| `town_MID_left_02` | original + fung_*/fungd_* moss rocks | **PASS** | redrawn in mossy stone, dark fills, no recolour |
| `town_well_back` | original + fung_*/fungd_* moss rocks | **PASS** | redrawn in mossy stone, dark fills, no recolour |
| `tramway_0023_Color-Balance-1-copy-9` | original + fung_*/fungd_* moss rocks | **PASS** | redrawn in mossy stone, dark fills, no recolour |
| `town_layered_0020_17` | original + fungd_spikes_*, fung_* moss rocks | **REDO** | still the wrought-iron scroll fence with vines laid over it - Greenpath has no ironwork: redraw as a fence of mossy stone posts / curved thorn-tooth blades / grass blades (cf. fungd_spikes_*, the new gp town_layered_0008_29 grass-blade fence) |
| `town_layered_0006_31` | original + fungd_spikes_*, fung_* moss rocks | **REDO** | still a thin iron scroll fence end - redraw as a mossy stone post or curved tooth/thorn, matching the gp town_layered_0008_29 fence |
| `town_layered_0007_30` | original + fungd_spikes_*, fung_* moss rocks | **REDO** | still a thin iron scroll fence end - redraw as a mossy stone post or curved tooth/thorn, matching the gp town_layered_0008_29 fence |
| `town_mine_elev_cage000` | original + fungd_spikes_*, fung_* moss rocks | **REDO** | still an iron bar cage - redraw as a Greenpath cage: carved stone frame with moss, or a woven thorn/vine-stem lattice (no iron, no wood) |
| `hot_spring_layers_0034_Layer-1-copy` | original + fat_moss_knight_dead0000, fung_mid_bush, BG_bush_set | **PASS** | moss-only redraw (user 2026-12-04): whole body and horns covered in soft moss lumps, no leaves; soft like the original background layer |
| `hot_spring_layers_0035_Layer-2` | original + fat_moss_knight_dead0000, fung_mid_bush, BG_bush_set | **PASS** | moss-only redraw (user 2026-12-04): whole body and horns covered in soft moss lumps, no leaves; soft like the original background layer |
| `hot_spring_layers_0036_Layer-8` | original + fat_moss_knight_dead0000, fung_mid_bush, BG_bush_set | **PASS** | moss-only redraw (user 2026-12-04): whole body and horns covered in soft moss lumps, no leaves; soft like the original background layer |
| `hot_spring_layers_0037_Layer-3` | original + fat_moss_knight_dead0000, fung_mid_bush, BG_bush_set | **PASS** | moss-only redraw (user 2026-12-04): whole body and horns covered in soft moss lumps, no leaves; soft like the original background layer |
| `hot_spring_layers_0038_Layer-4` | original + fat_moss_knight_dead0000, fung_mid_bush, BG_bush_set | **PASS** | moss-only redraw (user 2026-12-04): whole body and horns covered in soft moss lumps, no leaves; soft like the original background layer |
| `hot_spring_layers_0039_Layer-5` | original + fat_moss_knight_dead0000, fung_mid_bush, BG_bush_set | **PASS** | moss-only redraw (user 2026-12-04): whole body and horns covered in soft moss lumps, no leaves; soft like the original background layer |
| `hot_spring_layers_0040_Layer-7` | original + fat_moss_knight_dead0000, fung_mid_bush, BG_bush_set | **PASS** | moss-only redraw (user 2026-12-04): whole body and horns covered in soft moss lumps, no leaves; soft like the original background layer |
| `town_layered_0006_31` | original + fungd_spikes_*, gp town_layered_0008_29 | **PASS** | iron replaced by fangs/thorns on mossy stone (cage: moss-wrapped frame) |
| `town_layered_0007_30` | original + fungd_spikes_*, gp town_layered_0008_29 | **PASS** | iron replaced by fangs/thorns on mossy stone (cage: moss-wrapped frame) |
| `town_layered_0020_17` | original + fungd_spikes_*, gp town_layered_0008_29 | **PASS** | iron replaced by fangs/thorns on mossy stone (cage: moss-wrapped frame) |
| `town_mine_elev_cage000` | original + fungd_spikes_*, gp town_layered_0008_29 | **PASS** | iron replaced by fangs/thorns on mossy stone (cage: moss-wrapped frame) |
| `town_layered_0021_16` | original + gp town_layered_0020_17 | **REDO** | still reads as an iron railing: straight rails + spear-tip finials. Redraw like the passed town_layered_0020_17 / 0006_31: curved fangs/thorns rising from a mossy stone base, no rails, no finials |
| `town_layered_0021_16` | original + fungd_spikes_*, fung_* moss rocks, gp vil_BG_* | **PASS** | iron replaced by fangs/thorns on mossy stone, mossy stone domes/arches; FG silhouettes kept |
| `town_tmp_BG` | original + fungd_spikes_*, fung_* moss rocks, gp vil_BG_* | **PASS** | iron replaced by fangs/thorns on mossy stone, mossy stone domes/arches; FG silhouettes kept |
| `town_well_front` | original + fungd_spikes_*, fung_* moss rocks, gp vil_BG_* | **PASS** | iron replaced by fangs/thorns on mossy stone, mossy stone domes/arches; FG silhouettes kept |
| `door_02` | original + fungd_spikes_*, fung_* moss rocks, gp vil_BG_* | **PASS** | iron replaced by fangs/thorns on mossy stone, mossy stone domes/arches; FG silhouettes kept |
| `door_open0026` | original + fungd_spikes_*, fung_* moss rocks, gp vil_BG_* | **PASS** | iron replaced by fangs/thorns on mossy stone, mossy stone domes/arches; FG silhouettes kept |
| `door` | original + fungd_spikes_*, fung_* moss rocks, gp vil_BG_* | **PASS** | iron replaced by fangs/thorns on mossy stone, mossy stone domes/arches; FG silhouettes kept |
| `elev_mid_back` | original + fungd_spikes_*, fung_* moss rocks, gp vil_BG_* | **PASS** | iron replaced by fangs/thorns on mossy stone, mossy stone domes/arches; FG silhouettes kept |
| `fence_01` | original + fungd_spikes_*, fung_* moss rocks, gp vil_BG_* | **PASS** | iron replaced by fangs/thorns on mossy stone, mossy stone domes/arches; FG silhouettes kept |
| `grub_homes_0000_Color-Balance-1-copy` | original + fungd_spikes_*, fung_* moss rocks, gp vil_BG_* | **PASS** | iron replaced by fangs/thorns on mossy stone, mossy stone domes/arches; FG silhouettes kept |
| `grub_homes_0001_Color-Balance-1-copy-6` | original + fungd_spikes_*, fung_* moss rocks, gp vil_BG_* | **PASS** | iron replaced by fangs/thorns on mossy stone, mossy stone domes/arches; FG silhouettes kept |
| `highway_FG_0003_Layer-81` | original + fungd_spikes_*, fung_* moss rocks, gp vil_BG_* | **PASS** | iron replaced by fangs/thorns on mossy stone, mossy stone domes/arches; FG silhouettes kept |
| `hot_spring_layers_0061_01-copy-37` | original + fungd_spikes_*, fung_* moss rocks, gp vil_BG_* | **PASS** | iron replaced by fangs/thorns on mossy stone, mossy stone domes/arches; FG silhouettes kept |
| `hot_spring_layers_0078_01-copy-70` | original + fungd_spikes_*, fung_* moss rocks, gp vil_BG_* | **PASS** | iron replaced by fangs/thorns on mossy stone, mossy stone domes/arches; FG silhouettes kept |
| `hot_spring_layers_0080_01-copy-72` | original + fungd_spikes_*, fung_* moss rocks, gp vil_BG_* | **PASS** | iron replaced by fangs/thorns on mossy stone, mossy stone domes/arches; FG silhouettes kept |
| `nailmaster_hut_EXT_0000_1` | original + fungd_spikes_*, fung_* moss rocks, gp vil_BG_* | **PASS** | iron replaced by fangs/thorns on mossy stone, mossy stone domes/arches; FG silhouettes kept |
| `town_fence` | original + fungd_spikes_*, fung_* moss rocks, gp vil_BG_* | **PASS** | iron replaced by fangs/thorns on mossy stone, mossy stone domes/arches; FG silhouettes kept |
| `town_grave_cross_bits_01_0002_Color-Balance-1-copy-3` | original + fungd_spikes_*, fung_* moss rocks, gp vil_BG_* | **PASS** | iron replaced by fangs/thorns on mossy stone, mossy stone domes/arches; FG silhouettes kept |
| `vil_BG_01` | original + fungd_spikes_*, fung_* moss rocks, gp vil_BG_* | **PASS** | iron replaced by fangs/thorns on mossy stone, mossy stone domes/arches; FG silhouettes kept |
| `vil_BG_02` | original + fungd_spikes_*, fung_* moss rocks, gp vil_BG_* | **PASS** | iron replaced by fangs/thorns on mossy stone, mossy stone domes/arches; FG silhouettes kept |
| `vil_BG_03` | original + fungd_spikes_*, fung_* moss rocks, gp vil_BG_* | **PASS** | iron replaced by fangs/thorns on mossy stone, mossy stone domes/arches; FG silhouettes kept |
| `vil_BG_04` | original + fungd_spikes_*, fung_* moss rocks, gp vil_BG_* | **PASS** | iron replaced by fangs/thorns on mossy stone, mossy stone domes/arches; FG silhouettes kept |
| `vil_BG_05` | original + fungd_spikes_*, fung_* moss rocks, gp vil_BG_* | **PASS** | iron replaced by fangs/thorns on mossy stone, mossy stone domes/arches; FG silhouettes kept |
| `vil_BG_06` | original + fungd_spikes_*, fung_* moss rocks, gp vil_BG_* | **PASS** | iron replaced by fangs/thorns on mossy stone, mossy stone domes/arches; FG silhouettes kept |
| `vil_BG_07` | original + fungd_spikes_*, fung_* moss rocks, gp vil_BG_* | **PASS** | iron replaced by fangs/thorns on mossy stone, mossy stone domes/arches; FG silhouettes kept |
| `vil_fence_02` | original + fungd_spikes_*, fung_* moss rocks, gp vil_BG_* | **PASS** | iron replaced by fangs/thorns on mossy stone, mossy stone domes/arches; FG silhouettes kept |
| `central_elev_strut` | original + fungd_spikes_*, fung_* moss rocks, gp vil_BG_* | **PASS** | iron replaced by fangs/thorns on mossy stone, mossy stone domes/arches; FG silhouettes kept |
| `mine_entrance_0015_18` | original + fungd_spikes_*, fung_* moss rocks, gp vil_BG_* | **PASS** | iron replaced by fangs/thorns on mossy stone, mossy stone domes/arches; FG silhouettes kept |
| `nailmaster_hut_01_0005_door_left` | original + fungd_spikes_*, fung_* moss rocks, gp vil_BG_* | **PASS** | iron replaced by fangs/thorns on mossy stone, mossy stone domes/arches; FG silhouettes kept |
| `nailmaster_hut_01_0010_right` | original + fungd_spikes_*, fung_* moss rocks, gp vil_BG_* | **PASS** | iron replaced by fangs/thorns on mossy stone, mossy stone domes/arches; FG silhouettes kept |
| `nailmaster_hut_EXT_0001_2` | original + fungd_spikes_*, fung_* moss rocks, gp vil_BG_* | **PASS** | iron replaced by fangs/thorns on mossy stone, mossy stone domes/arches; FG silhouettes kept |
| `Main_tent_entrance_front` | original + fungd_spikes_*, fung_* moss rocks, gp vil_BG_* | **PASS** | iron replaced by fangs/thorns on mossy stone, mossy stone domes/arches; FG silhouettes kept |
| `vil_FG_fence` | original + fungd_spikes_*, fung_* moss rocks, gp vil_BG_* | **PASS** | iron replaced by fangs/thorns on mossy stone, mossy stone domes/arches; FG silhouettes kept |
| `town_well_top` | original + fung_* moss rocks | **REDO** | still the ornamental iron filigree arch with lamp bulbs, moss added on top - redraw as a Greenpath arch: two mossy stone/tooth columns curving into an arch, glowing moss specks or a Greenpath lumafly lantern instead of the bulbs; no scrollwork |
| `town_grave_cross_bits_01_0013_Color-Balance-1-copy-14` | original + fung_* moss rocks, fungd_spikes_*, Greenpath lumafly glow | **PASS** | redrawn in mossy stone/thorn, dark fills; lamps with green moss glow |
| `town_grave_cross_bits_01_0015_Color-Balance-1-copy-16` | original + fung_* moss rocks, fungd_spikes_*, Greenpath lumafly glow | **PASS** | redrawn in mossy stone/thorn, dark fills; lamps with green moss glow |
| `town_grave_cross_bits_01_0016_Color-Balance-1-copy-10` | original + fung_* moss rocks, fungd_spikes_*, Greenpath lumafly glow | **PASS** | redrawn in mossy stone/thorn, dark fills; lamps with green moss glow |
| `town_well_top` | original + fung_* moss rocks, fungd_spikes_*, Greenpath lumafly glow | **PASS** | redrawn in mossy stone/thorn, dark fills; lamps with green moss glow |
| `sign_post_02` | original + fung_* moss rocks, fungd_spikes_*, Greenpath lumafly glow | **PASS** | redrawn in mossy stone/thorn, dark fills; lamps with green moss glow |
| `town_layered_0009_28` | original + fung_* moss rocks, fungd_spikes_*, Greenpath lumafly glow | **PASS** | redrawn in mossy stone/thorn, dark fills; lamps with green moss glow |
| `town_layered_0010_27` | original + fung_* moss rocks, fungd_spikes_*, Greenpath lumafly glow | **PASS** | redrawn in mossy stone/thorn, dark fills; lamps with green moss glow |
| `town_layered_0011_26` | original + fung_* moss rocks, fungd_spikes_*, Greenpath lumafly glow | **PASS** | redrawn in mossy stone/thorn, dark fills; lamps with green moss glow |
| `town_layered_0012_25` | original + fung_* moss rocks, fungd_spikes_*, Greenpath lumafly glow | **PASS** | redrawn in mossy stone/thorn, dark fills; lamps with green moss glow |
| `town_layered_0013_24` | original + fung_* moss rocks, fungd_spikes_*, Greenpath lumafly glow | **PASS** | redrawn in mossy stone/thorn, dark fills; lamps with green moss glow |
| `statue_01` | original + fung_* moss rocks, fungd_spikes_*, Greenpath lumafly glow | **PASS** | redrawn in mossy stone/thorn, dark fills; lamps with green moss glow |
| `station_pole` | original + fung_* moss rocks, fungd_spikes_*, Greenpath lumafly glow | **PASS** | redrawn in mossy stone/thorn, dark fills; lamps with green moss glow |
| `Mini_totems_0000_7` | original + fung_* moss rocks, fungd_spikes_*, Greenpath lumafly glow | **PASS** | redrawn in mossy stone/thorn, dark fills; lamps with green moss glow |
| `Divine_Room_0003_3` | original + fung_* moss rocks, fungd_spikes_*, Greenpath lumafly glow | **PASS** | redrawn in mossy stone/thorn, dark fills; lamps with green moss glow |
| `Grimm_town_signs_0000_2` | original + fung_* moss rocks, fungd_spikes_*, Greenpath lumafly glow | **PASS** | redrawn in mossy stone/thorn, dark fills; lamps with green moss glow |
| `Mapper_home_0001_a` | original + fung_* moss rocks, fungd_spikes_*, Greenpath lumafly glow | **PASS** | redrawn in mossy stone/thorn, dark fills; lamps with green moss glow |
| `Shop Counter` | original + fung_* moss rocks, fungd_spikes_*, Greenpath lumafly glow | **PASS** | redrawn in mossy stone/thorn, dark fills; lamps with green moss glow |
| `Sly_Storeroom_0003_22` | original + fung_* moss rocks, fungd_spikes_*, Greenpath lumafly glow | **PASS** | redrawn in mossy stone/thorn, dark fills; lamps with green moss glow |
| `Sly_Storeroom_0010_16` | original + fung_* moss rocks, fungd_spikes_*, Greenpath lumafly glow | **PASS** | redrawn in mossy stone/thorn, dark fills; lamps with green moss glow |
| `Sly_Storeroom_0013_14` | original + fung_* moss rocks, fungd_spikes_*, Greenpath lumafly glow | **PASS** | redrawn in mossy stone/thorn, dark fills; lamps with green moss glow |
| `Sly_Storeroom_0014_13` | original + fung_* moss rocks, fungd_spikes_*, Greenpath lumafly glow | **PASS** | redrawn in mossy stone/thorn, dark fills; lamps with green moss glow |
| `Sly_Storeroom_0015_12` | original + fung_* moss rocks, fungd_spikes_*, Greenpath lumafly glow | **PASS** | redrawn in mossy stone/thorn, dark fills; lamps with green moss glow |
| `Sly_Storeroom_0018_9` | original + fung_* moss rocks, fungd_spikes_*, Greenpath lumafly glow | **PASS** | redrawn in mossy stone/thorn, dark fills; lamps with green moss glow |
| `Sly_Storeroom_0025_3` | original + fung_* moss rocks, fungd_spikes_*, Greenpath lumafly glow | **PASS** | redrawn in mossy stone/thorn, dark fills; lamps with green moss glow |
| `Sly_Storeroom_0026_2` | original + fung_* moss rocks, fungd_spikes_*, Greenpath lumafly glow | **PASS** | redrawn in mossy stone/thorn, dark fills; lamps with green moss glow |
| `attic_0002_3` | original + fung_* moss rocks, fungd_spikes_*, Greenpath lumafly glow | **PASS** | redrawn in mossy stone/thorn, dark fills; lamps with green moss glow |
| `attic_0003_4` | original + fung_* moss rocks, fungd_spikes_*, Greenpath lumafly glow | **PASS** | redrawn in mossy stone/thorn, dark fills; lamps with green moss glow |
| `attic_0008_9` | original + fung_* moss rocks, fungd_spikes_*, Greenpath lumafly glow | **PASS** | redrawn in mossy stone/thorn, dark fills; lamps with green moss glow |
| `bell0000` | original + fung_* moss rocks, fungd_spikes_*, Greenpath lumafly glow | **PASS** | redrawn in mossy stone/thorn, dark fills; lamps with green moss glow |
| `bell_appear_broken` | original + fung_* moss rocks, fungd_spikes_*, Greenpath lumafly glow | **PASS** | redrawn in mossy stone/thorn, dark fills; lamps with green moss glow |
| `break_graves_0008_4` | original + fung_* moss rocks, fungd_spikes_*, Greenpath lumafly glow | **PASS** | redrawn in mossy stone/thorn, dark fills; lamps with green moss glow |
| `break_graves_0010_2` | original + fung_* moss rocks, fungd_spikes_*, Greenpath lumafly glow | **PASS** | redrawn in mossy stone/thorn, dark fills; lamps with green moss glow |
| `break_graves_0011_1` | original + fung_* moss rocks, fungd_spikes_*, Greenpath lumafly glow | **PASS** | redrawn in mossy stone/thorn, dark fills; lamps with green moss glow |
| `bretta_0002_02` | original + fung_* moss rocks, fungd_spikes_*, Greenpath lumafly glow | **PASS** | redrawn in mossy stone/thorn, dark fills; lamps with green moss glow |
| `brk_cart_01` | original + fung_* moss rocks, fungd_spikes_*, Greenpath lumafly glow | **PASS** | redrawn in mossy stone/thorn, dark fills; lamps with green moss glow |
| `brk_cart_03` | original + fung_* moss rocks, fungd_spikes_*, Greenpath lumafly glow | **PASS** | redrawn in mossy stone/thorn, dark fills; lamps with green moss glow |
| `direction_sign_breakable_0001_Layer-1` | original + fung_* moss rocks, fungd_spikes_*, Greenpath lumafly glow | **PASS** | redrawn in mossy stone/thorn, dark fills; lamps with green moss glow |
| `direction_sign_breakable_0006_Layer-0` | original + fung_* moss rocks, fungd_spikes_*, Greenpath lumafly glow | **PASS** | redrawn in mossy stone/thorn, dark fills; lamps with green moss glow |
| `fury_plinth_0002_1` | original + fung_* moss rocks, fungd_spikes_*, Greenpath lumafly glow | **PASS** | redrawn in mossy stone/thorn, dark fills; lamps with green moss glow |
| `ghost_shrines_0012_brain-slug` | original + fung_* moss rocks, fungd_spikes_*, Greenpath lumafly glow | **PASS** | redrawn in mossy stone/thorn, dark fills; lamps with green moss glow |
| `guard_clubs` | original + fung_* moss rocks, fungd_spikes_*, Greenpath lumafly glow | **PASS** | redrawn in mossy stone/thorn, dark fills; lamps with green moss glow |
| `guard_table_02` | original + fung_* moss rocks, fungd_spikes_*, Greenpath lumafly glow | **PASS** | redrawn in mossy stone/thorn, dark fills; lamps with green moss glow |
| `guard_table_03` | original + fung_* moss rocks, fungd_spikes_*, Greenpath lumafly glow | **PASS** | redrawn in mossy stone/thorn, dark fills; lamps with green moss glow |
| `highway_FG_0011_Layer-74` | original + fung_* moss rocks, fungd_spikes_*, Greenpath lumafly glow | **PASS** | redrawn in mossy stone/thorn, dark fills; lamps with green moss glow |
| `highway_FG_0012_Layer-73` | original + fung_* moss rocks, fungd_spikes_*, Greenpath lumafly glow | **PASS** | redrawn in mossy stone/thorn, dark fills; lamps with green moss glow |
| `mine_table_01` | original + fung_* moss rocks, fungd_spikes_*, Greenpath lumafly glow | **PASS** | redrawn in mossy stone/thorn, dark fills; lamps with green moss glow |
| `mine_table_02` | original + fung_* moss rocks, fungd_spikes_*, Greenpath lumafly glow | **PASS** | redrawn in mossy stone/thorn, dark fills; lamps with green moss glow |
| `nail_cliff_bench_room_bits_0010_2` | original + fung_* moss rocks, fungd_spikes_*, Greenpath lumafly glow | **PASS** | redrawn in mossy stone/thorn, dark fills; lamps with green moss glow |
| `nailmaster_hut_01_0009_back` | original + fung_* moss rocks, fungd_spikes_*, Greenpath lumafly glow | **PASS** | redrawn in mossy stone/thorn, dark fills; lamps with green moss glow |
| `ruin_village_thing_0001_a` | original + fung_* moss rocks, fungd_spikes_*, Greenpath lumafly glow | **PASS** | redrawn in mossy stone/thorn, dark fills; lamps with green moss glow |
| `sign_post_01` | original + fung_* moss rocks, fungd_spikes_*, Greenpath lumafly glow | **PASS** | redrawn in mossy stone/thorn, dark fills; lamps with green moss glow |
| `sign_post_03` | original + fung_* moss rocks, fungd_spikes_*, Greenpath lumafly glow | **PASS** | redrawn in mossy stone/thorn, dark fills; lamps with green moss glow |
| `sign_post_03_base` | original + fung_* moss rocks, fungd_spikes_*, Greenpath lumafly glow | **PASS** | redrawn in mossy stone/thorn, dark fills; lamps with green moss glow |
| `stag_depot_0009_a` | original + fung_* moss rocks, fungd_spikes_*, Greenpath lumafly glow | **PASS** | redrawn in mossy stone/thorn, dark fills; lamps with green moss glow |
| `stag_depot_0025_a` | original + fung_* moss rocks, fungd_spikes_*, Greenpath lumafly glow | **PASS** | redrawn in mossy stone/thorn, dark fills; lamps with green moss glow |
| `stag_depot_0026_a` | original + fung_* moss rocks, fungd_spikes_*, Greenpath lumafly glow | **PASS** | redrawn in mossy stone/thorn, dark fills; lamps with green moss glow |
| `stagdoor_0001_Layer-7` | original + fung_* moss rocks, fungd_spikes_*, Greenpath lumafly glow | **PASS** | redrawn in mossy stone/thorn, dark fills; lamps with green moss glow |
| `statue_06_base` | original + fung_* moss rocks, fungd_spikes_*, Greenpath lumafly glow | **PASS** | redrawn in mossy stone/thorn, dark fills; lamps with green moss glow |
| `tollbooth_b3_0000_03` | original + fung_* moss rocks, fungd_spikes_*, Greenpath lumafly glow | **PASS** | redrawn in mossy stone/thorn, dark fills; lamps with green moss glow |
| `tollbooth_b3_0001_02` | original + fung_* moss rocks, fungd_spikes_*, Greenpath lumafly glow | **PASS** | redrawn in mossy stone/thorn, dark fills; lamps with green moss glow |
| `tollbooth_b3_0002_01` | original + fung_* moss rocks, fungd_spikes_*, Greenpath lumafly glow | **PASS** | redrawn in mossy stone/thorn, dark fills; lamps with green moss glow |
| `town_grave_cross_bits_01_0004_Color-Balance-1-copy-5` | original + fung_* moss rocks, fungd_spikes_*, Greenpath lumafly glow | **PASS** | redrawn in mossy stone/thorn, dark fills; lamps with green moss glow |
| `town_grave_cross_bits_01_0005_Color-Balance-1-copy-8` | original + fung_* moss rocks, fungd_spikes_*, Greenpath lumafly glow | **PASS** | redrawn in mossy stone/thorn, dark fills; lamps with green moss glow |
| `u_chart_0001_2` | original + fung_* moss rocks, fungd_spikes_*, Greenpath lumafly glow | **PASS** | redrawn in mossy stone/thorn, dark fills; lamps with green moss glow |
| `u_chart_0002_1` | original + fung_* moss rocks, fungd_spikes_*, Greenpath lumafly glow | **PASS** | redrawn in mossy stone/thorn, dark fills; lamps with green moss glow |
| `vil_sign_01` | original + fung_* moss rocks, fungd_spikes_*, Greenpath lumafly glow | **PASS** | redrawn in mossy stone/thorn, dark fills; lamps with green moss glow |
| `ruins_resting_extra_bits_0100_Layer-200` | original + fung_* moss rocks, fungd_spikes_*, Greenpath lumafly glow | **PASS** | redrawn in mossy stone/thorn, dark fills; lamps with green moss glow |
| `ruin_sign_01` | original + fung_* moss rocks, fungd_spikes_*, Greenpath lumafly glow | **PASS** | redrawn in mossy stone/thorn, dark fills; lamps with green moss glow |
| `lamp_cave_01` | original + fung_* moss rocks, fungd_spikes_*, Greenpath lumafly glow | **PASS** | redrawn in mossy stone/thorn, dark fills; lamps with green moss glow |
| `bretta_0001_lamp` | original + fung_* moss rocks, fungd_spikes_*, Greenpath lumafly glow | **PASS** | redrawn in mossy stone/thorn, dark fills; lamps with green moss glow |
| `cd_mid_wall_detail_lamp_l` | original + fung_* moss rocks, fungd_spikes_*, Greenpath lumafly glow | **PASS** | redrawn in mossy stone/thorn, dark fills; lamps with green moss glow |
| `cd_mid_wall_detail_lamp_r` | original + fung_* moss rocks, fungd_spikes_*, Greenpath lumafly glow | **PASS** | redrawn in mossy stone/thorn, dark fills; lamps with green moss glow |
| `cd_tollbooth_lamp` | original + fung_* moss rocks, fungd_spikes_*, Greenpath lumafly glow | **PASS** | redrawn in mossy stone/thorn, dark fills; lamps with green moss glow |
| `cliffs_lamp` | original + fung_* moss rocks, fungd_spikes_*, Greenpath lumafly glow | **PASS** | redrawn in mossy stone/thorn, dark fills; lamps with green moss glow |
| `grimm_tent_beam` | original + fung_* moss rocks, fungd_spikes_*, Greenpath lumafly glow | **PASS** | redrawn in mossy stone/thorn, dark fills; lamps with green moss glow |
| `grub_homes_0002_Color-Balance-1-copy-5` | original + fung_* moss rocks, fungd_spikes_*, Greenpath lumafly glow | **PASS** | redrawn in mossy stone/thorn, dark fills; lamps with green moss glow |
| `lamp_02` | original + fung_* moss rocks, fungd_spikes_*, Greenpath lumafly glow | **PASS** | redrawn in mossy stone/thorn, dark fills; lamps with green moss glow |
| `ruins_resting_extra_bits_0058_Layer-160` | original + fung_* moss rocks, fungd_spikes_*, Greenpath lumafly glow | **PASS** | redrawn in mossy stone/thorn, dark fills; lamps with green moss glow |
| `mask_beam` | original + fung_* moss rocks, fungd_spikes_*, Greenpath lumafly glow | **PASS** | redrawn in mossy stone/thorn, dark fills; lamps with green moss glow |
| `sly_beam_glow` | original + fung_* moss rocks, fungd_spikes_*, Greenpath lumafly glow | **PASS** | redrawn in mossy stone/thorn, dark fills; lamps with green moss glow |
| `stag_depot_0010_a` | original + fung_* moss rocks, fungd_spikes_*, Greenpath lumafly glow | **PASS** | redrawn in mossy stone/thorn, dark fills; lamps with green moss glow |
| `templ_lamp_01` | original + fung_* moss rocks, fungd_spikes_*, Greenpath lumafly glow | **PASS** | redrawn in mossy stone/thorn, dark fills; lamps with green moss glow |
| `temple_int_door` | original + fung_* moss rocks, fungd_spikes_*, Greenpath lumafly glow | **PASS** | redrawn in mossy stone/thorn, dark fills; lamps with green moss glow |
| `grimm_sycophant` | original | **REDO** | unchanged from the original (pink Grimm fan, 0.99 match) - redraw as a Greenpath moss creature in the same pose (dark mossy body, glowing moss specks; no pink) |
| `ruin_village_thing_0000_a` | original | **REDO** | the same trident, only tinted green (0.98 match) - redraw as Greenpath: e.g. three curved fangs/thorns from a mossy stone base |
| `temple_lamp_03` | original + fung_* moss rocks/walls, gp vil_BG_* | **PASS** | redrawn as Greenpath (mossy cave/stone, thorn-stem lamps with green light) |
| `town_grave_cross_bits_01_0024_Layer-22-copy-2` | original + fung_* moss rocks/walls, gp vil_BG_* | **PASS** | redrawn as Greenpath (mossy cave/stone, thorn-stem lamps with green light) |
| `vil_lamp_01` | original + fung_* moss rocks/walls, gp vil_BG_* | **PASS** | redrawn as Greenpath (mossy cave/stone, thorn-stem lamps with green light) |
| `vil_lamp_02` | original + fung_* moss rocks/walls, gp vil_BG_* | **PASS** | redrawn as Greenpath (mossy cave/stone, thorn-stem lamps with green light) |
| `deepnest_spider_pieces_0013_f` | original + fung_* moss rocks/walls, gp vil_BG_* | **PASS** | redrawn as Greenpath (mossy cave/stone, thorn-stem lamps with green light) |
| `hot_spring_layers_0028_Layer-11` | original + fung_* moss rocks/walls, gp vil_BG_* | **PASS** | redrawn as Greenpath (mossy cave/stone, thorn-stem lamps with green light) |
| `bretta_0006_01` | original + fung_* moss rocks/walls, gp vil_BG_* | **PASS** | redrawn as Greenpath (mossy cave/stone, thorn-stem lamps with green light) |
| `central_BG_unlit` | original + fung_* moss rocks/walls, gp vil_BG_* | **PASS** | redrawn as Greenpath (mossy cave/stone, thorn-stem lamps with green light) |
| `Divine_Room_0005_1` | original + fung_* moss rocks/walls, gp vil_BG_* | **PASS** | redrawn as Greenpath (mossy cave/stone, thorn-stem lamps with green light) |
| `fall_BG_01` | original + fung_* moss rocks/walls, gp vil_BG_* | **PASS** | redrawn as Greenpath (mossy cave/stone, thorn-stem lamps with green light) |
| `grimm_wallpaper` | original + fung_* moss rocks/walls, gp vil_BG_* | **PASS** | redrawn as Greenpath (mossy cave/stone, thorn-stem lamps with green light) |
| `nailmaster_hut_01_0011_BG` | original + fung_* moss rocks/walls, gp vil_BG_* | **PASS** | redrawn as Greenpath (mossy cave/stone, thorn-stem lamps with green light) |
| `Ouiji_Cave_0009_bg_main` | original + fung_* moss rocks/walls, gp vil_BG_* | **PASS** | redrawn as Greenpath (mossy cave/stone, thorn-stem lamps with green light) |
| `Ouiji_Cave_0010_bg_mid` | original + fung_* moss rocks/walls, gp vil_BG_* | **PASS** | redrawn as Greenpath (mossy cave/stone, thorn-stem lamps with green light) |
| `Ouiji_Cave_0011_bg_far` | original + fung_* moss rocks/walls, gp vil_BG_* | **PASS** | redrawn as Greenpath (mossy cave/stone, thorn-stem lamps with green light) |
| `room_shop_BG` | original + fung_* moss rocks/walls, gp vil_BG_* | **PASS** | redrawn as Greenpath (mossy cave/stone, thorn-stem lamps with green light) |
| `station_BG_tunnel_02` | original + fung_* moss rocks/walls, gp vil_BG_* | **PASS** | redrawn as Greenpath (mossy cave/stone, thorn-stem lamps with green light) |
| `station_BG_tunnel` | original + fung_* moss rocks/walls, gp vil_BG_* | **PASS** | redrawn as Greenpath (mossy cave/stone, thorn-stem lamps with green light) |
| `Town_BG_0000_05_02` | original + fung_* moss rocks/walls, gp vil_BG_* | **PASS** | redrawn as Greenpath (mossy cave/stone, thorn-stem lamps with green light) |
| `Town_BG_0003_03b` | original + fung_* moss rocks/walls, gp vil_BG_* | **PASS** | redrawn as Greenpath (mossy cave/stone, thorn-stem lamps with green light) |
| `Town_BG_0005_02b` | original + fung_* moss rocks/walls, gp vil_BG_* | **PASS** | redrawn as Greenpath (mossy cave/stone, thorn-stem lamps with green light) |
| `Town_BG_0007_01` | original + fung_* moss rocks/walls, gp vil_BG_* | **PASS** | redrawn as Greenpath (mossy cave/stone, thorn-stem lamps with green light) |
| `cell_BG` | original + fung_* moss rocks/walls, gp vil_BG_* | **PASS** | redrawn as Greenpath (mossy cave/stone, thorn-stem lamps with green light) |
| `cd_BG_well_shaft` | original + fung_* moss rocks/walls, gp vil_BG_* | **PASS** | redrawn as Greenpath (mossy cave/stone, thorn-stem lamps with green light) |
| `sleep_grimm_bg` | original + fung_* moss rocks/walls, gp vil_BG_* | **PASS** | redrawn as Greenpath (mossy cave/stone, thorn-stem lamps with green light) |
| `nailmaster_hut_EXT_0001_3` | original + fung_* moss rocks/walls, gp vil_BG_* | **PASS** | redrawn as Greenpath (mossy cave/stone, thorn-stem lamps with green light) |
| `room_nailsmith_bg` | original + fung_* moss rocks/walls, gp vil_BG_* | **PASS** | redrawn as Greenpath (mossy cave/stone, thorn-stem lamps with green light) |
| `room_nailsmith_bg_dark` | original + fung_* moss rocks/walls, gp vil_BG_* | **PASS** | redrawn as Greenpath (mossy cave/stone, thorn-stem lamps with green light) |
| `grimm_sycophant` | original | **REDO** | 2nd try still the pink Grimm fan with moss added - make it a Greenpath moss creature in the same pose: dark mossy body, no pink/red |
| `ruin_village_thing_0000_a` | original | **REDO** | 2nd try still the same trident shape with moss - change the design: three curved fangs/thorns from a mossy stone base |
| `room_miner_BG` | original | **REDO** | unchanged from the original (0.997 match) - redraw as a Greenpath mossy cave background |
| `cd_room_BG_01` | original | **REDO** | the same Crossroads shell-rib panels, only darkened/greened - redraw the wall as Greenpath: mossy stone blocks / moss-covered rock wall with soft moss lumps and glowing specks (cf. fung_* walls, gp vil_BG_*), keep the size and dark background value |
| `cd_room_BG_02` | original | **REDO** | the same Crossroads shell-rib panels, only darkened/greened - redraw the wall as Greenpath: mossy stone blocks / moss-covered rock wall with soft moss lumps and glowing specks (cf. fung_* walls, gp vil_BG_*), keep the size and dark background value |
| `nail_cliff_bench_room_bits_0011_1` | original | **REDO** | the same Crossroads shell-rib panels, only darkened/greened - redraw the wall as Greenpath: mossy stone blocks / moss-covered rock wall with soft moss lumps and glowing specks (cf. fung_* walls, gp vil_BG_*), keep the size and dark background value |
| `nail_cliff_bench_room3` | original | **REDO** | the same Crossroads shell-rib panels, only darkened/greened - redraw the wall as Greenpath: mossy stone blocks / moss-covered rock wall with soft moss lumps and glowing specks (cf. fung_* walls, gp vil_BG_*), keep the size and dark background value |
| `Sly_Storeroom_0016_11` | original | **REDO** | the same Crossroads shell-rib panels, only darkened/greened - redraw the wall as Greenpath: mossy stone blocks / moss-covered rock wall with soft moss lumps and glowing specks (cf. fung_* walls, gp vil_BG_*), keep the size and dark background value |
| `Sly_Storeroom_0017_10` | original | **REDO** | the same Crossroads shell-rib panels, only darkened/greened - redraw the wall as Greenpath: mossy stone blocks / moss-covered rock wall with soft moss lumps and glowing specks (cf. fung_* walls, gp vil_BG_*), keep the size and dark background value |
| `Sly_Storeroom_0027_1` | original | **REDO** | the same Crossroads shell-rib panels, only darkened/greened - redraw the wall as Greenpath: mossy stone blocks / moss-covered rock wall with soft moss lumps and glowing specks (cf. fung_* walls, gp vil_BG_*), keep the size and dark background value |
| `room_miner_BG` | the user | **REDO** | the user (2026-12-05): REDRAW for real. 'Cover with moss' never means cutting moss sprites out of the game and pasting them over the original - that is what these versions are. Draw a new picture with the image model in the Greenpath look (mapping-notes/refs/greenpath-moss-refs.png: moss = small rounded, individually outlined lobes with a few pale-green glow dots), redesigning the object (shape changes allowed), no pasted game sprites |
| `grimm_sycophant` | the user | **REDO** | the user (2026-12-05): REDRAW for real. 'Cover with moss' never means cutting moss sprites out of the game and pasting them over the original - that is what these versions are. Draw a new picture with the image model in the Greenpath look (mapping-notes/refs/greenpath-moss-refs.png: moss = small rounded, individually outlined lobes with a few pale-green glow dots), redesigning the object (shape changes allowed), no pasted game sprites |
| `ruin_village_thing_0000_a` | the user | **REDO** | the user (2026-12-05): REDRAW for real. 'Cover with moss' never means cutting moss sprites out of the game and pasting them over the original - that is what these versions are. Draw a new picture with the image model in the Greenpath look (mapping-notes/refs/greenpath-moss-refs.png: moss = small rounded, individually outlined lobes with a few pale-green glow dots), redesigning the object (shape changes allowed), no pasted game sprites |
| `crossroads_false_door_0000_4` | original + mapping-notes/refs/greenpath-moss-refs.png | **PASS** | shell ribs replaced by mossy rock wall, dark background value kept |
| `grimm_sycophant` | original + mapping-notes/refs/greenpath-moss-refs.png | **PASS** | now a mound of lobed moss with glow dots and a small head (cf. fung_mid_bush) - no pasted sprites |
| `ruin_village_thing_0000_a` | original + mapping-notes/refs/greenpath-moss-refs.png | **PASS** | thorns from a mossy stone base, new design |
| `cd_room_BG_01` | original + mapping-notes/refs/greenpath-moss-refs.png | **PASS** | shell ribs replaced by mossy rock wall, dark background value kept |
| `cd_room_BG_02` | original + mapping-notes/refs/greenpath-moss-refs.png | **PASS** | shell ribs replaced by mossy rock wall, dark background value kept |
| `nail_cliff_bench_room_bits_0011_1` | original + mapping-notes/refs/greenpath-moss-refs.png | **PASS** | shell ribs replaced by mossy rock wall, dark background value kept |
| `nail_cliff_bench_room3` | original + mapping-notes/refs/greenpath-moss-refs.png | **PASS** | shell ribs replaced by mossy rock wall, dark background value kept |
| `Sly_Storeroom_0016_11` | original + mapping-notes/refs/greenpath-moss-refs.png | **PASS** | shell ribs replaced by mossy rock wall, dark background value kept |
| `Sly_Storeroom_0017_10` | original + mapping-notes/refs/greenpath-moss-refs.png | **PASS** | shell ribs replaced by mossy rock wall, dark background value kept |
| `Sly_Storeroom_0027_1` | original + mapping-notes/refs/greenpath-moss-refs.png | **PASS** | shell ribs replaced by mossy rock wall, dark background value kept |
| `room_miner_BG` | original + mapping-notes/refs/greenpath-moss-refs.png | **PASS** | dark mossy rock pile background |
| `Ouiji_Cave_0013_ouiji_ext_cave` | original + mapping-notes/refs/greenpath-moss-refs.png | **PASS** | opening identical to the original (alpha IoU 1.00): the door fits |
| `crossroads_false_door_0003_1` | original | **PASS** | dark stone door piece, shape kept |
