using System;
using Games.ScrapToSkyline.Ads;
using Games.ScrapToSkyline.Gameplay;
using Games.ScrapToSkyline.Idle;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Games.ScrapToSkyline.Editor
{
    /// <summary>
    /// Authors the v2 economy (upgrade curves, district recipes, progression, ads pacing) into the
    /// existing ScriptableObjects. Re-run after code-default changes; afterwards tune in the Inspector.
    /// </summary>
    public static class EconomySetup
    {
        public const string ProgressionPath = "Assets/Games/ScrapToSkyline/Content/Resources/ProgressionBalance.asset";

        // (wood, metal, reward) for Workshop Street and Riverside Park, and the gate costs.
        private static readonly int[,] Workshop = { { 66, 33, 165 }, { 88, 44, 220 }, { 110, 55, 286 }, { 132, 66, 352 }, { 154, 77, 440 } };
        private static readonly int[,] Park = { { 340, 170, 1190 }, { 408, 204, 1445 }, { 476, 238, 1700 }, { 544, 272, 2040 }, { 612, 306, 2550 } };
        private static readonly int[] GateCosts = { 515, 1400 };

        [MenuItem("Scrap to Skyline/Apply economy v2")]
        public static void Apply()
        {
            var upgrades = AssetDatabase.LoadAssetAtPath<CartUpgradeBalance>(CartUpgradeSetup.BalancePath) ?? throw new InvalidOperationException("Missing upgrade balance.");
            upgrades.ApplyDefaults();
            EditorUtility.SetDirty(upgrades);

            var zones = AssetDatabase.LoadAssetAtPath<ZoneExpansionBalance>(ZoneExpansionSetup.BalancePath) ?? throw new InvalidOperationException("Missing zone balance.");
            for (int i = 0; i < 5; i++)
            {
                Set(zones.zones[0].sites[i], Workshop, i);
                Set(zones.zones[1].sites[i], Park, i);
            }
            zones.zones[0].unlockCost = GateCosts[0];
            zones.zones[1].unlockCost = GateCosts[1];
            zones.coinsPerTick = 10;
            EditorUtility.SetDirty(zones);
            if (zones.helpers != null)
            {
                zones.helpers.hireCosts = new[] { 120, 300 };
                zones.helpers.supplyCount = 8;
                zones.helpers.supplyRespawnSeconds = 1.2f;
                EditorUtility.SetDirty(zones.helpers);
            }

            var progression = AssetDatabase.LoadAssetAtPath<ProgressionBalance>(ProgressionPath);
            if (progression == null)
            {
                progression = ScriptableObject.CreateInstance<ProgressionBalance>();
                AssetDatabase.CreateAsset(progression, ProgressionPath);
            }
            else
            {
                var defaults = ScriptableObject.CreateInstance<ProgressionBalance>();
                EditorUtility.CopySerialized(defaults, progression);
                progression.name = "ProgressionBalance";
                UnityEngine.Object.DestroyImmediate(defaults);
            }
            EditorUtility.SetDirty(progression);

            foreach (var path in new[] { "Assets/Games/ScrapToSkyline/Content/IdleIncomeSettings.asset", "Assets/Games/ScrapToSkyline/Content/Resources/IdleIncomeSettings.asset" })
            {
                var idle = AssetDatabase.LoadAssetAtPath<IdleIncomeSettings>(path);
                if (idle == null) continue;
                idle.coinsPerMinutePerRestoredSite = 2; idle.capPerSite = 240; /* 2 h of income per site */ idle.offlineCapMinutes = 120; idle.dailyGiftAmount = 60;
                EditorUtility.SetDirty(idle);
            }
            foreach (var path in new[] { "Assets/Games/ScrapToSkyline/Content/AdMobSettings.asset", "Assets/Games/ScrapToSkyline/Content/Resources/AdMobSettings.asset" })
            {
                var ads = AssetDatabase.LoadAssetAtPath<AdMobSettings>(path);
                if (ads == null) continue;
                ads.firstSessionQuietPeriodSeconds = 300f; ads.initialSessionQuietPeriodSeconds = 120f; ads.interstitialCooldownSeconds = 180f;
                ads.completedSitesPerInterstitial = 3;
                EditorUtility.SetDirty(ads);
            }

            if (!upgrades.IsValid() || !zones.IsValid() || !progression.IsValid()) throw new InvalidOperationException("Economy v2 produced invalid balance.");
            AssetDatabase.SaveAssets();

            var scene = EditorSceneManager.OpenScene(ProjectSetup.YardPath);
            var objective = UnityEngine.Object.FindAnyObjectByType<BenchObjective>();
            if (objective != null)
            {
                var data = new SerializedObject(objective);
                data.FindProperty("_progressionBalance").objectReferenceValue = progression;
                data.ApplyModifiedPropertiesWithoutUndo();
                EditorUtility.SetDirty(objective);
                EditorSceneManager.MarkSceneDirty(scene);
                EditorSceneManager.SaveScene(scene);
            }
            Debug.Log("STS_ECONOMY_V2_APPLIED");
        }

        private static void Set(ZoneSiteDefinition site, int[,] table, int i)
        {
            site.wood = table[i, 0]; site.metal = table[i, 1]; site.reward = table[i, 2];
        }
    }
}
