using System;
using UnityEngine;
using UnityEngine.UI;

namespace CardArrows.UI
{
    /// <summary>Win / lose panel over the play screen. Its height follows its content.</summary>
    public static class EndPanel
    {
        public const string ObjectName = "EndPanel";
        const float Width = 860f, Pad = 30f, TitleH = 110f, StarsH = 150f, ButtonH = 130f;

        /// <param name="info">Reward text when won, "N cards left" when lost; may be empty.</param>
        public static GameObject Show(MonoBehaviour runner, RectTransform root, bool won, int stars, string title, string info,
                                      string buttonText, Action onButton, string menuText, Action onMenu)
        {
            var panel = UiFactory.Rect(root, ObjectName, Vector2.zero, Vector2.one);
            var dim = UiFactory.Box(panel, "Dim", Vector2.zero, Vector2.one, new Color(0, 0, 0, 0.6f));
            dim.rectTransform.offsetMin = new Vector2(-2000, -2000);   // also cover the area outside the safe area
            dim.rectTransform.offsetMax = new Vector2(2000, 2000);

            int infoLines = string.IsNullOrEmpty(info) ? 0 : info.Split('\n').Length;
            float infoH = infoLines == 0 ? 0f : 30f + 60f * infoLines;
            float height = Pad + TitleH + (won ? StarsH : 0f) + infoH + 20f + ButtonH + Pad;

            var box = UiFactory.RoundBox(panel, "Box", Vector2.zero, Vector2.zero, Theme.Panel);
            UiFactory.Place(box.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(Width, height));

            float y = -Pad;
            var t = UiFactory.Label(box.transform, "Title", Vector2.zero, Vector2.zero, title, 76, Theme.Ink, TextAnchor.MiddleCenter);
            UiFactory.Place(t.rectTransform, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0, y), new Vector2(Width - 60, TitleH));
            t.resizeTextForBestFit = true; t.resizeTextMinSize = 30; t.resizeTextMaxSize = 76;
            y -= TitleH;

            if (won)
            {
                var starTransforms = new Transform[3];
                for (int i = 0; i < 3; i++)
                {
                    var s = UiFactory.ArtIcon(box.transform, "Star" + i, Vector2.zero, Vector2.zero, UiIcon.Star);
                    s.color = i < stars ? Color.white : Theme.IconOff;
                    UiFactory.Place(s.rectTransform, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2((i - 1) * 170f, y - 5), new Vector2(140, 140));
                    starTransforms[i] = s.transform;
                }
                runner.StartCoroutine(Anim.StarsOneByOne(starTransforms, stars));
                y -= StarsH;
            }
            if (infoH > 0)
            {
                var r = UiFactory.Label(box.transform, "Info", Vector2.zero, Vector2.zero, info, 44, Theme.Ink, TextAnchor.MiddleCenter);
                UiFactory.Place(r.rectTransform, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0, y), new Vector2(Width - 60, infoH));
            }

            var m = UiFactory.TextButton(box.transform, "Menu", Vector2.zero, Vector2.zero, menuText, 44, Theme.ButtonBlue, Color.white);
            UiFactory.Place((RectTransform)m.transform, new Vector2(0, 0), new Vector2(0, 0), new Vector2(40, Pad), new Vector2(300, ButtonH));
            m.onClick.AddListener(() => onMenu());
            var b = UiFactory.TextButton(box.transform, "Button", Vector2.zero, Vector2.zero, buttonText, 50, Theme.ButtonGreen, Color.white);
            UiFactory.Place((RectTransform)b.transform, new Vector2(1, 0), new Vector2(1, 0), new Vector2(-40, Pad), new Vector2(440, ButtonH));
            b.onClick.AddListener(() => onButton());

            runner.StartCoroutine(Anim.ScaleIn(box.transform));
            return panel.gameObject;
        }
    }
}
