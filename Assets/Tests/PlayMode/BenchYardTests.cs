using System;
using System.Collections;
using System.IO;
using Games.ScrapToSkyline.Composition;
using Games.ScrapToSkyline.Gameplay;
using NUnit.Framework;
using Studio.Core.Inventory;
using Studio.Runtime.Collection;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace Games.ScrapToSkyline.Tests
{
    public sealed class BenchYardTests
    {
        [UnityTest]
        public IEnumerator SixWoodBuildsBenchAndContinueSurvivesYardReload()
        {
            string directory = Path.Combine(Path.GetTempPath(), "STSBenchYard-" + Guid.NewGuid().ToString("N"));
            void ConfigureSave(Scene scene, LoadSceneMode mode)
            {
                Object.FindAnyObjectByType<BenchObjective>().SaveDirectory = directory;
            }

            SceneManager.sceneLoaded += ConfigureSave;
            try
            {
                yield return SceneManager.LoadSceneAsync("Yard_001");
                yield return null;
                Object.FindAnyObjectByType<YardControls>().SetPaused(false);
                var player = GameObject.Find("WorkerCart").GetComponent<CharacterController>();
                player.enabled = false;
                player.transform.position = GameObject.Find("Bench delivery pad").transform.position;
                player.enabled = true;
                var inventory = GameObject.Find("M2aBlockout").GetComponent<CollectService>().Inventory;
                Assert.That(inventory.Total, Is.Zero, "Starting the yard must not collect remote pickups.");
                Assert.That(inventory.TryAdd(MaterialType.Wood, 8).Accepted, Is.True);
                Assert.That(inventory.TryAdd(MaterialType.Metal, 4).Accepted, Is.True);
                yield return WaitFor(() => GameObject.Find("Completed bench") != null);
                Assert.That(inventory.Wood, Is.EqualTo(2));
                Assert.That(inventory.Metal, Is.EqualTo(4));

                yield return SceneManager.LoadSceneAsync("Yard_001");
                yield return null;
                Object.FindAnyObjectByType<YardControls>().SetPaused(false);
                Assert.That(GameObject.Find("Completed bench"), Is.Not.Null);
                Assert.That(GameObject.Find("M2aBlockout").GetComponent<CollectService>().Inventory.Total, Is.EqualTo(6));
                var button = GameObject.Find("Continue bench").GetComponent<Button>();
                button.onClick.Invoke();
                button.onClick.Invoke();
                yield return WaitFor(() => !button.gameObject.activeSelf);

                yield return SceneManager.LoadSceneAsync("Yard_001");
                yield return null;
                Assert.That(GameObject.Find("Completed bench"), Is.Not.Null);
                Assert.That(GameObject.Find("Continue bench"), Is.Null);
                Assert.That(GameObject.Find("M2aBlockout").GetComponent<CollectService>().Inventory.Total, Is.Zero);
            }
            finally
            {
                SceneManager.sceneLoaded -= ConfigureSave;
                var objective = Object.FindAnyObjectByType<BenchObjective>();
                if (objective != null)
                    Object.DestroyImmediate(objective);
                if (Directory.Exists(directory))
                {
                    Directory.Delete(directory, true);
                }
            }
        }

        private static IEnumerator WaitFor(Func<bool> ready)
        {
            float timeout = Time.realtimeSinceStartup + 8f;
            while (!ready() && Time.realtimeSinceStartup < timeout)
                yield return null;
            Assert.That(ready(), Is.True, "Bench save did not publish before the test timeout.");
        }
    }
}
