using System;
using CardArrows.Meta;
using TMPro;
using UnityEngine;

namespace CardArrows.UI
{
    /// <summary>The coin counter: coin, number, and in the menus a plus that opens the shop. The whole counter is one button.</summary>
    public sealed class CoinPill
    {
        readonly TextMeshProUGUI _text;
        /// <summary>Size of the number; smaller from five digits on.</summary>
        readonly float _size, _longSize;
        public RectTransform Rect { get; private set; }
        /// <summary>The coin picture (it pops when coins arrive).</summary>
        public RectTransform Coin { get; private set; }

        CoinPill(RectTransform rect, RectTransform coin, TextMeshProUGUI text, float longSize) { Rect = rect; Coin = coin; _text = text; _size = text.fontSizeMax; _longSize = longSize; }

        /// <summary>148 x 40 with a plus, for the menus.</summary>
        public static CoinPill Menu(Transform topFrame, float x, float y, Action onClick)
        {
            var button = Kit.Area(topFrame, "Coins", x, y, 148, 44, onClick);
            var rt = (RectTransform)button.transform;
            Kit.Slice(rt, "Pill", Art.Ui("pill_v1"), 40f / 304f, 16, 2, 132, 40);
            var coin = Kit.Icon(rt, "Coin", UiIcon.Coin, 0, 0, 44, 44);
            var text = Kit.Line(rt, "Number", "", FontKind.SansBold, 18, Color.white, 46, 2, 65, 40);
            var plus = Kit.Pic(rt, "Plus", Art.Ui("btn_round_v1"), 113, 7, 30, 30);
            Kit.Icon(plus.transform, "Icon", UiIcon.Plus, 8, 8, 14, 14);
            return new CoinPill(rt, coin.rectTransform, text, 18);
        }

        /// <summary>98 x 34 without a plus, for the game screen.</summary>
        public static CoinPill Game(Transform parent, float x, float y)
        {
            var rt = Kit.Rect(parent, "Coins", x, y, 98, 34);
            Kit.Slice(rt, "Pill", Art.Ui("pill_v1"), 34f / 304f, 0, 0, 98, 34);
            var coin = Kit.Icon(rt, "Coin", UiIcon.Coin, 3, 2, 30, 30);
            var text = Kit.Line(rt, "Number", "", FontKind.SansBold, 16, Color.white, 34, 0, 57, 34);
            return new CoinPill(rt, coin.rectTransform, text, 14);
        }

        public void Set(int coins)
        {
            _text.fontSizeMax = coins >= 10000 ? _longSize : _size;
            _text.text = Numbers.Format(coins, Localization.Current);
        }

        public string Text { get { return _text.text; } }
    }
}
