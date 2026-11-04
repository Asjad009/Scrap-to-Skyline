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
            GameObject pickupObject = GameObject.CreatePrimitive(PrimitiveType.Cube);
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
                GameObject pickupObject = GameObject.CreatePrimitive(PrimitiveType.Cube);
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
            GameObject pickupObject = GameObject.CreatePrimitive(PrimitiveType.Cube);
            MaterialPickup pickup = pickupObject.AddComponent<MaterialPickup>();
            pickup.Configure(MaterialType.Metal, null);
            _collector.TryCollect(pickup);

            ReturnPad pad = _root.AddComponent<ReturnPad>();
            pad.Configure(_collector, _root.transform);
            Assert.That(pad.TryReturn(), Is.True);
            Assert.That(_collector.Inventory.Total, Is.Zero);
            yield return null;
        }

        [UnityTearDown]
        public IEnumerator TearDown()
        {
            Object.Destroy(_root);
            yield return null;
        }
    }
}
