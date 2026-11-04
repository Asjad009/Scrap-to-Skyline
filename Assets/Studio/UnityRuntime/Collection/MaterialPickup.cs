using UnityEngine;
using Studio.Core.Inventory;

namespace Studio.Runtime.Collection
{
    public sealed class MaterialPickup : MonoBehaviour
    {
        [SerializeField] private MaterialType _material;
        private SupplyZone _source;
        private bool _reserved;

        public MaterialType Material => _material;
        public bool IsReserved => _reserved;

        public void Configure(MaterialType material, SupplyZone source)
        {
            _material = material;
            _source = source;
            _reserved = false;
            gameObject.SetActive(true);
        }

        public bool TryReserve()
        {
            if (_reserved || !isActiveAndEnabled)
                return false;
            _reserved = true;
            return true;
        }

        public void Consume()
        {
            if (!_reserved)
                return;
            _reserved = false;
            gameObject.SetActive(false);
            _source?.NotifyCollected(this);
        }

        public void ReleaseReservation()
        {
            _reserved = false;
        }
    }
}
