using Games.ScrapToSkyline.Audio;
using Games.ScrapToSkyline.Haptics;
using Studio.Core.Inventory;
using UnityEngine;

namespace Games.ScrapToSkyline.Gameplay
{
    [DisallowMultipleComponent]
    public sealed class AudioHapticsCoordinator : MonoBehaviour
    {
        [SerializeField] private BackgroundMusicController _music;
        [SerializeField] private HapticsController _haptics;

        private static AudioHapticsCoordinator _instance;

        public static AudioHapticsCoordinator Instance => _instance;
        public BackgroundMusicController Music => _music;
        public HapticsController Haptics => _haptics;

        public static AudioHapticsCoordinator EnsureInstance()
        {
            if (_instance != null)
                return _instance;

            _instance = FindFirstObjectByType<AudioHapticsCoordinator>();
            if (_instance != null)
            {
                _instance.EnsureSubsystems();
                return _instance;
            }

            var go = new GameObject("AudioHapticsCoordinator");
            _instance = go.AddComponent<AudioHapticsCoordinator>();
            _instance.EnsureSubsystems();
            return _instance;
        }

        private void Awake()
        {
            if (_instance != null && _instance != this)
            {
                if (Application.isPlaying)
                    Destroy(gameObject);
                else
                    DestroyImmediate(gameObject);
                return;
            }
            _instance = this;
            EnsureSubsystems();
        }

        public void Configure(BackgroundMusicController music, HapticsController haptics)
        {
            _music = music;
            _haptics = haptics;
        }

        public void EnsureSubsystems()
        {
            if (_music == null)
            {
                _music = GetComponentInChildren<BackgroundMusicController>();
                if (_music == null)
                {
                    _music = BackgroundMusicController.EnsureInstance(transform);
                }
            }

            if (_haptics == null)
            {
                _haptics = GetComponentInChildren<HapticsController>();
                if (_haptics == null)
                {
                    _haptics = HapticsController.EnsureInstance(transform);
                }
            }
        }

        public void ApplySettings(GameSettings settings)
        {
            if (settings == null)
                return;

            EnsureSubsystems();
            _music?.ApplySettings(settings.musicEnabled, settings.musicVolume);
            _haptics?.ApplySettings(settings.hapticsEnabled);
        }

        public void ApplySettings(bool musicEnabled, float musicVolume, bool hapticsEnabled)
        {
            EnsureSubsystems();
            _music?.ApplySettings(musicEnabled, musicVolume);
            _haptics?.ApplySettings(hapticsEnabled);
        }

        public void SetPaused(bool paused)
        {
            EnsureSubsystems();
            _music?.SetPaused(paused);
            if (paused)
            {
                _haptics?.Driver?.Stop();
            }
        }

        public void OnMaterialCollected(MaterialType material)
        {
            EnsureSubsystems();
            _haptics?.TriggerLightHaptic();
        }

        public void TriggerLightHaptic()
        {
            EnsureSubsystems();
            _haptics?.TriggerLightHaptic();
        }

        public void TriggerMediumHaptic()
        {
            EnsureSubsystems();
            _haptics?.TriggerMediumHaptic();
        }

        public void OnCartFull()
        {
            EnsureSubsystems();
            _haptics?.TriggerCartFull();
        }

        public void OnDepositCommitted()
        {
            EnsureSubsystems();
            _haptics?.TriggerDeliveryCommitted();
        }

        public void OnMilestoneCompleted()
        {
            EnsureSubsystems();
            _haptics?.TriggerMediumHaptic();
        }

        private void OnDestroy()
        {
            if (_instance == this)
            {
                _instance = null;
            }
        }
    }
}
