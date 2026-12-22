using System.Collections;
using System.Collections.Generic;
using CardArrows.Core;
using CardArrows.Generation;
using CardArrows.Meta;
using UnityEngine;
using UnityEngine.UI;

namespace CardArrows.UI
{
    /// <summary>The play screen: board, foundation, stock, boosters, win/lose panel.</summary>
    public sealed class GameScreen : IScreen
    {
        readonly App _app;
        readonly int _levelNumber;
        Level _level;
        GameState _state;
        bool _finished;

        RectTransform _root, _boardArea;
        RectTransform _flightLayer;   // flying cards: above the board and the table card, below texts and buttons
        // The table card on screen: it changes only when the flying card lands, so it can be behind _state.Top.
        FaceCard _shownTop;
        int _topVersion, _shownTopVersion;
        BoardLayout _layout;

        // Fixed-height panels (canvas units); the board takes all the space between them (GDD 10).
        public const float TopPanelHeight = 210f;
        public const float BottomPanelHeight = 485f;
        CardView[] _views;
        Text _levelText, _messageText, _topText, _coinsText;
        Image _topSuit;
        RectTransform _topCard;
        Image[] _hearts;
        Button _stockButton;
        readonly Dictionary<BoosterType, Button> _boosterButtons = new Dictionary<BoosterType, Button>();
        RectTransform _pointer;
        Coroutine _pointerAnim;
        Coroutine _messageTimer;
        // The hint shown for the current position. It stays valid (and free to show again) until a move changes the position.
        SolutionStep? _activeHint;
        /// <summary>A mistake message stays this long, then the normal line (tutorial lesson) comes back.</summary>
        public const float MistakeMessageSeconds = 2f;

        public GameScreen(App app, int levelNumber)
        {
            _app = app;
            _levelNumber = levelNumber;
        }

        public void Build(RectTransform root)
        {
            _root = root;
            _level = LevelLibrary.Get(_levelNumber);
            _state = _level.CreateState();

            BuildTopBar();
            _boardArea = UiFactory.Rect(_root, "Board", Vector2.zero, Vector2.one);
            _boardArea.offsetMin = new Vector2(20, BottomPanelHeight);
            _boardArea.offsetMax = new Vector2(-20, -TopPanelHeight);
            _layout = _boardArea.gameObject.AddComponent<BoardLayout>();
            BuildFoundationAndStock();
            _flightLayer = UiFactory.Rect(_root, "Flight", Vector2.zero, Vector2.one);
            _messageText = UiFactory.Label(_root, "Message", new Vector2(0, 0), new Vector2(1, 0),
                "", 36, Color.white, TextAnchor.MiddleCenter);
            _messageText.rectTransform.pivot = new Vector2(0.5f, 0);
            _messageText.rectTransform.offsetMin = new Vector2(30, 405);
            _messageText.rectTransform.offsetMax = new Vector2(-30, 475);
            _messageText.resizeTextForBestFit = true;
            _messageText.resizeTextMinSize = 20;
            _messageText.resizeTextMaxSize = 36;
            BuildBoosters();
            ShowTopNow();
            BuildPointer();
            BuildCardViews();

            var unlocked = _app.Boosters.GrantUnlocks(_levelNumber);
            if (unlocked.Count > 0) SetMessage(Localization.T("booster.unlocked", BoosterName(unlocked[0]), Boosters.FreeAmount(unlocked[0])));
            else SetMessage(DefaultMessage());
            Refresh();
            UpdateTutorialPointer();
        }

        /// <summary>Cards that are on the board and not flying (for the raycast check).</summary>
        public IEnumerable<CardView> TappableCards()
        {
            if (_views == null) yield break;
            foreach (var v in _views)
                if (v != null && !v.Flying && v.Rect != null && v.Rect.gameObject.activeInHierarchy) yield return v;
        }

        // ---------- building ----------

