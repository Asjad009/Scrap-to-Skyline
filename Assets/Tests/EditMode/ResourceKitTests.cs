using System.IO;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Games.ScrapToSkyline.EditorTests
{
    [TestFixture]
    public class ResourceKitTests
    {
        private const string RootDir = "Assets/Games/ScrapToSkyline/Content/Art/ResourceKit";
        private const string PalettePath = "Assets/Games/ScrapToSkyline/Content/Art/WorldKit/Textures/T_World_Atlas.png"; // shared world atlas (WorldKitBuilder)
        private const string SharedMaterialPath = RootDir + "/Materials/MAT_ResourceKit_Shared.mat";
        private const string WoodMeshPath = RootDir + "/Meshes/Mesh_WoodResource.asset";
        private const string MetalMeshPath = RootDir + "/Meshes/Mesh_MetalResource.asset";
        private const string WoodPrefabPath = RootDir + "/Prefabs/WoodResource.prefab";
        private const string MetalPrefabPath = RootDir + "/Prefabs/MetalResource.prefab";
        private const string ScenePath = RootDir + "/ResourceKitPreview.unity";

        [Test]
        public void ResourceKit_PaletteTexture_ExistsAndConfigured()
        {
            Assert.IsTrue(File.Exists(PalettePath), $"Palette texture missing at {PalettePath}");
            var tex = AssetDatabase.LoadAssetAtPath<Texture2D>(PalettePath);
            Assert.IsNotNull(tex, "Failed to load palette texture as Texture2D.");
            Assert.GreaterOrEqual(tex.width, 16, "Texture width should be at least 16.");
            Assert.GreaterOrEqual(tex.height, 16, "Texture height should be at least 16.");
            Assert.That(tex.mipmapCount, Is.EqualTo(1), "Atlas has no mipmaps so pack colormaps never bleed into each other.");
            Assert.AreEqual(TextureWrapMode.Clamp, tex.wrapMode, "Palette must use Clamp wrap mode.");
        }

        [Test]
        public void ResourceKit_SharedMaterial_ExistsAndUsesPalette()
        {
            Assert.IsTrue(File.Exists(SharedMaterialPath), $"Shared material missing at {SharedMaterialPath}");
            var mat = AssetDatabase.LoadAssetAtPath<Material>(SharedMaterialPath);
            Assert.IsNotNull(mat, "Failed to load shared material.");

            var tex = AssetDatabase.LoadAssetAtPath<Texture2D>(PalettePath);
            Texture assignedTex = mat.GetTexture("_BaseMap");
            if (assignedTex == null)
                assignedTex = mat.mainTexture;

            Assert.IsNotNull(assignedTex, "Shared material must have palette texture assigned.");
            Assert.AreEqual(tex, assignedTex, "Shared material texture must match T_ResourceKit_Palette.");
        }

        [Test]
        public void ResourceKit_Prefabs_ExistAndLoad()
        {
            Assert.IsTrue(File.Exists(WoodPrefabPath), $"Wood prefab missing at {WoodPrefabPath}");
            var woodPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(WoodPrefabPath);
            Assert.IsNotNull(woodPrefab, $"Failed to load WoodResource prefab at {WoodPrefabPath}");

            Assert.IsTrue(File.Exists(MetalPrefabPath), $"Metal prefab missing at {MetalPrefabPath}");
            var metalPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(MetalPrefabPath);
            Assert.IsNotNull(metalPrefab, $"Failed to load MetalResource prefab at {MetalPrefabPath}");
        }

        [Test]
        public void ResourceKit_ZeroCollidersOrRigidbodiesOrMonoBehaviours()
        {
            string[] prefabPaths = new[] { WoodPrefabPath, MetalPrefabPath };
            foreach (string path in prefabPaths)
            {
                var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
                Assert.IsNotNull(prefab, $"Prefab not found at {path}");

                var colliders = prefab.GetComponentsInChildren<Collider>(true);
                Assert.AreEqual(0, colliders.Length, $"{prefab.name} must have 0 Colliders (Codex owns collision hulls). Found: {colliders.Length}");

                var rigidbodies = prefab.GetComponentsInChildren<Rigidbody>(true);
                Assert.AreEqual(0, rigidbodies.Length, $"{prefab.name} must have 0 Rigidbodies. Found: {rigidbodies.Length}");

                var animators = prefab.GetComponentsInChildren<Animator>(true);
                Assert.AreEqual(0, animators.Length, $"{prefab.name} must have 0 Animators. Found: {animators.Length}");

                var monoBehaviours = prefab.GetComponentsInChildren<MonoBehaviour>(true);
                Assert.AreEqual(0, monoBehaviours.Length, $"{prefab.name} must have 0 MonoBehaviours (Visual only). Found: {monoBehaviours.Length}");
            }
        }

        [Test]
        public void ResourceKit_SingleRendererWithSharedMaterial()
        {
            var sharedMat = AssetDatabase.LoadAssetAtPath<Material>(SharedMaterialPath);
            Assert.IsNotNull(sharedMat, "Shared material not found.");

            string[] prefabPaths = new[] { WoodPrefabPath, MetalPrefabPath };
            foreach (string path in prefabPaths)
            {
                var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
                Assert.IsNotNull(prefab, $"Prefab not found at {path}");

                var renderers = prefab.GetComponentsInChildren<MeshRenderer>(true);
                Assert.AreEqual(1, renderers.Length, $"{prefab.name} must have exactly 1 MeshRenderer. Found: {renderers.Length}");

                var filters = prefab.GetComponentsInChildren<MeshFilter>(true);
                Assert.AreEqual(1, filters.Length, $"{prefab.name} must have exactly 1 MeshFilter. Found: {filters.Length}");
                Assert.IsNotNull(filters[0].sharedMesh, $"{prefab.name} must have a valid sharedMesh assigned.");

                Assert.AreEqual(sharedMat, renderers[0].sharedMaterial, $"{prefab.name} must use MAT_ResourceKit_Shared.");
                Assert.AreEqual(1, renderers[0].sharedMaterials.Length, $"{prefab.name} must use exactly 1 material (1 submesh).");
            }
        }

        [Test]
        public void ResourceKit_MeshTriangles_WithinBudget()
        {
            var woodMesh = AssetDatabase.LoadAssetAtPath<Mesh>(WoodMeshPath);
            Assert.IsNotNull(woodMesh, "Wood mesh asset missing.");
            var metalMesh = AssetDatabase.LoadAssetAtPath<Mesh>(MetalMeshPath);
            Assert.IsNotNull(metalMesh, "Metal mesh asset missing.");

            int woodTris = woodMesh.triangles.Length / 3;
            int metalTris = metalMesh.triangles.Length / 3;

            Debug.Log($"[ResourceKitTests] Triangle counts - Wood: {woodTris} tris, Metal: {metalTris} tris. (Budget: <= 200 tris each)");

            Assert.Greater(woodTris, 20, "Wood mesh triangle count should be > 20.");
            Assert.LessOrEqual(woodTris, 200, $"Wood mesh triangle count {woodTris} exceeds <= 200 ceiling.");

            Assert.Greater(metalTris, 20, "Metal mesh triangle count should be > 20.");
            Assert.LessOrEqual(metalTris, 200, $"Metal mesh triangle count {metalTris} exceeds <= 200 ceiling.");
        }

        [Test]
        public void ResourceKit_PivotsAndBounds_ConformToContract()
        {
            string[] meshPaths = new[] { WoodMeshPath, MetalMeshPath };
            foreach (string mPath in meshPaths)
            {
                var mesh = AssetDatabase.LoadAssetAtPath<Mesh>(mPath);
                Assert.IsNotNull(mesh, $"Mesh missing at {mPath}");

                Bounds b = mesh.bounds;

                // Centered pivot contract: center is within 0.02m of (0, 0, 0)
                Assert.AreEqual(0.00f, b.center.x, 0.02f, $"{mesh.name} pivot X must be centered at 0.");
                Assert.AreEqual(0.00f, b.center.y, 0.02f, $"{mesh.name} pivot Y must be centered at 0.");
                Assert.AreEqual(0.00f, b.center.z, 0.02f, $"{mesh.name} pivot Z must be centered at 0.");

                // Fit within SupplyZone envelope: 0.45m x 0.25m x 0.70m
                Assert.LessOrEqual(b.size.x, 0.455f, $"{mesh.name} width {b.size.x:F3}m exceeds supply slot width 0.45m.");
                Assert.LessOrEqual(b.size.y, 0.255f, $"{mesh.name} height {b.size.y:F3}m exceeds supply slot height 0.25m.");
                Assert.LessOrEqual(b.size.z, 0.705f, $"{mesh.name} length {b.size.z:F3}m exceeds supply slot length 0.70m.");

                // Bottom offset: lowest point touches ~ -0.12m
                float bottomY = b.min.y;
                Assert.AreEqual(-0.12f, bottomY, 0.03f, $"{mesh.name} bottom offset {bottomY:F3}m should be near -0.12m.");
            }
        }

        [Test]
        public void ResourceKit_CargoScalingContract_FitsBedEnvelope()
        {
            // Cargo bed spacing: columns 0.27m, rows 0.33m, layers 0.12m
            Vector3 cargoScale = new Vector3(0.50f, 0.50f, 0.45f);

            var woodMesh = AssetDatabase.LoadAssetAtPath<Mesh>(WoodMeshPath);
            Bounds woodBounds = woodMesh.bounds;
            Vector3 scaledWood = Vector3.Scale(woodBounds.size, cargoScale);

            Assert.Less(scaledWood.x, 0.27f, $"Scaled wood width {scaledWood.x:F3}m exceeds column spacing 0.27m.");
            Assert.Less(scaledWood.z, 0.33f, $"Scaled wood length {scaledWood.z:F3}m exceeds row spacing 0.33m.");
            Assert.LessOrEqual(scaledWood.y, 0.13f, $"Scaled wood height {scaledWood.y:F3}m exceeds layer spacing 0.12m.");

            var metalMesh = AssetDatabase.LoadAssetAtPath<Mesh>(MetalMeshPath);
            Bounds metalBounds = metalMesh.bounds;
            Vector3 scaledMetal = Vector3.Scale(metalBounds.size, cargoScale);

            Assert.Less(scaledMetal.x, 0.27f, $"Scaled metal width {scaledMetal.x:F3}m exceeds column spacing 0.27m.");
            Assert.Less(scaledMetal.z, 0.33f, $"Scaled metal length {scaledMetal.z:F3}m exceeds row spacing 0.33m.");
            Assert.LessOrEqual(scaledMetal.y, 0.13f, $"Scaled metal height {scaledMetal.y:F3}m exceeds layer spacing 0.12m.");
        }

        [Test]
        public void ResourceKit_VisualDistinguishability_ColorAndSilhouetteContrast()
        {
            var woodMesh = AssetDatabase.LoadAssetAtPath<Mesh>(WoodMeshPath);
            var metalMesh = AssetDatabase.LoadAssetAtPath<Mesh>(MetalMeshPath);

            // Sample the shared atlas at every vertex UV: wood must read warm, metal cool/neutral and clearly different.
            var atlas = new Texture2D(2, 2);
            atlas.LoadImage(File.ReadAllBytes(PalettePath));
            Color Average(Mesh mesh)
            {
                Color sum = Color.black;
                foreach (Vector2 uv in mesh.uv) sum += atlas.GetPixelBilinear(uv.x, uv.y);
                return sum / Mathf.Max(1, mesh.uv.Length);
            }
            Color wood = Average(woodMesh), metal = Average(metalMesh);
            Object.DestroyImmediate(atlas);
            Assert.Greater(wood.r - wood.b, 0.2f, $"Wood must read warm (avg {wood}).");
            Assert.Less(metal.r - metal.b, 0.08f, $"Metal must read cool/neutral (avg {metal}).");
            Assert.Greater(Mathf.Abs(wood.r - metal.r) + Mathf.Abs(wood.b - metal.b), 0.25f, "Wood and metal must be clearly different colours.");
        }

        [Test]
        public void ResourceKit_PreviewScene_Exists()
        {
            Assert.IsTrue(File.Exists(ScenePath), $"Preview scene missing at {ScenePath}");
        }

        [Test]
        public void ResourceKit_Screenshots_ExistAndNonEmpty()
        {
            string[] expectedScreenshots = new[]
            {
                "resource-kit-contact-sheet.png",
                "resource-hero-portrait.png",
                "resource-replenished-supplies-preview.png",
                "resource-worker-cargo-preview.png",
                "resource-comparison-before-after.png",
                "resource-silhouette-detail.png"
            };

            foreach (string filename in expectedScreenshots)
            {
                string path = Path.GetFullPath(Path.Combine(Application.dataPath, $"../Docs/Screenshots/resource-kit/{filename}"));
                Assert.IsTrue(File.Exists(path), $"Screenshot file missing at {path}");
                long length = new FileInfo(path).Length;
                Assert.Greater(length, 5000, $"Screenshot {filename} size {length} bytes must be > 5 KB.");
            }
        }
    }
}
