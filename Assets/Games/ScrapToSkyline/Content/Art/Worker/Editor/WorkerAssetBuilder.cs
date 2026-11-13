using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEditor.SceneManagement;

namespace Games.ScrapToSkyline.Content.Art.Worker.Editor
{
    public static class WorkerAssetBuilder
    {
        private const string RootDir = "Assets/Games/ScrapToSkyline/Content/Art/Worker";
        private const string BaseFbxPath = RootDir + "/Source/Superhero_Male_FullBody.fbx";
        private const string AnimFbxPath = RootDir + "/Source/UAL1_Standard.fbx";

        public static void BuildAll()
        {
            Debug.Log("STS_BUILD_ALL: Starting complete worker asset build.");

            EnsureDirectories();

            // 1. Configure Source FBX Importers
            ConfigureImporters();

            // 2. Create Material
            Material mat = CreateWorkerMaterial();

            // 3. Extract & Create Animation Clips
            AnimationClip pushWalkClip, pushIdleClip;
            CreateAnimationClips(out pushWalkClip, out pushIdleClip);

            // 4. Create Animator Controller
            AnimatorController controller = CreateAnimatorController(pushWalkClip, pushIdleClip);

            // 5. Create Decimated Mesh
            Mesh workerMesh = CreateDecimatedMesh();

            // 6. Build Prefab
            GameObject prefab = BuildWorkerPrefab(workerMesh, mat, controller);

            // 7. Create Preview Scene
            CreatePreviewScene(prefab, mat);

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            Debug.Log("STS_BUILD_ALL: Completed successfully!");
        }

        private static void EnsureDirectories()
        {
            foreach (var sub in new[] { "Materials", "Animations", "Meshes", "Source", "Editor" })
            {
                string path = $"{RootDir}/{sub}";
                if (!AssetDatabase.IsValidFolder(path))
                    AssetDatabase.CreateFolder(RootDir, sub);
            }
        }

        private static void ConfigureImporters()
        {
            var baseImporter = AssetImporter.GetAtPath(BaseFbxPath) as ModelImporter;
            if (baseImporter != null)
            {
                baseImporter.animationType = ModelImporterAnimationType.Human;
                baseImporter.avatarSetup = ModelImporterAvatarSetup.CreateFromThisModel;
                baseImporter.materialImportMode = ModelImporterMaterialImportMode.None;
                baseImporter.isReadable = true;
                baseImporter.SaveAndReimport();
            }

            var baseAvatar = AssetDatabase.LoadAssetAtPath<Avatar>(BaseFbxPath);

            var animImporter = AssetImporter.GetAtPath(AnimFbxPath) as ModelImporter;
            if (animImporter != null)
            {
                animImporter.animationType = ModelImporterAnimationType.Human;
                animImporter.avatarSetup = ModelImporterAvatarSetup.CopyFromOther;
                animImporter.sourceAvatar = baseAvatar;
                animImporter.SaveAndReimport();
            }
        }

        private static Material CreateWorkerMaterial()
        {
            string matPath = $"{RootDir}/Materials/MAT_Worker.mat";
            var mat = AssetDatabase.LoadAssetAtPath<Material>(matPath);
            if (mat == null)
            {
                var shader = Shader.Find("Universal Render Pipeline/Lit");
                if (shader == null) shader = Shader.Find("Standard");
                mat = new Material(shader);
                mat.name = "MAT_Worker";
                AssetDatabase.CreateAsset(mat, matPath);
            }

            string texPath = $"{RootDir}/Materials/T_Worker_BaseColor.png";
            var tex = AssetDatabase.LoadAssetAtPath<Texture2D>(texPath);
            if (tex != null)
            {
                mat.SetTexture("_BaseMap", tex);
                mat.SetColor("_BaseColor", Color.white);
            }
            else
            {
                // Fallback project teal
                mat.SetColor("_BaseColor", new Color(0.10f, 0.48f, 0.52f));
            }

            mat.SetFloat("_Smoothness", 0.2f);
            mat.SetFloat("_Metallic", 0.0f);
            EditorUtility.SetDirty(mat);
            return mat;
        }

