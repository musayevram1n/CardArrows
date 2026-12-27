using UnityEngine;

namespace CardArrows.UI
{
    /// <summary>A full-screen page. App builds it on the Stage and destroys it when leaving.</summary>
    public interface IScreen
    {
        void Build(RectTransform root);
    }
}
