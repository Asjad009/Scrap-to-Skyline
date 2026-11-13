using Studio.Runtime.Collection;
using UnityEngine;

namespace Games.ScrapToSkyline.Gameplay
{
    public sealed class ReturnPad : MonoBehaviour
    {
        [SerializeField] private CollectService _collector;
        [SerializeField] private float _radius = 1.4f;
        [SerializeField] private Transform _player;
        private bool _inside;

        public void Configure(CollectService collector, Transform player)
        {
            _collector = collector;
            _player = player;
        }

        public bool TryReturn()
        {
            if (_collector == null || _collector.CargoLocked || _collector.Inventory.Total == 0)
                return false;
            _collector.Inventory.ReturnAll();
            return true;
        }

        private void Update()
        {
            if (_collector == null || _player == null)
                return;
            bool inside = Vector3.Distance(_player.position, transform.position) <= _radius;
            if (inside && _collector.CargoLocked)
                return;
            if (inside && !_inside && TryReturn())
            {
                Debug.Log("STS_RETURN_COMPLETE: held material returned without charge.", this);
            }
            _inside = inside;
        }
    }
}
