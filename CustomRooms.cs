using DateTime = System.DateTime;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Modding;
using Newtonsoft.Json;
using UnityEngine;
using UScene = UnityEngine.SceneManagement.Scene;

namespace HelloHallownest
{
    // New rooms made in the room editor. Hollow Knight can only load the scenes it ships with, so a
    // new room borrows an existing one as a "host": a transition to the new room's name loads the
    // host instead, everything the host contains is switched off, the room gets its own size (camera
    // limits, black borders), and the editor edits stored under the new room's name build it
    // (rock blocks, copied art, transitions, shades...).
    //
    // editor-edits.json: "customRooms": { "NAME": { "host": "Crossroads_07", "width": 40, "height": 30 } }
    // Side effects of borrowing: to the game it *is* the host room (music, map visit, and a shade left
    // after dying there appears in the host room).
    public static class CustomRooms
    {
        public class Def { public string host; public float width = 40, height = 30; public bool bundle; public List<string> baked = new(); public string builtAt; }

        // copies (clone op ids) whose pictures are packed into the current real room: not built again -
        // unless they were edited after the build (Unbake), then the packed picture is hidden and the copy is built live
        public static bool IsBaked(string cloneId) => CurrentIsBundle && cloneId != null && !unbaked.Contains(cloneId) && defs.TryGetValue(Current, out var d) && d.baked != null && d.baked.Contains(cloneId);
        private static readonly HashSet<string> unbaked = new();
        private static readonly Dictionary<string, DateTime> bundleTimes = new();

        // When the current real room was built: the editor's builtAt, else the room file's time.
        public static DateTime? BuiltAt()
        {
            if (!CurrentIsBundle || Current == null) return null;
            if (defs.TryGetValue(Current, out var d) && DateTime.TryParse(d.builtAt, System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out var t)) return t;
            return bundleTimes.TryGetValue(Current, out var ft) ? ft : (DateTime?)null;
        }

        // Packed copies with edits newer than the build: build them live and hide their packed pictures (named
        // "art|LAYER|ORDER|ID"). Rooms built before ids were in the names can't hide them, so they stay packed.
        public static string Unbake(IEnumerable<string> ids)
        {
            unbaked.Clear();
            var want = new HashSet<string>(ids);
            if (want.Count == 0) return null;
            var art = UnityEngine.SceneManagement.SceneManager.GetActiveScene().GetRootGameObjects().FirstOrDefault(g => g.name == "_Art");
            var pics = art == null ? new List<GameObject>() : art.GetComponentsInChildren<SpriteRenderer>(true).Select(r => r.gameObject).ToList();
            if (!pics.Any(p => p.name.Split('|').Length >= 4))
                return $"{want.Count} packed copies were edited after the room was built - rebuild the room (Room > Build as real room) to see those edits";
            foreach (var p in pics)
            {
                var parts = p.name.Split('|');
                if (parts.Length >= 4 && want.Contains(parts[3])) p.SetActive(false);
            }
            unbaked.UnionWith(want);
            log?.Log($"Real room: {want.Count} packed copies edited since the build are built live: {string.Join(", ", want.Take(12).ToArray())}");
            return null;
        }

        // ---- real rooms: Unity scenes built by tools/build-room.sh, loaded from Mods/HelloHallownest/Rooms/*.room ----
        // The game loads them by name like its own rooms. What a game room needs and a bundle can't hold (the game's
        // own components) is added on entry: a copy of a real room's _SceneManager, and transitions copied from a
        // real gate (EditorEdits.MakeGate uses GateTemplate).
        private const string SceneManagerScene = "Crossroads_07", SceneManagerPath = "_SceneManager";
        private const string GateScene = "Crossroads_01", GatePath = "_Transition Gates/top2";   // a plain gate (top1's trigger starts off, switched on by a "Delay Collider" FSM)
        // each new room's host lends its _SceneManager (music, ambience, map area) to the room when it's a real room
        public static IEnumerable<(string, string)> PreloadNames
        {
            get
            {
                Load();
                return new[] { (SceneManagerScene, SceneManagerPath), (GateScene, GatePath) }
                    .Concat(defs.Values.Where(d => !string.IsNullOrEmpty(d.host)).Select(d => (d.host, SceneManagerPath))).Distinct().ToList();
            }
        }
        private static GameObject sceneManagerTemplate;
        private static readonly Dictionary<string, GameObject> hostSceneManagers = new();
        public static GameObject GateTemplate { get; private set; }
        private static readonly HashSet<string> bundleScenes = new();
        public static bool CurrentIsBundle { get; private set; }   // the loaded scene is the built room itself (not its host)

