using System.Collections;
using Games.ScrapToSkyline.Composition;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace Games.ScrapToSkyline.Tests
{
    public sealed class BootstrapTests
    {
        [UnityTest]
        public IEnumerator BootstrapLoadsYardAndSurvivesRepeatedStartup()
        {
            yield return SceneManager.LoadSceneAsync("Bootstrap");
            yield return WaitForYard();

            GameBootstrap original = Object.FindAnyObjectByType<GameBootstrap>();
            Assert.That(original, Is.Not.Null);
            Assert.That(original.IsYardReady, Is.True);
            Assert.That(Application.targetFrameRate, Is.EqualTo(60).Or.EqualTo(30));
            Assert.That(SceneManager.GetActiveScene().GetRootGameObjects().Length, Is.GreaterThan(0));

            yield return SceneManager.LoadSceneAsync("Bootstrap");
            yield return WaitForYard();

            GameBootstrap[] roots = Object.FindObjectsByType<GameBootstrap>();
            Assert.That(roots.Length, Is.EqualTo(1), "Repeated bootstrap must keep exactly one application root.");
            Assert.That(roots[0], Is.SameAs(original));
            Assert.That(roots[0].IsYardReady, Is.True);
        }

        [UnityTearDown]
        public IEnumerator TearDown()
        {
            foreach (GameBootstrap root in Object.FindObjectsByType<GameBootstrap>())
                Object.Destroy(root.gameObject);
            yield return null;
        }

        private static IEnumerator WaitForYard()
        {
            float deadline = Time.realtimeSinceStartup + 15f;
            while (SceneManager.GetActiveScene().name != "Yard_001" && Time.realtimeSinceStartup < deadline)
                yield return null;
            yield return null;
            Assert.That(SceneManager.GetActiveScene().name, Is.EqualTo("Yard_001"), "Bootstrap did not enter the yard within 15 seconds.");
        }
    }
}
