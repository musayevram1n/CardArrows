using System;
using UnityEngine;
using UnityEngine.UI;

namespace CardArrows.UI
{
    /// <summary>Win / lose panel over the play screen.</summary>
    public static class EndPanel
    {
        public static GameObject Show(MonoBehaviour runner, RectTransform root, bool won, int stars, string title, string reward,
                                      string buttonText, Action onButton, string menuText, Action onMenu)
        {
            var panel = UiFactory.Rect(root, "EndPanel", Vector2.zero, Vector2.one);
            var dim = UiFactory.Box(panel, "Dim", Vector2.zero, Vector2.one, new Color(0, 0, 0, 0.6f));
            dim.rectTransform.offsetMin = new Vector2(-2000, -2000);   // also cover the area outside the safe area
            dim.rectTransform.offsetMax = new Vector2(2000, 2000);
            var box = UiFactory.RoundBox(panel, "Box", new Vector2(0.08f, 0.33f), new Vector2(0.92f, 0.67f), Theme.Panel);
            UiFactory.Label(box.transform, "Title", new Vector2(0.05f, 0.70f), new Vector2(0.95f, 0.95f),
                title, 76, Theme.Ink, TextAnchor.MiddleCenter);
            if (won)
            {
                var starTransforms = new Transform[3];
                for (int i = 0; i < 3; i++)
                    starTransforms[i] = UiFactory.IconImage(box.transform, "Star" + i, new Vector2(0.2f + i * 0.21f, 0.45f),
                        new Vector2(0.38f + i * 0.21f, 0.70f), Icon.Star, i < stars ? Theme.StarOn : Theme.StarOff).transform;
                runner.StartCoroutine(Anim.StarsOneByOne(starTransforms, stars));
            }
            runner.StartCoroutine(Anim.ScaleIn(box.transform));
            UiFactory.Label(box.transform, "Reward", new Vector2(0.05f, 0.31f), new Vector2(0.95f, 0.45f),
                reward, 40, Theme.Ink, TextAnchor.MiddleCenter);
            var b = UiFactory.TextButton(box.transform, "Button", new Vector2(0.45f, 0.07f), new Vector2(0.93f, 0.29f),
                buttonText, 50, Theme.ButtonGreen, Color.white);
            b.onClick.AddListener(() => onButton());
            var m = UiFactory.TextButton(box.transform, "Menu", new Vector2(0.07f, 0.07f), new Vector2(0.41f, 0.29f),
                menuText, 44, Theme.ButtonBlue, Color.white);
            m.onClick.AddListener(() => onMenu());
            return panel.gameObject;
        }
    }
}
