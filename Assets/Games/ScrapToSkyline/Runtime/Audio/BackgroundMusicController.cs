using Games.ScrapToSkyline.Gameplay;
using UnityEngine;

namespace Games.ScrapToSkyline.Audio
{
    [DisallowMultipleComponent]
    public sealed class BackgroundMusicController : MonoBehaviour
    {
        [SerializeField] private AudioSource _audioSource;
        [SerializeField] private AudioClip _musicClip;
        [SerializeField, Range(0f, 1f)] private float _baseVolume = 0.35f;

        private bool _musicEnabled = true;
        private float _musicVolume = 1f;
        private bool _isPaused;
        private bool _ownsClip;
        private static BackgroundMusicController _instance;

        public static BackgroundMusicController Instance => _instance;
        public bool MusicEnabled => _musicEnabled;
        public float MusicVolume => _musicVolume;
        public bool IsPaused => _isPaused;
        public AudioSource AudioSource
        {
            get
            {
                EnsureAudioSource();
                return _audioSource;
            }
        }
        public AudioClip CurrentClip
        {
            get
            {
                EnsureAudioSource();
                return _audioSource != null ? _audioSource.clip : null;
            }
        }
        public bool IsPlaying => _audioSource != null && _audioSource.isPlaying;

        public static BackgroundMusicController EnsureInstance(Transform parent = null)
        {
            if (_instance != null)
                return _instance;

            _instance = FindFirstObjectByType<BackgroundMusicController>();
            if (_instance != null)
                return _instance;

            var go = new GameObject("BackgroundMusicController");
            if (parent != null)
                go.transform.SetParent(parent, false);
            _instance = go.AddComponent<BackgroundMusicController>();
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
            EnsureAudioSource();
        }

        public void Configure(AudioSource source, AudioClip clip = null)
        {
            if (_ownsClip && _musicClip != null && _musicClip != clip)
            {
                DestroyClipIfOwned();
            }

            _audioSource = source;
            if (clip != null)
            {
                _musicClip = clip;
                _ownsClip = false;
            }

            EnsureAudioSource();
        }

        public void ApplySettings(bool musicEnabled, float musicVolume)
        {
            _musicEnabled = musicEnabled;
            _musicVolume = Mathf.Clamp01(musicVolume);

            EnsureAudioSource();
            if (_audioSource == null)
                return;

            float gain = _musicVolume * _musicVolume * _baseVolume;
            _audioSource.volume = gain;
            _audioSource.mute = !_musicEnabled || _musicVolume <= 0.0001f;

            if (_musicEnabled && _musicVolume > 0.0001f && !_isPaused)
            {
                if (!_audioSource.isPlaying)
                {
                    _audioSource.Play();
                }
            }
            else
            {
                if (_audioSource.isPlaying)
                {
                    _audioSource.Pause();
                }
            }
        }

        public void ApplySettings(GameSettings settings)
        {
            if (settings == null)
                return;
            ApplySettings(settings.musicEnabled, settings.musicVolume);
        }

        public void SetPaused(bool paused)
        {
            _isPaused = paused;
            if (_audioSource == null)
                return;

            if (_isPaused)
            {
                if (_audioSource.isPlaying)
                {
                    _audioSource.Pause();
                }
            }
            else
            {
                if (_musicEnabled && _musicVolume > 0.0001f)
                {
                    _audioSource.UnPause();
                    if (!_audioSource.isPlaying)
                    {
                        _audioSource.Play();
                    }
                }
            }
        }

        public void Play()
        {
            _isPaused = false;
            EnsureAudioSource();
            if (_audioSource != null && _musicEnabled && _musicVolume > 0.0001f)
            {
                _audioSource.mute = false;
                _audioSource.Play();
            }
        }

        public void Pause()
        {
            SetPaused(true);
        }

        public void Resume()
        {
            SetPaused(false);
        }

        public void Stop()
        {
            if (_audioSource != null)
            {
                _audioSource.Stop();
            }
        }

        private void OnEnable()
        {
            EnsureAudioSource();
            if (_musicEnabled && _musicVolume > 0.0001f && !_isPaused)
            {
                if (_audioSource != null && !_audioSource.isPlaying)
                {
                    _audioSource.Play();
                }
            }
        }

        private void OnDisable()
        {
            if (_audioSource != null && _audioSource.isPlaying)
            {
                _audioSource.Pause();
            }
        }

        private void OnApplicationPause(bool paused)
        {
            if (paused)
            {
                if (_audioSource != null && _audioSource.isPlaying)
                {
                    _audioSource.Pause();
                }
            }
            else
            {
                if (_audioSource != null && _musicEnabled && _musicVolume > 0.0001f && !_isPaused)
                {
                    _audioSource.UnPause();
                    if (!_audioSource.isPlaying)
                    {
                        _audioSource.Play();
                    }
                }
            }
        }

        private void OnDestroy()
        {
            if (_instance == this)
            {
                _instance = null;
            }

            if (_audioSource != null)
            {
                _audioSource.Stop();
            }

            DestroyClipIfOwned();
        }

        private void DestroyClipIfOwned()
        {
            if (_ownsClip && _musicClip != null)
            {
                if (Application.isPlaying)
                {
                    Destroy(_musicClip);
                }
                else
                {
                    DestroyImmediate(_musicClip);
                }
                _musicClip = null;
                _ownsClip = false;
            }
        }

        private void EnsureAudioSource()
        {
            if (_audioSource == null)
            {
                _audioSource = GetComponent<AudioSource>();
                if (_audioSource == null)
                {
                    _audioSource = gameObject.AddComponent<AudioSource>();
                }
            }

            _audioSource.playOnAwake = false;
            _audioSource.loop = true;
            _audioSource.spatialBlend = 0f;

            if (_musicClip == null)
            {
                _musicClip = MusicTrackGenerator.CreateLoopClip();
                _ownsClip = true;
            }

            if (_audioSource.clip != _musicClip)
            {
                _audioSource.clip = _musicClip;
            }

            float gain = _musicVolume * _musicVolume * _baseVolume;
            _audioSource.volume = gain;
            _audioSource.mute = !_musicEnabled || _musicVolume <= 0.0001f;
        }
    }
}
