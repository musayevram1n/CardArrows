using CardArrows.Meta;
using NUnit.Framework;

namespace CardArrows.Tests
{
    public class TutorialTextTests
    {
        [Test]
        public void Level3ShowsStockLessonOnlyWhenStuck()
        {
            Assert.AreEqual("msg.hint", Tutorial.MessageKey(3, true, 2));
            Assert.AreEqual("tutorial.3", Tutorial.MessageKey(3, false, 2));
            Assert.AreEqual("msg.hint", Tutorial.MessageKey(3, false, 0));
            Assert.IsFalse(Tutorial.PointAtStock(3, true, 2));
            Assert.IsTrue(Tutorial.PointAtStock(3, false, 2));
            Assert.IsFalse(Tutorial.PointAtStock(3, false, 0));
        }

        [Test]
        public void Levels1And2KeepTheirLessonAndOthersHaveNone()
        {
            Assert.AreEqual("tutorial.1", Tutorial.MessageKey(1, true, 1));
            Assert.AreEqual("tutorial.2", Tutorial.MessageKey(2, false, 1));
            Assert.IsNull(Tutorial.MessageKey(4, false, 1));
            Assert.AreEqual("streak.intro", Tutorial.MessageKey(11, true, 5));
            Assert.IsNull(Tutorial.MessageKey(12, true, 5));
            Assert.IsFalse(Tutorial.PointAtStock(2, false, 1));
        }
    }
}
