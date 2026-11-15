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

            if (IsStarterPackPurchased && _state != null && !_state.starterPackGranted)
                GrantStarterPack();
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
                GrantStarterPack();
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
        /// Grants the Starter Pack contents exactly once per save. The grant flag is written in the
        /// same durable snapshot as the coins and helper, so restore/reboot never duplicates it.
        /// </summary>
        public bool GrantStarterPack()
        {
            if (_state == null || _state.starterPackGranted) return false;
            int coins = IapSettings != null ? IapSettings.starterPackCoins : 0;
            _pendingCoinDisplay += coins;
            QueueMutation(s =>
            {
                if (s.starterPackGranted) return false;
                s.starterPackGranted = true;
                ProgressionRules.AddCoins(s, coins);
                s.helperHires ??= new int[2];
                for (int z = 0; z < s.helperHires.Length; z++)
                    if (s.helperHires[z] < HelperBalance.MaxPerZone) { s.helperHires[z]++; break; }
                return true;
            });
            return true;
        }

        /// <summary>Legacy entry point kept for callers; the helper is part of <see cref="GrantStarterPack"/>.</summary>
        public bool TryGrantStarterPackHelper() => GrantStarterPack();
    }
}
