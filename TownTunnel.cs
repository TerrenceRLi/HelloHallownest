using System.Collections.Generic;
using System.Linq;
using Modding;
using UnityEngine;
using UScene = UnityEngine.SceneManagement.Scene;

namespace HelloHallownest
{
    // Dirtmouth: the tunnel carved in the room editor at the bottom left (it leads to King's Pass).
    //
    // - The plank over its shaft is King's Pass's real breakable floor ("Break Floor 1": hit it to break
    //   it, debris and sounds included). Its pieces go exactly where the editor's copies of them were
    //   placed, and those copies are hidden. Saved like the cave walls, with the same "reset each
    //   visit" setting.
    // - A soft-edged shade covers the tunnel unless the Knight is inside it: from Dirtmouth it looks
    //   like solid rock, and a broken plank leaves a black hole. Inside, the game applies level 1 darkness.
    // The tunnel's shape comes from the room's carve edits, so it follows changes made in the editor.
    public class TownTunnel
    {
        public const string Scene = "Town";
        private const string PlankScene = "Tutorial_01", PlankPath = "_Scenery/Break Floor 1";
        private const string PlankId = "HelloHallownest Town Plank";
        private const string ExitName = "left2";
        public static readonly List<(string, string)> PreloadNames = new() { (PlankScene, PlankPath) };

        private const int TunnelDarkness = 1;
        private const float Soft = 1.2f;        // the shade fades out over this distance around the tunnel
        private const float FadeSpeed = 3f;     // ~0.35 s
        private const float KnightViewClearance = 1.5f;
        // The shade sits at this depth, not over everything: the room's foreground rocks (further in
        // front) still show over it, as they do over the rock. Tunnel decorations in front of it that
        // are mostly inside the tunnel fade with it instead.
        private const float ShadeZ = -2f;

        private readonly GameObject plankTemplate;
        private readonly Loggable log;
        private readonly List<(SpriteRenderer r, Color c)> frontArt = new();

        private GameObject plank, shade;
        private SpriteRenderer shadeRenderer;
        private BoxCollider2D tunnelExit;
        private float tunnelFloor;
        private List<Rect> tunnel = new();
        private readonly List<GameObject> hiddenCopies = new();
        private int editsVersion;
        private bool active, inside;
        private int? outsideDarkness;
        private float phase = 1f, sinceBuilt;   // phase: 1 = covered, 0 = shown

        public static TownTunnel Current { get; private set; }
        public bool IsBuilt => active;
        public string DebugState => $"plank={(PlankBroken ? "broken" : plank != null ? "intact" : "none")} inside={inside} cover={phase:F2} tunnel={string.Join(" ", tunnel.Select(r => $"[{r.xMin},{r.yMin}..{r.xMax},{r.yMax}]"))}";
        private bool PlankBroken => plank != null && plank.transform.Find("Solid") is Transform s && s.GetComponent<Collider2D>() is Collider2D c && (!c.enabled || !s.gameObject.activeInHierarchy);

        public TownTunnel(Dictionary<string, Dictionary<string, GameObject>> preloaded, Loggable log)
        {
            this.log = log;
            if (preloaded.TryGetValue(PlankScene, out var objs) && objs.TryGetValue(PlankPath, out var p) && p != null) plankTemplate = p;
            else log.LogWarn("Town tunnel: breakable floor template not found");
        }

        public bool BreakPlank()
        {
            var fsm = plank?.LocateMyFSM("break_floor");
            if (fsm == null) return false;
            fsm.SetState("Break");
            return true;
        }

