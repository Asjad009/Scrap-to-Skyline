using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

namespace Games.ScrapToSkyline.Editor
{
    public static class CartKitBuilder
    {
        private const string RootDir = "Assets/Games/ScrapToSkyline/Content/Art/CartKit";
        private const string MatDir = RootDir + "/Materials";
        private const string MeshDir = RootDir + "/Meshes";
        private const string PrefabDir = RootDir + "/Prefabs";
        private const string TexDir = RootDir + "/Textures";
        private const string ScenePath = RootDir + "/CartKitPreview.unity";
        private const string PalettePath = TexDir + "/T_CartKit_Palette.png";
        private const string WhiteTexPath = TexDir + "/T_CartNeutralWhite.png";
        private const string SharedMaterialPath = MatDir + "/MAT_CartKit_Shared.mat";
        private const string PedestalMaterialPath = MatDir + "/MAT_CartKit_NeutralPedestal.mat";
        private const string BodyMeshPath = MeshDir + "/Mesh_Cart_Body.asset";
        private const string WheelMeshPath = MeshDir + "/Mesh_Cart_Wheel.asset";
        private const string CartPrefabPath = PrefabDir + "/Cart.prefab";

        public enum CartPaletteColor
        {
            // Row 0: Cheerful Brand Teals & Cyans
            TealPrimary = 0,    // Signature bright Skyline Teal (#0EB5AB) - main cart bed outer panels
            TealHighlight = 1,  // Crisp cyan rim and bevels (#4FE0D6) - top rail caps, front bevels
            TealDark = 2,       // Deep underbody teal (#0A6B65) - under-bed shadow, wheel wells
            TealBedFloor = 3,   // Bed interior floor (#085A55) - dark floor so wood/metal cargo pops

            // Row 1: Warm Safety Accents & Badges
            SafetyOrange = 4,   // High-vis safety orange (#F58220) - front bumper, corner bumpers, handle grips
            OrangeHighlight = 5,// Bright sunny orange (#FFA756) - grip ribs, corner highlights
            WarmAmber = 6,      // Deep rich amber (#C45A00) - rear bumper pads, bracket accents
            BrightGold = 7,     // Metallic toy gold (#FBBF24) - wheel hub center badges, reflector dots

            // Row 2: Chassis, Frame & Metal
            SteelChassis = 8,   // Solid slate steel (#334155) - chunky undercarriage frame & axle mounts
            SteelHighlight = 9, // Light steel bevel (#64748B) - frame chamfers, tie-rods
            HandleBarMetal = 10,// Clean brushed silver (#CBD5E1) - handle risers & crossbar
            CleanWhite = 11,    // Fresh utility racing stripe (#F8FAFC) - side stripe decal & hazard bars

            // Row 3: Wheels & Tires
            TireRubberDark = 12,// Chunky deep charcoal tire rubber (#1E2228)
            TireRubberTread = 13,// Lighter charcoal tread bevels & shoulders (#333A44)
            WheelRimEnamel = 14,// Bright white-silver enamel 5-spoke mag rim (#E2E8F0)
            WheelRimShadow = 15 // Recessed rim cavity & shadow (#94A3B8)
        }

        private static readonly Color[] PaletteSwatches = new Color[16]
        {
            // Row 0: Teals
            new Color(0.055f, 0.710f, 0.671f), // 0: TealPrimary (#0EB5AB)
            new Color(0.310f, 0.878f, 0.839f), // 1: TealHighlight (#4FE0D6)
            new Color(0.039f, 0.420f, 0.396f), // 2: TealDark (#0A6B65)
            new Color(0.031f, 0.353f, 0.333f), // 3: TealBedFloor (#085A55)

            // Row 1: Warm Accents
            new Color(0.961f, 0.510f, 0.125f), // 4: SafetyOrange (#F58220)
            new Color(1.000f, 0.655f, 0.337f), // 5: OrangeHighlight (#FFA756)
            new Color(0.769f, 0.353f, 0.000f), // 6: WarmAmber (#C45A00)
            new Color(0.984f, 0.749f, 0.141f), // 7: BrightGold (#FBBF24)

            // Row 2: Chassis & Steel
            new Color(0.200f, 0.255f, 0.333f), // 8: SteelChassis (#334155)
            new Color(0.392f, 0.455f, 0.545f), // 9: SteelHighlight (#64748B)
            new Color(0.796f, 0.835f, 0.882f), // 10: HandleBarMetal (#CBD5E1)
            new Color(0.973f, 0.980f, 0.988f), // 11: CleanWhite (#F8FAFC)

            // Row 3: Wheels
            new Color(0.118f, 0.133f, 0.157f), // 12: TireRubberDark (#1E2228)
            new Color(0.200f, 0.227f, 0.267f), // 13: TireRubberTread (#333A44)
            new Color(0.886f, 0.910f, 0.941f), // 14: WheelRimEnamel (#E2E8F0)
            new Color(0.580f, 0.639f, 0.722f)  // 15: WheelRimShadow (#94A3B8)
        };

        [MenuItem("ScrapToSkyline/Cart Kit/Build All")]
        public static void BuildAll()
        {
            string prevScene = EditorSceneManager.GetActiveScene().path;
            try
            {
                Debug.Log("[CartKitBuilder] Starting CartKit build...");
                EnsureDirectories();

                Texture2D paletteTex = CreatePaletteTexture();
                Material sharedMat = CreateSharedMaterial(paletteTex);
                Material neutralPedestalMat = CreateNeutralPedestalMaterial();

                Mesh bodyMesh = BuildCartBodyMesh();
                int bodyTris = bodyMesh.triangles.Length / 3;
                SaveMeshAsset(bodyMesh, BodyMeshPath);

                Mesh wheelMesh = BuildCartWheelMesh();
                int wheelTris = wheelMesh.triangles.Length / 3;
                SaveMeshAsset(wheelMesh, WheelMeshPath);

                Mesh savedBody = AssetDatabase.LoadAssetAtPath<Mesh>(BodyMeshPath);
                Mesh savedWheel = AssetDatabase.LoadAssetAtPath<Mesh>(WheelMeshPath);

                GameObject cartPrefab = BuildCartPrefab(savedBody, savedWheel, sharedMat);

                CreatePreviewScene(cartPrefab, sharedMat, neutralPedestalMat);

                AssetDatabase.SaveAssets();
                AssetDatabase.Refresh();

                RenderScreenshots();

                Debug.Log($"[CartKitBuilder] Build complete! Body: {bodyTris} tris, Wheel: {wheelTris} tris. Prefab total: {bodyTris + 4 * wheelTris} tris.");
            }
            finally
            {
                if (!string.IsNullOrEmpty(prevScene) && File.Exists(prevScene))
                {
                    EditorSceneManager.OpenScene(prevScene);
                }
            }
        }

        private static void EnsureDirectories()
        {
            string parent = "Assets/Games/ScrapToSkyline/Content/Art";
            if (!AssetDatabase.IsValidFolder(RootDir))
                AssetDatabase.CreateFolder(parent, "CartKit");

            foreach (var sub in new[] { "Materials", "Meshes", "Prefabs", "Textures" })
            {
                string path = $"{RootDir}/{sub}";
                if (!AssetDatabase.IsValidFolder(path))
                    AssetDatabase.CreateFolder(RootDir, sub);
            }
        }

