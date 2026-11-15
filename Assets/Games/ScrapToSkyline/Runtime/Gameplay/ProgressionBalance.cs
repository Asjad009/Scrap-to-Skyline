using System;
using UnityEngine;

namespace Games.ScrapToSkyline.Gameplay
{
    public enum DailyTaskKind { DeliverWood, DeliverMetal, RestoreSites, BuyUpgrades, SellItems, EarnCoins }

    [Serializable] public sealed class DailyTaskDefinition
    {
        public DailyTaskKind kind;
        [Min(1)] public int target = 10;
        [Min(1)] public int rewardCoins = 100;
        [Tooltip("Player level needed before this task can be rolled.")]
        [Min(1)] public int minLevel = 1;
        public string Describe() => kind switch
        {
            DailyTaskKind.DeliverWood => $"Deliver {target} wood",
            DailyTaskKind.DeliverMetal => $"Deliver {target} metal",
            DailyTaskKind.RestoreSites => target == 1 ? "Restore 1 site" : $"Restore {target} sites",
            DailyTaskKind.BuyUpgrades => target == 1 ? "Buy 1 upgrade" : $"Buy {target} upgrades",
            DailyTaskKind.SellItems => $"Sell {target} scrap",
            DailyTaskKind.EarnCoins => $"Earn {target} coins",
            _ => kind.ToString()
        };
    }

    [Serializable] public sealed class LandmarkStage
    {
        [Min(1)] public int wood = 100;
        [Min(0)] public int metal = 50;
        [Min(1)] public int reward = 1000;
    }

    [Serializable] public sealed class LevelReward
    {
        [Min(2)] public int level = 5;
        [Tooltip("Accent id from AccentRegistry unlocked at this level (empty = none).")]
        public string accentId;
        [Min(0)] public int bonusCoins;
    }

    /// <summary>
    /// Player level/XP, per-item coin values, scrap market, daily tasks and the final landmark.
    /// Every tunable number for long-term progression lives here so it can be rebalanced without code.
    /// </summary>
    [CreateAssetMenu(menuName = "Scrap to Skyline/Progression balance")]
    public sealed class ProgressionBalance : ScriptableObject
    {
        public const int RegionCount = 4; // yard, zone 1, zone 2, landmark

        [Header("Per-item rewards (index: yard, Workshop Street, Riverside Park, Landmark)")]
        public int[] coinsPerDeliveredItem = { 1, 2, 3, 4 };
        public int[] marketCoinsPerItem = { 2, 1, 2, 3 };
        [Tooltip("Seconds between items sold while standing on the Scrap Market (the yard return pad).")]
        [Min(.01f)] public float marketInterval = .1f;

        [Header("Experience")]
        [Min(0)] public int xpPerItem = 1;
        [Min(0)] public int xpPerSite = 25;
        [Min(0)] public int xpPerSiteGrowth = 10;
        [Min(0)] public int xpPerUpgrade = 6;
        [Min(0)] public int xpPerHelper = 20;
        [Min(0)] public int xpPerSoldItem = 0;
        [Min(1)] public float levelXpBase = 40f;
        [Min(1)] public float levelXpGrowth = 1.16f;
        [Min(0)] public float levelXpLinear = 20f;
        [Min(2)] public int maxLevel = 60;
        [Min(0)] public int levelCoinRewardBase = 20;
        [Min(0)] public int levelCoinRewardPerLevel = 15;
        public LevelReward[] levelRewards =
        {
            new LevelReward { level = 5, accentId = AccentRegistry.MilestoneId, bonusCoins = 50 },
            new LevelReward { level = 10, bonusCoins = 250 },
            new LevelReward { level = 20, bonusCoins = 1000 },
        };

        [Header("Daily tasks")]
        [Min(1)] public int dailyTaskCount = 3;
        public DailyTaskDefinition[] dailyTaskPool =
        {
            new DailyTaskDefinition { kind = DailyTaskKind.DeliverWood, target = 50, rewardCoins = 120 },
            new DailyTaskDefinition { kind = DailyTaskKind.DeliverMetal, target = 30, rewardCoins = 120 },
            new DailyTaskDefinition { kind = DailyTaskKind.RestoreSites, target = 2, rewardCoins = 150 },
            new DailyTaskDefinition { kind = DailyTaskKind.BuyUpgrades, target = 1, rewardCoins = 80 },
            new DailyTaskDefinition { kind = DailyTaskKind.BuyUpgrades, target = 5, rewardCoins = 200, minLevel = 4 },
            new DailyTaskDefinition { kind = DailyTaskKind.SellItems, target = 40, rewardCoins = 100 },
            new DailyTaskDefinition { kind = DailyTaskKind.EarnCoins, target = 500, rewardCoins = 150, minLevel = 3 },
            new DailyTaskDefinition { kind = DailyTaskKind.DeliverWood, target = 200, rewardCoins = 400, minLevel = 10 },
        };
        [Tooltip("Daily task rewards scale with player level: reward * (1 + level * this).")]
        [Min(0)] public float dailyRewardPerLevel = .08f;

