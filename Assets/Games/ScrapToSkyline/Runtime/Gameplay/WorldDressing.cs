using UnityEngine;
using UnityEngine.Rendering;

namespace Games.ScrapToSkyline.Gameplay
{
    /// <summary>
    /// Runtime visual dressing for procedurally built world pieces (grounds, walks, pads, coin piles, locked gates).
    /// Swaps only meshes and materials; colliders, transforms used by gameplay and all numbers stay untouched.
    /// </summary>
    public static class WorldDressing
    {
        private static GameObject _surroundings;

        /// <summary>Textured grass or paver surface with world-aligned UVs; <paramref name="lift"/> raises the visual top (metres).</summary>
        public static void Ground(GameObject go, bool path, float lift = 0f)
        {
            var art = WorldArt.Default;
            if (art == null || go == null || !go.TryGetComponent<MeshRenderer>(out var renderer) || !go.TryGetComponent<MeshFilter>(out var filter)) return;
            renderer.sharedMaterial = path ? art.path : art.grass;
            filter.sharedMesh = WorldCube(go.transform, path ? art.pathTile : art.grassTile, lift);
            renderer.shadowCastingMode = ShadowCastingMode.Off;
            renderer.receiveShadows = true;
        }

        /// <summary>Unit cube whose faces carry UVs in world metres / tile, so adjacent boxes line up seamlessly.</summary>
        private static Mesh WorldCube(Transform t, float tile, float lift)
        {
            var mesh = new Mesh { name = t.name + " surface" };
            var v = new Vector3[24]; var n = new Vector3[24]; var uv = new Vector2[24]; var tri = new int[36];
            Vector3[] faces = { Vector3.up, Vector3.down, Vector3.right, Vector3.left, Vector3.forward, Vector3.back };
            float liftLocal = t.lossyScale.y > 0.0001f ? lift / t.lossyScale.y : 0f;
            for (int f = 0; f < 6; f++)
            {
                Vector3 nrm = faces[f], a = new Vector3(nrm.y, nrm.z, nrm.x), b = Vector3.Cross(nrm, a);
                Vector3[] q = { -a - b, a - b, a + b, -a + b };
                for (int k = 0; k < 4; k++)
                {
                    int i = f * 4 + k;
                    var p = (nrm + q[k]) * .5f;
                    if (p.y > 0f) p.y += liftLocal;
                    v[i] = p; n[i] = nrm;
                    var w = t.TransformPoint(p);
                    uv[i] = Mathf.Abs(nrm.y) > .5f ? new Vector2(w.x, w.z) / tile : Mathf.Abs(nrm.x) > .5f ? new Vector2(w.z, w.y) / tile : new Vector2(w.x, w.y) / tile;
                }
                int o = f * 4, s = f * 6;
                // Wind so Cross(b-a, c-a) follows the face normal (Unity front face).
                bool flip = Vector3.Dot(Vector3.Cross(v[o + 2] - v[o], v[o + 1] - v[o]), nrm) < 0f;
                tri[s] = o; tri[s + 1] = flip ? o + 1 : o + 2; tri[s + 2] = flip ? o + 2 : o + 1;
                tri[s + 3] = o; tri[s + 4] = flip ? o + 2 : o + 3; tri[s + 5] = flip ? o + 3 : o + 2;
            }
            mesh.vertices = v; mesh.normals = n; mesh.uv = uv; mesh.triangles = tri;
            mesh.RecalculateBounds();
            return mesh;
        }

        /// <summary>Rounded, bevelled pad mesh in the same unit space as the cube/cylinder primitive it replaces.</summary>
        public static void Pad(GameObject go, bool round)
        {
            var art = WorldArt.Default;
            if (art == null || go == null || !go.TryGetComponent<MeshFilter>(out var filter)) return;
            var mesh = round ? art.padRound : art.padSquare;
            if (mesh != null) filter.sharedMesh = mesh;
            if (go.TryGetComponent<MeshRenderer>(out var renderer)) { renderer.shadowCastingMode = ShadowCastingMode.Off; renderer.receiveShadows = true; }
        }

        /// <summary>Turns the placeholder coin cylinder into a shiny gold coin pile.</summary>
        public static void CoinPile(GameObject coinMesh)
        {
            var art = WorldArt.Default;
            if (art == null || art.coinPile == null || coinMesh == null || !coinMesh.TryGetComponent<MeshFilter>(out var filter)) return;
            filter.sharedMesh = art.coinPile;
            if (coinMesh.TryGetComponent<MeshRenderer>(out var renderer)) { renderer.sharedMaterial = art.gold; renderer.shadowCastingMode = ShadowCastingMode.On; }
            coinMesh.transform.localPosition = Vector3.zero;
            coinMesh.transform.localScale = Vector3.one * 5f;
            WorldFx.AttachTwinkle(coinMesh.transform.parent);
        }

        /// <summary>Construction barriers and cones on the approach side of a locked gate (hidden with the barrier).</summary>
        public static void GateBarrier(Transform barrier, Vector3 localPosition)
        {
            var art = WorldArt.Default;
            if (art == null || art.gateBarrier == null || barrier == null) return;
            var go = new GameObject("Locked gate dressing", typeof(MeshFilter), typeof(MeshRenderer));
            go.transform.SetParent(barrier, false);
            go.transform.localPosition = localPosition;
            go.GetComponent<MeshFilter>().sharedMesh = art.gateBarrier;
            var renderer = go.GetComponent<MeshRenderer>(); renderer.sharedMaterial = art.atlas;
        }

        /// <summary>Background ring (trees, street, buildings, details, decals) outside the play area; built once per scene.</summary>
        public static void InstallSurroundings(UnityEngine.SceneManagement.Scene scene)
        {
            var art = WorldArt.Default;
            if (art == null || art.surroundings == null || _surroundings != null) return;
            _surroundings = Object.Instantiate(art.surroundings);
            _surroundings.name = "World surroundings";
            UnityEngine.SceneManagement.SceneManager.MoveGameObjectToScene(_surroundings, scene);
        }

        public static void InstallSurroundings() => InstallSurroundings(UnityEngine.SceneManagement.SceneManager.GetActiveScene());
    }
}
