using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using Newtonsoft.Json;
using UnityEngine;
using USceneManager = UnityEngine.SceneManagement.SceneManager;

namespace HelloHallownest
{
    // Text commands that inspect and edit the running game; each returns JSON.
    // Shared by the dev bridge (file channel, for tools) and, later, an in-game console.
    public static class DevCommands
    {
        public const string Help =
            "state | find X Y [R] | box X0 Y0 X1 Y1 [colliders|sprites] | inspect PATH | tp X Y | " +
            "clone PATH X Y [scale] [flip] | move PATH X Y [Z] | hide PATH | show PATH | disable PATH | enable PATH | " +
            "delete PATH | order PATH N | z PATH Z | layout reload | shot [NAME] | hitboxes 0|1|2 | invincible on|off | " +
            "debug DEBUGMOD_FUNCTION | pd FIELD [VALUE] | quit";

        private static readonly CultureInfo Inv = CultureInfo.InvariantCulture;
        private static float F(string s) => float.Parse(s, Inv);

        public static Modding.Loggable Log;

        // Runs one command line. Some commands finish later (screenshots): they return a coroutine
        // that yields once the result is ready, and put it in `result` then.
        public static object Run(string line, out IEnumerator deferred, Action<object> deferredResult = null)
        {
            deferred = null;
            var a = Tokenize(line);
            if (a.Count == 0) return Err("empty command");
            string cmd = a[0].ToLowerInvariant();
            var scene = USceneManager.GetActiveScene();
            try
            {
                switch (cmd)
                {
                    case "help": return new { ok = true, help = Help };

                    case "state":
                    {
                        var hero = HeroController.instance;
                        var cam = GameCameras.instance != null ? GameCameras.instance.cameraController.transform.position : Vector3.zero;
                        return new
                        {
                            ok = true,
                            scene = scene.name,
                            knight = hero ? new[] { SceneQuery.R(hero.transform.position.x), SceneQuery.R(hero.transform.position.y) } : null,
                            knightState = hero ? hero.hero_state.ToString() : null,
                            camera = new[] { SceneQuery.R(cam.x), SceneQuery.R(cam.y) },
                            layout = Layout.FilePath,
                        };
                    }

                    case "find":   // objects whose drawn or collider bounds come within R of a point
                    {
                        var p = new Vector2(F(a[1]), F(a[2]));
                        float r = a.Count > 3 ? F(a[3]) : 1.5f;
                        var box = new Rect(p.x - r, p.y - r, 2 * r, 2 * r);
                        return new { ok = true, items = Describe(scene, box, true, true).Take(80).ToList() };
                    }

                    case "box":
                    {
                        var box = Rect.MinMaxRect(F(a[1]), F(a[2]), F(a[3]), F(a[4]));
                        string what = a.Count > 5 ? a[5].ToLowerInvariant() : "all";
                        return new { ok = true, items = Describe(scene, box, what != "colliders", what != "sprites").Take(200).ToList() };
                    }

                    case "inspect": return Inspect(Need(scene, a[1]));

                    case "tp":
                    {
                        var hero = HeroController.instance;
                        hero.transform.position = new Vector3(F(a[1]), F(a[2]), hero.transform.position.z);
                        var rb = hero.GetComponent<Rigidbody2D>();
                        if (rb) rb.velocity = Vector2.zero;
                        return new { ok = true };
                    }

                    case "clone":
                    {
                        var src = Need(scene, a[1]);
                        var c = new Layout.Clone { from = a[1], x = F(a[2]), y = F(a[3]), scale = a.Count > 4 ? F(a[4]) : 1f, flip = a.Count > 5 && a[5] == "flip" };
                        var go = Layout.CloneObject(src, c);
                        go.name = "HHDev " + src.name;
                        return new { ok = true, path = SceneQuery.PathOf(go.transform), bounds = Bounds(go) };
                    }

                    case "move":
                    {
                        var go = Need(scene, a[1]);
                        Layout.Place(go, F(a[2]), F(a[3]), a.Count > 4 ? F(a[4]) : (float?)null);
                        return new { ok = true, bounds = Bounds(go) };
                    }

                    case "hide": case "show":
                    {
                        var go = Need(scene, a[1]);
                        foreach (var r in go.GetComponentsInChildren<Renderer>(true)) r.enabled = cmd == "show";
                        return new { ok = true };
                    }

                    case "disable": case "enable":
                        Need(scene, a[1]).SetActive(cmd == "enable");
                        return new { ok = true };

                    case "delete":
                        UnityEngine.Object.Destroy(Need(scene, a[1]));
                        return new { ok = true };

                    case "order":
                    {
                        int n = int.Parse(a[2], Inv);
                        foreach (var r in Need(scene, a[1]).GetComponentsInChildren<Renderer>(true)) r.sortingOrder = n;
                        return new { ok = true };
                    }

                    case "z":
                    {
                        var t = Need(scene, a[1]).transform;
                        t.position = new Vector3(t.position.x, t.position.y, F(a[2]));
                        return new { ok = true };
                    }

                    case "layout":
                        return new { ok = true, report = Layout.Apply(scene, Log) };

                    case "shot":
                    {
                        string name = a.Count > 1 ? a[1] : DateTime.Now.ToString("HHmmss");
                        string path = Path.Combine(DevBridge.Folder, name + ".png");
                        deferred = Capture(path, deferredResult);
                        return null;
                    }

                    // ---- DebugMod (optional; reached by reflection so this mod doesn't depend on it) ----
                    case "hitboxes":
                    {
                        var settings = DebugModStatic("settings");
                        var field = settings?.GetType().GetField("ShowHitBoxes");
                        if (field == null) return Err("DebugMod not loaded");
                        field.SetValue(settings, int.Parse(a[1], Inv));   // 0 off, 1 main hitboxes, 2 all
                        return new { ok = true, showHitBoxes = field.GetValue(settings) };
                    }

                    case "invincible":
                    {
                        bool on = a.Count < 2 || a[1] == "on" || a[1] == "1" || a[1] == "true";
                        PlayerData.instance.isInvincible = on;
                        SetDebugModStatic("playerInvincible", on);    // keeps DebugMod's own toggle in sync
                        return new { ok = true, invincible = PlayerData.instance.isInvincible };
                    }

                    case "debug":   // any DebugMod BindableFunctions method, e.g. "debug ToggleNoclip"
                    {
                        var method = AppDomain.CurrentDomain.GetAssemblies()
                            .SelectMany(asm => { try { return asm.GetTypes(); } catch { return new Type[0]; } })
                            .Where(t => t.Namespace == "DebugMod" && t.Name == "BindableFunctions")
                            .Select(t => t.GetMethod(a[1], System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static))
                            .FirstOrDefault(m => m != null && m.GetParameters().Length == 0);
                        if (method == null) return Err($"DebugMod function '{a[1]}' not found");
                        method.Invoke(null, null);
                        return new { ok = true, called = method.Name };
                    }

                    case "pd":   // PlayerData field: "pd geo" reads, "pd geo 500" writes
                    {
                        var f = typeof(PlayerData).GetField(a[1]);
                        if (f == null) return Err($"no PlayerData field '{a[1]}'");
                        if (a.Count > 2)
                            f.SetValue(PlayerData.instance, Convert.ChangeType(a[2], f.FieldType, Inv));
                        return new { ok = true, field = a[1], value = f.GetValue(PlayerData.instance) };
                    }

                    case "quit":
                        Log?.Log("Dev bridge: quitting the game (without saving)");
                        Application.Quit();
                        return new { ok = true };

                    default:
                        return Err($"unknown command '{cmd}'. {Help}");
                }
            }
            catch (ArgumentOutOfRangeException)
            {
                return Err($"missing arguments for '{cmd}'. {Help}");
            }
            catch (Exception e)
            {
                return Err($"{cmd}: {e.GetType().Name}: {e.Message}");
            }
        }

