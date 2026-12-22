using System;
using UnityEngine;
using UnityEngine.UI;

namespace CardArrows.UI
{
    /// <summary>A voluntary offer (GDD 6.3): title, one line and buttons. All buttons, "No" too, have the same size.</summary>
    public static class OfferPanel
    {
        public const string ObjectName = "OfferPanel";
        const float Width = 860f, Pad = 40f, TitleH = 110f, InfoH = 90f, ButtonH = 130f, Gap = 24f;

        public struct Choice
        {
            public string Name, Text;
            public Color Color;
            public bool Enabled;
            public Action OnClick;
        }

        public static GameObject Show(MonoBehaviour runner, RectTransform root, string title, string info, params Choice[] choices)
        {
            var panel = UiFactory.Rect(root, ObjectName, Vector2.zero, Vector2.one);
            var dim = UiFactory.Box(panel, "Dim", Vector2.zero, Vector2.one, new Color(0, 0, 0, 0.6f));
            dim.rectTransform.offsetMin = new Vector2(-2000, -2000);   // also cover the area outside the safe area
            dim.rectTransform.offsetMax = new Vector2(2000, 2000);

            float height = Pad + TitleH + InfoH + choices.Length * (ButtonH + Gap) + Pad;
            var box = UiFactory.RoundBox(panel, "Box", Vector2.zero, Vector2.zero, Theme.Panel);
            UiFactory.Place(box.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(Width, height));
            float y = -Pad;
            Line(box.transform, "Title", title, 72, ref y, TitleH);
            Line(box.transform, "Info", info, 42, ref y, InfoH);

            var go = panel.gameObject;
            foreach (var c in choices)
            {
                y -= Gap;
                var choice = c;
                var b = UiFactory.TextButton(box.transform, c.Name, Vector2.zero, Vector2.zero, c.Text, 44, c.Color, Color.white);
                UiFactory.Place((RectTransform)b.transform, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0, y), new Vector2(Width - 2 * Pad, ButtonH));
                Fit(b.GetComponentInChildren<Text>(), 44);
                b.interactable = c.Enabled;
                b.onClick.AddListener(() => { go.SetActive(false); UnityEngine.Object.Destroy(go); choice.OnClick(); });
                y -= ButtonH;
            }
            runner.StartCoroutine(Anim.ScaleIn(box.transform));
            return go;
        }

        static void Line(Transform box, string name, string text, int size, ref float y, float height)
        {
            var t = UiFactory.Label(box, name, Vector2.zero, Vector2.zero, text, size, Theme.Ink, TextAnchor.MiddleCenter);
            UiFactory.Place(t.rectTransform, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0, y), new Vector2(Width - 2 * Pad, height));
            Fit(t, size);
            y -= height;
        }

        static void Fit(Text t, int max) { t.resizeTextForBestFit = true; t.resizeTextMinSize = 24; t.resizeTextMaxSize = max; }
    }
}
