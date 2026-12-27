using UnityEngine;

namespace CardArrows.UI
{
    /// <summary>A full-screen page. App builds it on the Stage and destroys it when leaving.</summary>
    public interface IScreen
    {
        void Build(RectTransform root);
    }

    /// <summary>A screen that still uses the canvas from before the final design.</summary>
    public interface IOldScreen : IScreen { }
}