        public static Texture2D CreatePaletteTexture()
        {
            int size = 256;
            int cellSize = size / 4;
            Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            tex.name = "T_CartKit_Palette";

            for (int r = 0; r < 4; r++)
            {
                for (int c = 0; c < 4; c++)
                {
                    int index = r * 4 + c;
                    Color col = PaletteSwatches[index];
                    int startX = c * cellSize;
                    int startY = r * cellSize;
                    for (int y = 0; y < cellSize; y++)
                    {
                        for (int x = 0; x < cellSize; x++)
                        {
                            tex.SetPixel(startX + x, startY + y, col);
                        }
                    }
                }
            }
            tex.Apply();

            byte[] pngData = tex.EncodeToPNG();
            string physicalPath = Path.Combine(Application.dataPath, PalettePath.Substring("Assets/".Length));
            string dir = Path.GetDirectoryName(physicalPath);
            if (!Directory.Exists(dir))
                Directory.CreateDirectory(dir);

            File.WriteAllBytes(physicalPath, pngData);
            AssetDatabase.ImportAsset(PalettePath, ImportAssetOptions.ForceSynchronousImport);

            TextureImporter importer = AssetImporter.GetAtPath(PalettePath) as TextureImporter;
            if (importer != null)
            {
                importer.textureType = TextureImporterType.Default;
                importer.filterMode = FilterMode.Point;
                importer.wrapMode = TextureWrapMode.Clamp;
                importer.textureCompression = TextureImporterCompression.Uncompressed;
                importer.sRGBTexture = true;
                importer.mipmapEnabled = false;
                importer.SaveAndReimport();
            }

            UnityEngine.Object.DestroyImmediate(tex);
            return AssetDatabase.LoadAssetAtPath<Texture2D>(PalettePath);
        }

        private static Material CreateSharedMaterial(Texture2D paletteTex)
        {
            Material mat = AssetDatabase.LoadAssetAtPath<Material>(SharedMaterialPath);
            if (mat == null)
            {
                Shader shader = Shader.Find("Universal Render Pipeline/Lit");
                if (shader == null)
                    shader = Shader.Find("Standard");
                mat = new Material(shader);
                mat.name = "MAT_CartKit_Shared";
                AssetDatabase.CreateAsset(mat, SharedMaterialPath);
            }

            mat.SetTexture("_BaseMap", paletteTex);
            mat.SetColor("_BaseColor", Color.white);
            if (mat.HasProperty("_Smoothness"))
                mat.SetFloat("_Smoothness", 0.25f);
            if (mat.HasProperty("_Metallic"))
                mat.SetFloat("_Metallic", 0.05f);

            EditorUtility.SetDirty(mat);
            return mat;
        }

        private static Material CreateNeutralPedestalMaterial()
        {
            Material mat = AssetDatabase.LoadAssetAtPath<Material>(PedestalMaterialPath);
            if (mat == null)
            {
                Shader shader = Shader.Find("Universal Render Pipeline/Lit");
                if (shader == null)
                    shader = Shader.Find("Standard");
                mat = new Material(shader);
                mat.name = "MAT_CartKit_NeutralPedestal";
                AssetDatabase.CreateAsset(mat, PedestalMaterialPath);
            }

            string physicalWhite = Path.Combine(Application.dataPath, WhiteTexPath.Substring("Assets/".Length));
            string whiteDir = Path.GetDirectoryName(physicalWhite);
            if (!Directory.Exists(whiteDir))
                Directory.CreateDirectory(whiteDir);

            var white = new Texture2D(2, 2, TextureFormat.RGB24, false);
            try
            {
                white.SetPixels(new[] { Color.white, Color.white, Color.white, Color.white });
                white.Apply();
                File.WriteAllBytes(physicalWhite, white.EncodeToPNG());
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(white);
            }

            AssetDatabase.ImportAsset(WhiteTexPath, ImportAssetOptions.ForceSynchronousImport);
            mat.SetTexture("_BaseMap", AssetDatabase.LoadAssetAtPath<Texture2D>(WhiteTexPath));
            mat.SetColor("_BaseColor", new Color(0.24f, 0.27f, 0.31f));
            if (mat.HasProperty("_Smoothness"))
                mat.SetFloat("_Smoothness", 0.10f);

            EditorUtility.SetDirty(mat);
            return mat;
        }

        private static void SaveMeshAsset(Mesh mesh, string path)
        {
            Mesh existing = AssetDatabase.LoadAssetAtPath<Mesh>(path);
            if (existing != null)
            {
                EditorUtility.CopySerialized(mesh, existing);
                EditorUtility.SetDirty(existing);
            }
            else
            {
                AssetDatabase.CreateAsset(mesh, path);
            }
        }

        // =========================================================================================
        // MESH BUILDER PRIMITIVE UTILITIES
        // =========================================================================================

        public class MeshBuilder
        {
            private readonly List<Vector3> _vertices = new List<Vector3>();
            private readonly List<Vector3> _normals = new List<Vector3>();
            private readonly List<Vector2> _uvs = new List<Vector2>();
            private readonly List<int> _triangles = new List<int>();

            public static Vector2 GetPaletteUV(CartPaletteColor color)
            {
                int index = (int)color;
                int col = index % 4;
                int row = index / 4;
                float u = (col + 0.5f) / 4.0f;
                float v = (row + 0.5f) / 4.0f;
                return new Vector2(u, v);
            }

            public void AddTriangle(Vector3 v0, Vector3 v1, Vector3 v2, CartPaletteColor color)
            {
                Vector3 normal = Vector3.Cross(v1 - v0, v2 - v0).normalized;
                Vector2 uv = GetPaletteUV(color);

                int start = _vertices.Count;
                _vertices.Add(v0);
                _vertices.Add(v1);
                _vertices.Add(v2);

                _normals.Add(normal);
                _normals.Add(normal);
                _normals.Add(normal);

                _uvs.Add(uv);
                _uvs.Add(uv);
                _uvs.Add(uv);

                _triangles.Add(start);
                _triangles.Add(start + 1);
                _triangles.Add(start + 2);
            }

            public void AddQuad(Vector3 bl, Vector3 tl, Vector3 tr, Vector3 br, CartPaletteColor color)
            {
                AddTriangle(bl, tl, tr, color);
                AddTriangle(bl, tr, br, color);
            }

            public void AddBox(Vector3 center, Vector3 size, CartPaletteColor color)
            {
                Vector3 h = size * 0.5f;
                Vector3 min = center - h;
                Vector3 max = center + h;

                // Front (+Z)
                AddQuad(new Vector3(min.x, min.y, max.z), new Vector3(min.x, max.y, max.z), new Vector3(max.x, max.y, max.z), new Vector3(max.x, min.y, max.z), color);
                // Back (-Z)
                AddQuad(new Vector3(max.x, min.y, min.z), new Vector3(max.x, max.y, min.z), new Vector3(min.x, max.y, min.z), new Vector3(min.x, min.y, min.z), color);
                // Right (+X)
                AddQuad(new Vector3(max.x, min.y, max.z), new Vector3(max.x, max.y, max.z), new Vector3(max.x, max.y, min.z), new Vector3(max.x, min.y, min.z), color);
                // Left (-X)
                AddQuad(new Vector3(min.x, min.y, min.z), new Vector3(min.x, max.y, min.z), new Vector3(min.x, max.y, max.z), new Vector3(min.x, min.y, max.z), color);
                // Top (+Y)
                AddQuad(new Vector3(min.x, max.y, max.z), new Vector3(min.x, max.y, min.z), new Vector3(max.x, max.y, min.z), new Vector3(max.x, max.y, max.z), color);
                // Bottom (-Y)
                AddQuad(new Vector3(min.x, min.y, min.z), new Vector3(min.x, min.y, max.z), new Vector3(max.x, min.y, max.z), new Vector3(max.x, min.y, min.z), color);
            }

