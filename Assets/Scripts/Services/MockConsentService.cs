using System;
using UnityEngine;

namespace CardArrows.Services
{
    /// <summary>Stand-in until Google UMP is added (M6). In the Editor the menu CardArrows > Mock switches the row "Ad choices" and the tracking question on.</summary>
    public sealed class MockConsentService : IConsentService
    {
        public const string EditorSwitch = "CardArrows.MockPrivacyOptions", TrackingSwitch = "CardArrows.MockTracking";

        bool? _required, _tracking;
        bool _asked;
        /// <summary>Tests and previews set it; otherwise the switch of the Editor menu decides.</summary>
        public bool PrivacyOptionsRequired
        {
            get { return _required ?? IsOn(EditorSwitch); }
            set { _required = value; }
        }

        /// <summary>Off by default: there is no question of Apple without the real SDK.</summary>
        public bool TrackingQuestionOpen
        {
            get { return !_asked && (_tracking ?? IsOn(TrackingSwitch)); }
            set { _tracking = value; }
        }

        public void AskTracking(Action onDone)
        {
            _asked = true;
            Debug.Log("[CardArrows] Apple's tracking question would open here (M6).");
            onDone();
        }

        static bool IsOn(string key)
        {
#if UNITY_EDITOR
            return UnityEditor.EditorPrefs.GetBool(key, false);
#else
            return false;
#endif
        }

        public bool CanRequestAds { get { return true; } }

        public void ShowPrivacyOptions(Action onDone)
        {
            Debug.Log("[CardArrows] Google's consent form would open here (M6).");
            if (onDone != null) onDone();
        }
    }
}
