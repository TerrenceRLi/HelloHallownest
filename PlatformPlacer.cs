using System.Collections.Generic;
using Modding;
using UnityEngine;

namespace HelloHallownest
{
    // Adds extra floating platforms to King's Pass by copying existing platforms (preload technique).
    // Paths from The Glimmering Realm mod (Prefabs.cs): SMALL_PLATFORM and LARGE_PLATFORM.
    public class PlatformPlacer
    {
        public const string TargetScene = "Tutorial_01";

        private const string SmallScene = "Tutorial_01";
        private const string SmallPath = "_Scenery/plat_float_17";
        private const string LargeScene = "Crossroads_01";
        private const string LargePath = "_Scenery/plat_float_07";

        // Absolute room coordinates (Unity units). The Knight arrives at about (35.5, 11.4) when a
        // save is loaded in King's Pass. Press P in-game to see your current position.
        private static readonly Vector2[] SmallPositions =
        {
            new(40f, 14.5f),
            new(45f, 18f),
        };

        // The big platform: its left edge and top surface (world units). It sits up-LEFT of the
        // second small platform, in open air: the King's Pass rock wall starts at about x = 49
        // at this height (seen with DebugMod hitboxes), and the platform is 3.8 wide.
        private const float LargeLeftEdge = 39.5f;
        private const float LargeTop = 22f;

        public static List<(string, string)> PreloadNames => new() { (SmallScene, SmallPath), (LargeScene, LargePath) };

        private readonly GameObject small;
        private readonly GameObject large;
        private readonly Loggable log;

        public bool Ready => small != null || large != null;

        public PlatformPlacer(Dictionary<string, Dictionary<string, GameObject>> preloaded, Loggable log)
        {
            this.log = log;
            small = Get(preloaded, SmallScene, SmallPath);
            large = Get(preloaded, LargeScene, LargePath);
        }

        // Places all platforms. Returns the big platform's top-center (for the door), or null.
        public Vector2? PlaceAll()
        {
            if (small != null)
                foreach (var p in SmallPositions)
                    Spawn(small, new Vector3(p.x, p.y, small.transform.position.z), "HelloHallownest Platform");

            if (large == null)
                return null;

            // Spawn, measure its collider, then shift it so its left edge / top land where we want.
            GameObject big = Spawn(large, new Vector3(0, 0, large.transform.position.z), "HelloHallownest Big Platform");
            Physics2D.SyncTransforms();
            var col = big.GetComponentInChildren<Collider2D>();
            if (col == null)
            {
                log.LogWarn("Big platform has no collider");
                return null;
            }
            Bounds b = col.bounds;
            big.transform.position += new Vector3(LargeLeftEdge - b.min.x, LargeTop - b.max.y, 0);
            Physics2D.SyncTransforms();
            b = col.bounds;
            log.Log($"Big platform: x {b.min.x:F1}..{b.max.x:F1}, top {b.max.y:F1} (size {b.size.x:F1} x {b.size.y:F1})");
            return new Vector2(b.center.x, b.max.y);
        }

        private GameObject Get(Dictionary<string, Dictionary<string, GameObject>> preloaded, string scene, string path)
        {
            if (preloaded.TryGetValue(scene, out var objects) && objects.TryGetValue(path, out var go) && go != null)
            {
                var col = go.GetComponentInChildren<Collider2D>(true);
                log.Log($"Platform template {scene}/{path}: collider={(col ? col.GetType().Name : "none")}, " +
                        $"layer={(col ? LayerMask.LayerToName(col.gameObject.layer) : "-")}");
                return go;
            }
            log.LogWarn($"Platform '{path}' not found in {scene}");
            return null;
        }

        private static GameObject Spawn(GameObject template, Vector3 position, string name)
        {
            GameObject plat = Object.Instantiate(template, position, template.transform.rotation);
            plat.name = name;
            plat.SetActive(true);
            return plat;
        }
    }
}
