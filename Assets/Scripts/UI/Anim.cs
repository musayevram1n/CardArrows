using System.Collections;
using UnityEngine;

namespace CardArrows.UI
{
    /// <summary>Small code-only animations used by the screens.</summary>
    public static class Anim
    {
        public static IEnumerator Shake(RectTransform rt)
        {
            const float duration = 0.3f;
            for (float t = 0; t < duration; t += Time.unscaledDeltaTime)
            {
                if (rt == null) yield break;
                float k = 1f - t / duration;
                rt.anchoredPosition = new Vector2(Mathf.Sin(t * 70f) * 14f * k, 0);
                yield return null;
            }
            if (rt != null) rt.anchoredPosition = Vector2.zero;
        }

        public static IEnumerator FlashRed(CardView v)
        {
            v.Background.color = Theme.CardBlocked;
            yield return new WaitForSecondsRealtime(0.6f);
            if (v.Background != null) v.Background.color = Theme.CardWhite;
        }

        /// <summary>
        /// Card flies from the board onto the foundation card, shrinking a little, then disappears.
        /// The view stays marked as Flying so Refresh leaves it alone.
        /// </summary>
        public static IEnumerator FlyTo(CardView v, RectTransform flightLayer, RectTransform target, System.Action onArrive)
        {
            v.Flying = true;
            var rt = v.Rect;
            CanvasGroup group;
            if (!rt.TryGetComponent(out group)) group = rt.gameObject.AddComponent<CanvasGroup>();   // (?? does not work on Unity objects)
            group.blocksRaycasts = false;   // a flying card must never catch taps meant for other cards
            rt.SetParent(flightLayer, true);
            rt.SetAsLastSibling();
            Vector3 from = rt.position;
            const float duration = 0.28f;
            for (float t = 0; t < duration; t += Time.unscaledDeltaTime)
            {
                if (rt == null || target == null) yield break;
                float k = t / duration;
                float e = 1f - (1f - k) * (1f - k);           // ease-out
                Vector3 to = target.TransformPoint(target.rect.center);
                Vector3 p = Vector3.Lerp(from, to, e);
                p.y += Mathf.Sin(k * Mathf.PI) * 60f * rt.lossyScale.y;   // small arc
                rt.position = p;
                rt.localScale = Vector3.one * Mathf.Lerp(1f, 0.75f, e);
                yield return null;
            }
            if (rt != null) rt.gameObject.SetActive(false);
            if (onArrive != null) onArrive();
        }

        /// <summary>Quick "pop": grows a bit and settles back.</summary>
        public static IEnumerator Pop(Transform tr, float amount = 0.15f, float duration = 0.2f)
        {
            for (float t = 0; t < duration; t += Time.unscaledDeltaTime)
            {
                if (tr == null) yield break;
                tr.localScale = Vector3.one * (1f + Mathf.Sin(t / duration * Mathf.PI) * amount);
                yield return null;
            }
            if (tr != null) tr.localScale = Vector3.one;
        }

        /// <summary>Panel appears: scales up from 70% with a small overshoot.</summary>
        public static IEnumerator ScaleIn(Transform tr, float duration = 0.25f)
        {
            for (float t = 0; t < duration; t += Time.unscaledDeltaTime)
            {
                if (tr == null) yield break;
                float k = t / duration;
                float s = 0.7f + 0.3f * k + Mathf.Sin(k * Mathf.PI) * 0.08f;
                tr.localScale = Vector3.one * s;
                yield return null;
            }
            if (tr != null) tr.localScale = Vector3.one;
        }

        /// <summary>Stars of the win panel appear one after another.</summary>
        public static IEnumerator StarsOneByOne(Transform[] stars, int earned)
        {
            foreach (var s in stars) if (s != null) s.localScale = Vector3.zero;
            yield return new WaitForSecondsRealtime(0.2f);
            for (int i = 0; i < stars.Length; i++)
            {
                if (stars[i] == null) yield break;
                if (i >= earned) { stars[i].localScale = Vector3.one; continue; }
                const float duration = 0.25f;
                for (float t = 0; t < duration; t += Time.unscaledDeltaTime)
                {
                    if (stars[i] == null) yield break;
                    float k = t / duration;
                    stars[i].localScale = Vector3.one * (k + Mathf.Sin(k * Mathf.PI) * 0.35f);
                    yield return null;
                }
                stars[i].localScale = Vector3.one;
            }
        }

        /// <summary>
        /// Points the hand at the bottom-right corner of the target, so the arrow and rank stay visible.
        /// The hand hangs below and to the right of its fingertip; near the right edge it is mirrored to the left,
        /// near the bottom edge it is turned upside down (pointing down at the top-right corner instead).
        /// It never leaves the bounds rect. Bobs gently.
        /// </summary>
        public static IEnumerator Point(RectTransform hand, RectTransform target, RectTransform bounds)
        {
            float t = 0;
            var bc = new Vector3[4];
            while (hand != null && target != null)
            {
                Place(hand, target, bounds, bc, Mathf.Abs(Mathf.Sin(t * 4f)));
                t += Time.unscaledDeltaTime;
                yield return null;
            }
        }

        /// <summary>One placement step (also used directly by tests).</summary>
        public static void Place(RectTransform hand, RectTransform target, RectTransform bounds, Vector3[] bc, float bob01)
        {
            bounds.GetWorldCorners(bc);   // bottom-left, top-left, top-right, bottom-right
            float minX = bc[0].x, minY = bc[0].y, maxX = bc[2].x;
            Vector3 scale = hand.lossyScale;
            float w = hand.rect.width * Mathf.Abs(scale.x), h = hand.rect.height * Mathf.Abs(scale.y);
            Vector2 pivot = hand.pivot;

            Vector3 tip = target.TransformPoint(Lerp(target.rect, 0.9f, 0.07f));
            bool up = tip.y - h * pivot.y < minY;                       // no room below: point down from above
            if (up) tip = target.TransformPoint(Lerp(target.rect, 0.9f, 0.93f));
            bool left = tip.x + w * (1f - pivot.x) > maxX;              // no room on the right: mirror
            float bob = bob01 * 14f * Mathf.Abs(scale.y);

            hand.localScale = new Vector3(left ? -1f : 1f, up ? -1f : 1f, 1f);
            Vector3 p = tip + new Vector3((left ? -1f : 1f) * bob * 0.4f, (up ? 1f : -1f) * bob, 0f);
            // keep the whole hand on screen
            float leftExtent = left ? w * (1f - pivot.x) : w * pivot.x;
            float rightExtent = left ? w * pivot.x : w * (1f - pivot.x);
            p.x = Mathf.Clamp(p.x, minX + leftExtent, maxX - rightExtent);
            hand.position = p;
        }

        static Vector3 Lerp(Rect r, float fx, float fy) { return new Vector3(r.xMin + r.width * fx, r.yMin + r.height * fy, 0); }
    }
}
