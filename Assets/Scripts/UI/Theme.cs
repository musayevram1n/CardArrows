using UnityEngine;

namespace CardArrows.UI
{
    /// <summary>Shared colours. City themes (GDD 5.2) will replace Felt per city.</summary>
    public static class Theme
    {
        public static readonly Color Felt = new Color(0.12f, 0.36f, 0.23f);
        /// <summary>No tint: the card picture has its own colour.</summary>
        public static readonly Color CardWhite = Color.white;
        /// <summary>Border of the card back, the colour of the card face (#F7F1E3).</summary>
        public static readonly Color Ivory = new Color32(0xF7, 0xF1, 0xE3, 0xFF);
        public static readonly Color CardBlocked = new Color(1f, 0.55f, 0.5f);
        public static readonly Color Ink = new Color(0.1f, 0.1f, 0.12f);
        public static readonly Color RedInk = new Color(0.78f, 0.1f, 0.1f);
        public static readonly Color Glow = new Color(1f, 0.85f, 0.2f, 1f);
        public static readonly Color HeartOn = new Color(1f, 0.35f, 0.35f);
        public static readonly Color HeartOff = new Color(1f, 1f, 1f, 0.3f);
        public static readonly Color StarOn = new Color(0.98f, 0.72f, 0.1f);
        public static readonly Color StarOff = new Color(0.75f, 0.72f, 0.65f);
        public static readonly Color Panel = new Color(0.97f, 0.95f, 0.88f);
        public static readonly Color ButtonGreen = new Color(0.16f, 0.45f, 0.3f);
        public static readonly Color ButtonBlue = new Color(0.16f, 0.25f, 0.5f);
        public static readonly Color ButtonDark = new Color(0f, 0f, 0f, 0.35f);
        /// <summary>Boxes of the upper bar in the game: text on them stays readable over the city picture.</summary>
        public static readonly Color BarDark = new Color(0.04f, 0.07f, 0.16f, 0.85f);
        public static readonly Color StockLabel = new Color(0.04f, 0.08f, 0.18f, 0.85f);
        public static readonly Color TagHard = new Color(0.93f, 0.49f, 0.08f);
        public static readonly Color TagExtreme = new Color(0.8f, 0.14f, 0.16f);
        public static readonly Color Locked = new Color(0.45f, 0.5f, 0.47f);
        /// <summary>Title text on the gold plate.</summary>
        public static readonly Color LightGold = new Color(0.98f, 0.88f, 0.62f);
        /// <summary>Small badges: booster count or price, stock count.</summary>
        public static readonly Color BadgeRed = new Color(0.52f, 0.06f, 0.09f);
        public static readonly Color BadgeRim = new Color(0.86f, 0.66f, 0.24f);
        /// <summary>Inside of the streak bar: opaque, so its gold rim stays a clean line.</summary>
        public static readonly Color TrackDark = new Color(0.03f, 0.06f, 0.14f);
        /// <summary>Tint of a painted icon that is switched off (lost life, star not earned).</summary>
        public static readonly Color IconOff = new Color(0.32f, 0.33f, 0.4f, 0.75f);

        public static readonly string[] Ranks = { "", "A", "2", "3", "4", "5", "6", "7", "8", "9", "10", "J", "Q", "K" };
    }
}