            public void AddOrientedBox(Vector3 center, Vector3 size, Quaternion rot, CartPaletteColor color)
            {
                Vector3 h = size * 0.5f;
                Vector3[] corners = new Vector3[8];
                int idx = 0;
                for (int x = -1; x <= 1; x += 2)
                    for (int y = -1; y <= 1; y += 2)
                        for (int z = -1; z <= 1; z += 2)
                        {
                            Vector3 p = new Vector3(x * h.x, y * h.y, z * h.z);
                            corners[idx++] = center + (rot * p);
                        }

                // Front (+Z): corners with z=1 (indices 1, 3, 5, 7)
                AddQuad(corners[1], corners[3], corners[7], corners[5], color);
                // Back (-Z): corners with z=-1 (indices 0, 2, 4, 6)
                AddQuad(corners[4], corners[6], corners[2], corners[0], color);
                // Right (+X): corners with x=1 (indices 4, 5, 6, 7)
                AddQuad(corners[5], corners[7], corners[6], corners[4], color);
                // Left (-X): corners with x=-1 (indices 0, 1, 2, 3)
                AddQuad(corners[0], corners[2], corners[3], corners[1], color);
                // Top (+Y): corners with y=1 (indices 2, 3, 6, 7)
                AddQuad(corners[3], corners[2], corners[6], corners[7], color);
                // Bottom (-Y): corners with y=-1 (indices 0, 1, 4, 5)
                AddQuad(corners[0], corners[1], corners[5], corners[4], color);
            }

            public void AddCylinder(Vector3 start, Vector3 end, float radius, int segments, CartPaletteColor sideColor, CartPaletteColor capColor)
            {
                Vector3 dir = (end - start).normalized;
                Vector3 up = Mathf.Abs(dir.y) < 0.99f ? Vector3.up : Vector3.forward;
                Vector3 right = Vector3.Cross(dir, up).normalized;
                Vector3 forward = Vector3.Cross(right, dir).normalized;

                Vector3[] basePts = new Vector3[segments];
                Vector3[] topPts = new Vector3[segments];

                for (int i = 0; i < segments; i++)
                {
                    float angle = (i * Mathf.PI * 2.0f) / segments;
                    Vector3 offset = (right * Mathf.Cos(angle) + forward * Mathf.Sin(angle)) * radius;
                    basePts[i] = start + offset;
                    topPts[i] = end + offset;
                }

                // Sides
                for (int i = 0; i < segments; i++)
                {
                    int next = (i + 1) % segments;
                    AddQuad(basePts[i], topPts[i], topPts[next], basePts[next], sideColor);
                }

                // Base cap (facing away from dir)
                for (int i = 1; i < segments - 1; i++)
                {
                    AddTriangle(basePts[0], basePts[i + 1], basePts[i], capColor);
                }

                // Top cap (facing dir)
                for (int i = 1; i < segments - 1; i++)
                {
                    AddTriangle(topPts[0], topPts[i], topPts[i + 1], capColor);
                }
            }

            public void AddTrapezoidBox(Vector3 center, Vector3 bottomSize, Vector3 topSize, CartPaletteColor bottomColor, CartPaletteColor sideColor, CartPaletteColor topColor)
            {
                Vector3 hb = bottomSize * 0.5f;
                Vector3 ht = topSize * 0.5f;
                float yBot = center.y - hb.y;
                float yTop = center.y + ht.y;

                Vector3 b_bl = new Vector3(center.x - hb.x, yBot, center.z - hb.z);
                Vector3 b_br = new Vector3(center.x + hb.x, yBot, center.z - hb.z);
                Vector3 b_tr = new Vector3(center.x + hb.x, yBot, center.z + hb.z);
                Vector3 b_tl = new Vector3(center.x - hb.x, yBot, center.z + hb.z);

                Vector3 t_bl = new Vector3(center.x - ht.x, yTop, center.z - ht.z);
                Vector3 t_br = new Vector3(center.x + ht.x, yTop, center.z - ht.z);
                Vector3 t_tr = new Vector3(center.x + ht.x, yTop, center.z + ht.z);
                Vector3 t_tl = new Vector3(center.x - ht.x, yTop, center.z + ht.z);

                // Bottom (-Y)
                AddQuad(b_bl, b_tl, b_tr, b_br, bottomColor);
                // Top (+Y)
                AddQuad(t_bl, t_br, t_tr, t_tl, topColor);
                // Front (+Z)
                AddQuad(b_tl, t_tl, t_tr, b_tr, sideColor);
                // Back (-Z)
                AddQuad(b_br, t_br, t_bl, b_bl, sideColor);
                // Right (+X)
                AddQuad(b_tr, t_tr, t_br, b_br, sideColor);
                // Left (-X)
                AddQuad(b_bl, t_bl, t_tl, b_tl, sideColor);
            }

            public Mesh Build(string name)
            {
                Mesh mesh = new Mesh();
                mesh.name = name;
                mesh.SetVertices(_vertices);
                mesh.SetNormals(_normals);
                mesh.SetUVs(0, _uvs);
                mesh.SetTriangles(_triangles, 0);
                mesh.RecalculateNormals();
                mesh.RecalculateBounds();
                return mesh;
            }
        }

        // =========================================================================================
        // PROCEDURAL MESH GENERATORS: CART BODY & WHEEL
        // =========================================================================================

