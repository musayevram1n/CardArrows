using CardArrows.Core;
using UnityEngine;
using UnityEngine.UI;

namespace CardArrows.UI
{
    /// <summary>
    /// The open side of a card: the card picture, and the rank and suit drawn by code in its top corners. Used by the board
    /// cards and the table card. The rank keeps its proportion to the card: one size for every rank, small enough for "10".
    /// </summary>
    [ExecuteAlways]
    public sealed class CardFace : MonoBehaviour
    {
        /// <summary>Font size as a share of the card width.</summary>
        public const float FontShare = 0.42f, WordShare = 0.27f;
        /// <summary>Where the arrow of a board card and the big suit of the table card are.</summary>
        public static readonly Vector2 MiddleMin = new Vector2(0.17f, 0.07f), MiddleMax = new Vector2(0.83f, 0.62f);

        Text _rank;
        Image _corner;
        float _share = FontShare;

        public Image Background { get; private set; }

        /// <summary>Turns an empty rect into an open card.</summary>
        public static CardFace Create(RectTransform rt)
        {
            var bg = rt.gameObject.AddComponent<Image>();
            bg.sprite = Art.Face;
            bg.color = Theme.CardWhite;
            var rank = UiFactory.Label(rt, "Rank", new Vector2(0.07f, 0.62f), new Vector2(0.62f, 0.98f), "", 44, Theme.Ink, TextAnchor.MiddleLeft);
            rank.horizontalOverflow = HorizontalWrapMode.Overflow;   // "10" must never wrap
            rank.verticalOverflow = VerticalWrapMode.Truncate;
            var face = rt.gameObject.AddComponent<CardFace>();
            face.Background = bg;
            face._rank = rank;
            face._corner = UiFactory.IconImage(rt, "Suit", new Vector2(0.63f, 0.74f), new Vector2(0.93f, 0.95f), Icon.Spade, Theme.Ink);
            return face;
        }

        public void Show(int rank, int suit)
        {
            var ink = Ink(suit);
            Show(Theme.Ranks[rank], ink, FontShare);
            _corner.enabled = true;
            _corner.sprite = Icons.Get(Icons.Suit(suit));
            _corner.color = ink;
        }

        /// <summary>A word instead of the rank and no suit (Joker).</summary>
        public void ShowWord(string word)
        {
            Show(word, Theme.Ink, WordShare);
            _corner.enabled = false;
        }

        /// <summary>Suit index: 1 heart and 2 diamond are red.</summary>
        public static Color Ink(int suit) { return suit == 1 || suit == 2 ? Theme.RedInk : Theme.Ink; }

        void Show(string text, Color ink, float share)
        {
            _rank.text = text;
            _rank.color = ink;
            _share = share;
            Apply();
        }

        void OnRectTransformDimensionsChange() { Apply(); }

        void Apply()
        {
            if (_rank != null) _rank.fontSize = Mathf.Max(1, Mathf.FloorToInt(((RectTransform)transform).rect.width * _share));
        }
    }
}
