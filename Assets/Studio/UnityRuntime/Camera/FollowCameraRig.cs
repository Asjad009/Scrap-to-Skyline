using UnityEngine;

namespace Studio.Runtime.Camera
{
    public sealed class FollowCameraRig : MonoBehaviour
    {
        [SerializeField] private Transform _target;
        [SerializeField] private Vector3 _offset = new Vector3(0f, 16f, -11f);
        [SerializeField] private Vector2 _centerLimits = new Vector2(5f, 4f);
        [SerializeField, Min(0.01f)] private float _followTime = 0.18f;
        [SerializeField, Min(0f)] private float _lookAhead = 1.1f;
        [SerializeField, Min(0.01f)] private float _lookAheadTime = 0.45f;
        private Vector3 _velocity;
        private Vector3 _lastTarget, _ahead, _aheadVelocity;
        private bool _hasTarget;
        private float _expansionMaxX = float.NegativeInfinity;
        public void SetExpansionLimit(float maxX) { _expansionMaxX = maxX; }
        public void Configure(Transform target) { _target = target; }
        private void LateUpdate()
        {
            if (_target == null) return;
            // Gentle look-ahead in the travel direction (smoothed, no shake, ignores teleports).
            Vector3 targetPosition = _target.position;
            float dt = Time.deltaTime;
            if (_hasTarget && dt > 0f)
            {
                Vector3 move = targetPosition - _lastTarget; move.y = 0f;
                Vector3 desired = move.sqrMagnitude > 4f ? Vector3.zero : Vector3.ClampMagnitude(move / dt / 6f, 1f) * _lookAhead;
                _ahead = Vector3.SmoothDamp(_ahead, desired, ref _aheadVelocity, _lookAheadTime);
            }
            _lastTarget = targetPosition; _hasTarget = true;
            Vector3 focus = targetPosition + _ahead;
            Vector3 center = new Vector3(Mathf.Clamp(focus.x, -_centerLimits.x, Mathf.Max(_centerLimits.x, _expansionMaxX)), 0f,
                Mathf.Clamp(focus.z, -_centerLimits.y, _centerLimits.y));
            transform.position = Vector3.SmoothDamp(transform.position, center + _offset, ref _velocity, _followTime);
        }
    }
}
