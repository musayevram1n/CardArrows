using System.Collections.Generic;
using System.IO;
using NUnit.Framework;
using UnityEngine;

namespace CardArrows.Tests
{
    /// <summary>Every language file must have exactly the same keys as English, and no empty texts.</summary>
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

        [Test]
        public void AzerbaijaniHasTheSameKeysAsEnglish()
        {
            var en = Read("en");
            var az = Read("az");
            foreach (var k in en.Keys) Assert.IsTrue(az.ContainsKey(k), "az is missing " + k);
            foreach (var k in az.Keys) Assert.IsTrue(en.ContainsKey(k), "en is missing " + k);
        }
    }
}
