using UnityEngine;

namespace AEVARYN.Quests
{
    public enum QuestObjectiveType { TalkToNpc, DefeatCreature, CollectItem, VisitLocation, DefeatBoss }
    public enum QuestCategory { MainStory, Side, Regional, Dungeon }

    [System.Serializable]
    public sealed class QuestObjectiveDefinition
    {
        public string ObjectiveId;
        public QuestObjectiveType Type;
        public string TargetContentId;
        [Min(1)] public int RequiredAmount = 1;
        [TextArea] public string Description;
    }

    [CreateAssetMenu(menuName = "AEVARYN/Quests/Quest Definition", fileName = "Quest_")]
    public sealed class QuestDefinition : ScriptableObject
    {
        [SerializeField] private string contentId;
        [SerializeField] private string title;
        [SerializeField, TextArea(2, 5)] private string description;
        [SerializeField] private QuestCategory category;
        [SerializeField, Min(1)] private int recommendedLevel = 1;
        [SerializeField] private string giverNpcId;
        [SerializeField] private QuestObjectiveDefinition[] objectives;
        [SerializeField] private int experienceReward;
        [SerializeField] private int currencyReward;

        public string ContentId => contentId;
        public string Title => title;
        public string Description => description;
        public QuestCategory Category => category;
        public int RecommendedLevel => recommendedLevel;
        public string GiverNpcId => giverNpcId;
        public QuestObjectiveDefinition[] Objectives => objectives;
        public int ExperienceReward => experienceReward;
        public int CurrencyReward => currencyReward;
    }
}
