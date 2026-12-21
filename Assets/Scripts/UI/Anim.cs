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

        public static IEnumerator FlyOut(CardView v)
        {
            v.Flying = true;
            const float duration = 0.22f;
            for (float t = 0; t < duration; t += Time.unscaledDeltaTime)
            {
                if (v.Rect == null) yield break;
                v.Rect.localScale = Vector3.one * (1f - t / duration);
                yield return null;
            }
            if (v.Rect == null) yield break;
            v.Rect.gameObject.SetActive(false);
            v.Flying = false;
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
