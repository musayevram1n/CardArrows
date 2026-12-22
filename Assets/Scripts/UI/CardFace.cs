using UnityEngine;
using UnityEngine.UI;

namespace CardArrows.UI
{
    /// <summary>Keeps the rank of a card in proportion to the card: the same size for every rank, small enough for "10".</summary>
    [ExecuteAlways]
    public sealed class CardFace : MonoBehaviour
    {
        /// <summary>Font size as a share of the card width.</summary>
        public const float FontShare = 0.42f;

        Text _rank;

        public void Setup(Text rank) { _rank = rank; Apply(); }

        void OnRectTransformDimensionsChange() { Apply(); }

        void Apply()
        {
            if (_rank != null) _rank.fontSize = Mathf.Max(1, Mathf.FloorToInt(((RectTransform)transform).rect.width * FontShare));
        }
    }
}
