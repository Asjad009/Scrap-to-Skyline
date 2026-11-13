using System;

namespace Games.ScrapToSkyline.Gameplay
{
    [Serializable] internal sealed class ZoneProgress
    {
        public int[] paid = new int[2];
        public int[] wood = new int[10];
        public int[] metal = new int[10];
        internal bool IsValid() => paid != null && paid.Length == 2 && wood != null && wood.Length == 10 && metal != null && metal.Length == 10 && Array.TrueForAll(paid, n => n >= 0) && Array.TrueForAll(wood, n => n >= 0) && Array.TrueForAll(metal, n => n >= 0);
        internal ZoneProgress Copy() => new ZoneProgress { paid = (int[])paid.Clone(), wood = (int[])wood.Clone(), metal = (int[])metal.Clone() };
        internal int TotalWood => Sum(wood);
        internal int TotalMetal => Sum(metal);
        private static int Sum(int[] values) { long total = 0; foreach (int value in values) total += value; return (int)Math.Min(int.MaxValue, total); }
    }

    // Mutates only a proposed snapshot. Live coins/cargo/art change after its durable publication.
    internal static class ZoneEconomy
    {
        internal static bool Complete(ZoneProgress p, ZoneExpansionBalance balance, int index)
        {
            if (p == null) return false;
            var site = balance.zones[index / 5].sites[index % 5];
            return p.wood[index] == site.wood && p.metal[index] == site.metal;
        }
        internal static bool Fund(BenchSnapshot candidate, ZoneExpansionBalance balance, int zone)
        {
            if (zone < 0 || zone >= 2 || candidate.coins <= 0) return false;
            var p = candidate.zones ??= new ZoneProgress();
            if (zone > 0 && p.paid[zone - 1] < balance.zones[zone - 1].unlockCost) return false;
            int amount = Math.Min(balance.coinsPerTick, Math.Min(candidate.coins, balance.zones[zone].unlockCost - p.paid[zone]));
            if (amount <= 0) return false;
            p.paid[zone] += amount; candidate.coins -= amount;
            return true;
        }
        internal static bool Deliver(BenchSnapshot candidate, ZoneExpansionBalance balance, int index)
        {
            if (index < 0 || index >= 10) return false;
            var p = candidate.zones ??= new ZoneProgress();
            int z = index / 5; var site = balance.zones[z].sites[index % 5];
            if (p.paid[z] < balance.zones[z].unlockCost || Complete(p, balance, index) || (index % 5 > 0 && !Complete(p, balance, index - 1))) return false;
            if (p.wood[index] < site.wood && candidate.wood > 0) { candidate.wood--; p.wood[index]++; }
            else if (p.metal[index] < site.metal && candidate.metal > 0) { candidate.metal--; p.metal[index]++; }
            else return false;
            if (Complete(p, balance, index)) candidate.coins = (int)Math.Min(int.MaxValue, (long)candidate.coins + site.reward);
            return true;
        }
    }
}
