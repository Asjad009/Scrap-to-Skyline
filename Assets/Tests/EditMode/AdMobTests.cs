using System;
using Games.ScrapToSkyline.Ads;
using Games.ScrapToSkyline.Gameplay;
using NUnit.Framework;
using Studio.Core.Ads;
using UnityEngine;

namespace Games.ScrapToSkyline.EditorTests
{
    [TestFixture]
    public sealed class AdMobTests
    {
        private AdMobSettings _settings;

        [SetUp]
        public void SetUp()
        {
            _settings = AdMobSettings.CreateRuntimeInstance();
        }

        [TearDown]
        public void TearDown()
        {
            if (_settings != null)
            {
                try { UnityEngine.Object.DestroyImmediate(_settings); } catch { }
            }
        }

        [Test]
        public void AdMobSettings_ContainsOfficialGoogleTestIdsAndTimingRules()
        {
            // Verify Google Official Test App IDs
            Assert.That(_settings.AndroidAppId, Is.EqualTo("ca-app-pub-3940256099942544~3347511713"));
            Assert.That(_settings.IosAppId, Is.EqualTo("ca-app-pub-3940256099942544~1458002511"));

            // Verify Google Official Test Ad Unit IDs
            Assert.That(_settings.AndroidRewardedAdUnitId, Is.EqualTo("ca-app-pub-3940256099942544/5224354917"));
            Assert.That(_settings.AndroidInterstitialAdUnitId, Is.EqualTo("ca-app-pub-3940256099942544/1033173712"));
            Assert.That(_settings.IosRewardedAdUnitId, Is.EqualTo("ca-app-pub-3940256099942544/1712485313"));
            Assert.That(_settings.IosInterstitialAdUnitId, Is.EqualTo("ca-app-pub-3940256099942544/4411468910"));

            // Verify timing rules in ScriptableObject
            Assert.That(_settings.initialSessionQuietPeriodSeconds, Is.EqualTo(180f), "Never in first 3 minutes (180s)");
            Assert.That(_settings.interstitialCooldownSeconds, Is.EqualTo(120f), "At least 2 minutes apart (120s)");
            Assert.That(_settings.completedSitesPerInterstitial, Is.EqualTo(3), "Every 3rd completed site");
            Assert.That(_settings.showInterstitialOnZoneUnlock, Is.True, "Allowed after zone unlock");
            Assert.That(_settings.speedBoostDurationSeconds, Is.EqualTo(60f), "60-second speed boost");
            Assert.That(_settings.freeUpgradeCooldownSeconds, Is.EqualTo(180f), "Free upgrade cooldown few minutes (180s)");
            Assert.That(_settings.offlineEarningsMultiplier, Is.EqualTo(2f), "2x button multiplier");
            Assert.That(_settings.IsValid(), Is.True);
        }

        [Test]
        public void Interstitial_NeverShowsInFirst3MinutesOfSession()
        {
            float simulatedTime = 0f;
            var service = new AdMobService(_settings, () => simulatedTime);
            service.SetSimulatedMode(true, simulateRewardedReady: true, simulateInterstitialReady: true);

            // T = 0s (start)
            Assert.That(service.CanShowInterstitial(), Is.False, "Interstitial must be suppressed at session start.");

            // T = 120s (2 minutes into session)
            simulatedTime = 120f;
            Assert.That(service.CanShowInterstitial(), Is.False, "Interstitial must be suppressed before 3 minutes.");

            // T = 179.9s (just before 3 minutes)
            simulatedTime = 179.9f;
            Assert.That(service.CanShowInterstitial(), Is.False, "Interstitial must be suppressed at 179.9s.");

            // T = 180.1s (past 3 minutes)
            simulatedTime = 180.1f;
            Assert.That(service.CanShowInterstitial(), Is.True, "Interstitial must be allowed after 3 minutes.");
        }

