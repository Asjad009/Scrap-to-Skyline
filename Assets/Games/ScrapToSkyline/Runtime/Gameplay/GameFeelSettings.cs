using UnityEngine;

namespace Games.ScrapToSkyline.Gameplay
{
    [CreateAssetMenu(fileName = "GameFeelSettings", menuName = "Scrap To Skyline/Game Feel Settings")]
    public sealed class GameFeelSettings : ScriptableObject
    {
        [Header("Pickup Arc & Stack Pop")]
        [Min(0.05f)] public float pickupArcDuration = 0.22f;
        [Min(0.1f)] public float pickupArcHeight = 1.25f;
        [Min(0.05f)] public float stackPopDuration = 0.18f;
        [Min(1.0f)] public float stackSquashScale = 1.18f;

        [Header("Delivery Flight")]
        [Min(0.05f)] public float deliveryFlightDuration = 0.28f;
        [Min(0.1f)] public float deliveryArcHeight = 1.35f;
        [Min(0.01f)] public float deliveryStaggerDelay = 0.05f;
        [Range(0f, 1f)] public float deliveryTickVolume = 0.40f;

        [Header("Site Completion")]
        [Min(1.0f)] public float completionBounceScale = 1.20f;
        [Min(0.05f)] public float completionBounceDuration = 0.35f;
        [Min(5)] public int completionParticleCount = 24;

        [Header("HUD Coin Flight")]
        [Min(0.1f)] public float coinFlightDuration = 0.45f;
        [Min(10f)] public float coinBurstRadius = 40f;
        [Min(1.0f)] public float coinCounterPunchScale = 1.28f;
        [Min(0.05f)] public float coinCounterPunchDuration = 0.15f;
        [Min(1)] public int defaultCoinBurstCount = 5;

        [Header("Haptics")]
        [Range(0.01f, 0.2f)] public float lightHapticDuration = 0.035f;
        [Range(0f, 1f)] public float lightHapticIntensity = 0.30f;
        [Range(0.05f, 0.5f)] public float mediumHapticDuration = 0.12f;
        [Range(0f, 1f)] public float mediumHapticIntensity = 0.65f;

        [Header("Worker Life (animation only)")]
        [Min(1f)] public float workerFidgetDelay = 5f;
        [Min(1f)] public float workerFidgetInterval = 9f;
        [Min(.3f)] public float workerCelebrateSeconds = 1.8f;

        private static GameFeelSettings _defaultInstance;
        public static GameFeelSettings Default
        {
            get
            {
                if (_defaultInstance == null)
                {
                    _defaultInstance = Resources.Load<GameFeelSettings>("GameFeelSettings");
                    if (_defaultInstance == null)
                    {
                        _defaultInstance = CreateInstance<GameFeelSettings>();
                    }
                }
                return _defaultInstance;
            }
        }

        public bool IsValid() => pickupArcDuration > 0f && deliveryFlightDuration > 0f &&
                                 completionBounceDuration > 0f && coinFlightDuration > 0f;
    }
}
