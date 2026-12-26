using UnityEngine;
using UnityEngine.UI;

namespace CardArrows.UI
{
    /// <summary>
    /// Pictures behind the game screen: the city at the top, the table below, and a soft transition between them.
    /// Covers the whole screen including the notch and home indicator zones; the table's frame stays inside the safe area.
    /// </summary>
    [ExecuteAlways]
    public sealed class Backdrop : MonoBehaviour
    {
        public const float FadeHeight = 140f;
        const float Skyline = 0.2f;        // where the feet of the skyline are in the city picture, from its top
        const float SkylineAbove = 90f;    // and how far above the table they are shown
        const float EdgeUv = 0.01f;        // the plain rim of the table art, outside its frame

        RectTransform _rt, _safeRoot;
        BoardLayout _layout;
        RawImage _city, _table, _fade, _bottom;

        public static Backdrop Create(RectTransform layer, RectTransform safeRoot, BoardLayout layout, int cityIndex)
        {
            var rt = UiFactory.Rect(layer, "Backdrop", Vector2.zero, Vector2.one);
            var b = rt.gameObject.AddComponent<Backdrop>();
            b._rt = rt; b._safeRoot = safeRoot; b._layout = layout;
            b._city = b.Picture("City", Art.Background(cityIndex).texture);
            var table = Art.Table(cityIndex).texture;
            b._fade = b.Picture("TableFade", table);
            b._fade.gameObject.AddComponent<FadeUp>();
            b._bottom = b.Picture("TableBottom", table);
            b._table = b.Picture("Table", table);
            layout.Changed += b.Apply;
            b.Apply();
            return b;
        }

        RawImage Picture(string name, Texture texture)
        {
            var img = UiFactory.Rect(_rt, name, Vector2.zero, Vector2.zero).gameObject.AddComponent<RawImage>();
            img.texture = texture;
            img.raycastTarget = false;
            return img;
        }

        void OnDestroy() { if (_layout != null) _layout.Changed -= Apply; }
        void OnRectTransformDimensionsChange() { if (_table != null) Apply(); }

        public void Apply()
        {
            if (this == null || _layout == null || _table == null) return;
            // From the centre of the safe area to the bottom left corner of the screen.
            Vector2 screen = _rt.rect.size;
            Vector2 centre = Vector2.Scale(screen, (_safeRoot.anchorMin + _safeRoot.anchorMax) / 2);
            Rect t = _layout.Geometry.Table;
            t.position += centre;

            Place(_table, t, new Rect(0, 0, 1, 1));
            Place(_fade, Rect.MinMaxRect(0, t.yMax, screen.x, t.yMax + FadeHeight), new Rect(0, 1 - EdgeUv, 1, EdgeUv));
            Place(_bottom, Rect.MinMaxRect(0, 0, screen.x, Mathf.Max(0, t.yMin)), new Rect(0, 0, 1, EdgeUv));

            float strip = screen.y - t.yMax;
            float whole = screen.x * _city.texture.height / _city.texture.width;   // height of the whole picture at screen width
            float hidden = Mathf.Clamp(whole * Skyline - (strip - SkylineAbove), 0, Mathf.Max(0, whole - strip));
            Place(_city, Rect.MinMaxRect(0, t.yMax, screen.x, screen.y), new Rect(0, 1 - (hidden + strip) / whole, 1, strip / whole));
        }

        static void Place(RawImage img, Rect r, Rect uv)
        {
            UiFactory.Place(img.rectTransform, Vector2.zero, Vector2.zero, r.position, r.size);
            img.uvRect = uv;
        }
    }
}
