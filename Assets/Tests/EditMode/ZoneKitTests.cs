using System.Collections.Generic;
using System.IO;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Games.ScrapToSkyline.EditorTests
{
    [TestFixture]
    public class ZoneKitTests
    {
        private const string RootDir = "Assets/Games/ScrapToSkyline/Content/Art/ZoneKit";
        private const string PalettePath = RootDir + "/Textures/T_ZoneKit_Palette.png";
        private const string MaterialPath = RootDir + "/Materials/MAT_ZoneKit_Shared.mat";

        private static readonly string[] RestorableBaseNames = new[]
        {
            // Zone 2
            "Kiosk",
            "StreetLamp",
            "WorkbenchShed",
            "NoticeBoard",
            "Fence",
            // Zone 3
            "Bridge",
            "Fountain",
            "GardenBed",
            "Gazebo",
            "ParkBench"
        };

        private static readonly string[] ModularFenceNames = new[]
        {
            "Fence_Straight",
            "Fence_Corner",
            "Fence_Post",
            "Fence_Gate"
        };

        [Test]
        public void ZoneKit_PaletteTexture_ExistsAndConfigured()
        {
            Assert.IsTrue(File.Exists(PalettePath), $"Palette texture missing at {PalettePath}");
            var tex = AssetDatabase.LoadAssetAtPath<Texture2D>(PalettePath);
            Assert.IsNotNull(tex, "Failed to load palette texture as Texture2D.");
            Assert.AreEqual(256, tex.width, "Palette texture width should be 256.");
            Assert.AreEqual(256, tex.height, "Palette texture height should be 256.");
        }

        [Test]
        public void ZoneKit_SharedMaterial_ExistsAndUsesPalette()
        {
            Assert.IsTrue(File.Exists(MaterialPath), $"Shared material missing at {MaterialPath}");
            var mat = AssetDatabase.LoadAssetAtPath<Material>(MaterialPath);
            Assert.IsNotNull(mat, "Failed to load shared material.");

            var tex = AssetDatabase.LoadAssetAtPath<Texture2D>(PalettePath);
            Texture assignedTex = mat.GetTexture("_BaseMap");
            if (assignedTex == null)
                assignedTex = mat.mainTexture;

            Assert.IsNotNull(assignedTex, "Shared material must have palette texture assigned.");
            Assert.AreEqual(tex, assignedTex, "Shared material texture must match T_ZoneKit_Palette.");
        }

        [Test]
        public void ZoneKit_AllPrefabs_HaveNoCollidersRigidbodiesOrMonoBehaviours()
        {
            string[] prefabGuids = AssetDatabase.FindAssets("t:Prefab", new[] { $"{RootDir}/Prefabs" });
            Assert.GreaterOrEqual(prefabGuids.Length, 60, "Expected at least 60 prefabs in ZoneKit/Prefabs.");

            foreach (string guid in prefabGuids)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
                Assert.IsNotNull(prefab, $"Prefab failed to load at {path}");

                var colliders = prefab.GetComponentsInChildren<Collider>(true);
                Assert.AreEqual(0, colliders.Length, $"Prefab {prefab.name} must have 0 Colliders. Found: {colliders.Length}");

                var rigidbodies = prefab.GetComponentsInChildren<Rigidbody>(true);
                Assert.AreEqual(0, rigidbodies.Length, $"Prefab {prefab.name} must have 0 Rigidbodies. Found: {rigidbodies.Length}");

                var monoBehaviours = prefab.GetComponentsInChildren<MonoBehaviour>(true);
                Assert.AreEqual(0, monoBehaviours.Length, $"Prefab {prefab.name} must have 0 MonoBehaviours. Found: {monoBehaviours.Length}");
            }
        }

        [Test]
        public void ZoneKit_AllPrefabs_UseSingleSharedMaterial()
        {
            var sharedMat = AssetDatabase.LoadAssetAtPath<Material>(MaterialPath);
            Assert.IsNotNull(sharedMat, "Shared material must exist.");

            string[] prefabGuids = AssetDatabase.FindAssets("t:Prefab", new[] { $"{RootDir}/Prefabs" });
            foreach (string guid in prefabGuids)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
                Assert.IsNotNull(prefab, $"Prefab failed to load at {path}");

                var renderers = prefab.GetComponentsInChildren<MeshRenderer>(true);
                Assert.Greater(renderers.Length, 0, $"Prefab {prefab.name} must have at least one MeshRenderer.");

                foreach (var mr in renderers)
                {
                    Assert.AreEqual(sharedMat, mr.sharedMaterial, $"Prefab {prefab.name} MeshRenderer '{mr.name}' must use MAT_ZoneKit_Shared.");
                }
            }
        }

        [Test]
        public void ZoneKit_AllPrefabs_AreUnder1500Triangles()
        {
            string[] prefabGuids = AssetDatabase.FindAssets("t:Prefab", new[] { $"{RootDir}/Prefabs" });
            foreach (string guid in prefabGuids)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
                Assert.IsNotNull(prefab, $"Prefab failed to load at {path}");

                int totalTris = 0;
                var filters = prefab.GetComponentsInChildren<MeshFilter>(true);
                foreach (var mf in filters)
                {
                    if (mf.sharedMesh != null)
                        totalTris += mf.sharedMesh.triangles.Length / 3;
                }

                Assert.Less(totalTris, 1500, $"Prefab {prefab.name} triangle count ({totalTris}) exceeds budget of 1500 triangles.");
            }
        }

        [Test]
        public void ZoneKit_RestorablePairs_PivotsAndFootprintsMatch()
        {
            foreach (string baseName in RestorableBaseNames)
            {
                string brokenPath = $"{RootDir}/Prefabs/{baseName}_Broken.prefab";
                string restoredPath = $"{RootDir}/Prefabs/{baseName}_Restored.prefab";

                var brokenGo = AssetDatabase.LoadAssetAtPath<GameObject>(brokenPath);
                var restoredGo = AssetDatabase.LoadAssetAtPath<GameObject>(restoredPath);

                Assert.IsNotNull(brokenGo, $"Missing broken prefab: {brokenPath}");
                Assert.IsNotNull(restoredGo, $"Missing restored prefab: {restoredPath}");

                Bounds bBroken = ComputeBounds(brokenGo);
                Bounds bRestored = ComputeBounds(restoredGo);

                // Both must touch ground (min.y near 0)
                Assert.AreEqual(0f, bBroken.min.y, 0.08f, $"{baseName}_Broken ground contact min.y should be near 0.");
                Assert.AreEqual(0f, bRestored.min.y, 0.08f, $"{baseName}_Restored ground contact min.y should be near 0.");

                // Center in X and Z should be centered near 0
                Assert.AreEqual(0f, bBroken.center.x, 0.25f, $"{baseName}_Broken center.x should be near 0.");
                Assert.AreEqual(0f, bRestored.center.x, 0.25f, $"{baseName}_Restored center.x should be near 0.");

                // Footprint size difference
                float widthDiff = Mathf.Abs(bBroken.size.x - bRestored.size.x);
                float depthDiff = Mathf.Abs(bBroken.size.z - bRestored.size.z);
                Assert.Less(widthDiff, 0.40f, $"{baseName} broken/restored width delta {widthDiff:F2}m exceeds 0.40m tolerance.");
                Assert.Less(depthDiff, 0.40f, $"{baseName} broken/restored depth delta {depthDiff:F2}m exceeds 0.40m tolerance.");
            }
        }

        [Test]
        public void ZoneKit_RestorableObjects_Have3To4BuildStageParts()
        {
            foreach (string baseName in RestorableBaseNames)
            {
                string restoredPath = $"{RootDir}/Prefabs/{baseName}_Restored.prefab";
                var restoredGo = AssetDatabase.LoadAssetAtPath<GameObject>(restoredPath);
                Assert.IsNotNull(restoredGo, $"Missing restored prefab: {restoredPath}");

                int childCount = restoredGo.transform.childCount;
                Assert.IsTrue(childCount == 3 || childCount == 4, $"{baseName}_Restored should have 3 or 4 build stage parts. Found: {childCount}");

                for (int i = 0; i < childCount; i++)
                {
                    Transform part = restoredGo.transform.GetChild(i);
                    Assert.IsTrue(part.name.StartsWith("Part_"), $"{baseName}_Restored child {i} '{part.name}' should start with 'Part_'");
                    var mf = part.GetComponent<MeshFilter>();
                    Assert.IsNotNull(mf, $"{baseName}_Restored child {part.name} must have a MeshFilter.");
                    Assert.IsNotNull(mf.sharedMesh, $"{baseName}_Restored child {part.name} must have a valid Mesh.");

                    // Also verify the individual part prefab exists
                    string partPrefabPath = $"{RootDir}/Prefabs/{baseName}_{part.name}.prefab";
                    Assert.IsTrue(File.Exists(partPrefabPath), $"Individual part prefab missing at {partPrefabPath}");
                }
            }
        }

        private static Bounds ComputeBounds(GameObject go)
        {
            var filters = go.GetComponentsInChildren<MeshFilter>(true);
            Assert.Greater(filters.Length, 0, $"GameObject {go.name} has no MeshFilters.");
            Bounds b = filters[0].sharedMesh.bounds;
            for (int i = 1; i < filters.Length; i++)
            {
                b.Encapsulate(filters[i].sharedMesh.bounds);
            }
            return b;
        }
    }
}
