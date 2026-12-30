using UnityEngine;
using AEVARYN.Player;

namespace AEVARYN.Combat
{
    public sealed class PrototypePlayerAttack : MonoBehaviour
    {
        [SerializeField] private float range = 2.6f;
        [SerializeField] private float damage = 35f;
        [SerializeField] private float cooldown = 0.65f;
        [SerializeField] private LayerMask targetLayers = ~0;
        private float _nextAttack;

        public bool Attack()
        {
            if (Time.time < _nextAttack) return false;
            _nextAttack = Time.time + cooldown;
            var animationDriver = GetComponent<PlayerAnimationDriver>();
            if (animationDriver != null) animationDriver.PlayAttack();
            Vector3 origin = transform.position + Vector3.up;
            Vector3 center = origin + transform.forward * (range * 0.55f);
            Collider[] hits = Physics.OverlapSphere(center, range * 0.65f, targetLayers,
                QueryTriggerInteraction.Ignore);
            HealthComponent nearest = null;
            float nearestDistance = float.MaxValue;
            foreach (var hit in hits)
            {
                if (hit.transform == transform || hit.transform.IsChildOf(transform)) continue;
                var health = hit.GetComponentInParent<HealthComponent>();
                if (health == null || !health.IsAlive) continue;
                float d = Vector3.Distance(origin, health.transform.position + Vector3.up);
                if (d < nearestDistance) { nearestDistance = d; nearest = health; }
            }
            if (nearest == null) return false;
            nearest.ApplyDamage(damage);
            return true;
        }
    }
}