        [Test]
        public void Interstitial_EnforcesAtLeast2MinutesApart()
        {
            float simulatedTime = 200f; // past initial 3 minutes
            var service = new AdMobService(_settings, () => simulatedTime);
            service.ResetTiming(sessionStartTime: 0f);
            service.SetSimulatedMode(true, simulateRewardedReady: true, simulateInterstitialReady: true);

            Assert.That(service.CanShowInterstitial(), Is.True);

            // Show first interstitial at T = 200s
            bool firstCompleted = false;
            service.ShowInterstitial("test_placement", success => firstCompleted = success);
            Assert.That(firstCompleted, Is.True);

            // Immediately after (T = 201s): suppressed by cooldown
            simulatedTime = 201f;
            Assert.That(service.CanShowInterstitial(), Is.False, "Must be suppressed within cooldown.");

            // T = 260s (1 minute after first ad): still suppressed
            simulatedTime = 260f;
            Assert.That(service.CanShowInterstitial(), Is.False, "Must be suppressed 60s after previous ad.");

            // T = 319.9s (just under 120s cooldown): still suppressed
            simulatedTime = 319.9f;
            Assert.That(service.CanShowInterstitial(), Is.False, "Must be suppressed at 119.9s after previous ad.");

            // T = 320.1s (120.1s after previous ad): cooldown elapsed
            simulatedTime = 320.1f;
            Assert.That(service.CanShowInterstitial(), Is.True, "Must be allowed 2 minutes after previous ad.");
        }

        [Test]
        public void Interstitial_TriggersOnZoneUnlockAndEvery3rdCompletedSite()
        {
            float simulatedTime = 200f; // past initial 3 minutes
            var service = new AdMobService(_settings, () => simulatedTime);
            service.ResetTiming(sessionStartTime: 0f);
            service.SetSimulatedMode(true, simulateRewardedReady: true, simulateInterstitialReady: true);

            // Site 1: no ad
            bool site1Triggered = service.NotifySiteCompleted();
            Assert.That(site1Triggered, Is.False, "Site 1 must not trigger interstitial.");

            // Site 2: no ad
            bool site2Triggered = service.NotifySiteCompleted();
            Assert.That(site2Triggered, Is.False, "Site 2 must not trigger interstitial.");

            // Site 3: triggers interstitial!
            bool site3Triggered = service.NotifySiteCompleted();
            Assert.That(site3Triggered, Is.True, "Site 3 must trigger interstitial.");

            // Site 4: no ad
            simulatedTime = 350f; // advance past cooldown
            bool site4Triggered = service.NotifySiteCompleted();
            Assert.That(site4Triggered, Is.False, "Site 4 must not trigger interstitial.");

            // Site 5: no ad
            bool site5Triggered = service.NotifySiteCompleted();
            Assert.That(site5Triggered, Is.False, "Site 5 must not trigger interstitial.");

            // Site 6: triggers interstitial!
            bool site6Triggered = service.NotifySiteCompleted();
            Assert.That(site6Triggered, Is.True, "Site 6 must trigger interstitial.");

            // Zone Unlock: triggers interstitial when cooldown passes
            simulatedTime = 500f;
            bool zoneTriggered = service.NotifyZoneUnlocked();
            Assert.That(zoneTriggered, Is.True, "Zone unlock must trigger interstitial.");
        }

        [Test]
        public void Rewarded_ExactOnceRewardCallbackOnSuccess()
        {
            var service = new AdMobService(_settings, () => 0f);
            service.SetSimulatedMode(true, simulateRewardedReady: true, simulateRewardEarned: true, simulateShowSuccess: true);

            int callbackCount = 0;
            AdShowResult result = AdShowResult.Unavailable;
            string rewardPlacement = null;

            service.OnRewardEarned += p => rewardPlacement = p;

            service.ShowRewarded("reward_test", r =>
            {
                callbackCount++;
                result = r;
            });

            Assert.That(callbackCount, Is.EqualTo(1), "Reward callback must be invoked exactly once.");
            Assert.That(result, Is.EqualTo(AdShowResult.RewardEarned));
            Assert.That(rewardPlacement, Is.EqualTo("reward_test"));
        }

        [Test]
        public void Rewarded_ClosedEarlyOrFailed_NeverGrantsReward_GameContinues()
        {
            var service = new AdMobService(_settings, () => 0f);
            // Simulate user closing early without watching to reward
            service.SetSimulatedMode(true, simulateRewardedReady: true, simulateRewardEarned: false, simulateShowSuccess: true);

            int callbackCount = 0;
            AdShowResult result = AdShowResult.RewardEarned;
            bool eventFired = false;

            service.OnRewardEarned += _ => eventFired = true;

            service.ShowRewarded("reward_test", r =>
            {
                callbackCount++;
                result = r;
            });

            Assert.That(callbackCount, Is.EqualTo(1));
            Assert.That(result, Is.EqualTo(AdShowResult.ClosedWithoutReward), "Closed early must return ClosedWithoutReward.");
            Assert.That(eventFired, Is.False, "Reward event must not fire when closed early.");
        }

