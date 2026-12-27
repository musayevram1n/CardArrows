using UnityEngine;

namespace CardArrows.UI
{
    /// <summary>A reward number made of the painted gold digits: "+100", "x3".</summary>
    public static class DigitRow
    {
        const float SourceHeight = 320f, Spacing = -10f;

        /// <summary>Draws the text (digits, +, x, / and :) with this height, centred around (centreX, y) or starting there.</summary>
        /// <returns>Its width.</returns>
        public static float Create(Transform parent, string name, string text, float height, float x, float y, bool centred)
        {
            float k = height / SourceHeight, width = Width(text, height);
            var row = Kit.Rect(parent, name, centred ? x - width / 2 : x, y, width, height);
            float at = 0;
            foreach (char c in text)
            {
                var sprite = Art.Get("Digits/digit_" + FileOf(c));
                float w = UnitWidth(sprite) * k;
                Kit.Pic(row, c.ToString(), sprite, at, 0, w, height);
                at += w + Spacing * k;
            }
            return width;
        }

        public static float Width(string text, float height)
        {
            float k = height / SourceHeight, w = 0;
            foreach (char c in text) w += UnitWidth(Art.Get("Digits/digit_" + FileOf(c))) + Spacing;
            return Mathf.Max(0, w - Spacing) * k;
        }

        static float UnitWidth(Sprite s) { return s.rect.width / s.rect.height * SourceHeight; }

        static string FileOf(char c)
        {
            switch (c) { case '+': return "plus"; case '×': return "times"; case '/': return "slash"; case ':': return "colon"; default: return c.ToString(); }
        }
    }
}
