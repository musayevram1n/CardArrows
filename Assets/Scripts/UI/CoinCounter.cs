using UnityEngine;
using UnityEngine.UI;

namespace CardArrows.UI
{
    /// <summary>Coin icon and amount, aligned to the right edge: the icon moves with the length of the number.</summary>
    public sealed class CoinCounter
    {
        const float Height = 60f, IconGap = 10f;
        readonly Text _text;
        readonly RectTransform _icon;
        readonly float _right;

        /// <param name="topRight">Top-right corner of the counter, from the top-right corner of the parent.</param>
        public CoinCounter(Transform parent, Vector2 topRight)
        {
            _right = topRight.x;
            _text = UiFactory.Label(parent, "Coins", Vector2.zero, Vector2.zero, "", 44, Color.white, TextAnchor.MiddleRight);
            UiFactory.Place(_text.rectTransform, Vector2.one, Vector2.one, topRight, new Vector2(300, Height));
            _text.gameObject.AddComponent<Shadow>().effectDistance = new Vector2(2, -2);
            _icon = UiFactory.ArtIcon(parent, "CoinIcon", Vector2.zero, Vector2.zero, UiIcon.Coin).rectTransform;
            UiFactory.Place(_icon, Vector2.one, Vector2.one, topRight, new Vector2(Height, Height));
        }

        public void Set(int coins)
        {
            _text.text = coins.ToString();
            _icon.anchoredPosition = new Vector2(_right - _text.preferredWidth - IconGap, _icon.anchoredPosition.y);
        }
    }
}