        public static void SetPreloaded(Dictionary<string, Dictionary<string, GameObject>> preloaded)
        {
            if (preloaded.TryGetValue(SceneManagerScene, out var a) && a.TryGetValue(SceneManagerPath, out var sm)) sceneManagerTemplate = sm;
            foreach (var kv in preloaded)
                if (kv.Value.TryGetValue(SceneManagerPath, out var hsm) && hsm != null) hostSceneManagers[kv.Key] = hsm;
            if (preloaded.TryGetValue(GateScene, out var b) && b.TryGetValue(GatePath, out var g)) GateTemplate = g;
        }

        private static string roomsDir;
        private static readonly HashSet<string> loadedFiles = new(System.StringComparer.OrdinalIgnoreCase);
        public static void LoadBundles(string modDir)
        {
            string dir = roomsDir = Path.Combine(modDir, "Rooms");
            if (!Directory.Exists(dir)) return;
            foreach (var file in Directory.GetFiles(dir, "*.room")) LoadBundle(file);
        }

        // A room built while the game is running (its file appeared after startup): load it on first use instead of
        // falling back to its host room.
        private static void LoadLate(string scene)
        {
            if (roomsDir == null || bundleScenes.Contains(scene)) return;
            string file = Path.Combine(roomsDir, scene.ToLowerInvariant() + ".room");
            if (File.Exists(file) && !loadedFiles.Contains(file)) { log?.Log($"Real room: {scene} was built after the game started - loading it now"); LoadBundle(file); }
        }

        private static void LoadBundle(string file)
        {
            {
                loadedFiles.Add(file);
                var bundle = AssetBundle.LoadFromFile(file);
                if (bundle == null) { log?.LogWarn($"Real room: could not load {file}"); return; }
                foreach (var path in bundle.GetAllScenePaths())
                {
                    bundleScenes.Add(Path.GetFileNameWithoutExtension(path));
                    bundleTimes[Path.GetFileNameWithoutExtension(path)] = File.GetLastWriteTime(file);
                    log?.Log($"Real room: {Path.GetFileNameWithoutExtension(path)} from {Path.GetFileName(file)}");
                }
            }
        }
        private class FileDefs { public Dictionary<string, Def> customRooms = new(); }

        public static string Pending { get; private set; }   // the next scene load is this custom room
        public static string Current { get; private set; }   // the active scene is this custom room (null = a normal room)
        public static Def CurrentDef => Current != null && defs.TryGetValue(Current, out var d) ? d : null;
        private static Dictionary<string, Def> defs = new();
        private static Loggable log;

        private static bool installed;
        public static void Install(Loggable l)
        {
            log = l;
            if (installed) return;
            installed = true;
            On.GameManager.RefreshTilemapInfo += OnRefreshTilemapInfo;
            On.CameraController.SceneInit += OnCameraSceneInit;
        }

        private static void Load()
        {
            try
            {
                defs = File.Exists(EditorEdits.FilePath)
                    ? JsonConvert.DeserializeObject<FileDefs>(File.ReadAllText(EditorEdits.FilePath))?.customRooms ?? new Dictionary<string, Def>()
                    : new Dictionary<string, Def>();
            }
            catch { defs = new Dictionary<string, Def>(); }
        }

        public static bool IsCustom(string name) { Load(); return name != null && defs.ContainsKey(name); }

        internal static bool CanLoadDestination(string name)
        {
            if (string.IsNullOrWhiteSpace(name)) return false;
            if (bundleScenes.Contains(name) || Application.CanStreamedLevelBeLoaded(name)) return true;
            Load();
            return defs.TryGetValue(name, out var room) && !string.IsNullOrEmpty(room?.host) &&
                   Application.CanStreamedLevelBeLoaded(room.host);
        }

