using System.Collections;
using Games.ScrapToSkyline.Audio;
using Games.ScrapToSkyline.Gameplay;
using Games.ScrapToSkyline.Haptics;
using NUnit.Framework;
using Studio.Core.Inventory;
using UnityEngine;
using UnityEngine.TestTools;

namespace Games.ScrapToSkyline.Tests.AudioHaptics
{
    [TestFixture]
    public sealed class AudioHapticsPlayModeTests
    {
        private GameObject _root;
        private AudioHapticsCoordinator _coordinator;

        [UnitySetUp]
        public IEnumerator SetUp()
        {
            _root = new GameObject("PlayMode_AudioHapticsTestRoot");
            _coordinator = _root.AddComponent<AudioHapticsCoordinator>();
            _coordinator.EnsureSubsystems();
            yield return null;
        }

        [UnityTearDown]
        public IEnumerator TearDown()
        {
            if (_root != null)
            {
                Object.Destroy(_root);
            }
            yield return null;
        }

        [UnityTest]
        public IEnumerator PlayMode_MusicPlayback_PlaysLoopAndAdjustsVolumeLive()
        {
            _coordinator.ApplySettings(musicEnabled: true, musicVolume: 0.8f, hapticsEnabled: true);
            _coordinator.Music.Play();

            yield return new WaitForSeconds(0.1f);

            Assert.That(_coordinator.Music.IsPlaying, Is.True, "Background music should be actively playing in PlayMode.");
            Assert.That(_coordinator.Music.AudioSource.mute, Is.False);
            Assert.That(_coordinator.Music.AudioSource.volume, Is.GreaterThan(0.05f));

            // Dynamically change volume in PlayMode
            _coordinator.ApplySettings(musicEnabled: true, musicVolume: 0.2f, hapticsEnabled: true);
            yield return null;

            Assert.That(_coordinator.Music.AudioSource.volume, Is.LessThan(0.05f));
            Assert.That(_coordinator.Music.AudioSource.mute, Is.False);
        }

        [UnityTest]
        public IEnumerator PlayMode_MusicController_SettingsToggle_MutesAndUnmutesLive()
        {
            _coordinator.ApplySettings(musicEnabled: true, musicVolume: 1.0f, hapticsEnabled: true);
            _coordinator.Music.Play();

            yield return new WaitForSeconds(0.05f);
            Assert.That(_coordinator.Music.IsPlaying, Is.True);

            // Mute / Disable
            _coordinator.ApplySettings(musicEnabled: false, musicVolume: 1.0f, hapticsEnabled: true);
            yield return null;

            Assert.That(_coordinator.Music.AudioSource.mute, Is.True);

            // Unmute / Re-enable
            _coordinator.ApplySettings(musicEnabled: true, musicVolume: 1.0f, hapticsEnabled: true);
            yield return null;

            Assert.That(_coordinator.Music.AudioSource.mute, Is.False);
        }

        [UnityTest]
        public IEnumerator PlayMode_Haptics_ThrottlesUnderRapidFrameUpdates()
        {
            _coordinator.ApplySettings(musicEnabled: true, musicVolume: 1.0f, hapticsEnabled: true);
            _coordinator.Haptics.MinIntervalSeconds = 0.08f;

            int initialVibrations = _coordinator.Haptics.VibrateCount;

            // Fire events every frame for 10 frames
            for (int i = 0; i < 10; i++)
            {
                _coordinator.OnMaterialCollected(MaterialType.Wood);
                yield return null;
            }

            // Since frame time is ~0.016s (60fps), 10 frames = ~0.16s, so at 0.08s cooldown we expect at most ~2-3 vibrations
            Assert.That(_coordinator.Haptics.VibrateCount - initialVibrations, Is.LessThanOrEqualTo(4), "Vibration pulses must be strictly bounded across frames.");
            Assert.That(_coordinator.Haptics.SuppressedCount, Is.GreaterThan(0), "Rapid pulses within cooldown interval must be suppressed.");
        }

        [UnityTest]
        public IEnumerator PlayMode_AudioHapticsCoordinator_Pause_PausesAudioPlayback()
        {
            _coordinator.ApplySettings(musicEnabled: true, musicVolume: 1.0f, hapticsEnabled: true);
            _coordinator.Music.Play();

            yield return new WaitForSeconds(0.05f);
            Assert.That(_coordinator.Music.IsPlaying, Is.True);

            _coordinator.SetPaused(true);
            yield return null;

            Assert.That(_coordinator.Music.IsPaused, Is.True);
            Assert.That(_coordinator.Music.IsPlaying, Is.False, "AudioSource should be paused when game is paused.");

            _coordinator.SetPaused(false);
            yield return null;

            Assert.That(_coordinator.Music.IsPaused, Is.False);
            Assert.That(_coordinator.Music.IsPlaying, Is.True, "AudioSource should resume when game unpauses.");
        }

        [UnityTest]
        public IEnumerator PlayMode_AudioHapticsCoordinator_SurvivesDisableAndReEnable()
        {
            _coordinator.ApplySettings(musicEnabled: true, musicVolume: 1.0f, hapticsEnabled: true);
            _coordinator.Music.Play();

            yield return new WaitForSeconds(0.05f);
            Assert.That(_coordinator.Music.IsPlaying, Is.True);

            _coordinator.gameObject.SetActive(false);
            yield return null;

            Assert.That(_coordinator.Music.IsPlaying, Is.False, "Playback pauses on disable.");

            _coordinator.gameObject.SetActive(true);
            yield return null;

            Assert.That(_coordinator.Music.IsPlaying, Is.True, "Playback automatically resumes when re-enabled.");
        }
    }
}
