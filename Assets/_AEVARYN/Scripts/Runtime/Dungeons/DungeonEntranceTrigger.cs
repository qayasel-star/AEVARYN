using UnityEngine;
namespace AEVARYN.Dungeons
{
 [RequireComponent(typeof(Collider))]
 public sealed class DungeonEntranceTrigger : MonoBehaviour
 {
  [SerializeField] private DungeonEncounterDirector director;
  [SerializeField] private string playerTag="Player";
  private bool entered;
  private void Reset(){GetComponent<Collider>().isTrigger=true;}
  private void OnTriggerEnter(Collider other)
  {
   if(entered||!other.CompareTag(playerTag)||director==null)return;
   entered=true;director.Begin(other.transform.root);
  }
 }
}