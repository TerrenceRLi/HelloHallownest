using System.Linq;
using System.Collections.Generic;
using Modding;
using Scene = UnityEngine.SceneManagement.Scene;
using USceneManager = UnityEngine.SceneManagement.SceneManager;

namespace HelloHallownest
{
    // ITogglableMod:            can be switched on/off from the in-game Mods menu.
    // IGlobalSettings<T>:       the API saves/loads GlobalSettings as JSON for us.
    // IMenuMod:                 adds a settings page under Options > Mods.
    public class HelloHallownest : Mod, ITogglableMod, IGlobalSettings<GlobalSettings>, IMenuMod
    {
        public static HelloHallownest Instance { get; private set; }

        public static GlobalSettings Settings { get; private set; } = new();

        private int swings;
        private bool inGameplay;   // true while in a gameplay room (not menus/cutscenes)
        private ScreenMessage screenMessage;
        private SwingCounter swingCounter;
        private VengeflySpawner vengeflySpawner;
        private PlatformPlacer platformPlacer;
        private SecretRoom secretRoom;
        private HiddenCave hiddenCave;
        private SecretTunnel secretTunnel;
        private TownTunnel townTunnel;
        private DevPhotoTour photoTour;

        public HelloHallownest() : base("Hello Hallownest") { }

        // Shown in the top-left mod list on the main menu.
        public override string GetVersion() => GetType().Assembly.GetName().Version.ToString();

        // --- Settings (IGlobalSettings) ---
        public void OnLoadGlobal(GlobalSettings s) => Settings = s ?? new GlobalSettings();
        public GlobalSettings OnSaveGlobal() => Settings;

        // --- Menu (IMenuMod) ---
        // true: put the mod's on/off button on our page instead of on the main Mods list.
        public bool ToggleButtonInsideMenu => true;
        public List<IMenuMod.MenuEntry> GetMenuData(IMenuMod.MenuEntry? toggleButtonEntry) =>
            ModMenu.Build(toggleButtonEntry, Settings, ApplySettings);

        // --- Preloading ---
        // Objects listed here are copied out of their rooms at game startup and passed to Initialize.
        public override List<(string, string)> GetPreloadNames()
        {
            var names = new List<(string, string)>();
            names.AddRange(VengeflySpawner.PreloadNames);
            names.AddRange(PlatformPlacer.PreloadNames);
            names.AddRange(SecretRoom.PreloadNames);
            names.AddRange(HiddenCave.PreloadNames);
            names.AddRange(TownTunnel.PreloadNames);
            names.AddRange(EditorFeatures.PreloadNames);
            names.AddRange(CustomRooms.PreloadNames);
            names.AddRange(EditorEdits.PreloadNames());   // objects the room editor copies from other rooms
            names.AddRange(StyleLighting.PreloadNames);   // reference _SceneManagers for reskinned rooms' lighting
            return names.Distinct().ToList();
        }

        // Developer scene scan (see DevDump.cs); returns nothing when DevDump.Enabled is false.
        public override (string, System.Func<System.Collections.IEnumerator>)[] PreloadSceneHooks() => DevDump.Hooks;

        // Runs once at startup with the preloaded objects. When re-enabled via the toggle the API
        // calls Initialize() without preloads, so we keep the spawner from the first call.
        public override void Initialize(Dictionary<string, Dictionary<string, UnityEngine.GameObject>> preloadedObjects)
        {
            if (preloadedObjects != null && preloadedObjects.ContainsKey(VengeflySpawner.SourceScene))
                vengeflySpawner = new VengeflySpawner(preloadedObjects);
            if (preloadedObjects != null)
            {
                platformPlacer = new PlatformPlacer(preloadedObjects, this);
                secretRoom = new SecretRoom(preloadedObjects, this);
                hiddenCave = new HiddenCave(preloadedObjects, this);
                EditorEdits.SetPreloaded(preloadedObjects);
                StyleLighting.SetPreloaded(preloadedObjects);
                EditorFeatures.SetTemplates(preloadedObjects);
                CustomRooms.SetPreloaded(preloadedObjects);
                secretTunnel = new SecretTunnel(preloadedObjects, this);
                townTunnel = new TownTunnel(preloadedObjects, this);
            }
            Initialize();
        }

