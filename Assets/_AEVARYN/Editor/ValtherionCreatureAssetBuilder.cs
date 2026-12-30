#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

namespace AEVARYN.EditorTools
{
    /// <summary>
    /// Generates three low-poly, transform-rigged Valtherion creature prefabs and editable
    /// Generic animation clips. These are usable production-blockout assets, not final sculpted characters.
    /// </summary>
    public static class ValtherionCreatureAssetBuilder
    {
        const string Root = "Assets/_AEVARYN/Generated/Valtherion/Creatures";
        static Material fur, dark, bone, leaf, glow, slime;

        [MenuItem("AEVARYN/Valtherion/Build Brumaverde Creature Pack")]
        public static void Build()
        {
            EnsureFolders();
            fur = Mat("MAT_VAL_Wolf_Fur", new Color(.22f,.29f,.31f));
            dark = Mat("MAT_VAL_Creature_Dark", new Color(.075f,.095f,.11f));
            bone = Mat("MAT_VAL_Bone", new Color(.63f,.59f,.46f));
            leaf = Mat("MAT_VAL_Treant_Bark", new Color(.19f,.12f,.065f));
            glow = Mat("MAT_VAL_Eyes_Glow", new Color(.95f,.24f,.055f), true);
            slime = Mat("MAT_VAL_Slime", new Color(.18f,.55f,.34f,.82f), true);

            BuildWolf();
            BuildSlime();
            BuildTreant();
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[AEVARYN] Brumaverde creature pack generated: wolf, slime and corrupted treant. Review meshes, colliders and clips in Unity.");
        }

        static void EnsureFolders()
        {
            string[] folders = {
                "Assets/_AEVARYN","Assets/_AEVARYN/Generated","Assets/_AEVARYN/Generated/Valtherion",Root,
                Root+"/Materials",Root+"/Animations",Root+"/Controllers"
            };
            foreach (var folder in folders)
                if (!AssetDatabase.IsValidFolder(folder))
                {
                    int slash = folder.LastIndexOf('/');
                    AssetDatabase.CreateFolder(folder.Substring(0, slash), folder.Substring(slash + 1));
                }
        }

        static Material Mat(string name, Color color, bool transparent = false)
        {
            string path = Root + "/Materials/" + name + ".mat";
            var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (mat == null)
            {
                var shader = Shader.Find("Universal Render Pipeline/Lit");
                if (shader == null) shader = Shader.Find("Standard");
                mat = new Material(shader);
                AssetDatabase.CreateAsset(mat, path);
            }
            mat.name = name;
            mat.color = color;
            if (transparent)
            {
                mat.SetFloat("_Surface", 1f);
                mat.renderQueue = 3000;
            }
            EditorUtility.SetDirty(mat);
            return mat;
        }

        static GameObject RootObject(string name)
        {
            var root = new GameObject(name);
            root.AddComponent<Animator>().applyRootMotion = false;
            return root;
        }

        static Transform Bone(string name, Transform parent, Vector3 local)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = local;
            return go.transform;
        }

        static void Part(string name, PrimitiveType type, Transform parent, Vector3 pos, Vector3 scale, Material mat)
        {
            var go = GameObject.CreatePrimitive(type);
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            go.transform.localScale = scale;
            var renderer = go.GetComponent<Renderer>();
            renderer.sharedMaterial = mat;
            var collider = go.GetComponent<Collider>();
            if (collider != null) Object.DestroyImmediate(collider);
        }

