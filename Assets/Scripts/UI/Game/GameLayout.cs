using UnityEngine;

namespace CardArrows.UI
{
    /// <summary>
    /// Where everything stands on the game screen (task 4), in points from the upper left corner of the game area. The normal layout is
    /// drawn on 390 x 844 (mockup 03), the small one for phones with a short safe area on 375 x 667 (03c).
    /// The bottom row depends only on the screen; the cards of a board are as big as they fit between the message and the tray.
    /// </summary>
    public struct GameLayout
    {
        public bool Small;
        /// <summary>Size of the area; its scale on the stage is Scale.</summary>
        public float Width, Height, Scale;
        /// <summary>Upper and lower edge of the safe area.</summary>
        public float Top, Bottom;

        public static GameLayout Of(ScreenFit fit)
        {
            float k = fit.GameScale;
            return new GameLayout
            {
                Small = fit.Small, Scale = k,
                Width = fit.Small ? ScreenFit.SmallWidth : ScreenFit.Width, Height = fit.Size.y / k,
                Top = fit.SafeTop / k, Bottom = (fit.Size.y - fit.SafeBottom) / k
            };
        }

        // ---------- title row and second row ----------

        public float TitleY { get { return Top + (Small ? 4 : 7); } }
        /// <summary>Height of the plate, side of the two buttons.</summary>
        public float TitleHeight { get { return Small ? 44 : 52; } }
        /// <summary>Lives, streak bar, reward, coins: 34 high.</summary>
        public float RowY { get { return Top + (Small ? 52 : 66); } }
        public const float RowHeight = 34;

        /// <summary>The message line, 24 high. On a small phone it stands over the second row, unless the level keeps a line of its own.</summary>
        public float MessageY(bool ownLine) { return Small ? (ownLine ? Top + 88 : RowY + 5) : Top + 101; }

        // ---------- tray ----------

        public Rect Tray { get { return Small ? new Rect(12, Bottom - 90, 351, 84) : new Rect(16, Bottom - 114, 358, 104); } }
        public const int HintSlot = 0, TableSlot = 1, JokerSlot = 2, StockSlot = 3, UndoSlot = 4;
        /// <summary>Middle of one of the five equal places.</summary>
        public float SlotX(int slot) { return Small ? 57 + 65.25f * slot : 60 + 67.5f * slot; }
        public float TrayCardWidth { get { return Small ? 48 : 60; } }
        public float TrayCardY { get { return Tray.y + (Small ? 10 : 13); } }
        public float HelperSide { get { return Small ? 46 : 54; } }
        public float HelperY { get { return Tray.y + (Small ? 14 : 18); } }
        /// <summary>A locked helper has no badge under it and stands in the middle of the tray.</summary>
        public float LockedY { get { return Tray.y + (Small ? 19 : 26); } }
        public float BadgeY { get { return Tray.y + (Small ? 51 : 63); } }
        public float BadgeHeight { get { return Small ? 20 : 22; } }

        // ---------- board ----------

        /// <summary>Space between two cards.</summary>
        public float Gap { get { return Small ? 3.4f : 4.33f; } }

        /// <summary>Where cards may be.</summary>
        public Rect BoardArea(bool ownLine)
        {
            float top = Top + (Small ? (ownLine ? 116 : 86) : 129), bottom = Tray.y - (Small ? 6 : 9);
            return new Rect(8, top, Width - 16, bottom - top);
        }

        /// <summary>The card in the upper left corner of a board; all cards have this size and stand on one grid.</summary>
        public Rect FirstCard(int cols, int rows, bool ownLine)
        {
            var a = BoardArea(ownLine);
            float w = Mathf.Min((a.width - (cols - 1) * Gap) / cols, (a.height - (rows - 1) * Gap) / rows / CardPicture.Aspect), h = w * CardPicture.Aspect;
            return new Rect(a.center.x - (cols * w + (cols - 1) * Gap) / 2, a.center.y - (rows * h + (rows - 1) * Gap) / 2, w, h);
        }
    }
}
