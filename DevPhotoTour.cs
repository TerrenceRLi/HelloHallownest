using System.Collections;
using System.IO;
using System.Text;
using Modding;
using UnityEngine;

namespace HelloHallownest
{
    // Developer tool: a scripted "photo tour" of the hidden cave. When enabled, entering King's Pass
    // takes control of the Knight, moves them through a fixed set of spots (breaking the wall and
    // opening the chest along the way), and saves an in-game screenshot at each one to
    //   %USERPROFILE%\AppData\LocalLow\Team Cherry\Hollow Knight\HelloHallownest_tour\
    // plus tour.txt with positions and shade states, so the visuals can be reviewed without playing.
    internal class DevPhotoTour
    {
        private readonly HiddenCave cave;
        private readonly Loggable log;
        private readonly ScreenMessage message;
        private bool running;

        public static string Folder => Path.Combine(Application.persistentDataPath, "HelloHallownest_tour");

        public DevPhotoTour(HiddenCave cave, Loggable log, ScreenMessage message)
        {
            this.cave = cave;
            this.log = log;
            this.message = message;
        }

        public void Start()
        {
            if (running || cave == null || !cave.IsBuilt) return;
            GameManager.instance.StartCoroutine(Run());
        }

        private IEnumerator Run()
        {
            running = true;
            Directory.CreateDirectory(Folder);
            foreach (var f in Directory.GetFiles(Folder)) File.Delete(f);
            var report = new StringBuilder();
            var hero = HeroController.instance;

            yield return new WaitForSeconds(1.5f);   // let the room finish settling
            hero.RelinquishControl();
            log.Log("Photo tour: started");

            float y = 11.4f;   // the Knight's height standing on the room's floor (y = 10)
            float chamber = cave.ChamberCenter;

            yield return Shot(report, "01_before_wall", 8f, y, 1.5f);

            if (cave.BreakWall()) report.AppendLine("wall: Break state entered");
            else report.AppendLine("wall: could not break (no FSM?)");
            yield return Shot(report, "02_wall_broken", 7f, y, 2.0f);

            yield return Shot(report, "03_tunnel", 3.0f, y, 1.5f);
            yield return Shot(report, "04_cave_entrance", -0.5f, y, 2.0f);
            yield return Shot(report, "05_cave_inside", chamber + 2.5f, y, 2.0f);

            if (cave.OpenChest()) report.AppendLine("chest: Open state entered");
            else report.AppendLine("chest: could not open (no FSM?)");
            yield return Shot(report, "06_chest_open", chamber + 2.5f, y, 2.5f);

            // All-around check while the cave is revealed: a 4x3 grid of free-look views tiled into one
            // image, so problems visible only from other camera positions (e.g. when jumping) show up.
            DevCamera.Install();
            object surveyResult = null;
            DevCommands.Run("survey 09_survey_cave -12 8 6 20 6 1", out var survey, r => surveyResult = r);
            if (survey != null) yield return GameManager.instance.StartCoroutine(survey);
            report.AppendLine("09_survey_cave: " + DevCommands.ToJson(surveyResult));
            File.Copy(Path.Combine(DevBridge.Folder, "09_survey_cave.png"), Path.Combine(Folder, "09_survey_cave.png"), true);

            yield return Shot(report, "07_back_in_room", 7f, y, 2.0f);
            yield return Shot(report, "08_room_overview", 12f, y, 2.0f);

            // ---- Secret tunnel (platform room x 153 -> Fury chest room) ----
            var tunnel = SecretTunnel.Current;
            if (tunnel != null && tunnel.IsBuilt)
            {
                yield return Shot(report, "10_tunnel_outside", 151.2f, 18.4f, 2.0f);
                report.AppendLine("tunnel left wall: " + (tunnel.BreakWall(right: false) ? "Break" : "FAILED"));
                yield return Shot(report, "11_tunnel_left_open", 151.2f, 18.4f, 2.0f);
                yield return Shot(report, "11b_tunnel_entering", 154.2f, 20.5f, 0.35f);   // mid-transition
                yield return Shot(report, "12_tunnel_inside", 157f, 20.5f, 1.5f);
                yield return Shot(report, "13_tunnel_end", 163.5f, 20.5f, 1.5f);
                report.AppendLine("tunnel right wall: " + (tunnel.BreakWall(right: true) ? "Break" : "FAILED"));
                yield return Shot(report, "14_tunnel_exit", 163.5f, 20.5f, 2.0f);
                yield return Shot(report, "15a_leaving", 167.5f, 21f, 0.3f);    // mid-fade while dropping out
                yield return Shot(report, "15_chest_room", 167.5f, 15.5f, 2.2f);
                yield return SurveyStep(report, "16_survey_tunnel_outside", "146 13 176 26 7 1");
                yield return Shot(report, "17_tunnel_inside_again", 159f, 20.5f, 1.5f);
                yield return SurveyStep(report, "18_survey_tunnel_inside", "149 17 171 23 7 1");
                // leaving through the left end, mid-fade
                yield return Shot(report, "19a_leaving_left", 151.2f, 18.4f, 0.2f);
                yield return Shot(report, "19b_leaving_left", 151.2f, 18.4f, 0.25f);
                yield return Shot(report, "19c_leaving_left", 151.2f, 18.4f, 0.3f);
            }
            else report.AppendLine("tunnel: not built");

            hero.RegainControl();
            File.WriteAllText(Path.Combine(Folder, "tour.txt"), report.ToString());
            log.Log($"Photo tour: done, screenshots in {Folder}");
            message?.Show("Photo tour done", 3f);
            running = false;

            if (HelloHallownest.Settings.QuitAfterTour)
            {
                yield return new WaitForSeconds(1f);
                log.Log("Photo tour: quitting the game (without saving)");
                Application.Quit();
            }
        }

