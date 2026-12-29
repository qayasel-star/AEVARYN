#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace AEVARYN.EditorTools
{
    public static class ValtherionScenarioBlockoutBuilder
    {
        private const string Folder = "Assets/_AEVARYN/Scenes/Regions/Valtherion";
        private static readonly string[] Keys = {
            "VAL_Capital","VAL_Robledal","VAL_Eldoria","VAL_WhisperHills",
            "VAL_CrystalRiver","VAL_AbandonedFortress","VAL_KingCatacombs"
        };

        [MenuItem("AEVARYN/Valtherion/Generate Remaining Scenario Blockouts")]
        public static void GenerateAll()
        {
            Directory.CreateDirectory(Folder);
            int generated = 0;
            foreach (string key in Keys)
            {
                string path = Folder + "/" + key + "_Blockout.unity";
                if (File.Exists(path)) continue;
                var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
                BuildScenario(key);
                EditorSceneManager.SaveScene(scene, path);
                generated++;
            }
            var settings = new System.Collections.Generic.List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
            foreach (string key in Keys)
            {
                string path = Folder + "/" + key + "_Blockout.unity";
                if (!settings.Exists(s => s.path == path)) settings.Add(new EditorBuildSettingsScene(path, false));
            }
            EditorBuildSettings.scenes = settings.ToArray();
            AssetDatabase.SaveAssets();
            EditorUtility.DisplayDialog("AEVARYN — Valtherion",
                generated + " scenario blockout scenes generated. They are layout prototypes; final art, collision, navigation, lighting bake and gameplay dressing remain production tasks.",
                "OK");
        }

        private static void BuildScenario(string key)
        {
            bool dungeon = key == "VAL_KingCatacombs";
            Color groundColor = dungeon ? new Color(0.19f,0.18f,0.23f) :
                key == "VAL_Eldoria" ? new Color(0.47f,0.43f,0.25f) :
                key == "VAL_CrystalRiver" ? new Color(0.22f,0.36f,0.34f) :
                new Color(0.25f,0.34f,0.22f);
            Material ground = MakeMaterial("MAT_"+key+"_Ground", groundColor);
            Material stone = MakeMaterial("MAT_"+key+"_Stone", dungeon ?
                new Color(0.31f,0.29f,0.34f) : new Color(0.58f,0.55f,0.47f));
            var floor = GameObject.CreatePrimitive(PrimitiveType.Plane);
            floor.name = key+"_Terrain";
            floor.transform.localScale = new Vector3(14,1,14);
            floor.GetComponent<Renderer>().sharedMaterial = ground;

            var path = GameObject.CreatePrimitive(PrimitiveType.Cube);
            path.name = key+"_MainRoute";
            path.transform.position = new Vector3(0,0.04f,0);
            path.transform.localScale = new Vector3(dungeon?3f:4f,0.08f,48f);
            path.GetComponent<Renderer>().sharedMaterial = stone;

            if (key == "VAL_Capital") BuildCapital(stone);
            else if (key == "VAL_CrystalRiver") BuildRiver(stone);
            else if (key == "VAL_KingCatacombs") BuildCatacombs(stone);
            else if (key == "VAL_AbandonedFortress") BuildFortress(stone);
            else if (key == "VAL_WhisperHills") BuildStandingStones(stone);
            else BuildNaturalLandmarks(key, stone);

            var light = new GameObject("Key_Light").AddComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = dungeon ? 0.65f : 1.15f;
            light.color = dungeon ? new Color(0.55f,0.62f,0.9f) : new Color(1f,0.88f,0.72f);
            light.transform.rotation = Quaternion.Euler(48,-32,0);
            RenderSettings.ambientLight = dungeon ? new Color(0.16f,0.17f,0.24f) : new Color(0.48f,0.54f,0.45f);
            RenderSettings.fog = true;
            RenderSettings.fogColor = dungeon ? new Color(0.13f,0.13f,0.2f) : new Color(0.57f,0.66f,0.62f);
            RenderSettings.fogDensity = dungeon ? 0.025f : 0.008f;
        }

        private static void BuildCapital(Material stone)
        {
            Material blue=MakeMaterial("MAT_VAL_RoyalBlue",new Color(0.10f,0.20f,0.38f));
            Material gold=MakeMaterial("MAT_VAL_RoyalGold",new Color(0.68f,0.49f,0.19f));
            for(int x=-2;x<=2;x++)
            for(int z=0;z<3;z++)
            {
                var b=Cube("Capital_Building",new Vector3(x*10,2,z*12+5),new Vector3(7,4,8),stone);
                Cube("Blue_Roof",b.transform.position+Vector3.up*2.5f,new Vector3(7.6f,1,8.6f),blue);
            }
            Cube("Castle_Keep",new Vector3(0,7,32),new Vector3(18,14,14),stone);
            Cube("Castle_Crown",new Vector3(0,14.5f,32),new Vector3(18.5f,1,14.5f),gold);
        }

        private static void BuildRiver(Material stone)
        {
            Material water=MakeMaterial("MAT_VAL_CrystalWater",new Color(0.10f,0.48f,0.65f));
            Cube("Crystal_River",new Vector3(0,0.08f,0),new Vector3(11,0.12f,65),water);
            for(int z=-20;z<=20;z+=20) Cube("Stone_Bridge",new Vector3(0,0.55f,z),new Vector3(15,0.8f,2.4f),stone);
            for(int z=-25;z<=25;z+=10){Cube("Riverbank_Rock_L",new Vector3(-7,0.6f,z),new Vector3(2,1.2f,3),stone);Cube("Riverbank_Rock_R",new Vector3(7,0.6f,z+3),new Vector3(2,1.2f,3),stone);}
        }

        private static void BuildCatacombs(Material stone)
        {
            for(int z=-20;z<=25;z+=10)
            for(int x=-10;x<=10;x+=10)
            {
                Cube("Crypt_Pillar",new Vector3(x,3,z),new Vector3(1.5f,6,1.5f),stone);
                Cube("Crypt_Arch_Header",new Vector3(x,6.5f,z),new Vector3(2,1,2),stone);
            }
            Cube("Royal_Sarcophagus",new Vector3(0,1,28),new Vector3(5,2,9),stone);
        }

        private static void BuildFortress(Material stone)
        {
            for(int x=-2;x<=2;x++) Cube("Broken_Wall",new Vector3(x*7,2,20),new Vector3(6,4,1.5f),stone);
            for(int x=-1;x<=1;x++) Cube("Fortress_Tower",new Vector3(x*14,5,30),new Vector3(5,10,5),stone);
            Cube("Gatehouse",new Vector3(0,3,18),new Vector3(9,6,3),stone);
        }

        private static void BuildStandingStones(Material stone)
        {
            for(int i=0;i<11;i++)
            {
                float a=i*2.399f;
                Vector3 p=new Vector3(Mathf.Cos(a)*14,1.8f,Mathf.Sin(a)*14);
                var s=Cube("Whisper_Monolith",p,new Vector3(1.5f,3.6f,1.1f),stone);
                s.transform.rotation=Quaternion.Euler(0,i*31,8);
            }
        }

        private static void BuildNaturalLandmarks(string key, Material stone)
        {
            for(int i=0;i<18;i++)
            {
                float a=i*2.399f;
                Vector3 p=new Vector3(Mathf.Cos(a)*Random.Range(12f,26f),0,Mathf.Sin(a)*Random.Range(12f,26f));
                var rock=GameObject.CreatePrimitive(PrimitiveType.Sphere);
                rock.name=key+"_Landmark_Rock";
                rock.transform.position=p+Vector3.up*Random.Range(0.5f,1.4f);
                rock.transform.localScale=new Vector3(Random.Range(2f,5f),Random.Range(1.5f,3.5f),Random.Range(2f,5f));
                rock.GetComponent<Renderer>().sharedMaterial=stone;
            }
        }

        private static GameObject Cube(string name,Vector3 pos,Vector3 scale,Material mat)
        {
            var o=GameObject.CreatePrimitive(PrimitiveType.Cube);
            o.name=name;o.transform.position=pos;o.transform.localScale=scale;
            o.GetComponent<Renderer>().sharedMaterial=mat;return o;
        }

        private static Material MakeMaterial(string name,Color color)
        {
            string path="Assets/_AEVARYN/Art/Environment/Valtherion/Materials/"+name+".mat";
            var m=AssetDatabase.LoadAssetAtPath<Material>(path);
            if(m!=null)return m;
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            Shader shader=Shader.Find("Universal Render Pipeline/Lit");
            if(shader==null)shader=Shader.Find("Standard");
            m=new Material(shader){name=name,color=color};
            AssetDatabase.CreateAsset(m,path);return m;
        }
    }
}
#endif
