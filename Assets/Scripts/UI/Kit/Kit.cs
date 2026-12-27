using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace CardArrows.UI
{
    /// <summary>
    /// Creates the basic elements at the coordinates of the mockups: x from the left and y down from the top edge of the parent,
    /// in points. The composed parts (plates, bars, popups) are in Parts and Popup.
    /// </summary>
    public static class Kit
    {
        /// <summary>Smallest text size anywhere.</summary>
        public const float MinText = 12f;
        /// <summary>Words in a button never come closer to its edge.</summary>
        public const float ButtonPad = 14f;

        // ---------- places ----------

        /// <summary>Empty rect with its upper left corner at (x, y) of the parent. The pivot is in its middle, for animations.</summary>
        public static RectTransform Rect(Transform parent, string name, float x, float y, float w, float h)
        {
            var rt = (RectTransform)new GameObject(name, typeof(RectTransform)).transform;
            rt.SetParent(parent, false);
            Place(rt, x, y, w, h);
            return rt;
        }

        public static void Place(RectTransform rt, float x, float y, float w, float h)
        {
            rt.anchorMin = rt.anchorMax = new Vector2(0, 1);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = new Vector2(w, h);
            rt.anchoredPosition = new Vector2(x + w / 2, -(y + h / 2));
        }

        /// <summary>Rect as big as its parent, moved out (negative) or in by the given margin on every side.</summary>
        public static RectTransform Fill(Transform parent, string name, float margin = 0f)
        {
            var rt = (RectTransform)new GameObject(name, typeof(RectTransform)).transform;
            rt.SetParent(parent, false);
            rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.one * margin; rt.offsetMax = Vector2.one * -margin;
            return rt;
        }

        // ---------- pictures ----------

        public static Image Pic(RectTransform rt, Sprite sprite)
        {
            var img = rt.gameObject.AddComponent<Image>();
            img.sprite = sprite;
            img.raycastTarget = false;
            return img;
        }

        /// <summary>The whole picture, scaled.</summary>
        public static Image Pic(Transform parent, string name, Sprite sprite, float x, float y, float w, float h)
        {
            return Pic(Rect(parent, name, x, y, w, h), sprite);
        }

        /// <summary>An icon that keeps its proportions inside the box.</summary>
        public static Image Icon(Transform parent, string name, UiIcon icon, float x, float y, float w, float h)
        {
            var img = Pic(parent, name, Art.IconSprite(icon), x, y, w, h);
            img.preserveAspect = true;
            return img;
        }

        /// <summary>9-sliced picture. Scale = points per source pixel of the corners (table in ASSETS_FINAL.md).</summary>
        public static Image Slice(Transform parent, string name, Sprite sprite, float scale, float x, float y, float w, float h)
        {
            return Slice(Rect(parent, name, x, y, w, h), sprite, scale);
        }

        public static Image Slice(RectTransform rt, Sprite sprite, float scale)
        {
            var img = Pic(rt, sprite);
            img.type = Image.Type.Sliced;
            img.pixelsPerUnitMultiplier = 1f / scale;
            return img;
        }

        /// <summary>Rounded box of one colour.</summary>
        public static Image Round(Transform parent, string name, Color color, float radius, float x, float y, float w, float h)
        {
            var img = Slice(parent, name, Shapes.Rounded(radius), 1f, x, y, w, h);
            img.color = color;
            return img;
        }

        /// <summary>Soft shadow (CSS box-shadow 0 down blur) behind a rounded box that will be drawn at (x, y, w, h).</summary>
        public static Image Shadow(Transform parent, float radius, float down, float blur, Color color, float x, float y, float w, float h)
        {
            var img = Slice(parent, "Shadow", Shapes.Soft(radius, blur), 1f, x - blur, y - blur + down, w + 2 * blur, h + 2 * blur);
            img.color = color;
            return img;
        }

        /// <summary>The same shadow for a parent whose size changes: it always fills it.</summary>
        public static Image ShadowOf(RectTransform box, float radius, float down, float blur, Color color)
        {
            var rt = Fill(box, "Shadow", -blur);
            rt.anchoredPosition += new Vector2(0, -down);
            var img = Slice(rt, Shapes.Soft(radius, blur), 1f);
            img.color = color;
            return img;
        }

        // ---------- text ----------

        /// <summary>
        /// One line of text, placed in its box like a line of the mockups (CSS). It gets smaller (down to 12 pt) before it
        /// would leave the box, and never wraps.
        /// </summary>
        public static TextMeshProUGUI Line(Transform parent, string name, string text, FontKind font, float size, Color color, float x, float y, float w, float h,
                                           TextAlignmentOptions align = TextAlignmentOptions.Center)
        {
            var t = Text(Rect(parent, name, x, y, w, h), text, font, size, color, align);
            t.textWrappingMode = TextWrappingModes.NoWrap;
            t.enableAutoSizing = true;
            t.fontSizeMin = Mathf.Min(MinText, size);
            t.fontSizeMax = size;
            t.margin = new Vector4(0, -2 * size, 0, -2 * size);   // only the width limits the size, not the height
            return t;
        }

        /// <summary>Text of several lines with this distance between them; its box has the height it needs.</summary>
        public static TextMeshProUGUI Block(Transform parent, string name, string text, FontKind font, float size, float lineHeight, Color color, float x, float y, float w,
                                            TextAlignmentOptions align = TextAlignmentOptions.Center, bool balance = true)
        {
            var t = Text(Rect(parent, name, x, y, w, lineHeight), text, font, size, color, align);
            t.textWrappingMode = TextWrappingModes.Normal;
            SetLineHeight(t, lineHeight);
            int lines = Lines(t, w, lineHeight);
            float width = w;
            if (balance && lines > 1)
            {
                // Lines of about the same length (CSS text-wrap: balance): the narrowest box that does not need one more line.
                float low = w / lines * 0.8f, high = w;
                for (int i = 0; i < 9; i++)
                {
                    float mid = (low + high) / 2;
                    if (Lines(t, mid, lineHeight) > lines) low = mid; else high = mid;
                }
                width = Mathf.Min(w, high + 0.5f);
            }
            float left = align == TextAlignmentOptions.Center ? x + (w - width) / 2 : x;
            Place(t.rectTransform, left, y, width, lines * lineHeight);
            return t;
        }

        /// <summary>Height of a block made by Block.</summary>
        public static float HeightOf(TMP_Text block) { return block.rectTransform.sizeDelta.y; }

        static TextMeshProUGUI Text(RectTransform rt, string text, FontKind font, float size, Color color, TextAlignmentOptions align)
        {
            var t = rt.gameObject.AddComponent<TextMeshProUGUI>();
            t.font = Fonts.Get(font);
            t.fontSize = size;
            t.color = color;
            t.alignment = align;
            t.raycastTarget = false;
            t.overflowMode = TextOverflowModes.Overflow;
            Set(t, text);
            return t;
        }

        /// <summary>
        /// Changes the words. A small gap before every colon keeps it from touching the letter before it. Japanese has no spaces,
        /// so its texts mark the places where a line may end with a zero-width space; they never break anywhere else.
        /// </summary>
        public static void Set(TMP_Text t, string text)
        {
            text = text.Replace(":", "<space=0.1em>:");
            if (text.IndexOf(MayBreak) >= 0) text = "<nobr>" + text.Replace(MayBreak.ToString(), "</nobr>" + MayBreak + "<nobr>") + "</nobr>";
            t.text = text;
        }

        const char MayBreak = '\u200b';

        /// <summary>Soft dark shadow, for light words on a picture.</summary>
        public static T Soft<T>(this T t, FontKind font) where T : TMP_Text { t.fontSharedMaterial = Fonts.Soft(font); return t; }

        /// <summary>The same words once more behind the text, moved down: a hard edge (CSS text-shadow without blur).</summary>
        public static TextMeshProUGUI HardShadow(this TextMeshProUGUI t, float down, Color color)
        {
            var copy = UnityEngine.Object.Instantiate(t, t.transform.parent);
            copy.name = t.name + "Shadow";
            copy.color = color;
            copy.rectTransform.anchoredPosition += new Vector2(0, -down);
            copy.transform.SetSiblingIndex(t.transform.GetSiblingIndex());
            return t;
        }

        /// <summary>A thin line four points under one line of text (CSS text-underline-offset; the underline of TextMeshPro is too near).</summary>
        public static TextMeshProUGUI Underline(this TextMeshProUGUI t, Color color)
        {
            t.ForceMeshUpdate(true);
            var box = t.rectTransform.rect;
            var line = t.textInfo.lineInfo[0];
            float left = line.lineExtents.min.x, width = line.lineExtents.max.x - left;
            Pic(t.transform, "Underline", null, left - box.xMin, box.yMax - line.baseline + 3.5f, width, 1).color = color;
            return t;
        }

        /// <summary>Distance between letters in points (CSS letter-spacing).</summary>
        public static TextMeshProUGUI Spaced(this TextMeshProUGUI t, float points)
        {
            t.characterSpacing = points / t.fontSizeMax * 100f;
            t.rectTransform.anchoredPosition += new Vector2(points / 2, 0);   // the space after the last letter does not count
            return t;
        }

        static void SetLineHeight(TMP_Text t, float lineHeight)
        {
            var face = t.font.faceInfo;
            t.lineSpacing = (lineHeight / t.fontSize - face.lineHeight / face.pointSize) * 100f;
        }

        static int Lines(TMP_Text t, float width, float lineHeight)
        {
            float one = t.GetPreferredValues("X", width, 0).y;
            return Mathf.Max(1, 1 + Mathf.RoundToInt((t.GetPreferredValues(t.text, width, 0).y - one) / lineHeight));
        }

        // ---------- touch ----------

        /// <summary>Makes a picture tappable (at least 44 x 44 pt).</summary>
        public static Button Press(Image img, Action onClick)
        {
            img.raycastTarget = true;
            var b = img.gameObject.AddComponent<Button>();
            b.targetGraphic = img;
            img.gameObject.AddComponent<MinTouchArea>();
            if (onClick != null) b.onClick.AddListener(() => onClick());
            return b;
        }

        /// <summary>Invisible tappable area.</summary>
        public static Button Area(Transform parent, string name, float x, float y, float w, float h, Action onClick)
        {
            var img = Rect(parent, name, x, y, w, h).gameObject.AddComponent<Image>();
            img.color = Color.clear;
            var b = Press(img, onClick);
            b.transition = Selectable.Transition.None;
            return b;
        }
    }
}
