using UnityEngine;
using Studio.Runtime.Collection;

namespace Games.ScrapToSkyline.Gameplay
{
    [CreateAssetMenu(menuName = "Scrap to Skyline/Helper balance")]
    public sealed class HelperBalance : ScriptableObject
    {
        public const int DefaultMaxPerZone = 2;

        [Min(1)] public int maxPerZone = DefaultMaxPerZone;
        public int MaxPerZone
        {
            get => maxPerZone > 0 ? maxPerZone : (hireCosts != null && hireCosts.Length > 0 ? hireCosts.Length : DefaultMaxPerZone);
            set => maxPerZone = value;
        }

        public int[] hireCosts = { 40, 80 };
        [Min(1)] public int loadCapacity = 3;
        [Min(.1f)] public float walkSpeed = 2.4f;
        [Min(.01f)] public float decisionInterval = .25f;
        [Min(.01f)] public float arrivalDistance = .08f;
        [Min(1)] public int supplyCount = 6;
        [Min(.1f)] public float supplyRespawnSeconds = 2f;
        public Vector3 hireOffset = new Vector3(0, 0, -2.6f);
        public Vector3 woodOffset = new Vector3(-6, 0, 0);
        public Vector3 metalOffset = new Vector3(6, 0, 0);
        public GameObject workerPrefab;
        public MaterialPickup woodPrefab, metalPrefab;

        public bool IsValid() => maxPerZone > 0 && hireCosts != null && hireCosts.Length == maxPerZone &&
            System.Array.TrueForAll(hireCosts, cost => cost > 0) && loadCapacity > 0 && walkSpeed > 0 &&
            decisionInterval > 0 && arrivalDistance > 0 && supplyCount > 0 && supplyRespawnSeconds > 0 &&
            workerPrefab != null && woodPrefab != null && metalPrefab != null;
    }
}
