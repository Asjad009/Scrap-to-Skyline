using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.Build.Profile;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace Games.ScrapToSkyline.Editor
{
    public static class WorkerPolishTools
    {
        private const string Root="Assets/Games/ScrapToSkyline/Content/Art/Worker";
        [Serializable] public class Bone { public string name; public int parent; public Vector3 position; public Quaternion rotation; public Vector3 scale; public Matrix4x4 bindpose; }
        [Serializable] public class Skin { public int a,b; public float wa,wb; }
        [Serializable] public class Payload { public Vector3[] vertices,normals; public Vector2[] uv; public int[] triangles; public Skin[] weights; public Bone[] bones; public float height; }
        private static string Evidence=>Path.GetFullPath(Path.Combine(Application.dataPath,"../Logs/worker-polish-20261112"));
        public static void BuildAndroidDistinct()
        {
            if(EditorUserBuildSettings.activeBuildTarget!=BuildTarget.Android)throw new Exception("Launch with -buildTarget Android");
            var profile=BuildProfile.GetBuildProfileAtPath("Assets/Settings/Build Profiles/Android_ReleaseLike.asset");
            if(profile==null)throw new Exception("Existing release-like profile is required");
            string path=Path.GetFullPath(Path.Combine(Application.dataPath,"../Builds/Worker_Polish_20261112/ScrapToSkyline.apk"));
            if(File.Exists(path))throw new Exception("Refusing to overwrite an existing worker APK");
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            BuildProfile.SetActiveBuildProfile(profile);
            EditorUserBuildSettings.androidBuildSubtarget=MobileTextureSubtarget.ETC2;
            EditorUserBuildSettings.development=false;EditorUserBuildSettings.connectProfiler=false;EditorUserBuildSettings.allowDebugging=false;
            var report=BuildPipeline.BuildPlayer(new BuildPlayerWithProfileOptions{buildProfile=profile,locationPathName=path,options=BuildOptions.CompressWithLz4});
            if(report.summary.result!=BuildResult.Succeeded)throw new Exception($"Worker Android build failed: {report.summary.totalErrors}");
            Debug.Log($"STS_WORKER_BUILD_RESULT: Succeeded; APK {new FileInfo(path).Length} bytes; errors={report.summary.totalErrors}");
        }
        public static void ApplyPolish()
        {
            var data=JsonUtility.FromJson<Payload>(File.ReadAllText(Root+"/Source/WorkerPolished.mesh.json"));
            var mesh=AssetDatabase.LoadAssetAtPath<Mesh>(Root+"/Meshes/Worker_Mesh.asset");
            var bindposes=mesh.bindposes;
            mesh.Clear();mesh.vertices=data.vertices;mesh.normals=data.normals;mesh.uv=data.uv;mesh.triangles=data.triangles;
            mesh.boneWeights=data.weights.Select(w=>new BoneWeight{boneIndex0=w.a,boneIndex1=w.b,weight0=w.wa,weight1=w.wb}).ToArray();
            mesh.bindposes=bindposes;mesh.RecalculateBounds();mesh.RecalculateTangents();EditorUtility.SetDirty(mesh);
            var texture=AssetImporter.GetAtPath(Root+"/Materials/T_Worker_Workwear.png") as TextureImporter;
            texture.sRGBTexture=true;texture.mipmapEnabled=true;texture.maxTextureSize=512;texture.filterMode=FilterMode.Bilinear;texture.SaveAndReimport();
            var mat=AssetDatabase.LoadAssetAtPath<Material>(Root+"/Materials/MAT_Worker.mat");
            mat.SetTexture("_BaseMap",AssetDatabase.LoadAssetAtPath<Texture2D>(Root+"/Materials/T_Worker_Workwear.png"));
            mat.SetFloat("_Smoothness",0.17f);EditorUtility.SetDirty(mat);
            // A true balanced idle supplies the lower body. Preserve the existing pushing hand/finger pose.
            var idle=AssetDatabase.LoadAssetAtPath<AnimationClip>(Root+"/Animations/A_Worker_PushIdle.anim");
            var upper=AnimationUtility.GetCurveBindings(idle).Where(b=>b.propertyName.Contains("Arm")||b.propertyName.Contains("Shoulder")||b.propertyName.Contains("Hand")||b.propertyName.Contains("Finger")).Select(b=>new {binding=b,curve=AnimationUtility.GetEditorCurve(idle,b)}).ToArray();
            var source=AssetDatabase.LoadAllAssetsAtPath(Root+"/Source/UAL1_Standard.fbx").OfType<AnimationClip>().Single(c=>c.name=="Armature|Idle_Loop");
            EditorUtility.CopySerialized(source,idle);idle.name="A_Worker_PushIdle";
            foreach(var c in upper) AnimationUtility.SetEditorCurve(idle,c.binding,c.curve);
            var settings=AnimationUtility.GetAnimationClipSettings(idle);settings.loopTime=true;settings.loopBlend=true;AnimationUtility.SetAnimationClipSettings(idle,settings);EditorUtility.SetDirty(idle);
            var controller=AssetDatabase.LoadAssetAtPath<AnimatorController>(Root+"/Animations/AC_Worker.controller");
            foreach(var child in controller.layers[0].stateMachine.states)
                foreach(var transition in child.state.transitions){transition.duration=child.state.name=="PushIdle"?0.12f:0.16f;EditorUtility.SetDirty(transition);}
            // The FBX is exchange source, not a replacement skeleton/Avatar for existing clips.
            var importer=AssetImporter.GetAtPath(Root+"/Source/WorkerPolished.fbx") as ModelImporter;
            importer.animationType=ModelImporterAnimationType.Generic;importer.importAnimation=false;importer.materialImportMode=ModelImporterMaterialImportMode.None;
            importer.isReadable=true;importer.skinWeights=ModelImporterSkinWeights.Custom;importer.maxBonesPerVertex=2;importer.SaveAndReimport();
            AssetDatabase.SaveAssets();
            ValidatePolish();
        }
        public static void ValidatePolish()
        {
            var instance=UnityEngine.Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(Root+"/Worker.prefab"));
            try
            {
                var renderers=instance.GetComponentsInChildren<SkinnedMeshRenderer>();var renderer=renderers.Single();var mesh=renderer.sharedMesh;
                var baked=new Mesh();renderer.BakeMesh(baked);
                var weights=mesh.boneWeights;var vertices=mesh.vertices;
                var points=vertices.Select((v,i)=>renderer.bones[weights[i].boneIndex0].localToWorldMatrix.MultiplyPoint3x4(mesh.bindposes[weights[i].boneIndex0].MultiplyPoint3x4(v))*weights[i].weight0
                    +renderer.bones[weights[i].boneIndex1].localToWorldMatrix.MultiplyPoint3x4(mesh.bindposes[weights[i].boneIndex1].MultiplyPoint3x4(v))*weights[i].weight1).ToArray();
                float min=points.Min(p=>p.y),max=points.Max(p=>p.y);
                if(mesh.triangles.Length/3>4000||renderer.sharedMaterials.Length!=1||mesh.boneWeights.Any(w=>w.weight2>0||w.weight3>0||Mathf.Abs(w.weight0+w.weight1-1)>0.0001f))throw new Exception("Worker mobile budget/skin regression");
                var animator=instance.GetComponent<Animator>();if(animator.applyRootMotion||!animator.avatar.isValid||!animator.avatar.isHuman)throw new Exception("Worker Avatar regression");
                var export=AssetDatabase.LoadAssetAtPath<GameObject>(Root+"/Source/WorkerPolished.fbx").GetComponentsInChildren<SkinnedMeshRenderer>();
                if(export.Length!=1||export[0].sharedMesh.triangles.Length!=mesh.triangles.Length)throw new Exception("FBX export mismatch");
                File.WriteAllText(Path.Combine(Evidence,"unity-worker-measurements.json"),$"{{\"triangles\":{mesh.triangles.Length/3},\"vertices\":{mesh.vertexCount},\"renderers\":1,\"materials\":1,\"bones\":{renderer.bones.Length},\"restMinY\":{min},\"restMaxY\":{max},\"restHeight\":{max-min},\"avatarValid\":true,\"rootMotion\":false,\"fbxRenderers\":{export.Length},\"fbxTriangles\":{export[0].sharedMesh.triangles.Length/3}}}");
                UnityEngine.Object.DestroyImmediate(baked);Debug.Log($"WORKER_POLISH_VALID height={max-min} ground={min} triangles={mesh.triangles.Length/3}");
            }
            finally{UnityEngine.Object.DestroyImmediate(instance);}
        }
        public static void MeasureSourceGaits()
        {
            var instance=UnityEngine.Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(Root+"/Worker.prefab"));
            try
            {
                var animator=instance.GetComponent<Animator>();
                foreach(var clip in AssetDatabase.LoadAllAssetsAtPath(Root+"/Source/UAL1_Standard.fbx").OfType<AnimationClip>().Where(c=>new[]{"Armature|Push_Loop","Armature|Walk_Loop","Armature|Jog_Fwd_Loop"}.Contains(c.name)))
                {
                    var rows=new System.Collections.Generic.List<string>{"time,lx,ly,lz,rx,ry,rz,rootx,rooty,rootz"};
                    for(int i=0;i<=160;i++)
                    {
                        float t=clip.length*i/160f;clip.SampleAnimation(instance,t);
                        var l=instance.transform.InverseTransformPoint(animator.GetBoneTransform(HumanBodyBones.LeftFoot).position);
                        var r=instance.transform.InverseTransformPoint(animator.GetBoneTransform(HumanBodyBones.RightFoot).position);
                        rows.Add($"{t},{l.x},{l.y},{l.z},{r.x},{r.y},{r.z},{instance.transform.position.x},{instance.transform.position.y},{instance.transform.position.z}");
                    }
                    File.WriteAllLines(Path.Combine(Evidence,clip.name.Split('|')[1]+"-feet.csv"),rows);
                }
                ValidatePolish();
            }
            finally{UnityEngine.Object.DestroyImmediate(instance);}
        }
        public static void PolishLocomotion()
        {
            var idle=AssetDatabase.LoadAssetAtPath<AnimationClip>(Root+"/Animations/A_Worker_PushIdle.anim");
            var upper=AnimationUtility.GetCurveBindings(idle).Where(b=>b.propertyName.Contains("Arm")||b.propertyName.Contains("Forearm")||b.propertyName.Contains("Shoulder")||b.propertyName.Contains("Hand")).Select(b=>new {binding=b,curve=AnimationUtility.GetEditorCurve(idle,b)}).ToArray();
            var sources=AssetDatabase.LoadAllAssetsAtPath(Root+"/Source/UAL1_Standard.fbx").OfType<AnimationClip>().ToArray();
            AnimationClip Make(string sourceName,string name)
            {
                string path=Root+"/Animations/"+name+".anim";
                var clip=AssetDatabase.LoadAssetAtPath<AnimationClip>(path);bool create=clip==null;if(create)clip=new AnimationClip();
                var sourceClip=sources.Single(c=>c.name==sourceName);float loopLength=sourceClip.length;
                EditorUtility.CopySerialized(sourceClip,clip);clip.name=name;
                foreach(var c in upper)
                {
                    // Upper-body hold curves must fit this gait's loop. Longer copied
                    // curves extend the clip and create a frozen tail after each step.
                    float sourceLength=c.curve.keys.Last().time;
                    var keys=c.curve.keys;
                    for(int i=0;i<keys.Length;i++)
                    {
                        var key=keys[i];float factor=sourceLength>0?loopLength/sourceLength:1f;
                        key.time*=factor;key.inTangent/=factor;key.outTangent/=factor;keys[i]=key;
                    }
                    AnimationUtility.SetEditorCurve(clip,c.binding,new AnimationCurve(keys));
                }
                var settings=AnimationUtility.GetAnimationClipSettings(clip);settings.loopTime=true;settings.loopBlend=true;AnimationUtility.SetAnimationClipSettings(clip,settings);
                if(create)AssetDatabase.CreateAsset(clip,path);else EditorUtility.SetDirty(clip);
                return clip;
            }
            var walk=Make("Armature|Walk_Loop","A_Worker_PushWalk");
            var jog=Make("Armature|Jog_Fwd_Loop","A_Worker_PushJog");
            var controller=AssetDatabase.LoadAssetAtPath<AnimatorController>(Root+"/Animations/AC_Worker.controller");
            var state=controller.layers[0].stateMachine.states.Single(s=>s.state.name=="PushWalk").state;
            var tree=state.motion as BlendTree;
            if(tree==null){tree=new BlendTree{name="Travel paced walk and jog"};AssetDatabase.AddObjectToAsset(tree,controller);}
            tree.blendType=BlendTreeType.Simple1D;tree.blendParameter="Speed";tree.useAutomaticThresholds=false;
            // Reference stance speeds at the retained 0.77345 worker scale are ~0.77 and 2.5 m/s.
            tree.children=new[]{new ChildMotion{motion=walk,threshold=1.25f,timeScale=2.5f/0.77f},new ChildMotion{motion=jog,threshold=2.75f,timeScale=1f}};
            state.motion=tree;EditorUtility.SetDirty(tree);EditorUtility.SetDirty(state);EditorUtility.SetDirty(controller);AssetDatabase.SaveAssets();
        }
        public static void ExportBaseline()
        {
            var prefab=AssetDatabase.LoadAssetAtPath<GameObject>(Root+"/Worker.prefab");
            var instance=UnityEngine.Object.Instantiate(prefab);
            try
            {
                var renderer=instance.GetComponentInChildren<SkinnedMeshRenderer>();var mesh=renderer.sharedMesh;
                var bones=renderer.bones;
                var data=new Payload{vertices=mesh.vertices,normals=mesh.normals,uv=mesh.uv,triangles=mesh.triangles,
                    weights=mesh.boneWeights.Select(w=>new Skin{a=w.boneIndex0,b=w.boneIndex1,wa=w.weight0,wb=w.weight1}).ToArray(),
                    bones=bones.Select((b,i)=>new Bone{name=b.name,parent=Array.IndexOf(bones,b.parent),position=b.localPosition,rotation=b.localRotation,scale=b.localScale,bindpose=mesh.bindposes[i]}).ToArray(),height=mesh.bounds.size.z*prefab.transform.localScale.y};
                File.WriteAllText(Path.Combine(Evidence,"worker-baseline.json"),JsonUtility.ToJson(data,true));
                var lines=new System.Collections.Generic.List<string>();
                foreach(var clip in AssetDatabase.LoadAllAssetsAtPath(Root+"/Source/UAL1_Standard.fbx").OfType<AnimationClip>()) lines.Add($"CLIP {clip.name} {clip.length}");
                foreach(string name in new[]{"A_Worker_PushIdle","A_Worker_PushWalk"})
                {
                    var clip=AssetDatabase.LoadAssetAtPath<AnimationClip>(Root+"/Animations/"+name+".anim");
                    foreach(var binding in AnimationUtility.GetCurveBindings(clip))
                    {
                        var c=AnimationUtility.GetEditorCurve(clip,binding);
                        lines.Add($"CURVE {name}|{binding.path}|{binding.propertyName}|{c.Evaluate(0)}|{c.Evaluate(clip.length/2)}");
                    }
                }
                File.WriteAllLines(Path.Combine(Evidence,"animation-curves.txt"),lines);
                var walk=AssetDatabase.LoadAssetAtPath<AnimationClip>(Root+"/Animations/A_Worker_PushWalk.anim");
                var animator=instance.GetComponent<Animator>();
                var steps=new System.Collections.Generic.List<string>{"time,lx,ly,lz,rx,ry,rz"};
                for(int i=0;i<=160;i++)
                {
                    float t=walk.length*i/160f;walk.SampleAnimation(instance,t);
                    var l=animator.GetBoneTransform(HumanBodyBones.LeftFoot).position;var r=animator.GetBoneTransform(HumanBodyBones.RightFoot).position;
                    steps.Add($"{t},{l.x},{l.y},{l.z},{r.x},{r.y},{r.z}");
                }
                File.WriteAllLines(Path.Combine(Evidence,"source-walk-feet.csv"),steps);
                Debug.Log($"WORKER_EXPORT vertices={mesh.vertexCount} tris={mesh.triangles.Length/3} height={data.height} bounds={mesh.bounds}");
            }
            finally{UnityEngine.Object.DestroyImmediate(instance);}
        }
    }
}
