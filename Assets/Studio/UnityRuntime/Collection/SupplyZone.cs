using System.Collections;
using System.Collections.Generic;
using Studio.Core.Inventory;
using UnityEngine;

namespace Studio.Runtime.Collection
{
    public sealed class SupplyZone : MonoBehaviour
    {
        [SerializeField] private MaterialType _material = MaterialType.Wood;
        [SerializeField, Min(1)] private int _startingCount = 6;
        [SerializeField, Min(0.1f)] private float _respawnSeconds = 2f;
        [SerializeField] private Transform _pickupParent;
        [SerializeField] private MaterialPickup _pickupPrefab;
        [SerializeField] private float _spacing = 0.7f;
        private readonly List<MaterialPickup> _pickups = new List<MaterialPickup>();
        private int _pendingRespawns;

        public int ActiveCount { get; private set; }
        public MaterialType Material => _material;

        private void Start()
        {
            EnsureParent();
            for (int i = 0; i < _startingCount; i++)
                SpawnPickup(i);
        }

        public void Configure(MaterialType material, int startingCount, float respawnSeconds, MaterialPickup prefab = null)
        {
            _material = material;
            _startingCount = startingCount;
            _respawnSeconds = respawnSeconds;
            _pickupPrefab = prefab;
        }

        public void NotifyCollected(MaterialPickup pickup)
        {
            ActiveCount = Mathf.Max(0, ActiveCount - 1);
            _pendingRespawns++;
            StartCoroutine(RespawnAfterDelay());
        }

        private IEnumerator RespawnAfterDelay()
        {
            yield return new WaitForSeconds(_respawnSeconds);
            if (_pendingRespawns <= 0)
                yield break;
            _pendingRespawns--;
            SpawnPickup(_pickups.Count);
        }

        private void SpawnPickup(int index)
        {
            EnsureParent();
            MaterialPickup pickup = _pickupPrefab != null
                ? Instantiate(_pickupPrefab, _pickupParent)
                : CreatePickup();
            pickup.transform.localPosition = new Vector3((index % 3 - 1) * _spacing, 0.25f, index / 3 * _spacing);
            pickup.Configure(_material, this);
            _pickups.Add(pickup);
            ActiveCount++;
        }

        private MaterialPickup CreatePickup()
        {
            GameObject value = GameObject.CreatePrimitive(PrimitiveType.Cube);
            value.name = _material + "Pickup";
            value.layer = LayerMask.NameToLayer("PickupQuery");
            value.transform.SetParent(_pickupParent, false);
            value.transform.localScale = new Vector3(0.45f, 0.25f, 0.7f);
            return value.AddComponent<MaterialPickup>();
        }

        private void EnsureParent()
        {
            if (_pickupParent == null)
                _pickupParent = transform;
        }
    }
}
