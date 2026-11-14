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
                bool hasUpgradableTrack = UpgradeLevel(CartUpgrade.Capacity) < CartUpgradeBalance.MaxLevel ||
                                          UpgradeLevel(CartUpgrade.MoveSpeed) < CartUpgradeBalance.MaxLevel ||
                                          UpgradeLevel(CartUpgrade.CollectSpeed) < CartUpgradeBalance.MaxLevel;
                return cooledDown && hasUpgradableTrack && CanUseUpgrades && !IsSaving;
            }
        }

        public float FreeUpgradeCooldownRemaining => Mathf.Max(0f, (AdSettings?.freeUpgradeCooldownSeconds ?? 180f) - (Time.unscaledTime - _lastFreeUpgradeTime));

        public void InitAds()
        {
            _sessionStartTime = Time.unscaledTime;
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
            if (sessionDuration < settings.initialSessionQuietPeriodSeconds)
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

        public void RequestSpeedBoostAd(Action<bool> onCompleted = null)
        {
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

        public bool TryGrantFreeUpgrade(CartUpgrade kind)
        {
            if (!CanUseUpgrades || IsSaving || Time.timeScale == 0f || _state == null) return false;
            int level = UpgradeLevel(kind);
            if (level >= CartUpgradeBalance.MaxLevel) return false;

            var candidate = JsonUtility.FromJson<BenchSnapshot>(JsonUtility.ToJson(_state));
            candidate.revision++;
            int newLevel = level + 1;
            switch (kind)
            {
                case CartUpgrade.Capacity: candidate.capacityLevel++; break;
                case CartUpgrade.MoveSpeed: candidate.moveSpeedLevel++; break;
                case CartUpgrade.CollectSpeed: candidate.collectSpeedLevel++; break;
            }
            candidate.wood = _collector.Inventory.Wood;
            candidate.metal = _collector.Inventory.Metal;
            _checkpoint = false;
            _isReplayCommitPending = _isResetCommitPending = false;
            _candidate = candidate;
            _lastFreeUpgradeTime = Time.unscaledTime;
            UpgradeError = null;
            BeginWrite(candidate);
            Refresh();
            AnalyticsService.Upgrade(kind.ToString().ToLowerInvariant(), newLevel);
            return true;
        }

        public void RequestFreeUpgradeAd(CartUpgrade kind, Action<bool> onCompleted = null)
        {
            AdsService.ShowRewarded("reward_free_upgrade", success =>
            {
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
