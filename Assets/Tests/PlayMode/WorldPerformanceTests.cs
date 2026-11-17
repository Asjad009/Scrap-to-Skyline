using System;
using System.Collections;
using System.IO;
using System.Linq;
using Games.ScrapToSkyline.Composition;
using Games.ScrapToSkyline.Gameplay;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using Object = UnityEngine.Object;

namespace Games.ScrapToSkyline.Tests
{
    public sealed class WorldPerformanceTests
    {
        private string _directory;
        [SetUp] public void SetUp() { _directory = Path.Combine(Path.GetTempPath(), "STSPerf-" + Guid.NewGuid().ToString("N")); SceneManager.sceneLoaded += Isolate; }
        private void Isolate(Scene scene, LoadSceneMode mode) { var o = Object.FindAnyObjectByType<BenchObjective>(); if (o != null) o.SaveDirectory = _directory; }
        [UnityTearDown] public IEnumerator TearDown()
        {
            SceneManager.sceneLoaded -= Isolate; WorldLook.ApplyQuality(true);
            var o = Object.FindAnyObjectByType<BenchObjective>(); if (o != null) Object.DestroyImmediate(o); yield return null;
            if (Directory.Exists(_directory)) Directory.Delete(_directory, true);
        }

        [UnityTest]
        public IEnumerator StaticArtIsBatchedSiteArtStaysAnimatableAndLowTierIsLighter()
        {
            yield return SceneManager.LoadSceneAsync("Yard_001");
            yield return null;
            Object.FindAnyObjectByType<YardControls>().SetPaused(false);
            yield return null;
            var yard = Object.FindAnyObjectByType<YardEnvironment>();
            Assert.That(yard.GetComponentsInChildren<MeshRenderer>().Where(r => r.enabled).All(r => r.isPartOfStaticBatch), Is.True, "Yard decoration is static-batched.");
            var zones = Object.FindAnyObjectByType<ZoneExpansion>();
            var renderers = zones.GetComponentsInChildren<MeshRenderer>(true);
            Assert.That(renderers.Where(r => r.name.StartsWith("Fence_Straight")).All(r => r.isPartOfStaticBatch), Is.True, "District fences are static-batched.");
            Assert.That(renderers.Where(r => r.name.Contains(" ground") || r.name.Contains(" walk")).All(r => r.isPartOfStaticBatch), Is.True);
            Assert.That(renderers.Where(r => r.name.Contains("_Part_") || r.name.EndsWith(" restored") || r.name.EndsWith(" broken")).Any(r => r.isPartOfStaticBatch), Is.False,
                "Restoration art animates (drop-in, bounce) and must stay dynamic.");

            WorldLook.ApplyQuality(false);
            yield return null;
            var data = UnityEngine.Rendering.Universal.CameraExtensions.GetUniversalAdditionalCameraData(Camera.main);
            Assert.That(data.renderPostProcessing, Is.False, "Low tier disables post-processing.");
            Assert.That(QualitySettings.names[QualitySettings.GetQualityLevel()], Is.EqualTo(WorldLook.LowLevel));
            var low = (UnityEngine.Rendering.Universal.UniversalRenderPipelineAsset)QualitySettings.renderPipeline;
            Assert.That(low.supportsSoftShadows, Is.False); Assert.That(low.shadowCascadeCount, Is.EqualTo(1));
            WorldLook.ApplyQuality(true);
            yield return null;
            Assert.That(data.renderPostProcessing, Is.True);
        }
    }
}
