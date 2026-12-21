using System.Collections;
using CardArrows.Core;
using CardArrows.Generation;
using CardArrows.Meta;
using CardArrows.Services;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

namespace CardArrows.UI
{
    /// <summary>Builds the play screen and connects taps to the pure C# game state.</summary>
    public sealed class GameController : MonoBehaviour
    {
        static readonly string[] Ranks = { "", "A", "2", "3", "4", "5", "6", "7", "8", "9", "10", "J", "Q", "K" };

        static readonly Color Felt = new Color(0.12f, 0.36f, 0.23f);
        static readonly Color CardWhite = new Color(0.98f, 0.97f, 0.93f);
        static readonly Color CardBlocked = new Color(1f, 0.55f, 0.5f);
        static readonly Color Ink = new Color(0.1f, 0.1f, 0.12f);
        static readonly Color RedInk = new Color(0.78f, 0.1f, 0.1f);
        static readonly Color Glow = new Color(1f, 0.85f, 0.2f, 1f);
        static readonly Color HeartOn = new Color(1f, 0.35f, 0.35f);
        static readonly Color HeartOff = new Color(1f, 1f, 1f, 0.3f);
        static readonly Color StarOn = new Color(0.98f, 0.72f, 0.1f);
        static readonly Color StarOff = new Color(0.75f, 0.72f, 0.65f);

        /// <summary>Arrow sprite points up; rotate it to the card's direction.</summary>
        static float ArrowAngle(Direction d)
        {
            switch (d) { case Direction.Right: return -90f; case Direction.Down: return 180f; case Direction.Left: return 90f; default: return 0f; }
        }

        sealed class CardView
        {
            public int X, Y;
            public RectTransform Rect;
            public Image Background;
            public Outline Glow;
            public bool Flying;
        }

        int _levelNumber = 1;
        Progress _progress;
        Text _coinsText, _overlayReward;
        Level _level;
        GameState _state;
        bool _highlightMoves = true;

        RectTransform _root, _boardArea;
        CardView[] _views;
        Text _levelText, _messageText, _topText;
        Image _topCardBg, _topSuit;
        Image[] _hearts, _overlayStarImages;
        Button _stockButton;
        GameObject _overlay;
        Text _overlayTitle;
        Button _overlayButton;

        void Awake()
        {
            Localization.Load(Localization.LanguageFromSystem());
            _progress = new Progress(new PlayerPrefsSaveService());
            _levelNumber = _progress.HighestUnlocked;
            BuildEventSystem();
            BuildScreen();
            StartLevel(_levelNumber);
        }

        // ---------- setup ----------

        static void BuildEventSystem()
        {
            if (FindFirstObjectByType<EventSystem>() != null) return;
            var go = new GameObject("EventSystem", typeof(EventSystem));
            var module = go.AddComponent<InputSystemUIInputModule>();
            module.AssignDefaultActions();
        }

