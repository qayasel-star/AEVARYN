using UnityEngine;
using AEVARYN.Player;

namespace AEVARYN.Combat
{
    /// <summary>Prototype combat action layer. Values are tuning defaults pending final class skill data.</summary>
    public sealed class PlayerCombatActions : MonoBehaviour
    {
        [SerializeField] private float basicDamage = 32f;
        [SerializeField] private float skillOneDamage = 55f;
        [SerializeField] private float skillTwoDamage = 42f;
        [SerializeField] private float ultimateDamage = 120f;
        [SerializeField] private float range = 4.5f;
        [SerializeField] private float basicCooldown = 0.55f;
        [SerializeField] private float skillOneCooldown = 4f;
        [SerializeField] private float skillTwoCooldown = 7f;
        [SerializeField] private float ultimateCooldown = 24f;
        [SerializeField] private float skillOneCost = 18f;
        [SerializeField] private float skillTwoCost = 25f;
        [SerializeField] private float ultimateCost = 55f;
        [SerializeField] private PlayerDodgeController dodge;
        [SerializeField] private PlayerAnimationDriver animationDriver;
        private float _basicReady, _skillOneReady, _skillTwoReady, _ultimateReady;

        public void Configure(PlayerDodgeController dodgeController, PlayerAnimationDriver driver)
        {
            dodge = dodgeController;
            animationDriver = driver;
        }

        public bool UseBasic() => TryAction(ref _basicReady, basicCooldown, basicDamage, 0f, false);
        public bool UseSkillOne() => TryAction(ref _skillOneReady, skillOneCooldown, skillOneDamage, skillOneCost, true);
        public bool UseSkillTwo() => TryAction(ref _skillTwoReady, skillTwoCooldown, skillTwoDamage, skillTwoCost, true);
        public bool UseUltimate() => TryAction(ref _ultimateReady, ultimateCooldown, ultimateDamage, ultimateCost, true);
        public bool Dodge() => dodge != null && dodge.TryDodge();

        private bool TryAction(ref float readyAt, float cooldown, float damage, float staminaCost, bool area)
        {
            if (Time.time < readyAt) return false;
            if (staminaCost > 0f && (dodge == null || !dodge.TrySpendStamina(staminaCost))) return false;
            readyAt = Time.time + cooldown;
            if (animationDriver != null) animationDriver.PlayAttack();
            Vector3 center = transform.position + transform.forward * (range * 0.65f) + Vector3.up;
            Collider[] hits = Physics.OverlapSphere(center, area ? range : range * 0.55f,
                ~0, QueryTriggerInteraction.Ignore);
            bool applied = false;
            foreach (var hit in hits)
            {
                if (hit.transform == transform || hit.transform.IsChildOf(transform)) continue;
                var health = hit.GetComponentInParent<HealthComponent>();
                if (health == null || !health.IsAlive) continue;
                health.ApplyDamage(damage);
                applied = true;
                if (!area) break;
            }
            return applied;
        }
    }
}
