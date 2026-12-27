using System;
using System.Collections.Generic;
using CardArrows.Core;
using CardArrows.Generation;
using CardArrows.Meta;
using TMPro;
using UnityEngine;

namespace CardArrows.UI
{
    /// <summary>
    /// 03: the play screen. This file builds it and handles the moves; GameScreen.Helpers has Hint, Joker and Undo, GameScreen.End
    /// what happens after a level, GameScreen.Start what is shown before it. The game itself survives a rebuild (new language, new screen size).
    /// </summary>
    public sealed partial class GameScreen : IScreen
    {
        readonly App _app;
        /// <summary>0 = the puzzle of a day.</summary>
        readonly int _levelNumber;
        readonly DateTime _day;
        bool IsDaily { get { return _levelNumber == 0; } }

        // the game
        Level _level;
        GameState _state;
        Streak _streak;          // null when the level has no streak rewards (left)
        bool _attemptStarted;    // the first move was made
        // The table card on screen: it changes only when the flying card lands, so it can be behind _state.Top.
        FaceCard _shownTop;
        int _topVersion, _shownTopVersion;

        // the views
        RectTransform _root, _area;
        RectTransform _flightLayer;   // flying cards: above the board and the table card, below texts and buttons
        GameLayout _layout;
        BoardView _board;
        TrayView _tray;
        TopRow _top;
        MessageLine _message;
        HandPointer _pointer;

        /// <summary>A mistake message stays this long, then the normal line (tutorial lesson) comes back.</summary>
        public const float MistakeMessageSeconds = 2f;
        const float AnswerSeconds = 3.5f;

        public GameScreen(App app, int levelNumber) { _app = app; _levelNumber = levelNumber; }

        /// <summary>The daily puzzle of this day.</summary>
        public GameScreen(App app, DateTime day) { _app = app; _day = day.Date; }

        /// <summary>The city of the level; the daily puzzle has the city the player is in.</summary>
        int City { get { return IsDaily ? _app.Progress.CurrentCity : Cities.IndexOf(_levelNumber); } }
        /// <summary>The level that decides which helpers are open.</summary>
        int HelperLevel { get { return IsDaily ? _app.Progress.CurrentLevel : _levelNumber; } }
        string Title { get { return IsDaily ? Localization.T("daily.name", _day.Day) : Localization.T("ui.level", _levelNumber); } }

        public void Build(RectTransform root)
        {
            bool fresh = _level == null;
            if (fresh) NewGame();
            _root = root;
            CityBackdrop.Game(_app.Stage, City);
            BuildViews();
            _app.Stage.FitChanged += OnFitChanged;
            _message.SetLesson(DefaultMessage());
            Refresh();
            if (fresh) Welcome(); else Resume();
        }

        void NewGame()
        {
            _level = IsDaily ? DailyPuzzle.Create(Daily.Id(_day)) : LevelLibrary.Get(_levelNumber, _app.Attempts.NextDeal(_levelNumber, Level.DealCount));
            _state = IsDaily ? _level.CreateState() : _level.CreateGame();   // a day may come before the player knows ice
            bool rewardsLeft = !IsDaily && Streak.IsActiveAt(_levelNumber) && StreakPaid < Streak.MaxFills;
            _streak = rewardsLeft ? new Streak(_level.Board.Count) : null;
        }

        /// <summary>The same game on a screen of another size.</summary>
        void OnFitChanged()
        {
            _app.Stage.FitChanged -= OnFitChanged;
            if (_root != null && ReferenceEquals(_app.Current, this)) _app.Rebuild();
        }

        // ---------- building ----------

        /// <summary>Levels 1 to 3 and 11 keep a line for their lesson on small phones.</summary>
        bool OwnMessageLine { get { return !IsDaily && (Tutorial.IsTutorial(_levelNumber) || _levelNumber == Streak.FirstLevel); } }

        void BuildViews()
        {
            _layout = GameLayout.Of(_app.Stage.Fit);
            _area = Kit.Rect(_root, "Area", 0, 0, _layout.Width, _layout.Height);
            _area.anchorMin = _area.anchorMax = _area.pivot = new Vector2(0.5f, 1);
            _area.anchoredPosition = Vector2.zero;
            _area.localScale = Vector3.one * _layout.Scale;

            var b = _state.Board;
            _board = new BoardView(_area, _state, _layout.FirstCard(b.Cols, b.Rows, OwnMessageLine), _layout.Gap, OnCardTapped);
            _tray = new TrayView(_area, _layout, _streak != null, OnStockTapped);
            _flightLayer = Kit.Fill(_area, "Flight");
            BuildHelpers();
            _top = new TopRow(_area, _layout, Title, _streak != null, OnHome, OnRestart);
            _message = new MessageLine(_app, _area, _layout.Width, _layout.MessageY(OwnMessageLine), _layout.Small && !OwnMessageLine ? _top.Second : null);
            _pointer = new HandPointer(_app, _area, CardInfoRects);
            ShowTopNow();
        }

