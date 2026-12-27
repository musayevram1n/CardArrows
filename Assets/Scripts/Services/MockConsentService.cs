using System;
using UnityEngine;

namespace CardArrows.Services
{
    /// <summary>Stand-in until Google UMP is added (M6). In the Editor the menu CardArrows > Mock switches the row "Ad choices" on.</summary>
    public sealed class MockConsentService : IConsentService
    {
        public const string EditorSwitch = "CardArrows.MockPrivacyOptions";

        bool? _required;
        /// <summary>Tests and previews set it; otherwise the switch of the Editor menu decides.</summary>
        public bool PrivacyOptionsRequired
        {
            get
            {
                if (_required.HasValue) return _required.Value;
#if UNITY_EDITOR
                return UnityEditor.EditorPrefs.GetBool(EditorSwitch, false);
#else
                return false;
#endif
            }
            set { _required = value; }
        }

        public bool CanRequestAds { get { return true; } }

        public void ShowPrivacyOptions(Action onDone)
        {
            Debug.Log("[CardArrows] Google's consent form would open here (M6).");
            if (onDone != null) onDone();
        }
    }
}