        private static Type DebugModType() => AppDomain.CurrentDomain.GetAssemblies()
            .Select(asm => asm.GetType("DebugMod.DebugMod", false)).FirstOrDefault(t => t != null);

        private static object DebugModStatic(string name)
        {
            var t = DebugModType();
            const System.Reflection.BindingFlags flags = System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static;
            return t?.GetField(name, flags)?.GetValue(null) ?? t?.GetProperty(name, flags)?.GetValue(null, null);
        }

        private static void SetDebugModStatic(string name, object value)
        {
            var f = DebugModType()?.GetField(name, System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static);
            f?.SetValue(null, value);
        }

        private static IEnumerator Capture(string path, Action<object> done)
        {
            yield return new WaitForEndOfFrame();
            ScreenCapture.CaptureScreenshot(path);
            yield return null;
            yield return null;   // written at the end of the capture frame
            done?.Invoke(new { ok = true, path });
        }

        // ---------- describing objects ----------

        private static IEnumerable<object> Describe(UnityEngine.SceneManagement.Scene scene, Rect box, bool sprites, bool colliders)
        {
            foreach (var go in SceneQuery.All(scene))
            {
                if (sprites)
                    foreach (var r in go.GetComponents<Renderer>())
                    {
                        if (r.GetType().Name == "ParticleSystemRenderer") continue;
                        var b = r.bounds;
                        if (b.size == Vector3.zero || !box.Overlaps(Rect.MinMaxRect(b.min.x, b.min.y, b.max.x, b.max.y))) continue;
                        if (b.size.x > 40 || b.size.y > 40) continue;   // full-room planes
                        yield return new
                        {
                            path = SceneQuery.PathOf(go.transform), kind = r.GetType().Name, active = go.activeInHierarchy && r.enabled,
                            rect = SceneQuery.Rect(b), z = SceneQuery.R(go.transform.position.z), order = r.sortingOrder,
                            layer = r.sortingLayerName, material = r.sharedMaterial ? r.sharedMaterial.name : null,
                        };
                    }
                if (colliders)
                    foreach (var c in go.GetComponents<Collider2D>())
                    {
                        var pts = SceneQuery.WorldPoints(c);
                        if (pts.Length == 0) continue;
                        float x0 = pts.Min(p => p.x), y0 = pts.Min(p => p.y), x1 = pts.Max(p => p.x), y1 = pts.Max(p => p.y);
                        if (!box.Overlaps(Rect.MinMaxRect(x0, y0, x1, y1))) continue;
                        yield return new
                        {
                            path = SceneQuery.PathOf(go.transform), kind = c.GetType().Name, active = go.activeInHierarchy && c.enabled,
                            layer = LayerMask.LayerToName(go.layer), trigger = c.isTrigger,
                            rect = new[] { SceneQuery.R(x0), SceneQuery.R(y0), SceneQuery.R(x1), SceneQuery.R(y1) },
                            // full outline for small shapes; long terrain outlines only inside the query box
                            points = (pts.Length <= 12 ? pts : pts.Where(p => box.Contains(p))).Take(60)
                                     .Select(p => new[] { SceneQuery.R(p.x), SceneQuery.R(p.y) }).ToList(),
                        };
                    }
            }
        }

