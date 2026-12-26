using System.Collections.Generic;
using UnityEngine;

namespace CardArrows.UI
{
    /// <summary>
    /// Puts the board cells and the bottom row (table card, stock, boosters) where TableGeometry says.
    /// Fills the whole screen root; runs again whenever that changes size (screen size, safe area).
    /// </summary>
    [ExecuteAlways]   // the screen preview tool renders outside Play mode
    public sealed class BoardLayout : MonoBehaviour
    {
        struct BottomItem { public RectTransform Rect; public int Slot; public Vector2 Size; public float Lift; }

        int _cols, _rows;
        float _top;
        RectTransform _rt;
        RectTransform[] _slots;
        readonly List<BottomItem> _bottom = new List<BottomItem>();

        public TableGeometry Geometry { get; private set; }
        public Vector2 CardSize { get { return Geometry.Card; } }
        public event System.Action Changed;

        /// <param name="top">Height of the panel above the table.</param>
        public void Setup(int cols, int rows, float top)
        {
            _cols = cols; _rows = rows; _top = top;
            _rt = (RectTransform)transform;
            _slots = new RectTransform[cols * rows];
            Apply();
        }

        /// <summary>Empty rect for cell (x, y); the card view fills it.</summary>
        public RectTransform Slot(int x, int y)
        {
            int i = y * _cols + x;
            if (_slots[i] == null)
            {
                _slots[i] = UiFactory.Rect(_rt, "Slot " + x + "," + y, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f));
                Place(x, y);
            }
            return _slots[i];
        }

        /// <summary>Keeps an element of the screen root in the bottom row.</summary>
        /// <param name="slot">Place in the row (TableGeometry.Slots), or Tray for the panel under the whole row.</param>
        /// <param name="size">Size as shares of the row's card (width, height).</param>
        /// <param name="lift">Moves it up by this share of the card height.</param>
        public void AddToBottomRow(RectTransform rt, int slot, Vector2 size, float lift = 0f)
        {
            var item = new BottomItem { Rect = rt, Slot = slot, Size = size, Lift = lift };
            _bottom.Add(item);
            Place(item);
        }

        /// <summary>Slot value of the panel that lies under the whole bottom row.</summary>
        public const int Tray = -1;

        void OnRectTransformDimensionsChange() { Apply(); }

        public void Apply()
        {
            if (_slots == null) return;
            Geometry = TableGeometry.Fit(_rt.rect.size, _top, _cols, _rows);
            for (int y = 0; y < _rows; y++)
                for (int x = 0; x < _cols; x++)
                    if (_slots[y * _cols + x] != null) Place(x, y);
            foreach (var item in _bottom) Place(item);
            if (Changed != null) Changed();
        }

        void Place(int x, int y)
        {
            var s = _slots[y * _cols + x];
            s.sizeDelta = Geometry.Card;
            s.anchoredPosition = Geometry.Cell(x, y);
        }

        void Place(BottomItem item)
        {
            if (item.Rect == null) return;
            var middle = new Vector2(0.5f, 0.5f);
            var card = Geometry.RowCard;
            if (item.Slot == Tray) UiFactory.Place(item.Rect, middle, middle, Geometry.Row.center, Geometry.Row.size);
            else UiFactory.Place(item.Rect, middle, middle, Geometry.BottomCell(item.Slot) + new Vector2(0, card.y * item.Lift), Vector2.Scale(card, item.Size));
            var slice = item.Rect.GetComponent<SliceScale>();   // corners follow the new size at once
            if (slice != null) slice.Apply();
        }
    }
}
