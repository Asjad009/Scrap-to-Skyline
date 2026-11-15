using System;
using System.Collections.Generic;
using Games.ScrapToSkyline.Analytics;
using Studio.Core.Iap;
using Unity.Services.Core;
using UnityEngine;
using UnityEngine.Purchasing;
using UnityEngine.Purchasing.Extension;
#if STS_IAP_RECEIPT_VALIDATION
using UnityEngine.Purchasing.Security;
#endif

namespace Games.ScrapToSkyline.Iap
{
    /// <summary>
    /// Unity IAP (Google Play Billing) service for the two non-consumables "remove_ads" and "starter_pack".
    /// Entitlements are granted only from a successful store purchase (ProcessPurchase) or a store restore,
    /// persisted atomically in <see cref="IapSave"/>, and prices always come from the store's localized
    /// metadata. A simulated mode exists only for automated tests.
    /// </summary>
    public sealed class IapService : IIapService
    {
        private readonly IapSettings _settings;
        private readonly IapSave _save;
        private readonly IapData _data;
        private readonly Dictionary<string, string> _productPrices = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        private readonly Dictionary<string, Action<IapPurchaseResult, string>> _pending = new Dictionary<string, Action<IapPurchaseResult, string>>(StringComparer.OrdinalIgnoreCase);

        private IStoreController _controller;
        private IExtensionProvider _extensions;
        private bool _initializing;

        // Test & simulation controls for deterministic unit testing
        private bool _simulatedMode;
        private bool _simulatedPurchaseSuccess = true;
        private bool _simulatedRestoreSuccess = true;

        public event Action<string> OnPurchaseCompleted;
        public event Action<string, string> OnPurchaseFailed;
        public event Action<bool, string> OnPurchasesRestored;

        public IapSettings Settings => _settings;
        public bool IsInitialized => _controller != null || _simulatedMode;
        public bool HasRemovedAds => _data.hasRemovedAds;
        public bool HasStarterPack => _data.hasStarterPack;

        public IapService(IapSettings settings = null, IapSave save = null)
        {
            _settings = !ReferenceEquals(settings, null) ? settings : IapSettings.Default;
            _save = save ?? new IapSave();
            _data = _save.Load();
            if (Application.isPlaying) InitializeStore();
        }

        private string RemoveAdsId => !ReferenceEquals(_settings, null) ? _settings.RemoveAdsProductId : IapSettings.DefaultRemoveAdsId;
        private string StarterPackId => !ReferenceEquals(_settings, null) ? _settings.StarterPackProductId : IapSettings.DefaultStarterPackId;

        #region Initialization

        private async void InitializeStore()
        {
            if (_initializing || _controller != null) return;
            _initializing = true;
            try
            {
                if (UnityServices.State == ServicesInitializationState.Uninitialized)
                    await UnityServices.InitializeAsync();
            }
            catch (Exception ex) { SafeWarn("Unity Services init notice: " + ex.Message); }
            try
            {
                var builder = ConfigurationBuilder.Instance(StandardPurchasingModule.Instance());
                builder.AddProduct(RemoveAdsId, ProductType.NonConsumable);
                builder.AddProduct(StarterPackId, ProductType.NonConsumable);
                UnityPurchasing.Initialize(new StoreListener(this), builder);
            }
            catch (Exception ex) { _initializing = false; SafeWarn("Store initialization failed: " + ex.Message); }
        }

        private void HandleInitialized(IStoreController controller, IExtensionProvider extensions)
        {
            _controller = controller; _extensions = extensions; _initializing = false;
            foreach (var product in controller.products.all)
            {
                if (product?.metadata != null && !string.IsNullOrEmpty(product.metadata.localizedPriceString))
                    _productPrices[product.definition.id] = product.metadata.localizedPriceString;
                // Owned non-consumables carry a receipt: keep entitlements in sync after reinstall.
                if (product != null && product.hasReceipt && IsReceiptValid(product)) Grant(product.definition.id, fromStore: false);
            }
        }

        private void HandleInitializeFailed(InitializationFailureReason error, string message)
        {
            _initializing = false;
            SafeWarn($"Store unavailable: {error} {message}");
        }

        #endregion

        #region Product Query & Price Display

        public bool HasPurchased(string productId)
        {
            if (string.IsNullOrEmpty(productId)) return false;
            if (IsRemoveAds(productId)) return _data.hasRemovedAds;
            if (IsStarterPack(productId)) return _data.hasStarterPack;
            return false;
        }

