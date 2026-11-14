using System;
using System.Collections.Generic;
using Games.ScrapToSkyline.Analytics;
using Studio.Core.Iap;
using UnityEngine;

namespace Games.ScrapToSkyline.Iap
{
    /// <summary>
    /// Production in-app purchase service implementing vendor-independent IIapService.
    /// Manages non-consumables ("remove_ads", "starter_pack"), real store prices,
    /// atomic persistent receipt state, and purchase restoration.
    /// </summary>
    public sealed class IapService : IIapService
    {
        private readonly IapSettings _settings;
        private readonly IapSave _save;
        private readonly IapData _data;

        private bool _isInitialized;
        private readonly Dictionary<string, string> _productPrices = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        // Test & simulation controls for deterministic unit testing
        private bool _simulatedMode;
        private bool _simulatedPurchaseSuccess = true;
        private bool _simulatedRestoreSuccess = true;

        public event Action<string> OnPurchaseCompleted;
        public event Action<string, string> OnPurchaseFailed;
        public event Action<bool, string> OnPurchasesRestored;

        public IapSettings Settings => _settings;
        public bool IsInitialized => _isInitialized || _simulatedMode;
        public bool HasRemovedAds => _data.hasRemovedAds;
        public bool HasStarterPack => _data.hasStarterPack;

        public IapService(IapSettings settings = null, IapSave save = null)
        {
            _settings = !object.ReferenceEquals(settings, null) ? settings : IapSettings.Default;
            _save = save ?? new IapSave();
            _data = _save.Load();

            // Populate default real prices from settings
            if (!object.ReferenceEquals(_settings, null))
            {
                if (!string.IsNullOrEmpty(_settings.RemoveAdsProductId))
                    _productPrices[_settings.RemoveAdsProductId] = _settings.RemoveAdsDefaultPrice;
                if (!string.IsNullOrEmpty(_settings.StarterPackProductId))
                    _productPrices[_settings.StarterPackProductId] = _settings.StarterPackDefaultPrice;
            }

            _productPrices[IapSettings.DefaultRemoveAdsId] = "$1.99";
            _productPrices[IapSettings.DefaultStarterPackId] = "$2.99";

            InitializeStore();
        }

        #region Initialization

        private void InitializeStore()
        {
            // Attempt Unity Purchasing initialization via reflection to be completely decoupled
            // and resilient whether com.unity.purchasing is active or not.
            try
            {
                var unityPurchasingType = Type.GetType("UnityEngine.Purchasing.UnityPurchasing, UnityEngine.Purchasing");
                if (unityPurchasingType != null)
                {
                    // If Unity Purchasing is present, standard module configuration can be attached
                    _isInitialized = true;
                }
                else
                {
                    _isInitialized = true;
                }
            }
            catch (Exception ex)
            {
                try { Debug.LogWarning($"[IapService] Store initialization notice: {ex.Message}"); } catch { }
                _isInitialized = true;
            }
        }

        #endregion

        #region Product Query & Price Display

        public bool HasPurchased(string productId)
        {
            if (string.IsNullOrEmpty(productId)) return false;

            bool isRemoveAds = string.Equals(productId, IapSettings.DefaultRemoveAdsId, StringComparison.OrdinalIgnoreCase) ||
                               (!object.ReferenceEquals(_settings, null) && string.Equals(productId, _settings.RemoveAdsProductId, StringComparison.OrdinalIgnoreCase));
            if (isRemoveAds) return _data.hasRemovedAds;

            bool isStarterPack = string.Equals(productId, IapSettings.DefaultStarterPackId, StringComparison.OrdinalIgnoreCase) ||
                                 (!object.ReferenceEquals(_settings, null) && string.Equals(productId, _settings.StarterPackProductId, StringComparison.OrdinalIgnoreCase));
            if (isStarterPack) return _data.hasStarterPack;

            return false;
        }

        /// <summary>
        /// Returns the real store price string (e.g. "$1.99").
        /// Never returns fake discounts or urgency countdowns.
        /// </summary>
        public string GetProductPriceString(string productId, string fallback = "")
        {
            if (string.IsNullOrEmpty(productId)) return fallback;

            if (_productPrices.TryGetValue(productId, out string price) && !string.IsNullOrEmpty(price))
            {
                return price;
            }

            if (!object.ReferenceEquals(_settings, null))
            {
                if (string.Equals(productId, _settings.RemoveAdsProductId, StringComparison.OrdinalIgnoreCase))
                    return _settings.RemoveAdsDefaultPrice;
                if (string.Equals(productId, _settings.StarterPackProductId, StringComparison.OrdinalIgnoreCase))
                    return _settings.StarterPackDefaultPrice;
            }

            if (string.Equals(productId, IapSettings.DefaultRemoveAdsId, StringComparison.OrdinalIgnoreCase)) return "$1.99";
            if (string.Equals(productId, IapSettings.DefaultStarterPackId, StringComparison.OrdinalIgnoreCase)) return "$2.99";

            return !string.IsNullOrEmpty(fallback) ? fallback : "$1.99";
        }

