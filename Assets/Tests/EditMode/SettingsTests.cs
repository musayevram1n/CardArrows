using CardArrows.Meta;
using NUnit.Framework;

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
    }
}
