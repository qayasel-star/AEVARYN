using UnityEngine;
namespace AEVARYN.Bosses
{
 [RequireComponent(typeof(Collider))]
 public sealed class BossEncounterTrigger : MonoBehaviour
 {
  [SerializeField] private BossCombatController bossCombat;
  [SerializeField] private string playerTag="Player";
  [SerializeField] private bool oneShot=true;
  [SerializeField] private GameObject bossHealthBar;
  private bool activated;
  private void Reset(){var c=GetComponent<Collider>();c.isTrigger=true;}
  private void OnTriggerEnter(Collider other)
  {
   if(activated&&oneShot)return;
   if(!other.CompareTag(playerTag))return;
   var player=other.transform.root;
   if(bossCombat==null)bossCombat=GetComponentInParent<BossCombatController>();
   if(bossCombat==null)return;
   bossCombat.SetTarget(player);
   if(bossHealthBar!=null)bossHealthBar.SetActive(true);
   activated=true;
  }
 }
}