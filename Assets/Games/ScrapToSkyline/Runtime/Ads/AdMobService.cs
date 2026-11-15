using System;
using Games.ScrapToSkyline.Analytics;
using GoogleMobileAds.Api;
using GoogleMobileAds.Ump.Api;
using Studio.Core.Ads;
using UnityEngine;

namespace Games.ScrapToSkyline.Ads
{
    /// <summary>
    /// Production AdMob integration implementing vendor-independent IAdsService.
    /// Enforces Google UMP consent at startup, session quiet-period & cooldown rules,
    /// and guarantees exact-once reward callbacks without blocking gameplay.
    /// </summary>
    public sealed class AdMobService : IAdsService
    {
        private readonly AdMobSettings _settings;
        private readonly Func<float> _timeProvider;

        private bool _isInitialized;
        private bool _isLoadingRewarded;
        private bool _isLoadingInterstitial;
        private RewardedAd _rewardedAd;
        private InterstitialAd _interstitialAd;

        private float _sessionStartTime;
        private float _lastInterstitialTime = -9999f;
        private int _completedSitesCount;
        private bool _isRemoveAdsActive;

        // Test/simulation controls for deterministic test coverage
        private bool _simulatedMode;
        private bool _simulatedRewardEarned = true;
        private bool _simulatedShowSuccess = true;
        private bool _simulatedRewardedReady = false;
        private bool _simulatedInterstitialReady = false;

        public event Action<string> OnRewardEarned;
        public event Action<string> OnAdClosed;
        public event Action<string, string> OnAdFailed;

        public AdMobSettings Settings => _settings;
        public bool IsReady => _isInitialized || _simulatedMode;

        public bool IsRewardedAdReady
        {
            get
            {
                if (_simulatedMode) return _simulatedRewardedReady;
                return _rewardedAd != null && _rewardedAd.CanShowAd();
            }
        }

        public bool IsInterstitialAdReady
        {
            get
            {
                if (_isRemoveAdsActive) return false;
                if (_simulatedMode) return _simulatedInterstitialReady;
                return _interstitialAd != null && _interstitialAd.CanShowAd();
            }
        }

        public bool IsRemoveAdsActive
        {
            get => _isRemoveAdsActive;
            set => _isRemoveAdsActive = value;
        }

        public float CurrentTime => _timeProvider != null ? _timeProvider() : Time.unscaledTime;
        public float SessionDuration => CurrentTime - _sessionStartTime;
        public float TimeSinceLastInterstitial => CurrentTime - _lastInterstitialTime;
        public int CompletedSitesCount => _completedSitesCount;

        public AdMobService(AdMobSettings settings = null, Func<float> timeProvider = null)
        {
            _settings = settings ?? AdMobSettings.Default;
            _timeProvider = timeProvider;
            _sessionStartTime = CurrentTime;

            if (_settings.requestUmpConsentOnStartup && !_simulatedMode)
            {
                RequestUmpConsentAndInitialize();
            }
            else
            {
                InitializeMobileAds();
            }
        }

        #region Initialization & UMP Consent

        private static void SafeLog(string message)
        {
            try { Debug.LogWarning(message); } catch { }
        }

        /// <summary>
        /// Requests Google UMP consent at startup, then initializes MobileAds if permitted.
        /// </summary>
        public void RequestUmpConsentAndInitialize(Action onConsentComplete = null)
        {
            try
            {
                var request = new ConsentRequestParameters
                {
                    TagForUnderAgeOfConsent = false
                };

                ConsentInformation.Update(request, (FormError updateError) =>
                {
                    if (updateError != null)
                    {
                        SafeLog($"[AdMobService] UMP Consent Update Warning: {updateError.ErrorCode} - {updateError.Message}");
                    }

                    ConsentForm.LoadAndShowConsentFormIfRequired((FormError formError) =>
                    {
                        if (formError != null)
                        {
                            SafeLog($"[AdMobService] UMP Consent Form Warning: {formError.ErrorCode} - {formError.Message}");
                        }

                        if (ConsentInformation.CanRequestAds())
                        {
                            InitializeMobileAds();
                        }
                        onConsentComplete?.Invoke();
                    });
                });
            }
            catch (Exception ex)
            {
                SafeLog($"[AdMobService] UMP initialization exception (continuing gameplay): {ex.Message}");
                InitializeMobileAds();
                onConsentComplete?.Invoke();
            }
        }

        private void InitializeMobileAds()
        {
            if (_simulatedMode)
            {
                _isInitialized = true;
                return;
            }

            try
            {
                // Reward/close callbacks touch Unity objects and saves: deliver them on the main thread.
                MobileAds.RaiseAdEventsOnUnityMainThread = true;
                MobileAds.Initialize((InitializationStatus initStatus) =>
                {
                    _isInitialized = true;
                    LoadRewardedAd();
                    LoadInterstitialAd();
                });
            }
            catch (Exception ex)
            {
                SafeLog($"[AdMobService] MobileAds.Initialize warning: {ex.Message}");
                _isInitialized = true;
            }
        }

