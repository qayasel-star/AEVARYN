using UnityEngine;

namespace AEVARYN.Data
{
    public enum NpcRole { QuestGiver, Merchant, Trainer, Crafter, Guard, Healer, Story, Service }

    [CreateAssetMenu(menuName = "AEVARYN/NPC/NPC Definition", fileName = "NPC_")]
    public sealed class NpcDefinition : ScriptableObject
    {
        [SerializeField] private string contentId;
        [SerializeField] private string displayName;
        [SerializeField] private NpcRole role;
        [SerializeField, TextArea] private string appearanceBrief;
        [SerializeField, TextArea] private string personalityBrief;
        [SerializeField] private GameObject characterPrefab;
        [SerializeField] private string dialogueSetId;
        [SerializeField] private string questSetId;

        public string ContentId => contentId;
        public string DisplayName => displayName;
        public NpcRole Role => role;
        public string AppearanceBrief => appearanceBrief;
        public string PersonalityBrief => personalityBrief;
        public GameObject CharacterPrefab => characterPrefab;
        public string DialogueSetId => dialogueSetId;
        public string QuestSetId => questSetId;
    }
}
