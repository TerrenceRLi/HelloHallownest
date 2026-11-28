using System.Collections.Generic;
using UnityEngine;

namespace HelloHallownest
{
    // Spawns an extra Vengefly next to the Knight when entering King's Pass.
    //
    // How it works (the "preload" technique):
    //  1. GetPreloadNames asks the Modding API to load a room in the background at startup
    //     and hand us a copy of one object from it (the "template").
    //  2. When the Knight finishes entering King's Pass, we Instantiate a fresh copy of the
    //     template into the current room and activate it.
    // The copy belongs to the room it was spawned in, so Unity removes it when you leave.
    public class VengeflySpawner
    {
        // Where the enemy comes from: (room, path of the object inside that room).
        // Vengefly's internal name is "Buzzer". Path from Kerr1291's EnemyRandomizer scene database.
        public const string SourceScene = "Tutorial_01";
        public const string SourcePath = "_Enemies/Buzzer 2";

        // The room to spawn into, and where relative to the Knight (in Unity units; the Knight is ~1.3 tall).
        public const string TargetScene = "Tutorial_01";
        private static readonly Vector3 OffsetFromKnight = new(6f, 3f, 0f);

        public static List<(string, string)> PreloadNames => new() { (SourceScene, SourcePath) };

        private readonly GameObject template;

        public VengeflySpawner(Dictionary<string, Dictionary<string, GameObject>> preloaded)
        {
            template = preloaded[SourceScene][SourcePath];

            // Vanilla enemies remember their death in your save via PersistentBoolItem.
            // Our copy would share the original's ID, so remove it: the copy is its own enemy
            // and respawns every time you enter the room.
            var persistence = template.GetComponent<PersistentBoolItem>();
            if (persistence != null)
                Object.DestroyImmediate(persistence);
        }

        public GameObject Spawn(Vector3 knightPosition)
        {
            Vector3 position = knightPosition + OffsetFromKnight;
            GameObject enemy = Object.Instantiate(template, position, Quaternion.identity);
            enemy.name = "HelloHallownest Vengefly";
            enemy.SetActive(true);   // preloaded templates are inactive
            return enemy;
        }
    }
}
