using CardArrows.Core;
using UnityEngine;
using UnityEngine.UI;

namespace CardArrows.UI
{
    /// <summary>One board card on screen: rounded background, rank, suit icon, arrow, yellow glow.</summary>
    public sealed class CardView
    {
        public int X, Y;
        public RectTransform Rect;
        public Image Background;
        public Outline Glow;
        public bool Flying;

        /// <summary>Creates the card inside its slot (BoardLayout gives the slot its 5:7 size).</summary>
        public static CardView Create(RectTransform slot, int x, int y, Card card, System.Action onClick)
        {
            var rt = UiFactory.Rect(slot, "Card " + x + "," + y, Vector2.zero, Vector2.one);

            var bg = rt.gameObject.AddComponent<Image>();
            bg.sprite = Icons.Get(Icon.RoundRect);
            bg.type = Image.Type.Sliced;
            bg.color = Theme.CardWhite;
            var glow = rt.gameObject.AddComponent<Outline>();
            glow.effectColor = Theme.Glow; glow.effectDistance = new Vector2(7, 7); glow.enabled = false;
            var btn = rt.gameObject.AddComponent<Button>();
            btn.targetGraphic = bg;
            btn.onClick.AddListener(() => onClick());

            var ink = card.IsRedSuit ? Theme.RedInk : Theme.Ink;
            var rank = UiFactory.Label(rt, "Rank", new Vector2(0.07f, 0.62f), new Vector2(0.62f, 0.98f),
                Theme.Ranks[card.Rank], 44, ink, TextAnchor.UpperLeft);
            rank.alignment = TextAnchor.MiddleLeft;
            rank.horizontalOverflow = HorizontalWrapMode.Overflow;   // "10" must never wrap
            rank.verticalOverflow = VerticalWrapMode.Truncate;
            rt.gameObject.AddComponent<CardFace>().Setup(rank);
            UiFactory.IconImage(rt, "Suit", new Vector2(0.63f, 0.74f), new Vector2(0.93f, 0.95f), Icons.Suit(card.Suit), ink);
            var arrow = UiFactory.IconImage(rt, "Arrow", new Vector2(0.17f, 0.07f), new Vector2(0.83f, 0.62f), Icon.Arrow, Theme.Ink);
            arrow.rectTransform.localEulerAngles = new Vector3(0, 0, ArrowAngle(card.Arrow));

            return new CardView { X = x, Y = y, Rect = rt, Background = bg, Glow = glow };
        }

        /// <summary>Arrow sprite points up; rotate it to the card's direction.</summary>
        static float ArrowAngle(Direction d)
        {
            switch (d) { case Direction.Right: return -90f; case Direction.Down: return 180f; case Direction.Left: return 90f; default: return 0f; }
        }
    }
}
