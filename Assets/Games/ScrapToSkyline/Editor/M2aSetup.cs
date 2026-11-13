using System;
using System.IO;
using Games.ScrapToSkyline.Gameplay;
using Studio.Core.Inventory;
using Studio.Runtime.Collection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Games.ScrapToSkyline.Editor
{
    public static class M2aSetup
    {
        public static void Configure()
        {
            Scene scene = EditorSceneManager.OpenScene(ProjectSetup.YardPath);
            int pickupLayer = LayerMask.NameToLayer("PickupQuery");
            if (pickupLayer < 0)
                throw new InvalidOperationException("PickupQuery layer is required before M2a setup.");

            GameObject player = GameObject.Find("WorkerCart");
            if (player == null)
                throw new InvalidOperationException("M1b WorkerCart is required before M2a setup.");

            GameObject root = GameObject.Find("M2aBlockout");
            if (root == null)
                root = new GameObject("M2aBlockout");

            CollectService collector = GetOrAdd<CollectService>(root);
            FullCartFeedback feedback = GetOrAdd<FullCartFeedback>(root);
            PickupFeedback pickupFeedback = GetOrAdd<PickupFeedback>(root);
            InventoryStackPresenter presenter = GetOrAdd<InventoryStackPresenter>(player);
            collector.Configure(feedback, pickupFeedback);
            pickupFeedback.Configure(presenter);
            SetReference(collector, "_feedback", feedback);
            SetReference(collector, "_pickupFeedback", pickupFeedback);
            GameObject movementUI = GameObject.Find("MovementUI");
            Transform safeArea = movementUI != null ? movementUI.transform.Find("SafeArea") : null;
            if (safeArea == null)
                throw new InvalidOperationException("M1b safe-area UI is required before M2a setup.");
            GameObject notification = ConfigureFullCartNotification(safeArea);
            feedback.Configure(collector, notification);
            SetReference(feedback, "_collector", collector);
            SetReference(feedback, "_notification", notification);

            PickupScanner scanner = GetOrAdd<PickupScanner>(player);
            scanner.Configure(collector);
            SetReference(scanner, "_collector", collector);
            SerializedObject scannerData = new SerializedObject(scanner);
            scannerData.FindProperty("_pickupMask").intValue = 1 << pickupLayer;
            scannerData.ApplyModifiedPropertiesWithoutUndo();

            GameObject stack = FindOrCreateChild(player.transform, "HeldMaterialStack");
            stack.transform.localPosition = new Vector3(0f, 2.2f, 0f);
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
            // Keep the authored base dimensions while spawning full-size pickups
            // above its top, independent of the base's flattened transform.
            Transform pickupAnchor = FindOrCreateChild(value.transform, "PickupAnchor").transform;
            pickupAnchor.localPosition = new Vector3(0f, 0.1f / value.transform.localScale.y, 0f);
            pickupAnchor.localRotation = Quaternion.identity;
            pickupAnchor.localScale = new Vector3(1f / value.transform.localScale.x,
                1f / value.transform.localScale.y, 1f / value.transform.localScale.z);
            SerializedObject data = new SerializedObject(supply);
            data.FindProperty("_material").intValue = (int)material;
            data.FindProperty("_startingCount").intValue = 6;
            data.FindProperty("_respawnSeconds").floatValue = 2f;
            data.FindProperty("_pickupParent").objectReferenceValue = pickupAnchor;
            data.ApplyModifiedPropertiesWithoutUndo();
        }

        private static GameObject ConfigureFullCartNotification(Transform safeArea)
        {
            GameObject banner = FindOrCreateRect(safeArea, "FullCartNotification");
            RectTransform rect = banner.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(0f, 1f);
            rect.anchorMax = Vector2.one;
            rect.pivot = new Vector2(0.5f, 1f);
            rect.sizeDelta = new Vector2(-32f, 80f);
            rect.anchoredPosition = new Vector2(0f, -100f);
            Image background = GetOrAdd<Image>(banner);
            background.color = new Color(0.08f, 0.12f, 0.16f, 0.96f);
            background.raycastTarget = false;

            GameObject label = FindOrCreateRect(banner.transform, "Message");
            RectTransform labelRect = label.GetComponent<RectTransform>();
            labelRect.anchorMin = Vector2.zero;
            labelRect.anchorMax = Vector2.one;
            labelRect.offsetMin = Vector2.one * 8f;
            labelRect.offsetMax = Vector2.one * -8f;
            Text text = GetOrAdd<Text>(label);
            text.text = "Cart full (12/12)\nUnload at the return pad.";
            text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            text.fontSize = 24;
            text.fontStyle = FontStyle.Bold;
            text.color = Color.white;
            text.alignment = TextAnchor.MiddleCenter;
            text.resizeTextForBestFit = true;
            text.resizeTextMinSize = 16;
            text.resizeTextMaxSize = 24;
            text.raycastTarget = false;
            banner.SetActive(false);
            return banner;
        }

        private static GameObject FindOrCreateRect(Transform parent, string name)
        {
            Transform existing = parent.Find(name);
            if (existing != null)
                return existing.gameObject;
            GameObject value = new GameObject(name, typeof(RectTransform));
            value.transform.SetParent(parent, false);
            return value;
        }

        private static T GetOrAdd<T>(GameObject value) where T : Component
        {
            T component = value.GetComponent<T>();
            return component != null ? component : value.AddComponent<T>();
        }

        private static GameObject FindOrCreateChild(Transform parent, string name, PrimitiveType? primitive = null)
        {
            Transform existing = parent.Find(name);
            if (existing != null)
                return existing.gameObject;
            GameObject value = primitive.HasValue ? GameObject.CreatePrimitive(primitive.Value) : new GameObject();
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
