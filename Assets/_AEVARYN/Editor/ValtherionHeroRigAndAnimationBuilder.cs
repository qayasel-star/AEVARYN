#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

namespace AEVARYN.EditorTools
{
    /// <summary>
    /// Builds a transform-rigged stylized hero foundation and editable Generic animation clips.
    /// It is a production base, not a final sculpted/weighted humanoid character.
    /// </summary>
    public static class ValtherionHeroRigAndAnimationBuilder
    {
        const string RootPath="Assets/_AEVARYN/Generated/Valtherion/Hero";
        static Material armor, gold, cloth, skin, steel;

        [MenuItem("AEVARYN/Valtherion/Build Hero Rig And Animation Set")]
        public static void Build()
        {
            Folders();
            armor=Mat("MAT_Hero_DeepBlue",new Color(.035f,.12f,.28f));
            gold=Mat("MAT_Hero_Gold",new Color(.78f,.48f,.12f));
            cloth=Mat("MAT_Hero_Cape",new Color(.025f,.055f,.16f));
            skin=Mat("MAT_Hero_Skin",new Color(.68f,.43f,.3f));
            steel=Mat("MAT_Hero_Steel",new Color(.48f,.58f,.68f));

            var root=new GameObject("PF_VAL_Hero_Armored_01");
            var hips=Bone("Hips",root.transform,new Vector3(0,1.0f,0));
            var spine=Bone("Spine",hips,new Vector3(0,.22f,0));
            var chest=Bone("Chest",spine,new Vector3(0,.24f,0));
            var neck=Bone("Neck",chest,new Vector3(0,.28f,0));
            var head=Bone("Head",neck,new Vector3(0,.14f,0));
            var lArm=Bone("LeftArm",chest,new Vector3(-.29f,.12f,0));
            var lFore=Bone("LeftForearm",lArm,new Vector3(-.28f,-.05f,0));
            var rArm=Bone("RightArm",chest,new Vector3(.29f,.12f,0));
            var rFore=Bone("RightForearm",rArm,new Vector3(.28f,-.05f,0));
            var lLeg=Bone("LeftLeg",hips,new Vector3(-.14f,-.08f,0));
            var lShin=Bone("LeftShin",lLeg,new Vector3(0,-.42f,0));
            var rLeg=Bone("RightLeg",hips,new Vector3(.14f,-.08f,0));
            var rShin=Bone("RightShin",rLeg,new Vector3(0,-.42f,0));

            Part("Torso",chest,new Vector3(0,.04f,0),new Vector3(.56f,.62f,.3f),armor);
            Part("Breastplate",chest,new Vector3(0,.07f,.145f),new Vector3(.42f,.42f,.07f),steel);
            Part("Belt",hips,new Vector3(0,.04f,0),new Vector3(.48f,.13f,.31f),gold);
            Part("HeadMesh",head,new Vector3(0,.08f,0),new Vector3(.25f,.31f,.23f),skin);
            Part("Helmet",head,new Vector3(0,.18f,0),new Vector3(.29f,.16f,.27f),armor);
            Part("HelmetCrest",head,new Vector3(0,.3f,-.01f),new Vector3(.07f,.18f,.07f),gold);
            Part("LeftShoulder",lArm,new Vector3(-.03f,0,0),new Vector3(.31f,.23f,.34f),gold);
            Part("LeftUpperArm",lArm,new Vector3(-.13f,-.15f,0),new Vector3(.17f,.34f,.18f),armor);
            Part("LeftGauntlet",lFore,new Vector3(-.04f,-.12f,0),new Vector3(.19f,.28f,.2f),steel);
            Part("RightShoulder",rArm,new Vector3(.03f,0,0),new Vector3(.31f,.23f,.34f),gold);
            Part("RightUpperArm",rArm,new Vector3(.13f,-.15f,0),new Vector3(.17f,.34f,.18f),armor);
            Part("RightGauntlet",rFore,new Vector3(.04f,-.12f,0),new Vector3(.19f,.28f,.2f),steel);
            Part("LeftThigh",lLeg,new Vector3(0,-.2f,0),new Vector3(.22f,.43f,.24f),armor);
            Part("LeftBoot",lShin,new Vector3(0,-.19f,.035f),new Vector3(.24f,.42f,.29f),steel);
            Part("RightThigh",rLeg,new Vector3(0,-.2f,0),new Vector3(.22f,.43f,.24f),armor);
            Part("RightBoot",rShin,new Vector3(0,-.19f,.035f),new Vector3(.24f,.42f,.29f),steel);
            Part("Cape",spine,new Vector3(0,-.23f,-.2f),new Vector3(.52f,.78f,.08f),cloth);

            var sword=Bone("Sword",rFore,new Vector3(.04f,-.25f,.02f));
            Part("Blade",sword,new Vector3(0,-.38f,.04f),new Vector3(.07f,.78f,.035f),steel);
            Part("Crossguard",sword,new Vector3(0,-.04f,.04f),new Vector3(.27f,.055f,.07f),gold);
            Part("Grip",sword,new Vector3(0,.06f,.04f),new Vector3(.065f,.19f,.065f),cloth);

            var animator=root.AddComponent<Animator>();
            animator.applyRootMotion=false;
            var prefabPath=RootPath+"/PF_VAL_Hero_Armored_01.prefab";
            PrefabUtility.SaveAsPrefabAsset(root,prefabPath);
            UnityEngine.Object.DestroyImmediate(root);

            var clips=new Dictionary<string,AnimationClip>();
            clips["Idle"]=Clip("AN_VAL_Hero_Idle",1.6f,new[]{new Track("Hips",Axis.Y,.0f,.025f),new Track("Hips/Spine/Chest",Axis.Z,-2f,2f)});
            clips["Run"]=Clip("AN_VAL_Hero_Run",.72f,new[]{new Track("Hips/LeftLeg",Axis.X,-34f,34f),new Track("Hips/RightLeg",Axis.X,34f,-34f),new Track("Hips/Spine/Chest/LeftArm",Axis.X,28f,-28f),new Track("Hips/Spine/Chest/RightArm",Axis.X,-28f,28f),new Track("Hips",Axis.Y,0f,.07f)});
            clips["Attack"]=Clip("AN_VAL_Hero_Attack",.82f,new[]{new Track("Hips/Spine/Chest",Axis.Y,-18f,24f),new Track("Hips/Spine/Chest/RightArm",Axis.X,-45f,38f),new Track("Hips/Spine/Chest/RightArm/RightForearm",Axis.X,-20f,-95f),new Track("Hips/Spine/Chest/RightArm/RightForearm/Sword",Axis.Z,-15f,28f)});
            clips["Dodge"]=Clip("AN_VAL_Hero_Dodge",.55f,new[]{new Track("Hips",Axis.X,0f,-28f),new Track("Hips",Axis.Y,0f,.18f),new Track("Hips/Spine/Chest",Axis.X,0f,22f)});
            clips["Death"]=Clip("AN_VAL_Hero_Death",1.25f,new[]{new Track("Hips",Axis.X,0f,78f),new Track("Hips/Spine/Chest",Axis.X,0f,-24f),new Track("Hips/Spine/Chest/LeftArm",Axis.Z,0f,-55f),new Track("Hips/Spine/Chest/RightArm",Axis.Z,0f,55f)});
            var controller=AnimatorController.CreateAnimatorControllerAtPath(RootPath+"/AC_VAL_Hero.controller");
            controller.AddParameter("MoveSpeed",AnimatorControllerParameterType.Float);
            controller.AddParameter("Attack",AnimatorControllerParameterType.Trigger);
            controller.AddParameter("Dodge",AnimatorControllerParameterType.Trigger);
            var prefabContents=PrefabUtility.LoadPrefabContents(prefabPath);
            prefabContents.GetComponent<Animator>().runtimeAnimatorController=controller;
            PrefabUtility.SaveAsPrefabAsset(prefabContents,prefabPath);
            PrefabUtility.UnloadPrefabContents(prefabContents);
            var sm=controller.layers[0].stateMachine;
            var idle=sm.AddState("Idle"); idle.motion=clips["Idle"]; sm.defaultState=idle;
            var run=sm.AddState("Run"); run.motion=clips["Run"];
            var attack=sm.AddState("Attack"); attack.motion=clips["Attack"];
            var dodge=sm.AddState("Dodge"); dodge.motion=clips["Dodge"];
            var death=sm.AddState("Death"); death.motion=clips["Death"];
            var toRun=idle.AddTransition(run); toRun.hasExitTime=false; toRun.AddCondition(AnimatorConditionMode.Greater,"MoveSpeed",.12f);
            var toIdle=run.AddTransition(idle); toIdle.hasExitTime=false; toIdle.AddCondition(AnimatorConditionMode.Less,"MoveSpeed",.12f);
            var atk=idle.AddTransition(attack); atk.hasExitTime=false; atk.AddCondition(AnimatorConditionMode.If,"Attack");
            var dodgeT=idle.AddTransition(dodge); dodgeT.hasExitTime=false; dodgeT.AddCondition(AnimatorConditionMode.If,"Dodge");
            
            AssetDatabase.SaveAssets(); AssetDatabase.Refresh();
            Debug.Log("[AEVARYN] Hero rig, five editable clips and Animator Controller generated. Attach controller to prefab Animator and validate in Unity.");
        }

