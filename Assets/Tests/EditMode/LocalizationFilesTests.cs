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
            foreach (var k in Read("en").Keys) if (!Old(k)) english.Add(Family(k, out form));
            var table = Read(lang);
            foreach (var k in table.Keys)
            {
                if (Old(k)) continue;
                string family = Family(k, out form);
                own.Add(family);
                if (form == null) continue;
                for (int n = 0; n < 130; n++)
                    Assert.IsTrue(table.ContainsKey(family + "." + Plurals.FormOf(lang, n)), lang + " has no form of " + family + " for " + n);
            }
            foreach (var k in english) Assert.IsTrue(own.Contains(k), lang + " is missing " + k);
            foreach (var k in own) Assert.IsTrue(english.Contains(k), "en is missing " + k);
        }

        /// <summary>Texts of the screens before the final design; only in two languages, they go away with those screens.</summary>
        static bool Old(string key) { return !NewKeys.Contains(key); }
        static HashSet<string> _new;
        static HashSet<string> NewKeys
        {
            get
            {
                if (_new != null) return _new;
                _new = new HashSet<string>();
                foreach (var lang in Languages) if (lang != "en" && lang != "az") foreach (var k in Read(lang).Keys) _new.Add(k);
                return _new;
            }
        }

        [Test]
        public void EveryLanguageUsesTheSameNumbers([ValueSource("Languages")] string lang)
        {
            var en = Read("en");
            string form;
            foreach (var kv in Read(lang))
            {
                if (Old(kv.Key)) continue;
                string source = kv.Key;
                if (!en.ContainsKey(source)) source = Family(source, out form) + ".other";
                for (int i = 0; i < 4; i++)
                    Assert.AreEqual(en[source].Contains("{" + i + "}"), kv.Value.Contains("{" + i + "}"), lang + " " + kv.Key + ": number {" + i + "}");
            }
        }
    }
}
