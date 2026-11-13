using UnityEngine;

namespace Studio.Runtime.Movement
{
    // Presentation only: never drives the controller, inventory or save state.
    public sealed class CartWheelVisual : MonoBehaviour
    {
        private Transform _root;
        private Transform[] _wheels;
        private Vector3[] _pivots;
        private Quaternion[] _rest;
        private float[] _angles;
        private float _radius;
        private Vector3 _previousPosition;
        private Quaternion _previousRotation;

        public void Configure(Transform root, Transform[] wheels, float radius)
        {
            _root = root;
            _wheels = wheels;
            _radius = Mathf.Max(0.001f, radius);
            _pivots = new Vector3[wheels.Length];
            _rest = new Quaternion[wheels.Length];
            _angles = new float[wheels.Length];
            for (int i = 0; i < wheels.Length; i++)
            {
                _pivots[i] = root.InverseTransformPoint(wheels[i].position);
                _rest[i] = wheels[i].localRotation;
            }
            RememberPose();
        }

        private void OnEnable() { if (_root != null) RememberPose(); }

        private void LateUpdate()
        {
            if (_root == null) return;
            Vector3 position = _root.position;
            Quaternion rotation = _root.rotation;
            // Ignore load/replay teleports and motion while game time is paused.
            if (Time.timeScale > 0f && Time.deltaTime > 0f && Vector3.Distance(position, _previousPosition) <= Mathf.Max(0.75f, 8f * Time.deltaTime))
            {
                Vector3 forward = Vector3.ProjectOnPlane(
                    rotation * Vector3.forward + _previousRotation * Vector3.forward, Vector3.up).normalized;
                for (int i = 0; i < _wheels.Length; i++)
                {
                    Vector3 prior = _previousPosition + _previousRotation * Vector3.Scale(_pivots[i], _root.lossyScale);
                    float distance = Vector3.Dot(_wheels[i].position - prior, forward);
                    _angles[i] = Mathf.Repeat(_angles[i] + distance / _radius * Mathf.Rad2Deg, 360f);
                    // Parent X keeps mirrored left wheels turning in the same world direction.
                    _wheels[i].localRotation = Quaternion.AngleAxis(_angles[i], Vector3.right) * _rest[i];
                }
            }
            RememberPose();
        }

        private void RememberPose()
        {
            _previousPosition = _root.position;
            _previousRotation = _root.rotation;
        }
    }
}
