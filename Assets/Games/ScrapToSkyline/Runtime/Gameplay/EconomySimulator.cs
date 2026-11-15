using System;
using System.Collections.Generic;
using Games.ScrapToSkyline.Idle;
using UnityEngine;

namespace Games.ScrapToSkyline.Gameplay
{
    /// <summary>
    /// Deterministic "average player" model of the whole economy, driven only by the balance assets.
    /// Used by the EditMode economy test to keep pacing targets true after any rebalance.
    /// </summary>
    public sealed class EconomySimulator
    {
        public sealed class Profile
        {
            public float yardTripMeters = 7f, zoneTripMeters = 7f, landmarkTripMeters = 9f, marketTripMeters = 7f;
            public float tripOverheadSeconds = 1.2f;
            public float helperTripMeters = 7f, helperOverheadSeconds = 2f;
            [Tooltip("Upgrades are bought while saving for a gate only if they cost at most this share of it.")]
            public float reserveShare = .3f;
            public float maxHours = 6f;
        }

        public struct Purchase { public float time; public string what; }

        public sealed class Report
        {
            public float firstCoins = -1, firstRestoration = -1, firstUpgradeAffordable = -1;
            public float[] zoneUnlock = { -1, -1 };
            public float landmarkOpen = -1, landmarkComplete = -1, allTracksMaxed = -1;
            public readonly Dictionary<CartUpgrade, float> trackMaxed = new Dictionary<CartUpgrade, float>();
            public readonly List<Purchase> purchases = new List<Purchase>();
            public int finalLevel;
            public float MaxGap(float from, float to)
            {
                float best = 0;
                for (int i = 1; i < purchases.Count; i++)
                    if (purchases[i - 1].time >= from && purchases[i - 1].time < to) best = Mathf.Max(best, purchases[i].time - purchases[i - 1].time);
                return best;
            }
            public override string ToString()
            {
                var sb = new System.Text.StringBuilder();
                sb.AppendLine($"first coins {firstCoins:0.0}s, first restoration {firstRestoration:0.0}s, first upgrade affordable {firstUpgradeAffordable:0.0}s");
                sb.AppendLine($"zone1 {zoneUnlock[0] / 60:0.0}m, zone2 {zoneUnlock[1] / 60:0.0}m, landmark open {landmarkOpen / 60:0.0}m, landmark done {landmarkComplete / 60:0.0}m, all tracks {allTracksMaxed / 3600:0.00}h, level {finalLevel}");
                foreach (var kv in trackMaxed) sb.Append($"{kv.Key} {kv.Value / 3600:0.00}h  ");
                sb.AppendLine();
                foreach (var p in purchases) if (p.time < 900) sb.Append($"{p.time:0}:{p.what} ");
                sb.AppendLine();
                sb.AppendLine($"max gaps: early {MaxGap(0, 600):0}s, mid {MaxGap(600, 3600):0}s, late {MaxGap(3600, 1e9f):0}s, purchases {purchases.Count}");
                return sb.ToString();
            }
        }

        private readonly CartUpgradeBalance _up;
        private readonly ZoneExpansionBalance _zones;
        private readonly ProgressionBalance _pb;
        private readonly IdleIncomeSettings _idle;
        private readonly Profile _profile;

        public EconomySimulator(CartUpgradeBalance upgrades, ZoneExpansionBalance zones, ProgressionBalance progression, IdleIncomeSettings idle, Profile profile = null)
        {
            _up = upgrades; _zones = zones; _pb = progression; _idle = idle; _profile = profile ?? new Profile();
        }

        private struct Site { public int region, wood, metal, reward; }

