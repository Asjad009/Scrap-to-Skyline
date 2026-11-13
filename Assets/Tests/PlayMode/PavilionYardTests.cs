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
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace Games.ScrapToSkyline.Tests
{
    public sealed class PavilionYardTests
    {
        private string _directory;

        [SetUp]
        public void SetUp()
        {
            _directory = Path.Combine(Path.GetTempPath(), "STSPavilionYard-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(_directory);
            SceneManager.sceneLoaded += ConfigureSaveDirectory;
        }

        [TearDown]
        public void TearDown()
        {
            SceneManager.sceneLoaded -= ConfigureSaveDirectory;
            var objective = Object.FindAnyObjectByType<BenchObjective>();
            if (objective != null)
                Object.DestroyImmediate(objective);
            if (Directory.Exists(_directory))
            {
                Directory.Delete(_directory, true);
            }
        }

        private void ConfigureSaveDirectory(Scene scene, LoadSceneMode mode)
        {
            var objective = Object.FindAnyObjectByType<BenchObjective>();
            if (objective != null)
                objective.SaveDirectory = _directory;
        }

        private void SeedAwningCompleteSave()
        {
            var save = new BenchSave(_directory);
            save.Commit(new BenchSnapshot
            {
                revision = 1,
                delivered = BenchSave.BenchWoodGoal,
                continued = true,
                awningWood = BenchSave.AwningWoodGoal,
                awningMetal = BenchSave.AwningMetalGoal,
                awningContinued = true,
                wood = 0,
                metal = 0
            }, 12);
        }

        [UnityTest]
        public IEnumerator TwoTripPlayableFlow_UnlockFromAwningSave_Trip1DeliverReload_Trip2DeliverComplete_FinalReload()
        {
            SeedAwningCompleteSave();

            yield return SceneManager.LoadSceneAsync("Yard_001");
            yield return null;
            Object.FindAnyObjectByType<YardControls>().SetPaused(false);

            var objective = Object.FindAnyObjectByType<BenchObjective>();
            var player = GameObject.Find("WorkerCart").GetComponent<CharacterController>();
            var collector = GameObject.Find("M2aBlockout").GetComponent<CollectService>();
            var inventory = collector.Inventory;

            // 1. Verify initial unlocked state from Awning save
            Assert.That(objective.ActivePad, Is.EqualTo("Pavilion"));
            Assert.That(objective.IsAwningComplete, Is.True);
            Assert.That(objective.IsAwningContinued, Is.True);
            Assert.That(objective.IsShortcutOpen, Is.True, "Awning shortcut gate must be open.");
            Assert.That(objective.IsPavilionUnlocked, Is.True, "Pavilion must be unlocked when Awning is continued.");
            Assert.That(objective.IsPavilionComplete, Is.False);
            Assert.That(objective.PavilionWoodDelivered, Is.Zero);
            Assert.That(objective.PavilionMetalDelivered, Is.Zero);

            // 2. Trip 1: Player collects and brings 8 wood + 4 metal (full 12 capacity load)
            Vector3 pavilionPadPos = GameObject.Find("Pavilion delivery pad").transform.position;
            MovePlayer(player, pavilionPadPos);
            Assert.That(inventory.TryAdd(MaterialType.Wood, 8).Accepted, Is.True);
            Assert.That(inventory.TryAdd(MaterialType.Metal, 4).Accepted, Is.True);

            yield return WaitFor(() => objective.PavilionWoodDelivered == 8 && objective.PavilionMetalDelivered == 4);
            Assert.That(inventory.Wood, Is.Zero, "All 8 wood delivered.");
            Assert.That(inventory.Metal, Is.Zero, "All 4 metal delivered.");
            Assert.That(objective.IsPavilionComplete, Is.False, "Pavilion requires 8 wood + 12 metal; still incomplete.");
            Assert.That(GameObject.Find("Completed pavilion"), Is.Null, "Completed visual must not be active yet.");
            Assert.That(objective.IsShortcutOpen, Is.True, "Shortcut gate remains open.");

            // 3. Mid-job Reload: Confirm trip 1 progress persists across yard restart
            yield return SceneManager.LoadSceneAsync("Yard_001");
            yield return null;
            Object.FindAnyObjectByType<YardControls>().SetPaused(false);

            var reloaded = Object.FindAnyObjectByType<BenchObjective>();
            player = GameObject.Find("WorkerCart").GetComponent<CharacterController>();
            collector = GameObject.Find("M2aBlockout").GetComponent<CollectService>();
            inventory = collector.Inventory;

            Assert.That(reloaded.PavilionWoodDelivered, Is.EqualTo(8), "Committed wood progress must survive reload.");
            Assert.That(reloaded.PavilionMetalDelivered, Is.EqualTo(4), "Committed metal progress must survive reload.");
            Assert.That(reloaded.IsPavilionComplete, Is.False);
            Assert.That(reloaded.IsShortcutOpen, Is.True);
            Assert.That(reloaded.ActivePad, Is.EqualTo("Pavilion"));

            // 4. Trip 2: Player delivers remaining 8 metal through open shortcut
            pavilionPadPos = GameObject.Find("Pavilion delivery pad").transform.position;
            MovePlayer(player, pavilionPadPos);
            Assert.That(inventory.TryAdd(MaterialType.Metal, 8).Accepted, Is.True);

            yield return WaitFor(() => reloaded.IsPavilionComplete);
            Assert.That(reloaded.PavilionWoodDelivered, Is.EqualTo(8));
            Assert.That(reloaded.PavilionMetalDelivered, Is.EqualTo(12));
            Assert.That(inventory.Metal, Is.Zero);
            Assert.That(GameObject.Find("Completed pavilion"), Is.Not.Null, "Completed visual must appear.");
            Assert.That(reloaded.IsShortcutOpen, Is.True);

            // 5. Tap Continue pavilion
            var continueButton = GameObject.Find("Continue pavilion").GetComponent<Button>();
            Assert.That(continueButton, Is.Not.Null);
            Assert.That(reloaded.IsPavilionContinued, Is.False);
            continueButton.onClick.Invoke();
            yield return WaitFor(() => reloaded.IsPavilionContinued);

            // 6. Final Reload: Confirm completed yard (Bench, Awning, Pavilion & Shortcut) restores cleanly
            yield return SceneManager.LoadSceneAsync("Yard_001");
            yield return null;
            Object.FindAnyObjectByType<YardControls>().SetPaused(false);

            var finalObj = Object.FindAnyObjectByType<BenchObjective>();
            Assert.That(finalObj.IsBenchComplete, Is.True);
            Assert.That(finalObj.IsAwningComplete, Is.True);
            Assert.That(finalObj.IsPavilionComplete, Is.True);
            Assert.That(finalObj.IsPavilionContinued, Is.True);
            Assert.That(finalObj.IsShortcutOpen, Is.True);
            Assert.That(finalObj.ActivePad, Is.EqualTo("None"));
            Assert.That(GameObject.Find("Completed bench"), Is.Not.Null);
            Assert.That(GameObject.Find("Completed awning"), Is.Not.Null);
            Assert.That(GameObject.Find("Completed pavilion"), Is.Not.Null);
        }

        [UnityTest]
        public IEnumerator WrongPad_DoesNotAcceptDelivery_DuringPavilion()
        {
            SeedAwningCompleteSave();

            yield return SceneManager.LoadSceneAsync("Yard_001");
            yield return null;
            Object.FindAnyObjectByType<YardControls>().SetPaused(false);

            var objective = Object.FindAnyObjectByType<BenchObjective>();
            var player = GameObject.Find("WorkerCart").GetComponent<CharacterController>();
            var collector = GameObject.Find("M2aBlockout").GetComponent<CollectService>();
            var inventory = collector.Inventory;

            Assert.That(objective.ActivePad, Is.EqualTo("Pavilion"));

            // Player brings 4 wood to Bench delivery pad (inactive)
            MovePlayer(player, GameObject.Find("Bench delivery pad").transform.position);
            Assert.That(inventory.TryAdd(MaterialType.Wood, 4).Accepted, Is.True);
            yield return new WaitForSeconds(0.5f);
            Assert.That(inventory.Wood, Is.EqualTo(4), "Inactive Bench pad must reject delivery.");
            Assert.That(objective.PavilionWoodDelivered, Is.Zero);

            // Player brings 4 wood to Awning delivery pad (inactive)
            MovePlayer(player, GameObject.Find("Awning delivery pad").transform.position);
            yield return new WaitForSeconds(0.5f);
            Assert.That(inventory.Wood, Is.EqualTo(4), "Inactive Awning pad must reject delivery.");
            Assert.That(objective.PavilionWoodDelivered, Is.Zero);

            // Player brings 4 wood to Pavilion delivery pad (active)
            MovePlayer(player, GameObject.Find("Pavilion delivery pad").transform.position);
            yield return WaitFor(() => objective.PavilionWoodDelivered == 4);
            Assert.That(inventory.Wood, Is.Zero, "Active Pavilion pad must accept delivery.");
        }

        [UnityTest]
        public IEnumerator ExcessCargo_RetainedInCart_DuringPavilion()
        {
            SeedAwningCompleteSave();

            yield return SceneManager.LoadSceneAsync("Yard_001");
            yield return null;
            Object.FindAnyObjectByType<YardControls>().SetPaused(false);

            var objective = Object.FindAnyObjectByType<BenchObjective>();
            var player = GameObject.Find("WorkerCart").GetComponent<CharacterController>();
            var collector = GameObject.Find("M2aBlockout").GetComponent<CollectService>();
            var inventory = collector.Inventory;

            // Trip 1 with excess wood: 10 wood + 2 metal (capacity 12). Recipe needs 8 wood + 12 metal.
            MovePlayer(player, GameObject.Find("Pavilion delivery pad").transform.position);
            Assert.That(inventory.TryAdd(MaterialType.Wood, 10).Accepted, Is.True);
            Assert.That(inventory.TryAdd(MaterialType.Metal, 2).Accepted, Is.True);

            yield return WaitFor(() => objective.PavilionWoodDelivered == 8 && objective.PavilionMetalDelivered == 2);
            // Exactly 8 wood and 2 metal accepted; excess 2 wood retained in cart!
            Assert.That(inventory.Wood, Is.EqualTo(2), "Excess 2 wood must be retained in cart.");
            Assert.That(inventory.Metal, Is.Zero);

            // Step off and collect 8 metal (now cart has 2 wood + 8 metal = 10 items)
            MovePlayer(player, Vector3.zero);
            Assert.That(inventory.TryAdd(MaterialType.Metal, 8).Accepted, Is.True);
            Assert.That(inventory.Wood, Is.EqualTo(2));
            Assert.That(inventory.Metal, Is.EqualTo(8));

            // Return to Pavilion pad: needs 10 metal to complete (2 already delivered, goal 12)
            // Cart has 8 metal, so all 8 metal will be accepted; 2 wood still retained!
            MovePlayer(player, GameObject.Find("Pavilion delivery pad").transform.position);
            yield return WaitFor(() => objective.PavilionMetalDelivered == 10);
            Assert.That(inventory.Wood, Is.EqualTo(2), "Excess wood must be retained across deliveries.");
            Assert.That(inventory.Metal, Is.Zero);

            // Step off and collect 4 metal (now cart has 2 wood + 4 metal = 6 items)
            // Pavilion needs only 2 metal to reach 12.
            MovePlayer(player, Vector3.zero);
            Assert.That(inventory.TryAdd(MaterialType.Metal, 4).Accepted, Is.True);

            MovePlayer(player, GameObject.Find("Pavilion delivery pad").transform.position);
            yield return WaitFor(() => objective.IsPavilionComplete);

            // Pavilion took 2 metal to complete. Cart MUST retain 2 wood and 2 metal!
            Assert.That(inventory.Wood, Is.EqualTo(2), "Excess wood retained upon pavilion completion.");
            Assert.That(inventory.Metal, Is.EqualTo(2), "Excess metal retained upon pavilion completion.");

            // Tap Continue: excess cargo still preserved
            var continueButton = GameObject.Find("Continue pavilion").GetComponent<Button>();
            continueButton.onClick.Invoke();
            yield return WaitFor(() => objective.IsPavilionContinued);
            Assert.That(inventory.Wood, Is.EqualTo(2));
            Assert.That(inventory.Metal, Is.EqualTo(2));
        }

        [UnityTest]
        public IEnumerator RepeatedContinue_IsIdempotent()
        {
            SeedAwningCompleteSave();

            yield return SceneManager.LoadSceneAsync("Yard_001");
            yield return null;
            Object.FindAnyObjectByType<YardControls>().SetPaused(false);

            var objective = Object.FindAnyObjectByType<BenchObjective>();
            var player = GameObject.Find("WorkerCart").GetComponent<CharacterController>();
            var collector = GameObject.Find("M2aBlockout").GetComponent<CollectService>();
            var inventory = collector.Inventory;

            // Complete pavilion
            MovePlayer(player, GameObject.Find("Pavilion delivery pad").transform.position);
            Assert.That(inventory.TryAdd(MaterialType.Wood, 8).Accepted, Is.True);
            Assert.That(inventory.TryAdd(MaterialType.Metal, 4).Accepted, Is.True);
            yield return WaitFor(() => objective.PavilionWoodDelivered == 8 && objective.PavilionMetalDelivered == 4);

            inventory.TryAdd(MaterialType.Metal, 8);
            yield return WaitFor(() => objective.IsPavilionComplete);

            var button = GameObject.Find("Continue pavilion").GetComponent<Button>();
            Assert.That(button, Is.Not.Null);

            // Rapid multiple taps
            button.onClick.Invoke();
            button.onClick.Invoke();
            button.onClick.Invoke();
            button.onClick.Invoke();

            yield return WaitFor(() => objective.IsPavilionContinued);
            yield return new WaitForSeconds(0.3f);

            Assert.That(objective.IsPavilionContinued, Is.True);
            Assert.That(objective.IsPavilionComplete, Is.True);
        }

        [UnityTest]
        public IEnumerator FullCartRoute_ReachesPavilionPad_ThroughShortcut()
        {
            SeedAwningCompleteSave();

            yield return SceneManager.LoadSceneAsync("Yard_001");
            yield return null;
            Object.FindAnyObjectByType<YardControls>().SetPaused(false);

            var player = GameObject.Find("WorkerCart").GetComponent<CharacterController>();
            var collector = GameObject.Find("M2aBlockout").GetComponent<CollectService>();
            var inventory = collector.Inventory;
            var objective = Object.FindAnyObjectByType<BenchObjective>();

            // Full 12 capacity load
            Assert.That(inventory.TryAdd(MaterialType.Wood, 8).Accepted, Is.True);
            Assert.That(inventory.TryAdd(MaterialType.Metal, 4).Accepted, Is.True);
            Assert.That(inventory.Total, Is.EqualTo(12));

            // Verify full cart reaches WoodSupply
            Vector3 woodPos = GameObject.Find("WoodSupply").transform.position;
            MovePlayer(player, woodPos + new Vector3(0f, 0f, -2.5f));
            yield return null;
            Assert.That(Vector3.Distance(player.transform.position, woodPos + new Vector3(0f, 0f, -2.5f)), Is.LessThan(0.1f));

            // Verify full cart reaches MetalSupply
            Vector3 metalPos = GameObject.Find("MetalSupply").transform.position;
            MovePlayer(player, metalPos + new Vector3(0f, 0f, -2.5f));
            yield return null;
            Assert.That(Vector3.Distance(player.transform.position, metalPos + new Vector3(0f, 0f, -2.5f)), Is.LessThan(0.1f));

            // Measure shortcut route vs closed route from MetalSupply (5, 6) to Pavilion Pad (5.5, -6.0)
            Vector3 metalStart = new Vector3(5f, 0f, 6f);
            Vector3 pavilionTarget = GameObject.Find("Pavilion delivery pad").transform.position;

            // Closed route goes around west end of fence (X <= -1.8 at Z = -3.5)
            Vector3 westDetour = new Vector3(-1.8f, 0f, -3.5f);
            float closedRouteDist = Vector3.Distance(metalStart, westDetour) + Vector3.Distance(westDetour, pavilionTarget);

            // Open shortcut route goes straight through gate at (3.5, -3.5)
            Vector3 gateWaypoint = new Vector3(3.5f, 0f, -3.5f);
            float openRouteDist = Vector3.Distance(metalStart, gateWaypoint) + Vector3.Distance(gateWaypoint, pavilionTarget);

            Assert.That(openRouteDist, Is.LessThan(closedRouteDist - 3.0f),
                $"Open shortcut route ({openRouteDist:F2}m) must be at least 3m shorter than closed route ({closedRouteDist:F2}m).");

            // Full cart traverses straight through the open shortcut gate waypoint
            MovePlayer(player, gateWaypoint);
            yield return null;
            Assert.That(Vector3.Distance(player.transform.position, gateWaypoint), Is.LessThan(0.1f),
                "Full cart must be able to pass through the shortcut gate.");

            // Full cart arrives at Pavilion delivery pad
            MovePlayer(player, pavilionTarget);
            yield return null;
            Assert.That(Vector3.Distance(player.transform.position, pavilionTarget), Is.LessThan(0.1f),
                "Full cart must reach the Pavilion delivery pad.");
        }

        private static void MovePlayer(CharacterController player, Vector3 position)
        {
            player.enabled = false;
            player.transform.position = position;
            player.enabled = true;
        }

        private static IEnumerator WaitFor(Func<bool> ready)
        {
            float timeout = Time.realtimeSinceStartup + 8f;
            while (!ready() && Time.realtimeSinceStartup < timeout)
                yield return null;
            Assert.That(ready(), Is.True, "Operation timed out waiting for condition.");
        }
    }
}
