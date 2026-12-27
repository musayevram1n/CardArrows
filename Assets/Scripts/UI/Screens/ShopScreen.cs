using UnityEngine;

namespace CardArrows.UI
{
    /// <summary>15: the shop. Its offers come with task section 6.</summary>
    public sealed class ShopScreen : IScreen
    {
        readonly App _app;
        public ShopScreen(App app) { _app = app; }

        public void Build(RectTransform root)
        {
            CityBackdrop.Dark(_app.Stage, _app.Progress.CurrentCity);
            MenuPage.Create(_app, root, Localization.T("tab.shop"), Tab.Shop);
        }
    }
}