        // ---------- moves ----------

        void OnCardTapped(int x, int y)
        {
            if (_state.Status != GameStatus.Playing) return;
            var view = _board[x, y];
            if (view == null || view.Flying) return;
            var card = _state.Board.Get(x, y);
            var oldTop = _state.Top;
            HidePointer();
            _board.ShowBlocker(null);

            switch (_state.TryTake(x, y))
            {
                case MoveResult.Taken:
                    _activeHint = null;
                    _message.SetLesson(DefaultMessage());
                    CountStreak(oldTop, card);
                    Fly(view);
                    break;
                case MoveResult.IceBroken:
                    _app.Play(Anim.Pop(view.Rect));
                    break;
                case MoveResult.Blocked:
                    ShowWrongTap(view);
                    ShowBlocked(_board[_state.LastBlockerX, _state.LastBlockerY]);
                    break;
                case MoveResult.WrongRank:
                    ShowWrongTap(view);
                    _message.Say(Localization.T(_state.ForgiveMistakes ? "msg.wrong_rank_tutorial" : "msg.wrong_rank", Theme.Ranks[card.Rank], Theme.Ranks[oldTop.Rank]), MistakeMessageSeconds);
                    break;
            }
            AfterMove();
            if (_activeHint.HasValue) ShowHint(_activeHint.Value);   // ice: the same card needs one more tap
        }

        /// <summary>The wrong card shakes, and the heart that was lost pops.</summary>
        void ShowWrongTap(BoardCard view)
        {
            _app.Play(Anim.Wiggle(view.Rect));
            if (_state.Lives < _top.Lives.Length) _app.Play(Anim.Pop(_top.Lives[_state.Lives].transform, 0.4f, 0.35f));
        }

        /// <summary>The card in the way gets a red frame as long as the message is shown.</summary>
        void ShowBlocked(BoardCard blocker)
        {
            _board.ShowBlocker(blocker);
            var board = _board;
            _message.Say(Localization.T(_state.ForgiveMistakes ? "msg.blocked_tutorial" : "msg.blocked"), MistakeMessageSeconds, () => board.ShowBlocker(null));
        }

        void Fly(BoardCard view)
        {
            view.Flying = true;
            view.ShowPlayable(false);
            int version = ++_topVersion;
            var landed = _state.Top;
            if (!Application.isPlaying) { view.Rect.gameObject.SetActive(false); SetShownTop(landed, version); return; }
            _app.Play(Anim.FlyTo(view.Rect, _flightLayer, _tray.TableCard, () =>
            {
                if (version < _shownTopVersion) return;   // a later card is already on the table
                SetShownTop(landed, version);
                _app.Play(Anim.Pop(_tray.TableCard));
            }));
        }

        void OnStockTapped()
        {
            if (_state.Status != GameStatus.Playing) return;
            HidePointer();
            _board.ShowBlocker(null);
            if (_state.DrawFromStock())
            {
                _activeHint = null;
                if (_streak != null) _streak.Draw();
                ShowTopNow();
                _message.SetLesson(DefaultMessage());
                _app.Play(Anim.Pop(_tray.TableCard));
            }
            AfterMove();
        }

        /// <summary>After every move. The first one uses up this deal: the next attempt gets the next one.</summary>
        void AfterMove()
        {
            if (!_attemptStarted && _state.HasProgress)
            {
                _attemptStarted = true;
                if (!IsDaily) _app.Attempts.Start(_levelNumber, Level.DealCount);
            }
            Refresh();
            CheckEnd();
            UpdateTutorialPointer();
        }

        // ---------- streak (GDD 2.8) ----------

        int StreakPaid { get { return Streak.Paid(_app.Progress.Save, _levelNumber); } }

        /// <summary>Adds a taken card to the streak and pays the reward when the bar is full.</summary>
        void CountStreak(FaceCard table, Card taken)
        {
            if (_streak == null) return;
            var reward = _streak.Take(table, taken);
            _bonus = Streak.PointsFor(table, taken);
            if (reward == StreakReward.None || !Streak.TryPay(_app.Progress, _app.Boosters, _levelNumber, _streak.Fills)) return;
            _message.Say(reward == StreakReward.Coins ? Localization.T("streak.coins", Streak.CoinReward) : Localization.T("streak.joker"), AnswerSeconds);
            _app.Play(Anim.Pop(_top.Reward, 0.4f, 0.4f));
        }

        int _bonus;   // half-points of the card taken just now, to show "x2" for a moment
        Coroutine _bonusTimer;

