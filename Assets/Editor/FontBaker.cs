// Makes the TextMeshPro fonts of the game (menu: CardArrows > Bake fonts). Run it again after new texts or a new language:
// the fonts contain only the letters used in Assets/Resources/Localization.
#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using System.Text;
using CardArrows.UI;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.TextCore.LowLevel;

namespace CardArrows.EditorTools
{
    public static class FontBaker
    {
        /// <summary>The font files themselves; an Editor folder is never part of the app.</summary>
        public const string Sources = "Assets/Editor/Fonts/";
        const string To = "Assets/Art/Resources/" + Fonts.Folder;
        const string Texts = "Assets/Resources/Localization/";
        /// <summary>From here on come the letters of Japanese and Korean.</summary>
        const char FirstEastAsian = (char)0x1100;

        [MenuItem("CardArrows/Bake fonts")]
        public static void Bake()
        {
            Directory.CreateDirectory(To);
            Done.Clear();
            string latin, japanese, korean;
            Letters(out latin, out japanese, out korean);
            var kinds = new[] { FontKind.Sans, FontKind.SansSemi, FontKind.SansBold, FontKind.Serif, FontKind.SerifSemi, FontKind.SerifItalic };
            foreach (var kind in kinds)
            {
                bool serif = kind == FontKind.Serif || kind == FontKind.SerifSemi || kind == FontKind.SerifItalic;
                bool regular = kind == FontKind.Sans;
                var fallback = new List<TMP_FontAsset>();
                AddEastAsian(fallback, (serif ? "NotoSerifJP-Bold" : regular ? "NotoSansJP-Regular" : "NotoSansJP-Bold"), japanese);
                AddEastAsian(fallback, (serif ? "NotoSerifKR-Bold" : regular ? "NotoSansKR-Regular" : "NotoSansKR-Bold"), korean);
                var font = Create(Source(Fonts.FileName(kind), ".ttf"), Fonts.FileName(kind), latin, 80, 10);
                font.fallbackFontAssetTable = fallback;
                Save(font);
                Done[Fonts.FileName(kind)] = font;
            }
            // <b> inside a normal line takes the letters of the bold font
            var normal = Done[Fonts.FileName(FontKind.Sans)];
            normal.fontWeightTable[7].regularTypeface = Done[Fonts.FileName(FontKind.SansBold)];
            EditorUtility.SetDirty(normal);
            SetDefaultFont();
            AssetDatabase.SaveAssets();
            Debug.Log("[CardArrows] Fonts written to " + To);
        }

        /// <summary>Every letter of every language file, sorted into the three groups.</summary>
        static void Letters(out string latin, out string japanese, out string korean)
        {
            var l = new SortedSet<char>(); var j = new SortedSet<char>(); var k = new SortedSet<char>();
            for (char c = ' '; c < 127; c++) l.Add(c);
            foreach (char c in "×·…–—“”„«»‘’\u00a0\u2009\u202f") l.Add(c);
            foreach (char c in "\u2660\u2665\u2666\u2663") j.Add(c);   // suits: only the East Asian fonts have them
            foreach (var file in Directory.GetFiles(Texts, "*.json"))
                foreach (char c in File.ReadAllText(file, Encoding.UTF8))
                {
                    if (c < ' ' || c == '\ufeff') continue;
                    if (c < FirstEastAsian || c >= 0x2000 && c < 0x2e80) l.Add(c);
                    else if (c >= 0xac00 && c < 0xd7b0 || c < 0x1200) k.Add(c);
                    else j.Add(c);
                }
            latin = new string(new List<char>(l).ToArray());
            japanese = new string(new List<char>(j).ToArray());
            korean = new string(new List<char>(k).ToArray());
        }

        static readonly Dictionary<string, TMP_FontAsset> Done = new Dictionary<string, TMP_FontAsset>();

