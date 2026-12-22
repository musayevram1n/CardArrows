using System;

namespace CardArrows.Services
{
    /// <summary>Stand-in until the ad SDK is added (M3): shows nothing and gives the reward at once.</summary>
    public sealed class InstantRewardedAds : IRewardedAds
    {
        public bool IsReady { get { return true; } }
        public void Show(string placement, Action<bool> onDone) { onDone(true); }
    }
}
