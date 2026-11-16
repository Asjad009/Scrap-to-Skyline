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
        // Minimum half-width / half-height (world units) kept visible on the focus plane in any aspect.
        [SerializeField] private Vector2 _framing = new Vector2(6.5f, 10.5f);
        private UnityEngine.Camera _camera;
        private Vector3 _velocity;
        private Vector3 _lastTarget, _ahead, _aheadVelocity;
        private bool _hasTarget;
        private float _expansionMaxX = float.NegativeInfinity;
        public void SetExpansionLimit(float maxX) { _expansionMaxX = maxX; }
        public void Configure(Transform target) { _target = target; }
        public Vector2 Framing => _framing;

        /// <summary>Distance from the focus point to the camera so the framing box fits (perspective only).</summary>
        public float FramingDistance
        {
            get
            {
                var camera = Camera;
                if (camera == null || camera.orthographic) return _offset.magnitude;
                return FramingHalfHeight(camera) / Mathf.Tan(camera.fieldOfView * 0.5f * Mathf.Deg2Rad);
            }
        }

        private UnityEngine.Camera Camera => _camera != null ? _camera : (_camera = GetComponent<UnityEngine.Camera>());
        private float FramingHalfHeight(UnityEngine.Camera camera) => Mathf.Max(_framing.y, _framing.x / Mathf.Max(0.01f, camera.aspect));

        /// <summary>Re-applies framing for the current aspect and snaps onto the target without smoothing.</summary>
        public void SnapToTarget()
        {
            if (_target == null) return;
            _velocity = Vector3.zero;
            transform.position = Center(_target.position + _ahead) + Offset();
        }

        private Vector3 Offset()
        {
            var camera = Camera;
            if (camera == null) return _offset;
            if (camera.orthographic)
            {
                camera.orthographicSize = FramingHalfHeight(camera);
                return _offset;
            }
            // Perspective: the focus point sits on the view axis at the distance where the framing box fits.
            return -transform.forward * FramingDistance;
        }

        private Vector3 Center(Vector3 focus) => new Vector3(
            Mathf.Clamp(focus.x, -_centerLimits.x, Mathf.Max(_centerLimits.x, _expansionMaxX)), 0f,
            Mathf.Clamp(focus.z, -_centerLimits.y, _centerLimits.y));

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
            transform.position = Vector3.SmoothDamp(transform.position, Center(targetPosition + _ahead) + Offset(), ref _velocity, _followTime);
        }
    }
}
