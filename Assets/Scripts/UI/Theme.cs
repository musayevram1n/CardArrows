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

        // ---------- palette of docs/art_bible.md ----------

        public static readonly Color Navy = Hex(0x0B1A33), NavyLight = Hex(0x0F2245);
        public static readonly Color Gold = Hex(0xD4A84B);
        /// <summary>Titles, and words on navy buttons.</summary>
        public static readonly Color GoldLight = Hex(0xF3D48A);
        public static readonly Color GoldDark = Hex(0x6E4E12);
        /// <summary>Normal text on dark ground.</summary>
        public static readonly Color Cream = Hex(0xF7F1E3);
        /// <summary>Secondary text.</summary>
        public static readonly Color Sand = Hex(0xD6C8A2);
        /// <summary>Words on golden buttons.</summary>
        public static readonly Color OnGold = Hex(0x2A1D05);
        public static readonly Color Grey = Hex(0xA9B4CE);
        public static readonly Color Green = Hex(0x1E8A55), Red = Hex(0xB3202A), Orange = Hex(0xF3B25A);
        /// <summary>Rank colours.</summary>
        public static readonly Color CardBlack = Hex(0x1B1B24), CardRed = Hex(0xB3202A);
        /// <summary>Background of small text that lies on a city picture.</summary>
        public static readonly Color ChipDark = Hex(0x050C1C, 0.72f);
        /// <summary>Dark layer behind popups and on Daily, Album, Shop and Settings.</summary>
        public static readonly Color Dim = Hex(0x030814, 0.7f);
        public static readonly Color BadgePill = Hex(0x8E1522), BadgePillRim = Hex(0xE9C877);
        /// <summary>Handwriting on the white strip of a postcard.</summary>
        public static readonly Color PostcardInk = Hex(0x1B2A4A);

        public static Color Hex(int rgb, float alpha = 1f)
        {
            return new Color(((rgb >> 16) & 255) / 255f, ((rgb >> 8) & 255) / 255f, (rgb & 255) / 255f, alpha);
        }

        public static readonly string[] Ranks = { "", "A", "2", "3", "4", "5", "6", "7", "8", "9", "10", "J", "Q", "K" };
    }
}
