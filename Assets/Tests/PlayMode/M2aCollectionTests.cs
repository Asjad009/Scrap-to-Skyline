using System.Collections;
using Games.ScrapToSkyline.Gameplay;
using NUnit.Framework;
using Studio.Core.Inventory;
using Studio.Runtime.Collection;
using UnityEngine;
using UnityEngine.TestTools;

namespace Games.ScrapToSkyline.Tests
{
    public sealed class M2aCollectionTests
    {
        private GameObject _root;
        private CollectService _collector;
        private readonly System.Collections.Generic.List<GameObject> _created = new System.Collections.Generic.List<GameObject>();

        [UnitySetUp]
        public IEnumerator SetUp()
        {
            _root = new GameObject("M2aTestRoot");
            _collector = _root.AddComponent<CollectService>();
            yield return null;
        }

        [UnityTest]
        public IEnumerator CollectsWoodOnceAndRejectsDuplicateReservation()
        {
            GameObject pickupObject = CreatePickupObject();
            MaterialPickup pickup = pickupObject.AddComponent<MaterialPickup>();
            pickup.Configure(MaterialType.Wood, null);

            Assert.That(_collector.TryCollect(pickup).Accepted, Is.True);
            Assert.That(_collector.Inventory.Wood, Is.EqualTo(1));
            Assert.That(_collector.TryCollect(pickup).Accepted, Is.False);
            Assert.That(_collector.Inventory.Total, Is.EqualTo(1));
            yield return null;
        }

        [UnityTest]
        public IEnumerator CapacityStopsCollectionAtTwelve()
        {
            for (int i = 0; i < 13; i++)
            {
                GameObject pickupObject = CreatePickupObject();
                MaterialPickup pickup = pickupObject.AddComponent<MaterialPickup>();
                pickup.Configure(i < 8 ? MaterialType.Wood : MaterialType.Metal, null);
                _collector.TryCollect(pickup);
            }

            Assert.That(_collector.Inventory.Total, Is.EqualTo(12));
            Assert.That(_collector.Inventory.Wood, Is.EqualTo(8));
            Assert.That(_collector.Inventory.Metal, Is.EqualTo(4));
            yield return null;
        }

        [UnityTest]
        public IEnumerator ReturnPadClearsHeldMaterials()
        {
            GameObject pickupObject = CreatePickupObject();
            MaterialPickup pickup = pickupObject.AddComponent<MaterialPickup>();
            pickup.Configure(MaterialType.Metal, null);
            _collector.TryCollect(pickup);

            ReturnPad pad = _root.AddComponent<ReturnPad>();
            pad.Configure(_collector, _root.transform);
            Assert.That(pad.TryReturn(), Is.True);
            Assert.That(_collector.Inventory.Total, Is.Zero);
            yield return null;
        }

        [UnityTest]
        public IEnumerator SupplyReplenishesByReusingItsPool()
        {
            GameObject supplyObject = new GameObject("WoodSupply");
            _created.Add(supplyObject);
            SupplyZone supply = supplyObject.AddComponent<SupplyZone>();
            supply.Configure(MaterialType.Wood, 2, 0.05f);
            yield return null;

            MaterialPickup first = supplyObject.GetComponentInChildren<MaterialPickup>();
            Assert.That(supply.PoolCount, Is.EqualTo(2));
            first.TryReserve();
            first.Consume();
            Assert.That(supply.ActiveCount, Is.EqualTo(1));
            yield return new WaitForSeconds(0.08f);

            Assert.That(supply.ActiveCount, Is.EqualTo(2));
            Assert.That(supply.PoolCount, Is.EqualTo(2));
            yield return null;
        }

        [UnityTest]
        public IEnumerator ScannerCollectsNearbyPickup()
        {
            GameObject player = new GameObject("ScannerPlayer");
            _created.Add(player);
            PickupScanner scanner = player.AddComponent<PickupScanner>();
            scanner.Configure(_collector);
            GameObject pickupObject = CreatePickupObject();
            pickupObject.layer = LayerMask.NameToLayer("PickupQuery");
            pickupObject.transform.position = player.transform.position;
            MaterialPickup pickup = pickupObject.AddComponent<MaterialPickup>();
            pickup.Configure(MaterialType.Metal, null);

            yield return new WaitForSeconds(0.08f);

            Assert.That(_collector.Inventory.Metal, Is.EqualTo(1));
            Assert.That(pickup.gameObject.activeSelf, Is.False);
        }

        [UnityTest]
        public IEnumerator FullCartFeedbackIsRateLimited()
        {
            var feedbackObject = new GameObject("FullCartFeedback");
            _created.Add(feedbackObject);
            FullCartFeedback feedback = feedbackObject.AddComponent<FullCartFeedback>();
            _collector.Configure(feedback);
            _collector.Inventory.TryAdd(MaterialType.Wood, 12);
            MaterialPickup pickup = CreatePickupObject().AddComponent<MaterialPickup>();
            pickup.Configure(MaterialType.Wood, null);

            _collector.TryCollect(pickup);
            _collector.TryCollect(pickup);

            Assert.That(feedback.ReportCount, Is.EqualTo(1));
            yield return null;
        }

        [UnityTearDown]
        public IEnumerator TearDown()
        {
            foreach (GameObject value in _created)
                if (value != null)
                    Object.Destroy(value);
            Object.Destroy(_root);
            yield return null;
        }

        private GameObject CreatePickupObject()
        {
            GameObject value = GameObject.CreatePrimitive(PrimitiveType.Cube);
            value.transform.SetParent(_root.transform, false);
            _created.Add(value);
            return value;
        }
    }
}