        // ---------- Auto-load a save from the main menu ----------
        private static bool autoLoaded;

        // Called when the main menu scene loads. Once per game launch, waits for the menu to settle and
        // loads the configured save slot, as if its button had been clicked.
        public static void OnMainMenu(Loggable log)
        {
            int slot = HelloHallownest.Settings.AutoLoadSlot;
            if (autoLoaded || slot < 1 || slot > 4) return;
            autoLoaded = true;
            GameManager.instance.StartCoroutine(AutoLoad(slot, log));
        }

        private static IEnumerator AutoLoad(int slot, Loggable log)
        {
            yield return new WaitForSeconds(4f);   // title screen fade-in, menu setup
            log.Log($"Dev: auto-loading save slot {slot}");
            GameManager.instance.LoadGameFromUI(slot);
        }

        private IEnumerator SurveyStep(StringBuilder report, string name, string args)
        {
            DevCamera.Install();
            object result = null;
            DevCommands.Run($"survey {name} {args}", out var survey, r => result = r);
            if (survey != null) yield return GameManager.instance.StartCoroutine(survey);
            report.AppendLine($"{name}: " + DevCommands.ToJson(result));
            var src = Path.Combine(DevBridge.Folder, name + ".png");
            if (File.Exists(src)) File.Copy(src, Path.Combine(Folder, name + ".png"), true);
        }

        // Teleport, wait for the camera and shades to settle, then save a screenshot.
        private IEnumerator Shot(StringBuilder report, string name, float x, float y, float settle)
        {
            var hero = HeroController.instance;
            var rb = hero.GetComponent<Rigidbody2D>();
            hero.transform.position = new Vector3(x, y, hero.transform.position.z);
            if (rb) rb.velocity = Vector2.zero;

            float t = 0;
            while (t < settle)
            {
                // Keep the Knight in place while waiting (gravity / leftover velocity).
                if (rb) rb.velocity = new Vector2(0, Mathf.Min(rb.velocity.y, 0));
                t += Time.deltaTime;
                yield return null;
            }

            yield return new WaitForEndOfFrame();
            string path = Path.Combine(Folder, name + ".png");
            ScreenCapture.CaptureScreenshot(path);
            yield return null;   // the file is written at the end of this frame

            var cam = GameCameras.instance.cameraController.transform.position;
            string line = $"{name}: knight ({hero.transform.position.x:F2}, {hero.transform.position.y:F2}) " +
                          $"camera ({cam.x:F2}, {cam.y:F2}) {cave.DebugState} | tunnel {SecretTunnel.Current?.DebugState}";
            report.AppendLine(line);
            log.Log("Photo tour: " + line);
        }
    }
}
