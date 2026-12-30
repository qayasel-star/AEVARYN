#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace AEVARYN.EditorTools
{
    /// <summary>Builds a modular first-pass playable scene for the Catacombs of the Buried King.</summary>
    public static class ValtherionCatacombsSceneBuilder
    {
        const string Root="Assets/_AEVARYN/Generated/Valtherion/Catacombs";
        const string ScenePath=Root+"/SCN_VAL_KingCatacombs_Blockout.unity";
        static Material stone, darkStone, gold, flame, floor, rune;

        [MenuItem("AEVARYN/Valtherion/Build King Catacombs Scene")]
        public static void Build()
        {
            EnsureFolders();
            stone=Mat("MAT_Catacombs_AshStone",new Color(.24f,.26f,.29f));
            darkStone=Mat("MAT_Catacombs_ShadowStone",new Color(.075f,.085f,.105f));
            gold=Mat("MAT_Catacombs_OldGold",new Color(.48f,.31f,.12f));
            flame=Mat("MAT_Catacombs_SoulFlame",new Color(.1f,.62f,.9f),true);
            floor=Mat("MAT_Catacombs_Floor",new Color(.17f,.18f,.2f));
            rune=Mat("MAT_Catacombs_Runes",new Color(.08f,.42f,.62f),true);

            var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
            var root=new GameObject("ROOT_KING_CATACOMBS");
            BuildRoom(root.transform,"EntranceHall",new Vector3(0,0,0),new Vector3(18,7,22),false);
            BuildRoom(root.transform,"HallOfMemory",new Vector3(0,0,31),new Vector3(16,7,18),false);
            BuildRoom(root.transform,"Sepulcher",new Vector3(0,0,62),new Vector3(25,10,25),true);
            Corridor(root.transform,new Vector3(0,0,11),new Vector3(0,0,22),6,6);
            Corridor(root.transform,new Vector3(0,0,40),new Vector3(0,0,50),6,6);
            BuildPillars(root.transform,new Vector3(0,0,0),18,22,6);
            BuildPillars(root.transform,new Vector3(0,0,31),16,18,5);
            BuildPillars(root.transform,new Vector3(0,0,62),25,25,8);
            BuildTorches(root.transform,new Vector3(0,0,0),18,22);
            BuildTorches(root.transform,new Vector3(0,0,31),16,18);
            BuildTorches(root.transform,new Vector3(0,0,62),25,25);
            BuildCryptProps(root.transform);
            BuildGate(root.transform,"EntranceSeal",new Vector3(0,2.2f,20),new Vector3(6,4.4f,.7f));
            BuildGate(root.transform,"SepulcherSeal",new Vector3(0,3f,50),new Vector3(7,6,.8f));
            BuildBossMarker(root.transform,new Vector3(0,0,66));
            var spawn=new GameObject("PLAYER_ENTRY");spawn.transform.SetParent(root.transform);spawn.transform.position=new Vector3(0,0,3);
            var light=new GameObject("Moonlight_Fill");light.transform.SetParent(root.transform);var dl=light.AddComponent<Light>();dl.type=LightType.Directional;dl.intensity=.32f;light.transform.rotation=Quaternion.Euler(35,-25,0);
            RenderSettings.ambientMode=UnityEngine.Rendering.AmbientMode.Flat;
            RenderSettings.ambientLight=new Color(.16f,.18f,.23f);
            EditorSceneManager.SaveScene(scene,ScenePath);
            AssetDatabase.SaveAssets();AssetDatabase.Refresh();
            Debug.Log("[AEVARYN] King Catacombs blockout scene created at "+ScenePath);
        }

        static void BuildRoom(Transform parent,string name,Vector3 center,Vector3 size,bool boss)
        {
            var room=new GameObject(name);room.transform.SetParent(parent,false);room.transform.localPosition=center;
            Cube(room.transform,"Floor",new Vector3(0,-.35f,0),new Vector3(size.x,.7f,size.z),floor,true);
            Cube(room.transform,"Ceiling",new Vector3(0,size.y,0),new Vector3(size.x,.65f,size.z),darkStone,false);
            Cube(room.transform,"NorthWall",new Vector3(0,size.y*.5f,size.z*.5f),new Vector3(size.x,size.y,.8f),stone,true);
            Cube(room.transform,"SouthWall",new Vector3(0,size.y*.5f,-size.z*.5f),new Vector3(size.x,size.y,.8f),stone,true);
            Cube(room.transform,"EastWall",new Vector3(size.x*.5f,size.y*.5f,0),new Vector3(.8f,size.y,size.z),stone,true);
            Cube(room.transform,"WestWall",new Vector3(-size.x*.5f,size.y*.5f,0),new Vector3(.8f,size.y,size.z),stone,true);
            if(boss) BuildRaisedDais(room.transform);
        }
        static void Corridor(Transform p,Vector3 a,Vector3 b,float width,float height)
        {
            Vector3 mid=(a+b)*.5f;float length=Vector3.Distance(a,b);
            Cube(p,"CryptPassageFloor",mid+Vector3.down*.35f,new Vector3(width,.7f,length),floor,true);
            Cube(p,"CryptPassageCeiling",mid+Vector3.up*height,new Vector3(width,.5f,length),darkStone,false);
            Cube(p,"PassageWallL",mid+Vector3.left*width*.5f+Vector3.up*height*.5f,new Vector3(.7f,height,length),stone,true);
            Cube(p,"PassageWallR",mid+Vector3.right*width*.5f+Vector3.up*height*.5f,new Vector3(.7f,height,length),stone,true);
        }
        static void BuildPillars(Transform p,Vector3 c,float w,float d,int count)
        {
            for(int i=0;i<count;i++)
            {
                float z=c.z-d*.38f+i*(d*.76f/Mathf.Max(1,count-1));
                foreach(float side in new[]{-1f,1f})
                {
                    Vector3 pos=new Vector3(c.x+side*w*.38f,0,z);
                    Cube(p,"Pillar_Base",pos+Vector3.up*.35f,new Vector3(1.7f,.7f,1.7f),darkStone,true);
                    Cube(p,"Pillar_Shaft",pos+Vector3.up*2.3f,new Vector3(1.15f,3.4f,1.15f),stone,true);
                    Cube(p,"Pillar_Capital",pos+Vector3.up*4.1f,new Vector3(1.65f,.55f,1.65f),gold,true);
                }
            }
        }
        static void BuildTorches(Transform p,Vector3 c,float w,float d)
        {
            for(int i=0;i<4;i++)
            {
                float z=c.z-d*.32f+i*d*.21f;
                foreach(float side in new[]{-1f,1f})
                {
                    var t=new GameObject("SoulBrazier");t.transform.SetParent(p,false);t.transform.position=new Vector3(c.x+side*w*.43f,1.1f,z);
                    var bowl=GameObject.CreatePrimitive(PrimitiveType.Cylinder);bowl.name="Brazier";bowl.transform.SetParent(t.transform,false);bowl.transform.localScale=new Vector3(.55f,.28f,.55f);bowl.GetComponent<Renderer>().sharedMaterial=gold;
                    var orb=GameObject.CreatePrimitive(PrimitiveType.Sphere);orb.name="SoulFlame";orb.transform.SetParent(t.transform,false);orb.transform.localPosition=Vector3.up*.55f;orb.transform.localScale=Vector3.one*.32f;orb.GetComponent<Renderer>().sharedMaterial=flame;Object.DestroyImmediate(orb.GetComponent<Collider>());
                    var l=t.AddComponent<Light>();l.type=LightType.Point;l.color=new Color(.15f,.55f,1f);l.range=7;l.intensity=1.4f;
                }
            }
        }
        static void BuildCryptProps(Transform p)
        {
            for(int i=0;i<7;i++)
            {
                float z=7+i*8.2f;
                var sarc=new GameObject("SealedSarcophagus_"+i);sarc.transform.SetParent(p,false);sarc.transform.position=new Vector3(i%2==0?-4.4f:4.4f,.25f,z);
                Cube(sarc.transform,"StoneCoffin",Vector3.up*.55f,new Vector3(2.2f,1.1f,3.4f),darkStone,true);
                Cube(sarc.transform,"CoffinLid",Vector3.up*1.2f,new Vector3(2.35f,.25f,3.55f),stone,true);
                Cube(sarc.transform,"RoyalSeal",new Vector3(0,1.34f,0),new Vector3(.25f,.05f,1.8f),gold,false);
            }
            for(int i=0;i<6;i++)
            {
                var runeGo=GameObject.CreatePrimitive(PrimitiveType.Cylinder);runeGo.name="FloorRune_"+i;runeGo.transform.SetParent(p,false);runeGo.transform.position=new Vector3(0,.025f,55+i*2.4f);runeGo.transform.localScale=new Vector3(2.1f,.025f,2.1f);runeGo.GetComponent<Renderer>().sharedMaterial=rune;Object.DestroyImmediate(runeGo.GetComponent<Collider>());
            }
        }
        static void BuildRaisedDais(Transform p)
        {
            Cube(p,"BuriedKingDais",new Vector3(0,.45f,6),new Vector3(8,.9f,7),darkStone,true);
            Cube(p,"RoyalAltar",new Vector3(0,1.1f,6),new Vector3(4.5f,.45f,3.5f),gold,true);
            Cube(p,"AltarRune",new Vector3(0,1.34f,6),new Vector3(2.8f,.06f,2.2f),rune,false);
        }
        static void BuildGate(Transform p,string name,Vector3 pos,Vector3 size)
        {
            var gate=new GameObject(name);gate.transform.SetParent(p,false);gate.transform.position=pos;
            var visual=GameObject.CreatePrimitive(PrimitiveType.Cube);visual.name="SealedStoneDoor";visual.transform.SetParent(gate.transform,false);visual.transform.localScale=size;visual.GetComponent<Renderer>().sharedMaterial=darkStone;
            var trigger=gate.AddComponent<BoxCollider>();trigger.isTrigger=true;trigger.size=size+new Vector3(1,1,2);
        }
        static void BuildBossMarker(Transform p,Vector3 pos)
        {
            var marker=new GameObject("MALAKAR_BOSS_PLACEMENT");marker.transform.SetParent(p,false);marker.transform.position=pos;
            var ring=GameObject.CreatePrimitive(PrimitiveType.Cylinder);ring.name="BossSummoningCircle";ring.transform.SetParent(marker.transform,false);ring.transform.localPosition=Vector3.zero;ring.transform.localScale=new Vector3(9,.035f,9);ring.GetComponent<Renderer>().sharedMaterial=rune;Object.DestroyImmediate(ring.GetComponent<Collider>());
            var spawn=new GameObject("BossSpawnPoint");spawn.transform.SetParent(marker.transform,false);spawn.transform.localPosition=new Vector3(0,0,1.5f);
        }
        static void Cube(Transform p,string n,Vector3 pos,Vector3 scale,Material m,bool collider)
        {
            var g=GameObject.CreatePrimitive(PrimitiveType.Cube);g.name=n;g.transform.SetParent(p,false);g.transform.localPosition=pos;g.transform.localScale=scale;g.GetComponent<Renderer>().sharedMaterial=m;if(!collider)Object.DestroyImmediate(g.GetComponent<Collider>());
        }
        static Material Mat(string n,Color c,bool transparent=false)
        {
            string path=Root+"/Materials/"+n+".mat";var m=AssetDatabase.LoadAssetAtPath<Material>(path);
            if(m==null){var sh=Shader.Find("Universal Render Pipeline/Lit");if(sh==null)sh=Shader.Find("Standard");m=new Material(sh);AssetDatabase.CreateAsset(m,path);}
            m.color=c;if(transparent){m.SetFloat("_Surface",1);m.renderQueue=3000;}EditorUtility.SetDirty(m);return m;
        }
        static void EnsureFolders()
        {
            string[] fs={"Assets/_AEVARYN","Assets/_AEVARYN/Generated","Assets/_AEVARYN/Generated/Valtherion",Root,Root+"/Materials"};
            foreach(var f in fs)if(!AssetDatabase.IsValidFolder(f)){int s=f.LastIndexOf('/');AssetDatabase.CreateFolder(f.Substring(0,s),f.Substring(s+1));}
        }
    }
}
#endif
