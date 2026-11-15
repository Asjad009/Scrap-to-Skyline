using System;
using System.Collections;
using System.IO;
using Games.ScrapToSkyline.Composition;
using Games.ScrapToSkyline.Gameplay;
using NUnit.Framework;
using Studio.Core.Inventory;
using Studio.Runtime.Collection;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using Object = UnityEngine.Object;

namespace Games.ScrapToSkyline.Tests
{
    /// <summary>
    /// First-session smoke test with the real progression balance: the first delivery pays coins and XP,
    /// the first restoration lands fast, an upgrade becomes affordable, and the HUD always names a goal.
    /// </summary>
    public sealed class FirstSessionTests
    {
        private string _directory;
        private BenchObjective Objective => Object.FindFirstObjectByType<BenchObjective>();
        private CollectService Collector => Object.FindFirstObjectByType<CollectService>();
        private Transform Player => GameObject.Find("WorkerCart").transform;

        [SetUp] public void SetUp()
        {
            BenchObjective.ProgressionOverride = null;
            _directory = Path.Combine(Path.GetTempPath(), "STSFirstSession-" + Guid.NewGuid().ToString("N"));
            SceneManager.sceneLoaded += Configure;
        }

        private void Configure(Scene scene, LoadSceneMode mode)
        {
            var objective = Object.FindFirstObjectByType<BenchObjective>();
            if (objective != null) objective.SaveDirectory = _directory;
        }

        [UnityTearDown] public IEnumerator TearDown()
        {
            SceneManager.sceneLoaded -= Configure;
            if (Objective != null) Object.DestroyImmediate(Objective);
            yield return null;
            if (Directory.Exists(_directory)) Directory.Delete(_directory, true);
        }

        private void Move(Vector3 position)
        {
            var controller = Player.GetComponent<CharacterController>(); controller.enabled = false;
            Player.position = position; controller.enabled = true; Physics.SyncTransforms();
        }

        private static IEnumerator WaitFor(Func<bool> ready, float seconds = 10f)
        {
            float end = Time.realtimeSinceStartup + seconds;
            while (!ready() && Time.realtimeSinceStartup < end) yield return null;
            Assert.That(ready(), Is.True, "First-session milestone was not reached in time.");
        }

        [UnityTest]
        public IEnumerator FirstDeliveryPaysCoinsXpAndUnlocksAnUpgradeQuickly()
        {
            yield return SceneManager.LoadSceneAsync("Yard_001"); yield return null;
            Object.FindFirstObjectByType<YardControls>().SetPaused(false);
            var o = Objective;
            Assert.That(o.Coins, Is.Zero);
            Assert.That(o.PlayerLevel, Is.EqualTo(1));
            Assert.That(o.TryGetGoal(out string goal, out _), Is.True);
            Assert.That(goal, Does.Contain("Bench"));

            float start = Time.realtimeSinceStartup;
            Collector.Inventory.TryAdd(MaterialType.Wood, BenchSave.BenchWoodGoal);
            Move(GameObject.Find("Bench delivery pad").transform.position);
            yield return WaitFor(() => o.Coins > 0);
            Assert.That(Time.realtimeSinceStartup - start, Is.LessThan(10f), "First coins within 10 s of delivering.");
            yield return WaitFor(() => o.IsBenchComplete && !o.IsSaving);
            Assert.That(Time.realtimeSinceStartup - start, Is.LessThan(30f), "First restoration within 30 s.");

            int itemCoins = BenchSave.BenchWoodGoal * o.Progression.ItemCoins(0);
            Assert.That(o.Coins, Is.GreaterThanOrEqualTo(o.UpgradeBalance.RestorationCoins(0) + itemCoins), "Restoration + per-item coins are paid once.");
            Assert.That(o.PlayerXp > 0 || o.PlayerLevel > 1, Is.True, "Deliveries and restorations grant XP.");
            Assert.That(o.Coins, Is.GreaterThanOrEqualTo(o.UpgradeBalance.Cost(CartUpgrade.Capacity, 0)), "First upgrade is affordable right away.");
            Assert.That(o.DailyTaskCount, Is.GreaterThan(0), "Daily tasks are available on the first day.");

            // Reload: rewards are durable and never granted twice.
            int coins = o.Coins; long xp = o.PlayerXp; int level = o.PlayerLevel;
            yield return SceneManager.LoadSceneAsync("Yard_001"); yield return null;
            Assert.That(Objective.Coins, Is.EqualTo(coins));
            Assert.That(Objective.PlayerXp, Is.EqualTo(xp));
            Assert.That(Objective.PlayerLevel, Is.EqualTo(level));
            Assert.That(Objective.TryGetGoal(out goal, out _), Is.True);
            Assert.That(goal, Is.Not.Empty);
        }

        [UnityTest]
        public IEnumerator QueuedRewardSurvivesAnInFlightSaveExactlyOnce()
        {
            yield return SceneManager.LoadSceneAsync("Yard_001"); yield return null;
            Object.FindFirstObjectByType<YardControls>().SetPaused(false);
            var o = Objective;
            Collector.Inventory.TryAdd(MaterialType.Wood, 2);
            Move(GameObject.Find("Bench delivery pad").transform.position);
            yield return WaitFor(() => o.IsSaving);
            // A reward arriving mid-save must neither overwrite that save nor be lost.
            Assert.That(o.AwardCoins(77), Is.True);
            Move(new Vector3(0f, 0f, 1f));
            yield return WaitFor(() => !o.IsSaving && !o.HasPendingRewards);
            int expected = 77 + new BenchSave(_directory).Load(o.UpgradeBalance.Capacity(o.UpgradeBalance.MaxLevelOf(CartUpgrade.Capacity))).delivered * o.Progression.ItemCoins(0);
            Assert.That(o.Coins, Is.EqualTo(expected));
            yield return SceneManager.LoadSceneAsync("Yard_001"); yield return null;
            Assert.That(Objective.Coins, Is.EqualTo(expected));
        }
    }
}
