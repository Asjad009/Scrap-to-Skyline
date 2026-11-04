using UnityEngine;

namespace Studio.Runtime.Collection
{
    public sealed class FullCartFeedback : MonoBehaviour
    {
        [SerializeField, Min(0.1f)] private float _cooldownSeconds = 0.75f;
        private float _nextAllowed;
        public int ReportCount { get; private set; }

        public void ReportFull()
        {
            if (Time.unscaledTime < _nextAllowed)
                return;
            _nextAllowed = Time.unscaledTime + _cooldownSeconds;
            ReportCount++;
            Debug.Log("STS_CART_FULL: return to the pad before collecting more material.", this);
        }
    }
}