        // On.GameManager.BeginSceneTransition: a transition to a custom room loads its host.
        public static void Redirect(GameManager.SceneLoadInfo info)
        {
            Load();
            if (info.SceneName != null && defs.TryGetValue(info.SceneName, out var wanted) && wanted.bundle) LoadLate(info.SceneName);
            // a built room is used only while the edits file says so (Room > Build as real room sets "bundle")
            if (info.SceneName != null && bundleScenes.Contains(info.SceneName) && (!defs.TryGetValue(info.SceneName, out var real) || real.bundle))
            {
                Pending = info.SceneName;   // a real scene: loads by its own name
                return;
            }
            if (info.SceneName != null && defs.TryGetValue(info.SceneName, out var missing) && missing.bundle && string.IsNullOrEmpty(missing.host))
            {
                // a real room whose bundle isn't loaded: the game would hang loading a scene it doesn't have.
                // Send the Knight back out of the transition he walked into instead.
                var gm = GameManager.instance;
                var back = Object.FindObjectsOfType<TransitionPoint>().FirstOrDefault(t => t.targetScene == info.SceneName);
                log?.LogError($"Real room {info.SceneName}: no Rooms/{info.SceneName.ToLowerInvariant()}.room loaded - staying in {gm.sceneName}");
                info.SceneName = gm.sceneName;
                if (back != null) info.EntryGateName = back.name;
                Pending = null;
                return;
            }
            if (info.SceneName != null && defs.TryGetValue(info.SceneName, out var d) && !string.IsNullOrEmpty(d.host))
            {
                log?.Log($"Custom room: {info.SceneName}[{info.EntryGateName}] -> host {d.host}");
                Pending = info.SceneName;
                info.SceneName = d.host;
            }
            else Pending = null;
        }

        // activeSceneChanged, before the editor edits are applied.
        public static void OnSceneChanged(UScene to)
        {
            Current = null;
            CurrentIsBundle = false;
            if (bundleScenes.Contains(to.name))
            {
                Current = to.name;
                CurrentIsBundle = true;
                // the bundle's materials were built by a newer Unity: use the game's own sprite material
                var spriteMat = new Material(Shader.Find("Sprites/Default"));
                foreach (var r in to.GetRootGameObjects().SelectMany(g => g.GetComponentsInChildren<SpriteRenderer>(true)))
                {
                    r.sharedMaterial = spriteMat;
                    // packed pictures are named "art|LAYER|ORDER" (the game's sorting layer ids aren't known when building)
                    var parts = r.gameObject.name.Split('|');
                    if (parts.Length >= 3 && parts[0] == "art")
                    {
                        r.sortingLayerName = parts[1];
                        if (int.TryParse(parts[2], out var order)) r.sortingOrder = order;
                    }
                }
                RenderSettings.skybox = null;
                // rock is built from the edits like in any room (so changes show without a rebuild); rooms built
                // before that have it packed in as well
                foreach (var g in to.GetRootGameObjects().Where(g => g.name == "_Rock")) g.SetActive(false);
                Load();
                var template = defs.TryGetValue(to.name, out var rd) && rd.host != null && hostSceneManagers.TryGetValue(rd.host, out var h) ? h : sceneManagerTemplate;
                if (!to.GetRootGameObjects().Any(r => r.GetComponent<SceneManager>() != null) && template != null)
                {
                    log?.Log($"Real room: {to.name} uses the scene settings (music, ambience) of {(template == sceneManagerTemplate ? SceneManagerScene : rd.host)}");
                    var sm = Object.Instantiate(template);
                    sm.name = "_SceneManager";
                    sm.SetActive(true);
                }
                log?.Log($"Real room: {to.name} entered");
                Pending = null;
                return;
            }
            if (Pending != null && defs.TryGetValue(Pending, out var d) && d.host == to.name)
            {
                Current = Pending;
                Blank(to);
                log?.Log($"Custom room: {Current} built in {to.name} ({d.width} x {d.height})");
            }
            Pending = null;
        }

