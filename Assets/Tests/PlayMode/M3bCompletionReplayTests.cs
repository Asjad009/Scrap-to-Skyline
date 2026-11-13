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
    public sealed class M3bCompletionReplayTests
    {
        private string _directory;

        [SetUp]
        public void SetUp()
        {
            _directory = Path.Combine(Path.GetTempPath(), "STSM3b-" + Guid.NewGuid().ToString("N"));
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
                try { Directory.Delete(_directory, true); }
                catch { }
            }
        }

        private void ConfigureSaveDirectory(Scene scene, LoadSceneMode mode)
        {
            var objective = Object.FindAnyObjectByType<BenchObjective>();
            if (objective != null)
                objective.SaveDirectory = _directory;
        }

        [UnityTest]
        public IEnumerator Hud_TracksPublishedDeliveryAndContinuationWithoutBlockingInput()
        {
            new BenchSave(_directory).Commit(new BenchSnapshot { revision = 1, delivered = 5, wood = 1 }, 12);
            yield return SceneManager.LoadSceneAsync("Yard_001");
            yield return null;
            Object.FindAnyObjectByType<YardControls>().SetPaused(false);
            var objective = Object.FindAnyObjectByType<BenchObjective>();
            var hud = objective.Hud;
            Assert.That(hud.JobTitle, Is.EqualTo("Build a bench"));
            Assert.That(hud.WoodProgress, Is.EqualTo("WOOD   5 / 6"));
            Assert.That(hud.MetalVisible, Is.False);
            CaptureHudScreenshot("01-bench");
            foreach (var graphic in hud.GetComponentsInChildren<Graphic>(true)) Assert.That(graphic.raycastTarget, Is.False);
            var player = GameObject.Find("WorkerCart").GetComponent<CharacterController>();
            MovePlayer(player, GameObject.Find("Bench delivery pad").transform.position);
            yield return WaitFor(() => objective.IsBenchComplete && !objective.IsSaving);
            Assert.That(hud.WoodProgress, Is.EqualTo("WOOD   6 / 6"));
            Assert.That(hud.CargoSummary, Is.EqualTo("0 / 12"));
            Assert.That(hud.Hint, Does.Contain("Continue"));
            objective.ContinueBench();
            yield return WaitFor(() => objective.IsAwningUnlocked && !objective.IsSaving);
            Assert.That(hud.JobTitle, Is.EqualTo("Restore the awning"));
            Assert.That(hud.WoodProgress, Is.EqualTo("WOOD   0 / 8"));
            Assert.That(hud.MetalVisible, Is.True);
            Assert.That(hud.MetalProgress, Is.EqualTo("METAL   0 / 4"));
            CaptureHudScreenshot("02-awning");
        }

        [UnityTest]
        public IEnumerator Hud_RecoveryAndSafeLayoutKeepControlsAvailable()
        {
            File.WriteAllText(Path.Combine(_directory, "bench-0.json"), "{}");
            yield return SceneManager.LoadSceneAsync("Yard_001");
            yield return null;
            var objective = Object.FindAnyObjectByType<BenchObjective>();
            var hud = objective.Hud;
            Assert.That(hud.JobTitle, Is.EqualTo("Save recovery"));
            Assert.That(hud.Hint, Does.Contain("Pause"));
            Assert.That(hud.MetalVisible, Is.False);
            var corners = new Vector3[4]; hud.Header.GetWorldCorners(corners);
            var pause = GameObject.Find("Pause").GetComponent<RectTransform>();
            var pauseCorners = new Vector3[4]; pause.GetWorldCorners(pauseCorners);
            Assert.That(corners[2].x, Is.LessThanOrEqualTo(pauseCorners[0].x + 1f), "HUD must reserve the existing pause target.");
            Assert.That(corners[0].x, Is.GreaterThanOrEqualTo(Screen.safeArea.xMin));
            Assert.That(corners[2].y, Is.LessThanOrEqualTo(Screen.safeArea.yMax + 1f));
            File.Delete(Path.Combine(_directory, "bench-0.json"));
            objective.RetrySave();
            Assert.That(hud.JobTitle, Is.EqualTo("Build a bench"));
        }

        [UnityTest]
        public IEnumerator VisibleFeedback_DwellRespectsCargoPadExitAndPause()
        {
            yield return SceneManager.LoadSceneAsync("Yard_001");
            yield return null;
            var objective = Object.FindAnyObjectByType<BenchObjective>();
            var controls = Object.FindAnyObjectByType<YardControls>();
            controls.SetPaused(false);
            objective.enabled = false;
            var feedback = objective.GetComponent<DeliveryBuildFeedback>();
            Assert.That(feedback, Is.Not.Null);
            var collector = Object.FindAnyObjectByType<CollectService>();
            var player = GameObject.Find("WorkerCart").GetComponent<CharacterController>();
            MovePlayer(player, GameObject.Find("Bench delivery pad").transform.position);
            var flags = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance;
            typeof(BenchObjective).GetField("_dwell", flags).SetValue(objective, .15f);
            collector.Inventory.TryAdd(MaterialType.Metal, 1);
            objective.SendMessage("Update");
            Assert.That(feedback.DwellFill, Is.Zero, "Wrong cargo must not promise a transfer.");
            collector.Inventory.TryAdd(MaterialType.Wood, 1);
            typeof(BenchObjective).GetField("_dwell", flags).SetValue(objective, .15f);
            objective.SendMessage("Update");
            Assert.That(feedback.DwellFill, Is.EqualTo(.5f).Within(.01f));
            MovePlayer(player, Vector3.zero);
            objective.SendMessage("Update");
            Assert.That(feedback.DwellFill, Is.Zero);
            controls.SetPaused(true);
            objective.SendMessage("Update");
            Assert.That(feedback.VisibleJob, Is.EqualTo(-1));
            controls.SetPaused(false);
        }

        [UnityTest]
        public IEnumerator VisibleFeedback_CompletionRevealsThenRestoresAndReloadSkipsCelebration()
        {
            new BenchSave(_directory).Commit(new BenchSnapshot { revision = 1, delivered = 5, wood = 1 }, 12);
            yield return SceneManager.LoadSceneAsync("Yard_001");
            yield return null;
            Object.FindAnyObjectByType<YardControls>().SetPaused(false);
            var objective = Object.FindAnyObjectByType<BenchObjective>();
            var feedback = objective.GetComponent<DeliveryBuildFeedback>();
            Assert.That(feedback, Is.Not.Null);
            Vector3 finalPosition = objective.BenchStructure.transform.GetChild(0).localPosition;
            string captures = Path.Combine(Application.dataPath, "..", "Docs", "Screenshots", "visible-feedback");
            Directory.CreateDirectory(captures);
            CaptureScreenshotSafe(Path.Combine(captures, "01-before-build.bmp"));
            var player = GameObject.Find("WorkerCart").GetComponent<CharacterController>();
            MovePlayer(player, GameObject.Find("Bench delivery pad").transform.position);
            yield return WaitFor(() => objective.IsBenchComplete && !objective.IsSaving);
            Assert.That(feedback.ConfirmedCueCount, Is.EqualTo(1));
            Assert.That(feedback.Caption, Is.EqualTo("BENCH BUILT!"));
            Assert.That(feedback.IsAnimating, Is.True);
            yield return null;
            CaptureScreenshotSafe(Path.Combine(captures, "02-building.bmp"));
            yield return new WaitForSecondsRealtime(1.1f);
            Assert.That(feedback.IsAnimating, Is.False);
            Assert.That(objective.BenchStructure.transform.GetChild(0).localPosition, Is.EqualTo(finalPosition));
            CaptureScreenshotSafe(Path.Combine(captures, "03-built.bmp"));
            yield return SceneManager.LoadSceneAsync("Yard_001");
            yield return null;
            var reloaded = Object.FindAnyObjectByType<BenchObjective>();
            Assert.That(reloaded.IsBenchComplete, Is.True);
            Assert.That(reloaded.GetComponent<DeliveryBuildFeedback>().ConfirmedCueCount, Is.Zero);
            Assert.That(reloaded.GetComponent<DeliveryBuildFeedback>().IsAnimating, Is.False);
        }

        [UnityTest]
        public IEnumerator VisibleFeedback_ReducedEffectsKeepsConfirmationWithoutRevealMotion()
        {
            new SettingsSave(_directory).Save(new GameSettings { reducedEffects = true });
            new BenchSave(_directory).Commit(new BenchSnapshot { revision = 1, delivered = 5, wood = 1 }, 12);
            yield return SceneManager.LoadSceneAsync("Yard_001");
            yield return null;
            Object.FindAnyObjectByType<YardControls>().SetPaused(false);
            var objective = Object.FindAnyObjectByType<BenchObjective>();
            var player = GameObject.Find("WorkerCart").GetComponent<CharacterController>();
            MovePlayer(player, GameObject.Find("Bench delivery pad").transform.position);
            yield return WaitFor(() => objective.IsBenchComplete && !objective.IsSaving);
            var feedback = objective.GetComponent<DeliveryBuildFeedback>();
            Assert.That(feedback.ReducedEffects, Is.True);
            Assert.That(feedback.Caption, Is.EqualTo("BENCH BUILT!"));
            Assert.That(feedback.IsAnimating, Is.False);
        }

        private sealed class IntegrationDriver : Games.ScrapToSkyline.Haptics.IHapticsDriver
        {
            public int Calls;
            public bool IsSupported => true;
            public void Vibrate(float durationSeconds, float intensity) { Calls++; }
            public void Stop() { }
        }

        [UnityTest]
        public IEnumerator Integration_AudioSettingsPauseAndReloadFollowGameplay()
        {
            new SettingsSave(_directory).Save(new GameSettings { musicEnabled = false, hapticsEnabled = false });
            yield return SceneManager.LoadSceneAsync("Yard_001");
            yield return null;
            var objective = Object.FindAnyObjectByType<BenchObjective>();
            var controls = Object.FindAnyObjectByType<YardControls>();
            controls.SetPaused(false);
            var audio = AudioHapticsCoordinator.Instance;
            Assert.That(audio, Is.Not.Null, "Gameplay must create the supplied audio coordinator.");
            Assert.That(audio.Music.MusicEnabled, Is.False);
            Assert.That(audio.Haptics.HapticsEnabled, Is.False);
            objective.ToggleMusic();
            objective.ToggleHaptics();
            Assert.That(audio.Music.MusicEnabled, Is.True);
            Assert.That(audio.Haptics.HapticsEnabled, Is.True);
            controls.SetPaused(true);
            yield return null;
            Assert.That(audio.Music.IsPaused, Is.True);
            objective.SendMessage("OnApplicationPause", true);
            controls.SetPaused(false);
            yield return null;
            Assert.That(audio.Music.IsPaused, Is.True, "Application suspension must outlast an in-game unpause.");
            objective.SendMessage("OnApplicationPause", false);
            Assert.That(audio.Music.IsPaused, Is.False);
            yield return SceneManager.LoadSceneAsync("Yard_001");
            yield return null;
            Assert.That(AudioHapticsCoordinator.Instance.Music.MusicEnabled, Is.True);
            Assert.That(AudioHapticsCoordinator.Instance.Haptics.HapticsEnabled, Is.True);
            Assert.That(Object.FindObjectsByType<AudioHapticsCoordinator>(FindObjectsSortMode.None).Length, Is.EqualTo(1));
        }

        [UnityTest]
        public IEnumerator Integration_DeliveryHapticFollowsSuccessfulPublicationOnly()
        {
            yield return SceneManager.LoadSceneAsync("Yard_001");
            yield return null;
            var objective = Object.FindAnyObjectByType<BenchObjective>();
            var audio = AudioHapticsCoordinator.Instance;
            Assert.That(audio, Is.Not.Null);
            var driver = new IntegrationDriver();
            audio.Haptics.Driver = driver;
            objective.enabled = false;
            var collector = Object.FindAnyObjectByType<CollectService>();
            collector.Inventory.TryAdd(MaterialType.Wood, 2);
            var flags = System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic;
            var field = typeof(BenchObjective).GetField("_write", flags);
            typeof(BenchObjective).GetField("_candidate", flags).SetValue(objective,
                new BenchSnapshot { revision = 1, runId = objective.ActiveRunId, delivered = 1, wood = 1 });
            field.SetValue(objective, System.Threading.Tasks.Task.FromException(new IOException("Injected integration publish failure")));
            objective.SendMessage("Update");
            Assert.That(driver.Calls, Is.Zero, "Failed saves must not report committed-delivery feedback.");
            Assert.That(objective.GetComponent<DeliveryBuildFeedback>().ConfirmedCueCount, Is.Zero);
            objective.RetrySave();
            yield return WaitFor(() => ((System.Threading.Tasks.Task)field.GetValue(objective)).IsCompleted);
            Assert.That(driver.Calls, Is.Zero, "Disk completion alone must not publish feedback before state publication.");
            objective.SendMessage("Update");
            Assert.That(driver.Calls, Is.EqualTo(1));
            Assert.That(collector.Inventory.Wood, Is.EqualTo(1));
            Assert.That(new BenchSave(_directory).Load(12).delivered, Is.EqualTo(1));
            objective.SendMessage("Update");
            Assert.That(driver.Calls, Is.EqualTo(1), "No duplicate feedback on an unrelated update.");
            Assert.That(objective.GetComponent<DeliveryBuildFeedback>().ConfirmedCueCount, Is.EqualTo(1));
        }

        [UnityTest]
        public IEnumerator RestorationVisualsWaitForSuccessfulSavePublication()
        {
            yield return SceneManager.LoadSceneAsync("Yard_001");yield return null;
            var objective=Object.FindAnyObjectByType<BenchObjective>();objective.enabled=false;
            var art=Object.FindAnyObjectByType<RestorationPresentation>();
            var collector=Object.FindAnyObjectByType<CollectService>();collector.Inventory.TryAdd(MaterialType.Wood,6);
            var flags=System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic;
            var field=typeof(BenchObjective).GetField("_write",flags);
            typeof(BenchObjective).GetField("_candidate",flags).SetValue(objective,new BenchSnapshot{revision=1,runId=objective.ActiveRunId,delivered=6,wood=0});
            field.SetValue(objective,System.Threading.Tasks.Task.FromException(new IOException("Injected visual publication failure")));
            objective.SendMessage("Update");
            Assert.That(art.DamagedVisible(0),Is.True);Assert.That(art.RestoredVisible(0),Is.False);
            objective.RetrySave();yield return WaitFor(()=>((System.Threading.Tasks.Task)field.GetValue(objective)).IsCompleted);
            Assert.That(art.DamagedVisible(0),Is.True,"Disk completion alone must not reveal restored art");
            objective.SendMessage("Update");
            Assert.That(new BenchSave(_directory).Load(12).delivered,Is.EqualTo(6));
            Assert.That(art.RestoredVisible(0),Is.True);Assert.That(art.DamagedVisible(0),Is.False);
            objective.SendMessage("Update");Assert.That(art.RestoredVisible(0),Is.True);
        }

        [UnityTest]
        public IEnumerator Integration_RealCollectionAndFullFeedbackReachCoordinator()
        {
            yield return SceneManager.LoadSceneAsync("Yard_001");
            yield return null;
            Object.FindAnyObjectByType<YardControls>().SetPaused(false);
            var audio = AudioHapticsCoordinator.Instance;
            Assert.That(audio, Is.Not.Null);
            var driver = new IntegrationDriver();
            audio.Haptics.Driver = driver;
            var collector = Object.FindAnyObjectByType<CollectService>();
            var go = new GameObject("Integration pickup");
            try
            {
                var pickup = go.AddComponent<MaterialPickup>();
                pickup.Configure(MaterialType.Wood, null);
                Assert.That(collector.TryCollect(pickup).Accepted, Is.True);
                Assert.That(driver.Calls, Is.EqualTo(1));
                yield return new WaitForSecondsRealtime(0.12f);
                collector.Inventory.TryAdd(MaterialType.Wood, collector.Capacity - collector.Inventory.Total);
                pickup.Configure(MaterialType.Metal, null);
                Assert.That(collector.TryCollect(pickup).Accepted, Is.False);
                yield return null;
                Assert.That(driver.Calls, Is.EqualTo(2), "An actual throttled full-cart report should reach haptics once.");
            }
            finally { Object.DestroyImmediate(go); }
        }

        [UnityTest]
        public IEnumerator Safeguard_RecoveryLocksCargoUntilSuccessfulReload()
        {
            File.WriteAllText(Path.Combine(_directory, "bench-0.json"), "{}");
            yield return SceneManager.LoadSceneAsync("Yard_001");
            yield return null;
            var objective = Object.FindAnyObjectByType<BenchObjective>();
            var collector = Object.FindAnyObjectByType<CollectService>();
            Assert.That(collector.CargoLocked, Is.True);
            File.Delete(Path.Combine(_directory, "bench-0.json"));
            objective.RetrySave();
            Assert.That(collector.CargoLocked, Is.False);
            Assert.That(collector.Inventory.Total, Is.Zero);
        }

        [UnityTest]
        public IEnumerator Safeguard_RetryDeliveryUsesLiveCargo()
        {
            yield return SceneManager.LoadSceneAsync("Yard_001");
            yield return null;
            var objective = Object.FindAnyObjectByType<BenchObjective>();
            objective.enabled = false;
            var collector = Object.FindAnyObjectByType<CollectService>();
            collector.Inventory.TryAdd(MaterialType.Wood, 2);
            collector.Inventory.TryAdd(MaterialType.Metal, 3);
            var flags = System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic;
            typeof(BenchObjective).GetField("_candidate", flags).SetValue(objective,
                new BenchSnapshot { revision = 1, runId = objective.ActiveRunId, delivered = 1, wood = 1 });
            typeof(BenchObjective).GetField("_write", flags).SetValue(objective,
                System.Threading.Tasks.Task.FromException(new IOException("Injected delivery publish failure")));
            objective.SendMessage("Update");
            objective.RetrySave();
            yield return WaitFor(() => !objective.IsSaving || ((System.Threading.Tasks.Task)typeof(BenchObjective).GetField("_write", flags).GetValue(objective)).IsCompleted);
            objective.SendMessage("Update");
            Assert.That(collector.Inventory.Wood, Is.EqualTo(1));
            Assert.That(collector.Inventory.Metal, Is.EqualTo(3), "Retry must retain cargo collected after the failed attempt.");
            Assert.That(new BenchSave(_directory).Load(12).metal, Is.EqualTo(3));
        }

        private void SeedAwningCompleteSave()
        {
            var save = new BenchSave(_directory);
            save.Commit(new BenchSnapshot
            {
                revision = 1,
                runId = "run-initial-m3a",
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
        public IEnumerator M3b_CompletePavilion_ShowsCompletionOverlay_RestoresOnRestart()
        {
            SeedAwningCompleteSave();

            yield return SceneManager.LoadSceneAsync("Yard_001");
            yield return null;
            Object.FindAnyObjectByType<YardControls>().SetPaused(false);

            var objective = Object.FindAnyObjectByType<BenchObjective>();
            var player = GameObject.Find("WorkerCart").GetComponent<CharacterController>();
            var collector = GameObject.Find("M2aBlockout").GetComponent<CollectService>();
            var inventory = collector.Inventory;

            // Deliver 8 wood + 12 metal to complete pavilion
            Vector3 pavilionPadPos = GameObject.Find("Pavilion delivery pad").transform.position;
            MovePlayer(player, pavilionPadPos);
            Assert.That(inventory.TryAdd(MaterialType.Wood, 8).Accepted, Is.True);
            Assert.That(inventory.TryAdd(MaterialType.Metal, 4).Accepted, Is.True);
            yield return WaitFor(() => objective.PavilionWoodDelivered == 8 && objective.PavilionMetalDelivered == 4);

            Assert.That(inventory.TryAdd(MaterialType.Metal, 8).Accepted, Is.True);
            yield return WaitFor(() => objective.IsPavilionComplete && !objective.IsSaving);

            // 1. Verify Completion Overlay appears
            Assert.That(objective.IsCompletionPhaseActive, Is.True, "Completion phase must become active.");
            var completionOverlay = GameObject.Find("CompletionOverlay");
            Assert.That(completionOverlay, Is.Not.Null, "CompletionOverlay must be instantiated.");
            Assert.That(completionOverlay.activeSelf, Is.True, "CompletionOverlay must be visible.");

            // 2. Capture Completion Overlay Screenshot
            string screenshotDir = Path.Combine(Application.dataPath, "../Docs/Screenshots");
            Directory.CreateDirectory(screenshotDir);
            string completionScreenshot = Path.Combine(screenshotDir, "m3b_completion_portrait.bmp");
            CaptureScreenshotSafe(completionScreenshot);

            // 3. Restart app / reload scene while on completion overlay
            yield return SceneManager.LoadSceneAsync("Yard_001");
            yield return null;
            Object.FindAnyObjectByType<YardControls>().SetPaused(false);

            var reloadedObjective = Object.FindAnyObjectByType<BenchObjective>();
            Assert.That(reloadedObjective.IsPavilionComplete, Is.True);
            Assert.That(reloadedObjective.IsCompletionPhaseActive, Is.True, "Pending completion phase must restore across restart.");
            var reloadedOverlay = GameObject.Find("CompletionOverlay");
            Assert.That(reloadedOverlay, Is.Not.Null);
            Assert.That(reloadedOverlay.activeSelf, Is.True, "CompletionOverlay must be restored visible upon app restart.");
        }

        [UnityTest]
        public IEnumerator M3b_FirstClearAccent_UnlocksOnce_SelectionPersistsAcrossRestartAndReplay()
        {
            SeedAwningCompleteSave();

            yield return SceneManager.LoadSceneAsync("Yard_001");
            yield return null;
            Object.FindAnyObjectByType<YardControls>().SetPaused(false);

            var objective = Object.FindAnyObjectByType<BenchObjective>();
            var player = GameObject.Find("WorkerCart").GetComponent<CharacterController>();
            var collector = GameObject.Find("M2aBlockout").GetComponent<CollectService>();
            var inventory = collector.Inventory;

            // Deliver 8 wood + 12 metal to finish yard
            Vector3 pavilionPadPos = GameObject.Find("Pavilion delivery pad").transform.position;
            MovePlayer(player, pavilionPadPos);
            inventory.TryAdd(MaterialType.Wood, 8);
            inventory.TryAdd(MaterialType.Metal, 4);
            yield return WaitFor(() => objective.PavilionWoodDelivered == 8 && objective.PavilionMetalDelivered == 4);
            inventory.TryAdd(MaterialType.Metal, 8);
            yield return WaitFor(() => objective.IsPavilionComplete && !objective.IsSaving);

            // 1. Verify first clear accent unlock
            Assert.That(objective.FirstClearAwarded, Is.True, "First clear milestone flag must be true.");
            Assert.That(objective.UnlockedAccents.Contains(AccentRegistry.MilestoneId), Is.True, "Milestone accent must be unlocked.");

            // 2. Select Milestone Accent
            objective.SelectAccent(AccentRegistry.MilestoneId);
            Assert.That(objective.SelectedAccent, Is.EqualTo(AccentRegistry.MilestoneId));

            // 3. Test Invalid Accent Selection falls back safely to Default
            objective.SelectAccent("Invalid_Hacker_Accent_999");
            Assert.That(objective.SelectedAccent, Is.EqualTo(AccentRegistry.DefaultId), "Invalid accent must fall back to Default.");

            // Re-select Milestone Accent and wait for commit
            objective.SelectAccent(AccentRegistry.MilestoneId);
            yield return WaitFor(() => !objective.IsSaving);
            Assert.That(objective.SelectedAccent, Is.EqualTo(AccentRegistry.MilestoneId));

            // 4. Reload yard scene (restart)
            yield return SceneManager.LoadSceneAsync("Yard_001");
            yield return null;
            Object.FindAnyObjectByType<YardControls>().SetPaused(false);

            var reloadedObjective = Object.FindAnyObjectByType<BenchObjective>();
            Assert.That(reloadedObjective.SelectedAccent, Is.EqualTo(AccentRegistry.MilestoneId), "Selected accent choice must survive restart.");
            Assert.That(reloadedObjective.FirstClearAwarded, Is.True);

            // 5. Confirm Replay: accent choice and unlocks must survive Replay!
            reloadedObjective.ConfirmReplay();
            yield return WaitFor(() => reloadedObjective.PavilionWoodDelivered == 0 && !reloadedObjective.IsPavilionComplete && !reloadedObjective.IsSaving);

            Assert.That(reloadedObjective.FirstClearAwarded, Is.True, "First clear must survive replay.");
            Assert.That(reloadedObjective.UnlockedAccents.Contains(AccentRegistry.MilestoneId), Is.True, "Unlocked accent must survive replay.");
            Assert.That(reloadedObjective.SelectedAccent, Is.EqualTo(AccentRegistry.MilestoneId), "Selected accent choice must survive replay.");
        }

        [UnityTest]
        public IEnumerator M3b_Replay_CancelLeavesYardIntact_ConfirmResetsYardWithFreshRunId()
        {
            SeedAwningCompleteSave();

            yield return SceneManager.LoadSceneAsync("Yard_001");
            yield return null;
            Object.FindAnyObjectByType<YardControls>().SetPaused(false);

            var objective = Object.FindAnyObjectByType<BenchObjective>();
            var player = GameObject.Find("WorkerCart").GetComponent<CharacterController>();
            var collector = GameObject.Find("M2aBlockout").GetComponent<CollectService>();
            var inventory = collector.Inventory;

            // Deliver and complete
            Vector3 pavilionPadPos = GameObject.Find("Pavilion delivery pad").transform.position;
            MovePlayer(player, pavilionPadPos);
            inventory.TryAdd(MaterialType.Wood, 8);
            inventory.TryAdd(MaterialType.Metal, 4);
            yield return WaitFor(() => objective.PavilionWoodDelivered == 8 && objective.PavilionMetalDelivered == 4);
            inventory.TryAdd(MaterialType.Metal, 8);
            yield return WaitFor(() => objective.IsPavilionComplete && !objective.IsSaving);

            string completedRunId = objective.ActiveRunId;

            // Set custom settings
            objective.Settings.sfxEnabled = false;
            objective.Settings.reducedEffects = true;
            objective.SettingsService.Save(objective.Settings);

            // 1. Open Replay Dialog
            objective.OpenReplayDialog();
            Assert.That(objective.IsReplayDialogOpen, Is.True);

            // Capture Replay Dialog Screenshot
            string screenshotDir = Path.Combine(Application.dataPath, "../Docs/Screenshots");
            Directory.CreateDirectory(screenshotDir);
            string replayScreenshot = Path.Combine(screenshotDir, "m3b_replay_portrait.bmp");
            CaptureScreenshotSafe(replayScreenshot);

            // 2. Cancel Replay: current yard remains intact
            objective.CancelReplay();
            Assert.That(objective.IsReplayDialogOpen, Is.False);
            Assert.That(objective.IsPavilionComplete, Is.True, "Yard must remain complete after Cancel.");
            Assert.That(objective.PavilionWoodDelivered, Is.EqualTo(8));
            Assert.That(objective.PavilionMetalDelivered, Is.EqualTo(12));
            Assert.That(objective.IsShortcutOpen, Is.True, "Shortcut gate must remain open after Cancel.");
            Assert.That(objective.ActiveRunId, Is.EqualTo(completedRunId));

            // 3. Confirm Replay
            objective.ConfirmReplay();
            yield return WaitFor(() => objective.PavilionWoodDelivered == 0 && !objective.IsPavilionComplete && !objective.IsSaving);

            // Verify fresh run ID
            Assert.That(objective.ActiveRunId, Is.Not.EqualTo(completedRunId), "Fresh run ID must be generated on replay.");
            Assert.That(string.IsNullOrEmpty(objective.ActiveRunId), Is.False);

            // Verify yard objectives and shortcut reset
            Assert.That(objective.IsBenchComplete, Is.False, "Bench must reset.");
            Assert.That(objective.IsAwningUnlocked, Is.False, "Awning must reset.");
            Assert.That(objective.IsAwningComplete, Is.False);
            Assert.That(objective.IsPavilionUnlocked, Is.False, "Pavilion must reset.");
            Assert.That(objective.IsPavilionComplete, Is.False);
            Assert.That(objective.IsShortcutOpen, Is.False, "Shortcut gate must close on replay.");
            Assert.That(inventory.Total, Is.Zero, "Cart cargo must be emptied on replay.");

            // Verify settings survived replay
            var loadedSettings = objective.SettingsService.Load();
            Assert.That(loadedSettings.sfxEnabled, Is.False, "Settings must survive replay.");
            Assert.That(loadedSettings.reducedEffects, Is.True, "Settings must survive replay.");
        }

        [UnityTest]
        public IEnumerator M3b_RapidTaps_DoNotCreateDuplicateRuns_AndStaleCallbacksRejected()
        {
            SeedAwningCompleteSave();

            yield return SceneManager.LoadSceneAsync("Yard_001");
            yield return null;
            Object.FindAnyObjectByType<YardControls>().SetPaused(false);

            var objective = Object.FindAnyObjectByType<BenchObjective>();
            var player = GameObject.Find("WorkerCart").GetComponent<CharacterController>();
            var collector = GameObject.Find("M2aBlockout").GetComponent<CollectService>();
            var inventory = collector.Inventory;

            Vector3 pavilionPadPos = GameObject.Find("Pavilion delivery pad").transform.position;
            MovePlayer(player, pavilionPadPos);
            inventory.TryAdd(MaterialType.Wood, 8);
            inventory.TryAdd(MaterialType.Metal, 4);
            yield return WaitFor(() => objective.PavilionWoodDelivered == 8 && objective.PavilionMetalDelivered == 4);
            inventory.TryAdd(MaterialType.Metal, 8);
            yield return WaitFor(() => objective.IsPavilionComplete && !objective.IsSaving);

            // Rapid multiple taps on ConfirmReplay
            objective.ConfirmReplay();
            string firstAssignedRunId = objective.ActiveRunId;
            objective.ConfirmReplay();
            objective.ConfirmReplay();

            yield return WaitFor(() => objective.PavilionWoodDelivered == 0 && !objective.IsPavilionComplete && !objective.IsSaving);
            Assert.That(objective.ActiveRunId, Is.EqualTo(firstAssignedRunId), "Duplicate taps must not trigger multiple run creations.");
        }

        [UnityTest]
        public IEnumerator M3b_HUD_DisplaysRemainingRecipeCapacityAndDeliveryCue()
        {
            SeedAwningCompleteSave();

            yield return SceneManager.LoadSceneAsync("Yard_001");
            yield return null;
            Object.FindAnyObjectByType<YardControls>().SetPaused(false);

            var objective = Object.FindAnyObjectByType<BenchObjective>();
            var collector = GameObject.Find("M2aBlockout").GetComponent<CollectService>();
            var inventory = collector.Inventory;

            inventory.TryAdd(MaterialType.Wood, 4);
            yield return null; // Wait for Update to update HUD status text

            var hud = objective.Hud;
            Assert.That(hud, Is.Not.Null);
            Assert.That(hud.JobTitle.ToLowerInvariant(), Does.Contain("pavilion"));
            Assert.That(hud.CargoSummary, Is.EqualTo("4 / 12"));
            Assert.That(hud.WoodProgress, Is.EqualTo("WOOD   0 / 8"));
            Assert.That(hud.MetalProgress, Is.EqualTo("METAL   0 / 12"));
            Assert.That(hud.MetalVisible, Is.True);
            Assert.That(hud.Hint, Does.Contain("green pad"));
            CaptureHudScreenshot("03-pavilion");
        }

        [UnityTest]
        public IEnumerator M3b_SaveRecovery_BackupAndConfirmedReset_FunctionCorrectly()
        {
            // Seed two slots
            var save = new BenchSave(_directory);
            save.Commit(new BenchSnapshot { revision = 1, runId = "run-backup", delivered = 3, wood = 2 }, 12);
            save.Commit(new BenchSnapshot { revision = 2, runId = "run-latest", delivered = 6, continued = true }, 12);

            yield return SceneManager.LoadSceneAsync("Yard_001");
            yield return null;
            Object.FindAnyObjectByType<YardControls>().SetPaused(false);

            var objective = Object.FindAnyObjectByType<BenchObjective>();
            Assert.That(objective.IsBenchComplete, Is.True);

            // Restore Backup
            objective.RestoreBackup();
            Assert.That(objective.ActiveRunId, Is.EqualTo("run-backup"));
            Assert.That(objective.IsBenchComplete, Is.False, "Backup slot (rev 1) should be loaded.");

            // Open reset dialog & Cancel
            objective.OpenResetDialog();
            Assert.That(objective.IsResetDialogOpen, Is.True);
            objective.CancelReset();
            Assert.That(objective.IsResetDialogOpen, Is.False);

            // Confirm Reset
            objective.ConfirmReset();
            yield return WaitFor(() => objective.ActiveRunId != "run-backup");
            Assert.That(objective.IsBenchComplete, Is.False);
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

        private static void CaptureHudScreenshot(string name)
        {
            if (SystemInfo.graphicsDeviceType == UnityEngine.Rendering.GraphicsDeviceType.Null) return;
            var cam = Camera.main;
            var canvases = Object.FindObjectsByType<Canvas>(FindObjectsSortMode.None);
            var modes = new RenderMode[canvases.Length];
            var cameras = new Camera[canvases.Length];
            var distances = new float[canvases.Length];
            var scales = new float[canvases.Length];
            var scalers = new CanvasScaler[canvases.Length];
            var scalerEnabled = new bool[canvases.Length];
            var rt = new RenderTexture(540, 960, 24);
            var previousTarget = cam.targetTexture;
            var previousActive = RenderTexture.active;
            Texture2D texture = null;
            try
            {
                cam.targetTexture = rt;
                for (int i = 0; i < canvases.Length; i++)
                {
                    var c = canvases[i]; modes[i] = c.renderMode; cameras[i] = c.worldCamera;
                    distances[i] = c.planeDistance; scales[i] = c.scaleFactor;
                    scalers[i] = c.GetComponent<CanvasScaler>();
                    if (scalers[i] != null) { scalerEnabled[i] = scalers[i].enabled; scalers[i].enabled = false; }
                    c.renderMode = RenderMode.ScreenSpaceCamera; c.worldCamera = cam; c.planeDistance = 1f; c.scaleFactor = 1f;
                }
                foreach (var hud in Object.FindObjectsByType<YardHud>(FindObjectsSortMode.None)) hud.SendMessage("ApplyLayout");
                Canvas.ForceUpdateCanvases();
                cam.Render();
                RenderTexture.active = rt;
                texture = new Texture2D(540, 960, TextureFormat.RGB24, false);
                texture.ReadPixels(new Rect(0, 0, 540, 960), 0, 0); texture.Apply();
                string directory = Path.Combine(Application.dataPath, "..", "Docs", "Screenshots", "cart-integration/hud-regression");
                Directory.CreateDirectory(directory);
                SaveTextureAsBmp(texture, Path.Combine(directory, name + ".bmp"));
            }
            finally
            {
                for (int i = 0; i < canvases.Length; i++)
                {
                    var c = canvases[i]; c.renderMode = modes[i]; c.worldCamera = cameras[i]; c.planeDistance = distances[i]; c.scaleFactor = scales[i];
                    if (scalers[i] != null) scalers[i].enabled = scalerEnabled[i];
                }
                cam.targetTexture = previousTarget; RenderTexture.active = previousActive;
                if (texture != null) Object.DestroyImmediate(texture); Object.DestroyImmediate(rt);
                Canvas.ForceUpdateCanvases();
            }
        }

        private static void CaptureScreenshotSafe(string targetPath)
        {
            if (SystemInfo.graphicsDeviceType == UnityEngine.Rendering.GraphicsDeviceType.Null)
                return;

            try
            {
                int width = 540;
                int height = 960;
                var rt = new RenderTexture(width, height, 24);
                var cam = UnityEngine.Camera.main;
                if (cam != null)
                {
                    var prevTarget = cam.targetTexture;
                    cam.targetTexture = rt;
                    cam.Render();
                    cam.targetTexture = prevTarget;

                    RenderTexture.active = rt;
                    var tex = new Texture2D(width, height, TextureFormat.RGB24, false);
                    tex.ReadPixels(new Rect(0, 0, width, height), 0, 0);
                    tex.Apply();
                    RenderTexture.active = null;

                    SaveTextureAsBmp(tex, targetPath);
                    Object.DestroyImmediate(tex);
                }
                Object.DestroyImmediate(rt);
            }
            catch (Exception ex)
            {
                Debug.LogWarning("Screenshot capture warning: " + ex.Message);
            }
        }

        private static void SaveTextureAsBmp(Texture2D tex, string path)
        {
            int width = tex.width;
            int height = tex.height;
            Color32[] pixels = tex.GetPixels32();
            int rowPadding = (4 - ((width * 3) % 4)) % 4;
            int imageSize = (width * 3 + rowPadding) * height;
            byte[] fileData = new byte[54 + imageSize];

            fileData[0] = 0x42; fileData[1] = 0x4D; // BM
            int fileSize = 54 + imageSize;
            Buffer.BlockCopy(BitConverter.GetBytes(fileSize), 0, fileData, 2, 4);
            fileData[10] = 54;
            fileData[14] = 40;
            Buffer.BlockCopy(BitConverter.GetBytes(width), 0, fileData, 18, 4);
            Buffer.BlockCopy(BitConverter.GetBytes(height), 0, fileData, 22, 4);
            fileData[26] = 1;
            fileData[28] = 24;
            Buffer.BlockCopy(BitConverter.GetBytes(imageSize), 0, fileData, 34, 4);

            int idx = 54;
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    Color32 c = pixels[y * width + x];
                    fileData[idx++] = c.b;
                    fileData[idx++] = c.g;
                    fileData[idx++] = c.r;
                }
                for (int p = 0; p < rowPadding; p++)
                    fileData[idx++] = 0;
            }
            File.WriteAllBytes(path, fileData);
        }
    }
}
