using System;
using NUnit.Framework;
using Studio.Core.Ads;

namespace Studio.Core.Tests
{
    public sealed class NoAdsAdapterTests
    {
        [Test]
        public void NoAdsAdapter_AlwaysReportsUnavailable()
        {
            var adapter = new NoAdsAdapter();

            Assert.That(adapter.IsReady, Is.False, "NoAds adapter must report IsReady as false.");
            Assert.That(adapter.IsRewardedAdReady, Is.False, "NoAds adapter must report IsRewardedAdReady as false.");
            Assert.That(adapter.IsInterstitialAdReady, Is.False, "NoAds adapter must report IsInterstitialAdReady as false.");
            Assert.That(adapter.IsRewardedReady("reward_job_bonus"), Is.False);
            Assert.That(adapter.IsInterstitialReady("interstitial_job_break"), Is.False);
        }

        [Test]
        public void NoAdsAdapter_ShowRewarded_ImmediatelyInvokesUnavailableWithoutBlocking()
        {
            var adapter = new NoAdsAdapter();
            bool resultInvoked = false;
            AdShowResult capturedResult = AdShowResult.RewardEarned;
            string failedPlacement = null;
            string failedReason = null;

            adapter.OnAdFailed += (placement, reason) =>
            {
                failedPlacement = placement;
                failedReason = reason;
            };

            adapter.ShowRewarded("reward_job_bonus", (AdShowResult result) =>
            {
                resultInvoked = true;
                capturedResult = result;
            });

            Assert.That(resultInvoked, Is.True, "ShowRewarded must immediately invoke callback.");
            Assert.That(capturedResult, Is.EqualTo(AdShowResult.Unavailable));
            Assert.That(failedPlacement, Is.EqualTo("reward_job_bonus"));
            Assert.That(failedReason, Is.EqualTo("ads_unavailable_offline"));
        }

        [Test]
        public void NoAdsAdapter_ShowRewarded_BooleanCallback_ImmediatelyInvokesFalse()
        {
            var adapter = new NoAdsAdapter();
            bool callbackInvoked = false;
            bool earned = true;

            adapter.ShowRewarded("reward_job_bonus", (bool success) =>
            {
                callbackInvoked = true;
                earned = success;
            });

            Assert.That(callbackInvoked, Is.True);
            Assert.That(earned, Is.False, "Rewarded ad must return false in offline adapter.");
        }

        [Test]
        public void NoAdsAdapter_ShowInterstitial_ImmediatelyInvokesFalse()
        {
            var adapter = new NoAdsAdapter();
            bool callbackInvoked = false;
            bool completed = true;

            adapter.ShowInterstitial("interstitial_job_break", (bool success) =>
            {
                callbackInvoked = true;
                completed = success;
            });

            Assert.That(callbackInvoked, Is.True);
            Assert.That(completed, Is.False, "Interstitial ad must return false in offline adapter.");
        }

        [Test]
        public void NoAdsAdapter_RapidRepeatedRequests_NeverThrowsOrBlocks()
        {
            var adapter = new NoAdsAdapter();
            int attempts = 50;
            int completions = 0;

            for (int i = 0; i < attempts; i++)
            {
                adapter.ShowRewarded("reward_job_bonus", (AdShowResult result) =>
                {
                    if (result == AdShowResult.Unavailable)
                        completions++;
                });
            }

            Assert.That(completions, Is.EqualTo(attempts), "All rapid ad requests must immediately resolve.");
        }

        [Test]
        public void NoAdsService_ImplementsIAdsService_WithIdenticalBehavior()
        {
            IAdsService service = new NoAdsService();

            Assert.That(service.IsReady, Is.False);
            Assert.That(service.IsRewardedAdReady, Is.False);
            Assert.That(service.IsInterstitialAdReady, Is.False);

            bool callbackInvoked = false;
            service.ShowRewarded("reward_job_bonus", (AdShowResult result) =>
            {
                callbackInvoked = true;
                Assert.That(result, Is.EqualTo(AdShowResult.Unavailable));
            });

            Assert.That(callbackInvoked, Is.True);
        }

        [Test]
        public void StudioServicesAds_NamespaceAlias_ExposesContractAndAdapter()
        {
            Studio.Services.Ads.IAdsService servicesAds = new Studio.Services.Ads.NoAdsAdapter();

            Assert.That(servicesAds.IsReady, Is.False);
            Assert.That(servicesAds.IsRewardedAdReady, Is.False);

            bool callbackInvoked = false;
            servicesAds.ShowRewarded("reward_job_bonus", (bool success) =>
            {
                callbackInvoked = true;
                Assert.That(success, Is.False);
            });

            Assert.That(callbackInvoked, Is.True);
        }
    }
}
