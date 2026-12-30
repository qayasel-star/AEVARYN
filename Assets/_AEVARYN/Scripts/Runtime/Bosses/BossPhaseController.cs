using System;
using UnityEngine;
using AEVARYN.Combat;

namespace AEVARYN.Bosses
{
    [Serializable]
    public sealed class BossPhase
    {
        [Range(0.01f, 1f)] public float EnterAtHealthRatio = 1f;
        public string PhaseName;
        [Min(0f)] public float DamageMultiplier = 1f;
        public AnimatorStateInfoPlaceholder AnimationPlaceholder;
    }

    [Serializable]
    public struct AnimatorStateInfoPlaceholder
    {
        public string AnimatorTrigger;
    }

    [RequireComponent(typeof(HealthComponent))]
    public sealed class BossPhaseController : MonoBehaviour
    {
        [SerializeField] private BossPhase[] phases;
        [SerializeField] private Animator animator;
        public int CurrentPhaseIndex { get; private set; } = -1;
        public event Action<int, BossPhase> PhaseChanged;
        public event Action BossDefeated;

        private HealthComponent _health;

        private void Awake()
        {
            _health = GetComponent<HealthComponent>();
            _health.HealthChanged += OnHealthChanged;
            _health.Died += OnDied;
        }

        private void OnDestroy()
        {
            if (_health == null) return;
            _health.HealthChanged -= OnHealthChanged;
            _health.Died -= OnDied;
        }

        private void OnHealthChanged(float current, float maximum)
        {
            if (maximum <= 0f || phases == null) return;
            float ratio = current / maximum;
            for (int i = phases.Length - 1; i >= 0; i--)
            {
                if (phases[i] == null || ratio > phases[i].EnterAtHealthRatio || i <= CurrentPhaseIndex) continue;
                CurrentPhaseIndex = i;
                string trigger = phases[i].AnimationPlaceholder.AnimatorTrigger;
                if (animator != null && !string.IsNullOrWhiteSpace(trigger))
                    animator.SetTrigger(trigger);
                PhaseChanged?.Invoke(i, phases[i]);
                break;
            }
        }

        private void OnDied() => BossDefeated?.Invoke();
    }
}
