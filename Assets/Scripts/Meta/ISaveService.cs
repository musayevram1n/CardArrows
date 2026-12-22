namespace CardArrows.Meta
{
    /// <summary>Simple key-value storage. The game uses PlayerPrefs; tests use MemorySaveService.</summary>
    public interface ISaveService
    {
        int GetInt(string key, int defaultValue);
        void SetInt(string key, int value);
        string GetString(string key, string defaultValue);
        void SetString(string key, string value);
        void DeleteKey(string key);
        void Flush();
    }
}
