using Modding;
using UnityEngine;
using UnityEngine.UI;

namespace HelloHallownest
{
    // A small always-on label in the top-right corner showing the swing count.
    // Has its own canvas so it isn't affected by ScreenMessage fading in/out.
    public class SwingCounter
    {
        public GameObject Canvas { get; }
        private readonly Text text;

        public SwingCounter()
        {
            Canvas = CanvasUtil.CreateCanvas(RenderMode.ScreenSpaceOverlay, new Vector2(1920, 1080));
            Canvas.name = "HelloHallownest SwingCounter";
            Object.DontDestroyOnLoad(Canvas);
            Canvas.GetComponent<CanvasGroup>().blocksRaycasts = false;

            // Anchored to the top-right corner; pivot (1,1) so the offset is measured from that corner.
            var rect = new CanvasUtil.RectData(
                new Vector2(400, 60),          // size
                new Vector2(-40, -30),         // 40px from the right edge, 30px from the top
                new Vector2(1f, 1f),           // anchor min
                new Vector2(1f, 1f),           // anchor max
                new Vector2(1f, 1f));          // pivot
            GameObject panel = CanvasUtil.CreateTextPanel(Canvas, "", 32, TextAnchor.UpperRight, rect);

            var outline = panel.AddComponent<Outline>();
            outline.effectColor = new Color(0, 0, 0, 0.8f);
            outline.effectDistance = new Vector2(2, -2);

            text = panel.GetComponent<Text>();
            SetCount(0);
            SetVisible(false);
        }

        public void SetCount(int swings) => text.text = $"Swings: {swings}";

        public void SetVisible(bool visible) => Canvas.SetActive(visible);

        public void Destroy() => Object.Destroy(Canvas);
    }
}
