using System;
using Games.ScrapToSkyline.Gameplay;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Games.ScrapToSkyline.Editor
{
    public static class CartUpgradeSetup
    {
        public const string BalancePath = "Assets/Games/ScrapToSkyline/Content/CartUpgradeBalance.asset";
        [MenuItem("Scrap to Skyline/Configure cart upgrades")]
        public static void Configure()
        {
            var scene = EditorSceneManager.OpenScene(ProjectSetup.YardPath);
            var balance = AssetDatabase.LoadAssetAtPath<CartUpgradeBalance>(BalancePath);
            if (balance == null)
            {
                balance = ScriptableObject.CreateInstance<CartUpgradeBalance>();
                AssetDatabase.CreateAsset(balance, BalancePath);
            }
            if (!balance.IsValid()) throw new InvalidOperationException("Invalid cart upgrade balance.");
            AssetDatabase.SaveAssets();
            var objective = UnityEngine.Object.FindFirstObjectByType<BenchObjective>();
            if (objective == null) throw new InvalidOperationException("Existing yard objective is missing.");
            var data = new SerializedObject(objective);
            data.FindProperty("_upgradeBalance").objectReferenceValue = balance;
            data.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(objective);
            EditorSceneManager.MarkSceneDirty(scene);
            if (!EditorSceneManager.SaveScene(scene)) throw new InvalidOperationException("Could not save upgrade hookup.");
            AssetDatabase.SaveAssets();
            Debug.Log("STS_CART_UPGRADES_CONFIGURED: existing yard linked to one balance asset.");
        }
    }
}
