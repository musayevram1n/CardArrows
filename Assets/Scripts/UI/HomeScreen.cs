using CardArrows.Meta;
using UnityEngine;

namespace CardArrows.UI
{
    /// <summary>Main screen: title, coins, Play (continue), Levels, Settings.</summary>
    public sealed class HomeScreen : IScreen
    {
        readonly App _app;
        public HomeScreen(App app) { _app = app; }

        public void Build(RectTransform root)
        {
            int next = Mathf.Min(_app.Progress.HighestUnlocked, Cities.TotalLevels);
            int city = Cities.IndexOf(next);

            UiFactory.IconImage(root, "CoinIcon", new Vector2(0.62f, 0.935f), new Vector2(0.68f, 0.975f), Icon.Coin, Theme.StarOn);
            UiFactory.Label(root, "Coins", new Vector2(0.69f, 0.93f), new Vector2(0.97f, 0.98f),
                _app.Progress.Coins.ToString(), 44, Color.white, TextAnchor.MiddleLeft);

            // Title with a card + arrow emblem
            var card = UiFactory.RoundBox(root, "Emblem", new Vector2(0.38f, 0.66f), new Vector2(0.62f, 0.82f), Theme.CardWhite);
            UiFactory.IconImage(card.transform, "Arrow", new Vector2(0.15f, 0.12f), new Vector2(0.85f, 0.88f), Icon.Arrow, Theme.RedInk);
            UiFactory.Label(root, "Title", new Vector2(0.05f, 0.54f), new Vector2(0.95f, 0.64f),
                Localization.T("app.title"), 110, Color.white, TextAnchor.MiddleCenter);
            UiFactory.Label(root, "City", new Vector2(0.05f, 0.48f), new Vector2(0.95f, 0.54f),
                Localization.T("city." + Cities.Keys[city]), 52, new Color(1f, 0.9f, 0.6f), TextAnchor.MiddleCenter);

            var play = UiFactory.TextButton(root, "Play", new Vector2(0.18f, 0.33f), new Vector2(0.82f, 0.43f),
                Localization.T("home.play", next), 60, Theme.ButtonGreen, Color.white);
            play.onClick.AddListener(() => _app.ShowGame(next));

            var levels = UiFactory.TextButton(root, "Levels", new Vector2(0.18f, 0.20f), new Vector2(0.82f, 0.29f),
                Localization.T("home.levels"), 50, Theme.ButtonBlue, Color.white);
            levels.onClick.AddListener(() => _app.Show(new LevelSelectScreen(_app, city)));

            var settings = UiFactory.TextButton(root, "Settings", new Vector2(0.18f, 0.08f), new Vector2(0.82f, 0.17f),
                Localization.T("home.settings"), 50, Theme.ButtonDark, Color.white);
            settings.onClick.AddListener(() => _app.ShowSettings());
        }
    }
}
