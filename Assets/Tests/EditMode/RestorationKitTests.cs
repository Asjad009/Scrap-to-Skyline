using System.Collections.Generic;
using System.IO;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Games.ScrapToSkyline.EditorTests
{
    [TestFixture]
    public class RestorationKitTests
    {
        private const string RootDir = "Assets/Games/ScrapToSkyline/Content/Art/RestorationKit";
        private const string PalettePath = "Assets/Games/ScrapToSkyline/Content/Art/WorldKit/Textures/T_World_Atlas.png"; // shared world atlas (WorldKitBuilder)
        private const string MaterialPath = RootDir + "/Materials/MAT_RestorationKit_Shared.mat";
        private const string ScenePath = RootDir + "/RestorationKitPreview.unity";

        private static readonly string[] PrefabNames = new[]
        {
            "Bench_Restored",
            "Bench_Damaged",
            "Awning_Restored",
            "Awning_Damaged",
            "Pavilion_Restored",
            "Pavilion_Damaged"
        };

        private static readonly string[][] Pairs = new[]
        {
            new[] { "Bench_Damaged", "Bench_Restored" },
            new[] { "Awning_Damaged", "Awning_Restored" },
            new[] { "Pavilion_Damaged", "Pavilion_Restored" }
        };

        [Test]
        public void RestorationKit_PaletteTexture_ExistsAndConfigured()
        {
            Assert.IsTrue(File.Exists(PalettePath), $"Palette texture missing at {PalettePath}");
            var tex = AssetDatabase.LoadAssetAtPath<Texture2D>(PalettePath);
            Assert.IsNotNull(tex, "Failed to load palette texture as Texture2D.");
            Assert.GreaterOrEqual(tex.width, 16, "Texture width should be at least 16.");
            Assert.GreaterOrEqual(tex.height, 16, "Texture height should be at least 16.");
        }

        [Test]
        public void RestorationKit_SharedMaterial_ExistsAndUsesPalette()
        {
            Assert.IsTrue(File.Exists(MaterialPath), $"Shared material missing at {MaterialPath}");
            var mat = AssetDatabase.LoadAssetAtPath<Material>(MaterialPath);
            Assert.IsNotNull(mat, "Failed to load shared material.");

            var tex = AssetDatabase.LoadAssetAtPath<Texture2D>(PalettePath);
            Texture assignedTex = mat.GetTexture("_BaseMap");
            if (assignedTex == null)
                assignedTex = mat.mainTexture;

            Assert.IsNotNull(assignedTex, "Shared material must have palette texture assigned.");
            Assert.AreEqual(tex, assignedTex, "Shared material texture must match T_RestorationKit_Palette.");
        }

        [Test]
        public void RestorationKit_AllSixPrefabs_ExistAndLoad()
        {
            Assert.AreEqual(6, PrefabNames.Length, "Restoration Kit must define exactly 6 prefabs.");

            foreach (string name in PrefabNames)
            {
                string path = $"{RootDir}/Prefabs/{name}.prefab";
                Assert.IsTrue(File.Exists(path), $"Prefab file missing at {path}");

                var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
                Assert.IsNotNull(prefab, $"Failed to load prefab at {path}");
            }
        }

        [Test]
        public void RestorationKit_Prefabs_UseSingleSharedMaterial()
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
                Assert.AreEqual(sharedMat, mr.sharedMaterial, $"Prefab {name} must use MAT_RestorationKit_Shared.");

                uniqueMaterials.Add(mr.sharedMaterial);
            }

            Assert.AreEqual(1, uniqueMaterials.Count, "Entire Restoration Kit must use exactly 1 shared material palette.");
        }

        [Test]
        public void RestorationKit_Prefabs_HaveNoCollidersOrMonoBehaviours()
        {
            foreach (string name in PrefabNames)
            {
                string path = $"{RootDir}/Prefabs/{name}.prefab";
                var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
                Assert.IsNotNull(prefab, $"Prefab {name} not found.");

                var colliders = prefab.GetComponentsInChildren<Collider>();
                Assert.AreEqual(0, colliders.Length, $"Prefab {name} must have 0 Colliders (Codex owns collision volumes). Found: {colliders.Length}");

                var rigidbodies = prefab.GetComponentsInChildren<Rigidbody>();
                Assert.AreEqual(0, rigidbodies.Length, $"Prefab {name} must have 0 Rigidbodies. Found: {rigidbodies.Length}");

                var monoBehaviours = prefab.GetComponentsInChildren<MonoBehaviour>();
                Assert.AreEqual(0, monoBehaviours.Length, $"Prefab {name} must have 0 MonoBehaviours. Found: {monoBehaviours.Length}");
            }
        }

        [Test]
        public void RestorationKit_Pairs_ShareStablePivotsAndBoundsContract()
        {
            foreach (var pair in Pairs)
            {
                string damagedName = pair[0];
                string restoredName = pair[1];

                var damagedGo = AssetDatabase.LoadAssetAtPath<GameObject>($"{RootDir}/Prefabs/{damagedName}.prefab");
                var restoredGo = AssetDatabase.LoadAssetAtPath<GameObject>($"{RootDir}/Prefabs/{restoredName}.prefab");

                Assert.IsNotNull(damagedGo, $"Damaged prefab {damagedName} missing.");
                Assert.IsNotNull(restoredGo, $"Restored prefab {restoredName} missing.");

                var mfD = damagedGo.GetComponent<MeshFilter>();
                var mfR = restoredGo.GetComponent<MeshFilter>();
                Assert.IsNotNull(mfD, $"MeshFilter missing on {damagedName}");
                Assert.IsNotNull(mfR, $"MeshFilter missing on {restoredName}");

                Bounds bD = mfD.sharedMesh.bounds;
                Bounds bR = mfR.sharedMesh.bounds;

                // Both must touch ground (min.y near 0)
                Assert.AreEqual(0f, bD.min.y, 0.08f, $"{damagedName} ground contact should be near 0.");
                Assert.AreEqual(0f, bR.min.y, 0.08f, $"{restoredName} ground contact should be near 0.");

                // Center in X and Z should be centered near 0
                Assert.AreEqual(0f, bD.center.x, 0.20f, $"{damagedName} center.x should be near 0.");
                Assert.AreEqual(0f, bR.center.x, 0.20f, $"{restoredName} center.x should be near 0.");

                // Bounds size comparison: footprint width and depth should match within 20%
                float widthDiff = Mathf.Abs(bD.size.x - bR.size.x);
                float depthDiff = Mathf.Abs(bD.size.z - bR.size.z);
                Assert.Less(widthDiff, 0.40f, $"{damagedName} and {restoredName} footprint width difference {widthDiff:F2}m exceeds 0.40m tolerance.");
                Assert.Less(depthDiff, 0.40f, $"{damagedName} and {restoredName} footprint depth difference {depthDiff:F2}m exceeds 0.40m tolerance.");
            }
        }

        [Test]
        public void RestorationKit_Meshes_AreLowPolyAndBounded()
        {
            int totalTris = 0;

            foreach (string name in PrefabNames)
            {
                string meshPath = $"{RootDir}/Meshes/Mesh_{name}.asset";
                Assert.IsTrue(File.Exists(meshPath), $"Mesh asset missing at {meshPath}");

                var mesh = AssetDatabase.LoadAssetAtPath<Mesh>(meshPath);
                Assert.IsNotNull(mesh, $"Failed to load mesh at {meshPath}");

                int vertCount = mesh.vertexCount;
                int triCount = mesh.triangles.Length / 3;
                totalTris += triCount;

                Assert.Greater(vertCount, 0, $"Mesh {mesh.name} vertex count must be > 0.");
                Assert.Less(vertCount, 4000, $"Mesh {mesh.name} vertex count {vertCount} exceeds budget.");

                Assert.Greater(triCount, 0, $"Mesh {mesh.name} triangle count must be > 0.");
                Assert.LessOrEqual(triCount, 1500, $"Mesh {mesh.name} triangle count {triCount} exceeds 1,500 budget.");

                Assert.Greater(mesh.bounds.size.magnitude, 0.2f, $"Mesh {mesh.name} bounds must be non-zero.");
            }

            Assert.Less(totalTris, 4000, $"Total kit triangle count {totalTris} exceeds 4,000 budget.");
            Debug.Log($"[RestorationKitTests] Total restoration kit triangles across 6 prefabs: {totalTris}");
        }

        [Test]
        public void RestorationKit_PreviewScene_Exists()
        {
            Assert.IsTrue(File.Exists(ScenePath), $"Preview scene missing at {ScenePath}");
        }

        [Test]
        public void RestorationKit_Screenshots_ExistAndNonEmpty()
        {
            string[] expectedScreenshots = new[]
            {
                "restoration-kit-contact-sheet.png",
                "restoration-kit-bench-preview.png",
                "restoration-kit-awning-preview.png",
                "restoration-kit-pavilion-preview.png",
                "restoration-kit-all-preview.png"
            };

            foreach (string filename in expectedScreenshots)
            {
                string path1 = Path.GetFullPath(Path.Combine(Application.dataPath, $"../Docs/Screenshots/restoration-kit/{filename}"));
                Assert.That(File.Exists(path1),Is.True,path1);
                long length = new FileInfo(path1).Length;
                Assert.Greater(length, 5000, $"Screenshot {filename} size {length} bytes must be > 5 KB.");
            }
        }
    }
}
