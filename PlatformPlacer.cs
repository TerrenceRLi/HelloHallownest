using System.Collections.Generic;
using Modding;
using UnityEngine;

namespace HelloHallownest
{
    // Adds extra floating platforms to King's Pass by copying one of the room's own platforms.
    // Same preload technique as VengeflySpawner; path from The Glimmering Realm mod (Prefabs.cs).
    public class PlatformPlacer
    {
        public const string SourceScene = "Tutorial_01";
        public const string SourcePath = "_Scenery/plat_float_17";

        public const string TargetScene = "Tutorial_01";

        // Absolute room coordinates (Unity units). The Knight arrives at about (35.5, 11.4) when a
        // save is loaded in King's Pass; these make a staircase up and to the right of that spot.
        // Press P in-game to see your current position if you want to move them.
        private static readonly Vector2[] Positions =
        {
            new(40f, 14.5f),
            new(45f, 18f),
            new(50f, 21.5f),
        };

        public static List<(string, string)> PreloadNames => new() { (SourceScene, SourcePath) };

        private readonly GameObject template;

        public bool Ready => template != null;

        public PlatformPlacer(Dictionary<string, Dictionary<string, GameObject>> preloaded, Loggable log)
        {
            if (preloaded.TryGetValue(SourceScene, out var objects) && objects.TryGetValue(SourcePath, out var go))
            {
                template = go;
                // Diagnostics: a platform the Knight can stand on needs a 2D collider on a terrain layer.
                var col = go.GetComponentInChildren<Collider2D>(true);
                log.Log($"Platform template ready: collider={(col ? col.GetType().Name : "none")}, " +
                        $"layer={(col ? LayerMask.LayerToName(col.gameObject.layer) : "-")}");
            }
            else
            {
                log.LogWarn($"Platform '{SourcePath}' not found in {SourceScene}; platforms disabled");
            }
        }

        public void PlaceAll()
        {
            if (!Ready) return;
            foreach (var p in Positions)
            {
                GameObject plat = Object.Instantiate(template, new Vector3(p.x, p.y, template.transform.position.z),
                                                     template.transform.rotation);
                plat.name = "HelloHallownest Platform";
                plat.SetActive(true);
            }
        }

        public int Count => Positions.Length;
    }
}
