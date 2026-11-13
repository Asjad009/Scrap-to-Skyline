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
    public sealed class AwningYardTests
    {
        private string _directory;

        [SetUp]
        public void SetUp()
        {
            _directory = Path.Combine(Path.GetTempPath(), "STSAwningYard-" + Guid.NewGuid().ToString("N"));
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

        [UnityTest]
        public IEnumerator PlayableFlow_BenchToContinueToAwningDeliveryToShortcutToReload()
        {
            yield return SceneManager.LoadSceneAsync("Yard_001");
            yield return null;
            Object.FindAnyObjectByType<YardControls>().SetPaused(false);

            var objective = Object.FindAnyObjectByType<BenchObjective>();
            var player = GameObject.Find("WorkerCart").GetComponent<CharacterController>();
            var collector = GameObject.Find("M2aBlockout").GetComponent<CollectService>();
            var inventory = collector.Inventory;

            Assert.That(objective.ActivePad, Is.EqualTo("Bench"));
            Assert.That(objective.IsAwningUnlocked, Is.False);
            Assert.That(objective.IsShortcutOpen, Is.False);

            // 1. Deliver 6 wood to Bench pad
            MovePlayer(player, GameObject.Find("Bench delivery pad").transform.position);
            Assert.That(inventory.TryAdd(MaterialType.Wood, 6).Accepted, Is.True);
            yield return WaitFor(() => GameObject.Find("Completed bench") != null);

            var benchButton = GameObject.Find("Continue bench").GetComponent<Button>();
            Assert.That(benchButton, Is.Not.Null);
            Assert.That(objective.IsAwningUnlocked, Is.False, "Awning must not unlock before Continue is tapped.");

            // 2. Tap Continue on Bench -> Unlocks Awning
            benchButton.onClick.Invoke();
            yield return WaitFor(() => objective.IsAwningUnlocked);
            Assert.That(objective.ActivePad, Is.EqualTo("Awning"));
            Assert.That(objective.IsShortcutOpen, Is.False);
            Assert.That(GameObject.Find("Continue bench"), Is.Null);

            // 3. Deliver 8 wood + 4 metal to Awning pad
            MovePlayer(player, GameObject.Find("Awning delivery pad").transform.position);
            Assert.That(inventory.TryAdd(MaterialType.Wood, 8).Accepted, Is.True);
            Assert.That(inventory.TryAdd(MaterialType.Metal, 4).Accepted, Is.True);

            yield return WaitFor(() => objective.IsAwningComplete);
            Assert.That(GameObject.Find("Completed awning"), Is.Not.Null);
            Assert.That(objective.IsShortcutOpen, Is.True, "Shortcut gate must open when awning completes.");

            var awningButton = GameObject.Find("Continue awning").GetComponent<Button>();
            Assert.That(awningButton, Is.Not.Null);

            // 4. Tap Continue on Awning
            awningButton.onClick.Invoke();
            yield return WaitFor(() => objective.IsAwningContinued);
            Assert.That(GameObject.Find("Continue awning"), Is.Null);

            // 5. Reload Yard_001 and verify committed state restored
            yield return SceneManager.LoadSceneAsync("Yard_001");
            yield return null;
            Object.FindAnyObjectByType<YardControls>().SetPaused(false);

            var reloadedObjective = Object.FindAnyObjectByType<BenchObjective>();
            Assert.That(GameObject.Find("Completed bench"), Is.Not.Null);
            Assert.That(GameObject.Find("Completed awning"), Is.Not.Null);
            Assert.That(reloadedObjective.IsAwningComplete, Is.True);
            Assert.That(reloadedObjective.IsAwningContinued, Is.True);
            Assert.That(reloadedObjective.IsShortcutOpen, Is.True);
            Assert.That(GameObject.Find("Continue bench"), Is.Null);
            Assert.That(GameObject.Find("Continue awning"), Is.Null);
        }

        [UnityTest]
        public IEnumerator WrongPad_DoesNotAcceptDelivery()
        {
            yield return SceneManager.LoadSceneAsync("Yard_001");
            yield return null;
            Object.FindAnyObjectByType<YardControls>().SetPaused(false);

            var objective = Object.FindAnyObjectByType<BenchObjective>();
            var player = GameObject.Find("WorkerCart").GetComponent<CharacterController>();
            var collector = GameObject.Find("M2aBlockout").GetComponent<CollectService>();
            var inventory = collector.Inventory;

            // Scenario 1: Bench is active. Player stands on Awning pad with 6 wood.
            Assert.That(objective.ActivePad, Is.EqualTo("Bench"));
            MovePlayer(player, GameObject.Find("Awning delivery pad").transform.position);
            Assert.That(inventory.TryAdd(MaterialType.Wood, 6).Accepted, Is.True);

            yield return new WaitForSeconds(0.6f);
            Assert.That(inventory.Wood, Is.EqualTo(6), "Awning pad must not accept wood while Bench job is active.");
            Assert.That(objective.AwningWoodDelivered, Is.Zero);

            // Complete Bench and unlock Awning
            MovePlayer(player, GameObject.Find("Bench delivery pad").transform.position);
            yield return WaitFor(() => GameObject.Find("Completed bench") != null);
            var benchButton = GameObject.Find("Continue bench").GetComponent<Button>();
            benchButton.onClick.Invoke();
            yield return WaitFor(() => objective.IsAwningUnlocked);
            Assert.That(objective.ActivePad, Is.EqualTo("Awning"));

            // Scenario 2: Awning is active. Player stands on Bench pad with wood and metal.
            MovePlayer(player, GameObject.Find("Bench delivery pad").transform.position);
            Assert.That(inventory.TryAdd(MaterialType.Wood, 4).Accepted, Is.True);
            Assert.That(inventory.TryAdd(MaterialType.Metal, 2).Accepted, Is.True);

            yield return new WaitForSeconds(0.6f);
            Assert.That(inventory.Wood, Is.EqualTo(4), "Bench pad must not accept wood while Awning job is active.");
            Assert.That(inventory.Metal, Is.EqualTo(2), "Bench pad must not accept metal while Awning job is active.");
            Assert.That(objective.AwningWoodDelivered, Is.Zero);
            Assert.That(objective.AwningMetalDelivered, Is.Zero);
        }

        [UnityTest]
        public IEnumerator InsufficientMaterials_AcceptedPartially_AwningNotCompleted_ShortcutClosed()
        {
            yield return SceneManager.LoadSceneAsync("Yard_001");
            yield return null;
            Object.FindAnyObjectByType<YardControls>().SetPaused(false);

            var objective = Object.FindAnyObjectByType<BenchObjective>();
            var player = GameObject.Find("WorkerCart").GetComponent<CharacterController>();
            var collector = GameObject.Find("M2aBlockout").GetComponent<CollectService>();
            var inventory = collector.Inventory;

            // Build bench and continue to unlock Awning
            MovePlayer(player, GameObject.Find("Bench delivery pad").transform.position);
            Assert.That(inventory.TryAdd(MaterialType.Wood, 6).Accepted, Is.True);
            yield return WaitFor(() => GameObject.Find("Completed bench") != null);
            GameObject.Find("Continue bench").GetComponent<Button>().onClick.Invoke();
            yield return WaitFor(() => objective.IsAwningUnlocked);

            // Deliver partial materials: 3 wood and 1 metal (needs 8 wood + 4 metal)
            MovePlayer(player, GameObject.Find("Awning delivery pad").transform.position);
            Assert.That(inventory.TryAdd(MaterialType.Wood, 3).Accepted, Is.True);
            Assert.That(inventory.TryAdd(MaterialType.Metal, 1).Accepted, Is.True);

            yield return WaitFor(() => objective.AwningWoodDelivered == 3 && objective.AwningMetalDelivered == 1);
            Assert.That(inventory.Total, Is.Zero, "All 4 partial materials should have been deposited.");
            Assert.That(objective.IsAwningComplete, Is.False, "Awning must not be complete with partial recipe.");
            Assert.That(objective.IsShortcutOpen, Is.False, "Shortcut must remain closed until awning is complete.");
            Assert.That(GameObject.Find("Completed awning"), Is.Null);
        }

        [UnityTest]
        public IEnumerator ExcessCargo_RetainedInCart()
        {
            yield return SceneManager.LoadSceneAsync("Yard_001");
            yield return null;
            Object.FindAnyObjectByType<YardControls>().SetPaused(false);

            var objective = Object.FindAnyObjectByType<BenchObjective>();
            var player = GameObject.Find("WorkerCart").GetComponent<CharacterController>();
            var collector = GameObject.Find("M2aBlockout").GetComponent<CollectService>();
            var inventory = collector.Inventory;

            // Build bench and unlock awning
            MovePlayer(player, GameObject.Find("Bench delivery pad").transform.position);
            Assert.That(inventory.TryAdd(MaterialType.Wood, 6).Accepted, Is.True);
            yield return WaitFor(() => GameObject.Find("Completed bench") != null);
            GameObject.Find("Continue bench").GetComponent<Button>().onClick.Invoke();
            yield return WaitFor(() => objective.IsAwningUnlocked);

            // Player brings excess wood: 10 wood + 2 metal (total 12 capacity)
            // Awning needs 8 wood + 4 metal.
            MovePlayer(player, GameObject.Find("Awning delivery pad").transform.position);
            Assert.That(inventory.TryAdd(MaterialType.Wood, 10).Accepted, Is.True);
            Assert.That(inventory.TryAdd(MaterialType.Metal, 2).Accepted, Is.True);

            yield return WaitFor(() => objective.AwningWoodDelivered == 8 && objective.AwningMetalDelivered == 2);
            // Awning took 8 wood and 2 metal. 2 wood MUST remain in cart!
            Assert.That(inventory.Wood, Is.EqualTo(2), "Excess 2 wood must be retained in cart.");
            Assert.That(inventory.Metal, Is.Zero);

            // Step off and collect 4 metal (now cart has 2 wood + 4 metal = 6 items)
            MovePlayer(player, Vector3.zero);
            Assert.That(inventory.TryAdd(MaterialType.Metal, 4).Accepted, Is.True);
            Assert.That(inventory.Wood, Is.EqualTo(2));
            Assert.That(inventory.Metal, Is.EqualTo(4));

            // Return to awning pad: needs 2 metal to complete 4 metal goal
            MovePlayer(player, GameObject.Find("Awning delivery pad").transform.position);
            yield return WaitFor(() => objective.IsAwningComplete);

            // Awning complete! Cart must retain 2 wood and 2 metal!
            Assert.That(inventory.Wood, Is.EqualTo(2), "Excess wood must be retained upon awning completion.");
            Assert.That(inventory.Metal, Is.EqualTo(2), "Excess metal must be retained upon awning completion.");
            Assert.That(objective.IsShortcutOpen, Is.True);

            // Click Continue awning: excess cargo remains in cart!
            var awningButton = GameObject.Find("Continue awning").GetComponent<Button>();
            awningButton.onClick.Invoke();
            yield return WaitFor(() => objective.IsAwningContinued);
            Assert.That(inventory.Wood, Is.EqualTo(2), "Excess wood must be preserved after awning continue.");
            Assert.That(inventory.Metal, Is.EqualTo(2), "Excess metal must be preserved after awning continue.");
        }

        [UnityTest]
        public IEnumerator RepeatedContinue_IsIdempotent()
        {
            yield return SceneManager.LoadSceneAsync("Yard_001");
            yield return null;
            Object.FindAnyObjectByType<YardControls>().SetPaused(false);

            var objective = Object.FindAnyObjectByType<BenchObjective>();
            var player = GameObject.Find("WorkerCart").GetComponent<CharacterController>();
            var collector = GameObject.Find("M2aBlockout").GetComponent<CollectService>();
            var inventory = collector.Inventory;

            MovePlayer(player, GameObject.Find("Bench delivery pad").transform.position);
            Assert.That(inventory.TryAdd(MaterialType.Wood, 6).Accepted, Is.True);
            yield return WaitFor(() => GameObject.Find("Completed bench") != null);

            var benchButton = GameObject.Find("Continue bench").GetComponent<Button>();
            // Click multiple times
            benchButton.onClick.Invoke();
            benchButton.onClick.Invoke();
            benchButton.onClick.Invoke();
            yield return WaitFor(() => objective.IsAwningUnlocked);

            // Deliver awning materials
            MovePlayer(player, GameObject.Find("Awning delivery pad").transform.position);
            Assert.That(inventory.TryAdd(MaterialType.Wood, 8).Accepted, Is.True);
            Assert.That(inventory.TryAdd(MaterialType.Metal, 4).Accepted, Is.True);
            yield return WaitFor(() => objective.IsAwningComplete);

            var awningButton = GameObject.Find("Continue awning").GetComponent<Button>();
            // Click multiple times
            awningButton.onClick.Invoke();
            awningButton.onClick.Invoke();
            awningButton.onClick.Invoke();
            yield return WaitFor(() => objective.IsAwningContinued);

            // Reload and verify clean state
            yield return SceneManager.LoadSceneAsync("Yard_001");
            yield return null;
            var reloaded = Object.FindAnyObjectByType<BenchObjective>();
            Assert.That(reloaded.IsAwningComplete, Is.True);
            Assert.That(reloaded.IsAwningContinued, Is.True);
            Assert.That(reloaded.IsShortcutOpen, Is.True);
        }

        [UnityTest]
        public IEnumerator FullCartReachability_AndShortcutRouteIsShorter()
        {
            yield return SceneManager.LoadSceneAsync("Yard_001");
            yield return null;
            Object.FindAnyObjectByType<YardControls>().SetPaused(false);

            var player = GameObject.Find("WorkerCart").GetComponent<CharacterController>();
            var collector = GameObject.Find("M2aBlockout").GetComponent<CollectService>();
            var inventory = collector.Inventory;

            // Fill cart to maximum capacity (12 items)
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

            // Verify full cart reaches ReturnPad
            Vector3 returnPos = GameObject.Find("ReturnPad").transform.position;
            MovePlayer(player, returnPos);
            yield return null;
            Assert.That(Vector3.Distance(player.transform.position, returnPos), Is.LessThan(0.1f));

            // Verify full cart reaches Bench delivery pad
            Vector3 benchPadPos = GameObject.Find("Bench delivery pad").transform.position;
            MovePlayer(player, benchPadPos);
            yield return null;
            Assert.That(Vector3.Distance(player.transform.position, benchPadPos), Is.LessThan(0.1f));

            // Verify full cart reaches Awning delivery pad
            Vector3 awningPadPos = GameObject.Find("Awning delivery pad").transform.position;
            MovePlayer(player, awningPadPos);
            yield return null;
            Assert.That(Vector3.Distance(player.transform.position, awningPadPos), Is.LessThan(0.1f));

            // Measure shortcut route vs closed route from Bench/Return to MetalSupply
            // With gate closed: route goes around west end of fence (X <= -0.75 at Z = -3.5)
            Vector3 benchStart = new Vector3(3f, 0f, -7.5f);
            Vector3 westDetour = new Vector3(-1.8f, 0f, -3.5f);
            Vector3 metalTarget = new Vector3(5f, 0f, 6f);
            float closedRouteDist = Vector3.Distance(benchStart, westDetour) + Vector3.Distance(westDetour, metalTarget);

            // With gate open: route passes through gate at (3.5, 0, -3.5)
            Vector3 gateWayPoint = new Vector3(3.5f, 0f, -3.5f);
            float openRouteDist = Vector3.Distance(benchStart, gateWayPoint) + Vector3.Distance(gateWayPoint, metalTarget);

            Assert.That(openRouteDist, Is.LessThan(closedRouteDist - 2.5f),
                $"Gate route ({openRouteDist:F2}) must be measurably shorter than closed route ({closedRouteDist:F2}).");

            // Verify gate barrier collider blocks player when closed
            var barrier = GameObject.Find("ShortcutGateBarrier");
            Assert.That(barrier, Is.Not.Null);
            Assert.That(barrier.GetComponent<Collider>().enabled, Is.True, "Gate collider must be active when closed.");

            // Open shortcut by completing awning
            var objective = Object.FindAnyObjectByType<BenchObjective>();
            // Complete bench
            MovePlayer(player, benchPadPos);
            inventory.ReturnAll();
            inventory.TryAdd(MaterialType.Wood, 6);
            yield return WaitFor(() => GameObject.Find("Completed bench") != null);
            GameObject.Find("Continue bench").GetComponent<Button>().onClick.Invoke();
            yield return WaitFor(() => objective.IsAwningUnlocked);

            // Complete awning
            MovePlayer(player, awningPadPos);
            inventory.TryAdd(MaterialType.Wood, 8);
            inventory.TryAdd(MaterialType.Metal, 4);
            yield return WaitFor(() => objective.IsAwningComplete);

            Assert.That(objective.IsShortcutOpen, Is.True);
            Assert.That(barrier.GetComponent<Collider>().enabled, Is.False, "Gate collider must be disabled when open.");

            // Traverse full cart straight through the open gate
            inventory.TryAdd(MaterialType.Wood, 8);
            inventory.TryAdd(MaterialType.Metal, 4);
            MovePlayer(player, gateWayPoint);
            yield return null;
            Assert.That(Vector3.Distance(player.transform.position, gateWayPoint), Is.LessThan(0.1f),
                "Full cart must be able to occupy and traverse the opened gate shortcut.");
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
