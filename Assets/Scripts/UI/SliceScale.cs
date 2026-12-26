using UnityEngine;
using UnityEngine.UI;

namespace CardArrows.UI
{
    /// <summary>
    /// Scales the corners of a 9-sliced picture with the height of the element, so a small button and a big panel
    /// show the same picture (gold frame, ornaments) in the same proportions; only the middle stretches.
    /// </summary>
    [ExecuteAlways]
    [RequireComponent(typeof(Image))]
    public sealed class SliceScale : MonoBehaviour
    {
        void OnEnable() { Apply(); }
        void OnRectTransformDimensionsChange() { Apply(); }

        public void Apply()
        {
            Image img;
            if (!TryGetComponent(out img) || img.sprite == null) return;
            var size = ((RectTransform)transform).rect.size;
            if (size.y <= 0f || size.x <= 0f) return;
            var sprite = img.sprite;
            var b = sprite.border;
            float k = sprite.rect.height / size.y;
            // never wider corners than the element itself
            k = Mathf.Max(k, (b.x + b.z) / size.x, (b.y + b.w) / size.y);
            img.pixelsPerUnitMultiplier = Mathf.Max(0.01f, k * 100f / sprite.pixelsPerUnit);
        }
    }
}
