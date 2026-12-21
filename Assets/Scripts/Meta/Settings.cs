namespace CardArrows.Meta
{
    /// <summary>Player settings (GDD 13). Saved through ISaveService. All switches are on by default.</summary>
    public sealed class Settings
    {
        public static readonly string[] Languages = { "en", "az" };

        readonly ISaveService _save;
        public Settings(ISaveService save) { _save = save; }

        public bool Music { get { return Get("music"); } set { Set("music", value); } }
        public bool Sound { get { return Get("sound"); } set { Set("sound", value); } }
        public bool Vibration { get { return Get("vibration"); } set { Set("vibration", value); } }
        /// <summary>Yellow glow on cards that can be taken. Off = "hard mode" (GDD 2.7).</summary>
        public bool Highlight { get { return Get("highlight"); } set { Set("highlight", value); } }

        /// <summary>Chosen language code, or empty to follow the device language.</summary>
        public string Language
        {
            get { return _save.GetString("settings.language", ""); }
            set { _save.SetString("settings.language", value ?? ""); _save.Flush(); }
        }

        bool Get(string key) { return _save.GetInt("settings." + key, 1) != 0; }
        void Set(string key, bool v) { _save.SetInt("settings." + key, v ? 1 : 0); _save.Flush(); }
    }
}
