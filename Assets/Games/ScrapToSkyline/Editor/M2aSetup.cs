using System;
using System.IO;
using Games.ScrapToSkyline.Gameplay;
using Studio.Core.Inventory;
using Studio.Runtime.Collection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Games.ScrapToSkyline.Editor
{
    public static class M2aSetup
    {
        public static void Configure()
        {
            Scene scene = EditorSceneManager.OpenScene(ProjectSetup.YardPath);
            GameObject root = GameObject.Find("M2aBlockout");
            if (root == null)
                root = new GameObject("M2aBlockout");

            GameObject player = GameObject.Find("WorkerCart");
            if (player == null)
                throw new InvalidOperationException("M1b WorkerCart is required before M2a setup.");

            CollectService collector = GetOrAdd<CollectService>(root);
            FullCartFeedback feedback = GetOrAdd<FullCartFeedback>(root);
            collector.Configure(feedback);
            SetReference(collector, "_feedback", feedback);

            PickupScanner scanner = GetOrAdd<PickupScanner>(player);
            scanner.Configure(collector);
            SetReference(scanner, "_collector", collector);

            GameObject stack = FindOrCreateChild(player.transform, "HeldMaterialStack");
            stack.transform.localPosition = new Vector3(0f, 2.2f, 0f);
            InventoryStackPresenter presenter = GetOrAdd<InventoryStackPresenter>(player);
            presenter.Configure(collector, stack.transform);
            SetReference(presenter, "_collector", collector);
            SetReference(presenter, "_stackRoot", stack.transform);

            CreateOrRepairSupply(root.transform, "WoodSupply", MaterialType.Wood, new Vector3(-5f, 0f, 6f));
            CreateOrRepairSupply(root.transform, "MetalSupply", MaterialType.Metal, new Vector3(5f, 0f, 6f));

            GameObject returnObject = FindOrCreateChild(root.transform, "ReturnPad", PrimitiveType.Cylinder);
            returnObject.transform.position = new Vector3(0f, 0.08f, -7.5f);
            returnObject.transform.localScale = new Vector3(2.4f, 0.08f, 2.4f);
            ReturnPad returnPad = GetOrAdd<ReturnPad>(returnObject);
            SetReference(returnPad, "_collector", collector);
            SetReference(returnPad, "_player", player.transform);

            if (!EditorSceneManager.SaveScene(scene))
                throw new IOException("Cannot save M2a scene.");
            AssetDatabase.SaveAssets();
            Debug.Log("STS_M2A_SETUP_READY: inventory, wood/metal supplies, return pad and collection wiring.");
        }

        private static void CreateOrRepairSupply(Transform parent, string name, MaterialType material, Vector3 position)
        {
            GameObject value = FindOrCreateChild(parent, name, PrimitiveType.Cube);
            value.transform.SetParent(parent, false);
            value.transform.position = position;
            value.transform.localScale = new Vector3(2.4f, 0.35f, 1.8f);
            SupplyZone supply = GetOrAdd<SupplyZone>(value);
            SerializedObject data = new SerializedObject(supply);
            data.FindProperty("_material").enumValueIndex = (int)material - 1;
            data.FindProperty("_startingCount").intValue = 6;
            data.FindProperty("_respawnSeconds").floatValue = 2f;
            data.ApplyModifiedPropertiesWithoutUndo();
        }

        private static T GetOrAdd<T>(GameObject value) where T : Component
        {
            T component = value.GetComponent<T>();
            return component != null ? component : value.AddComponent<T>();
        }

        private static GameObject FindOrCreateChild(Transform parent, string name, PrimitiveType primitive = PrimitiveType.Cube)
        {
            Transform existing = parent.Find(name);
            if (existing != null)
                return existing.gameObject;
            GameObject value = GameObject.CreatePrimitive(primitive);
            value.name = name;
            value.transform.SetParent(parent, false);
            return value;
        }

        private static void SetReference(Component component, string propertyName, UnityEngine.Object value)
        {
            SerializedObject data = new SerializedObject(component);
            SerializedProperty property = data.FindProperty(propertyName);
            if (property == null)
                throw new InvalidOperationException($"{component.GetType().Name} is missing serialized field {propertyName}.");
            property.objectReferenceValue = value;
            data.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}
