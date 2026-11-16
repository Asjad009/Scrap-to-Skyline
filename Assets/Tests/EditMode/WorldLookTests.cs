using System.Linq;
using Games.ScrapToSkyline.Gameplay;
using NUnit.Framework;
using Studio.Runtime.Camera;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Games.ScrapToSkyline.EditorTests
{
    public sealed class WorldLookTests
    {
        private const string Yard = "Assets/Games/ScrapToSkyline/Content/Scenes/Yard_001.unity";

        [Test]
        public void GameplayCameraIsNarrowPerspectiveWithFiftyDegreePitch()
        {
            EditorSceneManager.OpenScene(Yard, OpenSceneMode.Single);
            var camera = GameObject.Find("MainCamera").GetComponent<Camera>();
            Assert.That(camera.orthographic, Is.False);
            Assert.That(camera.fieldOfView, Is.InRange(30f, 40f));
            Assert.That(camera.transform.eulerAngles.x, Is.InRange(45f, 55f));
            Assert.That(camera.transform.eulerAngles.y, Is.EqualTo(0f).Within(0.01f));
            Assert.That(camera.farClipPlane, Is.GreaterThan(150f), "Background skyline must stay inside the far plane.");
            var rig = camera.GetComponent<FollowCameraRig>();
            camera.aspect = 1080f / 2400f;
            // Same portrait framing contract as the old orthographic size: 6.5 m half-width on the focus plane.
            float halfWidth = rig.FramingDistance * Mathf.Tan(camera.fieldOfView * .5f * Mathf.Deg2Rad) * camera.aspect;
            Assert.That(halfWidth, Is.EqualTo(6.5f).Within(0.01f));
            camera.ResetAspect();
        }

        [Test]
        public void HighTierHasSoftShadowsAndAmbientOcclusionLowTierDoesNot()
        {
            var names = QualitySettings.names;
            int low = System.Array.IndexOf(names, WorldLook.LowLevel), high = System.Array.IndexOf(names, WorldLook.HighLevel);
            Assert.That(low, Is.GreaterThanOrEqualTo(0)); Assert.That(high, Is.GreaterThanOrEqualTo(0));
            var lowAsset = (UniversalRenderPipelineAsset)QualitySettings.GetRenderPipelineAssetAt(low);
            var highAsset = (UniversalRenderPipelineAsset)QualitySettings.GetRenderPipelineAssetAt(high);
            Assert.That(lowAsset, Is.Not.SameAs(highAsset));
            Assert.That(highAsset.supportsMainLightShadows, Is.True);
            Assert.That(highAsset.supportsSoftShadows, Is.True);
            Assert.That(highAsset.shadowCascadeCount, Is.EqualTo(2));
            Assert.That(lowAsset.supportsSoftShadows, Is.False);
            Assert.That(lowAsset.shadowCascadeCount, Is.EqualTo(1));
            Assert.That(lowAsset.mainLightShadowmapResolution, Is.LessThan(highAsset.mainLightShadowmapResolution));
            Assert.That(Features(highAsset).OfType<ScreenSpaceAmbientOcclusion>().Any(), Is.True);
            Assert.That(Features(lowAsset).OfType<ScreenSpaceAmbientOcclusion>().Any(), Is.False);
        }

        [Test]
        public void WarmPostProfileHasSubtleBloomGradeAndVignette()
        {
            var settings = Resources.Load<WorldLookSettings>("WorldLookSettings");
            Assert.That(settings, Is.Not.Null);
            var profile = settings.postProfile;
            Assert.That(profile, Is.Not.Null);
            Assert.That(profile.TryGet(out Bloom bloom) && bloom.intensity.value is > 0f and < 1.5f, Is.True);
            Assert.That(profile.TryGet(out ColorAdjustments color) && color.saturation.value > 0f, Is.True);
            Assert.That(profile.TryGet(out WhiteBalance balance) && balance.temperature.value > 0f, Is.True, "Grade is warm.");
            Assert.That(profile.TryGet(out Vignette vignette) && vignette.intensity.value is > 0f and < 0.4f, Is.True);
        }

        private static ScriptableRendererFeature[] Features(UniversalRenderPipelineAsset asset)
        {
            var data = new SerializedObject(asset).FindProperty("m_RendererDataList").GetArrayElementAtIndex(0).objectReferenceValue as ScriptableRendererData;
            return data.rendererFeatures.ToArray();
        }
    }
}
