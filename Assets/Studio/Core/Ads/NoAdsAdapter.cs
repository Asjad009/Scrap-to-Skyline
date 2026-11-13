using System;

namespace Studio.Core.Ads
{
    /// <summary>
    /// Offline NoAds adapter for P0. Immediately reports all ad inventory as unavailable.
    /// Never blocks main-thread gameplay, completion, or replay progression.
    /// Complies with TECHNICAL_ARCHITECTURE.md (§7, §12) and MONETIZATION_PLAN.md (§4).
    /// </summary>
    public sealed class NoAdsAdapter : IAdsService
    {
        public bool IsReady => false;
        public bool IsRewardedAdReady => false;
        public bool IsInterstitialAdReady => false;

        public bool IsRewardedReady(string placementId = null) => false;
        public bool IsInterstitialReady(string placementId = null) => false;

        public event Action<string> OnRewardEarned;
        public event Action<string> OnAdClosed;
        public event Action<string, string> OnAdFailed;

        public void ShowRewarded(string placementId, Action<AdShowResult> onResult)
        {
            OnAdFailed?.Invoke(placementId, "ads_unavailable_offline");
            onResult?.Invoke(AdShowResult.Unavailable);
        }

        public void ShowRewarded(string placementId, Action<bool> onRewardEarned)
        {
            OnAdFailed?.Invoke(placementId, "ads_unavailable_offline");
            onRewardEarned?.Invoke(false);
        }

        public void ShowInterstitial(string placementId, Action<bool> onComplete = null)
        {
            OnAdFailed?.Invoke(placementId, "ads_unavailable_offline");
            onComplete?.Invoke(false);
        }
    }

    /// <summary>
    /// Service alias for NoAdsAdapter adhering to IAdsService.
    /// </summary>
    public sealed class NoAdsService : IAdsService
    {
        private readonly NoAdsAdapter _adapter = new NoAdsAdapter();

        public bool IsReady => _adapter.IsReady;
        public bool IsRewardedAdReady => _adapter.IsRewardedAdReady;
        public bool IsInterstitialAdReady => _adapter.IsInterstitialAdReady;

        public bool IsRewardedReady(string placementId = null) => _adapter.IsRewardedReady(placementId);
        public bool IsInterstitialReady(string placementId = null) => _adapter.IsInterstitialReady(placementId);

        public event Action<string> OnRewardEarned
        {
            add => _adapter.OnRewardEarned += value;
            remove => _adapter.OnRewardEarned -= value;
        }

        public event Action<string> OnAdClosed
        {
            add => _adapter.OnAdClosed += value;
            remove => _adapter.OnAdClosed -= value;
        }

        public event Action<string, string> OnAdFailed
        {
            add => _adapter.OnAdFailed += value;
            remove => _adapter.OnAdFailed -= value;
        }

        public void ShowRewarded(string placementId, Action<AdShowResult> onResult) => _adapter.ShowRewarded(placementId, onResult);
        public void ShowRewarded(string placementId, Action<bool> onRewardEarned) => _adapter.ShowRewarded(placementId, onRewardEarned);
        public void ShowInterstitial(string placementId, Action<bool> onComplete = null) => _adapter.ShowInterstitial(placementId, onComplete);
    }
}

namespace Studio.Services.Ads
{
    public enum AdShowResult
    {
        Unavailable = Studio.Core.Ads.AdShowResult.Unavailable,
        Failed = Studio.Core.Ads.AdShowResult.Failed,
        ClosedWithoutReward = Studio.Core.Ads.AdShowResult.ClosedWithoutReward,
        RewardEarned = Studio.Core.Ads.AdShowResult.RewardEarned
    }

    public interface IAdsService : Studio.Core.Ads.IAdsService { }

    public sealed class NoAdsAdapter : IAdsService
    {
        private readonly Studio.Core.Ads.NoAdsAdapter _underlying = new Studio.Core.Ads.NoAdsAdapter();

        public bool IsReady => _underlying.IsReady;
        public bool IsRewardedAdReady => _underlying.IsRewardedAdReady;
        public bool IsInterstitialAdReady => _underlying.IsInterstitialAdReady;
        public bool IsRewardedReady(string placementId = null) => _underlying.IsRewardedReady(placementId);
        public bool IsInterstitialReady(string placementId = null) => _underlying.IsInterstitialReady(placementId);

        public event Action<string> OnRewardEarned
        {
            add => _underlying.OnRewardEarned += value;
            remove => _underlying.OnRewardEarned -= value;
        }

        public event Action<string> OnAdClosed
        {
            add => _underlying.OnAdClosed += value;
            remove => _underlying.OnAdClosed -= value;
        }

        public event Action<string, string> OnAdFailed
        {
            add => _underlying.OnAdFailed += value;
            remove => _underlying.OnAdFailed -= value;
        }

        public void ShowRewarded(string placementId, Action<Studio.Core.Ads.AdShowResult> onResult) => _underlying.ShowRewarded(placementId, onResult);
        public void ShowRewarded(string placementId, Action<bool> onRewardEarned) => _underlying.ShowRewarded(placementId, onRewardEarned);
        public void ShowInterstitial(string placementId, Action<bool> onComplete = null) => _underlying.ShowInterstitial(placementId, onComplete);
    }

    public sealed class NoAdsService : IAdsService
    {
        private readonly Studio.Core.Ads.NoAdsService _underlying = new Studio.Core.Ads.NoAdsService();

        public bool IsReady => _underlying.IsReady;
        public bool IsRewardedAdReady => _underlying.IsRewardedAdReady;
        public bool IsInterstitialAdReady => _underlying.IsInterstitialAdReady;
        public bool IsRewardedReady(string placementId = null) => _underlying.IsRewardedReady(placementId);
        public bool IsInterstitialReady(string placementId = null) => _underlying.IsInterstitialReady(placementId);

        public event Action<string> OnRewardEarned
        {
            add => _underlying.OnRewardEarned += value;
            remove => _underlying.OnRewardEarned -= value;
        }

        public event Action<string> OnAdClosed
        {
            add => _underlying.OnAdClosed += value;
            remove => _underlying.OnAdClosed -= value;
        }

        public event Action<string, string> OnAdFailed
        {
            add => _underlying.OnAdFailed += value;
            remove => _underlying.OnAdFailed -= value;
        }

        public void ShowRewarded(string placementId, Action<Studio.Core.Ads.AdShowResult> onResult) => _underlying.ShowRewarded(placementId, onResult);
        public void ShowRewarded(string placementId, Action<bool> onRewardEarned) => _underlying.ShowRewarded(placementId, onRewardEarned);
        public void ShowInterstitial(string placementId, Action<bool> onComplete = null) => _underlying.ShowInterstitial(placementId, onComplete);
    }
}
