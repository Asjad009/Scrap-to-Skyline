using System;
using Games.ScrapToSkyline.Gameplay;
using Games.ScrapToSkyline.Haptics;
using NUnit.Framework;
using Studio.Core.Inventory;
using UnityEngine;

namespace Games.ScrapToSkyline.EditorTests.AudioHaptics
{
    [TestFixture]
    public sealed class HapticsControllerTests
    {
        private GameObject _holder;
        private HapticsController _haptics;
        private TestHapticsDriver _driver;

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

        [SetUp]
        public void SetUp()
        {
            _holder = new GameObject("Test_HapticsHolder");
            _haptics = _holder.AddComponent<HapticsController>();
            _driver = new TestHapticsDriver();
            _haptics.Driver = _driver;
            _haptics.MinIntervalSeconds = 0.08f;
        }

        [TearDown]
        public void TearDown()
        {
            if (_holder != null)
            {
                UnityEngine.Object.DestroyImmediate(_holder);
            }
        }

        [Test]
        public void Haptics_DefaultState_IsEnabled()
        {
            Assert.That(_haptics.HapticsEnabled, Is.True);
        }

        [Test]
        public void Haptics_WhenDisabled_SuppressesVibration()
        {
            _haptics.ApplySettings(false);

            bool triggered = _haptics.TriggerVibration(0.05f, 0.5f);

            Assert.That(triggered, Is.False);
            Assert.That(_driver.VibrateCalls, Is.EqualTo(0));
            Assert.That(_haptics.SuppressedCount, Is.EqualTo(1));
        }

        [Test]
        public void Haptics_ApplySettingsWithGameSettings_UpdatesState()
        {
            var settings = new GameSettings { hapticsEnabled = false };
            _haptics.ApplySettings(settings);
            Assert.That(_haptics.HapticsEnabled, Is.False);

            settings.hapticsEnabled = true;
            _haptics.ApplySettings(settings);
            Assert.That(_haptics.HapticsEnabled, Is.True);
        }

        [Test]
        public void Haptics_BoundedByCooldown_SuppressesRapidTriggers()
        {
            // First vibration succeeds
            bool first = _haptics.TriggerVibration(0.05f, 0.5f);
            Assert.That(first, Is.True);
            Assert.That(_driver.VibrateCalls, Is.EqualTo(1));

            // Immediate second call within minInterval (0.08s) is suppressed
            bool second = _haptics.TriggerVibration(0.05f, 0.5f);
            Assert.That(second, Is.False);
            Assert.That(_driver.VibrateCalls, Is.EqualTo(1));
            Assert.That(_haptics.SuppressedCount, Is.GreaterThanOrEqualTo(1));
        }

        [Test]
        public void Haptics_ClampsDurationAndIntensity_ToSafeBounds()
        {
            _haptics.TriggerVibration(durationSeconds: 10f, intensity: 5f);

            Assert.That(_driver.LastDuration, Is.LessThanOrEqualTo(0.5f), "Duration must be clamped to safe bound.");
            Assert.That(_driver.LastIntensity, Is.LessThanOrEqualTo(1.0f), "Intensity must be clamped to 1.0.");

            _haptics.MinIntervalSeconds = 0f;
            _haptics.TriggerVibration(durationSeconds: 0.001f, intensity: -1f);

            Assert.That(_driver.LastDuration, Is.GreaterThanOrEqualTo(0.02f), "Duration must not be lower than minimum impulse.");
            Assert.That(_driver.LastIntensity, Is.GreaterThanOrEqualTo(0.0f), "Intensity must not be negative.");
        }

        [Test]
        public void Haptics_SemanticTriggers_WoodVsMetal_ProduceDistinctImpulses()
        {
            _haptics.MinIntervalSeconds = 0f;
            _haptics.ResetCooldown();

            _haptics.TriggerPickup(MaterialType.Wood);
            float woodDuration = _driver.LastDuration;
            float woodIntensity = _driver.LastIntensity;

            _haptics.ResetCooldown();
            _haptics.TriggerPickup(MaterialType.Metal);
            float metalDuration = _driver.LastDuration;
            float metalIntensity = _driver.LastIntensity;

            Assert.That(metalIntensity, Is.GreaterThan(woodIntensity), "Metal pickup should have punchier haptic intensity than wood.");
            Assert.That(metalDuration, Is.GreaterThanOrEqualTo(woodDuration));
        }

        [Test]
        public void Haptics_CartFullAndDelivery_TriggerExpectedImpulses()
        {
            _haptics.MinIntervalSeconds = 0f;
            _haptics.ResetCooldown();

            _haptics.TriggerCartFull();
            Assert.That(_driver.LastIntensity, Is.GreaterThan(0.8f), "Cart full warning should have strong intensity.");

            _haptics.ResetCooldown();
            _haptics.TriggerDeliveryCommitted();
            Assert.That(_driver.LastDuration, Is.GreaterThanOrEqualTo(0.08f), "Delivery committed should provide solid confirmation.");

            _haptics.ResetCooldown();
            _haptics.TriggerMilestoneCompleted();
            Assert.That(_driver.LastDuration, Is.GreaterThanOrEqualTo(0.18f), "Milestone completed should provide longer celebration pulse.");
        }

        [Test]
        public void Haptics_DisablingSetting_InvokesDriverStop()
        {
            _haptics.ApplySettings(false);
            Assert.That(_driver.StopCalls, Is.GreaterThanOrEqualTo(1));
        }
    }
}