        // After the editor edits are applied (they make the carves and the plank copies).
        public void OnSceneChanged(UScene to, bool resetEachVisit)
        {
            active = false;
            tunnelExit = null;
            // Scene entry applies the destination's lighting through the game's own reset.
            outsideDarkness = null;
            Current = this;
            if (to.name != Scene) return;
            tunnel = EditorEdits.Carves.ToList();
            if (tunnel.Count == 0) return;   // nothing carved (yet)

            if (resetEachVisit)
                GameManager.instance.sceneData.SaveMyState(new PersistentBoolData { id = PlankId, sceneName = Scene, activated = false, semiPersistent = false });
            BuildPlank();
            tunnelFloor = tunnel.Min(r => r.yMin);
            FindTunnelExit(to);
            shade = null; shadeRenderer = null; frontArt.Clear();
            if (!EditorFeatures.HasShades)   // the room's own shade items (made in the editor) replace the built-in shade and darkness
            {
                BuildShade();
                FindFrontArt(to);
            }
            inside = false;
            phase = 1f;
            sinceBuilt = 0f;
            active = true;
            log.Log($"Town tunnel: built - {DebugState}");
        }

        private List<(string child, GameObject copy)> PlankCopies() =>
            EditorEdits.Clones.Where(c => c.fromScene == PlankScene && c.from.StartsWith(PlankPath + "/"))
                              .Select(c => (c.from.Substring(PlankPath.Length + 1), c.go)).ToList();

        private void BuildPlank()
        {
            plank = null;
            hiddenCopies.Clear();
            editsVersion = EditorEdits.Version;
            var copies = PlankCopies();
            if (plankTemplate == null || copies.Count == 0) { log.LogWarn("Town tunnel: no copied plank pieces found"); return; }

            plank = Object.Instantiate(plankTemplate);
            plank.name = PlankId;
            if (plank.GetComponent<PersistentBoolItem>() is PersistentBoolItem pbi)
            {
                pbi.persistentBoolData.id = PlankId;
                pbi.persistentBoolData.sceneName = Scene;
            }
            // The whole floor moves with the solid piece; then each piece goes where its copy is.
            var anchor = copies.FirstOrDefault(c => c.child == "Solid");
            if (anchor.copy == null) anchor = copies[0];
            var templatePiece = plankTemplate.transform.Find(anchor.child);
            if (templatePiece != null)
                plank.transform.position += anchor.copy.transform.position - templatePiece.position;
            foreach (var (child, copy) in copies)
            {
                var piece = plank.transform.Find(child);
                if (piece == null) continue;
                piece.SetPositionAndRotation(copy.transform.position, copy.transform.rotation);
                piece.localScale = copy.transform.localScale;
                piece.gameObject.SetActive(true);   // they come switched off with the preloaded floor; its FSM hides them when broken
            }
            plank.SetActive(true);
            HideCopies(copies);
            Physics2D.SyncTransforms();
            var solid = plank.transform.Find("Solid")?.GetComponent<Collider2D>();
            log.Log($"Town tunnel: plank at {plank.transform.position} from {copies.Count} copied pieces" +
                    (solid != null ? $", solid x[{solid.bounds.min.x:F2}..{solid.bounds.max.x:F2}] y[{solid.bounds.min.y:F2}..{solid.bounds.max.y:F2}]" : ""));
        }

        private void HideCopies(List<(string child, GameObject copy)> copies)
        {
            foreach (var (_, copy) in copies) { copy.SetActive(false); hiddenCopies.Add(copy); }
        }

        // ---------- Shade ----------

