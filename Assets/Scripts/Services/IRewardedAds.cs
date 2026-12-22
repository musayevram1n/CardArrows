using System;

namespace CardArrows.Services
{
    /// <summary>Voluntary ads with a reward (GDD 6.3, 7.1). The game knows only this interface; the ad SDK comes with M3.</summary>
    public interface IRewardedAds
    {
        /// <summary>False when no ad is loaded (for example offline): the ad button is then not shown.</summary>
        bool IsReady { get; }

        /// <summary>Shows an ad, then calls onDone: true = watched to the end, give the reward.</summary>
        void Show(string placement, Action<bool> onDone);
    }
}
