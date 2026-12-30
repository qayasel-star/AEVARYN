using UnityEngine;
namespace AEVARYN.Bosses
{
 public sealed class BossTelegraphVisualizer : MonoBehaviour
 {
  [SerializeField] private BossCombatController combat;
  [SerializeField] private LineRenderer ring;
  [SerializeField,Range(12,96)] private int segments=48;
  [SerializeField] private float groundOffset=0.08f;
  private float expiresAt;
  private void Awake()
  {
   if(combat==null)combat=GetComponentInParent<BossCombatController>();
   if(ring==null)
   {
    var go=new GameObject("Boss_Attack_Telegraph");
    go.transform.SetParent(transform,false);
    ring=go.AddComponent<LineRenderer>();
    ring.useWorldSpace=false; ring.loop=true; ring.positionCount=segments;
    ring.startWidth=0.12f;ring.endWidth=0.12f;
    ring.material=new Material(Shader.Find("Sprites/Default"));
   }
   ring.enabled=false;
  }
  private void OnEnable(){if(combat!=null){combat.AttackTelegraphed+=Show;combat.AttackResolved+=Hide;}}
  private void OnDisable(){if(combat!=null){combat.AttackTelegraphed-=Show;combat.AttackResolved-=Hide;}Hide(string.Empty);}
  private void Update(){if(ring!=null&&ring.enabled&&Time.time>=expiresAt)ring.enabled=false;}
  private void Show(string attackId,float radius,float duration)
  {
   if(ring==null)return;
   ring.positionCount=segments;
   for(int i=0;i<segments;i++)
   {
    float a=(Mathf.PI*2f*i)/segments;
    ring.SetPosition(i,new Vector3(Mathf.Cos(a)*radius,groundOffset,Mathf.Sin(a)*radius));
   }
   expiresAt=Time.time+duration;
   ring.enabled=true;
  }
  private void Hide(string attackId){if(ring!=null)ring.enabled=false;}
 }
}