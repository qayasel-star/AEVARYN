using System;
using UnityEngine;
using UnityEngine.Events;

namespace AEVARYN.Quests
{
    [Serializable]
    public sealed class QuestObjectiveSetup
    {
        public string objectiveId;
        public string targetContentId;
        [Min(1)] public int required = 1;
    }

    public sealed class QuestRuntimeBehaviour : MonoBehaviour
    {
        [SerializeField] private string questId;
        [SerializeField] private QuestObjectiveSetup[] objectiveSetups;
        [SerializeField] private long experienceReward = 100;
        [SerializeField] private AEVARYN.Player.ExperienceRewardReceiver rewardReceiver;
        [SerializeField] private UnityEvent onActivated;
        [SerializeField] private UnityEvent onCompleted;
        [SerializeField] private UnityEvent onRewardClaimed;
        private QuestRuntime _runtime;

        public QuestState State => _runtime != null ? _runtime.State : QuestState.Inactive;
        public string QuestId => questId;

        private void Awake()
        {
            var objectives = new System.Collections.Generic.List<QuestObjectiveProgress>();
            if (objectiveSetups != null)
                foreach (var setup in objectiveSetups)
                    if (setup != null)
                        objectives.Add(new QuestObjectiveProgress {
                            ObjectiveId = setup.objectiveId,
                            TargetContentId = setup.targetContentId,
                            Required = setup.required
                        });
            _runtime = new QuestRuntime(questId, objectives);
            _runtime.Changed += HandleChanged;
        }

        public bool Activate()
        {
            if (_runtime == null || !_runtime.Activate()) return false;
            onActivated?.Invoke();
            return true;
        }

        public bool AddProgressForTarget(string targetId, int amount = 1) =>
            _runtime != null && _runtime.AddProgressForTarget(targetId, amount);

        public bool ClaimReward()
        {
            if (_runtime == null || !_runtime.ClaimReward()) return false;
            if (rewardReceiver != null) rewardReceiver.GrantExperience(experienceReward);
            onRewardClaimed?.Invoke();
            return true;
        }

        private void HandleChanged(QuestRuntime runtime)
        {
            if (runtime.State == QuestState.Completed) onCompleted?.Invoke();
        }

        private void OnDestroy()
        {
            if (_runtime != null) _runtime.Changed -= HandleChanged;
        }
    }
}
