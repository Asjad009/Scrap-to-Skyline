using NUnit.Framework;
using Studio.Core.Inventory;
using System;

namespace Studio.Core.Tests
{
    public sealed class InventoryModelTests
    {
        [Test]
        public void CapacityUpgradePreservesCargoAndRejectsDestructiveShrink()
        {
            var inventory = new InventoryModel();
            inventory.TryAdd(MaterialType.Wood, 12);
            inventory.SetCapacity(15);
            Assert.That(inventory.Wood, Is.EqualTo(12));
            Assert.That(inventory.TryAdd(MaterialType.Metal, 3).Accepted, Is.True);
            Assert.Throws<ArgumentOutOfRangeException>(() => inventory.SetCapacity(12));
            Assert.That(inventory.Capacity, Is.EqualTo(15));
            Assert.That(inventory.Total, Is.EqualTo(15));
        }

        [Test]
        public void AddsWoodAndMetalWithoutExceedingCapacity()
        {
            var inventory = new InventoryModel();

            for (int i = 0; i < 8; i++)
                Assert.That(inventory.TryAdd(MaterialType.Wood).Accepted, Is.True);
            for (int i = 0; i < 4; i++)
                Assert.That(inventory.TryAdd(MaterialType.Metal).Accepted, Is.True);

            Assert.That(inventory.Total, Is.EqualTo(12));
            Assert.That(inventory.Wood, Is.EqualTo(8));
            Assert.That(inventory.Metal, Is.EqualTo(4));
            Assert.That(inventory.TryAdd(MaterialType.Wood).Accepted, Is.False);
            Assert.That(inventory.Total, Is.EqualTo(12));
        }

        [Test]
        public void RejectsInvalidAmountsAndMissingMaterial()
        {
            var inventory = new InventoryModel();

            Assert.That(inventory.TryAdd(MaterialType.Wood, 0).Accepted, Is.False);
            Assert.That(inventory.TryRemove(MaterialType.Metal).Accepted, Is.False);
            Assert.That(inventory.TryRemove(MaterialType.Wood, -1).Accepted, Is.False);
            Assert.That(inventory.Total, Is.Zero);
        }

        [Test]
        public void ReturnAllClearsHeldMaterials()
        {
            var inventory = new InventoryModel();
            inventory.TryAdd(MaterialType.Wood, 5);
            inventory.TryAdd(MaterialType.Metal, 3);

            InventoryChange result = inventory.ReturnAll();

            Assert.That(result.Accepted, Is.True);
            Assert.That(result.Amount, Is.EqualTo(8));
            Assert.That(inventory.Total, Is.Zero);
        }

        [Test]
        public void UnsupportedMaterialIsRejected()
        {
            var inventory = new InventoryModel();

            InventoryChange result = inventory.TryAdd((MaterialType)99);

            Assert.That(result.Accepted, Is.False);
            Assert.That(inventory.Total, Is.Zero);
            Assert.Throws<ArgumentOutOfRangeException>(() => inventory.Count((MaterialType)99));
        }

        [TestCase(MaterialType.Wood, 0)]
        [TestCase(MaterialType.Wood, 1)]
        [TestCase(MaterialType.Wood, 12)]
        [TestCase(MaterialType.Metal, 1)]
        public void OversizedAdditionIsRejectedWithoutChangingCounts(MaterialType material, int initialWood)
        {
            var inventory = new InventoryModel();
            if (initialWood > 0)
                inventory.TryAdd(MaterialType.Wood, initialWood);

            InventoryChange result = inventory.TryAdd(material, int.MaxValue);

            Assert.That(result.Accepted, Is.False);
            Assert.That(result.Amount, Is.Zero);
            Assert.That(inventory.Capacity, Is.EqualTo(12));
            Assert.That(inventory.Wood, Is.EqualTo(initialWood));
            Assert.That(inventory.Metal, Is.Zero);
            Assert.That(inventory.Total, Is.EqualTo(initialWood));
        }

        [Test]
        public void RejectedOversizedAdditionStillAllowsExactlyTheRemainingCapacity()
        {
            var inventory = new InventoryModel();
            inventory.TryAdd(MaterialType.Wood, 5);

            Assert.That(inventory.TryAdd(MaterialType.Metal, int.MaxValue).Accepted, Is.False);
            Assert.That(inventory.TryAdd(MaterialType.Metal, 7).Accepted, Is.True);
            Assert.That(inventory.TryAdd(MaterialType.Wood).Accepted, Is.False);
            Assert.That(inventory.Wood, Is.EqualTo(5));
            Assert.That(inventory.Metal, Is.EqualTo(7));
            Assert.That(inventory.Total, Is.EqualTo(12));
        }
    }
}
