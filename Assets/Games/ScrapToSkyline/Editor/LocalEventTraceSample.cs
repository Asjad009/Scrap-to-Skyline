using System.Collections.Generic;
using System.IO;
using Games.ScrapToSkyline.Diagnostics;
using UnityEditor;

namespace Games.ScrapToSkyline.Editor
{
    public static class LocalEventTraceSample
    {
        public static void GenerateM4aFixtureTrace()
        {
            string directory = Path.Combine(Path.GetTempPath(), "STS-M4a-Sample");
            if (Directory.Exists(directory))
                Directory.Delete(directory, true);

            var writer = new LocalEventWriter(directory, 4096, 2);
            var events = new[]
            {
                new SampleEvent("session_start", null, null, new Dictionary<string, object>
                {
                    { "buildType", "fixture" },
                    { "configVersion", "m4a-fixture" }
                }),
                new SampleEvent("material_collected", "fixture-run-001", "job_awning", new Dictionary<string, object>
                {
                    { "materialId", "wood" },
                    { "acceptedQuantity", 4 }
                }),
                new SampleEvent("deposit_committed", "fixture-run-001", "job_awning", new Dictionary<string, object>
                {
                    { "materialId", "wood" },
                    { "acceptedQuantity", 4 }
                }),
                new SampleEvent("job_complete", "fixture-run-001", "job_awning", new Dictionary<string, object>
                {
                    { "firstClear", true }
                }),
                new SampleEvent("save_failed", "fixture-run-001", "job_awning", new Dictionary<string, object>
                {
                    { "failureCategory", "fixture-write-failure" }
                }),
                new SampleEvent("replay_started", "fixture-run-002", "fixture-yard", new Dictionary<string, object>
                {
                    { "source", "fixture" }
                })
            };

            for (int index = 0; index < events.Length; index++)
            {
                SampleEvent sample = events[index];
                if (!writer.TryWrite(
                        sample.Type,
                        string.Format("2026-11-09T12:00:{0:00}Z", index + 1),
                        sample.RunId,
                        sample.JobId,
                        sample.Properties,
                        string.Format("fixture-event-{0:000}", index + 1)))
                {
                    throw new IOException("Could not write fixture event " + sample.Type);
                }
            }

            string target = Path.Combine(Directory.GetCurrentDirectory(), "Docs", "Fixtures", "m4a-local-events-sample.jsonl");
            Directory.CreateDirectory(Path.GetDirectoryName(target));
            File.Copy(Path.Combine(directory, "events-000001.jsonl"), target, true);
            Directory.Delete(directory, true);
            AssetDatabase.Refresh();
            UnityEngine.Debug.Log("Generated fixture trace: " + target);
        }

        private sealed class SampleEvent
        {
            public SampleEvent(string type, string runId, string jobId, Dictionary<string, object> properties)
            {
                Type = type;
                RunId = runId;
                JobId = jobId;
                Properties = properties;
            }

            public string Type { get; }
            public string RunId { get; }
            public string JobId { get; }
            public Dictionary<string, object> Properties { get; }
        }
    }
}
