#if UNITY_EDITOR
using System;
using System.IO;
using System.Text;
using CardArrows.Balance;
using CardArrows.Meta;
using CardArrows.UI;
using UnityEditor;
using UnityEngine;

namespace CardArrows.EditorTools
{
    /// <summary>
    /// Balances all levels with the bots (8 deals each), checks them and writes Assets/Resources/levels.json (GDD 3.3).
    /// Run it again after any change to the generator, the hidden luck or the bots; otherwise the game keeps the old levels.
    /// It takes 10-30 minutes. Batch mode: -executeMethod CardArrows.EditorTools.LevelBaker.Bake
    /// </summary>
    public static class LevelBaker
    {
        const string AssetPath = "Assets/Resources/" + LevelLibrary.ResourceName + ".json";

        [MenuItem("CardArrows/Bake levels.json")]
        public static void Bake()
        {
            // One core stays free, so the computer remains usable.
            var levels = Baker.BakeAll(Cities.TotalLevels, Math.Max(1, Environment.ProcessorCount - 1));
            File.WriteAllText(AssetPath, Baker.ToJson(levels), new UTF8Encoding(false));
            AssetDatabase.ImportAsset(AssetPath);
            LevelLibrary.Reload();
            Debug.Log("[CardArrows] Baked " + levels.Length + " levels into " + AssetPath + ".");
        }
    }
}
#endif
