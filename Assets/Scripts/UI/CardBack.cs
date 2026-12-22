using UnityEngine;
using UnityEngine.UI;

namespace CardArrows.UI
{
    /// <summary>The closed side of a card: the back picture inside a thin ivory border, so that its edge looks like that of an open card.</summary>
    public static class CardBack
    {
        /// <summary>Turns an empty rect into a closed card; returns the border image (it fills the whole card).</summary>
        public static Image Create(RectTransform rt)
        {
            var border = rt.gameObject.AddComponent<Image>();
            border.sprite = Art.CardShape;
            border.color = Theme.Ivory;
            float x = Art.BackBorder, y = Art.BackBorder * TableGeometry.Aspect;   // the same thickness on all sides
            var back = UiFactory.Box(rt, "Back", new Vector2(x, y), new Vector2(1 - x, 1 - y), Color.white);
            back.sprite = Art.Back;
            back.raycastTarget = false;
            return border;
        }
    }
}
