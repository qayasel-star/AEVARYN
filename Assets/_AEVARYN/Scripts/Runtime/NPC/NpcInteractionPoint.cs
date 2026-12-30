using UnityEngine;
using UnityEngine.Events;
using AEVARYN.Player;

namespace AEVARYN.NPC
{
    public sealed class NpcInteractionPoint : MonoBehaviour, IWorldInteractable
    {
        [SerializeField] private string npcId = "NPC_VAL_001";
        [SerializeField] private string displayName = "Habitante";
        [SerializeField, TextArea(2,5)] private string[] dialogueLines;
        [SerializeField] private UnityEvent onInteract;
        private int _line;

        public string InteractionPrompt => "Hablar con " + displayName;
        public string NpcId => npcId;

        public void Interact(GameObject interactor)
        {
            if (dialogueLines != null && dialogueLines.Length > 0)
            {
                Debug.Log(displayName + ": " + dialogueLines[_line % dialogueLines.Length]);
                _line++;
            }
            onInteract?.Invoke();
        }
    }
}
