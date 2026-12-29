using System;

namespace AEVARYN.Combat
{
    [Serializable]
    public struct CombatStats
    {
        public float MaxHealth;
        public float CurrentHealth;
        public float Attack;
        public float Defense;
        public float CriticalChance;
        public float CriticalMultiplier;
    }

    public readonly struct DamageResult
    {
        public readonly float Damage;
        public readonly bool Critical;
        public DamageResult(float damage, bool critical)
        {
            Damage = damage;
            Critical = critical;
        }
    }

    public static class CombatResolver
    {
        public static DamageResult Resolve(
            float basePower, float attack, float defense,
            float criticalChance, float criticalMultiplier,
            Random random)
        {
            if (random == null) throw new ArgumentNullException(nameof(random));
            float raw = Math.Max(0f, basePower + attack);
            float mitigation = Math.Max(0f, defense);
            float damage = raw * (100f / (100f + mitigation));
            bool critical = random.NextDouble() < Clamp01(criticalChance);
            if (critical) damage *= Math.Max(1f, criticalMultiplier);
            return new DamageResult((float)Math.Max(1f, Math.Round(damage)), critical);
        }

        public static float ApplyDamage(ref CombatStats target, float damage)
        {
            if (damage <= 0f || target.CurrentHealth <= 0f) return 0f;
            float applied = Math.Min(target.CurrentHealth, damage);
            target.CurrentHealth = Math.Max(0f, target.CurrentHealth - applied);
            return applied;
        }

        private static float Clamp01(float value) => Math.Max(0f, Math.Min(1f, value));
    }
}