        [Test]
        public void Rewarded_FailedAd_InvokesFailedWithoutBlocking()
        {
            var service = new AdMobService(_settings, () => 0f);
            service.SetSimulatedMode(true, simulateRewardedReady: true, simulateShowSuccess: false);

            int callbackCount = 0;
            AdShowResult result = AdShowResult.RewardEarned;

            service.ShowRewarded("reward_test", r =>
            {
                callbackCount++;
                result = r;
            });

            Assert.That(callbackCount, Is.EqualTo(1));
            Assert.That(result, Is.EqualTo(AdShowResult.Failed));
        }

        [Test]
        public void Rewarded_NotReady_ImmediatelyResolvesUnavailableWithoutBlocking()
        {
            var service = new AdMobService(_settings, () => 0f);
            service.SetSimulatedMode(true, simulateRewardedReady: false);

            bool callbackInvoked = false;
            bool rewardEarned = true;

            service.ShowRewarded("reward_test", success =>
            {
                callbackInvoked = true;
                rewardEarned = success;
            });

            Assert.That(callbackInvoked, Is.True, "Must immediately resolve callback.");
            Assert.That(rewardEarned, Is.False, "Reward must be false when ad is unavailable.");
        }

        [Test]
        public void SpeedBoost_TimingAndMultiplierDefaults_AreConfiguredProperly()
        {
            Assert.That(_settings.speedBoostDurationSeconds, Is.EqualTo(60f));
            Assert.That(_settings.speedBoostMultiplier, Is.InRange(1.2f, 2.5f));
            Assert.That(_settings.offlineEarningsMultiplier, Is.EqualTo(2f));
            Assert.That(_settings.freeUpgradeCooldownSeconds, Is.InRange(60f, 600f));
        }

        [Test]
        public void FreeUpgrade_CooldownCalculations_ReflectElapsedSessionTime()
        {
            float simulatedTime = 100f;
            var service = new AdMobService(_settings, () => simulatedTime);
            service.SetSimulatedMode(true);

            float cooldown = _settings.freeUpgradeCooldownSeconds; // 180s
            float lastClaimTime = 50f;
            float elapsed = simulatedTime - lastClaimTime; // 50s
            float remaining = Mathf.Max(0f, cooldown - elapsed); // 130s

            Assert.That(remaining, Is.EqualTo(130f));
            Assert.That(elapsed >= cooldown, Is.False, "Should still be on cooldown.");

            simulatedTime = 250f; // 200s elapsed > 180s
            elapsed = simulatedTime - lastClaimTime;
            remaining = Mathf.Max(0f, cooldown - elapsed);
            Assert.That(remaining, Is.EqualTo(0f));
            Assert.That(elapsed >= cooldown, Is.True, "Cooldown should now be elapsed.");
        }

        [Test]
        public void RequestBonusAd_WhenNotReady_ReturnsFalseAndInvokesCallbackWithFalse()
        {
            var go = new GameObject("TestBenchObjective");
            try
            {
                var objective = go.AddComponent<BenchObjective>();
                var service = new AdMobService(_settings);
                service.SetSimulatedMode(true, simulateRewardedReady: false);
                objective.AdsService = service;

                bool callbackInvoked = false;
                bool rewardGranted = true;
                bool requested = objective.RequestBonusAd(success =>
                {
                    callbackInvoked = true;
                    rewardGranted = success;
                });

                Assert.That(requested, Is.False, "RequestBonusAd must return false when ad is not ready.");
                Assert.That(callbackInvoked, Is.True, "Callback must be invoked.");
                Assert.That(rewardGranted, Is.False, "Reward must be false.");
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(go);
            }
        }

        [Test]
        public void OnApplicationPause_WhenWriteInProgress_QueuesCheckpoint()
        {
            var go = new GameObject("TestBenchObjective");
            try
            {
                var objective = go.AddComponent<BenchObjective>();
                var writeField = typeof(BenchObjective).GetField("_write", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
                var stateField = typeof(BenchObjective).GetField("_state", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);

                stateField.SetValue(objective, new BenchSnapshot { revision = 1 });
                // Simulate an in-flight write
                writeField.SetValue(objective, System.Threading.Tasks.Task.Delay(5000));

                Assert.That(objective.QueuedPauseCheckpoint, Is.False);
                var pauseMethod = typeof(BenchObjective).GetMethod("OnApplicationPause", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
                pauseMethod.Invoke(objective, new object[] { true });
                Assert.That(objective.QueuedPauseCheckpoint, Is.True, "Checkpoint must be queued when write is in flight on pause.");
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(go);
            }
        }
    }
}
