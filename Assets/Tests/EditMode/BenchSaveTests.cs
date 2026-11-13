using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using Games.ScrapToSkyline.Gameplay;
using NUnit.Framework;
using UnityEngine;

namespace Games.ScrapToSkyline.EditorTests
{
    public sealed class BenchSaveTests
    {
        private string _directory;
        private BenchSave _save;

        [SetUp]
        public void SetUp()
        {
            _directory = Path.Combine(Path.GetTempPath(), "STSBench-" + Guid.NewGuid().ToString("N"));
            _save = new BenchSave(_directory);
        }

        [TearDown]
        public void TearDown()
        {
            if (!Directory.Exists(_directory))
                return;
            foreach (string file in Directory.GetFiles(_directory))
                File.Delete(file);
            Directory.Delete(_directory);
        }

        [Test]
        public void DamagedLatestSlotFallsBackToPriorCommit()
        {
            Assert.That(_save.Load(12).revision, Is.Zero);
            _save.Commit(new BenchSnapshot { revision = 1, delivered = 1, wood = 5, metal = 3 }, 12);
            _save.Commit(new BenchSnapshot { revision = 2, delivered = 2, wood = 4, metal = 3 }, 12);
            Assert.That(_save.Load(12).revision, Is.EqualTo(2));
            File.WriteAllText(Path.Combine(_directory, "bench-0.json"), "{}");
            var loaded = _save.Load(12);
            Assert.That(loaded.delivered, Is.EqualTo(1));
            Assert.That(loaded.wood, Is.EqualTo(5));
            Assert.That(loaded.metal, Is.EqualTo(3));
        }

        [Test]
        public void BothInvalidSlotsFailWithoutOverwritingRecoveryData()
        {
            Directory.CreateDirectory(_directory);
            string first = Path.Combine(_directory, "bench-0.json");
            string second = Path.Combine(_directory, "bench-1.json");
            File.WriteAllText(first, "{}");
            File.WriteAllText(second, string.Empty);

            Assert.Throws<InvalidDataException>(() => _save.Load(12));
            Assert.That(_save.LoadBackup(12), Is.Null);
            Assert.That(File.ReadAllText(first), Is.EqualTo("{}"));
            Assert.That(File.ReadAllText(second), Is.Empty);
        }

        [Test]
        public void BlockedStagingWritePreservesCommitAndCanBeRetried()
        {
            _save.Commit(new BenchSnapshot { revision = 1, delivered = 4, wood = 2, metal = 3 }, 12);
            var candidate = new BenchSnapshot { revision = 2, delivered = 6, metal = 3 };
            string staging = Path.Combine(_directory, "bench-0.json.tmp");
            using (File.Open(staging, FileMode.CreateNew, FileAccess.Write, FileShare.None))
                Assert.Throws<IOException>(() => _save.Commit(candidate, 12));

            var loaded = _save.Load(12);
            Assert.That(loaded.revision, Is.EqualTo(1));
            Assert.That(loaded.delivered, Is.EqualTo(4));
            Assert.That(loaded.wood, Is.EqualTo(2));
            Assert.That(loaded.metal, Is.EqualTo(3));

            _save.Commit(candidate, 12);
            loaded = _save.Load(12);
            Assert.That(loaded.revision, Is.EqualTo(2));
            Assert.That(loaded.delivered, Is.EqualTo(6));
            Assert.That(loaded.wood, Is.Zero);
            Assert.That(loaded.metal, Is.EqualTo(3));
        }

        [Test]
        public void FailedCandidateLeavesCompletionAndCargoIntact()
        {
            _save.Commit(new BenchSnapshot { revision = 1, delivered = 6, metal = 2 }, 12);
            Assert.Throws<IOException>(() => _save.Commit(new BenchSnapshot
            {
                revision = 2, delivered = 6, wood = 13, continued = true
            }, 12));
            var loaded = _save.Load(12);
            Assert.That(loaded.delivered, Is.EqualTo(6));
            Assert.That(loaded.metal, Is.EqualTo(2));
            Assert.That(loaded.continued, Is.False);

            _save.Commit(new BenchSnapshot { revision = 2, delivered = 6, continued = true }, 12);
            Assert.That(_save.Load(12).continued, Is.True);
            Assert.That(_save.Load(12).metal, Is.Zero);
        }

