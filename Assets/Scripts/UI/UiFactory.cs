using UnityEngine;
using UnityEngine.UI;

namespace CardArrows.UI
{
    /// <summary>Small helpers that create uGUI objects from code.</summary>
    public static class UiFactory
    {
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

        public static void SetLabel(Button b, string text)
        {
            b.GetComponentInChildren<Text>().text = text;
        }
    }
}