        static void AddEastAsian(List<TMP_FontAsset> list, string name, string letters)
        {
            if (letters.Length == 0) return;
            string source = Source(name, ".otf");
            if (source == null) { Debug.LogWarning("[CardArrows] Font source is missing: " + name); return; }
            TMP_FontAsset font;
            if (!Done.TryGetValue(name, out font) || font == null)
            {
                font = Create(source, name, letters, 56, 7);
                Save(font);
                Done[name] = font;
            }
            list.Add(font);
        }

        /// <summary>The file with this name; without it the plain Noto Sans, so that the game always has letters.</summary>
        static string Source(string name, string extension)
        {
            if (File.Exists(Sources + name + extension)) return Sources + name + extension;
            if (extension == ".otf") return null;
            Debug.LogWarning("[CardArrows] Font source is missing, Noto Sans Regular is used: " + name);
            return Sources + "NotoSans-Regular.ttf";
        }

        static TMP_FontAsset Create(string path, string name, string letters, int size, int padding)
        {
            var font = TMP_FontAsset.CreateFontAsset(Path.GetFullPath(path), 0, size, padding, GlyphRenderMode.SDFAA, 2048, 1024);
            font.name = name;
            string missing;
            if (!font.TryAddCharacters(letters, out missing, true)) Debug.LogWarning("[CardArrows] " + name + " has no letters for: " + missing);
            font.atlasPopulationMode = AtlasPopulationMode.Static;
            Debug.Log("[CardArrows] " + name + ": " + font.characterTable.Count + " letters, " + font.atlasTextures.Length + " picture(s)");
            DropUnusedPairs(font);
            return font;
        }

        /// <summary>The font files list kerning for thousands of letters the game never shows; only pairs of baked letters stay.</summary>
        static void DropUnusedPairs(TMP_FontAsset font)
        {
            var baked = new HashSet<uint>();
            foreach (var g in font.glyphTable) baked.Add(g.index);
            var table = font.fontFeatureTable;
            if (table.multipleSubstitutionRecords != null) table.multipleSubstitutionRecords.Clear();
            table.ligatureRecords.Clear();
            table.MarkToBaseAdjustmentRecords.Clear();
            table.MarkToMarkAdjustmentRecords.Clear();
            table.glyphPairAdjustmentRecords.RemoveAll(r => !baked.Contains(r.firstAdjustmentRecord.glyphIndex) || !baked.Contains(r.secondAdjustmentRecord.glyphIndex));
        }

        static void Save(TMP_FontAsset font)
        {
            string path = To + font.name + ".asset";
            AssetDatabase.DeleteAsset(path);
            AssetDatabase.CreateAsset(font, path);
            font.material.name = font.name + " Material";
            AssetDatabase.AddObjectToAsset(font.material, font);
            foreach (var t in font.atlasTextures) { t.name = font.name + " Atlas"; AssetDatabase.AddObjectToAsset(t, font); }

            // Soft dark shadow below light words on a picture (CSS: 0 1px 3px black).
            var soft = new Material(font.material) { name = font.name + Fonts.SoftSuffix };
            soft.EnableKeyword("UNDERLAY_ON");
            soft.SetColor(ShaderUtilities.ID_UnderlayColor, new Color(0, 0, 0, 0.85f));
            soft.SetFloat(ShaderUtilities.ID_UnderlayOffsetX, 0f);
            soft.SetFloat(ShaderUtilities.ID_UnderlayOffsetY, -0.55f);
            soft.SetFloat(ShaderUtilities.ID_UnderlayDilate, 0.25f);
            soft.SetFloat(ShaderUtilities.ID_UnderlaySoftness, 0.5f);
            string softPath = To + soft.name + ".mat";
            AssetDatabase.DeleteAsset(softPath);
            AssetDatabase.CreateAsset(soft, softPath);
            EditorUtility.SetDirty(font);
        }

        static void SetDefaultFont()
        {
            var settings = new SerializedObject(TMP_Settings.instance);
            settings.FindProperty("m_defaultFontAsset").objectReferenceValue = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(To + Fonts.FileName(FontKind.Sans) + ".asset");
            settings.FindProperty("m_defaultSpriteAsset").objectReferenceValue = null;
            settings.FindProperty("m_enableEmojiSupport").boolValue = false;
            settings.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}
#endif
