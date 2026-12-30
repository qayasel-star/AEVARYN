#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace AEVARYN.EditorTools
{
    public static class ValtherionProceduralNatureBuilder
    {
        const string Root = "Assets/_AEVARYN/Generated/Valtherion/Nature";
        [MenuItem("AEVARYN/Valtherion/Generate Procedural Nature Meshes")]
        public static void Generate()
        {
            EnsureFolders();
            var bark = Mat("MAT_VAL_Bark", new Color(.19f,.105f,.055f));
            var leaf = Mat("MAT_VAL_Leaves", new Color(.19f,.39f,.14f));
            var leafLight = Mat("MAT_VAL_Leaves_Light", new Color(.31f,.49f,.19f));
            var stone = Mat("MAT_VAL_Stone", new Color(.36f,.4f,.43f));
            Tree("PF_VAL_OldOak_01", 5.2f, 2.5f, bark, leaf, leafLight);
            Tree("PF_VAL_Birch_01", 3.7f, 1.65f, bark, leaf, leafLight);
            Rock("PF_VAL_MossRock_01", 1.1f, stone, 197);
            Rock("PF_VAL_RuinsStone_01", 1.8f, stone, 431);
            AssetDatabase.SaveAssets(); AssetDatabase.Refresh();
            Debug.Log("[AEVARYN] Procedural nature meshes created. These are stylized base assets; review before release.");
        }
        static void EnsureFolders()
        {
            string[] fs={"Assets/_AEVARYN","Assets/_AEVARYN/Generated","Assets/_AEVARYN/Generated/Valtherion",Root};
            foreach(var f in fs) if(!AssetDatabase.IsValidFolder(f)){
                int s=f.LastIndexOf('/'); AssetDatabase.CreateFolder(f.Substring(0,s),f.Substring(s+1));
            }
        }
        static Material Mat(string n, Color c)
        {
            string p=Root+"/"+n+".mat"; var m=AssetDatabase.LoadAssetAtPath<Material>(p);
            if(m==null){var sh=Shader.Find("Universal Render Pipeline/Lit"); if(sh==null)sh=Shader.Find("Standard"); m=new Material(sh); m.name=n; AssetDatabase.CreateAsset(m,p);}
            m.color=c; return m;
        }
        static void Tree(string name,float h,float crown,Material bark,Material a,Material b)
        {
            var root=new GameObject(name);
            Add("Trunk",CylinderMesh(.3f,.12f,h,7),bark,root.transform,Vector3.zero);
            for(int i=0;i<10;i++){
                float ang=i*2.39996f, y=h*(.48f+(i%4)*.13f), rad=crown*(.18f+(i%3)*.09f);
                var pos=new Vector3(Mathf.Cos(ang)*rad,y,Mathf.Sin(ang)*rad);
                Add("Canopy_"+i,LeafMesh(crown*(.32f+(i%2)*.06f),crown*.42f,7+i%3),i%2==0?a:b,root.transform,pos);
            }
            PrefabUtility.SaveAsPrefabAsset(root,Root+"/"+name+".prefab"); Object.DestroyImmediate(root);
        }
        static Mesh CylinderMesh(float rb,float rt,float h,int sides)
        {
            var v=new List<Vector3>(); var t=new List<int>();
            for(int y=0;y<2;y++)for(int i=0;i<sides;i++){float q=i*Mathf.PI*2/sides,r=y==0?rb:rt;v.Add(new Vector3(Mathf.Cos(q)*r,y*h,Mathf.Sin(q)*r));}
            for(int i=0;i<sides;i++){int n=(i+1)%sides;t.Add(i);t.Add(n);t.Add(sides+i);t.Add(n);t.Add(sides+n);t.Add(sides+i);}
            var m=new Mesh{name="M_VAL_TaperedTrunk"};m.SetVertices(v);m.SetTriangles(t,0);m.RecalculateNormals();m.RecalculateBounds();return m;
        }
        static Mesh LeafMesh(float r,float h,int sides)
        {
            var v=new List<Vector3>{new Vector3(0,h,0),new Vector3(0,-h*.55f,0)};var t=new List<int>();
            for(int i=0;i<sides;i++){float q=i*Mathf.PI*2/sides;float rr=r*(.84f+.16f*Mathf.Sin(i*9.3f));v.Add(new Vector3(Mathf.Cos(q)*rr,Mathf.Sin(i*2.7f)*h*.12f,Mathf.Sin(q)*rr));}
            for(int i=0;i<sides;i++){int x=2+i,y=2+(i+1)%sides;t.Add(0);t.Add(x);t.Add(y);t.Add(1);t.Add(y);t.Add(x);}
            var m=new Mesh{name="M_VAL_FacetedCanopy"};m.SetVertices(v);m.SetTriangles(t,0);m.RecalculateNormals();m.RecalculateBounds();return m;
        }
        static void Rock(string name,float scale,Material mat,int seed)
        {
            Random.InitState(seed);var root=new GameObject(name);var v=new List<Vector3>();var t=new List<int>();
            int rings=3,sides=7;
            for(int y=0;y<rings;y++)for(int i=0;i<sides;i++){float q=i*Mathf.PI*2/sides;float rr=scale*(1f-y*.19f)*Random.Range(.78f,1.22f);v.Add(new Vector3(Mathf.Cos(q)*rr,scale*(y==0?0:y==1?.48f: .8f)+Random.Range(-.12f,.12f),Mathf.Sin(q)*rr));}
            for(int y=0;y<rings-1;y++)for(int i=0;i<sides;i++){int a=y*sides+i,b=y*sides+(i+1)%sides,c=(y+1)*sides+i,d=(y+1)*sides+(i+1)%sides;t.Add(a);t.Add(c);t.Add(b);t.Add(b);t.Add(c);t.Add(d);}
            var mesh=new Mesh{name="M_VAL_FacetedRock"};mesh.SetVertices(v);mesh.SetTriangles(t,0);mesh.RecalculateNormals();mesh.RecalculateBounds();
            Add("RockMesh",mesh,mat,root.transform,Vector3.zero);PrefabUtility.SaveAsPrefabAsset(root,Root+"/"+name+".prefab");Object.DestroyImmediate(root);
        }
        static void Add(string n,Mesh mesh,Material mat,Transform parent,Vector3 p)
        {var go=new GameObject(n);go.transform.SetParent(parent,false);go.transform.localPosition=p;go.AddComponent<MeshFilter>().sharedMesh=mesh;go.AddComponent<MeshRenderer>().sharedMaterial=mat;go.AddComponent<MeshCollider>().sharedMesh=mesh;}
    }
}
#endif