        public Report Run()
        {
            var report = new Report();
            var sites = new List<Site>
            {
                new Site { region = 0, wood = BenchSave.BenchWoodGoal, metal = 0, reward = _up.RestorationCoins(0) },
                new Site { region = 0, wood = BenchSave.AwningWoodGoal, metal = BenchSave.AwningMetalGoal, reward = _up.RestorationCoins(1) },
                new Site { region = 0, wood = BenchSave.PavilionWoodGoal, metal = BenchSave.PavilionMetalGoal, reward = _up.RestorationCoins(2) },
            };
            for (int z = 0; z < 2; z++)
                foreach (var s in _zones.zones[z].sites) sites.Add(new Site { region = z + 1, wood = s.wood, metal = s.metal, reward = s.reward });

            var levels = new Dictionary<CartUpgrade, int>();
            foreach (var k in CartUpgradeBalance.Tracks) levels[k] = 0;
            double coins = 0, t = 0, xp = 0;
            int level = 1, siteIndex = 0, progress = 0, zonesOpen = 0, helpers = 0, landmarkStage = 0, restored = 0;
            bool landmarkOpen = false;
            int[] hireCosts = _zones.helpers != null ? _zones.helpers.hireCosts : new[] { 100, 200 };
            float maxT = _profile.maxHours * 3600f;

            float V(CartUpgrade k) => _up.Value(k, levels[k]);
            void Buy(string what) => report.purchases.Add(new Purchase { time = (float)t, what = what });
            void GainXp(double amount)
            {
                xp += amount;
                while (level < _pb.maxLevel && xp >= _pb.XpForLevel(level)) { xp -= _pb.XpForLevel(level); level++; coins += _pb.LevelCoinReward(level); }
            }

            while (t < maxT)
            {
                int region = siteIndex < sites.Count ? sites[siteIndex].region : 3;
                bool gateNeeded = siteIndex < sites.Count && region > zonesOpen;
                bool landmarkGate = siteIndex >= sites.Count && !landmarkOpen;
                double reserve = gateNeeded ? _zones.zones[region - 1].unlockCost : landmarkGate ? _pb.landmarkUnlockCost : 0;

                // Unlocks first (players pay gates as soon as they can).
                if (gateNeeded && coins >= reserve) { coins -= reserve; zonesOpen++; report.zoneUnlock[region - 1] = (float)t; Buy("zone" + region); continue; }
                if (landmarkGate && coins >= reserve) { coins -= reserve; landmarkOpen = true; report.landmarkOpen = (float)t; Buy("landmark"); continue; }
                int helperSlots = Math.Min(4, zonesOpen * 2);
                if (helpers < helperSlots && coins >= hireCosts[helpers % 2] + reserve) { coins -= hireCosts[helpers % 2]; helpers++; GainXp(_pb.xpPerHelper); Buy("helper"); continue; }

                // Upgrades: cheapest affordable; while saving, only cheap ones.
                bool bought = true;
                while (bought)
                {
                    bought = false;
                    CartUpgrade? best = null; int bestCost = int.MaxValue;
                    foreach (var k in CartUpgradeBalance.Tracks)
                    {
                        if (levels[k] >= _up.MaxLevelOf(k) || zonesOpen + (landmarkOpen ? 1 : 0) < _up.RequiredZones(k)) continue;
                        int c = _up.Cost(k, levels[k]);
                        if (c < bestCost) { bestCost = c; best = k; }
                    }
                    if (best == null) break;
                    if (report.firstUpgradeAffordable < 0 && coins >= bestCost) report.firstUpgradeAffordable = (float)t;
                    if (coins >= bestCost && (reserve <= 0 || bestCost <= _profile.reserveShare * reserve))
                    {
                        coins -= bestCost; levels[best.Value]++; GainXp(_pb.xpPerUpgrade); Buy(best.Value.ToString()); bought = true;
                        if (levels[best.Value] >= _up.MaxLevelOf(best.Value)) report.trackMaxed[best.Value] = (float)t;
                    }
                }

                // One trip.
                int cap = Mathf.RoundToInt(V(CartUpgrade.Capacity));
                float speed = V(CartUpgrade.MoveSpeed), collect = V(CartUpgrade.CollectSpeed), deliver = _zones.transactionInterval;
                double gained = 0, trip;
                if (siteIndex < sites.Count && !gateNeeded)
                {
                    var s = sites[siteIndex];
                    int n = Math.Min(cap, s.wood + s.metal - progress);
                    float meters = s.region == 0 ? _profile.yardTripMeters : _profile.zoneTripMeters;
                    trip = 2 * meters / speed + n * (collect + deliver) + _profile.tripOverheadSeconds;
                    progress += n;
                    gained += n * _pb.ItemCoins(s.region);
                    GainXp(n * _pb.xpPerItem);
                    if (progress >= s.wood + s.metal)
                    {
                        gained += s.reward; GainXp(_pb.SiteXp(restored)); restored++; siteIndex++; progress = 0;
                        if (report.firstRestoration < 0) report.firstRestoration = (float)(t + trip);
                    }
                }
                else if (landmarkOpen && landmarkStage < _pb.landmarkStages.Length)
                {
                    var st = _pb.landmarkStages[landmarkStage];
                    int n = Math.Min(cap, st.wood + st.metal - progress);
                    trip = 2 * _profile.landmarkTripMeters / speed + n * (collect + deliver) + _profile.tripOverheadSeconds;
                    progress += n; gained += n * _pb.ItemCoins(3); GainXp(n * _pb.xpPerItem);
                    if (progress >= st.wood + st.metal)
                    {
                        gained += st.reward; GainXp(_pb.SiteXp(restored)); restored++; landmarkStage++; progress = 0;
                        if (landmarkStage >= _pb.landmarkStages.Length) report.landmarkComplete = (float)(t + trip);
                    }
                }
                else
                {
                    trip = 2 * _profile.marketTripMeters / speed + cap * (collect + _pb.marketInterval) + _profile.tripOverheadSeconds;
                    gained += cap * _pb.MarketCoins(zonesOpen + (landmarkOpen ? 1 : 0));
                }

                // Passive income during the trip: idle piles (collected regularly) and helpers.
                double idlePerSecond = _idle.coinsPerMinutePerRestoredSite * V(CartUpgrade.IdleIncome) * restored / 60.0;
                double helperItemsPerSecond = helpers * Mathf.RoundToInt(V(CartUpgrade.HelperCapacity)) / (2 * _profile.helperTripMeters / V(CartUpgrade.HelperSpeed) + _profile.helperOverheadSeconds);
                int helperValue = Math.Max(_pb.MarketCoins(zonesOpen), _pb.ItemCoins(Math.Min(zonesOpen, 2)));
                gained += trip * (idlePerSecond + helperItemsPerSecond * helperValue);

                t += trip; coins += gained;
                if (report.firstCoins < 0 && gained > 0) report.firstCoins = (float)t;
                if (report.trackMaxed.Count == CartUpgradeBalance.Tracks.Length && landmarkStage >= _pb.landmarkStages.Length) break;
            }
            if (report.trackMaxed.Count == CartUpgradeBalance.Tracks.Length)
            {
                float m = 0; foreach (var v in report.trackMaxed.Values) m = Mathf.Max(m, v);
                report.allTracksMaxed = m;
            }
            report.finalLevel = level;
            return report;
        }
    }
}
