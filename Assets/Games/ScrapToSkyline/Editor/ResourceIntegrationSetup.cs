using System;
using Studio.Core.Inventory;
using Studio.Runtime.Collection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Games.ScrapToSkyline.Editor
{
    public static class ResourceIntegrationSetup
    {
        private const string Kit="Assets/Games/ScrapToSkyline/Content/Art/ResourceKit";
        private const string Pickups="Assets/Games/ScrapToSkyline/Content/Prefabs/ResourcePickups";
        public static void Integrate()
        {
            System.IO.Directory.CreateDirectory(Pickups);AssetDatabase.Refresh();
            EditorSceneManager.OpenScene(ProjectSetup.YardPath);
            var presenter=GameObject.Find("WorkerCart").GetComponent<InventoryStackPresenter>();
            foreach(var kind in new[]{MaterialType.Wood,MaterialType.Metal})
            {
                var visual=AssetDatabase.LoadAssetAtPath<GameObject>($"{Kit}/Prefabs/{kind}Resource.prefab");
                if(visual==null)throw new InvalidOperationException("Resource visual missing: "+kind);
                var root=new GameObject(kind+"Pickup");
                try
                {
                    root.layer=LayerMask.NameToLayer("PickupQuery");
                    root.AddComponent<BoxCollider>().size=new Vector3(.45f,.25f,.70f);
                    var pickup=root.AddComponent<MaterialPickup>();
                    var data=new SerializedObject(pickup);data.FindProperty("_material").intValue=(int)kind;data.ApplyModifiedPropertiesWithoutUndo();
                    var instance=(GameObject)PrefabUtility.InstantiatePrefab(visual,root.transform);instance.transform.localPosition=Vector3.zero;
                    var wrapper=PrefabUtility.SaveAsPrefabAsset(root,$"{Pickups}/{kind}Pickup.prefab");
                    var supply=GameObject.Find(kind+"Supply").GetComponent<SupplyZone>();
                    Set(supply,"_pickupPrefab",wrapper.GetComponent<MaterialPickup>());
                    Set(presenter,kind==MaterialType.Wood?"_woodCargoPrefab":"_metalCargoPrefab",visual);
                }
                finally{UnityEngine.Object.DestroyImmediate(root);}
            }
            if(!EditorSceneManager.SaveScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene()))throw new Exception("Cannot save resource hookup");
            AssetDatabase.SaveAssets();Debug.Log("STS_RESOURCE_INTEGRATED: supplies and 3x2x2 cargo; original query envelopes retained");
        }
        private static void Set(UnityEngine.Object target,string property,UnityEngine.Object value)
        {
            var data=new SerializedObject(target);data.FindProperty(property).objectReferenceValue=value;data.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}
