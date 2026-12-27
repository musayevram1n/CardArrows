using System.Collections.Generic;
using System.IO;
using CardArrows.Meta;
using NUnit.Framework;
using UnityEngine;

namespace CardArrows.Tests
{
    /// <summary>Every language file must have the same texts as English with all their plural forms, and no empty ones.</summary>
    public class LocalizationFilesTests
    {
        [System.Serializable] class Entry { public string key; public string value; }
        [System.Serializable] class Table { public Entry[] entries; }

        static Dictionary<string, string> Read(string lang)
        {
            string path = Path.Combine(Application.dataPath, "Resources", "Localization", lang + ".json");
            var t = JsonUtility.FromJson<Table>(File.ReadAllText(path));
            var d = new Dictionary<string, string>();
            foreach (var e in t.entries)
            {
                Assert.IsFalse(d.ContainsKey(e.key), lang + ": duplicate key " + e.key);
                Assert.IsFalse(string.IsNullOrEmpty(e.value), lang + ": empty text for " + e.key);
                d[e.key] = e.value;
            }
            return d;
        }

        static readonly string[] Languages = { "en", "de", "fr", "es", "pt-BR", "it", "ru", "tr", "ja", "ko", "az" };
        static readonly string[] Forms = { ".one", ".few", ".many", ".other" };

        /// <summary>Key without its plural form, or the key itself.</summary>
        static string Family(string key, out string form)
        {
            foreach (var f in Forms) if (key.EndsWith(f)) { form = f; return key.Substring(0, key.Length - f.Length); }
            form = null;
            return key;
        }

        [Test]
        public void EveryLanguageHasTheSameTexts([ValueSource("Languages")] string lang)
        {
            var english = new HashSet<string>(); var own = new HashSet<string>();
            string form;
            foreach (var k in Read("en").Keys) english.Add(Family(k, out form));
            var table = Read(lang);
            foreach (var k in table.Keys)
            {
                string family = Family(k, out form);
                own.Add(family);
                if (form == null) continue;
                for (int n = 0; n < 130; n++)
                    Assert.IsTrue(table.ContainsKey(family + "." + Plurals.FormOf(lang, n)), lang + " has no form of " + family + " for " + n);
            }
            foreach (var k in english) Assert.IsTrue(own.Contains(k), lang + " is missing " + k);
            foreach (var k in own) Assert.IsTrue(english.Contains(k), "en is missing " + k);
        }

        [Test]
        public void EveryLanguageUsesTheSameNumbers([ValueSource("Languages")] string lang)
        {
            var en = Read("en");
            string form;
            foreach (var kv in Read(lang))
            {
                string source = kv.Key;
                if (!en.ContainsKey(source)) source = Family(source, out form) + ".other";
                for (int i = 0; i < 4; i++)
                    Assert.AreEqual(en[source].Contains("{" + i + "}"), kv.Value.Contains("{" + i + "}"), lang + " " + kv.Key + ": number {" + i + "}");
            }
        }

        /// <summary>Every key written in the code of the interface has a text.</summary>
        [Test]
        public void EveryKeyInTheCodeExists()
        {
            var en = Read("en");
            var families = new HashSet<string>();
            string form;
            foreach (var k in en.Keys) { families.Add(k); families.Add(Family(k, out form)); }
            foreach (var file in Directory.GetFiles(Path.Combine(Application.dataPath, "Scripts", "UI"), "*.cs", SearchOption.AllDirectories))
                foreach (System.Text.RegularExpressions.Match m in System.Text.RegularExpressions.Regex.Matches(File.ReadAllText(file), "\"([a-z]+\\.[a-z0-9_]*[a-z0-9])\""))
                    Assert.IsTrue(families.Contains(m.Groups[1].Value), Path.GetFileName(file) + ": no text for " + m.Groups[1].Value);
        }
    }
}
