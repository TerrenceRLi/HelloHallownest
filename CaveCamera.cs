using UnityEngine;

namespace HelloHallownest
{
    // Hollow Knight's camera never lets its center go left of x = 14.6 (half the screen width),
    // so nothing left of a room's edge (x < 0) is ever shown.
    //
    // While Active (Knight inside the opened hidden cave), we let the game position the camera as
    // usual and then, right after (On.CameraController.LateUpdate), slide it further left toward
    // the Knight, down to MinX. When the Knight leaves, we ease back to wherever the game wants it
    // and then stop touching the camera. The rest of the game is unaffected.
    //
    // (A first version IL-patched the 14.6 constant in the camera code; that didn't work because
    // camera zones work out their limits once, when you enter them.)
    internal static class CaveCamera
    {
        public const float VanillaMinX = 14.6f;

        public static bool Active;       // set by HiddenCave each frame
        public static bool FollowHero;   // set by SecretTunnel: center on the Knight, ignoring the room's camera zones
        public static float MinX = VanillaMinX;

        private static bool installed, overriding;
        private static float camX;

        public static void Install()
        {
            if (installed) return;
            installed = true;
            On.CameraController.LateUpdate += OnLateUpdate;
        }

        private static void OnLateUpdate(On.CameraController.orig_LateUpdate orig, CameraController self)
        {
            orig(self);

            Transform t = self.transform;
            float gameX = t.position.x;                     // where the game put the camera this frame
            float k = 1f - Mathf.Exp(-Time.deltaTime * 6f);   // smooth, frame-rate independent easing

            if ((Active || FollowHero) && HeroController.instance != null)
            {
                if (!overriding) { overriding = true; camX = gameX; }
                float heroX = HeroController.instance.transform.position.x;
                float target = FollowHero ? heroX : Mathf.Clamp(heroX, MinX, gameX);
                camX = Mathf.Lerp(camX, target, k);
            }
            else if (overriding)
            {
                camX = Mathf.Lerp(camX, gameX, k);           // ease back, then hand control back
                if (Mathf.Abs(camX - gameX) < 0.02f) overriding = false;
            }

            if (overriding)
                t.position = new Vector3(camX, t.position.y, t.position.z);

            TownTunnel.Current?.ClampCamera(self);
            EditorFeatures.ClampCamera(self);
        }

        // Measure at z = 0, the gameplay plane. The viewport projection includes the live
        // zoom and letterboxing, so a fixed half-width would miss at different zoom levels.
        internal static Vector3? ViewportBottomLeft(Camera camera)
        {
            if (!camera) return null;
            var ray = camera.ViewportPointToRay(Vector3.zero);
            var plane = new Plane(Vector3.forward, Vector3.zero);
            return plane.Raycast(ray, out float distance) ? ray.GetPoint(distance) : (Vector3?)null;
        }

        internal static Vector3? ViewportTopRight(Camera camera)
        {
            if (!camera) return null;
            var ray = camera.ViewportPointToRay(Vector3.one);
            var plane = new Plane(Vector3.forward, Vector3.zero);
            return plane.Raycast(ray, out float distance) ? ray.GetPoint(distance) : (Vector3?)null;
        }

        public static void Reset()
        {
            Active = false;
            FollowHero = false;
            overriding = false;
        }
    }
}
