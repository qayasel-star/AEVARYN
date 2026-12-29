#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEngine;

namespace AEVARYN.EditorTools
{
    public static class ValtherionArtKitBuilder
    {
        private const string Root = "Assets/_AEVARYN/Art/Environment/Valtherion";
        private const string Materials = Root + "/Materials";
        private const string Prefabs = Root + "/Prefabs";

        [MenuItem("AEVARYN/Valtherion/Build Environment Greybox Art Kit")]
        public static void Build()
        {
            Directory.CreateDirectory(Materials);
            Directory.CreateDirectory(Prefabs);
            AssetDatabase.Refresh();

            Material bark = MakeMaterial("MAT_VAL_Bark", new Color(0.24f,0.16f,0.10f), 0.05f);
            Material leafA = MakeMaterial("MAT_VAL_Leaf_Deep", new Color(0.12f,0.29f,0.16f), 0.08f);
            Material leafB = MakeMaterial("MAT_VAL_Leaf_Light", new Color(0.27f,0.43f,0.20f), 0.08f);
            Material stone = MakeMaterial("MAT_VAL_Limestone", new Color(0.63f,0.60f,0.51f), 0.12f);
            Material moss = MakeMaterial("MAT_VAL_Moss", new Color(0.20f,0.31f,0.16f), 0.02f);
            Material flower = MakeMaterial("MAT_VAL_Wildflower", new Color(0.76f,0.63f,0.77f), 0.03f);

            SavePrefab(CreateTree("Oak_Young", bark, leafA, leafB, 0.75f), "Oak_Young.prefab");
            SavePrefab(CreateTree("Oak_Ancient", bark, leafA, leafB, 1.45f), "Oak_Ancient.prefab");
            SavePrefab(CreateRock("Limestone_Rock", stone, moss), "Limestone_Rock.prefab");
            SavePrefab(CreateFlower("Brumaverde_Wildflower", flower, moss), "Brumaverde_Wildflower.prefab");

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            EditorUtility.DisplayDialog("AEVARYN Art Kit",
                "Valtherion greybox environment kit generated. These are optimized blockout assets for layout and lighting iteration, not final sculpted production models.",
                "OK");
        }

        private static Material MakeMaterial(string name, Color color, float metallic)
        {
            string path = Materials + "/" + name + ".mat";
            var existing = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (existing != null) return existing;
            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null) shader = Shader.Find("Standard");
            var mat = new Material(shader) { name = name, color = color };
            if (mat.HasProperty("_Metallic")) mat.SetFloat("_Metallic", metallic);
            if (mat.HasProperty("_Smoothness")) mat.SetFloat("_Smoothness", 0.22f);
            AssetDatabase.CreateAsset(mat, path);
            return mat;
        }

        private static GameObject CreateTree(string name, Material bark, Material leafA, Material leafB, float scale)
        {
            var root = new GameObject(name);
            root.transform.localScale = Vector3.one * scale;
            AddPrimitive(root.transform, PrimitiveType.Cylinder, "Trunk", new Vector3(0,1.35f,0),
                new Vector3(0.32f,1.35f,0.32f), bark);
            AddPrimitive(root.transform, PrimitiveType.Sphere, "Lower_Canopy", new Vector3(0,2.7f,0),
                new Vector3(2.0f,2.1f,1.9f), leafA);
            AddPrimitive(root.transform, PrimitiveType.Sphere, "Upper_Canopy", new Vector3(0.12f,3.65f,0.08f),
                new Vector3(1.45f,1.65f,1.5f), leafB);
            AddPrimitive(root.transform, PrimitiveType.Sphere, "Side_Canopy", new Vector3(-0.72f,2.95f,0.12f),
                new Vector3(1.2f,1.3f,1.2f), leafB);
            return root;
        }

        private static GameObject CreateRock(string name, Material stone, Material moss)
        {
            var root = new GameObject(name);
            var a = AddPrimitive(root.transform, PrimitiveType.Sphere, "Main_Stone", new Vector3(0,0.55f,0),
                new Vector3(1.8f,1.0f,1.35f), stone);
            a.transform.localRotation = Quaternion.Euler(8,18,12);
            AddPrimitive(root.transform, PrimitiveType.Sphere, "Moss_Patch", new Vector3(0.12f,0.98f,0.1f),
                new Vector3(0.75f,0.12f,0.65f), moss);
            return root;
        }

        private static GameObject CreateFlower(string name, Material petals, Material stem)
        {
            var root = new GameObject(name);
            AddPrimitive(root.transform, PrimitiveType.Cylinder, "Stem", new Vector3(0,0.28f,0),
                new Vector3(0.035f,0.28f,0.035f), stem);
            for (int i=0;i<5;i++)
            {
                float angle = i * 72f * Mathf.Deg2Rad;
                AddPrimitive(root.transform, PrimitiveType.Sphere, "Petal_"+i,
                    new Vector3(Mathf.Cos(angle)*0.12f,0.57f,Mathf.Sin(angle)*0.12f),
                    new Vector3(0.16f,0.08f,0.11f), petals);
            }
            return root;
        }

        private static GameObject AddPrimitive(Transform parent, PrimitiveType type, string name,
            Vector3 position, Vector3 scale, Material material)
        {
            var obj = GameObject.CreatePrimitive(type);
            obj.name = name;
            obj.transform.SetParent(parent, false);
            obj.transform.localPosition = position;
            obj.transform.localScale = scale;
            obj.GetComponent<Renderer>().sharedMaterial = material;
            var collider = obj.GetComponent<Collider>();
            if (collider != null) Object.DestroyImmediate(collider);
            return obj;
        }

        private static void SavePrefab(GameObject source, string filename)
        {
            string path = Prefabs + "/" + filename;
            PrefabUtility.SaveAsPrefabAsset(source, path);
            Object.DestroyImmediate(source);
        }
    }
}
#endif
