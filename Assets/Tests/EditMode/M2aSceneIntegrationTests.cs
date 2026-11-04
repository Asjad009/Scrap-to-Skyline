using Games.ScrapToSkyline.Editor;
using Games.ScrapToSkyline.Gameplay;
using NUnit.Framework;
using Studio.Runtime.Collection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Games.ScrapToSkyline.EditorTests
{
    public sealed class M2aSceneIntegrationTests
    {
        [Test]
        public void ProjectSetupWiresAndRepairsM2aIntoYardIdempotently()
        {
            ProjectSetup.Configure();
            ProjectSetup.Configure();
            Scene scene = EditorSceneManager.OpenScene(ProjectSetup.YardPath);
            GameObject root = GameObject.Find("M2aBlockout");
            GameObject player = GameObject.Find("WorkerCart");
            Assert.That(scene.IsValid, Is.True);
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

            EditorSceneManager.CloseScene(scene, true);
            Scene reopened = EditorSceneManager.OpenScene(ProjectSetup.YardPath);
            Assert.That(reopened.IsValid, Is.True);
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
    }
}