        [Header("Final landmark: Skyline Tower")]
        public string landmarkName = "Skyline Tower";
        [Min(1)] public int landmarkUnlockCost = 14000;
        public Vector3 landmarkCenter = new Vector3(54f, 0f, 0f);
        public Vector3 landmarkPadPosition = new Vector3(54f, 0f, -3.2f);
        public Vector3 landmarkUnlockPadPosition = new Vector3(43.3f, 0f, -4f);
        public LandmarkStage[] landmarkStages =
        {
            new LandmarkStage { wood = 480, metal = 240, reward = 3600 },
            new LandmarkStage { wood = 600, metal = 300, reward = 4800 },
            new LandmarkStage { wood = 720, metal = 360, reward = 6000 },
            new LandmarkStage { wood = 840, metal = 420, reward = 7800 },
            new LandmarkStage { wood = 960, metal = 480, reward = 12000 },
        };

        public int ItemCoins(int region) => coinsPerDeliveredItem[Mathf.Clamp(region, 0, coinsPerDeliveredItem.Length - 1)];
        public int MarketCoins(int unlockedRegions) => marketCoinsPerItem[Mathf.Clamp(unlockedRegions, 0, marketCoinsPerItem.Length - 1)];
        public int SiteXp(int siteOrdinal) => xpPerSite + xpPerSiteGrowth * Mathf.Max(0, siteOrdinal);

        /// <summary>XP needed to go from <paramref name="level"/> to level + 1.</summary>
        public long XpForLevel(int level)
        {
            int n = Mathf.Max(0, level - 1);
            return (long)Math.Round(levelXpBase * Math.Pow(levelXpGrowth, n) + levelXpLinear * n);
        }

        public int LevelCoinReward(int newLevel)
        {
            int coins = levelCoinRewardBase + levelCoinRewardPerLevel * newLevel;
            if (levelRewards != null) foreach (var r in levelRewards) if (r != null && r.level == newLevel) coins += r.bonusCoins;
            return coins;
        }

        public string LevelAccent(int newLevel)
        {
            if (levelRewards != null) foreach (var r in levelRewards) if (r != null && r.level == newLevel && !string.IsNullOrEmpty(r.accentId)) return r.accentId;
            return null;
        }

        public int DailyReward(DailyTaskDefinition task, int level) => Mathf.RoundToInt(task.rewardCoins * (1f + Mathf.Max(0, level - 1) * dailyRewardPerLevel));

        public bool IsValid()
        {
            if (coinsPerDeliveredItem == null || coinsPerDeliveredItem.Length != RegionCount || Array.Exists(coinsPerDeliveredItem, x => x < 0)) return false;
            if (marketCoinsPerItem == null || marketCoinsPerItem.Length != RegionCount || Array.Exists(marketCoinsPerItem, x => x <= 0)) return false;
            if (dailyTaskPool == null || dailyTaskPool.Length < dailyTaskCount || dailyTaskCount > ProgressionState.MaxDailyTasks) return false;
            if (Array.Exists(dailyTaskPool, t => t == null || t.target <= 0 || t.rewardCoins <= 0)) return false;
            if (landmarkStages == null || landmarkStages.Length == 0 || landmarkStages.Length > ProgressionState.MaxLandmarkStages) return false;
            if (Array.Exists(landmarkStages, s => s == null || s.wood <= 0 || s.metal < 0 || s.reward <= 0)) return false;
            for (int l = 1; l < maxLevel; l++) if (XpForLevel(l) <= 0 || XpForLevel(l + 1) < XpForLevel(l)) return false;
            return landmarkUnlockCost > 0 && marketInterval > 0;
        }

        /// <summary>A balance that grants no item coins, XP or daily rewards (tests and tools).</summary>
        public static ProgressionBalance CreateNeutral()
        {
            var b = CreateInstance<ProgressionBalance>();
            b.hideFlags = HideFlags.DontSave;
            b.coinsPerDeliveredItem = new[] { 0, 0, 0, 0 };
            b.marketCoinsPerItem = new[] { 0, 0, 0, 0 };
            b.xpPerItem = b.xpPerSite = b.xpPerSiteGrowth = b.xpPerUpgrade = b.xpPerHelper = b.xpPerSoldItem = 0;
            foreach (var t in b.dailyTaskPool) t.target = int.MaxValue;
            return b;
        }

        private static ProgressionBalance _default;
        public static ProgressionBalance Default
        {
            get
            {
                if (_default != null) return _default;
                _default = Resources.Load<ProgressionBalance>("ProgressionBalance");
                if (_default == null) { _default = CreateInstance<ProgressionBalance>(); _default.hideFlags = HideFlags.DontSave; }
                return _default;
            }
        }
    }
}
