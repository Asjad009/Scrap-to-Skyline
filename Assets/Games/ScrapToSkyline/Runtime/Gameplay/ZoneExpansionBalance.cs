using System;
using UnityEngine;

namespace Games.ScrapToSkyline.Gameplay
{
    [Serializable] public sealed class ZoneSiteDefinition
    {
        public string name;
        public int wood, metal, reward;
        public Vector3 position, padPosition;
        public GameObject broken, restored;
        public GameObject[] parts;
    }
    [Serializable] public sealed class ZoneDefinition
    {
        public string name;
        public int unlockCost;
        public Vector3 center, gatePosition, unlockPadPosition;
        public ZoneSiteDefinition[] sites;
    }
    [CreateAssetMenu(menuName = "Scrap to Skyline/Zone expansion balance")]
    public sealed class ZoneExpansionBalance : ScriptableObject
    {
        public ZoneDefinition[] zones;
        public GameObject fence;
        public HelperBalance helpers;
        [Min(1)] public int coinsPerTick = 5;
        [Min(.01f)] public float transactionInterval = .12f;
        [Min(0)] public float standStillSeconds = .3f;
        [Min(.1f)] public float padRadius = 1.4f;
        public bool IsValid()
        {
            if (zones == null || zones.Length != 2 || fence == null || coinsPerTick <= 0 || transactionInterval < .01f || standStillSeconds < 0 || padRadius <= 0) return false;
            for (int z = 0; z < 2; z++)
            {
                var zone = zones[z];
                if (zone == null || string.IsNullOrEmpty(zone.name) || zone.unlockCost <= 0 || zone.sites == null || zone.sites.Length != 5) return false;
                for (int i = 0; i < 5; i++)
                {
                    var s = zone.sites[i];
                    if (s == null || string.IsNullOrEmpty(s.name) || s.wood <= 0 || s.metal <= 0 || s.reward <= 0 || s.broken == null || s.restored == null || s.parts == null || s.parts.Length < 3 || s.parts.Length > 4 || Array.Exists(s.parts, p => p == null)) return false;
                    if (i > 0 && (s.wood + s.metal <= zone.sites[i - 1].wood + zone.sites[i - 1].metal || s.reward <= zone.sites[i - 1].reward)) return false;
                }
            }
            return true;
        }
        internal bool IsProgressValid(ZoneProgress progress)
        {
            if (progress == null) return true; // Legacy saves start with both zones locked.
            if (!progress.IsValid()) return false;
            for (int z = 0; z < 2; z++)
            {
                if (progress.paid[z] > zones[z].unlockCost || (z > 0 && progress.paid[z] > 0 && progress.paid[z - 1] < zones[z - 1].unlockCost)) return false;
                for (int i = 0; i < 5; i++)
                {
                    int index = z * 5 + i; var s = zones[z].sites[i];
                    if (progress.wood[index] > s.wood || progress.metal[index] > s.metal) return false;
                    if (progress.wood[index] + progress.metal[index] == 0) continue;
                    // Helpers can restore the nearest unfinished site independently of the marked player route.
                    if (progress.paid[z] < zones[z].unlockCost) return false;
                }
            }
            return true;
        }
    }
}
