using System;
using System.IO;
using System.Collections;
using System.Collections.Generic;
using Games.ScrapToSkyline.Composition;
using Games.ScrapToSkyline.Gameplay;
using NUnit.Framework;
using Studio.Core.Inventory;
using Studio.Runtime.Collection;
using Studio.Runtime.Movement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;
using Object = UnityEngine.Object;
namespace Games.ScrapToSkyline.Tests
{
 public sealed class PlayableYardTests
 {
    string directory;
    static int frame; static float nextCapture;
    void Save(Scene s, LoadSceneMode m) { Object.FindAnyObjectByType<BenchObjective>().SaveDirectory=directory; }
    [UnityTest] public IEnumerator DecoratedRoutesAndThreeDurableJobsRemainPlayable()
    {
        frame=0; nextCapture=0;
        directory=Path.Combine(Path.GetTempPath(),"STSYardArt-"+Guid.NewGuid().ToString("N"));
        SceneManager.sceneLoaded+=Save;
        try
        {
            yield return SceneManager.LoadSceneAsync("Yard_001"); yield return null;
            Object.FindAnyObjectByType<YardControls>().SetPaused(false);
            var env=Object.FindAnyObjectByType<YardEnvironment>();Assert.That(env,Is.Not.Null);
            foreach(var c in env.GetComponentsInChildren<Collider>()) Assert.That(c.enabled,Is.False,"Decoration must never block a walking route");
            var mats=new HashSet<Material>();int tris=0;
            // Static-batched decoration shares combined, non-readable meshes: those renderers are left out of this log count.
            foreach(var f in env.GetComponentsInChildren<MeshFilter>()) { var r=f.GetComponent<MeshRenderer>(); tris+=r!=null&&r.isPartOfStaticBatch?0:(int)(f.sharedMesh.GetIndexCount(0)/3); mats.Add(f.GetComponent<Renderer>().sharedMaterial); }
            Debug.Log($"STS_YARD_PLACEMENT: renderers={env.GetComponentsInChildren<Renderer>().Length}, materials={mats.Count}, triangles={tris}");
            var player=GameObject.Find("WorkerCart").GetComponent<CharacterController>();
            player.GetComponent<MovementMotor>().enabled=false;
            var inventory=Object.FindAnyObjectByType<CollectService>().Inventory;
            var objective=Object.FindAnyObjectByType<BenchObjective>();
            var art=Object.FindAnyObjectByType<RestorationPresentation>();Assert.That(art,Is.Not.Null);
            for(int j=0;j<3;j++)
            {
                Assert.That(art.DamagedVisible(j),Is.True);Assert.That(art.RestoredVisible(j),Is.False);
                var model=GameObject.Find("Damaged "+j);
                Assert.That(Vector3.Distance(model.transform.lossyScale,Vector3.one),Is.LessThan(.0001f),"Pad scale must not squash damaged art");
                Assert.That(Vector3.Distance(model.GetComponent<Renderer>().bounds.size,model.GetComponent<MeshFilter>().sharedMesh.bounds.size),Is.LessThan(.001f));
            }
            yield return new WaitForSeconds(.4f);CaptureHudScreenshot("01-start");CaptureHudScreenshot("01-start-tall",1200);
            yield return Walk(player,new Vector3(-5,0,6));
            yield return Wait(()=>inventory.Wood>0);
            yield return Walk(player,new Vector3(-5,0,6.9f));
            yield return Wait(()=>inventory.Wood>=6);
            yield return Walk(player,new Vector3(0,0,4));
            yield return Walk(player,new Vector3(-2,0,-2));
            yield return Walk(player,new Vector3(-2,0,-5.5f));
            yield return Walk(player,new Vector3(4,0,-5.5f));
            yield return Walk(player,GameObject.Find("Bench delivery pad").transform.position);
            yield return Wait(()=>objective.IsBenchComplete&&!objective.IsSaving);
            Assert.That(art.DamagedVisible(0),Is.False);Assert.That(art.RestoredVisible(0),Is.True);
            yield return new WaitForSeconds(.6f);
            CaptureHudScreenshot("02-bench-delivered");
            objective.ContinueBench();yield return Wait(()=>objective.IsAwningUnlocked&&!objective.IsSaving);
            // Physical routes are traversed with the unchanged CharacterController. Recipe stock
            // for later stages is supplied directly, independently of replenishment timing.
            yield return Walk(player,new Vector3(3.5f,0,-5.5f));
            yield return Walk(player,new Vector3(-2,0,-5.5f));
            yield return Walk(player,new Vector3(-2,0,-2));
            yield return Walk(player,new Vector3(5,0,6));
            yield return Wait(()=>inventory.Metal>0);
            yield return Walk(player,new Vector3(0,0,4));yield return Walk(player,new Vector3(-4,0,-2));
            yield return Wait(()=>!objective.IsSaving);
            inventory.ReturnAll();Assert.That(inventory.TryAdd(MaterialType.Wood,8).Accepted,Is.True);Assert.That(inventory.TryAdd(MaterialType.Metal,4).Accepted,Is.True);
            yield return Walk(player,GameObject.Find("Awning delivery pad").transform.position);
            yield return Wait(()=>objective.IsAwningComplete&&!objective.IsSaving);
            Assert.That(objective.IsShortcutOpen,Is.True);
            Assert.That(art.DamagedVisible(1),Is.False);Assert.That(art.RestoredVisible(1),Is.True);
            CaptureHudScreenshot("02b-awning-restored");
            objective.ContinueAwning();yield return Wait(()=>objective.IsPavilionUnlocked&&!objective.IsSaving);
            yield return Walk(player,new Vector3(-4,0,-5));
            yield return Wait(()=>!objective.IsSaving);
            inventory.ReturnAll();Assert.That(inventory.TryAdd(MaterialType.Wood,8).Accepted,Is.True);Assert.That(inventory.TryAdd(MaterialType.Metal,4).Accepted,Is.True);
            yield return Walk(player,new Vector3(5.5f,0,-5));
            yield return Walk(player,GameObject.Find("Pavilion delivery pad").transform.position);
            yield return Wait(()=>objective.PavilionWoodDelivered==8&&objective.PavilionMetalDelivered==4&&!objective.IsSaving);
            inventory.TryAdd(MaterialType.Metal,8);yield return Wait(()=>objective.IsPavilionComplete&&!objective.IsSaving);
            objective.ContinuePavilion();yield return Wait(()=>objective.IsPavilionContinued&&!objective.IsSaving);
            yield return Walk(player,new Vector3(3.5f,0,-2));yield return Walk(player,new Vector3(3.5f,0,-5));
            yield return Walk(player,new Vector3(3.5f,0,0));yield return Walk(player,new Vector3(0,0,0));
            yield return new WaitForSeconds(.6f);
            for(int j=0;j<3;j++){Assert.That(art.DamagedVisible(j),Is.False);Assert.That(art.RestoredVisible(j),Is.True);}
            CaptureHudScreenshot("03-restored-explore");CaptureHudScreenshot("03-restored-tall",1200);
            yield return SceneManager.LoadSceneAsync("Yard_001");yield return null;
            Assert.That(Object.FindAnyObjectByType<BenchObjective>().IsPavilionComplete,Is.True);
            Assert.That(Object.FindObjectsByType<YardEnvironment>(FindObjectsSortMode.None).Length,Is.EqualTo(1));
            art=Object.FindAnyObjectByType<RestorationPresentation>();for(int j=0;j<3;j++)Assert.That(art.RestoredVisible(j),Is.True);
            objective=Object.FindAnyObjectByType<BenchObjective>();
            Object.FindAnyObjectByType<YardControls>().SetPaused(false);
            objective.ToggleReducedEffects();objective.ConfirmReplay();
            yield return Wait(()=>!objective.IsSaving&&!objective.IsBenchComplete);
            for(int j=0;j<3;j++)
            {
                Assert.That(art.DamagedVisible(j),Is.True);Assert.That(art.RestoredVisible(j),Is.False);
                var model=GameObject.Find("Damaged "+j);
                Assert.That(Vector3.Distance(model.transform.lossyScale,Vector3.one),Is.LessThan(.0001f),"Pad scale must not squash damaged art");
                Assert.That(Vector3.Distance(model.GetComponent<Renderer>().bounds.size,model.GetComponent<MeshFilter>().sharedMesh.bounds.size),Is.LessThan(.001f));
            }
            CaptureHudScreenshot("04-replay-damaged");
        }
        finally { SceneManager.sceneLoaded-=Save; var o=Object.FindAnyObjectByType<BenchObjective>();if(o!=null)Object.DestroyImmediate(o); }
    }
    static IEnumerator Walk(CharacterController player,Vector3 target)
    {
        float until=Time.realtimeSinceStartup+7;
        while(Vector2.Distance(new Vector2(player.transform.position.x,player.transform.position.z),new Vector2(target.x,target.z))>.12f && Time.realtimeSinceStartup<until)
        {
            var direction=Vector3.ProjectOnPlane(target-player.transform.position,Vector3.up);
            player.transform.rotation=Quaternion.LookRotation(direction);
            player.Move(Vector3.ClampMagnitude(direction,5*Time.deltaTime)+Vector3.down*2*Time.deltaTime);
            if (Environment.GetEnvironmentVariable("STS_YARD_RECORD") == "1" && Time.realtimeSinceStartup >= nextCapture)
            {
                nextCapture = Time.realtimeSinceStartup + 0.25f;
                CaptureHudScreenshot("record/" + (frame++).ToString("D5"));
            }
            yield return null;
        }
        Assert.That(Vector3.ProjectOnPlane(target-player.transform.position,Vector3.up).magnitude,Is.LessThan(.2f),"Route blocked: "+target);
    }
    static IEnumerator Wait(Func<bool> ready)
    {
        float until=Time.realtimeSinceStartup+10;while(!ready()&&Time.realtimeSinceStartup<until)yield return null;
        Assert.That(ready(),Is.True,"Timed out on durable progression or collection; wood="+Object.FindAnyObjectByType<CollectService>().Inventory.Wood+", metal="+Object.FindAnyObjectByType<CollectService>().Inventory.Metal+", pad="+Object.FindAnyObjectByType<BenchObjective>().ActivePad);
    }
        private static void CaptureHudScreenshot(string name, int height = 960)
        {
            if (SystemInfo.graphicsDeviceType == UnityEngine.Rendering.GraphicsDeviceType.Null) return;
            var cam = Camera.main;
            var canvases = Object.FindObjectsByType<Canvas>(FindObjectsSortMode.None);
            var modes = new RenderMode[canvases.Length];
            var cameras = new Camera[canvases.Length];
            var distances = new float[canvases.Length];
            var scales = new float[canvases.Length];
            var scalers = new CanvasScaler[canvases.Length];
            var scalerEnabled = new bool[canvases.Length];
            var rt = new RenderTexture(540, height, 24);
            var previousTarget = cam.targetTexture;
            var previousActive = RenderTexture.active;
            Texture2D texture = null;
            try
            {
                cam.targetTexture = rt;
                cam.aspect = (float)rt.width / rt.height;
                Object.FindAnyObjectByType<YardEnvironment>().SendMessage("UpdateFraming");
                for (int i = 0; i < canvases.Length; i++)
                {
                    var c = canvases[i]; modes[i] = c.renderMode; cameras[i] = c.worldCamera;
                    distances[i] = c.planeDistance; scales[i] = c.scaleFactor;
                    scalers[i] = c.GetComponent<CanvasScaler>();
                    if (scalers[i] != null) { scalerEnabled[i] = scalers[i].enabled; scalers[i].enabled = false; }
                    c.renderMode = RenderMode.ScreenSpaceCamera; c.worldCamera = cam; c.planeDistance = 1f; c.scaleFactor = 1f;
                }
                foreach (var hud in Object.FindObjectsByType<YardHud>(FindObjectsSortMode.None)) hud.SendMessage("ApplyLayout");
                Canvas.ForceUpdateCanvases();
                if (name.StartsWith("01-start"))
                {
                    foreach (var r in Object.FindAnyObjectByType<YardEnvironment>().GetComponentsInChildren<Renderer>())
                        if ((r.name.Contains("TimberBin") || r.name.Contains("MetalBin")) && Mathf.Abs(r.transform.position.x) <= 6f)
                        {
                            Assert.That(cam.WorldToViewportPoint(r.bounds.min).x, Is.GreaterThan(0f));
                            Assert.That(cam.WorldToViewportPoint(r.bounds.max).x, Is.LessThan(1f));
                        }
                }
                cam.Render();
                RenderTexture.active = rt;
                texture = new Texture2D(540, height, TextureFormat.RGB24, false);
                texture.ReadPixels(new Rect(0, 0, 540, height), 0, 0); texture.Apply();
                string directory = Path.Combine(Application.dataPath, "..", "Docs", "Screenshots", "cart-integration/gameplay");
                Directory.CreateDirectory(directory);
                Directory.CreateDirectory(Path.Combine(directory,"record"));
                SaveTextureAsBmp(texture, Path.Combine(directory, name + ".bmp"));
            }
            finally
            {
                for (int i = 0; i < canvases.Length; i++)
                {
                    var c = canvases[i]; c.renderMode = modes[i]; c.worldCamera = cameras[i]; c.planeDistance = distances[i]; c.scaleFactor = scales[i];
                    if (scalers[i] != null) scalers[i].enabled = scalerEnabled[i];
                }
                cam.targetTexture = previousTarget;
                cam.ResetAspect();
                RenderTexture.active = previousActive;
                if (texture != null) Object.DestroyImmediate(texture); Object.DestroyImmediate(rt);
                Canvas.ForceUpdateCanvases();
            }
        }

