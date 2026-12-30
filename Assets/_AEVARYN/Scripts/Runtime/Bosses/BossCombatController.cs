using System;
using UnityEngine;
using AEVARYN.Combat;
namespace AEVARYN.Bosses
{
 public enum BossAttackShape { Circle, ForwardCone }
 [Serializable] public sealed class BossAttackDefinition
 {
  public string attackId="BOSS_ATTACK_01";
  public BossAttackShape shape=BossAttackShape.Circle;
  [Min(0.5f)] public float range=5f;
  [Min(0f)] public float damage=20f;
  [Min(0.1f)] public float telegraphSeconds=1.2f;
  [Min(0.1f)] public float cooldownSeconds=4f;
  [Range(10f,180f)] public float coneAngle=90f;
 }
 public sealed class BossCombatController : MonoBehaviour
 {
  [SerializeField] private Transform target;
  [SerializeField] private BossAttackDefinition[] attacks;
  [SerializeField] private BossPhaseController phases;
  [SerializeField] private float turnSpeed=5f;
  private HealthComponent selfHealth;
  private int attackIndex;
  private float nextAttackTime, resolveAt;
  private BossAttackDefinition pending;
  private float damageMultiplier=1f;
  public event Action<string,float,float> AttackTelegraphed;
  public event Action<string> AttackResolved;
  private void Awake()
  {
   selfHealth=GetComponent<HealthComponent>();
   if(phases==null) phases=GetComponent<BossPhaseController>();
   if(phases!=null) phases.PhaseChanged+=OnPhaseChanged;
  }
  private void OnDestroy(){if(phases!=null) phases.PhaseChanged-=OnPhaseChanged;}
  public void SetTarget(Transform value){target=value;}
  private void Update()
  {
   if((selfHealth!=null&&!selfHealth.IsAlive)||target==null||attacks==null||attacks.Length==0)return;
   Vector3 flat=target.position-transform.position; flat.y=0;
   if(flat.sqrMagnitude>0.05f)transform.rotation=Quaternion.Slerp(transform.rotation,Quaternion.LookRotation(flat),turnSpeed*Time.deltaTime);
   if(pending!=null){if(Time.time>=resolveAt)ResolveAttack();return;}
   if(Time.time<nextAttackTime)return;
   pending=attacks[attackIndex%attacks.Length]; attackIndex++;
   if(pending==null){nextAttackTime=Time.time+1f;return;}
   resolveAt=Time.time+pending.telegraphSeconds;
   AttackTelegraphed?.Invoke(pending.attackId,pending.range,pending.telegraphSeconds);
  }
  private void ResolveAttack()
  {
   var attack=pending; pending=null; nextAttackTime=Time.time+attack.cooldownSeconds;
   if(target!=null)
   {
    Vector3 delta=target.position-transform.position;
    bool rangeOk=delta.magnitude<=attack.range;
    bool shapeOk=attack.shape==BossAttackShape.Circle||Vector3.Angle(transform.forward,delta)<=attack.coneAngle*0.5f;
    if(rangeOk&&shapeOk){var hp=target.GetComponentInParent<HealthComponent>();if(hp!=null)hp.ApplyDamage(attack.damage*damageMultiplier);}
   }
   AttackResolved?.Invoke(attack.attackId);
  }
  private void OnPhaseChanged(int phaseNumber,BossPhaseDefinition phase)
  {if(phase==null)return;damageMultiplier=Mathf.Max(0f,phase.damageMultiplier);nextAttackTime=Mathf.Min(nextAttackTime,Time.time+0.25f);}
 }
}