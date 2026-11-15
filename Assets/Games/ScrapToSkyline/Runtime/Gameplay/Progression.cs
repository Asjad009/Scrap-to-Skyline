using System;

namespace Games.ScrapToSkyline.Gameplay
{
    /// <summary>Long-term progression saved inside the bench snapshot (atomic with coins).</summary>
    [Serializable] internal sealed class ProgressionState
    {
        internal const int MaxDailyTasks = 5;
        internal const int MaxLandmarkStages = 12;

        public long xp;
        public int level = 1;
        public long appliedRevision;
        public long itemsDelivered;
        public long soldItems;
        public long landmarkItems;
        public long coinsEarned;
        public int sitesRestored;
        public int upgradesBought;

        public string dailyDate = "";
        public int[] dailyTask = new int[0];
        public int[] dailyProgress = new int[0];
        public bool[] dailyDone = new bool[0];

        public int landmarkPaid;
        public int landmarkStage;
        public int landmarkWood;
        public int landmarkMetal;

        internal int Level => Math.Max(1, level);

        internal bool IsValid() =>
            xp >= 0 && level >= 0 && itemsDelivered >= 0 && soldItems >= 0 && landmarkItems >= 0 && coinsEarned >= 0 &&
            sitesRestored >= 0 && upgradesBought >= 0 && landmarkPaid >= 0 && landmarkStage >= 0 && landmarkStage <= MaxLandmarkStages &&
            landmarkWood >= 0 && landmarkMetal >= 0 &&
            (dailyTask == null || dailyTask.Length <= MaxDailyTasks) &&
            (dailyProgress == null || dailyProgress.Length == (dailyTask?.Length ?? 0)) &&
            (dailyDone == null || dailyDone.Length == (dailyTask?.Length ?? 0));
    }

    /// <summary>Result of applying progression to one candidate, used only for presentation.</summary>
    internal struct ProgressionDelta
    {
        public int items, xp, levelsGained, dailyCompleted, sitesCompleted, upgrades, helpers;
    }

    /// <summary>
    /// Pure progression rules. Applied to every candidate at one choke point (BeginWrite), comparing
    /// it with the committed state, so XP, per-item coins, level rewards and daily tasks are granted
    /// exactly once and only together with the durable change that earned them.
    /// </summary>
    internal static class ProgressionRules
    {
        internal static ProgressionState Ensure(BenchSnapshot s)
        {
            s.progress ??= new ProgressionState();
            var p = s.progress;
            if (p.level < 1) p.level = 1;
            p.dailyTask ??= new int[0];
            p.dailyProgress ??= new int[p.dailyTask.Length];
            p.dailyDone ??= new bool[p.dailyTask.Length];
            p.dailyDate ??= "";
            return p;
        }

        internal static int ZoneSitesDone(ZoneProgress z, ZoneExpansionBalance balance, int zone)
        {
            if (z == null || balance == null) return 0;
            int n = 0;
            for (int i = zone * 5; i < zone * 5 + 5; i++) if (ZoneEconomy.Complete(z, balance, i)) n++;
            return n;
        }

