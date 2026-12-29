using System;
using AEVARYN.Core;

namespace AEVARYN.Character
{
    [Serializable]
    public sealed class CharacterProgression
    {
        public const int MaxLevel = 100;
        private readonly GameEventBus _events;
        public int Level { get; private set; } = 1;
        public long Experience { get; private set; }

        public CharacterProgression(GameEventBus events) =>
            _events = events ?? throw new ArgumentNullException(nameof(events));

        public long ExperienceToNextLevel =>
            Level >= MaxLevel ? 0 : RequiredTotalExperience(Level + 1) - Experience;

        public bool AddExperience(long amount)
        {
            if (amount <= 0 || Level >= MaxLevel) return false;
            Experience = Math.Min(Experience + amount, RequiredTotalExperience(MaxLevel));
            int previous = Level;
            while (Level < MaxLevel && Experience >= RequiredTotalExperience(Level + 1))
                Level++;
            if (Level != previous)
                _events.Publish(new CharacterLevelChanged(previous, Level));
            return true;
        }

        public void Restore(int level, long experience)
        {
            Level = Math.Max(1, Math.Min(MaxLevel, level));
            Experience = Math.Max(0, Math.Min(RequiredTotalExperience(MaxLevel), experience));
            while (Level < MaxLevel && Experience >= RequiredTotalExperience(Level + 1))
                Level++;
        }

        // Tunable baseline curve; final balance belongs to progression data.
        public static long RequiredTotalExperience(int targetLevel)
        {
            if (targetLevel <= 1) return 0;
            double n = targetLevel - 1;
            return (long)Math.Round(100.0 * n * n * (1.0 + n / 35.0));
        }
    }
}
