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
    public static class YardKitBuilder
    {
        private const string RootDir = "Assets/Games/ScrapToSkyline/Content/Art/YardKit";
        private const string MatDir = RootDir + "/Materials";
        private const string MeshDir = RootDir + "/Meshes";
        private const string PrefabDir = RootDir + "/Prefabs";
        private const string TexDir = RootDir + "/Textures";
        private const string ScenePath = RootDir + "/YardKitPreview.unity";
        private const string PalettePath = TexDir + "/T_YardKit_Palette.png";
        private const string MaterialPath = MatDir + "/MAT_YardKit_Shared.mat";

        public enum PaletteColor
        {
            // Row 0: Timber
            TimberBase = 0,    // Warm wood (#8E562A)
            TimberLight = 1,   // Light pine (#B87333)
            TimberDark = 2,    // Dark walnut (#5A3314)
            TimberEnd = 3,     // Cut log end (#D4A373)

            // Row 1: Stone & Mortar
            StoneBase = 4,     // Ashlar grey (#968C83)
            StoneLight = 5,    // Pale limestone (#BCB2A8)
            StoneDark = 6,     // Mortar / rich soil (#635B54)
            StoneSlate = 7,    // Slate flagstone (#7D756C)

            // Row 2: Metal & Industrial
            MetalSteel = 8,    // Construction steel (#788796)
            MetalHighlight = 9,// Highlight metal (#A0B0C0)
            MetalIron = 10,    // Dark cast iron (#46525E)
            MetalRust = 11,    // Rust / primer (#8C5542)

            // Row 3: Accents & Foliage
            TealSkyline = 12,  // Brand Skyline Teal (#1E8E8E)
            TealLight = 13,    // Bright lantern/accent teal (#38B2B2)
            FoliageGreen = 14, // Leafy hedge green (#52854A)
            FoliageLight = 15  // Fresh foliage lime (#74A360)
        }

        private static readonly Color[] PaletteSwatches = new Color[16]
        {
            // Row 0: Timber
            new Color(0.557f, 0.337f, 0.165f), // TimberBase (#8E562A)
            new Color(0.722f, 0.451f, 0.200f), // TimberLight (#B87333)
            new Color(0.353f, 0.200f, 0.078f), // TimberDark (#5A3314)
            new Color(0.831f, 0.639f, 0.451f), // TimberEnd (#D4A373)

            // Row 1: Stone & Mortar
            new Color(0.588f, 0.549f, 0.514f), // StoneBase (#968C83)
            new Color(0.737f, 0.698f, 0.659f), // StoneLight (#BCB2A8)
            new Color(0.388f, 0.357f, 0.329f), // StoneDark (#635B54)
            new Color(0.490f, 0.459f, 0.424f), // StoneSlate (#7D756C)

            // Row 2: Metal & Industrial
            new Color(0.471f, 0.529f, 0.588f), // MetalSteel (#788796)
            new Color(0.627f, 0.690f, 0.753f), // MetalHighlight (#A0B0C0)
            new Color(0.275f, 0.322f, 0.369f), // MetalIron (#46525E)
            new Color(0.549f, 0.333f, 0.259f), // MetalRust (#8C5542)

            // Row 3: Accents & Foliage
            new Color(0.118f, 0.557f, 0.557f), // TealSkyline (#1E8E8E)
            new Color(0.220f, 0.698f, 0.698f), // TealLight (#38B2B2)
            new Color(0.322f, 0.522f, 0.290f), // FoliageGreen (#52854A)
            new Color(0.455f, 0.639f, 0.376f)  // FoliageLight (#74A360)
        };

        [MenuItem("ScrapToSkyline/Yard Kit/Build All")]
        public static void BuildAll()
        {
            Debug.Log("[YardKitBuilder] Starting Yard Kit build...");
            EnsureDirectories();

            Texture2D paletteTex = CreatePaletteTexture();
            Material sharedMat = CreateSharedMaterial(paletteTex);

            var prefabs = new List<GameObject>();
            prefabs.Add(BuildPrefab("Prefab_YardKit_TimberBin", BuildTimberBinMesh(), sharedMat));
            prefabs.Add(BuildPrefab("Prefab_YardKit_MetalBin", BuildMetalBinMesh(), sharedMat));
            prefabs.Add(BuildPrefab("Prefab_YardKit_FenceModule", BuildFenceModuleMesh(), sharedMat));
            prefabs.Add(BuildPrefab("Prefab_YardKit_GateDressing", BuildGateDressingMesh(), sharedMat));
            prefabs.Add(BuildPrefab("Prefab_YardKit_Planter", BuildPlanterMesh(), sharedMat));
            prefabs.Add(BuildPrefab("Prefab_YardKit_Shrub", BuildShrubMesh(), sharedMat));
            prefabs.Add(BuildPrefab("Prefab_YardKit_SmallTree", BuildSmallTreeMesh(), sharedMat));
            prefabs.Add(BuildPrefab("Prefab_YardKit_ToolRack", BuildToolRackMesh(), sharedMat));
            prefabs.Add(BuildPrefab("Prefab_YardKit_PavingSlab", BuildPavingSlabMesh(), sharedMat));
            prefabs.Add(BuildPrefab("Prefab_YardKit_WallModule", BuildWallModuleMesh(), sharedMat));

            CreatePreviewScene(prefabs, sharedMat);

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            RenderPreviewScreenshot();

            Debug.Log($"[YardKitBuilder] Completed successfully! Built {prefabs.Count} prefabs with 1 shared material.");
        }

        private static void EnsureDirectories()
        {
            string parent = "Assets/Games/ScrapToSkyline/Content/Art";
            if (!AssetDatabase.IsValidFolder(RootDir))
                AssetDatabase.CreateFolder(parent, "YardKit");

            foreach (var sub in new[] { "Materials", "Meshes", "Prefabs", "Textures" })
            {
                string path = $"{RootDir}/{sub}";
                if (!AssetDatabase.IsValidFolder(path))
                    AssetDatabase.CreateFolder(RootDir, sub);
            }
        }

        private static Texture2D CreatePaletteTexture()
        {
            int size = 256;
            int cellSize = size / 4;
            Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            tex.name = "T_YardKit_Palette";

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
            UnityEngine.Object.DestroyImmediate(tex);
            string physicalPath = Path.Combine(Application.dataPath, PalettePath.Substring("Assets/".Length));
            string dir = Path.GetDirectoryName(physicalPath);
            if (!Directory.Exists(dir))
                Directory.CreateDirectory(dir);
            File.WriteAllBytes(physicalPath, pngData);
            AssetDatabase.ImportAsset(PalettePath, ImportAssetOptions.ForceUpdate);

            var importer = AssetImporter.GetAtPath(PalettePath) as TextureImporter;
            if (importer != null)
            {
                importer.textureType = TextureImporterType.Default;
                importer.filterMode = FilterMode.Point;
                importer.wrapMode = TextureWrapMode.Clamp;
                importer.textureCompression = TextureImporterCompression.Uncompressed;
                importer.isReadable = false;
                importer.mipmapEnabled = false;
                importer.SaveAndReimport();
            }

            return AssetDatabase.LoadAssetAtPath<Texture2D>(PalettePath);
        }

        private static Material CreateSharedMaterial(Texture2D paletteTex)
        {
            Material mat = AssetDatabase.LoadAssetAtPath<Material>(MaterialPath);
            if (mat == null)
            {
                Shader shader = Shader.Find("Universal Render Pipeline/Lit");
                if (shader == null)
                    shader = Shader.Find("Standard");
                mat = new Material(shader);
                mat.name = "MAT_YardKit_Shared";
                AssetDatabase.CreateAsset(mat, MaterialPath);
            }

            mat.SetTexture("_BaseMap", paletteTex);
            mat.SetColor("_BaseColor", Color.white);
            if (mat.HasProperty("_Smoothness"))
                mat.SetFloat("_Smoothness", 0.15f);
            if (mat.HasProperty("_Metallic"))
                mat.SetFloat("_Metallic", 0.0f);

            EditorUtility.SetDirty(mat);
            return mat;
        }

        private static GameObject BuildPrefab(string prefabName, Mesh mesh, Material mat)
        {
            string meshAssetPath = $"{MeshDir}/{mesh.name}.asset";
            var existingMesh = AssetDatabase.LoadAssetAtPath<Mesh>(meshAssetPath);
            if (existingMesh != null)
            {
                EditorUtility.CopySerialized(mesh, existingMesh);
                UnityEngine.Object.DestroyImmediate(mesh);
                mesh = existingMesh;
            }
            else AssetDatabase.CreateAsset(mesh, meshAssetPath);

            GameObject go = new GameObject(prefabName);
            var mf = go.AddComponent<MeshFilter>();
            mf.sharedMesh = mesh;
            var mr = go.AddComponent<MeshRenderer>();
            mr.sharedMaterial = mat;
            mr.shadowCastingMode = ShadowCastingMode.Off;
            mr.receiveShadows = false;

            var col = go.AddComponent<BoxCollider>();
            col.center = mesh.bounds.center;
            col.size = mesh.bounds.size;

            string prefabPath = $"{PrefabDir}/{prefabName}.prefab";
            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(go, prefabPath);
            UnityEngine.Object.DestroyImmediate(go);

            Debug.Log($"[YardKitBuilder] Saved {prefabName}: {mesh.vertexCount} verts, {mesh.triangles.Length / 3} tris");
            return prefab;
        }

        private static void CreatePreviewScene(List<GameObject> prefabs, Material sharedMat)
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            // Ground pedestal
            GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Cube);
            ground.name = "Showcase_Pedestal";
            ground.transform.position = new Vector3(0f, -0.25f, 0f);
            ground.transform.localScale = new Vector3(14f, 0.5f, 16f);
            var groundRend = ground.GetComponent<MeshRenderer>();
            groundRend.sharedMaterial = sharedMat;
            var pedestalMesh = UnityEngine.Object.Instantiate(ground.GetComponent<MeshFilter>().sharedMesh);
            var uv = pedestalMesh.uv;
            for (int i = 0; i < uv.Length; i++) uv[i] = new Vector2(0.375f, 0.375f);
            pedestalMesh.uv = uv;
            const string pedestalPath = MeshDir + "/Mesh_ShowcasePedestal.asset";
            var old = AssetDatabase.LoadAssetAtPath<Mesh>(pedestalPath);
            if (old != null) { EditorUtility.CopySerialized(pedestalMesh, old); UnityEngine.Object.DestroyImmediate(pedestalMesh); pedestalMesh = old; }
            else AssetDatabase.CreateAsset(pedestalMesh, pedestalPath);
            ground.GetComponent<MeshFilter>().sharedMesh = pedestalMesh;

            // Directional Light matching Yard_001
            GameObject lightGo = new GameObject("Showcase_DirectionalLight");
            var light = lightGo.AddComponent<Light>();
            light.type = LightType.Directional;
            light.color = new Color(1.0f, 0.96f, 0.90f);
            light.intensity = 1.15f;
            lightGo.transform.rotation = Quaternion.Euler(48f, -32f, 0f);

            // Fill Light
            GameObject fillLightGo = new GameObject("Showcase_FillLight");
            var fillLight = fillLightGo.AddComponent<Light>();
            fillLight.type = LightType.Directional;
            fillLight.color = new Color(0.75f, 0.85f, 0.95f);
            fillLight.intensity = 0.45f;
            fillLightGo.transform.rotation = Quaternion.Euler(20f, 140f, 0f);

            // Camera: Portrait Orthographic
            GameObject camGo = new GameObject("Showcase_Camera");
            var cam = camGo.AddComponent<Camera>();
            cam.orthographic = true;
            cam.orthographicSize = 10.5f;
            cam.aspect = 1080f / 1920f;
            cam.nearClipPlane = 0.1f;
            cam.farClipPlane = 60f;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.24f, 0.29f, 0.32f, 1.0f);
            camGo.transform.position = new Vector3(0f, 13.5f, -11.0f);
            camGo.transform.rotation = Quaternion.Euler(46f, 0f, 0f);

            // Arrange 10 prefabs in 3 display tiers:
            // Back row: WallModule, GateDressing, SmallTree
            // Middle row: TimberBin, ToolRack, MetalBin, FenceModule
            // Front row: Planter, PavingSlab, Shrub
            Vector3[] layoutPositions = new Vector3[10]
            {
                new Vector3(-4.0f, 0f, 0.5f),   // 0: TimberBin
                new Vector3(4.0f, 0f, 0.5f),    // 1: MetalBin
                new Vector3(3.8f, 0f, 3.8f),    // 2: FenceModule
                new Vector3(0.0f, 0f, 4.2f),    // 3: GateDressing
                new Vector3(-3.2f, 0f, -3.2f),  // 4: Planter
                new Vector3(3.2f, 0f, -3.2f),   // 5: Shrub
                new Vector3(-4.2f, 0f, 4.0f),   // 6: SmallTree
                new Vector3(-1.2f, 0f, 0.5f),   // 7: ToolRack
                new Vector3(0.0f, 0f, -3.2f),   // 8: PavingSlab
                new Vector3(1.5f, 0f, 0.5f)     // 9: WallModule
            };

            for (int i = 0; i < prefabs.Count && i < layoutPositions.Length; i++)
            {
                if (prefabs[i] != null)
                {
                    GameObject inst = (GameObject)PrefabUtility.InstantiatePrefab(prefabs[i]);
                    inst.transform.position = layoutPositions[i];
                    inst.transform.rotation = Quaternion.identity;
                }
            }

            EditorSceneManager.SaveScene(scene, ScenePath);
            Debug.Log($"[YardKitBuilder] Preview scene saved at {ScenePath}");
        }

        public static void RenderPreviewScreenshot()
        {
            // Open preview scene if not active
            Scene activeScene = SceneManager.GetActiveScene();
            if (activeScene.path != ScenePath)
                EditorSceneManager.OpenScene(ScenePath);

            Camera cam = Camera.main;
            if (cam == null)
            {
                var camGo = GameObject.Find("Showcase_Camera");
                if (camGo != null)
                    cam = camGo.GetComponent<Camera>();
            }

            if (cam == null)
            {
                Debug.LogWarning("[YardKitBuilder] Main camera not found for screenshot.");
                return;
            }

            int width = 1080;
            int height = 1920;
            RenderTexture rt = new RenderTexture(width, height, 24, RenderTextureFormat.ARGB32);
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

            // Write to project Docs/Screenshots/yard-kit-preview.png
            string targetDir = Path.GetFullPath(Path.Combine(Application.dataPath, "../Docs/Screenshots"));
            if (!Directory.Exists(targetDir))
                Directory.CreateDirectory(targetDir);
            string targetPath = Path.Combine(targetDir, "yard-kit-preview.png");
            File.WriteAllBytes(targetPath, bytes);
            Debug.Log($"[YardKitBuilder] Preview screenshot saved at {targetPath} ({bytes.Length} bytes)");

            // Also copy to parent project Docs/Screenshots if distinct
            try
            {
                string parentScreenshots = @"C:\Users\adf11\Downloads\game\Docs\Screenshots";
                if (!Directory.Exists(parentScreenshots))
                    Directory.CreateDirectory(parentScreenshots);
                File.WriteAllBytes(Path.Combine(parentScreenshots, "yard-kit-preview.png"), bytes);
            }
            catch (Exception ex)
            {
                Debug.LogWarning($"[YardKitBuilder] Could not mirror screenshot to parent docs: {ex.Message}");
            }
        }

        // =========================================================================================
        // MESH BUILDER HELPER
        // =========================================================================================

        private class MeshBuilder
        {
            private readonly List<Vector3> _vertices = new List<Vector3>();
            private readonly List<Vector3> _normals = new List<Vector3>();
            private readonly List<Vector2> _uvs = new List<Vector2>();
            private readonly List<int> _triangles = new List<int>();

            public static Vector2 GetPaletteUV(PaletteColor color)
            {
                int index = (int)color;
                int col = index % 4;
                int row = index / 4;
                float u = (col + 0.5f) / 4.0f;
                float v = (row + 0.5f) / 4.0f;
                return new Vector2(u, v);
            }

            public void AddTriangle(Vector3 v0, Vector3 v1, Vector3 v2, PaletteColor color)
            {
                Vector3 normal = Vector3.Cross(v1 - v0, v2 - v0).normalized;
                Vector2 uv = GetPaletteUV(color);

                int idx = _vertices.Count;
                _vertices.Add(v0);
                _vertices.Add(v1);
                _vertices.Add(v2);

                _normals.Add(normal);
                _normals.Add(normal);
                _normals.Add(normal);

                _uvs.Add(uv);
                _uvs.Add(uv);
                _uvs.Add(uv);

                _triangles.Add(idx);
                _triangles.Add(idx + 1);
                _triangles.Add(idx + 2);
            }

            public void AddQuad(Vector3 bl, Vector3 tl, Vector3 tr, Vector3 br, PaletteColor color)
            {
                AddTriangle(bl, tl, tr, color);
                AddTriangle(bl, tr, br, color);
            }

            public void AddBox(Vector3 center, Vector3 size, PaletteColor color)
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

            public void AddOrientedBox(Vector3 center, Vector3 size, Quaternion rot, PaletteColor color)
            {
                Vector3 h = size * 0.5f;
                Vector3 p000 = center + rot * new Vector3(-h.x, -h.y, -h.z);
                Vector3 p100 = center + rot * new Vector3( h.x, -h.y, -h.z);
                Vector3 p110 = center + rot * new Vector3( h.x,  h.y, -h.z);
                Vector3 p010 = center + rot * new Vector3(-h.x,  h.y, -h.z);
                Vector3 p001 = center + rot * new Vector3(-h.x, -h.y,  h.z);
                Vector3 p101 = center + rot * new Vector3( h.x, -h.y,  h.z);
                Vector3 p111 = center + rot * new Vector3( h.x,  h.y,  h.z);
                Vector3 p011 = center + rot * new Vector3(-h.x,  h.y,  h.z);

                // Front (+Z)
                AddQuad(p001, p011, p111, p101, color);
                // Back (-Z)
                AddQuad(p100, p110, p010, p000, color);
                // Right (+X)
                AddQuad(p101, p111, p110, p100, color);
                // Left (-X)
                AddQuad(p000, p010, p011, p001, color);
                // Top (+Y)
                AddQuad(p011, p010, p110, p111, color);
                // Bottom (-Y)
                AddQuad(p000, p001, p101, p100, color);
            }

            public void AddCylinder(Vector3 start, Vector3 end, float radius, int segments, PaletteColor sideColor, PaletteColor capColor)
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

                // Caps
                for (int i = 1; i < segments - 1; i++)
                {
                    AddTriangle(basePts[0], basePts[i + 1], basePts[i], capColor);
                    AddTriangle(topPts[0], topPts[i], topPts[i + 1], capColor);
                }
            }

            public void AddCone(Vector3 baseCenter, float baseRadius, Vector3 apex, int segments, PaletteColor sideColor, PaletteColor capColor)
            {
                Vector3 dir = (apex - baseCenter).normalized;
                Vector3 up = Mathf.Abs(dir.y) < 0.99f ? Vector3.up : Vector3.forward;
                Vector3 right = Vector3.Cross(dir, up).normalized;
                Vector3 forward = Vector3.Cross(right, dir).normalized;

                Vector3[] basePts = new Vector3[segments];
                for (int i = 0; i < segments; i++)
                {
                    float angle = (i * Mathf.PI * 2.0f) / segments;
                    basePts[i] = baseCenter + (right * Mathf.Cos(angle) + forward * Mathf.Sin(angle)) * baseRadius;
                }

                for (int i = 0; i < segments; i++)
                {
                    int next = (i + 1) % segments;
                    AddTriangle(basePts[i], apex, basePts[next], sideColor);
                }

                for (int i = 1; i < segments - 1; i++)
                {
                    AddTriangle(basePts[0], basePts[i + 1], basePts[i], capColor);
                }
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
        // 10 LOW-POLY MESH GENERATORS
        // =========================================================================================

        private static Mesh BuildTimberBinMesh()
        {
            var mb = new MeshBuilder();

            // 4 Corner Posts
            mb.AddBox(new Vector3(-0.70f, 0.40f, -0.42f), new Vector3(0.12f, 0.80f, 0.12f), PaletteColor.TimberDark);
            mb.AddBox(new Vector3( 0.70f, 0.40f, -0.42f), new Vector3(0.12f, 0.80f, 0.12f), PaletteColor.TimberDark);
            mb.AddBox(new Vector3(-0.70f, 0.40f,  0.42f), new Vector3(0.12f, 0.80f, 0.12f), PaletteColor.TimberDark);
            mb.AddBox(new Vector3( 0.70f, 0.40f,  0.42f), new Vector3(0.12f, 0.80f, 0.12f), PaletteColor.TimberDark);

            // Bottom base rails
            mb.AddBox(new Vector3(0f, 0.06f, -0.42f), new Vector3(1.35f, 0.10f, 0.10f), PaletteColor.TimberDark);
            mb.AddBox(new Vector3(0f, 0.06f,  0.42f), new Vector3(1.35f, 0.10f, 0.10f), PaletteColor.TimberDark);
            mb.AddBox(new Vector3(-0.70f, 0.06f, 0f), new Vector3(0.10f, 0.10f, 0.75f), PaletteColor.TimberDark);
            mb.AddBox(new Vector3( 0.70f, 0.06f, 0f), new Vector3(0.10f, 0.10f, 0.75f), PaletteColor.TimberDark);

            // Side Planks
            mb.AddBox(new Vector3(0f, 0.32f, -0.44f), new Vector3(1.32f, 0.16f, 0.06f), PaletteColor.TimberBase);
            mb.AddBox(new Vector3(0f, 0.58f, -0.44f), new Vector3(1.32f, 0.16f, 0.06f), PaletteColor.TimberLight);
            mb.AddBox(new Vector3(0f, 0.32f,  0.44f), new Vector3(1.32f, 0.16f, 0.06f), PaletteColor.TimberBase);
            mb.AddBox(new Vector3(0f, 0.58f,  0.44f), new Vector3(1.32f, 0.16f, 0.06f), PaletteColor.TimberLight);

            mb.AddBox(new Vector3(-0.72f, 0.32f, 0f), new Vector3(0.06f, 0.16f, 0.76f), PaletteColor.TimberBase);
            mb.AddBox(new Vector3(-0.72f, 0.58f, 0f), new Vector3(0.06f, 0.16f, 0.76f), PaletteColor.TimberLight);
            mb.AddBox(new Vector3( 0.72f, 0.32f, 0f), new Vector3(0.06f, 0.16f, 0.76f), PaletteColor.TimberBase);
            mb.AddBox(new Vector3( 0.72f, 0.58f, 0f), new Vector3(0.06f, 0.16f, 0.76f), PaletteColor.TimberLight);

            // Metal corner brackets
            mb.AddBox(new Vector3(-0.71f, 0.72f, -0.43f), new Vector3(0.14f, 0.14f, 0.14f), PaletteColor.MetalSteel);
            mb.AddBox(new Vector3( 0.71f, 0.72f, -0.43f), new Vector3(0.14f, 0.14f, 0.14f), PaletteColor.MetalSteel);
            mb.AddBox(new Vector3(-0.71f, 0.72f,  0.43f), new Vector3(0.14f, 0.14f, 0.14f), PaletteColor.MetalSteel);
            mb.AddBox(new Vector3( 0.71f, 0.72f,  0.43f), new Vector3(0.14f, 0.14f, 0.14f), PaletteColor.MetalSteel);

            // 3 Stacked Timber Logs inside
            mb.AddCylinder(new Vector3(-0.55f, 0.24f, -0.15f), new Vector3(0.55f, 0.24f, -0.15f), 0.16f, 8, PaletteColor.TimberDark, PaletteColor.TimberEnd);
            mb.AddCylinder(new Vector3(-0.55f, 0.24f,  0.15f), new Vector3(0.55f, 0.24f,  0.15f), 0.16f, 8, PaletteColor.TimberDark, PaletteColor.TimberEnd);
            mb.AddCylinder(new Vector3(-0.50f, 0.50f,  0.00f), new Vector3(0.50f, 0.50f,  0.00f), 0.18f, 8, PaletteColor.TimberDark, PaletteColor.TimberEnd);

            // Skyline Teal tag
            mb.AddBox(new Vector3(0f, 0.58f, -0.48f), new Vector3(0.24f, 0.10f, 0.02f), PaletteColor.TealSkyline);

            return mb.Build("Mesh_YardKit_TimberBin");
        }

        private static Mesh BuildMetalBinMesh()
        {
            var mb = new MeshBuilder();

            // 2 Forklift Skids
            mb.AddBox(new Vector3(-0.45f, 0.06f, 0f), new Vector3(0.14f, 0.12f, 1.20f), PaletteColor.MetalIron);
            mb.AddBox(new Vector3( 0.45f, 0.06f, 0f), new Vector3(0.14f, 0.12f, 1.20f), PaletteColor.MetalIron);

            // Bottom Plate
            mb.AddBox(new Vector3(0f, 0.14f, 0f), new Vector3(1.30f, 0.04f, 1.00f), PaletteColor.MetalIron);

            // Sloped hopper walls
            // Front & Back
            mb.AddQuad(new Vector3(-0.65f, 0.14f, -0.50f), new Vector3(-0.75f, 0.82f, -0.60f), new Vector3(0.75f, 0.82f, -0.60f), new Vector3(0.65f, 0.14f, -0.50f), PaletteColor.MetalSteel);
            mb.AddQuad(new Vector3( 0.65f, 0.14f,  0.50f), new Vector3( 0.75f, 0.82f,  0.60f), new Vector3(-0.75f, 0.82f,  0.60f), new Vector3(-0.65f, 0.14f,  0.50f), PaletteColor.MetalSteel);
            // Left & Right
            mb.AddQuad(new Vector3(-0.65f, 0.14f,  0.50f), new Vector3(-0.75f, 0.82f,  0.60f), new Vector3(-0.75f, 0.82f, -0.60f), new Vector3(-0.65f, 0.14f, -0.50f), PaletteColor.MetalSteel);
            mb.AddQuad(new Vector3( 0.65f, 0.14f, -0.50f), new Vector3( 0.75f, 0.82f, -0.60f), new Vector3( 0.75f, 0.82f,  0.60f), new Vector3( 0.65f, 0.14f,  0.50f), PaletteColor.MetalSteel);

            // Top rim - Skyline Teal accent
            mb.AddBox(new Vector3(0f, 0.86f, -0.60f), new Vector3(1.58f, 0.08f, 0.08f), PaletteColor.TealSkyline);
            mb.AddBox(new Vector3(0f, 0.86f,  0.60f), new Vector3(1.58f, 0.08f, 0.08f), PaletteColor.TealSkyline);
            mb.AddBox(new Vector3(-0.75f, 0.86f, 0f), new Vector3(0.08f, 0.08f, 1.20f), PaletteColor.TealSkyline);
            mb.AddBox(new Vector3( 0.75f, 0.86f, 0f), new Vector3(0.08f, 0.08f, 1.20f), PaletteColor.TealSkyline);

            // Side reinforcing gussets
            mb.AddOrientedBox(new Vector3(-0.71f, 0.48f, 0f), new Vector3(0.06f, 0.65f, 0.08f), Quaternion.Euler(0f, 0f, -8f), PaletteColor.MetalIron);
            mb.AddOrientedBox(new Vector3( 0.71f, 0.48f, 0f), new Vector3(0.06f, 0.65f, 0.08f), Quaternion.Euler(0f, 0f,  8f), PaletteColor.MetalIron);

            // Scrap contents inside
            mb.AddOrientedBox(new Vector3(-0.25f, 0.40f, -0.10f), new Vector3(0.70f, 0.12f, 0.14f), Quaternion.Euler(15f, 30f, 10f), PaletteColor.MetalHighlight);
            mb.AddOrientedBox(new Vector3( 0.20f, 0.45f,  0.10f), new Vector3(0.60f, 0.10f, 0.18f), Quaternion.Euler(-10f, -25f, 15f), PaletteColor.MetalRust);
            mb.AddOrientedBox(new Vector3( 0.00f, 0.55f,  0.00f), new Vector3(0.50f, 0.08f, 0.12f), Quaternion.Euler(5f, 85f, -10f), PaletteColor.MetalSteel);

            return mb.Build("Mesh_YardKit_MetalBin");
        }

        private static Mesh BuildFenceModuleMesh()
        {
            var mb = new MeshBuilder();

            // 2 Stone footing pads
            mb.AddBox(new Vector3(-1.05f, 0.06f, 0f), new Vector3(0.24f, 0.12f, 0.24f), PaletteColor.StoneBase);
            mb.AddBox(new Vector3( 1.05f, 0.06f, 0f), new Vector3(0.24f, 0.12f, 0.24f), PaletteColor.StoneBase);

            // 2 Upright timber posts
            mb.AddBox(new Vector3(-1.05f, 0.65f, 0f), new Vector3(0.14f, 1.10f, 0.14f), PaletteColor.TimberDark);
            mb.AddBox(new Vector3( 1.05f, 0.65f, 0f), new Vector3(0.14f, 1.10f, 0.14f), PaletteColor.TimberDark);

            // Post caps with Teal tips
            mb.AddCone(new Vector3(-1.05f, 1.20f, 0f), 0.10f, new Vector3(-1.05f, 1.32f, 0f), 4, PaletteColor.TealLight, PaletteColor.TealSkyline);
            mb.AddCone(new Vector3( 1.05f, 1.20f, 0f), 0.10f, new Vector3( 1.05f, 1.32f, 0f), 4, PaletteColor.TealLight, PaletteColor.TealSkyline);

            // 2 Horizontal stringers
            mb.AddBox(new Vector3(0f, 0.40f, 0f), new Vector3(2.05f, 0.08f, 0.06f), PaletteColor.TimberDark);
            mb.AddBox(new Vector3(0f, 0.92f, 0f), new Vector3(2.05f, 0.08f, 0.06f), PaletteColor.TimberDark);

            // 5 Vertical pickets
            float[] picketXs = { -0.70f, -0.35f, 0.0f, 0.35f, 0.70f };
            for (int i = 0; i < picketXs.Length; i++)
            {
                PaletteColor col = (i % 2 == 0) ? PaletteColor.TimberBase : PaletteColor.TimberLight;
                mb.AddBox(new Vector3(picketXs[i], 0.65f, 0.04f), new Vector3(0.18f, 0.90f, 0.04f), col);
                mb.AddCone(new Vector3(picketXs[i], 1.10f, 0.04f), 0.09f, new Vector3(picketXs[i], 1.20f, 0.04f), 4, col, col);
            }

            return mb.Build("Mesh_YardKit_FenceModule");
        }

        private static Mesh BuildGateDressingMesh()
        {
            var mb = new MeshBuilder();

            // Left & Right Stone Gateway Pillars
            float[] pillarXs = { -1.15f, 1.15f };
            for (int p = 0; p < pillarXs.Length; p++)
            {
                float px = pillarXs[p];
                // Base plinth
                mb.AddBox(new Vector3(px, 0.16f, 0f), new Vector3(0.50f, 0.32f, 0.50f), PaletteColor.StoneDark);
                // Shaft
                mb.AddBox(new Vector3(px, 1.15f, 0f), new Vector3(0.40f, 1.70f, 0.40f), PaletteColor.StoneBase);
                // Capital
                mb.AddBox(new Vector3(px, 2.06f, 0f), new Vector3(0.48f, 0.14f, 0.48f), PaletteColor.StoneLight);
                // Stone cap pyramid
                mb.AddCone(new Vector3(px, 2.13f, 0f), 0.24f, new Vector3(px, 2.30f, 0f), 4, PaletteColor.StoneLight, PaletteColor.StoneBase);
            }

            // Overhead Timber Lintel Beam
            mb.AddBox(new Vector3(0f, 2.25f, 0f), new Vector3(2.70f, 0.22f, 0.30f), PaletteColor.TimberBase);

            // 2 Diagonal timber knee braces
            mb.AddOrientedBox(new Vector3(-0.85f, 2.00f, 0f), new Vector3(0.40f, 0.10f, 0.12f), Quaternion.Euler(0f, 0f, 45f), PaletteColor.TimberDark);
            mb.AddOrientedBox(new Vector3( 0.85f, 2.00f, 0f), new Vector3(0.40f, 0.10f, 0.12f), Quaternion.Euler(0f, 0f, -45f), PaletteColor.TimberDark);

            // Hanging Central Lantern
            // Metal hook rod
            mb.AddBox(new Vector3(0f, 2.05f, 0f), new Vector3(0.04f, 0.20f, 0.04f), PaletteColor.MetalIron);
            // Lantern housing top
            mb.AddCone(new Vector3(0f, 1.95f, 0f), 0.14f, new Vector3(0f, 2.05f, 0f), 6, PaletteColor.TealSkyline, PaletteColor.TealSkyline);
            // Glowing lantern core
            mb.AddCylinder(new Vector3(0f, 1.78f, 0f), new Vector3(0f, 1.95f, 0f), 0.12f, 6, PaletteColor.TealLight, PaletteColor.TealLight);
            // Lantern bottom cap
            mb.AddBox(new Vector3(0f, 1.74f, 0f), new Vector3(0.16f, 0.06f, 0.16f), PaletteColor.MetalIron);

            return mb.Build("Mesh_YardKit_GateDressing");
        }

        private static Mesh BuildPlanterMesh()
        {
            var mb = new MeshBuilder();

            // Lower foundation rim
            mb.AddBox(new Vector3(0f, 0.06f, 0f), new Vector3(1.36f, 0.12f, 0.96f), PaletteColor.StoneDark);

            // 4 Ashlar stone walls
            mb.AddBox(new Vector3(0f, 0.34f, -0.42f), new Vector3(1.38f, 0.44f, 0.14f), PaletteColor.StoneBase);
            mb.AddBox(new Vector3(0f, 0.34f,  0.42f), new Vector3(1.38f, 0.44f, 0.14f), PaletteColor.StoneBase);
            mb.AddBox(new Vector3(-0.62f, 0.34f, 0f), new Vector3(0.14f, 0.44f, 0.70f), PaletteColor.StoneBase);
            mb.AddBox(new Vector3( 0.62f, 0.34f, 0f), new Vector3(0.14f, 0.44f, 0.70f), PaletteColor.StoneBase);

            // Top coping stone rim
            mb.AddBox(new Vector3(0f, 0.58f, -0.42f), new Vector3(1.42f, 0.06f, 0.16f), PaletteColor.StoneLight);
            mb.AddBox(new Vector3(0f, 0.58f,  0.42f), new Vector3(1.42f, 0.06f, 0.16f), PaletteColor.StoneLight);
            mb.AddBox(new Vector3(-0.63f, 0.58f, 0f), new Vector3(0.16f, 0.06f, 0.72f), PaletteColor.StoneLight);
            mb.AddBox(new Vector3( 0.63f, 0.58f, 0f), new Vector3(0.16f, 0.06f, 0.72f), PaletteColor.StoneLight);

            // Soil Bed
            mb.AddBox(new Vector3(0f, 0.46f, 0f), new Vector3(1.10f, 0.10f, 0.70f), PaletteColor.StoneDark);

            // Central large succulent / foliage
            mb.AddOrientedBox(new Vector3(0f, 0.60f, 0f), new Vector3(0.35f, 0.08f, 0.16f), Quaternion.Euler(20f, 0f, 15f), PaletteColor.FoliageGreen);
            mb.AddOrientedBox(new Vector3(0f, 0.60f, 0f), new Vector3(0.35f, 0.08f, 0.16f), Quaternion.Euler(-15f, 60f, -10f), PaletteColor.FoliageLight);
            mb.AddOrientedBox(new Vector3(0f, 0.60f, 0f), new Vector3(0.35f, 0.08f, 0.16f), Quaternion.Euler(10f, -60f, 20f), PaletteColor.FoliageGreen);
            // Flower bud
            mb.AddCone(new Vector3(0f, 0.66f, 0f), 0.08f, new Vector3(0f, 0.85f, 0f), 5, PaletteColor.TealLight, PaletteColor.TealSkyline);

            // Left & Right foliage clusters
            mb.AddOrientedBox(new Vector3(-0.35f, 0.56f, 0.05f), new Vector3(0.25f, 0.06f, 0.14f), Quaternion.Euler(15f, 30f, 10f), PaletteColor.FoliageLight);
            mb.AddOrientedBox(new Vector3( 0.35f, 0.56f, -0.05f), new Vector3(0.25f, 0.06f, 0.14f), Quaternion.Euler(-10f, -45f, 15f), PaletteColor.FoliageGreen);

            return mb.Build("Mesh_YardKit_Planter");
        }

        private static Mesh BuildShrubMesh()
        {
            var mb = new MeshBuilder();

            // Ground stone border & mulch ring
            mb.AddCylinder(new Vector3(0f, 0.02f, 0f), new Vector3(0f, 0.08f, 0f), 0.60f, 8, PaletteColor.StoneBase, PaletteColor.StoneDark);

            // Central main foliage mass (faceted polyhedron)
            mb.AddCylinder(new Vector3(0f, 0.25f, 0f), new Vector3(0f, 0.65f, 0f), 0.48f, 7, PaletteColor.FoliageGreen, PaletteColor.FoliageGreen);
            mb.AddCone(new Vector3(0f, 0.65f, 0f), 0.48f, new Vector3(0f, 0.98f, 0f), 7, PaletteColor.FoliageGreen, PaletteColor.FoliageGreen);

            // Left secondary cluster
            mb.AddCylinder(new Vector3(-0.32f, 0.20f, 0.10f), new Vector3(-0.32f, 0.52f, 0.10f), 0.32f, 6, PaletteColor.FoliageLight, PaletteColor.FoliageLight);
            mb.AddCone(new Vector3(-0.32f, 0.52f, 0.10f), 0.32f, new Vector3(-0.32f, 0.78f, 0.10f), 6, PaletteColor.FoliageLight, PaletteColor.FoliageLight);

            // Right secondary cluster
            mb.AddCylinder(new Vector3(0.30f, 0.18f, -0.12f), new Vector3(0.30f, 0.48f, -0.12f), 0.30f, 6, PaletteColor.FoliageGreen, PaletteColor.FoliageGreen);
            mb.AddCone(new Vector3(0.30f, 0.48f, -0.12f), 0.30f, new Vector3(0.30f, 0.72f, -0.12f), 6, PaletteColor.FoliageGreen, PaletteColor.FoliageGreen);

            // Stylized Teal flower accents
            mb.AddBox(new Vector3(-0.15f, 0.72f, 0.35f), new Vector3(0.08f, 0.08f, 0.08f), PaletteColor.TealLight);
            mb.AddBox(new Vector3( 0.20f, 0.65f, 0.30f), new Vector3(0.08f, 0.08f, 0.08f), PaletteColor.TealSkyline);

            return mb.Build("Mesh_YardKit_Shrub");
        }

        private static Mesh BuildSmallTreeMesh()
        {
            var mb = new MeshBuilder();

            // Ground slate collar
            mb.AddCylinder(new Vector3(0f, 0.02f, 0f), new Vector3(0f, 0.10f, 0f), 0.50f, 8, PaletteColor.StoneSlate, PaletteColor.StoneDark);

            // Tapered timber trunk
            mb.AddCylinder(new Vector3(0f, 0.10f, 0f), new Vector3(0f, 2.20f, 0f), 0.14f, 8, PaletteColor.TimberDark, PaletteColor.TimberDark);

            // 4 Root buttresses
            mb.AddOrientedBox(new Vector3(-0.25f, 0.14f, 0f), new Vector3(0.24f, 0.16f, 0.08f), Quaternion.Euler(0f, 0f, 25f), PaletteColor.TimberDark);
            mb.AddOrientedBox(new Vector3( 0.25f, 0.14f, 0f), new Vector3(0.24f, 0.16f, 0.08f), Quaternion.Euler(0f, 0f, -25f), PaletteColor.TimberDark);
            mb.AddOrientedBox(new Vector3(0f, 0.14f, -0.25f), new Vector3(0.08f, 0.16f, 0.24f), Quaternion.Euler(-25f, 0f, 0f), PaletteColor.TimberDark);
            mb.AddOrientedBox(new Vector3(0f, 0.14f,  0.25f), new Vector3(0.08f, 0.16f, 0.24f), Quaternion.Euler( 25f, 0f, 0f), PaletteColor.TimberDark);

            // Canopy Tier 1 (bottom)
            mb.AddCone(new Vector3(0f, 1.20f, 0f), 0.80f, new Vector3(0f, 2.00f, 0f), 8, PaletteColor.FoliageGreen, PaletteColor.FoliageGreen);

            // Canopy Tier 2 (middle)
            mb.AddCone(new Vector3(0f, 1.85f, 0f), 0.65f, new Vector3(0f, 2.65f, 0f), 8, PaletteColor.FoliageLight, PaletteColor.FoliageLight);

            // Canopy Tier 3 (top)
            mb.AddCone(new Vector3(0f, 2.45f, 0f), 0.45f, new Vector3(0f, 3.25f, 0f), 8, PaletteColor.FoliageGreen, PaletteColor.FoliageGreen);

            // Crown finial tip
            mb.AddCone(new Vector3(0f, 3.10f, 0f), 0.18f, new Vector3(0f, 3.35f, 0f), 5, PaletteColor.FoliageLight, PaletteColor.FoliageLight);

            return mb.Build("Mesh_YardKit_SmallTree");
        }

        private static Mesh BuildToolRackMesh()
        {
            var mb = new MeshBuilder();

            // 2 A-Frame end legs (Left & Right)
            float[] frameXs = { -0.65f, 0.65f };
            for (int f = 0; f < frameXs.Length; f++)
            {
                float fx = frameXs[f];
                // Diagonal front & back legs
                mb.AddOrientedBox(new Vector3(fx, 0.80f, -0.22f), new Vector3(0.08f, 1.62f, 0.08f), Quaternion.Euler(14f, 0f, 0f), PaletteColor.TimberBase);
                mb.AddOrientedBox(new Vector3(fx, 0.80f,  0.22f), new Vector3(0.08f, 1.62f, 0.08f), Quaternion.Euler(-14f, 0f, 0f), PaletteColor.TimberBase);
                // Bottom spreader
                mb.AddBox(new Vector3(fx, 0.18f, 0f), new Vector3(0.08f, 0.08f, 0.68f), PaletteColor.TimberDark);
                // Mid spreader
                mb.AddBox(new Vector3(fx, 0.85f, 0f), new Vector3(0.08f, 0.06f, 0.40f), PaletteColor.TimberDark);
            }

            // Top ridge beam
            mb.AddBox(new Vector3(0f, 1.58f, 0f), new Vector3(1.50f, 0.10f, 0.10f), PaletteColor.TimberBase);

            // Lower shelf planks
            mb.AddBox(new Vector3(0f, 0.22f, -0.15f), new Vector3(1.28f, 0.04f, 0.14f), PaletteColor.TimberLight);
            mb.AddBox(new Vector3(0f, 0.22f,  0.00f), new Vector3(1.28f, 0.04f, 0.14f), PaletteColor.TimberLight);
            mb.AddBox(new Vector3(0f, 0.22f,  0.15f), new Vector3(1.28f, 0.04f, 0.14f), PaletteColor.TimberLight);

            // Small tool crate on shelf
            mb.AddBox(new Vector3(-0.35f, 0.36f, 0f), new Vector3(0.40f, 0.22f, 0.30f), PaletteColor.TimberBase);

            // Metal tool hanging rail
            mb.AddBox(new Vector3(0f, 1.15f, -0.12f), new Vector3(1.30f, 0.06f, 0.04f), PaletteColor.MetalIron);

            // Hanging Tools:
            // 1. Hammer (Timber handle + steel head)
            mb.AddBox(new Vector3(-0.40f, 0.95f, -0.14f), new Vector3(0.03f, 0.34f, 0.03f), PaletteColor.TimberLight);
            mb.AddBox(new Vector3(-0.40f, 1.10f, -0.14f), new Vector3(0.12f, 0.05f, 0.05f), PaletteColor.MetalSteel);

            // 2. Open-ended Wrench (Metal steel)
            mb.AddBox(new Vector3(-0.15f, 0.95f, -0.14f), new Vector3(0.04f, 0.32f, 0.02f), PaletteColor.MetalSteel);
            mb.AddBox(new Vector3(-0.15f, 1.10f, -0.14f), new Vector3(0.10f, 0.06f, 0.03f), PaletteColor.MetalHighlight);

            // 3. Hand Saw (Skyline Teal handle + steel blade)
            mb.AddBox(new Vector3(0.15f, 0.92f, -0.14f), new Vector3(0.10f, 0.38f, 0.02f), PaletteColor.MetalSteel);
            mb.AddBox(new Vector3(0.15f, 1.12f, -0.14f), new Vector3(0.10f, 0.08f, 0.04f), PaletteColor.TealSkyline);

            // 4. Shovel (Shaft + steel scoop)
            mb.AddBox(new Vector3(0.42f, 0.90f, -0.14f), new Vector3(0.03f, 0.44f, 0.03f), PaletteColor.TimberDark);
            mb.AddBox(new Vector3(0.42f, 0.68f, -0.14f), new Vector3(0.14f, 0.16f, 0.03f), PaletteColor.MetalSteel);

            return mb.Build("Mesh_YardKit_ToolRack");
        }

        private static Mesh BuildPavingSlabMesh()
        {
            var mb = new MeshBuilder();

            // Dark mortar sub-base
            mb.AddBox(new Vector3(0f, 0.03f, 0f), new Vector3(1.58f, 0.06f, 1.58f), PaletteColor.StoneDark);

            // 4 Interlocking flagstones
            // Paver 1: Top-Left (Base Stone)
            mb.AddBox(new Vector3(-0.35f, 0.08f,  0.30f), new Vector3(0.78f, 0.06f, 0.88f), PaletteColor.StoneBase);

            // Paver 2: Top-Right (Light Limestone)
            mb.AddBox(new Vector3( 0.42f, 0.08f,  0.40f), new Vector3(0.66f, 0.06f, 0.68f), PaletteColor.StoneLight);

            // Paver 3: Bottom-Right (Slate)
            mb.AddBox(new Vector3( 0.38f, 0.08f, -0.38f), new Vector3(0.74f, 0.06f, 0.78f), PaletteColor.StoneSlate);

            // Paver 4: Bottom-Left (Light Limestone)
            mb.AddBox(new Vector3(-0.38f, 0.08f, -0.48f), new Vector3(0.72f, 0.06f, 0.58f), PaletteColor.StoneLight);

            // Skyline Teal accent survey mark on corner
            mb.AddBox(new Vector3(-0.68f, 0.11f, -0.68f), new Vector3(0.08f, 0.01f, 0.08f), PaletteColor.TealSkyline);

            return mb.Build("Mesh_YardKit_PavingSlab");
        }

        private static Mesh BuildWallModuleMesh()
        {
            var mb = new MeshBuilder();

            // Lower Ashlar Stone Foundation
            mb.AddBox(new Vector3(-0.15f, 0.08f, 0f), new Vector3(2.10f, 0.16f, 0.42f), PaletteColor.StoneDark);
            mb.AddBox(new Vector3(-0.15f, 0.42f, 0f), new Vector3(2.05f, 0.52f, 0.36f), PaletteColor.StoneBase);
            mb.AddBox(new Vector3(-0.15f, 0.72f, 0f), new Vector3(2.10f, 0.08f, 0.38f), PaletteColor.StoneLight);

            // Upper Horizontal Timber Clapboard Siding (3 tiers)
            mb.AddBox(new Vector3(-0.15f, 0.95f, 0f), new Vector3(2.00f, 0.36f, 0.22f), PaletteColor.TimberLight);
            mb.AddBox(new Vector3(-0.15f, 1.30f, 0f), new Vector3(2.00f, 0.36f, 0.22f), PaletteColor.TimberBase);
            mb.AddBox(new Vector3(-0.15f, 1.65f, 0f), new Vector3(2.00f, 0.36f, 0.22f), PaletteColor.TimberLight);

            // Timber top coping beam
            mb.AddBox(new Vector3(-0.15f, 1.88f, 0f), new Vector3(2.04f, 0.10f, 0.26f), PaletteColor.TimberDark);

            // Right-side Buttress Pilaster Column
            float pilasterX = 1.05f;
            mb.AddBox(new Vector3(pilasterX, 0.12f, 0f), new Vector3(0.42f, 0.24f, 0.46f), PaletteColor.StoneDark);
            mb.AddBox(new Vector3(pilasterX, 0.98f, 0f), new Vector3(0.36f, 1.50f, 0.40f), PaletteColor.StoneLight);
            mb.AddBox(new Vector3(pilasterX, 1.78f, 0f), new Vector3(0.42f, 0.12f, 0.44f), PaletteColor.StoneBase);

            // Skyline Teal Pyramid Crest Stone
            mb.AddCone(new Vector3(pilasterX, 1.84f, 0f), 0.22f, new Vector3(pilasterX, 2.06f, 0f), 4, PaletteColor.TealSkyline, PaletteColor.TealLight);

            return mb.Build("Mesh_YardKit_WallModule");
        }
    }
}
