using UnityEngine;

namespace Studio.Runtime.Collection
{
    public sealed class PickupScanner : MonoBehaviour
    {
        [SerializeField] private CollectService _collector;
        [SerializeField] private float _radius = 0.8f;
        [SerializeField] private float _scanInterval = 0.05f;
        [SerializeField] private LayerMask _pickupMask;
        private readonly Collider[] _hits = new Collider[32];
        private float _nextScan;
        private bool _paced;
        public float CollectionInterval => _scanInterval;
        public void SetCollectionInterval(float seconds)
        {
            _scanInterval = Mathf.Max(.01f, seconds);
            _paced = true;
            _nextScan = Time.time;
        }

        public void Configure(CollectService collector)
        {
            _collector = collector;
        }

        private void Awake()
        {
            if (_pickupMask.value == 0)
            {
                int pickupLayer = LayerMask.NameToLayer("PickupQuery");
                if (pickupLayer >= 0)
                    _pickupMask = 1 << pickupLayer;
                else
                    Debug.LogError("PickupQuery layer is not configured; scanner will remain inactive.", this);
            }
        }

        private void Update()
        {
            if (Time.time < _nextScan || _collector == null)
                return;
            if (_pickupMask.value == 0)
                return;
            _nextScan = Time.time + _scanInterval;
            int hitCount = Physics.OverlapSphereNonAlloc(transform.position, _radius, _hits, _pickupMask);
            for (int i = 0; i < hitCount; i++)
            {
                MaterialPickup pickup = _hits[i].GetComponentInParent<MaterialPickup>();
                if (pickup != null && _collector.TryCollect(pickup).Accepted && _paced)
                    break; // One accepted item per interval makes collection speed an actual upgrade.
            }
        }
    }
}
