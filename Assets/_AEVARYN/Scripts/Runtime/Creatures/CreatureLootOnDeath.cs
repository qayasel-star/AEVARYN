using UnityEngine;
using AEVARYN.Combat;
using AEVARYN.Inventory;
namespace AEVARYN.Creatures
{
 [RequireComponent(typeof(HealthComponent))]
 public sealed class CreatureLootOnDeath : MonoBehaviour
 {
  [SerializeField] private GameObject[] lootPrefabs;
  [SerializeField,Range(0f,1f)] private float dropChance=0.35f;
  [SerializeField,Min(0)] private int maxDrops=1;
  [SerializeField] private Vector3 spawnOffset=Vector3.up*0.3f;
  private bool dropped;
  private HealthComponent health;
  private void Awake(){health=GetComponent<HealthComponent>();health.Died+=Drop;}
  private void OnDestroy(){if(health!=null)health.Died-=Drop;}
  private void Drop()
  {
   if(dropped)return;dropped=true;
   if(lootPrefabs==null||lootPrefabs.Length==0)return;
   for(int i=0;i<maxDrops;i++)
   {
    if(Random.value>dropChance)continue;
    var prefab=lootPrefabs[Random.Range(0,lootPrefabs.Length)];
    if(prefab!=null)Instantiate(prefab,transform.position+spawnOffset+Random.insideUnitSphere*0.5f,Quaternion.identity);
   }
  }
 }
}
