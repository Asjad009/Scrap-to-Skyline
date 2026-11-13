using System.IO;
using Games.ScrapToSkyline.Gameplay;
using UnityEditor;
using UnityEngine;
namespace Games.ScrapToSkyline.Editor
{
    public static class RestorationIntegrationBuilder
    {
        const string Art="Assets/Games/ScrapToSkyline/Content/Art/RestorationKit";
        public static void Build()
        {
            RestorationKitBuilder.BuildAll();
            var go=new GameObject("RestorationVisuals");
            try
            {
                var view=go.AddComponent<RestorationPresentation>();var so=new SerializedObject(view);
                foreach(string state in new[]{"damaged","restored"})
                {
                    var list=so.FindProperty("_"+state+"Prefabs");list.arraySize=3;int j=0;
                    foreach(string job in new[]{"Bench","Awning","Pavilion"})list.GetArrayElementAtIndex(j++).objectReferenceValue=AssetDatabase.LoadAssetAtPath<GameObject>(Art+"/Prefabs/"+job+"_"+(state=="damaged"?"Damaged":"Restored")+".prefab");
                }
                so.FindProperty("_classic").objectReferenceValue=Accent(AccentRegistry.DefaultId);
                so.FindProperty("_milestone").objectReferenceValue=Accent(AccentRegistry.MilestoneId);
                so.ApplyModifiedPropertiesWithoutUndo();
                PrefabUtility.SaveAsPrefabAsset(go,"Assets/Games/ScrapToSkyline/Content/Resources/RestorationVisuals.prefab");
                AssetDatabase.SaveAssets();Debug.Log("STS_RESTORATION_INTEGRATED_ASSETS_READY");
            }
            finally{Object.DestroyImmediate(go);}
        }
        static Material Accent(string id)
        {
            string texPath=Art+"/Textures/T_Pavilion_"+id+".png";
            var texture=new Texture2D(2,2,TextureFormat.RGBA32,false);
            try
            {
                texture.LoadImage(File.ReadAllBytes(Art+"/Textures/T_RestorationKit_Palette.png"));
                var def=AccentRegistry.GetDefinition(id);
                for(int index=0;index<16;index++)
                {
                    if(index!=12&&index!=13&&index!=9)continue;
                    Color color=index==9?def.FinialColor:def.RoofColor;
                    if(index==13)color=Color.Lerp(color,Color.white,.25f);
                    for(int y=index/4*64;y<(index/4+1)*64;y++)for(int x=index%4*64;x<(index%4+1)*64;x++)texture.SetPixel(x,y,color);
                }
                texture.Apply();File.WriteAllBytes(texPath,texture.EncodeToPNG());
            }
            finally{Object.DestroyImmediate(texture);}
            AssetDatabase.ImportAsset(texPath);
            var importer=(TextureImporter)AssetImporter.GetAtPath(texPath);importer.filterMode=FilterMode.Point;importer.mipmapEnabled=false;importer.isReadable=false;importer.textureCompression=TextureImporterCompression.Uncompressed;importer.SaveAndReimport();
            string path=Art+"/Materials/MAT_Pavilion_"+id+".mat";var mat=AssetDatabase.LoadAssetAtPath<Material>(path);
            if(mat==null){mat=new Material(AssetDatabase.LoadAssetAtPath<Material>(Art+"/Materials/MAT_RestorationKit_Shared.mat"));AssetDatabase.CreateAsset(mat,path);}
            mat.SetTexture("_BaseMap",AssetDatabase.LoadAssetAtPath<Texture2D>(texPath));EditorUtility.SetDirty(mat);return mat;
        }
    }
}
