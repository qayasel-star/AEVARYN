using UnityEngine;
using UnityEngine.AI;

namespace AEVARYN.Creatures
{
    /// <summary>Bridges CreatureBrain movement/combat state to a conventional Animator Controller.</summary>
    [RequireComponent(typeof(CreatureBrain))]
    public sealed class CreatureAnimationDriver : MonoBehaviour
    {
        [SerializeField] private Animator animator;
        [SerializeField] private NavMeshAgent agent;
        [SerializeField] private string speedParameter = "MoveSpeed";
        [SerializeField] private string attackTrigger = "Attack";
        [SerializeField] private string hitTrigger = "Hit";
        [SerializeField] private string deathTrigger = "Death";
        [SerializeField] private string deadBool = "Dead";
        [SerializeField] private float dampTime = 0.12f;

        private CreatureBrain _brain;
        private int _speedHash, _attackHash, _hitHash, _deathHash, _deadHash;
        private CreatureState _previousState;
        private Vector3 _lastPosition;

        private void Awake()
        {
            _brain = GetComponent<CreatureBrain>();
            if (animator == null) animator = GetComponentInChildren<Animator>();
            if (agent == null) agent = GetComponent<NavMeshAgent>();
            _speedHash = Animator.StringToHash(speedParameter);
            _attackHash = Animator.StringToHash(attackTrigger);
            _hitHash = Animator.StringToHash(hitTrigger);
            _deathHash = Animator.StringToHash(deathTrigger);
            _deadHash = Animator.StringToHash(deadBool);
            _previousState = _brain.State;
            _lastPosition = transform.position;
        }

        private void Update()
        {
            if (animator == null || _brain == null) return;
            float speed = agent != null && agent.enabled ? agent.velocity.magnitude :
                (transform.position - _lastPosition).magnitude / Mathf.Max(Time.deltaTime, 0.0001f);
            _lastPosition = transform.position;
            animator.SetFloat(_speedHash, speed, dampTime, Time.deltaTime);

            CreatureState state = _brain.State;
            if (state != _previousState)
            {
                if (state == CreatureState.Attack) animator.SetTrigger(_attackHash);
                if (state == CreatureState.Dead)
                {
                    animator.SetBool(_deadHash, true);
                    animator.SetTrigger(_deathHash);
                }
                _previousState = state;
            }
        }

        public void PlayHit() { if (animator != null) animator.SetTrigger(_hitHash); }
        public void PlayAttack() { if (animator != null) animator.SetTrigger(_attackHash); }
    }
}
