// Dev tool: writes every code-drawn icon to Logs/IconPreview/*.png so they can be checked without Play mode.
#if UNITY_EDITOR
using System;
using System.IO;
using CardArrows.UI;
using UnityEditor;
using UnityEngine;

namespace CardArrows.EditorTools
{
    public static class IconPreview
    {
        [MenuItem("CardArrows/Export icon preview")]
        public static void Export()
        {
            string dir = Path.Combine(Directory.GetCurrentDirectory(), "Logs", "IconPreview");
            Directory.CreateDirectory(dir);
            foreach (Icon icon in Enum.GetValues(typeof(Icon)))
            {
                // Icons are white; draw them dark on light grey so they are visible in any image viewer.
                var src = Icons.Get(icon).texture;
                var px = src.GetPixels32();
                for (int i = 0; i < px.Length; i++)
                {
                    byte v = (byte)(220 - px[i].a * 200 / 255);
                    px[i] = new Color32(v, v, v, 255);
                }
                var tex = new Texture2D(src.width, src.height, TextureFormat.RGBA32, false);
                tex.SetPixels32(px);
                tex.Apply();
                File.WriteAllBytes(Path.Combine(dir, icon + ".png"), tex.EncodeToPNG());
            }
            Debug.Log("[CardArrows] Icons written to " + dir);
        }
    }
}
#endif
