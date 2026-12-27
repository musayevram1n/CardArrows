using System;
using System.Collections.Generic;
using CardArrows.Meta;
using UnityEngine;

namespace CardArrows.UI
{
    /// <summary>Loads Resources/Localization/&lt;lang&gt;.json and returns text by key. Falls back to English, then to the key.</summary>
    public static class Localization
    {
        [Serializable] class Entry { public string key; public string value; }
        [Serializable] class Table { public Entry[] entries; }

        static Dictionary<string, string> _current;

        /// <summary>Code of the loaded language, e.g. "en" or "az".</summary>
        public static string Current { get; private set; }
        static Dictionary<string, string> _english;

        public static void Load(string lang)
        {
            _english = Read("en");
            _current = lang == "en" ? _english : Read(lang);
            if (_current == null) { _current = _english; lang = "en"; }
            Current = lang;
        }

        /// <summary>The language of the phone if the game has it, otherwise English.</summary>
        public static string LanguageFromSystem()
        {
            // Unity's SystemLanguage has no Azerbaijani entry, so the culture name of the system is asked as well.
            string iso = System.Globalization.CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;
            return LanguageOf(Application.systemLanguage, iso);
        }

        public static string LanguageOf(SystemLanguage system, string iso)
        {
            if (iso == "az") return "az";
            switch (system)
            {
                case SystemLanguage.German: return "de";
                case SystemLanguage.French: return "fr";
                case SystemLanguage.Spanish: return "es";
                case SystemLanguage.Portuguese: return "pt-BR";
                case SystemLanguage.Italian: return "it";
                case SystemLanguage.Russian: return "ru";
                case SystemLanguage.Turkish: return "tr";
                case SystemLanguage.Japanese: return "ja";
                case SystemLanguage.Korean: return "ko";
                default: return "en";
            }
        }

        public static string T(string key, params object[] args)
        {
            if (_current == null) Load(LanguageFromSystem());
            string s;
            if (!_current.TryGetValue(key, out s) && !_english.TryGetValue(key, out s)) s = key;
            return args.Length == 0 ? s : string.Format(s, args);
        }

        /// <summary>Text whose words change with the number n: looks for key.one, key.few, key.many or key.other.</summary>
        public static string Many(string key, int n, params object[] args)
        {
            if (_current == null) Load(LanguageFromSystem());
            string form = key + "." + Plurals.FormOf(Current, n);
            return T(_current.ContainsKey(form) ? form : key + ".other", args);
        }

        /// <summary>Name of a city; every screen gets it here.</summary>
        public static string City(int cityIndex) { return T("city." + Cities.Keys[cityIndex]); }

        static Dictionary<string, string> Read(string lang)
        {
            var asset = Resources.Load<TextAsset>("Localization/" + lang);
            if (asset == null) return null;
            var table = JsonUtility.FromJson<Table>(asset.text);
            var d = new Dictionary<string, string>();
            if (table != null && table.entries != null)
                foreach (var e in table.entries) d[e.key] = e.value;
            return d;
        }
    }
}
