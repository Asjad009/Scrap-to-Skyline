using System;
using Games.ScrapToSkyline.Ads;
using Games.ScrapToSkyline.Analytics;
using Games.ScrapToSkyline.Iap;
using Studio.Core.Iap;
using UnityEngine;

namespace Games.ScrapToSkyline.Gameplay
{
    public sealed partial class BenchObjective
    {
        [SerializeField] private IapSettings _iapSettings;
        public IapSettings IapSettings => _iapSettings ??= IapSettings.Default;

        private IIapService _iapService;
        private IapSave _iapSave;

        public IIapService IapService
        {
            get => _iapService ??= new IapService(IapSettings, _iapSave ??= new IapSave());
            internal set => _iapService = value;
        }

        public bool IsRemoveAdsPurchased => IapService != null && IapService.HasPurchased(IapSettings?.RemoveAdsProductId ?? IapSettings.DefaultRemoveAdsId);
        public bool IsStarterPackPurchased => IapService != null && IapService.HasPurchased(IapSettings?.StarterPackProductId ?? IapSettings.DefaultStarterPackId);

        public void InitIap()
        {
            _iapSave ??= new IapSave();
            _iapService ??= new IapService(IapSettings, _iapSave);

            _iapService.OnPurchaseCompleted += HandleIapPurchaseCompleted;
            _iapService.OnPurchasesRestored += HandleIapRestored;

            SyncIapStateWithSystems();
        }

        private void SyncIapStateWithSystems()
        {
            if (IsRemoveAdsPurchased)
            {
                if (_adsService is AdMobService admob)
                {
                    admob.IsRemoveAdsActive = true;
                }
            }

            if (IsStarterPackPurchased && _state != null)
            {
                // Ensure starter helper is hired if player owns starter pack
                int totalHires = HelperHires(0) + HelperHires(1);
                if (totalHires == 0)
                {
                    TryGrantStarterPackHelper();
                }
            }
        }

        public void PurchaseProduct(string productId, Action<bool, string> onComplete = null)
        {
            InitIap();
            IapService.Purchase(productId, (result, id) =>
            {
                bool success = (result == IapPurchaseResult.Success);
                onComplete?.Invoke(success, id);
            });
        }

        public void RestorePurchases(Action<bool, string> onComplete = null)
        {
            InitIap();
            IapService.RestorePurchases((success, message) =>
            {
                SyncIapStateWithSystems();
                _uiManager?.RefreshSettingsStore();
                onComplete?.Invoke(success, message);
            });
        }

        private void HandleIapPurchaseCompleted(string productId)
        {
            var settings = IapSettings;
            if (settings == null) return;

            if (productId == settings.RemoveAdsProductId)
            {
                if (_adsService is AdMobService admob)
                {
                    admob.IsRemoveAdsActive = true;
                }
                Debug.Log("[BenchObjective] Remove Ads purchased: interstitials permanently disabled.");
            }
            else if (productId == settings.StarterPackProductId)
            {
                AwardCoins(settings.starterPackCoins);
                TryGrantStarterPackHelper();
                Debug.Log($"[BenchObjective] Starter Pack purchased: +{settings.starterPackCoins} coins, +1 helper granted.");
            }

            _uiManager?.RefreshSettingsStore();
        }

        private void HandleIapRestored(bool success, string message)
        {
            if (success)
            {
                SyncIapStateWithSystems();
                _uiManager?.RefreshSettingsStore();
            }
        }

        /// <summary>
        /// Grants +1 extra helper worker to the player's workforce from the Starter Pack.
        /// </summary>
        public bool TryGrantStarterPackHelper()
        {
            if (_state == null) return false;

            int targetZone = -1;
            if (HelperHires(0) < HelperBalance.MaxPerZone)
            {
                targetZone = 0;
            }
            else if (HelperHires(1) < HelperBalance.MaxPerZone)
            {
                targetZone = 1;
            }

            if (targetZone < 0) return false;

            var candidate = HelperCandidate();
            candidate.helperHires ??= new int[2];
            candidate.helperHires[targetZone] = Math.Min(HelperBalance.MaxPerZone, candidate.helperHires[targetZone] + 1);

            BeginHelperWrite(candidate, success =>
            {
                if (success)
                {
                    AnalyticsService.HelperHire();
                }
                _helpers?.Refresh();
            });

            _helpers?.Refresh();
            return true;
        }
    }
}
