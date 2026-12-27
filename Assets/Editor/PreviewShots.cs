#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using CardArrows.Core;
using CardArrows.Generation;
using CardArrows.Meta;
using CardArrows.Services;
using CardArrows.UI;

namespace CardArrows.EditorTools
{
    using Shot = ScreenPreview.Shot;

    /// <summary>What ScreenPreview can draw: the screens of docs/mockups under the same numbers, with the same state of the game.</summary>
    public static class PreviewShots
    {
        /// <summary>34 stars in the first 14 levels, 52 in the first city, 32 in the first 13 levels of the second, as in the mockups.</summary>
        public static int StarsOf(int level)
        {
            if (level > Economy.LevelsPerCity) return level <= 24 || level == 32 || level == 33 ? 3 : 2;
            return level <= 4 || level == 12 || level >= 14 ? 3 : 2;
        }

        public static readonly Dictionary<string, Shot> All = Make();

        static void None() { }

        /// <summary>Solved days of December 2026, each on its own day.</summary>
        static void SolveDays(App app, params int[] days)
        {
            foreach (int d in days) app.Daily.RecordSolved(new DateTime(2026, 12, d), new DateTime(2026, 12, d));
            app.Progress.TrySpend(app.Progress.Coins - 1268);
        }

        // ---------- the game screen ----------

        /// <summary>A level without its welcome popups; "then" changes the running game, "over" opens a popup.</summary>
        static Shot Game(int level, int deal, int coins, Action<App, GameScreen> then, Action<App> over = null)
        {
            return new Shot
            {
                Level = level, Coins = coins,
                Before = app =>
                {
                    app.Boosters.GrantUnlocks(level);
                    app.Progress.IsFirstTime("closed");
                    app.Progress.IsFirstTime("ice");
                    for (int i = 0; i < deal; i++) app.Attempts.Start(level, Level.DealCount);
                    int[] have = level == 34 ? new[] { 1, 3, 0 } : level == 241 || level == 300 ? new[] { 2, 1, 0 } : level == 15 ? new[] { 3, 2, 0 } : null;
                    if (have != null) foreach (var t in Boosters.All) app.Boosters.Add(t, have[(int)t] - app.Boosters.Count(t));   // no Undo left: its price is shown
                },
                Show = app =>
                {
                    app.ShowGame(level);
                    Stage.Clear(app.Stage.Popups);   // the difficulty banner
                    if (then != null) then(app, (GameScreen)app.Current);
                    if (over != null) over(app);
                }
            };
        }

        static Shot Small(Shot s) { s.Device = "se"; return s; }

        /// <summary>Over Home, with example addresses for the two links of Settings.</summary>
        static Shot Over(Action<App> open)
        {
            return new Shot { Show = app => { WebLinks.Current = new WebLinks { privacyPolicy = "https://example.com", termsOfUse = "https://example.com" }; app.ShowHome(); open(app); } };
        }

        /// <summary>Row and column as two digits, like "24" = row 2, column 4.</summary>
        static ulong Cells(int cols, params int[] rowColumn)
        {
            ulong mask = 0;
            foreach (int rc in rowColumn) mask |= 1UL << (rc / 10 * cols + rc % 10);
            return mask;
        }

        static void Press(App app, string name) { Button(app.Stage.Popups, name).onClick.Invoke(); }
        static void Press(GameScreen g, string name) { Button(g.Area, name).onClick.Invoke(); }

        static UnityEngine.UI.Button Button(UnityEngine.Transform root, string name)
        {
            int slash = name.IndexOf('/');
            string first = slash < 0 ? name : name.Substring(0, slash);
            foreach (var t in root.GetComponentsInChildren<UnityEngine.Transform>(true))
                if (t != root && t.name == first) return (slash < 0 ? t : t.Find(name.Substring(slash + 1))).GetComponent<UnityEngine.UI.Button>();
            throw new ArgumentException("no button " + name);
        }

        static BoardCard Blocked(GameScreen g)
        {
            foreach (var c in g.TappableCards()) if (!g.State.IsClear(c.X, c.Y)) return c;
            return null;
        }

        /// <summary>One life lost, as in mockup 03.</summary>
        static void Example(App app, GameScreen g) { var c = Blocked(g); g.State.TryTake(c.X, c.Y); app.Rebuild(); }

        /// <summary>Takes these cards, each given as two digits: row and column.</summary>
        static void Take(GameScreen g, params int[] rowColumn)
        {
            foreach (int rc in rowColumn)
                foreach (var c in new List<BoardCard>(g.TappableCards()))
                    if (c.Y == rc / 10 && c.X == rc % 10) { Tap(c); break; }
        }

        /// <summary>Taps a card whose way is blocked by this one.</summary>
        static void TapCardBlockedBy(GameScreen g, int x, int y)
        {
            foreach (var c in g.TappableCards())
            {
                int bx, by;
                if (!g.State.Board.FindBlocker(c.X, c.Y, g.State.Board.Get(c.X, c.Y).Arrow, out bx, out by) || bx != x || by != y) continue;
                Tap(c);
                return;
            }
        }

