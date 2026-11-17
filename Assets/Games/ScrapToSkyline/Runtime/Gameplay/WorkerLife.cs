using Studio.Runtime.Movement;
using UnityEngine;

namespace Games.ScrapToSkyline.Gameplay
{
    /// <summary>
    /// Small bits of life for workers: an occasional idle fidget while standing still, and a short celebration
    /// (hands leave the cart handle) on site completion or level-up. Animation only; never moves the body.
    /// Requires the "Fidget" and "Celebrate" triggers in AC_Worker (WorkerLifeSetup); silently idle otherwise.
    /// </summary>
    public sealed class WorkerLife : MonoBehaviour
    {
        private static readonly int SpeedId = Animator.StringToHash("Speed");
        private static readonly int FidgetId = Animator.StringToHash("Fidget");
        private static readonly int CelebrateId = Animator.StringToHash("Celebrate");
        private static WorkerLife _player;

        private Animator _animator;
        private WorkerGripIK _ik;
        private bool _ready;
        private float _idle, _nextFidget, _celebrate, _gripWeight = 1f;

        public bool IsCelebrating => _celebrate > 0f;

        public static WorkerLife Attach(Animator animator, bool player)
        {
            if (animator == null) return null;
            if (!animator.TryGetComponent<WorkerLife>(out var life)) life = animator.gameObject.AddComponent<WorkerLife>();
            life._animator = animator;
            life._ik = animator.GetComponent<WorkerGripIK>();
            if (life._ik != null) life._gripWeight = life._ik.PositionWeight;
            life._ready = false;
            foreach (var p in animator.parameters) if (p.nameHash == CelebrateId) life._ready = true;
            life._nextFidget = GameFeelSettings.Default.workerFidgetDelay;
            if (player) _player = life;
            return life;
        }

        /// <summary>Plays the celebration on the player's worker, if one is active.</summary>
        public static void CelebratePlayer()
        {
            if (_player != null && _player.isActiveAndEnabled) _player.Celebrate();
        }

        public void Celebrate()
        {
            if (!_ready || _animator == null || !_animator.isActiveAndEnabled) return;
            _animator.ResetTrigger(FidgetId);
            _animator.SetTrigger(CelebrateId);
            _celebrate = GameFeelSettings.Default.workerCelebrateSeconds;
        }

        private void Update()
        {
            if (!_ready || _animator == null) return;
            var feel = GameFeelSettings.Default;
            float speed = _animator.GetFloat(SpeedId), dt = Time.deltaTime;
            if (_celebrate > 0f)
            {
                _celebrate -= dt;
                if (speed > .1f) _celebrate = 0f; // moving always wins; the controller also exits on Speed.
                if (_celebrate <= 0f) _animator.ResetTrigger(CelebrateId);
            }
            if (_ik != null && _ik.enabled)
                _ik.PositionWeight = Mathf.MoveTowards(_ik.PositionWeight, _celebrate > 0f ? 0f : _gripWeight, dt * 5f);
            if (speed < .05f && _celebrate <= 0f)
            {
                _idle += dt;
                if (_idle >= _nextFidget)
                {
                    _animator.SetTrigger(FidgetId);
                    _nextFidget = _idle + feel.workerFidgetInterval * Random.Range(.8f, 1.3f);
                }
            }
            else
            {
                if (_idle > 0f) _animator.ResetTrigger(FidgetId);
                _idle = 0f; _nextFidget = feel.workerFidgetDelay;
            }
        }

        private void OnDestroy()
        {
            if (_player == this) _player = null;
        }
    }
}
