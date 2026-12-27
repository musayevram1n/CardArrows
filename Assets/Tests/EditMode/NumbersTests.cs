using CardArrows.Meta;
using NUnit.Framework;

namespace CardArrows.Tests
{
    public class NumbersTests
    {
        [Test]
        public void ThousandsAreSeparatedTheWayOfTheLanguage()
        {
            Assert.AreEqual("1\u00a0268", Numbers.Format(1268, "az"));
            Assert.AreEqual("1\u00a0268", Numbers.Format(1268, "ru"));
            Assert.AreEqual("1,268", Numbers.Format(1268, "en"));
            Assert.AreEqual("1.268", Numbers.Format(1268, "de"));
            Assert.AreEqual("1268", Numbers.Format(1268, "es"));
            Assert.AreEqual("12.345", Numbers.Format(12345, "es"));
            Assert.AreEqual("1,234,567", Numbers.Format(1234567, "ja"));
            Assert.AreEqual("999", Numbers.Format(999, "az"));
            Assert.AreEqual("0", Numbers.Format(0, "de"));
        }
    }
}
