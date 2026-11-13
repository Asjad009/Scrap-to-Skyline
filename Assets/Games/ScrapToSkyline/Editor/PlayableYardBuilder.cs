using System.IO;
using Games.ScrapToSkyline.Gameplay;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace Games.ScrapToSkyline.Editor
{
    public static class PlayableYardBuilder
    {
        const string Art = "Assets/Games/ScrapToSkyline/Content/Art/YardKit";
        const string ResourcesDir = "Assets/Games/ScrapToSkyline/Content/Resources";
        public static void Build()
        {
            YardKitBuilder.BuildAll();
            Directory.CreateDirectory(ResourcesDir);
            AssetDatabase.Refresh();
            var root = new GameObject("YardEnvironment");
            try
            {
                var component = root.AddComponent<YardEnvironment>();
                var serialized = new SerializedObject(component);
                serialized.FindProperty("_ground").objectReferenceValue = Material("MAT_YardGrass", new Color(0.40f, 0.67f, 0.30f));
                serialized.ApplyModifiedPropertiesWithoutUndo();
                var sand = Material("MAT_YardPath", new Color(0.82f, 0.78f, 0.63f));
                Tile(root, "Workshop court", new Vector3(0,-0.015f,5.5f),new Vector3(14,0.04f,3),sand);
                Tile(root, "Central walk",new Vector3(0,-0.015f,1),new Vector3(3,0.04f,6),sand);
                Tile(root, "Restoration court", new Vector3(0,-0.015f,-6.7f),new Vector3(14,0.04f,6),sand);
                Tile(root, "Entrance walk", new Vector3(0,-0.01f,-5.7f),new Vector3(3,0.04f,7.4f),sand);
                Place(root,"TimberBin",-5,8f,0,1.25f);
                Place(root,"MetalBin",5,8f,0,1.25f);
                Place(root,"ToolRack",-7,4.7f,30);
                Place(root,"GateDressing",0,-9.7f);
                for (int x=-7;x<=7;x+=2) Place(root,"FenceModule",x,10,0,0.85f);
                for (int z=-8;z<=8;z+=2)
                {
                    Place(root,"FenceModule",-8.2f,z,90,0.85f);
                    Place(root,"FenceModule",8.2f,z,90,0.85f);
                }
                Place(root,"WallModule",-5.8f,-9.7f);
                Place(root,"WallModule",5.8f,-9.7f);
                Place(root,"SmallTree",-7,8.7f,0,0.8f);
                Place(root,"SmallTree",7,8.7f,0,0.8f);
                Place(root,"Planter",-2.6f,8.8f);
                Place(root,"Planter",2.6f,8.8f);
                Place(root,"Shrub",-6.8f,-6.3f);
                Place(root,"Shrub",6.8f,-6.3f);
                for(int z=-8;z<=-4;z+=2) Place(root,"PavingSlab",0,z,0,0.8f);
                PrefabUtility.SaveAsPrefabAsset(root, ResourcesDir+"/YardEnvironment.prefab");
                AssetDatabase.SaveAssets();
                Debug.Log("STS_PLAYABLE_YARD_BUILT");
            }
            finally { Object.DestroyImmediate(root); }
        }
        static Material Material(string name, Color color)
        {
            string path=Art+"/Materials/"+name+".mat";
            var material=AssetDatabase.LoadAssetAtPath<Material>(path);
            if(material==null) { material=new Material(Shader.Find("Universal Render Pipeline/Lit")); AssetDatabase.CreateAsset(material,path); }
            material.SetColor("_BaseColor",color); material.SetFloat("_Smoothness",0);
            EditorUtility.SetDirty(material); return material;
        }
        static void Place(GameObject root,string name,float x,float z,float angle=0,float scale=1)
        {
            var prefab=AssetDatabase.LoadAssetAtPath<GameObject>(Art+"/Prefabs/Prefab_YardKit_"+name+".prefab");
            var obj=(GameObject)PrefabUtility.InstantiatePrefab(prefab,root.transform);
            obj.transform.localPosition=new Vector3(x,0,z);obj.transform.localRotation=Quaternion.Euler(0,angle,0);obj.transform.localScale=Vector3.one*scale;
            foreach(var c in obj.GetComponentsInChildren<Collider>()) c.enabled=false;
        }
        static void Tile(GameObject root,string name,Vector3 pos,Vector3 scale,Material mat)
        {
            var obj=GameObject.CreatePrimitive(PrimitiveType.Cube);obj.name=name;obj.transform.SetParent(root.transform,false);
            obj.transform.localPosition=pos;obj.transform.localScale=scale;Object.DestroyImmediate(obj.GetComponent<Collider>());
            var renderer=obj.GetComponent<Renderer>();renderer.sharedMaterial=mat;renderer.shadowCastingMode=ShadowCastingMode.Off;renderer.receiveShadows=false;
        }
    }
}