        void BuildTopBar()
        {
            var menu = UiFactory.TextButton(_root, "Menu", Vector2.zero, Vector2.zero,
                Localization.T("ui.menu"), 36, Theme.ButtonDark, Color.white);
            UiFactory.Place((RectTransform)menu.transform, new Vector2(0, 1), new Vector2(0, 1), new Vector2(20, -16), new Vector2(220, 96));
            menu.onClick.AddListener(() => LeaveWithConfirm("confirm.leave", () => _app.ShowHome()));
            _hearts = new Image[GameState.StartLives];
            for (int i = 0; i < _hearts.Length; i++)
            {
                _hearts[i] = UiFactory.IconImage(_root, "Heart" + i, Vector2.zero, Vector2.zero, Icon.Heart, Theme.HeartOn);
                UiFactory.Place(_hearts[i].rectTransform, new Vector2(0, 1), new Vector2(0, 1), new Vector2(26 + i * 76, -126), new Vector2(64, 64));
            }
            _levelText = UiFactory.Label(_root, "Level", Vector2.zero, Vector2.zero, "", 48, Color.white, TextAnchor.MiddleCenter);
            UiFactory.Place(_levelText.rectTransform, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0, -16), new Vector2(480, 96));
            _levelText.resizeTextForBestFit = true;
            _levelText.resizeTextMinSize = 24;
            _levelText.resizeTextMaxSize = 48;
            var restart = UiFactory.TextButton(_root, "Restart", Vector2.zero, Vector2.zero,
                Localization.T("ui.restart"), 36, Theme.ButtonDark, Color.white);
            UiFactory.Place((RectTransform)restart.transform, new Vector2(1, 1), new Vector2(1, 1), new Vector2(-20, -16), new Vector2(220, 96));
            restart.onClick.AddListener(() => LeaveWithConfirm("confirm.restart", () => _app.ShowGame(_levelNumber)));
            var coin = UiFactory.IconImage(_root, "CoinIcon", Vector2.zero, Vector2.zero, Icon.Coin, Theme.StarOn);
            UiFactory.Place(coin.rectTransform, new Vector2(1, 1), new Vector2(1, 1), new Vector2(-196, -128), new Vector2(60, 60));
            _coinsText = UiFactory.Label(_root, "Coins", Vector2.zero, Vector2.zero, "", 40, Color.white, TextAnchor.MiddleLeft);
            UiFactory.Place(_coinsText.rectTransform, new Vector2(1, 1), new Vector2(1, 1), new Vector2(-20, -123), new Vector2(170, 70));
        }

        void BuildBoosters()
        {
            float x = -310f;
            foreach (var t in Boosters.All)
            {
                if (!Boosters.IsUnlockedAt(t, _levelNumber)) continue;
                var type = t;
                var b = UiFactory.TextButton(_root, "Booster " + t, Vector2.zero, Vector2.zero, "", 32, Theme.ButtonDark, Color.white);
                UiFactory.Place((RectTransform)b.transform, new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(x, 295), new Vector2(290, 96));
                b.onClick.AddListener(() => OnBooster(type));
                _boosterButtons[t] = b;
                x += 310f;
            }
        }

        void BuildFoundationAndStock()
        {
            var top = UiFactory.RoundBox(_root, "Top", Vector2.zero, Vector2.zero, Theme.CardWhite);
            _topCard = top.rectTransform;
            UiFactory.Place(_topCard, new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(-170, 20), new Vector2(170, 255));
            _topText = UiFactory.Label(top.transform, "Rank", new Vector2(0, 0.5f), new Vector2(1, 0.95f), "", 90, Theme.Ink, TextAnchor.MiddleCenter);
            _topSuit = UiFactory.IconImage(top.transform, "Suit", new Vector2(0.25f, 0.08f), new Vector2(0.75f, 0.5f), Icon.Spade, Theme.Ink);

            _stockButton = UiFactory.TextButton(_root, "Stock", Vector2.zero, Vector2.zero, "", 44, Theme.ButtonBlue, Color.white);
            UiFactory.Place((RectTransform)_stockButton.transform, new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(170, 52), new Vector2(300, 190));
            _stockButton.onClick.AddListener(OnStockClicked);
        }

        void BuildPointer()
        {
            var img = UiFactory.IconImage(_root, "Pointer", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Icon.Hand, Color.white);
            img.gameObject.AddComponent<Shadow>().effectDistance = new Vector2(4, -4);
            _pointer = img.rectTransform;
            _pointer.sizeDelta = new Vector2(150, 150);
            _pointer.pivot = new Vector2(0.35f, 0.94f);   // fingertip
            _pointer.gameObject.SetActive(false);
        }

