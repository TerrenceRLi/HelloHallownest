using System.Collections.Generic;
using System.Linq;

namespace HallownestEditor
{
    // Readable names for rooms (the user, 2026-12-07: "Sly's store, Sly's store basement, Sly's house, Mapper's house,
    // Bretta's house, ... Zote's dream, False Knight's dream"). Mainly the rooms that aren't drawn on the game's map
    // (interiors, dreams, arenas), listed beside the library's full map. Checked against each room's render and the
    // doors leading to it (2026-12-07). (RoomNames is the editor's list of scene names for transitions.)
    public static class RoomTitles
    {
        public static readonly (string group, string scene, string name)[] All =
        {
            ("Dirtmouth", "Room_shop", "Sly's store"),
            ("Dirtmouth", "Room_Sly_Storeroom", "Sly's store basement"),
            ("Dirtmouth", "Room_mapper", "Mapper's house (Iselda & Cornifer)"),
            ("Dirtmouth", "Room_Bretta", "Bretta's house"),
            ("Dirtmouth", "Room_Bretta_Basement", "Bretta's house basement"),
            ("Dirtmouth", "Room_Jinn", "Jinn's hut"),
            ("Dirtmouth", "Room_Ouiji", "Jiji's hut"),
            ("Dirtmouth", "Room_Town_Stag_Station", "Dirtmouth stag station"),
            ("Dirtmouth", "Grimm_Main_Tent", "Grimm's tent"),
            ("Dirtmouth", "Grimm_Divine", "Divine's tent"),
            ("Dirtmouth", "Grimm_Nightmare", "Nightmare King's arena"),
            ("Howling Cliffs", "Cliffs_03", "Stag Nest"),
            ("Howling Cliffs", "Room_nailmaster", "Nailmaster Mato's hut"),
            ("Forgotten Crossroads", "Room_ruinhouse", "Sly's house (where Sly is found)"),
            ("Forgotten Crossroads", "Room_Charm_Shop", "Salubra's shop"),
            ("Forgotten Crossroads", "Room_Mender_House", "Menderbug's house"),
            ("Forgotten Crossroads", "Crossroads_ShamanTemple", "Ancestral Mound"),
            ("Forgotten Crossroads", "Room_temple", "Black Egg Temple"),
            ("Forgotten Crossroads", "Room_Final_Boss_Atrium", "Black Egg Temple atrium"),
            ("Forgotten Crossroads", "Room_Final_Boss_Core", "Hollow Knight's chamber"),
            ("Forgotten Crossroads", "Room_Tram_RG", "Upper tram (Crossroads - Resting Grounds)"),
            ("Greenpath", "Room_nailmaster_02", "Nailmaster Sheo's hut"),
            ("Greenpath", "Room_Slug_Shrine", "Unn's shrine (Lake of Unn)"),
            ("Greenpath", "Fungus1_35", "Stone Sanctuary"),
            ("Greenpath", "Fungus1_36", "Stone Sanctuary: No Eyes' room"),
            ("Fog Canyon", "Fungus3_archive", "Teacher's Archives (inside)"),
            ("Fog Canyon", "Fungus3_archive_02", "Teacher's Archives: Monomon's chamber"),
            ("Fog Canyon", "Room_Fungus_Shaman", "Snail Shaman's hut (Overgrown Mound)"),
            ("Queen's Gardens", "Room_Queen", "White Lady's room"),
            ("City of Tears", "Room_nailsmith", "Nailsmith's forge"),
            ("City of Tears", "Ruins_House_02", "Gorgeous Husk's house"),
            ("City of Tears", "Ruins_House_03", "Emilitia's house"),
            ("Royal Waterways", "Room_GG_Shortcut", "Passage to the Junk Pit (from the City)"),
            ("Royal Waterways", "GG_Waterways", "Junk Pit"),
            ("Royal Waterways", "GG_Pipeway", "Pipeway (off Waterways_08)"),
            ("Kingdom's Edge", "GG_Lurker", "Pale Lurker's area (above the Colosseum)"),
            ("Resting Grounds", "RestingGrounds_07", "Seer's room"),
            ("Resting Grounds", "Room_Mansion", "Grey Mourner's mansion"),
            ("Deepnest", "Deepnest_45_v02", "Weavers' Den"),
            ("Deepnest", "Room_spider_small", "Small spider den (off Deepnest_10)"),
            ("Deepnest", "Room_Tram", "Lower tram (Deepnest - Ancient Basin)"),
            ("Kingdom's Edge", "Room_nailmaster_03", "Nailmaster Oro's hut"),
            ("Kingdom's Edge", "Room_Wyrm", "Cast-Off Shell (King's Brand)"),
            ("Kingdom's Edge", "Deepnest_East_17", "Hidden shaft (off Deepnest_East_14)"),
            ("Kingdom's Edge", "Room_Colosseum_01", "Colosseum of Fools"),
            ("Kingdom's Edge", "Room_Colosseum_02", "Colosseum: fighters' hall"),
            ("Kingdom's Edge", "Room_Colosseum_Spectate", "Colosseum stands"),
            ("Kingdom's Edge", "Room_Colosseum_Bronze", "Trial of the Warrior"),
            ("Kingdom's Edge", "Room_Colosseum_Silver", "Trial of the Conqueror"),
            ("Kingdom's Edge", "Room_Colosseum_Gold", "Trial of the Fool"),
            ("The Abyss", "Abyss_15", "Birthplace"),
            ("The Abyss", "Abyss_Lighthouse_room", "Lighthouse"),
            ("Dreams", "Dream_Nailcollection", "Seer's dream (the Dream Nail)"),
            ("Dreams", "Dream_01_False_Knight", "False Knight's dream"),
            ("Dreams", "Dream_02_Mage_Lord", "Soul Master's dream"),
            ("Dreams", "Dream_03_Infected_Knight", "Broken Vessel's dream"),
            ("Dreams", "Dream_04_White_Defender", "Dung Defender's dream"),
            ("Dreams", "Dream_Mighty_Zote", "Zote's dream"),
            ("Dreams", "Dream_Guardian_Hegemol", "Herrah's dream"),
            ("Dreams", "Dream_Guardian_Lurien", "Lurien's dream"),
            ("Dreams", "Dream_Guardian_Monomon", "Monomon's dream"),
            ("Dreams", "Dream_Room_Believer_Shrine", "Shrine of Believers dream"),
            ("Dreams", "Dream_Backer_Shrine", "Backers' shrine dream"),
            ("Dreams", "Dream_Abyss", "Abyss dream (Shade Cloak memory)"),
            ("Dreams", "Dream_Final_Boss", "Radiance's dream"),
        };
        static readonly Dictionary<string, string> byScene = All.ToDictionary(x => x.scene, x => x.name);

        public static string NameOf(string scene) => scene != null && byScene.TryGetValue(scene, out var n) ? n : null;
        // "Sly's store (Room_shop)", or the scene name alone
        public static string Label(string scene) => NameOf(scene) is string n ? $"{n} ({scene})" : scene;
    }
}
