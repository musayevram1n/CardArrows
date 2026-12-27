using System;
using System.Collections;
using CardArrows.Meta;
using CardArrows.Services;
using CardArrows.UI;
using NUnit.Framework;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace CardArrows.Tests
{
    /// <summary>13 daily calendar, 15 shop, 15a starter pack, 12 tracking explainer.</summary>
    public class ShopTests : PlayTestBase
    {
        static readonly DateTime Today = new DateTime(2026, 12, 26);

        void WinUpTo(int level) { for (int l = 1; l <= level; l++) App_.Progress.RecordWin(l, 1); }

        [UnityTest]
        public IEnumerator CoinsAreBoughtAndCounted()
        {
            App_.ShowShop();
            yield return null;
            int coins = App_.Progress.Coins;
            Press("Pack " + Products.Coins1200 + "/Buy");
            Assert.AreEqual(coins + 1200, App_.Progress.Coins);
            Assert.AreEqual(Numbers.Format(coins + 1200, Localization.Current), TextOf("Coins"));
        }

        [UnityTest]
        public IEnumerator TheStarterPackIsSoldOnceFromLevel15()
        {
            WinUpTo(14);
            App_.ShowShop();
            yield return null;
            Assert.IsNull(Find("Starter"));
            WinUpTo(15);
            App_.ShowShop();
            yield return null;
            int coins = App_.Progress.Coins, hints = App_.Boosters.Count(BoosterType.Hint);
            Press("Starter/Buy");
            yield return null;
            Assert.IsNull(Find("Starter"));
            Assert.IsNotNull(Find("Owned"), "No Ads came with the pack");
            Assert.AreEqual(coins + Products.StarterCoins, App_.Progress.Coins);
            Assert.AreEqual(hints + Products.StarterHints, App_.Boosters.Count(BoosterType.Hint));
        }

        [UnityTest]
        public IEnumerator TheStarterPopupComesOnceAfterLevel15()
        {
            WinUpTo(14);
            yield return OpenLevel(15);
            yield return Win();
            PressIn(WinPopup.Name, "Next");
            Assert.IsNotNull(Popup(StarterPopup.Name));
            PressIn(StarterPopup.Name, "No");
            Assert.AreEqual(16, Game.Level.Number);
            yield return OpenLevel(15);
            yield return Win();
            PressIn(WinPopup.Name, "Next");
            Assert.IsNull(Popup(StarterPopup.Name), "shown twice");
        }

        [UnityTest]
        public IEnumerator APastDayOpensForAnAd()
        {
            WinUpTo(8);
            App_.Clock = () => Today;
            App_.ShowDaily();
            yield return null;
            Assert.AreEqual(Localization.T("daily.play", 26), TextOf("Cta"));
            Assert.IsNull(Find("Day 18/Choose"), "older than seven days");
            Assert.IsNull(Find("Day 27/Choose"), "the future");
            Press("Day 22/Choose");
            Assert.AreEqual(Localization.T("daily.play_old", 22), TextOf("Cta"));
            Press("Cta");
            yield return null;
            Assert.IsInstanceOf<GameScreen>(App_.Current);
            Assert.IsFalse(App_.Daily.NeedsAd(new DateTime(2026, 12, 22), Today));
            App_.Daily.RecordSolved(Today, Today);
            App_.ShowDaily();
            Assert.IsFalse(Find("Cta").GetComponent<Button>().interactable, "today is solved");
        }

        [UnityTest]
        public IEnumerator TheCalendarShowsOnlyMonthsWithSomethingInThem()
        {
            WinUpTo(8);
            App_.Clock = () => Today;
            App_.ShowDaily();
            yield return null;
            Assert.IsFalse(Find("Before").GetComponent<Button>().interactable);
            Assert.IsFalse(Find("After").GetComponent<Button>().interactable);
            App_.Daily.RecordSolved(new DateTime(2026, 10, 3), new DateTime(2026, 10, 3));
            App_.ShowDaily();
            Press("Before");
            Press("Before");
            StringAssert.Contains(Localization.T("month.10"), TextOf("Month"));
            Assert.IsFalse(Find("Before").GetComponent<Button>().interactable);
            Assert.IsNotNull(Find("Day 3/Star"));
            Press("After");
            StringAssert.Contains(Localization.T("month.11"), TextOf("Month"));
        }

        [UnityTest]
        public IEnumerator TheTrackingExplainerComesOnceBeforeAnAd()
        {
            App_.Consent = new MockConsentService { TrackingQuestionOpen = true };
            App_.ShowHome();
            int watched = 0;
            App_.WatchAd("test", ok => watched++);
            yield return null;
            Assert.AreEqual(0, watched);
            PressIn(TrackingPopup.Name, "Continue");
            Assert.AreEqual(1, watched);
            App_.WatchAd("test", ok => watched++);
            Assert.AreEqual(2, watched);
            Assert.IsNull(Popup(TrackingPopup.Name));
        }
    }
}
