using System;
using UnityEngine;

namespace Games.ScrapToSkyline.Iap
{
    [CreateAssetMenu(fileName = "IapSettings", menuName = "Scrap To Skyline/IAP Settings")]
    public sealed class IapSettings : ScriptableObject
    {
        public const string DefaultRemoveAdsId = "remove_ads";
        public const string DefaultStarterPackId = "starter_pack";

        [Header("Product IDs (Google Play / App Store)")]
        [SerializeField] private string _removeAdsProductId = DefaultRemoveAdsId;
        [SerializeField] private string _starterPackProductId = DefaultStarterPackId;

        [Header("Starter Pack Configuration (Tunables)")]
        [Tooltip("Coins awarded upon purchasing the Starter Pack.")]
        [Min(1)] public int starterPackCoins = 500;

        [Tooltip("Extra helper workers unlocked by the Starter Pack.")]
        [Min(1)] public int starterPackExtraHelpers = 1;

        [Header("Store Metadata & Fallback Prices (No Fake Discounts/Timers)")]
        [SerializeField] private string _removeAdsTitle = "Remove Ads";
        [SerializeField] private string _removeAdsDescription = "Disables all interstitial ads permanently. Rewarded ads stay optional.";
        [SerializeField] private string _removeAdsDefaultPrice = "$1.99";

        [SerializeField] private string _starterPackTitle = "Starter Pack";
        [SerializeField] private string _starterPackDescription = "Get +500 Coins and +1 extra helper worker permanently!";
        [SerializeField] private string _starterPackDefaultPrice = "$2.99";

        public string RemoveAdsProductId => !string.IsNullOrEmpty(_removeAdsProductId) ? _removeAdsProductId : DefaultRemoveAdsId;
        public string StarterPackProductId => !string.IsNullOrEmpty(_starterPackProductId) ? _starterPackProductId : DefaultStarterPackId;

        public string RemoveAdsTitle => !string.IsNullOrEmpty(_removeAdsTitle) ? _removeAdsTitle : "Remove Ads";
        public string RemoveAdsDescription => !string.IsNullOrEmpty(_removeAdsDescription) ? _removeAdsDescription : "Disables all interstitial ads permanently. Rewarded ads stay optional.";
        public string RemoveAdsDefaultPrice => !string.IsNullOrEmpty(_removeAdsDefaultPrice) ? _removeAdsDefaultPrice : "$1.99";

        public string StarterPackTitle => !string.IsNullOrEmpty(_starterPackTitle) ? _starterPackTitle : "Starter Pack";
        public string StarterPackDescription => !string.IsNullOrEmpty(_starterPackDescription) ? _starterPackDescription : "Get +500 Coins and +1 extra helper worker permanently!";
        public string StarterPackDefaultPrice => !string.IsNullOrEmpty(_starterPackDefaultPrice) ? _starterPackDefaultPrice : "$2.99";

        public void InitializeDefaults()
        {
            _removeAdsProductId = DefaultRemoveAdsId;
            _starterPackProductId = DefaultStarterPackId;
            starterPackCoins = 500;
            starterPackExtraHelpers = 1;
            _removeAdsTitle = "Remove Ads";
            _removeAdsDescription = "Disables all interstitial ads permanently. Rewarded ads stay optional.";
            _removeAdsDefaultPrice = "$1.99";
            _starterPackTitle = "Starter Pack";
            _starterPackDescription = "Get +500 Coins and +1 extra helper worker permanently!";
            _starterPackDefaultPrice = "$2.99";
        }

        public static IapSettings CreateRuntimeInstance()
        {
            try
            {
                var instance = ScriptableObject.CreateInstance<IapSettings>();
                instance.InitializeDefaults();
                return instance;
            }
            catch
            {
                var instance = (IapSettings)System.Runtime.CompilerServices.RuntimeHelpers.GetUninitializedObject(typeof(IapSettings));
                instance.InitializeDefaults();
                return instance;
            }
        }

        private static IapSettings _cachedDefault;
        public static IapSettings Default
        {
            get
            {
                if (object.ReferenceEquals(_cachedDefault, null))
                {
                    try
                    {
                        _cachedDefault = Resources.Load<IapSettings>("IapSettings");
                    }
                    catch { }

                    if (object.ReferenceEquals(_cachedDefault, null))
                    {
                        _cachedDefault = CreateRuntimeInstance();
                    }
                }
                return _cachedDefault;
            }
        }

        public bool IsValid()
        {
            return !string.IsNullOrEmpty(_removeAdsProductId) &&
                   !string.IsNullOrEmpty(_starterPackProductId) &&
                   _removeAdsProductId == DefaultRemoveAdsId &&
                   _starterPackProductId == DefaultStarterPackId &&
                   starterPackCoins > 0 &&
                   starterPackExtraHelpers > 0;
        }
    }
}
