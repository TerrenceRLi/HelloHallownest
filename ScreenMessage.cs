using Modding;
using UnityEngine;
using UnityEngine.UI;

namespace HelloHallownest
{
    // A text label drawn on top of the game that can fade a message in and out.
    public class ScreenMessage : MonoBehaviour
    {
        private const float FadeSeconds = 0.4f;

        private Text text;
        private CanvasGroup group;
        private float shownFor;   // seconds since the current message appeared
        private float duration;   // how long the current message stays fully visible

        // Builds the canvas + label. Survives scene changes (DontDestroyOnLoad).
        public static ScreenMessage Create()
        {
            // Overlay canvas scaled from a 1920x1080 reference, so it looks the same at any resolution.
            GameObject canvas = CanvasUtil.CreateCanvas(RenderMode.ScreenSpaceOverlay, new Vector2(1920, 1080));
            canvas.name = "HelloHallownest Canvas";
            Object.DontDestroyOnLoad(canvas);

            // Label anchored to the top-center of the screen, 140px down.
            var rect = new CanvasUtil.RectData(
                new Vector2(1600, 200),       // size
                new Vector2(0, -140),         // offset from the anchor
                new Vector2(0.5f, 1f),        // anchor min (top-center)
                new Vector2(0.5f, 1f));       // anchor max
            GameObject panel = CanvasUtil.CreateTextPanel(canvas, "", 48, TextAnchor.MiddleCenter, rect);

            // Dark outline so the text stays readable on bright backgrounds.
            var outline = panel.AddComponent<Outline>();
            outline.effectColor = new Color(0, 0, 0, 0.8f);
            outline.effectDistance = new Vector2(2, -2);

            var msg = canvas.AddComponent<ScreenMessage>();
            msg.text = panel.GetComponent<Text>();
            msg.group = canvas.GetComponent<CanvasGroup>();
            msg.group.alpha = 0;
            msg.group.blocksRaycasts = false; // never steal mouse clicks from the game's menus
            return msg;
        }

        public void SetFontSize(int size) => text.fontSize = size;

        // Show a message (rich text allowed, e.g. <size=28>small</size>) for `seconds`.
        public void Show(string message, float seconds = 3f)
        {
            text.text = message;
            duration = seconds;
            shownFor = 0;
        }

        private void Update()
        {
            if (text.text.Length == 0) return;

            // unscaledDeltaTime: keeps fading even while the game is paused.
            shownFor += Time.unscaledDeltaTime;
            float total = FadeSeconds + duration + FadeSeconds;

            if (shownFor >= total)
            {
                group.alpha = 0;
                text.text = "";
                return;
            }

            float fadeIn = shownFor / FadeSeconds;
            float fadeOut = (total - shownFor) / FadeSeconds;
            group.alpha = Mathf.Clamp01(Mathf.Min(fadeIn, fadeOut));
        }
    }
}
