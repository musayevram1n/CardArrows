using CardArrows.Meta;
using UnityEngine;

namespace CardArrows.Services
{
    /// <summary>Stores progress in Unity PlayerPrefs (on iOS: NSUserDefaults).</summary>
    public sealed class PlayerPrefsSaveService : ISaveService
    {
        public int GetInt(string key, int defaultValue) { return PlayerPrefs.GetInt(key, defaultValue); }
        public void SetInt(string key, int value) { PlayerPrefs.SetInt(key, value); }
        public string GetString(string key, string defaultValue) { return PlayerPrefs.GetString(key, defaultValue); }
        public void SetString(string key, string value) { PlayerPrefs.SetString(key, value); }
        public void DeleteKey(string key) { PlayerPrefs.DeleteKey(key); }
        public void Flush() { PlayerPrefs.Save(); }
    }
}
