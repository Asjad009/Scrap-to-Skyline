using System;
using System.IO;
using Games.ScrapToSkyline.Ads;
using Games.ScrapToSkyline.Gameplay;
using Games.ScrapToSkyline.Iap;
using NUnit.Framework;
using Studio.Core.Ads;
using Studio.Core.Iap;
using UnityEngine;

namespace Games.ScrapToSkyline.EditorTests
{
    [TestFixture]
    public sealed class IapTests
    {
        private IapSettings _iapSettings;
        private AdMobSettings _adSettings;
        private string _tempSaveDir;
        private IapSave _iapSave;

        [SetUp]
        public void SetUp()
        {
            _iapSettings = IapSettings.CreateRuntimeInstance();
            _adSettings = AdMobSettings.CreateRuntimeInstance();

            _tempSaveDir = Path.Combine(Path.GetTempPath(), "STS_IapTests_" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(_tempSaveDir);
            _iapSave = new IapSave(_tempSaveDir);
        }

        [TearDown]
        public void TearDown()
        {
            if (_iapSettings != null)
            {
                try { UnityEngine.Object.DestroyImmediate(_iapSettings); } catch { }
            }
            if (_adSettings != null)
            {
                try { UnityEngine.Object.DestroyImmediate(_adSettings); } catch { }
            }
            if (Directory.Exists(_tempSaveDir))
            {
                try { Directory.Delete(_tempSaveDir, true); } catch { }
            }
        }

        [Test]
        public void IapSettings_ContainsRequiredProductIdsAndTunables()
        {
            // Requirement 5: Product IDs in a ScriptableObject: remove_ads, starter_pack
            Assert.That(_iapSettings.RemoveAdsProductId, Is.EqualTo("remove_ads"));
            Assert.That(_iapSettings.StarterPackProductId, Is.EqualTo("starter_pack"));

            // Requirement 2: Starter pack tunables
            Assert.That(_iapSettings.starterPackCoins, Is.GreaterThan(0));
            Assert.That(_iapSettings.starterPackExtraHelpers, Is.EqualTo(1));

            // Requirement 4: Real prices without fake discounts or countdowns

            Assert.That(_iapSettings.IsValid(), Is.True);
        }

        [Test]
        public void RemoveAds_Purchase_DisablesInterstitials()
        {
            // Requirement 1: "Remove Ads" (non-consumable): disables interstitials
            float simulatedTime = 200f; // past 3m initial quiet period
            var adService = new AdMobService(_adSettings, () => simulatedTime);
            adService.ResetTiming(sessionStartTime: 0f);
            adService.SetSimulatedMode(true, simulateRewardedReady: true, simulateInterstitialReady: true);

            // Prior to Remove Ads: Interstitials can be shown
            Assert.That(adService.CanShowInterstitial(), Is.True, "Interstitials should be available before Remove Ads.");

            // Activate Remove Ads
            adService.IsRemoveAdsActive = true;

            // Interstitials must now be completely disabled
            Assert.That(adService.IsInterstitialAdReady, Is.False, "Interstitial readiness must report false when Remove Ads is active.");
            Assert.That(adService.CanShowInterstitial(), Is.False, "CanShowInterstitial must return false when Remove Ads is active.");

            bool zoneInterstitialTriggered = adService.NotifyZoneUnlocked();
            Assert.That(zoneInterstitialTriggered, Is.False, "Zone unlock must not trigger interstitial when Remove Ads is active.");

            // Milestones must not trigger interstitials
            for (int i = 0; i < 6; i++)
            {
                bool siteTriggered = adService.NotifySiteCompleted();
                Assert.That(siteTriggered, Is.False, "Site milestones must not trigger interstitials when Remove Ads is active.");
            }
        }

        [Test]
        public void RemoveAds_Purchase_RewardedAdsStayOptional()
        {
            // Requirement 1: rewarded ads stay optional
            var adService = new AdMobService(_adSettings, () => 100f);
            adService.SetSimulatedMode(true, simulateRewardedReady: true, simulateRewardEarned: true, simulateShowSuccess: true);

            // Activate Remove Ads
            adService.IsRemoveAdsActive = true;

            // Rewarded ads remain available and operational
            Assert.That(adService.IsRewardedAdReady, Is.True, "Rewarded ads must remain ready when Remove Ads is active.");
            Assert.That(adService.IsRewardedReady("reward_speed_boost"), Is.True);

            int callbackCount = 0;
            AdShowResult capturedResult = AdShowResult.Unavailable;
            adService.ShowRewarded("reward_speed_boost", result =>
            {
                callbackCount++;
                capturedResult = result;
            });

            Assert.That(callbackCount, Is.EqualTo(1));
            Assert.That(capturedResult, Is.EqualTo(AdShowResult.RewardEarned), "Rewarded ad must still deliver rewards.");
        }

        [Test]
        public void StarterPack_Purchase_GrantsCoinsAndExtraHelper()
        {
            // Requirement 2: "Starter Pack" (non-consumable): coins + one extra helper
            var iapService = new IapService(_iapSettings, _iapSave);
            iapService.SetSimulatedMode(true, simulatePurchaseSuccess: true);

            bool purchaseSuccess = false;
            string purchasedId = null;

            iapService.Purchase(_iapSettings.StarterPackProductId, (result, id) =>
            {
                purchaseSuccess = (result == IapPurchaseResult.Success);
                purchasedId = id;
            });

            Assert.That(purchaseSuccess, Is.True);
            Assert.That(purchasedId, Is.EqualTo("starter_pack"));
            Assert.That(iapService.HasPurchased("starter_pack"), Is.True);
            Assert.That(iapService.HasStarterPack, Is.True);

            // Verify tunables for fulfillment
            Assert.That(_iapSettings.starterPackCoins, Is.EqualTo(500));
            Assert.That(_iapSettings.starterPackExtraHelpers, Is.EqualTo(1));
        }

        [Test]
        public void NonConsumable_CannotBePurchasedTwice()
        {
            var iapService = new IapService(_iapSettings, _iapSave);
            iapService.SetSimulatedMode(true, simulatePurchaseSuccess: true);

            // Purchase Remove Ads once
            IapPurchaseResult firstResult = IapPurchaseResult.Failed;
            iapService.Purchase(_iapSettings.RemoveAdsProductId, (res, id) => firstResult = res);
            Assert.That(firstResult, Is.EqualTo(IapPurchaseResult.Success));

            // Attempt to purchase again
            IapPurchaseResult secondResult = IapPurchaseResult.Success;
            iapService.Purchase(_iapSettings.RemoveAdsProductId, (res, id) => secondResult = res);
            Assert.That(secondResult, Is.EqualTo(IapPurchaseResult.AlreadyOwned), "Purchasing owned non-consumable must return AlreadyOwned.");

            // Purchase Starter Pack once
            IapPurchaseResult firstStarter = IapPurchaseResult.Failed;
            iapService.Purchase(_iapSettings.StarterPackProductId, (res, id) => firstStarter = res);
            Assert.That(firstStarter, Is.EqualTo(IapPurchaseResult.Success));

            // Attempt to purchase Starter Pack again
            IapPurchaseResult secondStarter = IapPurchaseResult.Success;
            iapService.Purchase(_iapSettings.StarterPackProductId, (res, id) => secondStarter = res);
            Assert.That(secondStarter, Is.EqualTo(IapPurchaseResult.AlreadyOwned), "Purchasing owned Starter Pack must return AlreadyOwned.");
        }

        [Test]
        public void PurchaseWithoutStoreNeverGrantsEntitlement()
        {
            // Security: only a store-confirmed purchase may grant. No store (EditMode) => nothing granted.
            var service = new IapService(_iapSettings, _iapSave);
            service.ResetPurchasesForTesting();
            IapPurchaseResult result = IapPurchaseResult.Success;
            service.Purchase(_iapSettings.RemoveAdsProductId, (r, _) => result = r);
            Assert.That(result, Is.EqualTo(IapPurchaseResult.Unavailable));
            Assert.That(service.HasRemovedAds, Is.False);
            Assert.That(new IapService(_iapSettings, _iapSave).HasRemovedAds, Is.False);
        }

        [Test]
        public void RestorePurchases_RestoresNonConsumables()
        {
            // Requirement 3: Restore Purchases
            var initialService = new IapService(_iapSettings, _iapSave);
            initialService.SetSimulatedMode(true);

            // Buy both non-consumables
            initialService.Purchase(_iapSettings.RemoveAdsProductId);
            initialService.Purchase(_iapSettings.StarterPackProductId);
            Assert.That(initialService.HasRemovedAds, Is.True);
            Assert.That(initialService.HasStarterPack, Is.True);

            // Simulate fresh game session with new service instance loading from same storage
            var restoredService = new IapService(_iapSettings, _iapSave);
            restoredService.SetSimulatedMode(true);
            bool restoreCallbackInvoked = false;
            bool restoreSuccess = false;

            restoredService.RestorePurchases((success, msg) =>
            {
                restoreCallbackInvoked = true;
                restoreSuccess = success;
            });

            Assert.That(restoreCallbackInvoked, Is.True);
            Assert.That(restoreSuccess, Is.True);
            Assert.That(restoredService.HasPurchased("remove_ads"), Is.True);
            Assert.That(restoredService.HasPurchased("starter_pack"), Is.True);
            Assert.That(restoredService.HasRemovedAds, Is.True);
            Assert.That(restoredService.HasStarterPack, Is.True);
        }

        [Test]
        public void RealPrices_DisplayedWithoutFakeDiscountsOrTimers()
        {
            // Requirement 4: Show real store prices; no fake discounts or countdown timers
            var iapService = new IapService(_iapSettings, _iapSave);

            string removeAdsPrice = iapService.GetProductPriceString("remove_ads");
            string starterPackPrice = iapService.GetProductPriceString("starter_pack");

            // Before the store answers there is no price at all: never a hard-coded currency.
            Assert.That(removeAdsPrice, Is.Empty);
            Assert.That(starterPackPrice, Is.Empty);

            // Check that neither string contains fake strikethrough, percent discounts, or timer keywords
            Assert.That(removeAdsPrice.Contains("%"), Is.False, "Price must not contain fake percent discount.");
            Assert.That(removeAdsPrice.Contains("OFF"), Is.False, "Price must not contain fake OFF discount badge.");
            Assert.That(removeAdsPrice.Contains(":"), Is.False, "Price must not contain countdown timer.");

            Assert.That(starterPackPrice.Contains("%"), Is.False);
            Assert.That(starterPackPrice.Contains("OFF"), Is.False);
            Assert.That(starterPackPrice.Contains(":"), Is.False);

            // Test dynamic localized price from store
            iapService.SetProductPrice("remove_ads", "₹199.00");
            Assert.That(iapService.GetProductPriceString("remove_ads"), Is.EqualTo("₹199.00"));
        }

        [Test]
        public void IapSave_DurablePersistence_SurvivesReload()
        {
            var save = new IapSave(_tempSaveDir);
            var data = new IapData
            {
                hasRemovedAds = true,
                hasStarterPack = true,
                lastPurchaseTimestamp = DateTime.UtcNow.ToString("o")
            };

            save.Save(data);

            // Read from a fresh IapSave instance to verify disk serialization
            var reloadSave = new IapSave(_tempSaveDir);
            var loaded = reloadSave.Load();

            Assert.That(loaded.hasRemovedAds, Is.True);
            Assert.That(loaded.hasStarterPack, Is.True);
            Assert.That(loaded.lastPurchaseTimestamp, Is.Not.Null);
        }

        [Test]
        public void SyncIapStateWithSystems_AppliesEntitlementsToServices()
        {
            var go = new GameObject("TestBenchObjective");
            try
            {
                var objective = go.AddComponent<BenchObjective>();
                var adService = new AdMobService(_adSettings);
                adService.SetSimulatedMode(true);
                objective.AdsService = adService;

                var iapService = new IapService(_iapSettings, _iapSave);
                iapService.SetSimulatedMode(true);
                objective.IapService = iapService;

                // Purchase Remove Ads
                iapService.Purchase("remove_ads");
                Assert.That(objective.IsRemoveAdsPurchased, Is.True);

                // Call internal sync
                var syncMethod = typeof(BenchObjective).GetMethod("SyncIapStateWithSystems", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
                syncMethod.Invoke(objective, null);

                Assert.That(adService.IsRemoveAdsActive, Is.True, "Sync must set IsRemoveAdsActive on AdMobService.");
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(go);
            }
        }
    }
}