        private static void SaveTextureAsBmp(Texture2D tex, string path)
        {
            int width = tex.width;
            int height = tex.height;
            Color32[] pixels = tex.GetPixels32();
            int rowPadding = (4 - ((width * 3) % 4)) % 4;
            int imageSize = (width * 3 + rowPadding) * height;
            byte[] fileData = new byte[54 + imageSize];

            fileData[0] = 0x42; fileData[1] = 0x4D; // BM
            int fileSize = 54 + imageSize;
            Buffer.BlockCopy(BitConverter.GetBytes(fileSize), 0, fileData, 2, 4);
            fileData[10] = 54;
            fileData[14] = 40;
            Buffer.BlockCopy(BitConverter.GetBytes(width), 0, fileData, 18, 4);
            Buffer.BlockCopy(BitConverter.GetBytes(height), 0, fileData, 22, 4);
            fileData[26] = 1;
            fileData[28] = 24;
            Buffer.BlockCopy(BitConverter.GetBytes(imageSize), 0, fileData, 34, 4);

            int idx = 54;
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    Color32 c = pixels[y * width + x];
                    fileData[idx++] = c.b;
                    fileData[idx++] = c.g;
                    fileData[idx++] = c.r;
                }
                for (int p = 0; p < rowPadding; p++)
                    fileData[idx++] = 0;
            }
            File.WriteAllBytes(path, fileData);
        }
 }
}
