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

        public static CardView Create(RectTransform board, int cols, int rows, int x, int y, Card card, System.Action onClick)
        {
            float cw = 1f / cols, ch = 1f / rows;
            var rt = UiFactory.Rect(board, "Card " + x + "," + y,
                new Vector2(x * cw, 1f - (y + 1) * ch), new Vector2((x + 1) * cw, 1f - y * ch));
            rt.offsetMin = new Vector2(6, 6); rt.offsetMax = new Vector2(-6, -6);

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
            UiFactory.Label(rt, "Rank", new Vector2(0.07f, 0.66f), new Vector2(0.6f, 0.97f),
                Theme.Ranks[card.Rank], 44, ink, TextAnchor.UpperLeft);
            UiFactory.IconImage(rt, "Suit", new Vector2(0.62f, 0.7f), new Vector2(0.93f, 0.95f), Icons.Suit(card.Suit), ink);
            var arrow = UiFactory.IconImage(rt, "Arrow", new Vector2(0.18f, 0.05f), new Vector2(0.82f, 0.69f), Icon.Arrow, Theme.Ink);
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
