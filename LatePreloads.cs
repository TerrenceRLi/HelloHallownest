using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using Modding;
using Newtonsoft.Json;
using UnityEngine;

namespace HelloHallownest
{
    // Objects the room editor copies from other rooms are preloaded at startup (GetPreloadNames). A copy taken from a
    // room that wasn't in the list when the game started used to need a restart. This loads such sources while the
    // game runs, the way the Modding API itself preloads: its scene repacker (Modding.UnitySceneRepacker, internal,
    // reached by reflection; native unityscenerepacker.dll) cuts just the requested objects out of the game's level
    // files into a small asset bundle in memory - no room is loaded, nothing in them runs. Each object is instantiated
    // inactive, kept across rooms, and handed to EditorEdits like a startup preload; the bundle is then unloaded.
    internal static class LatePreloads
    {
        private static readonly HashSet<(string scene, string path)> loading = new(), failed = new();
        private static int bundles;
        private static Loggable log;

        public static bool IsLoading(string scene, string path) => loading.Contains((scene, path));
        public static bool Failed(string scene, string path) => failed.Contains((scene, path));

        // Loads the sources not loaded yet (and not failed before), then calls done() on the main thread.
        public static void Request(IEnumerable<(string scene, string path)> wanted, Action done, Loggable logger)
        {
            log = logger;
            var todo = wanted.Distinct().Where(w => !loading.Contains(w) && !failed.Contains(w)).ToList();
            if (todo.Count == 0 || GameManager.instance == null) return;
            foreach (var w in todo) loading.Add(w);
            GameManager.instance.StartCoroutine(Run(todo, done));
        }

        private static IEnumerator Run(List<(string scene, string path)> todo, Action done)
        {
            var started = Time.realtimeSinceStartup;
            log?.Log($"Late preload: {todo.Count} object(s) from {string.Join(", ", todo.Select(t => t.scene).Distinct())} - loading without a restart");
            byte[] data = null;
            string error = null;
            Task<object> task = null;
            try { task = StartRepack(todo); }
            catch (Exception e) { error = e.Message; }
            if (task != null)
            {
                while (!task.IsCompleted) yield return null;
                if (task.IsFaulted) error = (task.Exception?.InnerException?.InnerException ?? task.Exception?.InnerException ?? task.Exception)?.Message;
                else
                {
                    var result = task.Result;   // (byte[] bundle, RepackStats stats)
                    data = result?.GetType().GetField("Item1")?.GetValue(result) as byte[];
                }
            }
            if (data == null || data.Length == 0)
            {
                Fail(todo, error ?? "the repacker returned nothing");
                yield break;
            }

            var load = AssetBundle.LoadFromMemoryAsync(data);
            yield return load;
            var bundle = load.assetBundle;
            if (bundle == null) { Fail(todo, "the repacked bundle couldn't be loaded"); yield break; }

            int got = 0;
            var staging = new GameObject("HelloHallownest Late Preload Staging");
            staging.SetActive(false);
            UnityEngine.Object.DontDestroyOnLoad(staging);
            foreach (var (scene, path) in todo)
            {
                var req = bundle.LoadAssetAsync<GameObject>($"{scene}/{path}.prefab");
                yield return req;
                loading.Remove((scene, path));
                if (req.asset is not GameObject prefab) { failed.Add((scene, path)); log?.LogWarn($"Late preload: {scene}/{path} not found"); continue; }
                // instantiate under an inactive parent so nothing in it wakes up, then keep it inactive across rooms
                var copy = UnityEngine.Object.Instantiate(prefab, staging.transform);
                copy.name = prefab.name;
                copy.SetActive(false);
                copy.transform.SetParent(null, false);
                UnityEngine.Object.DontDestroyOnLoad(copy);
                EditorEdits.AddPreloaded(scene, path, copy);
                got++;
            }
            UnityEngine.Object.Destroy(staging);
            bundle.Unload(false);   // the copies keep what they use
            log?.Log($"Late preload: {got}/{todo.Count} loaded in {Time.realtimeSinceStartup - started:0.0}s");
            if (got > 0) done?.Invoke();
        }

        private static Task<object> StartRepack(List<(string scene, string path)> todo)
        {
            var repacker = typeof(ModHooks).Assembly.GetType("Modding.UnitySceneRepacker", true);
            var modeType = repacker.GetNestedType("Mode", BindingFlags.Public | BindingFlags.NonPublic);
            var mode = Enum.Parse(modeType, "AssetBundle");
            var repack = repacker.GetMethod("Repack", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic)
                         ?? throw new MissingMethodException("UnitySceneRepacker.Repack");
            string json = JsonConvert.SerializeObject(todo.GroupBy(t => t.scene).ToDictionary(g => g.Key, g => g.Select(t => t.path).Distinct().ToList()));
            string name = $"hellohallownest_late_{++bundles}";   // unique: Unity refuses two loaded bundles with one name
            string dataPath = Application.dataPath;   // main thread only
            return Task.Run(() => repack.Invoke(null, new object[] { name, dataPath, json, mode }));
        }

        private static void Fail(List<(string scene, string path)> todo, string why)
        {
            foreach (var t in todo) { loading.Remove(t); failed.Add(t); }
            log?.LogWarn($"Late preload failed ({why}) - restart the game to load: {string.Join(", ", todo.Select(t => t.scene + "/" + t.path))}");
        }
    }
}
