using System;
using System.Collections;
using System.IO;
using Games.ScrapToSkyline.Composition;
using Games.ScrapToSkyline.Gameplay;
using NUnit.Framework;
using Studio.Core.Inventory;
using Studio.Runtime.Collection;
using Studio.Runtime.Input;
using Studio.Runtime.Movement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace Games.ScrapToSkyline.Tests
{
    public sealed class CartUpgradeYardTests
    {
        private string _directory;
        private BenchObjective Objective => Object.FindFirstObjectByType<BenchObjective>();
        private CollectService Collector => Object.FindFirstObjectByType<CollectService>();
        private CartUpgradePad Pad => Object.FindFirstObjectByType<CartUpgradePad>();
        private Transform Player => GameObject.Find("WorkerCart").transform;
        [SetUp] public void SetUp()
        {
            _directory = Path.Combine(Path.GetTempPath(), "STSUpgradeYard-" + Guid.NewGuid().ToString("N"));
            SceneManager.sceneLoaded += ConfigureSave;
        }
        private void ConfigureSave(Scene scene, LoadSceneMode mode)
        {
            var objective = Object.FindFirstObjectByType<BenchObjective>();
            if (objective != null) objective.SaveDirectory = _directory;
        }
        [UnityTearDown] public IEnumerator TearDown()
        {
            SceneManager.sceneLoaded -= ConfigureSave;
            if (Objective != null) Object.DestroyImmediate(Objective);
            yield return null;
            if (Directory.Exists(_directory)) Directory.Delete(_directory, true);
        }
        private IEnumerator Load()
        {
            yield return SceneManager.LoadSceneAsync("Yard_001"); yield return null;
            Object.FindFirstObjectByType<YardControls>().SetPaused(false);
        }
        private void Move(Vector3 position)
        {
            var controller = Player.GetComponent<CharacterController>(); controller.enabled = false;
            Player.position = position; controller.enabled = true; Physics.SyncTransforms();
        }
        private static IEnumerator WaitFor(Func<bool> ready)
        {
            float end = Time.realtimeSinceStartup + 10f;
            while (!ready() && Time.realtimeSinceStartup < end) yield return null;
            Assert.That(ready(), Is.True, "Upgrade transaction or pad did not become ready.");
        }
        private IEnumerator OpenPad()
        {
            Move(Pad.transform.position);
            yield return WaitFor(() => Pad.IsOpen && !Objective.IsSaving);
            yield return null;
        }

        private void Capture(string name, bool panel)
        {
            if (SystemInfo.graphicsDeviceType == UnityEngine.Rendering.GraphicsDeviceType.Null) return;
            var camera = Camera.main;
            var canvases = Object.FindObjectsByType<Canvas>();
            var modes = new RenderMode[canvases.Length]; var cameras = new Camera[canvases.Length];
            var distances = new float[canvases.Length]; var scales = new float[canvases.Length];
            var scalerEnabled = new bool[canvases.Length];
            var target = new RenderTexture(540, 960, 24);
            var oldTarget = camera.targetTexture; var oldActive = RenderTexture.active;
            var texture = new Texture2D(540, 960, TextureFormat.RGB24, false);
            try
            {
                camera.targetTexture = target;
                for (int i = 0; i < canvases.Length; i++)
                {
                    var c = canvases[i]; modes[i] = c.renderMode; cameras[i] = c.worldCamera; distances[i] = c.planeDistance; scales[i] = c.scaleFactor;
                    var scaler = c.GetComponent<CanvasScaler>(); if (scaler != null) { scalerEnabled[i] = scaler.enabled; scaler.enabled = false; }
                    c.renderMode = RenderMode.ScreenSpaceCamera; c.worldCamera = camera; c.planeDistance = 1; c.scaleFactor = 1;
                }
                Canvas.ForceUpdateCanvases();
                if (panel) Pad.SendMessage("RefreshPanel");
                camera.Render(); RenderTexture.active = target;
                texture.ReadPixels(new Rect(0, 0, 540, 960), 0, 0); texture.Apply();
                var pixels = texture.GetPixels32(); var bytes = new byte[54 + 540 * 960 * 3];
                bytes[0] = 66; bytes[1] = 77; bytes[10] = 54; bytes[14] = 40; bytes[26] = 1; bytes[28] = 24;
                Buffer.BlockCopy(BitConverter.GetBytes(bytes.Length), 0, bytes, 2, 4);
                Buffer.BlockCopy(BitConverter.GetBytes(540), 0, bytes, 18, 4); Buffer.BlockCopy(BitConverter.GetBytes(960), 0, bytes, 22, 4);
                for (int i = 0, n = 54; i < pixels.Length; i++) { bytes[n++] = pixels[i].b; bytes[n++] = pixels[i].g; bytes[n++] = pixels[i].r; }
                string folder = Path.Combine(Application.dataPath, "../Logs/cart-upgrades"); Directory.CreateDirectory(folder);
                File.WriteAllBytes(Path.Combine(folder, name + ".bmp"), bytes);
            }
            finally
            {
                for (int i = 0; i < canvases.Length; i++)
                {
                    var c = canvases[i]; c.renderMode = modes[i]; c.worldCamera = cameras[i]; c.planeDistance = distances[i]; c.scaleFactor = scales[i];
                    var scaler = c.GetComponent<CanvasScaler>(); if (scaler != null) scaler.enabled = scalerEnabled[i];
                }
                camera.targetTexture = oldTarget; RenderTexture.active = oldActive; target.Release(); Object.Destroy(texture); Object.Destroy(target);
                Canvas.ForceUpdateCanvases();
            }
        }

        [UnityTest]
        public IEnumerator RestorationRewardBuysThreeUpgradesAndReloadsExpandedCargo()
        {
            yield return Load();
            Assert.That(Objective.Coins, Is.Zero);
            Assert.That(Objective.TryPurchaseUpgrade(CartUpgrade.Capacity), Is.False, "Purchases require the pad.");
            Collector.Inventory.TryAdd(MaterialType.Wood, 6);
            Move(GameObject.Find("Bench delivery pad").transform.position);
            yield return WaitFor(() => Objective.IsBenchComplete && !Objective.IsSaving);
            Assert.That(Objective.Coins, Is.EqualTo(Objective.UpgradeBalance.RestorationCoins(0)));
            yield return Load(); // Completion does not grant the same reward twice.
            Assert.That(Objective.Coins, Is.EqualTo(60));
            Capture("yard", false);
            yield return OpenPad();
            Capture("panel", true);
            string balanceBefore = JsonUtility.ToJson(Objective.UpgradeBalance);
            foreach (CartUpgrade kind in Enum.GetValues(typeof(CartUpgrade)))
            {
                // Exercise the actual panel's purchase button.
                string buttonName = kind == CartUpgrade.Capacity ? "CART CAPACITY" : kind == CartUpgrade.MoveSpeed ? "MOVE SPEED" : "COLLECT SPEED";
                GameObject.Find(buttonName).GetComponent<Button>().onClick.Invoke();
                Assert.That(Objective.TryPurchaseUpgrade(kind), Is.False, "Repeated tap must not charge twice while saving.");
                yield return WaitFor(() => !Objective.IsSaving && Objective.UpgradeLevel(kind) == 1);
                Assert.That(Object.FindFirstObjectByType<PointerInputAdapter>().Suspended, Is.True, "Publishing a purchase must keep movement suspended while its panel is open.");
            }
            Assert.That(Objective.Coins, Is.Zero);
            Assert.That(Object.FindFirstObjectByType<YardHud>().CoinSummary, Is.EqualTo("COINS  0"));
            Assert.That(Objective.TryPurchaseUpgrade(CartUpgrade.Capacity), Is.False, "Insufficient funds cannot purchase.");
            Assert.That(JsonUtility.ToJson(Objective.UpgradeBalance), Is.EqualTo(balanceBefore));
            Collector.Inventory.TryAdd(MaterialType.Wood, 15);
            Pad.Close();
            Assert.That(Object.FindFirstObjectByType<PointerInputAdapter>().Suspended, Is.False);
            Assert.That(Object.FindFirstObjectByType<PointerInputAdapter>().RequiresFreshPress, Is.True);
            Move(new Vector3(0, 0, 1));
            yield return WaitFor(() => !Objective.IsSaving && new BenchSave(_directory).Load(24).wood == 15);
            yield return Load();
            Assert.That(Collector.Inventory.Capacity, Is.EqualTo(15));
            Assert.That(Collector.Inventory.Wood, Is.EqualTo(15));
            Assert.That(Player.GetComponent<MovementMotor>().MoveSpeed, Is.EqualTo(4.3f).Within(.001));
            Assert.That(Player.GetComponent<PickupScanner>().CollectionInterval, Is.EqualTo(.1f).Within(.001));
            foreach (CartUpgrade kind in Enum.GetValues(typeof(CartUpgrade))) Assert.That(Objective.UpgradeLevel(kind), Is.EqualTo(1));
        }

        [UnityTest]
        public IEnumerator FiveLevelsEachStopAtMaxAndDismissalAllowsExitAndReentry()
        {
            new BenchSave(_directory).Commit(new BenchSnapshot { revision = 1, coins = 5000 }, 24);
            yield return Load(); yield return OpenPad();
            int spent = 0;
            foreach (CartUpgrade kind in Enum.GetValues(typeof(CartUpgrade)))
            {
                for (int level = 0; level < 5; level++)
                {
                    spent += Objective.UpgradeBalance.Cost(kind, level);
                    Assert.That(Objective.TryPurchaseUpgrade(kind), Is.True);
                    int target = level + 1;
                    yield return WaitFor(() => !Objective.IsSaving && Objective.UpgradeLevel(kind) == target);
                }
                Assert.That(Objective.TryPurchaseUpgrade(kind), Is.False);
            }
            Assert.That(Objective.Coins, Is.EqualTo(5000 - spent));
            Assert.That(Collector.Inventory.Capacity, Is.EqualTo(24));
            Pad.Close(); yield return new WaitForSeconds(.5f);
            Assert.That(Pad.IsOpen, Is.False, "Closing must allow leaving rather than immediately reopening.");
            Move(new Vector3(0, 0, 1)); yield return null; yield return OpenPad();
            var controls = Object.FindFirstObjectByType<YardControls>(); controls.SetPaused(true); yield return null;
            Assert.That(Pad.IsOpen, Is.False);
            Assert.That(Object.FindFirstObjectByType<PointerInputAdapter>().Suspended, Is.True);
            controls.SetPaused(false);
            yield return Load();
            Assert.That(Objective.Coins, Is.EqualTo(5000 - spent));
            Assert.That(Collector.Inventory.Capacity, Is.EqualTo(24));
            Assert.That(Player.GetComponent<MovementMotor>().MoveSpeed, Is.EqualTo(5.5f).Within(.001));
            Assert.That(Player.GetComponent<PickupScanner>().CollectionInterval, Is.EqualTo(.04f).Within(.001));
            foreach (CartUpgrade kind in Enum.GetValues(typeof(CartUpgrade))) Assert.That(Objective.UpgradeLevel(kind), Is.EqualTo(5));
        }

        [UnityTest]
        public IEnumerator FailedPurchaseKeepsCoinsAndEffectsUntilSuccessfulRetry()
        {
            new BenchSave(_directory).Commit(new BenchSnapshot { revision = 1, coins = 40 }, 24);
            yield return Load(); yield return OpenPad();
            string blocked = Path.Combine(_directory, "bench-0.json.tmp"); Directory.CreateDirectory(blocked);
            Assert.That(Objective.TryPurchaseUpgrade(CartUpgrade.Capacity), Is.True);
            yield return WaitFor(() => !Objective.IsSaving);
            Assert.That(Objective.UpgradeError, Does.Contain("Coins were not spent"));
            Assert.That(Objective.Coins, Is.EqualTo(40));
            Assert.That(Objective.UpgradeLevel(CartUpgrade.Capacity), Is.Zero);
            Assert.That(Collector.Inventory.Capacity, Is.EqualTo(12));
            Assert.That(new BenchSave(_directory).Load(24).coins, Is.EqualTo(40));
            Directory.Delete(blocked);
            Assert.That(Objective.TryPurchaseUpgrade(CartUpgrade.Capacity), Is.True);
            yield return WaitFor(() => !Objective.IsSaving);
            Assert.That(Objective.Coins, Is.EqualTo(20));
            Assert.That(Collector.Inventory.Capacity, Is.EqualTo(15));
        }

        [UnityTest]
        public IEnumerator AwningAndPavilionGrantCoinsOncePerRestoration()
        {
            new BenchSave(_directory).Commit(new BenchSnapshot { revision = 1, coins = 60, delivered = 6, continued = true, awningWood = 7, awningMetal = 4, wood = 1 }, 24);
            yield return Load();
            Move(GameObject.Find("Awning delivery pad").transform.position);
            yield return WaitFor(() => Objective.IsAwningComplete && !Objective.IsSaving);
            Assert.That(Objective.Coins, Is.EqualTo(160));
            Objective.ContinueAwning(); yield return WaitFor(() => !Objective.IsSaving);
            Collector.Inventory.TryAdd(MaterialType.Wood, 8); Collector.Inventory.TryAdd(MaterialType.Metal, 4);
            Move(Objective.PavilionPadPosition);
            yield return WaitFor(() => !Objective.IsSaving && Objective.PavilionWoodDelivered == 8 && Objective.PavilionMetalDelivered == 4);
            Collector.Inventory.TryAdd(MaterialType.Metal, 8);
            yield return WaitFor(() => Objective.IsPavilionComplete && !Objective.IsSaving);
            Assert.That(Objective.Coins, Is.EqualTo(320));
            Objective.ContinuePavilion(); yield return WaitFor(() => !Objective.IsSaving);
            Assert.That(Objective.Coins, Is.EqualTo(320));
            yield return Load(); Assert.That(Objective.Coins, Is.EqualTo(320));
            Objective.ConfirmReplay(); yield return WaitFor(() => !Objective.IsSaving && !Objective.IsBenchComplete);
            Assert.That(Objective.Coins, Is.EqualTo(320), "Replaying retains the wallet.");
        }

        [UnityTest]
        public IEnumerator CollectionUpgradePacesActualAcceptedPickupsAndKeepsPulse()
        {
            yield return Load();
            var scanner = Player.GetComponent<PickupScanner>(); scanner.SetCollectionInterval(.3f);
            Move(new Vector3(0, 0, 2));
            var pickups = new GameObject("Upgrade paced pickups");
            try
            {
                for (int i = 0; i < 3; i++)
                {
                    var go = GameObject.CreatePrimitive(PrimitiveType.Cube); go.transform.SetParent(pickups.transform);
                    go.transform.position = Player.position + Vector3.up * .2f; go.transform.localScale = Vector3.one * .1f;
                    go.layer = LayerMask.NameToLayer("PickupQuery");
                    go.AddComponent<MaterialPickup>().Configure(MaterialType.Wood, null);
                }
                Physics.SyncTransforms();
                yield return new WaitForSeconds(.12f);
                Assert.That(Collector.Inventory.Total, Is.EqualTo(1));
                Assert.That(Object.FindFirstObjectByType<PickupFeedback>().AcceptedCueCount, Is.EqualTo(1));
                scanner.SetCollectionInterval(.04f);
                yield return new WaitForSeconds(.12f);
                Assert.That(Collector.Inventory.Total, Is.EqualTo(3));
                Assert.That(Object.FindFirstObjectByType<PickupFeedback>().AcceptedCueCount, Is.EqualTo(3));
            }
            finally { Object.Destroy(pickups); }
        }
    }
}
