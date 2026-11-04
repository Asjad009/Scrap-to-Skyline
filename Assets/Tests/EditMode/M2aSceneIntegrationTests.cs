using System.IO;
using System.Linq;
using Games.ScrapToSkyline.Composition;
using Games.ScrapToSkyline.Editor;
using Games.ScrapToSkyline.Gameplay;
using NUnit.Framework;
using Studio.Core.Inventory;
using Studio.Runtime.Camera;
using Studio.Runtime.Collection;
using Studio.Runtime.Movement;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Games.ScrapToSkyline.EditorTests
{
    public sealed class M2aSceneIntegrationTests
    {
        [Test]
        public void SavedYardHasM2aAndM1ReferencesWithoutRunningSetup()
        {
            AssertSavedReferences(EditorSceneManager.OpenScene(ProjectSetup.YardPath));
        }

        [Test]
        public void ProjectSetupWiresAndRepairsM2aIntoYardIdempotently()
        {
            Scene original = EditorSceneManager.OpenScene(ProjectSetup.YardPath);
            string playerId = GlobalObjectId.GetGlobalObjectIdSlow(GameObject.Find("WorkerCart")).ToString();
            ClearReference(GameObject.Find("WorkerCart").GetComponent<PickupScanner>(), "_collector");
            ClearReference(GameObject.Find("WorkerCart").GetComponent<InventoryStackPresenter>(), "_stackRoot");
            ClearReference(GameObject.Find("ReturnPad").GetComponent<ReturnPad>(), "_player");
            ClearReference(GameObject.Find("M2aBlockout").GetComponent<FullCartFeedback>(), "_notification");
            Assert.That(EditorSceneManager.SaveScene(original), Is.True);
            ProjectSetup.Configure();
            string firstSave = File.ReadAllText(ProjectSetup.YardPath);
            ProjectSetup.Configure();
            Assert.That(File.ReadAllText(ProjectSetup.YardPath), Is.EqualTo(firstSave),
                "Repeating setup must leave the serialized scene unchanged.");
            Scene scene = EditorSceneManager.OpenScene(ProjectSetup.YardPath);
            GameObject root = GameObject.Find("M2aBlockout");
            GameObject player = GameObject.Find("WorkerCart");
            Assert.That(scene.IsValid(), Is.True);
            Assert.That(root, Is.Not.Null);
            Assert.That(player, Is.Not.Null);
            CollectService collector = root.GetComponent<CollectService>();
            PickupScanner scanner = player.GetComponent<PickupScanner>();
            InventoryStackPresenter presenter = player.GetComponent<InventoryStackPresenter>();
            GameObject returnObject = GameObject.Find("ReturnPad");
            Assert.That(returnObject, Is.Not.Null);
            ReturnPad returnPad = returnObject.GetComponent<ReturnPad>();

            Assert.That(root.GetComponents<CollectService>(), Has.Length.EqualTo(1));
            Assert.That(root.GetComponents<FullCartFeedback>(), Has.Length.EqualTo(1));
            Assert.That(player.GetComponents<PickupScanner>(), Has.Length.EqualTo(1));
            Assert.That(player.GetComponents<InventoryStackPresenter>(), Has.Length.EqualTo(1));
            Assert.That(collector, Is.Not.Null);
            Assert.That(scanner, Is.Not.Null);
            Assert.That(presenter, Is.Not.Null);
            Assert.That(GameObject.Find("WoodSupply").GetComponents<SupplyZone>(), Has.Length.EqualTo(1));
            Assert.That(GameObject.Find("MetalSupply").GetComponents<SupplyZone>(), Has.Length.EqualTo(1));
            Assert.That(GameObject.Find("ReturnPad").GetComponents<ReturnPad>(), Has.Length.EqualTo(1));
            Assert.That(new SerializedObject(collector).FindProperty("_feedback").objectReferenceValue,
                Is.SameAs(root.GetComponent<FullCartFeedback>()));
            Assert.That(new SerializedObject(scanner).FindProperty("_collector").objectReferenceValue,
                Is.SameAs(collector));
            Assert.That(new SerializedObject(presenter).FindProperty("_collector").objectReferenceValue,
                Is.SameAs(collector));
            Assert.That(new SerializedObject(returnPad).FindProperty("_collector").objectReferenceValue,
                Is.SameAs(collector));

            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            Scene reopened = EditorSceneManager.OpenScene(ProjectSetup.YardPath);
            Assert.That(reopened.IsValid(), Is.True);
            AssertSavedReferences(reopened);
            Assert.That(GlobalObjectId.GetGlobalObjectIdSlow(GameObject.Find("WorkerCart")).ToString(),
                Is.EqualTo(playerId), "M2a setup must preserve the existing M1 player.");
            GameObject reopenedRoot = GameObject.Find("M2aBlockout");
            GameObject reopenedPlayer = GameObject.Find("WorkerCart");
            Assert.That(reopenedRoot, Is.Not.Null);
            Assert.That(reopenedPlayer, Is.Not.Null);
            Assert.That(GameObject.Find("WoodSupply"), Is.Not.Null);
            Assert.That(GameObject.Find("MetalSupply"), Is.Not.Null);
            GameObject reopenedReturn = GameObject.Find("ReturnPad");
            Assert.That(reopenedReturn, Is.Not.Null);
            Assert.That(new SerializedObject(reopenedRoot.GetComponent<CollectService>())
                .FindProperty("_feedback").objectReferenceValue, Is.Not.Null);
            Assert.That(new SerializedObject(reopenedPlayer.GetComponent<PickupScanner>())
                .FindProperty("_collector").objectReferenceValue, Is.Not.Null);
            Assert.That(new SerializedObject(reopenedReturn.GetComponent<ReturnPad>())
                .FindProperty("_player").objectReferenceValue, Is.Not.Null);
        }

        private static void AssertSavedReferences(Scene scene)
        {
            Transform[] objects = scene.GetRootGameObjects()
                .SelectMany(root => root.GetComponentsInChildren<Transform>(true)).ToArray();
            foreach (string name in new[] { "M1bBlockout", "WorkerCart", "M2aBlockout", "WoodSupply", "MetalSupply", "ReturnPad", "HeldMaterialStack", "FullCartNotification" })
                Assert.That(objects.Count(value => value.name == name), Is.EqualTo(1), name);

            GameObject root = GameObject.Find("M2aBlockout");
            GameObject player = GameObject.Find("WorkerCart");
            CollectService collector = root.GetComponent<CollectService>();
            Assert.That(collector.Capacity, Is.EqualTo(12));
            AssertReference(collector, "_feedback", root.GetComponent<FullCartFeedback>());
            Transform safeArea = GameObject.Find("MovementUI").transform.Find("SafeArea");
            Transform notification = safeArea.Find("FullCartNotification");
            AssertReference(root.GetComponent<FullCartFeedback>(), "_collector", collector);
            AssertReference(root.GetComponent<FullCartFeedback>(), "_notification", notification.gameObject);
            Assert.That(notification.gameObject.activeSelf, Is.False);
            Assert.That(notification.GetComponentsInChildren<Graphic>(true).All(value => !value.raycastTarget), Is.True);
            Assert.That(notification.GetComponentInChildren<Text>(true).text,
                Is.EqualTo("Cart full (12/12)\nUnload at the return pad."));
            PickupScanner scanner = player.GetComponent<PickupScanner>();
            AssertReference(scanner, "_collector", collector);
            Assert.That(new SerializedObject(scanner).FindProperty("_pickupMask").intValue,
                Is.EqualTo(1 << LayerMask.NameToLayer("PickupQuery")));
            InventoryStackPresenter presenter = player.GetComponent<InventoryStackPresenter>();
            Transform stack = player.transform.Find("HeldMaterialStack");
            AssertReference(presenter, "_collector", collector);
            AssertReference(presenter, "_stackRoot", stack);
            Assert.That(stack.GetComponents<Component>(), Has.Length.EqualTo(1), "Stack anchor must be an empty transform.");

            foreach (MaterialType material in new[] { MaterialType.Wood, MaterialType.Metal })
            {
                SupplyZone supply = GameObject.Find(material + "Supply").GetComponent<SupplyZone>();
                Assert.That(supply.transform.parent, Is.SameAs(root.transform));
                Assert.That(supply.Material, Is.EqualTo(material));
                Transform anchor = supply.transform.Find("PickupAnchor");
                Assert.That(supply.transform.GetComponentsInChildren<Transform>(true).Count(value => value.name == "PickupAnchor"), Is.EqualTo(1));
                AssertReference(supply, "_pickupParent", anchor);
                Assert.That(Vector3.Distance(anchor.lossyScale, Vector3.one), Is.LessThan(0.00001f));
                Assert.That(anchor.position.y - supply.transform.position.y, Is.EqualTo(0.1f).Within(0.00001f));
            }

            ReturnPad returnPad = GameObject.Find("ReturnPad").GetComponent<ReturnPad>();
            Assert.That(returnPad.transform.parent, Is.SameAs(root.transform));
            AssertReference(returnPad, "_collector", collector);
            AssertReference(returnPad, "_player", player.transform);
            Assert.That(player.GetComponents<CharacterController>(), Has.Length.EqualTo(1));
            Assert.That(player.GetComponents<MovementMotor>(), Has.Length.EqualTo(1));
            Assert.That(GameObject.Find("M1bBlockout").GetComponents<YardControls>(), Has.Length.EqualTo(1));
            Assert.That(UnityEngine.Camera.main.GetComponents<FollowCameraRig>(), Has.Length.EqualTo(1));
            AssertReference(UnityEngine.Camera.main.GetComponent<FollowCameraRig>(), "_target", player.transform);
        }

        [TestCase(320, 568)]
        [TestCase(360, 800)]
        [TestCase(1080, 2400)]
        public void FullCartBannerFitsPortraitSafeAreaWithoutBlockingTouch(int width, int height)
        {
            EditorSceneManager.OpenScene(ProjectSetup.YardPath);
            GameObject source = GameObject.Find("MovementUI").transform.Find("SafeArea/FullCartNotification").gameObject;
            GameObject canvasObject = new GameObject("PortraitLayoutTest", typeof(RectTransform), typeof(Canvas));
            try
            {
                canvasObject.GetComponent<Canvas>().renderMode = RenderMode.WorldSpace;
                RectTransform area = canvasObject.GetComponent<RectTransform>();
                area.sizeDelta = new Vector2(width, height);
                GameObject copy = Object.Instantiate(source, area, false);
                copy.SetActive(true);
                Canvas.ForceUpdateCanvases();

                Bounds bounds = RectTransformUtility.CalculateRelativeRectTransformBounds(area, copy.transform);
                Assert.That(bounds.min.x, Is.GreaterThanOrEqualTo(-width * 0.5f + 15.9f));
                Assert.That(bounds.max.x, Is.LessThanOrEqualTo(width * 0.5f - 15.9f));
                Assert.That(bounds.max.y, Is.LessThanOrEqualTo(height * 0.5f - 99.9f));
                Assert.That(bounds.min.y, Is.GreaterThan(-height * 0.5f));
                Text label = copy.GetComponentInChildren<Text>();
                Assert.That(label.cachedTextGenerator.Populate(label.text,
                    label.GetGenerationSettings(label.rectTransform.rect.size)), Is.True);
                Assert.That(label.cachedTextGenerator.lineCount, Is.EqualTo(2), "Both message lines must fit without clipping.");
                Assert.That(copy.GetComponentsInChildren<Graphic>().All(value => !value.raycastTarget), Is.True);
            }
            finally
            {
                Object.DestroyImmediate(canvasObject);
            }
        }

        private static void AssertReference(Component component, string property, Object expected)
        {
            Assert.That(expected, Is.Not.Null);
            Assert.That(new SerializedObject(component).FindProperty(property).objectReferenceValue, Is.SameAs(expected), property);
        }

        private static void ClearReference(Component component, string property)
        {
            SerializedObject data = new SerializedObject(component);
            data.FindProperty(property).objectReferenceValue = null;
            data.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}
