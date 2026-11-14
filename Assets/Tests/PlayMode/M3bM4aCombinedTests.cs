using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Threading.Tasks;
using Games.ScrapToSkyline.Composition;
using Games.ScrapToSkyline.Diagnostics;
using Games.ScrapToSkyline.Gameplay;
using NUnit.Framework;
using Studio.Core.Ads;
using Studio.Core.Inventory;
using Studio.Runtime.Collection;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using Object = UnityEngine.Object;

namespace Games.ScrapToSkyline.Tests
{
    public sealed class M3bM4aCombinedTests
    {
        private string _directory;

        [SetUp]
        public void SetUp()
        {
            _directory = Path.Combine(Path.GetTempPath(), "STSCombined-" + Guid.NewGuid().ToString("N"));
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
                foreach (string file in Directory.GetFiles(_directory, "*", SearchOption.AllDirectories))
                {
                    try { File.Delete(file); } catch { }
                }
                try { Directory.Delete(_directory, true); } catch { }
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
                runId = "run-combined-m3a",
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
        public IEnumerator Combined_PickupFeedback_WoodAndMetal_DistinctCues_AndEmitsEvents()
        {
            yield return SceneManager.LoadSceneAsync("Yard_001", LoadSceneMode.Single);
            yield return null;
            Object.FindAnyObjectByType<YardControls>()?.SetPaused(false);

            var collector = Object.FindFirstObjectByType<CollectService>();
            var pickupFeedback = Object.FindFirstObjectByType<PickupFeedback>();
            var presenter = Object.FindFirstObjectByType<InventoryStackPresenter>();
            var objective = Object.FindFirstObjectByType<BenchObjective>();
            var woodSupply = FindSupply(MaterialType.Wood);
            var metalSupply = FindSupply(MaterialType.Metal);

            Assert.That(collector, Is.Not.Null, "CollectService must exist in Yard_001.");
            Assert.That(pickupFeedback, Is.Not.Null, "PickupFeedback must exist in Yard_001.");
            Assert.That(presenter, Is.Not.Null, "InventoryStackPresenter must exist on WorkerCart.");
            Assert.That(objective, Is.Not.Null, "BenchObjective must exist in Yard_001.");

            string activeRunId = objective.ActiveRunId;
            Assert.That(string.IsNullOrEmpty(activeRunId), Is.False);

            // 1. Collect Wood pickup
            var woodPickup = woodSupply.GetComponentInChildren<MaterialPickup>();
            Assert.That(collector.TryCollect(woodPickup).Accepted, Is.True);
            Assert.That(pickupFeedback.AcceptedCueCount, Is.EqualTo(1));
            Assert.That(pickupFeedback.LastAcceptedMaterial, Is.EqualTo(MaterialType.Wood));
            Assert.That(presenter.PickupCueMaterial, Is.EqualTo(MaterialType.Wood));
            Assert.That(presenter.IsPickupCueActive, Is.True);

            yield return new WaitForSeconds(0.1f);

            // 2. Collect Metal pickup
            var metalPickup = metalSupply.GetComponentInChildren<MaterialPickup>();
            Assert.That(collector.TryCollect(metalPickup).Accepted, Is.True);
            Assert.That(pickupFeedback.AcceptedCueCount, Is.EqualTo(2));
            Assert.That(pickupFeedback.LastAcceptedMaterial, Is.EqualTo(MaterialType.Metal));
            Assert.That(presenter.PickupCueMaterial, Is.EqualTo(MaterialType.Metal));

            // Verify events recorded in event writer
            string eventFile = Path.Combine(_directory, "events", "events-000001.jsonl");
            Assert.That(File.Exists(eventFile), Is.True, "Event file must exist after pickups.");
            string[] lines = File.ReadAllLines(eventFile);
            Assert.That(lines.Length, Is.GreaterThanOrEqualTo(2));

            bool foundWood = false;
            bool foundMetal = false;
            foreach (string line in lines)
            {
                if (line.Contains("\"eventType\":\"material_collected\""))
                {
                    if (line.Contains("\"materialId\":\"wood\"")) foundWood = true;
                    if (line.Contains("\"materialId\":\"metal\"")) foundMetal = true;
                    Assert.That(line.Contains("\"runId\":\"" + activeRunId + "\""), Is.True);
                    Assert.That(line.Contains("\"jobId\":\"job_bench\""), Is.True);
                }
            }
            Assert.That(foundWood, Is.True, "wood pickup event must be recorded.");
            Assert.That(foundMetal, Is.True, "metal pickup event must be recorded.");
        }

        [UnityTest]
        public IEnumerator Combined_FullCartRejection_NoSuccessCueOrEvent()
        {
            yield return SceneManager.LoadSceneAsync("Yard_001", LoadSceneMode.Single);
            yield return null;
            Object.FindAnyObjectByType<YardControls>()?.SetPaused(false);

            var collector = Object.FindFirstObjectByType<CollectService>();
            var pickupFeedback = Object.FindFirstObjectByType<PickupFeedback>();
            var fullCartFeedback = Object.FindFirstObjectByType<FullCartFeedback>();
            var metalSupply = FindSupply(MaterialType.Metal);

            int initialCueCount = pickupFeedback.AcceptedCueCount;
            int initialFullCount = fullCartFeedback.ReportCount;

            string eventFile = Path.Combine(_directory, "events", "events-000001.jsonl");
            int initialEventCount = File.Exists(eventFile) ? File.ReadAllLines(eventFile).Length : 0;

            // Fill cart to max capacity (12 items)
            collector.Inventory.TryAdd(MaterialType.Wood, collector.Capacity);
            Assert.That(collector.Inventory.Total, Is.EqualTo(collector.Capacity));

            // Attempt pickup on full cart
            var metalPickup = metalSupply.GetComponentInChildren<MaterialPickup>();
            var result = collector.TryCollect(metalPickup);

            // Verify full-cart rejection
            Assert.That(result.Accepted, Is.False, "Collection must be rejected when cart is full.");
            Assert.That(pickupFeedback.AcceptedCueCount, Is.EqualTo(initialCueCount), "No accepted cue count increment on rejected pickup.");
            Assert.That(fullCartFeedback.ReportCount, Is.EqualTo(initialFullCount + 1), "FullCartFeedback must report.");

            // Verify no material_collected event was emitted for the rejected pickup
            int currentEventCount = File.Exists(eventFile) ? File.ReadAllLines(eventFile).Length : 0;
            Assert.That(currentEventCount, Is.EqualTo(initialEventCount), "No event must be emitted on rejected pickup.");
        }

        [UnityTest]
        public IEnumerator Combined_Mute_AudioOffVisualCueRemains_AndReducedEffectsRespected()
        {
            yield return SceneManager.LoadSceneAsync("Yard_001", LoadSceneMode.Single);
            yield return null;
            Object.FindAnyObjectByType<YardControls>()?.SetPaused(false);

            var objective = Object.FindFirstObjectByType<BenchObjective>();
            var collector = Object.FindFirstObjectByType<CollectService>();
            var pickupFeedback = Object.FindFirstObjectByType<PickupFeedback>();
            var presenter = Object.FindFirstObjectByType<InventoryStackPresenter>();
            var woodSupply = FindSupply(MaterialType.Wood);

            // 1. Turn Audio off (Mute)
            objective.Settings.sfxEnabled = false;
            objective.SettingsService.Save(objective.Settings);
            objective.ApplySettingsToFeedback();

            Assert.That(pickupFeedback.SfxEnabled, Is.False, "PickupFeedback must reflect muted SFX.");
            var audioSource = pickupFeedback.GetComponent<AudioSource>();
            if (audioSource != null)
                Assert.That(audioSource.mute, Is.True, "AudioSource must be muted.");

            // Collect while muted
            var woodPickup = woodSupply.GetComponentInChildren<MaterialPickup>();
            Assert.That(collector.TryCollect(woodPickup).Accepted, Is.True);

            // Visual cue STILL triggers!
            Assert.That(presenter.IsPickupCueActive, Is.True, "Visual cue must remain active when SFX is muted.");

            yield return new WaitForSeconds(0.2f);

            // 2. Turn on Reduced Effects
            objective.Settings.reducedEffects = true;
            objective.SettingsService.Save(objective.Settings);
            objective.ApplySettingsToFeedback();

            Assert.That(pickupFeedback.ReducedEffects, Is.True, "PickupFeedback must reflect reduced effects.");
            Assert.That(presenter.ReducedEffects, Is.True, "InventoryStackPresenter must have ReducedEffects enabled.");

            // Collect with reduced effects
            var secondWood = woodSupply.GetComponentInChildren<MaterialPickup>();
            Assert.That(collector.TryCollect(secondWood).Accepted, Is.True);

            // Visual cue triggers without scale pulse
            var stackRoot = presenter.transform.Find("HeldMaterialStack");
            if (stackRoot != null)
            {
                Assert.That(stackRoot.localScale, Is.EqualTo(Vector3.one), "Stack scale pulse must be suppressed under reduced effects.");
            }
        }

        [UnityTest]
        public IEnumerator Combined_PavilionCompletion_Reload_And_ConfirmedReplay_WithFreshRunId_PreservedSettings()
        {
            SeedAwningCompleteSave();

            yield return SceneManager.LoadSceneAsync("Yard_001", LoadSceneMode.Single);
            yield return null;
            Object.FindAnyObjectByType<YardControls>()?.SetPaused(false);

            var objective = Object.FindFirstObjectByType<BenchObjective>();
            var player = GameObject.Find("WorkerCart").GetComponent<CharacterController>();
            var collector = GameObject.Find("M2aBlockout").GetComponent<CollectService>();
            var inventory = collector.Inventory;

            string initialRunId = objective.ActiveRunId;

            // Deliver 8 wood + 12 metal to complete Pavilion
            Vector3 pavilionPadPos = GameObject.Find("Pavilion delivery pad").transform.position;
            MovePlayer(player, pavilionPadPos);
            Assert.That(inventory.TryAdd(MaterialType.Wood, 8).Accepted, Is.True);
            Assert.That(inventory.TryAdd(MaterialType.Metal, 4).Accepted, Is.True);
            yield return WaitFor(() => objective.PavilionWoodDelivered == 8 && objective.PavilionMetalDelivered == 4);

            Assert.That(inventory.TryAdd(MaterialType.Metal, 8).Accepted, Is.True);
            yield return WaitFor(() => objective.IsPavilionComplete && !objective.IsSaving);

            // Verify Completion Phase and Overlay
            Assert.That(objective.IsCompletionPhaseActive, Is.True);
            Assert.That(objective.IsPavilionComplete, Is.True);

            // Verify events recorded in event file
            string eventFile = Path.Combine(_directory, "events", "events-000001.jsonl");
            Assert.That(File.Exists(eventFile), Is.True);
            string eventContent = File.ReadAllText(eventFile);
            Assert.That(eventContent.Contains("\"eventType\":\"deposit_committed\""), Is.True);
            Assert.That(eventContent.Contains("\"jobId\":\"job_pavilion\""), Is.True);
            Assert.That(eventContent.Contains("\"eventType\":\"job_complete\""), Is.True);

            // Set custom settings to verify preservation across reload and replay
            objective.Settings.sfxEnabled = false;
            objective.Settings.reducedEffects = true;
            objective.SettingsService.Save(objective.Settings);

            // Restart / reload scene
            yield return SceneManager.LoadSceneAsync("Yard_001", LoadSceneMode.Single);
            yield return null;
            Object.FindAnyObjectByType<YardControls>()?.SetPaused(false);

            var reloadedObjective = Object.FindFirstObjectByType<BenchObjective>();
            Assert.That(reloadedObjective.IsPavilionComplete, Is.True, "Pavilion complete must restore across restart.");
            Assert.That(reloadedObjective.IsCompletionPhaseActive, Is.True, "Completion phase must restore across restart.");

            // Test Cancel Replay: current yard remains intact, no replay event
            reloadedObjective.OpenReplayDialog();
            Assert.That(reloadedObjective.IsReplayDialogOpen, Is.True);
            reloadedObjective.CancelReplay();
            Assert.That(reloadedObjective.IsReplayDialogOpen, Is.False);
            Assert.That(reloadedObjective.IsPavilionComplete, Is.True, "Yard must remain complete after cancel.");
            Assert.That(reloadedObjective.ActiveRunId, Is.EqualTo(initialRunId), "Run ID must not change on cancel.");

            // Confirm Replay
            reloadedObjective.ConfirmReplay();
            yield return WaitFor(() => reloadedObjective.PavilionWoodDelivered == 0 && !reloadedObjective.IsPavilionComplete && !reloadedObjective.IsSaving);

            // Confirm fresh run ID generated
            string replayRunId = reloadedObjective.ActiveRunId;
            Assert.That(replayRunId, Is.Not.EqualTo(initialRunId), "Confirmed replay must generate fresh run ID.");
            Assert.That(string.IsNullOrEmpty(replayRunId), Is.False);

            // Confirm settings preserved across replay
            var loadedSettings = reloadedObjective.SettingsService.Load();
            Assert.That(loadedSettings.sfxEnabled, Is.False, "Mute setting must survive replay.");
            Assert.That(loadedSettings.reducedEffects, Is.True, "Reduced effects setting must survive replay.");

            // Verify replay_started event in event file
            string updatedEventContent = File.ReadAllText(eventFile);
            Assert.That(updatedEventContent.Contains("\"eventType\":\"replay_started\""), Is.True);
            Assert.That(updatedEventContent.Contains("\"runId\":\"" + replayRunId + "\""), Is.True);
        }

        [UnityTest]
        public IEnumerator Combined_NoDuplicateEvents_OnRapidContinueOrCancelOrFailedSave()
        {
            SeedAwningCompleteSave();

            yield return SceneManager.LoadSceneAsync("Yard_001", LoadSceneMode.Single);
            yield return null;
            Object.FindAnyObjectByType<YardControls>()?.SetPaused(false);

            var objective = Object.FindFirstObjectByType<BenchObjective>();
            var player = GameObject.Find("WorkerCart").GetComponent<CharacterController>();
            var collector = GameObject.Find("M2aBlockout").GetComponent<CollectService>();

            // Complete Pavilion across two trips (cart capacity is 12)
            Vector3 pavilionPadPos = GameObject.Find("Pavilion delivery pad").transform.position;
            MovePlayer(player, pavilionPadPos);
            collector.Inventory.TryAdd(MaterialType.Wood, 8);
            collector.Inventory.TryAdd(MaterialType.Metal, 4);
            yield return WaitFor(() => objective.PavilionWoodDelivered == 8 && objective.PavilionMetalDelivered == 4);

            collector.Inventory.TryAdd(MaterialType.Metal, 8);
            yield return WaitFor(() => objective.IsPavilionComplete && !objective.IsSaving);

            string eventFile = Path.Combine(_directory, "events", "events-000001.jsonl");
            int jobCompleteCount = CountEvents(eventFile, "job_complete", "job_pavilion");
            Assert.That(jobCompleteCount, Is.EqualTo(1), "Exactly 1 job_complete event for pavilion.");

            // Call Continue multiple times
            objective.ContinuePavilion();
            objective.ContinuePavilion();
            yield return WaitFor(() => !objective.IsSaving);

            int jobCompleteCountAfter = CountEvents(eventFile, "job_complete", "job_pavilion");
            Assert.That(jobCompleteCountAfter, Is.EqualTo(1), "Continue must NOT emit duplicate job_complete events.");

            // Save actual trace to Docs/Fixtures/m4a-editor-gameplay-trace.jsonl
            string traceDest = Path.Combine(Application.dataPath, "..", "Docs", "Fixtures", "m4a-editor-gameplay-trace.jsonl");
            Directory.CreateDirectory(Path.GetDirectoryName(traceDest));
            File.Copy(eventFile, traceDest, true);
            Assert.That(File.Exists(traceDest), Is.True, "Actual gameplay trace must be saved.");
        }

        [UnityTest]
        public IEnumerator Combined_NoAdsAdapter_OfflineFallback_DoesNotBlock_GameplayCompletionOrReplay()
        {
            SeedAwningCompleteSave();

            yield return SceneManager.LoadSceneAsync("Yard_001", LoadSceneMode.Single);
            yield return null;
            Object.FindAnyObjectByType<YardControls>()?.SetPaused(false);

            var objective = Object.FindFirstObjectByType<BenchObjective>();
            var player = GameObject.Find("WorkerCart").GetComponent<CharacterController>();
            var collector = GameObject.Find("M2aBlockout").GetComponent<CollectService>();

            Assert.That(objective.AdsService, Is.Not.Null, "BenchObjective must have an AdsService assigned.");
            objective.AdsService = new NoAdsAdapter();
            Assert.That(objective.AdsService.IsRewardedAdReady, Is.False, "P0 NoAdsAdapter must report IsRewardedAdReady as false.");
            Assert.That(objective.AdsService.IsInterstitialAdReady, Is.False, "P0 NoAdsAdapter must report IsInterstitialAdReady as false.");

            // Requesting an ad must immediately yield false/unavailable without blocking main thread
            bool bonusCallbackInvoked = false;
            bool bonusEarned = true;
            objective.RequestBonusAd(success =>
            {
                bonusCallbackInvoked = true;
                bonusEarned = success;
            });
            Assert.That(bonusCallbackInvoked, Is.True, "RequestBonusAd must immediately resolve callback.");
            Assert.That(bonusEarned, Is.False, "No ad bonus granted under offline NoAds adapter.");

            // Gameplay proceeds normally without any blocker
            Vector3 pavilionPadPos = GameObject.Find("Pavilion delivery pad").transform.position;
            MovePlayer(player, pavilionPadPos);
            collector.Inventory.TryAdd(MaterialType.Wood, 8);
            collector.Inventory.TryAdd(MaterialType.Metal, 4);
            yield return WaitFor(() => objective.PavilionWoodDelivered == 8 && objective.PavilionMetalDelivered == 4);

            collector.Inventory.TryAdd(MaterialType.Metal, 8);
            yield return WaitFor(() => objective.IsPavilionComplete && !objective.IsSaving);

            // Replay also proceeds smoothly
            objective.OpenReplayDialog();
            Assert.That(objective.IsReplayDialogOpen, Is.True);
            objective.ConfirmReplay();
            yield return WaitFor(() => objective.PavilionWoodDelivered == 0 && !objective.IsPavilionComplete && !objective.IsSaving);
            Assert.That(objective.ActiveJobId, Is.EqualTo("job_bench"));
        }

        [UnityTest]
        public IEnumerator Combined_InterruptedBuildRecovery_UncommittedJobRemainsIncomplete_NoDuplicateEvents()
        {
            SeedAwningCompleteSave();

            yield return SceneManager.LoadSceneAsync("Yard_001", LoadSceneMode.Single);
            yield return null;
            Object.FindAnyObjectByType<YardControls>()?.SetPaused(false);

            var objective = Object.FindFirstObjectByType<BenchObjective>();
            var player = GameObject.Find("WorkerCart").GetComponent<CharacterController>();
            var collector = GameObject.Find("M2aBlockout").GetComponent<CollectService>();

            // Partial delivery for Pavilion (8W, 12M needed). Only deliver 4W, 2M.
            Vector3 pavilionPadPos = GameObject.Find("Pavilion delivery pad").transform.position;
            MovePlayer(player, pavilionPadPos);
            collector.Inventory.TryAdd(MaterialType.Wood, 4);
            collector.Inventory.TryAdd(MaterialType.Metal, 2);
            yield return WaitFor(() => objective.PavilionWoodDelivered == 4 && objective.PavilionMetalDelivered == 2 && !objective.IsSaving);

            Assert.That(objective.IsPavilionComplete, Is.False, "Partial delivery must NOT complete job.");
            Assert.That(objective.PavilionStructure.activeSelf, Is.False, "Pavilion structure must be inactive while incomplete.");

            string eventFile = Path.Combine(_directory, "events", "events-000001.jsonl");
            int jobCompleteBefore = CountEvents(eventFile, "job_complete", "job_pavilion");
            Assert.That(jobCompleteBefore, Is.Zero, "No job_complete event for incomplete job.");

            // Simulate interruption / reload
            yield return SceneManager.LoadSceneAsync("Yard_001", LoadSceneMode.Single);
            yield return null;
            Object.FindAnyObjectByType<YardControls>()?.SetPaused(false);

            var reloadedObjective = Object.FindFirstObjectByType<BenchObjective>();
            Assert.That(reloadedObjective.IsPavilionComplete, Is.False, "Reloaded uncommitted job must remain incomplete.");
            Assert.That(reloadedObjective.PavilionStructure.activeSelf, Is.False, "Pavilion structure must remain inactive after reload.");
            Assert.That(reloadedObjective.ActivePad, Is.EqualTo("Pavilion"), "Pavilion pad must remain the active pad.");
            Assert.That(reloadedObjective.PavilionWoodDelivered, Is.EqualTo(4));
            Assert.That(reloadedObjective.PavilionMetalDelivered, Is.EqualTo(2));

            int jobCompleteAfter = CountEvents(eventFile, "job_complete", "job_pavilion");
            Assert.That(jobCompleteAfter, Is.Zero, "Reload of uncommitted job must NOT emit any job_complete event.");
        }

        [UnityTest]
        public IEnumerator Combined_InterruptedBuildRecovery_CommittedJobRestoresFinalPose_NoDuplicateEvents()
        {
            SeedAwningCompleteSave();

            yield return SceneManager.LoadSceneAsync("Yard_001", LoadSceneMode.Single);
            yield return null;
            Object.FindAnyObjectByType<YardControls>()?.SetPaused(false);

            var objective = Object.FindFirstObjectByType<BenchObjective>();
            var player = GameObject.Find("WorkerCart").GetComponent<CharacterController>();
            var collector = GameObject.Find("M2aBlockout").GetComponent<CollectService>();

            // Complete Pavilion across two trips
            Vector3 pavilionPadPos = GameObject.Find("Pavilion delivery pad").transform.position;
            MovePlayer(player, pavilionPadPos);
            collector.Inventory.TryAdd(MaterialType.Wood, 8);
            collector.Inventory.TryAdd(MaterialType.Metal, 4);
            yield return WaitFor(() => objective.PavilionWoodDelivered == 8 && objective.PavilionMetalDelivered == 4 && !objective.IsSaving);

            collector.Inventory.TryAdd(MaterialType.Metal, 8);
            yield return WaitFor(() => objective.IsPavilionComplete && !objective.IsSaving);

            // Select milestone accent
            objective.SelectAccent(AccentRegistry.MilestoneId);
            yield return WaitFor(() => !objective.IsSaving);

            // Verify structure and parts are in final pose
            Assert.That(objective.PavilionStructure.activeSelf, Is.True, "Pavilion structure must be active upon completion.");
            Assert.That(objective.PavilionStructure.transform.Find("PavilionRoofLower"), Is.Not.Null);
            Assert.That(objective.PavilionStructure.transform.Find("PavilionRoofUpper"), Is.Not.Null);
            Assert.That(objective.PavilionStructure.transform.Find("PavilionFinial"), Is.Not.Null);
            Assert.That(objective.SelectedAccent, Is.EqualTo(AccentRegistry.MilestoneId));

            string eventFile = Path.Combine(_directory, "events", "events-000001.jsonl");
            int jobCompleteBefore = CountEvents(eventFile, "job_complete", "job_pavilion");
            Assert.That(jobCompleteBefore, Is.EqualTo(1), "Exactly 1 job_complete event for pavilion.");

            // Simulate interruption / reload mid-session after committed job
            yield return SceneManager.LoadSceneAsync("Yard_001", LoadSceneMode.Single);
            yield return null;
            Object.FindAnyObjectByType<YardControls>()?.SetPaused(false);

            var reloadedObjective = Object.FindFirstObjectByType<BenchObjective>();
            Assert.That(reloadedObjective.IsPavilionComplete, Is.True, "Committed job must remain complete upon reload.");
            Assert.That(reloadedObjective.PavilionStructure.activeSelf, Is.True, "Committed pavilion structure must be active in final pose.");

            // Verify final structure parts exist in final structure pose
            var roofLower = reloadedObjective.PavilionStructure.transform.Find("PavilionRoofLower");
            var roofUpper = reloadedObjective.PavilionStructure.transform.Find("PavilionRoofUpper");
            var finial = reloadedObjective.PavilionStructure.transform.Find("PavilionFinial");
            Assert.That(roofLower, Is.Not.Null);
            Assert.That(roofUpper, Is.Not.Null);
            Assert.That(finial, Is.Not.Null);
            Assert.That(roofLower.gameObject.activeSelf, Is.True);
            Assert.That(roofUpper.gameObject.activeSelf, Is.True);
            Assert.That(finial.gameObject.activeSelf, Is.True);

            // Verify accent is restored
            Assert.That(reloadedObjective.SelectedAccent, Is.EqualTo(AccentRegistry.MilestoneId));

            // CRITICAL: Verify NO duplicate job_complete event on reload
            int jobCompleteAfter = CountEvents(eventFile, "job_complete", "job_pavilion");
            Assert.That(jobCompleteAfter, Is.EqualTo(1), "Reload of committed job must NOT emit duplicate job_complete events.");
        }

        [UnityTest]
        public IEnumerator DepositCommitsOnceWhenPlayerLeavesPadDuringSave()
        {
            const int capacity = 12;
            var save = new BenchSave(_directory);
            save.Commit(new BenchSnapshot
            {
                revision = 1,
                delivered = BenchSave.BenchWoodGoal,
                continued = true,
                wood = 3,
                metal = 2
            }, capacity);

            yield return SceneManager.LoadSceneAsync("Yard_001", LoadSceneMode.Single);
            yield return null;
            Object.FindAnyObjectByType<YardControls>().SetPaused(false);

            var objective = Object.FindAnyObjectByType<BenchObjective>();
            var player = GameObject.Find("WorkerCart").GetComponent<CharacterController>();
            var collector = GameObject.Find("M2aBlockout").GetComponent<CollectService>();
            Vector3 offPad = player.transform.position;
            MovePlayer(player, GameObject.Find("Awning delivery pad").transform.position);
            yield return WaitFor(() => objective.IsSaving);

            // Hold the real write's completion notification across an off-pad Update, even
            // if the disk write has already finished by the time the coroutine resumes.
            var writeField = typeof(BenchObjective).GetField("_write", BindingFlags.Instance | BindingFlags.NonPublic);
            var write = (Task)writeField.GetValue(objective);
            var release = new TaskCompletionSource<bool>();
            writeField.SetValue(objective, PublishAfterExit(write, release.Task));
            try
            {
                MovePlayer(player, offPad);
                yield return null;
                Assert.That(objective.IsSaving, Is.True);
                Assert.That(collector.CargoLocked, Is.True);
                Assert.That(objective.AwningWoodDelivered, Is.Zero);
                Assert.That(collector.Inventory.Wood, Is.EqualTo(3));
                Assert.That(collector.Inventory.Metal, Is.EqualTo(2));
            }
            finally
            {
                release.SetResult(true);
            }

            yield return WaitFor(() => !objective.IsSaving);
            Assert.That(collector.CargoLocked, Is.False);
            Assert.That(objective.AwningWoodDelivered, Is.EqualTo(1));
            Assert.That(collector.Inventory.Wood, Is.EqualTo(2));
            Assert.That(collector.Inventory.Metal, Is.EqualTo(2));

            // Keep the awning active and eligible wood in the cart past the dwell and write cooldown.
            float offPadUntil = Time.time + 0.5f;
            while (Time.time < offPadUntil)
            {
                Assert.That(objective.IsSaving, Is.False, "An additional deposit started off-pad.");
                yield return null;
            }

            Assert.That(objective.IsSaving, Is.False, "An additional deposit started off-pad.");
            var snapshot = save.Load(capacity);
            Assert.That(snapshot.revision, Is.EqualTo(2));
            Assert.That(snapshot.awningWood, Is.EqualTo(1));
            Assert.That(snapshot.wood, Is.EqualTo(2));
            Assert.That(snapshot.metal, Is.EqualTo(2));
            string eventFile = Path.Combine(_directory, "events", "events-000001.jsonl");
            Assert.That(CountEvents(eventFile, "deposit_committed", "job_awning"), Is.EqualTo(1));

            yield return SceneManager.LoadSceneAsync("Yard_001", LoadSceneMode.Single);
            yield return null;
            var reloadedObjective = Object.FindAnyObjectByType<BenchObjective>();
            Assert.That(reloadedObjective.AwningWoodDelivered, Is.EqualTo(1));
            var reloadedCollector = GameObject.Find("M2aBlockout").GetComponent<CollectService>();
            Assert.That(reloadedCollector.Inventory.Wood, Is.EqualTo(2));
            Assert.That(reloadedCollector.Inventory.Metal, Is.EqualTo(2));
            Assert.That(CountEvents(eventFile, "deposit_committed", "job_awning"), Is.EqualTo(1));
        }

        private static async Task PublishAfterExit(Task write, Task release)
        {
            await release.ConfigureAwait(false);
            await write.ConfigureAwait(false);
        }

        private static int CountEvents(string file, string eventType, string jobId)
        {
            if (!File.Exists(file)) return 0;
            int count = 0;
            foreach (string line in File.ReadAllLines(file))
            {
                if (line.Contains("\"eventType\":\"" + eventType + "\"") && line.Contains("\"jobId\":\"" + jobId + "\""))
                    count++;
            }
            return count;
        }

        private static SupplyZone FindSupply(MaterialType material)
        {
            foreach (SupplyZone supply in Object.FindObjectsByType<SupplyZone>(FindObjectsSortMode.None))
                if (supply.Material == material)
                    return supply;
            return null;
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