        [Test]
        public void NewerSchemaBlocksFallbackAndPreservesBothSlots()
        {
            _save.Commit(new BenchSnapshot { revision = 1, delivered = 1 }, 12);
            string newerPath = Path.Combine(_directory, "bench-0.json");
            const string newer = "{\"schema\":2}";
            File.WriteAllText(newerPath, newer);
            Assert.Throws<NotSupportedException>(() => _save.Load(12));
            Assert.That(File.ReadAllText(newerPath), Is.EqualTo(newer));
            Assert.That(File.Exists(Path.Combine(_directory, "bench-1.json")), Is.True);
        }

        [Test]
        public void Safeguard_StaleRevisionCannotReplaceCommittedSlot()
        {
            _save.Commit(new BenchSnapshot { revision = 1, delivered = 1 }, 12);
            _save.Commit(new BenchSnapshot { revision = 2, delivered = 2 }, 12);
            Assert.Throws<IOException>(() => _save.Commit(new BenchSnapshot { revision = 2 }, 12));
            Assert.That(_save.Load(12).delivered, Is.EqualTo(2));
        }

        [Test]
        public void Safeguard_CommitCannotOverwriteExternalNewerSchema()
        {
            _save.Commit(new BenchSnapshot { revision = 1, delivered = 1 }, 12);
            string path = Path.Combine(_directory, "bench-0.json");
            const string newer = "{\"schema\":2}";
            File.WriteAllText(path, newer);
            Assert.Throws<NotSupportedException>(() => _save.Commit(new BenchSnapshot { revision = 2 }, 12));
            Assert.That(File.ReadAllText(path), Is.EqualTo(newer));
        }

        [Test]
        public void PublishFailureAfterInactiveDeletionAllowsRetryWithoutReload()
        {
            _save.Commit(new BenchSnapshot { revision = 1, delivered = 1, wood = 5 }, 12);
            _save.Commit(new BenchSnapshot { revision = 2, delivered = 2, wood = 4 }, 12);
            _save.OnBeforePublish = (staging, _) => File.Delete(staging);
            var candidate = new BenchSnapshot { revision = 3, delivered = 3, wood = 3 };
            Assert.Throws<FileNotFoundException>(() => _save.Write(_save.Prepare(candidate, 12)));
            _save.OnBeforePublish = null;
            // Production retry uses the same loaded writer, not Commit's reload wrapper.
            Assert.DoesNotThrow(() => _save.Write(_save.Prepare(candidate, 12)));
            Assert.That(_save.Load(12).revision, Is.EqualTo(3));
        }

        [Test]
        public void PreparedWriteRejectsExternalNewerSchemaAndPreservesBytes()
        {
            _save.Commit(new BenchSnapshot { revision = 1, delivered = 1 }, 12);
            var prepared = _save.Prepare(new BenchSnapshot { revision = 2, delivered = 2 }, 12);
            string path = Path.Combine(_directory, "bench-0.json");
            const string newer = "{\"schema\":2}";
            File.WriteAllText(path, newer);
            Assert.Throws<IOException>(() => _save.Write(prepared));
            Assert.That(File.ReadAllText(path), Is.EqualTo(newer));
        }

        [Test]
        public void ActualMoveFailurePreservesPreviousCommit()
        {
            _save.Commit(new BenchSnapshot { revision = 1, delivered = 1, wood = 5 }, 12);
            _save.OnBeforePublish = (staging, _) => File.Delete(staging);
            Assert.Throws<FileNotFoundException>(() => _save.Commit(new BenchSnapshot
                { revision = 2, delivered = 2, wood = 4 }, 12));
            Assert.That(_save.Load(12).revision, Is.EqualTo(1));
            Assert.That(_save.Load(12).wood, Is.EqualTo(5));
        }

