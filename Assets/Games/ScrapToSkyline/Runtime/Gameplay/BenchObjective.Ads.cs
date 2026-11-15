using System;
using Games.ScrapToSkyline.Ads;
using Games.ScrapToSkyline.Analytics;
using Studio.Core.Ads;
using UnityEngine;

namespace Games.ScrapToSkyline.Gameplay
{
    public sealed partial class BenchObjective
    {
        [SerializeField] private AdMobSettings _adSettings;
        public AdMobSettings AdSettings => _adSettings ??= AdMobSettings.Default;

        private float _sessionStartTime;
        private float _lastInterstitialTime = -9999f;
        private int _completedSitesSinceLaunch;

        // Speed boost state
        private float _speedBoostTimer;
        private bool _isSpeedBoostActive;
        public bool IsSpeedBoostActive => _isSpeedBoostActive;
        public float SpeedBoostRemainingSeconds => Mathf.Max(0f, _speedBoostTimer);

        // Free upgrade offer state
        private float _lastFreeUpgradeTime = -9999f;
        public bool CanClaimFreeUpgrade
        {
            get
            {
                var settings = AdSettings;
                float cooldown = settings != null ? settings.freeUpgradeCooldownSeconds : 180f;
                bool cooledDown = (Time.unscaledTime - _lastFreeUpgradeTime) >= cooldown;
                bool hasUpgradableTrack = false;
                if (_upgradeBalance != null)
                    foreach (CartUpgrade kind in CartUpgradeBalance.Tracks)
                        hasUpgradableTrack |= UpgradeLevel(kind) < _upgradeBalance.MaxLevelOf(kind);
                return cooledDown && hasUpgradableTrack && CanUseUpgrades && !IsSaving;
            }
        }

        public float FreeUpgradeCooldownRemaining => Mathf.Max(0f, (AdSettings?.freeUpgradeCooldownSeconds ?? 180f) - (Time.unscaledTime - _lastFreeUpgradeTime));

        private static int _sessionIndex = -1;
        /// <summary>True during the first app session ever (persisted session counter).</summary>
        public static bool IsFirstSession
        {
            get
            {
                if (_sessionIndex < 0)
                {
                    _sessionIndex = PlayerPrefs.GetInt("STS_SessionCount", 0);
                    PlayerPrefs.SetInt("STS_SessionCount", _sessionIndex + 1);
                    PlayerPrefs.Save();
                }
                return _sessionIndex == 0;
            }
        }

        public void InitAds()
        {
            _sessionStartTime = Time.unscaledTime;
            _ = IsFirstSession;
            _adsService ??= new AdMobService(AdSettings);
            InitIap();
            if (IsRemoveAdsPurchased && _adsService is AdMobService admob)
            {
                admob.IsRemoveAdsActive = true;
            }
        }

        #region Interstitial Rules

        /// <summary>
        /// Attempts to display an interstitial ad if all constraints are met:
        /// 1. Triggered only after a zone unlock or every 3rd completed site.
        /// 2. Never in the first 3 minutes of a session.
        /// 3. At least 2 minutes apart.
        /// 4. Disables completely if Remove Ads has been purchased.
        /// </summary>
        public bool TryShowInterstitial(string placementId)
        {
            if (IsRemoveAdsPurchased) return false;

            var settings = AdSettings;
            if (settings == null) return false;

            float sessionDuration = Time.unscaledTime - _sessionStartTime;
            float quiet = IsFirstSession ? Mathf.Max(settings.firstSessionQuietPeriodSeconds, settings.initialSessionQuietPeriodSeconds) : settings.initialSessionQuietPeriodSeconds;
            if (sessionDuration < quiet)
            {
                return false;
            }

            if (Time.unscaledTime - _lastInterstitialTime < settings.interstitialCooldownSeconds)
            {
                return false;
            }

            if (!AdsService.IsInterstitialAdReady)
            {
                return false;
            }

            _lastInterstitialTime = Time.unscaledTime;
            AdsService.ShowInterstitial(placementId, success => { });
            return true;
        }

        public void NotifySiteCompleted()
        {
            if (IsRemoveAdsPurchased) return;
            _completedSitesSinceLaunch++;
            int interval = AdSettings?.completedSitesPerInterstitial ?? 3;
            if (_completedSitesSinceLaunch % interval == 0)
            {
                TryShowInterstitial("interstitial_3rd_site");
            }
        }

