using UnityEngine;
using AEVARYN.Inventory;

namespace AEVARYN.Quests
{
    public sealed class QuestProgressRelay : MonoBehaviour
    {
        [SerializeField] private QuestRuntimeBehaviour[] activeQuests;

        private void OnEnable()
        {
            WorldItemEvents.ItemCollected += OnItemCollected;
        }

        private void OnDisable()
        {
            WorldItemEvents.ItemCollected -= OnItemCollected;
        }

        public void PublishCreatureDefeated(string creatureId, int count = 1)
        {
            if (activeQuests == null) return;
            foreach (var quest in activeQuests)
                if (quest != null) quest.AddProgressForTarget(creatureId, count);
        }

        private void OnItemCollected(string itemId, int count)
        {
            if (activeQuests == null) return;
            foreach (var quest in activeQuests)
                if (quest != null) quest.AddProgressForTarget(itemId, count);
        }
    }
}
