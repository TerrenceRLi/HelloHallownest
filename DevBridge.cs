using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;
using USceneManager = UnityEngine.SceneManagement.SceneManager;

namespace HelloHallownest
{
    // Developer bridge: lets tools outside the game run DevCommands while it's running.
    //
    // Folder: %USERPROFILE%\AppData\LocalLow\Team Cherry\Hollow Knight\HelloHallownest_bridge\
    //   cmd-<id>.txt   written by a tool: one command per line
    //   out-<id>.json  written back by the mod: a JSON array with one result per line
    //   ready.json     rewritten on every room change: { scene, knight, ... }
    // Only runs when the "DevBridge" setting is on. Also hot-reloads layout.json when it changes.
    public class DevBridge : MonoBehaviour
    {
        public static string Folder => Path.Combine(Application.persistentDataPath, "HelloHallownest_bridge");

        private static DevBridge instance;
        private float nextPoll, nextLayoutCheck;

        public static void Start(Modding.Loggable log)
        {
            if (instance != null) return;
            DevCommands.Log = log;
            DevCamera.Install();
            Directory.CreateDirectory(Folder);
            foreach (var pattern in new[] { "out-*.json", "cmd-*.txt", "ready.json" })
                foreach (var f in Directory.GetFiles(Folder, pattern))
                    File.Delete(f);   // stale requests/replies from an earlier session (only our own files)
            var go = new GameObject("HelloHallownest DevBridge");
            DontDestroyOnLoad(go);
            instance = go.AddComponent<DevBridge>();
            log.Log($"Dev bridge: listening in {Folder}");
        }

        public static void OnRoomEntered()
        {
            if (instance == null) return;
            instance.StartCoroutine(instance.WriteReadyLater());
        }

        private IEnumerator WriteReadyLater()
        {
            yield return new WaitForSeconds(0.5f);   // let the Knight finish entering
            var state = DevCommands.Run("state", out _);
            File.WriteAllText(Path.Combine(Folder, "ready.json"), DevCommands.ToJson(state));
        }

        private void Update()
        {
            float now = Time.unscaledTime;
            if (now >= nextPoll)
            {
                nextPoll = now + 0.2f;
                foreach (var file in Directory.GetFiles(Folder, "cmd-*.txt"))
                    StartCoroutine(Handle(file));
            }
            if (now >= nextLayoutCheck)
            {
                nextLayoutCheck = now + 1f;
                if (Layout.FileChanged && HeroController.instance != null)
                    Layout.Apply(USceneManager.GetActiveScene(), DevCommands.Log);
            }
        }

        private IEnumerator Handle(string file)
        {
            string id = Path.GetFileNameWithoutExtension(file).Substring(4);
            string[] lines;
            try { lines = File.ReadAllLines(file); File.Delete(file); }
            catch (IOException) { yield break; }   // still being written; next poll

            var results = new List<object>();
            foreach (var line in lines.Where(l => !string.IsNullOrWhiteSpace(l)))
            {
                object later = null;
                var result = DevCommands.Run(line, out var deferred, r => later = r);
                if (deferred != null)
                {
                    yield return StartCoroutine(deferred);
                    result = later;
                }
                results.Add(new { cmd = line, result });
            }
            File.WriteAllText(Path.Combine(Folder, $"out-{id}.json"), DevCommands.ToJson(results));
        }
    }
}
