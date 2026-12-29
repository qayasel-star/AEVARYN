using System;
using System.Collections.Generic;
using AEVARYN.Core;

namespace AEVARYN.Quests
{
    public enum QuestState { Inactive, Active, Completed, RewardClaimed }

    [Serializable]
    public sealed class QuestObjectiveProgress
    {
        public string ObjectiveId;
        public string TargetContentId;
        public int Current;
        public int Required;
        public bool IsComplete => Current >= Required;
    }

    public sealed class QuestRuntime
    {
        private readonly Dictionary<string, QuestObjectiveProgress> _objectives =
            new Dictionary<string, QuestObjectiveProgress>(StringComparer.Ordinal);

        public string QuestId { get; }
        public QuestState State { get; private set; }
        public event Action<QuestRuntime> Changed;

        public QuestRuntime(string questId, IEnumerable<QuestObjectiveProgress> objectives)
        {
            if (string.IsNullOrWhiteSpace(questId)) throw new ArgumentException(nameof(questId));
            QuestId = questId;
            if (objectives != null)
                foreach (var objective in objectives)
                    if (objective != null && !string.IsNullOrWhiteSpace(objective.ObjectiveId))
                        _objectives[objective.ObjectiveId] = new QuestObjectiveProgress
                        {
                            ObjectiveId = objective.ObjectiveId,
                            TargetContentId = objective.TargetContentId,
                            Current = Math.Max(0, objective.Current),
                            Required = Math.Max(1, objective.Required)
                        };
        }

        public IReadOnlyCollection<QuestObjectiveProgress> Objectives => _objectives.Values;

        public bool Activate()
        {
            if (State != QuestState.Inactive) return false;
            State = QuestState.Active;
            EvaluateCompletion();
            Changed?.Invoke(this);
            return true;
        }

        public bool AddProgress(string objectiveId, int amount = 1)
        {
            if (State != QuestState.Active || amount <= 0 ||
                !_objectives.TryGetValue(objectiveId, out var objective) || objective.IsComplete)
                return false;

            objective.Current = Math.Min(objective.Required, objective.Current + amount);
            EvaluateCompletion();
            Changed?.Invoke(this);
            return true;
        }

        public bool AddProgressForTarget(string targetContentId, int amount = 1)
        {
            if (State != QuestState.Active || string.IsNullOrWhiteSpace(targetContentId) || amount <= 0)
                return false;
            bool changed = false;
            foreach (var objective in _objectives.Values)
            {
                if (objective.TargetContentId != targetContentId || objective.IsComplete) continue;
                objective.Current = Math.Min(objective.Required, objective.Current + amount);
                changed = true;
            }
            if (!changed) return false;
            EvaluateCompletion();
            Changed?.Invoke(this);
            return true;
        }

        public bool ClaimReward()
        {
            if (State != QuestState.Completed) return false;
            State = QuestState.RewardClaimed;
            Changed?.Invoke(this);
            return true;
        }

        private void EvaluateCompletion()
        {
            if (_objectives.Count == 0) return;
            foreach (var objective in _objectives.Values)
                if (!objective.IsComplete) return;
            State = QuestState.Completed;
        }
    }
}
