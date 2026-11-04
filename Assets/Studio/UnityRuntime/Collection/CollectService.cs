using Studio.Core.Inventory;
using UnityEngine;

namespace Studio.Runtime.Collection
{
    public sealed class CollectService : MonoBehaviour
    {
        [SerializeField] private int _capacity = InventoryModel.DefaultCapacity;
        [SerializeField] private FullCartFeedback _feedback;
        private InventoryModel _inventory;

        public InventoryModel Inventory => _inventory;
        public int Capacity => _capacity;

        public void Configure(FullCartFeedback feedback)
        {
            _feedback = feedback;
        }

        private void Awake()
        {
            EnsureInventory();
        }

        public InventoryChange TryCollect(MaterialPickup pickup)
        {
            EnsureInventory();
            if (pickup == null || !pickup.TryReserve())
                return new InventoryChange(false, 0, "Pickup is already reserved.");

            InventoryChange result = _inventory.TryAdd(pickup.Material);
            if (!result.Accepted)
            {
                pickup.ReleaseReservation();
                _feedback?.ReportFull();
                return result;
            }

            pickup.Consume();
            return result;
        }

        private void EnsureInventory()
        {
            if (_inventory == null)
                _inventory = new InventoryModel(Mathf.Max(1, _capacity));
        }
    }
}
