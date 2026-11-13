using System;
using System.Collections.Generic;
using System.IO;
using Studio.Runtime.Movement;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Games.ScrapToSkyline.Editor
{
    public static class WorkerIntegrationSetup
    {
        private const string PrefabPath = "Assets/Games/ScrapToSkyline/Content/Art/Worker/Worker.prefab";
        private const string YardScenePath = "Assets/Games/ScrapToSkyline/Content/Scenes/Yard_001.unity";
        private const string MeshPath = "Assets/Games/ScrapToSkyline/Content/Art/Worker/Meshes/Worker_Mesh.asset";

        [MenuItem("Scrap to Skyline/Integrate Worker Art")]
        public static void Integrate()
        {
            Debug.Log("=== STS_WORKER_INTEGRATION_START ===");

            // 1. Update Worker.prefab to add WorkerGripIK
            UpdateWorkerPrefab();

            // 2. Update Yard_001.unity to replace WorkerProxy with Worker prefab instance
            UpdateYardScene();

            // 3. Verify Active Deform Bones
            VerifyDeformBones();

            Debug.Log("=== STS_WORKER_INTEGRATION_COMPLETE ===");
        }

        private static void UpdateWorkerPrefab()
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath);
            if (prefab == null)
                throw new InvalidOperationException($"Worker prefab not found at {PrefabPath}");

            GameObject instance = PrefabUtility.InstantiatePrefab(prefab) as GameObject;
            if (instance == null)
                throw new InvalidOperationException("Failed to instantiate Worker prefab for editing.");

            try
            {
                var gripIK = instance.GetComponent<WorkerGripIK>();
                if (gripIK == null)
                {
                    gripIK = instance.AddComponent<WorkerGripIK>();
                    gripIK.PositionWeight = 1f;
                    gripIK.RotationWeight = 0f;
                }

                var animator = instance.GetComponent<Animator>();
                if (animator != null)
                {
                    animator.applyRootMotion = false;
                    animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
                }

                PrefabUtility.SaveAsPrefabAsset(instance, PrefabPath);
                Debug.Log("STS_WORKER_PREFAB_UPDATED: WorkerGripIK attached with PositionWeight=1, RotationWeight=0, applyRootMotion=false.");
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(instance);
            }
        }

        private static void UpdateYardScene()
        {
            Scene scene = EditorSceneManager.OpenScene(YardScenePath, OpenSceneMode.Single);
            if (!scene.IsValid())
                throw new InvalidOperationException($"Failed to open scene at {YardScenePath}");

            GameObject player = GameObject.Find("WorkerCart");
            if (player == null)
                throw new InvalidOperationException("WorkerCart not found in Yard_001.");

            // Remove or disable WorkerProxy
            Transform proxy = player.transform.Find("WorkerProxy");
            if (proxy != null)
            {
                UnityEngine.Object.DestroyImmediate(proxy.gameObject);
                Debug.Log("STS_WORKER_PROXY_REPLACED: WorkerProxy capsule destroyed.");
            }

            // Find or instantiate Worker
            Transform existingWorker = player.transform.Find("Worker");
            GameObject workerObj;
            if (existingWorker == null)
            {
                var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath);
                if (prefab == null)
                    throw new InvalidOperationException($"Worker prefab not found at {PrefabPath}");

                workerObj = PrefabUtility.InstantiatePrefab(prefab, player.transform) as GameObject;
                workerObj.name = "Worker";
                workerObj.transform.localPosition = new Vector3(0f, 0f, -0.55f);
                workerObj.transform.localRotation = Quaternion.identity;
                Debug.Log("STS_WORKER_INSTANTIATED: Worker.prefab instantiated under WorkerCart at (0, 0, -0.55).");
            }
            else
            {
                workerObj = existingWorker.gameObject;
                workerObj.transform.localPosition = new Vector3(0f, 0f, -0.55f);
                workerObj.transform.localRotation = Quaternion.identity;
                Debug.Log("STS_WORKER_PRESERVED: Existing Worker instance updated.");
            }

            var animator = workerObj.GetComponent<Animator>();
            if (animator != null)
            {
                animator.applyRootMotion = false;
                animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
            }

            // Wire MovementMotor
            var motor = player.GetComponent<MovementMotor>();
            if (motor != null && animator != null)
            {
                SerializedObject motorSo = new SerializedObject(motor);
                SerializedProperty animProp = motorSo.FindProperty("_animator");
                if (animProp != null)
                {
                    animProp.objectReferenceValue = animator;
                    motorSo.ApplyModifiedPropertiesWithoutUndo();
                    Debug.Log("STS_MOTOR_WIRED: MovementMotor._animator serialized to Worker Animator.");
                }
            }

            if (!EditorSceneManager.SaveScene(scene))
                throw new IOException($"Failed to save modified scene at {YardScenePath}");

            AssetDatabase.SaveAssets();
            Debug.Log("STS_YARD_SCENE_SAVED: Yard_001 saved successfully with Worker integrated.");
        }

        public static void VerifyDeformBones()
        {
            var mesh = AssetDatabase.LoadAssetAtPath<Mesh>(MeshPath);
            if (mesh == null)
            {
                Debug.LogError($"Mesh not found at {MeshPath}");
                return;
            }

            var weights = mesh.boneWeights;
            var usedBoneIndices = new HashSet<int>();
            int maxInfluencesFound = 0;

            for (int i = 0; i < weights.Length; i++)
            {
                var bw = weights[i];
                int inf = 0;
                if (bw.weight0 > 0.0001f) { usedBoneIndices.Add(bw.boneIndex0); inf++; }
                if (bw.weight1 > 0.0001f) { usedBoneIndices.Add(bw.boneIndex1); inf++; }
                if (bw.weight2 > 0.0001f) { usedBoneIndices.Add(bw.boneIndex2); inf++; }
                if (bw.weight3 > 0.0001f) { usedBoneIndices.Add(bw.boneIndex3); inf++; }
                if (inf > maxInfluencesFound) maxInfluencesFound = inf;
            }

            int totalBonesInSkeleton = mesh.bindposes.Length;
            int activeDeformBones = usedBoneIndices.Count;

            Debug.Log($"STS_BONE_ANALYSIS: SkeletonHierarchyBones={totalBonesInSkeleton}, ActiveDeformBonesWithWeights={activeDeformBones}, MaxInfluencesPerVertex={maxInfluencesFound}");
            Debug.Log($"STS_BONE_TARGET_EVAL: Target was 30-60 deform bones. Active deform bones = {activeDeformBones}. Within target range: {activeDeformBones >= 30 && activeDeformBones <= 60}.");
        }
    }
}