        // ---------- drawing ----------

        void Refresh()
        {
            foreach (var c in _board.Refresh(_state, !IsDaily && HintRules.Highlight(_levelNumber)))
            {
                // the card was closed until now: it turns over
                var open = c; var card = _state.Board.Get(c.X, c.Y); bool ice = _state.IsIce(c.X, c.Y);
                if (!Application.isPlaying) continue;
                open.Picture.ShowClosed(card.Arrow);
                _app.Play(Anim.Flip(open.Rect, () => open.Picture.ShowBoard(card, ice)));
            }
            _top.ShowLives(_state.Lives);
            _top.Coins.Set(_app.Progress.Coins);
            _tray.ShowStock(_state.StockCount);
            RefreshHelpers();
            if (_streak == null) return;
            if (_bonusTimer != null) _app.StopCoroutine(_bonusTimer);
            _top.ShowStreak(_streak, StreakPaid);
            if (_bonus > 0) _bonusTimer = _app.Play(_top.ShowBonus(_bonus));
            _bonus = 0;
        }

        /// <summary>Table card without a flight (start, draw, joker, undo): shown at once; cards still flying no longer change it.</summary>
        void ShowTopNow() { SetShownTop(_state.Top, ++_topVersion); }

        void SetShownTop(FaceCard c, int version)
        {
            _shownTop = c;
            _shownTopVersion = version;
            _tray.ShowTable(c, _streak != null);
        }

        // ---------- pointer (hint and tutorial, GDD 9) ----------

        /// <summary>The one-sentence lesson of levels 1 to 3 and 11; empty on other levels.</summary>
        string DefaultMessage()
        {
            string key = IsDaily ? null : Tutorial.MessageKey(_levelNumber, _state.AnyMove(), _state.StockCount);
            return key == null ? "" : Localization.T(key);
        }

        /// <summary>Level 1: the hand always points at the next good card. Level 3: at the stock when no card can be taken.</summary>
        void UpdateTutorialPointer()
        {
            if (_state.Status != GameStatus.Playing || IsDaily) return;
            if (_levelNumber == 1)
            {
                SolutionStep s;
                if (HintFinder.Find(_level, _state, out s) == HintResult.Found) PointAt(s);
            }
            else if (Tutorial.PointAtStock(_levelNumber, _state.AnyMove(), _state.StockCount)) _pointer.Show(_tray.Stock);
        }

        void PointAt(SolutionStep step) { _pointer.Show(step.IsDraw ? _tray.Stock : _board[step.X, step.Y].Rect); }

        void HidePointer() { _pointer.Hide(); }

        /// <summary>What the hand must not cover: rank, suit and arrow of every card, the table card and the message.</summary>
        public List<Rect> CardInfoRects()
        {
            var list = new List<Rect>();
            foreach (var c in _board.Cards())
            {
                if (!c.Closed) { list.Add(RectIn(_area, c.Picture.Rank)); list.Add(RectIn(_area, c.Picture.Suit)); }
                list.Add(RectIn(_area, c.Picture.Middle));
            }
            foreach (var part in new[] { _tray.TablePicture.Rank, _tray.TablePicture.Suit, _tray.TablePicture.Middle }) list.Add(RectIn(_area, part));
            if (_message.Rect.gameObject.activeSelf) list.Add(RectIn(_area, _message.Rect));
            return list;
        }

        /// <summary>Bounds of an element from the upper left corner of the area, y down.</summary>
        public static Rect RectIn(RectTransform area, RectTransform rt)
        {
            var c = new Vector3[4];
            rt.GetWorldCorners(c);
            Vector2 min = area.InverseTransformPoint(c[0]), max = min;
            for (int i = 1; i < 4; i++) { Vector2 q = area.InverseTransformPoint(c[i]); min = Vector2.Min(min, q); max = Vector2.Max(max, q); }
            var a = area.rect;
            return Rect.MinMaxRect(min.x - a.xMin, a.yMax - max.y, max.x - a.xMin, a.yMax - min.y);
        }

        // ---------- for tests and previews ----------

        public IEnumerable<BoardCard> TappableCards() { return _board.Cards(); }
        public FaceCard ShownTop { get { return _shownTop; } }
        public GameState State { get { return _state; } }
        public Level Level { get { return _level; } }
        public Streak Streak { get { return _streak; } }
        public string MessageText { get { return _message.Text; } }
        public GameLayout Layout { get { return _layout; } }
        public BoardView Board { get { return _board; } }
        public TopRow Top { get { return _top; } }
        public HandPointer Pointer { get { return _pointer; } }
        /// <summary>Everything on the screen, in the coordinates of GameLayout.</summary>
        public RectTransform Area { get { return _area; } }
    }
}
