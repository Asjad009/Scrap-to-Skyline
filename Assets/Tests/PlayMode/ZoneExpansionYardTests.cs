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
    public sealed class ZoneExpansionYardTests
    {
        private string _directory;
        private BenchObjective Owner => Object.FindAnyObjectByType<BenchObjective>();
        private ZoneExpansion World => Object.FindAnyObjectByType<ZoneExpansion>();
        private CollectService Collector => Object.FindAnyObjectByType<CollectService>();
        private CharacterController Player => GameObject.Find("WorkerCart").GetComponent<CharacterController>();
        [SetUp] public void SetUp() { BenchObjective.ProgressionOverride = ProgressionBalance.CreateNeutral(); _directory = Path.Combine(Path.GetTempPath(), "STSZoneYard-" + Guid.NewGuid().ToString("N")); SceneManager.sceneLoaded += Configure; }
        private void Configure(Scene scene, LoadSceneMode mode) { var o = Owner; if (o != null) o.SaveDirectory = _directory; }
        [UnityTearDown] public IEnumerator TearDown()
        {
            SceneManager.sceneLoaded -= Configure; BenchObjective.ProgressionOverride = null; if (Owner != null) Object.DestroyImmediate(Owner); yield return null;
            if (Directory.Exists(_directory)) Directory.Delete(_directory, true);
        }
        private IEnumerator Load() { yield return SceneManager.LoadSceneAsync("Yard_001"); yield return null; Object.FindAnyObjectByType<YardControls>().SetPaused(false); }
        private void Move(Vector3 position) { Player.enabled = false; Player.transform.position = position; Player.enabled = true; Physics.SyncTransforms(); }
        private static IEnumerator WaitFor(Func<bool> ready)
        {
            float end = Time.realtimeSinceStartup + 12;
            while (!ready() && Time.realtimeSinceStartup < end) yield return null;
            Assert.That(ready(), Is.True, "Zone transaction did not reach its expected durable state.");
        }
        [UnityTest] public IEnumerator PartialUnlockPausesReloadsAndOpensOnlyAfterFullPayment()
        {
            new BenchSave(_directory).Commit(new BenchSnapshot { revision = 1, coins = 23 }, 24);
            yield return Load();
            Assert.That(World.BarrierVisible(0), Is.True); Assert.That(World.BarrierVisible(1), Is.True);
            Assert.That(Owner.TryZoneTransaction(0), Is.False, "Remote payment is not allowed.");
            Move(Owner.ZoneBalance.zones[0].unlockPadPosition);
            var controls = Object.FindAnyObjectByType<YardControls>(); controls.SetPaused(true);
            yield return new WaitForSecondsRealtime(.5f); Assert.That(Owner.ZonePaid(0), Is.Zero);
            controls.SetPaused(false); yield return WaitFor(() => Owner.Coins == 0 && !Owner.IsSaving);
            Assert.That(Owner.ZonePaid(0), Is.EqualTo(23)); Assert.That(World.BarrierVisible(0), Is.True);
            Player.Move(Vector3.right * 6); Assert.That(Player.transform.position.x, Is.LessThan(8.75f), "Unpaid gate must physically block the cart.");
            yield return Load(); Assert.That(Owner.ZonePaid(0), Is.EqualTo(23));
            Collector.Inventory.TryAdd(MaterialType.Wood, 6); Move(GameObject.Find("Bench delivery pad").transform.position);
            yield return WaitFor(() => Owner.IsBenchComplete && !Owner.IsSaving);
            int reward = Owner.UpgradeBalance.RestorationCoins(0);
            Assert.That(Owner.Coins, Is.EqualTo(reward));
            int gate = Owner.ZoneBalance.zones[0].unlockCost;
            Owner.AwardCoins(gate - 23 - reward + 3);
            yield return WaitFor(() => Owner.Coins == gate - 23 + 3 && !Owner.IsSaving);
            Move(Owner.ZoneBalance.zones[0].unlockPadPosition);
            yield return WaitFor(() => Owner.ZoneUnlocked(0) && !Owner.IsSaving);
            Assert.That(Owner.Coins, Is.EqualTo(3)); Assert.That(World.BarrierVisible(0), Is.False);
            Player.Move(Vector3.right * 5); Assert.That(Player.transform.position.x, Is.GreaterThan(9));
            yield return new WaitForSeconds(.8f);
            Assert.That(Player.transform.position.y, Is.GreaterThan(-.15f), "Expanded ground must support the player on the existing WorldObstacle layer.");
            Assert.That(Camera.main.transform.position.x, Is.GreaterThan(5.5f), "Camera must follow into the expanded yard.");
            yield return Load(); Assert.That(Owner.ZoneUnlocked(0), Is.True); Assert.That(World.BarrierVisible(0), Is.False);
            Assert.That(Owner.Coins, Is.EqualTo(3)); Assert.That(Owner.ZoneUnlocked(1), Is.False);
        }
        [UnityTest] public IEnumerator SiteShowsBuildPartsConsumesCargoAndRewardsOnceAcrossReload()
        {
            var zb = UnityEditor.AssetDatabase.LoadAssetAtPath<ZoneExpansionBalance>("Assets/Games/ScrapToSkyline/Content/ZoneExpansionBalance.asset");
            var site0 = zb.zones[0].sites[0];
            var seed = new BenchSnapshot { revision = 1, coins = 100, zones = new ZoneProgress() }; seed.zones.paid[0] = zb.zones[0].unlockCost;
            seed.zones.wood[0] = site0.wood - 8; seed.zones.metal[0] = site0.metal - 4;
            new BenchSave(_directory).Commit(seed, 24); yield return Load();
            int expected = 100 + site0.reward;
            Collector.Inventory.TryAdd(MaterialType.Wood, 8); Collector.Inventory.TryAdd(MaterialType.Metal, 4);
            Move(Owner.ZoneBalance.zones[0].sites[0].padPosition);
            yield return WaitFor(() => Owner.ZoneWood(0) > site0.wood - 8 && !Owner.IsSaving);
            Assert.That(Player.transform.position.y, Is.GreaterThan(-.15f), "The cart must stay above the workshop floor while delivering.");
            Assert.That(World.VisibleParts(0), Is.GreaterThan(0)); Assert.That(World.BrokenVisible(0), Is.False);
            Capture("workshop-building");
            yield return WaitFor(() => Owner.ZoneSiteComplete(0) && !Owner.IsSaving);
            Assert.That(Collector.Inventory.Total, Is.Zero); Assert.That(Owner.Coins, Is.EqualTo(expected));
            Assert.That(World.RestoredVisible(0), Is.True); Assert.That(World.VisibleParts(0), Is.Zero);
            yield return new WaitForSeconds(.5f); Assert.That(Owner.Coins, Is.EqualTo(expected));
            yield return Load(); Assert.That(Owner.ZoneSiteComplete(0), Is.True); Assert.That(World.RestoredVisible(0), Is.True); Assert.That(Owner.Coins, Is.EqualTo(expected));
            Move(new Vector3(18, 0, 0)); yield return new WaitForSeconds(.8f); Capture("workshop-restored");
            Assert.That(Object.FindAnyObjectByType<YardHud>().JobTitle, Is.EqualTo("Street lamp"));
        }
        [UnityTest] public IEnumerator FailedGateSaveKeepsCoinsAndBarrierUntilLeavingAndRetrying()
        {
            new BenchSave(_directory).Commit(new BenchSnapshot { revision = 1, coins = 50 }, 24);
            yield return Load(); string blocked = Path.Combine(_directory, "bench-0.json.tmp"); Directory.CreateDirectory(blocked);
            Move(Owner.ZoneBalance.zones[0].unlockPadPosition);
            yield return WaitFor(() => World.CurrentTarget == 0 && Owner.IsSaving);
            yield return WaitFor(() => !Owner.IsSaving);
            Assert.That(Owner.Coins, Is.EqualTo(50)); Assert.That(Owner.ZonePaid(0), Is.Zero); Assert.That(World.BarrierVisible(0), Is.True);
            yield return new WaitForSeconds(.4f); Assert.That(Owner.ZonePaid(0), Is.Zero, "Failed writes must not retry every frame.");
            Directory.Delete(blocked); Move(new Vector3(0, 0, 1)); yield return null;
            Move(Owner.ZoneBalance.zones[0].unlockPadPosition);
            yield return WaitFor(() => Owner.Coins == 0 && !Owner.IsSaving);
            Assert.That(Owner.ZonePaid(0), Is.EqualTo(50)); Assert.That(World.BarrierVisible(0), Is.True);
            yield return Load(); Assert.That(Owner.ZonePaid(0), Is.EqualTo(50)); Assert.That(Owner.Coins, Is.Zero);
        }
        [UnityTest] public IEnumerator RiversideStagesAndCompletedSitesSurviveReplayWithUpgrades()
        {
            yield return Load();
            var balance = Owner.ZoneBalance;
            Object.DestroyImmediate(Owner); yield return null;
            var state = new BenchSnapshot { revision = 1, coins = 200, capacityLevel = 1, moveSpeedLevel = 1, collectSpeedLevel = 1, zones = new ZoneProgress() };
            state.zones.paid[0] = balance.zones[0].unlockCost; state.zones.paid[1] = balance.zones[1].unlockCost;
            for (int i = 0; i < 9; i++) { var s = balance.zones[i / 5].sites[i % 5]; state.zones.wood[i] = s.wood; state.zones.metal[i] = s.metal; }
            var last = balance.zones[1].sites[4]; state.zones.wood[9] = last.wood; state.zones.metal[9] = last.metal - 1; state.metal = 1;
            new BenchSave(_directory).Commit(state, 24); yield return Load();
            Assert.That(World.BarrierVisible(1), Is.False); Assert.That(World.VisibleParts(9), Is.GreaterThan(0));
            Move(Owner.ZoneBalance.zones[1].sites[4].padPosition);
            yield return WaitFor(() => Owner.ZoneSiteComplete(9) && !Owner.IsSaving);
            Assert.That(Owner.Coins, Is.EqualTo(200 + last.reward)); Assert.That(World.RestoredVisible(9), Is.True);
            Move(new Vector3(36, 0, 0)); yield return new WaitForSeconds(1);
            Assert.That(Player.transform.position.y, Is.GreaterThan(-.15f), "Riverside floor must support the cart.");
            Capture("riverside-restored");
            Owner.ConfirmReplay(); yield return WaitFor(() => !Owner.IsSaving);
            Assert.That(Owner.ZoneUnlocked(0) && Owner.ZoneUnlocked(1), Is.True);
            for (int i = 0; i < 10; i++) Assert.That(Owner.ZoneSiteComplete(i), Is.True);
            Assert.That(Owner.UpgradeLevel(CartUpgrade.Capacity), Is.EqualTo(1)); Assert.That(Collector.Inventory.Capacity, Is.EqualTo(Owner.UpgradeBalance.Capacity(1)));
            yield return Load(); Assert.That(Owner.ZoneSiteComplete(9), Is.True); Assert.That(Owner.Coins, Is.EqualTo(200 + last.reward));
        }
        private static void Capture(string name)
        {
            if (SystemInfo.graphicsDeviceType == UnityEngine.Rendering.GraphicsDeviceType.Null) return;
            var camera = Camera.main; var oldTarget = camera.targetTexture; var oldActive = RenderTexture.active;
            var rt = new RenderTexture(720, 720, 24); var tex = new Texture2D(720, 720, TextureFormat.RGB24, false);
            try
            {
                camera.targetTexture = rt; camera.Render(); RenderTexture.active = rt; tex.ReadPixels(new Rect(0, 0, 720, 720), 0, 0); tex.Apply();
                var pixels = tex.GetPixels32(); var data = new byte[54 + 720 * 720 * 3]; data[0] = 66; data[1] = 77; data[10] = 54; data[14] = 40; data[26] = 1; data[28] = 24;
                Buffer.BlockCopy(BitConverter.GetBytes(data.Length), 0, data, 2, 4); Buffer.BlockCopy(BitConverter.GetBytes(720), 0, data, 18, 4); Buffer.BlockCopy(BitConverter.GetBytes(720), 0, data, 22, 4);
                for (int i = 0, n = 54; i < pixels.Length; i++) { data[n++] = pixels[i].b; data[n++] = pixels[i].g; data[n++] = pixels[i].r; }
                string folder = Path.Combine(Application.dataPath, "../Logs/zone-expansion"); Directory.CreateDirectory(folder); File.WriteAllBytes(Path.Combine(folder, name + ".bmp"), data);
            }
            finally { camera.targetTexture = oldTarget; RenderTexture.active = oldActive; rt.Release(); Object.Destroy(rt); Object.Destroy(tex); }
        }
    }
}
