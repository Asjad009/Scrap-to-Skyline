using System;
using Games.ScrapToSkyline.Audio;
using Games.ScrapToSkyline.Gameplay;
using NUnit.Framework;
using UnityEngine;

namespace Games.ScrapToSkyline.EditorTests.AudioHaptics
{
    [TestFixture]
    public sealed class BackgroundMusicTests
    {
        private GameObject _holder;
        private BackgroundMusicController _controller;

        [SetUp]
        public void SetUp()
        {
            _holder = new GameObject("Test_MusicHolder");
            _controller = _holder.AddComponent<BackgroundMusicController>();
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
        public void MusicTrackGenerator_CreatesValidClip_WithExpectedSamplesAndRate()
        {
            var clip = MusicTrackGenerator.CreateLoopClip();
            try
            {
                Assert.That(clip, Is.Not.Null);
                Assert.That(clip.frequency, Is.EqualTo(MusicTrackGenerator.SampleRate));
                Assert.That(clip.length, Is.GreaterThan(7.9f).And.LessThan(8.1f));

                float[] samples = new float[clip.samples];
                clip.GetData(samples, 0);

                bool hasAudibleSignal = false;
                for (int i = 0; i < samples.Length; i++)
                {
                    if (Mathf.Abs(samples[i]) > 0.01f)
                    {
                        hasAudibleSignal = true;
                        break;
                    }
                }
                Assert.That(hasAudibleSignal, Is.True, "Generated clip should contain audible sound.");
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(clip);
            }
        }

        [Test]
        public void MusicTrackGenerator_HasZeroDiscontinuity_AtLoopBoundary()
        {
            float[] samples = new float[MusicTrackGenerator.SampleRate * 8];
            MusicTrackGenerator.GenerateTrackData(samples, MusicTrackGenerator.SampleRate, 8f);

            float startSample = samples[0];
            float endSample = samples[samples.Length - 1];

            // Amplitude difference between endpoints should be minimal to prevent clicks on loop wrap
            Assert.That(Mathf.Abs(startSample - endSample), Is.LessThan(0.08f), "Loop seam must be smooth without pop/click.");
        }

        [Test]
        public void MusicController_DefaultState_InitializesAudioSourceAndClip()
        {
            _controller.ApplySettings(true, 1f);

            Assert.That(_controller.AudioSource, Is.Not.Null);
            Assert.That(_controller.AudioSource.loop, Is.True);
            Assert.That(_controller.AudioSource.spatialBlend, Is.EqualTo(0f));
            Assert.That(_controller.CurrentClip, Is.Not.Null);
            Assert.That(_controller.AudioSource.mute, Is.False);
            Assert.That(_controller.AudioSource.volume, Is.GreaterThan(0.1f));
        }

        [Test]
        public void MusicController_ApplySettings_RespectsMuteAndVolumeCurve()
        {
            _controller.ApplySettings(true, 0.5f);
            Assert.That(_controller.AudioSource.mute, Is.False);

            float halfGain = _controller.AudioSource.volume;

            _controller.ApplySettings(true, 1.0f);
            float fullGain = _controller.AudioSource.volume;

            // Logarithmic/quadratic gain curve: 0.5 slider produces 0.25 * base, 1.0 produces 1.0 * base
            Assert.That(halfGain, Is.LessThan(fullGain));
            Assert.That(halfGain, Is.EqualTo(fullGain * 0.25f).Within(0.01f));

            _controller.ApplySettings(false, 1.0f);
            Assert.That(_controller.AudioSource.mute, Is.True);
        }

        [Test]
        public void MusicController_MuteWhenDisabled_UnmutesWhenEnabled()
        {
            _controller.ApplySettings(false, 0.8f);
            Assert.That(_controller.MusicEnabled, Is.False);
            Assert.That(_controller.AudioSource.mute, Is.True);

            _controller.ApplySettings(true, 0.8f);
            Assert.That(_controller.MusicEnabled, Is.True);
            Assert.That(_controller.AudioSource.mute, Is.False);
        }

        [Test]
        public void MusicController_ApplySettingsWithGameSettingsObject_UpdatesState()
        {
            var settings = new GameSettings
            {
                musicEnabled = false,
                musicVolume = 0.6f
            };

            _controller.ApplySettings(settings);
            Assert.That(_controller.MusicEnabled, Is.False);
            Assert.That(_controller.MusicVolume, Is.EqualTo(0.6f).Within(0.001f));
            Assert.That(_controller.AudioSource.mute, Is.True);

            settings.musicEnabled = true;
            _controller.ApplySettings(settings);
            Assert.That(_controller.MusicEnabled, Is.True);
            Assert.That(_controller.AudioSource.mute, Is.False);
        }

        [Test]
        public void MusicController_PauseAndResume_HandlesStateTransitions()
        {
            _controller.ApplySettings(true, 1f);

            _controller.Pause();
            Assert.That(_controller.IsPaused, Is.True);

            _controller.Resume();
            Assert.That(_controller.IsPaused, Is.False);
        }

        [Test]
        public void MusicController_ClampsVolume_WithinZeroAndOne()
        {
            _controller.ApplySettings(true, 1.5f);
            Assert.That(_controller.MusicVolume, Is.EqualTo(1f));

            _controller.ApplySettings(true, -0.5f);
            Assert.That(_controller.MusicVolume, Is.EqualTo(0f));
            Assert.That(_controller.AudioSource.mute, Is.True);
        }

        [Test]
        public void MusicController_Configure_AllowsExternalClipInjection()
        {
            var customClip = AudioClip.Create("CustomTestClip", 100, 1, 22050, false);
            try
            {
                var source = _holder.GetComponent<AudioSource>();
                _controller.Configure(source, customClip);

                Assert.That(_controller.CurrentClip, Is.EqualTo(customClip));
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(customClip);
            }
        }
    }
}
