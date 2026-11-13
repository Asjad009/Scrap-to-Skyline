using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using NUnit.Framework;
using Studio.Runtime.Input;
using Studio.Runtime.Camera;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace Games.ScrapToSkyline.Tests
{
    public sealed class WorkerPolishCaptureTests
    {
        [UnityTest, Explicit("Opt-in rendered worker review; never changes saved scene/camera state.")]
        public IEnumerator RecordWorkerReview()
        {
            string phase = Environment.GetEnvironmentVariable("STS_WORKER_PHASE") ?? "before";
            string output = Path.GetFullPath(Path.Combine(Application.dataPath,"../Logs/worker-polish-20261112",phase));
            Directory.CreateDirectory(output);
            int priorRate = Time.captureFramerate;
            var background = InputSystem.settings.backgroundBehavior;
            var editorInput = InputSystem.settings.editorInputBehaviorInPlayMode;
            string saveDirectory=Path.Combine(Path.GetTempPath(),"STSWorkerReview-"+Guid.NewGuid().ToString("N"));
            UnityEngine.Events.UnityAction<Scene,LoadSceneMode> isolateSave=(scene,mode)=> { var o=UnityEngine.Object.FindAnyObjectByType<Games.ScrapToSkyline.Gameplay.BenchObjective>();if(o!=null)o.SaveDirectory=saveDirectory; };
            SceneManager.sceneLoaded+=isolateSave;
            Mouse mouse = null; Camera close = null; RenderTexture gameRT = null, closeRT = null;
            Texture2D gameImage = null, closeImage = null;
            try
            {
                InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
                InputSystem.settings.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
                Time.captureFramerate = 24;
                yield return SceneManager.LoadSceneAsync("Yard_001");
                yield return null;
                var controls = UnityEngine.Object.FindAnyObjectByType<Games.ScrapToSkyline.Composition.YardControls>();
                if (controls != null) controls.SetPaused(false);
                var player = GameObject.Find("WorkerCart");
                var input = UnityEngine.Object.FindAnyObjectByType<PointerInputAdapter>();
                var animator = player.transform.Find("Worker").GetComponent<Animator>();
                var camera = Camera.main;
                close = new GameObject("Temporary worker review camera").AddComponent<Camera>();
                close.CopyFrom(camera); close.enabled=false; close.orthographic=true; close.orthographicSize=1.35f;
                gameRT=new RenderTexture(540,960,24); closeRT=new RenderTexture(720,720,24);
                gameImage=new Texture2D(540,960,TextureFormat.RGB24,false); closeImage=new Texture2D(720,720,TextureFormat.RGB24,false);
                mouse=InputSystem.AddDevice<Mouse>();
                Vector2 origin=new Vector2(Screen.width*0.3f,Screen.height*0.3f);
                float radius=Mathf.Max(32f,Mathf.Min(Screen.width,Screen.height)*0.12f);
                Action<Vector2,bool> pointer=(offset,pressed)=>InputSystem.QueueStateEvent(mouse,new MouseState{position=origin+offset,buttons=(ushort)(pressed?1:0)});
                pointer(Vector2.zero,false); yield return null; yield return null;
                var rows=new List<string>{"frame,state,x,z,travelSpeed,cadence,leftFootY,rightFootY,leftHandError,rightHandError,leftFootZ,rightFootZ,leftElbowY,rightElbowY"};
                Vector3 previous=player.transform.position;
                // Real input drives the existing motor. A temporary obstacle provides a repeatable blocked segment.
                GameObject block=null;
                var start=player.transform.position;
                var controller=player.GetComponent<CharacterController>();
                for(int frame=0;frame<336;frame++)
                {
                    string state=frame<48?"idle":frame<120?"slow":frame<168?"full":frame<216?"turn":frame<252?"stop":"blocked";
                    if(frame==120 || frame==168 || frame==252)
                    {
                        controller.enabled=false;player.transform.position=start;player.transform.rotation=Quaternion.identity;controller.enabled=true;previous=start;
                    }
                    if(frame==48 || frame==252) pointer(Vector2.zero,true);
                    if(frame==50) pointer(Vector2.up*radius*0.38f,true);
                    if(frame==120) pointer(Vector2.up*radius,true);
                    if(frame==168) pointer(new Vector2(radius*0.55f,radius*0.20f),true);
                    if(frame==216) pointer(Vector2.zero,false);
                    if(frame==253)
                    {
                        block=GameObject.CreatePrimitive(PrimitiveType.Cube);block.layer=LayerMask.NameToLayer("WorldObstacle");block.name="Temporary review blocker";
                        block.transform.position=player.transform.position+Vector3.right*1.35f+Vector3.up*0.65f;
                        block.transform.rotation=Quaternion.identity;block.transform.localScale=new Vector3(0.2f,1.3f,5f);
                        block.GetComponent<Renderer>().enabled=false;
                    }
                    if(frame==254) pointer(Vector2.right*radius,true);
                    yield return null;
                    // Render consecutive real PlayerLoop frames; no bone posing or animation sampling here.
                    
                    Vector3 target=player.transform.position+Vector3.up*0.72f-player.transform.forward*0.20f;
                    close.transform.position=target+new Vector3(3.2f,1.8f,-3.8f);
                    close.transform.LookAt(target);
                    RenderGame(camera,gameRT,gameImage,Path.Combine(output,$"game-{frame:D4}.bmp"));
                    Render(close,closeRT,closeImage,Path.Combine(output,$"close-{frame:D4}.bmp"));
                    float speed=Vector3.ProjectOnPlane(player.transform.position-previous,Vector3.up).magnitude/Time.deltaTime;
                    previous=player.transform.position;
                    var ik=animator.GetComponent<Studio.Runtime.Movement.WorkerGripIK>();
                    var lf=animator.GetBoneTransform(HumanBodyBones.LeftFoot);var rf=animator.GetBoneTransform(HumanBodyBones.RightFoot);
                    rows.Add(string.Join(",",frame,state,player.transform.position.x,player.transform.position.z,speed,animator.GetFloat("MotionSpeed"),lf.position.y,rf.position.y,
                        Vector3.Distance(animator.GetBoneTransform(HumanBodyBones.LeftHand).position,ik.LeftSocket.position),Vector3.Distance(animator.GetBoneTransform(HumanBodyBones.RightHand).position,ik.RightSocket.position),player.transform.InverseTransformPoint(lf.position).z,player.transform.InverseTransformPoint(rf.position).z,animator.GetBoneTransform(HumanBodyBones.LeftLowerArm).position.y,animator.GetBoneTransform(HumanBodyBones.RightLowerArm).position.y));
                }
                if(block!=null) UnityEngine.Object.Destroy(block);
                pointer(Vector2.zero,false);
                File.WriteAllLines(Path.Combine(output,"motion.csv"),rows);
                Assert.That(animator.applyRootMotion,Is.False);
            }
            finally
            {
                SceneManager.sceneLoaded-=isolateSave;
                Time.captureFramerate=priorRate;
                InputSystem.settings.backgroundBehavior=background;
                InputSystem.settings.editorInputBehaviorInPlayMode=editorInput;
                if(mouse!=null) InputSystem.RemoveDevice(mouse);
                if(close!=null) UnityEngine.Object.Destroy(close.gameObject);
                foreach(var rt in new[]{gameRT,closeRT}) if(rt!=null){rt.Release();UnityEngine.Object.Destroy(rt);}
                if(gameImage!=null)UnityEngine.Object.Destroy(gameImage);if(closeImage!=null)UnityEngine.Object.Destroy(closeImage);
                RenderTexture.active=null;
            }
        }
        private static void RenderGame(Camera camera,RenderTexture rt,Texture2D image,string path)
        {
            var canvases=UnityEngine.Object.FindObjectsByType<Canvas>(FindObjectsInactive.Exclude);
            var modes=new RenderMode[canvases.Length];var cameras=new Camera[canvases.Length];var distances=new float[canvases.Length];
            var scalers=new UnityEngine.UI.CanvasScaler[canvases.Length];var enabled=new bool[canvases.Length];
            try
            {
                for(int i=0;i<canvases.Length;i++)
                {
                    var c=canvases[i];modes[i]=c.renderMode;cameras[i]=c.worldCamera;distances[i]=c.planeDistance;
                    scalers[i]=c.GetComponent<UnityEngine.UI.CanvasScaler>();if(scalers[i]!=null){enabled[i]=scalers[i].enabled;scalers[i].enabled=false;}
                    c.renderMode=RenderMode.ScreenSpaceCamera;c.worldCamera=camera;c.planeDistance=1;
                }
                Canvas.ForceUpdateCanvases();Render(camera,rt,image,path);
            }
            finally
            {
                for(int i=0;i<canvases.Length;i++){canvases[i].renderMode=modes[i];canvases[i].worldCamera=cameras[i];canvases[i].planeDistance=distances[i];if(scalers[i]!=null)scalers[i].enabled=enabled[i];}
                Canvas.ForceUpdateCanvases();
            }
        }
        private static void SaveBmp(Texture2D tex, string path)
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
        private static void Render(Camera camera,RenderTexture rt,Texture2D image,string path)
        {
            var prior=camera.targetTexture; var active=RenderTexture.active;
            try{camera.targetTexture=rt;camera.Render();RenderTexture.active=rt;image.ReadPixels(new Rect(0,0,rt.width,rt.height),0,0);image.Apply();SaveBmp(image,path);}
            finally{camera.targetTexture=prior;RenderTexture.active=active;}
        }
    }
}
