using System.Collections;
using CardArrows.Core;
using CardArrows.Meta;
using CardArrows.UI;
using NUnit.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace CardArrows.Tests
{
    /// <summary>Starts the app with an in-memory save before each test and removes it afterwards.</summary>
    public abstract class PlayTestBase
    {
        protected App App_;
        protected MemorySaveService Save;

        [UnitySetUp]
        public IEnumerator SetUp()
        {
            App.AutoStart = false;
            foreach (var a in Object.FindObjectsByType<App>(FindObjectsSortMode.None)) Object.Destroy(a.gameObject);
            yield return null;
            Save = new MemorySaveService();
            App_ = new GameObject("TestApp").AddComponent<App>();
            App_.Init(Save, false);
        }

        [UnityTearDown]
        public IEnumerator TearDown()
        {
            if (App_ != null) Object.Destroy(App_.gameObject);
            App.AutoStart = true;
            Stage.SafeAreaOverride = null;
            yield return null;
        }

        protected GameScreen Game { get { return (GameScreen)App_.Current; } }

        /// <summary>Opens a level without the popups that explain new things.</summary>
        protected IEnumerator OpenLevel(int level)
        {
            App_.Boosters.GrantUnlocks(level);
            App_.Progress.IsFirstTime("closed");
            App_.Progress.IsFirstTime("ice");
            App_.ShowGame(level);
            var banner = Popup(DifficultyBanner.Name);
            if (banner != null) banner.GetComponent<Button>().onClick.Invoke();
            yield return null;
        }

        // ---------- finding things ----------

        /// <summary>The first object with this name; "Name/Child" goes on from there.</summary>
        protected Transform Find(string name) { return FindIn(App_.Stage.Canvas.transform, name); }

        protected static Transform FindIn(Transform root, string name)
        {
            int slash = name.IndexOf('/');
            string first = slash < 0 ? name : name.Substring(0, slash);
            foreach (var t in root.GetComponentsInChildren<Transform>(true))
                if (t != root && t.name == first) return slash < 0 ? t : t.Find(name.Substring(slash + 1));
            return null;
        }

        /// <summary>The open popup with this name, or null.</summary>
        protected Transform Popup(string name) { return App_.Stage.Popups.Find(name); }

        /// <summary>All texts of a popup, one per line.</summary>
        protected static string AllText(Transform root)
        {
            var lines = new System.Collections.Generic.List<string>();
            foreach (var t in root.GetComponentsInChildren<TMP_Text>()) lines.Add(t.text);
            return string.Join("\n", lines);
        }

        protected string TextOf(string name) { return Find(name).GetComponentInChildren<TMP_Text>().text; }
        protected void Press(string name) { Press(App_.Stage.Canvas.transform, name); }

        protected static void Press(Transform root, string name)
        {
            var t = FindIn(root, name);
            Assert.IsNotNull(t, "no button " + name);
            t.GetComponent<Button>().onClick.Invoke();
        }

        /// <summary>Presses a button of an open popup.</summary>
        protected void PressIn(string popup, string button)
        {
            Assert.IsNotNull(Popup(popup), "popup " + popup + " is not open");
            Press(Popup(popup), button);
        }

        // ---------- playing ----------

        protected void Tap(int x, int y)
        {
            foreach (var v in Game.TappableCards())
                if (v.X == x && v.Y == y) { v.Rect.GetComponent<Button>().onClick.Invoke(); return; }
        }

        protected BoardCard FirstCard(System.Func<BoardCard, bool> test)
        {
            foreach (var v in Game.TappableCards()) if (test(v)) return v;
            return null;
        }

        protected bool CanTake(BoardCard v) { return Game.State.CanTake(v.X, v.Y); }

        /// <summary>Takes a card if one fits, otherwise draws.</summary>
        protected void MakeAMove()
        {
            var v = FirstCard(CanTake);
            if (v == null) { Press("Stock"); return; }
            Tap(v.X, v.Y);
        }

        /// <summary>Loses all lives by tapping a blocked card, and waits for the popup.</summary>
        protected IEnumerator LoseLives()
        {
            while (Game.State.Status == GameStatus.Playing)
            {
                var blocked = FirstCard(v => !Game.State.IsClear(v.X, v.Y));
                Assert.IsNotNull(blocked);
                Tap(blocked.X, blocked.Y);
            }
            yield return new WaitForSecondsRealtime(0.6f);
        }

        /// <summary>Plays the planned solution, and waits for the popup.</summary>
        protected IEnumerator Win()
        {
            foreach (var s in Game.Level.Solution)
            {
                if (s.IsDraw) { Press("Stock"); continue; }
                bool ice = Game.State.IsIce(s.X, s.Y);
                Tap(s.X, s.Y);
                if (ice) Tap(s.X, s.Y);
            }
            Assert.AreEqual(GameStatus.Won, Game.State.Status);
            yield return new WaitForSecondsRealtime(0.6f);
        }

        // ---------- places ----------

        protected static Rect WorldRect(RectTransform rt)
        {
            var c = new Vector3[4];
            rt.GetWorldCorners(c);
            return Rect.MinMaxRect(Mathf.Min(c[0].x, c[2].x), Mathf.Min(c[0].y, c[2].y), Mathf.Max(c[0].x, c[2].x), Mathf.Max(c[0].y, c[2].y));
        }
    }
}
