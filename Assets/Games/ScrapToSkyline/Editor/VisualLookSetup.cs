using System;
using System.IO;
using System.Linq;
using Games.ScrapToSkyline.Gameplay;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Games.ScrapToSkyline.Editor
{
    /// <summary>
    /// Reproducible V1 look: perspective gameplay camera, warm sun with soft shadows, gradient ambient,
    /// High/Low URP tiers (SSAO + post only on High) and the warm post-processing profile.
    /// Batch: -executeMethod Games.ScrapToSkyline.Editor.VisualLookSetup.Apply
    /// </summary>
    public static class VisualLookSetup
    {
        public const string LowPipelinePath = "Assets/Settings/RP_Mobile.asset";
        public const string HighPipelinePath = "Assets/Settings/RP_Mobile_High.asset";
        public const string LowRendererPath = "Assets/Settings/RD_Mobile.asset";
        public const string HighRendererPath = "Assets/Settings/RD_Mobile_High.asset";
        public const string ProfilePath = "Assets/Games/ScrapToSkyline/Content/Art/Look/VP_WarmLook.asset";
        public const string SettingsPath = "Assets/Games/ScrapToSkyline/Content/Resources/WorldLookSettings.asset";
        public const float FieldOfView = 35f, Pitch = 50f;

        [MenuItem("Scrap to Skyline/Visual/Apply World Look")]
        public static void Apply()
        {
            ConfigureRenderingTiers();
            var profile = ConfigureProfile();
            var settings = ConfigureSettings(profile);
            ConfigureScene(settings);
            AssetDatabase.SaveAssets();
            Debug.Log("STS_VISUAL_LOOK_APPLIED");
        }

        /// <summary>Idempotent: Low = RP_Mobile (hard short shadows), High = RP_Mobile_High (soft shadows, MSAA, SSAO).</summary>
        public static void ConfigureRenderingTiers()
        {
            var high = ConfigurePipelines();
            ConfigureQualityLevels(AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(LowPipelinePath), high);
        }

        private static UniversalRenderPipelineAsset ConfigurePipelines()
        {
            var low = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(LowPipelinePath)
                ?? throw new InvalidOperationException("Missing " + LowPipelinePath);
            if (AssetDatabase.LoadMainAssetAtPath(HighRendererPath) == null && !AssetDatabase.CopyAsset(LowRendererPath, HighRendererPath))
                throw new IOException("Could not create " + HighRendererPath);
            if (AssetDatabase.LoadMainAssetAtPath(HighPipelinePath) == null && !AssetDatabase.CopyAsset(LowPipelinePath, HighPipelinePath))
                throw new IOException("Could not create " + HighPipelinePath);
            var highRenderer = AssetDatabase.LoadAssetAtPath<UniversalRendererData>(HighRendererPath);
            AddAmbientOcclusion(highRenderer);
            var high = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(HighPipelinePath);

            // Low: hard, short, single-cascade shadows; no MSAA; plain renderer (no SSAO).
            SetPipeline(low, AssetDatabase.LoadAssetAtPath<UniversalRendererData>(LowRendererPath), msaa: 1, shadowRes: 1024, distance: 60f, cascades: 1, soft: false);
            // High: soft two-cascade shadows, 4x MSAA, renderer with SSAO.
            SetPipeline(high, highRenderer, msaa: 4, shadowRes: 2048, distance: 75f, cascades: 2, soft: true);
            return high;
        }

        private static void SetPipeline(UniversalRenderPipelineAsset asset, ScriptableRendererData renderer, int msaa, int shadowRes, float distance, int cascades, bool soft)
        {
            var so = new SerializedObject(asset);
            // Low tier renders the 3D view at 85% (fill-rate headroom for 30 FPS phones); the overlay HUD stays native.
            so.FindProperty("m_RenderScale").floatValue = soft ? 1f : .85f;
            var list = so.FindProperty("m_RendererDataList");
            list.arraySize = 1;
            list.GetArrayElementAtIndex(0).objectReferenceValue = renderer;
            so.FindProperty("m_DefaultRendererIndex").intValue = 0;
            so.FindProperty("m_MSAA").intValue = msaa;
            so.FindProperty("m_SupportsHDR").boolValue = false;
            so.FindProperty("m_MainLightShadowsSupported").boolValue = true;
            so.FindProperty("m_MainLightShadowmapResolution").intValue = shadowRes;
            so.FindProperty("m_ShadowDistance").floatValue = distance;
            so.FindProperty("m_ShadowCascadeCount").intValue = cascades;
            so.FindProperty("m_Cascade2Split").floatValue = 0.3f;
            so.FindProperty("m_ShadowDepthBias").floatValue = 1f;
            so.FindProperty("m_ShadowNormalBias").floatValue = 0.8f;
            so.FindProperty("m_SoftShadowsSupported").boolValue = soft;
            so.FindProperty("m_SoftShadowQuality").intValue = 2;
            so.FindProperty("m_AdditionalLightShadowsSupported").boolValue = false;
            so.FindProperty("m_UseSRPBatcher").boolValue = true;
            so.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(asset);
        }

        private static void AddAmbientOcclusion(UniversalRendererData data)
        {
            var ssao = data.rendererFeatures.OfType<ScreenSpaceAmbientOcclusion>().FirstOrDefault();
            if (ssao == null)
            {
                ssao = ScriptableObject.CreateInstance<ScreenSpaceAmbientOcclusion>();
                ssao.name = "ScreenSpaceAmbientOcclusion";
                AssetDatabase.AddObjectToAsset(ssao, data);
                AssetDatabase.SaveAssets();
                AssetDatabase.TryGetGUIDAndLocalFileIdentifier(ssao, out string _, out long localId);
                var so = new SerializedObject(data);
                var features = so.FindProperty("m_RendererFeatures");
                var map = so.FindProperty("m_RendererFeatureMap");
                features.arraySize++;
                features.GetArrayElementAtIndex(features.arraySize - 1).objectReferenceValue = ssao;
                map.arraySize = features.arraySize;
                map.GetArrayElementAtIndex(map.arraySize - 1).longValue = localId;
                so.ApplyModifiedPropertiesWithoutUndo();
            }
            // Mobile-friendly: half resolution, depth only, 4 samples, cheap blur, blended after opaques.
            var f = new SerializedObject(ssao);
            f.FindProperty("m_Settings.Downsample").boolValue = true;
            f.FindProperty("m_Settings.AfterOpaque").boolValue = true;
            f.FindProperty("m_Settings.Source").enumValueIndex = 0;
            f.FindProperty("m_Settings.NormalSamples").enumValueIndex = 0;
            f.FindProperty("m_Settings.Intensity").floatValue = 0.85f;
            f.FindProperty("m_Settings.DirectLightingStrength").floatValue = 0.2f;
            f.FindProperty("m_Settings.Radius").floatValue = 0.35f;
            f.FindProperty("m_Settings.Samples").enumValueIndex = 2;
            f.FindProperty("m_Settings.BlurQuality").enumValueIndex = 2;
            f.FindProperty("m_Settings.Falloff").floatValue = 80f;
            f.ApplyModifiedPropertiesWithoutUndo();
            ssao.SetActive(true);
            EditorUtility.SetDirty(ssao);
            EditorUtility.SetDirty(data);
        }

        private static void ConfigureQualityLevels(UniversalRenderPipelineAsset low, UniversalRenderPipelineAsset high)
        {
            var quality = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/QualitySettings.asset")[0]);
            var levels = quality.FindProperty("m_QualitySettings");
            if (levels.arraySize < 2) throw new InvalidOperationException("Expected two quality levels.");
            Level(levels.GetArrayElementAtIndex(0), WorldLook.LowLevel, low);
            Level(levels.GetArrayElementAtIndex(1), WorldLook.HighLevel, high);
            quality.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void Level(SerializedProperty level, string name, RenderPipelineAsset pipeline)
        {
            level.FindPropertyRelative("name").stringValue = name;
            level.FindPropertyRelative("customRenderPipeline").objectReferenceValue = pipeline;
            level.FindPropertyRelative("vSyncCount").intValue = 0;
        }

        private static VolumeProfile ConfigureProfile()
        {
            Directory.CreateDirectory(Path.GetDirectoryName(ProfilePath));
            var profile = AssetDatabase.LoadAssetAtPath<VolumeProfile>(ProfilePath);
            if (profile == null)
            {
                profile = ScriptableObject.CreateInstance<VolumeProfile>();
                AssetDatabase.CreateAsset(profile, ProfilePath);
            }
            var bloom = Component<Bloom>(profile);
            bloom.threshold.Override(0.95f); bloom.intensity.Override(0.4f); bloom.scatter.Override(0.62f);
            bloom.highQualityFiltering.Override(false); bloom.downscale.Override(BloomDownscaleMode.Quarter); bloom.maxIterations.Override(4);
            var color = Component<ColorAdjustments>(profile);
            color.postExposure.Override(0.05f); color.contrast.Override(14f); color.saturation.Override(16f);
            var balance = Component<WhiteBalance>(profile);
            balance.temperature.Override(10f); balance.tint.Override(2f);
            var vignette = Component<Vignette>(profile);
            vignette.intensity.Override(0.22f); vignette.smoothness.Override(0.45f); vignette.color.Override(new Color(0.24f, 0.13f, 0.05f));
            EditorUtility.SetDirty(profile);
            foreach (var c in profile.components) EditorUtility.SetDirty(c);
            return profile;
        }

        private static T Component<T>(VolumeProfile profile) where T : VolumeComponent
        {
            if (profile.TryGet(out T component)) { component.active = true; return component; }
            component = profile.Add<T>(true);
            component.name = typeof(T).Name;
            AssetDatabase.AddObjectToAsset(component, profile);
            return component;
        }

        private static WorldLookSettings ConfigureSettings(VolumeProfile profile)
        {
            var settings = AssetDatabase.LoadAssetAtPath<WorldLookSettings>(SettingsPath);
            if (settings == null)
            {
                settings = ScriptableObject.CreateInstance<WorldLookSettings>();
                AssetDatabase.CreateAsset(settings, SettingsPath);
            }
            settings.postProfile = profile;
            EditorUtility.SetDirty(settings);
            return settings;
        }

        private static void ConfigureScene(WorldLookSettings settings)
        {
            var scene = EditorSceneManager.OpenScene(ProjectSetup.YardPath, OpenSceneMode.Single);
            var cameraObject = GameObject.Find("MainCamera") ?? throw new InvalidOperationException("Yard_001 has no MainCamera.");
            var camera = cameraObject.GetComponent<Camera>();
            camera.orthographic = false;
            camera.fieldOfView = FieldOfView;
            camera.nearClipPlane = 0.5f;
            camera.farClipPlane = 230f;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = settings.backgroundColor;
            cameraObject.transform.rotation = Quaternion.Euler(Pitch, 0f, 0f);
            // Editor preview position: the runtime rig recomputes the distance for every aspect.
            float distance = 14.4f / Mathf.Tan(FieldOfView * 0.5f * Mathf.Deg2Rad);
            cameraObject.transform.position = new Vector3(0f, 0f, -4f) - cameraObject.transform.forward * distance;
            var data = camera.GetUniversalAdditionalCameraData();
            data.renderPostProcessing = true;
            data.renderShadows = true;
            data.antialiasing = AntialiasingMode.None;
            var sunObject = GameObject.Find("Sun");
            if (sunObject != null)
            {
                var sun = sunObject.GetComponent<Light>();
                sun.color = settings.sunColor; sun.intensity = settings.sunIntensity;
                sun.transform.rotation = Quaternion.Euler(settings.sunEuler);
                sun.shadows = LightShadows.Soft; sun.shadowStrength = settings.shadowStrength;
            }
            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = settings.ambientSky;
            RenderSettings.ambientEquatorColor = settings.ambientEquator;
            RenderSettings.ambientGroundColor = settings.ambientGround;
            RenderSettings.fog = settings.fog; RenderSettings.fogMode = FogMode.Linear; RenderSettings.fogColor = settings.fogColor;
            RenderSettings.fogStartDistance = settings.fogStart; RenderSettings.fogEndDistance = settings.fogEnd;
            EditorSceneManager.MarkSceneDirty(scene);
            if (!EditorSceneManager.SaveScene(scene)) throw new IOException("Failed to save Yard_001.");
        }
    }
}
