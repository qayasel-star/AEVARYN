#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;
using AEVARYN.Combat;
using AEVARYN.Bosses;

namespace AEVARYN.EditorTools
{
    /// <summary>Creates an editable low-poly Malakar boss prefab, animator and phase/attack setup.</summary>
    public static class ValtherionMalakarAssetBuilder
    {
        const string Root="Assets/_AEVARYN/Generated/Valtherion/Malakar";
        static Material armor, gold, bone, energy, cloth;

        [MenuItem("AEVARYN/Valtherion/Build Malakar Boss Package")]
        public static void Build()
        {
            EnsureFolders();
            armor=Mat("MAT_Malakar_ObsidianArmor",new Color(.12f,.15f,.2f));
            gold=Mat("MAT_Malakar_AncientGold",new Color(.58f,.34f,.1f));
            bone=Mat("MAT_Malakar_Bone",new Color(.48f,.48f,.43f));
            energy=Mat("MAT_Malakar_SoulFire",new Color(.12f,.72f,.88f),true);
            cloth=Mat("MAT_Malakar_Shroud",new Color(.055f,.035f,.09f));
            var root=new GameObject("PF_BOSS_VAL_MALAKAR");
            var animator=root.AddComponent<Animator>();
            animator.applyRootMotion=false;
            var hips=Bone("Hips",root.transform,new Vector3(0,1.05f,0));
            var spine=Bone("Spine",hips,new Vector3(0,.25f,0));
            var chest=Bone("Chest",spine,new Vector3(0,.3f,0));
            var head=Bone("Skull",chest,new Vector3(0,.43f,0));
            Part("RibCage",PrimitiveType.Sphere,chest,new Vector3(0,.02f,0),new Vector3(.82f,.9f,.48f),bone);
            Part("Breastplate",PrimitiveType.Cube,chest,new Vector3(0,.04f,.25f),new Vector3(.78f,.72f,.12f),armor);
            Part("Crown",PrimitiveType.Cube,head,new Vector3(0,.32f,0),new Vector3(.52f,.16f,.38f),gold);
            Part("Skull",PrimitiveType.Sphere,head,new Vector3(0,.02f,.03f),new Vector3(.42f,.5f,.38f),bone);
            Part("SoulEyeL",PrimitiveType.Sphere,head,new Vector3(-.12f,.04f,.21f),Vector3.one*.09f,energy);
            Part("SoulEyeR",PrimitiveType.Sphere,head,new Vector3(.12f,.04f,.21f),Vector3.one*.09f,energy);
            var left=Bone("LeftArm",chest,new Vector3(-.48f,.15f,0));
            var right=Bone("RightArm",chest,new Vector3(.48f,.15f,0));
            Part("LeftPauldron",PrimitiveType.Sphere,left,Vector3.zero,new Vector3(.42f,.3f,.42f),gold);
            Part("RightPauldron",PrimitiveType.Sphere,right,Vector3.zero,new Vector3(.42f,.3f,.42f),gold);
            Part("LeftForearm",PrimitiveType.Capsule,left,new Vector3(0,-.38f,0),new Vector3(.24f,.52f,.25f),armor);
            Part("RightForearm",PrimitiveType.Capsule,right,new Vector3(0,-.38f,0),new Vector3(.24f,.52f,.25f),armor);
            var blade=Bone("GraveBlade",right,new Vector3(.03f,-.68f,.04f));
            Part("Blade",PrimitiveType.Cube,blade,new Vector3(0,-.65f,0),new Vector3(.16f,1.35f,.08f),bone);
            Part("BladeRune",PrimitiveType.Cube,blade,new Vector3(0,-.65f,.052f),new Vector3(.055f,1.1f,.018f),energy);
            Part("Shroud",PrimitiveType.Cube,spine,new Vector3(0,-.48f,-.3f),new Vector3(.95f,1.25f,.08f),cloth);
            var legL=Bone("LeftLeg",hips,new Vector3(-.23f,-.12f,0));
            var legR=Bone("RightLeg",hips,new Vector3(.23f,-.12f,0));
            Part("LeftGreave",PrimitiveType.Capsule,legL,new Vector3(0,-.38f,0),new Vector3(.3f,.75f,.32f),armor);
            Part("RightGreave",PrimitiveType.Capsule,legR,new Vector3(0,-.38f,0),new Vector3(.3f,.75f,.32f),armor);

            var health=root.AddComponent<HealthComponent>();
            var phase=root.AddComponent<BossPhaseController>();
            var combat=root.AddComponent<BossCombatController>();
            root.AddComponent<BossTelegraphVisualizer>();
            ConfigureHealth(health,1800f);
            ConfigurePhases(phase);
            ConfigureAttacks(combat);
            var controller=BuildAnimator();
            animator.runtimeAnimatorController=controller;
            root.transform.localScale=Vector3.one*1.7f;
            var capsule=root.AddComponent<CapsuleCollider>();
            capsule.center=new Vector3(0,1.05f,0); capsule.height=2.2f; capsule.radius=.55f;
            PrefabUtility.SaveAsPrefabAsset(root,Root+"/PF_BOSS_VAL_MALAKAR.prefab");
            Object.DestroyImmediate(root);
            AssetDatabase.SaveAssets(); AssetDatabase.Refresh();
            Debug.Log("[AEVARYN] Malakar boss prefab and editable phase/attack setup generated. Play-mode validation required.");
        }