        static void Save(GameObject root, string id)
        {
            var capsule = root.AddComponent<CapsuleCollider>();
            capsule.center = new Vector3(0,.65f,0);
            capsule.height = 1.3f;
            capsule.radius = .42f;
            var health = root.AddComponent<AEVARYN.Combat.HealthComponent>();
            var clips = new Dictionary<string, AnimationClip>();
            clips["Idle"] = Clip(id+"_Idle", 1.8f, new Track("Body", 0, .0f, .035f));
            clips["Move"] = Clip(id+"_Move", .72f, new Track("Body", 0, -.04f, .04f),
                new Track("LegFrontL", 1, -28f, 28f), new Track("LegFrontR", 1, 28f, -28f),
                new Track("LegBackL", 1, 28f, -28f), new Track("LegBackR", 1, -28f, 28f));
            clips["Attack"] = Clip(id+"_Attack", .65f, new Track("Head", 1, -12f, 32f), new Track("Body", 1, 0f, -8f));
            clips["Hit"] = Clip(id+"_Hit", .32f, new Track("", 1, 0f, -12f));
            clips["Death"] = Clip(id+"_Death", 1.1f, new Track("", 2, 0f, 82f));
            foreach (var pair in clips)
                AssetDatabase.CreateAsset(pair.Value, Root+"/Animations/"+pair.Value.name+".anim");
            var controller = new AnimatorController();
            controller.name = id+"_Controller";
            controller.AddParameter("MoveSpeed", AnimatorControllerParameterType.Float);
            controller.AddParameter("Attack", AnimatorControllerParameterType.Trigger);
            controller.AddParameter("Hit", AnimatorControllerParameterType.Trigger);
            controller.AddParameter("Death", AnimatorControllerParameterType.Trigger);
            var sm = controller.layers[0].stateMachine;
            var idle = sm.AddState("Idle"); idle.motion = clips["Idle"]; sm.defaultState = idle;
            var move = sm.AddState("Move"); move.motion = clips["Move"];
            var attack = sm.AddState("Attack"); attack.motion = clips["Attack"];
            var hit = sm.AddState("Hit"); hit.motion = clips["Hit"];
            var death = sm.AddState("Death"); death.motion = clips["Death"];
            var toMove = idle.AddTransition(move); toMove.hasExitTime = false; toMove.AddCondition(AnimatorConditionMode.Greater, .1f, "MoveSpeed");
            var toIdle = move.AddTransition(idle); toIdle.hasExitTime = false; toIdle.AddCondition(AnimatorConditionMode.Less, .1f, "MoveSpeed");
            var toAttack = idle.AddTransition(attack); toAttack.hasExitTime = false; toAttack.AddCondition(AnimatorConditionMode.If, 0, "Attack");
            var toHit = idle.AddTransition(hit); toHit.hasExitTime = false; toHit.AddCondition(AnimatorConditionMode.If, 0, "Hit");
            var toDeath = idle.AddTransition(death); toDeath.hasExitTime = false; toDeath.AddCondition(AnimatorConditionMode.If, 0, "Death");
            foreach (var state in new[]{move,attack,hit})
            {
                var t = state.AddTransition(idle); t.hasExitTime = true; t.exitTime = .9f;
            }
            root.GetComponent<Animator>().runtimeAnimatorController = controller;
            AssetDatabase.CreateAsset(controller, Root+"/Controllers/"+id+"_Controller.controller");
            PrefabUtility.SaveAsPrefabAsset(root, Root+"/PF_"+id+".prefab");
            Object.DestroyImmediate(root);
        }

        struct Track
        {
            public string path; public int axis; public float from; public float to;
            public Track(string p, int a, float f, float t) { path=p; axis=a; from=f; to=t; }
        }

        static AnimationClip Clip(string name, float length, params Track[] tracks)
        {
            var clip = new AnimationClip { name=name, legacy=false, frameRate=30f };
            foreach (var track in tracks)
            {
                string property = track.axis == 0 ? "m_LocalPosition.y" : track.axis == 1 ? "localEulerAnglesRaw.x" : "localEulerAnglesRaw.z";
                var curve = AnimationCurve.EaseInOut(0, track.from, length*.5f, track.to);
                curve.AddKey(length, track.from);
                clip.SetCurve(track.path, typeof(Transform), property, curve);
            }
            return clip;
        }

