using System.Collections.Generic;
using AEVARYN.Core;

namespace AEVARYN.Quests
{
    public sealed class QuestEventBridge
    {
        private readonly Dictionary<string, List<QuestRuntime>> _byTarget =
            new Dictionary<string, List<QuestRuntime>>();

        public void Register(string targetContentId, QuestRuntime quest)
        {
            if (string.IsNullOrWhiteSpace(targetContentId) || quest == null) return;
            if (!_byTarget.TryGetValue(targetContentId, out var list))
            {
                list = new List<QuestRuntime>();
                _byTarget.Add(targetContentId, list);
            }
            if (!list.Contains(quest)) list.Add(quest);
        }

        public void Unregister(QuestRuntime quest)
        {
            if (quest == null) return;
            foreach (var list in _byTarget.Values) list.Remove(quest);
        }

        public void PublishDefeated(string creatureId, int count = 1) =>
            Publish(creatureId, count);

        public void PublishCollected(string itemId, int count = 1) =>
            Publish(itemId, count);

        public void PublishVisited(string scenarioId) =>
            Publish(scenarioId, 1);

        private void Publish(string targetId, int count)
        {
            if (string.IsNullOrWhiteSpace(targetId) || count <= 0 ||
                !_byTarget.TryGetValue(targetId, out var quests)) return;
            for (int i = quests.Count - 1; i >= 0; i--)
                quests[i].AddProgressForTarget(targetId, count);
        }
    }
}