        /// <summary>Applies item coins, XP, level-ups and daily tasks. Idempotent per candidate revision.</summary>
        internal static ProgressionDelta Apply(BenchSnapshot previous, BenchSnapshot candidate, ProgressionBalance pb, ZoneExpansionBalance zones, string today)
        {
            var delta = new ProgressionDelta();
            if (candidate == null || pb == null) return delta;
            var p = Ensure(candidate);
            if (p.appliedRevision == candidate.revision) return delta;
            p.appliedRevision = candidate.revision;
            if (previous == null) return delta;
            var q = previous.progress ?? new ProgressionState();

            // --- deliveries per region (negative differences come from replay/reset and are ignored)
            bool sameRun = previous.runId == candidate.runId;
            int yardWood = 0, yardMetal = 0;
            if (sameRun)
            {
                yardWood = Pos(candidate.delivered - previous.delivered) + Pos(candidate.awningWood - previous.awningWood) + Pos(candidate.pavilionWood - previous.pavilionWood);
                yardMetal = Pos(candidate.awningMetal - previous.awningMetal) + Pos(candidate.pavilionMetal - previous.pavilionMetal);
            }
            int[] zoneWood = new int[2], zoneMetal = new int[2];
            if (candidate.zones != null)
                for (int i = 0; i < 10; i++)
                {
                    zoneWood[i / 5] += Pos(candidate.zones.wood[i] - (previous.zones?.wood[i] ?? 0));
                    zoneMetal[i / 5] += Pos(candidate.zones.metal[i] - (previous.zones?.metal[i] ?? 0));
                }
            int landmarkItems = (int)Math.Max(0, p.landmarkItems - q.landmarkItems);
            int wood = yardWood + zoneWood[0] + zoneWood[1];
            int metal = yardMetal + zoneMetal[0] + zoneMetal[1];
            int items = wood + metal + landmarkItems;
            long coinGain = (long)(yardWood + yardMetal) * pb.ItemCoins(0) + (long)(zoneWood[0] + zoneMetal[0]) * pb.ItemCoins(1) +
                            (long)(zoneWood[1] + zoneMetal[1]) * pb.ItemCoins(2) + (long)landmarkItems * pb.ItemCoins(3);
            AddCoins(candidate, coinGain);
            p.itemsDelivered += items;
            delta.items = items;

            // --- restorations
            int sites = 0;
            if (sameRun)
            {
                if (!previous.IsBenchComplete && candidate.IsBenchComplete) sites++;
                if (!previous.IsAwningComplete && candidate.IsAwningComplete) sites++;
                if (!previous.IsPavilionComplete && candidate.IsPavilionComplete) sites++;
            }
            if (zones != null && candidate.zones != null)
                for (int z = 0; z < 2; z++) sites += Pos(ZoneSitesDone(candidate.zones, zones, z) - ZoneSitesDone(previous.zones, zones, z));
            sites += Pos(p.landmarkStage - q.landmarkStage);
            long siteXp = 0;
            for (int i = 0; i < sites; i++) siteXp += pb.SiteXp(p.sitesRestored + i);
            p.sitesRestored += sites;
            delta.sitesCompleted = sites;

            // --- upgrades and helpers
            int upgrades = 0;
            foreach (var kind in CartUpgradeBalance.Tracks)
                upgrades += Pos(CartUpgradeBalance.GetLevel(candidate, kind) - CartUpgradeBalance.GetLevel(previous, kind));
            p.upgradesBought += upgrades;
            delta.upgrades = upgrades;
            int helpers = 0;
            if (candidate.helperHires != null)
                for (int z = 0; z < candidate.helperHires.Length; z++)
                    helpers += Pos(candidate.helperHires[z] - (previous.helperHires != null && z < previous.helperHires.Length ? previous.helperHires[z] : 0));
            delta.helpers = helpers;
            int sold = (int)Math.Max(0, p.soldItems - q.soldItems);

            // --- daily tasks (auto-granted once on completion)
            if (!string.IsNullOrEmpty(today) && p.dailyDate != today) RollDaily(p, pb, today);
            int earned = (int)Math.Min(int.MaxValue, Math.Max(0, (long)candidate.coins - previous.coins));
            for (int i = 0; i < p.dailyTask.Length; i++)
            {
                if (p.dailyDone[i] || p.dailyTask[i] < 0 || p.dailyTask[i] >= pb.dailyTaskPool.Length) continue;
                var task = pb.dailyTaskPool[p.dailyTask[i]];
                int add = task.kind switch
                {
                    DailyTaskKind.DeliverWood => wood,
                    DailyTaskKind.DeliverMetal => metal + landmarkItems / 3,
                    DailyTaskKind.RestoreSites => sites,
                    DailyTaskKind.BuyUpgrades => upgrades,
                    DailyTaskKind.SellItems => sold,
                    DailyTaskKind.EarnCoins => earned,
                    _ => 0
                };
                if (add <= 0) continue;
                p.dailyProgress[i] = (int)Math.Min(task.target, (long)p.dailyProgress[i] + add);
                if (p.dailyProgress[i] >= task.target)
                {
                    p.dailyDone[i] = true;
                    AddCoins(candidate, pb.DailyReward(task, p.Level));
                    delta.dailyCompleted++;
                }
            }

            // --- experience and level-ups
            long xp = (long)items * pb.xpPerItem + siteXp + (long)upgrades * pb.xpPerUpgrade + (long)helpers * pb.xpPerHelper + (long)sold * pb.xpPerSoldItem;
            p.xp += xp;
            delta.xp = (int)Math.Min(int.MaxValue, xp);
            while (p.Level < pb.maxLevel && p.xp >= pb.XpForLevel(p.Level))
            {
                p.xp -= pb.XpForLevel(p.Level);
                p.level = p.Level + 1;
                AddCoins(candidate, pb.LevelCoinReward(p.level));
                string accent = pb.LevelAccent(p.level);
                if (!string.IsNullOrEmpty(accent)) candidate.unlockedAccents = AccentRegistry.UnlockAccent(accent, candidate.unlockedAccents);
                delta.levelsGained++;
            }
            if (p.Level >= pb.maxLevel) p.xp = Math.Min(p.xp, pb.XpForLevel(pb.maxLevel));

            p.coinsEarned += Math.Max(0, (long)candidate.coins - previous.coins);
            return delta;
        }

        /// <summary>Deterministic per-day roll of distinct tasks the player's level allows.</summary>
        internal static void RollDaily(ProgressionState p, ProgressionBalance pb, string today)
        {
            int count = Math.Min(pb.dailyTaskCount, ProgressionState.MaxDailyTasks);
            var rng = new Random(StableHash(today));
            var picks = new int[count];
            int filled = 0, guard = 0;
            while (filled < count && guard++ < 200)
            {
                int idx = rng.Next(pb.dailyTaskPool.Length);
                var task = pb.dailyTaskPool[idx];
                if (task == null || task.minLevel > p.Level) continue;
                bool dup = false;
                for (int j = 0; j < filled; j++) dup |= picks[j] == idx || pb.dailyTaskPool[picks[j]].kind == task.kind;
                if (!dup) picks[filled++] = idx;
            }
            Array.Resize(ref picks, filled);
            p.dailyDate = today;
            p.dailyTask = picks;
            p.dailyProgress = new int[filled];
            p.dailyDone = new bool[filled];
        }

        internal static int StableHash(string s)
        {
            unchecked
            {
                int h = 23;
                foreach (char c in s ?? "") h = h * 31 + c;
                return h & 0x7fffffff;
            }
        }

        internal static void AddCoins(BenchSnapshot s, long amount)
        {
            if (amount <= 0) return;
            s.coins = (int)Math.Min(int.MaxValue, (long)s.coins + amount);
        }

        private static int Pos(int v) => v > 0 ? v : 0;
    }
}
