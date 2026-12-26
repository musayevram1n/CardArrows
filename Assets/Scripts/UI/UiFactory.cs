using UnityEngine;
using UnityEngine.UI;

namespace CardArrows.UI
{
    /// <summary>Small helpers that create uGUI objects from code.</summary>
    public static class UiFactory
    {
        /// <summary>Smallest distance from the screen edges: 8 pt (on the iPhone SE) in canvas units.</summary>
        public const float Edge = 24f;
        public const float ReferenceWidth = 1080f, ReferenceHeight = 1920f;

        static Font _font;
        public static Font DefaultFont
        {
            get
            {
                if (_font == null) _font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
                return _font;
            }
        }

        public static RectTransform Rect(Transform parent, string name, Vector2 anchorMin, Vector2 anchorMax)
        {
            var go = new GameObject(name, typeof(RectTransform));
            var rt = (RectTransform)go.transform;
            rt.SetParent(parent, false);
            rt.anchorMin = anchorMin; rt.anchorMax = anchorMax;
            rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero;
            return rt;
        }

        /// <summary>Fixed-size rect: anchored at anchor (0..1 of the parent), placed at pos (units) from it.</summary>
        public static RectTransform Fixed(Transform parent, string name, Vector2 anchor, Vector2 pivot, Vector2 pos, Vector2 size)
        {
            var rt = Rect(parent, name, anchor, anchor);
            rt.pivot = pivot;
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;
            return rt;
        }

        /// <summary>Moves an existing element to a fixed size and position (see Fixed).</summary>
        public static void Place(RectTransform rt, Vector2 anchor, Vector2 pivot, Vector2 pos, Vector2 size)
        {
            rt.anchorMin = rt.anchorMax = anchor;
            rt.pivot = pivot;
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;
        }

        public static Image Box(Transform parent, string name, Vector2 anchorMin, Vector2 anchorMax, Color color)
        {
            var rt = Rect(parent, name, anchorMin, anchorMax);
            var img = rt.gameObject.AddComponent<Image>();
            img.color = color;
            return img;
        }

        public static Text Label(Transform parent, string name, Vector2 anchorMin, Vector2 anchorMax,
                                 string text, int size, Color color, TextAnchor align)
        {
            var rt = Rect(parent, name, anchorMin, anchorMax);
            var t = rt.gameObject.AddComponent<Text>();
            t.font = DefaultFont;
            t.text = text; t.fontSize = size; t.color = color; t.alignment = align;
            t.horizontalOverflow = HorizontalWrapMode.Wrap;
            t.verticalOverflow = VerticalWrapMode.Overflow;
            t.raycastTarget = false;
            return t;
        }

        public static Button TextButton(Transform parent, string name, Vector2 anchorMin, Vector2 anchorMax,
                                        string text, int size, Color bg, Color fg)
        {
            var img = RoundBox(parent, name, anchorMin, anchorMax, bg);
            var btn = img.gameObject.AddComponent<Button>();
            btn.targetGraphic = img;
            img.gameObject.AddComponent<MinTouchArea>();
            Label(img.transform, "Label", Vector2.zero, Vector2.one, text, size, fg, TextAnchor.MiddleCenter);
            return btn;
        }

        public static Image IconImage(Transform parent, string name, Vector2 anchorMin, Vector2 anchorMax, Icon icon, Color color)
        {
            var img = Box(parent, name, anchorMin, anchorMax, color);
            img.sprite = Icons.Get(icon);
            img.preserveAspect = true;
            img.raycastTarget = false;
            return img;
        }

        /// <summary>Image with the rounded 9-sliced sprite (cards, buttons, panels).</summary>
        public static Image RoundBox(Transform parent, string name, Vector2 anchorMin, Vector2 anchorMax, Color color)
        {
            var img = Box(parent, name, anchorMin, anchorMax, color);
            img.sprite = Icons.Get(Icon.RoundRect);
            img.type = Image.Type.Sliced;
            return img;
        }

        /// <summary>A painted 9-sliced picture (button, plate, tray); its corners keep their proportions at any size.</summary>
        public static Image Sliced(Transform parent, string name, Sprite sprite)
        {
            var img = Box(parent, name, Vector2.zero, Vector2.zero, Color.white);
            img.sprite = sprite;
            img.type = Image.Type.Sliced;
            img.raycastTarget = false;
            img.gameObject.AddComponent<SliceScale>();
            return img;
        }

        /// <summary>A painted icon, untinted.</summary>
        public static Image ArtIcon(Transform parent, string name, Vector2 anchorMin, Vector2 anchorMax, UiIcon icon)
        {
            var img = Box(parent, name, anchorMin, anchorMax, Color.white);
            img.sprite = Art.IconSprite(icon);
            img.preserveAspect = true;
            img.raycastTarget = false;
            return img;
        }

        /// <summary>Square navy button with a gold frame and a painted icon; tappable area at least 44 x 44 pt.</summary>
        public static Button IconButton(Transform parent, string name, UiIcon icon)
        {
            var img = Sliced(parent, name, Art.Button);
            img.raycastTarget = true;
            var btn = img.gameObject.AddComponent<Button>();
            btn.targetGraphic = img;
            img.gameObject.AddComponent<MinTouchArea>();
            ArtIcon(img.transform, "Icon", new Vector2(0.2f, 0.2f), new Vector2(0.8f, 0.8f), icon);
            return btn;
        }

        /// <summary>Serif font of the phone for titles (Georgia / Times on iOS and Windows); the default font if there is none.</summary>
        public static Font TitleFont
        {
            get
            {
                if (_titleFont == null) _titleFont = Font.CreateDynamicFontFromOSFont(new[] { "Georgia", "Times New Roman", "Times", "Noto Serif", "serif" }, 48);
                return _titleFont != null ? _titleFont : DefaultFont;
            }
        }
        static Font _titleFont;

        public static void SetLabel(Button b, string text)
        {
            b.GetComponentInChildren<Text>().text = text;
        }
    }
}
