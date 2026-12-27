using System;
using UnityEngine;

namespace CardArrows.UI
{
    /// <summary>
    /// The web pages of the game. Both addresses are in Assets/Resources/Config/links.json. They must be filled in before the release.
    /// </summary>
    [Serializable]
    public sealed class WebLinks
    {
        public string privacyPolicy = "", termsOfUse = "";

        static WebLinks _loaded;
        /// <summary>Tests and previews may replace it; null = read the file again.</summary>
        public static WebLinks Current
        {
            get
            {
                if (_loaded != null) return _loaded;
                var file = Resources.Load<TextAsset>("Config/links");
                return _loaded = file == null ? new WebLinks() : JsonUtility.FromJson<WebLinks>(file.text);
            }
            set { _loaded = value; }
        }

        /// <summary>The page is asked for in the language of the game.</summary>
        public static string InLanguage(string address, string language) { return address + (address.Contains("?") ? "&" : "?") + "lang=" + language; }

        public static void Open(string address) { if (!string.IsNullOrEmpty(address)) Application.OpenURL(InLanguage(address, Localization.Current)); }
    }
}