        private static void CreateAnimationClips(out AnimationClip pushWalkClip, out AnimationClip pushIdleClip)
        {
            string walkPath = $"{RootDir}/Animations/A_Worker_PushWalk.anim";
            string idlePath = $"{RootDir}/Animations/A_Worker_PushIdle.anim";

            AnimationClip srcPush = null;
            foreach (var obj in AssetDatabase.LoadAllAssetsAtPath(AnimFbxPath))
            {
                if (obj is AnimationClip clip && clip.name == "Armature|Push_Loop")
                {
                    srcPush = clip;
                    break;
                }
            }

            if (srcPush == null)
                throw new System.InvalidOperationException("Armature|Push_Loop not found in UAL1 FBX");

            // 1. Create Push Walk clip
            pushWalkClip = new AnimationClip();
            EditorUtility.CopySerialized(srcPush, pushWalkClip);
            pushWalkClip.name = "A_Worker_PushWalk";

            // Configure looping
            var settings = AnimationUtility.GetAnimationClipSettings(pushWalkClip);
            settings.loopTime = true;
            settings.loopBlend = true;
            settings.loopBlendPositionY = true;
            settings.loopBlendPositionXZ = true;
            settings.loopBlendOrientation = true;
            AnimationUtility.SetAnimationClipSettings(pushWalkClip, settings);
            AssetDatabase.CreateAsset(pushWalkClip, walkPath);

            // 2. Create Push Idle clip (sampled from contact posture at start of Push_Loop)
            // Creates a stable 1.0s looping contact idle pose
            pushIdleClip = new AnimationClip();
            pushIdleClip.name = "A_Worker_PushIdle";
            pushIdleClip.frameRate = 30f;

            // Copy curve bindings from srcPush, evaluate at t=0 and t=1
            var bindings = AnimationUtility.GetCurveBindings(srcPush);
            foreach (var binding in bindings)
            {
                var curve = AnimationUtility.GetEditorCurve(srcPush, binding);
                if (curve != null && curve.length > 0)
                {
                    float val0 = curve.Evaluate(0f);
                    float valMid = curve.Evaluate(0.5f);
                    // Create subtle natural breathing/hold curve
                    var newCurve = new AnimationCurve();
                    newCurve.AddKey(new Keyframe(0f, val0));
                    newCurve.AddKey(new Keyframe(0.75f, Mathf.Lerp(val0, valMid, 0.08f)));
                    newCurve.AddKey(new Keyframe(1.5f, val0));
                    AnimationUtility.SetEditorCurve(pushIdleClip, binding, newCurve);
                }
            }

            var idleSettings = AnimationUtility.GetAnimationClipSettings(pushIdleClip);
            idleSettings.loopTime = true;
            idleSettings.loopBlend = true;
            idleSettings.loopBlendPositionY = true;
            idleSettings.loopBlendPositionXZ = true;
            idleSettings.loopBlendOrientation = true;
            AnimationUtility.SetAnimationClipSettings(pushIdleClip, idleSettings);
            AssetDatabase.CreateAsset(pushIdleClip, idlePath);

            Debug.Log($"STS_CLIPS_CREATED: walk={pushWalkClip.length:F2}s idle={pushIdleClip.length:F2}s");
        }

        public static AnimatorController CreateAnimatorController(AnimationClip pushWalk, AnimationClip pushIdle)
        {
            string controllerPath = $"{RootDir}/Animations/AC_Worker.controller";
            var controller = AnimatorController.CreateAnimatorControllerAtPath(controllerPath);

            // Parameters: Speed (Float), MotionSpeed (Float)
            controller.AddParameter("Speed", AnimatorControllerParameterType.Float);
            controller.AddParameter("MotionSpeed", AnimatorControllerParameterType.Float);

            // Root state machine on base layer
            var stateMachine = controller.layers[0].stateMachine;

            // State 1: PushIdle (Default)
            var idleState = stateMachine.AddState("PushIdle", new Vector3(200, 0, 0));
            idleState.motion = pushIdle;
            idleState.speed = 1.0f;
            stateMachine.defaultState = idleState;

            // State 2: PushWalk (Cadence scaled by MotionSpeed)
            var walkState = stateMachine.AddState("PushWalk", new Vector3(200, 100, 0));
            walkState.motion = pushWalk;
            walkState.speed = 1.0f;
            walkState.speedParameterActive = true;
            walkState.speedParameter = "MotionSpeed";

            // Transitions: Idle -> Walk
            var toWalk = idleState.AddTransition(walkState);
            toWalk.hasExitTime = false;
            toWalk.duration = 0.15f;
            toWalk.hasFixedDuration = true;
            toWalk.AddCondition(AnimatorConditionMode.Greater, 0.05f, "Speed");

            // Transitions: Walk -> Idle
            var toIdle = walkState.AddTransition(idleState);
            toIdle.hasExitTime = false;
            toIdle.duration = 0.20f;
            toIdle.hasFixedDuration = true;
            toIdle.AddCondition(AnimatorConditionMode.Less, 0.05f, "Speed");

            // Enable IK Pass on base layer
            var layers = controller.layers;
            layers[0].iKPass = true;
            controller.layers = layers;

            EditorUtility.SetDirty(controller);
            Debug.Log($"STS_CONTROLLER_CREATED: path={controllerPath} params=Speed,MotionSpeed");
            return controller;
        }

