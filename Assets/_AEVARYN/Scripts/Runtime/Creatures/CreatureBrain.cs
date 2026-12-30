using UnityEngine;
using UnityEngine.AI;
using AEVARYN.Combat;

namespace AEVARYN.Creatures
{
    public enum CreatureState { Idle, Patrol, Investigate, Chase, Attack, Return, Dead }

    [RequireComponent(typeof(HealthComponent))]
    public sealed class CreatureBrain : MonoBehaviour
    {
        [SerializeField] private Transform target;
        [SerializeField] private Transform[] patrolPoints;
        [SerializeField, Min(0)] private float detectionRange = 9f;
        [SerializeField, Min(0)] private float loseTargetRange = 16f;
        [SerializeField, Min(0)] private float moveSpeed = 2.8f;
        [SerializeField, Min(0)] private float attackRange = 2f;
        [SerializeField, Min(0.1f)] private float attackCooldown = 2f;
        [SerializeField, Min(0)] private float attackDamage = 8f;
        [SerializeField] private float turnSpeed = 8f;

        private HealthComponent _health;
        private NavMeshAgent _agent;
        private Vector3 _spawnPosition;
        private int _patrolIndex;
        private float _nextAttackTime;
        public CreatureState State { get; private set; } = CreatureState.Idle;

        private void Awake()
        {
            _health = GetComponent<HealthComponent>();
            _agent = GetComponent<NavMeshAgent>();
            if (_agent != null) _agent.speed = moveSpeed;
            _spawnPosition = transform.position;
            if (_health != null) _health.Died += HandleDeath;
        }

        private void OnDestroy()
        {
            if (_health != null) _health.Died -= HandleDeath;
        }

        public void SetTarget(Transform value) => target = value;

        private void Update()
        {
            if (State == CreatureState.Dead || _health == null || !_health.IsAlive) return;

            float targetDistance = target == null ? float.PositiveInfinity :
                Vector3.Distance(transform.position, target.position);

            if (target == null && (State == CreatureState.Chase || State == CreatureState.Attack))
                State = CreatureState.Return;
            else if (target != null && targetDistance <= detectionRange)
                State = targetDistance <= attackRange ? CreatureState.Attack : CreatureState.Chase;
            else if (target != null && targetDistance <= loseTargetRange && State == CreatureState.Attack)
                State = CreatureState.Chase;
            else if (target != null && targetDistance > loseTargetRange && State != CreatureState.Return)
                State = CreatureState.Return;

            switch (State)
            {
                case CreatureState.Idle: UpdatePatrol(); break;
                case CreatureState.Patrol: UpdatePatrol(); break;
                case CreatureState.Chase: MoveTo(target.position); break;
                case CreatureState.Attack: TryAttack(targetDistance); break;
                case CreatureState.Return:
                    MoveTo(_spawnPosition);
                    if (Vector3.Distance(transform.position, _spawnPosition) < 0.5f)
                        State = CreatureState.Idle;
                    break;
            }
        }

        private void UpdatePatrol()
        {
            if (patrolPoints == null || patrolPoints.Length == 0) { State = CreatureState.Idle; return; }
            Transform point = patrolPoints[_patrolIndex % patrolPoints.Length];
            if (point == null) { _patrolIndex++; return; }
            MoveTo(point.position);
            if (Vector3.Distance(transform.position, point.position) < 0.5f)
            {
                _patrolIndex++;
                State = CreatureState.Idle;
            }
        }

        private void MoveTo(Vector3 position)
        {
            if (_agent != null && _agent.enabled && _agent.isOnNavMesh)
            {
                _agent.speed = moveSpeed;
                _agent.isStopped = false;
                _agent.SetDestination(position);
                return;
            }

            Vector3 delta = position - transform.position;
            delta.y = 0f;
            if (delta.sqrMagnitude < 0.01f) return;
            Vector3 direction = delta.normalized;
            transform.position += direction * moveSpeed * Time.deltaTime;
            transform.rotation = Quaternion.Slerp(transform.rotation,
                Quaternion.LookRotation(direction), turnSpeed * Time.deltaTime);
        }

        private void TryAttack(float distance)
        {
            if (_agent != null && _agent.enabled && _agent.isOnNavMesh) _agent.isStopped = true;
            if (target == null || distance > attackRange || Time.time < _nextAttackTime) return;
            var health = target.GetComponentInParent<HealthComponent>();
            if (health != null) health.ApplyDamage(attackDamage);
            _nextAttackTime = Time.time + attackCooldown;
        }

        private void HandleDeath()
        {
            State = CreatureState.Dead;
            if (_agent != null && _agent.enabled) _agent.isStopped = true;
        }
    }
}