        void BuildScreen()
        {
            var canvasGo = new GameObject("Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            canvasGo.transform.SetParent(transform, false);
            var canvas = canvasGo.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvasGo.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1080, 1920);
            scaler.matchWidthOrHeight = 0.5f;

            UiFactory.Box(canvasGo.transform, "Felt", Vector2.zero, Vector2.one, Felt);

            // Safe-area root (notch, home indicator).
            _root = UiFactory.Rect(canvasGo.transform, "SafeArea", Vector2.zero, Vector2.one);
            var sa = Screen.safeArea;
            _root.anchorMin = new Vector2(sa.xMin / Screen.width, sa.yMin / Screen.height);
            _root.anchorMax = new Vector2(sa.xMax / Screen.width, sa.yMax / Screen.height);

            // Top bar
            _hearts = new Image[GameState.StartLives];
            for (int i = 0; i < _hearts.Length; i++)
                _hearts[i] = UiFactory.IconImage(_root, "Heart" + i, new Vector2(0.03f + i * 0.09f, 0.93f),
                    new Vector2(0.11f + i * 0.09f, 0.98f), Icon.Heart, HeartOn);
            _levelText = UiFactory.Label(_root, "Level", new Vector2(0.35f, 0.92f), new Vector2(0.68f, 0.99f),
                "", 56, Color.white, TextAnchor.MiddleCenter);
            var restart = UiFactory.TextButton(_root, "Restart", new Vector2(0.70f, 0.93f), new Vector2(0.97f, 0.98f),
                Localization.T("ui.restart"), 40, new Color(0, 0, 0, 0.35f), Color.white);
            restart.onClick.AddListener(() => StartLevel(_levelNumber));
            UiFactory.IconImage(_root, "CoinIcon", new Vector2(0.03f, 0.875f), new Vector2(0.09f, 0.915f), Icon.Coin, StarOn);
            _coinsText = UiFactory.Label(_root, "Coins", new Vector2(0.10f, 0.87f), new Vector2(0.4f, 0.92f),
                "", 40, Color.white, TextAnchor.MiddleLeft);

            // Board
            _boardArea = UiFactory.Rect(_root, "Board", new Vector2(0.03f, 0.30f), new Vector2(0.97f, 0.91f));

            // Message line
            _messageText = UiFactory.Label(_root, "Message", new Vector2(0.04f, 0.225f), new Vector2(0.96f, 0.295f),
                "", 38, Color.white, TextAnchor.MiddleCenter);

            // Foundation (current top card)
            _topCardBg = UiFactory.RoundBox(_root, "Top", new Vector2(0.14f, 0.04f), new Vector2(0.40f, 0.21f), CardWhite);
            _topText = UiFactory.Label(_topCardBg.transform, "Rank", new Vector2(0, 0.5f), new Vector2(1, 0.95f), "", 100, Ink, TextAnchor.MiddleCenter);
            _topSuit = UiFactory.IconImage(_topCardBg.transform, "Suit", new Vector2(0.25f, 0.08f), new Vector2(0.75f, 0.5f), Icon.Spade, Ink);

            // Stock
            _stockButton = UiFactory.TextButton(_root, "Stock", new Vector2(0.55f, 0.04f), new Vector2(0.86f, 0.21f),
                "", 48, new Color(0.16f, 0.25f, 0.5f), Color.white);
            _stockButton.onClick.AddListener(OnStockClicked);

            BuildOverlay(canvasGo.transform);
        }

        void BuildOverlay(Transform canvas)
        {
            var dim = UiFactory.Box(canvas, "Overlay", Vector2.zero, Vector2.one, new Color(0, 0, 0, 0.6f));
            _overlay = dim.gameObject;
            var box = UiFactory.RoundBox(_overlay.transform, "Box", new Vector2(0.1f, 0.35f), new Vector2(0.9f, 0.65f),
                new Color(0.97f, 0.95f, 0.88f));
            _overlayReward = UiFactory.Label(box.transform, "Reward", new Vector2(0.05f, 0.30f), new Vector2(0.95f, 0.40f),
                "", 40, Ink, TextAnchor.MiddleCenter);
            _overlayTitle = UiFactory.Label(box.transform, "Title", new Vector2(0.05f, 0.62f), new Vector2(0.95f, 0.95f),
                "", 80, Ink, TextAnchor.MiddleCenter);
            _overlayStarImages = new Image[3];
            for (int i = 0; i < 3; i++)
                _overlayStarImages[i] = UiFactory.IconImage(box.transform, "Star" + i, new Vector2(0.22f + i * 0.2f, 0.38f),
                    new Vector2(0.38f + i * 0.2f, 0.64f), Icon.Star, StarOn);
            _overlayButton = UiFactory.TextButton(box.transform, "Button", new Vector2(0.2f, 0.07f), new Vector2(0.8f, 0.33f),
                "", 56, new Color(0.16f, 0.45f, 0.3f), Color.white);
            _overlayButton.onClick.AddListener(OnOverlayButton);
            _overlay.SetActive(false);
        }

