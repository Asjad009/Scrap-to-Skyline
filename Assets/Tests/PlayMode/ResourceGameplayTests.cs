using System;
using System.Collections;
using System.IO;
using System.Linq;
using Games.ScrapToSkyline.Composition;
using Games.ScrapToSkyline.Gameplay;
using NUnit.Framework;
using Studio.Core.Inventory;
using Studio.Runtime.Collection;
using Studio.Runtime.Movement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using Object=UnityEngine.Object;

namespace Games.ScrapToSkyline.Tests
{
    public sealed class ResourceGameplayTests
    {
        [UnityTest]
        public IEnumerator SuppliesCargoPulseAndPoolingUseResourceVisuals()
        {
            string save=Path.Combine(Path.GetTempPath(),"STSResources-"+Guid.NewGuid().ToString("N"));
            UnityEngine.Events.UnityAction<Scene,LoadSceneMode> loaded=(s,m)=>Object.FindAnyObjectByType<BenchObjective>().SaveDirectory=save;
            SceneManager.sceneLoaded+=loaded;
            try
            {
                yield return SceneManager.LoadSceneAsync("Yard_001");yield return null;
                Object.FindAnyObjectByType<YardControls>().SetPaused(false);
                var player=GameObject.Find("WorkerCart");player.GetComponent<MovementMotor>().enabled=false;
                var collector=Object.FindAnyObjectByType<CollectService>();var presenter=player.GetComponent<InventoryStackPresenter>();
                var cargo=player.transform.Find("HeldMaterialStack");
                var supplies=Object.FindObjectsByType<SupplyZone>();
                foreach(var supply in supplies)
                {
                    Assert.That(supply.ActiveCount,Is.EqualTo(6));
                    foreach(var pickup in supply.GetComponentsInChildren<MaterialPickup>())
                    {
                        Assert.That(pickup.GetComponentsInChildren<Renderer>().Length,Is.EqualTo(1));
                        var renderer=pickup.GetComponentInChildren<MeshRenderer>();
                        Assert.That(renderer.sharedMaterial.name,Is.EqualTo("MAT_ResourceKit_Shared"));
                        // Raised straps extend beyond the nominal bundle body; validate the actual slot envelope.
                        Assert.That(renderer.bounds.size.x,Is.LessThanOrEqualTo(.451f));
                        Assert.That(renderer.bounds.size.y,Is.LessThanOrEqualTo(.251f));
                        Assert.That(renderer.bounds.size.z,Is.LessThanOrEqualTo(.701f));
                        Assert.That(Vector3.Distance(pickup.GetComponent<BoxCollider>().bounds.size,new Vector3(.45f,.25f,.70f)),Is.LessThan(.001f));
                    }
                }
                Capture("supplies",GameObject.Find("WoodSupply").transform.position+Vector3.up*.3f,2.2f);
                foreach(var supply in supplies)
                    foreach(var pickup in supply.GetComponentsInChildren<MaterialPickup>())Assert.That(collector.TryCollect(pickup).Accepted,Is.True);
                yield return new WaitForSeconds(.3f);
                Assert.That(cargo.childCount,Is.EqualTo(12));
                Assert.That(cargo.Cast<Transform>().Select(t=>Mathf.RoundToInt(t.localPosition.y*1000)).Distinct().Count(),Is.EqualTo(2));
                Assert.That(cargo.Cast<Transform>().Select(t=>Mathf.RoundToInt(t.localPosition.z*1000)).Distinct().Count(),Is.EqualTo(2));
                for(int i=0;i<12;i++)
                {
                    var item=cargo.GetChild(i);
                    Assert.That(item.GetComponent<MeshFilter>().sharedMesh.name,Is.EqualTo(i<6?"Mesh_WoodResource":"Mesh_MetalResource"));
                    Assert.That(item.localScale,Is.EqualTo(new Vector3(.50f,.50f,.45f)));
                    Assert.That(item.GetComponentsInChildren<Collider>().Length,Is.Zero);
                }
                Capture("mixed-cargo",player.transform.position+Vector3.up*.6f,1.5f);
                var material=cargo.GetChild(0).GetComponent<MeshRenderer>().sharedMaterial;
                presenter.TriggerPickupCue(MaterialType.Wood,.16f);yield return null;
                var block=new MaterialPropertyBlock();cargo.GetChild(0).GetComponent<MeshRenderer>().GetPropertyBlock(block);
                Assert.That(block.GetColor("_BaseColor"),Is.Not.EqualTo(Color.white));
                Assert.That(cargo.localScale.x,Is.Not.EqualTo(1f));
                yield return new WaitForSeconds(.25f);
                cargo.GetChild(0).GetComponent<MeshRenderer>().GetPropertyBlock(block);
                Assert.That(block.GetColor("_BaseColor"),Is.EqualTo(Color.white));
                Assert.That(cargo.GetChild(0).GetComponent<MeshRenderer>().sharedMaterial,Is.SameAs(material));
                // Same total, different composition must swap existing slot meshes too.
                Assert.That(collector.Inventory.TryRemove(MaterialType.Wood,1).Accepted,Is.True);
                Assert.That(collector.Inventory.TryAdd(MaterialType.Metal,1).Accepted,Is.True);yield return null;yield return null;
                Assert.That(cargo.GetChild(5).GetComponent<MeshFilter>().sharedMesh.name,Is.EqualTo("Mesh_MetalResource"));
                yield return new WaitForSeconds(2.1f);
                foreach(var supply in supplies){Assert.That(supply.ActiveCount,Is.EqualTo(6));Assert.That(supply.PoolCount,Is.EqualTo(6));}
                Capture("replenished",GameObject.Find("MetalSupply").transform.position+Vector3.up*.3f,2.2f);
                collector.Inventory.ReturnAll();yield return null;yield return null;Assert.That(cargo.childCount,Is.Zero);
            }
            finally{SceneManager.sceneLoaded-=loaded;}
        }
        private static void Capture(string name,Vector3 center,float zoom)
        {
            var camera=new GameObject("Temporary resource review camera").AddComponent<Camera>();
            var texture=new Texture2D(720,720,TextureFormat.RGB24,false);var rt=new RenderTexture(720,720,24);var active=RenderTexture.active;
            try
            {
                camera.CopyFrom(Camera.main);camera.enabled=false;camera.orthographic=true;camera.orthographicSize=zoom;
                camera.transform.position=center+new Vector3(3.5f,3f,-4.5f);camera.transform.LookAt(center);camera.targetTexture=rt;camera.Render();
                RenderTexture.active=rt;texture.ReadPixels(new Rect(0,0,720,720),0,0);texture.Apply();
                string folder=Path.GetFullPath(Path.Combine(Application.dataPath,"../Logs/resource-integration-20261112/play-check"));Directory.CreateDirectory(folder);
                SaveBmp(texture,Path.Combine(folder,name+".bmp"));
            }
            finally{RenderTexture.active=active;rt.Release();Object.Destroy(rt);Object.Destroy(texture);Object.Destroy(camera.gameObject);}
        }
        private static void SaveBmp(Texture2D tex,string path)
        {
            int width=tex.width,height=tex.height,padding=(4-width*3%4)%4,size=(width*3+padding)*height;var data=new byte[54+size];
            data[0]=66;data[1]=77;Buffer.BlockCopy(BitConverter.GetBytes(data.Length),0,data,2,4);data[10]=54;data[14]=40;
            Buffer.BlockCopy(BitConverter.GetBytes(width),0,data,18,4);Buffer.BlockCopy(BitConverter.GetBytes(height),0,data,22,4);data[26]=1;data[28]=24;
            var pixels=tex.GetPixels32();int n=54;for(int y=0;y<height;y++){for(int x=0;x<width;x++){var c=pixels[y*width+x];data[n++]=c.b;data[n++]=c.g;data[n++]=c.r;}n+=padding;}
            File.WriteAllBytes(path,data);
        }
    }
}
