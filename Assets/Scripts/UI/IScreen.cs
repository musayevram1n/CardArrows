using UnityEngine;

namespace CardArrows.UI
{
    /// <summary>A full-screen page. App builds it under the safe-area root and destroys it when leaving.</summary>
    public interface IScreen
    {
        void Build(RectTransform root);
    }
}