        // One generated texture: opaque over the carved tunnel, fading out over `Soft` units around it.
        // Its upper fade reaches into the plank's thickness, covering the opening up to the surface.
        private void BuildShade()
        {
            var bounds = tunnel.Aggregate((a, b) => Rect.MinMaxRect(Mathf.Min(a.xMin, b.xMin), Mathf.Min(a.yMin, b.yMin), Mathf.Max(a.xMax, b.xMax), Mathf.Max(a.yMax, b.yMax)));
            float cap = bounds.yMax;   // top of the shade
            var solid = plank?.transform.Find("Solid")?.GetComponent<Collider2D>();
            if (solid != null) cap = Mathf.Min(cap, solid.bounds.min.y + 0.5f);
            var R = Rect.MinMaxRect(bounds.xMin - Soft, bounds.yMin - Soft, bounds.xMax + Soft, cap + 0.3f);

            const int ppu = 16;
            int w = Mathf.CeilToInt(R.width * ppu), h = Mathf.CeilToInt(R.height * ppu);
            var px = new Color32[w * h];
            for (int j = 0; j < h; j++)
                for (int i = 0; i < w; i++)
                {
                    float x = R.xMin + (i + 0.5f) / ppu, y = R.yMin + (j + 0.5f) / ppu;
                    float d = tunnel.Min(r => Distance(r, x, y));
                    float a = 1f - Mathf.SmoothStep(0f, 1f, (d - 0.3f) / (Soft - 0.3f));   // fully dark 0.3 units past the edge
                    if (y > cap) a *= 1f - Mathf.SmoothStep(0f, 1f, (y - cap) / 0.3f);
                    px[j * w + i] = new Color32(0, 0, 0, (byte)Mathf.RoundToInt(Mathf.Clamp01(a) * 255));
                }
            var tex = new Texture2D(w, h) { wrapMode = TextureWrapMode.Clamp };
            tex.SetPixels32(px);
            tex.Apply();
            shade = new GameObject("HelloHallownest Town Tunnel Shade");
            shade.transform.position = new Vector3(R.xMin, R.yMin, ShadeZ);
            shadeRenderer = shade.AddComponent<SpriteRenderer>();
            shadeRenderer.sprite = Sprite.Create(tex, new Rect(0, 0, w, h), Vector2.zero, ppu);
            shadeRenderer.sharedMaterial = new Material(Shader.Find("Sprites/Default"));
        }

        // Sprites in front of the shade that are mostly inside the tunnel (its decorations): faded out
        // while the tunnel is covered.
        private void FindFrontArt(UScene scene)
        {
            frontArt.Clear();
            foreach (var r in scene.GetRootGameObjects().SelectMany(g => g.GetComponentsInChildren<SpriteRenderer>()))
            {
                if (!r.enabled || r.sprite == null || r.transform.position.z >= ShadeZ) continue;
                if (r.transform.root.name.StartsWith("HelloHallownest") || r.GetComponentInParent<HeroController>() != null) continue;
                Bounds b = r.bounds;
                float area = b.size.x * b.size.y;
                if (area <= 0f) continue;
                float inTunnel = tunnel.Sum(t => Mathf.Max(0f, Mathf.Min(b.max.x, t.xMax) - Mathf.Max(b.min.x, t.xMin)) *
                                                 Mathf.Max(0f, Mathf.Min(b.max.y, t.yMax) - Mathf.Max(b.min.y, t.yMin)));
                if (inTunnel / area >= 0.4f) frontArt.Add((r, r.color));
            }
            log.Log($"Town tunnel: {frontArt.Count} decorations in front fade with the shade: " + string.Join(", ", frontArt.Select(f => f.r.name)));
        }

        private static float Distance(Rect r, float x, float y)
        {
            float dx = Mathf.Max(r.xMin - x, 0f, x - r.xMax), dy = Mathf.Max(r.yMin - y, 0f, y - r.yMax);
            return Mathf.Sqrt(dx * dx + dy * dy);
        }

        private void FindTunnelExit(UScene scene)
        {
            var exit = scene.GetRootGameObjects().SelectMany(g => g.GetComponentsInChildren<TransitionPoint>())
                            .FirstOrDefault(g => g.name == ExitName && g.targetScene == PlankScene);
            tunnelExit = exit != null ? exit.GetComponent<BoxCollider2D>() : null;
        }

