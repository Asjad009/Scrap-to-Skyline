using System;
using System.IO;
using Games.ScrapToSkyline.Editor;
using Games.ScrapToSkyline.Gameplay;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Games.ScrapToSkyline.EditorTests
{
    public sealed class CartUpgradeTests
    {
        private string _directory;
        [SetUp] public void SetUp() => _directory = Path.Combine(Path.GetTempPath(), "STSUpgrades-" + Guid.NewGuid().ToString("N"));
        [TearDown] public void TearDown() { if (Directory.Exists(_directory)) Directory.Delete(_directory, true); }

        [Test]
        public void AuthoredYardReferencesTheBalanceAsset()
        {
            string guid = AssetDatabase.AssetPathToGUID(CartUpgradeSetup.BalancePath);
            Assert.That(guid, Is.Not.Empty);
            Assert.That(File.ReadAllText(ProjectSetup.YardPath), Does.Contain("_upgradeBalance: {fileID: 11400000, guid: " + guid));
        }

        [Test]
        public void AuthoredBalanceHasFivePaidLevelsAndImprovesEveryTrack()
        {
            var balance = AssetDatabase.LoadAssetAtPath<CartUpgradeBalance>(CartUpgradeSetup.BalancePath);
            Assert.That(balance, Is.Not.Null);
            Assert.That(balance.IsValid(), Is.True);
            Assert.That(balance.Capacity(0), Is.EqualTo(12));
            foreach (CartUpgrade kind in Enum.GetValues(typeof(CartUpgrade)))
            {
                for (int level = 0; level < CartUpgradeBalance.MaxLevel; level++)
                {
                    Assert.That(balance.Cost(kind, level), Is.Positive);
                    float next = balance.Value(kind, level + 1), current = balance.Value(kind, level);
                    Assert.That(kind == CartUpgrade.CollectSpeed ? next < current : next > current, Is.True);
                }
                Assert.That(balance.Cost(kind, CartUpgradeBalance.MaxLevel), Is.Zero);
            }
        }

        [Test]
        public void WalletUpgradesAndExpandedCargoSurviveDiskAndReplay()
        {
            var save = new BenchSave(_directory);
            save.Commit(new BenchSnapshot { revision = 1, coins = 123, capacityLevel = 5, moveSpeedLevel = 2, collectSpeedLevel = 3, wood = 18, metal = 6 }, 24);
            var loaded = new BenchSave(_directory).Load(24);
            Assert.That(loaded.coins, Is.EqualTo(123));
            Assert.That(loaded.wood + loaded.metal, Is.EqualTo(24));
            var replay = BenchSave.CreateReplaySnapshot(loaded);
            save.Commit(replay, 24);
            var nextRun = new BenchSave(_directory).Load(24);
            Assert.That(nextRun.runId, Is.Not.EqualTo(loaded.runId));
            Assert.That(nextRun.coins, Is.EqualTo(123));
            Assert.That(nextRun.capacityLevel, Is.EqualTo(5));
            Assert.That(nextRun.moveSpeedLevel, Is.EqualTo(2));
            Assert.That(nextRun.collectSpeedLevel, Is.EqualTo(3));
            Assert.That(nextRun.wood + nextRun.metal, Is.Zero);
        }

        [TestCase(-1, 0, 0, 0)]
        [TestCase(0, -1, 0, 0)]
        [TestCase(0, 31, 0, 0)]
        [TestCase(0, 0, 31, 0)]
        [TestCase(0, 0, 0, 31)]
        public void InvalidEconomyCannotReplaceDurableSave(int coins, int capacity, int move, int collect)
        {
            var save = new BenchSave(_directory);
            save.Commit(new BenchSnapshot { revision = 1, coins = 40 }, 24);
            Assert.Throws<IOException>(() => save.Commit(new BenchSnapshot { revision = 2, coins = coins, capacityLevel = capacity, moveSpeedLevel = move, collectSpeedLevel = collect }, 24));
            Assert.That(new BenchSave(_directory).Load(24).coins, Is.EqualTo(40));
        }
    }
}
