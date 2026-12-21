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

        RectTransform _safeRoot;
        RectTransform _screenRoot;
        IScreen _current;

        void Awake()
        {
            var save = new PlayerPrefsSaveService();
            Progress = new Progress(save);
            Boosters = new Boosters(Progress);
            Settings = new Settings(save);
            Localization.Load(string.IsNullOrEmpty(Settings.Language) ? Localization.LanguageFromSystem() : Settings.Language);
            BuildEventSystem();
            BuildCanvas();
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
            if (_screenRoot != null) Destroy(_screenRoot.gameObject);
            _screenRoot = UiFactory.Rect(_safeRoot, screen.GetType().Name, Vector2.zero, Vector2.one);
            _current = screen;
            screen.Build(_screenRoot);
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
            canvasGo.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvasGo.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1080, 1920);
            scaler.matchWidthOrHeight = 0.5f;

            UiFactory.Box(canvasGo.transform, "Felt", Vector2.zero, Vector2.one, Theme.Felt);

            // Safe-area root (notch, home indicator).
            _safeRoot = UiFactory.Rect(canvasGo.transform, "SafeArea", Vector2.zero, Vector2.one);
            var sa = Screen.safeArea;
            _safeRoot.anchorMin = new Vector2(sa.xMin / Screen.width, sa.yMin / Screen.height);
            _safeRoot.anchorMax = new Vector2(sa.xMax / Screen.width, sa.yMax / Screen.height);
        }
    }
}
