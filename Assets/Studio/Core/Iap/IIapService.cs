using System;

namespace Studio.Core.Iap
{
    public enum IapPurchaseResult
    {
        Success,
        Failed,
        UserCancelled,
        AlreadyOwned,
        Unavailable
    }

    /// <summary>
    /// Vendor-independent contract for in-app purchasing services.
    /// Manages non-consumable entitlements, real localized prices, and purchase restoration.
    /// </summary>
    public interface IIapService
    {
        bool IsInitialized { get; }

        /// <summary>Returns true if the non-consumable product is owned / active.</summary>
        bool HasPurchased(string productId);

        /// <summary>Returns the real localized price string from the store (e.g. "$1.99"), or fallback if not yet initialized.</summary>
        string GetProductPriceString(string productId, string fallback = "");

        /// <summary>Initiates purchase of a product.</summary>
        void Purchase(string productId, Action<IapPurchaseResult, string> onComplete = null);

        /// <summary>Restores non-consumable purchases from store receipts.</summary>
        void RestorePurchases(Action<bool, string> onComplete = null);

        event Action<string> OnPurchaseCompleted;
        event Action<string, string> OnPurchaseFailed;
        event Action<bool, string> OnPurchasesRestored;
    }
}