        static void Tap(BoardCard c) { c.Rect.GetComponent<UnityEngine.UI.Button>().onClick.Invoke(); }

        /// <summary>"Show my mistake" with the cards of mockup 10.</summary>
        static void MockMistake(App app, GameScreen g)
        {
            Take(g, 4, 54, 34, 14, 3);
            Press(g, "Stock");
            var m = new Mistake { Position = g.State.Clone(), MovesBack = 12, Wrong = SolutionStep.Take(2, 1), Right = SolutionStep.Take(1, 3) };
            MistakeReplay.Show(app, Localization.T("ui.level", 15), m, g.State.Board, None, None);
        }

        /// <summary>Plays careless moves until the level is lost and opens "Show my mistake".</summary>
        static void ShowMistake(App app, GameScreen g)
        {
            var rng = new Prng(7);
            while (g.State.Status == GameStatus.Playing)
            {
                BoardCard take = null;
                foreach (var c in g.TappableCards()) if (g.State.CanTake(c.X, c.Y)) { take = c; break; }
                if (take == null || g.State.StockCount > 0 && rng.Next(0, 2) == 0) Press(g, "Stock"); else Tap(take);
            }
            Press(app, "Mistake");
        }

        static Dictionary<string, Shot> Make()
        {
            var all = new Dictionary<string, Shot>
            {
                { "01", new Shot { Level = 1, Coins = 0, Show = app => app.Show(new LoadingScreen(app, null)) } },
                { "01_istanbul", new Shot { Level = 22, Show = app => app.Show(new LoadingScreen(app, null)) } },
                { "02a", new Shot { Show = app => app.ShowHome() } },
                { "02a_istanbul", new Shot { Level = 34, Coins = 2340, Show = app => app.ShowHome() } },
                { "02b", new Shot { Show = app => app.ShowMap() } },
                { "02b_istanbul", new Shot { Level = 34, Coins = 2340, Show = app => app.ShowMap() } },
                { "03", Game(15, 3, 1268, (app, g) => { Example(app, g); Take(g, 4, 54); }) },
                { "03_istanbul", Game(34, 0, 2340, (app, g) => Take(g, 50, 3)) },
                { "03a", Game(1, 0, 200, null) },
                { "03b", Game(241, 0, 8640, (app, g) =>
                    {
                        g.State.SetSpecials(Cells(6, 24, 34, 43, 53), Cells(6, 1, 45, 61));
                        app.Rebuild();
                        Take(g, 64, 54);
                        TapCardBlockedBy(g, 2, 4);
                    }) },
                { "03c", Small(Game(300, 0, 12480, (app, g) => { g.State.SetSpecials(Cells(6, 24, 31, 32, 61), Cells(6, 0, 15, 50)); app.Rebuild(); })) },
                { "04", Game(15, 3, 1268, (app, g) => Press(g, "Home")) },
                { "05", Game(15, 3, 1268, null, app => WinPopup.Show(app, new WinPopup.Data { Stars = 2, StockLeft = 1, ThreeStars = 2, Coins = 40, Tag = LevelTag.Hard, CanDouble = true }, false, None, None)) },
                { "06", Game(15, 3, 1268, null, app => LosePopup.Show(app, new LosePopup.Data { Title = Localization.T("lose.almost"), CardsLeft = 3, Gift = 3, ByAd = true, Price = 120, MistakeLink = true,
                    Cards = new List<Card> { new Card(12, 3, Direction.Left), new Card(2, 3, Direction.Down), new Card(13, 3, Direction.Left) } }, new LosePopup.Actions(), false)) },
                { "06_lives", Game(15, 3, 1268, null, app => LosePopup.Show(app, new LosePopup.Data { Title = Localization.T("lose.lives"), CardsLeft = 12, Lives = true, Gift = 3, Price = 240 }, new LosePopup.Actions(), false)) },
                { "06_end", Game(15, 3, 1268, null, app => LosePopup.Show(app, new LosePopup.Data { Title = Localization.T("lose.moves"), CardsLeft = 9, MistakeLink = true }, new LosePopup.Actions(), false)) },
                { "07", Game(15, 3, 1268, null, app => QuestionPopup.Confirm(app, "leave", None, None)) },
                { "07_restart", Game(15, 3, 1268, null, app => QuestionPopup.Confirm(app, "restart", None, None)) },
                { "08", Game(15, 3, 1268, null, app => HeadStartPopup.Show(app, Localization.T("ui.level", 15), 2, false, None, None)) },
                { "08_free", Game(15, 3, 1268, null, app => HeadStartPopup.Show(app, Localization.T("ui.level", 15), 2, true, None, None)) },
                { "09", Game(10, 0, 640, null, app => NewPopup.Helper(app, BoosterType.Joker, None)) },
                { "09_hint", Game(5, 0, 640, null, app => NewPopup.Helper(app, BoosterType.Hint, None)) },
                { "09_undo", Game(15, 0, 640, null, app => NewPopup.Helper(app, BoosterType.Undo, None)) },
                { "09_closed", Game(41, 0, 640, null, app => NewPopup.Kind(app, false, None)) },
                { "09_ice", Game(101, 0, 640, null, app => NewPopup.Kind(app, true, None)) },
                { "10", Game(15, 3, 1268, MockMistake) },
                { "10_played", Game(15, 3, 1268, ShowMistake) },
                { "11", Game(25, 0, 1268, null, app => DifficultyBanner.Show(app, 25, LevelTag.Extreme, null)) },
                { "11_hard", Game(15, 3, 1268, null, app => DifficultyBanner.Show(app, 15, LevelTag.Hard, null)) },
                { "16", Over(app => { app.Settings.Vibration = false; app.ShowSettings(); }) },
                { "16a", Over(app => { app.ShowSettings(); Press(app, "Language/Open"); }) },
                { "16b", Over(app => { app.Consent = new MockConsentService { PrivacyOptionsRequired = true }; app.Settings.Vibration = false; app.ShowSettings(); }) },
                { "16c", Over(app => { app.Store.Buy(Products.NoAds, ok => { }); app.ShowSettings(); Press(app, "Restore"); }) },
                { "16d", Over(app => { app.ShowSettings(); Press(app, "Restore"); }) },
                { "16e", Over(app => { app.Store = new MockIapService(new MemorySaveService()) { Offline = true }; app.ShowSettings(); Press(app, "Restore"); }) },
                { "12", Over(app => TrackingPopup.Show(app, None)) },
                { "13", new Shot { Before = app => { app.Daily.RecordSolved(new DateTime(2026, 11, 28), new DateTime(2026, 11, 28)); SolveDays(app, 1, 2, 3, 5, 6, 8, 9, 10, 11, 14, 15, 16, 17, 18, 20, 21, 23, 24, 25); }, Show = app => app.ShowDaily() } },
                { "13_solved", new Shot { Before = app => SolveDays(app, 24, 25, 26), Show = app => app.ShowDaily() } },
                { "13_old", new Shot { Before = app => SolveDays(app, 25), Show = app => { app.ShowDaily(); Button(app.Stage.Screens, "Day 22/Choose").onClick.Invoke(); } } },
                { "13_six", new Shot { Before = app => { app.Clock = () => new DateTime(2026, 8, 31); foreach (int d in new[] { 1, 2, 25, 28, 29, 30 }) app.Daily.RecordSolved(new DateTime(2026, 8, d), new DateTime(2026, 8, d)); }, Show = app => app.ShowDaily() } },
                { "15", new Shot { Level = 16, Show = app => app.ShowShop() } },
                { "15a", new Shot { Level = 16, Show = app => { app.ShowHome(); StarterPopup.Show(app, None); } } },
                { "15b", new Shot { Level = 16, Before = app => app.Purchases.RemoveAds = true, Show = app => app.ShowShop() } },
                { "15_early", new Shot { Level = 5, Coins = 240, Show = app => app.ShowShop() } },
                { "14", new Shot { Level = 22, Coins = 2340, Show = app => app.ShowAlbum() } },
                { "14_end", new Shot { Level = 300, Coins = 2340, Before = app => app.Progress.RecordWin(300, 2), Show = app =>
                {
                    app.ShowAlbum();
                    app.Stage.Screens.GetComponentInChildren<UnityEngine.UI.ScrollRect>().verticalNormalizedPosition = 0;
                } } },
                { "17", new Shot { Level = 21, Show = app => app.ShowCityCompleted(0) } },
            };
            // every city on the screens that show one: city_home_3 is Home in the third city
            for (int i = 0; i < Cities.Count; i++)
            {
                int city = i, level = Cities.FirstLevel(i);
                all["city_loading_" + (i + 1)] = new Shot { Level = level, Show = app => app.Show(new LoadingScreen(app, null)) };
                all["city_game_" + (i + 1)] = Game(level, 0, 1268, null);
                all["city_pause_" + (i + 1)] = Game(level, 0, 1268, (app, g) => Press(g, "Home"));
                all["city_home_" + (i + 1)] = new Shot { Level = level, Show = app => app.ShowHome() };
                all["city_map_" + (i + 1)] = new Shot { Level = level, Show = app => app.ShowMap() };
                all["city_album_" + (i + 1)] = new Shot { Level = level, Show = app => app.ShowAlbum() };
                all["city_done_" + (i + 1)] = new Shot { Level = level + Economy.LevelsPerCity, Show = app => app.ShowCityCompleted(city) };
            }
            return all;
        }
    }
}
#endif
