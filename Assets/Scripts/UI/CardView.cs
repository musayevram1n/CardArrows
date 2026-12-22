using CardArrows.Core;
using UnityEngine;
using UnityEngine.UI;

namespace CardArrows.UI
{
    /// <summary>One board card on screen: open face, arrow, yellow glow.</summary>
    public sealed class CardView
    {
        public int X, Y;
        public RectTransform Rect;
        public Image Background;
        public Outline Glow;
        public bool Flying;

        /// <summary>Creates the card inside its slot (BoardLayout gives the slot its size).</summary>
        public static CardView Create(RectTransform slot, int x, int y, Card card, System.Action onClick)
        {
            var rt = UiFactory.Rect(slot, "Card " + x + "," + y, Vector2.zero, Vector2.one);

            var face = CardFace.Create(rt);
            face.Show(card.Rank, card.Suit);
            var bg = face.Background;
            var glow = rt.gameObject.AddComponent<Outline>();
            glow.effectColor = Theme.Glow; glow.effectDistance = new Vector2(7, 7); glow.enabled = false;
            var btn = rt.gameObject.AddComponent<Button>();
            btn.targetGraphic = bg;
            btn.onClick.AddListener(() => onClick());

            var arrow = UiFactory.Box(rt, "Arrow", CardFace.MiddleMin, CardFace.MiddleMax, Color.white);
            arrow.sprite = Art.Arrow;
            arrow.preserveAspect = true;
            arrow.raycastTarget = false;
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
