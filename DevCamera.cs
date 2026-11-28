using UnityEngine;

namespace HelloHallownest
{
    // Developer free-look camera for inspecting rooms from tools (bridge commands `look`, `zoom`).
    // Pins the camera at any point - ignoring room limits and camera zones - and can zoom out like
    // DebugMod's Zoom In/Out (tk2dCamera.ZoomFactor: < 1 shows more of the room).
    internal static class DevCamera
    {
        public static bool Active;
        public static Vector2 Target;

        private static bool installed;

        // Install after CaveCamera so this override runs last.
        public static void Install()
        {
            if (installed) return;
            installed = true;
            On.CameraController.LateUpdate += (orig, self) =>
            {
                orig(self);
                if (!Active) return;
                var t = self.transform;
                t.position = new Vector3(Target.x, Target.y, t.position.z);
            };
        }

        public static float Zoom
        {
            get => GameCameras.instance != null ? GameCameras.instance.tk2dCam.ZoomFactor : 1f;
            set { if (GameCameras.instance != null) GameCameras.instance.tk2dCam.ZoomFactor = Mathf.Clamp(value, 0.1f, 4f); }
        }

        public static void Release()
        {
            Active = false;
            Zoom = 1f;
        }
    }
}
