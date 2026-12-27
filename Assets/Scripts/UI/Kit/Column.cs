using TMPro;
using UnityEngine;

namespace CardArrows.UI
{
    /// <summary>Puts elements under each other in the middle of a column, like the content of a popup. Heights come from the texts.</summary>
    public sealed class Column
    {
        readonly RectTransform _parent;
        readonly float _x, _width;

        /// <summary>Where the next element starts, from the top of the parent.</summary>
        public float Y { get; private set; }

        public Column(RectTransform parent, float x, float width, float top)
        {
            _parent = parent; _x = x; _width = width; Y = top;
        }

        public void Gap(float height) { Y += height; }

        /// <summary>Empty box of this size in the middle of the column.</summary>
        public RectTransform Box(string name, float w, float h, float gapBefore = 0)
        {
            Y += gapBefore;
            var rt = Kit.Rect(_parent, name, _x + (_width - w) / 2, Y, w, h);
            Y += h;
            return rt;
        }

        /// <summary>Centred text; long ones get more lines and make the popup higher.</summary>
        public TextMeshProUGUI Text(string name, string text, FontKind font, float size, float lineHeight, Color color, float gapBefore = 0, float width = 0)
        {
            Y += gapBefore;
            if (width <= 0) width = _width;
            var t = Kit.Block(_parent, name, text, font, size, lineHeight, color, _x + (_width - width) / 2, Y, width);
            Y += Kit.HeightOf(t);
            return t;
        }
    }
}
