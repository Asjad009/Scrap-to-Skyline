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
            foreach (string name in new[] { "M1bBlockout", "WorkerCart", "M2aBlockout", "WoodSupply", "MetalSupply", "ReturnPad", "HeldMaterialStack" })
                Assert.That(objects.Count(value => value.name == name), Is.EqualTo(1), name);

            GameObject root = GameObject.Find("M2aBlockout");
            GameObject player = GameObject.Find("WorkerCart");
            CollectService collector = root.GetComponent<CollectService>();
            Assert.That(collector.Capacity, Is.EqualTo(12));
            AssertReference(collector, "_feedback", root.GetComponent<FullCartFeedback>());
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
                AssertReference(supply, "_pickupParent", supply.transform);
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