        [Test]
        public void InterruptedStagingWritePreservesPriorCommittedSlot()
        {
            _save.Commit(new BenchSnapshot { revision = 1, delivered = 1, wood = 5, metal = 3 }, 12);
            _save.OnAfterStagingWrite = (staging, snapshot) =>
            {
                // Simulate partial write / truncation before readback verification
                File.WriteAllText(staging, "{\"schema\":1,\"payload\":");
            };

            Assert.Throws<IOException>(() => _save.Commit(new BenchSnapshot
            {
                revision = 2, delivered = 2, wood = 4, metal = 3
            }, 12));

            var loaded = _save.Load(12);
            Assert.That(loaded.revision, Is.EqualTo(1));
            Assert.That(loaded.delivered, Is.EqualTo(1));
            Assert.That(loaded.wood, Is.EqualTo(5));
            Assert.That(loaded.metal, Is.EqualTo(3));
        }

        [Test]
        public void PublishFailureLeavesPriorSlotIntact()
        {
            _save.Commit(new BenchSnapshot { revision = 1, delivered = 1, wood = 5, metal = 3 }, 12);
            _save.OnBeforePublish = (staging, target) =>
            {
                throw new IOException("Simulated disk error during publish");
            };

            Assert.Throws<IOException>(() => _save.Commit(new BenchSnapshot
            {
                revision = 2, delivered = 2, wood = 4, metal = 3
            }, 12));

            var loaded = _save.Load(12);
            Assert.That(loaded.revision, Is.EqualTo(1));
            Assert.That(loaded.delivered, Is.EqualTo(1));
            Assert.That(loaded.wood, Is.EqualTo(5));
        }

        [Test]
        public void PreserveAndResetQuarantinesDamagedSlotsAndAllowsCleanStart()
        {
            Directory.CreateDirectory(_directory);
            string slot0 = Path.Combine(_directory, "bench-0.json");
            string slot1 = Path.Combine(_directory, "bench-1.json");
            File.WriteAllText(slot0, "corrupt content 0");
            File.WriteAllText(slot1, "corrupt content 1");

            Assert.Throws<InvalidDataException>(() => _save.Load(12));

            _save.PreserveAndReset();

            Assert.That(File.Exists(slot0), Is.False, "Original slot 0 must be renamed.");
            Assert.That(File.Exists(slot1), Is.False, "Original slot 1 must be renamed.");
            Assert.That(File.Exists(slot0 + ".corrupt"), Is.True, "Corrupt slot 0 must be preserved.");
            Assert.That(File.Exists(slot1 + ".corrupt"), Is.True, "Corrupt slot 1 must be preserved.");
            Assert.That(File.ReadAllText(slot0 + ".corrupt"), Is.EqualTo("corrupt content 0"));
            Assert.That(File.ReadAllText(slot1 + ".corrupt"), Is.EqualTo("corrupt content 1"));

            var clean = _save.Load(12);
            Assert.That(clean.revision, Is.Zero);
            Assert.That(clean.delivered, Is.Zero);
        }

        [Test]
        public void NewerSchemaRefusesCommitAndIsPreservedOnReset()
        {
            _save.Commit(new BenchSnapshot { revision = 1, delivered = 1, wood = 5 }, 12);
            string newerPath = Path.Combine(_directory, "bench-0.json");
            const string newerJson = "{\"schema\":2,\"payload\":\"{}\"}";
            File.WriteAllText(newerPath, newerJson);

            // Refuses to commit over or alongside newer schema
            Assert.Throws<NotSupportedException>(() => _save.Commit(new BenchSnapshot
            {
                revision = 2, delivered = 2, wood = 4
            }, 12));
            Assert.Throws<NotSupportedException>(() => _save.Load(12));

            // Preserves newer schema during reset
            _save.PreserveAndReset();
            Assert.That(File.Exists(newerPath + ".corrupt"), Is.True);
            Assert.That(File.ReadAllText(newerPath + ".corrupt"), Is.EqualTo(newerJson));

            // Subsequent load succeeds
            var loaded = _save.Load(12);
            Assert.That(loaded.revision, Is.Zero);
        }

