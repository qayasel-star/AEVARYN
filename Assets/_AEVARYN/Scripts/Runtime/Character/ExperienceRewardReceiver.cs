using UnityEngine;
using AEVARYN.Core;
using AEVARYN.Character;

namespace AEVARYN.Player
{
    public sealed class ExperienceRewardReceiver : MonoBehaviour
    {
        [SerializeField, Min(0)] private int initialLevel = 1;
        [SerializeField, Min(0)] private long initialExperience;
        private CharacterProgression _progression;
        private GameEventBus _events;

        public int Level => _progression != null ? _progression.Level : initialLevel;
        public long Experience => _progression != null ? _progression.Experience : initialExperience;
        public long ExperienceToNextLevel => _progression != null ? _progression.ExperienceToNextLevel : 0;
        public event System.Action<int, int> LevelChanged;

        private void Awake()
        {
            _events = new GameEventBus();
            _progression = new CharacterProgression(_events);
            _progression.Restore(initialLevel, initialExperience);
            _events.Subscribe<CharacterLevelChanged>(OnLevelChanged);
        }

        public void GrantExperience(long amount)
        {
            if (_progression != null) _progression.AddExperience(amount);
        }

        private void OnLevelChanged(CharacterLevelChanged evt) =>
            LevelChanged?.Invoke(evt.PreviousLevel, evt.NewLevel);

        private void OnDestroy()
        {
            if (_events != null) _events.Unsubscribe<CharacterLevelChanged>(OnLevelChanged);
        }
    }
}
