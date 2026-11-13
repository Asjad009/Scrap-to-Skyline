using Studio.Runtime.Input;
using UnityEngine;

namespace Studio.Runtime.Movement
{
    [RequireComponent(typeof(CharacterController))]
    public sealed class MovementMotor : MonoBehaviour
    {
        [SerializeField] private PointerInputAdapter _input;
        [SerializeField] private UnityEngine.Camera _camera;
        [SerializeField] private Animator _animator;
        [SerializeField, Min(0.1f)] private float _speed = 4f;
        [SerializeField, Min(0.1f)] private float _acceleration = 24f;
        private CharacterController _controller;
        [SerializeField, Min(0.1f)] private float _braking = 36f;
        [SerializeField, Min(1f)] private float _turnSpeed = 720f;
        [SerializeField, Min(0.1f)] private float _locomotionReferenceSpeed = 2.5f;
        private Vector3 _velocity;
        private Transform _workerProxy;
        private Vector3 _workerRest;
        private float _stride;

        private static readonly int SpeedHash = Animator.StringToHash("Speed");
        private static readonly int MotionSpeedHash = Animator.StringToHash("MotionSpeed");

        public float MoveSpeed => _speed;
        public void SetMoveSpeed(float speed) { _speed = Mathf.Max(.1f, speed); }

        public void Configure(PointerInputAdapter input, UnityEngine.Camera camera, Animator animator = null)
        {
            _input = input;
            _camera = camera;
            if (animator != null)
            {
                _animator = animator;
                _animator.applyRootMotion = false;
            }
        }

        private void Awake()
        {
            _controller = GetComponent<CharacterController>();
            if (_animator == null)
                _animator = GetComponentInChildren<Animator>();
            if (_animator != null)
                _animator.applyRootMotion = false;

            _workerProxy = transform.Find("WorkerProxy");
            if (_workerProxy != null)
                _workerRest = _workerProxy.localPosition;
        }

        private void Update()
        {
            if (_input == null || _camera == null) return;
            if (_input.Suspended || _input.RequiresFreshPress)
            {
                _velocity = Vector3.zero;
                if (_animator != null)
                {
                    _animator.SetFloat(SpeedHash, 0f);
                    _animator.SetFloat(MotionSpeedHash, 0f);
                }
                else
                    AnimateWorker(0f);
                return;
            }
            Vector3 forward = Vector3.ProjectOnPlane(_camera.transform.forward, Vector3.up).normalized;
            Vector3 right = Vector3.ProjectOnPlane(_camera.transform.right, Vector3.up).normalized;
            Vector2 input = _input.Direction;
            Vector3 wanted = Vector3.ClampMagnitude(right * input.x + forward * input.y, 1f) * _speed;
            // Focus/pause cancellation stops immediately; ordinary release has a short ease-out.
            if (!Application.isFocused && !Application.isBatchMode) _velocity = Vector3.zero;
            else _velocity = Vector3.MoveTowards(_velocity, wanted, (wanted.sqrMagnitude < _velocity.sqrMagnitude ? _braking : _acceleration) * Time.deltaTime);
            _controller.Move((_velocity + Vector3.down * 2f) * Time.deltaTime);
            if (wanted.sqrMagnitude > 0.01f && _velocity.sqrMagnitude > 0.01f)
                transform.rotation = Quaternion.RotateTowards(transform.rotation, Quaternion.LookRotation(wanted), _turnSpeed * Time.deltaTime);

            AnimateWorker(Vector3.ProjectOnPlane(_controller.velocity, Vector3.up).magnitude);
        }

        private void AnimateWorker(float travelSpeed)
        {
            if (_animator != null)
            {
                float targetSpeed = travelSpeed < 0.02f ? 0f : travelSpeed;
                _animator.SetFloat(SpeedHash, targetSpeed, 0.08f, Time.deltaTime);
                // Match the authored forward gait's stance speed, independently of movement tuning.
                // No minimum cadence: blocked/very slow travel must not keep the feet stepping.
                float cadence = targetSpeed / _locomotionReferenceSpeed;
                _animator.SetFloat(MotionSpeedHash, cadence);
                return;
            }

            if (_workerProxy == null)
                return;
            _stride = Mathf.Repeat(_stride + travelSpeed * Time.deltaTime * 5f, 2f * Mathf.PI);
            float effort = Mathf.Clamp01(travelSpeed / _speed);
            _workerProxy.localPosition = _workerRest + Vector3.up * (Mathf.Abs(Mathf.Sin(_stride)) * effort * 0.065f);
            _workerProxy.localRotation = Quaternion.Euler(8f * effort, 0f, Mathf.Sin(_stride) * 4f * effort);
        }
    }
}
