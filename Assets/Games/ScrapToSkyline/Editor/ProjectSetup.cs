using System;
using System.IO;
using Games.ScrapToSkyline.Composition;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Profile;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

namespace Games.ScrapToSkyline.Editor
{
    /// <summary>Reproducible M1a setup and local APK builds. Never replaces existing scenes.</summary>
    public static class ProjectSetup
    {
        public const string BootstrapPath = "Assets/Games/ScrapToSkyline/Content/Scenes/Bootstrap.unity";
        public const string YardPath = "Assets/Games/ScrapToSkyline/Content/Scenes/Yard_001.unity";
        private const string PipelinePath = "Assets/Settings/RP_Mobile.asset";

        public static void Configure()
        {
            EditorSettings.serializationMode = SerializationMode.ForceText;
            EditorSettings.enterPlayModeOptionsEnabled = false;
            PlayerSettings.companyName = "Asjad"; // Owner namespace for local development; no studio brand is asserted.
            PlayerSettings.productName = "Scrap to Skyline";
            PlayerSettings.bundleVersion = "0.0.1";
            PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android, "com.asjad.scraptoskyline.dev");
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.Portrait;
            PlayerSettings.runInBackground = false;
            PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
            PlayerSettings.SetManagedStrippingLevel(NamedBuildTarget.Android, ManagedStrippingLevel.Minimal);
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
            PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel26;
            PlayerSettings.Android.targetSdkVersion = AndroidSdkVersions.AndroidApiLevel36;
            PlayerSettings.Android.bundleVersionCode = 1;
            PlayerSettings.Android.useCustomKeystore = false;
            PlayerSettings.Android.forceInternetPermission = false;
            PlayerSettings.Android.forceSDCardPermission = false;
            PlayerSettings.Android.optimizedFramePacing = true;
            PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.Android, false);
            PlayerSettings.SetGraphicsAPIs(BuildTarget.Android, new[] { GraphicsDeviceType.OpenGLES3 });
            EditorUserBuildSettings.androidBuildSubtarget = MobileTextureSubtarget.ETC2;
            EditorUserBuildSettings.buildAppBundle = false;

