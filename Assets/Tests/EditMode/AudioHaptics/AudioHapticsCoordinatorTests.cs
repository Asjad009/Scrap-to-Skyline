using System;
using Games.ScrapToSkyline.Audio;
using Games.ScrapToSkyline.Gameplay;
using Games.ScrapToSkyline.Haptics;
using NUnit.Framework;
using Studio.Core.Inventory;
using Studio.Runtime.Collection;
using UnityEngine;

namespace Games.ScrapToSkyline.EditorTests.AudioHaptics
{
    [TestFixture]
    public sealed class AudioHapticsCoordinatorTests
    {
        private GameObject _holder;
        private AudioHapticsCoordinator _coordinator;

        [SetUp]
        public void SetUp()
        {
            _holder = new GameObject("Test_CoordinatorHolder");
            _coordinator = _holder.AddComponent<AudioHapticsCoordinator>();
            _coordinator.EnsureSubsystems();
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
        public void Coordinator_EnsureInstance_CreatesAndWiresSubsystems()
        {
            Assert.That(_coordinator.Music, Is.Not.Null);
            Assert.That(_coordinator.Haptics, Is.Not.Null);
            Assert.That(_coordinator.Music.AudioSource, Is.Not.Null);
        }

        [Test]
        public void Coordinator_ApplySettings_PropagatesToBothMusicAndHaptics()
        {
            var settings = new GameSettings
            {
                musicEnabled = false,
                musicVolume = 0.4f,
                hapticsEnabled = false
            };

            _coordinator.ApplySettings(settings);

            Assert.That(_coordinator.Music.MusicEnabled, Is.False);
            Assert.That(_coordinator.Music.MusicVolume, Is.EqualTo(0.4f).Within(0.001f));
            Assert.That(_coordinator.Music.AudioSource.mute, Is.True);
            Assert.That(_coordinator.Haptics.HapticsEnabled, Is.False);

            settings.musicEnabled = true;
            settings.hapticsEnabled = true;
            _coordinator.ApplySettings(settings);

            Assert.That(_coordinator.Music.MusicEnabled, Is.True);
            Assert.That(_coordinator.Music.AudioSource.mute, Is.False);
            Assert.That(_coordinator.Haptics.HapticsEnabled, Is.True);
        }

        [Test]
        public void Coordinator_SetPaused_PausesMusic()
        {
            _coordinator.ApplySettings(true, 1f, true);

            _coordinator.SetPaused(true);
            Assert.That(_coordinator.Music.IsPaused, Is.True);

            _coordinator.SetPaused(false);
            Assert.That(_coordinator.Music.IsPaused, Is.False);
        }

        [Test]
        public void Coordinator_OnMaterialCollected_InvokesHaptic_PreservingExistingPickupFeedbackSFX()
        {
            // Set up PickupFeedback to prove SFX and visual feedback work alongside coordinator haptics
            var sfxGo = new GameObject("Test_PickupFeedback");
            try
            {
                var pickupFeedback = sfxGo.AddComponent<PickupFeedback>();
                pickupFeedback.Configure(null);
                pickupFeedback.ApplySettings(sfxEnabled: true, sfxVolume: 1f);

                _coordinator.ApplySettings(musicEnabled: true, musicVolume: 1f, hapticsEnabled: true);
                _coordinator.Haptics.MinIntervalSeconds = 0f;

                int initialVibrations = _coordinator.Haptics.VibrateCount;
                int initialSfxCues = pickupFeedback.AcceptedCueCount;

                // Simulate collection event
                pickupFeedback.ReportAccepted(MaterialType.Wood);
                _coordinator.OnMaterialCollected(MaterialType.Wood);

                Assert.That(pickupFeedback.AcceptedCueCount, Is.EqualTo(initialSfxCues + 1), "PickupFeedback SFX must fire.");
                Assert.That(_coordinator.Haptics.VibrateCount, Is.EqualTo(initialVibrations + 1), "Haptics must fire in parallel.");
                Assert.That(pickupFeedback.LastAcceptedMaterial, Is.EqualTo(MaterialType.Wood));
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(sfxGo);
            }
        }

        [Test]
        public void Coordinator_SemanticEvents_TriggerHaptics()
        {
            _coordinator.ApplySettings(musicEnabled: true, musicVolume: 1f, hapticsEnabled: true);
            _coordinator.Haptics.MinIntervalSeconds = 0f;

            int countBefore = _coordinator.Haptics.VibrateCount;

            _coordinator.OnCartFull();
            Assert.That(_coordinator.Haptics.VibrateCount, Is.EqualTo(countBefore + 1));

            _coordinator.OnDepositCommitted();
            Assert.That(_coordinator.Haptics.VibrateCount, Is.EqualTo(countBefore + 2));

            _coordinator.OnMilestoneCompleted();
            Assert.That(_coordinator.Haptics.VibrateCount, Is.EqualTo(countBefore + 3));
        }
    }
}
