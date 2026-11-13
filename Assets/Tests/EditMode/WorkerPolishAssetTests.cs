using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Games.ScrapToSkyline.Tests
{
    public sealed class WorkerPolishAssetTests
    {
        private const string Root="Assets/Games/ScrapToSkyline/Content/Art/Worker";
        [Test]
        public void WorkerKeepsMobileBudgetAndNormalizedSkin()
        {
            var prefab=AssetDatabase.LoadAssetAtPath<GameObject>(Root+"/Worker.prefab");
            var renderers=prefab.GetComponentsInChildren<SkinnedMeshRenderer>();
            Assert.That(renderers.Length,Is.EqualTo(1));var renderer=renderers.Single();var mesh=renderer.sharedMesh;
            Assert.That(mesh.triangles.Length/3,Is.LessThanOrEqualTo(4000));Assert.That(renderer.sharedMaterials.Length,Is.EqualTo(1));
            Assert.That(renderer.quality,Is.EqualTo(SkinQuality.Bone2));
            foreach(var weight in mesh.boneWeights)
            {
                Assert.That(weight.weight2+weight.weight3,Is.Zero);
                Assert.That(weight.weight0+weight.weight1,Is.EqualTo(1).Within(0.0001));
                Assert.That(weight.boneIndex0,Is.InRange(0,renderer.bones.Length-1));Assert.That(weight.boneIndex1,Is.InRange(0,renderer.bones.Length-1));
            }
            var animator=prefab.GetComponent<Animator>();Assert.That(animator.avatar.isHuman&&animator.avatar.isValid,Is.True);Assert.That(animator.applyRootMotion,Is.False);
            // Skin in world space once: BakeMesh can include scale and must not be scaled twice.
            var positions=mesh.vertices.Select((v,i)=>renderer.bones[mesh.boneWeights[i].boneIndex0].localToWorldMatrix.MultiplyPoint3x4(mesh.bindposes[mesh.boneWeights[i].boneIndex0].MultiplyPoint3x4(v))*mesh.boneWeights[i].weight0
                +renderer.bones[mesh.boneWeights[i].boneIndex1].localToWorldMatrix.MultiplyPoint3x4(mesh.bindposes[mesh.boneWeights[i].boneIndex1].MultiplyPoint3x4(v))*mesh.boneWeights[i].weight1).ToArray();
            Assert.That(positions.Max(v=>v.y)-positions.Min(v=>v.y),Is.InRange(1.37f,1.43f));Assert.That(positions.Min(v=>v.y),Is.InRange(-0.012f,0.012f));
        }
        [Test]
        public void UpperBodyHoldDoesNotExtendForwardGaitLoops()
        {
            Assert.That(AssetDatabase.LoadAssetAtPath<AnimationClip>(Root+"/Animations/A_Worker_PushWalk.anim").length,Is.EqualTo(1.333333f).Within(.001f));
            Assert.That(AssetDatabase.LoadAssetAtPath<AnimationClip>(Root+"/Animations/A_Worker_PushJog.anim").length,Is.EqualTo(.933333f).Within(.001f));
        }
        [Test]
        public void ExchangeFbxContainsTheSameCompleteSkinnedWorker()
        {
            var model=AssetDatabase.LoadAssetAtPath<GameObject>(Root+"/Source/WorkerPolished.fbx");
            var renderers=model.GetComponentsInChildren<SkinnedMeshRenderer>();Assert.That(renderers.Length,Is.EqualTo(1));
            var mesh=AssetDatabase.LoadAssetAtPath<Mesh>(Root+"/Meshes/Worker_Mesh.asset");
            Assert.That(renderers[0].sharedMesh.triangles.Length,Is.EqualTo(mesh.triangles.Length));
            Assert.That(renderers[0].bones.Select(b=>b.name),Is.EquivalentTo(AssetDatabase.LoadAssetAtPath<GameObject>(Root+"/Worker.prefab").GetComponentInChildren<SkinnedMeshRenderer>().bones.Select(b=>b.name)));
            Assert.That(renderers[0].sharedMaterials.Length,Is.EqualTo(1));
        }
    }
}
