using System;

namespace Studio.Core.Ads
{
    public enum AdShowResult
    {
        Unavailable,
        Failed,
        ClosedWithoutReward,
        RewardEarned
    }

    /// <summary>
    /// Vendor-independent contract for advertising services.
    /// Complies with TECHNICAL_ARCHITECTURE.md (§7, §12) and MONETIZATION_PLAN.md (§4).
    /// </summary>
    public interface IAdsService
    {
        bool IsReady { get; }
        bool IsRewardedAdReady { get; }
        bool IsInterstitialAdReady { get; }

        bool IsRewardedReady(string placementId = null);
        bool IsInterstitialReady(string placementId = null);

        void ShowRewarded(string placementId, Action<AdShowResult> onResult);
        void ShowRewarded(string placementId, Action<bool> onRewardEarned);
        void ShowInterstitial(string placementId, Action<bool> onComplete = null);

        event Action<string> OnRewardEarned;
        event Action<string> OnAdClosed;
        event Action<string, string> OnAdFailed;
    }
}
