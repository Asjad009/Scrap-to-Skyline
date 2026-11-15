using System;
using System.IO;
using Games.ScrapToSkyline.Editor;
using Games.ScrapToSkyline.Gameplay;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Games.ScrapToSkyline.EditorTests
{
    public sealed class HelperWorkerTests
    {
        private string _directory;
        [SetUp] public void SetUp() => _directory = Path.Combine(Path.GetTempPath(), "STSHelpers-" + Guid.NewGuid().ToString("N"));
        [TearDown] public void TearDown() { if (Directory.Exists(_directory)) Directory.Delete(_directory, true); }
        [Test] public void AuthoredBalanceReusesExistingArtAndSmallLoads()
        {
            var zones = AssetDatabase.LoadAssetAtPath<ZoneExpansionBalance>(ZoneExpansionSetup.BalancePath);
            var b = zones.helpers;
            Assert.That(b, Is.Not.Null); Assert.That(b.IsValid(), Is.True);
            Assert.That(b.loadCapacity, Is.EqualTo(3)); Assert.That(b.hireCosts, Is.EqualTo(new[] { 120, 300 }));
            Assert.That(AssetDatabase.GetAssetPath(b.workerPrefab), Does.EndWith("Worker/Worker.prefab"));
            Assert.That(b.woodPrefab.Material, Is.EqualTo(Studio.Core.Inventory.MaterialType.Wood));
            Assert.That(b.metalPrefab.Material, Is.EqualTo(Studio.Core.Inventory.MaterialType.Metal));
        }
        [Test] public void HiresSurviveSaveReplayAndCopiesDoNotAlias()
        {
            var save = new BenchSave(_directory);
            save.Commit(new BenchSnapshot { revision = 1, coins = 12, helperHires = new[] { 2, 1 } }, 24);
            var loaded = new BenchSave(_directory).Load(24);
            Assert.That(loaded.helperHires, Is.EqualTo(new[] { 2, 1 }));
            var replay = BenchSave.CreateReplaySnapshot(loaded);
            replay.helperHires[1] = 2;
            Assert.That(loaded.helperHires[1], Is.EqualTo(1));
            save.Commit(replay, 24);
            Assert.That(new BenchSave(_directory).Load(24).helperHires, Is.EqualTo(new[] { 2, 2 }));
        }
        [TestCase(-1, 0)] [TestCase(3, 0)] [TestCase(0, 3)]
        public void InvalidHireCountsAreRejected(int first, int second)
        {
            Assert.Throws<IOException>(() => new BenchSave(_directory).Commit(new BenchSnapshot { revision = 1, helperHires = new[] { first, second } }, 24));
        }
        [Test] public void MalformedArrayIsRejectedAndLegacySnapshotNeedsNoMigration()
        {
            var save = new BenchSave(_directory);
            var legacy = JsonUtility.FromJson<BenchSnapshot>("{\"revision\":1,\"coins\":60}");
            Assert.That(legacy.helperHires ?? new int[2], Is.EqualTo(new[] { 0, 0 }));
            save.Commit(legacy, 24);
            Assert.That(new BenchSave(_directory).Load(24).coins, Is.EqualTo(60));
            Assert.Throws<IOException>(() => save.Commit(new BenchSnapshot { revision = 2, helperHires = new[] { 1 } }, 24));
        }
        [Test] public void NearestSiteProgressMayBeSavedBeforeMarkedPlayerSite()
        {
            var balance = AssetDatabase.LoadAssetAtPath<ZoneExpansionBalance>(ZoneExpansionSetup.BalancePath);
            var progress = new ZoneProgress(); progress.paid[0] = balance.zones[0].unlockCost;
            progress.wood[2] = 3;
            Assert.That(balance.IsProgressValid(progress), Is.True);
            progress.paid[0] = 0;
            Assert.That(balance.IsProgressValid(progress), Is.False);
        }
    }
}