        public static void RebuildControllerOnly()
        {
            string walkPath = $"{RootDir}/Animations/A_Worker_PushWalk.anim";
            string idlePath = $"{RootDir}/Animations/A_Worker_PushIdle.anim";
            var walk = AssetDatabase.LoadAssetAtPath<AnimationClip>(walkPath);
            var idle = AssetDatabase.LoadAssetAtPath<AnimationClip>(idlePath);
            CreateAnimatorController(walk, idle);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("STS_REBUILD_CONTROLLER: Successfully rebuilt AC_Worker.controller with cadence matching.");
        }

        private static Mesh CreateDecimatedMesh()
        {
            string meshPath = $"{RootDir}/Meshes/Worker_Mesh.asset";
            var baseGo = AssetDatabase.LoadAssetAtPath<GameObject>(BaseFbxPath);
            SkinnedMeshRenderer bodySmr = null;
            foreach (var smr in baseGo.GetComponentsInChildren<SkinnedMeshRenderer>())
            {
                if (smr.name.Contains("SuperHero_Male") || smr.name.Contains("Sphere"))
                {
                    bodySmr = smr;
                    break;
                }
            }

            if (bodySmr == null)
                throw new System.InvalidOperationException("Body SMR not found on base model");

            // Cell size 0.0335 gives ~3,700 triangles (target <=4k)
            Mesh decimated = ClusterMesh(bodySmr.sharedMesh, 0.0335f);
            decimated.name = "Worker_Mesh";

            AssetDatabase.CreateAsset(decimated, meshPath);
            Debug.Log($"STS_MESH_CREATED: path={meshPath} verts={decimated.vertexCount} tris={decimated.triangles.Length / 3}");
            return decimated;
        }

        private static GameObject BuildWorkerPrefab(Mesh workerMesh, Material material, AnimatorController controller)
        {
            string prefabPath = $"{RootDir}/Worker.prefab";

            var baseGo = AssetDatabase.LoadAssetAtPath<GameObject>(BaseFbxPath);
            var baseAvatar = AssetDatabase.LoadAssetAtPath<Avatar>(BaseFbxPath);

            var instance = UnityEngine.Object.Instantiate(baseGo);
            instance.name = "Worker";

            // Remove extra SMRs (Eyes, Eyebrows) so only ONE SMR remains
            var smrs = instance.GetComponentsInChildren<SkinnedMeshRenderer>();
            SkinnedMeshRenderer retainedSmr = null;
            foreach (var smr in smrs)
            {
                if (smr.name.Contains("SuperHero_Male") || smr.name.Contains("Sphere"))
                {
                    retainedSmr = smr;
                }
                else
                {
                    UnityEngine.Object.DestroyImmediate(smr.gameObject);
                }
            }

            if (retainedSmr == null)
                throw new System.InvalidOperationException("Target SMR not found on instantiated worker");

            retainedSmr.name = "WorkerVisual";
            retainedSmr.sharedMesh = workerMesh;
            retainedSmr.sharedMaterial = material;
            retainedSmr.quality = SkinQuality.Bone2; // 2 bone weights for mobile

            // Setup Animator on Root
            var animator = instance.GetComponent<Animator>();
            if (animator == null) animator = instance.AddComponent<Animator>();
            animator.avatar = baseAvatar;
            animator.runtimeAnimatorController = controller;
            animator.applyRootMotion = false;
            animator.cullingMode = AnimatorCullingMode.CullUpdateTransforms;

            // Scale to match WorkerProxy height: 1.40 units
            // Base character is 1.81007m tall; scale factor = 1.4 / 1.81007 = 0.77345f
            float scaleFactor = 1.4f / 1.81007f;
            instance.transform.localScale = Vector3.one * scaleFactor;
            instance.transform.position = Vector3.zero;
            instance.transform.rotation = Quaternion.identity;

            // Save Prefab
            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(instance, prefabPath);
            UnityEngine.Object.DestroyImmediate(instance);

            Debug.Log($"STS_PREFAB_CREATED: path={prefabPath} scale={scaleFactor:F4} SMRs=1 bones=65");
            return prefab;
        }