        public void NotifyZoneUnlocked()
        {
            if (IsRemoveAdsPurchased) return;
            if (AdSettings != null && AdSettings.showInterstitialOnZoneUnlock)
            {
                TryShowInterstitial("interstitial_zone_unlock");
            }
        }

        #endregion

        #region Rewarded Speed Boost (60s)

        public void ActivateSpeedBoost(float duration = -1f, float multiplier = -1f)
        {
            var settings = AdSettings;
            float dur = duration > 0f ? duration : (settings != null ? settings.speedBoostDurationSeconds : 60f);
            float mult = multiplier > 0f ? multiplier : (settings != null ? settings.speedBoostMultiplier : 1.5f);

            _speedBoostTimer = dur;
            _isSpeedBoostActive = true;
            ApplySpeedMultiplier(mult);
            _uiManager?.UpdateSpeedBoostDisplay(true, _speedBoostTimer);
            _audioCoordinator?.OnDepositCommitted();
        }

        public void UpdateSpeedBoost(float deltaTime)
        {
            if (!_isSpeedBoostActive) return;

            _speedBoostTimer -= deltaTime;
            _uiManager?.UpdateSpeedBoostDisplay(true, _speedBoostTimer);
            if (_speedBoostTimer <= 0f)
            {
                _isSpeedBoostActive = false;
                _speedBoostTimer = 0f;
                ResetSpeedMultiplier();
                _uiManager?.UpdateSpeedBoostDisplay(false, 0f);
            }
        }

        private void ApplySpeedMultiplier(float multiplier)
        {
            if (_upgradeMotor != null && _upgradeBalance != null && _state != null)
            {
                float baseSpeed = _upgradeBalance.Value(CartUpgrade.MoveSpeed, _state.moveSpeedLevel);
                _upgradeMotor.SetMoveSpeed(baseSpeed * multiplier);
            }
        }

        private void ResetSpeedMultiplier()
        {
            if (_upgradeMotor != null && _upgradeBalance != null && _state != null)
            {
                float baseSpeed = _upgradeBalance.Value(CartUpgrade.MoveSpeed, _state.moveSpeedLevel);
                _upgradeMotor.SetMoveSpeed(baseSpeed);
            }
        }

        public bool IsRewardedAvailable(string placementId) => AdsService != null && AdsService.IsRewardedReady(placementId);

        public void RequestSpeedBoostAd(Action<bool> onCompleted = null)
        {
            if (_isSpeedBoostActive || !IsRewardedAvailable("reward_speed_boost")) { onCompleted?.Invoke(false); return; }
            AnalyticsService.AdRewardedOffer("reward_speed_boost");
            AdsService.ShowRewarded("reward_speed_boost", success =>
            {
                if (success)
                {
                    ActivateSpeedBoost();
                }
                onCompleted?.Invoke(success);
            });
        }
        #endregion

        #region Rewarded Free Upgrade

        /// <summary>Queues one free level for <paramref name="kind"/>; durable with the next save.</summary>
        public bool TryGrantFreeUpgrade(CartUpgrade kind)
        {
            if (_state == null || _upgradeBalance == null) return false;
            if (UpgradeLevel(kind) >= _upgradeBalance.MaxLevelOf(kind)) return false;
            _lastFreeUpgradeTime = Time.unscaledTime;
            UpgradeError = null;
            QueueMutation(s =>
            {
                int level = CartUpgradeBalance.GetLevel(s, kind);
                if (level >= _upgradeBalance.MaxLevelOf(kind)) return false;
                CartUpgradeBalance.SetLevel(s, kind, level + 1);
                return true;
            });
            AnalyticsService.Upgrade(kind.ToString().ToLowerInvariant(), UpgradeLevel(kind) + 1);
            return true;
        }

        public void RequestFreeUpgradeAd(CartUpgrade kind, Action<bool> onCompleted = null)
        {
            if (!CanClaimFreeUpgrade || !IsRewardedAvailable("reward_free_upgrade")) { onCompleted?.Invoke(false); return; }
            AnalyticsService.AdRewardedOffer("reward_free_upgrade");
            AdsService.ShowRewarded("reward_free_upgrade", success =>
            {
                // The official reward callback is the only grant path; one callback queues one level.
                if (success)
                {
                    TryGrantFreeUpgrade(kind);
                }
                onCompleted?.Invoke(success);
            });
        }

        #endregion
    }
}
