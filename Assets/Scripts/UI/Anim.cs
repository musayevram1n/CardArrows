using System;
using System.Collections;
using UnityEngine;

namespace CardArrows.UI
{
    /// <summary>Small code-only animations used by the screens. Distances are points of the stage.</summary>
    public static class Anim
    {
        /// <summary>Time of a card from the board to the table card.</summary>
        public const float Flight = 0.28f;

        /// <summary>"No": the element shakes and comes back to its place.</summary>
        public static IEnumerator Wiggle(RectTransform rt)
        {
            const float duration = 0.3f;
            Vector2 home = rt.anchoredPosition;
            for (float t = 0; t < duration; t += Time.unscaledDeltaTime)
            {
                if (rt == null) yield break;
                rt.anchoredPosition = home + new Vector2(Mathf.Sin(t * 70f) * 5f * (1f - t / duration), 0);
                yield return null;
            }
            if (rt != null) rt.anchoredPosition = home;
        }

        /// <summary>A card flies onto another place and takes its size, then disappears.</summary>
        public static IEnumerator FlyTo(RectTransform rt, RectTransform layer, RectTransform target, Action onArrive)
        {
            var group = rt.gameObject.AddComponent<CanvasGroup>();
            group.blocksRaycasts = false;   // a flying card must never catch taps meant for other cards
            rt.SetParent(layer, true);
            rt.SetAsLastSibling();
            Vector3 from = rt.position, startScale = rt.localScale;
            float endScale = target.rect.width / Mathf.Max(1f, rt.rect.width);
            for (float t = 0; t < Flight; t += Time.unscaledDeltaTime)
            {
                if (rt == null || target == null) yield break;
                float k = t / Flight, e = 1f - (1f - k) * (1f - k);   // ease-out
                Vector3 p = Vector3.Lerp(from, target.TransformPoint(target.rect.center), e);
                p.y += Mathf.Sin(k * Mathf.PI) * 22f * layer.lossyScale.y;   // small arc
                rt.position = p;
                rt.localScale = startScale * Mathf.Lerp(1f, endScale, e);
                yield return null;
            }
            if (rt != null) rt.gameObject.SetActive(false);
            if (onArrive != null) onArrive();
        }

        /// <summary>Moves an element to a place and size of its parent (Kit coordinates).</summary>
        public static IEnumerator MoveTo(RectTransform rt, Rect to, float delay, float duration)
        {
            Vector2 from = rt.anchoredPosition, end = new Vector2(to.center.x, -to.center.y);
            Vector3 scale = rt.localScale;
            for (float t = -delay; t < duration; t += Time.unscaledDeltaTime)
            {
                if (rt == null) yield break;
                float k = Mathf.SmoothStep(0, 1, t / duration);
                rt.anchoredPosition = Vector2.Lerp(from, end, k);
                rt.localScale = Vector3.Lerp(scale, Vector3.one, k);
                yield return null;
            }
            if (rt == null) yield break;
            rt.anchoredPosition = end;
            rt.localScale = Vector3.one;
        }

        /// <summary>A card turns over; atHalf changes its picture while it is seen from the side.</summary>
        public static IEnumerator Flip(Transform tr, Action atHalf)
        {
            const float half = 0.11f;
            for (float t = 0; t < half; t += Time.unscaledDeltaTime) { if (tr == null) yield break; tr.localScale = new Vector3(1 - t / half, 1, 1); yield return null; }
            atHalf();
            for (float t = 0; t < half; t += Time.unscaledDeltaTime) { if (tr == null) yield break; tr.localScale = new Vector3(t / half, 1, 1); yield return null; }
            if (tr != null) tr.localScale = Vector3.one;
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

        /// <summary>A popup appears: scales up from 80% with a small overshoot.</summary>
        public static IEnumerator ScaleIn(Transform tr, float duration = 0.2f)
        {
            for (float t = 0; t < duration; t += Time.unscaledDeltaTime)
            {
                if (tr == null) yield break;
                float k = t / duration;
                tr.localScale = Vector3.one * (0.8f + 0.2f * k + Mathf.Sin(k * Mathf.PI) * 0.05f);
                yield return null;
            }
            if (tr != null) tr.localScale = Vector3.one;
        }

        public static IEnumerator FadeOut(CanvasGroup group, float delay, float duration, Action onEnd)
        {
            for (float t = -delay; t < duration; t += Time.unscaledDeltaTime)
            {
                if (group == null) yield break;
                group.alpha = 1f - Mathf.Clamp01(t / duration);
                yield return null;
            }
            if (onEnd != null) onEnd();
        }

        /// <summary>Stars of the win popup appear one after another.</summary>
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
    }
}
