using UnityEngine;
using AEVARYN.Combat;
using AEVARYN.Player;
using AEVARYN.Quests;
namespace AEVARYN.Bosses
{
 [RequireComponent(typeof(HealthComponent))]
 public sealed class BossRewardOnDeath : MonoBehaviour
 {
  [SerializeField] private string bossContentId="BOSS_VAL_MALAKAR";
  [SerializeField,Min(0)] private long experienceReward=500;
  [SerializeField] private ExperienceRewardReceiver rewardReceiver;
  [SerializeField] private QuestProgressRelay questRelay;
  [SerializeField] private GameObject rewardPickupPrefab;
  [SerializeField] private Transform rewardSpawnPoint;
  private HealthComponent health;
  private bool paid;
  private void Awake(){health=GetComponent<HealthComponent>();if(health!=null)health.Died+=HandleDeath;}
  private void OnDestroy(){if(health!=null)health.Died-=HandleDeath;}
  private void HandleDeath()
  {
   if(paid)return;paid=true;
   if(rewardReceiver!=null)rewardReceiver.GrantExperience(experienceReward);
   if(questRelay!=null)questRelay.PublishCreatureDefeated(bossContentId);
   if(rewardPickupPrefab!=null){Vector3 p=rewardSpawnPoint!=null?rewardSpawnPoint.position:transform.position;Instantiate(rewardPickupPrefab,p,Quaternion.identity);}
  }
 }
}