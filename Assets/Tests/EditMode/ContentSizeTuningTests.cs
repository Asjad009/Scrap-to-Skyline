using System;
using System.IO;
using Games.ScrapToSkyline.Editor;
using Games.ScrapToSkyline.Gameplay;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Games.ScrapToSkyline.EditorTests
{
    public sealed class ContentSizeTuningTests
    {
        private string _directory;

        [SetUp]
        public void SetUp()
        {
            _directory = Path.Combine(Path.GetTempPath(), "STSTuning-" + Guid.NewGuid().ToString("N"));
        }

        [TearDown]
        public void TearDown()
        {
            if (Directory.Exists(_directory)) Directory.Delete(_directory, true);
        }

        [Test]
        public void RestorationInteractionDefaultsAndCustomTuningPreserved()
        {
            var go = new GameObject("TestBench");
            try
            {
                var objective = go.AddComponent<BenchObjective>();
                Assert.That(objective.RestorationPadRadius, Is.EqualTo(1.4f));
                Assert.That(objective.RestorationStandStillSeconds, Is.EqualTo(0.3f));

                var customZones = ScriptableObject.CreateInstance<ZoneExpansionBalance>();
                customZones.padRadius = 2.2f;
                customZones.standStillSeconds = 0.55f;
                objective.ZoneBalance = customZones;

                Assert.That(objective.RestorationPadRadius, Is.EqualTo(2.2f));
                Assert.That(objective.RestorationStandStillSeconds, Is.EqualTo(0.55f));
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(go);
            }
        }

        [Test]
        public void HelperCapacitySerializedAndNonDefaultConfigurationSupported()
        {
            var helperBalance = ScriptableObject.CreateInstance<HelperBalance>();
            Assert.That(helperBalance.MaxPerZone, Is.EqualTo(2));
            Assert.That(helperBalance.hireCosts, Is.EqualTo(new[] { 40, 80 }));

            // Configure non-default capacity of 3
            helperBalance.maxPerZone = 3;
            helperBalance.hireCosts = new[] { 30, 60, 90 };
            Assert.That(helperBalance.MaxPerZone, Is.EqualTo(3));

            // Rejects mismatched costs or zero/negative capacity
            helperBalance.hireCosts = new[] { 30, 60 };
            Assert.That(helperBalance.IsValid(), Is.False);

            helperBalance.maxPerZone = 0;
            Assert.That(helperBalance.IsValid(), Is.False);
        }

        [Test]
        public void HelperSaveValidationDerivesFromConfigAndPreservesPurchases()
        {
            var config3 = new SaveValidationConfig { maxHelperPerZone = 3 };
            var save3 = new BenchSave(_directory, config3);
            var snapshot = new BenchSnapshot { revision = 1, helperHires = new[] { 3, 2 } };
            save3.Commit(snapshot, 24);

            var loaded = save3.Load(24);
            Assert.That(loaded.helperHires, Is.EqualTo(new[] { 3, 2 }), "Purchased helpers must not be deleted on load.");

            // Default save (capacity 2) should reject 3 helpers
            string dir2 = Path.Combine(Path.GetTempPath(), "STSHelperDefault-" + Guid.NewGuid().ToString("N"));
            try
            {
                var defaultSave = new BenchSave(dir2);
                Assert.Throws<IOException>(() => defaultSave.Commit(new BenchSnapshot { revision = 1, helperHires = new[] { 3, 0 } }, 24));
            }
            finally
            {
                if (Directory.Exists(dir2)) Directory.Delete(dir2, true);
            }
        }

        [Test]
        public void UpgradeTracksSupportDifferingLengthsAndDerivedLimits()
        {
            var balance = ScriptableObject.CreateInstance<CartUpgradeBalance>();
            balance.ConfigureTrack(CartUpgrade.Capacity, new[] { 25, 50 }, new[] { 12f, 16f, 20f });
            balance.ConfigureTrack(CartUpgrade.MoveSpeed, new[] { 20, 35, 55, 80 }, new[] { 4f, 4.4f, 4.8f, 5.2f, 5.6f });
            balance.ConfigureTrack(CartUpgrade.CollectSpeed, new[] { 15, 30, 45 }, new[] { 0.12f, 0.09f, 0.06f, 0.03f });

            Assert.That(balance.GetMaxLevel(CartUpgrade.Capacity), Is.EqualTo(2));
            Assert.That(balance.GetMaxLevel(CartUpgrade.MoveSpeed), Is.EqualTo(4));
            Assert.That(balance.GetMaxLevel(CartUpgrade.CollectSpeed), Is.EqualTo(3));

            Assert.That(balance.Capacity(2), Is.EqualTo(20));
            Assert.That(balance.Cost(CartUpgrade.Capacity, 1), Is.EqualTo(50));
            Assert.That(balance.Cost(CartUpgrade.Capacity, 2), Is.EqualTo(0));
            Assert.That(balance.Value(CartUpgrade.Capacity, 10), Is.EqualTo(20f), "Clamps safely to track length.");
            Assert.That(balance.IsValid(), Is.True);
        }

        [Test]
        public void ShortenedUpgradeTrackClampsWithoutResettingOrCorruptingSave()
        {
            // Player previously reached level 5 on move speed
            var fullConfig = new SaveValidationConfig { maxMoveSpeedLevel = 5 };
            var initialSave = new BenchSave(_directory, fullConfig);
            initialSave.Commit(new BenchSnapshot { revision = 1, moveSpeedLevel = 5, coins = 50 }, 24);

            // Designer shortens move speed track to max level 3
            var shortenedConfig = new SaveValidationConfig { maxMoveSpeedLevel = 3 };
            var shortenedSave = new BenchSave(_directory, shortenedConfig);

            var loaded = shortenedSave.Load(24);
            Assert.That(loaded, Is.Not.Null, "Save must not be marked corrupt.");
            Assert.That(loaded.moveSpeedLevel, Is.EqualTo(3), "Level must clamp to track limit rather than reset to 0.");
            Assert.That(loaded.coins, Is.EqualTo(50));
        }

        [Test]
        public void UnequalZoneSiteCountsLayoutIndexingAndDeliveryRules()
        {
            // Zone 0 has 2 sites, Zone 1 has 3 sites (total 5 sites)
            var layout = new ZoneSiteLayout(new[] { 2, 3 });
            Assert.That(layout.ZoneCount, Is.EqualTo(2));
            Assert.That(layout.TotalSites, Is.EqualTo(5));
            Assert.That(layout.GetZoneOffset(0), Is.EqualTo(0));
            Assert.That(layout.GetZoneOffset(1), Is.EqualTo(2));

            Assert.That(layout.ToGlobalIndex(0, 0), Is.EqualTo(0));
            Assert.That(layout.ToGlobalIndex(0, 1), Is.EqualTo(1));
            Assert.That(layout.ToGlobalIndex(1, 0), Is.EqualTo(2));
            Assert.That(layout.ToGlobalIndex(1, 2), Is.EqualTo(4));

            Assert.That(layout.TryGetLocalIndex(1, out int z0, out int i0), Is.True);
            Assert.That(z0, Is.EqualTo(0)); Assert.That(i0, Is.EqualTo(1));

            Assert.That(layout.TryGetLocalIndex(3, out int z1, out int i1), Is.True);
            Assert.That(z1, Is.EqualTo(1)); Assert.That(i1, Is.EqualTo(1));

            Assert.That(layout.TryGetLocalIndex(5, out _, out _), Is.False);
        }

        [Test]
        public void ZoneProgressMigrationPreservesSiteMappingsAcrossLayoutChanges()
        {
            // Old progress from 5+5 layout: Zone 1 Site 0 had 8 wood, 4 metal (old index 5)
            var old = new ZoneProgress(2, 10);
            old.paid[0] = 80;
            old.paid[1] = 240;
            old.wood[5] = 8;
            old.metal[5] = 4;

            // Migrate to a layout where Zone 0 has 3 sites and Zone 1 has 4 sites
            var newLayout = new ZoneSiteLayout(new[] { 3, 4 });
            var migrated = ZoneProgress.Migrate(old, ZoneSiteLayout.Default, newLayout);

            Assert.That(migrated.paid, Is.EqualTo(new[] { 80, 240 }));
            Assert.That(migrated.wood.Length, Is.EqualTo(7));
            // In new layout, Zone 1 Site 0 is at global index 3 (offset=3, local=0)
            Assert.That(migrated.wood[3], Is.EqualTo(8), "Zone 1 Site 0 progress must map to new global index 3.");
            Assert.That(migrated.metal[3], Is.EqualTo(4));
            Assert.That(migrated.wood[0], Is.EqualTo(0));
        }

        [Test]
        public void LegacySaveWithoutHelperOrZoneDataLoadsCleanly()
        {
            var save = new BenchSave(_directory);
            var legacy = JsonUtility.FromJson<BenchSnapshot>("{\"revision\":1,\"delivered\":6,\"coins\":100}");
            save.Commit(legacy, 24);

            var loaded = save.Load(24);
            Assert.That(loaded.delivered, Is.EqualTo(6));
            Assert.That(loaded.coins, Is.EqualTo(100));
            Assert.That(loaded.helperHires, Is.EqualTo(new[] { 0, 0 }));
            Assert.That(loaded.zones, Is.Null);
        }
    }
}
