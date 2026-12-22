using CardArrows.Core;
using CardArrows.Meta;
using UnityEngine;
using UnityEngine.UI;

namespace CardArrows.UI
{
    /// <summary>The 20 levels of one city: locked, open, stars, difficulty badge.</summary>
    public sealed class LevelSelectScreen : IScreen
    {
        const int Columns = 4;
        readonly App _app;
        readonly int _city;
        Text _message;

        public LevelSelectScreen(App app, int city) { _app = app; _city = city; }

        public void Build(RectTransform root)
        {
            var back = UiFactory.TextButton(root, "Back", new Vector2(0.03f, 0.93f), new Vector2(0.25f, 0.98f),
                Localization.T("ui.back"), 38, Theme.ButtonDark, Color.white);
            back.onClick.AddListener(() => _app.ShowHome());
            var name = UiFactory.Label(root, "City", new Vector2(0.20f, 0.85f), new Vector2(0.80f, 0.92f),
                Localization.T("city." + Cities.Keys[_city]), 60, Color.white, TextAnchor.MiddleCenter);
            name.resizeTextForBestFit = true; name.resizeTextMinSize = 30; name.resizeTextMaxSize = 60;
            // Only cities the player has reached can be opened (GDD 5.4).
            if (_city > 0) CityButton(root, "PrevCity", 0.04f, 90f, _city - 1);
            if (_city < Cities.IndexOf(_app.Progress.HighestUnlocked)) CityButton(root, "NextCity", 0.82f, -90f, _city + 1);
            UiFactory.Label(root, "Stars", new Vector2(0.75f, 0.92f), new Vector2(0.97f, 0.99f),
                CityStars() + " / " + Economy.LevelsPerCity * 3, 36, Theme.StarOn, TextAnchor.MiddleRight);

            _message = UiFactory.Label(root, "Message", new Vector2(0.05f, 0.015f), new Vector2(0.95f, 0.075f), "", 44,
                Color.white, TextAnchor.MiddleCenter);
            var grid = UiFactory.Rect(root, "Grid", new Vector2(0.05f, 0.08f), new Vector2(0.95f, 0.84f));
            int rows = Economy.LevelsPerCity / Columns;
            int first = Cities.FirstLevel(_city);
            for (int i = 0; i < Economy.LevelsPerCity; i++)
            {
                int level = first + i;
                int cx = i % Columns, cy = i / Columns;
                var cell = UiFactory.Rect(grid, "Level " + level,
                    new Vector2((float)cx / Columns, 1f - (float)(cy + 1) / rows), new Vector2((float)(cx + 1) / Columns, 1f - (float)cy / rows));
                BuildNode(cell, level);
            }
        }

        void CityButton(RectTransform root, string name, float x, float angle, int city)
        {
            var b = UiFactory.TextButton(root, name, new Vector2(x, 0.855f), new Vector2(x + 0.14f, 0.915f), "", 40, Theme.ButtonBlue, Color.white);
            var icon = UiFactory.IconImage(b.transform, "Arrow", new Vector2(0.2f, 0.15f), new Vector2(0.8f, 0.85f), Icon.Arrow, Color.white);
            icon.rectTransform.localEulerAngles = new Vector3(0, 0, angle);
            b.onClick.AddListener(() => _app.Show(new LevelSelectScreen(_app, city)));
        }

        void BuildNode(RectTransform cell, int level)
        {
            var progress = _app.Progress;
            bool unlocked = progress.IsUnlocked(level);
            var tag = LevelTags.Of(level);
            bool current = level == progress.HighestUnlocked;

            var circle = UiFactory.IconImage(cell, "Circle", new Vector2(0.12f, 0.28f), new Vector2(0.88f, 0.98f), Icon.Circle,
                !unlocked ? Theme.Locked : Theme.CardWhite);
            circle.raycastTarget = true;
            if (current)
            {
                var ring = circle.gameObject.AddComponent<Outline>();
                ring.effectColor = Theme.Glow;
                ring.effectDistance = new Vector2(6, 6);
            }

            if (unlocked)
            {
                var btn = circle.gameObject.AddComponent<Button>();
                btn.targetGraphic = circle;
                btn.onClick.AddListener(() => _app.ShowGame(level));
                UiFactory.Label(circle.transform, "Number", Vector2.zero, Vector2.one, level.ToString(), 60,
                    Theme.Ink, TextAnchor.MiddleCenter);
            }
            else
            {
                var holder = UiFactory.Rect(circle.transform, "LockHolder", new Vector2(0.3f, 0.3f), new Vector2(0.7f, 0.7f));
                var padlock = UiFactory.IconImage(holder, "Lock", Vector2.zero, Vector2.one, Icon.Lock, new Color(1, 1, 1, 0.8f));
                var btn = circle.gameObject.AddComponent<Button>();
                btn.targetGraphic = circle;
                btn.onClick.AddListener(() =>
                {
                    _message.text = Localization.T("levels.locked", progress.HighestUnlocked);
                    _app.StartCoroutine(Anim.Shake(padlock.rectTransform));
                });
            }

            if (tag != LevelTag.Normal) TagBadge.Create(cell, tag, new Vector2(0.08f, 0.83f), new Vector2(0.92f, 1f), 32);

            int stars = progress.GetStars(level);
            for (int s = 0; s < 3; s++)
                UiFactory.IconImage(cell, "Star" + s, new Vector2(0.17f + s * 0.23f, 0.04f), new Vector2(0.37f + s * 0.23f, 0.26f),
                    Icon.Star, s < stars ? Theme.StarOn : new Color(1, 1, 1, unlocked ? 0.25f : 0f));
        }

        int CityStars()
        {
            int sum = 0;
            for (int l = Cities.FirstLevel(_city); l <= Cities.LastLevel(_city); l++) sum += _app.Progress.GetStars(l);
            return sum;
        }
    }
}
