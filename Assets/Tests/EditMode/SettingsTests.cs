using CardArrows.Meta;
using NUnit.Framework;
using UnityEngine;

namespace CardArrows.Tests
{
    public class SettingsTests
    {
        [Test]
        public void EverythingIsOnByDefaultAndLanguageFollowsDevice()
        {
            var s = new Settings(new MemorySaveService());
            Assert.IsTrue(s.Music && s.Sound && s.Vibration);
            Assert.AreEqual("", s.Language);
        }

        [Test]
        public void OldHighlightSwitchIsRemovedFromTheSave()
        {
            var save = new MemorySaveService();
            save.SetInt("settings.highlight", 0);
            new Settings(save);
            Assert.AreEqual(-1, save.GetInt("settings.highlight", -1));
        }

        [Test]
        public void ChangesAreSaved()
        {
            var save = new MemorySaveService();
            var s = new Settings(save);
            s.Vibration = false; s.Music = false; s.Language = "az";
            var again = new Settings(save);
            Assert.IsFalse(again.Vibration);
            Assert.IsFalse(again.Music);
            Assert.IsTrue(again.Sound);
            Assert.AreEqual("az", again.Language);
        }

        [Test]
        public void ThePhoneDecidesTheLanguageAndEnglishIsTheRest()
        {
            Assert.AreEqual("de", UI.Localization.LanguageOf(SystemLanguage.German, "de"));
            Assert.AreEqual("pt-BR", UI.Localization.LanguageOf(SystemLanguage.Portuguese, "pt"));
            Assert.AreEqual("az", UI.Localization.LanguageOf(SystemLanguage.Unknown, "az"));
            Assert.AreEqual("en", UI.Localization.LanguageOf(SystemLanguage.Polish, "pl"));
            Assert.AreEqual(11, Settings.Languages.Length);
            foreach (var lang in Settings.Languages) Assert.IsNotNull(Resources.Load<TextAsset>("Localization/" + lang), lang);
        }
    }
}
