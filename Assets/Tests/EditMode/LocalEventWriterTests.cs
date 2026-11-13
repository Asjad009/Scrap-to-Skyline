using System;
using System.Collections.Generic;
using System.IO;
using NUnit.Framework;
using Games.ScrapToSkyline.Diagnostics;

namespace Games.ScrapToSkyline.EditorTests
{
    public sealed class LocalEventWriterTests
    {
        private string _directory;

        [SetUp]
        public void SetUp()
        {
            _directory = Path.Combine(Path.GetTempPath(), "STS-Events-" + Guid.NewGuid().ToString("N"));
        }

        [TearDown]
        public void TearDown()
        {
            if (Directory.Exists(_directory))
                Directory.Delete(_directory, true);
        }

        [Test]
        public void WritesFixtureCompatibleJsonlAndPreservesIds()
        {
            var writer = new LocalEventWriter(_directory);
            bool written = writer.TryWrite(
                "job_complete",
                "2026-11-09T12:00:04Z",
                "fixture-run-001",
                "job_awning",
                new Dictionary<string, object> { { "firstClear", true } },
                "fixture-event-004");

            Assert.That(written, Is.True);
            string line = File.ReadAllText(Path.Combine(_directory, "events-000001.jsonl")).Trim();
            Assert.That(line, Does.Contain("\"schemaVersion\":1"));
            Assert.That(line, Does.Contain("\"eventId\":\"fixture-event-004\""));
            Assert.That(line, Does.Contain("\"eventType\":\"job_complete\""));
            Assert.That(line, Does.Contain("\"timestampUtc\":\"2026-11-09T12:00:04Z\""));
            Assert.That(line, Does.Contain("\"runId\":\"fixture-run-001\""));
            Assert.That(line, Does.Contain("\"jobId\":\"job_awning\""));
            Assert.That(line, Does.Contain("\"properties\":{\"firstClear\":true}"));
        }

        [Test]
        public void RestartKeepsRotationBounded()
        {
            var firstWriter = new LocalEventWriter(_directory, 256, 2);
            for (int index = 0; index < 12; index++)
            {
                Assert.That(firstWriter.TryWrite(
                    "material_collected",
                    "2026-11-09T12:00:00Z",
                    "fixture-run-" + index,
                    "job_awning",
                    new Dictionary<string, object> { { "materialId", "wood" }, { "acceptedQuantity", 1 } }), Is.True);
            }

            var restartedWriter = new LocalEventWriter(_directory, 256, 2);
            Assert.That(restartedWriter.TryWrite(
                "deposit_committed",
                "2026-11-09T12:01:00Z",
                "fixture-run-restarted",
                "job_awning"), Is.True);

            string[] files = Directory.GetFiles(_directory, "events-*.jsonl");
            long totalBytes = 0;
            foreach (string file in files)
            {
                Assert.That(new FileInfo(file).Length, Is.LessThanOrEqualTo(256));
                totalBytes += new FileInfo(file).Length;
            }
            Assert.That(files.Length, Is.LessThanOrEqualTo(2));
            Assert.That(totalBytes, Is.LessThanOrEqualTo(512));
        }

        [Test]
        public void WriteFailureReturnsFalseWithoutThrowing()
        {
            string blockedPath = Path.Combine(Path.GetTempPath(), "STS-Events-File-" + Guid.NewGuid().ToString("N"));
            File.WriteAllText(blockedPath, "not a directory");
            try
            {
                var writer = new LocalEventWriter(blockedPath);
                Assert.That(writer.TryWrite("save_failed", "2026-11-09T12:00:05Z"), Is.False);
            }
            finally
            {
                File.Delete(blockedPath);
            }
        }

        [Test]
        public void InvalidOrOversizedRecordReturnsFalse()
        {
            var writer = new LocalEventWriter(_directory, 128, 1);
            Assert.That(writer.TryWrite("job_start", "2026-11-09T12:00:00"), Is.False);
            Assert.That(writer.TryWrite("job_start", "2026-11-09T12:00:00Z", properties: new Dictionary<string, object>
            {
                { "payload", new string('x', 512) }
            }), Is.False);
        }
    }
}
