using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace CardArrows.UI
{
    /// <summary>Less colourful and darker pictures (CSS: saturate and brightness): inactive tabs, cards that do not matter now.</summary>
    public static class Faded
    {
        static readonly Dictionary<float, Material> Cache = new Dictionary<float, Material>();
        static readonly int Saturation = Shader.PropertyToID("_Saturation");

        /// <param name="saturation">1 = as it is, 0 = grey.</param>
        /// <param name="brightness">1 = as it is, 0 = black.</param>
        public static void Apply(Graphic g, float saturation, float brightness)
        {
            Material m;
            if (!Cache.TryGetValue(saturation, out m) || m == null)
            {
                m = new Material(Resources.Load<Shader>("Shaders/UiSaturation")) { hideFlags = HideFlags.DontSave };
                m.SetFloat(Saturation, saturation);
                Cache[saturation] = m;
            }
            g.material = m;
            g.color = new Color(g.color.r * brightness, g.color.g * brightness, g.color.b * brightness, g.color.a);
        }
    }
}
