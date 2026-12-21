using UnityEngine;

namespace CardArrows.UI
{
    /// <summary>Creates the whole game UI from code when the scene starts, so no manual Editor setup is needed.</summary>
    public static class GameBootstrap
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Start()
        {
            if (Object.FindFirstObjectByType<GameController>() != null) return;
            new GameObject("Game", typeof(GameController));
        }
    }
}
