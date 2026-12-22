using UnityEngine;
using UnityEngine.UI;

namespace CardArrows.UI
{
    /// <summary>Lets an image shine softly: its opacity goes up and down.</summary>
    [RequireComponent(typeof(Image))]
    public sealed class Pulse : MonoBehaviour
    {
        const float Min = 0.25f, Max = 0.75f, Speed = 3f;
        Image _image;

        void Awake() { _image = GetComponent<Image>(); }

        void Update()
        {
            var c = _image.color;
            c.a = Mathf.Lerp(Min, Max, 0.5f + 0.5f * Mathf.Sin(Time.unscaledTime * Speed));
            _image.color = c;
        }
    }
}
