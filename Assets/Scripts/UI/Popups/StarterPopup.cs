using System;
using CardArrows.Meta;
using UnityEngine;

namespace CardArrows.UI
{
    /// <summary>15a: the Starter pack, shown once after level 15. Later it waits in the Shop. No countdown.</summary>
    public static class StarterPopup
    {
        public const string Name = "StarterPack";

        /// <summary>Opens it if its time has come; onClose runs when it was closed or bought, or at once when there is nothing to show.</summary>
        public static void ShowOnce(App app, Action onClose)
        {
            if (app.Purchases.TakeStarterPopup(app.Progress)) Show(app, onClose); else onClose();
        }

        public static Popup Show(App app, Action onClose)
        {
            var p = Popup.Open(app.Stage, Name, Localization.T("shop.starter"), 42);
            Parts.Goods(p.Content.Box("Chest", 104, 104), "shop_chest", 0, 0, 104);
            var row = p.Content.Box("Gifts", Popup.ContentWidth, 108, 12);
            Gift(row, 0, null, Localization.T("shop.no_ads"), "starter.forever");
            Gift(row, 1, UiIcon.Coin, Numbers.Format(Products.StarterCoins, Localization.Current), "starter.coins");
            Gift(row, 2, UiIcon.Hint, Products.StarterHints.ToString(), "starter.hints");
            Gift(row, 3, UiIcon.Joker, Products.StarterJokers.ToString(), "starter.jokers");
            p.Content.Text("Info", Localization.T("starter.info"), FontKind.Sans, 14, 19.6f, Theme.Sand, 16);
            p.AddPair(16, r => Parts.Half(r, "No", Parts.Look.Navy, Localization.T("ui.no"), 0, 0, () => { p.Close(); onClose(); }),
                r => Parts.Half(r, "Buy", Parts.Look.Gold, app.Store.Price(Products.Starter), 0, 0, () => app.Buy(Products.Starter, () => { p.Close(); onClose(); })));
            p.Fit();
            app.Play(Anim.ScaleIn(p.Frame));
            return p;
        }

        static void Gift(Transform row, int index, UiIcon? icon, string amount, string whatKey)
        {
            float x = index * (Popup.ContentWidth - 70) / 3;
            var square = Kit.Pic(row, "Square", Art.Button, x, 0, 70, 70);
            if (icon.HasValue) Kit.Icon(square.transform, "Picture", icon.Value, 14, 14, 42, 42); else Parts.Goods(square.transform, "shop_noads", 14, 14, 42);
            float w = icon.HasValue ? 76 : 92;   // "No Ads" is long in some languages, the numbers beside it are short
            Kit.Line(row, "Amount", amount, FontKind.SansBold, 13, Theme.Cream, x + 35 - w / 2, 76, w, 16);
            Kit.Line(row, "What", Localization.T(whatKey), FontKind.Sans, 12, Theme.Sand, x - 4, 92, 78, 16);
        }
    }
}