        [Test]
        public void Safeguard_PreparedBytesRetainAllM4FieldsOnDiskWorker()
        {
            var candidate = new BenchSnapshot {
                revision = 1, delivered = 6, continued = true,
                awningWood = 8, awningMetal = 4, awningContinued = true,
                pavilionWood = 8, pavilionMetal = 12, pavilionContinued = true,
                wood = 2, metal = 3, runId = "m4-prepared", firstClear = true,
                unlockedAccents = AccentRegistry.UnlockAccent(AccentRegistry.MilestoneId, "Default"),
                selectedAccent = AccentRegistry.MilestoneId, completionPhase = true
            };
            string expected = JsonUtility.ToJson(candidate);
            var prepared = _save.Prepare(candidate, 12);
            candidate.pavilionMetal = 0;
            candidate.metal = 0;
            int caller = System.Threading.Thread.CurrentThread.ManagedThreadId;
            int writer = caller;
            _save.OnBeforeStagingWrite = (_, __) => writer = System.Threading.Thread.CurrentThread.ManagedThreadId;
            System.Threading.Tasks.Task.Run(() => _save.Write(prepared)).GetAwaiter().GetResult();
            Assert.That(writer, Is.Not.EqualTo(caller));
            Assert.That(JsonUtility.ToJson(_save.Load(12)), Is.EqualTo(expected));
        }

        [Test]
        public void Safeguard_DuplicatePreparedRevisionCannotPublishTwice()
        {
            var first = _save.Prepare(new BenchSnapshot { revision = 1, delivered = 1 }, 12);
            var duplicate = _save.Prepare(new BenchSnapshot { revision = 1, delivered = 2 }, 12);
            _save.Write(first);
            Assert.Throws<IOException>(() => _save.Write(duplicate));
            Assert.That(_save.Load(12).delivered, Is.EqualTo(1));
        }

        [Test]
        public void Safeguard_ResetPreservesStagingAndExistingArchives()
        {
            Directory.CreateDirectory(_directory);
            string slot = Path.Combine(_directory, "bench-0.json");
            File.WriteAllText(slot, "old slot");
            File.WriteAllText(slot + ".tmp", "partial stage");
            File.WriteAllText(slot + ".corrupt", "earlier archive");
            _save.PreserveAndReset();
            Assert.That(File.ReadAllText(slot + ".corrupt"), Is.EqualTo("earlier archive"));
            Assert.That(File.ReadAllText(slot + ".corrupt.1"), Is.EqualTo("old slot"));
            Assert.That(File.ReadAllText(slot + ".tmp.corrupt"), Is.EqualTo("partial stage"));
            Assert.That(_save.Load(12).revision, Is.Zero);
        }

        [Serializable]
        private sealed class TestEnvelope
        {
            public int schema;
            public string payload;
            public string checksum;
        }

        [Test]
        public void OldBenchSaveLoadsCleanlyWithoutAwningProgress()
        {
            // Simulate legacy M2b save written before Awning fields existed
            Directory.CreateDirectory(_directory);
            string legacyPayload = "{\"revision\":1,\"delivered\":6,\"wood\":2,\"metal\":1,\"continued\":true}";
            string checksum;
            using (var sha = SHA256.Create())
                checksum = Convert.ToBase64String(sha.ComputeHash(Encoding.UTF8.GetBytes(legacyPayload)));
            var env = new TestEnvelope { schema = 1, payload = legacyPayload, checksum = checksum };
            File.WriteAllText(Path.Combine(_directory, "bench-1.json"), JsonUtility.ToJson(env));

            var loaded = _save.Load(12);
            Assert.That(loaded.revision, Is.EqualTo(1));
            Assert.That(loaded.delivered, Is.EqualTo(6));
            Assert.That(loaded.wood, Is.EqualTo(2));
            Assert.That(loaded.metal, Is.EqualTo(1));
            Assert.That(loaded.continued, Is.True);
            Assert.That(loaded.awningWood, Is.Zero);
            Assert.That(loaded.awningMetal, Is.Zero);
            Assert.That(loaded.awningContinued, Is.False);
            Assert.That(loaded.IsBenchComplete, Is.True);
            Assert.That(loaded.IsAwningComplete, Is.False);
        }

