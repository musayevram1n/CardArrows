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

        /// <summary>Keeps the hand's fingertip on the target's centre and bobs it gently.</summary>
        public static IEnumerator Point(RectTransform hand, RectTransform target)
        {
            float t = 0;
            while (hand != null && target != null)
            {
                t += Time.unscaledDeltaTime;
                Vector3 c = target.TransformPoint(target.rect.center);
                float bob = Mathf.Abs(Mathf.Sin(t * 4f)) * 18f * hand.lossyScale.y;
                hand.position = c + new Vector3(bob * 0.4f, -bob, 0);
                yield return null;
            }
        }
    }
}
