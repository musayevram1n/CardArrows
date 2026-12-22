using UnityEngine;
using UnityEngine.UI;

namespace CardArrows.UI
{
    /// <summary>
    /// Makes the tappable area of a button at least 44 x 44 pt (Apple's minimum) without changing how it looks:
    /// the raycast area grows around the image. UiFactory adds it to every text button.
    /// </summary>
    [ExecuteAlways]
    [RequireComponent(typeof(Image))]
    public sealed class MinTouchArea : MonoBehaviour
    {
        /// <summary>44 pt in canvas units on the iPhone SE, where a point is largest compared to the canvas.</summary>
        public const float MinUnits = 128f;

        void OnEnable() { Apply(); }
        void OnRectTransformDimensionsChange() { Apply(); }

        void Apply()
        {
            Image img;
            if (!TryGetComponent(out img)) return;
            var size = ((RectTransform)transform).rect.size;
            float x = Mathf.Max(0f, (MinUnits - size.x) / 2f), y = Mathf.Max(0f, (MinUnits - size.y) / 2f);
            img.raycastPadding = new Vector4(-x, -y, -x, -y);   // negative = larger than the image
        }
    }
}
