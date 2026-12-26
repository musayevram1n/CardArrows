#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace CardArrows.EditorTools
{
    /// <summary>Import settings of every picture in Assets/Art: sprite, no mipmaps, ASTC 6x6 on phones, 9-slice borders of ASSETS_FINAL.md.</summary>
    public sealed class ArtTextureSettings : AssetPostprocessor
    {
        public const string Folder = "Assets/Art/";

        /// <summary>9-slice borders in source pixels, in the order of ASSETS_FINAL.md: left, top, right, bottom.</summary>
        static readonly Dictionary<string, Vector4> Borders = new Dictionary<string, Vector4>
        {
            { "btn_gold_v1", new Vector4(156, 150, 156, 150) }, { "btn_navy_v1", new Vector4(156, 150, 156, 150) }, { "btn_green_v1", new Vector4(156, 150, 156, 150) },
            { "pill_v1", new Vector4(150, 148, 150, 148) },
            { "progress_bar_v1", new Vector4(79, 78, 79, 78) },
            { "popup_frame_v1", new Vector4(215, 215, 215, 215) },
            { "info_box", new Vector4(130, 118, 130, 118) }, { "info_box_frame", new Vector4(130, 118, 130, 118) },
            { "tabbar_bg", new Vector4(170, 175, 170, 40) },
            { "tray_v2", new Vector4(150, 160, 150, 40) },
            { "btn_square_v1", new Vector4(90, 90, 90, 90) },
        };

        /// <summary>
        /// Never more than 1024 (backgrounds and tables 2048). There are no mipmaps, so small things (icons, ranks) get a size
        /// near the one on the screen: a picture that is shrunk 4 or 5 times while drawing would look rough.
        /// </summary>
        public static int MaxSize(string path)
        {
            string folder = Path.GetFileName(Path.GetDirectoryName(path)), file = Path.GetFileNameWithoutExtension(path);
            switch (folder)
            {
                case "Backgrounds": case "Tables": return 2048;
                case "Icons": case "Digits": case "FX": return 128;
                case "Cards": return file.StartsWith("rank_") || file.StartsWith("suit_") || file.StartsWith("arrow_") ? 128 : 512;
                case "Shop": return 256;
                case "UI":
                    if (file.StartsWith("cal_day_") || file == "path_dot") return 128;
                    if (file.StartsWith("level_node_") || file.StartsWith("toggle_") || file == "btn_round_v1" || file == "btn_close_v1" || file == "badge_v1" || file == "tutorial_hand") return 256;
                    return 1024;
                default: return 1024;
            }
        }

        /// <summary>Raise it when a setting below changes: every computer then imports the pictures again.</summary>
        public override uint GetVersion() { return 2; }

        void OnPreprocessTexture()
        {
            if (!assetPath.StartsWith(Folder)) return;
            var imp = (TextureImporter)assetImporter;
            imp.textureType = TextureImporterType.Sprite;
            imp.spriteImportMode = SpriteImportMode.Single;
            var s = new TextureImporterSettings();
            imp.ReadTextureSettings(s);
            s.spriteMeshType = SpriteMeshType.FullRect;
            s.spriteAlignment = (int)SpriteAlignment.Center;
            s.spriteExtrude = 0;
            imp.SetTextureSettings(s);
            Vector4 b;
            Borders.TryGetValue(Path.GetFileNameWithoutExtension(assetPath), out b);
            imp.spriteBorder = new Vector4(b.x, b.w, b.z, b.y);   // Unity's order: left, bottom, right, top
            imp.spritePixelsPerUnit = 100;
            imp.npotScale = TextureImporterNPOTScale.None;
            imp.wrapMode = TextureWrapMode.Clamp;
            imp.filterMode = FilterMode.Bilinear;
            imp.mipmapEnabled = false;
            imp.alphaIsTransparency = !assetPath.EndsWith(".jpg");
            int max = MaxSize(assetPath);
            imp.maxTextureSize = max;
            foreach (var platform in new[] { "iPhone", "Android" })
                imp.SetPlatformTextureSettings(new TextureImporterPlatformSettings
                {
                    name = platform, overridden = true, maxTextureSize = max, format = TextureImporterFormat.ASTC_6x6,
                    textureCompression = TextureImporterCompression.CompressedHQ, compressionQuality = 100,
                });
        }
    }
}
#endif
