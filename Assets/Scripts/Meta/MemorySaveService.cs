using System.Collections.Generic;

namespace CardArrows.Meta
{
    /// <summary>In-memory save, for tests and the Editor.</summary>
    public sealed class MemorySaveService : ISaveService
    {
        readonly Dictionary<string, int> _ints = new Dictionary<string, int>();
        readonly Dictionary<string, string> _strings = new Dictionary<string, string>();

        public int GetInt(string key, int defaultValue) { int v; return _ints.TryGetValue(key, out v) ? v : defaultValue; }
        public void SetInt(string key, int value) { _ints[key] = value; }
        public string GetString(string key, string defaultValue) { string v; return _strings.TryGetValue(key, out v) ? v : defaultValue; }
        public void SetString(string key, string value) { _strings[key] = value; }
        public void DeleteKey(string key) { _ints.Remove(key); _strings.Remove(key); }
        public void Flush() { }
    }
}
