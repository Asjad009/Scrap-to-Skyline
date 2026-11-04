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
            // Bootstrap tests can leave the authored yard loaded. Keep isolated
            // pickups outside its scanner instead of letting it consume fixtures.
            _root.transform.position = new Vector3(100f, 0f, 100f);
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
            supplyObject.transform.position = _root.transform.position;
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
            Assert.That(supplyObject.GetComponentInChildren<MaterialPickup>(), Is.SameAs(first));
            yield return null;
        }

        [UnityTest]
        public IEnumerator ScannerCollectsNearbyPickup()
        {
            GameObject player = new GameObject("ScannerPlayer");
            player.transform.position = _root.transform.position;
            _created.Add(player);
            PickupScanner scanner = player.AddComponent<PickupScanner>();
            scanner.Configure(_collector);
            GameObject pickupObject = CreatePickupObject();
            pickupObject.layer = LayerMask.NameToLayer("PickupQuery");
            pickupObject.transform.position = player.transform.position;
            MaterialPickup pickup = pickupObject.AddComponent<MaterialPickup>();
            pickup.Configure(MaterialType.Metal, null);
            GameObject ignoredObject = CreatePickupObject();
            ignoredObject.transform.position = player.transform.position;
            MaterialPickup ignoredPickup = ignoredObject.AddComponent<MaterialPickup>();
            ignoredPickup.Configure(MaterialType.Wood, null);
            Physics.SyncTransforms();

            yield return new WaitForSeconds(0.08f);

            Assert.That(_collector.Inventory.Metal, Is.EqualTo(1));
            Assert.That(pickup.gameObject.activeSelf, Is.False);
            Assert.That(ignoredPickup.gameObject.activeSelf, Is.True);
        }

        [UnityTest]
        public IEnumerator FullCartFeedbackIsRateLimited()
        {
            var feedbackObject = new GameObject("FullCartFeedback");
            _created.Add(feedbackObject);
            FullCartFeedback feedback = feedbackObject.AddComponent<FullCartFeedback>();
            _collector.Configure(feedback);
            _collector.Inventory.TryAdd(MaterialType.Wood, 12);
            MaterialPickup first = CreatePickupObject().AddComponent<MaterialPickup>();
            first.Configure(MaterialType.Wood, null);
            MaterialPickup second = CreatePickupObject().AddComponent<MaterialPickup>();
            second.Configure(MaterialType.Wood, null);

            _collector.TryCollect(first);
            _collector.TryCollect(second);

            Assert.That(feedback.ReportCount, Is.EqualTo(1));
            yield return null;
        }

        [UnityTest]
        public IEnumerator StackShrinksAfterInventoryReturn()
        {
            GameObject stackObject = new GameObject("HeldMaterialStack");
            _created.Add(stackObject);
            InventoryStackPresenter presenter = _root.AddComponent<InventoryStackPresenter>();
            presenter.Configure(_collector, stackObject.transform);

            _collector.Inventory.TryAdd(MaterialType.Wood, 3);
            yield return null;
            Assert.That(stackObject.transform.childCount, Is.EqualTo(3));

            _collector.Inventory.ReturnAll();
            yield return null;
            yield return null; // Refresh schedules Destroy; Unity removes visuals at frame end.
            Assert.That(stackObject.transform.childCount, Is.Zero);
        }

        [UnityTearDown]
        public IEnumerator TearDown()
        {
            foreach (GameObject value in _created)
                if (value != null)
                    Object.Destroy(value);
            Object.Destroy(_root);
            yield return null;
            _created.Clear();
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