        // Runs when the game loads mods (and again when re-enabled via the toggle).
        public override void Initialize()
        {
            Instance = this;
            Log("Hello Hallownest!");

            screenMessage = ScreenMessage.Create();
            swingCounter = new SwingCounter();
            // If re-enabled mid-game via the toggle, pick up where we are.
            inGameplay = IsGameplayScene(USceneManager.GetActiveScene().name);
            swingCounter.SetCount(swings);
            ApplySettings();

            ModHooks.AttackHook += OnAttack;
            ModHooks.SoulGainHook += OnSoulGain;
            ModHooks.AfterSavegameLoadHook += OnSaveLoaded;
            ModHooks.NewGameHook += OnNewGame;
            ModHooks.HeroUpdateHook += OnHeroUpdate;
            USceneManager.activeSceneChanged += OnSceneChanged;
            On.HeroController.FinishedEnteringScene += OnFinishedEnteringScene;

            CaveCamera.Install();
            CustomRooms.Install(this);
            CustomRooms.LoadBundles(System.IO.Path.GetDirectoryName(typeof(HelloHallownest).Assembly.Location));
            DevSafety.Install(this);   // no saves / no damage while a developer mode is on
            if (Settings.DevBridge)
                DevBridge.Start(this);

            // With many mods, loading can finish after the main menu is already showing.
            if (USceneManager.GetActiveScene().name == "Menu_Title")
                DevPhotoTour.OnMainMenu(this);
            On.GameManager.BeginSceneTransition += OnBeginSceneTransition;
        }

        // Runs when the mod is toggled off. Undo everything Initialize did.
        public void Unload()
        {
            ModHooks.AttackHook -= OnAttack;
            ModHooks.SoulGainHook -= OnSoulGain;
            ModHooks.AfterSavegameLoadHook -= OnSaveLoaded;
            ModHooks.NewGameHook -= OnNewGame;
            ModHooks.HeroUpdateHook -= OnHeroUpdate;
            USceneManager.activeSceneChanged -= OnSceneChanged;
            On.HeroController.FinishedEnteringScene -= OnFinishedEnteringScene;
            On.GameManager.BeginSceneTransition -= OnBeginSceneTransition;

            if (screenMessage != null)
                UnityEngine.Object.Destroy(screenMessage.gameObject);
            screenMessage = null;
            swingCounter?.Destroy();
            swingCounter = null;
            townTunnel?.Deactivate();
            Instance = null;
        }

        // Called after any menu change so it takes effect immediately.
        private void ApplySettings()
        {
            if (screenMessage != null)
                screenMessage.SetFontSize(Settings.FontSize);
            swingCounter?.SetVisible(Settings.ShowSwingCounter && inGameplay);
        }

        // The counter is per play session: it restarts when a save is loaded or a new game starts.
        private void OnSaveLoaded(SaveGameData _) => ResetSwings();
        private void OnNewGame() => ResetSwings();

        private void ResetSwings()
        {
            swings = 0;
            swingCounter?.SetCount(0);
        }

        private void OnAttack(GlobalEnums.AttackDirection direction)
        {
            swings++;
            swingCounter?.SetCount(swings);
            if (Settings.LogSwings)
                Log($"Nail swing #{swings} ({direction})");
        }

        // Called by the game each time a nail hit gives soul. `amount` is the vanilla value
        // (11 normally, 6 when filling reserve vessels, plus Soul Catcher/Eater bonuses).
        // Whatever we return is what the player actually gets. A full vessel is 99; a spell costs 33.
        private int OnSoulGain(int amount)
        {
            int boosted = UnityEngine.Mathf.RoundToInt(amount * Settings.SoulMultiplier);
            if (Settings.LogSwings)
                Log($"Soul gain: {amount} -> {boosted}");
            return boosted;
        }

        // Runs every frame while the Knight exists. Press P to log/show the Knight's position,
        // handy for choosing where to put platforms or spawn enemies.
        private void OnHeroUpdate()
        {
            if (originalRooms) goto position;
            if (Settings.AddHiddenCave)
                hiddenCave?.Update(HeroController.instance);
            if (Settings.AddSecretTunnel)
                secretTunnel?.Update(HeroController.instance);
            townTunnel?.Update(HeroController.instance);
            EditorFeatures.Update(HeroController.instance);
            CustomRooms.Update();
        position:
            if (!UnityEngine.Input.GetKeyDown(UnityEngine.KeyCode.P))
                return;
            var pos = HeroController.instance.transform.position;
            string where = $"{USceneManager.GetActiveScene().name} ({pos.x:F1}, {pos.y:F1})";
            Log($"Knight position: {where}");
            screenMessage?.Show($"Position\n<size={Settings.FontSize * 7 / 12}>{where}</size>", 2f);
        }

        // On. hook on GameManager.BeginSceneTransition: runs whenever any door/exit starts a room
        // change. `info` says where it's going; we may rewrite it before the game acts on it.
        private void OnBeginSceneTransition(On.GameManager.orig_BeginSceneTransition orig, GameManager self,
                                            GameManager.SceneLoadInfo info)
        {
            if (OriginalRooms.On) { orig(self, info); return; }   // the user's original-rooms switch
            CustomRooms.Redirect(info);   // a new room made in the editor loads its host room
            if (Settings.AddSecretRoom)
                secretRoom?.RedirectTransition(self.sceneName, info);
            orig(self, info);
        }

