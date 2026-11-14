#if UNITY_EDITOR && UNITY_INCLUDE_TESTS
using System;
using System.IO;
using Games.ScrapToSkyline.Idle;
using NUnit.Framework;
using UnityEngine;

namespace Games.ScrapToSkyline.EditorTests
{
    public sealed class IdleIncomeServiceTests
    {
        private string _savePath;
        private DateTime _now;
        private IdleIncomeSettings _settings;

        [SetUp]
        public void SetUp()
        {
            _savePath = Path.Combine(Path.GetTempPath(), "STSIdle-" + Guid.NewGuid().ToString("N") + ".json");
            _now = new DateTime(2026, 11, 13, 12, 0, 0, DateTimeKind.Utc);
            _settings = ScriptableObject.CreateInstance<IdleIncomeSettings>();
            _settings.coinsPerMinutePerRestoredSite = 1;
            _settings.capPerSite = 500;
            _settings.dailyGiftAmount = 25;
            _settings.offlineCapMinutes = 120;
        }

        [TearDown]
        public void TearDown()
        {
            if (File.Exists(_savePath))
                File.Delete(_savePath);
            UnityEngine.Object.DestroyImmediate(_settings);
        }

        [Test]
        public void OfflineIncomeIsCappedAtTwoHours()
        {
            var service = new IdleIncomeService(_settings, 2, _savePath, () => _now);
            _now = _now.AddHours(5);

            Assert.That(service.GetOfflineEarnings(), Is.EqualTo(240));
        }

        [Test]
        public void NegativeClockChangeDoesNotCreateOrRemoveIncome()
        {
            var service = new IdleIncomeService(_settings, 1, _savePath, () => _now);
            _now = _now.AddMinutes(-30);

            Assert.That(service.GetOfflineEarnings(), Is.Zero);
            _now = _now.AddMinutes(30);
            Assert.That(service.GetOfflineEarnings(), Is.Zero);
        }

        [Test]
        public void DailyGiftCanBeClaimedOncePerUtcDayWithoutStreakState()
        {
            var service = new IdleIncomeService(_settings, 0, _savePath, () => _now);

            Assert.That(service.CanClaimDailyGift(), Is.True);
            Assert.That(service.ClaimDailyGift(), Is.EqualTo(25));
            Assert.That(service.CanClaimDailyGift(), Is.False);
            _now = _now.AddDays(1);
            Assert.That(service.CanClaimDailyGift(), Is.True);
            Assert.That(service.ClaimDailyGift(), Is.EqualTo(25));
        }

        [Test]
        public void IndividualSiteCoinsAccumulateAndCanBeClaimedIndependently()
        {
            var service = new IdleIncomeService(_settings, 2, _savePath, () => _now);
            _now = _now.AddMinutes(30);

            Assert.That(service.GetSiteCoins(0), Is.EqualTo(30));
            Assert.That(service.GetSiteCoins(1), Is.EqualTo(30));

            int claimedSite0 = service.ClaimSiteCoins(0);
            Assert.That(claimedSite0, Is.EqualTo(30));
            Assert.That(service.GetSiteCoins(0), Is.Zero);
            Assert.That(service.GetSiteCoins(1), Is.EqualTo(30));

            // Reload from save to verify persistence
            var reloaded = new IdleIncomeService(_settings, 2, _savePath, () => _now);
            Assert.That(reloaded.GetSiteCoins(0), Is.Zero);
            Assert.That(reloaded.GetSiteCoins(1), Is.EqualTo(30));
        }

        [Test]
        public void SiteCoinsCapAtConfiguredCap()
        {
            _settings.capPerSite = 50;
            var service = new IdleIncomeService(_settings, 1, _savePath, () => _now);
            _now = _now.AddMinutes(100);

            Assert.That(service.GetSiteCoins(0), Is.EqualTo(50));
            Assert.That(service.GetSiteProgress(0), Is.EqualTo(1f));
        }

        [Test]
        public void SetRestoredSiteCountPreservesExistingPendingCoins()
        {
            var service = new IdleIncomeService(_settings, 1, _savePath, () => _now);
            _now = _now.AddMinutes(20);
            Assert.That(service.GetSiteCoins(0), Is.EqualTo(20));

            // Add another restored site
            service.SetRestoredSiteCount(2);
            Assert.That(service.RestoredSiteCount, Is.EqualTo(2));
            Assert.That(service.GetSiteCoins(0), Is.EqualTo(20));
            Assert.That(service.GetSiteCoins(1), Is.Zero);
        }

        [Test]
        public void ClaimOfflineClearsAllSitesAndAppliesMultiplier()
        {
            var service = new IdleIncomeService(_settings, 2, _savePath, () => _now);
            _now = _now.AddMinutes(10);
            Assert.That(service.GetOfflineEarnings(), Is.EqualTo(20));

            int claimed = service.ClaimOffline(2f);
            Assert.That(claimed, Is.EqualTo(40));
            Assert.That(service.GetOfflineEarnings(), Is.Zero);
            Assert.That(service.GetSiteCoins(0), Is.Zero);
            Assert.That(service.GetSiteCoins(1), Is.Zero);
        }

        [Test]
        public void IdleIncomeSettings_HasSensibleValues()
        {
            var loaded = Resources.Load<IdleIncomeSettings>("IdleIncomeSettings");
            Assert.IsNotNull(loaded, "IdleIncomeSettings asset must exist in Resources.");
            Assert.That(loaded.coinsPerMinutePerRestoredSite, Is.GreaterThan(0), "Rate must be positive.");
            Assert.That(loaded.capPerSite, Is.GreaterThanOrEqualTo(30), "Cap must be sensible.");
            Assert.That(loaded.dailyGiftAmount, Is.GreaterThanOrEqualTo(25), "Daily gift must be sensible.");
            Assert.That(loaded.show2xAdButton, Is.False, "2x ad button must be hidden behind flag for now.");
        }

        [Test]
        public void IdleIncomeService_OfflineDuration_CalculatesElapsed()
        {
            var service = new IdleIncomeService(_settings, 1, _savePath, () => _now);
            _now = _now.AddMinutes(90);
            TimeSpan elapsed = service.GetElapsedOfflineTime();
            Assert.That((int)elapsed.TotalMinutes, Is.EqualTo(90));
        }
    }
}
#endif
