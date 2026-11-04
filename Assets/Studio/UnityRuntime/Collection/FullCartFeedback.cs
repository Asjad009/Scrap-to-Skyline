using UnityEngine;

namespace Studio.Runtime.Collection
{
    public sealed class FullCartFeedback : MonoBehaviour
    {
        [SerializeField, Min(0.1f)] private float _cooldownSeconds = 0.75f;
        [SerializeField, Min(0.1f)] private float _visibleSeconds = 2f;
        [SerializeField] private CollectService _collector;
        [SerializeField] private GameObject _notification;
        private float _nextAllowed;
        private float _hideAt;
        public int ReportCount { get; private set; }

        public void Configure(CollectService collector, GameObject notification)
        {
            _collector = collector;
            _notification = notification;
            HideNotification();
        }

        private void Awake() { HideNotification(); }
        private void OnDisable() { HideNotification(); }

        private void Update()
        {
            if (_notification == null || !_notification.activeSelf)
                return;
            var inventory = _collector != null ? _collector.Inventory : null;
            if (Time.unscaledTime >= _hideAt || (inventory != null && inventory.Total < inventory.Capacity))
                HideNotification();
        }

        public void ReportFull()
        {
            float now = Time.unscaledTime;
            if (now < _nextAllowed)
                return;
            _nextAllowed = now + _cooldownSeconds;
            ReportCount++;
            _hideAt = now + _visibleSeconds;
            if (_notification != null && !_notification.activeSelf)
                _notification.SetActive(true);
            Debug.Log("STS_CART_FULL: return to the pad before collecting more material.", this);
        }

        private void HideNotification()
        {
            if (_notification != null && _notification.activeSelf)
                _notification.SetActive(false);
        }
    }
}
