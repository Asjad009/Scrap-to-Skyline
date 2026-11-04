using Studio.Runtime.Input;
using UnityEngine;

namespace Studio.Runtime.Movement
{
    [RequireComponent(typeof(CharacterController))]
    public sealed class MovementMotor : MonoBehaviour
    {
        [SerializeField] private PointerInputAdapter _input;
        [SerializeField] private UnityEngine.Camera _camera;
        [SerializeField, Min(0.1f)] private float _speed = 4f;
        [SerializeField, Min(0.1f)] private float _acceleration = 24f;
        private CharacterController _controller;
        private Vector3 _velocity;
        public void Configure(PointerInputAdapter input, UnityEngine.Camera camera) { _input = input; _camera = camera; }
        private void Awake() { _controller = GetComponent<CharacterController>(); }
        private void Update()
        {
            if (_input == null || _camera == null) return;
            if (_input.Suspended || _input.RequiresFreshPress) { _velocity = Vector3.zero; return; }
            Vector3 forward = Vector3.ProjectOnPlane(_camera.transform.forward, Vector3.up).normalized;
            Vector3 right = Vector3.ProjectOnPlane(_camera.transform.right, Vector3.up).normalized;
            Vector2 input = _input.Direction;
            Vector3 wanted = Vector3.ClampMagnitude(right * input.x + forward * input.y, 1f) * _speed;
            // Focus/pause cancellation stops immediately; ordinary release has a short ease-out.
            if (!Application.isFocused && !Application.isBatchMode) _velocity = Vector3.zero;
            else _velocity = Vector3.MoveTowards(_velocity, wanted, _acceleration * Time.deltaTime);
            _controller.Move((_velocity + Vector3.down * 2f) * Time.deltaTime);
            if (_velocity.sqrMagnitude > 0.01f) transform.rotation = Quaternion.LookRotation(_velocity);
        }
    }
}
