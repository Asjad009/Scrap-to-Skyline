using System;
using System.IO;
using System.Linq;
using Games.ScrapToSkyline.Gameplay;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

namespace Games.ScrapToSkyline.Editor
{
    /// <summary>
    /// V3 worker life: adds Fidget (UAL Idle_Talking_Loop) and Celebrate (UAL Dance_Loop) states with triggers to
    /// AC_Worker (Humanoid, root motion off, same avatar as the push clips) and creates the hi-vis helper material.
    /// Idempotent. Batch: -executeMethod Games.ScrapToSkyline.Editor.WorkerLifeSetup.Apply
    /// </summary>
    public static class WorkerLifeSetup
    {
        private const string WorkerDir = "Assets/Games/ScrapToSkyline/Content/Art/Worker";
        private const string ControllerPath = WorkerDir + "/Animations/AC_Worker.controller";
        private const string UalPath = WorkerDir + "/Source/UAL1_Standard.fbx";

        [MenuItem("Scrap to Skyline/Visual/Apply Worker Life")]
        public static void Apply()
        {
            var fidget = Clip("Armature|Idle_Talking_Loop", WorkerDir + "/Animations/A_Worker_Fidget.anim", false);
            var celebrate = Clip("Armature|Dance_Loop", WorkerDir + "/Animations/A_Worker_Celebrate.anim", true);
            ConfigureController(fidget, celebrate);
            HelperMaterial();
            AssetDatabase.SaveAssets();
            Debug.Log($"STS_WORKER_LIFE_APPLIED fidget={fidget.length:F2}s celebrate={celebrate.length:F2}s");
        }

        private static AnimationClip Clip(string source, string path, bool loop)
        {
            var src = AssetDatabase.LoadAllAssetsAtPath(UalPath).OfType<AnimationClip>().FirstOrDefault(c => c.name == source)
                ?? throw new InvalidOperationException(source + " not found in UAL1_Standard.fbx");
            var clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(path);
            bool created = clip == null;
            if (created) clip = new AnimationClip();
            EditorUtility.CopySerialized(src, clip);
            clip.name = Path.GetFileNameWithoutExtension(path);
            var settings = AnimationUtility.GetAnimationClipSettings(clip);
            settings.loopTime = loop; settings.loopBlend = loop;
            settings.loopBlendOrientation = true; settings.loopBlendPositionY = true; settings.loopBlendPositionXZ = true;
            settings.keepOriginalOrientation = true; settings.keepOriginalPositionY = true; settings.keepOriginalPositionXZ = true;
            AnimationUtility.SetAnimationClipSettings(clip, settings);
            if (created) AssetDatabase.CreateAsset(clip, path); else EditorUtility.SetDirty(clip);
            return clip;
        }