        [Test]
        public void AwningProgressSavesAndLoadsSuccessfully()
        {
            _save.Commit(new BenchSnapshot
            {
                revision = 1,
                delivered = 6,
                continued = true,
                awningWood = 4,
                awningMetal = 2,
                wood = 2,
                metal = 1
            }, 12);

            var loaded = _save.Load(12);
            Assert.That(loaded.revision, Is.EqualTo(1));
            Assert.That(loaded.delivered, Is.EqualTo(6));
            Assert.That(loaded.continued, Is.True);
            Assert.That(loaded.awningWood, Is.EqualTo(4));
            Assert.That(loaded.awningMetal, Is.EqualTo(2));
            Assert.That(loaded.wood, Is.EqualTo(2));
            Assert.That(loaded.metal, Is.EqualTo(1));
            Assert.That(loaded.IsAwningComplete, Is.False);

            _save.Commit(new BenchSnapshot
            {
                revision = 2,
                delivered = 6,
                continued = true,
                awningWood = 8,
                awningMetal = 4,
                awningContinued = true,
                wood = 2,
                metal = 0
            }, 12);

            var completed = _save.Load(12);
            Assert.That(completed.revision, Is.EqualTo(2));
            Assert.That(completed.IsAwningComplete, Is.True);
            Assert.That(completed.awningContinued, Is.True);
            Assert.That(completed.wood, Is.EqualTo(2));
            Assert.That(completed.metal, Is.Zero);
        }

        [Test]
        public void AwningProgressRequiresBenchCompletionAndContinuation()
        {
            // Cannot have awning progress if bench is not completed and continued
            Assert.Throws<IOException>(() => _save.Commit(new BenchSnapshot
            {
                revision = 1,
                delivered = 3,
                continued = false,
                awningWood = 1
            }, 12));

            Assert.Throws<IOException>(() => _save.Commit(new BenchSnapshot
            {
                revision = 1,
                delivered = 6,
                continued = false,
                awningWood = 1
            }, 12));
        }

        [Test]
        public void AwningRecipeBoundsEnforced()
        {
            // Wood cannot exceed 8
            Assert.Throws<IOException>(() => _save.Commit(new BenchSnapshot
            {
                revision = 1,
                delivered = 6,
                continued = true,
                awningWood = 9,
                awningMetal = 0
            }, 12));

            // Metal cannot exceed 4
            Assert.Throws<IOException>(() => _save.Commit(new BenchSnapshot
            {
                revision = 1,
                delivered = 6,
                continued = true,
                awningWood = 8,
                awningMetal = 5
            }, 12));

            // Cannot set awningContinued before recipe 8+4 is satisfied
            Assert.Throws<IOException>(() => _save.Commit(new BenchSnapshot
            {
                revision = 1,
                delivered = 6,
                continued = true,
                awningWood = 7,
                awningMetal = 4,
                awningContinued = true
            }, 12));
        }

