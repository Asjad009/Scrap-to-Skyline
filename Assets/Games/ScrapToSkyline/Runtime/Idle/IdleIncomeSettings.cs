using UnityEngine;

namespace Games.ScrapToSkyline.Idle
{
    [CreateAssetMenu(fileName = "IdleIncomeSettings", menuName = "Scrap To Skyline/Idle Income Settings")]
    public sealed class IdleIncomeSettings : ScriptableObject
    {
        [Header("Income Rates")]
        [Min(0)] public int coinsPerMinutePerRestoredSite = 2;
        [Min(0)] public int capPerSite = 60;
        [Min(0)] public int dailyGiftAmount = 50;
        [Min(0)] public int offlineCapMinutes = 120;

        [Header("Feature Flags")]
        public bool show2xAdButton = false;

        public const int OfflineCapMinutes = 120;

        public bool IsValid() => coinsPerMinutePerRestoredSite >= 0 && capPerSite >= 0 && dailyGiftAmount >= 0;
    }
}
