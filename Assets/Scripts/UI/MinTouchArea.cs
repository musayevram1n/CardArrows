using UnityEngine;
using UnityEngine.UI;

namespace CardArrows.UI
{
    /// <summary>
    /// Makes the tappable area of a button at least 44 x 44 pt (Apple's minimum) without changing how it looks:
    /// the raycast area grows around the image. Kit.Press adds it to every button.
    /// </summary>
    [ExecuteAlways]
    [RequireComponent(typeof(Image))]
    public sealed class MinTouchArea : MonoBehaviour
    {
        /// <summary>44 pt in the units of the Stage: a unit is never smaller than 0.92 pt.</summary>
        public const float Units = 48f;

        void OnEnable() { Apply(); }
        void OnRectTransformDimensionsChange() { Apply(); }

        void Apply()
        {
            Image img;
            if (!TryGetComponent(out img)) return;
            var size = ((RectTransform)transform).rect.size;
            float x = Mathf.Max(0f, (Units - size.x) / 2f), y = Mathf.Max(0f, (Units - size.y) / 2f);
            img.raycastPadding = new Vector4(-x, -y, -x, -y);   // negative = larger than the image
        }
    }
}