        [Test]
        public void AwningSaveLoadsCleanlyWithoutPavilionProgress()
        {
            // Simulate an existing M3a save (bench complete & continued, awning complete & continued)
            Directory.CreateDirectory(_directory);
            string awningPayload = "{\"revision\":2,\"delivered\":6,\"wood\":2,\"metal\":0,\"continued\":true,\"awningWood\":8,\"awningMetal\":4,\"awningContinued\":true}";
            string checksum;
            using (var sha = SHA256.Create())
                checksum = Convert.ToBase64String(sha.ComputeHash(Encoding.UTF8.GetBytes(awningPayload)));
            var env = new TestEnvelope { schema = 1, payload = awningPayload, checksum = checksum };
            File.WriteAllText(Path.Combine(_directory, "bench-0.json"), JsonUtility.ToJson(env));

            var loaded = _save.Load(12);
            Assert.That(loaded.revision, Is.EqualTo(2));
            Assert.That(loaded.delivered, Is.EqualTo(6));
            Assert.That(loaded.continued, Is.True);
            Assert.That(loaded.awningWood, Is.EqualTo(8));
            Assert.That(loaded.awningMetal, Is.EqualTo(4));
            Assert.That(loaded.awningContinued, Is.True);
            Assert.That(loaded.IsBenchComplete, Is.True);
            Assert.That(loaded.IsAwningComplete, Is.True);
            Assert.That(loaded.pavilionWood, Is.Zero);
            Assert.That(loaded.pavilionMetal, Is.Zero);
            Assert.That(loaded.pavilionContinued, Is.False);
            Assert.That(loaded.IsPavilionComplete, Is.False);
        }

        [Test]
        public void PavilionProgressSavesAndLoadsAcrossTwoTrips()
        {
            // Trip 1: 8 wood + 4 metal delivered
            _save.Commit(new BenchSnapshot
            {
                revision = 1,
                delivered = 6,
                continued = true,
                awningWood = 8,
                awningMetal = 4,
                awningContinued = true,
                pavilionWood = 8,
                pavilionMetal = 4,
                wood = 0,
                metal = 0
            }, 12);

            var trip1 = _save.Load(12);
            Assert.That(trip1.revision, Is.EqualTo(1));
            Assert.That(trip1.pavilionWood, Is.EqualTo(8));
            Assert.That(trip1.pavilionMetal, Is.EqualTo(4));
            Assert.That(trip1.IsPavilionComplete, Is.False);
            Assert.That(trip1.pavilionContinued, Is.False);

            // Trip 2: additional 8 metal delivered (now 8 wood + 12 metal)
            _save.Commit(new BenchSnapshot
            {
                revision = 2,
                delivered = 6,
                continued = true,
                awningWood = 8,
                awningMetal = 4,
                awningContinued = true,
                pavilionWood = 8,
                pavilionMetal = 12,
                pavilionContinued = true,
                wood = 2,
                metal = 2
            }, 12);

            var trip2 = _save.Load(12);
            Assert.That(trip2.revision, Is.EqualTo(2));
            Assert.That(trip2.pavilionWood, Is.EqualTo(8));
            Assert.That(trip2.pavilionMetal, Is.EqualTo(12));
            Assert.That(trip2.IsPavilionComplete, Is.True);
            Assert.That(trip2.pavilionContinued, Is.True);
            Assert.That(trip2.wood, Is.EqualTo(2));
            Assert.That(trip2.metal, Is.EqualTo(2));
        }

        [Test]
        public void PavilionProgressRequiresAwningCompletionAndContinuation()
        {
            // Cannot have pavilion progress if awning is incomplete
            Assert.Throws<IOException>(() => _save.Commit(new BenchSnapshot
            {
                revision = 1,
                delivered = 6,
                continued = true,
                awningWood = 7,
                awningMetal = 4,
                awningContinued = false,
                pavilionWood = 1
            }, 12));

            // Cannot have pavilion progress if awning is complete but not continued
            Assert.Throws<IOException>(() => _save.Commit(new BenchSnapshot
            {
                revision = 1,
                delivered = 6,
                continued = true,
                awningWood = 8,
                awningMetal = 4,
                awningContinued = false,
                pavilionWood = 1
            }, 12));
        }

