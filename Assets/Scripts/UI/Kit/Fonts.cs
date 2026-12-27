using TMPro;
using UnityEngine;

namespace CardArrows.UI
{
    /// <summary>The faces of the interface. Serif is for titles, Sans for everything else.</summary>
    public enum FontKind { Sans, SansSemi, SansBold, Serif, SerifSemi, SerifItalic }

    /// <summary>
    /// TextMeshPro fonts baked by the editor (menu CardArrows > Bake fonts) from Noto Sans / Noto Serif: only the letters the game uses.
    /// Japanese and Korean letters come from fallback fonts, so digits and Latin words look the same in every language.
    /// </summary>
    public static class Fonts
    {
        public const string Folder = "Fonts/";
        /// <summary>Material with a soft dark shadow, for light text on pictures.</summary>
        public const string SoftSuffix = " Soft";

        public static string FileName(FontKind kind)
        {
            switch (kind)
            {
                case FontKind.SansSemi: return "NotoSans-SemiBold";
                case FontKind.SansBold: return "NotoSans-ExtraBold";
                case FontKind.Serif: return "NotoSerif-ExtraBold";
                case FontKind.SerifSemi: return "NotoSerif-SemiBold";
                case FontKind.SerifItalic: return "NotoSerif-ExtraBoldItalic";
                default: return "NotoSans-Regular";
            }
        }

        public static TMP_FontAsset Get(FontKind kind) { return Resources.Load<TMP_FontAsset>(Folder + FileName(kind)); }
        public static Material Soft(FontKind kind) { return Resources.Load<Material>(Folder + FileName(kind) + SoftSuffix); }
    }
}
