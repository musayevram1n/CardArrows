using System.Collections;
using CardArrows.Core;
using UnityEngine;
using UnityEngine.UI;

namespace CardArrows.UI
{
    /// <summary>"Hard" / "Extreme" badge (GDD 4.2). Normal levels have none.</summary>
    public static class TagBadge
    {
        public const string BannerName = "TagBanner";
        const float BannerSeconds = 1.4f, FadeSeconds = 0.3f;

        public static string Text(LevelTag tag) { return Localization.T(tag == LevelTag.Extreme ? "tag.extreme" : "tag.hard"); }
        public static Color Color(LevelTag tag) { return tag == LevelTag.Extreme ? Theme.TagExtreme : Theme.TagHard; }

        /// <summary>Small coloured pill with the badge text; it never catches taps.</summary>
        public static Image Create(Transform parent, LevelTag tag, Vector2 anchorMin, Vector2 anchorMax, int fontSize)
        {
            var pill = UiFactory.RoundBox(parent, "Tag", anchorMin, anchorMax, Color(tag));
            pill.raycastTarget = false;
            var t = UiFactory.Label(pill.transform, "Label", new Vector2(0.04f, 0f), new Vector2(0.96f, 1f), Text(tag), fontSize, UnityEngine.Color.white, TextAnchor.MiddleCenter);
            t.fontStyle = FontStyle.Bold;
            t.resizeTextForBestFit = true; t.resizeTextMinSize = 14; t.resizeTextMaxSize = fontSize;
            return pill;
        }

        /// <summary>Short banner at the start of a level: badge and coin factor. The board can be played under it at once.</summary>
        public static void ShowBanner(MonoBehaviour runner, RectTransform root, LevelTag tag, int coinFactor)
        {
            var pill = Create(root, tag, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), 84);
            pill.name = BannerName;
            pill.rectTransform.sizeDelta = new Vector2(720, 230);
            var label = (RectTransform)pill.transform.Find("Label");
            label.anchorMin = new Vector2(0.04f, 0.4f);
            UiFactory.Label(pill.transform, "Coins", new Vector2(0.04f, 0.08f), new Vector2(0.96f, 0.4f),
                Localization.T("tag.coins", coinFactor), 44, UnityEngine.Color.white, TextAnchor.MiddleCenter);
            var group = pill.gameObject.AddComponent<CanvasGroup>();
            group.blocksRaycasts = false;
            group.interactable = false;
            runner.StartCoroutine(Anim.ScaleIn(pill.transform));
            runner.StartCoroutine(FadeOut(group));
        }

        static IEnumerator FadeOut(CanvasGroup group)
        {
            yield return new WaitForSecondsRealtime(BannerSeconds);
            for (float t = 0; t < FadeSeconds; t += Time.unscaledDeltaTime)
            {
                if (group == null) yield break;
                group.alpha = 1f - t / FadeSeconds;
                yield return null;
            }
            if (group != null) Object.Destroy(group.gameObject);
        }
    }
}
