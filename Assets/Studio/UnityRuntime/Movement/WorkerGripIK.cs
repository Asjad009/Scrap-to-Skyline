using UnityEngine;

namespace Studio.Runtime.Movement
{
    [RequireComponent(typeof(Animator))]
    public sealed class WorkerGripIK : MonoBehaviour
    {
        [SerializeField] private Transform _leftSocket;
        [SerializeField] private Transform _rightSocket;
        [SerializeField, Range(0f, 1f)] private float _positionWeight = 1f;
        [SerializeField, Range(0f, 1f)] private float _rotationWeight = 0f;
        [SerializeField, Range(0f, 1f)] private float _elbowHintWeight = 1f;

        private Animator _animator;

        public Transform LeftSocket { get => _leftSocket; set => _leftSocket = value; }
        public Transform RightSocket { get => _rightSocket; set => _rightSocket = value; }
        public float PositionWeight { get => _positionWeight; set => _positionWeight = value; }
        public float RotationWeight { get => _rotationWeight; set => _rotationWeight = value; }

        private void Awake()
        {
            _animator = GetComponent<Animator>();
            FindSocketsIfMissing();
        }

        public void FindSocketsIfMissing()
        {
            if (transform.parent == null)
                return;

            if (_leftSocket == null)
                _leftSocket = transform.parent.Find("LeftHandSocket");
            if (_rightSocket == null)
                _rightSocket = transform.parent.Find("RightHandSocket");
        }

        private void OnAnimatorIK(int layerIndex)
        {
            if (_animator == null || _positionWeight <= 0f)
                return;

            // The source push clip raises its elbows for a high wall. Guide the bend
            // below the shoulders for this low cart bar; retain the exact hand targets.
            if (transform.parent != null)
            {
                _animator.SetIKHintPositionWeight(AvatarIKHint.LeftElbow, _elbowHintWeight * _positionWeight);
                _animator.SetIKHintPositionWeight(AvatarIKHint.RightElbow, _elbowHintWeight * _positionWeight);
                _animator.SetIKHintPosition(AvatarIKHint.LeftElbow, transform.parent.TransformPoint(new Vector3(0.29f, 0.73f, -0.68f)));
                _animator.SetIKHintPosition(AvatarIKHint.RightElbow, transform.parent.TransformPoint(new Vector3(-0.29f, 0.73f, -0.68f)));
            }

            if (_leftSocket != null)
            {
                _animator.SetIKPositionWeight(AvatarIKGoal.LeftHand, _positionWeight);
                _animator.SetIKPosition(AvatarIKGoal.LeftHand, _leftSocket.position);
                if (_rotationWeight > 0f)
                {
                    _animator.SetIKRotationWeight(AvatarIKGoal.LeftHand, _rotationWeight);
                    _animator.SetIKRotation(AvatarIKGoal.LeftHand, _leftSocket.rotation);
                }
            }
            else if (transform.parent != null)
            {
                Vector3 leftWorld = transform.parent.TransformPoint(new Vector3(0.17f, 0.88f, -0.40f));
                _animator.SetIKPositionWeight(AvatarIKGoal.LeftHand, _positionWeight);
                _animator.SetIKPosition(AvatarIKGoal.LeftHand, leftWorld);
                if (_rotationWeight > 0f)
                {
                    _animator.SetIKRotationWeight(AvatarIKGoal.LeftHand, _rotationWeight);
                    _animator.SetIKRotation(AvatarIKGoal.LeftHand, transform.parent.rotation);
                }
            }

            if (_rightSocket != null)
            {
                _animator.SetIKPositionWeight(AvatarIKGoal.RightHand, _positionWeight);
                _animator.SetIKPosition(AvatarIKGoal.RightHand, _rightSocket.position);
                if (_rotationWeight > 0f)
                {
                    _animator.SetIKRotationWeight(AvatarIKGoal.RightHand, _rotationWeight);
                    _animator.SetIKRotation(AvatarIKGoal.RightHand, _rightSocket.rotation);
                }
            }
            else if (transform.parent != null)
            {
                Vector3 rightWorld = transform.parent.TransformPoint(new Vector3(-0.17f, 0.88f, -0.40f));
                _animator.SetIKPositionWeight(AvatarIKGoal.RightHand, _positionWeight);
                _animator.SetIKPosition(AvatarIKGoal.RightHand, rightWorld);
                if (_rotationWeight > 0f)
                {
                    _animator.SetIKRotationWeight(AvatarIKGoal.RightHand, _rotationWeight);
                    _animator.SetIKRotation(AvatarIKGoal.RightHand, transform.parent.rotation);
                }
            }
        }
    }
}
