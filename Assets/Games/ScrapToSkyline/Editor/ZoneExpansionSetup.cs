using System;
using System.Linq;
using Games.ScrapToSkyline.Gameplay;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Games.ScrapToSkyline.Editor
{
    public static class ZoneExpansionSetup
    {
        public const string BalancePath = "Assets/Games/ScrapToSkyline/Content/ZoneExpansionBalance.asset";
        private const string Art = "Assets/Games/ScrapToSkyline/Content/Art/ZoneKit/Prefabs/";
        private static GameObject Prefab(string name) => AssetDatabase.LoadAssetAtPath<GameObject>(Art + name + ".prefab") ?? throw new InvalidOperationException("Missing ZoneKit prefab: " + name);
        [MenuItem("Scrap to Skyline/Configure zone expansion")]
        public static void Configure()
        {
            var scene = EditorSceneManager.OpenScene(ProjectSetup.YardPath);
            var balance = AssetDatabase.LoadAssetAtPath<ZoneExpansionBalance>(BalancePath);
            if (balance == null)
            {
                balance = ScriptableObject.CreateInstance<ZoneExpansionBalance>();
                balance.fence = Prefab("Fence_Straight"); balance.zones = new ZoneDefinition[2];
                string[] names = { "Workshop Street", "Riverside Park" };
                string[] art = { "Kiosk", "StreetLamp", "WorkbenchShed", "NoticeBoard", "Fence", "Bridge", "Fountain", "GardenBed", "Gazebo", "ParkBench" };
                string[] titles = { "Street kiosk", "Street lamp", "Workshop shed", "Notice board", "Street fence", "Riverside bridge", "Park fountain", "Flower garden", "Riverside gazebo", "Park bench" };
                var offsets = new[] { new Vector3(-4, 0, -6), new Vector3(4, 0, -6), new Vector3(-4, 0, 6), new Vector3(4, 0, 6), new Vector3(0, 0, 8.5f) };
                for (int z = 0; z < 2; z++)
                {
                    var center = new Vector3(18 + z * 18, 0, 0);
                    var zone = new ZoneDefinition { name = names[z], unlockCost = z == 0 ? 80 : 240, center = center,
                        gatePosition = new Vector3(z == 0 ? 8.75f : 27f, 0, 0), unlockPadPosition = new Vector3(z == 0 ? 6.1f : 24.35f, 0, 0), sites = new ZoneSiteDefinition[5] };
                    for (int i = 0; i < 5; i++)
                    {
                        int n = z * 5 + i; string key = art[n];
                        var parts = AssetDatabase.FindAssets("t:Prefab", new[] { Art.TrimEnd('/') }).Select(AssetDatabase.GUIDToAssetPath)
                            .Where(p => System.IO.Path.GetFileName(p).StartsWith(key + "_Part_", StringComparison.Ordinal)).OrderBy(p => p).Select(AssetDatabase.LoadAssetAtPath<GameObject>).ToArray();
                        var position = center + offsets[i];
                        zone.sites[i] = new ZoneSiteDefinition { name = titles[n], wood = 8 + z * 20 + i * 4, metal = 4 + z * 10 + i * 2,
                            reward = 60 + z * 150 + i * 30, position = position, padPosition = position + new Vector3(0, 0, -2.4f),
                            broken = Prefab(key + "_Broken"), restored = Prefab(key + "_Restored"), parts = parts };
                    }
                    balance.zones[z] = zone;
                }
                AssetDatabase.CreateAsset(balance, BalancePath);
            }
            if (!balance.IsValid()) throw new InvalidOperationException("Invalid zone expansion balance.");
            AssetDatabase.SaveAssets();
            var objective = UnityEngine.Object.FindAnyObjectByType<BenchObjective>();
            var data = new SerializedObject(objective); data.FindProperty("_zoneBalance").objectReferenceValue = balance;
            data.ApplyModifiedPropertiesWithoutUndo(); EditorUtility.SetDirty(objective); EditorSceneManager.MarkSceneDirty(scene);
            if (!EditorSceneManager.SaveScene(scene)) throw new InvalidOperationException("Could not save zone expansion hookup.");
            AssetDatabase.SaveAssets(); Debug.Log("STS_ZONE_EXPANSION_READY: two zones, ten staged ZoneKit sites.");
        }
    }
}