        private static void ConfigureController(AnimationClip fidgetClip, AnimationClip celebrateClip)
        {
            var controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(ControllerPath) ?? throw new FileNotFoundException(ControllerPath);
            foreach (var name in new[] { "Fidget", "Celebrate" })
                if (controller.parameters.All(p => p.name != name)) controller.AddParameter(name, AnimatorControllerParameterType.Trigger);
            var sm = controller.layers[0].stateMachine;
            foreach (var child in sm.states.Where(s => s.state.name == "Fidget" || s.state.name == "Celebrate").ToArray()) sm.RemoveState(child.state);
            foreach (var t in sm.anyStateTransitions.Where(t => t.destinationState == null).ToArray()) sm.RemoveAnyStateTransition(t);
            var idle = sm.states.First(s => s.state.name == "PushIdle").state;
            var move = sm.states.First(s => s.state.name == "PushWalk").state;

            var fidget = sm.AddState("Fidget", new Vector3(480, 0, 0));
            fidget.motion = fidgetClip; fidget.writeDefaultValues = idle.writeDefaultValues;
            var celebrate = sm.AddState("Celebrate", new Vector3(480, 120, 0));
            celebrate.motion = celebrateClip; celebrate.writeDefaultValues = idle.writeDefaultValues;

            var toFidget = idle.AddTransition(fidget);
            toFidget.hasExitTime = false; toFidget.duration = .35f; toFidget.hasFixedDuration = true;
            toFidget.AddCondition(AnimatorConditionMode.If, 0, "Fidget");
            toFidget.AddCondition(AnimatorConditionMode.Less, .05f, "Speed");
            var fidgetDone = fidget.AddTransition(idle);
            fidgetDone.hasExitTime = true; fidgetDone.exitTime = .9f; fidgetDone.duration = .35f; fidgetDone.hasFixedDuration = true;
            var fidgetMove = fidget.AddTransition(move);
            fidgetMove.hasExitTime = false; fidgetMove.duration = .15f; fidgetMove.hasFixedDuration = true;
            fidgetMove.AddCondition(AnimatorConditionMode.Greater, .05f, "Speed");

            var toCelebrate = sm.AddAnyStateTransition(celebrate);
            toCelebrate.hasExitTime = false; toCelebrate.duration = .2f; toCelebrate.hasFixedDuration = true; toCelebrate.canTransitionToSelf = false;
            toCelebrate.AddCondition(AnimatorConditionMode.If, 0, "Celebrate");
            toCelebrate.AddCondition(AnimatorConditionMode.Less, .1f, "Speed");
            float seconds = Mathf.Max(.5f, GameFeelSettings.Default.workerCelebrateSeconds);
            var celebrateDone = celebrate.AddTransition(idle);
            celebrateDone.hasExitTime = true; celebrateDone.exitTime = Mathf.Max(.5f, seconds / Mathf.Max(.1f, celebrateClip.length)); celebrateDone.duration = .3f; celebrateDone.hasFixedDuration = true;
            var celebrateMove = celebrate.AddTransition(move);
            celebrateMove.hasExitTime = false; celebrateMove.duration = .12f; celebrateMove.hasFixedDuration = true;
            celebrateMove.AddCondition(AnimatorConditionMode.Greater, .1f, "Speed");
            EditorUtility.SetDirty(controller);
        }

        private static void HelperMaterial()
        {
            const string texPath = WorkerDir + "/Materials/T_Worker_Helper.png", matPath = WorkerDir + "/Materials/MAT_Worker_Helper.mat";
            var tex = AssetDatabase.LoadAssetAtPath<Texture2D>(texPath) ?? throw new FileNotFoundException(texPath + " (run Tools/art/build_world_textures.py)");
            var importer = (TextureImporter)AssetImporter.GetAtPath(texPath);
            var reference = (TextureImporter)AssetImporter.GetAtPath(WorkerDir + "/Materials/T_Worker_Workwear.png");
            if (importer != null && reference != null)
            {
                importer.maxTextureSize = reference.maxTextureSize; importer.mipmapEnabled = reference.mipmapEnabled; importer.filterMode = reference.filterMode;
                var android = importer.GetPlatformTextureSettings("Android");
                android.overridden = true; android.maxTextureSize = 512; android.format = TextureImporterFormat.ASTC_6x6;
                importer.SetPlatformTextureSettings(android); importer.SaveAndReimport();
            }
            var baseMat = AssetDatabase.LoadAssetAtPath<Material>(WorkerDir + "/Materials/MAT_Worker.mat");
            var mat = AssetDatabase.LoadAssetAtPath<Material>(matPath);
            if (mat == null) { mat = new Material(baseMat); AssetDatabase.CreateAsset(mat, matPath); }
            else mat.CopyPropertiesFromMaterial(baseMat);
            mat.SetTexture("_BaseMap", tex); mat.SetTexture("_MainTex", tex);
            EditorUtility.SetDirty(mat);
            var art = AssetDatabase.LoadAssetAtPath<WorldArt>("Assets/Games/ScrapToSkyline/Content/Resources/WorldArt.asset");
            if (art != null) { art.helperMaterial = mat; EditorUtility.SetDirty(art); }
        }
    }
}
