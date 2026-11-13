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
    public static class ResourceKitBuilder
    {
        private const string RootDir = "Assets/Games/ScrapToSkyline/Content/Art/ResourceKit";
        private const string MatDir = RootDir + "/Materials";
        private const string MeshDir = RootDir + "/Meshes";
        private const string PrefabDir = RootDir + "/Prefabs";
        private const string TexDir = RootDir + "/Textures";
        private const string ScenePath = RootDir + "/ResourceKitPreview.unity";
        private const string PalettePath = TexDir + "/T_ResourceKit_Palette.png";
        private const string WhiteTexPath = TexDir + "/T_ResourceNeutralWhite.png";
        private const string SharedMaterialPath = MatDir + "/MAT_ResourceKit_Shared.mat";
        private const string PedestalMaterialPath = MatDir + "/MAT_ResourceKit_NeutralPedestal.mat";
        private const string WoodMeshPath = MeshDir + "/Mesh_WoodResource.asset";
        private const string MetalMeshPath = MeshDir + "/Mesh_MetalResource.asset";
        private const string WoodPrefabPath = PrefabDir + "/WoodResource.prefab";
        private const string MetalPrefabPath = PrefabDir + "/MetalResource.prefab";

        public enum ResourcePaletteColor
        {
            // Row 0: Warm Wood Primary & Endgrain
            WoodWarm = 0,       // c=0, r=0: Rich honey cedar (#C8752D) - plank bodies
            WoodLight = 1,      // c=1, r=0: Polished golden pine (#E8A84A) - top facets & chamfers
            WoodEnd = 2,        // c=2, r=0: Bright cut-grain lumber ends (#F6D49C) - crosscut ends
            WoodDark = 3,       // c=3, r=0: Deep timber shadow & groove (#7A4B20) - base crevice

            // Row 1: Wood Straps & Hardware
            WoodStrap = 4,      // c=0, r=1: Dark weathered leather band (#3D2817) - bundling strap
            WoodBuckle = 5,     // c=1, r=1: Polished brass clasp/rivet (#F59E0B) - strap buckle
            WoodBarkEdge = 6,   // c=2, r=1: Warm russet timber edge (#9C5B23) - flank chamfer
            WoodRope = 7,       // c=3, r=1: Natural hemp tie accent (#D4A373) - secondary tie

            // Row 2: Cool Metal Primary & Highlights
            MetalBody = 8,      // c=0, r=2: Architectural steel blue (#5D7F9E) - main billet body
            MetalHighlight = 9, // c=1, r=2: Crisp silver-white highlight (#D8E4EE) - top bevels & crest
            MetalDark = 10,     // c=2, r=2: Deep industrial steel shadow (#2B3D4F) - crevice & base
            MetalEnd = 11,      // c=3, r=2: Stamped billet end plate (#48637F) - crosscut face

            // Row 3: Metal Strapping & Safety Accents
            MetalStrap = 12,    // c=0, r=3: Heavy dark steel banding (#1E293B) - industrial strap
            MetalClip = 13,     // c=1, r=3: High-vis safety orange seal (#F97316) - tension clip
            MetalChrome = 14,   // c=2, r=3: Polished chrome fastener (#BAC7D5) - metal buckle
            MetalTealAccent = 15// c=3, r=3: Cheerful toy cyan accent (#0EA5E9) - brand accent
        }

        private static readonly Color[] PaletteSwatches = new Color[16]
        {
            // Row 0: Warm Wood Tones
            new Color(0.784f, 0.459f, 0.176f), // 0: WoodWarm (#C8752D)
            new Color(0.910f, 0.659f, 0.290f), // 1: WoodLight (#E8A84A)
            new Color(0.965f, 0.831f, 0.612f), // 2: WoodEnd (#F6D49C)
            new Color(0.478f, 0.294f, 0.125f), // 3: WoodDark (#7A4B20)

            // Row 1: Wood Straps & Accents
            new Color(0.239f, 0.157f, 0.090f), // 4: WoodStrap (#3D2817)
            new Color(0.961f, 0.620f, 0.043f), // 5: WoodBuckle (#F59E0B)
            new Color(0.612f, 0.357f, 0.137f), // 6: WoodBarkEdge (#9C5B23)
            new Color(0.831f, 0.639f, 0.451f), // 7: WoodRope (#D4A373)

            // Row 2: Cool Metal Tones
            new Color(0.365f, 0.498f, 0.620f), // 8: MetalBody (#5D7F9E)
            new Color(0.847f, 0.894f, 0.933f), // 9: MetalHighlight (#D8E4EE)
            new Color(0.169f, 0.239f, 0.310f), // 10: MetalDark (#2B3D4F)
            new Color(0.282f, 0.388f, 0.498f), // 11: MetalEnd (#48637F)

            // Row 3: Metal Straps & Accents
            new Color(0.118f, 0.161f, 0.231f), // 12: MetalStrap (#1E293B)
            new Color(0.976f, 0.451f, 0.086f), // 13: MetalClip (#F97316)
            new Color(0.729f, 0.780f, 0.835f), // 14: MetalChrome (#BAC7D5)
            new Color(0.055f, 0.647f, 0.914f)  // 15: MetalTealAccent (#0EA5E9)
        };

        [MenuItem("ScrapToSkyline/Resource Kit/Build All")]
        public static void BuildAll()
        {
            string prevScene = EditorSceneManager.GetActiveScene().path;
            try
            {
                Debug.Log("[ResourceKitBuilder] Starting ResourceKit build...");
                EnsureDirectories();

                Texture2D paletteTex = CreatePaletteTexture();
                Material sharedMat = CreateSharedMaterial(paletteTex);
                Material neutralPedestalMat = CreateNeutralPedestalMaterial();

                Mesh woodMesh = BuildWoodResourceMesh();
                int woodTris = woodMesh.triangles.Length / 3;
                SaveOrUpdateMesh(woodMesh, "Mesh_WoodResource");

                Mesh metalMesh = BuildMetalResourceMesh();
                int metalTris = metalMesh.triangles.Length / 3;
                SaveOrUpdateMesh(metalMesh, "Mesh_MetalResource");

                Mesh savedWood = AssetDatabase.LoadAssetAtPath<Mesh>(WoodMeshPath);
                Mesh savedMetal = AssetDatabase.LoadAssetAtPath<Mesh>(MetalMeshPath);

                GameObject woodPrefab = BuildVisualPrefab("WoodResource", savedWood, sharedMat);
                GameObject metalPrefab = BuildVisualPrefab("MetalResource", savedMetal, sharedMat);

                CreatePreviewScene(woodPrefab, metalPrefab, sharedMat, neutralPedestalMat);

                AssetDatabase.SaveAssets();
                AssetDatabase.Refresh();

                RenderScreenshots();

                Debug.Log($"[ResourceKitBuilder] Build complete! Wood: {woodTris} tris, Metal: {metalTris} tris.");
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
            if (!AssetDatabase.IsValidFolder(parent))
            {
                string artParent = "Assets/Games/ScrapToSkyline/Content";
                if (!AssetDatabase.IsValidFolder(artParent))
                {
                    string gamesParent = "Assets/Games/ScrapToSkyline";
                    if (!AssetDatabase.IsValidFolder(gamesParent))
                        AssetDatabase.CreateFolder("Assets/Games", "ScrapToSkyline");
                    AssetDatabase.CreateFolder(gamesParent, "Content");
                }
                AssetDatabase.CreateFolder(artParent, "Art");
            }

            if (!AssetDatabase.IsValidFolder(RootDir))
                AssetDatabase.CreateFolder(parent, "ResourceKit");

            foreach (var sub in new[] { "Materials", "Meshes", "Prefabs", "Textures" })
            {
                string path = $"{RootDir}/{sub}";
                if (!AssetDatabase.IsValidFolder(path))
                    AssetDatabase.CreateFolder(RootDir, sub);
            }
        }

        private static Texture2D CreatePaletteTexture()
        {
            int texSize = 64;
            int cellSize = texSize / 4; // 16x16 pixels per swatch
            var tex = new Texture2D(texSize, texSize, TextureFormat.RGB24, false);
            tex.filterMode = FilterMode.Point;
            tex.wrapMode = TextureWrapMode.Clamp;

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

            byte[] png = tex.EncodeToPNG();
            UnityEngine.Object.DestroyImmediate(tex);

            string absPath = Path.GetFullPath(Path.Combine(Application.dataPath, "../" + PalettePath));
            string dir = Path.GetDirectoryName(absPath);
            if (!Directory.Exists(dir))
                Directory.CreateDirectory(dir);
            File.WriteAllBytes(absPath, png);

            AssetDatabase.ImportAsset(PalettePath, ImportAssetOptions.ForceUpdate);

            var importer = AssetImporter.GetAtPath(PalettePath) as TextureImporter;
            if (importer != null)
            {
                importer.textureType = TextureImporterType.Default;
                importer.filterMode = FilterMode.Point;
                importer.wrapMode = TextureWrapMode.Clamp;
                importer.sRGBTexture = true;
                importer.mipmapEnabled = false;
                importer.isReadable = false;
                importer.textureCompression = TextureImporterCompression.Uncompressed;
                importer.SaveAndReimport();
            }

            return AssetDatabase.LoadAssetAtPath<Texture2D>(PalettePath);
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
                mat.name = "MAT_ResourceKit_NeutralPedestal";
                AssetDatabase.CreateAsset(mat, PedestalMaterialPath);
            }

            // Create flat white utility texture
            Texture2D whiteTex = AssetDatabase.LoadAssetAtPath<Texture2D>(WhiteTexPath);
            if (whiteTex == null)
            {
                var white = new Texture2D(4, 4, TextureFormat.RGB24, false);
                for (int y = 0; y < 4; y++)
                    for (int x = 0; x < 4; x++)
                        white.SetPixel(x, y, Color.white);
                white.Apply();
                string absWhite = Path.GetFullPath(Path.Combine(Application.dataPath, "../" + WhiteTexPath));
                File.WriteAllBytes(absWhite, white.EncodeToPNG());
                UnityEngine.Object.DestroyImmediate(white);
                AssetDatabase.ImportAsset(WhiteTexPath, ImportAssetOptions.ForceSynchronousImport);
                whiteTex = AssetDatabase.LoadAssetAtPath<Texture2D>(WhiteTexPath);
            }

            mat.SetTexture("_BaseMap", whiteTex);
            mat.SetColor("_BaseColor", new Color(0.22f, 0.25f, 0.29f));
            if (mat.HasProperty("_Smoothness"))
                mat.SetFloat("_Smoothness", 0.15f);
            if (mat.HasProperty("_Metallic"))
                mat.SetFloat("_Metallic", 0.0f);

            EditorUtility.SetDirty(mat);
            return mat;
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
                mat.name = "MAT_ResourceKit_Shared";
                AssetDatabase.CreateAsset(mat, SharedMaterialPath);
            }

            mat.SetTexture("_BaseMap", paletteTex);
            mat.SetColor("_BaseColor", Color.white);
            if (mat.HasProperty("_Smoothness"))
                mat.SetFloat("_Smoothness", 0.30f);
            if (mat.HasProperty("_Metallic"))
                mat.SetFloat("_Metallic", 0.05f);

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
                newMesh.name = assetName;
                AssetDatabase.CreateAsset(newMesh, meshAssetPath);
                return newMesh;
            }
        }

        private static GameObject BuildVisualPrefab(string prefabName, Mesh mesh, Material mat)
        {
            GameObject go = new GameObject(prefabName);
            var mf = go.AddComponent<MeshFilter>();
            mf.sharedMesh = mesh;
            var mr = go.AddComponent<MeshRenderer>();
            mr.sharedMaterial = mat;
            mr.shadowCastingMode = ShadowCastingMode.On;
            mr.receiveShadows = true;

            // Strict Visual Contract: Zero Colliders, Zero Rigidbodies, Zero Animators, Zero MonoBehaviours!

            string prefabPath = $"{PrefabDir}/{prefabName}.prefab";
            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(go, prefabPath);
            UnityEngine.Object.DestroyImmediate(go);

            Debug.Log($"[ResourceKitBuilder] Saved visual prefab {prefabName}: {mesh.vertexCount} verts, {mesh.triangles.Length / 3} tris");
            return prefab;
        }

        // =========================================================================================
        // PROCEDURAL MESH GENERATION (WOOD & METAL)
        // =========================================================================================

        public static Mesh BuildWoodResourceMesh()
        {
            var mb = new MeshBuilder();

            // Total Envelope: Width (X) = 0.44m, Height (Y) = 0.24m, Length (Z) = 0.68m
            // Centered pivot: X in [-0.22, +0.22], Y in [-0.12, +0.12], Z in [-0.34, +0.34]
            // Bottom plane at Y = -0.12m, Top at Y = +0.12m.

            // 1. Bottom Left Plank: X in [-0.21, -0.015], Y in [-0.12, -0.01], Z in [-0.34, +0.34]
            mb.AddPlank(
                new Vector3(-0.1125f, -0.065f, 0.0f),
                new Vector3(0.195f, 0.110f, 0.680f),
                ResourcePaletteColor.WoodWarm,
                ResourcePaletteColor.WoodLight,
                ResourcePaletteColor.WoodEnd,
                ResourcePaletteColor.WoodDark
            );

            // 2. Bottom Right Plank: X in [+0.015, +0.21], Y in [-0.12, -0.01], Z in [-0.34, +0.34]
            mb.AddPlank(
                new Vector3(0.1125f, -0.065f, 0.0f),
                new Vector3(0.195f, 0.110f, 0.680f),
                ResourcePaletteColor.WoodWarm,
                ResourcePaletteColor.WoodLight,
                ResourcePaletteColor.WoodEnd,
                ResourcePaletteColor.WoodDark
            );

            // 3. Top Center Plank: X in [-0.135, +0.135], Y in [-0.01, +0.105], Z in [-0.315, +0.315]
            // Slightly shorter along Z to produce stepped wooden lumber ends
            mb.AddPlank(
                new Vector3(0.0f, 0.0475f, 0.0f),
                new Vector3(0.270f, 0.115f, 0.630f),
                ResourcePaletteColor.WoodWarm,
                ResourcePaletteColor.WoodLight,
                ResourcePaletteColor.WoodEnd,
                ResourcePaletteColor.WoodDark
            );

            // 4. Bundling Strap around waist: Z in [-0.045, +0.045]
            mb.AddWaistStrap(
                width: 0.444f,
                topWidth: 0.274f,
                bottomY: -0.124f,
                stepY: -0.008f,
                topY: 0.108f,
                strapZ: 0.0f,
                strapHalfWidth: 0.045f,
                strapColor: ResourcePaletteColor.WoodStrap
            );

            // 5. Heavy Brass Buckle on Top of Strap: centered at (0, 0.115, 0)
            mb.AddBox(
                new Vector3(0.0f, 0.116f, 0.0f),
                new Vector3(0.080f, 0.016f, 0.060f),
                ResourcePaletteColor.WoodBuckle
            );

            Mesh mesh = mb.ToMesh("Mesh_WoodResource");
            return mesh;
        }

        public static Mesh BuildMetalResourceMesh()
        {
            var mb = new MeshBuilder();

            // Total Envelope: Width (X) = 0.44m, Height (Y) = 0.24m, Length (Z) = 0.68m
            // Centered pivot: X in [-0.22, +0.22], Y in [-0.12, +0.12], Z in [-0.34, +0.34]
            // Trapezoidal / folded industrial ingot billet stack with draft angles.

            // 1. Bottom Left Billet (Trapezoidal Ingot):
            mb.AddTrapezoidBillet(
                center: new Vector3(-0.1125f, -0.065f, 0.0f),
                baseWidth: 0.200f,
                topWidth: 0.165f,
                height: 0.110f,
                length: 0.680f,
                bodyColor: ResourcePaletteColor.MetalBody,
                highlightColor: ResourcePaletteColor.MetalHighlight,
                endColor: ResourcePaletteColor.MetalEnd,
                darkColor: ResourcePaletteColor.MetalDark
            );

            // 2. Bottom Right Billet (Trapezoidal Ingot):
            mb.AddTrapezoidBillet(
                center: new Vector3(0.1125f, -0.065f, 0.0f),
                baseWidth: 0.200f,
                topWidth: 0.165f,
                height: 0.110f,
                length: 0.680f,
                bodyColor: ResourcePaletteColor.MetalBody,
                highlightColor: ResourcePaletteColor.MetalHighlight,
                endColor: ResourcePaletteColor.MetalEnd,
                darkColor: ResourcePaletteColor.MetalDark
            );

            // 3. Top Billet (Centered Heavy Ingot with chamfered crest):
            mb.AddTrapezoidBillet(
                center: new Vector3(0.0f, 0.0475f, 0.0f),
                baseWidth: 0.260f,
                topWidth: 0.210f,
                height: 0.115f,
                length: 0.640f,
                bodyColor: ResourcePaletteColor.MetalBody,
                highlightColor: ResourcePaletteColor.MetalHighlight,
                endColor: ResourcePaletteColor.MetalEnd,
                darkColor: ResourcePaletteColor.MetalDark
            );

            // 4. Dual Industrial High-Tensile Strapping Bands at Z = -0.16m and Z = +0.16m
            foreach (float zPos in new[] { -0.16f, 0.16f })
            {
                mb.AddWaistStrap(
                    width: 0.444f,
                    topWidth: 0.264f,
                    bottomY: -0.124f,
                    stepY: -0.008f,
                    topY: 0.110f,
                    strapZ: zPos,
                    strapHalfWidth: 0.035f,
                    strapColor: ResourcePaletteColor.MetalStrap
                );

                // High-vis Safety Orange Crimp Seal / Tension Lock on each strap
                mb.AddBox(
                    new Vector3(0.0f, 0.118f, zPos),
                    new Vector3(0.065f, 0.016f, 0.045f),
                    ResourcePaletteColor.MetalClip
                );
            }

            Mesh mesh = mb.ToMesh("Mesh_MetalResource");
            return mesh;
        }

        // =========================================================================================
        // PREVIEW SCENE CREATION & SHOWCASES
        // =========================================================================================

        private static void CreatePreviewScene(GameObject woodPrefab, GameObject metalPrefab, Material sharedMat, Material neutralPedestalMat)
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            // Studio Ground Base
            GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Cube);
            ground.name = "Showcase_Ground";
            ground.transform.position = new Vector3(0f, -0.3f, 0f);
            ground.transform.localScale = new Vector3(26f, 0.6f, 22f);
            ground.GetComponent<MeshRenderer>().sharedMaterial = neutralPedestalMat;
            UnityEngine.Object.DestroyImmediate(ground.GetComponent<BoxCollider>());

            // Main Directional Sun Light (warm sunlight)
            GameObject sunGo = new GameObject("Showcase_Sun");
            var sun = sunGo.AddComponent<Light>();
            sun.type = LightType.Directional;
            sun.color = new Color(1.0f, 0.97f, 0.92f);
            sun.intensity = 1.25f;
            sunGo.transform.rotation = Quaternion.Euler(48f, -32f, 0f);

            // Fill Directional Light (soft sky fill)
            GameObject fillGo = new GameObject("Showcase_Fill");
            var fill = fillGo.AddComponent<Light>();
            fill.type = LightType.Directional;
            fill.color = new Color(0.72f, 0.82f, 0.95f);
            fill.intensity = 0.45f;
            fillGo.transform.rotation = Quaternion.Euler(20f, 150f, 0f);

            // -------------------------------------------------------------------------------------
            // SHOWCASE 1: HERO SHOWCASE (Neutral Pedestal Turntable) at (0, 0, 0)
            // -------------------------------------------------------------------------------------
            GameObject p1 = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            p1.name = "Pedestal_Hero";
            p1.transform.position = new Vector3(0f, 0.05f, 0f);
            p1.transform.localScale = new Vector3(2.6f, 0.10f, 2.6f);
            p1.GetComponent<MeshRenderer>().sharedMaterial = neutralPedestalMat;
            UnityEngine.Object.DestroyImmediate(p1.GetComponent<Collider>());

            // Place WoodResource and MetalResource side-by-side on Pedestal
            GameObject heroWood = (GameObject)PrefabUtility.InstantiatePrefab(woodPrefab);
            heroWood.name = "Hero_WoodResource";
            heroWood.transform.position = new Vector3(-0.45f, 0.10f + 0.125f, 0f);
            heroWood.transform.rotation = Quaternion.Euler(0f, 15f, 0f);

            GameObject heroMetal = (GameObject)PrefabUtility.InstantiatePrefab(metalPrefab);
            heroMetal.name = "Hero_MetalResource";
            heroMetal.transform.position = new Vector3(0.45f, 0.10f + 0.125f, 0f);
            heroMetal.transform.rotation = Quaternion.Euler(0f, -15f, 0f);

            // -------------------------------------------------------------------------------------
            // SHOWCASE 2: REPLENISHED SUPPLY ZONES PREVIEW (at (8.0, 0, 0))
            // Exact gameplay replica: Wood Supply Zone and Metal Supply Zone, 6 items each (3x2 grid)
            // -------------------------------------------------------------------------------------
            // Wood Supply Base (authored size 2.4 x 0.35 x 1.8m, top at Y = 0.35m)
            GameObject woodBase = GameObject.CreatePrimitive(PrimitiveType.Cube);
            woodBase.name = "WoodSupplyBase";
            woodBase.transform.position = new Vector3(8.0f - 1.8f, 0.175f, 0f);
            woodBase.transform.localScale = new Vector3(2.4f, 0.35f, 1.8f);
            woodBase.GetComponent<MeshRenderer>().sharedMaterial = neutralPedestalMat;
            UnityEngine.Object.DestroyImmediate(woodBase.GetComponent<Collider>());

            // Metal Supply Base
            GameObject metalBase = GameObject.CreatePrimitive(PrimitiveType.Cube);
            metalBase.name = "MetalSupplyBase";
            metalBase.transform.position = new Vector3(8.0f + 1.8f, 0.175f, 0f);
            metalBase.transform.localScale = new Vector3(2.4f, 0.35f, 1.8f);
            metalBase.GetComponent<MeshRenderer>().sharedMaterial = neutralPedestalMat;
            UnityEngine.Object.DestroyImmediate(metalBase.GetComponent<Collider>());

            // Spawn 6 Wood items on Wood Supply Base in 3x2 grid (spacing 0.7m, top of base Y = 0.35m)
            for (int i = 0; i < 6; i++)
            {
                float xOffset = (i % 3 - 1) * 0.70f;
                float zOffset = (i / 3 - 0.5f) * 0.70f;
                GameObject wItem = (GameObject)PrefabUtility.InstantiatePrefab(woodPrefab);
                wItem.name = $"Replenished_Wood_{i}";
                wItem.transform.position = new Vector3(woodBase.transform.position.x + xOffset, 0.35f + 0.125f, woodBase.transform.position.z + zOffset);
            }

            // Spawn 6 Metal items on Metal Supply Base in 3x2 grid
            for (int i = 0; i < 6; i++)
            {
                float xOffset = (i % 3 - 1) * 0.70f;
                float zOffset = (i / 3 - 0.5f) * 0.70f;
                GameObject mItem = (GameObject)PrefabUtility.InstantiatePrefab(metalPrefab);
                mItem.name = $"Replenished_Metal_{i}";
                mItem.transform.position = new Vector3(metalBase.transform.position.x + xOffset, 0.35f + 0.125f, metalBase.transform.position.z + zOffset);
            }

            // -------------------------------------------------------------------------------------
            // SHOWCASE 3: FULL MIXED 12-ITEM CART LOAD BESIDE WORKER (at (-8.0, 0, 0))
            // Cart loaded with 6 Wood + 6 Metal in 2 layers (3x2 grid, 2 high)
            // Worker character placed in push posture behind handle
            // -------------------------------------------------------------------------------------
            GameObject p3 = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            p3.name = "Pedestal_CartWorker";
            p3.transform.position = new Vector3(-8.0f, 0.05f, 0f);
            p3.transform.localScale = new Vector3(3.6f, 0.10f, 3.6f);
            p3.GetComponent<MeshRenderer>().sharedMaterial = neutralPedestalMat;
            UnityEngine.Object.DestroyImmediate(p3.GetComponent<Collider>());

            string cartPrefabPath = "Assets/Games/ScrapToSkyline/Content/Art/CartKit/Prefabs/Cart.prefab";
            GameObject cartPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(cartPrefabPath);
            Transform cargoBed = null;
            if (cartPrefab != null)
            {
                GameObject cartInst = (GameObject)PrefabUtility.InstantiatePrefab(cartPrefab);
                cartInst.name = "Cart_Loaded";
                cartInst.transform.position = new Vector3(-8.0f, 0.10f, 0.2f);
                cartInst.transform.rotation = Quaternion.identity;
                cargoBed = cartInst.transform.Find("CargoBedAnchor");
            }

            // Stack 12 mixed items in cargo bed (slots 0-5 layer 0: 6 Wood; slots 6-11 layer 1: 6 Metal)
            // Normalized cargo scale factor: S = (0.50, 0.50, 0.45)
            Vector3 cargoScale = new Vector3(0.50f, 0.50f, 0.45f);
            Vector3 bedAnchorPos = cargoBed != null ? cargoBed.position : new Vector3(-8.0f, 0.10f + 0.37f, 0.45f);

            for (int slot = 0; slot < 12; slot++)
            {
                // In cart local space:
                // X spacing: 0.27m across 3 columns: (slot % 3 - 1) * 0.27f
                // Z spacing: 0.33m across 2 rows: (slot / 3 % 2 - 0.5f) * 0.33f
                // Y layer: 0.06m for layer 0 (slot < 6), 0.18m for layer 1 (slot >= 6)
                int layer = slot / 6;
                int inLayerSlot = slot % 6;
                float localX = (inLayerSlot % 3 - 1) * 0.27f;
                float localZ = (inLayerSlot / 3 - 0.5f) * 0.33f;
                float localY = 0.06f + layer * 0.12f;

                Vector3 worldPos = bedAnchorPos + new Vector3(localX, localY, localZ);
                GameObject prefabToUse = slot < 6 ? woodPrefab : metalPrefab;
                GameObject cItem = (GameObject)PrefabUtility.InstantiatePrefab(prefabToUse);
                cItem.name = $"Cargo_{slot}_{(slot < 6 ? "Wood" : "Metal")}";
                cItem.transform.position = worldPos;
                cItem.transform.localScale = cargoScale;
            }

            // Instantiate Worker from existing Worker.prefab behind cart
            string workerPrefabPath = "Assets/Games/ScrapToSkyline/Content/Art/Worker/Worker.prefab";
            GameObject workerPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(workerPrefabPath);
            if (workerPrefab != null)
            {
                GameObject workerInst = (GameObject)PrefabUtility.InstantiatePrefab(workerPrefab);
                workerInst.name = "Worker_Pushing";
                workerInst.transform.position = new Vector3(-8.0f, 0.10f, 0.2f - 0.55f);
                workerInst.transform.rotation = Quaternion.identity;

                string idleClipPath = "Assets/Games/ScrapToSkyline/Content/Art/Worker/Animations/A_Worker_PushIdle.anim";
                AnimationClip pushClip = AssetDatabase.LoadAssetAtPath<AnimationClip>(idleClipPath);
                if (pushClip != null)
                {
                    pushClip.SampleAnimation(workerInst, 0.25f);
                }
            }

            // -------------------------------------------------------------------------------------
            // SHOWCASE 4: MULTI-ANGLE CONTACT SHEET SETUP at (0, 0, -8.0)
            // 4 pedestals showing Isometric, Front, Side, Top-Down of both Wood & Metal
            // -------------------------------------------------------------------------------------
            GameObject p4 = GameObject.CreatePrimitive(PrimitiveType.Cube);
            p4.name = "Pedestal_ContactSheet";
            p4.transform.position = new Vector3(0f, 0.05f, -8.0f);
            p4.transform.localScale = new Vector3(5.5f, 0.10f, 3.5f);
            p4.GetComponent<MeshRenderer>().sharedMaterial = neutralPedestalMat;
            UnityEngine.Object.DestroyImmediate(p4.GetComponent<Collider>());

            // Left side: Wood (Isometric, Front, Side, Top)
            // Right side: Metal (Isometric, Front, Side, Top)
            float[] xOffsets = new[] { -1.8f, -0.6f, 0.6f, 1.8f };
            // Quad 1: Wood Isometric
            GameObject wIso = (GameObject)PrefabUtility.InstantiatePrefab(woodPrefab);
            wIso.transform.position = new Vector3(-1.4f, 0.10f + 0.125f, -7.2f);
            wIso.transform.rotation = Quaternion.Euler(0f, 35f, 0f);

            // Quad 2: Wood Front Elevation
            GameObject wFront = (GameObject)PrefabUtility.InstantiatePrefab(woodPrefab);
            wFront.transform.position = new Vector3(-1.4f, 0.10f + 0.125f, -8.8f);
            wFront.transform.rotation = Quaternion.identity;

            // Quad 3: Metal Isometric
            GameObject mIso = (GameObject)PrefabUtility.InstantiatePrefab(metalPrefab);
            mIso.transform.position = new Vector3(1.4f, 0.10f + 0.125f, -7.2f);
            mIso.transform.rotation = Quaternion.Euler(0f, 35f, 0f);

            // Quad 4: Metal Front Elevation
            GameObject mFront = (GameObject)PrefabUtility.InstantiatePrefab(metalPrefab);
            mFront.transform.position = new Vector3(1.4f, 0.10f + 0.125f, -8.8f);
            mFront.transform.rotation = Quaternion.identity;

            // -------------------------------------------------------------------------------------
            // SHOWCASE 5: BEFORE / AFTER COMPARISON at (0, 0, 8.0)
            // Left: Legacy Greybox Cubes (Wood Brown & Metal Cyan)
            // Right: New ResourceKit Prefabs
            // -------------------------------------------------------------------------------------
            GameObject p5 = GameObject.CreatePrimitive(PrimitiveType.Cube);
            p5.name = "Pedestal_Comparison";
            p5.transform.position = new Vector3(0f, 0.05f, 8.0f);
            p5.transform.localScale = new Vector3(5.0f, 0.10f, 2.5f);
            p5.GetComponent<MeshRenderer>().sharedMaterial = neutralPedestalMat;
            UnityEngine.Object.DestroyImmediate(p5.GetComponent<Collider>());

            // Legacy Wood Cube
            GameObject oldWood = GameObject.CreatePrimitive(PrimitiveType.Cube);
            oldWood.name = "Legacy_Wood_Scrap";
            oldWood.transform.position = new Vector3(-1.6f, 0.10f + 0.125f, 8.0f);
            oldWood.transform.localScale = new Vector3(0.45f, 0.25f, 0.70f);
            var oldWmr = oldWood.GetComponent<MeshRenderer>();
            oldWmr.sharedMaterial = sharedMat;
            var oldWblock = new MaterialPropertyBlock();
            oldWblock.SetColor("_BaseColor", new Color(0.75f, 0.39f, 0.14f));
            oldWmr.SetPropertyBlock(oldWblock);
            UnityEngine.Object.DestroyImmediate(oldWood.GetComponent<Collider>());

            // Legacy Metal Cube
            GameObject oldMetal = GameObject.CreatePrimitive(PrimitiveType.Cube);
            oldMetal.name = "Legacy_Metal_Scrap";
            oldMetal.transform.position = new Vector3(-0.6f, 0.10f + 0.125f, 8.0f);
            oldMetal.transform.localScale = new Vector3(0.45f, 0.25f, 0.70f);
            var oldMmr = oldMetal.GetComponent<MeshRenderer>();
            oldMmr.sharedMaterial = sharedMat;
            var oldMblock = new MaterialPropertyBlock();
            oldMblock.SetColor("_BaseColor", new Color(0.56f, 0.75f, 0.86f));
            oldMmr.SetPropertyBlock(oldMblock);
            UnityEngine.Object.DestroyImmediate(oldMetal.GetComponent<Collider>());

            // New Wood Resource
            GameObject newWood = (GameObject)PrefabUtility.InstantiatePrefab(woodPrefab);
            newWood.name = "New_WoodResource";
            newWood.transform.position = new Vector3(0.6f, 0.10f + 0.125f, 8.0f);
            newWood.transform.rotation = Quaternion.identity;

            // New Metal Resource
            GameObject newMetal = (GameObject)PrefabUtility.InstantiatePrefab(metalPrefab);
            newMetal.name = "New_MetalResource";
            newMetal.transform.position = new Vector3(1.6f, 0.10f + 0.125f, 8.0f);
            newMetal.transform.rotation = Quaternion.identity;

            // -------------------------------------------------------------------------------------
            // CAMERAS SETUP
            // -------------------------------------------------------------------------------------
            // 1. Hero Portrait Camera (1080x1920 portrait)
            CreateCamera("Camera_ResourceHero",
                pos: new Vector3(-1.1f, 1.4f, -1.5f),
                rot: Quaternion.Euler(32f, 36f, 0f),
                orthoSize: 0.85f,
                clear: CameraClearFlags.SolidColor,
                bg: new Color(0.20f, 0.22f, 0.26f, 1.0f));

            // 2. Replenished Supplies Portrait Camera (1080x1920 portrait)
            // True gameplay camera angle (pitch 55 degrees, orthographic size ~3.5f for tight focus on both pads)
            CreateCamera("Camera_ReplenishedSupplies_Portrait",
                pos: new Vector3(8.0f, 6.0f, -4.0f),
                rot: Quaternion.Euler(55f, 0f, 0f),
                orthoSize: 3.2f,
                clear: CameraClearFlags.SolidColor,
                bg: new Color(0.19f, 0.21f, 0.25f, 1.0f));

            // 3. Worker + Loaded Cart Portrait Camera (1080x1920 portrait)
            // Gameplay angle (pitch 55 degrees, orthographic size 2.2f)
            CreateCamera("Camera_WorkerLoadedCart_Portrait",
                pos: new Vector3(-8.0f, 5.0f, -3.2f),
                rot: Quaternion.Euler(55f, 0f, 0f),
                orthoSize: 2.3f,
                clear: CameraClearFlags.SolidColor,
                bg: new Color(0.19f, 0.21f, 0.25f, 1.0f));

            // 4. Contact Sheet Camera (1920x1080 landscape)
            CreateCamera("Camera_ContactSheet",
                pos: new Vector3(0f, 4.5f, -11.0f),
                rot: Quaternion.Euler(42f, 0f, 0f),
                orthoSize: 2.2f,
                clear: CameraClearFlags.SolidColor,
                bg: new Color(0.18f, 0.20f, 0.24f, 1.0f));

            // 5. Comparison Before / After Camera (1920x1080 landscape)
            CreateCamera("Camera_Comparison_BeforeAfter",
                pos: new Vector3(0f, 3.2f, 5.5f),
                rot: Quaternion.Euler(38f, 0f, 0f),
                orthoSize: 1.6f,
                clear: CameraClearFlags.SolidColor,
                bg: new Color(0.18f, 0.20f, 0.24f, 1.0f));

            // 6. Silhouette Detail Camera (1920x1080 landscape)
            CreateCamera("Camera_Silhouette_Detail",
                pos: new Vector3(0f, 0.65f, -1.25f),
                rot: Quaternion.Euler(18f, 0f, 0f),
                orthoSize: 0.65f,
                clear: CameraClearFlags.SolidColor,
                bg: new Color(0.18f, 0.20f, 0.24f, 1.0f));

            EditorSceneManager.SaveScene(scene, ScenePath);
            Debug.Log($"[ResourceKitBuilder] Saved preview scene to {ScenePath}");
        }

        private static Camera CreateCamera(string name, Vector3 pos, Quaternion rot, float orthoSize, CameraClearFlags clear, Color bg)
        {
            GameObject go = new GameObject(name);
            Camera cam = go.AddComponent<Camera>();
            cam.orthographic = true;
            cam.orthographicSize = orthoSize;
            cam.clearFlags = clear;
            cam.backgroundColor = bg;
            cam.nearClipPlane = 0.1f;
            cam.farClipPlane = 100f;
            go.transform.position = pos;
            go.transform.rotation = rot;
            return cam;
        }

        public static void RenderScreenshots()
        {
            Scene activeScene = SceneManager.GetActiveScene();
            if (activeScene.path != ScenePath)
                EditorSceneManager.OpenScene(ScenePath);

            string targetDir = Path.GetFullPath(Path.Combine(Application.dataPath, "../Docs/Screenshots/resource-kit"));
            if (!Directory.Exists(targetDir))
                Directory.CreateDirectory(targetDir);

            // Keep captures inside the main project.
            string parentTargetDir = targetDir;

            // 1. Contact Sheet (1920x1080 landscape)
            RenderCamToPNG("Camera_ContactSheet", 1920, 1080, "resource-kit-contact-sheet.png", targetDir, parentTargetDir);

            // 2. Hero View (1080x1920 portrait)
            RenderCamToPNG("Camera_ResourceHero", 1080, 1920, "resource-hero-portrait.png", targetDir, parentTargetDir);

            // 3. Replenished Supplies View (1080x1920 portrait)
            RenderCamToPNG("Camera_ReplenishedSupplies_Portrait", 1080, 1920, "resource-replenished-supplies-preview.png", targetDir, parentTargetDir);

            // 4. Worker + Full Mixed Cart View (1080x1920 portrait)
            RenderCamToPNG("Camera_WorkerLoadedCart_Portrait", 1080, 1920, "resource-worker-cargo-preview.png", targetDir, parentTargetDir);

            // 5. Comparison Before / After (1920x1080 landscape)
            RenderCamToPNG("Camera_Comparison_BeforeAfter", 1920, 1080, "resource-comparison-before-after.png", targetDir, parentTargetDir);

            // 6. Silhouette Detail (1920x1080 landscape)
            RenderCamToPNG("Camera_Silhouette_Detail", 1920, 1080, "resource-silhouette-detail.png", targetDir, parentTargetDir);
        }

        private static void RenderCamToPNG(string camName, int width, int height, string filename, string targetDir, string parentDir)
        {
            GameObject camGo = GameObject.Find(camName);
            if (camGo == null)
            {
                Debug.LogWarning($"[ResourceKitBuilder] Camera {camName} not found.");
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
            Debug.Log($"[ResourceKitBuilder] Rendered screenshot: {path1} ({bytes.Length} bytes)");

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
                Debug.LogWarning($"[ResourceKitBuilder] Failed to copy screenshot to parent: {ex.Message}");
            }
        }

        // =========================================================================================
        // MESH BUILDER HELPER CLASS
        // =========================================================================================

        private class MeshBuilder
        {
            private readonly List<Vector3> _vertices = new List<Vector3>();
            private readonly List<Vector3> _normals = new List<Vector3>();
            private readonly List<Vector2> _uvs = new List<Vector2>();
            private readonly List<int> _triangles = new List<int>();

            public static Vector2 GetPaletteUV(ResourcePaletteColor color)
            {
                int index = (int)color;
                int col = index % 4;
                int row = index / 4;
                float u = (col + 0.5f) / 4.0f;
                float v = (row + 0.5f) / 4.0f;
                return new Vector2(u, v);
            }

            public void AddTriangle(Vector3 v0, Vector3 v1, Vector3 v2, ResourcePaletteColor color)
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

            public void AddQuad(Vector3 bl, Vector3 tl, Vector3 tr, Vector3 br, ResourcePaletteColor color)
            {
                AddTriangle(bl, tl, tr, color);
                AddTriangle(bl, tr, br, color);
            }

            public void AddBox(Vector3 center, Vector3 size, ResourcePaletteColor color)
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

            public void AddPlank(Vector3 center, Vector3 size, ResourcePaletteColor sideColor, ResourcePaletteColor topColor, ResourcePaletteColor endColor, ResourcePaletteColor bottomColor)
            {
                Vector3 h = size * 0.5f;
                Vector3 min = center - h;
                Vector3 max = center + h;

                // Front (+Z) - Broad timber cut-grain end
                AddQuad(new Vector3(min.x, min.y, max.z), new Vector3(min.x, max.y, max.z), new Vector3(max.x, max.y, max.z), new Vector3(max.x, min.y, max.z), endColor);
                // Back (-Z) - Broad timber cut-grain end
                AddQuad(new Vector3(max.x, min.y, min.z), new Vector3(max.x, max.y, min.z), new Vector3(min.x, max.y, min.z), new Vector3(min.x, min.y, min.z), endColor);
                // Right (+X) - Honey cedar flank
                AddQuad(new Vector3(max.x, min.y, max.z), new Vector3(max.x, max.y, max.z), new Vector3(max.x, max.y, min.z), new Vector3(max.x, min.y, min.z), sideColor);
                // Left (-X) - Honey cedar flank
                AddQuad(new Vector3(min.x, min.y, min.z), new Vector3(min.x, max.y, min.z), new Vector3(min.x, max.y, max.z), new Vector3(min.x, min.y, max.z), sideColor);
                // Top (+Y) - Golden pine top facet
                AddQuad(new Vector3(min.x, max.y, max.z), new Vector3(min.x, max.y, min.z), new Vector3(max.x, max.y, min.z), new Vector3(max.x, max.y, max.z), topColor);
                // Bottom (-Y) - Deep shadow timber base
                AddQuad(new Vector3(min.x, min.y, min.z), new Vector3(min.x, min.y, max.z), new Vector3(max.x, min.y, max.z), new Vector3(max.x, min.y, min.z), bottomColor);
            }

            public void AddTrapezoidBillet(Vector3 center, float baseWidth, float topWidth, float height, float length, ResourcePaletteColor bodyColor, ResourcePaletteColor highlightColor, ResourcePaletteColor endColor, ResourcePaletteColor darkColor)
            {
                float halfLen = length * 0.5f;
                float halfH = height * 0.5f;
                float halfBase = baseWidth * 0.5f;
                float halfTop = topWidth * 0.5f;

                float yMin = center.y - halfH;
                float yMax = center.y + halfH;
                float zMin = center.z - halfLen;
                float zMax = center.z + halfLen;

                // 8 vertices of trapezoidal billet:
                // Bottom 4:
                Vector3 b_l_back = new Vector3(center.x - halfBase, yMin, zMin);
                Vector3 b_r_back = new Vector3(center.x + halfBase, yMin, zMin);
                Vector3 b_r_front = new Vector3(center.x + halfBase, yMin, zMax);
                Vector3 b_l_front = new Vector3(center.x - halfBase, yMin, zMax);

                // Top 4:
                Vector3 t_l_back = new Vector3(center.x - halfTop, yMax, zMin);
                Vector3 t_r_back = new Vector3(center.x + halfTop, yMax, zMin);
                Vector3 t_r_front = new Vector3(center.x + halfTop, yMax, zMax);
                Vector3 t_l_front = new Vector3(center.x - halfTop, yMax, zMax);

                // Front (+Z) trapezoid
                AddQuad(b_l_front, t_l_front, t_r_front, b_r_front, endColor);
                // Back (-Z) trapezoid
                AddQuad(b_r_back, t_r_back, t_l_back, b_l_back, endColor);

                // Sloped Left flank (-X)
                AddQuad(b_l_back, t_l_back, t_l_front, b_l_front, bodyColor);
                // Sloped Right flank (+X)
                AddQuad(b_r_front, t_r_front, t_r_back, b_r_back, bodyColor);

                // Top ridge (+Y)
                AddQuad(t_l_front, t_l_back, t_r_back, t_r_front, highlightColor);
                // Bottom (-Y)
                AddQuad(b_l_back, b_l_front, b_r_front, b_r_back, darkColor);
            }

            public void AddWaistStrap(float width, float topWidth, float bottomY, float stepY, float topY, float strapZ, float strapHalfWidth, ResourcePaletteColor strapColor)
            {
                float zMin = strapZ - strapHalfWidth;
                float zMax = strapZ + strapHalfWidth;
                float halfW = width * 0.5f;
                float halfTop = topWidth * 0.5f;

                // 1. Bottom strap quad (-Y)
                AddQuad(
                    new Vector3(-halfW, bottomY, zMin),
                    new Vector3(-halfW, bottomY, zMax),
                    new Vector3(halfW, bottomY, zMax),
                    new Vector3(halfW, bottomY, zMin),
                    strapColor
                );

                // 2. Left vertical lower strap
                AddQuad(
                    new Vector3(-halfW, bottomY, zMax),
                    new Vector3(-halfW, stepY, zMax),
                    new Vector3(-halfW, stepY, zMin),
                    new Vector3(-halfW, bottomY, zMin),
                    strapColor
                );

                // 3. Left horizontal step strap
                AddQuad(
                    new Vector3(-halfW, stepY, zMin),
                    new Vector3(-halfW, stepY, zMax),
                    new Vector3(-halfTop, stepY, zMax),
                    new Vector3(-halfTop, stepY, zMin),
                    strapColor
                );

                // 4. Left vertical upper strap
                AddQuad(
                    new Vector3(-halfTop, stepY, zMax),
                    new Vector3(-halfTop, topY, zMax),
                    new Vector3(-halfTop, topY, zMin),
                    new Vector3(-halfTop, stepY, zMin),
                    strapColor
                );

                // 5. Top strap quad (+Y)
                AddQuad(
                    new Vector3(-halfTop, topY, zMax),
                    new Vector3(-halfTop, topY, zMin),
                    new Vector3(halfTop, topY, zMin),
                    new Vector3(halfTop, topY, zMax),
                    strapColor
                );

                // 6. Right vertical upper strap
                AddQuad(
                    new Vector3(halfTop, topY, zMax),
                    new Vector3(halfTop, stepY, zMax),
                    new Vector3(halfTop, stepY, zMin),
                    new Vector3(halfTop, topY, zMin),
                    strapColor
                );

                // 7. Right horizontal step strap
                AddQuad(
                    new Vector3(halfTop, stepY, zMin),
                    new Vector3(halfTop, stepY, zMax),
                    new Vector3(halfW, stepY, zMax),
                    new Vector3(halfW, stepY, zMin),
                    strapColor
                );

                // 8. Right vertical lower strap
                AddQuad(
                    new Vector3(halfW, stepY, zMax),
                    new Vector3(halfW, bottomY, zMax),
                    new Vector3(halfW, bottomY, zMin),
                    new Vector3(halfW, stepY, zMin),
                    strapColor
                );
            }

            public Mesh ToMesh(string name)
            {
                var mesh = new Mesh
                {
                    name = name,
                    vertices = _vertices.ToArray(),
                    normals = _normals.ToArray(),
                    uv = _uvs.ToArray(),
                    triangles = _triangles.ToArray()
                };
                mesh.RecalculateNormals();
                mesh.RecalculateBounds();
                return mesh;
            }
        }
    }
}
