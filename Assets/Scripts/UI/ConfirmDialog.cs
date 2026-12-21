using System;
using UnityEngine;
using UnityEngine.UI;

namespace CardArrows.UI
{
    /// <summary>Small yes / no popup over the current screen (inside the safe area).</summary>
    public static class ConfirmDialog
    {
        public const string ObjectName = "ConfirmDialog";

        public static GameObject Show(MonoBehaviour runner, RectTransform root, string text, Action onYes, Action onNo = null)
        {
            var panel = UiFactory.Rect(root, ObjectName, Vector2.zero, Vector2.one);
            var dim = UiFactory.Box(panel, "Dim", Vector2.zero, Vector2.one, new Color(0, 0, 0, 0.6f));
            dim.rectTransform.offsetMin = new Vector2(-2000, -2000);   // also cover the area outside the safe area
            dim.rectTransform.offsetMax = new Vector2(2000, 2000);
            var box = UiFactory.RoundBox(panel, "Box", Vector2.zero, Vector2.zero, Theme.Panel);
            UiFactory.Place(box.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(860, 400));
            var label = UiFactory.Label(box.transform, "Text", new Vector2(0, 1), new Vector2(1, 1), text, 46, Theme.Ink, TextAnchor.MiddleCenter);
            label.rectTransform.pivot = new Vector2(0.5f, 1);
            label.rectTransform.offsetMin = new Vector2(40, -210);
            label.rectTransform.offsetMax = new Vector2(-40, -30);
            label.resizeTextForBestFit = true;
            label.resizeTextMinSize = 24;
            label.resizeTextMaxSize = 46;

            var no = UiFactory.TextButton(box.transform, "No", Vector2.zero, Vector2.zero, Localization.T("ui.no"), 46, Theme.ButtonGreen, Color.white);
            UiFactory.Place((RectTransform)no.transform, new Vector2(0.5f, 0), new Vector2(1, 0), new Vector2(-15, 35), new Vector2(330, 120));
            var yes = UiFactory.TextButton(box.transform, "Yes", Vector2.zero, Vector2.zero, Localization.T("ui.yes"), 46, Theme.ButtonBlue, Color.white);
            UiFactory.Place((RectTransform)yes.transform, new Vector2(0.5f, 0), new Vector2(0, 0), new Vector2(15, 35), new Vector2(330, 120));

            var go = panel.gameObject;
            no.onClick.AddListener(() => { UnityEngine.Object.Destroy(go); if (onNo != null) onNo(); });
            yes.onClick.AddListener(() => { UnityEngine.Object.Destroy(go); onYes(); });
            runner.StartCoroutine(Anim.ScaleIn(box.transform));
            return go;
        }
    }
}
