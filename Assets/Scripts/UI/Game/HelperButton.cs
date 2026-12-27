using System;
using CardArrows.Meta;
using TMPro;
using UnityEngine;

namespace CardArrows.UI
{
    /// <summary>
    /// Hint, Joker or Undo in the tray: the icon with a red badge that shows how many the player has, or the price.
    /// Before its level the button is dim and shows a lock; a tap tells when it opens.
    /// </summary>
    public sealed class HelperButton
    {
        const float BadgeWidth = 26, PriceWidth = 52, CoinSize = 14, CoinGap = 3;

        public RectTransform Rect { get; private set; }
        public bool Locked { get; private set; }
        readonly GameLayout _layout;
        readonly float _x;
        readonly RectTransform _badge, _coin;
        readonly TextMeshProUGUI _text;

        static UiIcon IconOf(BoosterType t) { return t == BoosterType.Hint ? UiIcon.Hint : t == BoosterType.Joker ? UiIcon.Joker : UiIcon.Undo; }
        static int SlotOf(BoosterType t) { return t == BoosterType.Hint ? GameLayout.HintSlot : t == BoosterType.Joker ? GameLayout.JokerSlot : GameLayout.UndoSlot; }

        public HelperButton(RectTransform area, GameLayout layout, BoosterType type, bool locked, Action onClick)
        {
            _layout = layout;
            _x = layout.SlotX(SlotOf(type));
            Locked = locked;
            float side = layout.HelperSide, icon = locked ? 24 : layout.Small ? 26 : 30;
            var b = Parts.IconButton(area, "Helper " + type, locked ? UiIcon.Lock : IconOf(type), _x - side / 2, locked ? layout.LockedY : layout.HelperY, side, icon, onClick);
            Rect = (RectTransform)b.transform;
            if (locked) { Rect.gameObject.AddComponent<CanvasGroup>().alpha = 0.42f; return; }

            ((RectTransform)Rect.Find("Icon")).anchoredPosition += new Vector2(0, 3);   // room for the badge
            _badge = Kit.Rect(Rect, "Badge", 0, 0, BadgeWidth, layout.BadgeHeight);
            Kit.Slice(Kit.Fill(_badge, "Rim"), Shapes.Rounded(layout.BadgeHeight / 2), 1f).color = Theme.BadgePillRim;
            Kit.Slice(Kit.Fill(_badge, "Fill", 2), Shapes.Rounded(layout.BadgeHeight / 2 - 2), 1f).color = Theme.BadgePill;
            _coin = Kit.Icon(_badge, "Coin", UiIcon.Coin, 0, 0, CoinSize, CoinSize).rectTransform;
            _text = Kit.Line(_badge, "Label", "", FontKind.SansBold, 13, Color.white, 0, 0, BadgeWidth, layout.BadgeHeight);
        }

        /// <param name="price">Shown with a coin when the player has none left.</param>
        public void Show(int count, int price)
        {
            if (Locked) return;
            bool coin = count <= 0;
            _text.text = (coin ? price : count).ToString();
            float text = _text.GetPreferredValues(_text.text, 999, 0).x * 13f / _text.fontSize, h = _layout.BadgeHeight;
            float w = Mathf.Max(coin ? PriceWidth : BadgeWidth, text + 12 + (coin ? CoinSize + CoinGap : 0));
            Kit.Place(_badge, _layout.HelperSide / 2 - w / 2, _layout.BadgeY - _layout.HelperY, w, h);
            _coin.gameObject.SetActive(coin);
            float left = (w - text - CoinSize - CoinGap) / 2;
            Kit.Place(_coin, left, (h - CoinSize) / 2, CoinSize, CoinSize);
            if (coin) Kit.Place(_text.rectTransform, left + CoinSize + CoinGap, 0, text + 1, h); else Kit.Place(_text.rectTransform, 0, 0, w, h);
        }

        public string BadgeText { get { return Locked ? "" : _text.text; } }
    }
}