        /// <summary>
        /// Localized price string straight from the store (Google Play converts to the player's currency).
        /// Returns <paramref name="fallback"/> until the store has answered; never a hard-coded price.
        /// </summary>
        public string GetProductPriceString(string productId, string fallback = "")
        {
            if (string.IsNullOrEmpty(productId)) return fallback;
            if (_controller != null)
            {
                var product = _controller.products.WithID(productId);
                if (product?.metadata != null && !string.IsNullOrEmpty(product.metadata.localizedPriceString))
                    return product.metadata.localizedPriceString;
            }
            return _productPrices.TryGetValue(productId, out string price) && !string.IsNullOrEmpty(price) ? price : fallback;
        }

        /// <summary>Test hook / store metadata injection.</summary>
        public void SetProductPrice(string productId, string priceString)
        {
            if (!string.IsNullOrEmpty(productId) && !string.IsNullOrEmpty(priceString)) _productPrices[productId] = priceString;
        }

        #endregion

        #region Purchases

        public void Purchase(string productId, Action<IapPurchaseResult, string> onComplete = null)
        {
            if (string.IsNullOrEmpty(productId) || (!IsRemoveAds(productId) && !IsStarterPack(productId)))
            {
                onComplete?.Invoke(IapPurchaseResult.Failed, "Invalid product ID");
                return;
            }
            if (HasPurchased(productId)) { onComplete?.Invoke(IapPurchaseResult.AlreadyOwned, productId); return; }
            if (_simulatedMode) { HandleSimulatedPurchase(productId, onComplete); return; }
            if (_controller == null)
            {
                if (Application.isPlaying) InitializeStore();
                onComplete?.Invoke(IapPurchaseResult.Unavailable, "Store not available yet. Check your connection and try again.");
                return;
            }
            var product = _controller.products.WithID(productId);
            if (product == null || !product.availableToPurchase)
            {
                onComplete?.Invoke(IapPurchaseResult.Unavailable, "Product unavailable.");
                return;
            }
            _pending[productId] = onComplete;
            _controller.InitiatePurchase(product);
        }

        /// <summary>The only production grant path: the store confirmed a purchase or restore.</summary>
        internal PurchaseProcessingResult HandleProcessPurchase(PurchaseEventArgs args)
        {
            var product = args?.purchasedProduct;
            if (product == null) return PurchaseProcessingResult.Complete;
            string id = product.definition.id;
            _pending.TryGetValue(id, out var callback); _pending.Remove(id);
            if (!IsReceiptValid(product))
            {
                OnPurchaseFailed?.Invoke(id, "invalid_receipt");
                callback?.Invoke(IapPurchaseResult.Failed, "Receipt could not be verified.");
                return PurchaseProcessingResult.Complete;
            }
            Grant(id, fromStore: true);
            callback?.Invoke(IapPurchaseResult.Success, id);
            return PurchaseProcessingResult.Complete;
        }

        private void HandlePurchaseFailed(Product product, PurchaseFailureDescription failure)
        {
            string id = product?.definition?.id ?? failure?.productId ?? "";
            _pending.TryGetValue(id, out var callback); _pending.Remove(id);
            var reason = failure?.reason ?? PurchaseFailureReason.Unknown;
            OnPurchaseFailed?.Invoke(id, reason.ToString());
            callback?.Invoke(reason == PurchaseFailureReason.UserCancelled ? IapPurchaseResult.UserCancelled :
                reason == PurchaseFailureReason.DuplicateTransaction ? IapPurchaseResult.AlreadyOwned : IapPurchaseResult.Failed, failure?.message ?? reason.ToString());
        }

        /// <summary>Unity IAP callbacks forwarded to the service (keeps the public event names free).</summary>
        private sealed class StoreListener : IDetailedStoreListener
        {
            private readonly IapService _owner;
            public StoreListener(IapService owner) { _owner = owner; }
            public void OnInitialized(IStoreController controller, IExtensionProvider extensions) => _owner.HandleInitialized(controller, extensions);
            public void OnInitializeFailed(InitializationFailureReason error) => _owner.HandleInitializeFailed(error, null);
            public void OnInitializeFailed(InitializationFailureReason error, string message) => _owner.HandleInitializeFailed(error, message);
            public PurchaseProcessingResult ProcessPurchase(PurchaseEventArgs args) => _owner.HandleProcessPurchase(args);
            public void OnPurchaseFailed(Product product, PurchaseFailureDescription failure) => _owner.HandlePurchaseFailed(product, failure);
            public void OnPurchaseFailed(Product product, PurchaseFailureReason reason) =>
                _owner.HandlePurchaseFailed(product, new PurchaseFailureDescription(product?.definition?.id, reason, reason.ToString()));
        }

