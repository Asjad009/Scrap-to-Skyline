using System;

namespace Studio.Core.Inventory
{
    public sealed class InventoryModel
    {
        public const int DefaultCapacity = 12;

        private readonly int[] _counts = new int[3];

        public InventoryModel(int capacity = DefaultCapacity)
        {
            if (capacity <= 0)
                throw new ArgumentOutOfRangeException(nameof(capacity));
            Capacity = capacity;
        }

        public int Capacity { get; }
        public int Total => _counts[0] + _counts[1] + _counts[2];
        public int Wood => Count(MaterialType.Wood);
        public int Metal => Count(MaterialType.Metal);

        public int Count(MaterialType material)
        {
            return _counts[(int)material];
        }

        public InventoryChange TryAdd(MaterialType material, int amount = 1)
        {
            if (amount <= 0)
                return new InventoryChange(false, 0, "Amount must be positive.");
            if (Total + amount > Capacity)
                return new InventoryChange(false, 0, "Inventory capacity is full.");

            _counts[(int)material] += amount;
            return new InventoryChange(true, amount, string.Empty);
        }

        public InventoryChange TryRemove(MaterialType material, int amount = 1)
        {
            if (amount <= 0)
                return new InventoryChange(false, 0, "Amount must be positive.");
            if (Count(material) < amount)
                return new InventoryChange(false, 0, "Inventory does not contain enough material.");

            _counts[(int)material] -= amount;
            return new InventoryChange(true, amount, string.Empty);
        }

        public InventoryChange ReturnAll()
        {
            int returned = Total;
            _counts[(int)MaterialType.Wood] = 0;
            _counts[(int)MaterialType.Metal] = 0;
            return new InventoryChange(true, returned, string.Empty);
        }
    }
}
