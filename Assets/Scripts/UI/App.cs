using System;
using CardArrows.Meta;
using CardArrows.Services;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;

namespace CardArrows.UI
{
    /// <summary>Owns the stage, the saved progress and screen navigation. Created from code by GameBootstrap.</summary>
    public sealed class App : MonoBehaviour
    {
        public Progress Progress { get; private set; }
        public Boosters Boosters { get; private set; }
        public Settings Settings { get; private set; }
        public Attempts Attempts { get; private set; }
        public Purchases Purchases { get; private set; }
        public Daily Daily { get; private set; }
        /// <summary>Tests and, from M3 on, the ad SDK can replace it.</summary>
        public IRewardedAds Ads { get; set; } = new InstantRewardedAds();
        public IConsentService Consent { get; set; } = new MockConsentService();
        public IIapService Store { get; set; }
        /// <summary>The time of the phone; previews and tests choose another day.</summary>
        public Func<DateTime> Clock { get; set; } = () => DateTime.Now;
        public DateTime Today { get { return Clock().Date; } }

        public Stage Stage { get; private set; }
        /// <summary>No level was won yet: the app starts with level 1 instead of Home (GDD 9).</summary>
        public bool IsFirstStart { get { return Progress.HighestUnlocked <= 1 && Progress.GetStars(1) == 0; } }

        /// <summary>Tests set this to false and call Init themselves with an in-memory save.</summary>
        public static bool AutoStart = true;

        public IScreen Current { get; private set; }

        void Awake() { if (AutoStart) Init(new PlayerPrefsSaveService(), true); }

        /// <summary>Sets up services and the canvas. The screen preview tool calls it with an in-memory save.</summary>
        public void Init(ISaveService save, bool showStartScreen)
        {
            Progress = new Progress(save);
            Boosters = new Boosters(Progress);
            Settings = new Settings(save);
            Attempts = new Attempts(save);
            Purchases = new Purchases(save);
            Daily = new Daily(Progress, Boosters);
            Store = new MockIapService(save);
            Localization.Load(string.IsNullOrEmpty(Settings.Language) ? Localization.LanguageFromSystem() : Settings.Language);
            BuildEventSystem();
            Stage = new Stage(transform);
            if (showStartScreen) Show(new LoadingScreen(this, OpenFirstScreen));
        }

        /// <summary>After the loading screen. GDD 9: a new player goes straight into level 1.</summary>
        void OpenFirstScreen()
        {
            if (IsFirstStart) ShowGame(1); else ShowHome();
        }

        // ---------- ads and purchases ----------

        /// <summary>Shows a rewarded ad. Before the first one the player may get our explainer and then Apple's tracking question.</summary>
        public void WatchAd(string placement, Action<bool> onDone)
        {
            if (!Consent.TrackingQuestionOpen) { Ads.Show(placement, onDone); return; }
            TrackingPopup.Show(this, () => Consent.AskTracking(() => Ads.Show(placement, onDone)));
        }

        /// <summary>Pays in the store and hands the goods over; onBought runs only after a paid purchase.</summary>
        public void Buy(string product, Action onBought)
        {
            Store.Buy(product, paid =>
            {
                if (!paid) return;
                Purchases.Deliver(product, Progress, Boosters);
                onBought();
            });
        }

        // ---------- navigation ----------

        public void ShowGame(int level) { Show(new GameScreen(this, level)); }
        /// <summary>The puzzle of a day.</summary>
        public void ShowDailyGame(DateTime day) { Show(new GameScreen(this, day)); }
        public void ShowHome() { Show(new HomeScreen(this)); }
        public void ShowMap() { Show(new MapScreen(this)); }
        public void ShowAlbum() { Show(new AlbumScreen(this)); }
        public void ShowShop() { Show(new ShopScreen(this)); }
        public void ShowDaily() { Show(new DailyScreen(this)); }
        public void ShowCityCompleted(int city) { Show(new CityCompletedScreen(this, city)); }

        /// <summary>Settings is a popup: the screen below it stays, also when the language changes.</summary>
        public void ShowSettings(Action onClose = null)
        {
            _overSettings = () => SettingsPopup.Show(this, () => { _overSettings = null; if (onClose != null) onClose(); });
            _overSettings();
        }

        Action _overSettings;   // opens Settings again after a rebuild; null while it is closed

        public void OpenTab(Tab tab)
        {
            if (tab == Tab.Shop) ShowShop(); else if (tab == Tab.Album) ShowAlbum(); else ShowHome();
        }

        public void Show(IScreen screen)
        {
            StopAllCoroutines();
            _overSettings = null;
            Stage.Clear(Stage.Backdrops);
            Stage.Clear(Stage.Shades);
            Stage.Clear(Stage.Screens);
            Stage.Clear(Stage.Popups);
            Current = screen;
            screen.Build(Kit.Fill(Stage.Screens, screen.GetType().Name));
        }

        /// <summary>Starts an animation. The preview tool draws only its end: nothing moves outside Play mode.</summary>
        public Coroutine Play(System.Collections.IEnumerator animation)
        {
            return Application.isPlaying ? StartCoroutine(animation) : null;
        }

        /// <summary>Builds the current screen again (after a change of the language or of the screen size).</summary>
        public void Rebuild()
        {
            var settings = _overSettings;
            if (Current != null) Show(Current);
            if (settings == null) return;
            Stage.Clear(Stage.Popups);
            _overSettings = settings;
            settings();
        }

        void Update()
        {
            if (Stage == null) return;
            Stage.Refresh();   // rotation, Simulator, resize
            Stage.HideBehindPopups();
        }

        void OnApplicationPause(bool paused) { if (paused) Progress.Save.Flush(); }
        void OnApplicationQuit() { Progress.Save.Flush(); }

        static void BuildEventSystem()
        {
            if (FindFirstObjectByType<EventSystem>() != null) return;
            var go = new GameObject("EventSystem", typeof(EventSystem));
            var module = go.AddComponent<InputSystemUIInputModule>();
            module.AssignDefaultActions();
        }
    }
}
