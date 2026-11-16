using Studio.Runtime.Camera;
using UnityEngine;

namespace Games.ScrapToSkyline.Gameplay
{
    /// <summary>Scene-local decoration only; collision and durable progression stay with the yard.</summary>
    public sealed class YardEnvironment : MonoBehaviour
    {
        [SerializeField] private Material _ground;
        private Camera _camera;

        /// <summary>Re-fits the gameplay camera to the current aspect immediately (used by portrait captures).</summary>
        private void UpdateFraming()
        {
            var rig = _camera != null ? _camera.GetComponent<FollowCameraRig>() : null;
            if (rig != null) rig.SnapToTarget();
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
            var sunObject = GameObject.Find("Sun");
            _camera = Camera.main;
            WorldLook.Apply(sunObject != null ? sunObject.GetComponent<Light>() : null, _camera);
            UpdateFraming();
        }
    }
}