        private bool IsReceiptValid(Product product)
        {
            if (product == null || !product.hasReceipt || string.IsNullOrEmpty(product.receipt)) return false;
#if STS_IAP_RECEIPT_VALIDATION && !UNITY_EDITOR
            // Enable after generating GooglePlayTangle (Services > In-App Purchasing > Receipt Validation Obfuscator).
            try
            {
                var validator = new CrossPlatformValidator(GooglePlayTangle.Data(), null, Application.identifier);
                foreach (var receipt in validator.Validate(product.receipt))
                    if (receipt.productID == product.definition.storeSpecificId || receipt.productID == product.definition.id) return true;
                return false;
            }
            catch (IAPSecurityException) { return false; }
#else
            return true;
#endif
        }

        private void Grant(string productId, bool fromStore)
        {
            bool changed = false;
            if (IsRemoveAds(productId) && !_data.hasRemovedAds) { _data.hasRemovedAds = true; changed = true; }
            else if (IsStarterPack(productId) && !_data.hasStarterPack) { _data.hasStarterPack = true; changed = true; }
            if (changed)
            {
                _data.lastPurchaseTimestamp = DateTime.UtcNow.ToString("o");
                _save.Save(_data);
                if (fromStore) AnalyticsService.Purchase(productId);
            }
            // Listeners are idempotent (Starter Pack grant is flagged in the game save).
            OnPurchaseCompleted?.Invoke(productId);
        }

        private void HandleSimulatedPurchase(string productId, Action<IapPurchaseResult, string> onComplete)
        {
            if (!_simulatedPurchaseSuccess)
            {
                OnPurchaseFailed?.Invoke(productId, "simulated_purchase_failed");
                onComplete?.Invoke(IapPurchaseResult.Failed, "simulated_purchase_failed");
                return;
            }
            Grant(productId, fromStore: true);
            onComplete?.Invoke(IapPurchaseResult.Success, productId);
        }

        #endregion

        #region Restore Purchases

        /// <summary>Restores non-consumables from the store (Settings "Restore Purchases").</summary>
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
                FinishRestore(onComplete, true);
                return;
            }
            if (_controller == null || _extensions == null)
            {
                if (Application.isPlaying) InitializeStore();
                OnPurchasesRestored?.Invoke(false, "Store not available yet.");
                onComplete?.Invoke(false, "Store not available yet. Try again in a moment.");
                return;
            }
            // Google Play re-delivers owned products through ProcessPurchase; then report the result.
            var google = _extensions.GetExtension<IGooglePlayStoreExtensions>();
            if (google != null)
                google.RestoreTransactions((success, error) => FinishRestore(onComplete, success));
            else
                FinishRestore(onComplete, true);
        }

        private void FinishRestore(Action<bool, string> onComplete, bool success)
        {
            if (_controller != null)
                foreach (var product in _controller.products.all)
                    if (product != null && product.hasReceipt && IsReceiptValid(product)) Grant(product.definition.id, fromStore: false);
            bool any = _data.hasRemovedAds || _data.hasStarterPack;
            string message = !success ? "Restore failed. Please try again." : any ? "Purchases restored successfully." : "No previous purchases found.";
            OnPurchasesRestored?.Invoke(success, message);
            onComplete?.Invoke(success, message);
        }

        #endregion

        #region Helpers & test hooks

        private bool IsRemoveAds(string id) => string.Equals(id, IapSettings.DefaultRemoveAdsId, StringComparison.OrdinalIgnoreCase) || string.Equals(id, RemoveAdsId, StringComparison.OrdinalIgnoreCase);
        private bool IsStarterPack(string id) => string.Equals(id, IapSettings.DefaultStarterPackId, StringComparison.OrdinalIgnoreCase) || string.Equals(id, StarterPackId, StringComparison.OrdinalIgnoreCase);
        private static void SafeWarn(string message) { try { Debug.LogWarning("[IapService] " + message); } catch { } }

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
