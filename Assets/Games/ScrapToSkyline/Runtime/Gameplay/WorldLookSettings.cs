using UnityEngine;
using UnityEngine.Rendering;

namespace Games.ScrapToSkyline.Gameplay
{
    /// <summary>Tunable look of the world: sun, ambient gradient, fog and the post-processing profile.</summary>
    [CreateAssetMenu(menuName = "Scrap to Skyline/World Look Settings")]
    public sealed class WorldLookSettings : ScriptableObject
    {
        [Header("Sun")]
        public Color sunColor = new Color(1f, 0.92f, 0.78f);
        [Min(0f)] public float sunIntensity = 1.45f;
        public Vector3 sunEuler = new Vector3(48f, -38f, 0f);
        [Range(0f, 1f)] public float shadowStrength = 0.78f;

        [Header("Ambient gradient")]
        public Color ambientSky = new Color(0.66f, 0.75f, 0.9f);
        public Color ambientEquator = new Color(0.8f, 0.72f, 0.6f);
        public Color ambientGround = new Color(0.4f, 0.35f, 0.28f);

        [Header("Atmosphere")]
        public Color backgroundColor = new Color(0.78f, 0.88f, 0.93f);
        public bool fog = true;
        public Color fogColor = new Color(0.86f, 0.90f, 0.90f);
        [Min(0f)] public float fogStart = 72f;
        [Min(0f)] public float fogEnd = 170f;

        [Header("Post-processing (High quality only)")]
        public VolumeProfile postProfile;

        private static WorldLookSettings _default;
        public static WorldLookSettings Default
        {
            get
            {
                if (_default == null) _default = Resources.Load<WorldLookSettings>("WorldLookSettings");
                if (_default == null) _default = CreateInstance<WorldLookSettings>();
                return _default;
            }
        }
    }
}