        void BuildCardViews()
        {
            for (int i = _boardArea.childCount - 1; i >= 0; i--)
            {
                var child = _boardArea.GetChild(i).gameObject;
                child.SetActive(false);   // gone from raycasts and layout now; destroyed at the end of the frame
                Object.Destroy(child);
            }
            var b = _state.Board;
            _layout.Setup(b.Cols, b.Rows);
            _views = new CardView[b.Cols * b.Rows];
            for (int y = 0; y < b.Rows; y++)
                for (int x = 0; x < b.Cols; x++)
                {
                    if (!b.Has(x, y)) continue;
                    int cx = x, cy = y;
                    _views[y * b.Cols + x] = CardView.Create(_layout.Slot(x, y), x, y, b.Get(x, y), () => OnCardClicked(cx, cy));
                }
        }

        // ---------- input ----------

        void OnCardClicked(int x, int y)
        {
            if (_state.Status != GameStatus.Playing) return;
            var view = _views[y * _state.Board.Cols + x];
            if (view == null || view.Flying) return;
            var card = _state.Board.Get(x, y);
            var oldTop = _state.Top;
            HidePointer();

            switch (_state.TryTake(x, y))
            {
                case MoveResult.Taken:
                    _activeHint = null;
                    SetMessage(DefaultMessage());
                    int version = ++_topVersion;
                    var landed = _state.Top;
                    _app.StartCoroutine(Anim.FlyTo(view, _flightLayer, _topCard, () =>
                    {
                        if (version < _shownTopVersion) return;   // a later card is already on the table
                        SetShownTop(landed, version);
                        _app.StartCoroutine(Anim.Pop(_topCard));
                    }));
                    break;
                case MoveResult.Blocked:
                    SetTemporaryMessage(Localization.T(_state.ForgiveBlocked ? "msg.blocked_tutorial" : "msg.blocked"));
                    _app.StartCoroutine(Anim.Shake(view.Rect));
                    if (_state.Lives < _hearts.Length) _app.StartCoroutine(Anim.Pop(_hearts[_state.Lives].transform, 0.4f, 0.35f));
                    var blocker = _views[_state.LastBlockerY * _state.Board.Cols + _state.LastBlockerX];
                    if (blocker != null) _app.StartCoroutine(Anim.FlashRed(blocker));
                    break;
                case MoveResult.WrongRank:
                    SetTemporaryMessage(Localization.T("msg.wrong_rank", Theme.Ranks[card.Rank], Theme.Ranks[oldTop.Rank]));
                    _app.StartCoroutine(Anim.Shake(view.Rect));
                    break;
            }
            Refresh();
            CheckEnd();
            UpdateTutorialPointer();
        }

        void OnStockClicked()
        {
            if (_state.Status != GameStatus.Playing) return;
            HidePointer();
            if (_state.DrawFromStock())
            {
                _activeHint = null;
                ShowTopNow();
                SetMessage(DefaultMessage());
                _app.StartCoroutine(Anim.Pop(_topCard));
            }
            Refresh();
            CheckEnd();
            UpdateTutorialPointer();
        }

        void OnBooster(BoosterType t)
        {
            if (_state.Status != GameStatus.Playing) return;
            var boosters = _app.Boosters;
            if (t == BoosterType.Hint && _activeHint.HasValue) { ShowHint(_activeHint.Value); return; }
            bool free = t == BoosterType.Hint && HintRules.IsFree(_app.Settings.Highlight, _state.LegalMoveCount());
            if (!free && !boosters.CanAfford(t)) { SetMessage(Localization.T("msg.no_coins", Boosters.Price(t))); return; }

            switch (t)
            {
                case BoosterType.Hint:
                    SolutionStep step;
                    if (HintFinder.Find(_level, _state, out step) == HintResult.NoWinningMove)
                    {
                        var rescue = RescueFinder.Find(_state, CanUse(BoosterType.Joker), CanUse(BoosterType.Undo));
                        SetMessage(Localization.T(HintRules.NoWinningMoveKey(rescue.Joker, rescue.Undo)));
                        return;
                    }
                    if (!free) boosters.TryConsume(t);
                    _activeHint = step;
                    ShowHint(step);
                    break;

                case BoosterType.Undo:
                    if (!_state.CanUndo) { SetMessage(Localization.T("msg.nothing_to_undo")); return; }
                    boosters.TryConsume(t);
                    int ux, uy;
                    _state.Undo(out ux, out uy);
                    _activeHint = null;
                    HidePointer();
                    for (int i = _flightLayer.childCount - 1; i >= 0; i--) Object.Destroy(_flightLayer.GetChild(i).gameObject);
                    ShowTopNow();
                    BuildCardViews();
                    SetMessage("");
                    break;

                case BoosterType.Joker:
                    if (_state.Top.IsJoker) return;
                    boosters.TryConsume(t);
                    _state.UseJoker();
                    _activeHint = null;
                    ShowTopNow();
                    _app.StartCoroutine(Anim.Pop(_topCard, 0.25f, 0.3f));
                    HidePointer();
                    SetMessage(Localization.T("msg.joker"));
                    break;
            }
            Refresh();
        }

