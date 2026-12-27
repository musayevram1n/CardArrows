using CardArrows.Meta;
using NUnit.Framework;

namespace CardArrows.Tests
{
    public class PluralsTests
    {
        [TestCase(1, "one")] [TestCase(2, "few")] [TestCase(4, "few")] [TestCase(5, "many")] [TestCase(0, "many")]
        [TestCase(11, "many")] [TestCase(12, "many")] [TestCase(14, "many")] [TestCase(21, "one")] [TestCase(22, "few")]
        [TestCase(111, "many")] [TestCase(101, "one")]
        public void Russian(int n, string form) { Assert.AreEqual(form, Plurals.FormOf("ru", n)); }

        [TestCase("en", 0, "other")] [TestCase("en", 1, "one")] [TestCase("de", 2, "other")] [TestCase("es", 1, "one")] [TestCase("it", 21, "other")]
        [TestCase("fr", 0, "one")] [TestCase("fr", 1, "one")] [TestCase("fr", 2, "other")] [TestCase("pt-BR", 1, "one")]
        [TestCase("az", 1, "other")] [TestCase("tr", 1, "other")] [TestCase("ja", 1, "other")] [TestCase("ko", 1, "other")]
        public void OtherLanguages(string language, int n, string form) { Assert.AreEqual(form, Plurals.FormOf(language, n)); }
    }
}