        // Switch off everything the host contains, except its scene manager (music, environment) and the
        // tile map object the game reads the room's data from. Its transitions stay as inactive templates
        // for the new room's own (EditorEdits.MakeGate copies one).
        public const string HostGatePrefix = "HHHost ";
        private static void Blank(UScene scene)
        {
            foreach (var root in scene.GetRootGameObjects())
            {
                if (root.GetComponent<SceneManager>() != null || root.name == "_SceneManager") continue;
                if (root.name == "TileMap") { foreach (var c in root.GetComponentsInChildren<Collider2D>(true)) c.enabled = false; continue; }
                if (root.GetComponentsInChildren<TransitionPoint>(true).Any())
                {
                    // keep the parent active, switch off each gate (templates for new ones). Rename them too: the game
                    // finds the arrival gate by name, and would put the Knight at the host's own "left1" (Crossroads_49's
                    // is 160 units up) instead of the new room's gate of the same name.
                    foreach (var tp in root.GetComponentsInChildren<TransitionPoint>(true))
                    {
                        tp.gameObject.SetActive(false);
                        if (!tp.name.StartsWith(HostGatePrefix)) tp.gameObject.name = HostGatePrefix + tp.name;
                    }
                    foreach (Transform child in root.transform) if (!child.GetComponentsInChildren<TransitionPoint>(true).Any()) child.gameObject.SetActive(false);
                    foreach (var c in root.GetComponents<Component>()) if (c is Renderer r) r.enabled = false;
                    continue;
                }
                root.SetActive(false);
            }
        }

        // The room's size: the game takes it from the host's tile map; use the custom room's instead.
        private static void OnRefreshTilemapInfo(On.GameManager.orig_RefreshTilemapInfo orig, GameManager self, string targetScene)
        {
            if (bundleScenes.Contains(targetScene))
            {
                // a real room has no tk2d tile map; the size comes from the editor
                try { orig(self, targetScene); } catch (System.Exception e) { log?.Log($"Real room: no tile map ({e.GetType().Name}), using the editor's size"); }
            }
            else orig(self, targetScene);
            var d = SizeFor(targetScene);
            if (d == null) return;
            Set(self, "sceneWidth", d.width);
            Set(self, "sceneHeight", d.height);
        }

        private static void OnCameraSceneInit(On.CameraController.orig_SceneInit orig, CameraController self)
        {
            orig(self);
            var d = SizeFor(GameManager.instance?.sceneName);
            if (d == null) return;
            // the camera centre's upper limits (the lower ones are fixed at 14.6 / 8.3 by the game)
            Set(self, "xLimit", Mathf.Max(CaveCamera.VanillaMinX, d.width - CaveCamera.VanillaMinX));
            Set(self, "yLimit", Mathf.Max(8.3f, d.height - 8.3f));
        }

        // Every frame in a new room: the room's size and camera limits. The game sets them once per room from its
        // tile map; a real room has none, so the camera kept the previous room's limits (it stopped following the
        // Knight half way up Crossroads_1a_custom, at Crossroads_01's height).
        private static readonly System.Reflection.FieldInfo xLimitField = typeof(CameraController).GetField("xLimit", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic);
        private static readonly System.Reflection.FieldInfo yLimitField = typeof(CameraController).GetField("yLimit", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic);
        public static void Update()
        {
            if (Current == null || !defs.TryGetValue(Current, out var d)) return;
            var gm = GameManager.instance;
            var cam = GameCameras.instance != null ? GameCameras.instance.cameraController : null;
            if (gm == null || cam == null) return;
            float xl = Mathf.Max(CaveCamera.VanillaMinX, d.width - CaveCamera.VanillaMinX), yl = Mathf.Max(8.3f, d.height - 8.3f);
            if (xLimitField != null && !Mathf.Approximately((float)xLimitField.GetValue(cam), xl)) xLimitField.SetValue(cam, xl);
            if (yLimitField != null && !Mathf.Approximately((float)yLimitField.GetValue(cam), yl)) yLimitField.SetValue(cam, yl);
            if (!Mathf.Approximately(gm.sceneWidth, d.width)) Set(gm, "sceneWidth", d.width);
            if (!Mathf.Approximately(gm.sceneHeight, d.height)) Set(gm, "sceneHeight", d.height);
        }

        private static Def SizeFor(string scene)
        {
            if (scene != null && bundleScenes.Contains(scene)) { Load(); return defs.TryGetValue(scene, out var r) ? r : null; }
            string name = Pending ?? Current;
            return name != null && defs.TryGetValue(name, out var d) && d.host == scene ? d : null;
        }

        private static void Set(object target, string field, float value)
        {
            var f = target.GetType().GetField(field, System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic);
            if (f != null && f.FieldType == typeof(float)) f.SetValue(target, value);
            else log?.LogWarn($"Custom room: no float field {field} on {target.GetType().Name}");
        }
    }
}
