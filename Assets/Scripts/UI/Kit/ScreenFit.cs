using UnityEngine;

namespace CardArrows.UI
{
    /// <summary>
    /// How the 390 x 844 pt layout of docs/mockups fits the real screen. One canvas unit = one point of the mockups.
    /// Phones: sizes stay, only the free space between the top and the bottom group changes. When the safe area is shorter than
    /// 700 units (iPhone SE), everything becomes a little smaller; the game screen has its own small layout there.
    /// Tablets: the 390 wide column is scaled by the screen height and stays in the middle.
    /// </summary>
    public struct ScreenFit
    {
        public const float Width = 390f, Height = 844f;
        /// <summary>Safe area of the mockups: 47 pt at the top, 34 pt at the bottom.</summary>
        public const float RefTop = 47f, RefBottom = 34f;
        public const float MinSafeHeight = 700f;
        /// <summary>Smallest bottom inset of the menus: on phones without a home indicator the tab bar still ends above the edge.</summary>
        public const float MinBottom = 20f;
        /// <summary>The small game layout is drawn on 375 x 667 pt (mockup 03c).</summary>
        public const float SmallWidth = 375f;
        const float TabletAspect = 0.6f;

        /// <summary>Pixels per unit.</summary>
        public float Scale;
        /// <summary>The whole screen in units.</summary>
        public Vector2 Size;
        /// <summary>Parts of the screen outside the safe area, in units.</summary>
        public float SafeTop, SafeBottom;
        /// <summary>The game screen uses the layout of the small phone.</summary>
        public bool Small;
        /// <summary>Extra scale of the small game layout, so that it is exactly 375 units wide.</summary>
        public float GameScale;

        /// <param name="safe">Safe area as shares of the screen (0..1), y from the bottom.</param>
        public static ScreenFit Of(Vector2 pixels, Rect safe)
        {
            var f = new ScreenFit { GameScale = 1f };
            float safeHeight = pixels.y * safe.height;
            if (pixels.x / pixels.y > TabletAspect) f.Scale = pixels.y / Height;
            else
            {
                f.Scale = Mathf.Min(pixels.x / Width, safeHeight / MinSafeHeight);
                f.Small = safeHeight / (pixels.x / Width) < MinSafeHeight;
                if (f.Small) f.GameScale = pixels.x / SmallWidth / f.Scale;
            }
            f.Size = pixels / f.Scale;
            f.SafeTop = (1f - safe.yMax) * f.Size.y;
            f.SafeBottom = safe.yMin * f.Size.y;
            return f;
        }

        /// <summary>How far the top group moves down compared to the mockup, and the bottom group.</summary>
        public float TopShift { get { return SafeTop - RefTop; } }
        public float BottomShift { get { return Size.y - Mathf.Max(SafeBottom, MinBottom) - (Height - RefBottom); } }
        /// <summary>
        /// Bottom group of a screen without a tab bar: under its button the mockups have 80 free points. A short phone uses them
        /// up first, before the groups move into each other.
        /// </summary>
        public float FreeBottomShift { get { return BottomShift + Mathf.Clamp(TopShift - BottomShift, 0f, FreeUnderButton); } }
        const float FreeUnderButton = 76f;
    }
}