        public static Mesh BuildCartBodyMesh()
        {
            var mb = new MeshBuilder();

            // 1. CHASSIS / UNDERCARRIAGE FRAME (SteelChassis / SteelHighlight)
            // Two longitudinal tubular beams running from z = -0.34 to z = +0.86 at x = +-0.38, y = 0.18
            mb.AddCylinder(new Vector3(-0.38f, 0.18f, -0.34f), new Vector3(-0.38f, 0.18f, 0.86f), 0.040f, 6, CartPaletteColor.SteelChassis, CartPaletteColor.SteelHighlight);
            mb.AddCylinder(new Vector3( 0.38f, 0.18f, -0.34f), new Vector3( 0.38f, 0.18f, 0.86f), 0.040f, 6, CartPaletteColor.SteelChassis, CartPaletteColor.SteelHighlight);

            // Front and rear transverse chassis cross-members connecting left and right beams
            mb.AddCylinder(new Vector3(-0.38f, 0.18f, 0.75f), new Vector3(0.38f, 0.18f, 0.75f), 0.035f, 6, CartPaletteColor.SteelChassis, CartPaletteColor.SteelHighlight);
            mb.AddCylinder(new Vector3(-0.38f, 0.18f, -0.25f), new Vector3(0.38f, 0.18f, -0.25f), 0.035f, 6, CartPaletteColor.SteelChassis, CartPaletteColor.SteelHighlight);

            // 4 Axle stub shafts protruding to the wheel hubs (from x = +-0.38 to x = +-0.55)
            // Front axles at z = 0.75
            mb.AddCylinder(new Vector3(-0.38f, 0.18f, 0.75f), new Vector3(-0.54f, 0.18f, 0.75f), 0.028f, 6, CartPaletteColor.SteelChassis, CartPaletteColor.SteelChassis);
            mb.AddCylinder(new Vector3( 0.38f, 0.18f, 0.75f), new Vector3( 0.54f, 0.18f, 0.75f), 0.028f, 6, CartPaletteColor.SteelChassis, CartPaletteColor.SteelChassis);
            // Rear axles at z = -0.25
            mb.AddCylinder(new Vector3(-0.38f, 0.18f, -0.25f), new Vector3(-0.54f, 0.18f, -0.25f), 0.028f, 6, CartPaletteColor.SteelChassis, CartPaletteColor.SteelChassis);
            mb.AddCylinder(new Vector3( 0.38f, 0.18f, -0.25f), new Vector3( 0.54f, 0.18f, -0.25f), 0.028f, 6, CartPaletteColor.SteelChassis, CartPaletteColor.SteelChassis);

            // Heavy-duty front bumper (SafetyOrange with OrangeHighlight end caps and CleanWhite reflector)
            mb.AddBox(new Vector3(0f, 0.22f, 0.91f), new Vector3(1.00f, 0.10f, 0.08f), CartPaletteColor.SafetyOrange);
            mb.AddBox(new Vector3(-0.51f, 0.22f, 0.90f), new Vector3(0.06f, 0.12f, 0.10f), CartPaletteColor.OrangeHighlight);
            mb.AddBox(new Vector3( 0.51f, 0.22f, 0.90f), new Vector3(0.06f, 0.12f, 0.10f), CartPaletteColor.OrangeHighlight);
            mb.AddBox(new Vector3(0f, 0.22f, 0.955f), new Vector3(0.20f, 0.05f, 0.02f), CartPaletteColor.CleanWhite);

            // Rear protective bumper bar and corner buffers
            mb.AddBox(new Vector3(0f, 0.22f, -0.37f), new Vector3(0.96f, 0.08f, 0.06f), CartPaletteColor.SteelChassis);
            mb.AddBox(new Vector3(-0.48f, 0.22f, -0.37f), new Vector3(0.08f, 0.10f, 0.08f), CartPaletteColor.WarmAmber);
            mb.AddBox(new Vector3( 0.48f, 0.22f, -0.37f), new Vector3(0.08f, 0.10f, 0.08f), CartPaletteColor.WarmAmber);

            // 2. CART BED & BODY TUB (Cheerful Skyline Teal, TealHighlight, CleanWhite, TealBedFloor)
            // Underbody pan (tapered bevelled transition from chassis to bed)
            mb.AddTrapezoidBox(new Vector3(0f, 0.27f, 0.25f), new Vector3(0.96f, 0.04f, 1.16f), new Vector3(1.06f, 0.04f, 1.26f), CartPaletteColor.TealDark, CartPaletteColor.TealDark, CartPaletteColor.TealDark);

            // Bed interior floor (at Y = 0.355m, perfectly aligned with cargo root contract at 0.37m)
            mb.AddBox(new Vector3(0f, 0.355f, 0.25f), new Vector3(0.90f, 0.02f, 1.14f), CartPaletteColor.TealBedFloor);

            // Left side outer wall: x in [-0.55, -0.45]
            mb.AddBox(new Vector3(-0.50f, 0.44f, 0.25f), new Vector3(0.08f, 0.20f, 1.24f), CartPaletteColor.TealPrimary);
            // Left crisp white utility stripe
            mb.AddBox(new Vector3(-0.545f, 0.44f, 0.25f), new Vector3(0.015f, 0.06f, 1.10f), CartPaletteColor.CleanWhite);
            // Left chunky rounded top rail cap (TealHighlight)
            mb.AddBox(new Vector3(-0.50f, 0.56f, 0.25f), new Vector3(0.10f, 0.04f, 1.26f), CartPaletteColor.TealHighlight);
            // Left corner guard blocks (SafetyOrange)
            mb.AddBox(new Vector3(-0.52f, 0.44f,  0.86f), new Vector3(0.06f, 0.22f, 0.06f), CartPaletteColor.SafetyOrange);
            mb.AddBox(new Vector3(-0.52f, 0.44f, -0.36f), new Vector3(0.06f, 0.22f, 0.06f), CartPaletteColor.SafetyOrange);

            // Right side outer wall: x in [0.45, 0.55]
            mb.AddBox(new Vector3(0.50f, 0.44f, 0.25f), new Vector3(0.08f, 0.20f, 1.24f), CartPaletteColor.TealPrimary);
            // Right crisp white utility stripe
            mb.AddBox(new Vector3(0.545f, 0.44f, 0.25f), new Vector3(0.015f, 0.06f, 1.10f), CartPaletteColor.CleanWhite);
            // Right chunky rounded top rail cap (TealHighlight)
            mb.AddBox(new Vector3(0.50f, 0.56f, 0.25f), new Vector3(0.10f, 0.04f, 1.26f), CartPaletteColor.TealHighlight);
            // Right corner guard blocks (SafetyOrange)
            mb.AddBox(new Vector3(0.52f, 0.44f,  0.86f), new Vector3(0.06f, 0.22f, 0.06f), CartPaletteColor.SafetyOrange);
            mb.AddBox(new Vector3(0.52f, 0.44f, -0.36f), new Vector3(0.06f, 0.22f, 0.06f), CartPaletteColor.SafetyOrange);

            // Front wall: z in [0.83, 0.91]
            mb.AddBox(new Vector3(0f, 0.44f, 0.86f), new Vector3(0.92f, 0.20f, 0.08f), CartPaletteColor.TealPrimary);
            mb.AddBox(new Vector3(0f, 0.56f, 0.86f), new Vector3(0.96f, 0.04f, 0.10f), CartPaletteColor.TealHighlight);
            // Front golden Skyline emblem badge
            mb.AddBox(new Vector3(0f, 0.44f, 0.905f), new Vector3(0.16f, 0.10f, 0.02f), CartPaletteColor.BrightGold);

            // Rear wall: z in [-0.40, -0.32]
            mb.AddBox(new Vector3(0f, 0.44f, -0.36f), new Vector3(0.92f, 0.20f, 0.08f), CartPaletteColor.TealPrimary);
            mb.AddBox(new Vector3(0f, 0.56f, -0.36f), new Vector3(0.96f, 0.04f, 0.10f), CartPaletteColor.TealHighlight);

            // 3. PUSH HANDLE ASSEMBLY (HandleBarMetal, SafetyOrange, OrangeHighlight)
            // Two sturdy tubular risers extending from rear bed frame up to the handle bar
            // Lower mounting brackets (SteelChassis)
            mb.AddBox(new Vector3(-0.34f, 0.46f, -0.35f), new Vector3(0.07f, 0.08f, 0.07f), CartPaletteColor.SteelChassis);
            mb.AddBox(new Vector3( 0.34f, 0.46f, -0.35f), new Vector3(0.07f, 0.08f, 0.07f), CartPaletteColor.SteelChassis);
            // Angled risers from (x, 0.48, -0.35) to (x, 0.88, -0.40)
            mb.AddCylinder(new Vector3(-0.34f, 0.48f, -0.35f), new Vector3(-0.34f, 0.88f, -0.40f), 0.024f, 6, CartPaletteColor.HandleBarMetal, CartPaletteColor.HandleBarMetal);
            mb.AddCylinder(new Vector3( 0.34f, 0.48f, -0.35f), new Vector3( 0.34f, 0.88f, -0.40f), 0.024f, 6, CartPaletteColor.HandleBarMetal, CartPaletteColor.HandleBarMetal);

            // Horizontal push handle crossbar at Y = 0.88m, Z = -0.40m spanning x in [-0.36, +0.36] (width = 0.72m)
            mb.AddCylinder(new Vector3(-0.36f, 0.88f, -0.40f), new Vector3(0.36f, 0.88f, -0.40f), 0.024f, 6, CartPaletteColor.HandleBarMetal, CartPaletteColor.HandleBarMetal);
            // Orange rounded end-caps on the handle bar
            mb.AddBox(new Vector3(-0.365f, 0.88f, -0.40f), new Vector3(0.02f, 0.06f, 0.06f), CartPaletteColor.SafetyOrange);
            mb.AddBox(new Vector3( 0.365f, 0.88f, -0.40f), new Vector3(0.02f, 0.06f, 0.06f), CartPaletteColor.SafetyOrange);

            // Molded ergonomic grip sleeves with tactile ribs (SafetyOrange & OrangeHighlight)
            // Left grip sleeve: centered at x = +0.17m (spanning from +0.09m to +0.25m, width = 0.16m)
            mb.AddCylinder(new Vector3(0.09f, 0.88f, -0.40f), new Vector3(0.25f, 0.88f, -0.40f), 0.034f, 6, CartPaletteColor.SafetyOrange, CartPaletteColor.SafetyOrange);
            // Raised tactile grip rings at x = 0.13, 0.17, 0.21
            mb.AddCylinder(new Vector3(0.125f, 0.88f, -0.40f), new Vector3(0.135f, 0.88f, -0.40f), 0.037f, 6, CartPaletteColor.OrangeHighlight, CartPaletteColor.OrangeHighlight);
            mb.AddCylinder(new Vector3(0.165f, 0.88f, -0.40f), new Vector3(0.175f, 0.88f, -0.40f), 0.037f, 6, CartPaletteColor.OrangeHighlight, CartPaletteColor.OrangeHighlight);
            mb.AddCylinder(new Vector3(0.205f, 0.88f, -0.40f), new Vector3(0.215f, 0.88f, -0.40f), 0.037f, 6, CartPaletteColor.OrangeHighlight, CartPaletteColor.OrangeHighlight);

            // Right grip sleeve: centered at x = -0.17m (spanning from -0.25m to -0.09m, width = 0.16m)
            mb.AddCylinder(new Vector3(-0.25f, 0.88f, -0.40f), new Vector3(-0.09f, 0.88f, -0.40f), 0.034f, 6, CartPaletteColor.SafetyOrange, CartPaletteColor.SafetyOrange);
            // Raised tactile grip rings at x = -0.21, -0.17, -0.13
            mb.AddCylinder(new Vector3(-0.215f, 0.88f, -0.40f), new Vector3(-0.205f, 0.88f, -0.40f), 0.037f, 6, CartPaletteColor.OrangeHighlight, CartPaletteColor.OrangeHighlight);
            mb.AddCylinder(new Vector3(-0.175f, 0.88f, -0.40f), new Vector3(-0.165f, 0.88f, -0.40f), 0.037f, 6, CartPaletteColor.OrangeHighlight, CartPaletteColor.OrangeHighlight);
            mb.AddCylinder(new Vector3(-0.135f, 0.88f, -0.40f), new Vector3(-0.125f, 0.88f, -0.40f), 0.037f, 6, CartPaletteColor.OrangeHighlight, CartPaletteColor.OrangeHighlight);

            return mb.Build("Mesh_Cart_Body");
        }