        [Test]
        public void PavilionRecipeBoundsEnforced()
        {
            // Wood cannot exceed 8
            Assert.Throws<IOException>(() => _save.Commit(new BenchSnapshot
            {
                revision = 1,
                delivered = 6,
                continued = true,
                awningWood = 8,
                awningMetal = 4,
                awningContinued = true,
                pavilionWood = 9,
                pavilionMetal = 0
            }, 12));

            // Metal cannot exceed 12
            Assert.Throws<IOException>(() => _save.Commit(new BenchSnapshot
            {
                revision = 1,
                delivered = 6,
                continued = true,
                awningWood = 8,
                awningMetal = 4,
                awningContinued = true,
                pavilionWood = 8,
                pavilionMetal = 13
            }, 12));

            // Cannot set pavilionContinued before recipe 8+12 is satisfied
            Assert.Throws<IOException>(() => _save.Commit(new BenchSnapshot
            {
                revision = 1,
                delivered = 6,
                continued = true,
                awningWood = 8,
                awningMetal = 4,
                awningContinued = true,
                pavilionWood = 8,
                pavilionMetal = 11,
                pavilionContinued = true
            }, 12));
        }

        [Test]
        public void M3bSnapshot_PersistsRunIdAndFirstClearAndAccents()
        {
            var snap = new BenchSnapshot
            {
                revision = 1,
                runId = "run-m3b-test-42",
                delivered = 6,
                continued = true,
                awningWood = 8,
                awningMetal = 4,
                awningContinued = true,
                pavilionWood = 8,
                pavilionMetal = 12,
                pavilionContinued = true,
                firstClear = true,
                unlockedAccents = "Default,Milestone",
                selectedAccent = "Milestone",
                completionPhase = true,
                wood = 0,
                metal = 0
            };

            _save.Commit(snap, 12);
            var loaded = _save.Load(12);

            Assert.That(loaded.revision, Is.EqualTo(1));
            Assert.That(loaded.runId, Is.EqualTo("run-m3b-test-42"));
            Assert.That(loaded.firstClear, Is.True);
            Assert.That(loaded.unlockedAccents, Is.EqualTo("Default,Milestone"));
            Assert.That(loaded.selectedAccent, Is.EqualTo("Milestone"));
            Assert.That(loaded.completionPhase, Is.True);
            Assert.That(loaded.IsPavilionComplete, Is.True);
        }

        [Test]
        public void M3bSnapshot_InvalidAccentFallsBackToDefaultSafely()
        {
            var snap = new BenchSnapshot
            {
                revision = 1,
                runId = "run-accent-fallback",
                delivered = 6,
                continued = true,
                awningWood = 8,
                awningMetal = 4,
                awningContinued = true,
                pavilionWood = 8,
                pavilionMetal = 12,
                pavilionContinued = true,
                firstClear = true,
                unlockedAccents = "Default,Milestone",
                selectedAccent = "UnownedHackerAccent",
                wood = 0,
                metal = 0
            };

            _save.Commit(snap, 12);
            var loaded = _save.Load(12);

            Assert.That(loaded.selectedAccent, Is.EqualTo(AccentRegistry.DefaultId), "Invalid accent must fall back to Default.");
        }

        [Test]
        public void M3bSnapshot_CreateReplaySnapshot_GeneratesFreshRunIdAndResetsProgressPreservingUnlocks()
        {
            var original = new BenchSnapshot
            {
                revision = 3,
                runId = "old-completed-run-id",
                delivered = 6,
                continued = true,
                awningWood = 8,
                awningMetal = 4,
                awningContinued = true,
                pavilionWood = 8,
                pavilionMetal = 12,
                pavilionContinued = true,
                firstClear = true,
                unlockedAccents = "Default,Milestone",
                selectedAccent = "Milestone",
                completionPhase = true,
                wood = 2,
                metal = 1
            };

            var replay = BenchSave.CreateReplaySnapshot(original);

            Assert.That(replay.revision, Is.EqualTo(4));
            Assert.That(replay.runId, Is.Not.EqualTo(original.runId));
            Assert.That(string.IsNullOrEmpty(replay.runId), Is.False);
            Assert.That(replay.delivered, Is.Zero);
            Assert.That(replay.continued, Is.False);
            Assert.That(replay.awningWood, Is.Zero);
            Assert.That(replay.awningMetal, Is.Zero);
            Assert.That(replay.awningContinued, Is.False);
            Assert.That(replay.pavilionWood, Is.Zero);
            Assert.That(replay.pavilionMetal, Is.Zero);
            Assert.That(replay.pavilionContinued, Is.False);
            Assert.That(replay.completionPhase, Is.False);
            Assert.That(replay.wood, Is.Zero);
            Assert.That(replay.metal, Is.Zero);

            // Unlocks and selected accent preserved
            Assert.That(replay.firstClear, Is.True);
            Assert.That(replay.unlockedAccents, Is.EqualTo("Default,Milestone"));
            Assert.That(replay.selectedAccent, Is.EqualTo("Milestone"));
        }

