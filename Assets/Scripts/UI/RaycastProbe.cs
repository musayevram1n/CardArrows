using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

namespace CardArrows.UI
{
    /// <summary>
    /// Debug check for "card does not react to a tap": sends EventSystem.RaycastAll at the centre and the four
    /// corners (slightly inset) of every card on the play screen. Reports every point where the first object hit
    /// is not the card itself (or one of its children).
    /// </summary>
    public static class RaycastProbe
    {
        const float Inset = 0.06f;   // corners are tested 6% inside the card

        public static List<string> CheckCards(GameScreen screen, Canvas canvas)
        {
            var problems = new List<string>();
            var es = EventSystem.current;
            if (es == null) { problems.Add("No EventSystem"); return problems; }
            Camera cam = canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.worldCamera;
            var results = new List<RaycastResult>();
            var corners = new Vector3[4];

            foreach (var v in screen.TappableCards())
            {
                v.Rect.GetWorldCorners(corners);   // bottom-left, top-left, top-right, bottom-right
                Vector3 c = (corners[0] + corners[2]) * 0.5f;
                var points = new[]
                {
                    c,
                    Vector3.Lerp(corners[0], c, Inset * 2), Vector3.Lerp(corners[1], c, Inset * 2),
                    Vector3.Lerp(corners[2], c, Inset * 2), Vector3.Lerp(corners[3], c, Inset * 2)
                };
                string[] names = { "centre", "bottom-left", "top-left", "top-right", "bottom-right" };
                for (int i = 0; i < points.Length; i++)
                {
                    var pd = new PointerEventData(es) { position = RectTransformUtility.WorldToScreenPoint(cam, points[i]) };
                    results.Clear();
                    es.RaycastAll(pd, results);
                    string where = v.Rect.name + " " + names[i];
                    if (results.Count == 0) { problems.Add(where + ": nothing hit"); continue; }
                    var first = results[0].gameObject.transform;
                    if (first != v.Rect && !first.IsChildOf(v.Rect))
                        problems.Add(where + ": blocked by '" + Path(first) + "'");
                }
            }
            return problems;
        }

        static string Path(Transform t)
        {
            string p = t.name;
            for (var x = t.parent; x != null && x.parent != null; x = x.parent) p = x.name + "/" + p;
            return p;
        }
    }
}