        public static Mesh BuildCartWheelMesh()
        {
            var mb = new MeshBuilder();

            // Wheel centered at local origin (0, 0, 0).
            // Axle runs along X-axis. Outer face is at +X (x = +0.07m), Inner face is at -X (x = -0.07m).
            // Rolling forward (+Z) rotates around local X-axis.
            // Radius = 0.18m (diameter = 0.36m, exactly matching 0.18m axle height to touch ground at Y = 0.00m).
            // Total width = 0.14m.

            int segments = 8; // Octagonal chunky toy wheel (optimized for mobile budget)

            // 1. TIRE PROFILE
            // Main outer tread band from x = -0.045 to x = +0.045, radius 0.18m
            mb.AddCylinder(new Vector3(-0.045f, 0f, 0f), new Vector3(0.045f, 0f, 0f), 0.180f, segments, CartPaletteColor.TireRubberDark, CartPaletteColor.TireRubberDark);

            // Outer shoulder bevel ring: from x = 0.045 (r=0.18m) to x = 0.068 (r=0.150m)
            Vector3[] outTread = new Vector3[segments];
            Vector3[] outLip = new Vector3[segments];
            Vector3[] inTread = new Vector3[segments];
            Vector3[] inLip = new Vector3[segments];

            for (int i = 0; i < segments; i++)
            {
                float a = (i * Mathf.PI * 2.0f) / segments;
                float cos = Mathf.Cos(a);
                float sin = Mathf.Sin(a);

                outTread[i] = new Vector3(0.045f, cos * 0.180f, sin * 0.180f);
                outLip[i]   = new Vector3(0.068f, cos * 0.150f, sin * 0.150f);

                inTread[i]  = new Vector3(-0.045f, cos * 0.180f, sin * 0.180f);
                inLip[i]    = new Vector3(-0.068f, cos * 0.150f, sin * 0.150f);
            }

            for (int i = 0; i < segments; i++)
            {
                int next = (i + 1) % segments;
                // Outer chamfered shoulder
                mb.AddQuad(outTread[i], outLip[i], outLip[next], outTread[next], CartPaletteColor.TireRubberTread);
                // Inner chamfered shoulder
                mb.AddQuad(inLip[i], inTread[i], inTread[next], inLip[next], CartPaletteColor.TireRubberTread);
            }

            // 2. INNER WHEEL FACE (facing inward toward chassis at x = -0.068)
            for (int i = 1; i < segments - 1; i++)
            {
                mb.AddTriangle(inLip[0], inLip[i + 1], inLip[i], CartPaletteColor.TireRubberDark);
            }
            // Inset axle mounting collar on back of wheel
            mb.AddCylinder(new Vector3(-0.075f, 0f, 0f), new Vector3(-0.068f, 0f, 0f), 0.045f, 6, CartPaletteColor.SteelChassis, CartPaletteColor.SteelChassis);

            // 3. OUTER WHEEL RIM & 4-SPOKE MAG DESIGN (facing outward at +X)
            // Recessed rim well cavity: cylinder from x = 0.035 to x = 0.068, radius 0.135m
            mb.AddCylinder(new Vector3(0.035f, 0f, 0f), new Vector3(0.068f, 0f, 0f), 0.135f, segments, CartPaletteColor.WheelRimShadow, CartPaletteColor.WheelRimShadow);

            // Bright white enamel rim lip ring at x = 0.068, between r = 0.135 and r = 0.150
            for (int i = 0; i < segments; i++)
            {
                int next = (i + 1) % segments;
                float a0 = (i * Mathf.PI * 2.0f) / segments;
                float a1 = (next * Mathf.PI * 2.0f) / segments;
                Vector3 p0_inner = new Vector3(0.068f, Mathf.Cos(a0) * 0.135f, Mathf.Sin(a0) * 0.135f);
                Vector3 p1_inner = new Vector3(0.068f, Mathf.Cos(a1) * 0.135f, Mathf.Sin(a1) * 0.135f);
                Vector3 p0_outer = outLip[i];
                Vector3 p1_outer = outLip[next];
                mb.AddQuad(p0_inner, p0_outer, p1_outer, p1_inner, CartPaletteColor.WheelRimEnamel);
            }

            // Center hub boss: cylinder along X from x = 0.038 to x = 0.072, radius 0.042m
            mb.AddCylinder(new Vector3(0.038f, 0f, 0f), new Vector3(0.072f, 0f, 0f), 0.042f, 6, CartPaletteColor.WheelRimEnamel, CartPaletteColor.WheelRimEnamel);

            // 4 Chunky Mag Spokes connecting center hub (r = 0.042) to rim (r = 0.135)
            int spokeCount = 4;
            for (int s = 0; s < spokeCount; s++)
            {
                float spokeAngle = (s * 360.0f) / spokeCount;
                Quaternion rot = Quaternion.Euler(spokeAngle, 0f, 0f);
                // Center of spoke is at y = (0.040 + 0.135) / 2 = 0.0875
                Vector3 spokeCenter = rot * new Vector3(0.055f, 0.088f, 0f);
                Vector3 spokeSize = new Vector3(0.024f, 0.085f, 0.028f);
                mb.AddOrientedBox(spokeCenter, spokeSize, rot, CartPaletteColor.WheelRimEnamel);
            }

            // Center golden domed hubcap badge (protruding slightly at x = 0.072 to 0.078, radius 0.028m)
            mb.AddCylinder(new Vector3(0.070f, 0f, 0f), new Vector3(0.078f, 0f, 0f), 0.028f, 6, CartPaletteColor.BrightGold, CartPaletteColor.BrightGold);

            return mb.Build("Mesh_Cart_Wheel");
        }

