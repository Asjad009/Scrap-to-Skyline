using Games.ScrapToSkyline.Gameplay;
using Games.ScrapToSkyline.Haptics;
using NUnit.Framework;
using Studio.Core.Inventory;
using Studio.Runtime.Collection;
using UnityEngine;

namespace Games.ScrapToSkyline.EditorTests
{
    [TestFixture]
    public sealed class GameFeelTests
    {
        private GameObject _holder;

        [SetUp]
        public void SetUp()
        {
            _holder = new GameObject("Test_GameFeelHolder");
        }

        [TearDown]
        public void TearDown()
        {
            if (_holder != null)
                Object.DestroyImmediate(_holder);
        }

        [Test]
        public void GameFeelSettings_HasSensibleDefaults()
        {
            var settings = GameFeelSettings.Default;
            Assert.That(settings, Is.Not.Null);
            Assert.That(settings.pickupArcDuration, Is.InRange(0.1f, 0.5f));
            Assert.That(settings.pickupArcHeight, Is.InRange(0.5f, 3.0f));
            Assert.That(settings.deliveryFlightDuration, Is.InRange(0.1f, 0.6f));
            Assert.That(settings.deliveryStaggerDelay, Is.InRange(0.01f, 0.2f));
            Assert.That(settings.completionBounceScale, Is.InRange(1.05f, 1.5f));
            Assert.That(settings.coinFlightDuration, Is.InRange(0.2f, 1.0f));
            Assert.That(settings.lightHapticDuration, Is.InRange(0.02f, 0.1f));
            Assert.That(settings.mediumHapticDuration, Is.InRange(0.08f, 0.3f));
            Assert.That(settings.IsValid(), Is.True);
        }

        [Test]
        public void Haptics_LightAndMediumHaptics_TriggerCorrectIntensities()
        {
            var haptics = _holder.AddComponent<HapticsController>();
            var driver = new TestHapticsDriver();
            haptics.Driver = driver;
            haptics.MinIntervalSeconds = 0f;
            haptics.ApplySettings(true);

            // Light haptic for pickup
            bool lightTriggered = haptics.TriggerLightHaptic();
            Assert.That(lightTriggered, Is.True);
            Assert.That(driver.VibrateCalls, Is.EqualTo(1));
            Assert.That(driver.LastDuration, Is.InRange(0.02f, 0.08f));
            Assert.That(driver.LastIntensity, Is.InRange(0.2f, 0.5f));

            // Medium haptic for completion
            bool mediumTriggered = haptics.TriggerMediumHaptic();
            Assert.That(mediumTriggered, Is.True);
            Assert.That(driver.VibrateCalls, Is.EqualTo(2));
            Assert.That(driver.LastDuration, Is.InRange(0.08f, 0.25f));
            Assert.That(driver.LastIntensity, Is.InRange(0.5f, 0.85f));
        }

        [Test]
        public void Haptics_WhenDisabled_SuppressesBothLightAndMediumHaptics()
        {
            var haptics = _holder.AddComponent<HapticsController>();
            var driver = new TestHapticsDriver();
            haptics.Driver = driver;
            haptics.MinIntervalSeconds = 0f;
            haptics.ApplySettings(false); // Disabled in settings

            bool lightTriggered = haptics.TriggerLightHaptic();
            Assert.That(lightTriggered, Is.False);
            Assert.That(driver.VibrateCalls, Is.EqualTo(0));
            Assert.That(haptics.SuppressedCount, Is.EqualTo(1));

            bool mediumTriggered = haptics.TriggerMediumHaptic();
            Assert.That(mediumTriggered, Is.False);
            Assert.That(driver.VibrateCalls, Is.EqualTo(0));
            Assert.That(haptics.SuppressedCount, Is.EqualTo(2));
        }

        [Test]
        public void InventoryStackPresenter_TriggerStackPop_ActivatesSquashStretch()
        {
            var presenter = _holder.AddComponent<InventoryStackPresenter>();
            var stackRoot = new GameObject("StackRoot").transform;
            stackRoot.SetParent(_holder.transform);
            presenter.Configure(null, stackRoot);

            Assert.That(presenter.IsStackPopActive, Is.False);
            presenter.TriggerStackPop(MaterialType.Wood);
            Assert.That(presenter.IsStackPopActive, Is.True);
            Assert.That(presenter.PickupCueMaterial, Is.EqualTo(MaterialType.Wood));
        }

        [Test]
        public void PickupFeedback_ReportAccepted_PoolsFlightsAndFiresLandedEvent()
        {
            var presenter = _holder.AddComponent<InventoryStackPresenter>();
            var stackRoot = new GameObject("StackRoot").transform;
            stackRoot.SetParent(_holder.transform);
            presenter.Configure(null, stackRoot);

            var pickupFeedback = _holder.AddComponent<PickupFeedback>();
            pickupFeedback.Configure(presenter);

            bool landedFired = false;
            pickupFeedback.OnPickupLanded += (mat) => landedFired = true;

            // Direct ReportAccepted with default vector lands immediately
            pickupFeedback.ReportAccepted(MaterialType.Wood);
            Assert.That(pickupFeedback.AcceptedCueCount, Is.EqualTo(1));
            Assert.That(landedFired, Is.True);
            Assert.That(presenter.IsStackPopActive, Is.True);

            // ReportAccepted with 3D world pos launches from pool
            pickupFeedback.ReportAccepted(MaterialType.Metal, new Vector3(5f, 0f, 5f));
            Assert.That(pickupFeedback.AcceptedCueCount, Is.EqualTo(2));
        }

        [Test]
        public void DeliveryBuildFeedback_ConfirmDeliveryAndComplete_HandlesPoolAndFeel()
        {
            var feedback = _holder.AddComponent<DeliveryBuildFeedback>();
            var pad = new GameObject("TestPad").transform;
            pad.SetParent(_holder.transform);
            var structure = new GameObject("TestStructure").transform;
            structure.SetParent(_holder.transform);
            var mat = new Material(Shader.Find("Sprites/Default"));

            feedback.Configure(new[] { pad, pad, pad }, new[] { structure, structure, structure }, mat);

            // Confirm delivery launches parts
            feedback.ConfirmDelivery(0, MaterialType.Wood, 2);
            Assert.That(feedback.ConfirmedCueCount, Is.EqualTo(1));

            // Complete site triggers bounce, burst and caption
            feedback.Complete(0);
            Assert.That(feedback.IsAnimating, Is.True);
            Assert.That(feedback.Caption, Does.Contain("BENCH BUILT"));
        }

        private sealed class TestHapticsDriver : IHapticsDriver
        {
            public bool IsSupported => true;
            public int VibrateCalls { get; private set; }
            public int StopCalls { get; private set; }
            public float LastDuration { get; private set; }
            public float LastIntensity { get; private set; }

            public void Vibrate(float durationSeconds, float intensity)
            {
                VibrateCalls++;
                LastDuration = durationSeconds;
                LastIntensity = intensity;
            }

            public void Stop()
            {
                StopCalls++;
            }
        }
    }
}
