using System;
using UnityEngine;

namespace Games.ScrapToSkyline.Gameplay
{
    /// <summary>Upgrade tracks. Append new tracks at the end; saved levels are stored per name.</summary>
    public enum CartUpgrade { Capacity, MoveSpeed, CollectSpeed, HelperSpeed, HelperCapacity, IdleIncome }

    /// <summary>
    /// All upgrade tracks are curves: cost(level) = baseCost * costGrowth^level + linearCost * level,
    /// value(level) = lerp(startValue, endValue, (level / levels)^valueCurve). Rebalance in the asset.
    /// </summary>
    [CreateAssetMenu(menuName = "Scrap to Skyline/Cart upgrade balance")]
    public sealed class CartUpgradeBalance : ScriptableObject
    {
        /// <summary>Default track length. Saves accept up to <see cref="HardMaxLevel"/>.</summary>
        public const int MaxLevel = 30;
        public const int HardMaxLevel = 99;
        public static readonly CartUpgrade[] Tracks = (CartUpgrade[])Enum.GetValues(typeof(CartUpgrade));

        [Serializable] public sealed class Track
        {
            public string label;
            [Min(1)] public int levels = MaxLevel;
            [Min(1)] public float baseCost = 15f;
            [Min(1)] public float costGrowth = 1.19f;
            [Min(0)] public float linearCost = 8f;
            public float startValue = 1f;
            public float endValue = 2f;
            [Min(.1f)] public float valueCurve = 1f;
            [Tooltip("Zones that must be unlocked before this track is offered (0 = from the start).")]
            [Min(0)] public int requiredZones;
        }

        [SerializeField] private Track[] _tracks = DefaultTracks();
        [SerializeField] private int[] _restorationCoins = { 25, 45, 70 };
        [SerializeField, Min(.1f)] private float _padRadius = 1.5f;
        [SerializeField, Min(0f)] private float _standStillSeconds = .35f;

        internal Track[] TrackData => _tracks;
        public float PadRadius => _padRadius;
        public float StandStillSeconds => _standStillSeconds;
        public int RestorationCoins(int job) => _restorationCoins[job];
        public int Capacity(int level) => Mathf.RoundToInt(Value(CartUpgrade.Capacity, level));
        public int MaxLevelOf(CartUpgrade upgrade) => Get(upgrade).levels;
        public int RequiredZones(CartUpgrade upgrade) => Get(upgrade).requiredZones;
        public string Label(CartUpgrade upgrade) => string.IsNullOrEmpty(Get(upgrade).label) ? upgrade.ToString() : Get(upgrade).label;

        public float Value(CartUpgrade upgrade, int level)
        {
            var t = Get(upgrade);
            float x = Mathf.Clamp(level, 0, t.levels) / (float)t.levels;
            return Mathf.Lerp(t.startValue, t.endValue, Mathf.Pow(x, t.valueCurve));
        }

        public int Cost(CartUpgrade upgrade, int level)
        {
            var t = Get(upgrade);
            if (level < 0 || level >= t.levels) return 0;
            double cost = t.baseCost * Math.Pow(t.costGrowth, level) + t.linearCost * level;
            return (int)Math.Min(int.MaxValue / 2, Math.Round(cost));
        }

        private Track Get(CartUpgrade upgrade)
        {
            int i = (int)upgrade;
            if (_tracks == null || i < 0 || i >= _tracks.Length || _tracks[i] == null) throw new ArgumentOutOfRangeException(nameof(upgrade));
            return _tracks[i];
        }

        public bool IsValid()
        {
            if (_tracks == null || _tracks.Length != Tracks.Length) return false;
            foreach (var kind in Tracks)
            {
                var t = _tracks[(int)kind];
                if (t == null || t.levels < 1 || t.levels > HardMaxLevel || t.baseCost < 1 || t.costGrowth < 1 || t.linearCost < 0 || t.valueCurve <= 0) return false;
                bool decreasing = kind == CartUpgrade.CollectSpeed;
                for (int i = 0; i <= t.levels; i++)
                {
                    float v = Value(kind, i);
                    if (float.IsNaN(v) || float.IsInfinity(v) || v <= 0) return false;
                    if (i == t.levels) continue;
                    if (Cost(kind, i) <= 0) return false;
                    float next = Value(kind, i + 1);
                    if (decreasing ? next >= v : next <= v) return false;
                }
                // Capacity and helper load are whole items and must still grow every level.
                if (kind == CartUpgrade.Capacity || kind == CartUpgrade.HelperCapacity)
                    for (int i = 0; i < t.levels; i++)
                        if (Mathf.RoundToInt(Value(kind, i + 1)) < Mathf.RoundToInt(Value(kind, i))) return false;
            }
            return _restorationCoins != null && _restorationCoins.Length == 3 && Array.TrueForAll(_restorationCoins, x => x > 0);
        }

        /// <summary>Editor setup: restore the authored default curves and yard rewards.</summary>
        public void ApplyDefaults()
        {
            _tracks = DefaultTracks();
            _restorationCoins = new[] { 25, 45, 70 };
        }

        public static Track[] DefaultTracks() => new[]
        {
            new Track { label = "Cart Size", baseCost = 6, costGrowth = 1.215f, linearCost = 8, startValue = 12, endValue = 42 },
            new Track { label = "Speed", baseCost = 6, costGrowth = 1.215f, linearCost = 8, startValue = 4f, endValue = 6.5f },
            new Track { label = "Collect", baseCost = 6, costGrowth = 1.215f, linearCost = 8, startValue = .12f, endValue = .04f },
            new Track { label = "Helper Speed", baseCost = 176, costGrowth = 1.17f, linearCost = 20, startValue = 2.4f, endValue = 5f, requiredZones = 1 },
            new Track { label = "Helper Load", baseCost = 176, costGrowth = 1.17f, linearCost = 20, startValue = 3f, endValue = 12f, requiredZones = 1 },
            new Track { label = "Idle Income", baseCost = 132, costGrowth = 1.17f, linearCost = 20, startValue = 1f, endValue = 4f, requiredZones = 1 },
        };

        internal static int GetLevel(BenchSnapshot s, CartUpgrade kind) => kind switch
        {
            CartUpgrade.Capacity => s.capacityLevel,
            CartUpgrade.MoveSpeed => s.moveSpeedLevel,
            CartUpgrade.CollectSpeed => s.collectSpeedLevel,
            CartUpgrade.HelperSpeed => s.helperSpeedLevel,
            CartUpgrade.HelperCapacity => s.helperCapacityLevel,
            CartUpgrade.IdleIncome => s.idleIncomeLevel,
            _ => throw new ArgumentOutOfRangeException(nameof(kind))
        };

        internal static void SetLevel(BenchSnapshot s, CartUpgrade kind, int level)
        {
            switch (kind)
            {
                case CartUpgrade.Capacity: s.capacityLevel = level; break;
                case CartUpgrade.MoveSpeed: s.moveSpeedLevel = level; break;
                case CartUpgrade.CollectSpeed: s.collectSpeedLevel = level; break;
                case CartUpgrade.HelperSpeed: s.helperSpeedLevel = level; break;
                case CartUpgrade.HelperCapacity: s.helperCapacityLevel = level; break;
                case CartUpgrade.IdleIncome: s.idleIncomeLevel = level; break;
                default: throw new ArgumentOutOfRangeException(nameof(kind));
            }
        }
    }
}
