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
            Assert.IsTrue(s.Music && s.Sound && s.Vibration && s.Highlight);
            Assert.AreEqual("", s.Language);
        }

        [Test]
        public void ChangesAreSaved()
        {
            var save = new MemorySaveService();
            var s = new Settings(save);
            s.Highlight = false; s.Music = false; s.Language = "az";
            var again = new Settings(save);
            Assert.IsFalse(again.Highlight);
            Assert.IsFalse(again.Music);
            Assert.IsTrue(again.Sound);
            Assert.AreEqual("az", again.Language);
        }
    }
}
