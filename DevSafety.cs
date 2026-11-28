using System;
using Modding;

namespace HelloHallownest
{
    // While a developer mode is on (dev bridge or photo tour), nobody is controlling the Knight and
    // the game is quit from tools - so protect the player's save:
    //   - every GameManager.SaveGame overload is skipped (the game saves on death AND on quit)
    //   - the Knight takes no damage
    // (An unattended dev session once let the extra Vengefly kill the Knight; the death was saved.)
    internal static class DevSafety
    {
        public static bool Active => HelloHallownest.Settings.DevBridge || HelloHallownest.Settings.PhotoTour;

        private static Loggable log;
        private static bool installed;

        public static void Install(Loggable logger)
        {
            log = logger;
            if (installed) return;
            installed = true;
            On.GameManager.SaveGame += (orig, self) => { if (Skip()) return; orig(self); };
            On.GameManager.SaveGame_Action1 += (orig, self, callback) => { if (Skip()) { callback?.Invoke(true); return; } orig(self, callback); };
            On.GameManager.SaveGame_int_Action1 += (orig, self, slot, callback) => { if (Skip()) { callback?.Invoke(true); return; } orig(self, slot, callback); };
            On.HeroController.TakeDamage += (orig, self, go, side, amount, hazardType) => { if (!Active) orig(self, go, side, amount, hazardType); };
        }

        private static bool Skip()
        {
            if (!Active) return false;
            log?.Log("Dev safety: save skipped (developer mode is on)");
            return true;
        }
    }
}
