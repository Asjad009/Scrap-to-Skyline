using System;
using System.IO;
using Games.ScrapToSkyline.Gameplay;
using Studio.Core.Inventory;
using Studio.Runtime.Collection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Games.ScrapToSkyline.Editor
{
    public static class M2aSetup
    {
        public static void Configure()
        {
            Scene scene = EditorSceneManager.OpenScene(ProjectSetup.YardPath);
            if (GameObject.Find("M2aBlockout") != null)
                throw new InvalidOperationException("M2a blockout already exists; refusing to duplicate or overwrite it.");

            GameObject root = new GameObject("M2aBlockout");
            GameObject player = GameObject.Find("WorkerCart");
            if (player == null)
                throw new InvalidOperationException("M1b WorkerCart is required before M2a setup.");

            CollectService collector = root.AddComponent<CollectService>();
            FullCartFeedback feedback = root.AddComponent<FullCartFeedback>();
            SerializedObject collectorData = new SerializedObject(collector);
            collectorData.FindProperty("_feedback").objectReferenceValue = feedback;
            collectorData.ApplyModifiedPropertiesWithoutUndo();

            PickupScanner scanner = player.AddComponent<PickupScanner>();
            SerializedObject scannerData = new SerializedObject(scanner);
            scannerData.FindProperty("_collector").objectReferenceValue = collector;
            scannerData.ApplyModifiedPropertiesWithoutUndo();

            GameObject stack = new GameObject("HeldMaterialStack");
            stack.transform.SetParent(player.transform, false);
            stack.transform.localPosition = new Vector3(0f, 2.2f, 0f);
            InventoryStackPresenter presenter = player.AddComponent<InventoryStackPresenter>();
            SerializedObject presenterData = new SerializedObject(presenter);
            presenterData.FindProperty("_collector").objectReferenceValue = collector;
            presenterData.FindProperty("_stackRoot").objectReferenceValue = stack.transform;
            presenterData.ApplyModifiedPropertiesWithoutUndo();

            CreateSupply(root.transform, "WoodSupply", MaterialType.Wood, new Vector3(-5f, 0f, 6f));
            CreateSupply(root.transform, "MetalSupply", MaterialType.Metal, new Vector3(5f, 0f, 6f));

            GameObject returnObject = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            returnObject.name = "ReturnPad";
            returnObject.transform.SetParent(root.transform, false);
            returnObject.transform.position = new Vector3(0f, 0.08f, -7.5f);
            returnObject.transform.localScale = new Vector3(2.4f, 0.08f, 2.4f);
            ReturnPad returnPad = returnObject.AddComponent<ReturnPad>();
            SerializedObject returnData = new SerializedObject(returnPad);
            returnData.FindProperty("_collector").objectReferenceValue = collector;
            returnData.FindProperty("_player").objectReferenceValue = player.transform;
            returnData.ApplyModifiedPropertiesWithoutUndo();

            if (!EditorSceneManager.SaveScene(scene))
                throw new IOException("Cannot save M2a scene.");
            AssetDatabase.SaveAssets();
            Debug.Log("STS_M2A_SETUP_READY: inventory, wood/metal supplies, return pad and collection wiring.");
        }

        private static void CreateSupply(Transform parent, string name, MaterialType material, Vector3 position)
        {
            GameObject value = GameObject.CreatePrimitive(PrimitiveType.Cube);
            value.name = name;
            value.transform.SetParent(parent, false);
            value.transform.position = position;
            value.transform.localScale = new Vector3(2.4f, 0.35f, 1.8f);
            SupplyZone supply = value.AddComponent<SupplyZone>();
            SerializedObject data = new SerializedObject(supply);
            data.FindProperty("_material").enumValueIndex = (int)material - 1;
            data.FindProperty("_startingCount").intValue = 6;
            data.FindProperty("_respawnSeconds").floatValue = 2f;
            data.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}
