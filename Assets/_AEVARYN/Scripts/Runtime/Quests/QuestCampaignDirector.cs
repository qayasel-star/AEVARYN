using UnityEngine;
namespace AEVARYN.Quests
{
 public sealed class QuestCampaignDirector : MonoBehaviour
 {
  [SerializeField] private QuestRuntimeBehaviour[] orderedQuests;
  [SerializeField] private bool activateFirstOnStart=true;
  private int activeIndex=-1;
  public int ActiveIndex=>activeIndex;
  public QuestRuntimeBehaviour ActiveQuest=>activeIndex>=0&&orderedQuests!=null&&activeIndex<orderedQuests.Length?orderedQuests[activeIndex]:null;
  private void Start()
  {
   if(orderedQuests==null||orderedQuests.Length==0)return;
   for(int i=0;i<orderedQuests.Length;i++)
    if(orderedQuests[i]!=null&&orderedQuests[i].State!=QuestState.RewardClaimed){activeIndex=i;break;}
   if(activeIndex<0){activeIndex=orderedQuests.Length;return;}
   if(orderedQuests[activeIndex].State==QuestState.Inactive&&activateFirstOnStart)orderedQuests[activeIndex].Activate();
  }
  private void Update()
  {
   var quest=ActiveQuest;
   if(quest==null||quest.State!=QuestState.RewardClaimed)return;
   int next=activeIndex+1;
   if(orderedQuests==null||next>=orderedQuests.Length){activeIndex=orderedQuests==null? -1:orderedQuests.Length;return;}
   activeIndex=next;
   orderedQuests[activeIndex]?.Activate();
  }
  public bool ClaimActiveReward()=>ActiveQuest!=null&&ActiveQuest.ClaimReward();
  public bool ActivateCurrent()
  {
   if(ActiveQuest==null)return false;
   return ActiveQuest.State==QuestState.Inactive?ActiveQuest.Activate():ActiveQuest.State==QuestState.Active;
  }
 }
}