        static void BuildWolf()
        {
            var root = RootObject("PF_MON_VAL_Wolf_01");
            var body = Bone("Body", root.transform, new Vector3(0,.72f,0));
            Part("Torso", PrimitiveType.Sphere, body, Vector3.zero, new Vector3(.58f,.48f,1.02f), fur);
            var head = Bone("Head", body, new Vector3(0,.12f,.55f));
            Part("Skull", PrimitiveType.Sphere, head, new Vector3(0,.08f,.12f), new Vector3(.38f,.34f,.43f), fur);
            Part("Muzzle", PrimitiveType.Cube, head, new Vector3(0,-.02f,.39f), new Vector3(.2f,.16f,.32f), dark);
            Part("EyeL", PrimitiveType.Sphere, head, new Vector3(-.15f,.13f,.28f), Vector3.one*.07f, glow);
            Part("EyeR", PrimitiveType.Sphere, head, new Vector3(.15f,.13f,.28f), Vector3.one*.07f, glow);
            Legs(body, fur, .24f, .38f);
            Save(root, "MON_VAL_Wolf_01");
        }

        static void Legs(Transform body, Material mat, float x, float length)
        {
            string[] names={"LegFrontL","LegFrontR","LegBackL","LegBackR"};
            Vector3[] p={new Vector3(-x,-.18f,.34f),new Vector3(x,-.18f,.34f),new Vector3(-x,-.18f,-.35f),new Vector3(x,-.18f,-.35f)};
            for(int i=0;i<4;i++)
            {
                var leg=Bone(names[i],body,p[i]);
                Part("Upper",PrimitiveType.Capsule,leg,new Vector3(0,-length*.35f,0),new Vector3(.17f,length*.65f,.17f),mat);
                Part("Paw",PrimitiveType.Sphere,leg,new Vector3(0,-length*.78f,.035f),new Vector3(.2f,.12f,.25f),dark);
            }
        }

        static void BuildSlime()
        {
            var root = RootObject("PF_MON_VAL_Slime_01");
            var body = Bone("Body",root.transform,new Vector3(0,.42f,0));
            Part("GelBody",PrimitiveType.Sphere,body,Vector3.zero,new Vector3(.82f,.72f,.82f),slime);
            Part("Core",PrimitiveType.Sphere,body,new Vector3(0,-.04f,.12f),new Vector3(.28f,.32f,.28f),glow);
            Part("EyeL",PrimitiveType.Sphere,body,new Vector3(-.2f,.1f,.34f),Vector3.one*.09f,dark);
            Part("EyeR",PrimitiveType.Sphere,body,new Vector3(.2f,.1f,.34f),Vector3.one*.09f,dark);
            Save(root,"MON_VAL_Slime_01");
        }

        static void BuildTreant()
        {
            var root = RootObject("PF_MON_VAL_Treant_01");
            var body = Bone("Body",root.transform,new Vector3(0,.85f,0));
            Part("TrunkTorso",PrimitiveType.Cylinder,body,new Vector3(0,0,0),new Vector3(.65f,.8f,.58f),leaf);
            var head=Bone("Head",body,new Vector3(0,.55f,.04f));
            Part("BarkMask",PrimitiveType.Sphere,head,Vector3.zero,new Vector3(.52f,.42f,.42f),leaf);
            Part("EyeL",PrimitiveType.Sphere,head,new Vector3(-.16f,.04f,.2f),Vector3.one*.09f,glow);
            Part("EyeR",PrimitiveType.Sphere,head,new Vector3(.16f,.04f,.2f),Vector3.one*.09f,glow);
            var armL=Bone("ArmL",body,new Vector3(-.38f,.28f,0));
            var armR=Bone("ArmR",body,new Vector3(.38f,.28f,0));
            Part("BranchL",PrimitiveType.Cylinder,armL,new Vector3(-.18f,-.2f,0),new Vector3(.17f,.65f,.17f),leaf);
            Part("BranchR",PrimitiveType.Cylinder,armR,new Vector3(.18f,-.2f,0),new Vector3(.17f,.65f,.17f),leaf);
            Part("RootLegL",PrimitiveType.Capsule,body,new Vector3(-.2f,-.62f,0),new Vector3(.25f,.7f,.25f),leaf);
            Part("RootLegR",PrimitiveType.Capsule,body,new Vector3(.2f,-.62f,0),new Vector3(.25f,.7f,.25f),leaf);
            Save(root,"MON_VAL_Treant_01");
        }
    }
}
#endif
