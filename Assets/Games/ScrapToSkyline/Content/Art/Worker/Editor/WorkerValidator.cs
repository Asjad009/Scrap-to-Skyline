using System.IO;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEditor.SceneManagement;

namespace Games.ScrapToSkyline.Content.Art.Worker.Editor
{
    public static class WorkerValidator
    {
        private const string RootDir = "Assets/Games/ScrapToSkyline/Content/Art/Worker";

        public static void RunValidation()
        {
            Debug.Log("STS_VALIDATION_START");

            // 1. Verify Prefab
            string prefabPath = $"{RootDir}/Worker.prefab";
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
            if (prefab == null)
            {
                Debug.LogError("STS_VAL_FAIL: Prefab not found");
                return;
            }

            var animator = prefab.GetComponent<Animator>();
            bool hasAnimator = animator != null;
            bool hasAvatar = animator != null && animator.avatar != null && animator.avatar.isValid && animator.avatar.isHuman;
            bool hasController = animator != null && animator.runtimeAnimatorController != null;

            Debug.Log($"STS_VAL_ANIMATOR: present={hasAnimator} avatarValid={hasAvatar} controllerValid={hasController}");

            var smrs = prefab.GetComponentsInChildren<SkinnedMeshRenderer>();
            int smrCount = smrs.Length;
            int triCount = 0;
            int vertCount = 0;
            int boneCount = 0;
            string matName = "";
            bool twoWeights = true;

            if (smrCount > 0)
            {
                var smr = smrs[0];
                var mesh = smr.sharedMesh;
                if (mesh != null)
                {
                    triCount = mesh.triangles.Length / 3;
                    vertCount = mesh.vertexCount;
                    boneCount = smr.bones.Length;
                    matName = smr.sharedMaterial != null ? smr.sharedMaterial.name : "null";

                    foreach (var bw in mesh.boneWeights)
                    {
                        if (bw.weight2 > 0.001f || bw.weight3 > 0.001f)
                        {
                            twoWeights = false;
                            break;
                        }
                    }
                }
            }

            Debug.Log($"STS_VAL_MESH: smrs={smrCount} verts={vertCount} tris={triCount} (budget <=4000: {triCount <= 4000}) bones={boneCount} mat={matName} maxTwoWeights={twoWeights}");

            // 2. Verify Scale and Pivot
            Vector3 scale = prefab.transform.localScale;
            float visibleHeight = 1.81007f * scale.y;
            Debug.Log($"STS_VAL_SCALE: scale={scale} visibleHeight={visibleHeight:F2} (target ~1.40: {Mathf.Abs(visibleHeight - 1.40f) < 0.05f})");

            // 3. Verify Animator Controller & Parameters
            var controller = animator != null ? animator.runtimeAnimatorController as AnimatorController : null;
            bool hasSpeedParam = false;
            if (controller != null)
            {
                foreach (var p in controller.parameters)
                {
                    if (p.name == "Speed" && p.type == AnimatorControllerParameterType.Float)
                        hasSpeedParam = true;
                }
            }
            Debug.Log($"STS_VAL_CONTROLLER: hasSpeedParam={hasSpeedParam}");

            // 4. Verify Preview Scene
            string scenePath = $"{RootDir}/WorkerPreview.unity";
            var scene = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);
            bool sceneLoaded = scene.IsValid();
            var previewWorker = GameObject.Find("Worker_Preview");
            var pushHandle = GameObject.Find("PushHandle");

            bool workerInScene = previewWorker != null;
            bool handleInScene = pushHandle != null;

            Vector3 handlePos = pushHandle != null ? pushHandle.transform.position : Vector3.zero;
            Vector3 workerPos = previewWorker != null ? previewWorker.transform.position : Vector3.zero;

            Debug.Log($"STS_VAL_PREVIEW: loaded={sceneLoaded} worker={workerInScene} handle={handleInScene} handlePos={handlePos} workerPos={workerPos}");

            Debug.Log("STS_VALIDATION_END");
        }
    }
}