        #endregion

        #region Rewarded Ads

        public bool IsRewardedReady(string placementId = null) => IsRewardedAdReady;

        public void LoadRewardedAd()
        {
            if (_simulatedMode || _isLoadingRewarded) return;
            if (string.IsNullOrEmpty(_settings?.RewardedAdUnitId)) return;

            if (_rewardedAd != null)
            {
                _rewardedAd.Destroy();
                _rewardedAd = null;
            }

            _isLoadingRewarded = true;
            try
            {
                var adRequest = new AdRequest();
                RewardedAd.Load(_settings.RewardedAdUnitId, adRequest, (RewardedAd ad, LoadAdError error) =>
                {
                    _isLoadingRewarded = false;
                    if (error != null || ad == null)
                    {
                        SafeLog($"[AdMobService] Rewarded ad load failed: {error?.GetMessage()}");
                        return;
                    }
                    _rewardedAd = ad;
                });
            }
            catch (Exception ex)
            {
                _isLoadingRewarded = false;
                SafeLog($"[AdMobService] RewardedAd.Load exception: {ex.Message}");
            }
        }

        /// <summary>
        /// Shows a rewarded ad. Rewards are delivered only on the reward callback, exactly once.
        /// If closed early or ad fails, callback resolves without reward and gameplay continues.
        /// </summary>
        public void ShowRewarded(string placementId, Action<AdShowResult> onResult)
        {
            if (_simulatedMode)
            {
                HandleSimulatedRewarded(placementId, onResult);
                return;
            }

            if (!IsRewardedAdReady)
            {
                OnAdFailed?.Invoke(placementId, "rewarded_not_ready");
                onResult?.Invoke(AdShowResult.Unavailable);
                LoadRewardedAd();
                return;
            }

            var ad = _rewardedAd;
            _rewardedAd = null;

            bool rewardEarned = false;
            bool callbackInvoked = false;

            void CompleteOnce(AdShowResult result)
            {
                if (callbackInvoked) return;
                callbackInvoked = true;
                try { ad?.Destroy(); } catch { }
                LoadRewardedAd();
                onResult?.Invoke(result);
            }

            ad.OnAdFullScreenContentClosed += () =>
            {
                OnAdClosed?.Invoke(placementId);
                CompleteOnce(rewardEarned ? AdShowResult.RewardEarned : AdShowResult.ClosedWithoutReward);
            };

            ad.OnAdFullScreenContentFailed += (AdError error) =>
            {
                string msg = error?.GetMessage() ?? "show_failed";
                OnAdFailed?.Invoke(placementId, msg);
                CompleteOnce(AdShowResult.Failed);
            };

            try
            {
                AnalyticsService.AdRewardedShown(placementId);
                ad.Show((Reward reward) =>
                {
                    rewardEarned = true;
                    OnRewardEarned?.Invoke(placementId);
                    AnalyticsService.AdRewardedComplete(placementId);
                });
            }
            catch (Exception ex)
            {
                OnAdFailed?.Invoke(placementId, ex.Message);
                CompleteOnce(AdShowResult.Failed);
            }
        }

        public void ShowRewarded(string placementId, Action<bool> onRewardEarned)
        {
            ShowRewarded(placementId, (AdShowResult result) =>
            {
                onRewardEarned?.Invoke(result == AdShowResult.RewardEarned);
            });
        }

        private void HandleSimulatedRewarded(string placementId, Action<AdShowResult> onResult)
        {
            if (!_simulatedRewardedReady)
            {
                OnAdFailed?.Invoke(placementId, "simulated_not_ready");
                onResult?.Invoke(AdShowResult.Unavailable);
                return;
            }

            if (!_simulatedShowSuccess)
            {
                OnAdFailed?.Invoke(placementId, "simulated_failed");
                onResult?.Invoke(AdShowResult.Failed);
                return;
            }

            AnalyticsService.AdRewardedShown(placementId);
            if (_simulatedRewardEarned)
            {
                OnRewardEarned?.Invoke(placementId);
                AnalyticsService.AdRewardedComplete(placementId);
                OnAdClosed?.Invoke(placementId);
                onResult?.Invoke(AdShowResult.RewardEarned);
            }
            else
            {
                OnAdClosed?.Invoke(placementId);
                onResult?.Invoke(AdShowResult.ClosedWithoutReward);
            }
        }

        #endregion

        #region Interstitial Ads

        public bool IsInterstitialReady(string placementId = null) => IsInterstitialAdReady;