        // On. hook: wraps the game's own HeroController.FinishedEnteringScene method.
        // We call the original first, then act - by now the Knight is placed in the room.
        private void OnFinishedEnteringScene(On.HeroController.orig_FinishedEnteringScene orig,
                                             HeroController self, bool setHazardMarker, bool preventRunBob)
        {
            orig(self, setHazardMarker, preventRunBob);

            if (Settings.PhotoTour && Settings.AddHiddenCave && USceneManager.GetActiveScene().name == HiddenCave.Scene && hiddenCave != null)
            {
                photoTour ??= new DevPhotoTour(hiddenCave, this, screenMessage);
                photoTour.Start();
            }

            if (!Settings.SpawnVengefly || vengeflySpawner == null || originalRooms)
                return;
            if (USceneManager.GetActiveScene().name != VengeflySpawner.TargetScene)
                return;

            var enemy = vengeflySpawner.Spawn(self.transform.position);
            enemy.SetActive(!DevSafety.Active);   // keep it out of photos and away from the unattended Knight
            Log($"Spawned Vengefly at {enemy.transform.position} (Knight at {self.transform.position})");
        }

        private bool originalRooms;   // OriginalRooms.On, read once per room change
        private void OnSceneChanged(Scene from, Scene to)
        {
            Log($"Entered scene: {to.name}");

            if (to.name == "Menu_Title")
                DevPhotoTour.OnMainMenu(this);

            inGameplay = IsGameplayScene(to.name);
            swingCounter?.SetVisible(Settings.ShowSwingCounter && inGameplay);
            originalRooms = OriginalRooms.On;
            if (originalRooms)
            {
                // every room exactly as the original game: none of the room changes below
                CaveCamera.Active = false;
                if (IsGameplayScene(to.name)) { TerminalCommands.TryRegister(this); DevBridge.OnRoomEntered(); }
                Log($"Original rooms (original-rooms.flag): {to.name} left as in the game");
                goto message;
            }

            // Room-structure changes go here: the new room is now the active scene, so
            // anything we Instantiate belongs to it and is cleaned up when we leave.
            if (Settings.AddPlatforms && to.name == PlatformPlacer.TargetScene && platformPlacer is { Ready: true })
            {
                var bigTop = platformPlacer.PlaceAll();
                Log($"Placed platforms in {to.name}");

                // The door stands centered on the big platform.
                if (Settings.AddSecretRoom && bigTop is UnityEngine.Vector2 top && secretRoom is { Ready: true })
                    secretRoom.PlaceDoor(top.x, top.y);
            }

            secretRoom?.OnSceneChanged(to);

            // Data-driven edits from layout.json (after the code-built ones, so it can refer to them).
            if (IsGameplayScene(to.name))
            {
                TerminalCommands.TryRegister(this);   // after all mods have loaded
                EditorFeatures.ResetEachVisit = Settings.ResetHiddenCave || Settings.PhotoTour;
                CustomRooms.OnSceneChanged(to);   // before the edits: a custom room's host is emptied first
                Layout.Apply(to, this);
                DevBridge.OnRoomEntered();
            }

            if (Settings.AddHiddenCave)
                hiddenCave?.OnSceneChanged(to, Settings.ResetHiddenCave || Settings.PhotoTour);   // the tour always starts with the wall intact
            else
                CaveCamera.Active = false;
            if (Settings.AddSecretTunnel)
                secretTunnel?.OnSceneChanged(to, Settings.ResetHiddenCave || Settings.PhotoTour);
            townTunnel?.OnSceneChanged(to, Settings.ResetHiddenCave || Settings.PhotoTour);
        message:
            if (!Settings.ShowRoomMessage || !inGameplay)
                return;

            string message = Settings.MessageText;
            string roomName = secretRoom is { InSecretRoom: true } ? "Secret Room" : to.name;
            if (Settings.ShowRoomName)
                message += $"\n<size={Settings.FontSize * 7 / 12}>{roomName}</size>";

            screenMessage.Show(message, Settings.MessageSeconds);
        }

        // Skip the title screen, loading/quit scenes and cutscenes.
        private static bool IsGameplayScene(string name) =>
            !(name.StartsWith("Menu_")
              || name.StartsWith("Cinematic_")
              || name.StartsWith("Cutscene_")
              || name.StartsWith("End_")
              || name is "Quit_To_Menu" or "Opening_Sequence" or "Pre_Menu_Intro" or "PermaDeath" or "PermaDeath_Unlock");
    }
}
