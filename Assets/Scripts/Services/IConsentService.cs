using System;

namespace CardArrows.Services
{
    /// <summary>
    /// What the player allows for ads. The real service is Google UMP (milestone M6) with these rules: update the consent info at
    /// every app start; show Google's form just before the first ad would be needed (after level 8), never at the first launch;
    /// then our explainer (screen 12), then Apple's tracking question. If the player refused in Google's form, skip the last two.
    /// </summary>
    public interface IConsentService
    {
        /// <summary>Google wants a way to change the choice later: Settings shows the row "Ad choices".</summary>
        bool PrivacyOptionsRequired { get; }
        /// <summary>Ads may be requested only when this is true.</summary>
        bool CanRequestAds { get; }
        /// <summary>Apple's tracking question was not asked yet and may be asked now: the first ad after level 8, and no refusal in Google's form.</summary>
        bool TrackingQuestionOpen { get; }
        /// <summary>Opens Apple's question; onDone runs after any answer.</summary>
        void AskTracking(Action onDone);
        /// <summary>Opens Google's own form.</summary>
        void ShowPrivacyOptions(Action onDone);
    }
}