        private static void CreatePreviewScene(GameObject workerPrefab, Material workerMat)
        {
            string scenePath = $"{RootDir}/WorkerPreview.unity";
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            // 1. Camera matching fixed game angle
            var camGo = new GameObject("Main Camera");
            var cam = camGo.AddComponent<Camera>();
            cam.orthographic = true;
            cam.orthographicSize = 2.2f;
            cam.nearClipPlane = 0.1f;
            cam.farClipPlane = 50f;
            camGo.transform.position = new Vector3(2.5f, 3.2f, -4.5f);
            camGo.transform.rotation = Quaternion.Euler(30f, -25f, 0f);
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.20f, 0.22f, 0.25f);

            // 2. Directional Light
            var lightGo = new GameObject("Directional Light");
            var light = lightGo.AddComponent<Light>();
            light.type = LightType.Directional;
            light.color = new Color(1.0f, 0.95f, 0.88f);
            light.intensity = 1.2f;
            lightGo.transform.rotation = Quaternion.Euler(50f, -30f, 0f);

            // 3. Ground Plane
            var ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
            ground.name = "Ground";
            ground.transform.position = Vector3.zero;
            ground.transform.localScale = Vector3.one * 0.5f;

            // 4. Cart Group matching Yard_001 dimensions
            var cartGroup = new GameObject("Preview_CartGroup");
            cartGroup.transform.position = Vector3.zero;

            // Materials
            var cartMat = AssetDatabase.LoadAssetAtPath<Material>("Assets/Games/ScrapToSkyline/Content/Art/Materials/MAT_GreyboxCart.mat");
            if (cartMat == null) cartMat = workerMat;

            // Cart body & handle matching InventoryStackPresenter runtime dimensions
            // CartProxy localPosition = (0, 0.29, 0.25), scale = (1.1, 0.13, 1.3)
            CreateBox("CartBed", cartGroup.transform, new Vector3(0f, 0.29f, 0.25f), new Vector3(1.1f, 0.13f, 1.3f), cartMat);
            CreateBox("CartSide_L", cartGroup.transform, new Vector3(-0.5f, 0.48f, 0.25f), new Vector3(0.1f, 0.28f, 1.3f), cartMat);
            CreateBox("CartSide_R", cartGroup.transform, new Vector3(0.5f, 0.48f, 0.25f), new Vector3(0.1f, 0.28f, 1.3f), cartMat);
            CreateBox("CartEnd_F", cartGroup.transform, new Vector3(0f, 0.48f, 0.85f), new Vector3(0.9f, 0.28f, 0.1f), cartMat);
            CreateBox("CartEnd_B", cartGroup.transform, new Vector3(0f, 0.48f, -0.35f), new Vector3(0.9f, 0.28f, 0.1f), cartMat);

            // Push Handle at runtime position (0, 0.65, -0.40)
            var handle = CreateBox("PushHandle", cartGroup.transform, new Vector3(0f, 0.65f, -0.4f), new Vector3(0.72f, 0.08f, 0.1f), cartMat);
            handle.GetComponent<MeshRenderer>().sharedMaterial.color = new Color(0.85f, 0.55f, 0.15f); // Distinct handle color

            // 5. Worker Prefab instance at WorkerProxy location (0, 0, -0.55)
            var workerInstance = (GameObject)PrefabUtility.InstantiatePrefab(workerPrefab);
            workerInstance.name = "Worker_Preview";
            workerInstance.transform.SetParent(cartGroup.transform, false);
            workerInstance.transform.localPosition = new Vector3(0f, 0f, -0.55f);
            workerInstance.transform.localRotation = Quaternion.identity;

            EditorSceneManager.SaveScene(scene, scenePath);
            Debug.Log($"STS_PREVIEW_SCENE_CREATED: path={scenePath}");
        }

