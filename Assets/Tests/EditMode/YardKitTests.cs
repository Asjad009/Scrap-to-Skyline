using System.Collections.Generic;
using System.IO;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Games.ScrapToSkyline.EditorTests
{
    [TestFixture]
    public class YardKitTests
    {
        private const string RootDir = "Assets/Games/ScrapToSkyline/Content/Art/YardKit";
        private const string PalettePath = "Assets/Games/ScrapToSkyline/Content/Art/WorldKit/Textures/T_World_Atlas.png"; // shared world atlas (WorldKitBuilder)
        private const string MaterialPath = RootDir + "/Materials/MAT_YardKit_Shared.mat";
        private const string ScenePath = RootDir + "/YardKitPreview.unity";

        private static readonly string[] PrefabNames = new[]
        {
            "Prefab_YardKit_TimberBin",
            "Prefab_YardKit_MetalBin",
            "Prefab_YardKit_FenceModule",
            "Prefab_YardKit_GateDressing",
            "Prefab_YardKit_Planter",
            "Prefab_YardKit_Shrub",
            "Prefab_YardKit_SmallTree",
            "Prefab_YardKit_ToolRack",
            "Prefab_YardKit_PavingSlab",
            "Prefab_YardKit_WallModule"
        };

        [Test]
        public void YardKit_ImportAndDecorationSafety()
        {
            var importer=(TextureImporter)AssetImporter.GetAtPath(PalettePath);
            Assert.That(importer.mipmapEnabled,Is.False);
            Assert.That(importer.isReadable,Is.False);
            Assert.That(importer.filterMode,Is.EqualTo(FilterMode.Bilinear));
            var env=Resources.Load<GameObject>("YardEnvironment");Assert.That(env,Is.Not.Null);
            foreach(var c in env.GetComponentsInChildren<Collider>(true))Assert.That(c.enabled,Is.False);
            foreach(string name in PrefabNames)
            {
                var prefab=AssetDatabase.LoadAssetAtPath<GameObject>($"{RootDir}/Prefabs/{name}.prefab");
                Assert.That(prefab.GetComponent<Renderer>().shadowCastingMode,Is.EqualTo(UnityEngine.Rendering.ShadowCastingMode.On));
                foreach(var uv in prefab.GetComponent<MeshFilter>().sharedMesh.uv)
                {
                    // Atlas UVs: always inside the texture so no tiling bleeds into a neighbouring pack colormap.
                    Assert.That(uv.x,Is.InRange(0f,1f));
                    Assert.That(uv.y,Is.InRange(0f,1f));
                }
            }
        }

        [Test]
        public void YardKit_PaletteTexture_ExistsAndConfigured()
        {
            Assert.IsTrue(File.Exists(PalettePath), $"Palette texture missing at {PalettePath}");
            var tex = AssetDatabase.LoadAssetAtPath<Texture2D>(PalettePath);
            Assert.IsNotNull(tex, "Failed to load palette texture as Texture2D.");
            Assert.GreaterOrEqual(tex.width, 16, "Texture width should be at least 16.");
            Assert.GreaterOrEqual(tex.height, 16, "Texture height should be at least 16.");
        }

        [Test]
        public void YardKit_SharedMaterial_ExistsAndUsesPalette()
        {
            Assert.IsTrue(File.Exists(MaterialPath), $"Shared material missing at {MaterialPath}");
            var mat = AssetDatabase.LoadAssetAtPath<Material>(MaterialPath);
            Assert.IsNotNull(mat, "Failed to load shared material.");

            var tex = AssetDatabase.LoadAssetAtPath<Texture2D>(PalettePath);
            Texture assignedTex = mat.GetTexture("_BaseMap");
            if (assignedTex == null)
                assignedTex = mat.mainTexture;

            Assert.IsNotNull(assignedTex, "Shared material must have palette texture assigned.");
            Assert.AreEqual(tex, assignedTex, "Shared material texture must match T_YardKit_Palette.");
        }

        [Test]
        public void YardKit_AllTenPrefabs_ExistAndLoad()
        {
            Assert.AreEqual(10, PrefabNames.Length, "Yard Kit must define exactly 10 prefabs.");

            foreach (string name in PrefabNames)
            {
                string path = $"{RootDir}/Prefabs/{name}.prefab";
                Assert.IsTrue(File.Exists(path), $"Prefab file missing at {path}");

                var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
                Assert.IsNotNull(prefab, $"Failed to load prefab at {path}");
            }
        }

        [Test]
        public void YardKit_AllPrefabs_UseSingleSharedMaterial()
        {
            var sharedMat = AssetDatabase.LoadAssetAtPath<Material>(MaterialPath);
            Assert.IsNotNull(sharedMat, "Shared material must exist.");

            var uniqueMaterials = new HashSet<Material>();

            foreach (string name in PrefabNames)
            {
                string path = $"{RootDir}/Prefabs/{name}.prefab";
                var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
                Assert.IsNotNull(prefab, $"Prefab {name} not found.");

                var mr = prefab.GetComponent<MeshRenderer>();
                Assert.IsNotNull(mr, $"Prefab {name} must have a MeshRenderer.");
                Assert.IsNotNull(mr.sharedMaterial, $"Prefab {name} MeshRenderer has null sharedMaterial.");
                Assert.AreEqual(sharedMat, mr.sharedMaterial, $"Prefab {name} must use MAT_YardKit_Shared.");

                uniqueMaterials.Add(mr.sharedMaterial);
            }

            Assert.AreEqual(1, uniqueMaterials.Count, "Entire Yard Kit must use exactly 1 shared material palette.");
        }

        [Test]
        public void YardKit_AllPrefabs_HaveCollidersAndMeshFilters()
        {
            foreach (string name in PrefabNames)
            {
                string path = $"{RootDir}/Prefabs/{name}.prefab";
                var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
                Assert.IsNotNull(prefab, $"Prefab {name} not found.");

                var mf = prefab.GetComponent<MeshFilter>();
                Assert.IsNotNull(mf, $"Prefab {name} must have a MeshFilter.");
                Assert.IsNotNull(mf.sharedMesh, $"Prefab {name} MeshFilter must have a sharedMesh.");

                var col = prefab.GetComponent<BoxCollider>();
                Assert.IsNotNull(col, $"Prefab {name} must have a BoxCollider.");
                Assert.Greater(col.size.x, 0f, $"Prefab {name} BoxCollider size.x must be > 0.");
                Assert.Greater(col.size.y, 0f, $"Prefab {name} BoxCollider size.y must be > 0.");
                Assert.Greater(col.size.z, 0f, $"Prefab {name} BoxCollider size.z must be > 0.");
            }
        }

        [Test]
        public void YardKit_AllMeshes_AreLowPolyAndBounded()
        {
            int totalTris = 0;

            foreach (string name in PrefabNames)
            {
                string meshPath = $"{RootDir}/Meshes/Mesh_{name.Substring("Prefab_".Length)}.asset";
                Assert.IsTrue(File.Exists(meshPath), $"Mesh asset missing at {meshPath}");

                var mesh = AssetDatabase.LoadAssetAtPath<Mesh>(meshPath);
                Assert.IsNotNull(mesh, $"Failed to load mesh at {meshPath}");

                int vertCount = mesh.vertexCount;
                int triCount = mesh.triangles.Length / 3;
                totalTris += triCount;

                Assert.Greater(vertCount, 0, $"Mesh {mesh.name} vertex count must be > 0.");
                Assert.Less(vertCount, 1200, $"Mesh {mesh.name} vertex count {vertCount} exceeds 1200 budget.");

                Assert.Greater(triCount, 0, $"Mesh {mesh.name} triangle count must be > 0.");
                Assert.Less(triCount, 400, $"Mesh {mesh.name} triangle count {triCount} exceeds 400 budget.");

                Assert.Greater(mesh.bounds.size.magnitude, 0.1f, $"Mesh {mesh.name} bounds must be non-zero.");
            }

            Assert.Less(totalTris, 2500, $"Total kit triangle count {totalTris} exceeds 2500 limit.");
            Debug.Log($"[YardKitTests] Total kit triangles across 10 prefabs: {totalTris}");
        }

        [Test]
        public void YardKit_PreviewScene_Exists()
        {
            Assert.IsTrue(File.Exists(ScenePath), $"Preview scene missing at {ScenePath}");
        }

        [Test]
        public void YardKit_PreviewScreenshot_Exists()
        {
            string path = Path.GetFullPath(Path.Combine(Application.dataPath, "../Docs/Screenshots/yard-kit-preview.png"));
            Assert.That(File.Exists(path), Is.True, path);
            Assert.That(new FileInfo(path).Length, Is.GreaterThan(1000));
        }
    }
}
