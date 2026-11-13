using System.Collections;
using Games.ScrapToSkyline.Composition;
using Games.ScrapToSkyline.Gameplay;
using NUnit.Framework;
using Studio.Core.Inventory;
using Studio.Runtime.Collection;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace Games.ScrapToSkyline.Tests
{
    public sealed class M2aYardTests
    {
        private static void DisableBenchObjective(Scene scene, LoadSceneMode mode)
        {
            var objective = Object.FindAnyObjectByType<BenchObjective>();
            if (objective != null)
                objective.enabled = false;
        }

        [UnityTest]
        public IEnumerator SavedYardCollectsBothMaterialsReusesSuppliesAndReturnsCargo()
        {
            // Isolate the M2a inventory scenario from the player's persistent bench save.
            SceneManager.sceneLoaded += DisableBenchObjective;
            try
            {
                yield return SceneManager.LoadSceneAsync("Yard_001");
            }
            finally
            {
                SceneManager.sceneLoaded -= DisableBenchObjective;
            }
            yield return null;
            Object.FindAnyObjectByType<YardControls>().SetPaused(false);

            CollectService collector = GameObject.Find("M2aBlockout").GetComponent<CollectService>();
            FullCartFeedback feedback = collector.GetComponent<FullCartFeedback>();
            CharacterController player = GameObject.Find("WorkerCart").GetComponent<CharacterController>();
            SupplyZone wood = GameObject.Find("WoodSupply").GetComponent<SupplyZone>();
            SupplyZone metal = GameObject.Find("MetalSupply").GetComponent<SupplyZone>();
            ReturnPad returnPad = GameObject.Find("ReturnPad").GetComponent<ReturnPad>();
            GameObject notification = GameObject.Find("MovementUI").transform.Find("SafeArea/FullCartNotification").gameObject;
            Assert.That(notification.activeSelf, Is.False);
            Assert.That(collector.Inventory.Capacity, Is.EqualTo(12));
            MaterialPickup firstWood = wood.GetComponentInChildren<MaterialPickup>();

            foreach (SupplyZone supply in new[] { wood, metal })
            {
                Assert.That(supply.PoolCount, Is.EqualTo(6));
                AssertVisiblePickups(supply);
                foreach (MaterialPickup pickup in supply.GetComponentsInChildren<MaterialPickup>())
                {
                    Assert.That(pickup.gameObject.layer, Is.EqualTo(LayerMask.NameToLayer("PickupQuery")));
                    Assert.That(pickup.Material, Is.EqualTo(supply.Material));
                    MovePlayer(player, pickup.transform.position);
                    yield return new WaitForSeconds(0.12f);
                    Assert.That(pickup.gameObject.activeSelf, Is.False, "The saved scanner must collect without runtime rewiring.");
                }
            }

            Assert.That(collector.Inventory.Wood, Is.EqualTo(6));
            Assert.That(collector.Inventory.Metal, Is.EqualTo(6));
            Assert.That(collector.Inventory.Total, Is.EqualTo(12));
            Assert.That(player.transform.Find("HeldMaterialStack").childCount, Is.EqualTo(12));
            MovePlayer(player, Vector3.zero);
            yield return new WaitForSeconds(2.2f);
            Assert.That(wood.ActiveCount, Is.EqualTo(6));
            Assert.That(metal.ActiveCount, Is.EqualTo(6));
            Assert.That(wood.PoolCount, Is.EqualTo(6));
            Assert.That(metal.PoolCount, Is.EqualTo(6));
            Assert.That(firstWood.gameObject.activeSelf, Is.True);
            AssertVisiblePickups(wood);
            AssertVisiblePickups(metal);

            int beforeFeedback = feedback.ReportCount;
            MovePlayer(player, firstWood.transform.position);
            yield return new WaitForSeconds(0.2f);
            Assert.That(collector.Inventory.Total, Is.EqualTo(12));
            Assert.That(firstWood.gameObject.activeSelf, Is.True);
            Assert.That(firstWood.IsReserved, Is.False, "A full cart must release the rejected pickup.");
            Assert.That(feedback.ReportCount, Is.EqualTo(beforeFeedback + 1));
            Assert.That(notification.activeInHierarchy, Is.True, "Full-cart rejection must show the saved UI banner.");

            MovePlayer(player, returnPad.transform.position);
            yield return new WaitForSeconds(0.15f);
            Assert.That(collector.Inventory.Total, Is.Zero, "Saved ReturnPad references must clear cargo on entry.");
            Assert.That(player.transform.Find("HeldMaterialStack").childCount, Is.Zero);
            Assert.That(notification.activeSelf, Is.False);

            MovePlayer(player, firstWood.transform.position);
            yield return new WaitForSeconds(0.12f);
            Assert.That(collector.Inventory.Count(MaterialType.Wood), Is.GreaterThan(0));
            Assert.That(collector.Inventory.Wood, Is.EqualTo(wood.PoolCount - wood.ActiveCount),
                "A scanner can collect more than one overlapping pickup; every consumed item must be accounted for.");
            Assert.That(collector.Inventory.Metal, Is.Zero);
            MovePlayer(player, returnPad.transform.position);
            yield return new WaitForSeconds(0.12f);
            Assert.That(collector.Inventory.Total, Is.Zero, "Leaving and re-entering the pad must allow another return.");
        }

        private static void MovePlayer(CharacterController player, Vector3 position)
        {
            player.enabled = false;
            player.transform.position = new Vector3(position.x, 0f, position.z);
            player.enabled = true;
            Physics.SyncTransforms();
        }

        private static void AssertVisiblePickups(SupplyZone supply)
        {
            Bounds baseBounds = supply.GetComponent<Collider>().bounds;
            MaterialPickup[] pickups = supply.GetComponentsInChildren<MaterialPickup>();
            Assert.That(pickups, Has.Length.EqualTo(6));
            foreach (MaterialPickup pickup in pickups)
            {
                Collider collider = pickup.GetComponent<Collider>();
                Assert.That(collider.enabled, Is.True);
                Assert.That(collider.bounds.min.y, Is.GreaterThan(baseBounds.max.y + 0.04f));
                Assert.That(pickup.GetComponentInChildren<Renderer>().bounds.min.y, Is.GreaterThan(baseBounds.max.y + 0.04f));
                Assert.That(Vector3.Distance(collider.bounds.size, new Vector3(0.45f, 0.25f, 0.7f)),
                    Is.LessThan(0.00001f));
            }
        }

        [UnityTearDown]
        public IEnumerator TearDown()
        {
            Time.timeScale = 1f;
            foreach (GameBootstrap root in Object.FindObjectsByType<GameBootstrap>())
                Object.Destroy(root.gameObject);
            yield return null;
        }
    }
}
