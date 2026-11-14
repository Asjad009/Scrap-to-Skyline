using Games.ScrapToSkyline.Gameplay;
using Studio.Core.Inventory;
using UnityEngine;

namespace Games.ScrapToSkyline.Haptics
{
    [DisallowMultipleComponent]
    public sealed class HapticsController : MonoBehaviour
    {
        [SerializeField] private bool _hapticsEnabled = true;
        [SerializeField, Min(0.02f)] private float _minIntervalSeconds = 0.08f;

        private float _lastVibrateTime = -10f;
        private IHapticsDriver _driver;
        private static HapticsController _instance;

        public static HapticsController Instance => _instance;
        public bool HapticsEnabled => _hapticsEnabled;
        public float MinIntervalSeconds
        {
            get => _minIntervalSeconds;
            set => _minIntervalSeconds = Mathf.Max(0f, value);
        }

        public void ResetCooldown()
        {
            _lastVibrateTime = -100f;
        }

        public int VibrateCount { get; private set; }
        public int SuppressedCount { get; private set; }
        public float LastDuration { get; private set; }
        public float LastIntensity { get; private set; }

        public IHapticsDriver Driver
        {
            get => _driver ??= new PlatformHapticsDriver(this);
            set => _driver = value;
        }

        public static HapticsController EnsureInstance(Transform parent = null)
        {
            if (_instance != null)
                return _instance;

            _instance = FindFirstObjectByType<HapticsController>();
            if (_instance != null)
                return _instance;

            var go = new GameObject("HapticsController");
            if (parent != null)
                go.transform.SetParent(parent, false);
            _instance = go.AddComponent<HapticsController>();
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
            _driver ??= new PlatformHapticsDriver(this);
        }

        public void ApplySettings(bool hapticsEnabled)
        {
            _hapticsEnabled = hapticsEnabled;
            if (!_hapticsEnabled)
            {
                Driver?.Stop();
            }
        }

        public void ApplySettings(GameSettings settings)
        {
            if (settings == null)
                return;
            ApplySettings(settings.hapticsEnabled);
        }

        public bool TriggerVibration(float durationSeconds = 0.05f, float intensity = 0.5f)
        {
            if (!_hapticsEnabled)
            {
                SuppressedCount++;
                return false;
            }

            float now = Time.unscaledTime;
            if (_minIntervalSeconds > 0f && (now - _lastVibrateTime < _minIntervalSeconds))
            {
                SuppressedCount++;
                return false;
            }

            durationSeconds = Mathf.Clamp(durationSeconds, 0.02f, 0.5f);
            intensity = Mathf.Clamp01(intensity);

            _lastVibrateTime = now;
            VibrateCount++;
            LastDuration = durationSeconds;
            LastIntensity = intensity;

            Driver.Vibrate(durationSeconds, intensity);
            return true;
        }

        public bool TriggerLightHaptic()
        {
            var feel = GameFeelSettings.Default;
            return TriggerVibration(feel != null ? feel.lightHapticDuration : 0.035f,
                                    feel != null ? feel.lightHapticIntensity : 0.30f);
        }

        public bool TriggerMediumHaptic()
        {
            var feel = GameFeelSettings.Default;
            return TriggerVibration(feel != null ? feel.mediumHapticDuration : 0.12f,
                                    feel != null ? feel.mediumHapticIntensity : 0.65f);
        }

        public bool TriggerPickup(MaterialType material)
        {
            if (material == MaterialType.Metal)
                return TriggerVibration(0.045f, 0.45f);
            return TriggerLightHaptic();
        }

        public bool TriggerCartFull()
        {
            return TriggerVibration(0.15f, 0.85f);
        }

        public bool TriggerDeliveryCommitted()
        {
            return TriggerVibration(0.10f, 0.70f);
        }

        public bool TriggerMilestoneCompleted()
        {
            return TriggerVibration(0.20f, 0.75f);
        }

        private void OnDisable()
        {
            Driver?.Stop();
        }

        private void OnApplicationPause(bool paused)
        {
            if (paused)
            {
                Driver?.Stop();
            }
        }

        private void OnDestroy()
        {
            if (_instance == this)
            {
                _instance = null;
            }
            Driver?.Stop();
        }
    }
}
