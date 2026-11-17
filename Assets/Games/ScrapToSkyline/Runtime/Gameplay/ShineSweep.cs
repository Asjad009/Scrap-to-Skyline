using UnityEngine;

namespace Games.ScrapToSkyline.Gameplay
{
    /// <summary>Camera-facing additive light bar that sweeps once across a restored structure.</summary>
    public sealed class ShineSweep : MonoBehaviour
    {
        private const float Duration = .55f;
        private Bounds _bounds;
        private Transform _camera;
        private Material _material;
        private float _t;
        private MaterialPropertyBlock _block;

        public void Init(Bounds bounds, Transform camera, Material material)
        {
            _bounds = bounds; _camera = camera; _material = material; _block = new MaterialPropertyBlock();
            var mesh = new Mesh { name = "Shine quad" };
            mesh.vertices = new[] { new Vector3(-.5f, -.5f, 0), new Vector3(.5f, -.5f, 0), new Vector3(.5f, .5f, 0), new Vector3(-.5f, .5f, 0) };
            mesh.uv = new[] { new Vector2(0, 0), new Vector2(1, 0), new Vector2(1, 1), new Vector2(0, 1) };
            mesh.triangles = new[] { 0, 2, 1, 0, 3, 2 };
            GetComponent<MeshFilter>().sharedMesh = mesh;
            var renderer = GetComponent<MeshRenderer>();
            renderer.sharedMaterial = material; renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; renderer.receiveShadows = false;
            Step(0f);
        }

        private void Update()
        {
            _t += Time.deltaTime / Duration;
            if (_t >= 1f || _camera == null) { Destroy(GetComponent<MeshFilter>().sharedMesh); Destroy(gameObject); return; }
            Step(_t);
        }

        private void Step(float t)
        {
            Vector3 right = _camera.right, toCamera = -_camera.forward;
            float half = Vector3.Scale(_bounds.extents, new Vector3(Mathf.Abs(right.x), Mathf.Abs(right.y), Mathf.Abs(right.z))).magnitude + .3f;
            float height = _bounds.size.y + .6f;
            transform.position = _bounds.center + right * Mathf.Lerp(-half, half, t) + toCamera * (_bounds.extents.magnitude * .6f);
            transform.rotation = Quaternion.LookRotation(-toCamera, _camera.up) * Quaternion.Euler(0f, 0f, -18f);
            transform.localScale = new Vector3(height * .5f, height * 1.25f, 1f);
            float alpha = Mathf.Sin(t * Mathf.PI) * .85f;
            _block.SetColor("_BaseColor", new Color(1f, .96f, .82f, alpha));
            GetComponent<MeshRenderer>().SetPropertyBlock(_block);
        }
    }
}
