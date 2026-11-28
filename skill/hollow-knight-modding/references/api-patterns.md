# Modding API patterns (v77)

Source: https://github.com/hk-modding/api (`Assembly-CSharp/Mod.cs`, `ModHooks.cs`, `Patches/`,
`Examples/`). Docs: https://hk-modding.github.io/api/

## The mod class

```csharp
public class MyMod : Mod, ITogglableMod, IGlobalSettings<GlobalSettings>, IMenuMod
{
    public MyMod() : base("My Mod") { }
    public override string GetVersion() => GetType().Assembly.GetName().Version.ToString();

    public override List<(string, string)> GetPreloadNames() => new() { ("Tutorial_01", "_Props/Chest") };
    public override void Initialize(Dictionary<string, Dictionary<string, GameObject>> preloaded)
    {   // preloaded is null when re-enabled via the toggle - keep templates from the first call
        Initialize();
    }
    public override void Initialize() { /* add hooks */ }
    public void Unload() { /* remove every hook Initialize added */ }

    public static GlobalSettings Settings { get; private set; } = new();
    public void OnLoadGlobal(GlobalSettings s) => Settings = s ?? new();
    public GlobalSettings OnSaveGlobal() => Settings;

    public bool ToggleButtonInsideMenu => true;   // the on/off button goes on our page
    public List<IMenuMod.MenuEntry> GetMenuData(IMenuMod.MenuEntry? toggle) => ...;
}
```

- `IMenuMod` entries are option lists only (`Values` + `Saver(int)` + `Loader()`), no text input; put free
  text in the settings JSON. Map stored values to indexes (and fall back if a hand-edited value isn't in
  the list).
- Settings file: `<ClassName>.GlobalSettings.json` in LocalLow; written on quit / menu close.
- `PreloadSceneHooks()` returns `(scene, Func<IEnumerator>)` pairs that run on fully loaded scenes during
  preloading (switches preload mode to RepackScene, slower). Objects there are inactive: collider bounds
  are empty - compute geometry from transforms/points instead.
- Preloading logs `[ERROR] Finished preloading in Ns` (just a timing line) and one harmless
  "Couldn't find a Hero" NullReferenceException in Player.log. Missing preload paths only log a warning,
  so you can request two candidate paths (`"door_x"` and `"_Transition Gates/door_x"`) and use whichever loads.

## Hooks

- `ModHooks.*` events: `AttackHook`, `SoulGainHook(int->int)`, `TakeDamageHook`, `HeroUpdateHook`
  (every frame, Knight exists), `AfterSavegameLoadHook`, `NewGameHook`, `LanguageGetHook`,
  `BeforeSceneLoadHook`, `DrawBlackBordersHook(List<GameObject>)`, `GetPlayerBoolHook`/`Set...`.
- `On.<Type>.<Method>` (MMHOOK) wraps any game method: `On.HeroController.FinishedEnteringScene +=
  (orig, self, setHazardMarker, preventRunBob) => { orig(self, setHazardMarker, preventRunBob); ... }`.
  Overloads get suffixed names: `On.GameManager.SaveGame`, `SaveGame_Action1`, `SaveGame_int_Action1`.
  If the compiler accepts your delegate signature, it's right.
- `UnityEngine.SceneManagement.SceneManager.activeSceneChanged` fires before the new room's `Start`s:
  instantiate room additions there so they belong to the room and are destroyed on leaving.
- IL hooks (`MonoMod.Cil.ILCursor` + `ILHook`) work but are a last resort; a postfix `On.` hook that
  overrides the result was simpler and more predictable (e.g. camera position).

## Game objects and data

- `HeroController.instance` (Knight), `GameManager.instance` (`sceneName`, `GetSceneNameString()`,
  `sceneData.SaveMyState(PersistentBoolData)`, `LoadGameFromUI(slot)`), `PlayerData.instance` (fields
  like `geo`, `health`, `isInvincible`), `GameCameras.instance` (`cameraController`, `tk2dCam.ZoomFactor`,
  `hudCanvas`).
- PlayMaker: `go.LocateMyFSM("Chest Control")`, `fsm.FsmVariables.GetFsmInt("Geo Large")`,
  `fsm.FsmStates`, `state.Actions.OfType<FlingObjectsFromGlobalPool>()`, `fsm.SetState("Break")`,
  `fsm.ActiveStateName`. Edit actions after `SetActive(true)` (actions load on enable) but before the
  first update.
- `PersistentBoolItem.persistentBoolData.id/sceneName`: the saved "broken/opened/killed" state.
- Global pool prefabs: `ObjectPool.instance.startupPools` (`Geo Small/Med/Large` = 1/5/25 geo).
- UI text: `Modding.CanvasUtil.CreateCanvas(RenderMode.ScreenSpaceOverlay, new Vector2(1920,1080))`,
  `CreateTextPanel(canvas, text, size, anchor, new CanvasUtil.RectData(size, offset, min, max[, pivot]))`
  (Trajan font, rich text). `DontDestroyOnLoad` the canvas; `CanvasGroup.blocksRaycasts = false`.

## Optional integrations (without a hard dependency)

- **DebugMod** by reflection: type `DebugMod.DebugMod` (static `settings.ShowHitBoxes` 0/1/2,
  `playerInvincible`), `DebugMod.BindableFunctions.<Method>()` (ToggleInvincibility, ToggleNoclip,
  ZoomIn/Out, ToggleHUD...). Its key binds live in `DebugMod.GlobalSettings.json` (`binds`: name -> KeyCode name).
- **ModTerminal** (in-game console, DebugMod add-on, needs MagicUI): reference `Mods\ModTerminal\ModTerminal.dll`,
  put registration in its own class behind `ModHooks.GetMod("ModTerminal") != null`, call it after all mods
  loaded (first gameplay scene): `ModTerminalMod.Instance.PrimaryCommandTable.RegisterCommand(new
  Command("hh", new Func<string[], string>(Handler)))`. Names are lowercase letters only; `params string[]`
  takes the rest of the line; returned string is printed. Opened with DebugMod's "Toggle Terminal" bind.
