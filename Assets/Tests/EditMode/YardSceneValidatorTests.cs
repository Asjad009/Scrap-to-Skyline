using System.Linq;
using Games.ScrapToSkyline.Editor;
using NUnit.Framework;
using UnityEditor.SceneManagement;

namespace Games.ScrapToSkyline.EditorTests
{
    public sealed class YardSceneValidatorTests
    {
        [Test]
        public void SavedYardPassesEditorConfigurationChecks()
        {
            YardValidationReport report = YardSceneValidator.ValidateScene(
                EditorSceneManager.OpenScene(ProjectSetup.YardPath));

            Assert.That(report.HasErrors, Is.False, report.ToText());
            Assert.That(report.Findings.Any(value => value.RuntimeCheck), Is.True);
        }

        [Test]
        public void MissingReferenceProducesActionableFinding()
        {
            var input = ValidInput();
            input.References.Clear();
            input.References.Add(new YardReferenceCheck(
                "BenchObjective._collector",
                false,
                "Assign M2aBlockout/CollectService to BenchObjective."));

            YardValidationReport report = YardSceneValidator.ValidateConfiguration(input);

            Assert.That(report.HasErrors, Is.True);
            Assert.That(report.ToText(), Does.Contain("BenchObjective._collector"));
            Assert.That(report.ToText(), Does.Contain("Assign M2aBlockout/CollectService"));
        }

        [Test]
        public void DuplicateIdProducesActionableFinding()
        {
            var input = ValidInput();
            input.ConfiguredIds.Add("job_awning");
            input.ConfiguredIds.Add("job_awning");

            YardValidationReport report = YardSceneValidator.ValidateConfiguration(input);

            Assert.That(report.HasErrors, Is.True);
            Assert.That(report.ToText(), Does.Contain("Configured ID 'job_awning'"));
            Assert.That(report.ToText(), Does.Contain("defined 2 times"));
        }

        [Test]
        public void AmbiguousPadProducesActionableFinding()
        {
            var input = ValidInput();
            input.PadSources.Clear();
            input.PadSources.Add(new YardPadSource("Pavilion", "BenchObjective.CreatePresentation", 2, true));

            YardValidationReport report = YardSceneValidator.ValidateConfiguration(input);

            Assert.That(report.HasErrors, Is.True);
            Assert.That(report.ToText(), Does.Contain("Delivery pad 'Pavilion'"));
            Assert.That(report.ToText(), Does.Contain("2 candidates"));
        }

        private static YardValidationInput ValidInput()
        {
            var input = new YardValidationInput();
            input.References.Add(new YardReferenceCheck("WorkerCart", true, "ok"));
            input.ConfiguredIds.Add("job_bench");
            input.PadSources.Add(new YardPadSource("Bench", "BenchObjective.CreatePresentation", 1, true));
            return input;
        }
    }
}