        enum Axis{X,Y,Z}
        struct Track{public string path;public Axis axis;public float a,b;public Track(string p,Axis x,float s,float e){path=p;axis=x;a=s;b=e;}}
        static AnimationClip Clip(string name,float duration,Track[] tracks)
        {
            var c=new AnimationClip{name=name,legacy=false,frameRate=30};
            foreach(var t in tracks){
                string property=t.axis==Axis.X?"localEulerAnglesRaw.x":t.axis==Axis.Y?"localEulerAnglesRaw.y":"localEulerAnglesRaw.z";
                var curve=new AnimationCurve(new Keyframe(0,t.a),new Keyframe(duration*.5f,t.b),new Keyframe(duration,t.a));
                AnimationUtility.SetEditorCurve(c,EditorCurveBinding.FloatCurve(t.path,typeof(Transform),property),curve);
            }
            AssetDatabase.CreateAsset(c,RootPath+"/"+name+".anim"); return c;
        }
        static Transform Bone(string n,Transform p,Vector3 pos){var g=new GameObject(n);g.transform.SetParent(p,false);g.transform.localPosition=pos;return g.transform;}
        static void Part(string n,Transform p,Vector3 pos,Vector3 scale,Material m)
        {
            var g=GameObject.CreatePrimitive(PrimitiveType.Capsule);g.name=n;g.transform.SetParent(p,false);g.transform.localPosition=pos;g.transform.localScale=scale;
            var r=g.GetComponent<Renderer>();r.sharedMaterial=m;var col=g.GetComponent<Collider>();if(col)UnityEngine.Object.DestroyImmediate(col);
        }
        static Material Mat(string n,Color c){string p=RootPath+"/"+n+".mat";var m=AssetDatabase.LoadAssetAtPath<Material>(p);if(m==null){var sh=Shader.Find("Universal Render Pipeline/Lit");if(sh==null)sh=Shader.Find("Standard");m=new Material(sh){name=n};AssetDatabase.CreateAsset(m,p);}m.color=c;return m;}
        static void Folders(){string[] f={"Assets/_AEVARYN","Assets/_AEVARYN/Generated","Assets/_AEVARYN/Generated/Valtherion",RootPath};foreach(var x in f)if(!AssetDatabase.IsValidFolder(x)){int i=x.LastIndexOf('/');AssetDatabase.CreateFolder(x.Substring(0,i),x.Substring(i+1));}}
    }
}
#endif