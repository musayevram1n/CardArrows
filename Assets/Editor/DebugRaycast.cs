// Dev tool: in Play mode, checks that every card on levels 1-20 receives taps (centre + 4 corners).
#if UNITY_EDITOR
using CardArrows.UI;
using UnityEditor;
using UnityEngine;

namespace CardArrows.EditorTools
{
    public static class DebugRaycast
    {
        [MenuItem("CardArrows/Debug raycast")]
        public static void Run()
        {
            if (!Application.isPlaying) { Debug.LogWarning("[CardArrows] Debug raycast: enter Play mode first."); return; }
            var app = Object.FindFirstObjectByType<App>();
            if (app == null) { Debug.LogWarning("[CardArrows] Debug raycast: no App in the scene."); return; }
            var back = app.Current;
            int bad = 0;
            for (int level = 1; level <= 20; level++)
            {
                app.ShowGame(level);
                Canvas.ForceUpdateCanvases();
                foreach (var p in RaycastProbe.CheckCards((GameScreen)app.Current, app.Stage.Canvas))
                {
                    Debug.LogWarning("[CardArrows] Level " + level + ": " + p);
                    bad++;
                }
            }
            if (back != null) app.Show(back);
            Debug.Log("[CardArrows] Debug raycast done: " + (bad == 0 ? "all cards receive taps." : bad + " blocked points."));
        }
    }
}
#endif
