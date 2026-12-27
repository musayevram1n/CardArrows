using UnityEngine;

namespace CardArrows.UI
{
    /// <summary>Shared colours.</summary>
    public static class Theme
    {
        /// <summary>Border of the card back, the colour of the card face.</summary>
        public static readonly Color Ivory = Hex(0xF7F1E3);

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