        // ---------- level flow ----------

        void StartLevel(int number)
        {
            _levelNumber = number;
            _level = LevelGenerator.Generate(number);
            _state = _level.CreateState();
            _overlay.SetActive(false);
            StopAllCoroutines();
            BuildCardViews();
            SetMessage(Localization.T("msg.hint"));
            Refresh();
        }

        void BuildCardViews()
        {
            for (int i = _boardArea.childCount - 1; i >= 0; i--) Destroy(_boardArea.GetChild(i).gameObject);
            var b = _level.Board;
            _views = new CardView[b.Cols * b.Rows];
            float cw = 1f / b.Cols, ch = 1f / b.Rows;
            for (int y = 0; y < b.Rows; y++)
                for (int x = 0; x < b.Cols; x++)
                {
                    if (!b.Has(x, y)) continue;
                    var card = b.Get(x, y);
                    var rt = UiFactory.Rect(_boardArea, "Card " + x + "," + y,
                        new Vector2(x * cw, 1f - (y + 1) * ch), new Vector2((x + 1) * cw, 1f - y * ch));
                    rt.offsetMin = new Vector2(6, 6); rt.offsetMax = new Vector2(-6, -6);
                    var bg = rt.gameObject.AddComponent<Image>();
                    bg.sprite = Icons.Get(Icon.RoundRect);
                    bg.type = Image.Type.Sliced;
                    bg.color = CardWhite;
                    var glow = rt.gameObject.AddComponent<Outline>();
                    glow.effectColor = Glow; glow.effectDistance = new Vector2(7, 7); glow.enabled = false;
                    var btn = rt.gameObject.AddComponent<Button>();
                    btn.targetGraphic = bg;
                    var ink = card.IsRedSuit ? RedInk : Ink;
                    UiFactory.Label(rt, "Rank", new Vector2(0.07f, 0.66f), new Vector2(0.6f, 0.97f),
                        Ranks[card.Rank], 44, ink, TextAnchor.UpperLeft);
                    UiFactory.IconImage(rt, "Suit", new Vector2(0.62f, 0.7f), new Vector2(0.93f, 0.95f), Icons.Suit(card.Suit), ink);
                    var arrow = UiFactory.IconImage(rt, "Arrow", new Vector2(0.18f, 0.05f), new Vector2(0.82f, 0.69f), Icon.Arrow, Ink);
                    arrow.rectTransform.localEulerAngles = new Vector3(0, 0, ArrowAngle(card.Arrow));
                    var view = new CardView { X = x, Y = y, Rect = rt, Background = bg, Glow = glow };
                    _views[y * b.Cols + x] = view;
                    int cx = x, cy = y;
                    btn.onClick.AddListener(() => OnCardClicked(cx, cy));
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

            switch (_state.TryTake(x, y))
            {
                case MoveResult.Taken:
                    SetMessage("");
                    StartCoroutine(FlyOut(view));
                    break;
                case MoveResult.Blocked:
                    SetMessage(Localization.T("msg.blocked"));
                    StartCoroutine(Shake(view.Rect));
                    var blocker = _views[_state.LastBlockerY * _state.Board.Cols + _state.LastBlockerX];
                    if (blocker != null) StartCoroutine(FlashRed(blocker));
                    break;
                case MoveResult.WrongRank:
                    SetMessage(Localization.T("msg.wrong_rank", Ranks[card.Rank], Ranks[oldTop.Rank]));
                    StartCoroutine(Shake(view.Rect));
                    break;
            }
            Refresh();
            CheckEnd();
        }

        void OnStockClicked()
        {
            if (_state.Status != GameStatus.Playing) return;
            if (_state.DrawFromStock()) SetMessage("");
            Refresh();
            CheckEnd();
        }

        void OnOverlayButton()
        {
            StartLevel(_state.Status == GameStatus.Won ? _levelNumber + 1 : _levelNumber);
        }

        void CheckEnd()
        {
            if (_state.Status == GameStatus.Playing) return;
            _overlay.SetActive(true);
            if (_state.Status == GameStatus.Won)
            {
                _overlayTitle.text = Localization.T("win.title");
                var reward = _progress.RecordWin(_levelNumber, _state.Stars);
                _overlayReward.text = reward.Coins > 0 ? Localization.T("win.coins", reward.Coins) : "";
                if (reward.CityCompleted) _overlayReward.text += "\n" + Localization.T("win.city");
                RefreshCoins();
                for (int i = 0; i < 3; i++)
                {
                    _overlayStarImages[i].gameObject.SetActive(true);
                    _overlayStarImages[i].color = i < _state.Stars ? StarOn : StarOff;
                }
                UiFactory.SetLabel(_overlayButton, Localization.T("ui.next"));
            }
            else
            {
                _overlayTitle.text = Localization.T(_state.LoseReason == LoseReason.NoLives ? "lose.lives" : "lose.moves");
                foreach (var st in _overlayStarImages) st.gameObject.SetActive(false);
                _overlayReward.text = "";
                UiFactory.SetLabel(_overlayButton, Localization.T("ui.retry"));
            }
        }

        // ---------- drawing ----------

        void Refresh()
        {
            var b = _state.Board;
            foreach (var v in _views)
            {
                if (v == null || v.Flying) continue;
                bool exists = b.Has(v.X, v.Y);
                v.Rect.gameObject.SetActive(exists);
                if (!exists) continue;
                v.Glow.enabled = _highlightMoves && _state.Status == GameStatus.Playing && _state.CanTake(v.X, v.Y);
            }

            for (int i = 0; i < _hearts.Length; i++) _hearts[i].color = i < _state.Lives ? HeartOn : HeartOff;

            var p = LevelParams.ForLevel(_levelNumber);
            RefreshCoins();
            _levelText.text = Localization.T("ui.level", _levelNumber) + (p.IsHard ? "  - " + Localization.T("ui.hard") : "");
            _levelText.color = p.IsHard ? new Color(1f, 0.55f, 0.5f) : Color.white;

            _topText.text = Ranks[_state.Top.Rank];
            _topText.color = _state.Top.IsRedSuit ? RedInk : Ink;
            _topSuit.sprite = Icons.Get(Icons.Suit(_state.Top.Suit));
            _topSuit.color = _topText.color;
            UiFactory.SetLabel(_stockButton, Localization.T("ui.draw", _state.StockCount));
            _stockButton.interactable = _state.StockCount > 0 && _state.Status == GameStatus.Playing;
        }

        void RefreshCoins() { _coinsText.text = _progress.Coins.ToString(); }

        void OnApplicationPause(bool paused) { if (paused) _progress.Save.Flush(); }

        void OnApplicationQuit() { _progress.Save.Flush(); }

        void SetMessage(string text) { _messageText.text = text; }

        // ---------- small animations ----------

        IEnumerator Shake(RectTransform rt)
        {
            const float duration = 0.3f;
            for (float t = 0; t < duration; t += Time.unscaledDeltaTime)
            {
                float k = 1f - t / duration;
                rt.anchoredPosition = new Vector2(Mathf.Sin(t * 70f) * 14f * k, 0);
                yield return null;
            }
            rt.anchoredPosition = Vector2.zero;
        }

        IEnumerator FlashRed(CardView v)
        {
            v.Background.color = CardBlocked;
            yield return new WaitForSecondsRealtime(0.6f);
            v.Background.color = CardWhite;
        }

        IEnumerator FlyOut(CardView v)
        {
            v.Flying = true;
            const float duration = 0.22f;
            for (float t = 0; t < duration; t += Time.unscaledDeltaTime)
            {
                float k = t / duration;
                v.Rect.localScale = Vector3.one * (1f - k);
                yield return null;
            }
            v.Rect.gameObject.SetActive(false);
            v.Flying = false;
        }
    }
}
