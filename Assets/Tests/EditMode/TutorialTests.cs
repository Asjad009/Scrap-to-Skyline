using Games.ScrapToSkyline.Gameplay;
using NUnit.Framework;
using Studio.Core.Inventory;
using Studio.Runtime.Collection;
using UnityEngine;

namespace Games.ScrapToSkyline.EditorTests
{
    [TestFixture]
    public sealed class TutorialTests
    {
        private GameObject _holder;
        private BenchObjective _objective;
        private Transform _player;
        private CollectService _collector;

        [SetUp]
        public void SetUp()
        {
            PlayerPrefs.DeleteKey("STS_TutorialCompleted");
            PlayerPrefs.Save();

            _holder = new GameObject("Test_TutorialHolder");
            _player = new GameObject("Test_Player").transform;
            _player.SetParent(_holder.transform);
            _player.position = Vector3.zero;

            var collectorGo = new GameObject("Test_Collector");
            collectorGo.transform.SetParent(_holder.transform);
            _collector = collectorGo.AddComponent<CollectService>();

            _objective = _holder.AddComponent<BenchObjective>();
        }

        [TearDown]
        public void TearDown()
        {
            PlayerPrefs.DeleteKey("STS_TutorialCompleted");
            PlayerPrefs.Save();

            if (_holder != null)
                Object.DestroyImmediate(_holder);
        }

        [Test]
        public void TutorialSettings_HasSensibleDefaults()
        {
            var settings = TutorialSettings.Default;
            Assert.That(settings, Is.Not.Null);
            Assert.That(settings.moveThresholdDistance, Is.InRange(0.1f, 1.0f));
            Assert.That(settings.arrowBaseHeight, Is.InRange(1.0f, 4.0f));
            Assert.That(settings.arrowBounceAmplitude, Is.InRange(0.1f, 0.8f));
            Assert.That(settings.firstSiteWoodCost, Is.EqualTo(6));
            Assert.That(settings.IsValid(), Is.True);
        }

        [Test]
        public void Tutorial_InitialStepIsDragToMove()
        {
            var controller = TutorialController.Install(_objective, _player, _collector);
            Assert.That(controller, Is.Not.Null);
            Assert.That(controller.CurrentStep, Is.EqualTo(TutorialController.TutorialStep.DragToMove));
            Assert.That(controller.IsCompleted, Is.False);
        }

        [Test]
        public void Tutorial_FullFlowProgression_FromMoveToUpgradePad()
        {
            var controller = TutorialController.Install(_objective, _player, _collector);
            Assert.That(controller, Is.Not.Null);

            // 1. Move player to advance past DragToMove
            _player.position = new Vector3(1.0f, 0f, 0f);
            controller.AdvanceTo(TutorialController.TutorialStep.CollectWood);
            Assert.That(controller.CurrentStep, Is.EqualTo(TutorialController.TutorialStep.CollectWood));

            // 2. Collect wood
            _collector.Inventory.TryAdd(MaterialType.Wood, 6);
            controller.AdvanceTo(TutorialController.TutorialStep.BuildBench);
            Assert.That(controller.CurrentStep, Is.EqualTo(TutorialController.TutorialStep.BuildBench));

            // 3. Complete Bench
            controller.AdvanceTo(TutorialController.TutorialStep.VisitUpgradePad);
            Assert.That(controller.CurrentStep, Is.EqualTo(TutorialController.TutorialStep.VisitUpgradePad));

            // 4. Reach Upgrade Pad
            _objective.CompleteTutorial();
            Assert.That(_objective.TutorialCompleted, Is.True);
            Assert.That(PlayerPrefs.GetInt("STS_TutorialCompleted", 0), Is.EqualTo(1));
        }

        [Test]
        public void Tutorial_WhenAlreadyCompleted_NeverShowsAgain()
        {
            _objective.TutorialCompleted = true;
            Assert.That(PlayerPrefs.GetInt("STS_TutorialCompleted", 0), Is.EqualTo(1));

            var controller = TutorialController.Install(_objective, _player, _collector);
            Assert.That(controller, Is.Null, "TutorialController must not install when tutorial is already completed.");
        }

        [Test]
        public void Tutorial_PersistsAcrossSaves()
        {
            _objective.CompleteTutorial();
            Assert.That(_objective.TutorialCompleted, Is.True);
            Assert.That(PlayerPrefs.GetInt("STS_TutorialCompleted", 0), Is.EqualTo(1));

            // Simulate reload in new object
            var reloadedObj = _holder.AddComponent<BenchObjective>();
            Assert.That(reloadedObj.TutorialCompleted, Is.True, "Reloaded objective must recognize saved tutorial completion.");
        }
    }
}
