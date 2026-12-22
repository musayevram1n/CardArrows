using UnityEngine;

namespace CardArrows.UI
{
    /// <summary>
    /// Lays out the card slots of the board: cards as large as the board area allows, always 2:3 (width:height),
    /// with a small gap, centred. Re-runs whenever the board area changes size (screen size, safe area).
    /// </summary>
    [ExecuteAlways]   // the screen preview tool renders outside Play mode
    public sealed class BoardLayout : MonoBehaviour
    {
        public const float Gap = 12f;
        public const float Aspect = 2f / 3f;   // width / height

        int _cols, _rows;
        float _spaceBelow;
        RectTransform _rt;
        RectTransform[] _slots;

        public Vector2 CardSize { get; private set; }

        /// <param name="spaceBelow">Height under the board area that only the message line uses. The board is centred
        /// between the panels including this space, but never moves out of its own area onto the message.</param>
        public void Setup(int cols, int rows, float spaceBelow = 0f)
        {
            _cols = cols; _rows = rows; _spaceBelow = spaceBelow;
            _rt = (RectTransform)transform;
            _slots = new RectTransform[cols * rows];
        }

        /// <summary>Empty rect for cell (x, y); the card view fills it.</summary>
        public RectTransform Slot(int x, int y)
        {
            int i = y * _cols + x;
            if (_slots[i] == null)
            {
                var s = UiFactory.Rect(_rt, "Slot " + x + "," + y, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f));
                _slots[i] = s;
                Place(x, y);
            }
            return _slots[i];
        }

        /// <summary>Card size for a board area of this size (also used by tests).</summary>
        public static Vector2 FitCard(float width, float height, int cols, int rows)
        {
            float w = (width - (cols - 1) * Gap) / cols;
            float h = (height - (rows - 1) * Gap) / rows;
            if (w / h > Aspect) w = h * Aspect; else h = w / Aspect;
            return new Vector2(Mathf.Max(1f, w), Mathf.Max(1f, h));
        }

        void OnRectTransformDimensionsChange() { Apply(); }

        public void Apply()
        {
            if (_slots == null) return;
            for (int y = 0; y < _rows; y++)
                for (int x = 0; x < _cols; x++)
                    if (_slots[y * _cols + x] != null) Place(x, y);
        }

        void Place(int x, int y)
        {
            var size = _rt.rect.size;
            CardSize = FitCard(size.x, size.y, _cols, _rows);
            float totalW = _cols * CardSize.x + (_cols - 1) * Gap;
            float totalH = _rows * CardSize.y + (_rows - 1) * Gap;
            float down = Mathf.Clamp((size.y - totalH) / 2, 0f, _spaceBelow / 2);
            var s = _slots[y * _cols + x];
            s.sizeDelta = CardSize;
            s.anchoredPosition = new Vector2(-totalW / 2 + CardSize.x / 2 + x * (CardSize.x + Gap),
                                             totalH / 2 - down - CardSize.y / 2 - y * (CardSize.y + Gap));
        }
    }
}
