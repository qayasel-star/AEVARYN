using System;
using UnityEngine;

namespace AEVARYN.Combat
{
    public sealed class HealthComponent : MonoBehaviour
    {
        [SerializeField, Min(1)] private float maxHealth = 100f;
        [SerializeField] private bool refillOnEnable = true;
        [SerializeField, Min(0f)] private float damageReduction = 0f;
        private bool _invulnerable;

        public bool IsInvulnerable => _invulnerable;
        public void SetInvulnerable(bool value) => _invulnerable = value;
        public void SetDamageReduction(float value) => damageReduction = Mathf.Clamp(value, 0f, 0.9f);

        public float MaxHealth => maxHealth;
        public float CurrentHealth { get; private set; }
        public bool IsAlive => CurrentHealth > 0f;
        public float Normalized => maxHealth <= 0f ? 0f : CurrentHealth / maxHealth;

        public event Action<float, float> HealthChanged;
        public event Action Died;

        private void OnEnable()
        {
            if (refillOnEnable || CurrentHealth <= 0f)
                CurrentHealth = maxHealth;
            HealthChanged?.Invoke(CurrentHealth, maxHealth);
        }

        public float ApplyDamage(float amount)
        {
            if (!IsAlive || amount <= 0f || _invulnerable) return 0f;
            float mitigated = amount * (1f - damageReduction);
            float applied = Mathf.Min(CurrentHealth, mitigated);
            CurrentHealth = Mathf.Max(0f, CurrentHealth - applied);
            HealthChanged?.Invoke(CurrentHealth, maxHealth);
            if (CurrentHealth <= 0f) Died?.Invoke();
            return applied;
        }

        public float Restore(float amount)
        {
            if (!IsAlive || amount <= 0f) return 0f;
            float restored = Mathf.Min(amount, maxHealth - CurrentHealth);
            CurrentHealth = Mathf.Min(maxHealth, CurrentHealth + restored);
            HealthChanged?.Invoke(CurrentHealth, maxHealth);
            return restored;
        }

        public void SetMaxHealth(float value, bool preserveRatio = true)
        {
            float ratio = Normalized;
            maxHealth = Mathf.Max(1f, value);
            CurrentHealth = preserveRatio ? maxHealth * ratio : Mathf.Min(CurrentHealth, maxHealth);
            HealthChanged?.Invoke(CurrentHealth, maxHealth);
        }
    }
}
