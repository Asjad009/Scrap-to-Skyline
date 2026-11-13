using UnityEngine;

namespace Studio.Runtime.Camera
{
    public sealed class FollowCameraRig : MonoBehaviour
    {
        [SerializeField] private Transform _target;
        [SerializeField] private Vector3 _offset = new Vector3(0f, 16f, -11f);
        [SerializeField] private Vector2 _centerLimits = new Vector2(5f, 4f);
        [SerializeField, Min(0.01f)] private float _followTime = 0.18f;
        private Vector3 _velocity;
        private float _expansionMaxX = float.NegativeInfinity;
        public void SetExpansionLimit(float maxX) { _expansionMaxX = maxX; }
        public void Configure(Transform target) { _target = target; }
        private void LateUpdate()
        {
            if (_target == null) return;
            Vector3 center = new Vector3(Mathf.Clamp(_target.position.x, -_centerLimits.x, Mathf.Max(_centerLimits.x, _expansionMaxX)), 0f,
                Mathf.Clamp(_target.position.z, -_centerLimits.y, _centerLimits.y));
            transform.position = Vector3.SmoothDamp(transform.position, center + _offset, ref _velocity, _followTime);
        }
    }
}
