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

        private const int PoolSize = 16;
        private struct FlyingItem
        {
            public GameObject GameObject;
            public Transform Transform;
            public Vector3 StartPos;
            public float StartTime;
            public float Duration;
            public float ArcHeight;
            public MaterialType Material;
            public bool Active;
        }

        private readonly FlyingItem[] _flights = new FlyingItem[PoolSize];
        private Transform _poolRoot;
        private bool _poolInitialized;

        public event System.Action<MaterialType> OnPickupLanded;

        private float _arcDuration = 0.22f;
        private float _arcHeight = 1.25f;

        public void ConfigureFeel(float arcDuration, float arcHeight)
        {
            _arcDuration = Mathf.Max(0.05f, arcDuration);
            _arcHeight = Mathf.Max(0.1f, arcHeight);
        }

        private void EnsurePool()
        {
            if (_poolInitialized) return;
            _poolInitialized = true;
            var poolObj = new GameObject("FlyingItemPool");
            _poolRoot = poolObj.transform;
            _poolRoot.SetParent(transform, false);

            for (int i = 0; i < PoolSize; i++)
            {
                var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
                go.name = "FlyingItem_" + i;
                go.transform.SetParent(_poolRoot, false);
                var col = go.GetComponent<Collider>();
                if (col != null)
                {
                    if (Application.isPlaying) Destroy(col);
                    else DestroyImmediate(col);
                }
                go.transform.localScale = new Vector3(0.24f, 0.24f, 0.24f);
                go.SetActive(false);

                _flights[i] = new FlyingItem
                {
                    GameObject = go,
                    Transform = go.transform,
                    Active = false
                };
            }
        }

        private void Awake()
        {
            EnsureAudio();
        }

        public void ReportAccepted(MaterialType material)
        {
            ReportAccepted(material, Vector3.zero);
        }

        public void ReportAccepted(MaterialType material, Vector3 sourcePosition)
        {
            AcceptedCueCount++;
            LastAcceptedMaterial = material;
            if (_presenter != null)
            {
                _presenter.ReducedEffects = _reducedEffects;
                _presenter.TriggerPickupCue(material, _cueDuration);
            }

            if (sourcePosition != Vector3.zero && _presenter != null && !_reducedEffects)
            {
                EnsurePool();
                int slot = -1;
                for (int i = 0; i < PoolSize; i++)
                {
                    if (!_flights[i].Active)
                    {
                        slot = i;
                        break;
                    }
                }

                if (slot >= 0)
                {
                    _flights[slot].Active = true;
                    _flights[slot].StartPos = sourcePosition;
                    _flights[slot].StartTime = Time.time;
                    _flights[slot].Duration = _arcDuration;
                    _flights[slot].ArcHeight = _arcHeight;
                    _flights[slot].Material = material;
                    _flights[slot].Transform.position = sourcePosition;
                    _flights[slot].Transform.localScale = new Vector3(0.25f, 0.25f, 0.25f);

                    var renderer = _flights[slot].GameObject.GetComponent<MeshRenderer>();
                    if (renderer != null)
                    {
                        var prop = new MaterialPropertyBlock();
                        Color c = material == MaterialType.Wood ? new Color(0.72f, 0.40f, 0.16f) : new Color(0.25f, 0.85f, 1f);
                        prop.SetColor("_BaseColor", c);
                        prop.SetColor("_Color", c);
                        renderer.SetPropertyBlock(prop);
                    }

                    _flights[slot].GameObject.SetActive(true);
                    return;
                }
            }

            // Fallback for zero vector, pool full, reduced effects, or unit tests:
            TriggerLandingFeedback(material);
        }

        private void Update()
        {
            if (!_poolInitialized) return;
            for (int i = 0; i < PoolSize; i++)
            {
                if (!_flights[i].Active) continue;

                float elapsed = Time.time - _flights[i].StartTime;
                float t = Mathf.Clamp01(elapsed / _flights[i].Duration);
                Vector3 target = _presenter != null ? _presenter.StackWorldPosition : transform.position;

                Vector3 current = Vector3.Lerp(_flights[i].StartPos, target, t);
                current.y += Mathf.Sin(t * Mathf.PI) * _flights[i].ArcHeight;
                _flights[i].Transform.position = current;
                _flights[i].Transform.Rotate(Vector3.up + Vector3.right, 360f * Time.deltaTime);

                if (t >= 1f)
                {
                    _flights[i].Active = false;
                    _flights[i].GameObject.SetActive(false);
                    TriggerLandingFeedback(_flights[i].Material);
                }
            }
        }

        private void TriggerLandingFeedback(MaterialType material)
        {
            if (_presenter != null)
            {
                _presenter.ReducedEffects = _reducedEffects;
                _presenter.TriggerPickupCue(material, _cueDuration);
                _presenter.TriggerStackPop(material);
            }

            PlayAudio(material);
            OnPickupLanded?.Invoke(material);
        }

        private void PlayAudio(MaterialType material)
        {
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