        private static GameObject CreateBox(string name, Transform parent, Vector3 pos, Vector3 scale, Material mat)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            go.transform.localScale = scale;
            if (mat != null) go.GetComponent<MeshRenderer>().sharedMaterial = mat;
            return go;
        }

        private static Mesh ClusterMesh(Mesh src, float cellSize)
        {
            var srcVerts = src.vertices;
            var srcNormals = src.normals;
            var srcUvs = src.uv;
            var srcWeights = src.boneWeights;
            var srcTris = src.triangles;

            var cellMap = new Dictionary<Vector3Int, int>();
            var newPositions = new List<Vector3>();
            var newNormals = new List<Vector3>();
            var newUvs = new List<Vector2>();
            var newWeights = new List<BoneWeight>();

            var cellCounts = new List<int>();
            var boneWeightSums = new List<float[]>();

            int numBones = src.bindposes.Length > 0 ? src.bindposes.Length : 65;
            int[] vertToNewIndex = new int[srcVerts.Length];

            for (int i = 0; i < srcVerts.Length; i++)
            {
                var v = srcVerts[i];
                var cell = new Vector3Int(
                    Mathf.FloorToInt(v.x / cellSize),
                    Mathf.FloorToInt(v.y / cellSize),
                    Mathf.FloorToInt(v.z / cellSize)
                );

                if (!cellMap.TryGetValue(cell, out int newIdx))
                {
                    newIdx = newPositions.Count;
                    cellMap[cell] = newIdx;
                    newPositions.Add(v);
                    newNormals.Add(srcNormals != null && srcNormals.Length > i ? srcNormals[i] : Vector3.up);
                    newUvs.Add(srcUvs != null && srcUvs.Length > i ? srcUvs[i] : Vector2.zero);
                    cellCounts.Add(1);

                    var bWeights = new float[numBones];
                    if (srcWeights != null && srcWeights.Length > i)
                        AccumulateBoneWeight(bWeights, srcWeights[i]);
                    boneWeightSums.Add(bWeights);
                }
                else
                {
                    newPositions[newIdx] += v;
                    if (srcNormals != null && srcNormals.Length > i)
                        newNormals[newIdx] += srcNormals[i];
                    if (srcUvs != null && srcUvs.Length > i)
                        newUvs[newIdx] += srcUvs[i];
                    cellCounts[newIdx]++;

                    if (srcWeights != null && srcWeights.Length > i)
                        AccumulateBoneWeight(boneWeightSums[newIdx], srcWeights[i]);
                }

                vertToNewIndex[i] = newIdx;
            }

            for (int i = 0; i < newPositions.Count; i++)
            {
                int count = cellCounts[i];
                newPositions[i] /= count;
                newNormals[i] = newNormals[i].normalized;
                newUvs[i] /= count;

                var bWeights = boneWeightSums[i];
                int b0 = 0, b1 = 0;
                float w0 = 0f, w1 = 0f;
                for (int b = 0; b < bWeights.Length; b++)
                {
                    float w = bWeights[b];
                    if (w > w0)
                    {
                        w1 = w0; b1 = b0;
                        w0 = w; b0 = b;
                    }
                    else if (w > w1)
                    {
                        w1 = w; b1 = b;
                    }
                }

                float sum = w0 + w1;
                var bw = new BoneWeight();
                if (sum > 0.0001f)
                {
                    bw.boneIndex0 = b0;
                    bw.weight0 = w0 / sum;
                    bw.boneIndex1 = b1;
                    bw.weight1 = w1 / sum;
                }
                else
                {
                    bw.boneIndex0 = 0;
                    bw.weight0 = 1f;
                }
                newWeights.Add(bw);
            }

            var newTris = new List<int>();
            var triSet = new HashSet<long>();

            for (int i = 0; i < srcTris.Length; i += 3)
            {
                int c0 = vertToNewIndex[srcTris[i]];
                int c1 = vertToNewIndex[srcTris[i + 1]];
                int c2 = vertToNewIndex[srcTris[i + 2]];

                if (c0 != c1 && c1 != c2 && c2 != c0)
                {
                    long minIdx = Mathf.Min(c0, Mathf.Min(c1, c2));
                    long maxIdx = Mathf.Max(c0, Mathf.Max(c1, c2));
                    long midIdx = (c0 + c1 + c2) - minIdx - maxIdx;
                    long triHash = (minIdx << 40) | (midIdx << 20) | maxIdx;

                    if (triSet.Add(triHash))
                    {
                        newTris.Add(c0);
                        newTris.Add(c1);
                        newTris.Add(c2);
                    }
                }
            }

            var dest = new Mesh();
            dest.name = src.name + "_Decimated";
            dest.SetVertices(newPositions);
            dest.SetNormals(newNormals);
            dest.SetUVs(0, newUvs);
            dest.boneWeights = newWeights.ToArray();
            dest.bindposes = src.bindposes;
            dest.SetTriangles(newTris, 0);
            dest.RecalculateBounds();

            return dest;
        }

        private static void AccumulateBoneWeight(float[] bWeights, BoneWeight bw)
        {
            if (bw.weight0 > 0f && bw.boneIndex0 < bWeights.Length) bWeights[bw.boneIndex0] += bw.weight0;
            if (bw.weight1 > 0f && bw.boneIndex1 < bWeights.Length) bWeights[bw.boneIndex1] += bw.weight1;
            if (bw.weight2 > 0f && bw.boneIndex2 < bWeights.Length) bWeights[bw.boneIndex2] += bw.weight2;
            if (bw.weight3 > 0f && bw.boneIndex3 < bWeights.Length) bWeights[bw.boneIndex3] += bw.weight3;
        }
    }
}
