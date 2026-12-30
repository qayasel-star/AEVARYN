using UnityEngine;
namespace AEVARYN.Quests
{
 [RequireComponent(typeof(Collider))]
 public sealed class QuestScenarioVisit : MonoBehaviour
 {
  [SerializeField] private string scenarioContentId="SCN_VAL_002";
  [SerializeField] private QuestProgressRelay relay;
  [SerializeField] private string playerTag="Player";
  private bool visited;
  private void Reset(){GetComponent<Collider>().isTrigger=true;}
  private void OnTriggerEnter(Collider other)
  {
   if(visited||!other.CompareTag(playerTag))return;
   visited=true;
   if(relay!=null)relay.PublishCreatureDefeated(scenarioContentId);
  }
 }
}