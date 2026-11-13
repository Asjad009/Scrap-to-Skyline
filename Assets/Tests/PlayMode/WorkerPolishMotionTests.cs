using System;
using System.Collections;
using System.IO;
using Games.ScrapToSkyline.Composition;
using Games.ScrapToSkyline.Gameplay;
using NUnit.Framework;
using Studio.Runtime.Input;
using Studio.Runtime.Movement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace Games.ScrapToSkyline.Tests
{
    public sealed class WorkerPolishMotionTests
    {
        [UnityTest]
        public IEnumerator ForwardGaitFollowsTravelAndStopsAtBlock()
        {
            string directory=Path.Combine(Path.GetTempPath(),"STSWorkerMotion-"+Guid.NewGuid().ToString("N"));
            UnityEngine.Events.UnityAction<Scene,LoadSceneMode> save=(s,m)=>UnityEngine.Object.FindAnyObjectByType<BenchObjective>().SaveDirectory=directory;
            var background=InputSystem.settings.backgroundBehavior;var editorInput=InputSystem.settings.editorInputBehaviorInPlayMode;
            Mouse mouse=null;GameObject block=null;
            SceneManager.sceneLoaded+=save;
            try
            {
                InputSystem.settings.backgroundBehavior=InputSettings.BackgroundBehavior.IgnoreFocus;
                InputSystem.settings.editorInputBehaviorInPlayMode=InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
                yield return SceneManager.LoadSceneAsync("Yard_001");yield return null;
                UnityEngine.Object.FindAnyObjectByType<YardControls>().SetPaused(false);
                var player=GameObject.Find("WorkerCart");var animator=player.transform.Find("Worker").GetComponent<Animator>();
                var cc=player.GetComponent<CharacterController>();var input=UnityEngine.Object.FindAnyObjectByType<PointerInputAdapter>();
                var grip=animator.GetComponent<WorkerGripIK>();
                mouse=InputSystem.AddDevice<Mouse>();Vector2 origin=new Vector2(Screen.width*.3f,Screen.height*.3f);
                float radius=Mathf.Max(32f,Mathf.Min(Screen.width,Screen.height)*.12f);
                Action<Vector2,bool> pointer=(offset,pressed)=>InputSystem.QueueStateEvent(mouse,new MouseState{position=origin+offset,buttons=(ushort)(pressed?1:0)});
                pointer(Vector2.zero,false);yield return null;yield return null;
                pointer(Vector2.zero,true);yield return null;yield return null;
                pointer(Vector2.up*radius*.38f,true);yield return new WaitForSeconds(.4f);
                Assert.That(animator.GetFloat("MotionSpeed"),Is.EqualTo(Vector3.ProjectOnPlane(cc.velocity,Vector3.up).magnitude/2.5f).Within(.04f));
                Assert.That(animator.GetFloat("MotionSpeed"),Is.InRange(.35f,.55f));
                pointer(Vector2.up*radius,true);yield return new WaitForSeconds(.4f);
                Assert.That(animator.GetFloat("MotionSpeed"),Is.InRange(1.5f,1.7f));
                pointer(Vector2.zero,false);yield return new WaitForSeconds(.4f);
                var localForward=Vector3.ProjectOnPlane(Camera.main.transform.forward,Vector3.up).normalized;
                block=GameObject.CreatePrimitive(PrimitiveType.Cube);block.layer=LayerMask.NameToLayer("WorldObstacle");block.transform.position=player.transform.position+localForward*1.4f+Vector3.up*.65f;
                block.transform.rotation=Quaternion.LookRotation(localForward);block.transform.localScale=new Vector3(5f,1.3f,.2f);
                pointer(Vector2.zero,true);yield return null;yield return null;pointer(Vector2.up*radius,true);yield return new WaitForSeconds(.8f);
                Assert.That(Vector3.ProjectOnPlane(cc.velocity,Vector3.up).magnitude,Is.LessThan(.04f),"Fixture must actually block travel.");
                Assert.That(animator.GetFloat("MotionSpeed"),Is.LessThan(.016f));
                Assert.That(animator.GetFloat("Speed"),Is.LessThan(.05f));
                Assert.That(animator.GetCurrentAnimatorStateInfo(0).IsName("PushIdle"),Is.True);
                foreach(var pair in new[]{(HumanBodyBones.LeftHand,grip.LeftSocket),(HumanBodyBones.RightHand,grip.RightSocket)})
                    Assert.That(Vector3.Distance(animator.GetBoneTransform(pair.Item1).position,pair.Item2.position),Is.LessThan(.015f));
                input.Suspended=true;yield return null;yield return null;
                Assert.That(animator.GetFloat("MotionSpeed"),Is.Zero);Assert.That(animator.GetFloat("Speed"),Is.Zero);
                Assert.That(animator.applyRootMotion,Is.False);
            }
            finally
            {
                SceneManager.sceneLoaded-=save;InputSystem.settings.backgroundBehavior=background;InputSystem.settings.editorInputBehaviorInPlayMode=editorInput;
                if(mouse!=null)InputSystem.RemoveDevice(mouse);if(block!=null)UnityEngine.Object.Destroy(block);
            }
        }
    }
}