        // Run after the native camera has followed the Knight. Read the exit's live bounds
        // because the game's GateSnap can move it after the editor creates the transition.
        // Sideways only (the user didn't want the height fixed). The limit's edge is eased: on entering it
        // moves in from the view's current left edge, on leaving it slides away, so the view glides.
        private float? limitX;
        internal void ClampCamera(CameraController controller)
        {
            if (!active || EditorFeatures.HasCameras || CaveCamera.ViewportBottomLeft(controller.cam) is not Vector3 viewMin) { limitX = null; return; }
            float k = sinceBuilt < 0.6f ? 1f : 1f - Mathf.Exp(-Time.deltaTime * 2.5f);
            bool on = inside && tunnelExit && tunnelExit.isActiveAndEnabled;
            if (on)
            {
                float target = tunnelExit.bounds.max.x;
                limitX ??= Mathf.Min(viewMin.x, target);
                limitX = Mathf.Lerp(limitX.Value, target, k);
            }
            else if (limitX != null)
            {
                limitX = Mathf.Lerp(limitX.Value, limitX.Value - 3f, k);   // recedes ~7 units/s; the game's camera follows it
                if (limitX < viewMin.x - 2f) { limitX = null; return; }
            }
            else return;
            float shift = Mathf.Max(0f, limitX.Value - viewMin.x);
            if (shift <= 0f) return;
            var position = controller.transform.position;
            position.x += shift;
            controller.transform.position = position;
        }

        // Match the shade's inside test so crossing between the tunnel's carve rectangles
        // does not fire a false exit or reset the game's vignette.
        internal static int? ApplyDarkness(HeroController hero, int level)
        {
            if (!hero) return null;
            var vignette = hero.transform.Find("Vignette");
            var control = vignette != null ? vignette.gameObject.LocateMyFSM("Darkness Control") : null;
            if (control == null) return null;

            var darkness = control.FsmVariables.GetFsmInt("Darkness Level");
            int previous = darkness.Value;
            hero.SetDarkness(level);
            darkness.Value = level;
            control.SendEvent("SCENE RESET");
            return previous;
        }

        private void RestoreLighting(HeroController hero)
        {
            if (outsideDarkness is not int level) return;
            outsideDarkness = null;
            ApplyDarkness(hero, level);
        }

        internal void Deactivate()
        {
            active = false;
            RestoreLighting(HeroController.SilentInstance);
        }

        // ---------- Every frame ----------

        public void Update(HeroController hero)
        {
            if (!active) return;
            // the editor edits were applied again (edited while playing): hide the new copies too
            if (EditorEdits.Version != editsVersion)
            {
                editsVersion = EditorEdits.Version;
                if (plank != null) HideCopies(PlankCopies());
                FindTunnelExit(UnityEngine.SceneManagement.SceneManager.GetActiveScene());
            }

            Vector3 p = hero.transform.position;   // ~0.4 above the Knight's feet
            bool In(float margin) => tunnel.Any(r => p.x > r.xMin - margin && p.x < r.xMax + margin && p.y > r.yMin - margin && p.y < r.yMax + margin);
            if (!inside && In(0.2f)) inside = true;
            else if (inside && !In(0.6f)) inside = false;

            if (shadeRenderer == null) return;   // shade and darkness come from the editor's shade items
            if (hero.isHeroInPosition && inside != outsideDarkness.HasValue)
            {
                if (inside) outsideDarkness = ApplyDarkness(hero, TunnelDarkness);
                else RestoreLighting(hero);
            }

            float target = inside ? 0f : 1f;
            sinceBuilt += Time.deltaTime;
            // arriving inside the tunnel (from King's Pass): shown at once, no fade
            phase = sinceBuilt < 0.6f ? target : Mathf.MoveTowards(phase, target, Time.deltaTime * FadeSpeed);
            float k = Mathf.SmoothStep(0f, 1f, phase);
            shadeRenderer.color = new Color(1, 1, 1, k);
            foreach (var (r, c) in frontArt) if (r) r.color = new Color(c.r, c.g, c.b, c.a * (1f - k));
        }
    }
}