            ConfigureLayers();
            ConfigureRendering();
            Directory.CreateDirectory(Path.GetDirectoryName(BootstrapPath));
            CreateBootstrapIfMissing();
            CreateYardIfMissing();
            M2aSetup.Configure();
            EditorBuildSettings.scenes = new[]
            {
                new EditorBuildSettingsScene(BootstrapPath, true),
                new EditorBuildSettingsScene(YardPath, true)
            };
            EditorBuildSettings.RemoveConfigObject("com.unity.input.settings.actions");
            EditorSceneManager.playModeStartScene = AssetDatabase.LoadAssetAtPath<SceneAsset>(BootstrapPath);
            AssetDatabase.SaveAssets();
            Debug.Log("STS_SETUP_COMPLETE: portrait ARM64/IL2CPP, mobile URP and two smoke scenes configured.");
        }

        private static void ConfigureLayers()
        {
            var settings = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);
            SerializedProperty layers = settings.FindProperty("layers");
            string[] names = { "Player", "WorldObstacle", "PickupQuery", "InteractionQuery", "Decoration" };
            for (int i = 0; i < names.Length; i++)
            {
                SerializedProperty layer = layers.GetArrayElementAtIndex(8 + i);
                if (!string.IsNullOrEmpty(layer.stringValue) && layer.stringValue != names[i])
                    throw new InvalidOperationException($"Layer {8 + i} is already '{layer.stringValue}'; refusing to overwrite it.");
                layer.stringValue = names[i];
            }
            settings.ApplyModifiedPropertiesWithoutUndo();
            // Only WorldObstacle can physically push/block the controlled footprint.
            for (int other = 0; other < 32; other++)
                Physics.IgnoreLayerCollision(8, other, other != 9);
        }

        private static void ConfigureRendering()
        {
            MoveIfPresent("Assets/Settings/Mobile_RPAsset.asset", PipelinePath);
            MoveIfPresent("Assets/Settings/Mobile_Renderer.asset", "Assets/Settings/RD_Mobile.asset");
            var pipeline = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(PipelinePath);
            if (pipeline == null)
                throw new InvalidOperationException("Installed template's mobile URP asset is missing.");
            pipeline.supportsHDR = false;
            pipeline.renderScale = 1f;
            pipeline.msaaSampleCount = 1;
            var serializedPipeline = new SerializedObject(pipeline);
            serializedPipeline.FindProperty("m_MainLightShadowsSupported").boolValue = false;
            serializedPipeline.FindProperty("m_AdditionalLightShadowsSupported").boolValue = false;
            serializedPipeline.ApplyModifiedPropertiesWithoutUndo();
            GraphicsSettings.defaultRenderPipeline = pipeline;
            for (int level = 0; level < QualitySettings.names.Length; level++)
            {
                QualitySettings.SetQualityLevel(level, false);
                QualitySettings.renderPipeline = pipeline;
                QualitySettings.vSyncCount = 0;
                QualitySettings.shadows = UnityEngine.ShadowQuality.Disable;
            }
            QualitySettings.SetQualityLevel(0, false);
            EditorUtility.SetDirty(pipeline);
        }

        private static void MoveIfPresent(string source, string destination)
        {
            if (AssetDatabase.LoadMainAssetAtPath(destination) != null)
                return;
            if (AssetDatabase.LoadMainAssetAtPath(source) == null)
                throw new InvalidOperationException($"Required template asset missing: {source}");
            string error = AssetDatabase.MoveAsset(source, destination);
            if (!string.IsNullOrEmpty(error))
                throw new InvalidOperationException(error);
        }

        private static void CreateBootstrapIfMissing()
        {
            if (File.Exists(BootstrapPath))
                return;
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            new GameObject("ApplicationRoot").AddComponent<GameBootstrap>();
            if (!EditorSceneManager.SaveScene(scene, BootstrapPath))
                throw new IOException("Failed to save Bootstrap scene.");
        }

        private static void CreateYardIfMissing()
        {
            if (File.Exists(YardPath))
                return;
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var cameraObject = new GameObject("MainCamera", typeof(Camera), typeof(AudioListener));
            cameraObject.tag = "MainCamera";
            cameraObject.transform.SetPositionAndRotation(new Vector3(0f, 19f, -14f), Quaternion.Euler(55f, 0f, 0f));
            Camera camera = cameraObject.GetComponent<Camera>();
            camera.orthographic = true;
            camera.orthographicSize = 17f;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(0.25f, 0.30f, 0.32f);
            camera.nearClipPlane = 0.1f;
            camera.farClipPlane = 80f;
            cameraObject.AddComponent<UniversalAdditionalCameraData>().renderPostProcessing = false;

            var lightObject = new GameObject("Sun", typeof(Light));
            lightObject.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
            Light sun = lightObject.GetComponent<Light>();
            sun.type = LightType.Directional;
            sun.intensity = 1f;
            sun.shadows = LightShadows.None;
            RenderSettings.ambientLight = new Color(0.65f, 0.65f, 0.65f);

            const string materialPath = "Assets/Games/ScrapToSkyline/Content/Art/Materials/MAT_GreyboxGround.mat";
            Directory.CreateDirectory(Path.GetDirectoryName(materialPath));
            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null)
                throw new InvalidOperationException("URP Lit shader unavailable.");
            Material material = AssetDatabase.LoadAssetAtPath<Material>(materialPath);
            if (material == null)
            {
                material = new Material(shader) { color = new Color(0.65f, 0.59f, 0.47f) };
                AssetDatabase.CreateAsset(material, materialPath);
            }
            GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Cube);
            ground.name = "GreyboxYardGround";
            ground.layer = LayerMask.NameToLayer("WorldObstacle");
            ground.transform.position = new Vector3(0f, -0.25f, 0f);
            ground.transform.localScale = new Vector3(18f, 0.5f, 22f);
            ground.GetComponent<Renderer>().sharedMaterial = material;
            if (!EditorSceneManager.SaveScene(scene, YardPath))
                throw new IOException("Failed to save Yard_001 scene.");
        }

        public static void BuildDevelopment()
        {
            BuildAndroid(true);
        }

        public static void BuildMobileDevelopment()
        {
            if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.Android)
                throw new InvalidOperationException("Launch Unity with -buildTarget Android before invoking an Android build.");
            if (!BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.Android, BuildTarget.Android))
                throw new InvalidOperationException("Android Build Support is not installed for this editor.");

            var profile = BuildProfile.GetBuildProfileAtPath("Assets/Settings/Build Profiles/Android_Development.asset");
            if (profile == null)
                throw new InvalidOperationException("Create the Android build profiles before building an APK.");

            BuildProfile.SetActiveBuildProfile(profile);
            EditorUserBuildSettings.androidBuildSubtarget = MobileTextureSubtarget.ETC2;
            // Every build lands in a new dated folder; older builds are kept.
            string folder = "Builds/Polish_" + DateTime.Now.ToString("yyyyMMdd_HHmm");
            Directory.CreateDirectory(folder);
            BuildOptions options = BuildOptions.CompressWithLz4 | BuildOptions.Development | BuildOptions.ConnectWithProfiler;
            string outputPath = $"{folder}/ScrapToSkyline.apk";

            var report = BuildPipeline.BuildPlayer(new BuildPlayerWithProfileOptions
            {
                buildProfile = profile,
                locationPathName = outputPath,
                options = options
            });
            if (report.summary.result != BuildResult.Succeeded)
                throw new InvalidOperationException($"Mobile development build failed with {report.summary.totalErrors} errors.");
            Debug.Log($"STS_MOBILE_BUILD_SUCCESS: {outputPath} ({new FileInfo(outputPath).Length} bytes)");
        }

        public static void BuildReleaseLike()
        {
            BuildAndroid(false);
        }

        public static void CreateAndroidBuildProfiles()
        {
            if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.Android)
                throw new InvalidOperationException("Launch with -buildTarget Android before creating Android profiles.");
            foreach (var platform in BuildProfile.GetInstalledPlatformModules())
            {
                Debug.Log($"STS_INSTALLED_PLATFORM: {platform.displayName} ({platform.platformGuid})");
                // The verified Android platform is displayed as "Android™" in this Editor.
                // Match its stable platform GUID rather than a localized marketing name.
                if (!platform.platformGuid.Equals(new GUID("b9b35072a6f44c2e863f17467ea3dc13")))
                    continue;
                CreateProfile(platform.platformGuid, true);
                CreateProfile(platform.platformGuid, false);
                BuildProfile.SetActiveBuildProfile(BuildProfile.GetBuildProfileAtPath("Assets/Settings/Build Profiles/Android_Development.asset"));
                AssetDatabase.SaveAssets();
                Debug.Log("STS_ANDROID_PROFILES_READY: Android_Development and Android_ReleaseLike.");
                return;
            }
            throw new InvalidOperationException("The installed Editor has no Android platform module.");
        }

        private static void CreateProfile(GUID platformId, bool development)
        {
            string name = development ? "Android_Development" : "Android_ReleaseLike";
            string path = $"Assets/Settings/Build Profiles/{name}.asset";
            BuildProfile profile = BuildProfile.GetBuildProfileAtPath(path);
            if (profile == null)
                profile = BuildProfile.CreateBuildProfile(platformId, name);
            BuildProfile.SetActiveBuildProfile(profile);
            EditorUserBuildSettings.development = development;
            EditorUserBuildSettings.connectProfiler = development;
            EditorUserBuildSettings.allowDebugging = false;
            EditorUserBuildSettings.androidBuildSubtarget = MobileTextureSubtarget.ETC2;
            EditorUserBuildSettings.buildAppBundle = false;
            EditorUtility.SetDirty(profile);
            AssetDatabase.SaveAssets();
        }

        private static void BuildAndroid(bool development)
        {
            if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.Android)
                throw new InvalidOperationException("Launch Unity with -buildTarget Android before invoking an Android build.");
            if (!BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.Android, BuildTarget.Android))
                throw new InvalidOperationException("Android Build Support is not installed for this editor.");
            string configuration = development ? "Android_Development" : "Android_ReleaseLike";
            var profile = BuildProfile.GetBuildProfileAtPath($"Assets/Settings/Build Profiles/{configuration}.asset");
            if (profile == null)
                throw new InvalidOperationException("Create the Android build profiles before building an APK.");
            BuildProfile.SetActiveBuildProfile(profile);
            EditorUserBuildSettings.androidBuildSubtarget = MobileTextureSubtarget.ETC2;
            Directory.CreateDirectory("Builds/" + configuration);
            BuildOptions options = BuildOptions.CompressWithLz4;
            if (development)
                options |= BuildOptions.Development | BuildOptions.ConnectWithProfiler;
            string outputPath = $"Builds/{configuration}/ScrapToSkyline.apk";
            // The profile overload preserves its texture subtarget. Passing an explicit
            // BuildPlayerOptions.target without a subtarget resets the profile to Generic.
            var report = BuildPipeline.BuildPlayer(new BuildPlayerWithProfileOptions
            {
                buildProfile = profile,
                locationPathName = outputPath,
                options = options
            });
            if (report.summary.result != BuildResult.Succeeded)
                throw new InvalidOperationException($"{configuration} failed with {report.summary.totalErrors} errors.");
            Debug.Log($"STS_BUILD_RESULT: {configuration}: {report.summary.result}; APK {new FileInfo(outputPath).Length} bytes; Unity report total {report.summary.totalSize} bytes.");
        }
    }
}
