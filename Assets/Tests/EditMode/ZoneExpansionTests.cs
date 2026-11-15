using System;
using System.IO;
using Games.ScrapToSkyline.Editor;
using Games.ScrapToSkyline.Gameplay;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Games.ScrapToSkyline.EditorTests
{
    public sealed class ZoneExpansionTests
    {
        private ZoneExpansionBalance _balance;
        private string _directory;
        [SetUp] public void SetUp()
        {
            _balance = AssetDatabase.LoadAssetAtPath<ZoneExpansionBalance>(ZoneExpansionSetup.BalancePath);
            _directory = Path.Combine(Path.GetTempPath(), "STSZones-" + Guid.NewGuid().ToString("N"));
        }
        [TearDown] public void TearDown() { if (Directory.Exists(_directory)) Directory.Delete(_directory, true); }
        [Test] public void AuthoredZonesHaveTenRisingRecipesRewardsAndStagePrefabs()
        {
            Assert.That(_balance, Is.Not.Null); Assert.That(_balance.IsValid(), Is.True);
            Assert.That(_balance.zones[0].name, Is.EqualTo("Workshop Street"));
            Assert.That(_balance.zones[1].name, Is.EqualTo("Riverside Park"));
            int lastRecipe = 0, lastReward = 0;
            foreach (var z in _balance.zones) foreach (var s in z.sites)
            {
                Assert.That(s.wood + s.metal, Is.GreaterThan(lastRecipe)); Assert.That(s.reward, Is.GreaterThan(lastReward));
                lastRecipe = s.wood + s.metal; lastReward = s.reward;
                Assert.That(AssetDatabase.GetAssetPath(s.broken), Does.Contain("ZoneKit/Prefabs/"));
                Assert.That(AssetDatabase.GetAssetPath(s.restored), Does.Contain("ZoneKit/Prefabs/"));
                foreach (var part in s.parts) Assert.That(AssetDatabase.GetAssetPath(part), Does.Contain("_Part_"));
            }
            Assert.That(File.ReadAllText(ProjectSetup.YardPath), Does.Contain("_zoneBalance: {fileID: 11400000, guid: " + AssetDatabase.AssetPathToGUID(ZoneExpansionSetup.BalancePath)));
        }
        [Test] public void PaymentsDrainExactlyAvailableCoinsAndResumeFromDisk()
        {
            var state = new BenchSnapshot { revision = 1, coins = 23 };
            Assert.That(ZoneEconomy.Fund(state, _balance, 1), Is.False, "Second gate requires the first gate open.");
            while (ZoneEconomy.Fund(state, _balance, 0)) { }
            Assert.That(state.coins, Is.Zero); Assert.That(state.zones.paid[0], Is.EqualTo(23));
            var save = new BenchSave(_directory); save.Commit(state, 24);
            int topUp = _balance.zones[0].unlockCost + 77;
            state = new BenchSave(_directory).Load(24); state.coins = topUp;
            while (ZoneEconomy.Fund(state, _balance, 0)) { }
            Assert.That(state.zones.paid[0], Is.EqualTo(_balance.zones[0].unlockCost));
            Assert.That(state.coins, Is.EqualTo(topUp - (_balance.zones[0].unlockCost - 23)));
            Assert.That(ZoneEconomy.Fund(state, _balance, 0), Is.False);
        }
        [Test] public void AllTenSitesConsumeTheirRecipesRewardOnceAndSurviveReplay()
        {
            var state = new BenchSnapshot { revision = 1, coins = 100000 };
            for (int z = 0; z < 2; z++) while (ZoneEconomy.Fund(state, _balance, z)) { }
            Assert.That(ZoneEconomy.Deliver(state, _balance, 1), Is.False, "Sites restore in order.");
            int expectedCoins = state.coins;
            for (int n = 0; n < 10; n++)
            {
                var s = _balance.zones[n / 5].sites[n % 5];
                for (int i = 0; i < s.wood; i++) { state.wood = 1; Assert.That(ZoneEconomy.Deliver(state, _balance, n), Is.True); Assert.That(state.wood, Is.Zero); }
                for (int i = 0; i < s.metal; i++) { state.metal = 1; Assert.That(ZoneEconomy.Deliver(state, _balance, n), Is.True); Assert.That(state.metal, Is.Zero); }
                expectedCoins += s.reward;
                Assert.That(state.coins, Is.EqualTo(expectedCoins)); Assert.That(ZoneEconomy.Complete(state.zones, _balance, n), Is.True);
                Assert.That(ZoneEconomy.Deliver(state, _balance, n), Is.False); Assert.That(state.coins, Is.EqualTo(expectedCoins));
            }
            Assert.That(_balance.IsProgressValid(state.zones), Is.True);
            var save = new BenchSave(_directory); save.Commit(state, 24);
            var loaded = new BenchSave(_directory).Load(24);
            Assert.That(JsonUtility.ToJson(loaded.zones), Is.EqualTo(JsonUtility.ToJson(state.zones)));
            var replay = BenchSave.CreateReplaySnapshot(loaded); save.Commit(replay, 24);
            loaded = new BenchSave(_directory).Load(24);
            Assert.That(loaded.coins, Is.EqualTo(expectedCoins));
            Assert.That(JsonUtility.ToJson(loaded.zones), Is.EqualTo(JsonUtility.ToJson(state.zones)));
        }
        [Test] public void LockedSitesAndMissingMaterialsDoNotChangeWalletOrProgress()
        {
            var state = new BenchSnapshot { coins = _balance.zones[0].unlockCost + 20, wood = 12 };
            Assert.That(ZoneEconomy.Deliver(state, _balance, 0), Is.False); Assert.That(state.wood, Is.EqualTo(12));
            while (ZoneEconomy.Fund(state, _balance, 0)) { }
            state.wood = 0;
            Assert.That(ZoneEconomy.Deliver(state, _balance, 0), Is.False);
            Assert.That(state.zones.wood[0], Is.Zero); Assert.That(state.coins, Is.EqualTo(20));
        }
        [Test] public void FailedPublicationPreservesCoinsAndPaidAmount()
        {
            var save = new BenchSave(_directory); var live = new BenchSnapshot { revision = 1, coins = 50 };
            save.Commit(live, 24);
            var candidate = JsonUtility.FromJson<BenchSnapshot>(JsonUtility.ToJson(live)); candidate.revision++;
            Assert.That(ZoneEconomy.Fund(candidate, _balance, 0), Is.True);
            save.OnBeforeStagingWrite = (_, __) => throw new IOException("zone test write blocked");
            Assert.Throws<IOException>(() => save.Commit(candidate, 24));
            var loaded = new BenchSave(_directory).Load(24);
            Assert.That(loaded.coins, Is.EqualTo(50)); Assert.That(loaded.zones?.paid[0] ?? 0, Is.Zero); Assert.That(_balance.IsProgressValid(loaded.zones), Is.True);
        }
        [Test] public void LegacySavesDefaultToLockedAndMalformedZoneArraysAreRejected()
        {
            var old = JsonUtility.FromJson<BenchSnapshot>("{\"revision\":1,\"coins\":60}");
            Assert.That(old.zones?.paid[0] ?? 0, Is.Zero); Assert.That(old.zones?.paid[1] ?? 0, Is.Zero); Assert.That(_balance.IsProgressValid(old.zones), Is.True);
            var save = new BenchSave(_directory); save.Commit(old, 24);
            Assert.Throws<IOException>(() => save.Commit(new BenchSnapshot { revision = 2, zones = new ZoneProgress { paid = new[] { 0 } } }, 24));
            var invalid = new ZoneProgress(); invalid.paid[0] = _balance.zones[0].unlockCost + 1;
            Assert.That(_balance.IsProgressValid(invalid), Is.False);
        }
    }
}
