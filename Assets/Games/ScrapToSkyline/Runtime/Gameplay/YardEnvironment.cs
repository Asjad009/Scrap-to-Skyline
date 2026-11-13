using UnityEngine;
using UnityEngine.Rendering;

namespace Games.ScrapToSkyline.Gameplay
{
    /// <summary>Scene-local decoration only; collision and durable progression stay with the yard.</summary>
    public sealed class YardEnvironment : MonoBehaviour
    {
        [SerializeField] private Material _ground;
        private Camera _camera;
        private void LateUpdate() => UpdateFraming();
        private void UpdateFraming()
        {
            if (_camera != null) _camera.orthographicSize = Mathf.Max(10.5f, 6.5f / _camera.aspect);
        }
        public static void Install()
        {
            if (Object.FindAnyObjectByType<YardEnvironment>() != null) return;
            var prefab = Resources.Load<GameObject>("YardEnvironment");
            if (prefab != null) Object.Instantiate(prefab).name = "Bright playable yard";
        }
        private void Awake()
        {
            var ground = GameObject.Find("GreyboxYardGround");
            if (ground != null) ground.GetComponent<Renderer>().sharedMaterial = _ground;
            foreach (string name in new[] { "North", "South", "East", "West", "WoodSupply", "MetalSupply" })
            {
                var obj = GameObject.Find(name);
                if (obj != null && obj.TryGetComponent<Renderer>(out var renderer)) renderer.enabled = false;
            }
            var sun = GameObject.Find("Sun").GetComponent<Light>();
            sun.intensity = 1.15f;
            sun.color = new Color(1f, 0.97f, 0.88f);
            sun.shadows = LightShadows.None;
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.55f, 0.59f, 0.64f);
            var camera = Camera.main;
            _camera = camera;
            camera.backgroundColor = new Color(0.55f, 0.84f, 0.92f);
            UpdateFraming();
        }
    }
}
