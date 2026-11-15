using System;
using UnityEngine;

namespace Games.ScrapToSkyline.Ads
{
    [CreateAssetMenu(fileName = "AdMobSettings", menuName = "Scrap To Skyline/AdMob Settings")]
    public sealed class AdMobSettings : ScriptableObject
    {
        [Header("Google Test App IDs")]
        [SerializeField] private string _androidAppId = "ca-app-pub-3940256099942544~3347511713";
        [SerializeField] private string _iosAppId = "ca-app-pub-3940256099942544~1458002511";

        [Header("Google Test Ad Unit IDs")]
        [SerializeField] private string _androidRewardedAdUnitId = "ca-app-pub-3940256099942544/5224354917";
        [SerializeField] private string _androidInterstitialAdUnitId = "ca-app-pub-3940256099942544/1033173712";
        [SerializeField] private string _iosRewardedAdUnitId = "ca-app-pub-3940256099942544/1712485313";
        [SerializeField] private string _iosInterstitialAdUnitId = "ca-app-pub-3940256099942544/4411468910";

        [Header("Interstitial Timing Rules")]
        [Tooltip("No interstitial during the player's very first session before this many seconds.")]
        [Min(0f)] public float firstSessionQuietPeriodSeconds = 300f;

        [Tooltip("No interstitial in later sessions before this many seconds.")]
        [Min(0f)] public float initialSessionQuietPeriodSeconds = 120f;

        [Tooltip("Minimum time between consecutive interstitials (seconds).")]
        [Min(0f)] public float interstitialCooldownSeconds = 180f;

        [Header("Offers")]
        [Tooltip("Starter Pack is offered only after this many districts are unlocked (never on first launch).")]
        [Min(1)] public int starterPackOfferAfterZones = 1;
        [Tooltip("Seconds after an eligible moment before the Starter Pack offer appears.")]
        [Min(0f)] public float starterPackOfferDelaySeconds = 4f;

        [Tooltip("Trigger interstitial check every Nth completed site.")]
        [Min(1)] public int completedSitesPerInterstitial = 3;

        [Tooltip("Trigger interstitial check after unlocking a zone.")]
        public bool showInterstitialOnZoneUnlock = true;

        [Header("Rewarded Timing & Boost Rules")]
        [Tooltip("Cooldown between free upgrade offers on the upgrade pad (seconds).")]
        [Min(0f)] public float freeUpgradeCooldownSeconds = 180f;

        [Tooltip("Duration of the rewarded speed boost (seconds).")]
        [Min(1f)] public float speedBoostDurationSeconds = 60f;

        [Tooltip("Movement speed multiplier during the speed boost.")]
        [Range(1.1f, 3f)] public float speedBoostMultiplier = 1.5f;

        [Tooltip("Offline earnings multiplier when watching rewarded ad.")]
        [Min(1f)] public float offlineEarningsMultiplier = 2f;

        [Header("Consent & Privacy (UMP)")]
        public bool requestUmpConsentOnStartup = true;
        public bool testDeviceMode = true;

        public string AndroidAppId => _androidAppId;
        public string IosAppId => _iosAppId;
        public string AndroidRewardedAdUnitId => _androidRewardedAdUnitId;
        public string AndroidInterstitialAdUnitId => _androidInterstitialAdUnitId;
        public string IosRewardedAdUnitId => _iosRewardedAdUnitId;
        public string IosInterstitialAdUnitId => _iosInterstitialAdUnitId;

        public string RewardedAdUnitId
        {
            get
            {
#if UNITY_IOS
                return !string.IsNullOrEmpty(_iosRewardedAdUnitId) ? _iosRewardedAdUnitId : _androidRewardedAdUnitId;
#else
                return _androidRewardedAdUnitId;
#endif
            }
        }

        public string InterstitialAdUnitId
        {
            get
            {
#if UNITY_IOS
                return !string.IsNullOrEmpty(_iosInterstitialAdUnitId) ? _iosInterstitialAdUnitId : _androidInterstitialAdUnitId;
#else
                return _androidInterstitialAdUnitId;
#endif
            }
        }

        public string AppId
        {
            get
            {
#if UNITY_IOS
                return !string.IsNullOrEmpty(_iosAppId) ? _iosAppId : _androidAppId;
#else
                return _androidAppId;
#endif
            }
        }

        public void InitializeDefaults()
        {
            _androidAppId = "ca-app-pub-3940256099942544~3347511713";
            _iosAppId = "ca-app-pub-3940256099942544~1458002511";
            _androidRewardedAdUnitId = "ca-app-pub-3940256099942544/5224354917";
            _androidInterstitialAdUnitId = "ca-app-pub-3940256099942544/1033173712";
            _iosRewardedAdUnitId = "ca-app-pub-3940256099942544/1712485313";
            _iosInterstitialAdUnitId = "ca-app-pub-3940256099942544/4411468910";
            firstSessionQuietPeriodSeconds = 300f;
            initialSessionQuietPeriodSeconds = 120f;
            interstitialCooldownSeconds = 180f;
            starterPackOfferAfterZones = 1;
            starterPackOfferDelaySeconds = 4f;
            completedSitesPerInterstitial = 3;
            showInterstitialOnZoneUnlock = true;
            freeUpgradeCooldownSeconds = 180f;
            speedBoostDurationSeconds = 60f;
            speedBoostMultiplier = 1.5f;
            offlineEarningsMultiplier = 2f;
            requestUmpConsentOnStartup = true;
            testDeviceMode = true;
        }

        public static AdMobSettings CreateRuntimeInstance()
        {
            try
            {
                return ScriptableObject.CreateInstance<AdMobSettings>();
            }
            catch
            {
                var instance = (AdMobSettings)System.Runtime.CompilerServices.RuntimeHelpers.GetUninitializedObject(typeof(AdMobSettings));
                instance.InitializeDefaults();
                return instance;
            }
        }

        private static AdMobSettings _cachedDefault;
        public static AdMobSettings Default
        {
            get
            {
                if (_cachedDefault == null)
                {
                    try
                    {
                        _cachedDefault = Resources.Load<AdMobSettings>("AdMobSettings");
                    }
                    catch { }

                    if (_cachedDefault == null)
                    {
                        _cachedDefault = CreateRuntimeInstance();
                    }
                }
                return _cachedDefault;
            }
        }

        public bool IsValid()
        {
            return !string.IsNullOrEmpty(_androidAppId) &&
                   !string.IsNullOrEmpty(_androidRewardedAdUnitId) &&
                   !string.IsNullOrEmpty(_androidInterstitialAdUnitId) &&
                   initialSessionQuietPeriodSeconds >= 0f &&
                   interstitialCooldownSeconds >= 0f &&
                   completedSitesPerInterstitial >= 1 &&
                   speedBoostDurationSeconds > 0f;
        }
    }
}
