using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Games.ScrapToSkyline.Gameplay
{
    /// <summary>
    /// Applies the warm stylised look (sun, soft shadows, ambient gradient, fog, post volume) and the
    /// High/Low quality tiers. Purely visual: never touches colliders, progression or saves.
    /// </summary>
    public static class WorldLook
    {
        public const string LowLevel = "Low", HighLevel = "High";
        private static Volume _volume;
        private static bool _high = true;

        public static bool IsHigh => _high;

        public static void Apply(Light sun, Camera camera)
        {
            var s = WorldLookSettings.Default;
            if (sun != null)
            {
                sun.type = LightType.Directional;
                sun.color = s.sunColor;
                sun.intensity = s.sunIntensity;
                sun.transform.rotation = Quaternion.Euler(s.sunEuler);
                sun.shadowStrength = s.shadowStrength;
                sun.shadows = _high ? LightShadows.Soft : LightShadows.Hard;
                RenderSettings.sun = sun;
            }
            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = s.ambientSky;
            RenderSettings.ambientEquatorColor = s.ambientEquator;
            RenderSettings.ambientGroundColor = s.ambientGround;
            RenderSettings.fog = s.fog;
            RenderSettings.fogMode = FogMode.Linear;
            RenderSettings.fogColor = s.fogColor;
            RenderSettings.fogStartDistance = s.fogStart;
            RenderSettings.fogEndDistance = s.fogEnd;
            if (camera != null)
            {
                camera.clearFlags = CameraClearFlags.SolidColor;
                camera.backgroundColor = s.backgroundColor;
            }
            EnsureVolume(s);
            ApplyCamera(camera);
        }

        /// <summary>High: soft shadows, SSAO renderer, post-processing. Low: hard short shadows, no post.</summary>
        public static void ApplyQuality(bool high)
        {
            _high = high;
            int level = FindLevel(high ? HighLevel : LowLevel);
            if (level >= 0 && QualitySettings.GetQualityLevel() != level) QualitySettings.SetQualityLevel(level, true);
            var sun = RenderSettings.sun;
            if (sun != null) sun.shadows = high ? LightShadows.Soft : LightShadows.Hard;
            if (_volume != null) _volume.enabled = high;
            ApplyCamera(Camera.main);
        }

        private static void ApplyCamera(Camera camera)
        {
            if (camera == null) return;
            var data = camera.GetUniversalAdditionalCameraData();
            if (data == null) return;
            data.renderPostProcessing = _high;
            data.renderShadows = true;
            data.antialiasing = AntialiasingMode.None;
        }

        private static void EnsureVolume(WorldLookSettings s)
        {
            if (s.postProfile == null) return;
            if (_volume == null)
            {
                var go = new GameObject("World look volume");
                _volume = go.AddComponent<Volume>();
                _volume.isGlobal = true;
                _volume.priority = 10f;
            }
            _volume.sharedProfile = s.postProfile;
            _volume.enabled = _high;
        }

        private static int FindLevel(string name)
        {
            var names = QualitySettings.names;
            for (int i = 0; i < names.Length; i++) if (names[i] == name) return i;
            return -1;
        }
    }
}
