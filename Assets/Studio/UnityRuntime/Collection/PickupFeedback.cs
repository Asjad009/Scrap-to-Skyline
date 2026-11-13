using Studio.Core.Inventory;
using UnityEngine;

namespace Studio.Runtime.Collection
{
    public sealed class PickupFeedback : MonoBehaviour
    {
        [SerializeField] private InventoryStackPresenter _presenter;
        [SerializeField, Min(0.02f)] private float _cooldownSeconds = 0.08f;
        [SerializeField, Min(0.05f)] private float _cueDuration = 0.16f;
        private AudioSource _audioSource;
        private AudioClip _woodClip;
        private AudioClip _metalClip;
        private float _nextAllowed;

        private bool _sfxEnabled = true;
        private float _sfxVolume = 1f;
        private bool _reducedEffects = false;

        public int AcceptedCueCount { get; private set; }
        public MaterialType LastAcceptedMaterial { get; private set; }
        public bool SfxEnabled => _sfxEnabled;
        public float SfxVolume => _sfxVolume;
        public bool ReducedEffects => _reducedEffects;

        public void Configure(InventoryStackPresenter presenter)
        {
            _presenter = presenter;
            EnsureAudio();
        }

        public void ApplySettings(bool sfxEnabled, float sfxVolume = 1f, bool reducedEffects = false)
        {
            _sfxEnabled = sfxEnabled;
            _sfxVolume = Mathf.Clamp01(sfxVolume);
            _reducedEffects = reducedEffects;
            if (_audioSource != null)
            {
                _audioSource.mute = !_sfxEnabled;
                _audioSource.volume = 0.35f * _sfxVolume;
            }
            if (_presenter != null)
            {
                _presenter.ReducedEffects = _reducedEffects;
            }
        }

        private void Awake()
        {
            EnsureAudio();
        }

        public void ReportAccepted(MaterialType material)
        {
            AcceptedCueCount++;
            LastAcceptedMaterial = material;

            // Visual cue triggers regardless of audio setting
            if (_presenter != null)
            {
                _presenter.ReducedEffects = _reducedEffects;
                _presenter.TriggerPickupCue(material, _cueDuration);
            }

            // Audio off par visual cue rahe, audio sound mute/suppressed
            if (!_sfxEnabled)
                return;

            float now = Time.unscaledTime;
            if (now < _nextAllowed)
                return;
            _nextAllowed = now + _cooldownSeconds;
            EnsureAudio();
            if (_audioSource == null)
                return;

            _audioSource.Stop();
            _audioSource.mute = !_sfxEnabled;
            _audioSource.volume = 0.35f * _sfxVolume;
            _audioSource.PlayOneShot(material == MaterialType.Wood ? _woodClip : _metalClip);
        }

        private void EnsureAudio()
        {
            if (_audioSource == null)
            {
                _audioSource = GetComponent<AudioSource>();
                if (_audioSource == null)
                    _audioSource = gameObject.AddComponent<AudioSource>();
                _audioSource.playOnAwake = false;
                _audioSource.loop = false;
                _audioSource.spatialBlend = 0f;
                _audioSource.volume = 0.35f * _sfxVolume;
                _audioSource.mute = !_sfxEnabled;
            }

            _woodClip ??= CreateTone("PickupWood", 520f, 0.07f);
            _metalClip ??= CreateTone("PickupMetal", 860f, 0.055f);
        }

        private static AudioClip CreateTone(string name, float frequency, float duration)
        {
            const int sampleRate = 22050;
            int sampleCount = Mathf.CeilToInt(sampleRate * duration);
            var clip = AudioClip.Create(name, sampleCount, 1, sampleRate, false);
            var samples = new float[sampleCount];
            for (int i = 0; i < samples.Length; i++)
            {
                float envelope = 1f - (float)i / samples.Length;
                samples[i] = Mathf.Sin(2f * Mathf.PI * frequency * i / sampleRate) * envelope * 0.25f;
            }
            clip.SetData(samples, 0);
            return clip;
        }
    }
}
