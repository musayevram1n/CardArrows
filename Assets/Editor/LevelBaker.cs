#if UNITY_EDITOR
using System;
using System.IO;
using System.Text;
using CardArrows.Generation;
using CardArrows.Meta;
using CardArrows.UI;
using UnityEditor;
using UnityEngine;

namespace CardArrows.EditorTools
{
    /// <summary>
    /// Creates all levels, checks each one and writes Assets/Resources/levels.json (GDD 3.3).
    /// Run it again after any change to the generator or to LevelParams; otherwise the game keeps the old levels.
    /// Batch mode: -executeMethod CardArrows.EditorTools.LevelBaker.Bake
    /// </summary>
    public static class LevelBaker
    {
        const string AssetPath = "Assets/Resources/" + LevelLibrary.ResourceName + ".json";

        [MenuItem("CardArrows/Bake levels.json")]
        public static void Bake()
        {
            int total = Cities.TotalLevels;
            var sb = new StringBuilder();
            sb.Append("{\"version\":").Append(LevelFile.CurrentVersion).Append(",\"levels\":[\n");
            for (int n = 1; n <= total; n++)
            {
                var data = LevelCodec.Encode(LevelGenerator.Generate(n));
                // Check what the game will really read, not the object in memory.
                string problem = LevelValidator.FindProblem(LevelCodec.Decode(data));
                if (problem != null) throw new InvalidOperationException("Level " + n + ": " + problem + ". levels.json was not changed.");
                sb.Append(JsonUtility.ToJson(data)).Append(n < total ? ",\n" : "\n");   // one level per line: readable diffs
            }
            sb.Append("]}\n");

            File.WriteAllText(AssetPath, sb.ToString(), new UTF8Encoding(false));
            AssetDatabase.ImportAsset(AssetPath);
            LevelLibrary.Reload();
            Debug.Log("[CardArrows] Baked " + total + " levels into " + AssetPath + ".");
        }
    }
}
#endif
