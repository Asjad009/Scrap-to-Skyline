using Games.ScrapToSkyline.Editor;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Games.ScrapToSkyline.EditorTests
{
    public sealed class M2aSceneIntegrationTests
    {
        [Test]
        public void ProjectSetupWiresM2aIntoYard()
        {
            ProjectSetup.Configure();
            Scene scene = EditorSceneManager.OpenScene(ProjectSetup.YardPath);
            GameObject root = GameObject.Find("M2aBlockout");

            Assert.That(scene.IsValid, Is.True);
            Assert.That(root, Is.Not.Null);
            Assert.That(root.GetComponent<Studio.Runtime.Collection.CollectService>(), Is.Not.Null);
            Assert.That(GameObject.Find("WoodSupply"), Is.Not.Null);
            Assert.That(GameObject.Find("MetalSupply"), Is.Not.Null);
            Assert.That(GameObject.Find("ReturnPad"), Is.Not.Null);
        }
    }
}