        // =========================================================================================
        // PREFAB CONSTRUCTION
        // =========================================================================================

        public static GameObject BuildCartPrefab(Mesh bodyMesh, Mesh wheelMesh, Material sharedMat)
        {
            GameObject root = new GameObject("Cart");

            // 1. CartBody child
            GameObject bodyGo = new GameObject("CartBody");
            bodyGo.transform.SetParent(root.transform, false);
            bodyGo.transform.localPosition = Vector3.zero;
            bodyGo.transform.localRotation = Quaternion.identity;
            var mfBody = bodyGo.AddComponent<MeshFilter>();
            mfBody.sharedMesh = bodyMesh;
            var mrBody = bodyGo.AddComponent<MeshRenderer>();
            mrBody.sharedMaterial = sharedMat;

            // 2. Four separate wheel children with axle pivots
            // Centered at wheel axle positions:
            // FL: (-0.57, 0.18,  0.75), outer face pointed to -X (rot Y = 180)
            // FR: ( 0.57, 0.18,  0.75), outer face pointed to +X (rot Identity)
            // RL: (-0.57, 0.18, -0.25), outer face pointed to -X (rot Y = 180)
            // RR: ( 0.57, 0.18, -0.25), outer face pointed to +X (rot Identity)
            var wheelConfigs = new (string name, Vector3 pos, Quaternion rot)[]
            {
                ("Wheel_FL", new Vector3(-0.57f, 0.18f,  0.75f), Quaternion.Euler(0f, 180f, 0f)),
                ("Wheel_FR", new Vector3( 0.57f, 0.18f,  0.75f), Quaternion.identity),
                ("Wheel_RL", new Vector3(-0.57f, 0.18f, -0.25f), Quaternion.Euler(0f, 180f, 0f)),
                ("Wheel_RR", new Vector3( 0.57f, 0.18f, -0.25f), Quaternion.identity),
            };

            foreach (var wc in wheelConfigs)
            {
                GameObject wGo = new GameObject(wc.name);
                wGo.transform.SetParent(root.transform, false);
                wGo.transform.localPosition = wc.pos;
                wGo.transform.localRotation = wc.rot;
                var mfW = wGo.AddComponent<MeshFilter>();
                mfW.sharedMesh = wheelMesh;
                var mrW = wGo.AddComponent<MeshRenderer>();
                mrW.sharedMaterial = sharedMat;
            }

            // 3. Named attachment transforms
            GameObject gripLeft = new GameObject("HandleGripLeft");
            gripLeft.transform.SetParent(root.transform, false);
            gripLeft.transform.localPosition = new Vector3(0.17f, 0.88f, -0.40f);
            gripLeft.transform.localRotation = Quaternion.identity;

            GameObject gripRight = new GameObject("HandleGripRight");
            gripRight.transform.SetParent(root.transform, false);
            gripRight.transform.localPosition = new Vector3(-0.17f, 0.88f, -0.40f);
            gripRight.transform.localRotation = Quaternion.identity;

            GameObject bedAnchor = new GameObject("CargoBedAnchor");
            bedAnchor.transform.SetParent(root.transform, false);
            bedAnchor.transform.localPosition = new Vector3(0.00f, 0.37f, 0.25f);
            bedAnchor.transform.localRotation = Quaternion.identity;

            // Also provide LeftHandSocket and RightHandSocket compatibility aliases
            GameObject socketLeft = new GameObject("LeftHandSocket");
            socketLeft.transform.SetParent(root.transform, false);
            socketLeft.transform.localPosition = new Vector3(0.17f, 0.88f, -0.40f);
            socketLeft.transform.localRotation = Quaternion.identity;

            GameObject socketRight = new GameObject("RightHandSocket");
            socketRight.transform.SetParent(root.transform, false);
            socketRight.transform.localPosition = new Vector3(-0.17f, 0.88f, -0.40f);
            socketRight.transform.localRotation = Quaternion.identity;

            // Ensure 0 Colliders, 0 Rigidbodies, 0 MonoBehaviours
            var colliders = root.GetComponentsInChildren<Collider>();
            foreach (var c in colliders) UnityEngine.Object.DestroyImmediate(c);
            var rbs = root.GetComponentsInChildren<Rigidbody>();
            foreach (var rb in rbs) UnityEngine.Object.DestroyImmediate(rb);
            var mbs = root.GetComponentsInChildren<MonoBehaviour>();
            foreach (var mbComp in mbs) UnityEngine.Object.DestroyImmediate(mbComp);

            string prefabPath = CartPrefabPath;
            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(root, prefabPath);
            UnityEngine.Object.DestroyImmediate(root);
            return prefab;
        }

        // =========================================================================================
        // DEDICATED PREVIEW SCENE
        // =========================================================================================

        public static void CreatePreviewScene(GameObject cartPrefab, Material sharedMat, Material neutralPedestalMat)
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            // Lighting: Directional Sun
            GameObject sunGo = new GameObject("Directional Light");
            var sun = sunGo.AddComponent<Light>();
            sun.type = LightType.Directional;
            sun.color = new Color(1.0f, 0.97f, 0.92f);
            sun.intensity = 1.25f;
            sun.shadows = LightShadows.Soft;
            sunGo.transform.rotation = Quaternion.Euler(46f, -32f, 0f);

            // Studio Neutral Floor Platform
            GameObject floor = GameObject.CreatePrimitive(PrimitiveType.Cube);
            floor.name = "Studio_Floor";
            floor.transform.position = new Vector3(0f, -0.10f, 4.5f);
            floor.transform.localScale = new Vector3(28.0f, 0.20f, 24.0f);
            floor.GetComponent<MeshRenderer>().sharedMaterial = neutralPedestalMat;
            UnityEngine.Object.DestroyImmediate(floor.GetComponent<BoxCollider>());

            // SHOWCASE 1: HERO CART VISUAL (Turntable Pedestal at (0, 0, 0))
            GameObject p1 = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            p1.name = "Pedestal_HeroCart";
            p1.transform.position = new Vector3(0f, 0.025f, 0f);
            p1.transform.localScale = new Vector3(2.6f, 0.05f, 2.6f);
            p1.GetComponent<MeshRenderer>().sharedMaterial = neutralPedestalMat;
            UnityEngine.Object.DestroyImmediate(p1.GetComponent<Collider>());

            GameObject heroCart = (GameObject)PrefabUtility.InstantiatePrefab(cartPrefab);
            heroCart.name = "Hero_Cart";
            heroCart.transform.position = new Vector3(0f, 0.05f, 0f);
            heroCart.transform.rotation = Quaternion.identity;

