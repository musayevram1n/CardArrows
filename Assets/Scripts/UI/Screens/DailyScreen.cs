using UnityEngine;

namespace CardArrows.UI
{
    /// <summary>13: the daily puzzle. Its calendar comes with task section 6.</summary>
    public sealed class DailyScreen : IScreen
    {
        readonly App _app;
        public DailyScreen(App app) { _app = app; }

        public void Build(RectTransform root)
        {
            CityBackdrop.Dark(_app.Stage, _app.Progress.CurrentCity);
            var page = MenuPage.Frames(_app, root);
            Parts.TitlePlate(page.Top, Localization.T("daily.title"));
            Parts.Back(page.Top, _app.ShowHome);
        }
    }
}