        private static object Inspect(GameObject go)
        {
            var t = go.transform;
            return new
            {
                ok = true,
                path = SceneQuery.PathOf(t),
                active = go.activeInHierarchy,
                position = new[] { SceneQuery.R(t.position.x), SceneQuery.R(t.position.y), SceneQuery.R(t.position.z) },
                scale = new[] { SceneQuery.R(t.lossyScale.x), SceneQuery.R(t.lossyScale.y) },
                drawn = Bounds(go),
                layer = LayerMask.LayerToName(go.layer),
                components = go.GetComponents<Component>().Where(c => c != null).Select(c => c.GetType().Name).ToList(),
                renderers = go.GetComponents<Renderer>().Select(r => new
                {
                    kind = r.GetType().Name, enabled = r.enabled, order = r.sortingOrder, layer = r.sortingLayerName,
                    material = r.sharedMaterial ? r.sharedMaterial.name : null, queue = r.sharedMaterial ? r.sharedMaterial.renderQueue : 0,
                    sprite = r is SpriteRenderer sr && sr.sprite ? sr.sprite.name : null,
                }).ToList(),
                colliders = go.GetComponents<Collider2D>().Select(c => new
                {
                    kind = c.GetType().Name, trigger = c.isTrigger, enabled = c.enabled,
                    points = SceneQuery.WorldPoints(c).Take(60).Select(p => new[] { SceneQuery.R(p.x), SceneQuery.R(p.y) }).ToList(),
                }).ToList(),
                fsms = go.GetComponents<PlayMakerFSM>().Select(f => $"{f.FsmName} [{f.ActiveStateName}]").ToList(),
                children = t.Cast<Transform>().Select(c => c.name).ToList(),
            };
        }

        private static float[] Bounds(GameObject go) => SceneQuery.DrawnBounds(go) is Bounds b ? SceneQuery.Rect(b) : null;

        // ---------- parsing ----------

        private static GameObject Need(UnityEngine.SceneManagement.Scene scene, string path) =>
            SceneQuery.Find(scene, path) ?? throw new Exception($"object '{path}' not found");

        private static object Err(string message) => new { ok = false, error = message };

        // Splits on spaces; "double quotes" keep paths with spaces together.
        private static List<string> Tokenize(string line)
        {
            var parts = new List<string>();
            var cur = new System.Text.StringBuilder();
            bool quoted = false;
            foreach (char ch in line.Trim())
            {
                if (ch == '"') { quoted = !quoted; continue; }
                if (ch == ' ' && !quoted) { if (cur.Length > 0) { parts.Add(cur.ToString()); cur.Clear(); } continue; }
                cur.Append(ch);
            }
            if (cur.Length > 0) parts.Add(cur.ToString());
            return parts;
        }

        public static string ToJson(object o) => JsonConvert.SerializeObject(o, Formatting.None);
    }
}