        /// <summary>Unlocked on this level, and the player has one or can pay for one.</summary>
        bool CanUse(BoosterType t) { return Boosters.IsUnlockedAt(t, _levelNumber) && _app.Boosters.CanAfford(t); }

        void ShowHint(SolutionStep step)
        {
            if (step.IsDraw) ShowPointer((RectTransform)_stockButton.transform);
            else ShowPointer(_views[step.Y * _state.Board.Cols + step.X].Rect);
            SetMessage("");
        }

        // ---------- leaving ----------

        /// <summary>
        /// Menu / Restart during a level: ask first if leaving would throw away progress (GDD 10);
        /// before the first move or after the level ended, go at once.
        /// </summary>
        void LeaveWithConfirm(string questionKey, System.Action leave)
        {
            if (_state.Status != GameStatus.Playing || !_state.HasProgress) { leave(); return; }
            if (_root.Find(ConfirmDialog.ObjectName) != null) return;
            ConfirmDialog.Show(_app, _root, Localization.T(questionKey), leave);
        }

        // ---------- end of level ----------

        void CheckEnd()
        {
            if (_state.Status == GameStatus.Playing || _finished) return;
            _finished = true;
            HidePointer();
            if (_state.Status == GameStatus.Won)
            {
                var reward = _app.Progress.RecordWin(_levelNumber, _state.Stars);
                string text = reward.Coins > 0 ? Localization.T("win.coins", reward.Coins) : "";
                if (reward.CityCompleted) text += "\n" + Localization.T("win.city");
                RefreshCoins();
                _app.StartCoroutine(ShowEndPanelLater(true, text));
            }
            else _app.StartCoroutine(ShowEndPanelLater(false, Localization.T("lose.cards_left", _state.Board.Count)));
        }

        IEnumerator ShowEndPanelLater(bool won, string reward)
        {
            yield return new WaitForSecondsRealtime(0.35f);
            EndPanel.Show(_app, _root, won, _state.Stars, won ? Localization.T("win.title")
                    : Localization.T(_state.LoseReason == LoseReason.NoLives ? "lose.lives" : "lose.moves"), reward,
                won ? Localization.T("ui.next") : Localization.T("ui.retry"),
                () => _app.ShowGame(won ? Mathf.Min(_levelNumber + 1, Cities.TotalLevels) : _levelNumber),
                Localization.T("ui.menu"), () => _app.ShowHome());
        }

        // ---------- drawing ----------

        void Refresh()
        {
            var b = _state.Board;
            bool highlight = _app.Settings.Highlight;
            foreach (var v in _views)
            {
                if (v == null || v.Flying) continue;
                bool exists = b.Has(v.X, v.Y);
                v.Rect.gameObject.SetActive(exists);
                if (!exists) continue;
                v.Glow.enabled = highlight && _state.Status == GameStatus.Playing && _state.CanTake(v.X, v.Y);
            }

            for (int i = 0; i < _hearts.Length; i++) _hearts[i].color = i < _state.Lives ? Theme.HeartOn : Theme.HeartOff;

            bool hard = Economy.IsHardLevel(_levelNumber);
            _levelText.text = Localization.T("ui.level", _levelNumber) + (hard ? "  - " + Localization.T("ui.hard") : "");
            _levelText.color = hard ? new Color(1f, 0.55f, 0.5f) : Color.white;

            UiFactory.SetLabel(_stockButton, Localization.T("ui.draw", _state.StockCount));
            _stockButton.interactable = _state.StockCount > 0 && _state.Status == GameStatus.Playing;

            foreach (var kv in _boosterButtons)
            {
                int count = _app.Boosters.Count(kv.Key);
                string second = count > 0 ? count.ToString() : Localization.T("booster.price", Boosters.Price(kv.Key));
                UiFactory.SetLabel(kv.Value, BoosterName(kv.Key) + "  " + second);
                kv.Value.interactable = _state.Status == GameStatus.Playing;
            }
            RefreshCoins();
        }

