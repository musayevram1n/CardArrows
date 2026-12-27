using System.Collections;
using CardArrows.Meta;
using CardArrows.Services;
using CardArrows.UI;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace CardArrows.Tests
{
    /// <summary>16 to 16e: switches, ad choices, links and restored purchases.</summary>
    public class SettingsPopupTests : PlayTestBase
    {
        Transform Settings_ { get { return Popup(SettingsPopup.Name); } }

        [UnityTest]
        public IEnumerator SwitchesAreSaved()
        {
            App_.ShowHome();
            App_.ShowSettings();
            yield return null;
            PressIn(SettingsPopup.Name, "Music/Switch");
            Assert.IsFalse(App_.Settings.Music);
            Assert.IsTrue(App_.Settings.Sound);
            PressIn(SettingsPopup.Name, "Close");
            Assert.IsNull(Settings_);
            Assert.IsInstanceOf<HomeScreen>(App_.Current);
        }

        [UnityTest]
        public IEnumerator AdChoicesAndLinksAppearOnlyWhenTheyWork()
        {
            App_.ShowHome();
            App_.Consent = new MockConsentService { PrivacyOptionsRequired = false };
            WebLinks.Current = new WebLinks();
            App_.ShowSettings();
            yield return null;
            Assert.IsNull(FindIn(Settings_, "AdChoices"));
            Assert.IsNull(FindIn(Settings_, "Links"), "a link without an address");
            PressIn(SettingsPopup.Name, "Close");
            App_.Consent = new MockConsentService { PrivacyOptionsRequired = true };
            WebLinks.Current = new WebLinks { privacyPolicy = "https://example.com/privacy" };
            App_.ShowSettings();
            Assert.IsNotNull(FindIn(Settings_, "AdChoices"));
            Assert.IsNotNull(FindIn(Settings_, "Privacy"));
            Assert.IsNull(FindIn(Settings_, "Terms"));
            WebLinks.Current = null;
            Assert.AreEqual("https://a.b/c?lang=pt-BR", WebLinks.InLanguage("https://a.b/c", "pt-BR"));
        }

        [UnityTest]
        public IEnumerator RestoreHasThreeAnswers()
        {
            var store = new MockIapService(new MemorySaveService()) { Offline = true };
            App_.Store = store;
            App_.ShowHome();
            App_.ShowSettings();
            yield return null;
            PressIn(SettingsPopup.Name, "Restore");
            var answer = Popup(SettingsPopup.RestoreName);
            Assert.AreEqual(Localization.T("restore.offline"), FindIn(answer, "Question").GetComponent<TMPro.TMP_Text>().text);
            store.Offline = false;
            PressIn(SettingsPopup.RestoreName, "Again");
            Assert.AreEqual(Localization.T("restore.none"), FindIn(Popup(SettingsPopup.RestoreName), "Question").GetComponent<TMPro.TMP_Text>().text);
            PressIn(SettingsPopup.RestoreName, "Ok");
            Assert.IsNotNull(Settings_);
            store.Buy(Products.Starter, ok => { });
            PressIn(SettingsPopup.Name, "Restore");
            Assert.AreEqual(Localization.T("restore.ok"), FindIn(Popup(SettingsPopup.RestoreName), "Question").GetComponent<TMPro.TMP_Text>().text);
            Assert.IsTrue(App_.Purchases.RemoveAds);
        }
    }
}
