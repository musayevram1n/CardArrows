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
    public sealed class GameScreen : IOldScreen
    {
        readonly App _app;
        readonly int _levelNumber;
        Level _level;
        GameState _state;
        bool _finished;
        bool _attemptStarted;   // the first move was made
        int _continues;         // offers "+3 cards" accepted in this attempt

        RectTransform _root, _boardArea;
        RectTransform _flightLayer;   // flying cards: above the board and the table card, below texts and buttons
        // The table card on screen: it changes only when the flying card lands, so it can be behind _state.Top.
        FaceCard _shownTop;
        int _topVersion, _shownTopVersion;
        BoardLayout _layout;

        // Fixed heights above the table (canvas units); the table takes all the rest (GDD 14).
        // Kept low so that a card of the biggest board (6 x 7) is at least 44 pt wide on the iPhone SE.
        const float BarHeight = 194f, MessageHeight = 68f;
        /// <summary>From the top of the safe area to the table; the message line reaches a little onto the rim of the table.</summary>
        public const float TopPanelHeight = 236f;
        const float TopButton = 100f;       // Menu and Restart: square, as high as the level plate
        CardView[] _views;
        Text _levelText, _messageText;
        CoinCounter _coins;
        Streak _streak;          // null when the level has no streak rewards (left)
        StreakBar _streakBar;
        Image _suitGlow;
        Image _topSuit;
        CardFace _topFace;
        RectTransform _topCard;
        Image[] _hearts;
        Button _stockButton;
        Text _stockCount;
        CanvasGroup _stockGroup;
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
            _level = LevelLibrary.Get(_levelNumber, _app.Attempts.NextDeal(_levelNumber, Level.DealCount));
            _attemptStarted = false;
            _continues = 0;
            _state = _level.CreateState();

            BuildTopBar();
            _boardArea = UiFactory.Rect(_root, "Board", Vector2.zero, Vector2.one);
            _layout = _boardArea.gameObject.AddComponent<BoardLayout>();
            _layout.Setup(_state.Board.Cols, _state.Board.Rows, TopPanelHeight);
            Backdrop.Create(_app.BackdropLayer, _app.SafeRoot, _layout, Cities.IndexOf(_levelNumber));
            BuildFoundationAndStock();
            _flightLayer = UiFactory.Rect(_root, "Flight", Vector2.zero, Vector2.one);
            _messageText = UiFactory.Label(_root, "Message", new Vector2(0, 1), new Vector2(1, 1),
                "", 36, Color.white, TextAnchor.MiddleCenter);
            _messageText.rectTransform.offsetMin = new Vector2(30, -BarHeight - MessageHeight);
            _messageText.rectTransform.offsetMax = new Vector2(-30, -BarHeight);
            _messageText.gameObject.AddComponent<Shadow>().effectDistance = new Vector2(2, -2);
            _messageText.verticalOverflow = VerticalWrapMode.Truncate;   // two lines become smaller instead of leaving the box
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
            if (_app.Attempts.OffersHeadStart(_levelNumber) && OfferHeadStart()) return;
            if (_level.Tag != LevelTag.Normal) TagBadge.ShowBanner(_app, _root, _level.Tag, Economy.CoinFactor(_level.Tag));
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
            var menu = UiFactory.IconButton(_root, "Menu", UiIcon.Home);
            UiFactory.Place((RectTransform)menu.transform, new Vector2(0, 1), new Vector2(0, 1), new Vector2(UiFactory.Edge, -UiFactory.Edge), new Vector2(TopButton, TopButton));
            menu.onClick.AddListener(() => LeaveWithConfirm("confirm.leave", () => _app.ShowMap()));
            _hearts = new Image[GameState.StartLives];
            for (int i = 0; i < _hearts.Length; i++)
            {
                _hearts[i] = UiFactory.ArtIcon(_root, "Heart" + i, Vector2.zero, Vector2.zero, UiIcon.Heart);
                UiFactory.Place(_hearts[i].rectTransform, new Vector2(0, 1), new Vector2(0, 1), new Vector2(28 + i * 66, -134), new Vector2(58, 58));
            }
            var plate = UiFactory.Sliced(_root, "LevelBox", Art.Plate);
            UiFactory.Place(plate.rectTransform, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0, -UiFactory.Edge), new Vector2(460, TopButton));
            _levelText = UiFactory.Label(_root, "Level", Vector2.zero, Vector2.zero, "", 48, Theme.LightGold, TextAnchor.MiddleCenter);
            UiFactory.Place(_levelText.rectTransform, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0, -UiFactory.Edge), new Vector2(330, TopButton));
            _levelText.font = UiFactory.TitleFont;
            _levelText.gameObject.AddComponent<Shadow>().effectDistance = new Vector2(2, -2);
            _levelText.resizeTextForBestFit = true;
            _levelText.resizeTextMinSize = 24;
            _levelText.resizeTextMaxSize = 48;
            var restart = UiFactory.IconButton(_root, "Restart", UiIcon.Restart);
            UiFactory.Place((RectTransform)restart.transform, new Vector2(1, 1), new Vector2(1, 1), new Vector2(-UiFactory.Edge, -UiFactory.Edge), new Vector2(TopButton, TopButton));
            restart.onClick.AddListener(() => LeaveWithConfirm("confirm.restart", () => _app.ShowGame(_levelNumber)));
            _coins = new CoinCounter(_root, new Vector2(-UiFactory.Edge - 4, -132));
            bool rewardsLeft = Streak.IsActiveAt(_levelNumber) && StreakPaid < Streak.MaxFills;
            _streak = rewardsLeft ? new Streak(_level.Board.Count) : null;
            _streakBar = rewardsLeft ? new StreakBar(_root, new Vector2(0, -139)) : null;
        }

        void BuildBoosters()
        {
            for (int i = 0; i < Boosters.All.Length; i++)
            {
                var t = Boosters.All[i];
                if (!Boosters.IsUnlockedAt(t, _levelNumber)) continue;
                var type = t;
                var b = UiFactory.IconButton(_root, "Booster " + t, BoosterIcons[i]);
                // a square button, a little above the middle of the row so that its badge fits under it
                _layout.AddToBottomRow((RectTransform)b.transform, TableGeometry.BoosterSlot(i), new Vector2(BoosterSide, BoosterSide * TableGeometry.Aspect), 0.06f);
                b.onClick.AddListener(() => OnBooster(type));
                _boosterButtons[t] = b;
                _boosterBadges[t] = new Badge(b.transform);
            }
        }

        static readonly UiIcon[] BoosterIcons = { UiIcon.Hint, UiIcon.Joker, UiIcon.Undo };   // same order as Boosters.All
        const float BoosterSide = 0.84f;    // booster button side, share of the row card's width
        const float RowCardShare = 0.88f;   // table card and stock inside the panel, share of the row's card

        /// <summary>Small dark red badge under a booster: how many the player has, or the price (coin + number).</summary>
        sealed class Badge
        {
            readonly Text _text;
            readonly RectTransform _coin;

            public Badge(Transform button)
            {
                var box = UiFactory.RoundBox(button, "Badge", new Vector2(0.1f, -0.2f), new Vector2(0.9f, 0.16f), Theme.BadgeRed);
                box.raycastTarget = false;
                box.gameObject.AddComponent<Outline>().effectColor = Theme.BadgeRim;
                // the badge is about 2.2 times as wide as high: the coin is a square at its left end
                _coin = UiFactory.ArtIcon(box.transform, "Coin", new Vector2(0.06f, 0.12f), new Vector2(0.38f, 0.88f), UiIcon.Coin).rectTransform;
                _text = UiFactory.Label(box.transform, "Label", new Vector2(0.06f, 0.04f), new Vector2(0.94f, 0.96f), "", 30, Color.white, TextAnchor.MiddleCenter);
                _text.fontStyle = FontStyle.Bold;
                _text.verticalOverflow = VerticalWrapMode.Truncate;
                _text.resizeTextForBestFit = true; _text.resizeTextMinSize = 14; _text.resizeTextMaxSize = 30;
            }

            public string Text { get { return _text.text; } }

            /// <param name="price">Shown with a coin when the player has none left.</param>
            public void Show(int count, int price)
            {
                bool coin = count <= 0;
                _text.text = coin ? price.ToString() : count.ToString();
                _coin.gameObject.SetActive(coin);
                _text.rectTransform.anchorMin = new Vector2(coin ? 0.38f : 0.06f, 0.04f);
            }
        }

        readonly Dictionary<BoosterType, Badge> _boosterBadges = new Dictionary<BoosterType, Badge>();

        /// <summary>The number on a booster's badge (for tests).</summary>
        public string BoosterBadge(BoosterType t) { return _boosterBadges[t].Text; }

        void BuildFoundationAndStock()
        {
            var tray = UiFactory.Sliced(_root, "Tray", Art.Tray);
            _layout.AddToBottomRow(tray.rectTransform, BoardLayout.Tray, Vector2.one);
            var cardSize = new Vector2(RowCardShare, RowCardShare);
            _topCard = UiFactory.Rect(_root, "Top", Vector2.zero, Vector2.zero);
            _topFace = CardFace.Create(_topCard);
            _layout.AddToBottomRow(_topCard, TableGeometry.TableCardSlot, cardSize);
            _suitGlow = UiFactory.IconImage(_topCard, "SuitGlow", CardFace.MiddleMin, CardFace.MiddleMax, Icon.Spade, Theme.Glow);
            _suitGlow.gameObject.AddComponent<Pulse>();
            _topSuit = UiFactory.IconImage(_topCard, "BigSuit", CardFace.MiddleMin + new Vector2(0.07f, 0.05f), CardFace.MiddleMax - new Vector2(0.07f, 0.05f), Icon.Spade, Theme.Ink);

            var stock = UiFactory.Rect(_root, "Stock", Vector2.zero, Vector2.zero);
            var border = CardBack.Create(stock);
            _stockButton = stock.gameObject.AddComponent<Button>();
            _stockButton.targetGraphic = border;
            _stockButton.transition = Selectable.Transition.None;
            stock.gameObject.AddComponent<MinTouchArea>();
            _stockGroup = stock.gameObject.AddComponent<CanvasGroup>();
            // round badge in the top right corner: cards left in the stock
            // a circle 0.4 card wide: on a 5:7 card that is 0.4 * 5 / 7 of its height
            var rim = UiFactory.IconImage(stock, "Count", new Vector2(0.56f, 0.684f), new Vector2(0.96f, 0.97f), Icon.Circle, Theme.BadgeRim);
            var count = UiFactory.IconImage(rim.transform, "Fill", new Vector2(0.08f, 0.08f), new Vector2(0.92f, 0.92f), Icon.Circle, Theme.BadgeRed);
            _stockCount = UiFactory.Label(count.transform, "Label", new Vector2(0.1f, 0.1f), new Vector2(0.9f, 0.9f), "", 40, Color.white, TextAnchor.MiddleCenter);
            _stockCount.fontStyle = FontStyle.Bold;
            _stockCount.verticalOverflow = VerticalWrapMode.Truncate;
            _stockCount.resizeTextForBestFit = true; _stockCount.resizeTextMinSize = 14; _stockCount.resizeTextMaxSize = 40;
            _layout.AddToBottomRow(stock, TableGeometry.StockSlot, cardSize);
            _stockButton.onClick.AddListener(OnStockClicked);
            // Levels 1-2: nothing to draw.
            stock.gameObject.SetActive(_level.Stock.Count > 0);
        }

        void BuildPointer()
        {
            var img = UiFactory.IconImage(_root, "Pointer", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Icon.Hand, Color.white);
            img.gameObject.AddComponent<Shadow>().effectDistance = new Vector2(4, -4);
            _pointer = img.rectTransform;
            _pointer.sizeDelta = new Vector2(150, 150);
            _pointer.pivot = HandPlacer.Tip;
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
            _layout.Setup(b.Cols, b.Rows, TopPanelHeight);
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
                    CountStreak(oldTop, card);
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
            AfterMove();
        }

        int StreakPaid { get { return Streak.Paid(_app.Progress.Save, _levelNumber); } }

        /// <summary>Adds a taken card to the streak and pays the reward when the bar is full (GDD 2.8).</summary>
        void CountStreak(FaceCard table, Card taken)
        {
            if (_streak == null) return;
            var reward = _streak.Take(table, taken);
            _streakBar.ShowBonus(Streak.PointsFor(table, taken));
            if (reward == StreakReward.None || !Streak.TryPay(_app.Progress, _app.Boosters, _levelNumber, _streak.Fills)) return;
            SetMessage(reward == StreakReward.Coins ? Localization.T("streak.coins", Streak.CoinReward) : Localization.T("streak.joker"));
            _app.StartCoroutine(Anim.Pop(_streakBar.RewardIcon, 0.6f, 0.4f));
        }

        /// <summary>For tests; null when the level has no streak bar.</summary>
        public Streak Streak { get { return _streak; } }

        /// <summary>After every move. The first one uses up this deal: the next attempt gets the next one.</summary>
        void AfterMove()
        {
            if (!_attemptStarted && _state.HasProgress)
            {
                _attemptStarted = true;
                _app.Attempts.Start(_levelNumber, Level.DealCount);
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
                if (_streak != null) { _streak.Draw(); _streakBar.ShowBonus(0); }
                ShowTopNow();
                SetMessage(DefaultMessage());
                _app.StartCoroutine(Anim.Pop(_topCard));
            }
            AfterMove();
        }

        void OnBooster(BoosterType t)
        {
            if (_state.Status != GameStatus.Playing) return;
            var boosters = _app.Boosters;
            if (t == BoosterType.Hint && _activeHint.HasValue) { ShowHint(_activeHint.Value); return; }
            bool free = t == BoosterType.Hint && HintRules.IsFree(HintRules.Highlight(_levelNumber), _state.LegalMoveCount());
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
                    if (_streak != null) { _streak.Undo(); _streakBar.ShowBonus(0); }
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
                    if (_streak != null) _streak.Joker();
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
                _app.Attempts.ClearLosses(_levelNumber);
                var reward = _app.Progress.RecordWin(_levelNumber, _level.Stars(_state));
                string text = StarsText();
                if (reward.Coins > 0) text += "\n" + Localization.T("win.coins", reward.Coins);
                _cityCompleted = reward.CityCompleted;
                if (reward.CityCompleted) text += "\n" + Localization.T("win.city");
                RefreshCoins();
                _app.StartCoroutine(ShowEndPanelLater(true, text.TrimStart('\n')));
            }
            else
            {
                _app.Attempts.RecordLoss(_levelNumber);
                _app.StartCoroutine(OfferContinueLater());
            }
        }

        // ---------- offers (GDD 6.3): always voluntary, "No" is as big as the other buttons ----------

        IEnumerator OfferContinueLater()
        {
            yield return new WaitForSecondsRealtime(0.35f);
            if (!OfferContinue()) ShowLosePanel();
        }

        void ShowLosePanel() { ShowEndPanel(false, Localization.T("lose.cards_left", _state.Board.Count)); }

        /// <summary>"+3 cards" (or +3 lives when the lives ran out). False if nothing can be offered: used up,
        /// not payable, or the level could not be won with it. Nothing useless is ever offered.</summary>
        bool OfferContinue()
        {
            if (!ContinueRules.IsAllowed(_continues)) return false;
            bool ad = ContinueRules.ByAd(_continues) && _app.Ads.IsReady;
            int price = ContinueRules.Price(_continues);
            bool canPay = _app.Progress.Coins >= price;
            if (!ad && !canPay) return false;

            bool life = _state.LoseReason == LoseReason.NoLives;
            var cards = life ? null : BonusCards.Find(_state, BonusCards.Continue);
            if (life ? !BonusCards.LifeHelps(_state) : cards == null) return false;

            string gift = life ? Localization.T("offer.gift_life") : Localization.T("offer.gift_cards", BonusCards.Continue);
            var choices = new List<OfferPanel.Choice>();
            if (ad) choices.Add(new OfferPanel.Choice { Name = "Ad", Text = Localization.T("offer.ad", gift), Color = Theme.ButtonGreen, Enabled = true,
                OnClick = () => _app.Ads.Show("continue", watched => { if (watched) Continue(cards); else ShowLosePanel(); }) });
            choices.Add(new OfferPanel.Choice { Name = "Coins", Text = Localization.T("offer.coins", price, gift), Color = Theme.ButtonBlue, Enabled = canPay,
                OnClick = () => { if (_app.Progress.TrySpend(price)) Continue(cards); else ShowLosePanel(); } });
            choices.Add(new OfferPanel.Choice { Name = "No", Text = Localization.T("ui.no"), Color = Theme.ButtonBlue, Enabled = true, OnClick = ShowLosePanel });

            string title = _state.Board.Count <= ContinueRules.AlmostCards ? Localization.T("offer.almost") : LoseTitle();
            OfferPanel.Show(_app, _root, title, Localization.T("offer.continue", gift), choices.ToArray());
            return true;
        }

        /// <param name="cards">Bonus cards, or null for full lives again.</param>
        void Continue(List<FaceCard> cards)
        {
            _continues++;
            _finished = false;
            _activeHint = null;
            _app.Attempts.TakeBackLoss(_levelNumber);
            _app.Progress.Save.Flush();
            if (cards != null) _state.AddStock(cards); else _state.RefillLives();
            SetMessage(DefaultMessage());
            Refresh();
            if (cards != null) _app.StartCoroutine(Anim.Pop(_stockButton.transform, 0.3f, 0.35f));
            else foreach (var heart in _hearts) _app.StartCoroutine(Anim.Pop(heart.transform, 0.3f, 0.35f));
        }

        /// <summary>After 3 losses in a row on this level: start with +2 cards for an ad; free with "Remove ads".</summary>
        bool OfferHeadStart()
        {
            bool free = _app.Purchases.RemoveAds;
            if (!free && !_app.Ads.IsReady || _level.Stock.Count == 0) return false;
            var cards = BonusCards.Find(_state, BonusCards.HeadStart);
            if (cards == null) return false;

            System.Action<bool> answer = accepted =>
            {
                _app.Attempts.ClearLosses(_levelNumber);   // a "No" is respected for the next 3 losses
                if (!accepted) return;
                _state.AddStock(cards);
                Refresh();
                _app.StartCoroutine(Anim.Pop(_stockButton.transform, 0.3f, 0.35f));
            };
            string gift = Localization.T("offer.start_gift", BonusCards.HeadStart);
            OfferPanel.Show(_app, _root, Localization.T("offer.start_title"), Localization.T("offer.start_info"),
                new OfferPanel.Choice { Name = "Ad", Text = free ? gift : Localization.T("offer.ad", gift), Color = Theme.ButtonGreen, Enabled = true,
                    OnClick = () => { if (free) answer(true); else _app.Ads.Show("head_start", answer); } },
                new OfferPanel.Choice { Name = "No", Text = Localization.T("ui.no"), Color = Theme.ButtonBlue, Enabled = true, OnClick = () => answer(false) });
            return true;
        }

        string LoseTitle() { return Localization.T(_state.LoseReason == LoseReason.NoLives ? "lose.lives" : "lose.moves"); }

        /// <summary>Tells how the stars were earned: cards left in the stock, and what 3 stars need.</summary>
        string StarsText()
        {
            if (_level.Stock.Count == 0) return "";
            string text = Localization.T("win.stock_left", Level.StockLeft(_state));
            if (_level.Stars(_state) < 3) text += "\n" + Localization.T("win.three_stars", _level.ThreeStars);
            return text;
        }

        IEnumerator ShowEndPanelLater(bool won, string reward)
        {
            yield return new WaitForSecondsRealtime(0.35f);
            ShowEndPanel(won, reward);
        }

        void ShowEndPanel(bool won, string reward)
        {
            EndPanel.Show(_app, _root, won, _level.Stars(_state), won ? Localization.T("win.title") : LoseTitle(), reward,
                won ? Localization.T("ui.next") : Localization.T("ui.retry"),
                () => { if (won) Next(); else _app.ShowGame(_levelNumber); },
                Localization.T("ui.menu"), () => _app.ShowMap());
        }

        bool _cityCompleted;

        /// <summary>After a win: the next level, or first the page of the city that was just finished.</summary>
        void Next()
        {
            if (_cityCompleted) _app.ShowCityCompleted(Cities.IndexOf(_levelNumber));
            else _app.ShowGame(Mathf.Min(_levelNumber + 1, Cities.TotalLevels));
        }

        // ---------- drawing ----------

        void Refresh()
        {
            var b = _state.Board;
            bool highlight = HintRules.Highlight(_levelNumber);
            foreach (var v in _views)
            {
                if (v == null || v.Flying) continue;
                bool exists = b.Has(v.X, v.Y);
                v.Rect.gameObject.SetActive(exists);
                if (!exists) continue;
                v.Glow.enabled = highlight && _state.Status == GameStatus.Playing && _state.CanTake(v.X, v.Y);
            }

            for (int i = 0; i < _hearts.Length; i++) _hearts[i].color = i < _state.Lives ? Color.white : Theme.IconOff;

            _levelText.text = Localization.T("ui.level", _levelNumber);

            _stockCount.text = _state.StockCount.ToString();
            _stockButton.interactable = _state.CanDraw;
            _stockGroup.alpha = _state.StockCount > 0 ? 1f : 0.35f;

            foreach (var kv in _boosterButtons)
            {
                _boosterBadges[kv.Key].Show(_app.Boosters.Count(kv.Key), Boosters.Price(kv.Key));
                kv.Value.interactable = _state.Status == GameStatus.Playing;
            }
            if (_streak != null) _streakBar.Show(_streak, StreakPaid);
            RefreshCoins();
        }

        /// <summary>Table card without a flight (start, draw, joker, undo): shown at once; cards still flying no longer change it.</summary>
        void ShowTopNow() { SetShownTop(_state.Top, ++_topVersion); }

        void SetShownTop(FaceCard c, int version)
        {
            _shownTop = c;
            _shownTopVersion = version;
            _suitGlow.gameObject.SetActive(_streak != null && !c.IsJoker);
            if (!c.IsJoker) _suitGlow.sprite = Icons.Get(Icons.Suit(c.Suit));
            if (c.IsJoker) _topFace.ShowWord(Localization.T("ui.joker")); else _topFace.Show(c.Rank, c.Suit);
            _topSuit.sprite = Icons.Get(c.IsJoker ? Icon.Star : Icons.Suit(c.Suit));
            _topSuit.color = c.IsJoker ? Theme.StarOn : CardFace.Ink(c.Suit);
        }

        /// <summary>Table card on screen and in the rules (for tests).</summary>
        public FaceCard ShownTop { get { return _shownTop; } }
        public GameState State { get { return _state; } }
        public Level Level { get { return _level; } }

        void RefreshCoins() { _coins.Set(_app.Progress.Coins); }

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
            _pointedRect = new Rect();
            _pointer.gameObject.SetActive(true);
            _pointer.SetAsLastSibling();
            PointerTarget = target;
            PlacePointer(0f);   // correct position already in this frame
            _pointerAnim = _app.StartCoroutine(BobPointer());
        }

        IEnumerator BobPointer()
        {
            for (float t = 0; _pointer != null && PointerTarget != null; t += Time.unscaledDeltaTime)
            {
                PlacePointer(Mathf.Abs(Mathf.Sin(t * 4f)));
                yield return null;
            }
        }

        Rect _pointedRect, _pointedBounds;

        /// <summary>Puts the hand next to its target; searches a new free place only when the layout changed.</summary>
        void PlacePointer(float bob01)
        {
            Rect target = LocalRect(PointerTarget), bounds = _root.rect;
            if (target != _pointedRect || bounds != _pointedBounds)
            {
                _pointedRect = target; _pointedBounds = bounds;
                HandPlace = HandPlacer.Find(target, bounds, CardInfoRects());
                _pointer.sizeDelta = Vector2.one * HandPlace.Size;
                _pointer.localEulerAngles = new Vector3(0, 0, HandPlace.Angle);
                _pointer.localScale = new Vector3(HandPlace.Mirror ? -1f : 1f, 1f, 1f);
            }
            _pointer.localPosition = HandPlace.Position + HandPlace.Back * (bob01 * HandPlacer.Bob);
        }

        /// <summary>What the hand must not cover: rank, suit and arrow of every card, the table card and the message (for tests too).</summary>
        public List<Rect> CardInfoRects()
        {
            var list = new List<Rect>();
            foreach (var v in TappableCards())
                foreach (var part in new[] { "Rank", "Suit", "Arrow" }) list.Add(LocalRect((RectTransform)v.Rect.Find(part)));
            foreach (var part in new[] { "Rank", "Suit" }) list.Add(LocalRect((RectTransform)_topCard.Find(part)));
            list.Add(LocalRect(_topSuit.rectTransform));
            list.Add(LocalRect(_messageText.rectTransform));
            return list;
        }

        /// <summary>Bounds of an element in the local space of the screen root.</summary>
        Rect LocalRect(RectTransform rt)
        {
            var c = new Vector3[4];
            rt.GetWorldCorners(c);
            Vector2 min = _root.InverseTransformPoint(c[0]), max = min;
            for (int i = 1; i < 4; i++) { Vector2 q = _root.InverseTransformPoint(c[i]); min = Vector2.Min(min, q); max = Vector2.Max(max, q); }
            return Rect.MinMaxRect(min.x, min.y, max.x, max.y);
        }

        /// <summary>Where the hand is (for tests).</summary>
        public HandPlacer.Placement HandPlace { get; private set; }

        /// <summary>The hand and what it points at (for tests).</summary>
        public RectTransform Pointer { get { return _pointer; } }
        public RectTransform PointerTarget { get; private set; }
        public BoardLayout Layout { get { return _layout; } }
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
