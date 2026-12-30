using UnityEngine;

namespace AEVARYN.Player
{
    /// <summary>Standalone offline XP progression for prototype integration; final curve remains data-tunable.</summary>
    public sealed class ExperienceRewardReceiver : MonoBehaviour
    {
        [SerializeField, Range(1,100)] private int initialLevel = 1;
        [SerializeField, Min(0)] private long initialExperience;
        [SerializeField, Min(1)] private int maxLevel = 100;
        private long _experience;

        public int Level { get; private set; }
        public long Experience => _experience;
        public long ExperienceToNextLevel => Level >= maxLevel ? 0 :
            RequiredTotalExperience(Level + 1) - _experience;
        public event System.Action<int,int> LevelChanged;

        private void Awake()
        {
            Level = Mathf.Clamp(initialLevel, 1, maxLevel);
            _experience = System.Math.Max(0, initialExperience);
            ReconcileLevel();
        }

        public void GrantExperience(long amount)
        {
            if (amount <= 0 || Level >= maxLevel) return;
            long cap = RequiredTotalExperience(maxLevel);
            _experience = System.Math.Min(cap, _experience + amount);
            ReconcileLevel();
        }

        public void Restore(int level, long experience)
        {
            Level = Mathf.Clamp(level, 1, maxLevel);
            _experience = System.Math.Max(0, System.Math.Min(RequiredTotalExperience(maxLevel), experience));
            ReconcileLevel();
        }

        private void ReconcileLevel()
        {
            int previous = Level;
            while (Level < maxLevel && _experience >= RequiredTotalExperience(Level + 1))
                Level++;
            if (Level != previous) LevelChanged?.Invoke(previous, Level);
        }

        private static long RequiredTotalExperience(int targetLevel)
        {
            if (targetLevel <= 1) return 0;
            double n = targetLevel - 1;
            return (long)System.Math.Round(100.0 * n * n * (1.0 + n / 35.0));
        }
    }
}
