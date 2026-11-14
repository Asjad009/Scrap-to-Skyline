using System;
using UnityEngine;

namespace Games.ScrapToSkyline.Gameplay
{
    public enum CartUpgrade { Capacity, MoveSpeed, CollectSpeed }

    [CreateAssetMenu(menuName = "Scrap to Skyline/Cart upgrade balance")]
    public sealed class CartUpgradeBalance : ScriptableObject
    {
        public const int DefaultMaxLevel = 5;
        public const int MaxLevel = DefaultMaxLevel;

        [Serializable] internal sealed class Track
        {
            public int[] costs;
            public float[] values;
            public Track(int[] costs, float[] values) { this.costs = costs; this.values = values; }
        }
        [SerializeField] private Track _capacity = new Track(new[] { 20, 35, 55, 80, 110 }, new[] { 12f, 15f, 18f, 20f, 22f, 24f });
        [SerializeField] private Track _moveSpeed = new Track(new[] { 20, 35, 55, 80, 110 }, new[] { 4f, 4.3f, 4.6f, 4.9f, 5.2f, 5.5f });
        [SerializeField] private Track _collectSpeed = new Track(new[] { 20, 35, 55, 80, 110 }, new[] { .12f, .10f, .085f, .07f, .055f, .04f });
        [SerializeField] private int[] _restorationCoins = { 60, 100, 160 };
        [SerializeField, Min(.1f)] private float _padRadius = 1.5f;
        [SerializeField, Min(0f)] private float _standStillSeconds = .35f;
        public float PadRadius => _padRadius;
        public float StandStillSeconds => _standStillSeconds;

        public int GetMaxLevel(CartUpgrade upgrade) => Get(upgrade)?.costs?.Length ?? DefaultMaxLevel;
        public int MaxLevelFor(CartUpgrade upgrade) => GetMaxLevel(upgrade);

        public int Capacity(int level) => Mathf.RoundToInt(Value(CartUpgrade.Capacity, level));
        public int MaxCapacity => Capacity(GetMaxLevel(CartUpgrade.Capacity));
        public int RestorationCoins(int job) => _restorationCoins[job];

        public float Value(CartUpgrade upgrade, int level)
        {
            var t = Get(upgrade);
            int trackMax = t.costs != null ? t.costs.Length : DefaultMaxLevel;
            int clamped = Mathf.Clamp(level, 0, trackMax);
            return t.values[clamped];
        }

        public int Cost(CartUpgrade upgrade, int level)
        {
            var t = Get(upgrade);
            int trackMax = t.costs != null ? t.costs.Length : DefaultMaxLevel;
            return level >= 0 && level < trackMax ? t.costs[level] : 0;
        }

        private Track Get(CartUpgrade upgrade) => upgrade switch
        {
            CartUpgrade.Capacity => _capacity,
            CartUpgrade.MoveSpeed => _moveSpeed,
            CartUpgrade.CollectSpeed => _collectSpeed,
            _ => throw new ArgumentOutOfRangeException(nameof(upgrade))
        };

        internal void ConfigureTrack(CartUpgrade upgrade, int[] costs, float[] values)
        {
            switch (upgrade)
            {
                case CartUpgrade.Capacity: _capacity = new Track(costs, values); break;
                case CartUpgrade.MoveSpeed: _moveSpeed = new Track(costs, values); break;
                case CartUpgrade.CollectSpeed: _collectSpeed = new Track(costs, values); break;
            }
        }

        public bool IsValid()
        {
            foreach (CartUpgrade kind in Enum.GetValues(typeof(CartUpgrade)))
            {
                var t = Get(kind);
                if (t == null || t.costs == null || t.values == null || t.costs.Length == 0 || t.values.Length != t.costs.Length + 1) return false;
                int trackMax = t.costs.Length;
                for (int i = 0; i <= trackMax; i++)
                {
                    if (float.IsNaN(t.values[i]) || float.IsInfinity(t.values[i]) || t.values[i] <= 0) return false;
                    if (kind == CartUpgrade.Capacity && t.values[i] != Mathf.Round(t.values[i])) return false;
                    if (i == trackMax) continue;
                    if (t.costs[i] <= 0 || (kind == CartUpgrade.CollectSpeed ? t.values[i + 1] >= t.values[i] : t.values[i + 1] <= t.values[i])) return false;
                }
            }
            return _restorationCoins != null && _restorationCoins.Length == 3 && Array.TrueForAll(_restorationCoins, x => x > 0);
        }
    }
}
