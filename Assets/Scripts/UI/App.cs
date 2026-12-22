using CardArrows.Meta;
using CardArrows.Services;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

namespace CardArrows.UI
{
    /// <summary>Owns the canvas, the saved progress and screen navigation. Created from code by GameBootstrap.</summary>
    public sealed class App : MonoBehaviour
    {
        public Progress Progress { get; private set; }
        public Boosters Boosters { get; private set; }
        public Settings Settings { get; private set; }
        public Attempts Attempts { get; private set; }
        public Purchases Purchases { get; private set; }
        /// <summary>Tests and, from M3 on, the ad SDK can replace it.</summary>
        public IRewardedAds Ads { get; set; } = new InstantRewardedAds();

        RectTransform _safeRoot;
        /// <summary>Full-screen layer behind the safe area, for the pictures of a screen; emptied when the screen changes.</summary>
        public RectTransform BackdropLayer { get; private set; }
        public RectTransform SafeRoot { get { return _safeRoot; } }
        RectTransform _screenRoot;
        IScreen _current;

        public Canvas Canvas { get; private set; }

        /// <summary>Tests set this to false and call Init themselves with an in-memory save.</summary>
        public static bool AutoStart = true;

        public IScreen Current { get { return _current; } }

        void Awake() { if (AutoStart) Init(new PlayerPrefsSaveService(), true); }

        /// <summary>Sets up services and the canvas. The screen preview tool calls it with an in-memory save.</summary>
        public void Init(ISaveService save, bool showStartScreen)
        {
            Progress = new Progress(save);
            Boosters = new Boosters(Progress);
            Settings = new Settings(save);
            Attempts = new Attempts(save);
            Purchases = new Purchases(save);
            Localization.Load(string.IsNullOrEmpty(Settings.Language) ? Localization.LanguageFromSystem() : Settings.Language);
            BuildEventSystem();
            BuildCanvas();
            if (!showStartScreen) return;
            // GDD 9: a new player goes straight into level 1; a returning player sees the home screen.
            if (Progress.HighestUnlocked <= 1 && Progress.GetStars(1) == 0) ShowGame(1);
            else ShowHome();
        }

        public void ShowGame(int level) { Show(new GameScreen(this, level)); }
        public void ShowHome() { Show(new HomeScreen(this)); }
        public void ShowSettings() { Show(new SettingsScreen(this)); }

        public void Show(IScreen screen)
        {
            StopAllCoroutines();
            if (_screenRoot != null)
            {
                Remove(_screenRoot.gameObject);
            }
            for (int i = BackdropLayer.childCount - 1; i >= 0; i--) Remove(BackdropLayer.GetChild(i).gameObject);
            _screenRoot = UiFactory.Rect(_safeRoot, screen.GetType().Name, Vector2.zero, Vector2.one);
            _current = screen;
            screen.Build(_screenRoot);
        }

        static void Remove(GameObject go)
        {
            if (Application.isPlaying) { go.SetActive(false); Destroy(go); }
            else DestroyImmediate(go);
        }

        /// <summary>Rebuilds the current screen (after a language change).</summary>
        public void Rebuild() { if (_current != null) Show(_current); }

        void OnApplicationPause(bool paused) { if (paused) Progress.Save.Flush(); }
        void OnApplicationQuit() { Progress.Save.Flush(); }

        static void BuildEventSystem()
        {
            if (FindFirstObjectByType<EventSystem>() != null) return;
            var go = new GameObject("EventSystem", typeof(EventSystem));
            var module = go.AddComponent<InputSystemUIInputModule>();
            module.AssignDefaultActions();
        }

        void BuildCanvas()
        {
            var canvasGo = new GameObject("Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            canvasGo.transform.SetParent(transform, false);
            Canvas = canvasGo.GetComponent<Canvas>();
            Canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvasGo.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(UiFactory.ReferenceWidth, UiFactory.ReferenceHeight);
            scaler.matchWidthOrHeight = 0.5f;

            UiFactory.Box(canvasGo.transform, "Felt", Vector2.zero, Vector2.one, Theme.Felt);
            BackdropLayer = UiFactory.Rect(canvasGo.transform, "Backdrops", Vector2.zero, Vector2.one);

            // Safe-area root (notch, Dynamic Island, home indicator). Every screen and popup lives inside it.
            _safeRoot = UiFactory.Rect(canvasGo.transform, "SafeArea", Vector2.zero, Vector2.one);
            ApplySafeArea();
        }

        /// <summary>
        /// Normalised safe area (0..1 of the screen) to use instead of Screen.safeArea.
        /// The screen preview tool sets it to simulate iPhone models; null = use the real device value.
        /// </summary>
        public static Rect? SafeAreaOverride;

        Rect _appliedSafe;

        void Update()
        {
            if (_safeRoot != null && CurrentSafeArea() != _appliedSafe) ApplySafeArea();   // rotation, Simulator, resize
        }

        static Rect CurrentSafeArea()
        {
            if (SafeAreaOverride.HasValue) return SafeAreaOverride.Value;
            var sa = Screen.safeArea;
            if (Screen.width <= 0 || Screen.height <= 0) return new Rect(0, 0, 1, 1);
            return new Rect(sa.xMin / Screen.width, sa.yMin / Screen.height, sa.width / Screen.width, sa.height / Screen.height);
        }

        public void ApplySafeArea()
        {
            _appliedSafe = CurrentSafeArea();
            _safeRoot.anchorMin = _appliedSafe.min;
            _safeRoot.anchorMax = _appliedSafe.max;
        }
    }
}
