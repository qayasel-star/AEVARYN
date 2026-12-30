using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using AEVARYN.Combat;

namespace AEVARYN.Dungeons
{
 [Serializable] public sealed class DungeonWave
 {
  public string waveId="WAVE_01";
  public GameObject[] spawnPrefabs;
  [Min(1)] public int spawnCount=3;
  public Transform[] spawnPoints;
 }
 public sealed class DungeonEncounterDirector : MonoBehaviour
 {
  [SerializeField] private DungeonWave[] waves;
  [SerializeField] private GameObject finalBossPrefab;
  [SerializeField] private Transform bossSpawnPoint;
  [SerializeField] private Transform player;
  [SerializeField] private Collider entranceGate;
  [SerializeField] private Collider exitGate;
  [SerializeField] private UnityEvent<int> onWaveStarted;
  [SerializeField] private UnityEvent onDungeonCompleted;
  private int currentWave=-1;
  private bool running, completed;
  public int CurrentWave => currentWave+1;
  public bool IsCompleted => completed;
  public event Action<int> WaveStarted;
  public event Action DungeonCompleted;
  public void Begin(Transform playerTransform)
  {
   if(running||completed)return;
   player=playerTransform; running=true;
   if(entranceGate!=null)entranceGate.enabled=false;
   StartCoroutine(RunWaves());
  }
  private IEnumerator RunWaves()
  {
   if(waves!=null)
   for(int w=0;w<waves.Length;w++)
   {
    currentWave=w; onWaveStarted?.Invoke(w+1); WaveStarted?.Invoke(w+1);
    var alive=new System.Collections.Generic.List<GameObject>();
    var wave=waves[w];
    if(wave!=null&&wave.spawnPrefabs!=null&&wave.spawnPrefabs.Length>0)
    for(int i=0;i<Mathf.Max(1,wave.spawnCount);i++)
    {
     var prefab=wave.spawnPrefabs[i%wave.spawnPrefabs.Length]; if(prefab==null)continue;
     Vector3 pos=PickPoint(wave.spawnPoints);
     var enemy=Instantiate(prefab,pos,Quaternion.identity,transform); alive.Add(enemy);
     var hp=enemy.GetComponentInChildren<HealthComponent>();
     if(hp!=null)hp.Died+=()=>{if(enemy!=null)alive.Remove(enemy);};
     else alive.Remove(enemy);
    }
    while(alive.RemoveAll(x=>x==null)>0||alive.Count>0)yield return new WaitForSeconds(0.25f);
    yield return new WaitForSeconds(1f);
   }
   if(finalBossPrefab!=null)
   {
    var boss=Instantiate(finalBossPrefab,bossSpawnPoint!=null?bossSpawnPoint.position:transform.position,Quaternion.identity,transform);
    var combat=boss.GetComponentInChildren<AEVARYN.Bosses.BossCombatController>();
    if(combat!=null&&player!=null)combat.SetTarget(player);
    var hp=boss.GetComponentInChildren<HealthComponent>();
    if(hp!=null){bool dead=false;hp.Died+=()=>dead=true;while(!dead)yield return null;}
   }
   Complete();
  }
  private Vector3 PickPoint(Transform[] points)
  {
   if(points!=null&&points.Length>0){var p=points[UnityEngine.Random.Range(0,points.Length)];if(p!=null)return p.position;}
   return transform.position+UnityEngine.Random.insideUnitSphere*5f;
  }
  private void Complete()
  {
   if(completed)return;completed=true;running=false;
   if(exitGate!=null)exitGate.enabled=true;
   onDungeonCompleted?.Invoke();DungeonCompleted?.Invoke();
  }
 }
}
