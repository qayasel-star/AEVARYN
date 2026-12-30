#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEngine;

namespace AEVARYN.EditorTools
{
 public static class ValtherionVfxKitBuilder
 {
  private const string Root="Assets/_AEVARYN/Art/VFX/Valtherion";
  private const string Prefabs=Root+"/Prefabs";
  private const string Materials=Root+"/Materials";
  [MenuItem("AEVARYN/Valtherion/Build Combat VFX Prefabs")]
  public static void Build()
  {
   Directory.CreateDirectory(Prefabs);Directory.CreateDirectory(Materials);AssetDatabase.Refresh();
   BuildEffect("VFX_VAL_FireBurst",new Color(1f,.28f,.04f),new Color(1f,.82f,.12f),32,.65f,ParticleSystemShapeType.Sphere,1.4f);
   BuildEffect("VFX_VAL_ArcaneImpact",new Color(.2f,.55f,1f),new Color(.72f,.9f,1f),28,.5f,ParticleSystemShapeType.Sphere,1.1f);
   BuildEffect("VFX_VAL_HealingPulse",new Color(.12f,1f,.48f),new Color(.8f,1f,.78f),24,.8f,ParticleSystemShapeType.Circle,1.6f);
   BuildEffect("VFX_VAL_BossTelegraph",new Color(1f,.08f,.12f),new Color(1f,.5f,.12f),18,1.1f,ParticleSystemShapeType.Circle,2.2f);
   BuildEffect("VFX_VAL_FrostNova",new Color(.18f,.72f,1f),new Color(.86f,.98f,1f),36,.75f,ParticleSystemShapeType.Sphere,2f);
   AssetDatabase.SaveAssets();AssetDatabase.Refresh();
   EditorUtility.DisplayDialog("AEVARYN VFX","Five reusable URP particle prefabs generated. Tune their materials, textures, curves and timing against final animation and combat readability before release.","OK");
  }
  private static void BuildEffect(string name,Color start,Color end,int count,float duration,ParticleSystemShapeType shape,float radius)
  {
   string path=Prefabs+"/"+name+".prefab";
   if(AssetDatabase.LoadAssetAtPath<GameObject>(path)!=null)return;
   var root=new GameObject(name);
   var ps=root.AddComponent<ParticleSystem>();
   var main=ps.main;main.duration=duration;main.loop=false;main.startLifetime=new ParticleSystem.MinMaxCurve(.25f,.8f);
   main.startSpeed=new ParticleSystem.MinMaxCurve(.6f,3.2f);main.startSize=new ParticleSystem.MinMaxCurve(.08f,.28f);
   main.startColor=new ParticleSystem.MinMaxGradient(start,end);main.maxParticles=count*3;
   var emission=ps.emission;emission.rateOverTime=0;emission.SetBursts(new[]{new ParticleSystem.Burst(0,count)});
   var sh=ps.shape;sh.enabled=true;sh.shapeType=shape;sh.radius=radius;
   var color=ps.colorOverLifetime;color.enabled=true;
   var gradient=new Gradient();gradient.SetKeys(new[]{new GradientColorKey(start,0),new GradientColorKey(end,.55f),new GradientColorKey(end,1)},new[]{new GradientAlphaKey(1,0),new GradientAlphaKey(.8f,.55f),new GradientAlphaKey(0,1)});
   color.color=new ParticleSystem.MinMaxGradient(gradient);
   var size=ps.sizeOverLifetime;size.enabled=true;var curve=new AnimationCurve(new Keyframe(0,.35f),new Keyframe(.25f,1),new Keyframe(1,0));
   size.size=new ParticleSystem.MinMaxCurve(1,curve);
   var renderer=root.GetComponent<ParticleSystemRenderer>();renderer.renderMode=ParticleSystemRenderMode.Billboard;
   renderer.material=GetMaterial(name+"_MAT",start);
   PrefabUtility.SaveAsPrefabAsset(root,path);Object.DestroyImmediate(root);
  }
  private static Material GetMaterial(string name,Color color)
  {
   string path=Materials+"/"+name+".mat";var existing=AssetDatabase.LoadAssetAtPath<Material>(path);if(existing!=null)return existing;
   Shader shader=Shader.Find("Universal Render Pipeline/Particles/Unlit");
   if(shader==null)shader=Shader.Find("Particles/Standard Unlit");
   if(shader==null)shader=Shader.Find("Universal Render Pipeline/Unlit");
   var mat=new Material(shader){name=name,color=color};
   if(mat.HasProperty("_Surface"))mat.SetFloat("_Surface",1);
   AssetDatabase.CreateAsset(mat,path);return mat;
  }
 }
}
#endif
