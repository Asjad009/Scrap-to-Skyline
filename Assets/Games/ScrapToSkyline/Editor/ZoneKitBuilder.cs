using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace Games.ScrapToSkyline.Editor
{
    public static class ZoneKitBuilder
    {
        private const string RootDir = "Assets/Games/ScrapToSkyline/Content/Art/ZoneKit";
        private const string MatDir = RootDir + "/Materials";
        private const string MeshDir = RootDir + "/Meshes";
        private const string PrefabDir = RootDir + "/Prefabs";
        private const string TexDir = RootDir + "/Textures";
        private const string PalettePath = TexDir + "/T_ZoneKit_Palette.png";
        private const string MaterialPath = MatDir + "/MAT_ZoneKit_Shared.mat";

        public enum ZonePaletteColor
        {
            // Row 0: Warm Wood & Timbers (c=0..3, r=0)
            WoodWarm = 0,       // Rich honey cedar (#C4722A) - restored framing & slats
            WoodLight = 1,      // Polished pine (#E5A84B) - counters, signs, light trim
            WoodDark = 2,       // Deep walnut (#5A3314) - heavy rafters, bridge arches
            WoodWeathered = 3,  // Driftwood grey-brown (#78604F) - broken / damaged timber

            // Row 1: Stone, Brick & Soil (c=0..3, r=1)
            StoneClean = 4,     // Pale limestone (#D2C8BC) - fountain, balustrade, paving
            StoneCobble = 5,    // Slate / river cobble (#8A8077) - curbs, bridge abutments
            StoneTerracotta = 6,// Warm terracotta brick (#B3543A) - planters, workshop brick
            StoneSoil = 7,      // Rich garden soil (#4A3C31) - garden loam, mud

            // Row 2: Metals & Street Hardware (c=0..3, r=2)
            MetalSlateSteel = 8,// Slate structural steel (#64748B) - shed framing, fence rails
            MetalCastIron = 9,  // Dark cast iron (#293241) - lamp posts, bench legs
            MetalGoldBrass = 10,// Warm brass / gold glow (#F59E0B) - finials, lanterns, bell
            MetalRust = 11,     // Reddish rust (#994D38) - oxidised damaged metal

            // Row 3: Cheerful Accents, Water & Foliage (c=0..3, r=3)
            TealSkyline = 12,   // Signature Skyline Teal (#14B8A6) - awnings, gazebo roof
            OrangeBright = 13,  // Warm orange accent (#F97316) - stripes, flowers, signs
            FoliageLush = 14,   // Vibrant leafy green (#22C55E) - bushes, hedge, foliage
            WaterPark = 15      // Sparkling clear cyan-blue (#38BDF8) - fountain water, river
        }

        private static readonly Color[] PaletteSwatches = new Color[16]
        {
            // Row 0: Warm Wood & Timbers
            new Color(0.769f, 0.447f, 0.165f), // WoodWarm (#C4722A)
            new Color(0.898f, 0.659f, 0.294f), // WoodLight (#E5A84B)
            new Color(0.353f, 0.200f, 0.078f), // WoodDark (#5A3314)
            new Color(0.471f, 0.376f, 0.310f), // WoodWeathered (#78604F)

            // Row 1: Stone, Brick & Soil
            new Color(0.824f, 0.784f, 0.737f), // StoneClean (#D2C8BC)
            new Color(0.541f, 0.502f, 0.467f), // StoneCobble (#8A8077)
            new Color(0.702f, 0.329f, 0.227f), // StoneTerracotta (#B3543A)
            new Color(0.290f, 0.235f, 0.192f), // StoneSoil (#4A3C31)

            // Row 2: Metals & Street Hardware
            new Color(0.392f, 0.455f, 0.545f), // MetalSlateSteel (#64748B)
            new Color(0.161f, 0.196f, 0.255f), // MetalCastIron (#293241)
            new Color(0.961f, 0.620f, 0.043f), // MetalGoldBrass (#F59E0B)
            new Color(0.600f, 0.302f, 0.220f), // MetalRust (#994D38)

            // Row 3: Cheerful Accents, Water & Foliage
            new Color(0.078f, 0.722f, 0.651f), // TealSkyline (#14B8A6)
            new Color(0.976f, 0.451f, 0.086f), // OrangeBright (#F97316)
            new Color(0.133f, 0.773f, 0.369f), // FoliageLush (#22C55E)
            new Color(0.220f, 0.741f, 0.973f)  // WaterPark (#38BDF8)
        };

        [MenuItem("ScrapToSkyline/Zone Kit/Build All")]
        public static void BuildAll()
        {
            Debug.Log("[ZoneKitBuilder] Starting Zone Kit procedural build...");
            EnsureDirectories();

            Texture2D paletteTex = CreatePaletteTexture();
            Material sharedMat = CreateSharedMaterial(paletteTex);

            // =========================================================================
            // ZONE 2: WORKSHOP STREET
            // =========================================================================

            // 1. KIOSK (4 parts)
            BuildRestorableAsset(
                baseName: "Kiosk",
                partNames: new[] { "Part_01_Base", "Part_02_Counter", "Part_03_Shelves", "Part_04_Canopy" },
                partMeshes: new[] { BuildKioskPart1(), BuildKioskPart2(), BuildKioskPart3(), BuildKioskPart4() },
                brokenMesh: BuildKioskBroken(),
                sharedMat: sharedMat
            );

            // 2. STREET LAMP (3 parts)
            BuildRestorableAsset(
                baseName: "StreetLamp",
                partNames: new[] { "Part_01_Base", "Part_02_Post", "Part_03_Lantern" },
                partMeshes: new[] { BuildStreetLampPart1(), BuildStreetLampPart2(), BuildStreetLampPart3() },
                brokenMesh: BuildStreetLampBroken(),
                sharedMat: sharedMat
            );

            // 3. WORKBENCH SHED (4 parts)
            BuildRestorableAsset(
                baseName: "WorkbenchShed",
                partNames: new[] { "Part_01_Deck", "Part_02_Workbench", "Part_03_Pegboard", "Part_04_Roof" },
                partMeshes: new[] { BuildWorkbenchShedPart1(), BuildWorkbenchShedPart2(), BuildWorkbenchShedPart3(), BuildWorkbenchShedPart4() },
                brokenMesh: BuildWorkbenchShedBroken(),
                sharedMat: sharedMat
            );

            // 4. NOTICE BOARD (3 parts)
            BuildRestorableAsset(
                baseName: "NoticeBoard",
                partNames: new[] { "Part_01_Posts", "Part_02_Board", "Part_03_Canopy" },
                partMeshes: new[] { BuildNoticeBoardPart1(), BuildNoticeBoardPart2(), BuildNoticeBoardPart3() },
                brokenMesh: BuildNoticeBoardBroken(),
                sharedMat: sharedMat
            );

            // 5. FENCE SET (3 parts for restorable, plus 4 modular pieces)
            BuildRestorableAsset(
                baseName: "Fence",
                partNames: new[] { "Part_01_Posts", "Part_02_Rails", "Part_03_Pickets" },
                partMeshes: new[] { BuildFencePart1(), BuildFencePart2(), BuildFencePart3() },
                brokenMesh: BuildFenceBroken(),
                sharedMat: sharedMat
            );

            // Modular Fence Set Pieces
            BuildSinglePrefab("Fence_Straight", BuildFenceStraightMesh(), sharedMat);
            BuildSinglePrefab("Fence_Corner", BuildFenceCornerMesh(), sharedMat);
            BuildSinglePrefab("Fence_Post", BuildFencePostMesh(), sharedMat);
            BuildSinglePrefab("Fence_Gate", BuildFenceGateMesh(), sharedMat);

            // =========================================================================
            // ZONE 3: RIVERSIDE PARK
            // =========================================================================

            // 6. SMALL BRIDGE (4 parts)
            BuildRestorableAsset(
                baseName: "Bridge",
                partNames: new[] { "Part_01_Abutments", "Part_02_Arches", "Part_03_Deck", "Part_04_Parapets" },
                partMeshes: new[] { BuildBridgePart1(), BuildBridgePart2(), BuildBridgePart3(), BuildBridgePart4() },
                brokenMesh: BuildBridgeBroken(),
                sharedMat: sharedMat
            );

            // 7. FOUNTAIN (4 parts)
            BuildRestorableAsset(
                baseName: "Fountain",
                partNames: new[] { "Part_01_Basin", "Part_02_LowerTier", "Part_03_UpperTier", "Part_04_Water" },
                partMeshes: new[] { BuildFountainPart1(), BuildFountainPart2(), BuildFountainPart3(), BuildFountainPart4() },
                brokenMesh: BuildFountainBroken(),
                sharedMat: sharedMat
            );

            // 8. GARDEN BED (4 parts)
            BuildRestorableAsset(
                baseName: "GardenBed",
                partNames: new[] { "Part_01_Border", "Part_02_Soil", "Part_03_Shrubs", "Part_04_Flowers" },
                partMeshes: new[] { BuildGardenBedPart1(), BuildGardenBedPart2(), BuildGardenBedPart3(), BuildGardenBedPart4() },
                brokenMesh: BuildGardenBedBroken(),
                sharedMat: sharedMat
            );

            // 9. GAZEBO (4 parts)
            BuildRestorableAsset(
                baseName: "Gazebo",
                partNames: new[] { "Part_01_Plinth", "Part_02_Columns", "Part_03_Rafters", "Part_04_Roof" },
                partMeshes: new[] { BuildGazeboPart1(), BuildGazeboPart2(), BuildGazeboPart3(), BuildGazeboPart4() },
                brokenMesh: BuildGazeboBroken(),
                sharedMat: sharedMat
            );

            // 10. PARK BENCH (3 parts)
            BuildRestorableAsset(
                baseName: "ParkBench",
                partNames: new[] { "Part_01_Trestles", "Part_02_Seat", "Part_03_Backrest" },
                partMeshes: new[] { BuildParkBenchPart1(), BuildParkBenchPart2(), BuildParkBenchPart3() },
                brokenMesh: BuildParkBenchBroken(),
                sharedMat: sharedMat
            );

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[ZoneKitBuilder] Zone Kit build complete! All meshes, materials, and prefabs created.");
        }

        private static void EnsureDirectories()
        {
            string parent = "Assets/Games/ScrapToSkyline/Content/Art";
            if (!AssetDatabase.IsValidFolder(RootDir))
                AssetDatabase.CreateFolder(parent, "ZoneKit");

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
            tex.name = "T_ZoneKit_Palette";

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
                mat.name = "MAT_ZoneKit_Shared";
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

        private static void BuildRestorableAsset(string baseName, string[] partNames, Mesh[] partMeshes, Mesh brokenMesh, Material sharedMat)
        {
            // 1. Save all part meshes
            Mesh[] savedPartMeshes = new Mesh[partMeshes.Length];
            for (int i = 0; i < partMeshes.Length; i++)
            {
                string partMeshName = $"Mesh_{baseName}_{partNames[i]}";
                savedPartMeshes[i] = SaveOrUpdateMesh(partMeshes[i], partMeshName);
            }

            // 2. Save broken mesh
            string brokenMeshName = $"Mesh_{baseName}_Broken";
            Mesh savedBrokenMesh = SaveOrUpdateMesh(brokenMesh, brokenMeshName);

            // 3. Build Individual Part Prefabs (<BaseName>_Part_01.prefab, etc.)
            for (int i = 0; i < partNames.Length; i++)
            {
                string partPrefabName = $"{baseName}_{partNames[i]}";
                GameObject partGo = new GameObject(partPrefabName);
                var mf = partGo.AddComponent<MeshFilter>();
                mf.sharedMesh = savedPartMeshes[i];
                var mr = partGo.AddComponent<MeshRenderer>();
                mr.sharedMaterial = sharedMat;
                mr.shadowCastingMode = ShadowCastingMode.Off;
                mr.receiveShadows = false;

                string partPrefabPath = $"{PrefabDir}/{partPrefabName}.prefab";
                PrefabUtility.SaveAsPrefabAsset(partGo, partPrefabPath);
                UnityEngine.Object.DestroyImmediate(partGo);
            }

            // 4. Build Broken Prefab (<BaseName>_Broken.prefab)
            {
                string brokenPrefabName = $"{baseName}_Broken";
                GameObject brokenGo = new GameObject(brokenPrefabName);
                var mf = brokenGo.AddComponent<MeshFilter>();
                mf.sharedMesh = savedBrokenMesh;
                var mr = brokenGo.AddComponent<MeshRenderer>();
                mr.sharedMaterial = sharedMat;
                mr.shadowCastingMode = ShadowCastingMode.Off;
                mr.receiveShadows = false;

                string brokenPrefabPath = $"{PrefabDir}/{brokenPrefabName}.prefab";
                PrefabUtility.SaveAsPrefabAsset(brokenGo, brokenPrefabPath);
                UnityEngine.Object.DestroyImmediate(brokenGo);
            }

            // 5. Build Restored Prefab (<BaseName>_Restored.prefab) containing 3-4 build stage parts as child GameObjects!
            {
                string restoredPrefabName = $"{baseName}_Restored";
                GameObject restoredGo = new GameObject(restoredPrefabName);
                for (int i = 0; i < partNames.Length; i++)
                {
                    GameObject child = new GameObject(partNames[i]);
                    child.transform.SetParent(restoredGo.transform, false);
                    child.transform.localPosition = Vector3.zero;
                    child.transform.localRotation = Quaternion.identity;
                    child.transform.localScale = Vector3.one;

                    var mf = child.AddComponent<MeshFilter>();
                    mf.sharedMesh = savedPartMeshes[i];
                    var mr = child.AddComponent<MeshRenderer>();
                    mr.sharedMaterial = sharedMat;
                    mr.shadowCastingMode = ShadowCastingMode.Off;
                    mr.receiveShadows = false;
                }

                string restoredPrefabPath = $"{PrefabDir}/{restoredPrefabName}.prefab";
                PrefabUtility.SaveAsPrefabAsset(restoredGo, restoredPrefabPath);
                UnityEngine.Object.DestroyImmediate(restoredGo);
            }

            Debug.Log($"[ZoneKitBuilder] Built restorable asset family for '{baseName}' with {partNames.Length} stage parts, Broken and Restored prefabs.");
        }

        private static void BuildSinglePrefab(string prefabName, Mesh mesh, Material sharedMat)
        {
            string meshName = $"Mesh_{prefabName}";
            Mesh savedMesh = SaveOrUpdateMesh(mesh, meshName);

            GameObject go = new GameObject(prefabName);
            var mf = go.AddComponent<MeshFilter>();
            mf.sharedMesh = savedMesh;
            var mr = go.AddComponent<MeshRenderer>();
            mr.sharedMaterial = sharedMat;
            mr.shadowCastingMode = ShadowCastingMode.Off;
            mr.receiveShadows = false;

            string prefabPath = $"{PrefabDir}/{prefabName}.prefab";
            PrefabUtility.SaveAsPrefabAsset(go, prefabPath);
            UnityEngine.Object.DestroyImmediate(go);
            Debug.Log($"[ZoneKitBuilder] Built single prefab '{prefabName}'.");
        }

        // =========================================================================
        // MESH BUILDER PRIMITIVE UTILITIES
        // =========================================================================

        public class MeshBuilder
        {
            private readonly List<Vector3> _vertices = new List<Vector3>();
            private readonly List<Vector3> _normals = new List<Vector3>();
            private readonly List<Vector2> _uvs = new List<Vector2>();
            private readonly List<int> _triangles = new List<int>();

            public static Vector2 GetPaletteUV(ZonePaletteColor color)
            {
                int index = (int)color;
                int col = index % 4;
                int row = index / 4;
                float u = (col + 0.5f) / 4.0f;
                float v = (row + 0.5f) / 4.0f;
                return new Vector2(u, v);
            }

            public void AddTriangle(Vector3 v0, Vector3 v1, Vector3 v2, ZonePaletteColor color)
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

            public void AddQuad(Vector3 bl, Vector3 tl, Vector3 tr, Vector3 br, ZonePaletteColor color)
            {
                AddTriangle(bl, tl, tr, color);
                AddTriangle(bl, tr, br, color);
            }

            public void AddBox(Vector3 center, Vector3 size, ZonePaletteColor color)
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

            public void AddOrientedBox(Vector3 center, Vector3 size, Quaternion rot, ZonePaletteColor color)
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

            public void AddCylinder(Vector3 start, Vector3 end, float radius, int segments, ZonePaletteColor sideColor, ZonePaletteColor capColor)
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

            public void AddCone(Vector3 baseCenter, float baseRadius, Vector3 apex, int segments, ZonePaletteColor sideColor, ZonePaletteColor capColor)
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

            public void AddOctagonalPrism(Vector3 center, float radius, float height, ZonePaletteColor sideColor, ZonePaletteColor capColor)
            {
                int segments = 8;
                Vector3 baseCenter = center - new Vector3(0, height * 0.5f, 0);
                Vector3 topCenter = center + new Vector3(0, height * 0.5f, 0);
                AddCylinder(baseCenter, topCenter, radius, segments, sideColor, capColor);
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

        // =========================================================================
        // 1. KIOSK MESH GENERATORS (ZONE 2)
        // =========================================================================

        private static Mesh BuildKioskPart1()
        {
            var mb = new MeshBuilder();
            // Solid stone/timber base plinth
            mb.AddBox(new Vector3(0f, 0.06f, 0f), new Vector3(2.40f, 0.12f, 2.00f), ZonePaletteColor.StoneClean);
            // Polished floor deck
            mb.AddBox(new Vector3(0f, 0.14f, 0f), new Vector3(2.28f, 0.04f, 1.88f), ZonePaletteColor.WoodWarm);
            // Front step
            mb.AddBox(new Vector3(0f, 0.04f, 1.05f), new Vector3(0.80f, 0.08f, 0.22f), ZonePaletteColor.StoneCobble);
            return mb.Build("Mesh_Kiosk_Part_01");
        }

        private static Mesh BuildKioskPart2()
        {
            var mb = new MeshBuilder();
            // 4 vertical structural timber posts
            mb.AddBox(new Vector3(-1.05f, 1.25f, -0.85f), new Vector3(0.12f, 2.20f, 0.12f), ZonePaletteColor.WoodDark);
            mb.AddBox(new Vector3( 1.05f, 1.25f, -0.85f), new Vector3(0.12f, 2.20f, 0.12f), ZonePaletteColor.WoodDark);
            mb.AddBox(new Vector3(-1.05f, 1.25f,  0.85f), new Vector3(0.12f, 2.20f, 0.12f), ZonePaletteColor.WoodDark);
            mb.AddBox(new Vector3( 1.05f, 1.25f,  0.85f), new Vector3(0.12f, 2.20f, 0.12f), ZonePaletteColor.WoodDark);

            // Front service counter body
            mb.AddBox(new Vector3(0f, 0.65f, 0.70f), new Vector3(1.80f, 0.70f, 0.35f), ZonePaletteColor.WoodWarm);
            // Polished pine counter top
            mb.AddBox(new Vector3(0f, 1.02f, 0.70f), new Vector3(1.92f, 0.06f, 0.45f), ZonePaletteColor.WoodLight);
            // Brass cash register / service bell on counter
            mb.AddBox(new Vector3(0.45f, 1.10f, 0.70f), new Vector3(0.24f, 0.10f, 0.22f), ZonePaletteColor.MetalGoldBrass);
            return mb.Build("Mesh_Kiosk_Part_02");
        }

        private static Mesh BuildKioskPart3()
        {
            var mb = new MeshBuilder();
            // Back wooden wall
            mb.AddBox(new Vector3(0f, 1.25f, -0.86f), new Vector3(2.05f, 2.15f, 0.06f), ZonePaletteColor.WoodWarm);
            // Side half-walls
            mb.AddBox(new Vector3(-1.05f, 0.75f, 0f), new Vector3(0.06f, 1.15f, 1.60f), ZonePaletteColor.WoodWarm);
            mb.AddBox(new Vector3( 1.05f, 0.75f, 0f), new Vector3(0.06f, 1.15f, 1.60f), ZonePaletteColor.WoodWarm);

            // 2 display shelves on rear wall
            mb.AddBox(new Vector3(0f, 1.20f, -0.72f), new Vector3(1.80f, 0.04f, 0.22f), ZonePaletteColor.WoodLight);
            mb.AddBox(new Vector3(0f, 1.65f, -0.72f), new Vector3(1.80f, 0.04f, 0.22f), ZonePaletteColor.WoodLight);

            // Chunky toy-like goods & merchandise boxes on shelves
            mb.AddBox(new Vector3(-0.55f, 1.32f, -0.72f), new Vector3(0.18f, 0.20f, 0.16f), ZonePaletteColor.OrangeBright);
            mb.AddBox(new Vector3( 0.00f, 1.31f, -0.72f), new Vector3(0.16f, 0.18f, 0.16f), ZonePaletteColor.TealSkyline);
            mb.AddBox(new Vector3( 0.50f, 1.34f, -0.72f), new Vector3(0.22f, 0.24f, 0.16f), ZonePaletteColor.WoodLight);
            mb.AddBox(new Vector3(-0.30f, 1.76f, -0.72f), new Vector3(0.20f, 0.18f, 0.16f), ZonePaletteColor.MetalGoldBrass);
            mb.AddBox(new Vector3( 0.35f, 1.75f, -0.72f), new Vector3(0.18f, 0.16f, 0.16f), ZonePaletteColor.OrangeBright);
            return mb.Build("Mesh_Kiosk_Part_03");
        }

        private static Mesh BuildKioskPart4()
        {
            var mb = new MeshBuilder();
            // Roof perimeter framing ring
            mb.AddBox(new Vector3(0f, 2.36f, 0.02f), new Vector3(2.46f, 0.08f, 2.18f), ZonePaletteColor.WoodDark);

            // Angled front striped canopy awning (alternating Teal and Orange panels)
            int stripes = 6;
            float stripeW = 2.40f / stripes;
            for (int s = 0; s < stripes; s++)
            {
                float xL = -1.20f + s * stripeW;
                float xR = xL + stripeW;
                var col = (s % 2 == 0) ? ZonePaletteColor.TealSkyline : ZonePaletteColor.OrangeBright;
                // Slanted quad from (2.42, 0.2) to (2.08, 1.15)
                Vector3 tl = new Vector3(xL, 2.44f,  0.10f);
                Vector3 tr = new Vector3(xR, 2.44f,  0.10f);
                Vector3 bl = new Vector3(xL, 2.10f,  1.15f);
                Vector3 br = new Vector3(xR, 2.10f,  1.15f);
                mb.AddQuad(bl, tl, tr, br, col);
            }

            // Back roof plane
            mb.AddOrientedBox(new Vector3(0f, 2.42f, -0.45f), new Vector3(2.40f, 0.06f, 1.05f), Quaternion.Euler(12f, 0f, 0f), ZonePaletteColor.TealSkyline);
            // Front scalloped valance trim
            mb.AddBox(new Vector3(0f, 2.02f, 1.15f), new Vector3(2.40f, 0.14f, 0.04f), ZonePaletteColor.TealSkyline);

            // Front signboard
            mb.AddBox(new Vector3(0f, 2.54f, 1.05f), new Vector3(1.45f, 0.28f, 0.06f), ZonePaletteColor.WoodLight);
            mb.AddBox(new Vector3(-0.65f, 2.54f, 1.02f), new Vector3(0.04f, 0.34f, 0.04f), ZonePaletteColor.MetalGoldBrass);
            mb.AddBox(new Vector3( 0.65f, 2.54f, 1.02f), new Vector3(0.04f, 0.34f, 0.04f), ZonePaletteColor.MetalGoldBrass);
            return mb.Build("Mesh_Kiosk_Part_04");
        }

        private static Mesh BuildKioskBroken()
        {
            var mb = new MeshBuilder();
            // Cracked weathered base plinth
            mb.AddBox(new Vector3(0f, 0.06f, 0f), new Vector3(2.35f, 0.12f, 1.95f), ZonePaletteColor.StoneCobble);
            mb.AddBox(new Vector3(0f, 0.13f, 0f), new Vector3(2.20f, 0.04f, 1.80f), ZonePaletteColor.WoodWeathered);
            mb.AddBox(new Vector3(0f, 0.04f, 1.05f), new Vector3(0.70f, 0.08f, 0.22f), ZonePaletteColor.StoneCobble);

            // 4 posts - 2 tilted and weathered
            mb.AddOrientedBox(new Vector3(-1.05f, 1.20f, -0.85f), new Vector3(0.12f, 2.15f, 0.12f), Quaternion.Euler(0f, 0f, -5f), ZonePaletteColor.WoodWeathered);
            mb.AddBox(new Vector3( 1.05f, 1.25f, -0.85f), new Vector3(0.12f, 2.20f, 0.12f), ZonePaletteColor.WoodWeathered);
            mb.AddOrientedBox(new Vector3(-1.00f, 1.15f,  0.85f), new Vector3(0.12f, 2.10f, 0.12f), Quaternion.Euler(-4f, 0f, 6f), ZonePaletteColor.WoodWeathered);
            mb.AddBox(new Vector3( 1.05f, 1.20f,  0.85f), new Vector3(0.12f, 2.10f, 0.12f), ZonePaletteColor.WoodWeathered);

            // Broken counter tilted
            mb.AddOrientedBox(new Vector3(0f, 0.62f, 0.70f), new Vector3(1.75f, 0.66f, 0.35f), Quaternion.Euler(0f, 0f, -3.5f), ZonePaletteColor.WoodWeathered);
            mb.AddOrientedBox(new Vector3(-0.35f, 0.98f, 0.70f), new Vector3(1.10f, 0.06f, 0.44f), Quaternion.Euler(0f, 0f, -4f), ZonePaletteColor.WoodWeathered);

            // Broken shelves with knocked over crate
            mb.AddBox(new Vector3(0f, 1.25f, -0.86f), new Vector3(2.00f, 2.10f, 0.06f), ZonePaletteColor.WoodWeathered);
            mb.AddOrientedBox(new Vector3(-0.30f, 1.15f, -0.72f), new Vector3(1.10f, 0.04f, 0.22f), Quaternion.Euler(0f, 0f, -7f), ZonePaletteColor.WoodWeathered);
            mb.AddOrientedBox(new Vector3(0.20f, 0.22f, 0.20f), new Vector3(0.20f, 0.18f, 0.16f), Quaternion.Euler(15f, 20f, -10f), ZonePaletteColor.OrangeBright);

            // Sagging broken canopy tilted downwards
            mb.AddOrientedBox(new Vector3(0f, 2.22f, 0.05f), new Vector3(2.35f, 0.08f, 2.10f), Quaternion.Euler(-11f, 0f, -5f), ZonePaletteColor.WoodWeathered);
            // Broken hanging signboard
            mb.AddOrientedBox(new Vector3(0.10f, 2.30f, 1.00f), new Vector3(1.40f, 0.26f, 0.06f), Quaternion.Euler(0f, 0f, -14f), ZonePaletteColor.WoodWeathered);
            return mb.Build("Mesh_Kiosk_Broken");
        }

        // =========================================================================
        // 2. STREET LAMP MESH GENERATORS (ZONE 2)
        // =========================================================================

        private static Mesh BuildStreetLampPart1()
        {
            var mb = new MeshBuilder();
            // Square concrete ground footing
            mb.AddBox(new Vector3(0f, 0.08f, 0f), new Vector3(0.60f, 0.16f, 0.60f), ZonePaletteColor.StoneClean);
            // Octagonal cast-iron plinth base
            mb.AddOctagonalPrism(new Vector3(0f, 0.24f, 0f), 0.26f, 0.16f, ZonePaletteColor.MetalCastIron, ZonePaletteColor.MetalCastIron);
            // Stepped transition collar
            mb.AddCylinder(new Vector3(0f, 0.32f, 0f), new Vector3(0f, 0.45f, 0f), 0.18f, 8, ZonePaletteColor.MetalCastIron, ZonePaletteColor.MetalCastIron);
            // 4 brass anchor bolts
            mb.AddBox(new Vector3(-0.20f, 0.18f, -0.20f), new Vector3(0.05f, 0.05f, 0.05f), ZonePaletteColor.MetalGoldBrass);
            mb.AddBox(new Vector3( 0.20f, 0.18f, -0.20f), new Vector3(0.05f, 0.05f, 0.05f), ZonePaletteColor.MetalGoldBrass);
            mb.AddBox(new Vector3(-0.20f, 0.18f,  0.20f), new Vector3(0.05f, 0.05f, 0.05f), ZonePaletteColor.MetalGoldBrass);
            mb.AddBox(new Vector3( 0.20f, 0.18f,  0.20f), new Vector3(0.05f, 0.05f, 0.05f), ZonePaletteColor.MetalGoldBrass);
            return mb.Build("Mesh_StreetLamp_Part_01");
        }

        private static Mesh BuildStreetLampPart2()
        {
            var mb = new MeshBuilder();
            // Main fluted cast-iron column pole
            mb.AddCylinder(new Vector3(0f, 0.45f, 0f), new Vector3(0f, 2.50f, 0f), 0.08f, 8, ZonePaletteColor.MetalCastIron, ZonePaletteColor.MetalCastIron);
            // Ornamental mid-height gold rings
            mb.AddCylinder(new Vector3(0f, 1.25f, 0f), new Vector3(0f, 1.30f, 0f), 0.10f, 8, ZonePaletteColor.MetalGoldBrass, ZonePaletteColor.MetalGoldBrass);
            mb.AddCylinder(new Vector3(0f, 2.10f, 0f), new Vector3(0f, 2.15f, 0f), 0.10f, 8, ZonePaletteColor.MetalGoldBrass, ZonePaletteColor.MetalGoldBrass);
            // Horizontal ladder rest rung
            mb.AddBox(new Vector3(0f, 2.25f, 0f), new Vector3(0.52f, 0.04f, 0.04f), ZonePaletteColor.MetalCastIron);
            mb.AddBox(new Vector3(-0.26f, 2.25f, 0f), new Vector3(0.04f, 0.08f, 0.04f), ZonePaletteColor.MetalGoldBrass);
            mb.AddBox(new Vector3( 0.26f, 2.25f, 0f), new Vector3(0.04f, 0.08f, 0.04f), ZonePaletteColor.MetalGoldBrass);
            // Curved scrollwork brackets under lantern base
            mb.AddOrientedBox(new Vector3(-0.12f, 2.42f, 0f), new Vector3(0.04f, 0.18f, 0.04f), Quaternion.Euler(0f, 0f, 35f), ZonePaletteColor.MetalCastIron);
            mb.AddOrientedBox(new Vector3( 0.12f, 2.42f, 0f), new Vector3(0.04f, 0.18f, 0.04f), Quaternion.Euler(0f, 0f, -35f), ZonePaletteColor.MetalCastIron);
            return mb.Build("Mesh_StreetLamp_Part_02");
        }

        private static Mesh BuildStreetLampPart3()
        {
            var mb = new MeshBuilder();
            // Lantern base cup
            mb.AddOctagonalPrism(new Vector3(0f, 2.54f, 0f), 0.18f, 0.08f, ZonePaletteColor.MetalCastIron, ZonePaletteColor.MetalCastIron);
            // 6 cast-iron corner struts of hexagonal lantern cage
            int struts = 6;
            float lanternR = 0.20f;
            for (int i = 0; i < struts; i++)
            {
                float ang = i * Mathf.PI * 2f / struts;
                Vector3 ptB = new Vector3(Mathf.Cos(ang) * lanternR, 2.58f, Mathf.Sin(ang) * lanternR);
                Vector3 ptT = new Vector3(Mathf.Cos(ang) * (lanternR * 1.15f), 2.92f, Mathf.Sin(ang) * (lanternR * 1.15f));
                mb.AddCylinder(ptB, ptT, 0.02f, 4, ZonePaletteColor.MetalCastIron, ZonePaletteColor.MetalCastIron);
            }

            // Glowing bright warm lamp core (glowing gold)
            mb.AddBox(new Vector3(0f, 2.75f, 0f), new Vector3(0.18f, 0.25f, 0.18f), ZonePaletteColor.MetalGoldBrass);
            // Upper hood collar
            mb.AddOctagonalPrism(new Vector3(0f, 2.94f, 0f), 0.24f, 0.06f, ZonePaletteColor.MetalCastIron, ZonePaletteColor.MetalCastIron);
            // Sloped pyramidal/conical lantern roof cap
            mb.AddCone(new Vector3(0f, 2.97f, 0f), 0.25f, new Vector3(0f, 3.16f, 0f), 6, ZonePaletteColor.MetalCastIron, ZonePaletteColor.MetalCastIron);
            // Top brass ball finial
            mb.AddBox(new Vector3(0f, 3.20f, 0f), new Vector3(0.08f, 0.10f, 0.08f), ZonePaletteColor.MetalGoldBrass);
            return mb.Build("Mesh_StreetLamp_Part_03");
        }

        private static Mesh BuildStreetLampBroken()
        {
            var mb = new MeshBuilder();
            // Cracked weathered concrete base
            mb.AddBox(new Vector3(0f, 0.08f, 0f), new Vector3(0.58f, 0.16f, 0.58f), ZonePaletteColor.StoneCobble);
            mb.AddOctagonalPrism(new Vector3(0f, 0.24f, 0f), 0.25f, 0.16f, ZonePaletteColor.MetalRust, ZonePaletteColor.MetalRust);

            // Bent tilted pole (leaning -8 degrees on Z)
            Vector3 start = new Vector3(0f, 0.35f, 0f);
            Vector3 end = new Vector3(0f, 2.40f, -0.32f);
            mb.AddCylinder(start, end, 0.08f, 8, ZonePaletteColor.MetalRust, ZonePaletteColor.MetalRust);
            mb.AddBox(new Vector3(0f, 2.15f, -0.28f), new Vector3(0.50f, 0.04f, 0.04f), ZonePaletteColor.MetalRust);

            // Shattered dangling lantern head hanging at -35 degrees
            Vector3 lPos = new Vector3(0f, 2.50f, -0.40f);
            Quaternion lRot = Quaternion.Euler(32f, 15f, -10f);
            mb.AddOrientedBox(lPos, new Vector3(0.35f, 0.08f, 0.35f), lRot, ZonePaletteColor.MetalRust);
            mb.AddOrientedBox(lPos + new Vector3(0f, 0.14f, 0f), new Vector3(0.12f, 0.18f, 0.12f), lRot, ZonePaletteColor.MetalRust);
            mb.AddOrientedBox(lPos + new Vector3(0f, 0.26f, 0f), new Vector3(0.28f, 0.12f, 0.28f), lRot, ZonePaletteColor.MetalRust);
            return mb.Build("Mesh_StreetLamp_Broken");
        }

        // =========================================================================
        // 3. WORKBENCH SHED MESH GENERATORS (ZONE 2)
        // =========================================================================

        private static Mesh BuildWorkbenchShedPart1()
        {
            var mb = new MeshBuilder();
            // Heavy timber foundation skids
            mb.AddBox(new Vector3(-1.15f, 0.06f, 0f), new Vector3(0.18f, 0.12f, 2.20f), ZonePaletteColor.WoodDark);
            mb.AddBox(new Vector3( 1.15f, 0.06f, 0f), new Vector3(0.18f, 0.12f, 2.20f), ZonePaletteColor.WoodDark);
            mb.AddBox(new Vector3(0f, 0.06f, 0f), new Vector3(0.18f, 0.12f, 2.20f), ZonePaletteColor.WoodDark);
            // Sturdy planked floor deck
            mb.AddBox(new Vector3(0f, 0.15f, 0f), new Vector3(2.55f, 0.06f, 2.15f), ZonePaletteColor.WoodWarm);
            return mb.Build("Mesh_WorkbenchShed_Part_01");
        }

        private static Mesh BuildWorkbenchShedPart2()
        {
            var mb = new MeshBuilder();
            // Heavy craftsman workbench (4 legs, stretchers, thick butcher-block top)
            float benchX = 0f;
            float benchZ = -0.40f;
            // 4 sturdy legs
            mb.AddBox(new Vector3(benchX - 0.85f, 0.48f, benchZ - 0.25f), new Vector3(0.12f, 0.60f, 0.12f), ZonePaletteColor.WoodDark);
            mb.AddBox(new Vector3(benchX + 0.85f, 0.48f, benchZ - 0.25f), new Vector3(0.12f, 0.60f, 0.12f), ZonePaletteColor.WoodDark);
            mb.AddBox(new Vector3(benchX - 0.85f, 0.48f, benchZ + 0.25f), new Vector3(0.12f, 0.60f, 0.12f), ZonePaletteColor.WoodDark);
            mb.AddBox(new Vector3(benchX + 0.85f, 0.48f, benchZ + 0.25f), new Vector3(0.12f, 0.60f, 0.12f), ZonePaletteColor.WoodDark);

            // Lower shelf with storage bins
            mb.AddBox(new Vector3(benchX, 0.30f, benchZ), new Vector3(1.72f, 0.04f, 0.54f), ZonePaletteColor.WoodWarm);
            mb.AddBox(new Vector3(benchX - 0.50f, 0.40f, benchZ), new Vector3(0.36f, 0.16f, 0.32f), ZonePaletteColor.MetalSlateSteel);
            mb.AddBox(new Vector3(benchX + 0.50f, 0.40f, benchZ), new Vector3(0.36f, 0.16f, 0.32f), ZonePaletteColor.WoodLight);

            // Thick butcher block workbench top
            mb.AddBox(new Vector3(benchX, 0.80f, benchZ), new Vector3(1.90f, 0.08f, 0.72f), ZonePaletteColor.WoodLight);

            // Heavy machinist vise on right corner
            mb.AddBox(new Vector3(benchX + 0.82f, 0.90f, benchZ + 0.24f), new Vector3(0.18f, 0.14f, 0.20f), ZonePaletteColor.MetalCastIron);
            mb.AddBox(new Vector3(benchX + 0.82f, 0.90f, benchZ + 0.36f), new Vector3(0.04f, 0.04f, 0.20f), ZonePaletteColor.MetalGoldBrass);
            return mb.Build("Mesh_WorkbenchShed_Part_02");
        }

        private static Mesh BuildWorkbenchShedPart3()
        {
            var mb = new MeshBuilder();
            // 4 corner upright structural framing posts
            mb.AddBox(new Vector3(-1.20f, 1.25f, -0.98f), new Vector3(0.14f, 2.20f, 0.14f), ZonePaletteColor.WoodDark);
            mb.AddBox(new Vector3( 1.20f, 1.25f, -0.98f), new Vector3(0.14f, 2.20f, 0.14f), ZonePaletteColor.WoodDark);
            mb.AddBox(new Vector3(-1.20f, 1.20f,  0.98f), new Vector3(0.14f, 2.10f, 0.14f), ZonePaletteColor.WoodDark);
            mb.AddBox(new Vector3( 1.20f, 1.20f,  0.98f), new Vector3(0.14f, 2.10f, 0.14f), ZonePaletteColor.WoodDark);

            // Back wall framing and slate pegboard
            mb.AddBox(new Vector3(0f, 1.45f, -0.96f), new Vector3(2.26f, 1.35f, 0.05f), ZonePaletteColor.MetalSlateSteel);
            // Pegboard mounted tool shapes
            mb.AddBox(new Vector3(-0.60f, 1.55f, -0.92f), new Vector3(0.10f, 0.35f, 0.04f), ZonePaletteColor.MetalGoldBrass); // Wrench
            mb.AddBox(new Vector3(-0.20f, 1.50f, -0.92f), new Vector3(0.35f, 0.15f, 0.04f), ZonePaletteColor.OrangeBright);    // Handsaw
            mb.AddBox(new Vector3( 0.40f, 1.60f, -0.92f), new Vector3(0.12f, 0.30f, 0.04f), ZonePaletteColor.MetalCastIron);   // Hammer

            // Side diagonal bracing timbers
            mb.AddOrientedBox(new Vector3(-1.20f, 1.20f, 0f), new Vector3(0.08f, 2.05f, 0.08f), Quaternion.Euler(38f, 0f, 0f), ZonePaletteColor.WoodWarm);
            mb.AddOrientedBox(new Vector3( 1.20f, 1.20f, 0f), new Vector3(0.08f, 2.05f, 0.08f), Quaternion.Euler(38f, 0f, 0f), ZonePaletteColor.WoodWarm);
            return mb.Build("Mesh_WorkbenchShed_Part_03");
        }

        private static Mesh BuildWorkbenchShedPart4()
        {
            var mb = new MeshBuilder();
            // Slanted monopitch roof rafters
            mb.AddOrientedBox(new Vector3(0f, 2.38f, 0f), new Vector3(2.65f, 0.08f, 2.35f), Quaternion.Euler(7f, 0f, 0f), ZonePaletteColor.WoodDark);
            // Roof decking / cladding
            mb.AddOrientedBox(new Vector3(0f, 2.45f, 0f), new Vector3(2.68f, 0.06f, 2.38f), Quaternion.Euler(7f, 0f, 0f), ZonePaletteColor.WoodWarm);
            // Front overhanging Skyline Teal fascia trim
            mb.AddBox(new Vector3(0f, 2.32f, 1.18f), new Vector3(2.68f, 0.14f, 0.06f), ZonePaletteColor.TealSkyline);
            // Hanging shop task lamp
            mb.AddCone(new Vector3(0f, 2.10f, -0.30f), 0.18f, new Vector3(0f, 2.28f, -0.30f), 6, ZonePaletteColor.MetalCastIron, ZonePaletteColor.MetalCastIron);
            mb.AddBox(new Vector3(0f, 2.06f, -0.30f), new Vector3(0.10f, 0.08f, 0.10f), ZonePaletteColor.MetalGoldBrass);
            return mb.Build("Mesh_WorkbenchShed_Part_04");
        }

        private static Mesh BuildWorkbenchShedBroken()
        {
            var mb = new MeshBuilder();
            // Splintered foundation deck with broken planks
            mb.AddBox(new Vector3(-1.15f, 0.06f, 0f), new Vector3(0.18f, 0.12f, 2.15f), ZonePaletteColor.WoodWeathered);
            mb.AddBox(new Vector3( 1.15f, 0.06f, 0f), new Vector3(0.18f, 0.12f, 2.15f), ZonePaletteColor.WoodWeathered);
            mb.AddBox(new Vector3(0f, 0.14f, 0f), new Vector3(2.45f, 0.06f, 2.05f), ZonePaletteColor.WoodWeathered);

            // Broken workbench split and leaning
            mb.AddOrientedBox(new Vector3(-0.30f, 0.42f, -0.40f), new Vector3(1.10f, 0.50f, 0.60f), Quaternion.Euler(0f, 0f, 6f), ZonePaletteColor.WoodWeathered);
            mb.AddOrientedBox(new Vector3( 0.60f, 0.35f, -0.40f), new Vector3(0.70f, 0.35f, 0.55f), Quaternion.Euler(0f, 0f, -10f), ZonePaletteColor.WoodWeathered);

            // 4 posts - 2 snapped or tilted
            mb.AddOrientedBox(new Vector3(-1.20f, 1.15f, -0.98f), new Vector3(0.14f, 2.10f, 0.14f), Quaternion.Euler(0f, 0f, -6f), ZonePaletteColor.WoodWeathered);
            mb.AddBox(new Vector3( 1.20f, 0.80f, -0.98f), new Vector3(0.14f, 1.30f, 0.14f), ZonePaletteColor.WoodWeathered); // snapped post
            mb.AddBox(new Vector3(-1.20f, 1.15f,  0.98f), new Vector3(0.14f, 2.05f, 0.14f), ZonePaletteColor.WoodWeathered);
            mb.AddOrientedBox(new Vector3( 1.20f, 1.10f,  0.98f), new Vector3(0.14f, 2.00f, 0.14f), Quaternion.Euler(5f, 0f, -7f), ZonePaletteColor.WoodWeathered);

            // Rusted pegboard
            mb.AddBox(new Vector3(0f, 1.40f, -0.96f), new Vector3(2.15f, 1.30f, 0.05f), ZonePaletteColor.MetalRust);

            // Collapsed roof section tilted heavily
            mb.AddOrientedBox(new Vector3(0.20f, 2.05f, 0f), new Vector3(2.40f, 0.08f, 2.10f), Quaternion.Euler(15f, 0f, -14f), ZonePaletteColor.WoodWeathered);
            return mb.Build("Mesh_WorkbenchShed_Broken");
        }

        // =========================================================================
        // 4. NOTICE BOARD MESH GENERATORS (ZONE 2)
        // =========================================================================

        private static Mesh BuildNoticeBoardPart1()
        {
            var mb = new MeshBuilder();
            // Raised terracotta planter box at base
            mb.AddBox(new Vector3(0f, 0.12f, 0f), new Vector3(1.60f, 0.24f, 0.58f), ZonePaletteColor.StoneTerracotta);
            // Rich loam soil fill
            mb.AddBox(new Vector3(0f, 0.23f, 0f), new Vector3(1.48f, 0.04f, 0.46f), ZonePaletteColor.StoneSoil);
            // Cheerful green foliage shrubs
            mb.AddBox(new Vector3(-0.45f, 0.32f, 0.05f), new Vector3(0.35f, 0.18f, 0.28f), ZonePaletteColor.FoliageLush);
            mb.AddBox(new Vector3( 0.45f, 0.32f, 0.05f), new Vector3(0.35f, 0.18f, 0.28f), ZonePaletteColor.FoliageLush);
            mb.AddBox(new Vector3( 0.00f, 0.30f, -0.05f), new Vector3(0.30f, 0.14f, 0.24f), ZonePaletteColor.FoliageLush);
            // Small orange flower blossoms
            mb.AddBox(new Vector3(-0.45f, 0.42f, 0.05f), new Vector3(0.08f, 0.08f, 0.08f), ZonePaletteColor.OrangeBright);
            mb.AddBox(new Vector3( 0.45f, 0.42f, 0.05f), new Vector3(0.08f, 0.08f, 0.08f), ZonePaletteColor.OrangeBright);

            // Two heavy timber posts
            mb.AddBox(new Vector3(-0.65f, 1.15f, 0f), new Vector3(0.14f, 1.95f, 0.14f), ZonePaletteColor.WoodDark);
            mb.AddBox(new Vector3( 0.65f, 1.15f, 0f), new Vector3(0.14f, 1.95f, 0.14f), ZonePaletteColor.WoodDark);
            return mb.Build("Mesh_NoticeBoard_Part_01");
        }

        private static Mesh BuildNoticeBoardPart2()
        {
            var mb = new MeshBuilder();
            // Central wooden bulletin frame
            mb.AddBox(new Vector3(0f, 1.25f, 0f), new Vector3(1.24f, 0.86f, 0.08f), ZonePaletteColor.WoodWarm);
            // Recessed cork display board
            mb.AddBox(new Vector3(0f, 1.25f, 0.03f), new Vector3(1.14f, 0.76f, 0.04f), ZonePaletteColor.WoodLight);
            // Polished wood header banner
            mb.AddBox(new Vector3(0f, 1.72f, 0.03f), new Vector3(1.24f, 0.14f, 0.06f), ZonePaletteColor.WoodWarm);
            return mb.Build("Mesh_NoticeBoard_Part_02");
        }

        private static Mesh BuildNoticeBoardPart3()
        {
            var mb = new MeshBuilder();
            // Gabled dual-pitch protective timber roof
            mb.AddOrientedBox(new Vector3(0f, 2.05f,  0.15f), new Vector3(1.50f, 0.06f, 0.38f), Quaternion.Euler(24f, 0f, 0f), ZonePaletteColor.WoodDark);
            mb.AddOrientedBox(new Vector3(0f, 2.05f, -0.15f), new Vector3(1.50f, 0.06f, 0.38f), Quaternion.Euler(-24f, 0f, 0f), ZonePaletteColor.WoodDark);
            // Skyline Teal ridge cap
            mb.AddBox(new Vector3(0f, 2.14f, 0f), new Vector3(1.52f, 0.06f, 0.08f), ZonePaletteColor.TealSkyline);

            // Colorful paper notices on board
            mb.AddBox(new Vector3(-0.35f, 1.40f, 0.06f), new Vector3(0.24f, 0.28f, 0.02f), ZonePaletteColor.OrangeBright);
            mb.AddBox(new Vector3( 0.05f, 1.42f, 0.06f), new Vector3(0.22f, 0.24f, 0.02f), ZonePaletteColor.TealSkyline);
            mb.AddBox(new Vector3(-0.15f, 1.10f, 0.06f), new Vector3(0.28f, 0.22f, 0.02f), ZonePaletteColor.StoneClean);
            mb.AddBox(new Vector3( 0.32f, 1.15f, 0.06f), new Vector3(0.20f, 0.26f, 0.02f), ZonePaletteColor.OrangeBright);

            // Top brass lantern / bell fixture
            mb.AddBox(new Vector3(0f, 1.86f, 0.12f), new Vector3(0.12f, 0.12f, 0.12f), ZonePaletteColor.MetalGoldBrass);
            return mb.Build("Mesh_NoticeBoard_Part_03");
        }

        private static Mesh BuildNoticeBoardBroken()
        {
            var mb = new MeshBuilder();
            // Overgrown dead weeds in cracked planter
            mb.AddBox(new Vector3(0f, 0.12f, 0f), new Vector3(1.55f, 0.24f, 0.58f), ZonePaletteColor.StoneCobble);
            mb.AddBox(new Vector3(0f, 0.22f, 0f), new Vector3(1.45f, 0.04f, 0.46f), ZonePaletteColor.StoneSoil);
            mb.AddBox(new Vector3(-0.30f, 0.28f, 0f), new Vector3(0.40f, 0.10f, 0.25f), ZonePaletteColor.WoodWeathered);

            // Left post tilted, right post weathered
            mb.AddOrientedBox(new Vector3(-0.65f, 1.10f, 0f), new Vector3(0.14f, 1.90f, 0.14f), Quaternion.Euler(0f, 0f, 6f), ZonePaletteColor.WoodWeathered);
            mb.AddBox(new Vector3( 0.65f, 1.15f, 0f), new Vector3(0.14f, 1.95f, 0.14f), ZonePaletteColor.WoodWeathered);

            // Cracked tilted display board
            mb.AddOrientedBox(new Vector3(0f, 1.20f, 0f), new Vector3(1.20f, 0.82f, 0.08f), Quaternion.Euler(0f, 0f, -5f), ZonePaletteColor.WoodWeathered);
            mb.AddOrientedBox(new Vector3(0.10f, 1.30f, 0.05f), new Vector3(0.20f, 0.20f, 0.02f), Quaternion.Euler(0f, 0f, 15f), ZonePaletteColor.WoodWeathered);

            // Broken tilted roof
            mb.AddOrientedBox(new Vector3(0f, 1.95f, 0.12f), new Vector3(1.40f, 0.06f, 0.35f), Quaternion.Euler(18f, 0f, -8f), ZonePaletteColor.WoodWeathered);
            return mb.Build("Mesh_NoticeBoard_Broken");
        }

        // =========================================================================
        // 5. FENCE SET MESH GENERATORS (ZONE 2)
        // =========================================================================

        private static Mesh BuildFencePart1()
        {
            var mb = new MeshBuilder();
            // Two stone foundation plinths
            mb.AddBox(new Vector3(-1.10f, 0.12f, 0f), new Vector3(0.30f, 0.24f, 0.30f), ZonePaletteColor.StoneClean);
            mb.AddBox(new Vector3( 1.10f, 0.12f, 0f), new Vector3(0.30f, 0.24f, 0.30f), ZonePaletteColor.StoneClean);
            // Two square slate-steel fence posts
            mb.AddBox(new Vector3(-1.10f, 0.65f, 0f), new Vector3(0.12f, 0.90f, 0.12f), ZonePaletteColor.MetalSlateSteel);
            mb.AddBox(new Vector3( 1.10f, 0.65f, 0f), new Vector3(0.12f, 0.90f, 0.12f), ZonePaletteColor.MetalSlateSteel);
            // Post caps
            mb.AddBox(new Vector3(-1.10f, 1.12f, 0f), new Vector3(0.16f, 0.06f, 0.16f), ZonePaletteColor.MetalCastIron);
            mb.AddBox(new Vector3( 1.10f, 1.12f, 0f), new Vector3(0.16f, 0.06f, 0.16f), ZonePaletteColor.MetalCastIron);
            return mb.Build("Mesh_Fence_Part_01");
        }

        private static Mesh BuildFencePart2()
        {
            var mb = new MeshBuilder();
            // Top and bottom horizontal steel rails
            mb.AddBox(new Vector3(0f, 1.02f, 0f), new Vector3(2.10f, 0.06f, 0.06f), ZonePaletteColor.MetalSlateSteel);
            mb.AddBox(new Vector3(0f, 0.32f, 0f), new Vector3(2.10f, 0.06f, 0.06f), ZonePaletteColor.MetalSlateSteel);
            // Mid-span vertical connector post
            mb.AddBox(new Vector3(0f, 0.67f, 0f), new Vector3(0.08f, 0.70f, 0.06f), ZonePaletteColor.MetalSlateSteel);
            return mb.Build("Mesh_Fence_Part_02");
        }

        private static Mesh BuildFencePart3()
        {
            var mb = new MeshBuilder();
            // 7 vertical palisade pickets with spear tips
            int pickets = 7;
            float span = 1.80f;
            float step = span / (pickets - 1);
            for (int i = 0; i < pickets; i++)
            {
                float px = -span * 0.5f + i * step;
                if (Mathf.Abs(px) < 0.05f) continue; // skip center post
                mb.AddBox(new Vector3(px, 0.67f, 0f), new Vector3(0.05f, 0.70f, 0.04f), ZonePaletteColor.MetalSlateSteel);
                mb.AddCone(new Vector3(px, 1.02f, 0f), 0.04f, new Vector3(px, 1.14f, 0f), 4, ZonePaletteColor.MetalGoldBrass, ZonePaletteColor.MetalGoldBrass);
            }
            // Warm cedar horizontal accent strip
            mb.AddBox(new Vector3(0f, 0.67f, 0.03f), new Vector3(1.96f, 0.10f, 0.03f), ZonePaletteColor.WoodWarm);
            return mb.Build("Mesh_Fence_Part_03");
        }

        private static Mesh BuildFenceBroken()
        {
            var mb = new MeshBuilder();
            // Left plinth cracked, post tilted -12 degrees
            mb.AddBox(new Vector3(-1.10f, 0.12f, 0f), new Vector3(0.30f, 0.24f, 0.30f), ZonePaletteColor.StoneCobble);
            mb.AddBox(new Vector3( 1.10f, 0.12f, 0f), new Vector3(0.30f, 0.24f, 0.30f), ZonePaletteColor.StoneClean);
            mb.AddOrientedBox(new Vector3(-1.10f, 0.62f, 0f), new Vector3(0.12f, 0.85f, 0.12f), Quaternion.Euler(0f, 0f, 12f), ZonePaletteColor.MetalRust);
            mb.AddBox(new Vector3( 1.10f, 0.65f, 0f), new Vector3(0.12f, 0.90f, 0.12f), ZonePaletteColor.MetalRust);

            // Sheared, bent rusted rails
            mb.AddOrientedBox(new Vector3(-0.15f, 0.88f, 0f), new Vector3(1.90f, 0.06f, 0.06f), Quaternion.Euler(0f, 0f, -8f), ZonePaletteColor.MetalRust);
            mb.AddOrientedBox(new Vector3(-0.10f, 0.26f, 0f), new Vector3(1.85f, 0.06f, 0.06f), Quaternion.Euler(0f, 0f, 6f), ZonePaletteColor.MetalRust);

            // Broken bent pickets
            mb.AddOrientedBox(new Vector3(-0.40f, 0.55f, 0f), new Vector3(0.05f, 0.65f, 0.04f), Quaternion.Euler(0f, 0f, 18f), ZonePaletteColor.MetalRust);
            mb.AddOrientedBox(new Vector3( 0.35f, 0.52f, 0f), new Vector3(0.05f, 0.60f, 0.04f), Quaternion.Euler(0f, 0f, -15f), ZonePaletteColor.MetalRust);
            return mb.Build("Mesh_Fence_Broken");
        }

        // Modular Fence Pieces
        private static Mesh BuildFenceStraightMesh()
        {
            var mb = new MeshBuilder();
            // Single modular post on one end, rails spanning 2.0m
            mb.AddBox(new Vector3(1.00f, 0.10f, 0f), new Vector3(0.24f, 0.20f, 0.24f), ZonePaletteColor.StoneClean);
            mb.AddBox(new Vector3(1.00f, 0.62f, 0f), new Vector3(0.10f, 0.85f, 0.10f), ZonePaletteColor.MetalSlateSteel);
            mb.AddBox(new Vector3(1.00f, 1.06f, 0f), new Vector3(0.14f, 0.05f, 0.14f), ZonePaletteColor.MetalCastIron);

            mb.AddBox(new Vector3(0f, 0.98f, 0f), new Vector3(2.00f, 0.05f, 0.05f), ZonePaletteColor.MetalSlateSteel);
            mb.AddBox(new Vector3(0f, 0.28f, 0f), new Vector3(2.00f, 0.05f, 0.05f), ZonePaletteColor.MetalSlateSteel);
            for (int i = 0; i < 6; i++)
            {
                float px = -0.80f + i * 0.32f;
                mb.AddBox(new Vector3(px, 0.63f, 0f), new Vector3(0.04f, 0.68f, 0.03f), ZonePaletteColor.MetalSlateSteel);
            }
            mb.AddBox(new Vector3(0f, 0.63f, 0.02f), new Vector3(1.85f, 0.08f, 0.02f), ZonePaletteColor.WoodWarm);
            return mb.Build("Mesh_Fence_Straight");
        }

        private static Mesh BuildFenceCornerMesh()
        {
            var mb = new MeshBuilder();
            // Heavy 90-degree corner post at (0,0) with two perpendicular arms
            mb.AddBox(new Vector3(0f, 0.12f, 0f), new Vector3(0.32f, 0.24f, 0.32f), ZonePaletteColor.StoneClean);
            mb.AddBox(new Vector3(0f, 0.65f, 0f), new Vector3(0.14f, 0.90f, 0.14f), ZonePaletteColor.MetalSlateSteel);
            mb.AddBox(new Vector3(0f, 1.12f, 0f), new Vector3(0.18f, 0.06f, 0.18f), ZonePaletteColor.MetalCastIron);

            // Arm along +X (1.0m)
            mb.AddBox(new Vector3(0.55f, 0.98f, 0f), new Vector3(1.00f, 0.05f, 0.05f), ZonePaletteColor.MetalSlateSteel);
            mb.AddBox(new Vector3(0.55f, 0.28f, 0f), new Vector3(1.00f, 0.05f, 0.05f), ZonePaletteColor.MetalSlateSteel);
            mb.AddBox(new Vector3(0.55f, 0.63f, 0.02f), new Vector3(0.95f, 0.08f, 0.02f), ZonePaletteColor.WoodWarm);

            // Arm along +Z (1.0m)
            mb.AddBox(new Vector3(0f, 0.98f, 0.55f), new Vector3(0.05f, 0.05f, 1.00f), ZonePaletteColor.MetalSlateSteel);
            mb.AddBox(new Vector3(0f, 0.28f, 0.55f), new Vector3(0.05f, 0.05f, 1.00f), ZonePaletteColor.MetalSlateSteel);
            mb.AddBox(new Vector3(0.02f, 0.63f, 0.55f), new Vector3(0.02f, 0.08f, 0.95f), ZonePaletteColor.WoodWarm);
            return mb.Build("Mesh_Fence_Corner");
        }

        private static Mesh BuildFencePostMesh()
        {
            var mb = new MeshBuilder();
            // Standalone terminal end post with bracket
            mb.AddBox(new Vector3(0f, 0.12f, 0f), new Vector3(0.32f, 0.24f, 0.32f), ZonePaletteColor.StoneClean);
            mb.AddBox(new Vector3(0f, 0.65f, 0f), new Vector3(0.14f, 0.90f, 0.14f), ZonePaletteColor.MetalSlateSteel);
            mb.AddBox(new Vector3(0f, 1.12f, 0f), new Vector3(0.18f, 0.06f, 0.18f), ZonePaletteColor.MetalCastIron);
            mb.AddCone(new Vector3(0f, 1.15f, 0f), 0.08f, new Vector3(0f, 1.25f, 0f), 4, ZonePaletteColor.MetalGoldBrass, ZonePaletteColor.MetalGoldBrass);
            return mb.Build("Mesh_Fence_Post");
        }

        private static Mesh BuildFenceGateMesh()
        {
            var mb = new MeshBuilder();
            // Two posts with swinging gate door in between (1.4m opening)
            mb.AddBox(new Vector3(-0.70f, 0.60f, 0f), new Vector3(0.12f, 1.20f, 0.12f), ZonePaletteColor.MetalSlateSteel);
            mb.AddBox(new Vector3( 0.70f, 0.60f, 0f), new Vector3(0.12f, 1.20f, 0.12f), ZonePaletteColor.MetalSlateSteel);

            // Framed gate door
            mb.AddBox(new Vector3(0f, 0.95f, 0f), new Vector3(1.22f, 0.05f, 0.04f), ZonePaletteColor.MetalSlateSteel);
            mb.AddBox(new Vector3(0f, 0.25f, 0f), new Vector3(1.22f, 0.05f, 0.04f), ZonePaletteColor.MetalSlateSteel);
            mb.AddOrientedBox(new Vector3(0f, 0.60f, 0f), new Vector3(0.05f, 1.35f, 0.04f), Quaternion.Euler(0f, 0f, 32f), ZonePaletteColor.WoodWarm);
            // Brass latch and handle
            mb.AddBox(new Vector3(0.55f, 0.65f, 0.04f), new Vector3(0.08f, 0.12f, 0.06f), ZonePaletteColor.MetalGoldBrass);
            return mb.Build("Mesh_Fence_Gate");
        }

        // =========================================================================
        // 6. SMALL BRIDGE MESH GENERATORS (ZONE 3)
        // =========================================================================

        private static Mesh BuildBridgePart1()
        {
            var mb = new MeshBuilder();
            // Two stone abutments at riverbank edges
            mb.AddBox(new Vector3(-1.40f, 0.20f, 0f), new Vector3(0.48f, 0.40f, 1.60f), ZonePaletteColor.StoneCobble);
            mb.AddBox(new Vector3( 1.40f, 0.20f, 0f), new Vector3(0.48f, 0.40f, 1.60f), ZonePaletteColor.StoneCobble);
            // Stepped approach pavers
            mb.AddBox(new Vector3(-1.58f, 0.10f, 0f), new Vector3(0.24f, 0.20f, 1.50f), ZonePaletteColor.StoneClean);
            mb.AddBox(new Vector3( 1.58f, 0.10f, 0f), new Vector3(0.24f, 0.20f, 1.50f), ZonePaletteColor.StoneClean);
            return mb.Build("Mesh_Bridge_Part_01");
        }

        private static Mesh BuildBridgePart2()
        {
            var mb = new MeshBuilder();
            // Two arched structural load-bearing timber beams along Z = +-0.65m
            float[] beamZs = { -0.65f, 0.65f };
            for (int b = 0; b < beamZs.Length; b++)
            {
                float bz = beamZs[b];
                // 3 segments forming an arch: left slope, center flat, right slope
                mb.AddOrientedBox(new Vector3(-0.75f, 0.38f, bz), new Vector3(0.95f, 0.12f, 0.12f), Quaternion.Euler(0f, 0f, 14f), ZonePaletteColor.WoodDark);
                mb.AddBox(new Vector3(0f, 0.48f, bz), new Vector3(0.85f, 0.12f, 0.12f), ZonePaletteColor.WoodDark);
                mb.AddOrientedBox(new Vector3( 0.75f, 0.38f, bz), new Vector3(0.95f, 0.12f, 0.12f), Quaternion.Euler(0f, 0f, -14f), ZonePaletteColor.WoodDark);
            }
            // Transverse tie-beams
            mb.AddBox(new Vector3(-0.75f, 0.38f, 0f), new Vector3(0.10f, 0.10f, 1.30f), ZonePaletteColor.WoodDark);
            mb.AddBox(new Vector3( 0.00f, 0.48f, 0f), new Vector3(0.10f, 0.10f, 1.30f), ZonePaletteColor.WoodDark);
            mb.AddBox(new Vector3( 0.75f, 0.38f, 0f), new Vector3(0.10f, 0.10f, 1.30f), ZonePaletteColor.WoodDark);
            return mb.Build("Mesh_Bridge_Part_02");
        }

        private static Mesh BuildBridgePart3()
        {
            var mb = new MeshBuilder();
            // Curved walking deck: 9 cedar wood planks following arch contour
            int planks = 9;
            float totalSpan = 2.40f;
            float step = totalSpan / (planks - 1);
            for (int p = 0; p < planks; p++)
            {
                float px = -totalSpan * 0.5f + p * step;
                float normX = px / (totalSpan * 0.5f);
                float py = 0.56f - (normX * normX) * 0.16f;
                var col = (p % 2 == 0) ? ZonePaletteColor.WoodWarm : ZonePaletteColor.WoodLight;
                mb.AddBox(new Vector3(px, py, 0f), new Vector3(step * 0.85f, 0.05f, 1.48f), col);
            }
            // Edge curb runners
            mb.AddBox(new Vector3(0f, 0.55f, -0.72f), new Vector3(2.40f, 0.08f, 0.08f), ZonePaletteColor.WoodDark);
            mb.AddBox(new Vector3(0f, 0.55f,  0.72f), new Vector3(2.40f, 0.08f, 0.08f), ZonePaletteColor.WoodDark);
            return mb.Build("Mesh_Bridge_Part_03");
        }

        private static Mesh BuildBridgePart4()
        {
            var mb = new MeshBuilder();
            // Side parapet railings along Z = +-0.72m
            float[] railZs = { -0.72f, 0.72f };
            for (int r = 0; r < railZs.Length; r++)
            {
                float rz = railZs[r];
                // Top handrail
                mb.AddBox(new Vector3(0f, 0.95f, rz), new Vector3(2.40f, 0.06f, 0.08f), ZonePaletteColor.WoodWarm);
                // Vertical spindles
                for (int s = 0; s < 5; s++)
                {
                    float sx = -0.90f + s * 0.45f;
                    mb.AddBox(new Vector3(sx, 0.75f, rz), new Vector3(0.04f, 0.38f, 0.04f), ZonePaletteColor.MetalCastIron);
                }
            }

            // 4 corner stone bollards on abutments with brass lanterns
            float[] bollardXs = { -1.35f, 1.35f };
            float[] bollardZs = { -0.72f, 0.72f };
            for (int i = 0; i < 2; i++)
            {
                for (int j = 0; j < 2; j++)
                {
                    Vector3 bPos = new Vector3(bollardXs[i], 0.65f, bollardZs[j]);
                    mb.AddBox(bPos, new Vector3(0.18f, 0.60f, 0.18f), ZonePaletteColor.StoneClean);
                    mb.AddBox(bPos + new Vector3(0f, 0.36f, 0f), new Vector3(0.12f, 0.12f, 0.12f), ZonePaletteColor.MetalGoldBrass);
                }
            }
            return mb.Build("Mesh_Bridge_Part_04");
        }

        private static Mesh BuildBridgeBroken()
        {
            var mb = new MeshBuilder();
            // Crumbled broken abutments
            mb.AddBox(new Vector3(-1.40f, 0.18f, 0f), new Vector3(0.48f, 0.36f, 1.55f), ZonePaletteColor.StoneCobble);
            mb.AddBox(new Vector3( 1.40f, 0.20f, 0f), new Vector3(0.48f, 0.40f, 1.60f), ZonePaletteColor.StoneCobble);

            // Left arch beam cracked and collapsed
            mb.AddOrientedBox(new Vector3(-0.70f, 0.25f, -0.65f), new Vector3(0.90f, 0.12f, 0.12f), Quaternion.Euler(0f, 0f, -8f), ZonePaletteColor.WoodWeathered);
            mb.AddOrientedBox(new Vector3( 0.75f, 0.38f, -0.65f), new Vector3(0.95f, 0.12f, 0.12f), Quaternion.Euler(0f, 0f, -14f), ZonePaletteColor.WoodWeathered);

            // Broken deck with missing center planks
            mb.AddBox(new Vector3(-0.95f, 0.42f, 0f), new Vector3(0.50f, 0.05f, 1.40f), ZonePaletteColor.WoodWeathered);
            mb.AddBox(new Vector3( 0.95f, 0.42f, 0f), new Vector3(0.50f, 0.05f, 1.40f), ZonePaletteColor.WoodWeathered);
            mb.AddOrientedBox(new Vector3(0.15f, 0.28f, 0.20f), new Vector3(0.24f, 0.05f, 1.20f), Quaternion.Euler(12f, 0f, 8f), ZonePaletteColor.WoodWeathered);

            // Collapsed sheared front railing
            mb.AddOrientedBox(new Vector3(-0.30f, 0.45f, 0.72f), new Vector3(1.20f, 0.06f, 0.08f), Quaternion.Euler(0f, 0f, -18f), ZonePaletteColor.WoodWeathered);
            return mb.Build("Mesh_Bridge_Broken");
        }

        // =========================================================================
        // 7. FOUNTAIN MESH GENERATORS (ZONE 3)
        // =========================================================================

        private static Mesh BuildFountainPart1()
        {
            var mb = new MeshBuilder();
            // Octagonal stone plinth base
            mb.AddOctagonalPrism(new Vector3(0f, 0.08f, 0f), 1.20f, 0.16f, ZonePaletteColor.StoneClean, ZonePaletteColor.StoneClean);
            // Octagonal perimeter retaining rim wall (8 wall segments)
            int segs = 8;
            float r = 1.10f;
            for (int i = 0; i < segs; i++)
            {
                float ang = (i + 0.5f) * Mathf.PI * 2f / segs;
                Vector3 pos = new Vector3(Mathf.Cos(ang) * r, 0.26f, Mathf.Sin(ang) * r);
                Quaternion rot = Quaternion.Euler(0f, -ang * Mathf.Rad2Deg, 0f);
                mb.AddOrientedBox(pos, new Vector3(0.88f, 0.20f, 0.18f), rot, ZonePaletteColor.StoneClean);
            }
            // Wet dark stone pool floor
            mb.AddOctagonalPrism(new Vector3(0f, 0.14f, 0f), 0.95f, 0.04f, ZonePaletteColor.StoneSoil, ZonePaletteColor.StoneSoil);
            return mb.Build("Mesh_Fountain_Part_01");
        }

        private static Mesh BuildFountainPart2()
        {
            var mb = new MeshBuilder();
            // Fluted central pedestal
            mb.AddCylinder(new Vector3(0f, 0.16f, 0f), new Vector3(0f, 0.95f, 0f), 0.28f, 8, ZonePaletteColor.StoneClean, ZonePaletteColor.StoneClean);
            // Lower large scalloped catchment basin bowl
            mb.AddOctagonalPrism(new Vector3(0f, 1.05f, 0f), 0.75f, 0.18f, ZonePaletteColor.StoneClean, ZonePaletteColor.StoneClean);
            // Basin rim lip
            mb.AddOctagonalPrism(new Vector3(0f, 1.15f, 0f), 0.78f, 0.06f, ZonePaletteColor.StoneCobble, ZonePaletteColor.StoneCobble);
            return mb.Build("Mesh_Fountain_Part_02");
        }

        private static Mesh BuildFountainPart3()
        {
            var mb = new MeshBuilder();
            // Upper pedestal column
            mb.AddCylinder(new Vector3(0f, 1.16f, 0f), new Vector3(0f, 1.68f, 0f), 0.18f, 8, ZonePaletteColor.StoneClean, ZonePaletteColor.StoneClean);
            // Upper small catchment bowl
            mb.AddOctagonalPrism(new Vector3(0f, 1.76f, 0f), 0.42f, 0.14f, ZonePaletteColor.StoneClean, ZonePaletteColor.StoneClean);
            // Top spout finial nozzle
            mb.AddCone(new Vector3(0f, 1.83f, 0f), 0.12f, new Vector3(0f, 2.05f, 0f), 6, ZonePaletteColor.MetalGoldBrass, ZonePaletteColor.MetalGoldBrass);
            return mb.Build("Mesh_Fountain_Part_03");
        }

        private static Mesh BuildFountainPart4()
        {
            var mb = new MeshBuilder();
            // Lower pool water surface disc
            mb.AddOctagonalPrism(new Vector3(0f, 0.25f, 0f), 0.95f, 0.03f, ZonePaletteColor.WaterPark, ZonePaletteColor.WaterPark);
            // Middle basin water surface disc
            mb.AddOctagonalPrism(new Vector3(0f, 1.12f, 0f), 0.68f, 0.03f, ZonePaletteColor.WaterPark, ZonePaletteColor.WaterPark);
            // Upper basin water surface disc
            mb.AddOctagonalPrism(new Vector3(0f, 1.81f, 0f), 0.35f, 0.03f, ZonePaletteColor.WaterPark, ZonePaletteColor.WaterPark);
            // Spouting water jet column
            mb.AddCylinder(new Vector3(0f, 1.95f, 0f), new Vector3(0f, 2.38f, 0f), 0.07f, 6, ZonePaletteColor.WaterPark, ZonePaletteColor.WaterPark);
            // Splashing plume bulb at peak
            mb.AddBox(new Vector3(0f, 2.38f, 0f), new Vector3(0.18f, 0.12f, 0.18f), ZonePaletteColor.WaterPark);
            return mb.Build("Mesh_Fountain_Part_04");
        }

        private static Mesh BuildFountainBroken()
        {
            var mb = new MeshBuilder();
            // Cracked plinth and broken rim
            mb.AddOctagonalPrism(new Vector3(0f, 0.08f, 0f), 1.18f, 0.16f, ZonePaletteColor.StoneCobble, ZonePaletteColor.StoneCobble);
            // 6 of 8 rim segments (2 missing)
            int segs = 8;
            float r = 1.10f;
            for (int i = 0; i < 6; i++)
            {
                float ang = (i + 0.5f) * Mathf.PI * 2f / segs;
                Vector3 pos = new Vector3(Mathf.Cos(ang) * r, 0.25f, Mathf.Sin(ang) * r);
                Quaternion rot = Quaternion.Euler(0f, -ang * Mathf.Rad2Deg, 0f);
                mb.AddOrientedBox(pos, new Vector3(0.85f, 0.18f, 0.18f), rot, ZonePaletteColor.StoneCobble);
            }
            // Dry muddy cracked bottom
            mb.AddOctagonalPrism(new Vector3(0f, 0.14f, 0f), 0.95f, 0.04f, ZonePaletteColor.StoneSoil, ZonePaletteColor.StoneSoil);

            // Tilted pedestal (-7 degrees)
            Vector3 pMid = new Vector3(0f, 0.55f, 0f);
            mb.AddOrientedBox(pMid, new Vector3(0.48f, 0.78f, 0.48f), Quaternion.Euler(6f, 0f, -5f), ZonePaletteColor.StoneCobble);
            // Cracked lower bowl tilted
            mb.AddOrientedBox(new Vector3(0.05f, 0.98f, 0f), new Vector3(1.30f, 0.18f, 1.25f), Quaternion.Euler(7f, 0f, -6f), ZonePaletteColor.StoneCobble);
            return mb.Build("Mesh_Fountain_Broken");
        }

        // =========================================================================
        // 8. GARDEN BED MESH GENERATORS (ZONE 3)
        // =========================================================================

        private static Mesh BuildGardenBedPart1()
        {
            var mb = new MeshBuilder();
            // Raised warm terracotta retaining wall border
            float hx = 1.15f;
            float hz = 0.75f;
            // North & South walls
            mb.AddBox(new Vector3(0f, 0.15f, -hz), new Vector3(2.30f, 0.30f, 0.16f), ZonePaletteColor.StoneTerracotta);
            mb.AddBox(new Vector3(0f, 0.15f,  hz), new Vector3(2.30f, 0.30f, 0.16f), ZonePaletteColor.StoneTerracotta);
            // East & West walls
            mb.AddBox(new Vector3(-hx, 0.15f, 0f), new Vector3(0.16f, 0.30f, 1.34f), ZonePaletteColor.StoneTerracotta);
            mb.AddBox(new Vector3( hx, 0.15f, 0f), new Vector3(0.16f, 0.30f, 1.34f), ZonePaletteColor.StoneTerracotta);
            // 4 stone corner cap plinths
            mb.AddBox(new Vector3(-hx, 0.16f, -hz), new Vector3(0.20f, 0.32f, 0.20f), ZonePaletteColor.StoneClean);
            mb.AddBox(new Vector3( hx, 0.16f, -hz), new Vector3(0.20f, 0.32f, 0.20f), ZonePaletteColor.StoneClean);
            mb.AddBox(new Vector3(-hx, 0.16f,  hz), new Vector3(0.20f, 0.32f, 0.20f), ZonePaletteColor.StoneClean);
            mb.AddBox(new Vector3( hx, 0.16f,  hz), new Vector3(0.20f, 0.32f, 0.20f), ZonePaletteColor.StoneClean);
            return mb.Build("Mesh_GardenBed_Part_01");
        }

        private static Mesh BuildGardenBedPart2()
        {
            var mb = new MeshBuilder();
            // Rich dark loam soil mound filling the bed
            mb.AddBox(new Vector3(0f, 0.25f, 0f), new Vector3(2.14f, 0.22f, 1.34f), ZonePaletteColor.StoneSoil);
            // Raised central soil crown
            mb.AddBox(new Vector3(0f, 0.34f, 0f), new Vector3(1.80f, 0.10f, 1.05f), ZonePaletteColor.StoneSoil);
            return mb.Build("Mesh_GardenBed_Part_02");
        }

        private static Mesh BuildGardenBedPart3()
        {
            var mb = new MeshBuilder();
            // 5 chunky rounded green shrub bushes
            Vector3[] shrubPos = new[]
            {
                new Vector3(-0.65f, 0.50f, -0.25f),
                new Vector3( 0.65f, 0.50f, -0.25f),
                new Vector3(-0.45f, 0.48f,  0.30f),
                new Vector3( 0.45f, 0.48f,  0.30f),
                new Vector3( 0.00f, 0.56f,  0.00f)
            };
            Vector3[] shrubSizes = new[]
            {
                new Vector3(0.55f, 0.36f, 0.50f),
                new Vector3(0.55f, 0.36f, 0.50f),
                new Vector3(0.50f, 0.32f, 0.45f),
                new Vector3(0.50f, 0.32f, 0.45f),
                new Vector3(0.65f, 0.42f, 0.55f)
            };
            for (int i = 0; i < shrubPos.Length; i++)
            {
                mb.AddBox(shrubPos[i], shrubSizes[i], ZonePaletteColor.FoliageLush);
            }
            return mb.Build("Mesh_GardenBed_Part_03");
        }

        private static Mesh BuildGardenBedPart4()
        {
            var mb = new MeshBuilder();
            // Cheerful blooming flower blossoms with gold centers
            Vector3[] flowerPos = new[]
            {
                new Vector3(-0.70f, 0.70f, -0.25f),
                new Vector3(-0.55f, 0.68f, -0.15f),
                new Vector3( 0.60f, 0.70f, -0.25f),
                new Vector3( 0.75f, 0.68f, -0.15f),
                new Vector3(-0.45f, 0.66f,  0.32f),
                new Vector3( 0.45f, 0.66f,  0.32f),
                new Vector3(-0.10f, 0.78f,  0.05f),
                new Vector3( 0.12f, 0.78f, -0.05f)
            };
            for (int i = 0; i < flowerPos.Length; i++)
            {
                var petalCol = (i % 2 == 0) ? ZonePaletteColor.OrangeBright : ZonePaletteColor.TealSkyline;
                mb.AddBox(flowerPos[i], new Vector3(0.14f, 0.10f, 0.14f), petalCol);
                mb.AddBox(flowerPos[i] + new Vector3(0f, 0.04f, 0f), new Vector3(0.06f, 0.06f, 0.06f), ZonePaletteColor.MetalGoldBrass);
            }
            return mb.Build("Mesh_GardenBed_Part_04");
        }

        private static Mesh BuildGardenBedBroken()
        {
            var mb = new MeshBuilder();
            // Broken crumbled retaining wall with missing corner
            float hx = 1.15f;
            float hz = 0.75f;
            mb.AddBox(new Vector3(0f, 0.14f, -hz), new Vector3(2.25f, 0.28f, 0.16f), ZonePaletteColor.StoneCobble);
            mb.AddBox(new Vector3(-0.40f, 0.14f, hz), new Vector3(1.30f, 0.28f, 0.16f), ZonePaletteColor.StoneCobble); // gap on right
            mb.AddBox(new Vector3(-hx, 0.14f, 0f), new Vector3(0.16f, 0.28f, 1.30f), ZonePaletteColor.StoneCobble);
            mb.AddBox(new Vector3( hx, 0.14f, -0.20f), new Vector3(0.16f, 0.28f, 0.80f), ZonePaletteColor.StoneCobble);

            // Spilled loose bricks on ground
            mb.AddOrientedBox(new Vector3(hx + 0.12f, 0.06f, hz + 0.10f), new Vector3(0.16f, 0.10f, 0.12f), Quaternion.Euler(0f, 25f, 0f), ZonePaletteColor.StoneTerracotta);
            mb.AddOrientedBox(new Vector3(hx - 0.10f, 0.06f, hz + 0.15f), new Vector3(0.16f, 0.10f, 0.12f), Quaternion.Euler(0f, -15f, 0f), ZonePaletteColor.StoneTerracotta);

            // Parched dry soil mound
            mb.AddBox(new Vector3(0f, 0.20f, 0f), new Vector3(2.10f, 0.18f, 1.30f), ZonePaletteColor.StoneSoil);

            // Dead wilted brambles
            mb.AddOrientedBox(new Vector3(-0.35f, 0.32f, 0f), new Vector3(0.60f, 0.12f, 0.40f), Quaternion.Euler(5f, 12f, -8f), ZonePaletteColor.WoodWeathered);
            mb.AddOrientedBox(new Vector3( 0.40f, 0.32f, 0f), new Vector3(0.55f, 0.12f, 0.35f), Quaternion.Euler(-6f, -15f, 10f), ZonePaletteColor.WoodWeathered);
            return mb.Build("Mesh_GardenBed_Broken");
        }

        // =========================================================================
        // 9. GAZEBO MESH GENERATORS (ZONE 3)
        // =========================================================================

        private static Mesh BuildGazeboPart1()
        {
            var mb = new MeshBuilder();
            // Octagonal raised stone plinth base
            mb.AddOctagonalPrism(new Vector3(0f, 0.10f, 0f), 1.40f, 0.20f, ZonePaletteColor.StoneClean, ZonePaletteColor.StoneClean);
            // Front entryway steps
            mb.AddBox(new Vector3(0f, 0.05f, 1.45f), new Vector3(0.85f, 0.10f, 0.26f), ZonePaletteColor.StoneClean);
            // Polished octagonal timber floor
            mb.AddOctagonalPrism(new Vector3(0f, 0.21f, 0f), 1.32f, 0.04f, ZonePaletteColor.WoodWarm, ZonePaletteColor.WoodWarm);
            return mb.Build("Mesh_Gazebo_Part_01");
        }

        private static Mesh BuildGazeboPart2()
        {
            var mb = new MeshBuilder();
            // 8 perimeter fluted stone columns (leaving front entryway open)
            int cols = 8;
            float r = 1.18f;
            for (int i = 0; i < cols; i++)
            {
                float ang = (i + 0.5f) * Mathf.PI * 2f / cols;
                Vector3 colBase = new Vector3(Mathf.Cos(ang) * r, 0.22f, Mathf.Sin(ang) * r);
                Vector3 colTop = new Vector3(Mathf.Cos(ang) * r, 2.20f, Mathf.Sin(ang) * r);
                mb.AddCylinder(colBase, colTop, 0.07f, 6, ZonePaletteColor.StoneClean, ZonePaletteColor.StoneClean);

                // Lower balustrade railings between columns (except front entrance at i == 2)
                if (i != 2)
                {
                    int next = (i + 1) % cols;
                    float nextAng = (next + 0.5f) * Mathf.PI * 2f / cols;
                    Vector3 mid = (colBase + new Vector3(Mathf.Cos(nextAng) * r, 0.22f, Mathf.Sin(nextAng) * r)) * 0.5f;
                    float segAng = Mathf.Atan2(Mathf.Sin(nextAng) - Mathf.Sin(ang), Mathf.Cos(nextAng) - Mathf.Cos(ang));
                    Quaternion rot = Quaternion.Euler(0f, -segAng * Mathf.Rad2Deg, 0f);

                    mb.AddOrientedBox(mid + new Vector3(0f, 0.40f, 0f), new Vector3(0.80f, 0.05f, 0.06f), rot, ZonePaletteColor.WoodLight);
                    mb.AddOrientedBox(mid + new Vector3(0f, 0.12f, 0f), new Vector3(0.80f, 0.05f, 0.06f), rot, ZonePaletteColor.StoneClean);
                }
            }
            return mb.Build("Mesh_Gazebo_Part_02");
        }

        private static Mesh BuildGazeboPart3()
        {
            var mb = new MeshBuilder();
            // Overhead octagonal timber ring beam
            int segs = 8;
            float r = 1.18f;
            for (int i = 0; i < segs; i++)
            {
                int next = (i + 1) % segs;
                float a1 = (i + 0.5f) * Mathf.PI * 2f / segs;
                float a2 = (next + 0.5f) * Mathf.PI * 2f / segs;
                Vector3 p1 = new Vector3(Mathf.Cos(a1) * r, 2.22f, Mathf.Sin(a1) * r);
                Vector3 p2 = new Vector3(Mathf.Cos(a2) * r, 2.22f, Mathf.Sin(a2) * r);
                Vector3 mid = (p1 + p2) * 0.5f;
                float segAng = Mathf.Atan2(p2.z - p1.z, p2.x - p1.x);
                Quaternion rot = Quaternion.Euler(0f, -segAng * Mathf.Rad2Deg, 0f);
                mb.AddOrientedBox(mid, new Vector3(Vector3.Distance(p1, p2), 0.12f, 0.12f), rot, ZonePaletteColor.WoodDark);
            }

            // Radiating timber rafters converging to apex
            Vector3 apex = new Vector3(0f, 3.05f, 0f);
            for (int i = 0; i < segs; i++)
            {
                float ang = (i + 0.5f) * Mathf.PI * 2f / segs;
                Vector3 p = new Vector3(Mathf.Cos(ang) * r, 2.24f, Mathf.Sin(ang) * r);
                mb.AddCylinder(p, apex, 0.05f, 4, ZonePaletteColor.WoodDark, ZonePaletteColor.WoodDark);
            }
            return mb.Build("Mesh_Gazebo_Part_03");
        }

        private static Mesh BuildGazeboPart4()
        {
            var mb = new MeshBuilder();
            // Hipped pagoda roof in signature Skyline Teal
            mb.AddCone(new Vector3(0f, 2.26f, 0f), 1.50f, new Vector3(0f, 3.12f, 0f), 8, ZonePaletteColor.TealSkyline, ZonePaletteColor.TealSkyline);
            // Octagonal upper cupola
            mb.AddOctagonalPrism(new Vector3(0f, 3.15f, 0f), 0.28f, 0.16f, ZonePaletteColor.StoneClean, ZonePaletteColor.StoneClean);
            // Top brass spire finial
            mb.AddCone(new Vector3(0f, 3.23f, 0f), 0.12f, new Vector3(0f, 3.52f, 0f), 6, ZonePaletteColor.MetalGoldBrass, ZonePaletteColor.MetalGoldBrass);
            return mb.Build("Mesh_Gazebo_Part_04");
        }

        private static Mesh BuildGazeboBroken()
        {
            var mb = new MeshBuilder();
            // Cracked plinth
            mb.AddOctagonalPrism(new Vector3(0f, 0.10f, 0f), 1.38f, 0.20f, ZonePaletteColor.StoneCobble, ZonePaletteColor.StoneCobble);
            mb.AddOctagonalPrism(new Vector3(0f, 0.20f, 0f), 1.28f, 0.04f, ZonePaletteColor.WoodWeathered, ZonePaletteColor.WoodWeathered);

            // 6 upright columns, 2 fallen/tilted columns
            int cols = 8;
            float r = 1.18f;
            for (int i = 0; i < cols; i++)
            {
                float ang = (i + 0.5f) * Mathf.PI * 2f / cols;
                Vector3 colBase = new Vector3(Mathf.Cos(ang) * r, 0.22f, Mathf.Sin(ang) * r);
                if (i == 1) // fallen column
                {
                    mb.AddOrientedBox(colBase + new Vector3(-0.25f, 0.40f, 0f), new Vector3(0.14f, 1.20f, 0.14f), Quaternion.Euler(0f, 0f, 48f), ZonePaletteColor.StoneCobble);
                }
                else if (i == 4) // tilted column
                {
                    mb.AddOrientedBox(colBase + new Vector3(0f, 0.95f, 0f), new Vector3(0.14f, 1.90f, 0.14f), Quaternion.Euler(-12f, 0f, 6f), ZonePaletteColor.StoneCobble);
                }
                else
                {
                    Vector3 colTop = new Vector3(Mathf.Cos(ang) * r, 2.15f, Mathf.Sin(ang) * r);
                    mb.AddCylinder(colBase, colTop, 0.07f, 6, ZonePaletteColor.StoneCobble, ZonePaletteColor.StoneCobble);
                }
            }

            // Tilted collapsed roof section
            Vector3 roofCenter = new Vector3(0f, 2.05f, 0f);
            Quaternion roofRot = Quaternion.Euler(-10f, 0f, 12f);
            mb.AddOrientedBox(roofCenter, new Vector3(2.60f, 0.18f, 2.60f), roofRot, ZonePaletteColor.WoodWeathered);
            mb.AddOrientedBox(roofCenter + new Vector3(0f, 0.25f, 0f), new Vector3(1.80f, 0.45f, 1.80f), roofRot, ZonePaletteColor.TealSkyline);
            return mb.Build("Mesh_Gazebo_Broken");
        }

        // =========================================================================
        // 10. PARK BENCH MESH GENERATORS (ZONE 3)
        // =========================================================================

        private static Mesh BuildParkBenchPart1()
        {
            var mb = new MeshBuilder();
            // Two cast-iron ornamental scrollwork bench ends at x = +-0.75m
            float[] legXs = { -0.75f, 0.75f };
            for (int l = 0; l < legXs.Length; l++)
            {
                float lx = legXs[l];
                // Base runner
                mb.AddBox(new Vector3(lx, 0.04f, 0f), new Vector3(0.10f, 0.08f, 0.54f), ZonePaletteColor.MetalCastIron);
                // Vertical legs
                mb.AddBox(new Vector3(lx, 0.24f, -0.20f), new Vector3(0.08f, 0.34f, 0.08f), ZonePaletteColor.MetalCastIron);
                mb.AddBox(new Vector3(lx, 0.24f,  0.20f), new Vector3(0.08f, 0.34f, 0.08f), ZonePaletteColor.MetalCastIron);
                // Seat bearer bar
                mb.AddBox(new Vector3(lx, 0.42f, 0f), new Vector3(0.09f, 0.05f, 0.52f), ZonePaletteColor.MetalCastIron);
                // Curved armrest
                mb.AddBox(new Vector3(lx, 0.58f, 0.04f), new Vector3(0.08f, 0.05f, 0.38f), ZonePaletteColor.MetalCastIron);
                mb.AddBox(new Vector3(lx, 0.52f, 0.22f), new Vector3(0.07f, 0.12f, 0.05f), ZonePaletteColor.MetalCastIron);
            }
            // Lower central stretcher tie-rod
            mb.AddBox(new Vector3(0f, 0.12f, 0f), new Vector3(1.52f, 0.05f, 0.05f), ZonePaletteColor.MetalCastIron);
            return mb.Build("Mesh_ParkBench_Part_01");
        }

        private static Mesh BuildParkBenchPart2()
        {
            var mb = new MeshBuilder();
            // 4 contoured cedar wood seat planks spanning 1.70m
            float[] seatZs = { -0.18f, -0.06f, 0.06f, 0.18f };
            for (int s = 0; s < seatZs.Length; s++)
            {
                var col = (s % 2 == 0) ? ZonePaletteColor.WoodWarm : ZonePaletteColor.WoodLight;
                mb.AddBox(new Vector3(0f, 0.46f, seatZs[s]), new Vector3(1.70f, 0.04f, 0.09f), col);
            }
            // Brass mounting bolts
            float[] boltXs = { -0.75f, 0.75f };
            for (int b = 0; b < boltXs.Length; b++)
            {
                for (int s = 0; s < seatZs.Length; s++)
                {
                    mb.AddBox(new Vector3(boltXs[b], 0.49f, seatZs[s]), new Vector3(0.03f, 0.02f, 0.03f), ZonePaletteColor.MetalGoldBrass);
                }
            }
            return mb.Build("Mesh_ParkBench_Part_02");
        }

        private static Mesh BuildParkBenchPart3()
        {
            var mb = new MeshBuilder();
            // 3 angled backrest planks
            float[] backYs = { 0.58f, 0.70f, 0.82f };
            float[] backZs = { -0.18f, -0.21f, -0.24f };
            for (int i = 0; i < backYs.Length; i++)
            {
                var col = (i % 2 == 0) ? ZonePaletteColor.WoodLight : ZonePaletteColor.WoodWarm;
                mb.AddOrientedBox(new Vector3(0f, backYs[i], backZs[i]), new Vector3(1.70f, 0.05f, 0.09f), Quaternion.Euler(-14f, 0f, 0f), col);
            }

            // Angled iron back brackets
            float[] legXs = { -0.75f, 0.75f };
            for (int l = 0; l < legXs.Length; l++)
            {
                mb.AddOrientedBox(new Vector3(legXs[l], 0.65f, -0.20f), new Vector3(0.07f, 0.42f, 0.07f), Quaternion.Euler(-14f, 0f, 0f), ZonePaletteColor.MetalCastIron);
            }
            // Central iron reinforcement spine
            mb.AddOrientedBox(new Vector3(0f, 0.68f, -0.21f), new Vector3(0.06f, 0.38f, 0.06f), Quaternion.Euler(-14f, 0f, 0f), ZonePaletteColor.MetalCastIron);
            return mb.Build("Mesh_ParkBench_Part_03");
        }

        private static Mesh BuildParkBenchBroken()
        {
            var mb = new MeshBuilder();
            // Left leg cracked and tilted -8 degrees, right leg weathered
            mb.AddOrientedBox(new Vector3(-0.75f, 0.24f, 0f), new Vector3(0.10f, 0.46f, 0.52f), Quaternion.Euler(0f, 0f, 8f), ZonePaletteColor.MetalRust);
            mb.AddBox(new Vector3( 0.75f, 0.24f, 0f), new Vector3(0.10f, 0.46f, 0.52f), ZonePaletteColor.MetalRust);

            // Broken seat (2 missing slats, 1 cracked)
            mb.AddBox(new Vector3(0f, 0.45f, -0.06f), new Vector3(1.65f, 0.04f, 0.09f), ZonePaletteColor.WoodWeathered);
            mb.AddOrientedBox(new Vector3(-0.20f, 0.44f, 0.12f), new Vector3(1.10f, 0.04f, 0.09f), Quaternion.Euler(0f, 0f, -6f), ZonePaletteColor.WoodWeathered);

            // Broken backrest (1 missing slat, 1 splintered hanging)
            mb.AddOrientedBox(new Vector3(0.15f, 0.58f, -0.18f), new Vector3(1.30f, 0.05f, 0.09f), Quaternion.Euler(-14f, 0f, -4f), ZonePaletteColor.WoodWeathered);
            mb.AddOrientedBox(new Vector3(-0.25f, 0.76f, -0.22f), new Vector3(0.95f, 0.05f, 0.09f), Quaternion.Euler(-14f, 0f, 10f), ZonePaletteColor.WoodWeathered);
            return mb.Build("Mesh_ParkBench_Broken");
        }
    }
}
