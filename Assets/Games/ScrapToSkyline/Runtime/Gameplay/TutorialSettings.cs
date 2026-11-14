using UnityEngine;

namespace Games.ScrapToSkyline.Gameplay
{
    [CreateAssetMenu(fileName = "TutorialSettings", menuName = "Scrap To Skyline/Tutorial Settings")]
    public sealed class TutorialSettings : ScriptableObject
    {
        [Header("Movement Trigger")]
        [Min(0.05f)] public float moveThresholdDistance = 0.35f;

        [Header("Arrow Animation")]
        [Min(0.5f)] public float arrowBaseHeight = 2.2f;
        [Min(0.05f)] public float arrowBounceAmplitude = 0.35f;
        [Min(0.5f)] public float arrowBounceSpeed = 4.0f;
        [Min(0.5f)] public float arrowRotationSpeed = 45.0f;

        [Header("Target Offsets")]
        public Vector3 woodSupplyOffset = new Vector3(-5f, 0f, 6f);
        public Vector3 benchPadOffset = new Vector3(4f, 0f, 0f);
        public Vector3 upgradePadOffset = new Vector3(0f, 0.035f, -3.8f);

        [Header("First Site Target")]
        [Min(1)] public int firstSiteWoodCost = 6;

        private static TutorialSettings _defaultInstance;
        public static TutorialSettings Default
        {
            get
            {
                if (_defaultInstance == null)
                {
                    _defaultInstance = Resources.Load<TutorialSettings>("TutorialSettings");
                    if (_defaultInstance == null)
                    {
                        _defaultInstance = CreateInstance<TutorialSettings>();
                    }
                }
                return _defaultInstance;
            }
        }

        public bool IsValid() => moveThresholdDistance > 0f && arrowBaseHeight > 0f && firstSiteWoodCost > 0;
    }
}