        public void LoadInterstitialAd()
        {
            if (_simulatedMode || _isLoadingInterstitial) return;
            if (string.IsNullOrEmpty(_settings?.InterstitialAdUnitId)) return;

            if (_interstitialAd != null)
            {
                _interstitialAd.Destroy();
                _interstitialAd = null;
            }

            _isLoadingInterstitial = true;
            try
            {
                var adRequest = new AdRequest();
                InterstitialAd.Load(_settings.InterstitialAdUnitId, adRequest, (InterstitialAd ad, LoadAdError error) =>
                {
                    _isLoadingInterstitial = false;
                    if (error != null || ad == null)
                    {
                        SafeLog($"[AdMobService] Interstitial ad load failed: {error?.GetMessage()}");
                        return;
                    }
                    _interstitialAd = ad;
                });
            }
            catch (Exception ex)
            {
                _isLoadingInterstitial = false;
                SafeLog($"[AdMobService] InterstitialAd.Load exception: {ex.Message}");
            }
        }

        /// <summary>
        /// Checks whether timing rules allow showing an interstitial right now:
        /// 1. Never in the first 3 minutes of a session.
        /// 2. At least 2 minutes apart.
        /// 3. Ad inventory is ready.
        /// </summary>
        public bool CanShowInterstitial()
        {
            if (_isRemoveAdsActive)
            {
                return false;
            }

            if (SessionDuration < _settings.initialSessionQuietPeriodSeconds)
            {
                return false;
            }

            if (TimeSinceLastInterstitial < _settings.interstitialCooldownSeconds)
            {
                return false;
            }

            return IsInterstitialAdReady;
        }

        /// <summary>
        /// Shows an interstitial if timing rules and inventory permit.
        /// If closed early or fails, completes with false and gameplay continues immediately.
        /// </summary>
        public void ShowInterstitial(string placementId, Action<bool> onComplete = null)
        {
            if (!CanShowInterstitial())
            {
                OnAdFailed?.Invoke(placementId, "interstitial_suppressed_by_timing_or_unready");
                onComplete?.Invoke(false);
                return;
            }

            _lastInterstitialTime = CurrentTime;

            if (_simulatedMode)
            {
                if (_simulatedShowSuccess)
                {
                    AnalyticsService.InterstitialShown();
                    OnAdClosed?.Invoke(placementId);
                    onComplete?.Invoke(true);
                }
                else
                {
                    OnAdFailed?.Invoke(placementId, "simulated_interstitial_failed");
                    onComplete?.Invoke(false);
                }
                return;
            }

            var ad = _interstitialAd;
            _interstitialAd = null;

            bool callbackInvoked = false;
            void CompleteOnce(bool success)
            {
                if (callbackInvoked) return;
                callbackInvoked = true;
                try { ad?.Destroy(); } catch { }
                LoadInterstitialAd();
                onComplete?.Invoke(success);
            }

            ad.OnAdFullScreenContentClosed += () =>
            {
                OnAdClosed?.Invoke(placementId);
                CompleteOnce(true);
            };

            ad.OnAdFullScreenContentFailed += (AdError error) =>
            {
                string msg = error?.GetMessage() ?? "interstitial_failed";
                OnAdFailed?.Invoke(placementId, msg);
                CompleteOnce(false);
            };

            try
            {
                AnalyticsService.InterstitialShown();
                ad.Show();
            }
            catch (Exception ex)
            {
                OnAdFailed?.Invoke(placementId, ex.Message);
                CompleteOnce(false);
            }
        }

        /// <summary>
        /// Called when a zone is unlocked. Shows interstitial if timing rules permit.
        /// </summary>
        public bool NotifyZoneUnlocked(Action<bool> onComplete = null)
        {
            if (!_settings.showInterstitialOnZoneUnlock) return false;
            if (!CanShowInterstitial()) return false;
            ShowInterstitial("interstitial_zone_unlock", onComplete);
            return true;
        }

        /// <summary>
        /// Called when any site is completed. Triggers interstitial every 3rd completed site if timing rules permit.
        /// </summary>
        public bool NotifySiteCompleted(Action<bool> onComplete = null)
        {
            _completedSitesCount++;
            if (_completedSitesCount % _settings.completedSitesPerInterstitial != 0)
            {
                return false;
            }
            if (!CanShowInterstitial()) return false;
            ShowInterstitial("interstitial_site_milestone", onComplete);
            return true;
        }

        #endregion

        #region Simulation & Testing Hooks

        public void SetSimulatedMode(bool enabled, bool simulateRewardedReady = true, bool simulateInterstitialReady = true,
            bool simulateRewardEarned = true, bool simulateShowSuccess = true)
        {
            _simulatedMode = enabled;
            _simulatedRewardedReady = simulateRewardedReady;
            _simulatedInterstitialReady = simulateInterstitialReady;
            _simulatedRewardEarned = simulateRewardEarned;
            _simulatedShowSuccess = simulateShowSuccess;
        }

        public void SetSimulatedRewardedReady(bool ready) => _simulatedRewardedReady = ready;
        public void SetSimulatedInterstitialReady(bool ready) => _simulatedInterstitialReady = ready;
        public void ResetTiming(float sessionStartTime, float lastInterstitialTime = -9999f)
        {
            _sessionStartTime = sessionStartTime;
            _lastInterstitialTime = lastInterstitialTime;
        }

        #endregion
    }
}
