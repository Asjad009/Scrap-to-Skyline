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
    public sealed class HelperWorkerYardTests
    {
        private string _directory;
        private BenchObjective Owner => Object.FindAnyObjectByType<BenchObjective>();
        private HelperWorkforce Helpers => Object.FindAnyObjectByType<HelperWorkforce>();
        private CollectService Collector => Object.FindAnyObjectByType<CollectService>();
        private CharacterController Player => GameObject.Find("WorkerCart").GetComponent<CharacterController>();
        private static ZoneExpansionBalance Balance => UnityEditor.AssetDatabase.LoadAssetAtPath<ZoneExpansionBalance>("Assets/Games/ScrapToSkyline/Content/ZoneExpansionBalance.asset");
        private static int Hire(int i) => Balance.helpers.hireCosts[i];
        private const int Start = 2000;
        [SetUp] public void SetUp() { BenchObjective.ProgressionOverride = ProgressionBalance.CreateNeutral(); _directory = Path.Combine(Path.GetTempPath(), "STSHelperYard-" + Guid.NewGuid().ToString("N")); SceneManager.sceneLoaded += Configure; }
        private void Configure(Scene scene, LoadSceneMode mode) { if (Owner != null) Owner.SaveDirectory = _directory; }
        [UnityTearDown] public IEnumerator TearDown()
        {
            SceneManager.sceneLoaded -= Configure;
            BenchObjective.ProgressionOverride = null;
            if (Owner != null) Object.DestroyImmediate(Owner);
            yield return null;
            if (Directory.Exists(_directory)) Directory.Delete(_directory, true);
        }
        private IEnumerator Load() { yield return SceneManager.LoadSceneAsync("Yard_001"); yield return null; Object.FindAnyObjectByType<YardControls>().SetPaused(false); }
        private void Move(Vector3 position) { Player.enabled = false; Player.transform.position = position; Player.enabled = true; Physics.SyncTransforms(); }
        private static IEnumerator WaitFor(Func<bool> ready)
        {
            float end = Time.realtimeSinceStartup + 12;
            while (!ready() && Time.realtimeSinceStartup < end) yield return null;
            Assert.That(ready(), Is.True, "Helper transaction did not reach its expected state.");
        }
        private static BenchSnapshot Seed(int coins = Start, int hires = 0) => new BenchSnapshot
        {
            revision = 1, coins = coins, helperHires = new[] { hires, 0 }, zones = new ZoneProgress { paid = new[] { Balance.zones[0].unlockCost, Balance.zones[1].unlockCost } }
        };
        private IEnumerator AdvanceUntil(Func<bool> ready)
        {
            float end = Time.realtimeSinceStartup + 12;
            while (!ready() && Time.realtimeSinceStartup < end) { Helpers.Step(10); yield return null; }
            Assert.That(ready(), Is.True, "Waypoint helper did not finish its supply/delivery loop.");
        }
        [UnityTest] public IEnumerator HirePadsChargeOncePerVisitCapAtTwoAndReloadPooledWorkers()
        {
            new BenchSave(_directory).Commit(Seed(), 24); yield return Load();
            Assert.That(Helpers.PoolCount, Is.EqualTo(4)); Assert.That(Helpers.ActiveCount, Is.Zero);
            Assert.That(Owner.TryHireHelper(0), Is.False, "Cannot hire remotely.");
            Move(Helpers.HirePosition(0));
            yield return WaitFor(() => Owner.HelperHires(0) == 1 && !Owner.IsSaving);
            Assert.That(Owner.Coins, Is.EqualTo(Start - Hire(0)));
            yield return new WaitForSeconds(.4f);
            Assert.That(Owner.HelperHires(0), Is.EqualTo(1), "Standing still must not buy the second helper accidentally.");
            Move(new Vector3(18, 0, -5)); yield return null;
            Move(Helpers.HirePosition(0));
            yield return WaitFor(() => Owner.HelperHires(0) == 2 && !Owner.IsSaving);
            Assert.That(Owner.Coins, Is.EqualTo(Start - Hire(0) - Hire(1)));
            Assert.That(Owner.TryHireHelper(0), Is.False);
            Move(Helpers.HirePosition(1));
            yield return WaitFor(() => Owner.HelperHires(1) == 1 && !Owner.IsSaving);
            Move(new Vector3(36, 0, -5)); yield return null;
            Move(Helpers.HirePosition(1));
            yield return WaitFor(() => Owner.HelperHires(1) == 2 && !Owner.IsSaving);
            Assert.That(Owner.TryHireHelper(1), Is.False);
            Assert.That(Owner.Coins, Is.EqualTo(Start - 2 * (Hire(0) + Hire(1))));
            Move(new Vector3(0, 0, 1));
            Collector.Inventory.TryAdd(MaterialType.Wood, 4);
            yield return WaitFor(() => !Owner.IsSaving && new BenchSave(_directory).Load(24).wood == 4);
            yield return Load();
            Assert.That(Owner.HelperHires(0), Is.EqualTo(2)); Assert.That(Owner.HelperHires(1), Is.EqualTo(2));
            Assert.That(Helpers.ActiveCount, Is.EqualTo(4)); Assert.That(Helpers.PoolCount, Is.EqualTo(4));
            Assert.That(Owner.Coins, Is.EqualTo(Start - 2 * (Hire(0) + Hire(1))));
        }
        [UnityTest] public IEnumerator LockedZoneNoCoinsAndPausePreventHiring()
        {
            new BenchSave(_directory).Commit(new BenchSnapshot { revision = 1 }, 24); yield return Load();
            Move(Helpers.HirePosition(0)); yield return new WaitForSeconds(.5f);
            Assert.That(Helpers.ActiveCount, Is.Zero); Assert.That(Owner.HelperHires(0), Is.Zero);
            Assert.That(Owner.TryHireHelper(1), Is.False);
            Assert.That(Helpers.Supply(0, MaterialType.Wood).gameObject.activeSelf, Is.False);
            yield return Load();
            var controls = Object.FindAnyObjectByType<YardControls>(); controls.SetPaused(true);
            yield return new WaitForSecondsRealtime(.4f);
            Assert.That(Owner.TryHireHelper(0), Is.False); controls.SetPaused(false);
        }
        [UnityTest] public IEnumerator ActualSupplyReservationsAndRespawnsReusePickupPool()
        {
            new BenchSave(_directory).Commit(Seed(), 24); yield return Load();
            var supply = Helpers.Supply(0, MaterialType.Wood);
            Assert.That(supply.Material, Is.EqualTo(MaterialType.Wood));
            var pickups = supply.GetComponentsInChildren<MaterialPickup>(); int initial = supply.ActiveCount;
            Assert.That(initial, Is.EqualTo(Balance.helpers.supplyCount)); Assert.That(pickups[0].TryReserve(), Is.True);
            Assert.That(supply.TakeLoad(99), Is.EqualTo(initial - 1)); Assert.That(supply.ActiveCount, Is.EqualTo(1));
            pickups[0].ReleaseReservation(); Assert.That(supply.TakeLoad(1), Is.EqualTo(1));
            yield return WaitFor(() => supply.ActiveCount == initial);
            Assert.That(supply.PoolCount, Is.EqualTo(initial));
        }
        [UnityTest] public IEnumerator WaypointCycleTargetsNearestInZoneAndKeepsPlayerCargo()
        {
            new BenchSave(_directory).Commit(Seed(Start, 1), 24); yield return Load();
            Collector.Inventory.TryAdd(MaterialType.Wood, 5); Collector.Inventory.TryAdd(MaterialType.Metal, 2);
            var controls = Object.FindAnyObjectByType<YardControls>();
            var helper = Helpers.transform.Find("Helper 0:0");
            Vector3 beforePause = helper.position; controls.SetPaused(true);
            yield return new WaitForSecondsRealtime(.3f); Helpers.Step(10);
            Assert.That(helper.position, Is.EqualTo(beforePause)); controls.SetPaused(false);
            Assert.That(Owner.NearestHelperSite(0, Owner.ZoneBalance.zones[0].sites[2].padPosition), Is.EqualTo(2));
            Assert.That(Owner.NearestHelperSite(1, Owner.ZoneBalance.zones[0].sites[2].padPosition), Is.GreaterThanOrEqualTo(5));
            int expected = Owner.NearestHelperSite(0, Helpers.Supply(0, MaterialType.Wood).transform.position, MaterialType.Wood);
            yield return AdvanceUntil(() => Owner.ZoneWood(expected) >= 3 && !Owner.IsSaving);
            Assert.That(Collector.Inventory.Wood, Is.EqualTo(5)); Assert.That(Collector.Inventory.Metal, Is.EqualTo(2));
            Assert.That(Owner.ZoneWood(5), Is.Zero);
            Assert.That(Helpers.PoolCount, Is.EqualTo(4));
            yield return Load(); Assert.That(Owner.ZoneWood(expected), Is.GreaterThanOrEqualTo(3));
            Assert.That(Owner.HelperHires(0), Is.EqualTo(1)); Assert.That(Helpers.ActiveCount, Is.EqualTo(1));
            Assert.That(Collector.Inventory.Total, Is.EqualTo(7));
        }
        [UnityTest] public IEnumerator TwoHelpersRetargetRacesFinishBothMaterialsAndRewardOnce()
        {
            yield return Load(); var balance = Owner.ZoneBalance;
            Object.DestroyImmediate(Owner); yield return null;
            var state = Seed(Start, 2);
            for (int i = 0; i < 5; i++) { state.zones.wood[i] = balance.zones[0].sites[i].wood; state.zones.metal[i] = balance.zones[0].sites[i].metal; }
            state.zones.wood[2] -= 3; state.zones.metal[2] -= 2;
            new BenchSave(_directory).Commit(state, 24); yield return Load();
            yield return AdvanceUntil(() => Owner.ZoneSiteComplete(2) && !Owner.IsSaving);
            Assert.That(Owner.Coins, Is.EqualTo(Start + balance.zones[0].sites[2].reward));
            for (int i = 0; i < 20; i++) { Helpers.Step(10); yield return null; }
            Assert.That(Owner.Coins, Is.EqualTo(Start + balance.zones[0].sites[2].reward));
            // Finished districts keep helpers busy selling scrap (neutral test prices pay nothing).
            Assert.That(Helpers.PoolCount, Is.EqualTo(4));
            yield return Load(); Assert.That(Owner.ZoneSiteComplete(2), Is.True);
        }
        [UnityTest] public IEnumerator FailedHireKeepsWalletAndExplicitRetryHiresOnce()
        {
            new BenchSave(_directory).Commit(Seed(), 24); yield return Load();
            string blocked = Path.Combine(_directory, "bench-0.json.tmp"); Directory.CreateDirectory(blocked);
            Move(Helpers.HirePosition(0)); yield return WaitFor(() => Owner.IsSaving); yield return WaitFor(() => !Owner.IsSaving);
            Assert.That(Owner.Coins, Is.EqualTo(Start)); Assert.That(Owner.HelperHires(0), Is.Zero); Assert.That(Helpers.ActiveCount, Is.Zero);
            Directory.Delete(blocked); Owner.RetrySave();
            Move(new Vector3(18, 0, -5)); yield return null; Move(Helpers.HirePosition(0));
            yield return WaitFor(() => Owner.HelperHires(0) == 1 && !Owner.IsSaving);
            Assert.That(Owner.Coins, Is.EqualTo(Start - Hire(0)));
        }
        [UnityTest] public IEnumerator FailedDeliveryRetainsHelperLoadAndRetryNeverDebitsPlayer()
        {
            new BenchSave(_directory).Commit(Seed(Start, 1), 24); yield return Load();
            Collector.Inventory.TryAdd(MaterialType.Metal, 2);
            string blocked = Path.Combine(_directory, "bench-0.json.tmp"); Directory.CreateDirectory(blocked);
            yield return AdvanceUntil(() => Helpers.DeliveryFailed && !Owner.IsSaving);
            int carried = Helpers.CarriedCount; Assert.That(carried, Is.GreaterThan(0));
            Assert.That(Collector.Inventory.Metal, Is.EqualTo(2));
            var before = new BenchSave(_directory).Load(24); Assert.That(before.zones.TotalWood, Is.Zero);
            for (int i = 0; i < 10; i++) Helpers.Step(10);
            Assert.That(Helpers.CarriedCount, Is.EqualTo(carried));
            Directory.Delete(blocked); Owner.RetrySave();
            yield return AdvanceUntil(() => !Owner.IsSaving && new BenchSave(_directory).Load(24).zones.TotalWood > 0);
            Assert.That(Collector.Inventory.Metal, Is.EqualTo(2));
            Assert.That(Helpers.DeliveryFailed, Is.False);
        }
    }
}
