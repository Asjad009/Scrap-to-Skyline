using System;

namespace Games.ScrapToSkyline.Gameplay
{
    /// <summary>
    /// Shared balance and schema helper for zone offsets, total site count, and index conversions.
    /// Replaces hardcoded 5-site and 10-site assumptions across runtime and persistence.
    /// </summary>
    public sealed class ZoneSiteLayout
    {
        public readonly int ZoneCount;
        public readonly int TotalSites;
        private readonly int[] _offsets;
        private readonly int[] _counts;

        public static readonly ZoneSiteLayout Default = new ZoneSiteLayout(new[] { 5, 5 });

        public ZoneSiteLayout(int[] siteCounts)
        {
            if (siteCounts == null || siteCounts.Length == 0)
            {
                ZoneCount = 2;
                _counts = new[] { 5, 5 };
            }
            else
            {
                ZoneCount = siteCounts.Length;
                _counts = (int[])siteCounts.Clone();
            }

            _offsets = new int[ZoneCount];
            int sum = 0;
            for (int i = 0; i < ZoneCount; i++)
            {
                _offsets[i] = sum;
                sum += Math.Max(0, _counts[i]);
            }
            TotalSites = sum;
        }

        public ZoneSiteLayout(ZoneDefinition[] zones)
        {
            if (zones == null || zones.Length == 0)
            {
                ZoneCount = 2;
                _counts = new[] { 5, 5 };
            }
            else
            {
                ZoneCount = zones.Length;
                _counts = new int[ZoneCount];
                for (int i = 0; i < ZoneCount; i++)
                {
                    _counts[i] = zones[i]?.sites != null ? zones[i].sites.Length : 0;
                }
            }

            _offsets = new int[ZoneCount];
            int sum = 0;
            for (int i = 0; i < ZoneCount; i++)
            {
                _offsets[i] = sum;
                sum += Math.Max(0, _counts[i]);
            }
            TotalSites = sum;
        }

        public int GetZoneSiteCount(int zone) => zone >= 0 && zone < ZoneCount ? _counts[zone] : 0;
        public int GetZoneOffset(int zone) => zone >= 0 && zone < ZoneCount ? _offsets[zone] : 0;
        public int ToGlobalIndex(int zone, int localIndex) => GetZoneOffset(zone) + localIndex;

        public bool TryGetLocalIndex(int globalIndex, out int zone, out int localIndex)
        {
            if (globalIndex >= 0 && globalIndex < TotalSites)
            {
                for (int z = 0; z < ZoneCount; z++)
                {
                    int start = _offsets[z];
                    int count = _counts[z];
                    if (globalIndex >= start && globalIndex < start + count)
                    {
                        zone = z;
                        localIndex = globalIndex - start;
                        return true;
                    }
                }
            }
            zone = -1;
            localIndex = -1;
            return false;
        }

        public int[] GetSiteCounts() => (int[])_counts.Clone();
    }
}
