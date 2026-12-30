#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using AEVARYN.Combat;
using AEVARYN.Creatures;
using AEVARYN.Player;
using AEVARYN.UI;

namespace AEVARYN.EditorTools
{
    public static class ValtherionPrototypeSceneBuilder
    {
        private const string SceneFolder = "Assets/_AEVARYN/Scenes/Regions/Valtherion";
        private const string ScenePath = SceneFolder + "/VAL_Brumaverde_Prototype.unity";

        [MenuItem("AEVARYN/Valtherion/Create Playable Brumaverde Prototype")]
        public static void Create()
        {
            if (!Directory.Exists(SceneFolder)) Directory.CreateDirectory(SceneFolder);
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.48f, 0.54f, 0.47f);
            RenderSettings.fog = true;
            RenderSettings.fogColor = new Color(0.56f, 0.66f, 0.63f);
            RenderSettings.fogMode = FogMode.Exponential;
            RenderSettings.fogDensity = 0.009f;

            var ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
            ground.name = "Brumaverde_Ground";
            ground.transform.localScale = new Vector3(12f, 1f, 12f);
            ground.GetComponent<Renderer>().sharedMaterial = MakeMaterial("MAT_VAL_Grass", new Color(0.23f,0.34f,0.22f));

            var path = GameObject.CreatePrimitive(PrimitiveType.Cube);
            path.name = "Ancient_Path";
            path.transform.position = new Vector3(0f,0.03f,8f);
            path.transform.localScale = new Vector3(5f,0.08f,24f);
            path.GetComponent<Renderer>().sharedMaterial = MakeMaterial("MAT_VAL_StonePath", new Color(0.48f,0.45f,0.37f));

            CreateTree(new Vector3(-7f,0f,5f), 1.25f);
            CreateTree(new Vector3(7f,0f,8f), 1.5f);
            CreateTree(new Vector3(-9f,0f,-5f), 1.8f);
            CreateTree(new Vector3(9f,0f,-7f), 1.2f);
            CreateTree(new Vector3(-4f,0f,15f), 1.1f);
            CreateTree(new Vector3(5f,0f,18f), 1.4f);

            var ruins = GameObject.CreatePrimitive(PrimitiveType.Cube);
            ruins.name = "Old_Roadside_Ruins";
            ruins.transform.position = new Vector3(0f,1.5f,22f);
            ruins.transform.localScale = new Vector3(7f,3f,1f);
            ruins.GetComponent<Renderer>().sharedMaterial = MakeMaterial("MAT_VAL_Ruins", new Color(0.58f,0.55f,0.46f));

            var player = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            player.name = "Player_Prototype";
            player.transform.position = new Vector3(0f,1f,-5f);
            player.GetComponent<Renderer>().sharedMaterial = MakeMaterial("MAT_Player_Prototype", new Color(0.16f,0.34f,0.68f));
            var capsuleCollider = player.GetComponent<CapsuleCollider>();
            Object.DestroyImmediate(capsuleCollider);
            var controller = player.AddComponent<CharacterController>();
            controller.height = 2f;
            controller.radius = 0.42f;
            controller.center = Vector3.zero;
            var playerHealth = player.AddComponent<HealthComponent>();
            playerHealth.SetMaxHealth(150f, true);
            player.AddComponent<PrototypePlayerController>();
            player.AddComponent<PrototypePlayerAttack>();
            player.AddComponent<PlayerDodgeController>();
            var combatActions = player.AddComponent<PlayerCombatActions>();
            combatActions.Configure(player.GetComponent<PlayerDodgeController>(), player.GetComponent<PlayerAnimationDriver>());
            player.AddComponent<PlayerInteractionController>();
            player.AddComponent<ExperienceRewardReceiver>();

            var enemy = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            enemy.name = "Brumaverde_Wolf_Prototype";
            enemy.transform.position = new Vector3(3f,1f,4f);
            enemy.GetComponent<Renderer>().sharedMaterial = MakeMaterial("MAT_VAL_Enemy", new Color(0.42f,0.22f,0.18f));
            var enemyHealth = enemy.AddComponent<HealthComponent>();
            enemyHealth.SetMaxHealth(100f, false);
            var brain = enemy.AddComponent<CreatureBrain>();
            brain.SetTarget(player.transform);

            var cameraObject = new GameObject("ThirdPersonCamera");
            var camera = cameraObject.AddComponent<Camera>();
            camera.fieldOfView = 65f;
            camera.nearClipPlane = 0.1f;
            camera.farClipPlane = 350f;
            cameraObject.AddComponent<AudioListener>();
            var rig = cameraObject.AddComponent<PrototypeCameraRig>();
            rig.SetTarget(player.transform, player.GetComponent<PrototypePlayerController>());

            var attackHud = new GameObject("PrototypeHUD");
            var hud = attackHud.AddComponent<PrototypeAttackHud>();
            hud.SetAttack(player.GetComponent<PrototypePlayerAttack>());
            var combatHud = attackHud.AddComponent<PrototypeCombatHud>();
            combatHud.Configure(playerHealth, player.GetComponent<PlayerDodgeController>(), combatActions);

            var sun = new GameObject("Valtherion_Sun").AddComponent<Light>();
            sun.type = LightType.Directional;
            sun.intensity = 1.25f;
            sun.transform.rotation = Quaternion.Euler(48f,-32f,0f);
            sun.shadows = LightShadows.Soft;

            var spawn = new GameObject("PlayerSpawn").transform;
            spawn.position = player.transform.position;

            EditorSceneManager.SaveScene(scene, ScenePath);
            var sceneAsset = AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath);
            var buildScenes = new System.Collections.Generic.List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
            if (!buildScenes.Exists(s => s.path == ScenePath))
                buildScenes.Add(new EditorBuildSettingsScene(ScenePath, true));
            EditorBuildSettings.scenes = buildScenes.ToArray();
            AssetDatabase.SaveAssets();
            EditorUtility.DisplayDialog("AEVARYN — Valtherion",
                "Brumaverde playable prototype scene created. This is a greybox test scene, not final art. Press Play to test movement, camera, attack and enemy AI.",
                "OK");
            Selection.activeGameObject = player;
        }

        private static void CreateTree(Vector3 position, float scale)
        {
            var root = new GameObject("Oak_Prototype");
            root.transform.position = position;
            var trunk = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            trunk.transform.SetParent(root.transform, false);
            trunk.transform.localPosition = new Vector3(0f,1.6f*scale,0f);
            trunk.transform.localScale = new Vector3(0.48f*scale,1.6f*scale,0.48f*scale);
            trunk.GetComponent<Renderer>().sharedMaterial = MakeMaterial("MAT_VAL_Bark", new Color(0.27f,0.19f,0.12f));
            var crown = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            crown.transform.SetParent(root.transform, false);
            crown.transform.localPosition = new Vector3(0f,3.6f*scale,0f);
            crown.transform.localScale = new Vector3(3.1f,3.4f,3.1f)*scale;
            crown.GetComponent<Renderer>().sharedMaterial = MakeMaterial("MAT_VAL_Leaves", new Color(0.18f,0.34f,0.19f));
        }

        private static Material MakeMaterial(string name, Color color)
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null) shader = Shader.Find("Standard");
            var material = new Material(shader) { name = name, color = color };
            return material;
        }
    }
}
#endif