            // SHOWCASE 2: LOADED CART WITH WORKER (at (5.5, 0, 4.0))
            GameObject p2 = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            p2.name = "Pedestal_WorkerLoadedCart";
            p2.transform.position = new Vector3(5.5f, 0.025f, 4.0f);
            p2.transform.localScale = new Vector3(3.2f, 0.05f, 3.2f);
            p2.GetComponent<MeshRenderer>().sharedMaterial = neutralPedestalMat;
            UnityEngine.Object.DestroyImmediate(p2.GetComponent<Collider>());

            GameObject loadedCart = (GameObject)PrefabUtility.InstantiatePrefab(cartPrefab);
            loadedCart.name = "Loaded_Cart";
            loadedCart.transform.position = new Vector3(5.5f, 0.05f, 4.0f);
            loadedCart.transform.rotation = Quaternion.identity;

            // Add representative cargo: 12 stacked crates (6 Wood, 6 Metal) using InventoryStackPresenter layout
            Transform cargoRoot = loadedCart.transform.Find("CargoBedAnchor");
            if (cargoRoot != null)
            {
                MaterialPropertyBlock woodProp = new MaterialPropertyBlock();
                woodProp.SetColor("_BaseColor", new Color(0.75f, 0.39f, 0.14f));
                MaterialPropertyBlock metalProp = new MaterialPropertyBlock();
                metalProp.SetColor("_BaseColor", new Color(0.56f, 0.75f, 0.86f));

                for (int slot = 0; slot < 12; slot++)
                {
                    GameObject crate = GameObject.CreatePrimitive(PrimitiveType.Cube);
                    crate.name = $"Cargo_{slot}_" + (slot < 6 ? "Wood" : "Metal");
                    crate.transform.SetParent(cargoRoot, false);
                    Vector3 cargoLocal = new Vector3((slot % 3 - 1) * 0.27f, 0.06f + (slot / 9) * 0.12f, ((slot / 3) % 3 - 1) * 0.33f);
                    crate.transform.localPosition = cargoLocal;
                    crate.transform.localScale = new Vector3(0.24f, 0.12f, 0.29f);
                    UnityEngine.Object.DestroyImmediate(crate.GetComponent<Collider>());

                    var mr = crate.GetComponent<MeshRenderer>();
                    mr.sharedMaterial = neutralPedestalMat;
                    mr.SetPropertyBlock(slot < 6 ? woodProp : metalProp);
                }
            }

            // Instantiate Worker from existing Worker.prefab at (5.5, 0.05, 4.0 - 0.55)
            string workerPrefabPath = "Assets/Games/ScrapToSkyline/Content/Art/Worker/Worker.prefab";
            GameObject workerPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(workerPrefabPath);
            if (workerPrefab != null)
            {
                GameObject workerInst = (GameObject)PrefabUtility.InstantiatePrefab(workerPrefab);
                workerInst.name = "Worker_Pushing";
                workerInst.transform.position = new Vector3(5.5f, 0.05f, 3.45f);
                workerInst.transform.rotation = Quaternion.identity;

                // Sample Push Idle clip to pose worker holding handles
                string idleClipPath = "Assets/Games/ScrapToSkyline/Content/Art/Worker/Animations/A_Worker_PushIdle.anim";
                AnimationClip pushClip = AssetDatabase.LoadAssetAtPath<AnimationClip>(idleClipPath);
                if (pushClip != null)
                {
                    pushClip.SampleAnimation(workerInst, 0.25f);
                }
            }

            // SHOWCASE 3: MODULAR / EXPLODED COMPONENTS (at (-5.5, 0, 4.0))
            GameObject p3 = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            p3.name = "Pedestal_Exploded";
            p3.transform.position = new Vector3(-5.5f, 0.025f, 4.0f);
            p3.transform.localScale = new Vector3(3.4f, 0.05f, 3.4f);
            p3.GetComponent<MeshRenderer>().sharedMaterial = neutralPedestalMat;
            UnityEngine.Object.DestroyImmediate(p3.GetComponent<Collider>());

            GameObject explodedCart = (GameObject)PrefabUtility.InstantiatePrefab(cartPrefab);
            explodedCart.name = "Exploded_Cart";
            explodedCart.transform.position = new Vector3(-5.5f, 0.05f, 4.0f);

            // Separate body and wheels to show axle modularity
            Transform expBody = explodedCart.transform.Find("CartBody");
            if (expBody != null) expBody.localPosition = new Vector3(0f, 0.35f, 0f);

            Transform expFL = explodedCart.transform.Find("Wheel_FL");
            if (expFL != null) expFL.localPosition = new Vector3(-0.95f, 0.18f, 0.75f);
            Transform expFR = explodedCart.transform.Find("Wheel_FR");
            if (expFR != null) expFR.localPosition = new Vector3( 0.95f, 0.18f, 0.75f);
            Transform expRL = explodedCart.transform.Find("Wheel_RL");
            if (expRL != null) expRL.localPosition = new Vector3(-0.95f, 0.18f, -0.25f);
            Transform expRR = explodedCart.transform.Find("Wheel_RR");
            if (expRR != null) expRR.localPosition = new Vector3( 0.95f, 0.18f, -0.25f);

            // Add axle guide lines in exploded view
            CreateAxleLine(explodedCart.transform, new Vector3(-0.95f, 0.18f, 0.75f), new Vector3(0.95f, 0.18f, 0.75f), neutralPedestalMat);
            CreateAxleLine(explodedCart.transform, new Vector3(-0.95f, 0.18f, -0.25f), new Vector3(0.95f, 0.18f, -0.25f), neutralPedestalMat);

            // SHOWCASE 4: BEFORE / AFTER COMPARISON (at (0, 0, 8.5))
            // Left: Old Greybox Cart Box
            GameObject oldCart = new GameObject("OldGreybox_Cart");
            oldCart.transform.position = new Vector3(-1.4f, 0.05f, 8.5f);
            GameObject oldBox = GameObject.CreatePrimitive(PrimitiveType.Cube);
            oldBox.name = "Old_CartProxy";
            oldBox.transform.SetParent(oldCart.transform, false);
            oldBox.transform.localPosition = new Vector3(0f, 0.45f, 0.25f);
            oldBox.transform.localScale = new Vector3(1.1f, 0.6f, 1.3f);
            UnityEngine.Object.DestroyImmediate(oldBox.GetComponent<Collider>());
            // Primitive wheels on old cart
            var oldWheelPositions = new[]
            {
                new Vector3(-0.57f, 0.18f,  0.75f),
                new Vector3( 0.57f, 0.18f,  0.75f),
                new Vector3(-0.57f, 0.18f, -0.25f),
                new Vector3( 0.57f, 0.18f, -0.25f)
            };
            foreach (var owp in oldWheelPositions)
            {
                var ow = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                ow.name = "Old_WheelProxy";
                ow.transform.SetParent(oldCart.transform, false);
                ow.transform.localPosition = owp;
                ow.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
                ow.transform.localScale = new Vector3(0.36f, 0.07f, 0.36f);
                UnityEngine.Object.DestroyImmediate(ow.GetComponent<Collider>());
            }

            // Right: New CartKit Visual
            GameObject compNewCart = (GameObject)PrefabUtility.InstantiatePrefab(cartPrefab);
            compNewCart.name = "NewCartKit_Visual";
            compNewCart.transform.position = new Vector3(1.4f, 0.05f, 8.5f);

            // CAMERAS SETUP
            // 1. Contact Sheet Camera (Landscape 1920x1080): Wide view of all showcases
            CreateCamera("Camera_ContactSheet", new Vector3(0f, 15.0f, -6.5f), Quaternion.Euler(52f, 0f, 0f), 8.2f, CameraClearFlags.SolidColor, new Color(0.18f, 0.20f, 0.24f, 1.0f));

