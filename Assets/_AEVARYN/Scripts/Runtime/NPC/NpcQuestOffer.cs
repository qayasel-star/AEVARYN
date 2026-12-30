using UnityEngine;
using AEVARYN.Player;
using AEVARYN.Quests;
namespace AEVARYN.NPC
{
 public sealed class NpcQuestOffer : MonoBehaviour,IWorldInteractable
 {
  [SerializeField] private string npcId="NPC_VAL_001";
  [SerializeField] private string prompt="Hablar";
  [SerializeField] private QuestRuntimeBehaviour quest;
  [SerializeField,TextArea(2,5)] private string acceptedMessage="La misión ha comenzado.";
  [SerializeField,TextArea(2,5)] private string unavailableMessage="No hay nada más que ofrecer.";
  public string InteractionPrompt=>prompt;
  public string NpcId=>npcId;
  public void Interact(GameObject interactor)
  {
   if(quest==null){Debug.Log(unavailableMessage);return;}
   bool started=quest.Activate();
   Debug.Log(started?acceptedMessage:unavailableMessage);
  }
 }
}