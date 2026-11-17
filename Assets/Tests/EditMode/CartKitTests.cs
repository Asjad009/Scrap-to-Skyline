using System.IO;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Games.ScrapToSkyline.EditorTests
{
    [TestFixture]
    public class CartKitTests
    {
        private const string RootDir = "Assets/Games/ScrapToSkyline/Content/Art/CartKit";
        private const string PalettePath = "Assets/Games/ScrapToSkyline/Content/Art/WorldKit/Textures/T_World_Atlas.png"; // shared world atlas (WorldKitBuilder)
        private const string SharedMaterialPath = RootDir + "/Materials/MAT_CartKit_Shared.mat";
        private const string BodyMeshPath = RootDir + "/Meshes/Mesh_Cart_Body.asset";
        private const string WheelMeshPath = RootDir + "/Meshes/Mesh_Cart_Wheel.asset";
        private const string CartPrefabPath = RootDir + "/Prefabs/Cart.prefab";
        private const string ScenePath = RootDir + "/CartKitPreview.unity";

        [Test]
        public void CartKit_PaletteTexture_ExistsAndConfigured()
        {
            Assert.IsTrue(File.Exists(PalettePath), $"Palette texture missing at {PalettePath}");
            var tex = AssetDatabase.LoadAssetAtPath<Texture2D>(PalettePath);
            Assert.IsNotNull(tex, "Failed to load palette texture as Texture2D.");
            Assert.GreaterOrEqual(tex.width, 16, "Texture width should be at least 16.");
            Assert.GreaterOrEqual(tex.height, 16, "Texture height should be at least 16.");
            Assert.That(tex.mipmapCount, Is.EqualTo(1), "Atlas has no mipmaps so pack colormaps never bleed into each other.");
        }

        [Test]
        public void CartKit_SharedMaterial_ExistsAndUsesPalette()
        {
            Assert.IsTrue(File.Exists(SharedMaterialPath), $"Shared material missing at {SharedMaterialPath}");
            var mat = AssetDatabase.LoadAssetAtPath<Material>(SharedMaterialPath);
            Assert.IsNotNull(mat, "Failed to load shared material.");

            var tex = AssetDatabase.LoadAssetAtPath<Texture2D>(PalettePath);
            Texture assignedTex = mat.GetTexture("_BaseMap");
            if (assignedTex == null)
                assignedTex = mat.mainTexture;

            Assert.IsNotNull(assignedTex, "Shared material must have palette texture assigned.");
            Assert.AreEqual(tex, assignedTex, "Shared material texture must match T_CartKit_Palette.");
        }

        [Test]
        public void CartKit_Prefab_ExistsAndLoads()
        {
            Assert.IsTrue(File.Exists(CartPrefabPath), $"Cart prefab file missing at {CartPrefabPath}");
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(CartPrefabPath);
            Assert.IsNotNull(prefab, $"Failed to load cart prefab at {CartPrefabPath}");
        }

        [Test]
        public void CartKit_ZeroCollidersOrRigidbodiesOrMonoBehaviours()
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(CartPrefabPath);
            Assert.IsNotNull(prefab, "Cart prefab not found.");

            var colliders = prefab.GetComponentsInChildren<Collider>(true);
            Assert.AreEqual(0, colliders.Length, $"Cart prefab must have 0 Colliders (Codex owns collision hulls). Found: {colliders.Length}");

            var rigidbodies = prefab.GetComponentsInChildren<Rigidbody>(true);
            Assert.AreEqual(0, rigidbodies.Length, $"Cart prefab must have 0 Rigidbodies. Found: {rigidbodies.Length}");

            var monoBehaviours = prefab.GetComponentsInChildren<MonoBehaviour>(true);
            Assert.AreEqual(0, monoBehaviours.Length, $"Cart prefab must have 0 MonoBehaviours (Visual only). Found: {monoBehaviours.Length}");
        }

        [Test]
        public void CartKit_ContractTransforms_ExistWithExactPositions()
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(CartPrefabPath);
            Assert.IsNotNull(prefab, "Cart prefab not found.");

            // 1. HandleGripLeft at (0.17, 0.88, -0.40)
            Transform gripL = prefab.transform.Find("HandleGripLeft");
            Assert.IsNotNull(gripL, "HandleGripLeft transform must exist under Cart prefab.");
            Assert.AreEqual(0.17f, gripL.localPosition.x, 0.02f, "HandleGripLeft X must be ~0.17m.");
            Assert.AreEqual(0.88f, gripL.localPosition.y, 0.02f, "HandleGripLeft Y must be ~0.88m (hand contact height).");
            Assert.AreEqual(-0.40f, gripL.localPosition.z, 0.02f, "HandleGripLeft Z must be ~ -0.40m.");

            // 2. HandleGripRight at (-0.17, 0.88, -0.40)
            Transform gripR = prefab.transform.Find("HandleGripRight");
            Assert.IsNotNull(gripR, "HandleGripRight transform must exist under Cart prefab.");
            Assert.AreEqual(-0.17f, gripR.localPosition.x, 0.02f, "HandleGripRight X must be ~ -0.17m.");
            Assert.AreEqual(0.88f, gripR.localPosition.y, 0.02f, "HandleGripRight Y must be ~0.88m (hand contact height).");
            Assert.AreEqual(-0.40f, gripR.localPosition.z, 0.02f, "HandleGripRight Z must be ~ -0.40m.");

            // 3. CargoBedAnchor at (0.00, 0.37, 0.25)
            Transform cargoAnchor = prefab.transform.Find("CargoBedAnchor");
            Assert.IsNotNull(cargoAnchor, "CargoBedAnchor transform must exist under Cart prefab.");
            Assert.AreEqual(0.00f, cargoAnchor.localPosition.x, 0.02f, "CargoBedAnchor X must be 0.00m.");
            Assert.AreEqual(0.37f, cargoAnchor.localPosition.y, 0.02f, "CargoBedAnchor Y must be ~0.37m (bed floor cargo level).");
            Assert.AreEqual(0.25f, cargoAnchor.localPosition.z, 0.02f, "CargoBedAnchor Z must be ~0.25m (bed center).");
        }

        [Test]
        public void CartKit_WheelAxlePivots_AreModularAndCentered()
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(CartPrefabPath);
            Assert.IsNotNull(prefab, "Cart prefab not found.");

            string[] wheelNames = new[] { "Wheel_FL", "Wheel_FR", "Wheel_RL", "Wheel_RR" };
            Vector3[] expectedPositions = new[]
            {
                new Vector3(-0.57f, 0.18f,  0.75f),
                new Vector3( 0.57f, 0.18f,  0.75f),
                new Vector3(-0.57f, 0.18f, -0.25f),
                new Vector3( 0.57f, 0.18f, -0.25f)
            };

            for (int i = 0; i < wheelNames.Length; i++)
            {
                string wName = wheelNames[i];
                Vector3 expPos = expectedPositions[i];

                Transform wTransform = prefab.transform.Find(wName);
                Assert.IsNotNull(wTransform, $"Wheel node {wName} must exist under Cart prefab.");
                Assert.AreEqual(expPos.x, wTransform.localPosition.x, 0.02f, $"{wName} X position error.");
                Assert.AreEqual(expPos.y, wTransform.localPosition.y, 0.02f, $"{wName} Y position error (axle height = 0.18m).");
                Assert.AreEqual(expPos.z, wTransform.localPosition.z, 0.02f, $"{wName} Z position error.");

                var mf = wTransform.GetComponent<MeshFilter>();
                Assert.IsNotNull(mf, $"{wName} must have a MeshFilter.");
                Assert.IsNotNull(mf.sharedMesh, $"{wName} must have a sharedMesh assigned.");

                // Wheel mesh local pivot contract: center of mesh must be at (0, 0, 0)
                Bounds b = mf.sharedMesh.bounds;
                Assert.AreEqual(0f, b.center.y, 0.02f, $"{wName} mesh pivot Y must be centered at 0.");
                Assert.AreEqual(0f, b.center.z, 0.02f, $"{wName} mesh pivot Z must be centered at 0.");
            }
        }

        [Test]
        public void CartKit_MeshTriangles_WithinBudget()
        {
            var bodyMesh = AssetDatabase.LoadAssetAtPath<Mesh>(BodyMeshPath);
            Assert.IsNotNull(bodyMesh, "Body mesh asset missing.");
            var wheelMesh = AssetDatabase.LoadAssetAtPath<Mesh>(WheelMeshPath);
            Assert.IsNotNull(wheelMesh, "Wheel mesh asset missing.");

            int bodyTris = bodyMesh.triangles.Length / 3;
            int wheelTris = wheelMesh.triangles.Length / 3;
            int totalPrefabTris = bodyTris + 4 * wheelTris;

            Debug.Log($"[CartKitTests] Triangle counts - Body: {bodyTris}, Wheel: {wheelTris}, Total Cart Prefab (Body + 4 Wheels): {totalPrefabTris}");

            Assert.Greater(bodyTris, 200, "Body mesh triangle count should be > 200.");
            Assert.Less(bodyTris, 1200, "Body mesh triangle count should be < 1200.");

            Assert.Greater(wheelTris, 50, "Wheel mesh triangle count should be > 50.");
            Assert.Less(wheelTris, 300, "Wheel mesh triangle count should be < 300.");

            Assert.LessOrEqual(totalPrefabTris, 2000, $"Total cart prefab triangle count {totalPrefabTris} exceeds 2,000 budget.");
        }

        [Test]
        public void CartKit_BoundsAndGroundAlignment()
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(CartPrefabPath);
            Assert.IsNotNull(prefab, "Cart prefab not found.");

            // Check ground contact: Wheel axle at Y = 0.18m, Wheel radius ~0.18m -> lowest point touches Y = 0.00m
            Transform wheelFL = prefab.transform.Find("Wheel_FL");
            Assert.IsNotNull(wheelFL);
            var mf = wheelFL.GetComponent<MeshFilter>();
            float wheelRadius = mf.sharedMesh.bounds.extents.y;
            float contactY = wheelFL.localPosition.y - wheelRadius;

            Assert.AreEqual(0.00f, contactY, 0.02f, $"Wheel ground contact level {contactY:F3}m must be near 0.00m.");

            // Check bed dimensions:
            Transform body = prefab.transform.Find("CartBody");
            Assert.IsNotNull(body);
            var bodyMf = body.GetComponent<MeshFilter>();
            Bounds bodyBounds = bodyMf.sharedMesh.bounds;

            Assert.AreEqual(1.10f, bodyBounds.size.x, 0.15f, "Cart body width should be ~1.10m.");
            Assert.AreEqual(1.30f, bodyBounds.size.z, 0.15f, "Cart body length should be ~1.30m.");

            // Entire cart footprint must fit within CharacterController radius 1.15m (diameter 2.30m)
            Assert.Less(bodyBounds.size.x, 2.30f);
            Assert.Less(bodyBounds.size.z, 2.30f);
        }

        [Test]
        public void CartKit_PreviewScene_Exists()
        {
            Assert.IsTrue(File.Exists(ScenePath), $"Preview scene missing at {ScenePath}");
        }

        [Test]
        public void CartKit_Screenshots_ExistAndNonEmpty()
        {
            string[] expectedScreenshots = new[]
            {
                "cart-kit-contact-sheet.png",
                "cart-hero-portrait.png",
                "cart-worker-cargo-preview.png",
                "cart-side-elevation.png",
                "cart-modular-exploded.png",
                "cart-comparison-before-after.png"
            };

            foreach (string filename in expectedScreenshots)
            {
                string path = Path.GetFullPath(Path.Combine(Application.dataPath, $"../Docs/Screenshots/cart-kit/{filename}"));
                Assert.IsTrue(File.Exists(path), $"Screenshot file missing at {path}");
                long length = new FileInfo(path).Length;
                Assert.Greater(length, 5000, $"Screenshot {filename} size {length} bytes must be > 5 KB.");
            }
        }
    }
}