            // 2. Cart Hero Camera (Portrait 1080x1920): 3/4 beauty view of Cart alone
            CreateCamera("Camera_CartHero", new Vector3(-1.8f, 2.2f, -2.4f), Quaternion.Euler(32f, 36f, 0f), 1.45f, CameraClearFlags.SolidColor, new Color(0.20f, 0.22f, 0.26f, 1.0f));

            // 3. Worker + Loaded Cart Camera (Portrait 1080x1920): Gameplay matching 3/4 view
            CreateCamera("Camera_WorkerLoadedCart_Portrait", new Vector3(5.5f - 2.0f, 3.2f, 4.0f - 2.5f), Quaternion.Euler(34f, 38f, 0f), 1.80f, CameraClearFlags.SolidColor, new Color(0.19f, 0.21f, 0.25f, 1.0f));

            // 4. Side Elevation Camera (Landscape 1920x1080): Orthographic true side profile showing wheels & handle
            CreateCamera("Camera_SideElevation", new Vector3(5.5f + 5.5f, 0.70f, 4.0f + 0.15f), Quaternion.Euler(0f, -90f, 0f), 1.20f, CameraClearFlags.SolidColor, new Color(0.18f, 0.20f, 0.24f, 1.0f));

            // 5. Modular Exploded View Camera (Portrait 1080x1920)
            CreateCamera("Camera_ModularExploded", new Vector3(-5.5f - 2.0f, 3.2f, 4.0f - 2.4f), Quaternion.Euler(34f, 38f, 0f), 2.0f, CameraClearFlags.SolidColor, new Color(0.20f, 0.22f, 0.26f, 1.0f));

            // 6. Before / After Comparison Camera (Landscape 1920x1080)
            CreateCamera("Camera_Comparison_BeforeAfter", new Vector3(-2.6f, 3.8f, 5.2f), Quaternion.Euler(32f, 35f, 0f), 2.2f, CameraClearFlags.SolidColor, new Color(0.18f, 0.20f, 0.24f, 1.0f));

            EditorSceneManager.SaveScene(scene, ScenePath);
            Debug.Log($"[CartKitBuilder] Preview scene saved at {ScenePath}");
        }

        private static void CreateAxleLine(Transform parent, Vector3 start, Vector3 end, Material mat)
        {
            GameObject line = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            line.name = "Axle_GuideLine";
            line.transform.SetParent(parent, false);
            Vector3 mid = (start + end) * 0.5f;
            line.transform.localPosition = mid;
            line.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
            float len = Vector3.Distance(start, end);
            line.transform.localScale = new Vector3(0.012f, len * 0.5f, 0.012f);
            line.GetComponent<MeshRenderer>().sharedMaterial = mat;
            UnityEngine.Object.DestroyImmediate(line.GetComponent<Collider>());
        }

        private static Camera CreateCamera(string name, Vector3 pos, Quaternion rot, float orthoSize, CameraClearFlags flags, Color bg)
        {
            GameObject camGo = new GameObject(name);
            var cam = camGo.AddComponent<Camera>();
            cam.orthographic = true;
            cam.orthographicSize = orthoSize;
            cam.nearClipPlane = 0.1f;
            cam.farClipPlane = 60f;
            cam.clearFlags = flags;
            cam.backgroundColor = bg;
            camGo.transform.position = pos;
            camGo.transform.rotation = rot;
            return cam;
        }

        public static void RenderScreenshots()
        {
            Scene activeScene = SceneManager.GetActiveScene();
            if (activeScene.path != ScenePath)
                EditorSceneManager.OpenScene(ScenePath);

            string targetDir = Path.GetFullPath(Path.Combine(Application.dataPath, "../Docs/Screenshots/cart-kit"));
            if (!Directory.Exists(targetDir))
                Directory.CreateDirectory(targetDir);

            // Keep captures inside the main project.
            string parentTargetDir = targetDir;

            // Ensure neutral pedestal materials explicitly have their white texture bound
            Texture2D whiteTex = AssetDatabase.LoadAssetAtPath<Texture2D>(WhiteTexPath);
            foreach (var renderer in UnityEngine.Object.FindObjectsByType<MeshRenderer>(FindObjectsSortMode.None))
            {
                if (renderer.sharedMaterial == null || renderer.sharedMaterial.name != "MAT_CartKit_NeutralPedestal")
                    continue;
                var block = new MaterialPropertyBlock();
                block.SetTexture("_BaseMap", whiteTex);
                block.SetColor("_BaseColor", new Color(0.24f, 0.27f, 0.31f));
                renderer.SetPropertyBlock(block);
            }

            // 1. Contact Sheet (1920x1080 landscape)
            RenderCamToPNG("Camera_ContactSheet", 1920, 1080, "cart-kit-contact-sheet.png", targetDir, parentTargetDir);

            // 2. Cart Hero View (1080x1920 portrait)
            RenderCamToPNG("Camera_CartHero", 1080, 1920, "cart-hero-portrait.png", targetDir, parentTargetDir);

            // 3. Worker + Loaded Cart View (1080x1920 portrait)
            RenderCamToPNG("Camera_WorkerLoadedCart_Portrait", 1080, 1920, "cart-worker-cargo-preview.png", targetDir, parentTargetDir);

            // 4. Side Elevation View (1920x1080 landscape)
            RenderCamToPNG("Camera_SideElevation", 1920, 1080, "cart-side-elevation.png", targetDir, parentTargetDir);

            // 5. Modular Exploded View (1080x1920 portrait)
            RenderCamToPNG("Camera_ModularExploded", 1080, 1920, "cart-modular-exploded.png", targetDir, parentTargetDir);

            // 6. Before / After Comparison (1920x1080 landscape)
            RenderCamToPNG("Camera_Comparison_BeforeAfter", 1920, 1080, "cart-comparison-before-after.png", targetDir, parentTargetDir);
        }

        private static void RenderCamToPNG(string camName, int width, int height, string filename, string targetDir, string parentDir)
        {
            GameObject camGo = GameObject.Find(camName);
            if (camGo == null)
            {
                Debug.LogWarning($"[CartKitBuilder] Camera {camName} not found.");
                return;
            }

            Camera cam = camGo.GetComponent<Camera>();
            var rt = new RenderTexture(width, height, 24, RenderTextureFormat.ARGB32);
            var previousActive = RenderTexture.active;
            var previousTarget = cam.targetTexture;
            Texture2D tex = null;
            byte[] bytes;
            try
            {
                cam.targetTexture = rt;
                cam.Render();
                RenderTexture.active = rt;
                tex = new Texture2D(width, height, TextureFormat.RGB24, false);
                tex.ReadPixels(new Rect(0, 0, width, height), 0, 0);
                tex.Apply();
                bytes = tex.EncodeToPNG();
            }
            finally
            {
                cam.targetTexture = previousTarget;
                RenderTexture.active = previousActive;
                if (tex != null) UnityEngine.Object.DestroyImmediate(tex);
                rt.Release();
                UnityEngine.Object.DestroyImmediate(rt);
            }

            string path1 = Path.Combine(targetDir, filename);
            File.WriteAllBytes(path1, bytes);
            Debug.Log($"[CartKitBuilder] Rendered screenshot: {path1} ({bytes.Length} bytes)");

            try
            {
                if (!string.IsNullOrEmpty(parentDir) && Directory.Exists(parentDir))
                {
                    string path2 = Path.Combine(parentDir, filename);
                    File.WriteAllBytes(path2, bytes);
                }
            }
            catch (Exception ex)
            {
                Debug.LogWarning($"[CartKitBuilder] Failed to copy screenshot to parent: {ex.Message}");
            }
        }
    }
}