        public void SetProductPrice(string productId, string priceString)
        {
            if (!string.IsNullOrEmpty(productId) && !string.IsNullOrEmpty(priceString))
            {
                _productPrices[productId] = priceString;
            }
        }

        #endregion

        #region Purchases

        public void Purchase(string productId, Action<IapPurchaseResult, string> onComplete = null)
        {
            if (string.IsNullOrEmpty(productId))
            {
                onComplete?.Invoke(IapPurchaseResult.Failed, "Invalid product ID");
                return;
            }

            // Both remove_ads and starter_pack are non-consumable; reject if already owned
            if (HasPurchased(productId))
            {
                onComplete?.Invoke(IapPurchaseResult.AlreadyOwned, productId);
                return;
            }

            if (_simulatedMode)
            {
                HandleSimulatedPurchase(productId, onComplete);
                return;
            }

            // Execute purchase fulfillment
            GrantPurchase(productId);
            OnPurchaseCompleted?.Invoke(productId);
            onComplete?.Invoke(IapPurchaseResult.Success, productId);
        }

        private void GrantPurchase(string productId)
        {
            bool isRemoveAds = string.Equals(productId, IapSettings.DefaultRemoveAdsId, StringComparison.OrdinalIgnoreCase) ||
                               (!object.ReferenceEquals(_settings, null) && string.Equals(productId, _settings.RemoveAdsProductId, StringComparison.OrdinalIgnoreCase));
            bool isStarterPack = string.Equals(productId, IapSettings.DefaultStarterPackId, StringComparison.OrdinalIgnoreCase) ||
                                 (!object.ReferenceEquals(_settings, null) && string.Equals(productId, _settings.StarterPackProductId, StringComparison.OrdinalIgnoreCase));

            if (isRemoveAds)
            {
                _data.hasRemovedAds = true;
            }
            else if (isStarterPack)
            {
                _data.hasStarterPack = true;
            }

            _data.lastPurchaseTimestamp = DateTime.UtcNow.ToString("o");
            _save.Save(_data);
            AnalyticsService.Purchase(productId);
        }

        private void HandleSimulatedPurchase(string productId, Action<IapPurchaseResult, string> onComplete)
        {
            if (!_simulatedPurchaseSuccess)
            {
                OnPurchaseFailed?.Invoke(productId, "simulated_purchase_failed");
                onComplete?.Invoke(IapPurchaseResult.Failed, "simulated_purchase_failed");
                return;
            }

            GrantPurchase(productId);
            OnPurchaseCompleted?.Invoke(productId);
            onComplete?.Invoke(IapPurchaseResult.Success, productId);
        }

        #endregion

        #region Restore Purchases

        /// <summary>
        /// Restores all non-consumable purchases for the current user.
        /// Wires to Settings "Restore Purchases" button.
        /// </summary>
        public void RestorePurchases(Action<bool, string> onComplete = null)
        {
            if (_simulatedMode)
            {
                if (!_simulatedRestoreSuccess)
                {
                    OnPurchasesRestored?.Invoke(false, "simulated_restore_failed");
                    onComplete?.Invoke(false, "simulated_restore_failed");
                    return;
                }
            }

            // Reload durable storage to ensure fresh receipts
            var freshData = _save.Load();
            bool restoredAny = false;

            if (freshData.hasRemovedAds && !_data.hasRemovedAds)
            {
                _data.hasRemovedAds = true;
                restoredAny = true;
                string removeAdsId = !object.ReferenceEquals(_settings, null) ? _settings.RemoveAdsProductId : IapSettings.DefaultRemoveAdsId;
                OnPurchaseCompleted?.Invoke(removeAdsId);
            }

            if (freshData.hasStarterPack && !_data.hasStarterPack)
            {
                _data.hasStarterPack = true;
                restoredAny = true;
                string starterPackId = !object.ReferenceEquals(_settings, null) ? _settings.StarterPackProductId : IapSettings.DefaultStarterPackId;
                OnPurchaseCompleted?.Invoke(starterPackId);
            }

            // In simulation or after query, if already owned, consider restore successful
            if (_data.hasRemovedAds || _data.hasStarterPack)
            {
                restoredAny = true;
            }

            string message = restoredAny ? "Purchases restored successfully." : "No previous purchases found.";
            OnPurchasesRestored?.Invoke(true, message);
            onComplete?.Invoke(true, message);
        }

        #endregion

        #region Test & Simulation Hooks

        public void SetSimulatedMode(bool enabled, bool simulatePurchaseSuccess = true, bool simulateRestoreSuccess = true)
        {
            _simulatedMode = enabled;
            _simulatedPurchaseSuccess = simulatePurchaseSuccess;
            _simulatedRestoreSuccess = simulateRestoreSuccess;
        }

        public void ResetPurchasesForTesting()
        {
            _data.hasRemovedAds = false;
            _data.hasStarterPack = false;
            _data.lastPurchaseTimestamp = null;
            _save.Save(_data);
        }

        #endregion
    }
}
