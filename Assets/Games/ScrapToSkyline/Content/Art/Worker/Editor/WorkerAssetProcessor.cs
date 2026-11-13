using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Games.ScrapToSkyline.Content.Art.Worker.Editor
{
    public static class WorkerAssetProcessor
    {
        private const string BaseFbxPath = "Assets/Games/ScrapToSkyline/Content/Art/Worker/Source/Superhero_Male_FullBody.fbx";
        private const string AnimFbxPath = "Assets/Games/ScrapToSkyline/Content/Art/Worker/Source/UAL1_Standard.fbx";

        public static void MeasureHandAlignment()
        {
            var baseGo = AssetDatabase.LoadAssetAtPath<GameObject>(BaseFbxPath);
            var instance = UnityEngine.Object.Instantiate(baseGo);
            instance.name = "Worker_Sample";
            instance.transform.position = new Vector3(0f, 0f, -0.55f);
            float scaleFactor = 1.4f / 1.81007f; // ~0.77345f
            instance.transform.localScale = Vector3.one * scaleFactor;

            Transform handL = FindChildRecursive(instance.transform, "hand_l");
            Transform handR = FindChildRecursive(instance.transform, "hand_r");

            if (handL == null || handR == null)
            {
                Debug.LogError("STS_SAMPLE_ERROR: Hands not found");
                UnityEngine.Object.DestroyImmediate(instance);
                return;
            }

            // T-pose hand positions
            Vector3 handlePos = new Vector3(0f, 0.65f, -0.40f);
            Debug.Log($"STS_HANDLE_TARGET: center={handlePos} width=0.72 (X from -0.36 to +0.36, Y=0.65, Z=-0.40)");
            Debug.Log($"STS_TPOSE_HAND_L: pos={handL.position} distToHandle={Vector3.Distance(handL.position, handlePos):F3}");
            Debug.Log($"STS_TPOSE_HAND_R: pos={handR.position} distToHandle={Vector3.Distance(handR.position, handlePos):F3}");

            // Load Push_Loop clip
            AnimationClip pushClip = null;
            AnimationClip idleClip = null;
            foreach (var obj in AssetDatabase.LoadAllAssetsAtPath(AnimFbxPath))
            {
                if (obj is AnimationClip clip)
                {
                    if (clip.name == "Armature|Push_Loop") pushClip = clip;
                    else if (clip.name == "Armature|Idle_Loop") idleClip = clip;
                }
            }

            if (pushClip == null)
            {
                Debug.LogError("STS_SAMPLE_ERROR: Push_Loop clip not found");
                UnityEngine.Object.DestroyImmediate(instance);
                return;
            }

            Debug.Log($"STS_PUSH_CLIP_FOUND: name={pushClip.name} length={pushClip.length:F2}s");

            // Sample Push_Loop at intervals
            int steps = 8;
            for (int i = 0; i <= steps; i++)
            {
                float t = (pushClip.length / steps) * i;
                pushClip.SampleAnimation(instance, t);

                Debug.Log($"STS_PUSH_SAMPLE t={t:F2}s: " +
                          $"HandL=({handL.position.x:F3}, {handL.position.y:F3}, {handL.position.z:F3}) " +
                          $"HandR=({handR.position.x:F3}, {handR.position.y:F3}, {handR.position.z:F3}) " +
                          $"dY_L={handL.position.y - handlePos.y:F3} dZ_L={handL.position.z - handlePos.z:F3} " +
                          $"dY_R={handR.position.y - handlePos.y:F3} dZ_R={handR.position.z - handlePos.z:F3}");
            }

            UnityEngine.Object.DestroyImmediate(instance);
        }

        private static Transform FindChildRecursive(Transform parent, string name)
        {
            if (parent.name == name) return parent;
            for (int i = 0; i < parent.childCount; i++)
            {
                var found = FindChildRecursive(parent.GetChild(i), name);
                if (found != null) return found;
            }
            return null;
        }
    }
}
