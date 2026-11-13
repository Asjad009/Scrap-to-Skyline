using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Games.ScrapToSkyline.Gameplay;
using Studio.Runtime.Camera;
using Studio.Runtime.Collection;
using Studio.Runtime.Movement;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Games.ScrapToSkyline.Editor
{
    public enum YardValidationSeverity
    {
        Info,
        Warning,
        Error
    }

    public sealed class YardValidationFinding
    {
        public YardValidationFinding(
            YardValidationSeverity severity,
            string subject,
            string problem,
            string fix,
            bool runtimeCheck = false)
        {
            Severity = severity;
            Subject = subject;
            Problem = problem;
            Fix = fix;
            RuntimeCheck = runtimeCheck;
        }

        public YardValidationSeverity Severity { get; }
        public string Subject { get; }
        public string Problem { get; }
        public string Fix { get; }
        public bool RuntimeCheck { get; }

        public override string ToString()
        {
            string label = RuntimeCheck ? "RUNTIME CHECK" : Severity.ToString().ToUpperInvariant();
            return $"[{label}] {Subject}: {Problem} Fix: {Fix}";
        }
    }

    public sealed class YardValidationReport
    {
        public List<YardValidationFinding> Findings { get; } = new List<YardValidationFinding>();

        public bool HasErrors => Findings.Any(value => value.Severity == YardValidationSeverity.Error && !value.RuntimeCheck);

        public string ToText()
        {
            var builder = new StringBuilder();
            builder.AppendLine($"Yard validation: {(HasErrors ? "FAILED" : "PASSED")}");
            if (Findings.Count == 0)
            {
                builder.AppendLine("No findings.");
                return builder.ToString();
            }

            foreach (YardValidationFinding finding in Findings)
                builder.AppendLine(finding.ToString());
            return builder.ToString();
        }
    }

    public sealed class YardValidationInput
    {
        public List<YardReferenceCheck> References { get; } = new List<YardReferenceCheck>();
        public List<string> ConfiguredIds { get; } = new List<string>();
        public List<YardPadSource> PadSources { get; } = new List<YardPadSource>();
    }

    public sealed class YardReferenceCheck
    {
        public YardReferenceCheck(string subject, bool present, string detail)
        {
            Subject = subject;
            Present = present;
            Detail = detail;
        }

        public string Subject { get; }
        public bool Present { get; }
        public string Detail { get; }
    }

    public sealed class YardPadSource
    {
        public YardPadSource(string id, string source, int candidateCount, bool runtimeGenerated)
        {
            Id = id;
            Source = source;
            CandidateCount = candidateCount;
            RuntimeGenerated = runtimeGenerated;
        }

        public string Id { get; }
        public string Source { get; }
        public int CandidateCount { get; }
        public bool RuntimeGenerated { get; }
    }

    public static class YardSceneValidator
    {
        public const string YardPath = ProjectSetup.YardPath;

        [MenuItem("Scrap to Skyline/Validate/Yard_001")]
        public static void ValidateYard001()
        {
            Scene scene = EditorSceneManager.OpenScene(YardPath, OpenSceneMode.Single);
            YardValidationReport report = ValidateScene(scene);
            Debug.Log(report.ToText());
            if (report.HasErrors)
                Debug.LogError("Scrap to Skyline Yard_001 validation failed.");
        }

        public static YardValidationReport ValidateScene(Scene scene)
        {
            var input = new YardValidationInput();
            GameObject player = Find(scene, "WorkerCart");
            GameObject m2a = Find(scene, "M2aBlockout");
            GameObject returnPadObject = Find(scene, "ReturnPad");
            GameObject movementUi = Find(scene, "MovementUI");
            GameObject safeArea = movementUi == null ? null : FindChild(movementUi.transform, "SafeArea");
            Camera mainCamera = FindMainCamera(scene);
            BenchObjective objective = FindComponent<BenchObjective>(scene);
            CollectService collector = m2a == null ? null : m2a.GetComponent<CollectService>();
            ReturnPad returnPad = returnPadObject == null ? null : returnPadObject.GetComponent<ReturnPad>();
            PickupScanner scanner = player == null ? null : player.GetComponent<PickupScanner>();
            InventoryStackPresenter presenter = player == null ? null : player.GetComponent<InventoryStackPresenter>();
            FollowCameraRig cameraRig = mainCamera == null ? null : mainCamera.GetComponent<FollowCameraRig>();

            AddReference(input, "WorkerCart", player, "Create or restore the M1b WorkerCart in Yard_001.");
            AddReference(input, "M2aBlockout/CollectService", collector,
                "Run the existing M2a setup and keep exactly one CollectService.");
            AddReference(input, "ReturnPad/ReturnPad", returnPad,
                "Run the existing M2a setup and keep exactly one ReturnPad component.");
            AddReference(input, "BenchObjective", objective,
                "Keep the M3a BenchObjective on the ReturnPad host.");
            AddReference(input, "MovementUI/SafeArea", safeArea,
                "Restore the M1b SafeArea UI under MovementUI.");
            AddReference(input, "MainCamera/FollowCameraRig", cameraRig,
                "Restore the camera follow component and its target.");

            if (collector != null)
            {
                AddSerializedReference(input, collector, "_feedback", "M2aBlockout/CollectService._feedback",
                    "Assign FullCartFeedback to the collector.");
            }
            if (returnPad != null)
            {
                AddSerializedReference(input, returnPad, "_collector", "ReturnPad._collector",
                    "Assign M2aBlockout/CollectService to ReturnPad.");
                AddSerializedReference(input, returnPad, "_player", "ReturnPad._player",
                    "Assign WorkerCart to ReturnPad.");
            }
            if (objective != null)
            {
                AddSerializedReference(input, objective, "_collector", "BenchObjective._collector",
                    "Assign M2aBlockout/CollectService to BenchObjective.");
                AddSerializedReference(input, objective, "_player", "BenchObjective._player",
                    "Assign WorkerCart to BenchObjective.");
                AddSerializedReference(input, objective, "_safeArea", "BenchObjective._safeArea",
                    "Assign MovementUI/SafeArea to BenchObjective.");
            }
            if (scanner != null)
            {
                AddSerializedReference(input, scanner, "_collector", "WorkerCart/PickupScanner._collector",
                    "Assign M2aBlockout/CollectService to PickupScanner.");
            }
            if (presenter != null)
            {
                AddSerializedReference(input, presenter, "_collector", "WorkerCart/InventoryStackPresenter._collector",
                    "Assign M2aBlockout/CollectService to InventoryStackPresenter.");
                AddSerializedReference(input, presenter, "_stackRoot", "WorkerCart/InventoryStackPresenter._stackRoot",
                    "Restore the HeldMaterialStack child and assign it to the presenter.");
            }
            if (cameraRig != null)
            {
                AddSerializedReference(input, cameraRig, "_target", "MainCamera/FollowCameraRig._target",
                    "Assign WorkerCart as the camera target.");
            }

            input.PadSources.Add(new YardPadSource("Bench", "BenchObjective.CreatePresentation", 1, true));
            input.PadSources.Add(new YardPadSource("Awning", "BenchObjective.CreatePresentation", 1, true));
            input.PadSources.Add(new YardPadSource("Pavilion", "BenchObjective.CreatePresentation", 1, true));

            YardValidationReport report = ValidateConfiguration(input);
            report.Findings.Add(new YardValidationFinding(
                YardValidationSeverity.Info,
                "BenchObjective.CreatePresentation",
                "Delivery pads and completion objects are generated at runtime; their absence from Yard_001 hierarchy is expected.",
                "Run the focused Play Mode yard checks to verify generated pad positions, activation and completion poses.",
                runtimeCheck: true));
            report.Findings.Add(new YardValidationFinding(
                YardValidationSeverity.Info,
                "M4a feedback",
                "Final assembly pose and interrupted-effect restoration are not editor-only invariants.",
                "Run the post-feedback Play Mode checks after M4a feedback implementation.",
                runtimeCheck: true));
            return report;
        }

        public static YardValidationReport ValidateConfiguration(YardValidationInput input)
        {
            var report = new YardValidationReport();
            foreach (YardReferenceCheck reference in input.References)
            {
                if (!reference.Present)
                {
                    report.Findings.Add(new YardValidationFinding(
                        YardValidationSeverity.Error,
                        reference.Subject,
                        "Required reference or object is missing.",
                        reference.Detail));
                }
            }

            var ids = new Dictionary<string, int>(StringComparer.Ordinal);
            foreach (string id in input.ConfiguredIds)
            {
                if (string.IsNullOrWhiteSpace(id))
                {
                    report.Findings.Add(new YardValidationFinding(
                        YardValidationSeverity.Error,
                        "Configured ID",
                        "An authored ID is empty.",
                        "Assign a non-empty stable ID at its existing configuration source."));
                    continue;
                }

                ids.TryGetValue(id, out int count);
                ids[id] = count + 1;
            }
            foreach (KeyValuePair<string, int> entry in ids)
            {
                if (entry.Value > 1)
                {
                    report.Findings.Add(new YardValidationFinding(
                        YardValidationSeverity.Error,
                        $"Configured ID '{entry.Key}'",
                        $"The ID is defined {entry.Value} times and is ambiguous.",
                        "Keep one authoritative definition and give every other configured object a unique ID."));
                }
            }

            var padIds = new HashSet<string>(StringComparer.Ordinal);
            foreach (YardPadSource pad in input.PadSources)
            {
                if (string.IsNullOrWhiteSpace(pad.Id))
                {
                    report.Findings.Add(new YardValidationFinding(
                        YardValidationSeverity.Error,
                        "Delivery pad source",
                        "A delivery pad has an empty ID.",
                        "Assign a stable pad ID in the existing source configuration."));
                    continue;
                }
                if (!padIds.Add(pad.Id))
                {
                    report.Findings.Add(new YardValidationFinding(
                        YardValidationSeverity.Error,
                        $"Delivery pad '{pad.Id}'",
                        "Multiple pad sources use the same ID.",
                        "Keep one source for this pad ID and remove or rename the duplicate."));
                }
                if (string.IsNullOrWhiteSpace(pad.Source))
                {
                    report.Findings.Add(new YardValidationFinding(
                        YardValidationSeverity.Error,
                        $"Delivery pad '{pad.Id}'",
                        "The pad source configuration is missing.",
                        "Point the pad ID at its existing authored or runtime source."));
                }
                if (pad.CandidateCount == 0)
                {
                    report.Findings.Add(new YardValidationFinding(
                        YardValidationSeverity.Error,
                        $"Delivery pad '{pad.Id}'",
                        "No candidate pad configuration resolves for this ID.",
                        "Add one authoritative pad source or fix the source path.",
                        runtimeCheck: false));
                }
                else if (pad.CandidateCount > 1)
                {
                    report.Findings.Add(new YardValidationFinding(
                        YardValidationSeverity.Error,
                        $"Delivery pad '{pad.Id}'",
                        $"The source resolves to {pad.CandidateCount} candidates and is ambiguous.",
                        "Reduce the source to one candidate before runtime delivery checks.",
                        runtimeCheck: false));
                }
            }

            if (input.ConfiguredIds.Count == 0)
            {
                report.Findings.Add(new YardValidationFinding(
                    YardValidationSeverity.Info,
                    "Authored stable IDs",
                    "No authored stable ID fields were found in the current Yard_001 configuration.",
                    "No duplicate-ID check is applicable until an existing ID-bearing configuration is introduced."));
            }
            return report;
        }

        private static void AddReference(YardValidationInput input, string subject, UnityEngine.Object value, string fix)
        {
            input.References.Add(new YardReferenceCheck(subject, value != null, fix));
        }

        private static void AddReference(YardValidationInput input, string subject, bool present, string fix)
        {
            input.References.Add(new YardReferenceCheck(subject, present, fix));
        }

        private static void AddSerializedReference(
            YardValidationInput input,
            Component component,
            string propertyName,
            string subject,
            string fix)
        {
            SerializedProperty property = new SerializedObject(component).FindProperty(propertyName);
            AddReference(input, subject, property != null && property.objectReferenceValue != null, fix);
        }

        private static GameObject Find(Scene scene, string name)
        {
            return scene.GetRootGameObjects()
                .SelectMany(root => root.GetComponentsInChildren<Transform>(true))
                .Where(value => value.name == name)
                .Select(value => value.gameObject)
                .FirstOrDefault();
        }

        private static GameObject FindChild(Transform parent, string name)
        {
            return parent == null ? null : parent.Find(name)?.gameObject;
        }

        private static T FindComponent<T>(Scene scene) where T : Component
        {
            return scene.GetRootGameObjects()
                .SelectMany(root => root.GetComponentsInChildren<T>(true))
                .FirstOrDefault();
        }

        private static Camera FindMainCamera(Scene scene)
        {
            return scene.GetRootGameObjects()
                .SelectMany(root => root.GetComponentsInChildren<Camera>(true))
                .FirstOrDefault(value => value.CompareTag("MainCamera"));
        }
    }
}
