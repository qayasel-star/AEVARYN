using System;
using UnityEngine;

namespace AEVARYN.NPC
{
    [Serializable]
    public sealed class DialogueChoice
    {
        public string ChoiceId;
        public string Text;
        public string NextNodeId;
        public string RequiredQuestId;
        public string RequiredItemId;
    }

    [Serializable]
    public sealed class DialogueNode
    {
        public string NodeId;
        public string SpeakerOverride;
        [TextArea(2, 6)] public string Text;
        public DialogueChoice[] Choices;
        public bool EndsDialogue;
    }

    [CreateAssetMenu(menuName = "AEVARYN/NPC/Dialogue Set", fileName = "Dialogue_")]
    public sealed class DialogueDefinition : ScriptableObject
    {
        [SerializeField] private string dialogueSetId;
        [SerializeField] private string entryNodeId;
        [SerializeField] private DialogueNode[] nodes;

        public string DialogueSetId => dialogueSetId;
        public string EntryNodeId => entryNodeId;
        public DialogueNode[] Nodes => nodes;

        public DialogueNode FindNode(string nodeId)
        {
            if (nodes == null) return null;
            foreach (var node in nodes)
                if (node != null && node.NodeId == nodeId) return node;
            return null;
        }
    }
}
