using System;
using UnityEngine;

namespace CardArrows.UI
{
    /// <summary>What all menu screens share: coin counter and settings at the top, the title plate, and the tab bar at the bottom.</summary>
    public sealed class MenuPage
    {
        /// <summary>Areas of 390 x 844 whose children use the coordinates of the mockups.</summary>
        public RectTransform Top { get; private set; }
        public RectTransform Middle { get; private set; }
        public RectTransform Bottom { get; private set; }
        public CoinPill Coins { get; private set; }

        /// <param name="tab">Null = no tab bar.</param>
        public static MenuPage Create(App app, RectTransform root, string title, Tab? tab)
        {
            var p = Frames(app, root);
            p.Coins = CoinPill.Menu(p.Top, 16, 58, app.ShowShop);
            p.Coins.Set(app.Progress.Coins);
            Parts.Settings(app, p.Top);
            Parts.TitlePlate(p.Top, title);
            if (tab.HasValue) TabBar.Create(app.Stage, p.Bottom, tab.Value, app.OpenTab);
            return p;
        }

        /// <summary>Only the three areas.</summary>
        /// <param name="free">The screen has no tab bar: on short phones the bottom group may use the space below its button.</param>
        public static MenuPage Frames(App app, RectTransform root, bool free = false)
        {
            return new MenuPage
            {
                Middle = Frame.Create(app.Stage, root, free ? Frame.Side.FreeMiddle : Frame.Side.Middle),
                Top = Frame.Create(app.Stage, root, Frame.Side.Top),
                Bottom = Frame.Create(app.Stage, root, free ? Frame.Side.FreeBottom : Frame.Side.Bottom)
            };
        }

        /// <summary>62 x 62 button with a word under it, at the side of Home and Map.</summary>
        public static void SideButton(Transform frame, string name, UiIcon icon, string text, float x, float y, bool badge, Action onClick)
        {
            var b = Parts.IconButton(frame, name, icon, x, y, 62, 32, onClick);
            if (badge)
            {
                var red = Kit.Pic(b.transform, "Badge", Art.Ui("badge_v1"), 44, -8, 26, 26);
                Kit.Line(red.transform, "Label", "!", FontKind.SansBold, 14, Color.white, 0, 0, 26, 25);
            }
            Kit.Line(frame, name + "Label", text, FontKind.SansBold, 13, Theme.GoldLight, x - 14, y + 66, 90, 16).Soft(FontKind.SansBold);
        }

        /// <summary>The Daily button; hidden until the daily puzzle is unlocked.</summary>
        public static void DailyButton(App app, Transform frame)
        {
            if (!app.Daily.IsUnlocked) return;
            SideButton(frame, "Daily", UiIcon.Calendar, Localization.T("home.daily"), 16, 296, !app.Daily.IsSolved(app.Today), app.ShowDaily);
        }
    }
}
