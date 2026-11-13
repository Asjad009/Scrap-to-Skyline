using System.Collections;
using Games.ScrapToSkyline.Gameplay;
using NUnit.Framework;
using Studio.Core.Inventory;
using Studio.Runtime.Collection;
using UnityEngine;
using UnityEngine.SceneManagement;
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
        public IEnumerator AcceptedPickupFeedbackDistinguishesMaterialsAndIgnoresFullCartRejection()
        {
            var feedbackObject = new GameObject("PickupFeedback");
            _created.Add(feedbackObject);
            PickupFeedback pickupFeedback = feedbackObject.AddComponent<PickupFeedback>();
            var stackObject = new GameObject("HeldMaterialStack");
            _created.Add(stackObject);
            InventoryStackPresenter presenter = _root.AddComponent<InventoryStackPresenter>();
            presenter.Configure(_collector, stackObject.transform);
            pickupFeedback.Configure(presenter);
            _collector.Configure(_root.GetComponent<FullCartFeedback>(), pickupFeedback);

            MaterialPickup wood = CreatePickupObject().AddComponent<MaterialPickup>();
            wood.Configure(MaterialType.Wood, null);
            Assert.That(_collector.TryCollect(wood).Accepted, Is.True);
            Assert.That(pickupFeedback.AcceptedCueCount, Is.EqualTo(1));
            Assert.That(pickupFeedback.LastAcceptedMaterial, Is.EqualTo(MaterialType.Wood));
            Assert.That(presenter.PickupCueMaterial, Is.EqualTo(MaterialType.Wood));
            Assert.That(presenter.IsPickupCueActive, Is.True);

            yield return null;

            MaterialPickup metal = CreatePickupObject().AddComponent<MaterialPickup>();
            metal.Configure(MaterialType.Metal, null);
            Assert.That(_collector.TryCollect(metal).Accepted, Is.True);
            Assert.That(pickupFeedback.AcceptedCueCount, Is.EqualTo(2));
            Assert.That(pickupFeedback.LastAcceptedMaterial, Is.EqualTo(MaterialType.Metal));
            Assert.That(presenter.PickupCueMaterial, Is.EqualTo(MaterialType.Metal));

            _collector.Inventory.TryAdd(MaterialType.Wood, 10);
            MaterialPickup rejected = CreatePickupObject().AddComponent<MaterialPickup>();
            rejected.Configure(MaterialType.Wood, null);
            Assert.That(_collector.TryCollect(rejected).Accepted, Is.False);
            Assert.That(pickupFeedback.AcceptedCueCount, Is.EqualTo(2));
        }

        [UnityTest]
        public IEnumerator Yard001PickupFeedbackDemoShowsWoodMetalAndFullCartRejection()
        {
            yield return SceneManager.LoadSceneAsync("Yard_001", LoadSceneMode.Single);
            yield return null;

            CollectService collector = Object.FindFirstObjectByType<CollectService>();
            PickupFeedback pickupFeedback = Object.FindFirstObjectByType<PickupFeedback>();
            FullCartFeedback fullCartFeedback = Object.FindFirstObjectByType<FullCartFeedback>();
            SupplyZone woodSupply = FindSupply(MaterialType.Wood);
            SupplyZone metalSupply = FindSupply(MaterialType.Metal);
            Assert.That(collector, Is.Not.Null);
            Assert.That(pickupFeedback, Is.Not.Null);
            Assert.That(woodSupply, Is.Not.Null);
            Assert.That(metalSupply, Is.Not.Null);

            collector.Inventory.ReturnAll();
            MaterialPickup wood = woodSupply.GetComponentInChildren<MaterialPickup>();
            MaterialPickup metal = metalSupply.GetComponentInChildren<MaterialPickup>();
            Assert.That(collector.TryCollect(wood).Accepted, Is.True);
            Assert.That(pickupFeedback.LastAcceptedMaterial, Is.EqualTo(MaterialType.Wood));
            Assert.That(collector.TryCollect(metal).Accepted, Is.True);
            Assert.That(pickupFeedback.LastAcceptedMaterial, Is.EqualTo(MaterialType.Metal));

            collector.Inventory.TryAdd(MaterialType.Wood, 10);
            MaterialPickup rejected = metalSupply.GetComponentInChildren<MaterialPickup>();
            Assert.That(collector.TryCollect(rejected).Accepted, Is.False);
            Assert.That(pickupFeedback.AcceptedCueCount, Is.EqualTo(2));
            Assert.That(fullCartFeedback.ReportCount, Is.EqualTo(1));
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

        [UnityTest]
        public IEnumerator FullCartNotificationReusesItsObjectExpiresWhilePausedAndClearsOnReturn()
        {
            GameObject notification = new GameObject("FullCartNotification");
            notification.transform.SetParent(_root.transform, false);
            FullCartFeedback feedback = _root.AddComponent<FullCartFeedback>();
            feedback.Configure(_collector, notification);
            _collector.Inventory.TryAdd(MaterialType.Wood, 12);
            int objectCount = _root.GetComponentsInChildren<Transform>(true).Length;

            Assert.That(notification.activeSelf, Is.False);
            feedback.ReportFull();
            for (int i = 0; i < 10; i++)
                feedback.ReportFull();
            Assert.That(notification.activeSelf, Is.True);
            Assert.That(feedback.ReportCount, Is.EqualTo(1));

            Time.timeScale = 0f;
            yield return new WaitForSecondsRealtime(2.1f);
            Assert.That(notification.activeSelf, Is.False, "Notification expiry must not get stuck on pause.");
            feedback.ReportFull();
            Assert.That(notification.activeSelf, Is.True);
            Assert.That(feedback.ReportCount, Is.EqualTo(2));
            _collector.Inventory.ReturnAll();
            yield return null;
            yield return null;
            Assert.That(notification.activeSelf, Is.False, "Returning cargo must dismiss stale full-cart feedback.");
            Assert.That(_root.GetComponentsInChildren<Transform>(true), Has.Length.EqualTo(objectCount));
        }

        [UnityTearDown]
        public IEnumerator TearDown()
        {
            foreach (GameObject value in _created)
                if (value != null)
                    Object.Destroy(value);
            Object.Destroy(_root);
            Time.timeScale = 1f;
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

        private static SupplyZone FindSupply(MaterialType material)
        {
            foreach (SupplyZone supply in Object.FindObjectsByType<SupplyZone>(FindObjectsSortMode.None))
                if (supply.Material == material)
                    return supply;
            return null;
        }
    }
}
