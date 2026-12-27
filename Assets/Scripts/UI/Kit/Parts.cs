using System;
using CardArrows.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace CardArrows.UI
{
    /// <summary>The parts that look the same on every screen (task 2). Coordinates are those of the mockups.</summary>
    public static class Parts
    {
        // ---------- buttons ----------

        /// <summary>Square navy button with a gold frame and an icon.</summary>
        public static Button IconButton(Transform parent, string name, UiIcon icon, float x, float y, float side, float iconSize, Action onClick)
        {
            var img = Kit.Pic(parent, name, Art.Button, x, y, side, side);
            Kit.Icon(img.transform, "Icon", icon, (side - iconSize) / 2, (side - iconSize) / 2, iconSize, iconSize);
            return Kit.Press(img, onClick);
        }

        public enum Look { Gold, Navy, Green }

        /// <summary>Wide 9-sliced button with a word in it.</summary>
        public static Button TextButton(Transform parent, string name, Look look, string text, float size, float x, float y, float w, float h, Action onClick)
        {
            string file = look == Look.Gold ? "btn_gold_v1" : look == Look.Green ? "btn_green_v1" : "btn_navy_v1";
            var img = Kit.Slice(parent, name, Art.Ui(file), h / 309f, x, y, w, h);
            Kit.Line(img.transform, "Label", text, FontKind.SansBold, size, InkOn(look), Kit.ButtonPad, 0, w - 2 * Kit.ButtonPad, h - 2);
            return Kit.Press(img, onClick);
        }

        static Color InkOn(Look look) { return look == Look.Gold ? Theme.OnGold : look == Look.Green ? Color.white : Theme.GoldLight; }

        /// <summary>The big golden button at the bottom of Home, Map, Daily and City completed.</summary>
        public static Button Cta(Transform bottomFrame, string text, float size, Action onClick)
        {
            return TextButton(bottomFrame, "Cta", Look.Gold, text, size, 60, 668, 270, 62, onClick);
        }

        /// <summary>306 x 54, one in a row of a popup.</summary>
        public static Button Wide(Transform parent, string name, Look look, string text, float x, float y, Action onClick)
        {
            return TextButton(parent, name, look, text, 18, x, y, 306, 54, onClick);
        }

        /// <summary>148 x 54, two in a row.</summary>
        public static Button Half(Transform parent, string name, Look look, string text, float x, float y, Action onClick, float size = 15)
        {
            var b = TextButton(parent, name, look, text, size, x, y, 148, 54, onClick);
            b.GetComponentInChildren<TextMeshProUGUI>().characterSpacing = -0.2f / size * 100f;
            return b;
        }

        /// <summary>Green half button with a film icon: something for watching an ad.</summary>
        public static Button HalfAd(Transform parent, string name, string text, float size, Action onClick)
        {
            var b = Half(parent, name, Look.Green, text, 0, 0, onClick, size);
            AddIcon(b, UiIcon.Video, 17, 17, 5).rectTransform.anchoredPosition += new Vector2(0, -1);
            return b;
        }

        /// <summary>Wide navy button of a menu: icon and word start at the same place in every row.</summary>
        public static Button MenuRow(Transform parent, string name, UiIcon icon, string text, Action onClick)
        {
            var b = Wide(parent, name, Look.Navy, text, 0, 0, onClick);
            Kit.Icon(b.transform, "Icon", icon, 62, 14, 26, 26);
            var label = b.GetComponentInChildren<TextMeshProUGUI>();
            Kit.Place(label.rectTransform, 104, 0, 306 - 104 - Kit.ButtonPad, 52);
            label.alignment = TextAlignmentOptions.Left;
            return b;
        }

        /// <summary>Underlined words without a button around them; the touch area is 44 high.</summary>
        public static Button Link(Transform parent, string name, string text, FontKind font, float size, Color color, float width, Action onClick)
        {
            var b = Kit.Area(parent, name, 0, 0, width, 44, onClick);
            Kit.Line(b.transform, "Label", text, font, size, color, 0, 0, width, 44).Underline(color);
            return b;
        }

        /// <summary>Puts an icon in front of the word of a button; both together stand in the middle.</summary>
        public static Image AddIcon(Button button, UiIcon icon, float w, float h, float gap)
        {
            var box = (RectTransform)button.transform;
            var label = button.GetComponentInChildren<TextMeshProUGUI>();
            float room = box.sizeDelta.x - 2 * Kit.ButtonPad - w - gap;
            float text = Mathf.Min(room, label.GetPreferredValues(label.text, 9999, 0).x * label.fontSizeMax / label.fontSize);
            float left = (box.sizeDelta.x - (w + gap + text)) / 2;
            Kit.Place(label.rectTransform, left + w + gap, 0, text + 1, box.sizeDelta.y - 2);
            return Kit.Icon(box, "Icon", icon, left, (box.sizeDelta.y - 2 - h) / 2, w, h);
        }

        // ---------- top and bottom ----------

        /// <summary>Gold plate with the name of the screen or city, 250 x 58 in the menus.</summary>
        public static TextMeshProUGUI TitlePlate(Transform parent, string text, float x = 70, float y = 122, float w = 250, float h = 58, float size = 22)
        {
            var img = Kit.Pic(parent, "TitlePlate", Art.Plate, x, y, w, h);
            float inset = w * 16f / 250f;   // 218 pt for the words on the plate of 250
            return Kit.Line(img.transform, "Title", text, FontKind.Serif, size, Theme.GoldLight, inset, 0, w - 2 * inset, h - 2);
        }

        public static void Settings(App app, Transform topFrame)
        {
            IconButton(topFrame, "Settings", UiIcon.Settings, 322, 54, 52, 27, () => app.ShowSettings());
        }

        public static void Back(Transform topFrame, Action onClick) { IconButton(topFrame, "Back", UiIcon.Back, 16, 54, 52, 24, onClick); }

        // ---------- small things ----------

        /// <summary>One line of small text on a dark rounded ground (over a city picture), centred at centreX.</summary>
        public static TextMeshProUGUI Chip(Transform parent, string name, string text, float centreX, float y)
        {
            const float h = 24, pad = 12, max = 340;
            var rt = Kit.Rect(parent, name, centreX - max / 2, y, max, h);
            var t = Kit.Line(rt, "Label", text, FontKind.SansSemi, 13, Theme.Cream, pad, 0, max - 2 * pad, h);
            float w = Mathf.Min(max, t.GetPreferredValues(t.text, 9999, 0).x * 13f / t.fontSize + 2 * pad + 1);
            Kit.Place(rt, centreX - w / 2, y, w, h);
            Kit.Place(t.rectTransform, pad, 0, w - 2 * pad, h);
            var bg = Kit.Slice(rt, Shapes.Rounded(12), 1f);
            bg.color = Theme.ChipDark;
            return t;
        }

        /// <summary>Small word tag: "Popular", "you took". Centred at centreX.</summary>
        public static RectTransform Tag(Transform parent, string name, string text, Color color, float size, float h, float pad, float centreX, float y, float maxWidth)
        {
            var img = Kit.Round(parent, name, color, h / 2, centreX - maxWidth / 2, y, maxWidth, h);
            var t = Kit.Line(img.transform, "Label", text, FontKind.SansBold, size, Color.white, pad, 0, maxWidth - 2 * pad, h);
            t.fontSizeMin = Mathf.Min(9, size);
            float w = Mathf.Min(maxWidth, t.GetPreferredValues(t.text, 9999, 0).x * size / t.fontSize + 2 * pad + 1);
            Kit.Place(img.rectTransform, centreX - w / 2, y, w, h);
            Kit.Place(t.rectTransform, pad, 0, w - 2 * pad, h);
            return img.rectTransform;
        }

        /// <summary>
        /// Picture of something to buy, filling a square with its visible part. The files have 28 empty pixels on every side.
        /// </summary>
        public static Image Goods(Transform parent, string file, float x, float y, float side)
        {
            float width = file == "shop_chest" ? 428 : file == "shop_coins_l" ? 623 : file == "shop_coins_m" ? 528 : file == "shop_coins_s" ? 290 : 400;
            var sprite = Art.Get("Shop/" + file);
            float height = width * sprite.rect.height / sprite.rect.width, scale = side / (Mathf.Max(width, height) - 2 * 28);
            return Kit.Pic(parent, "Picture", sprite, x + (side - width * scale) / 2, y + (side - height * scale) / 2, width * scale, height * scale);
        }

        /// <summary>Navy box with a gold frame (Shop, Daily, City completed).</summary>
        public static RectTransform InfoBox(Transform parent, string name, float x, float y, float w, float h)
        {
            return Kit.Slice(parent, name, Art.Ui("info_box"), 0.17f, x, y, w, h).rectTransform;
        }

        /// <summary>Bar with a golden fill (0..1); returns the fill, to change it later with SetFill.</summary>
        public static RectTransform ProgressBar(Transform parent, string name, float value, float x, float y, float w, float h)
        {
            var bar = Kit.Slice(parent, name, Art.Ui("progress_bar_v1"), h / 158f, x, y, w, h);
            float inset = h * 0.27f;
            var room = Kit.Rect(bar.transform, "Room", inset, inset, w - 2 * inset, h - 2 * inset);
            var fill = Kit.Slice(Kit.Fill(room, "Fill"), GoldFill(h - 2 * inset), 1f);
            fill.rectTransform.pivot = new Vector2(0, 0.5f);
            SetFill(fill.rectTransform, value);
            return fill.rectTransform;
        }

        public static void SetFill(RectTransform fill, float value)
        {
            var room = ((RectTransform)fill.parent).sizeDelta;
            value = Mathf.Clamp01(value);
            fill.gameObject.SetActive(value > 0);
            fill.anchorMin = Vector2.zero; fill.anchorMax = Vector2.one;
            fill.offsetMin = Vector2.zero;
            fill.offsetMax = new Vector2(-(room.x - Mathf.Max(room.y, room.x * value)), 0);   // never shorter than it is high
        }

        static Sprite GoldFill(float height)
        {
            return Shapes.Pill(height, new Shapes.Stop(0, Theme.Hex(0xFBE7A6)), new Shapes.Stop(0.5f, Theme.Hex(0xE0B455)), new Shapes.Stop(1, Theme.Hex(0xB9862B)));
        }

        /// <summary>Round soft light behind an active thing.</summary>
        public static Image Glow(Transform parent, float alpha, float x, float y, float w, float h)
        {
            var img = Kit.Pic(parent, "Glow", Shapes.Spot, x, y, w, h);
            img.color = new Color(Theme.GoldLight.r, Theme.GoldLight.g, Theme.GoldLight.b, alpha);
            return img;
        }

        /// <summary>Difficulty ribbon with its word bent along it.</summary>
        public static RectTransform Ribbon(Transform parent, bool veryHard, string text, FontKind font, float size, float x, float y, float w, float h)
        {
            var img = Kit.Pic(parent, "Ribbon", Art.Ui(veryHard ? "ribbon_veryhard" : "ribbon_hard"), x, y, w, h);
            float field = w * 0.72f, middle = h * 0.34f;   // the flat field is above the middle of the picture
            var t = Kit.Line(img.transform, "Label", text, font, size, Color.white, (w - field) / 2, middle - h * 0.3f, field, h * 0.6f).Soft(font);
            t.gameObject.AddComponent<CurvedText>().Curve = 0.000265f * 1048f / w;
            return img.rectTransform;
        }

        /// <summary>The small ribbon "Hard" / "Very hard" under a level (126 x 46).</summary>
        public static void TagRibbon(Transform parent, LevelTag tag, float x, float y)
        {
            bool extreme = tag == LevelTag.Extreme;
            Ribbon(parent, extreme, Localization.T(extreme ? "tag.extreme" : "tag.hard"), FontKind.SansBold, 14, x, y, 126, 46);
        }

        /// <summary>Thin golden ornament line.</summary>
        public static void Divider(Transform parent, float x, float y, float w) { Kit.Pic(parent, "Divider", Art.Ui("divider_v1"), x, y, w, w * 76f / 2142f); }
    }
}
