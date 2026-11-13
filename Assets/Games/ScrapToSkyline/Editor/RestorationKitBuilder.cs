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
    public static class RestorationKitBuilder
    {
        private const string RootDir = "Assets/Games/ScrapToSkyline/Content/Art/RestorationKit";
        private const string MatDir = RootDir + "/Materials";
        private const string MeshDir = RootDir + "/Meshes";
        private const string PrefabDir = RootDir + "/Prefabs";
        private const string TexDir = RootDir + "/Textures";
        private const string ScenePath = RootDir + "/RestorationKitPreview.unity";
        private const string PalettePath = TexDir + "/T_RestorationKit_Palette.png";
        private const string MaterialPath = MatDir + "/MAT_RestorationKit_Shared.mat";
        private const string PedestalMaterialPath = MatDir + "/MAT_RestorationKit_NeutralPedestal.mat";

        public enum PaletteColor
        {
            // Row 0: Warm Wood & Timber
            WoodWarm = 0,      // c=0, r=0: Rich honey cedar (#C4722A) - restored timber
            WoodLight = 1,     // c=1, r=0: Polished golden pine (#E5A84B) - restored seat slats & trim
            WoodDamaged = 2,   // c=2, r=0: Weathered driftwood (#78604F) - damaged broken timber
            WoodEnd = 3,       // c=3, r=0: Light cut grain (#F2D099) - cut timber ends & dowels

            // Row 1: Stone & Masonry
            StoneClean = 4,    // c=0, r=1: Pale limestone (#D2C8BC) - restored pillars & plinths
            StonePaving = 5,   // c=1, r=1: Slate grey (#A89F95) - capitals, coping stones
            StoneDamaged = 6,  // c=2, r=1: Weathered dark masonry (#5C554D) - damaged cracked stone
            StoneDarkSoil = 7, // c=3, r=1: Rich dark loam (#4A3C31) - planter soil

            // Row 2: Metal & Accents
            MetalFrame = 8,    // c=0, r=2: Architectural steel (#6886A2) - restored frame & posts
            MetalGold = 9,     // c=1, r=2: Polished brass/gold (#E5B834) - pavilion spire finial & bolts
            MetalDamaged = 10, // c=2, r=2: Bent dark iron (#4B4038) - damaged rusted iron
            MetalRust = 11,    // c=3, r=2: Reddish rust (#96432A) - oxidation & broken edges

            // Row 3: Cheerful Signatures (Teal, Fabric & Foliage)
            TealVibrant = 12,  // c=0, r=3: Signature Bridge Race cyan-teal (#0EC4B8) - restored canopy & roofs
            TealHighlight = 13,// c=1, r=3: Sunny cyan highlight (#5CE5DC) - canopy stripes & accents
            FoliageVibrant = 14,// c=2, r=3: Lush apple green (#48B83E) - restored blooming planters
            FoliageDamaged = 15 // c=3, r=3: Wilted dry olive (#8B8842) - damaged dead weeds
        }

        private static readonly Color[] PaletteSwatches = new Color[16]
        {
            // Row 0: Warm Wood & Timber
            new Color(0.769f, 0.447f, 0.165f), // WoodWarm (#C4722A)
            new Color(0.898f, 0.659f, 0.294f), // WoodLight (#E5A84B)
            new Color(0.471f, 0.376f, 0.310f), // WoodDamaged (#78604F)
            new Color(0.949f, 0.816f, 0.600f), // WoodEnd (#F2D099)

            // Row 1: Stone & Masonry
            new Color(0.824f, 0.784f, 0.737f), // StoneClean (#D2C8BC)
            new Color(0.659f, 0.624f, 0.584f), // StonePaving (#A89F95)
            new Color(0.361f, 0.333f, 0.302f), // StoneDamaged (#5C554D)
            new Color(0.290f, 0.235f, 0.192f), // StoneDarkSoil (#4A3C31)

            // Row 2: Metal & Accents
            new Color(0.408f, 0.525f, 0.635f), // MetalFrame (#6886A2)
            new Color(0.898f, 0.722f, 0.204f), // MetalGold (#E5B834)
            new Color(0.294f, 0.251f, 0.220f), // MetalDamaged (#4B4038)
            new Color(0.588f, 0.263f, 0.165f), // MetalRust (#96432A)

            // Row 3: Cheerful Signatures (Teal, Fabric & Foliage)
            new Color(0.055f, 0.769f, 0.722f), // TealVibrant (#0EC4B8)
            new Color(0.361f, 0.898f, 0.863f), // TealHighlight (#5CE5DC)
            new Color(0.282f, 0.722f, 0.243f), // FoliageVibrant (#48B83E)
            new Color(0.545f, 0.533f, 0.259f)  // FoliageDamaged (#8B8842)
        };

        [MenuItem("ScrapToSkyline/Restoration Kit/Build All")]
        public static void BuildAll()
        {
            string prevScene = EditorSceneManager.GetActiveScene().path;
            try
            {
                Debug.Log("[RestorationKitBuilder] Starting Restoration Kit build...");
                EnsureDirectories();

                Texture2D paletteTex = CreatePaletteTexture();
                Material sharedMat = CreateSharedMaterial(paletteTex);
                Material neutralPedestalMat = CreateNeutralPedestalMaterial();

                var prefabs = new Dictionary<string, GameObject>();

                prefabs["Bench_Restored"] = BuildVisualPrefab("Bench_Restored", BuildBenchRestoredMesh(), sharedMat);
                prefabs["Bench_Damaged"] = BuildVisualPrefab("Bench_Damaged", BuildBenchDamagedMesh(), sharedMat);
                prefabs["Awning_Restored"] = BuildVisualPrefab("Awning_Restored", BuildAwningRestoredMesh(), sharedMat);
                prefabs["Awning_Damaged"] = BuildVisualPrefab("Awning_Damaged", BuildAwningDamagedMesh(), sharedMat);
                prefabs["Pavilion_Restored"] = BuildVisualPrefab("Pavilion_Restored", BuildPavilionRestoredMesh(), sharedMat);
                prefabs["Pavilion_Damaged"] = BuildVisualPrefab("Pavilion_Damaged", BuildPavilionDamagedMesh(), sharedMat);

                CreatePreviewScene(prefabs, neutralPedestalMat);

                AssetDatabase.SaveAssets();
                AssetDatabase.Refresh();

                RenderScreenshots();

                Debug.Log($"[RestorationKitBuilder] Build complete! Created {prefabs.Count} visual prefabs using 1 shared material.");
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
                AssetDatabase.CreateFolder(parent, "RestorationKit");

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
            tex.name = "T_RestorationKit_Palette";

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
                mat.name = "MAT_RestorationKit_Shared";
                AssetDatabase.CreateAsset(mat, MaterialPath);
            }

            mat.SetTexture("_BaseMap", paletteTex);
            mat.SetColor("_BaseColor", Color.white);
            if (mat.HasProperty("_Smoothness"))
                mat.SetFloat("_Smoothness", 0.20f);
            if (mat.HasProperty("_Metallic"))
                mat.SetFloat("_Metallic", 0.0f);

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
                mat.name = "MAT_RestorationKit_NeutralPedestal";
                AssetDatabase.CreateAsset(mat, PedestalMaterialPath);
            }

            const string whitePath = TexDir + "/T_NeutralWhite.png";
            var white = new Texture2D(2,2,TextureFormat.RGB24,false);
            try
            {
                white.SetPixels(new[]{Color.white,Color.white,Color.white,Color.white});white.Apply();
                File.WriteAllBytes(whitePath,white.EncodeToPNG());
            }
            finally { UnityEngine.Object.DestroyImmediate(white); }
            AssetDatabase.ImportAsset(whitePath,ImportAssetOptions.ForceSynchronousImport);
            mat.SetTexture("_BaseMap",AssetDatabase.LoadAssetAtPath<Texture2D>(whitePath));
            mat.SetColor("_BaseColor", new Color(0.28f, 0.30f, 0.33f));
            if (mat.HasProperty("_Smoothness"))
                mat.SetFloat("_Smoothness", 0.10f);

            EditorUtility.SetDirty(mat);
            return mat;
        }

        private static Mesh SaveOrUpdateMesh(Mesh newMesh, string assetName)
        {
            string meshAssetPath = $"{MeshDir}/{assetName}.asset";
            Mesh existing = AssetDatabase.LoadAssetAtPath<Mesh>(meshAssetPath);
            if (existing != null)
            {
                existing.Clear();
                existing.name = assetName;
                existing.SetVertices(newMesh.vertices);
                existing.SetNormals(newMesh.normals);
                existing.SetUVs(0, newMesh.uv);
                existing.SetTriangles(newMesh.triangles, 0);
                existing.RecalculateNormals();
                existing.RecalculateBounds();
                EditorUtility.SetDirty(existing);
                return existing;
            }
            else
            {
                AssetDatabase.CreateAsset(newMesh, meshAssetPath);
                return newMesh;
            }
        }

        private static GameObject BuildVisualPrefab(string prefabName, Mesh mesh, Material mat)
        {
            string assetName = $"Mesh_{prefabName}";
            Mesh savedMesh = SaveOrUpdateMesh(mesh, assetName);

            GameObject go = new GameObject(prefabName);
            var mf = go.AddComponent<MeshFilter>();
            mf.sharedMesh = savedMesh;
            var mr = go.AddComponent<MeshRenderer>();
            mr.sharedMaterial = mat;
            mr.shadowCastingMode = ShadowCastingMode.Off;
            mr.receiveShadows = false;

            // STRICT NON-COLLIDING CONTRACT: Zero Colliders, Zero Rigidbodies, Zero MonoBehaviours!

            string prefabPath = $"{PrefabDir}/{prefabName}.prefab";
            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(go, prefabPath);
            UnityEngine.Object.DestroyImmediate(go);

            Debug.Log($"[RestorationKitBuilder] Saved visual prefab {prefabName}: {savedMesh.vertexCount} verts, {savedMesh.triangles.Length / 3} tris");
            return prefab;
        }

        private static void CreatePreviewScene(Dictionary<string, GameObject> prefabs, Material neutralPedestalMat)
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            // Ground plane: Neutral single-colour surface (NO texture atlas tiling!)
            GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Cube);
            ground.name = "Showcase_Ground";
            ground.transform.position = new Vector3(0.2f, -0.3f, 0f);
            ground.transform.localScale = new Vector3(18f, 0.6f, 12f);
            ground.GetComponent<MeshRenderer>().sharedMaterial = neutralPedestalMat;
            UnityEngine.Object.DestroyImmediate(ground.GetComponent<BoxCollider>());

            // Directional Main Sun Light (warm golden)
            GameObject sunGo = new GameObject("Showcase_Sun");
            var sun = sunGo.AddComponent<Light>();
            sun.type = LightType.Directional;
            sun.color = new Color(1.0f, 0.96f, 0.90f);
            sun.intensity = 1.20f;
            sunGo.transform.rotation = Quaternion.Euler(46f, -30f, 0f);

            // Directional Fill Light (soft sky cool)
            GameObject fillGo = new GameObject("Showcase_Fill");
            var fill = fillGo.AddComponent<Light>();
            fill.type = LightType.Directional;
            fill.color = new Color(0.72f, 0.82f, 0.95f);
            fill.intensity = 0.45f;
            fillGo.transform.rotation = Quaternion.Euler(20f, 145f, 0f);

            // 6 Pedestals with delivery pad markings
            // Top row: Restored (z = 2.4)
            // Bottom row: Damaged (z = -2.4)
            // Column 0: Bench (x = -4.8)
            // Column 1: Awning (x = 0.0)
            // Column 2: Pavilion (x = 5.0)

            Vector3[] positions = new Vector3[]
            {
                new Vector3(-4.8f, 0f,  2.4f), // 0: Bench_Restored
                new Vector3(-4.8f, 0f, -2.4f), // 1: Bench_Damaged
                new Vector3( 0.0f, 0f,  2.4f), // 2: Awning_Restored
                new Vector3( 0.0f, 0f, -2.4f), // 3: Awning_Damaged
                new Vector3( 5.0f, 0f,  2.4f), // 4: Pavilion_Restored
                new Vector3( 5.0f, 0f, -2.4f), // 5: Pavilion_Damaged
            };

            string[] prefabKeys = new string[]
            {
                "Bench_Restored",
                "Bench_Damaged",
                "Awning_Restored",
                "Awning_Damaged",
                "Pavilion_Restored",
                "Pavilion_Damaged"
            };

            Vector3[] padSizes = new Vector3[]
            {
                new Vector3(2.4f, 0.06f, 1.4f), // Bench pad
                new Vector3(2.4f, 0.06f, 1.4f),
                new Vector3(2.6f, 0.06f, 2.6f), // Awning pad
                new Vector3(2.6f, 0.06f, 2.6f),
                new Vector3(3.0f, 0.06f, 3.0f), // Pavilion pad
                new Vector3(3.0f, 0.06f, 3.0f)
            };

            for (int i = 0; i < prefabKeys.Length; i++)
            {
                string key = prefabKeys[i];
                Vector3 pos = positions[i];

                // Decorative sub-pad
                GameObject pad = GameObject.CreatePrimitive(PrimitiveType.Cube);
                pad.name = $"Pad_{key}";
                pad.transform.position = pos + new Vector3(0f, 0.03f, 0f);
                pad.transform.localScale = padSizes[i];
                pad.GetComponent<MeshRenderer>().sharedMaterial = neutralPedestalMat;
                UnityEngine.Object.DestroyImmediate(pad.GetComponent<BoxCollider>());

                if (prefabs.TryGetValue(key, out GameObject prefabAsset) && prefabAsset != null)
                {
                    GameObject inst = (GameObject)PrefabUtility.InstantiatePrefab(prefabAsset);
                    inst.transform.position = pos + new Vector3(0f, 0.06f, 0f);
                    inst.transform.rotation = Quaternion.identity;
                }
            }

            // Cameras Setup:
            // 1. Contact Sheet Camera (Full wide landscape framing all 6 assets with generous padding on all 4 sides)
            CreateCamera("Camera_ContactSheet", new Vector3(0.2f, 18.0f, -14.0f), Quaternion.Euler(44f, 0f, 0f), 10.5f, CameraClearFlags.SolidColor, new Color(0.20f, 0.23f, 0.27f, 1.0f));

            // 2. Bench Pair Camera (Portrait framing damaged vs restored bench with clean margins)
            CreateCamera("Camera_BenchPair", new Vector3(-4.8f, 7.5f, -6.0f), Quaternion.Euler(42f, 0f, 0f), 4.2f, CameraClearFlags.SolidColor, new Color(0.22f, 0.25f, 0.29f, 1.0f));

            // 3. Awning Pair Camera (Portrait framing damaged vs restored awning with clean margins)
            CreateCamera("Camera_AwningPair", new Vector3(0.0f, 10.0f, -8.0f), Quaternion.Euler(45f, 0f, 0f), 5.8f, CameraClearFlags.SolidColor, new Color(0.22f, 0.25f, 0.29f, 1.0f));

            // 4. Pavilion Pair Camera (Portrait framing damaged vs restored pavilion with clean margins around spire)
            CreateCamera("Camera_PavilionPair", new Vector3(5.0f, 11.5f, -9.0f), Quaternion.Euler(45f, 0f, 0f), 6.8f, CameraClearFlags.SolidColor, new Color(0.22f, 0.25f, 0.29f, 1.0f));

            // 5. Overview Portrait Camera (Portrait overview of all 6 assets in a vertical arrangement)
            CreateCamera("Camera_AllPortrait", new Vector3(0.2f, 21.0f, -16.5f), Quaternion.Euler(46f, 0f, 0f), 12.0f, CameraClearFlags.SolidColor, new Color(0.20f, 0.23f, 0.27f, 1.0f));

            EditorSceneManager.SaveScene(scene, ScenePath);
            Debug.Log($"[RestorationKitBuilder] Preview scene saved at {ScenePath}");
        }

        private static Camera CreateCamera(string name, Vector3 pos, Quaternion rot, float orthoSize, CameraClearFlags flags, Color bg)
        {
            GameObject camGo = new GameObject(name);
            var cam = camGo.AddComponent<Camera>();
            cam.orthographic = true;
            cam.orthographicSize = orthoSize;
            cam.nearClipPlane = 0.1f;
            cam.farClipPlane = 80f;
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

            string targetDir = Path.GetFullPath(Path.Combine(Application.dataPath, "../Docs/Screenshots/restoration-kit"));
            if (!Directory.Exists(targetDir))
                Directory.CreateDirectory(targetDir);

            string parentTargetDir = targetDir;
            if (!Directory.Exists(parentTargetDir))
                Directory.CreateDirectory(parentTargetDir);

            // 1. Contact Sheet (1920x1080 landscape)
            RenderCamToPNG("Camera_ContactSheet", 1920, 1080, "restoration-kit-contact-sheet.png", targetDir, parentTargetDir);

            // 2. Bench Pair (1080x1920 portrait)
            RenderCamToPNG("Camera_BenchPair", 1080, 1920, "restoration-kit-bench-preview.png", targetDir, parentTargetDir);

            // 3. Awning Pair (1080x1920 portrait)
            RenderCamToPNG("Camera_AwningPair", 1080, 1920, "restoration-kit-awning-preview.png", targetDir, parentTargetDir);

            // 4. Pavilion Pair (1080x1920 portrait)
            RenderCamToPNG("Camera_PavilionPair", 1080, 1920, "restoration-kit-pavilion-preview.png", targetDir, parentTargetDir);

            // 5. All Portrait Overview (1080x1920 portrait)
            RenderCamToPNG("Camera_AllPortrait", 1080, 1920, "restoration-kit-all-preview.png", targetDir, parentTargetDir);
        }

        private static void RenderCamToPNG(string camName, int width, int height, string filename, string targetDir, string parentDir)
        {
            GameObject camGo = GameObject.Find(camName);
            if (camGo == null)
            {
                Debug.LogWarning($"[RestorationKitBuilder] Camera {camName} not found.");
                return;
            }

            Camera cam = camGo.GetComponent<Camera>();
            // Explicit binding prevents a previous palette draw from supplying the neutral
            // primitive's texture during manual batch-mode preview rendering.
            foreach(var renderer in UnityEngine.Object.FindObjectsByType<MeshRenderer>(FindObjectsSortMode.None))
            {
                if(renderer.sharedMaterial == null || renderer.sharedMaterial.name != "MAT_RestorationKit_NeutralPedestal") continue;
                var block = new MaterialPropertyBlock();
                block.SetTexture("_BaseMap",AssetDatabase.LoadAssetAtPath<Texture2D>(TexDir+"/T_NeutralWhite.png"));
                block.SetColor("_BaseColor",new Color(.28f,.30f,.33f));renderer.SetPropertyBlock(block);
            }
            var rt = new RenderTexture(width, height, 24, RenderTextureFormat.ARGB32);
            var previousActive = RenderTexture.active;
            var previousTarget = cam.targetTexture;
            Texture2D tex = null;
            byte[] bytes;
            try
            {
                cam.targetTexture = rt; cam.Render(); RenderTexture.active = rt;
                tex = new Texture2D(width,height,TextureFormat.RGB24,false);
                tex.ReadPixels(new Rect(0,0,width,height),0,0);tex.Apply();bytes=tex.EncodeToPNG();
            }
            finally
            {
                cam.targetTexture=previousTarget;RenderTexture.active=previousActive;
                if(tex!=null)UnityEngine.Object.DestroyImmediate(tex);
                rt.Release();UnityEngine.Object.DestroyImmediate(rt);
            }

            string path1 = Path.Combine(targetDir, filename);
            File.WriteAllBytes(path1, bytes);

            try
            {
                string path2 = Path.Combine(parentDir, filename);
                File.WriteAllBytes(path2, bytes);
            }
            catch (Exception ex)
            {
                Debug.LogWarning($"[RestorationKitBuilder] Could not mirror {filename}: {ex.Message}");
            }

            Debug.Log($"[RestorationKitBuilder] Saved screenshot {filename} ({bytes.Length} bytes, {width}x{height})");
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

                // Front (+Z local)
                AddQuad(p001, p011, p111, p101, color);
                // Back (-Z local)
                AddQuad(p100, p110, p010, p000, color);
                // Right (+X local)
                AddQuad(p101, p111, p110, p100, color);
                // Left (-X local)
                AddQuad(p000, p010, p011, p001, color);
                // Top (+Y local)
                AddQuad(p011, p010, p110, p111, color);
                // Bottom (-Y local)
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
        // 6 PROCEDURAL MESH GENERATORS
        // =========================================================================================

        // 1. BENCH RESTORED
        private static Mesh BuildBenchRestoredMesh()
        {
            var mb = new MeshBuilder();

            // Legs: 2 Cast Iron Trestles at x = +-0.60m
            float[] legXs = { -0.60f, 0.60f };
            for (int l = 0; l < legXs.Length; l++)
            {
                float lx = legXs[l];
                // Base foot runner
                mb.AddBox(new Vector3(lx, 0.04f, 0f), new Vector3(0.12f, 0.08f, 0.48f), PaletteColor.MetalFrame);
                // Vertical front & back leg columns
                mb.AddBox(new Vector3(lx, 0.24f, -0.18f), new Vector3(0.10f, 0.36f, 0.10f), PaletteColor.MetalFrame);
                mb.AddBox(new Vector3(lx, 0.24f,  0.18f), new Vector3(0.10f, 0.36f, 0.10f), PaletteColor.MetalFrame);
                // Seat bearer plate
                mb.AddBox(new Vector3(lx, 0.42f, 0f), new Vector3(0.11f, 0.06f, 0.46f), PaletteColor.MetalFrame);
                // Angled backrest bracket
                mb.AddOrientedBox(new Vector3(lx, 0.64f, -0.18f), new Vector3(0.08f, 0.42f, 0.08f), Quaternion.Euler(-14f, 0f, 0f), PaletteColor.MetalFrame);
                // Curved Armrest (TealVibrant)
                mb.AddBox(new Vector3(lx, 0.58f, 0.04f), new Vector3(0.09f, 0.05f, 0.36f), PaletteColor.TealVibrant);
                mb.AddBox(new Vector3(lx, 0.52f, 0.20f), new Vector3(0.08f, 0.12f, 0.06f), PaletteColor.TealVibrant);
            }

            // Central longitudinal lower stretcher beam
            mb.AddBox(new Vector3(0f, 0.14f, 0f), new Vector3(1.28f, 0.06f, 0.06f), PaletteColor.MetalFrame);

            // Seat Slats: 4 horizontal timber planks (WoodWarm and WoodLight) spanning 1.58m
            float[] slatZs = { -0.16f, -0.05f, 0.06f, 0.17f };
            for (int s = 0; s < slatZs.Length; s++)
            {
                PaletteColor col = (s % 2 == 0) ? PaletteColor.WoodWarm : PaletteColor.WoodLight;
                mb.AddBox(new Vector3(0f, 0.46f, slatZs[s]), new Vector3(1.58f, 0.05f, 0.09f), col);
            }

            // Backrest Slats: 3 horizontal timber planks at angled incline
            float[] backYs = { 0.56f, 0.68f, 0.80f };
            float[] backZs = { -0.16f, -0.19f, -0.22f };
            for (int b = 0; b < backYs.Length; b++)
            {
                PaletteColor col = (b % 2 == 0) ? PaletteColor.WoodLight : PaletteColor.WoodWarm;
                mb.AddOrientedBox(new Vector3(0f, backYs[b], backZs[b]), new Vector3(1.58f, 0.09f, 0.04f), Quaternion.Euler(-14f, 0f, 0f), col);
            }

            // Decorative Brass / Gold mounting bolts
            mb.AddBox(new Vector3(-0.60f, 0.47f, -0.16f), new Vector3(0.04f, 0.04f, 0.04f), PaletteColor.MetalGold);
            mb.AddBox(new Vector3( 0.60f, 0.47f, -0.16f), new Vector3(0.04f, 0.04f, 0.04f), PaletteColor.MetalGold);
            mb.AddBox(new Vector3(-0.60f, 0.81f, -0.21f), new Vector3(0.04f, 0.04f, 0.04f), PaletteColor.MetalGold);
            mb.AddBox(new Vector3( 0.60f, 0.81f, -0.21f), new Vector3(0.04f, 0.04f, 0.04f), PaletteColor.MetalGold);

            return mb.Build("Mesh_Bench_Restored");
        }

        // 2. BENCH DAMAGED
        private static Mesh BuildBenchDamagedMesh()
        {
            var mb = new MeshBuilder();

            // Left leg stands weathered in MetalDamaged
            float lx = -0.60f;
            mb.AddBox(new Vector3(lx, 0.04f, 0f), new Vector3(0.12f, 0.08f, 0.48f), PaletteColor.MetalDamaged);
            mb.AddBox(new Vector3(lx, 0.24f, -0.18f), new Vector3(0.10f, 0.36f, 0.10f), PaletteColor.MetalDamaged);
            mb.AddBox(new Vector3(lx, 0.24f,  0.18f), new Vector3(0.10f, 0.36f, 0.10f), PaletteColor.MetalDamaged);
            mb.AddBox(new Vector3(lx, 0.42f, 0f), new Vector3(0.11f, 0.06f, 0.46f), PaletteColor.MetalDamaged);
            mb.AddOrientedBox(new Vector3(lx, 0.64f, -0.18f), new Vector3(0.08f, 0.42f, 0.08f), Quaternion.Euler(-14f, 0f, 0f), PaletteColor.MetalDamaged);

            // Right leg is tilted 8 degrees inward with cracked stone wedge
            float rx = 0.60f;
            Quaternion tilt = Quaternion.Euler(0f, 0f, -8f);
            mb.AddBox(new Vector3(rx, 0.03f, 0f), new Vector3(0.20f, 0.06f, 0.24f), PaletteColor.StoneDamaged); // Cracked stone shim
            mb.AddOrientedBox(new Vector3(rx, 0.07f, 0f), new Vector3(0.12f, 0.08f, 0.48f), tilt, PaletteColor.MetalDamaged);
            mb.AddOrientedBox(new Vector3(rx - 0.02f, 0.25f, -0.18f), new Vector3(0.10f, 0.34f, 0.10f), tilt, PaletteColor.MetalDamaged);
            mb.AddOrientedBox(new Vector3(rx - 0.02f, 0.25f,  0.18f), new Vector3(0.10f, 0.34f, 0.10f), tilt, PaletteColor.MetalDamaged);
            mb.AddOrientedBox(new Vector3(rx - 0.04f, 0.42f, 0f), new Vector3(0.11f, 0.06f, 0.46f), tilt, PaletteColor.MetalDamaged);
            mb.AddOrientedBox(new Vector3(rx - 0.06f, 0.64f, -0.18f), new Vector3(0.08f, 0.42f, 0.08f), Quaternion.Euler(-14f, 0f, -8f), PaletteColor.MetalDamaged);

            // Broken / rusted lower stretcher
            mb.AddBox(new Vector3(-0.25f, 0.14f, 0f), new Vector3(0.70f, 0.05f, 0.05f), PaletteColor.MetalDamaged);
            mb.AddBox(new Vector3( 0.20f, 0.08f, 0f), new Vector3(0.35f, 0.05f, 0.05f), PaletteColor.MetalRust);

            // Seat Slats (Damaged State):
            // Slat 0: Front slat intact but weathered
            mb.AddBox(new Vector3(-0.02f, 0.45f, 0.17f), new Vector3(1.54f, 0.05f, 0.09f), PaletteColor.WoodDamaged);

            // Slat 1: Snapped in half (only left 0.85m remains)
            mb.AddBox(new Vector3(-0.35f, 0.45f, 0.06f), new Vector3(0.85f, 0.05f, 0.09f), PaletteColor.WoodDamaged);
            mb.AddCone(new Vector3(0.08f, 0.45f, 0.06f), 0.04f, new Vector3(0.15f, 0.45f, 0.06f), 4, PaletteColor.WoodEnd, PaletteColor.WoodDamaged);

            // Slat 2: Missing entirely! Exposed rusty frame hole:
            mb.AddBox(new Vector3(-0.60f, 0.44f, -0.05f), new Vector3(0.06f, 0.03f, 0.06f), PaletteColor.MetalRust);
            mb.AddBox(new Vector3( 0.58f, 0.43f, -0.05f), new Vector3(0.06f, 0.03f, 0.06f), PaletteColor.MetalRust);

            // Slat 3: Detached on right and sagging downward to the ground
            mb.AddOrientedBox(new Vector3(-0.05f, 0.32f, -0.16f), new Vector3(1.40f, 0.05f, 0.09f), Quaternion.Euler(0f, 0f, 15f), PaletteColor.WoodDamaged);

            // Backrest Slats (Damaged State):
            // Bottom slat intact
            mb.AddOrientedBox(new Vector3(0f, 0.56f, -0.16f), new Vector3(1.54f, 0.09f, 0.04f), Quaternion.Euler(-14f, 0f, 0f), PaletteColor.WoodDamaged);

            // Middle slat missing
            mb.AddBox(new Vector3(-0.60f, 0.68f, -0.19f), new Vector3(0.05f, 0.04f, 0.04f), PaletteColor.MetalRust);

            // Top slat splintered at x = 0.1
            mb.AddOrientedBox(new Vector3(-0.32f, 0.80f, -0.22f), new Vector3(0.88f, 0.09f, 0.04f), Quaternion.Euler(-14f, 0f, 0f), PaletteColor.WoodDamaged);
            mb.AddCone(new Vector3(0.12f, 0.80f, -0.22f), 0.04f, new Vector3(0.19f, 0.79f, -0.22f), 4, PaletteColor.WoodEnd, PaletteColor.WoodDamaged);

            // Fallen debris plank on ground
            mb.AddOrientedBox(new Vector3(0.20f, 0.03f, 0.08f), new Vector3(0.72f, 0.04f, 0.09f), Quaternion.Euler(0f, 25f, 0f), PaletteColor.WoodDamaged);

            return mb.Build("Mesh_Bench_Damaged");
        }

        // 3. AWNING RESTORED
        private static Mesh BuildAwningRestoredMesh()
        {
            var mb = new MeshBuilder();

            // 4 Tubular steel posts at x = +-0.90m, z = +-0.90m, height 2.0m
            float[] pxs = { -0.90f, 0.90f };
            float[] pzs = { -0.90f, 0.90f };
            for (int x = 0; x < pxs.Length; x++)
            {
                for (int z = 0; z < pzs.Length; z++)
                {
                    float px = pxs[x];
                    float pz = pzs[z];

                    // Flared limestone base plinth
                    mb.AddBox(new Vector3(px, 0.08f, pz), new Vector3(0.24f, 0.16f, 0.24f), PaletteColor.StoneClean);
                    // Square steel post
                    mb.AddBox(new Vector3(px, 1.05f, pz), new Vector3(0.14f, 1.94f, 0.14f), PaletteColor.MetalFrame);
                    // Gold post-top finial cap
                    mb.AddCone(new Vector3(px, 2.05f, pz), 0.10f, new Vector3(px, 2.18f, pz), 4, PaletteColor.MetalGold, PaletteColor.MetalGold);
                }
            }

            // 4 Perimeter header beams at y = 1.96m
            mb.AddBox(new Vector3(0f, 1.96f, -0.90f), new Vector3(1.94f, 0.12f, 0.14f), PaletteColor.MetalFrame);
            mb.AddBox(new Vector3(0f, 1.96f,  0.90f), new Vector3(1.94f, 0.12f, 0.14f), PaletteColor.MetalFrame);
            mb.AddBox(new Vector3(-0.90f, 1.96f, 0f), new Vector3(0.14f, 0.12f, 1.94f), PaletteColor.MetalFrame);
            mb.AddBox(new Vector3( 0.90f, 1.96f, 0f), new Vector3(0.14f, 0.12f, 1.94f), PaletteColor.MetalFrame);

            // 4 Diagonal corner knee braces
            mb.AddOrientedBox(new Vector3(-0.72f, 1.82f, -0.90f), new Vector3(0.32f, 0.06f, 0.06f), Quaternion.Euler(0f, 0f,  45f), PaletteColor.MetalFrame);
            mb.AddOrientedBox(new Vector3( 0.72f, 1.82f, -0.90f), new Vector3(0.32f, 0.06f, 0.06f), Quaternion.Euler(0f, 0f, -45f), PaletteColor.MetalFrame);
            mb.AddOrientedBox(new Vector3(-0.72f, 1.82f,  0.90f), new Vector3(0.32f, 0.06f, 0.06f), Quaternion.Euler(0f, 0f,  45f), PaletteColor.MetalFrame);
            mb.AddOrientedBox(new Vector3( 0.72f, 1.82f,  0.90f), new Vector3(0.32f, 0.06f, 0.06f), Quaternion.Euler(0f, 0f, -45f), PaletteColor.MetalFrame);

            // Fabric Canopy: 2.2m x 2.2m hip canopy rising to apex at y = 2.30m
            // 4 Sloped roof facets
            Vector3 apex = new Vector3(0f, 2.30f, 0f);
            Vector3 cFL = new Vector3(-1.10f, 2.05f, -1.10f);
            Vector3 cFR = new Vector3( 1.10f, 2.05f, -1.10f);
            Vector3 cBL = new Vector3(-1.10f, 2.05f,  1.10f);
            Vector3 cBR = new Vector3( 1.10f, 2.05f,  1.10f);

            // Sloped panels: Bold cheerful TealVibrant with TealHighlight stripes
            // Front facet (split into 3 colorful panels)
            Vector3 mF1 = Vector3.Lerp(cFL, cFR, 0.33f);
            Vector3 mF2 = Vector3.Lerp(cFL, cFR, 0.67f);
            mb.AddTriangle(cFL, apex, mF1, PaletteColor.TealVibrant);
            mb.AddTriangle(mF1, apex, mF2, PaletteColor.TealHighlight);
            mb.AddTriangle(mF2, apex, cFR, PaletteColor.TealVibrant);

            // Back facet
            Vector3 mB1 = Vector3.Lerp(cBL, cBR, 0.33f);
            Vector3 mB2 = Vector3.Lerp(cBL, cBR, 0.67f);
            mb.AddTriangle(cBR, apex, mB2, PaletteColor.TealVibrant);
            mb.AddTriangle(mB2, apex, mB1, PaletteColor.TealHighlight);
            mb.AddTriangle(mB1, apex, cBL, PaletteColor.TealVibrant);

            // Left & Right facets
            mb.AddTriangle(cBL, apex, cFL, PaletteColor.TealVibrant);
            mb.AddTriangle(cFR, apex, cBR, PaletteColor.TealVibrant);

            // Scalloped decorative valence trim along perimeter eaves
            mb.AddBox(new Vector3(0f, 2.00f, -1.11f), new Vector3(2.20f, 0.10f, 0.03f), PaletteColor.TealHighlight);
            mb.AddBox(new Vector3(0f, 2.00f,  1.11f), new Vector3(2.20f, 0.10f, 0.03f), PaletteColor.TealHighlight);
            mb.AddBox(new Vector3(-1.11f, 2.00f, 0f), new Vector3(0.03f, 0.10f, 2.20f), PaletteColor.TealHighlight);
            mb.AddBox(new Vector3( 1.11f, 2.00f, 0f), new Vector3(0.03f, 0.10f, 2.20f), PaletteColor.TealHighlight);

            // Gold edge bead trim
            mb.AddBox(new Vector3(0f, 1.95f, -1.12f), new Vector3(2.22f, 0.03f, 0.04f), PaletteColor.MetalGold);
            mb.AddBox(new Vector3(0f, 1.95f,  1.12f), new Vector3(2.22f, 0.03f, 0.04f), PaletteColor.MetalGold);

            return mb.Build("Mesh_Awning_Restored");
        }

        // 4. AWNING DAMAGED
        private static Mesh BuildAwningDamagedMesh()
        {
            var mb = new MeshBuilder();

            // 3 Posts stand weathered in MetalDamaged
            // Back-Left, Back-Right, Front-Left
            Vector3[] okPosts = { new Vector3(-0.90f, 0f, 0.90f), new Vector3(0.90f, 0f, 0.90f), new Vector3(-0.90f, 0f, -0.90f) };
            for (int p = 0; p < okPosts.Length; p++)
            {
                float px = okPosts[p].x;
                float pz = okPosts[p].z;
                mb.AddBox(new Vector3(px, 0.08f, pz), new Vector3(0.24f, 0.16f, 0.24f), PaletteColor.StoneDamaged);
                mb.AddBox(new Vector3(px, 1.05f, pz), new Vector3(0.14f, 1.94f, 0.14f), PaletteColor.MetalDamaged);
                mb.AddCone(new Vector3(px, 2.05f, pz), 0.09f, new Vector3(px, 2.16f, pz), 4, PaletteColor.MetalRust, PaletteColor.MetalDamaged);
            }

            // Front-Right Post (0.90, -0.90): Fractured and buckled outward at y = 0.55m!
            float fx = 0.90f;
            float fz = -0.90f;
            mb.AddBox(new Vector3(fx, 0.08f, fz), new Vector3(0.24f, 0.16f, 0.24f), PaletteColor.StoneDamaged);
            mb.AddBox(new Vector3(fx, 0.30f, fz), new Vector3(0.14f, 0.44f, 0.14f), PaletteColor.MetalDamaged);
            // Buckled upper section tilted outward 14 degrees
            mb.AddOrientedBox(new Vector3(fx + 0.15f, 1.25f, fz - 0.08f), new Vector3(0.14f, 1.50f, 0.14f), Quaternion.Euler(-12f, 0f, 14f), PaletteColor.MetalDamaged);

            // Beams:
            // Back and Left beams intact but rusted
            mb.AddBox(new Vector3(0f, 1.96f, 0.90f), new Vector3(1.94f, 0.12f, 0.14f), PaletteColor.MetalDamaged);
            mb.AddBox(new Vector3(-0.90f, 1.96f, 0f), new Vector3(0.14f, 0.12f, 1.94f), PaletteColor.MetalDamaged);
            // Front beam sagging down towards broken post (slanted from y = 1.96 down to y = 1.72)
            mb.AddOrientedBox(new Vector3(0f, 1.84f, -0.90f), new Vector3(1.94f, 0.12f, 0.14f), Quaternion.Euler(0f, 0f, -8f), PaletteColor.MetalDamaged);
            // Right beam sagging down
            mb.AddOrientedBox(new Vector3(0.92f, 1.84f, 0f), new Vector3(0.14f, 0.12f, 1.94f), Quaternion.Euler(8f, 0f, 0f), PaletteColor.MetalDamaged);

            // Canopy Roof (Damaged State):
            // Back-left half of fabric remains (weathered TealVibrant)
            Vector3 apex = new Vector3(-0.05f, 2.22f, 0.05f);
            Vector3 cFL = new Vector3(-1.10f, 2.05f, -1.10f);
            Vector3 cBL = new Vector3(-1.10f, 2.05f,  1.10f);
            Vector3 cBR = new Vector3( 1.10f, 2.05f,  1.10f);
            Vector3 midFront = new Vector3(-0.10f, 1.95f, -1.05f);
            Vector3 midRight = new Vector3( 1.05f, 1.95f, -0.10f);

            mb.AddTriangle(cBL, apex, cFL, PaletteColor.TealVibrant);
            mb.AddTriangle(cBL, cBR, apex, PaletteColor.TealVibrant);
            mb.AddTriangle(cFL, apex, midFront, PaletteColor.TealVibrant);

            // Front-right fabric is TORN OPEN! Exposed internal rusted steel rafters:
            mb.AddBox(new Vector3(0.45f, 2.05f, -0.45f), new Vector3(1.10f, 0.05f, 0.06f), PaletteColor.MetalRust);
            mb.AddBox(new Vector3(0.40f, 2.08f, -0.20f), new Vector3(0.06f, 0.05f, 0.85f), PaletteColor.MetalDamaged);

            // Torn fabric flap hanging down limply at the front edge
            mb.AddOrientedBox(new Vector3(0.25f, 1.62f, -1.08f), new Vector3(0.48f, 0.38f, 0.02f), Quaternion.Euler(18f, 10f, -8f), PaletteColor.TealVibrant);

            // Debris: Dropped steel gusset plate and twisted bracket on ground
            mb.AddOrientedBox(new Vector3(0.75f, 0.03f, -0.75f), new Vector3(0.28f, 0.03f, 0.18f), Quaternion.Euler(0f, 35f, 0f), PaletteColor.MetalRust);

            return mb.Build("Mesh_Awning_Damaged");
        }

        // 5. PAVILION RESTORED
        private static Mesh BuildPavilionRestoredMesh()
        {
            var mb = new MeshBuilder();

            // 4 Classical Ashlar Limestone Columns at x = +-1.0m, z = +-1.0m
            float[] cxs = { -1.0f, 1.0f };
            float[] czs = { -1.0f, 1.0f };
            for (int x = 0; x < cxs.Length; x++)
            {
                for (int z = 0; z < czs.Length; z++)
                {
                    float cx = cxs[x];
                    float cz = czs[z];

                    // Base plinth
                    mb.AddBox(new Vector3(cx, 0.14f, cz), new Vector3(0.44f, 0.28f, 0.44f), PaletteColor.StoneClean);
                    mb.AddBox(new Vector3(cx, 0.32f, cz), new Vector3(0.36f, 0.08f, 0.36f), PaletteColor.StonePaving);

                    // 8-Sided column shaft
                    mb.AddCylinder(new Vector3(cx, 0.36f, cz), new Vector3(cx, 2.30f, cz), 0.15f, 8, PaletteColor.StoneClean, PaletteColor.StoneClean);

                    // Capital
                    mb.AddBox(new Vector3(cx, 2.36f, cz), new Vector3(0.38f, 0.12f, 0.38f), PaletteColor.StonePaving);
                    mb.AddBox(new Vector3(cx, 2.44f, cz), new Vector3(0.44f, 0.06f, 0.44f), PaletteColor.StoneClean);
                }
            }

            // 4 Heavy timber tie-beams at y = 2.48m
            mb.AddBox(new Vector3(0f, 2.48f, -1.00f), new Vector3(2.24f, 0.16f, 0.16f), PaletteColor.WoodWarm);
            mb.AddBox(new Vector3(0f, 2.48f,  1.00f), new Vector3(2.24f, 0.16f, 0.16f), PaletteColor.WoodWarm);
            mb.AddBox(new Vector3(-1.00f, 2.48f, 0f), new Vector3(0.16f, 0.16f, 2.24f), PaletteColor.WoodWarm);
            mb.AddBox(new Vector3( 1.00f, 2.48f, 0f), new Vector3(0.16f, 0.16f, 2.24f), PaletteColor.WoodWarm);

            // Tier 1 Lower Gazebo Roof (2.54m x 2.54m base, rising from y = 2.56 to y = 2.76)
            Vector3 rCenterLow = new Vector3(0f, 2.76f, 0f);
            mb.AddBox(new Vector3(0f, 2.58f, 0f), new Vector3(2.54f, 0.08f, 2.54f), PaletteColor.WoodLight); // Eaves fascia

            // 4 Sloped hip facets (TealVibrant with TealHighlight ridge crests)
            Vector3 pFL = new Vector3(-1.27f, 2.60f, -1.27f);
            Vector3 pFR = new Vector3( 1.27f, 2.60f, -1.27f);
            Vector3 pBL = new Vector3(-1.27f, 2.60f,  1.27f);
            Vector3 pBR = new Vector3( 1.27f, 2.60f,  1.27f);

            Vector3 tFL = new Vector3(-0.85f, 2.76f, -0.85f);
            Vector3 tFR = new Vector3( 0.85f, 2.76f, -0.85f);
            Vector3 tBL = new Vector3(-0.85f, 2.76f,  0.85f);
            Vector3 tBR = new Vector3( 0.85f, 2.76f,  0.85f);

            mb.AddQuad(pFL, tFL, tFR, pFR, PaletteColor.TealVibrant);
            mb.AddQuad(pFR, tFR, tBR, pBR, PaletteColor.TealVibrant);
            mb.AddQuad(pBR, tBR, tBL, pBL, PaletteColor.TealVibrant);
            mb.AddQuad(pBL, tBL, tFL, pFL, PaletteColor.TealVibrant);

            // Tier 2 Raised Central Clerestory Roof (1.70m x 1.70m, rising to y = 3.02m)
            mb.AddBox(new Vector3(0f, 2.84f, 0f), new Vector3(1.70f, 0.16f, 1.70f), PaletteColor.WoodWarm); // Clerestory wall band
            mb.AddCone(new Vector3(0f, 2.92f, 0f), 0.95f, new Vector3(0f, 3.12f, 0f), 8, PaletteColor.TealHighlight, PaletteColor.TealVibrant);

            // Spire Finial (MetalGold)
            mb.AddCylinder(new Vector3(0f, 3.10f, 0f), new Vector3(0f, 3.24f, 0f), 0.06f, 6, PaletteColor.MetalGold, PaletteColor.MetalGold);
            mb.AddCone(new Vector3(0f, 3.24f, 0f), 0.10f, new Vector3(0f, 3.38f, 0f), 6, PaletteColor.MetalGold, PaletteColor.MetalGold);

            // West & East Integrated Planter Boxes with Lush Blooming Shrubs
            float[] planterXs = { -1.15f, 1.15f };
            for (int p = 0; p < planterXs.Length; p++)
            {
                float px = planterXs[p];
                // Planter stone wall
                mb.AddBox(new Vector3(px, 0.20f, 0f), new Vector3(0.34f, 0.38f, 1.30f), PaletteColor.StoneClean);
                // Top stone coping rim
                mb.AddBox(new Vector3(px, 0.40f, 0f), new Vector3(0.38f, 0.06f, 1.34f), PaletteColor.StonePaving);
                // Soil bed
                mb.AddBox(new Vector3(px, 0.36f, 0f), new Vector3(0.26f, 0.08f, 1.20f), PaletteColor.StoneDarkSoil);

                // Lush blooming foliage clusters (FoliageVibrant & Teal flower accents)
                mb.AddCylinder(new Vector3(px, 0.42f, -0.32f), new Vector3(px, 0.62f, -0.32f), 0.18f, 6, PaletteColor.FoliageVibrant, PaletteColor.FoliageVibrant);
                mb.AddCone(new Vector3(px, 0.62f, -0.32f), 0.18f, new Vector3(px, 0.76f, -0.32f), 6, PaletteColor.FoliageVibrant, PaletteColor.FoliageVibrant);

                mb.AddCylinder(new Vector3(px, 0.42f,  0.32f), new Vector3(px, 0.62f,  0.32f), 0.18f, 6, PaletteColor.FoliageVibrant, PaletteColor.FoliageVibrant);
                mb.AddCone(new Vector3(px, 0.62f,  0.32f), 0.18f, new Vector3(px, 0.76f,  0.32f), 6, PaletteColor.FoliageVibrant, PaletteColor.FoliageVibrant);

                mb.AddBox(new Vector3(px, 0.68f, 0f), new Vector3(0.24f, 0.22f, 0.32f), PaletteColor.FoliageVibrant);
                // Teal flower buds
                mb.AddBox(new Vector3(px, 0.80f, 0f), new Vector3(0.08f, 0.08f, 0.08f), PaletteColor.TealHighlight);
            }

            return mb.Build("Mesh_Pavilion_Restored");
        }

        // 6. PAVILION DAMAGED
        private static Mesh BuildPavilionDamagedMesh()
        {
            var mb = new MeshBuilder();

            // 3 Standing Weathered Columns (StoneDamaged)
            // Front-Left (-1.0, -1.0), Front-Right (1.0, -1.0), Back-Right (1.0, 1.0)
            Vector3[] standing = { new Vector3(-1.0f, 0f, -1.0f), new Vector3(1.0f, 0f, -1.0f), new Vector3(1.0f, 0f, 1.0f) };
            for (int s = 0; s < standing.Length; s++)
            {
                float cx = standing[s].x;
                float cz = standing[s].z;
                mb.AddBox(new Vector3(cx, 0.14f, cz), new Vector3(0.44f, 0.28f, 0.44f), PaletteColor.StoneDamaged);
                mb.AddBox(new Vector3(cx, 0.32f, cz), new Vector3(0.36f, 0.08f, 0.36f), PaletteColor.StoneDamaged);
                mb.AddCylinder(new Vector3(cx, 0.36f, cz), new Vector3(cx, 2.30f, cz), 0.15f, 8, PaletteColor.StoneDamaged, PaletteColor.StoneDamaged);
                mb.AddBox(new Vector3(cx, 2.36f, cz), new Vector3(0.38f, 0.12f, 0.38f), PaletteColor.StoneDamaged);
                mb.AddBox(new Vector3(cx, 2.44f, cz), new Vector3(0.44f, 0.06f, 0.44f), PaletteColor.StoneDamaged);
            }

            // Back-Left Column (-1.0, 1.0): BROKEN OFF AT y = 0.82m!
            float bx = -1.0f;
            float bz =  1.0f;
            mb.AddBox(new Vector3(bx, 0.14f, bz), new Vector3(0.44f, 0.28f, 0.44f), PaletteColor.StoneDamaged);
            mb.AddBox(new Vector3(bx, 0.32f, bz), new Vector3(0.36f, 0.08f, 0.36f), PaletteColor.StoneDamaged);
            mb.AddCylinder(new Vector3(bx, 0.36f, bz), new Vector3(bx, 0.82f, bz), 0.15f, 8, PaletteColor.StoneDamaged, PaletteColor.StoneDamaged);
            mb.AddCone(new Vector3(bx, 0.82f, bz), 0.15f, new Vector3(bx + 0.04f, 0.95f, bz), 5, PaletteColor.StoneDamaged, PaletteColor.StoneDamaged);

            // Tumbled stone drums on ground around the broken base
            mb.AddOrientedBox(new Vector3(bx + 0.32f, 0.15f, bz - 0.10f), new Vector3(0.32f, 0.28f, 0.30f), Quaternion.Euler(15f, 30f, 10f), PaletteColor.StoneDamaged);
            mb.AddOrientedBox(new Vector3(bx + 0.18f, 0.12f, bz - 0.38f), new Vector3(0.26f, 0.22f, 0.28f), Quaternion.Euler(-10f, 45f, 25f), PaletteColor.StoneDamaged);

            // Tie-Beams:
            // Front beam intact in WoodDamaged
            mb.AddBox(new Vector3(0f, 2.48f, -1.00f), new Vector3(2.24f, 0.16f, 0.16f), PaletteColor.WoodDamaged);
            // East beam intact
            mb.AddBox(new Vector3(1.00f, 2.48f, 0f), new Vector3(0.16f, 0.16f, 2.24f), PaletteColor.WoodDamaged);
            // West beam sagging down toward broken pillar (-1.0, 1.0)
            mb.AddOrientedBox(new Vector3(-1.00f, 2.34f, 0f), new Vector3(0.16f, 0.16f, 2.24f), Quaternion.Euler(-6f, 0f, 0f), PaletteColor.WoodDamaged);
            // North beam sagging down
            mb.AddOrientedBox(new Vector3(0f, 2.34f, 1.00f), new Vector3(2.24f, 0.16f, 0.16f), Quaternion.Euler(0f, 0f, 6f), PaletteColor.WoodDamaged);

            // Lower Roof (Damaged State):
            // Front and East quadrants remain intact (weathered)
            Vector3 pFL = new Vector3(-1.27f, 2.60f, -1.27f);
            Vector3 pFR = new Vector3( 1.27f, 2.60f, -1.27f);
            Vector3 pBR = new Vector3( 1.27f, 2.60f,  1.27f);
            Vector3 tFL = new Vector3(-0.85f, 2.76f, -0.85f);
            Vector3 tFR = new Vector3( 0.85f, 2.76f, -0.85f);
            Vector3 tBR = new Vector3( 0.85f, 2.76f,  0.85f);

            mb.AddQuad(pFL, tFL, tFR, pFR, PaletteColor.TealVibrant);
            mb.AddQuad(pFR, tFR, tBR, pBR, PaletteColor.TealVibrant);

            // Back-Left quadrant is COLLAPSED! Missing shingles with exposed broken wooden rafters:
            mb.AddOrientedBox(new Vector3(-0.65f, 2.50f, 0.65f), new Vector3(0.10f, 0.08f, 0.90f), Quaternion.Euler(-15f, 35f, 0f), PaletteColor.WoodDamaged);
            mb.AddOrientedBox(new Vector3(-0.85f, 2.44f, 0.40f), new Vector3(0.08f, 0.08f, 0.75f), Quaternion.Euler(-20f, -20f, 10f), PaletteColor.WoodDamaged);

            // Upper Roof (weathered, slightly sagging)
            mb.AddBox(new Vector3(0.02f, 2.82f, -0.02f), new Vector3(1.68f, 0.15f, 1.68f), PaletteColor.WoodDamaged);
            mb.AddCone(new Vector3(0.02f, 2.90f, -0.02f), 0.92f, new Vector3(0.04f, 3.08f, -0.04f), 8, PaletteColor.TealVibrant, PaletteColor.TealVibrant);

            // Spire Finial: TILTED 14 degrees in MetalDamaged / MetalRust
            Quaternion finialTilt = Quaternion.Euler(14f, 20f, 0f);
            mb.AddOrientedBox(new Vector3(0.06f, 3.16f, -0.04f), new Vector3(0.08f, 0.22f, 0.08f), finialTilt, PaletteColor.MetalRust);
            mb.AddOrientedBox(new Vector3(0.10f, 3.28f, -0.06f), new Vector3(0.14f, 0.12f, 0.14f), finialTilt, PaletteColor.MetalDamaged);

            // Planters (Damaged State):
            // West planter has broken cracked wall with dark soil spill
            mb.AddBox(new Vector3(-1.15f, 0.16f, 0f), new Vector3(0.34f, 0.30f, 1.30f), PaletteColor.StoneDamaged);
            mb.AddBox(new Vector3(-1.15f, 0.28f, 0f), new Vector3(0.26f, 0.08f, 1.20f), PaletteColor.StoneDarkSoil);
            // Wilted dead weeds in FoliageDamaged
            mb.AddOrientedBox(new Vector3(-1.15f, 0.40f, -0.25f), new Vector3(0.18f, 0.18f, 0.22f), Quaternion.Euler(25f, 10f, 0f), PaletteColor.FoliageDamaged);
            mb.AddOrientedBox(new Vector3(-1.15f, 0.38f,  0.25f), new Vector3(0.16f, 0.14f, 0.26f), Quaternion.Euler(-20f, 30f, 0f), PaletteColor.FoliageDamaged);

            // East planter weathered with overgrown tangled scrub
            mb.AddBox(new Vector3(1.15f, 0.20f, 0f), new Vector3(0.34f, 0.38f, 1.30f), PaletteColor.StoneDamaged);
            mb.AddBox(new Vector3(1.15f, 0.36f, 0f), new Vector3(0.26f, 0.08f, 1.20f), PaletteColor.StoneDarkSoil);
            mb.AddBox(new Vector3(1.15f, 0.46f, 0f), new Vector3(0.22f, 0.16f, 0.85f), PaletteColor.FoliageDamaged);

            return mb.Build("Mesh_Pavilion_Damaged");
        }
    }
}
