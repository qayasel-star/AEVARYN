using System;
using UnityEngine;

namespace AEVARYN.NPC
{
    public sealed class DialogueRuntime
    {
        private readonly DialogueDefinition _definition;
        public DialogueNode CurrentNode { get; private set; }
        public bool IsOpen { get; private set; }

        public event Action<DialogueNode> NodeChanged;
        public event Action Closed;

        public DialogueRuntime(DialogueDefinition definition)
        {
            _definition = definition != null ? definition :
                throw new ArgumentNullException(nameof(definition));
        }

        public bool Begin()
        {
            CurrentNode = _definition.FindNode(_definition.EntryNodeId);
            if (CurrentNode == null) return false;
            IsOpen = true;
            NodeChanged?.Invoke(CurrentNode);
            return true;
        }

        public bool Choose(string choiceId)
        {
            if (!IsOpen || CurrentNode == null || CurrentNode.Choices == null) return false;
            foreach (var choice in CurrentNode.Choices)
            {
                if (choice == null || choice.ChoiceId != choiceId) continue;
                var next = _definition.FindNode(choice.NextNodeId);
                if (next == null) return false;
                CurrentNode = next;
                NodeChanged?.Invoke(CurrentNode);
                if (CurrentNode.EndsDialogue) Close();
                return true;
            }
            return false;
        }

        public void Close()
        {
            if (!IsOpen) return;
            IsOpen = false;
            CurrentNode = null;
            Closed?.Invoke();
        }
    }
}
