using System;

namespace Games.ScrapToSkyline.Gameplay
{
    [Serializable] internal sealed class ZoneProgress
    {
        public int[] paid;
        public int[] wood;
        public int[] metal;

        public ZoneProgress() : this(2, 10) { }

        public ZoneProgress(int zoneCount, int totalSites)
        {
            paid = new int[Math.Max(1, zoneCount)];
            wood = new int[Math.Max(1, totalSites)];
            metal = new int[Math.Max(1, totalSites)];
        }

        internal bool IsValid(int zoneCount, int totalSites) =>
            paid != null && paid.Length == zoneCount &&
            wood != null && wood.Length == totalSites &&
            metal != null && metal.Length == totalSites &&
            Array.TrueForAll(paid, n => n >= 0) &&
            Array.TrueForAll(wood, n => n >= 0) &&
            Array.TrueForAll(metal, n => n >= 0);

        internal bool IsValid() =>
            paid != null && paid.Length >= 1 &&
            wood != null && metal != null && wood.Length == metal.Length &&
            Array.TrueForAll(paid, n => n >= 0) &&
            Array.TrueForAll(wood, n => n >= 0) &&
            Array.TrueForAll(metal, n => n >= 0);

        internal ZoneProgress Copy() => new ZoneProgress
        {
            paid = paid != null ? (int[])paid.Clone() : new int[2],
            wood = wood != null ? (int[])wood.Clone() : new int[10],
            metal = metal != null ? (int[])metal.Clone() : new int[10]
        };

        internal static ZoneProgress Migrate(ZoneProgress old, ZoneSiteLayout oldLayout, ZoneSiteLayout newLayout)
        {
            if (old == null) return null;
            oldLayout ??= ZoneSiteLayout.Default;
            newLayout ??= ZoneSiteLayout.Default;

            var migrated = new ZoneProgress(newLayout.ZoneCount, newLayout.TotalSites);
            int minZones = Math.Min(old.paid?.Length ?? 0, newLayout.ZoneCount);
            for (int z = 0; z < minZones; z++)
                migrated.paid[z] = old.paid[z];

            int oldSiteCount = old.wood?.Length ?? 0;
            for (int oldIdx = 0; oldIdx < oldSiteCount; oldIdx++)
            {
                if (!oldLayout.TryGetLocalIndex(oldIdx, out int z, out int i)) continue;
                if (z < newLayout.ZoneCount && i < newLayout.GetZoneSiteCount(z))
                {
                    int newIdx = newLayout.ToGlobalIndex(z, i);
                    if (newIdx >= 0 && newIdx < migrated.wood.Length)
                    {
                        migrated.wood[newIdx] = old.wood[oldIdx];
                        if (old.metal != null && oldIdx < old.metal.Length)
                            migrated.metal[newIdx] = old.metal[oldIdx];
                    }
                }
            }
            return migrated;
        }

        internal int TotalWood => Sum(wood);
        internal int TotalMetal => Sum(metal);
        private static int Sum(int[] values)
        {
            if (values == null) return 0;
            long total = 0;
            foreach (int value in values) total += value;
            return (int)Math.Min(int.MaxValue, total);
        }
    }

    // Mutates only a proposed snapshot. Live coins/cargo/art change after its durable publication.
    internal static class ZoneEconomy
    {
        internal static bool Complete(ZoneProgress p, ZoneExpansionBalance balance, int index)
        {
            if (p == null || balance == null) return false;
            if (!balance.TryGetLocalIndex(index, out int z, out int i)) return false;
            if (p.wood == null || p.metal == null || index < 0 || index >= p.wood.Length || index >= p.metal.Length) return false;
            var site = balance.zones[z].sites[i];
            return p.wood[index] == site.wood && p.metal[index] == site.metal;
        }
        internal static bool Fund(BenchSnapshot candidate, ZoneExpansionBalance balance, int zone)
        {
            if (balance == null || balance.zones == null) return false;
            int zoneCount = balance.zones.Length;
            if (zone < 0 || zone >= zoneCount || candidate.coins <= 0) return false;
            var p = candidate.zones ??= new ZoneProgress(zoneCount, balance.TotalSites);
            if (zone > 0 && p.paid[zone - 1] < balance.zones[zone - 1].unlockCost) return false;
            int amount = Math.Min(balance.coinsPerTick, Math.Min(candidate.coins, balance.zones[zone].unlockCost - p.paid[zone]));
            if (amount <= 0) return false;
            p.paid[zone] += amount; candidate.coins -= amount;
            return true;
        }
        internal static bool Deliver(BenchSnapshot candidate, ZoneExpansionBalance balance, int index)
        {
            if (balance == null || balance.zones == null) return false;
            if (!balance.TryGetLocalIndex(index, out int z, out int i)) return false;
            var p = candidate.zones ??= new ZoneProgress(balance.zones.Length, balance.TotalSites);
            if (p.wood == null || p.metal == null || index < 0 || index >= p.wood.Length || index >= p.metal.Length) return false;
            var site = balance.zones[z].sites[i];
            if (p.paid[z] < balance.zones[z].unlockCost || Complete(p, balance, index) || (i > 0 && !Complete(p, balance, index - 1))) return false;
            if (p.wood[index] < site.wood && candidate.wood > 0) { candidate.wood--; p.wood[index]++; }
            else if (p.metal[index] < site.metal && candidate.metal > 0) { candidate.metal--; p.metal[index]++; }
            else return false;
            if (Complete(p, balance, index)) candidate.coins = (int)Math.Min(int.MaxValue, (long)candidate.coins + site.reward);
            return true;
        }
    }
}