        static void ConfigureHealth(HealthComponent hp,float value)
        {
            var so=new SerializedObject(hp);
            var p=so.FindProperty("maxHealth"); if(p!=null)p.floatValue=value;
            so.ApplyModifiedPropertiesWithoutUndo();
        }
        static void ConfigurePhases(BossPhaseController phases)
        {
            var so=new SerializedObject(phases);
            var p=so.FindProperty("phases");
            p.arraySize=3;
            string[] names={"Sepulchral Awakening","Memory Shatter","King Beyond Death"};
            float[] thresholds={1f,.65f,.3f};
            float[] multipliers={1f,1.25f,1.6f};
            string[] triggers={"PhaseOne","PhaseTwo","PhaseThree"};
            for(int i=0;i<3;i++)
            {
                var e=p.GetArrayElementAtIndex(i);
                e.FindPropertyRelative("EnterAtHealthRatio").floatValue=thresholds[i];
                e.FindPropertyRelative("PhaseName").stringValue=names[i];
                e.FindPropertyRelative("DamageMultiplier").floatValue=multipliers[i];
                e.FindPropertyRelative("AnimationPlaceholder").FindPropertyRelative("AnimatorTrigger").stringValue=triggers[i];
            }
            so.ApplyModifiedPropertiesWithoutUndo();
        }
        static void ConfigureAttacks(BossCombatController boss)
        {
            var so=new SerializedObject(boss);
            var p=so.FindProperty("attacks"); p.arraySize=3;
            string[] ids={"MALAKAR_GRAVE_CLEAVE","MALAKAR_SOUL_PULSE","MALAKAR_KINGS_WRATH"};
            float[] ranges={4.5f,7f,6f}, damages={38f,28f,52f}, telegraphs={1.25f,1.6f,2f}, cooldowns={3.8f,5f,7f};
            for(int i=0;i<3;i++)
            {
                var e=p.GetArrayElementAtIndex(i);
                e.FindPropertyRelative("attackId").stringValue=ids[i];
                e.FindPropertyRelative("shape").enumValueIndex=i==1?0:1;
                e.FindPropertyRelative("range").floatValue=ranges[i];
                e.FindPropertyRelative("damage").floatValue=damages[i];
                e.FindPropertyRelative("telegraphSeconds").floatValue=telegraphs[i];
                e.FindPropertyRelative("cooldownSeconds").floatValue=cooldowns[i];
                e.FindPropertyRelative("coneAngle").floatValue=i==2?135f:95f;
            }
            so.ApplyModifiedPropertiesWithoutUndo();
        }
        static AnimatorController BuildAnimator()
        {
            var c=AnimatorController.CreateAnimatorControllerAtPath(Root+"/AC_Malakar.controller");
            c.AddParameter("PhaseOne",AnimatorControllerParameterType.Trigger);
            c.AddParameter("PhaseTwo",AnimatorControllerParameterType.Trigger);
            c.AddParameter("PhaseThree",AnimatorControllerParameterType.Trigger);
            c.AddParameter("Attack",AnimatorControllerParameterType.Trigger);
            c.AddParameter("Death",AnimatorControllerParameterType.Trigger);
            var sm=c.layers[0].stateMachine;
            var idle=sm.defaultState; idle.name="Malakar_Idle";
            foreach(string name in new[]{"PhaseOne","PhaseTwo","PhaseThree","Attack","Death"})
            {
                var state=sm.AddState("Malakar_"+name);
                var tr=idle.AddTransition(state); tr.hasExitTime=false;
                tr.AddCondition(AnimatorConditionMode.If,0,name);
                if(name!="Death"){var back=state.AddTransition(idle);back.hasExitTime=true;back.exitTime=.9f;}
            }
            return c;
        }
        static Transform Bone(string n,Transform p,Vector3 pos){var g=new GameObject(n);g.transform.SetParent(p,false);g.transform.localPosition=pos;return g.transform;}
        static void Part(string n,PrimitiveType type,Transform parent,Vector3 pos,Vector3 scale,Material mat)
        {var g=GameObject.CreatePrimitive(type);g.name=n;g.transform.SetParent(parent,false);g.transform.localPosition=pos;g.transform.localScale=scale;g.GetComponent<Renderer>().sharedMaterial=mat;var col=g.GetComponent<Collider>();if(col)Object.DestroyImmediate(col);}
        static Material Mat(string n,Color color,bool transparent=false)
        {
            var path=Root+"/Materials/"+n+".mat";var m=AssetDatabase.LoadAssetAtPath<Material>(path);
            if(m==null){var sh=Shader.Find("Universal Render Pipeline/Lit");if(sh==null)sh=Shader.Find("Standard");m=new Material(sh);AssetDatabase.CreateAsset(m,path);}
            m.color=color;if(transparent){m.SetFloat("_Surface",1);m.renderQueue=3000;}EditorUtility.SetDirty(m);return m;
        }
        static void EnsureFolders()
        {
            string[] fs={"Assets/_AEVARYN","Assets/_AEVARYN/Generated","Assets/_AEVARYN/Generated/Valtherion",Root,Root+"/Materials"};
            foreach(var f in fs)if(!AssetDatabase.IsValidFolder(f)){int s=f.LastIndexOf('/');AssetDatabase.CreateFolder(f.Substring(0,s),f.Substring(s+1));}
        }
    }
}
#endif
