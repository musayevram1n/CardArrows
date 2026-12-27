using CardArrows.Core;
using UnityEngine;
using UnityEngine.UI;

namespace CardArrows.UI
{
    /// <summary>
    /// One card as a picture: 5:7, rank top left, suit top right, an arrow or a big suit in the middle; or the closed side,
    /// ice, or the Joker. All parts are shares of the card, so it may be drawn at any size (numbers from the mockups).
    /// </summary>
    public sealed class CardPicture
    {
        public const float Aspect = 7f / 5f;   // height / width
        const float ArrowSize = 0.4643f, BigSuitSize = 0.5f, MiddleTop = 0.6607f, BackArrowSize = 0.52f;

        public RectTransform Rect { get; private set; }
        /// <summary>Catches taps; the card face or the border of the closed side.</summary>
        public Image Ground { get; private set; }
        public RectTransform Rank { get { return _rank.rectTransform; } }
        public RectTransform Suit { get { return _suit.rectTransform; } }
        /// <summary>The arrow or the big suit.</summary>
        public RectTransform Middle { get { return _middle.rectTransform; } }

        Image _back, _ice, _rank, _suit, _middle;

        /// <summary>Fills the rect with an empty card face.</summary>
        public static CardPicture Create(RectTransform rt, bool shadow = true)
        {
            var c = new CardPicture { Rect = rt };
            if (shadow) Kit.ShadowOf(rt, Mathf.Max(3f, rt.rect.width * Art.CornerShare), 3, 6, new Color(0, 0, 0, 0.45f));
            c.Ground = Kit.Pic(Kit.Fill(rt, "Face"), Art.Face);
            c._back = Kit.Pic(Share(rt, "Back", Art.BackBorder, Art.BackBorder, 1 - 2 * Art.BackBorder, Aspect - 2 * Art.BackBorder), Art.Back);
            c._ice = Kit.Pic(Kit.Fill(rt, "Ice", -1f), Art.Card("card_ice_overlay_v1"));
            c._rank = Kit.Pic(Share(rt, "Rank", 0.0803f, 0.0928f, 0.357f, 0.384f), null);
            c._suit = Kit.Pic(Share(rt, "Suit", 1 - 0.0894f - 0.2321f, 0.1161f, 0.2321f, 0.2321f), null);
            c._middle = Kit.Pic(Share(rt, "Middle", 0, 0, 1, 1), null);
            c._suit.preserveAspect = c._middle.preserveAspect = true;
            return c;
        }

        /// <summary>A card of this width at (x, y).</summary>
        public static CardPicture Create(Transform parent, string name, float x, float y, float width, bool shadow = true)
        {
            return Create(Kit.Rect(parent, name, x, y, width, width * Aspect), shadow);
        }

        /// <summary>Rect given in shares of the card width, from its upper left corner.</summary>
        static RectTransform Share(Transform card, string name, float left, float top, float w, float h)
        {
            var rt = Kit.Fill(card, name);
            SetShare(rt, left, top, w, h);
            return rt;
        }

        static void SetShare(RectTransform rt, float left, float top, float w, float h)
        {
            rt.anchorMin = new Vector2(left, 1 - (top + h) / Aspect);
            rt.anchorMax = new Vector2(left + w, 1 - top / Aspect);
            rt.offsetMin = rt.offsetMax = Vector2.zero;
        }

        /// <summary>Open board card with its arrow.</summary>
        public void ShowBoard(Card card, bool ice)
        {
            Open(card.Rank, card.Suit, ice);
            ShowArrow(Art.Arrow, card.Arrow, ArrowSize, MiddleTop);
        }

        /// <summary>Closed board card: only the arrow can be seen.</summary>
        public void ShowClosed(Direction arrow)
        {
            ShowBack();
            ShowArrow(Art.Card("arrow_light_v1"), arrow, BackArrowSize, (Aspect - BackArrowSize) / 2);
        }

        /// <summary>Closed card without an arrow (stock).</summary>
        public void ShowBack()
        {
            Ground.sprite = Art.CardShape;
            Ground.color = Theme.Ivory;
            _back.enabled = true;
            _ice.enabled = _rank.enabled = _suit.enabled = _middle.enabled = false;
        }

        /// <summary>Table card with a big suit, or the Joker.</summary>
        public void ShowTable(FaceCard card)
        {
            if (card.IsJoker)
            {
                Ground.sprite = Art.Card("card_joker_v1");
                Ground.color = Color.white;
                _back.enabled = _ice.enabled = _rank.enabled = _suit.enabled = _middle.enabled = false;
                return;
            }
            Open(card.Rank, card.Suit, false);
            _middle.enabled = true;
            _middle.sprite = Art.Suit(card.Suit);
            _middle.rectTransform.localEulerAngles = Vector3.zero;
            SetShare(_middle.rectTransform, (1 - BigSuitSize) / 2, MiddleTop, BigSuitSize, BigSuitSize);
        }

        void Open(int rank, int suit, bool ice)
        {
            Ground.sprite = Art.Face;
            Ground.color = Color.white;
            _back.enabled = false;
            _ice.enabled = ice;
            _rank.enabled = _suit.enabled = true;
            var sprite = Art.Rank(rank);
            _rank.sprite = sprite;
            _rank.color = IsRed(suit) ? Theme.CardRed : Theme.CardBlack;
            // one height for every rank, so all of them stand on one line; the width follows the letter
            SetShare(_rank.rectTransform, 0.0803f, 0.0928f, 0.384f * sprite.rect.width / sprite.rect.height, 0.384f);
            _suit.sprite = Art.Suit(suit);
        }

        void ShowArrow(Sprite sprite, Direction d, float size, float top)
        {
            _middle.enabled = true;
            _middle.sprite = sprite;
            _middle.rectTransform.localEulerAngles = new Vector3(0, 0, Angle(d));
            SetShare(_middle.rectTransform, (1 - size) / 2, top, size, size);
        }

        /// <summary>Suits: 0 spade, 1 heart, 2 diamond, 3 club.</summary>
        public static bool IsRed(int suit) { return suit == 1 || suit == 2; }

        /// <summary>The arrow pictures point up.</summary>
        static float Angle(Direction d)
        {
            switch (d) { case Direction.Right: return -90f; case Direction.Down: return 180f; case Direction.Left: return 90f; default: return 0f; }
        }

        /// <summary>Darkens the whole card (cards that do not matter in "Show my mistake").</summary>
        public void Fade(float saturation, float brightness)
        {
            foreach (var img in new[] { Ground, _back, _ice, _rank, _suit, _middle }) Faded.Apply(img, saturation, brightness);
        }

        /// <summary>Red or golden frame around the card; it stands out by a seventh of the card's width.</summary>
        public Image AddGlow(bool red)
        {
            return Kit.Pic(Kit.Fill(Rect, "Glow", -0.1434f * Rect.rect.width), Art.Card(red ? "card_glow_red" : "card_glow_gold"));
        }
    }
}