        /// <summary>Table card without a flight (start, draw, joker, undo): shown at once; cards still flying no longer change it.</summary>
        void ShowTopNow() { SetShownTop(_state.Top, ++_topVersion); }

        void SetShownTop(FaceCard c, int version)
        {
            _shownTop = c;
            _shownTopVersion = version;
            if (c.IsJoker)
            {
                _topText.text = Localization.T("ui.joker");
                _topText.fontSize = 40;
                _topText.color = Theme.Ink;
                _topSuit.sprite = Icons.Get(Icon.Star);
                _topSuit.color = Theme.StarOn;
            }
            else
            {
                _topText.text = Theme.Ranks[c.Rank];
                _topText.fontSize = 90;
                _topText.color = c.IsRedSuit ? Theme.RedInk : Theme.Ink;
                _topSuit.sprite = Icons.Get(Icons.Suit(c.Suit));
                _topSuit.color = _topText.color;
            }
        }

        /// <summary>Table card on screen and in the rules (for tests).</summary>
        public FaceCard ShownTop { get { return _shownTop; } }
        public GameState State { get { return _state; } }

        void RefreshCoins() { _coinsText.text = _app.Progress.Coins.ToString(); }

        void SetMessage(string text)
        {
            if (_messageTimer != null) { _app.StopCoroutine(_messageTimer); _messageTimer = null; }
            _messageText.text = text;
        }

        /// <summary>Shows a mistake explanation, then returns to the normal line after MistakeMessageSeconds.</summary>
        void SetTemporaryMessage(string text)
        {
            SetMessage(text);
            _messageTimer = _app.StartCoroutine(RestoreMessageLater());
        }

        IEnumerator RestoreMessageLater()
        {
            yield return new WaitForSecondsRealtime(MistakeMessageSeconds);
            _messageTimer = null;
            if (_state.Status == GameStatus.Playing) _messageText.text = DefaultMessage();
        }

        /// <summary>The line under the board (for tests).</summary>
        public string MessageText { get { return _messageText.text; } }

        static string BoosterName(BoosterType t) { return Localization.T("booster." + t.ToString().ToLowerInvariant()); }

        // ---------- tutorial (GDD 9) ----------

        /// <summary>The one-sentence lesson of tutorial levels 1-3; empty on other levels.</summary>
        string DefaultMessage()
        {
            string key = Tutorial.MessageKey(_levelNumber, _state.AnyMove(), _state.StockCount);
            return key == null ? "" : Localization.T(key);
        }

        /// <summary>
        /// Level 1: the hand always points at the next good card. Level 3: when no card can be taken,
        /// the hand points at the stock. Level 2 teaches with text only.
        /// </summary>
        void UpdateTutorialPointer()
        {
            if (_state.Status != GameStatus.Playing) return;
            if (_levelNumber == 1)
            {
                SolutionStep s;
                if (HintFinder.Find(_level, _state, out s) == HintResult.Found)
                {
                    if (s.IsDraw) ShowPointer((RectTransform)_stockButton.transform);
                    else ShowPointer(_views[s.Y * _state.Board.Cols + s.X].Rect);
                }
            }
            else if (Tutorial.PointAtStock(_levelNumber, _state.AnyMove(), _state.StockCount))
                ShowPointer((RectTransform)_stockButton.transform);
        }

        // ---------- pointer (hint and tutorial) ----------

        void ShowPointer(RectTransform target)
        {
            HidePointer();
            _pointer.gameObject.SetActive(true);
            _pointer.SetAsLastSibling();
            PointerTarget = target;
            Anim.Place(_pointer, target, _root, new Vector3[4], 0f);   // correct position already in this frame
            _pointerAnim = _app.StartCoroutine(Anim.Point(_pointer, target, _root));
        }

        /// <summary>The hand and what it points at (for tests).</summary>
        public RectTransform Pointer { get { return _pointer; } }
        public RectTransform PointerTarget { get; private set; }
        public RectTransform Root { get { return _root; } }

        void HidePointer()
        {
            PointerTarget = null;
            if (_pointerAnim != null) _app.StopCoroutine(_pointerAnim);
            _pointerAnim = null;
            if (_pointer != null) _pointer.gameObject.SetActive(false);
        }
    }
}
