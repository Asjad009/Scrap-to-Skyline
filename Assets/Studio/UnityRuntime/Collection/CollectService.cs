using System;
using Studio.Core.Inventory;
using UnityEngine;

namespace Studio.Runtime.Collection
{
    public sealed class CollectService : MonoBehaviour
    {
        [SerializeField] private int _capacity = InventoryModel.DefaultCapacity;
        [SerializeField] private FullCartFeedback _feedback;
        [SerializeField] private PickupFeedback _pickupFeedback;
        private InventoryModel _inventory;

        public event Action<MaterialType> OnMaterialCollected;

        public InventoryModel Inventory
        {
            get
            {
                EnsureInventory();
                return _inventory;
            }
        }
        public bool CargoLocked { get; set; }
        public int Capacity => _capacity;
        public PickupFeedback PickupFeedback => _pickupFeedback;

        public void SetCapacity(int capacity)
        {
            EnsureInventory();
            _inventory.SetCapacity(capacity);
            _capacity = capacity;
        }

        public void Configure(FullCartFeedback feedback)
        {
            _feedback = feedback;
        }

        public void Configure(FullCartFeedback feedback, PickupFeedback pickupFeedback)
        {
            _feedback = feedback;
            _pickupFeedback = pickupFeedback;
        }

        private void Awake()
        {
            EnsureInventory();
        }

        public InventoryChange TryCollect(MaterialPickup pickup)
        {
            EnsureInventory();
            if (CargoLocked)
                return new InventoryChange(false, 0, "Cargo save is pending.");
            if (pickup == null || !pickup.TryReserve())
                return new InventoryChange(false, 0, "Pickup is already reserved.");

            InventoryChange result = _inventory.TryAdd(pickup.Material);
            if (!result.Accepted)
            {
                pickup.ReleaseReservation();
                _feedback?.ReportFull();
                return result;
            }

            Vector3 pickupPos = pickup.transform.position;
            pickup.Consume();
            _pickupFeedback?.ReportAccepted(pickup.Material, pickupPos);
            OnMaterialCollected?.Invoke(pickup.Material);
            return result;
        }

        private void EnsureInventory()
        {
            if (_inventory == null)
                _inventory = new InventoryModel(Mathf.Max(1, _capacity));
        }
    }
}
