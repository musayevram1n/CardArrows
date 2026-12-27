using UnityEngine;
using UnityEngine.UI;

namespace CardArrows.UI
{
    /// <summary>A city picture in the white photo frame, with the name of the city on its strip. Never tilted.</summary>
    public static class Postcard
    {
        /// <summary>Height / width of the frame picture.</summary>
        public const float Aspect = 692f / 596f;

        /// <param name="picture">Null = a locked postcard with a lock.</param>
        public static RectTransform Create(Transform parent, string name, Sprite picture, string city, float x, float y, float width, float textSize)
        {
            var rt = Kit.Rect(parent, name, x, y, width, width * Aspect);
            Kit.Shadow(rt, 2, width * 0.03f, width * 0.05f, new Color(0, 0, 0, 0.5f), 0, 0, width, width * Aspect);
            // slightly bigger than the window of the frame
            float px = width * 0.05206f, py = width * 0.05373f, pw = width * 0.896f, ph = width * 0.8859f;
            bool locked = picture == null;
            float light = locked ? 0.82f : 1f;
            if (locked)
            {
                var ground = Kit.Pic(rt, "Empty", null, px, py, pw, ph);
                ground.color = Dark(Theme.Hex(0x1A2C52), light);
                float side = width * 0.343f;
                Kit.Icon(ground.transform, "Lock", UiIcon.Lock, (pw - side) / 2, (ph - side) / 2, side, side).color = Dark(Color.white, light);
            }
            else Kit.Pic(rt, "Photo", picture, px, py, pw, ph);
            Kit.Pic(Kit.Fill(rt, "FrameArt"), Art.Ui("photo_frame_v1")).color = Dark(Color.white, light);
            var label = Kit.Line(rt, "Name", city, FontKind.SerifItalic, textSize, Dark(Theme.PostcardInk, light), 6, width * 0.9392f - 0.5f, width - 12, width * 0.2049f);
            label.fontSizeMin = Mathf.Min(8, textSize);   // "Rio-de-Janeyro" on a small card
            return rt;
        }

        static Color Dark(Color c, float k) { return new Color(c.r * k, c.g * k, c.b * k, c.a); }
    }
}
