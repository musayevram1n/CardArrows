using TMPro;
using UnityEngine;

namespace CardArrows.UI
{
    /// <summary>Bends a line of text along a ribbon: a letter at distance x from the middle goes down by k * x * x and turns with the curve.</summary>
    [ExecuteAlways]
    [RequireComponent(typeof(TMP_Text))]
    public sealed class CurvedText : MonoBehaviour
    {
        /// <summary>Curve in 1 / units (0.000265 per source pixel of the ribbon, divided by the scale of the ribbon).</summary>
        public float Curve;

        TMP_Text _text;

        void OnEnable()
        {
            _text = GetComponent<TMP_Text>();
            _text.OnPreRenderText += Bend;
        }

        void OnDisable() { if (_text != null) _text.OnPreRenderText -= Bend; }

        void Bend(TMP_TextInfo info)
        {
            for (int i = 0; i < info.characterCount; i++)
            {
                var c = info.characterInfo[i];
                if (!c.isVisible) continue;
                var v = info.meshInfo[c.materialReferenceIndex].vertices;
                var pivot = new Vector3((v[c.vertexIndex].x + v[c.vertexIndex + 2].x) / 2, c.baseLine, 0);
                float down = Curve * pivot.x * pivot.x, turn = Mathf.Atan(-2 * Curve * pivot.x) * Mathf.Rad2Deg;
                var rotation = Quaternion.Euler(0, 0, turn);
                for (int j = 0; j < 4; j++)
                    v[c.vertexIndex + j] = rotation * (v[c.vertexIndex + j] - pivot) + pivot + Vector3.down * down;
            }
        }
    }
}
