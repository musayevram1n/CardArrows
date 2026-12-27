using System;
using UnityEngine;

namespace CardArrows.UI
{
    public enum Tab { Shop, Home, Album }

    /// <summary>Shop / Home / Album at the bottom of the menus. The active one is golden with a soft round light.</summary>
    public static class TabBar
    {
        const float Top = 744f, Side = 6f;

        public static void Create(Stage stage, Transform bottomFrame, Tab active, Action<Tab> onTab)
        {
            var bar = Kit.Rect(bottomFrame, "TabBar", 0, Top, ScreenFit.Width, 100);
            float width = Mathf.Max(ScreenFit.Width, stage.Fit.Size.x) + 2 * Side;   // on tablets the bar still reaches both edges
            float height = Mathf.Max(112, stage.Fit.Size.y - stage.Fit.BottomShift - Top + 12);
            Kit.Slice(bar, "Ground", Art.Ui("tabbar_bg"), 0.25f, (ScreenFit.Width - width) / 2, 0, width, height).raycastTarget = true;
            Item(bar, Tab.Shop, UiIcon.Shop, "tab.shop", 24, active, onTab);
            Item(bar, Tab.Home, UiIcon.Home, "tab.home", 138, active, onTab);
            Item(bar, Tab.Album, UiIcon.Album, "tab.album", 252, active, onTab);
        }

        static void Item(Transform bar, Tab tab, UiIcon icon, string key, float x, Tab active, Action<Tab> onTab)
        {
            const float w = 114, h = 64;
            bool on = tab == active;
            var item = Kit.Area(bar, tab.ToString(), x, 16, w, h, on ? (Action)null : () => onTab(tab)).transform;
            if (on) Parts.Glow(item, 0.42f, 7, 0, 100, h);
            var pic = Kit.Icon(item, "Icon", icon, 42, 8, 30, 30);
            if (!on) Faded.Apply(pic, 0.35f, 0.78f);
            Kit.Line(item, "Label", Localization.T(key), on ? FontKind.SansBold : FontKind.SansSemi, 12, on ? Theme.GoldLight : Theme.Grey, 4, 42, w - 8, 16);
        }
    }
}
