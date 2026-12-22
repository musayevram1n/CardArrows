#if UNITY_EDITOR
using System;
using System.IO;
using System.Text;
using CardArrows.Balance;
using CardArrows.Generation;
using CardArrows.UI;
using UnityEditor;
using UnityEngine;

namespace CardArrows.EditorTools
{
    /// <summary>
    /// Plays every deal of levels.json with the bots and writes docs/difficulty.md (see Assets/Scripts/Balance/README.md).
    /// Batch mode: -executeMethod CardArrows.EditorTools.BalanceReport.Export
    /// </summary>
    public static class BalanceReport
    {
        [MenuItem("CardArrows/Balance report")]
        public static void Export()
        {
            string json = File.ReadAllText("Assets/Resources/" + LevelLibrary.ResourceName + ".json");
            var report = DifficultyReport.Create(JsonUtility.FromJson<LevelFile>(json).levels, Math.Max(1, Environment.ProcessorCount - 1));
            Directory.CreateDirectory("docs");
            File.WriteAllText("docs/difficulty.md", report.Markdown, new UTF8Encoding(false));
            string result = "[CardArrows] docs/difficulty.md written. Levels outside the target: " + report.LevelsOffTarget.Count
                + ", single deals more than 5 points outside: " + report.DealsFarOff + ".";
            if (report.LevelsOffTarget.Count > 0) Debug.LogWarning(result + " Levels: " + string.Join(", ", report.LevelsOffTarget));
            else Debug.Log(result);
        }
    }
}
#endif
