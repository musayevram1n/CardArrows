using CardArrows.Meta;
using TMPro;
using UnityEngine;

namespace CardArrows.UI
{
    /// <summary>15: No Ads, the Starter pack (from level 15 on, once) and three packs of coins. The prices come from the store.</summary>
    public sealed class ShopScreen : IScreen
    {
        const float ViewTop = 188f, ViewBottom = 740f, Width = 358f;

        readonly App _app;
        public ShopScreen(App app) { _app = app; }

        public void Build(RectTransform root)
        {
            CityBackdrop.Dark(_app.Stage, _app.Progress.CurrentCity);
            MenuPage.Create(_app, root, Localization.T("tab.shop"), Tab.Shop);
            bool starter = _app.Purchases.HasStarterOffer(_app.Progress);
            float coins = starter ? 454 : 334;
            var list = ScrollList.Create(_app.Stage, root, ViewTop, ViewBottom, coins + 34 + 2 * 76 + 66 + 8 - ViewTop);

            NoAds(Parts.InfoBox(list, "NoAds", 16, 194 - ViewTop, Width, 124));
            if (starter) Starter(Parts.InfoBox(list, "Starter", 16, 330 - ViewTop, Width, 112));
            Kit.Line(list, "CoinsTitle", Localization.T("shop.coins_title"), FontKind.Serif, 18, Theme.GoldLight, 16, coins - ViewTop, Width, 26);
            string[] pictures = { "shop_coins_s", "shop_coins_m", "shop_coins_l" }, tags = { null, "shop.popular", "shop.best" };
            for (int i = 0; i < Products.CoinPacks.Length; i++)
                Coins(Parts.InfoBox(list, "Pack " + Products.CoinPacks[i], 16, coins + 34 + i * 76 - ViewTop, Width, 66), Products.CoinPacks[i], pictures[i], tags[i]);
        }

        void NoAds(RectTransform box)
        {
            Parts.Goods(box, "shop_noads", 22, 26, 72);
            Kit.Line(box, "Title", Localization.T("shop.no_ads"), FontKind.SansBold, 17, Theme.Cream, 106, 18, 130, 22, TextAlignmentOptions.Left);
            var info = Kit.Block(box, "Info", Localization.T("shop.no_ads_info"), FontKind.Sans, 12, 16, Theme.Sand, 106, 41, 124, TextAlignmentOptions.Left, false);
            float over = 41 + Kit.HeightOf(info) - 111;   // long languages: title and text move up a little
            if (over > 0)
            {
                box.Find("Title").GetComponent<RectTransform>().anchoredPosition += new Vector2(0, Mathf.Min(over, 8));
                info.rectTransform.anchoredPosition += new Vector2(0, Mathf.Min(over, 8));
            }
            if (!_app.Purchases.RemoveAds) { Price(box, Products.NoAds, 41); return; }
            var owned = Kit.Rect(box, "Owned", 236, 41, 104, 42);
            var text = Kit.Line(owned, "Label", Localization.T("shop.owned"), FontKind.SansBold, 15, Theme.GoldLight, 24, 0, 80, 42);
            float w = Mathf.Min(80, text.GetPreferredValues(text.text, 9999, 0).x + 1), left = (104 - w - 24) / 2;
            Kit.Icon(owned, "Icon", UiIcon.Check, left, 12, 18, 18);
            Kit.Place(text.rectTransform, left + 24, 0, w, 42);
        }

        void Starter(RectTransform box)
        {
            Parts.Goods(box, "shop_chest", 22, 20, 72);
            Kit.Line(box, "Title", Localization.T("shop.starter"), FontKind.SansBold, 14, Theme.Cream, 106, 19, 130, 20, TextAlignmentOptions.Left);
            string[] lines =
            {
                Localization.T("shop.no_ads"),
                Localization.T("shop.coins", Numbers.Format(Products.StarterCoins, Localization.Current)),
                Localization.T("shop.helpers", Products.StarterHints, Products.StarterJokers)
            };
            for (int i = 0; i < lines.Length; i++)
                Kit.Line(box, "Line", lines[i], FontKind.Sans, 12, Theme.Sand, 106, 40 + i * 16, 128, 16, TextAlignmentOptions.Left);
            Price(box, Products.Starter, 22);
            Parts.Tag(box, "Once", Localization.T("shop.once"), Theme.Red, 11, 18, 9, 288, 70, 104);
        }

        void Coins(RectTransform box, string product, string picture, string tag)
        {
            Parts.Goods(box, picture, 24, 10, 46);
            Kit.Line(box, "Amount", Numbers.Format(Products.CoinsIn(product), Localization.Current), FontKind.SansBold, 19, Theme.Cream, 84, 0, 64, 64, TextAlignmentOptions.Left);
            if (tag != null)
            {
                // a long word moves to the left, so that it does not touch the button
                var t = Parts.Tag(box, "Tag", Localization.T(tag), Theme.Green, 11, 18, 9, 190, 24, 88);
                t.anchoredPosition -= new Vector2(Mathf.Max(0, 190 + t.sizeDelta.x / 2 - 229), 0);
            }
            Price(box, product, 12);
        }

        void Price(RectTransform box, string product, float y)
        {
            Parts.TextButton(box, "Buy", Parts.Look.Gold, _app.Store.Price(product), 16, 236, y, 104, 42, () => _app.Buy(product, _app.ShowShop));
        }
    }
}
