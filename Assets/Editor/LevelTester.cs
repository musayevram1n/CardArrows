#if UNITY_EDITOR
using CardArrows.Meta;
using CardArrows.Services;
using CardArrows.UI;
using UnityEditor;
using UnityEngine;
using Progress = CardArrows.Meta.Progress;

namespace CardArrows.EditorTools
{
    /// <summary>
    /// Editor-only window for playtesting: jump to any level, open all levels, put the real progress back.
    /// It is not part of the phone build.
    /// </summary>
    public sealed class LevelTester : EditorWindow
    {
        const string KeyBackup = "editor.unlocked.backup";
        const string PendingLevel = "CardArrows.LevelTester.pending";

        int _level = 19;

        [MenuItem("CardArrows/Test levels")]
        public static void Open() { GetWindow<LevelTester>("Test levels").minSize = new Vector2(240, 130); }

        void OnGUI()
        {
            var save = new PlayerPrefsSaveService();
            _level = Mathf.Clamp(EditorGUILayout.IntField("Level (1-" + Cities.TotalLevels + ")", _level), 1, Cities.TotalLevels);
            if (GUILayout.Button("Play this level", GUILayout.Height(32))) Play(_level);
            EditorGUILayout.Space();
            using (new EditorGUI.DisabledScope(IsAllOpen(save)))
                if (GUILayout.Button("Open all levels")) { OpenAll(save); Refresh(); }
            using (new EditorGUI.DisabledScope(!IsAllOpen(save)))
                if (GUILayout.Button("Back to my real progress")) { Restore(save); Refresh(); }
        }

        public static bool IsAllOpen(ISaveService save) { return save.GetInt(KeyBackup, 0) > 0; }

        /// <summary>Opens every level and remembers how far the player really was. Stars and coins stay as they are.</summary>
        public static void OpenAll(ISaveService save)
        {
            if (IsAllOpen(save)) return;
            save.SetInt(KeyBackup, new Progress(save).HighestUnlocked);
            save.SetInt(Progress.KeyUnlocked, Cities.TotalLevels);
            save.Flush();
        }

        public static void Restore(ISaveService save)
        {
            if (!IsAllOpen(save)) return;
            save.SetInt(Progress.KeyUnlocked, save.GetInt(KeyBackup, 1));
            save.DeleteKey(KeyBackup);
            save.Flush();
        }

        static void Refresh()
        {
            var app = Application.isPlaying ? FindFirstObjectByType<App>() : null;
            if (app != null) app.ShowHome();
        }

        static void Play(int level)
        {
            SessionState.SetInt(PendingLevel, level);
            if (Application.isPlaying) ShowPending();
            else EditorApplication.EnterPlaymode();
        }

        // The wanted level is kept in SessionState (it survives a script reload) and shown when the game is up.
        [InitializeOnLoadMethod]
        static void Listen()
        {
            EditorApplication.playModeStateChanged += state =>
            {
                if (state == PlayModeStateChange.EnteredPlayMode) ShowPending();
                else if (state == PlayModeStateChange.EnteredEditMode) SessionState.EraseInt(PendingLevel);
            };
        }

        static void ShowPending()
        {
            int level = SessionState.GetInt(PendingLevel, 0);
            if (level < 1) return;
            var app = FindFirstObjectByType<App>();
            if (app == null) return;
            SessionState.EraseInt(PendingLevel);
            app.ShowGame(level);
        }
    }
}
#endif
