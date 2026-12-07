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
            "debug DEBUGMOD_FUNCTION | pd FIELD [VALUE] | look X Y [ZOOM] | look off | zoom Z | hud on|off | cave break|chest|state | tunnel break left|right | tunnel state | townplank break|state | attack left|right|up|down [X Y] | features | camtrace SECONDS [X Y] | export | goto SCENE GATE | survey NAME X0 Y0 X1 Y1 [STEP] [ZOOM] | pos | keep | quit  ('here' = the Knight's X Y)";

        private static readonly CultureInfo Inv = CultureInfo.InvariantCulture;
        private static float F(string s) => float.Parse(s, Inv);

        public static Modding.Loggable Log;

        private static Layout.Clone lastClone;
        private static GameObject lastCloneObject;
        private static Layout.Move lastMove;

        // For the in-game terminal: run a line and return readable text. Deferred commands
        // (shot, survey) run in the background and log their result.
        public static string RunText(string line)
        {
            object result = Run(line, out var deferred, r => Log?.Log($"{line} -> {ToJson(r)}"));
            if (deferred != null)
            {
                GameManager.instance.StartCoroutine(deferred);
                return $"started '{line}' - the result goes to ModLog.txt";
            }
            var jo = Newtonsoft.Json.Linq.JObject.FromObject(result);
            var items = jo["items"] as Newtonsoft.Json.Linq.JArray;
            jo.Remove("items");
            var text = new System.Text.StringBuilder(jo.ToString(Formatting.None));
            if (items != null)
                foreach (var it in items.Take(25))
                    text.Append("\n  ").Append(it["path"]).Append(" | ").Append(it["kind"]).Append(" | ").Append(it["rect"]?.ToString(Formatting.None));
            if (items != null && items.Count > 25) text.Append($"\n  ... {items.Count - 25} more");
            return text.ToString();
        }

        // Runs one command line. Some commands finish later (screenshots): they return a coroutine
        // that yields once the result is ready, and put it in `result` then.
        public static object Run(string line, out IEnumerator deferred, Action<object> deferredResult = null)
        {
            deferred = null;
            var a = Tokenize(line);
            if (a.Count == 0) return Err("empty command");
            // "here" = the Knight's position (expands to X Y)
            for (int i = a.Count - 1; i >= 1; i--)
                if (a[i] == "here" && HeroController.instance != null)
                {
                    var hp = HeroController.instance.transform.position;
                    a[i] = SceneQuery.R(hp.x).ToString(Inv);
                    a.Insert(i + 1, SceneQuery.R(hp.y).ToString(Inv));
                }
            string cmd = a[0].ToLowerInvariant();
            var scene = USceneManager.GetActiveScene();
            try
            {
                switch (cmd)
                {
                    case "help": return new { ok = true, help = Help };

                    case "text":   // what the in-game terminal shows for `hh <rest>` (same code path)
                        return new { ok = true, text = RunText(string.Join(" ", a.Skip(1).Select(x => x.Contains(" ") ? $"\"{x}\"" : x))) };

                    case "pos":
                    {
                        var hp = HeroController.instance.transform.position;
                        return new { ok = true, scene = scene.name, x = SceneQuery.R(hp.x), y = SceneQuery.R(hp.y) };
                    }

                    case "keep":   // save the last clone/move into layout.json (and re-apply it)
                    {
                        if (lastClone == null && lastMove == null) return Err("nothing to keep - clone or move something first");
                        var file = Layout.Load() ?? new Layout.File();
                        if (!file.rooms.TryGetValue(scene.name, out var room) || room == null) file.rooms[scene.name] = room = new Layout.Room();
                        string kept;
                        if (lastClone != null)
                        {
                            lastClone.id ??= $"c{room.clone.Count + 1}";
                            room.clone.Add(lastClone);
                            if (lastCloneObject) UnityEngine.Object.Destroy(lastCloneObject);   // the layout re-creates it
                            kept = $"clone {lastClone.id} of {lastClone.from} at ({lastClone.x}, {lastClone.y})";
                        }
                        else
                        {
                            room.move.RemoveAll(m => m.path == lastMove.path);
                            room.move.Add(lastMove);
                            kept = $"move {lastMove.path} to ({lastMove.x}, {lastMove.y})";
                        }
                        Layout.Save(file);
                        lastClone = null; lastMove = null; lastCloneObject = null;
                        return new { ok = true, kept, file = Layout.FilePath, report = Layout.Apply(scene, Log) };
                    }

                    case "state":
                    {
                        var hero = HeroController.instance;
                        var cameras = GameCameras.instance;
                        var cam = cameras != null ? cameras.cameraController.transform.position : Vector3.zero;
                        var viewMin = CaveCamera.ViewportBottomLeft(cameras?.mainCamera);
                        return new
                        {
                            ok = true,
                            scene = scene.name,
                            knight = hero ? new[] { SceneQuery.R(hero.transform.position.x), SceneQuery.R(hero.transform.position.y) } : null,
                            knightState = hero ? hero.hero_state.ToString() : null,
                            camera = new[] { SceneQuery.R(cam.x), SceneQuery.R(cam.y) },
                            cameraZ = SceneQuery.R(cam.z),
                            viewportBottomLeft = viewMin is Vector3 p ? new[] { SceneQuery.R(p.x), SceneQuery.R(p.y) } : null,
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

                    case "fields":   // fields PATH TYPE: public fields/properties of one component (reflection), e.g. "fields left1 TransitionPoint"
                    {
                        var go = Need(scene, a[1]);
                        var comp = go.GetComponents<Component>().FirstOrDefault(c => c != null && c.GetType().Name == a[2]);
                        if (comp == null) return Err($"{a[1]} has no {a[2]}");
                        var flags = System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic;
                        var vals = new Dictionary<string, string>();
                        foreach (var f in comp.GetType().GetFields(flags))
                            try { var v = f.GetValue(comp); vals[f.Name] = v is UnityEngine.Object uo ? (uo ? uo.name : "null") : v?.ToString(); } catch { }
                        return new { ok = true, path = SceneQuery.UniquePath(go.transform), pos = new[] { go.transform.position.x, go.transform.position.y }, fields = vals };
                    }

                    case "attack":   // a real nail swing: "attack side|up|down" (down only works in the air)
                    {
                        var hero = HeroController.instance;
                        if (a.Count > 1 && a[1] == "left") hero.FaceLeft();
                        if (a.Count > 1 && a[1] == "right") hero.FaceRight();
                        var dir = a.Count > 1 && a[1] == "up" ? GlobalEnums.AttackDirection.upward
                                : a.Count > 1 && a[1] == "down" ? GlobalEnums.AttackDirection.downward : GlobalEnums.AttackDirection.normal;
                        var m = typeof(HeroController).GetMethod("Attack", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public,
                                                                 null, new[] { typeof(GlobalEnums.AttackDirection) }, null);
                        if (m == null) return Err("HeroController.Attack not found");
                        if (a.Count > 3)   // "attack down X Y": teleport there first, same frame (in the air for a down-slash)
                        {
                            hero.transform.position = new Vector3(F(a[2]), F(a[3]), hero.transform.position.z);
                            Physics2D.SyncTransforms();
                        }
                        m.Invoke(hero, new object[] { dir });
                        return new { ok = true, dir = dir.ToString(), knight = new[] { hero.transform.position.x, hero.transform.position.y } };
                    }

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
                        lastClone = c; lastCloneObject = go; lastMove = null;
                        return new { ok = true, path = SceneQuery.PathOf(go.transform), bounds = Bounds(go) };
                    }

                    case "move":
                    {
                        var go = Need(scene, a[1]);
                        Layout.Place(go, F(a[2]), F(a[3]), a.Count > 4 ? F(a[4]) : (float?)null);
                        if (!go.name.StartsWith("HHDev") && !go.name.StartsWith("HHLayout"))
                        { lastMove = new Layout.Move { path = a[1], x = F(a[2]), y = F(a[3]), z = a.Count > 4 ? F(a[4]) : (float?)null }; lastClone = null; }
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

                    case "camtrace":   // "camtrace SECONDS [X Y]": optionally teleport, then record the view every 0.1 s
                    {
                        float secs = a.Count > 1 ? F(a[1]) : 2f;
                        Vector3? to = a.Count > 3 ? new Vector3(F(a[2]), F(a[3])) : (Vector3?)null;
                        deferred = CamTrace(secs, to, deferredResult);
                        return null;
                    }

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

                    // ---- free-look camera (screenshots of any spot, beyond room limits) ----
                    case "look":
                    {
                        if (a.Count > 1 && a[1] == "off")
                        {
                            DevCamera.Release();
                            return new { ok = true, look = "off" };
                        }
                        DevCamera.Target = new Vector2(F(a[1]), F(a[2]));
                        DevCamera.Active = true;
                        if (a.Count > 3) DevCamera.Zoom = F(a[3]);
                        return new { ok = true, camera = new[] { DevCamera.Target.x, DevCamera.Target.y }, zoom = DevCamera.Zoom };
                    }

                    case "zoom":
                        DevCamera.Zoom = F(a[1]);
                        return new { ok = true, zoom = DevCamera.Zoom };

                    case "hud":
                    {
                        bool on = a.Count < 2 || a[1] == "on";
                        GameCameras.instance.hudCanvas.gameObject.SetActive(on);
                        return new { ok = true, hud = on };
                    }

                    case "cave":   // hidden cave: "cave break" | "cave chest" | "cave state"
                    {
                        var cave = HiddenCave.Current;
                        if (cave == null || !cave.IsBuilt) return Err("hidden cave not built in this room");
                        string sub = a.Count > 1 ? a[1] : "state";
                        if (sub == "break") return new { ok = cave.BreakWall(), state = cave.DebugState };
                        if (sub == "chest") return new { ok = cave.OpenChest(), state = cave.DebugState };
                        return new { ok = true, state = cave.DebugState, chamberCenter = cave.ChamberCenter };
                    }

                    case "goto":   // goto SCENE GATE - a normal room transition, e.g. "goto Tutorial_01 right1"
                        GameManager.instance.BeginSceneTransition(new GameManager.SceneLoadInfo
                        {
                            SceneName = a[1],
                            EntryGateName = a.Count > 2 ? a[2] : "left1",
                            HeroLeaveDirection = GlobalEnums.GatePosition.unknown,
                            EntryDelay = 0f,
                            WaitForSceneTransitionCameraFade = true,
                            Visualization = GameManager.SceneLoadVisualizations.Default,
                            AlwaysUnloadUnusedAssets = false,
                        });
                        return new { ok = true, going = a[1] };

                    case "editortest":   // editortest FILE [PATH] [keep] | editortest off - test edits file instead of the user's
                    {
                        if (a[1] == "off") { EditorEdits.OverridePath = null; return new { ok = true, report = Layout.Apply(scene, Log) }; }
                        EditorEdits.OverridePath = a[1];
                        if (a.Contains("keep"))
                            return new { ok = true, kept = true, report = Layout.Apply(scene, Log) };   // stays on across rooms until "editortest off"
                        string report = Layout.Apply(scene, Log);
                        var probe = a.Count > 2 ? SceneQuery.Find(scene, a[2]) : null;
                        var cols = probe != null ? probe.GetComponents<Collider2D>().Select(c => new { kind = c.GetType().Name, c.enabled, points = SceneQuery.WorldPoints(c).Select(p => new[] { SceneQuery.R(p.x), SceneQuery.R(p.y) }) }).ToList() : null;
                        EditorEdits.OverridePath = null;
                        Layout.Apply(scene, Log);
                        return new { ok = true, report, probe = a.Count > 2 ? a[2] : null, colliders = cols };
                    }

                    case "export":   // current room -> HelloHallownest_export (for the room editor app); "export fresh" = as in a new game
                        deferred = a.Count > 1 && a[1] == "fresh" ? DevExport.RunFresh(Log, deferredResult) : DevExport.Run(scene, Log, deferredResult);
                        return null;

                    case "reskin":   // replaced pictures in this room (editor Library -> Reskin)
                        return new { ok = true, state = Reskin.State(scene) };

                    case "scenelist":   // every scene in the game's build, in build order
                    {
                        var names = new List<string>();
                        for (int i = 0; i < UnityEngine.SceneManagement.SceneManager.sceneCountInBuildSettings; i++)
                            names.Add(System.IO.Path.GetFileNameWithoutExtension(UnityEngine.SceneManagement.SceneUtility.GetScenePathByBuildIndex(i)));
                        return new { ok = true, count = names.Count, scenes = names };
                    }

                    case "exportmap":   // the game's painted world map -> HelloHallownest_export/map (map.png + map.json)
                        deferred = DevMap.Run(Log, deferredResult);
                        return null;

                    case "sprites":   // every sprite of this room, once, untransformed -> HelloHallownest_export/sprites (editor library)
                        deferred = DevSprites.Run(scene, Log, deferredResult);
                        return null;

                    case "features":   // editor shades / camera limits / breakables in this room
                        return new { ok = true, state = EditorFeatures.DebugState };

                    case "townplank":   // Dirtmouth tunnel: "townplank break" | "townplank state"
                    {
                        var town = TownTunnel.Current;
                        if (town == null || !town.IsBuilt) return Err("Dirtmouth tunnel not built in this room");
                        if (a.Count > 1 && a[1] == "break") return new { ok = town.BreakPlank(), state = town.DebugState };
                        return new { ok = true, state = town.DebugState };
                    }

                    case "tunnel":   // secret tunnel: "tunnel break left|right" | "tunnel state"
                    {
                        var tunnel = SecretTunnel.Current;
                        if (tunnel == null || !tunnel.IsBuilt) return Err("secret tunnel not built in this room");
                        if (a.Count > 2 && a[1] == "break") return new { ok = tunnel.BreakWall(a[2] == "right"), state = tunnel.DebugState };
                        return new { ok = true, state = tunnel.DebugState };
                    }

                    // grid of free-look views over a rectangle, tiled into one contact-sheet PNG
                    // (rows top to bottom = high y to low y; columns left to right = low x to high x)
                    case "survey":
                    {
                        float step = a.Count > 6 ? F(a[6]) : 6f, zoom = a.Count > 7 ? F(a[7]) : 1f;
                        bool follow = a.Count > 8 && a[8] == "follow";   // move the (frozen) Knight to each view: the hero light follows
                        deferred = Survey(a[1], F(a[2]), F(a[3]), F(a[4]), F(a[5]), step, zoom, deferredResult, follow);
                        return null;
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

        private static IEnumerator Survey(string name, float x0, float y0, float x1, float y1, float step, float zoom, Action<object> done, bool follow = false)
        {
            // follow: the Knight is moved to every view with physics frozen, so rooms that are dark away from the hero
            // (the hero's light/vignette) look as a player would see them there
            var hero = HeroController.instance;
            var rb = follow && hero ? hero.GetComponent<Rigidbody2D>() : null;
            Vector3 heroWas = hero ? hero.transform.position : Vector3.zero;
            bool kinWas = rb && rb.isKinematic;
            if (rb) { rb.velocity = Vector2.zero; rb.isKinematic = true; }
            var xs = new List<float>(); for (float x = x0; x <= x1 + 1e-4f; x += step) xs.Add(x);
            var ys = new List<float>(); for (float y = y1; y >= y0 - 1e-4f; y -= step) ys.Add(y);   // top row first
            int cw = 480, ch = Mathf.RoundToInt(cw * (float)Screen.height / Screen.width);
            var sheet = new Texture2D(cw * xs.Count, ch * ys.Count, TextureFormat.RGB24, false);

            var hud = GameCameras.instance.hudCanvas.gameObject;
            bool hudWas = hud.activeSelf;
            hud.SetActive(false);
            DevCamera.Active = true;
            DevCamera.Zoom = zoom;

            for (int r = 0; r < ys.Count; r++)
            for (int c = 0; c < xs.Count; c++)
            {
                DevCamera.Target = new Vector2(xs[c], ys[r]);
                if (rb) { rb.velocity = Vector2.zero; hero.transform.position = new Vector3(xs[c], ys[r] - 3f, hero.transform.position.z); }
                yield return new WaitForSecondsRealtime(follow ? 0.8f : 0.4f);
                yield return new WaitForEndOfFrame();
                var shot = ScreenCapture.CaptureScreenshotAsTexture();
                var rt = RenderTexture.GetTemporary(cw, ch);
                Graphics.Blit(shot, rt);
                var prev = RenderTexture.active;
                RenderTexture.active = rt;
                sheet.ReadPixels(new Rect(0, 0, cw, ch), c * cw, (ys.Count - 1 - r) * ch);
                RenderTexture.active = prev;
                RenderTexture.ReleaseTemporary(rt);
                UnityEngine.Object.Destroy(shot);
                // 2px white grid lines between cells
                for (int i = 0; i < cw; i++) { sheet.SetPixel(c * cw + i, (ys.Count - 1 - r) * ch, Color.white); sheet.SetPixel(c * cw + i, (ys.Count - 1 - r) * ch + 1, Color.white); }
                for (int j = 0; j < ch; j++) { sheet.SetPixel(c * cw, (ys.Count - 1 - r) * ch + j, Color.white); sheet.SetPixel(c * cw + 1, (ys.Count - 1 - r) * ch + j, Color.white); }
            }
            sheet.Apply();
            Directory.CreateDirectory(DevBridge.Folder);
            string path = Path.Combine(DevBridge.Folder, name + ".png");
            File.WriteAllBytes(path, sheet.EncodeToPNG());
            UnityEngine.Object.Destroy(sheet);

            DevCamera.Release();
            if (rb) { hero.transform.position = heroWas; rb.velocity = Vector2.zero; rb.isKinematic = kinWas; }
            hud.SetActive(hudWas);
            done?.Invoke(new { ok = true, path, columnsX = xs, rowsY = ys, zoom });
        }

        private static IEnumerator CamTrace(float secs, Vector3? to, Action<object> done)
        {
            var hero = HeroController.instance;
            if (to is Vector3 t)
            {
                hero.transform.position = new Vector3(t.x, t.y, hero.transform.position.z);
                var rb = hero.GetComponent<Rigidbody2D>(); if (rb) rb.velocity = Vector2.zero;
            }
            var samples = new List<string>();
            float start = Time.time, next = 0f;
            while (Time.time - start <= secs)
            {
                float e = Time.time - start;
                if (e >= next)
                {
                    next += 0.1f;
                    var cam = GameCameras.instance?.cameraController;
                    var lo = cam != null ? CaveCamera.ViewportBottomLeft(cam.cam) : null;
                    var p = hero.transform.position;
                    samples.Add($"{e:F1}s knight ({p.x:F1},{p.y:F1}) view-left {lo?.x:F2} view-bottom {lo?.y:F2}");
                }
                yield return null;
            }
            done(new { ok = true, samples });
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
                    alpha = r is SpriteRenderer sa ? (float?)Math.Round(sa.color.a, 2) : null,
                    shader = r.sharedMaterial && r.sharedMaterial.shader ? r.sharedMaterial.shader.name : null,
                }).ToList(),
                colliders = go.GetComponents<Collider2D>().Select(c => new
                {
                    kind = c.GetType().Name, trigger = c.isTrigger, enabled = c.enabled,
                    points = SceneQuery.WorldPoints(c).Take(60).Select(p => new[] { SceneQuery.R(p.x), SceneQuery.R(p.y) }).ToList(),
                }).ToList(),
                fsms = go.GetComponents<PlayMakerFSM>().Select(f => $"{f.FsmName} [{f.ActiveStateName}]").ToList(),
                fsmVars = go.GetComponents<PlayMakerFSM>().ToDictionary(f => f.FsmName + "#" + f.GetInstanceID(), f =>
                    f.FsmVariables.IntVariables.Select(v => $"int {v.Name}={v.Value}")
                     .Concat(f.FsmVariables.FloatVariables.Select(v => $"float {v.Name}={v.Value}"))
                     .Concat(f.FsmVariables.BoolVariables.Select(v => $"bool {v.Name}={v.Value}"))
                     .Concat(f.FsmVariables.StringVariables.Select(v => $"string {v.Name}={v.Value}"))
                     .Concat(f.FsmStates.Select(st => $"state {st.Name}: " + string.Join(",", st.Actions.Select(a => a.GetType().Name))))
                     .ToList()),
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