        [Test]
        public void M3bSettings_PersistsIndependentlyFromYardRun()
        {
            var settingsSave = new SettingsSave(_directory);
            var settings = new GameSettings
            {
                sfxEnabled = false,
                musicEnabled = false,
                hapticsEnabled = false,
                reducedEffects = true,
                sfxVolume = 0.5f,
                musicVolume = 0.25f
            };
            settingsSave.Save(settings);

            // Commit a yard snapshot, then replay
            var current = new BenchSnapshot { revision = 1, delivered = 6, continued = true };
            _save.Commit(current, 12);
            var replay = BenchSave.CreateReplaySnapshot(current);
            _save.Commit(replay, 12);

            // Verify settings survive untouched
            var reloadedSettings = settingsSave.Load();
            Assert.That(reloadedSettings.sfxEnabled, Is.False);
            Assert.That(reloadedSettings.musicEnabled, Is.False);
            Assert.That(reloadedSettings.hapticsEnabled, Is.False);
            Assert.That(reloadedSettings.reducedEffects, Is.True);
            Assert.That(reloadedSettings.sfxVolume, Is.EqualTo(0.5f));
            Assert.That(reloadedSettings.musicVolume, Is.EqualTo(0.25f));
        }

        [Test]
        public void M3bBackupRestore_LoadsOlderValidSlot()
        {
            _save.Commit(new BenchSnapshot { revision = 1, delivered = 2, wood = 4 }, 12);
            _save.Commit(new BenchSnapshot { revision = 2, delivered = 4, wood = 2 }, 12);

            var latest = _save.Load(12);
            Assert.That(latest.revision, Is.EqualTo(2));
            Assert.That(latest.delivered, Is.EqualTo(4));

            var backup = _save.LoadBackup(12);
            Assert.That(backup, Is.Not.Null);
            Assert.That(backup.revision, Is.EqualTo(1));
            Assert.That(backup.delivered, Is.EqualTo(2));
        }

        [Test]
        public void M3bLegacySaveWithoutM3bFields_LoadsSafeDefaults()
        {
            // Simulate legacy M3a save payload that has no runId, firstClear, unlockedAccents, etc.
            Directory.CreateDirectory(_directory);
            string legacyPayload = "{\"revision\":1,\"delivered\":6,\"wood\":0,\"metal\":0,\"continued\":true}";
            string checksum;
            using (var sha = SHA256.Create())
                checksum = Convert.ToBase64String(sha.ComputeHash(Encoding.UTF8.GetBytes(legacyPayload)));
            var env = new TestEnvelope { schema = 1, payload = legacyPayload, checksum = checksum };
            File.WriteAllText(Path.Combine(_directory, "bench-1.json"), JsonUtility.ToJson(env));

            var loaded = _save.Load(12);
            Assert.That(loaded.revision, Is.EqualTo(1));
            Assert.That(loaded.runId, Is.EqualTo("run-001"));
            Assert.That(loaded.unlockedAccents, Is.EqualTo("Default"));
            Assert.That(loaded.selectedAccent, Is.EqualTo("Default"));
            Assert.That(loaded.firstClear, Is.False);
            Assert.That(loaded.completionPhase, Is.False);
        }
    }
}