using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace Games.ScrapToSkyline.Editor
{
    /// <summary>
    /// V2 world art. Bakes CC0 pack models (Assets/ThirdParty) into single-material meshes whose UVs point into one
    /// shared atlas (WorldKit/Textures/T_World_Atlas.png, built by Tools/art/build_world_textures.py), then writes the
    /// result into the existing kit mesh assets in place (same GUIDs) so prefabs, scenes and gameplay stay untouched.
    /// Restored zone sites are fitted to their original bounds exactly, so footprint colliders do not move.
    /// Batch: -executeMethod Games.ScrapToSkyline.Editor.WorldKitBuilder.Build
    /// </summary>
    public static partial class WorldKitBuilder
    {
        public const string Root = "Assets/Games/ScrapToSkyline/Content/Art/WorldKit";
        public const string AtlasPath = Root + "/Textures/T_World_Atlas.png";
        public const string AtlasMaterialPath = Root + "/Materials/MAT_World_Atlas.mat";
        private const string Art = "Assets/Games/ScrapToSkyline/Content/Art";

        // Atlas cells (u, v, size) in Unity UV space; must match Tools/art/build_world_textures.py.
        private static readonly Dictionary<string, Rect> Regions = new Dictionary<string, Rect>
        {
            ["Kenney_FantasyTownKit"] = new Rect(0f, 0f, .25f, .25f),
            ["Kenney_SurvivalKit"] = new Rect(.25f, 0f, .25f, .25f),
            ["Kenney_CityKitRoads"] = new Rect(.5f, 0f, .25f, .25f),
            ["Kenney_CityKitIndustrial"] = new Rect(.75f, 0f, .25f, .25f),
            ["Kenney_CityKitSuburban"] = new Rect(0f, .25f, .25f, .25f),
            ["KayKit_CityBuilderBits"] = new Rect(.5f, .5f, .5f, .5f),
        };

        private static readonly Dictionary<string, string> Packs = new Dictionary<string, string>
        {
            ["FT"] = "Kenney_FantasyTownKit", ["SV"] = "Kenney_SurvivalKit", ["RD"] = "Kenney_CityKitRoads",
            ["IN"] = "Kenney_CityKitIndustrial", ["SB"] = "Kenney_CityKitSuburban", ["KK"] = "KayKit_CityBuilderBits",
        };

        /// <summary>Flat colour swatches in atlas cell (3,1): 4x4 cells of 64 px, row 0 at the top of the cell.</summary>
        public enum Sw { Gold, Teal, Cream, Glass, Orange, Green, Charcoal, Red, Wood, DarkWood, Stone, Metal, Leaf, Sky, Soil, Pink }

        public static Vector2 SwatchUv(Sw s)
        {
            int i = (int)s;
            return new Vector2(.75f + (i % 4) * .0625f + .03125f, .5f - (i / 4) * .0625f - .03125f);
        }

        private static readonly Dictionary<string, MeshData> Cache = new Dictionary<string, MeshData>();

        /// <summary>A pack model baked into atlas UV space (model space, metres as authored).</summary>
        private static MeshData Model(string code, string name)
        {
            string pack = Packs[code], key = pack + "/" + name;
            if (Cache.TryGetValue(key, out var cached)) return cached;
            string path = $"Assets/ThirdParty/{pack}/Models/{name}.fbx";
            var go = AssetDatabase.LoadAssetAtPath<GameObject>(path) ?? throw new FileNotFoundException(path);
            var data = new MeshData();
            foreach (var mf in go.GetComponentsInChildren<MeshFilter>(true))
                if (mf.sharedMesh != null) data.AddSource(mf.sharedMesh, mf.transform.localToWorldMatrix, Regions[pack]);
            Used.Add(pack + "/Models/" + name + ".fbx");
            return Cache[key] = data;
        }

        public static readonly HashSet<string> Used = new HashSet<string>();

        /// <summary>CPU mesh in atlas UV space; single submesh, flat-shaded source normals preserved.</summary>
        public sealed class MeshData
        {
            public readonly List<Vector3> P = new List<Vector3>();
            public readonly List<Vector3> N = new List<Vector3>();
            public readonly List<Vector2> U = new List<Vector2>();
            public readonly List<int> T = new List<int>();
            public int Triangles => T.Count / 3;

            public void AddSource(Mesh mesh, Matrix4x4 m, Rect region)
            {
                var v = mesh.vertices; var n = mesh.normals; var uv = mesh.uv;
                var nm = m.inverse.transpose; bool flip = m.determinant < 0f;
                var map = new Dictionary<int, int>();
                for (int s = 0; s < mesh.subMeshCount; s++)
                {
                    var tri = mesh.GetTriangles(s);
                    for (int t = 0; t < tri.Length; t += 3)
                    {
                        int a = tri[t], b = tri[t + 1], c = tri[t + 2];
                        bool inside = uv.Length == 0 || (In(uv[a]) && In(uv[b]) && In(uv[c]));
                        int[] idx = new int[3];
                        int[] src = { a, b, c };
                        Vector2 flat = Vector2.zero;
                        if (!inside)
                        {
                            var centre = (uv[a] + uv[b] + uv[c]) / 3f;
                            flat = new Vector2(Frac(centre.x), Frac(centre.y));
                        }
                        for (int k = 0; k < 3; k++)
                        {
                            int i = src[k];
                            if (inside && map.TryGetValue(i, out int existing)) { idx[k] = existing; continue; }
                            P.Add(m.MultiplyPoint3x4(v[i]));
                            N.Add(n.Length > 0 ? nm.MultiplyVector(n[i]).normalized : Vector3.up);
                            Vector2 q = inside ? (uv.Length > 0 ? uv[i] : new Vector2(.5f, .5f)) : flat;
                            U.Add(new Vector2(region.x + Mathf.Clamp(q.x, .002f, .998f) * region.width, region.y + Mathf.Clamp(q.y, .002f, .998f) * region.height));
                            idx[k] = P.Count - 1;
                            if (inside) map[i] = idx[k];
                        }
                        if (flip) { T.Add(idx[0]); T.Add(idx[2]); T.Add(idx[1]); }
                        else { T.Add(idx[0]); T.Add(idx[1]); T.Add(idx[2]); }
                    }
                }
            }

            private static bool In(Vector2 q) => q.x >= -.001f && q.x <= 1.001f && q.y >= -.001f && q.y <= 1.001f;
            private static float Frac(float x) => x - Mathf.Floor(x);

            public void Add(MeshData other, Matrix4x4 m)
            {
                int o = P.Count; var nm = m.inverse.transpose; bool flip = m.determinant < 0f;
                for (int i = 0; i < other.P.Count; i++) { P.Add(m.MultiplyPoint3x4(other.P[i])); N.Add(nm.MultiplyVector(other.N[i]).normalized); U.Add(other.U[i]); }
                for (int t = 0; t < other.T.Count; t += 3)
                {
                    if (flip) { T.Add(o + other.T[t]); T.Add(o + other.T[t + 2]); T.Add(o + other.T[t + 1]); }
                    else { T.Add(o + other.T[t]); T.Add(o + other.T[t + 1]); T.Add(o + other.T[t + 2]); }
                }
            }

            public Bounds Bounds()
            {
                if (P.Count == 0) return new Bounds();
                var b = new Bounds(P[0], Vector3.zero);
                foreach (var p in P) b.Encapsulate(p);
                return b;
            }

            /// <summary>p' = (p - centre) * scale + target; normals use the inverse scale.</summary>
            public void Remap(Vector3 centre, Vector3 scale, Vector3 target)
            {
                for (int i = 0; i < P.Count; i++)
                {
                    P[i] = Vector3.Scale(P[i] - centre, scale) + target;
                    N[i] = new Vector3(N[i].x / scale.x, N[i].y / scale.y, N[i].z / scale.z).normalized;
                }
            }

            public void Fill(Mesh mesh)
            {
                mesh.Clear();
                mesh.indexFormat = P.Count > 65000 ? UnityEngine.Rendering.IndexFormat.UInt32 : UnityEngine.Rendering.IndexFormat.UInt16;
                mesh.SetVertices(P); mesh.SetNormals(N); mesh.SetUVs(0, U); mesh.SetTriangles(T, 0);
                mesh.RecalculateBounds();
                mesh.UploadMeshData(false);
            }
        }

        // ---------- Composition ----------

        /// <summary>Collects pieces into numbered groups (build stages); group 0 when unused.</summary>
        public sealed class Comp
        {
            public readonly List<MeshData> Groups = new List<MeshData>();
            public int Group;
            private MeshData Current { get { while (Groups.Count <= Group) Groups.Add(new MeshData()); return Groups[Group]; } }

            public Comp Stage(int group) { Group = group; return this; }

            /// <summary>Pack model at position with yaw (degrees), uniform scale and optional pitch/roll.</summary>
            public Comp M(string code, string name, float x, float y, float z, float yaw = 0f, float s = 1f, float pitch = 0f, float roll = 0f)
            {
                Current.Add(Model(code, name), Matrix4x4.TRS(new Vector3(x, y, z), Quaternion.Euler(pitch, yaw, roll), Vector3.one * s));
                return this;
            }

            /// <summary>Pack model with non-uniform scale.</summary>
            public Comp MS(string code, string name, Vector3 p, Vector3 euler, Vector3 scale)
            {
                Current.Add(Model(code, name), Matrix4x4.TRS(p, Quaternion.Euler(euler), scale));
                return this;
            }

            /// <summary>Axis-aligned (then rotated) flat-colour box: centre, size, colour, euler.</summary>
            public Comp B(float x, float y, float z, float sx, float sy, float sz, Sw c, float yaw = 0f, float pitch = 0f, float roll = 0f)
            {
                Current.Add(BoxData(c), Matrix4x4.TRS(new Vector3(x, y, z), Quaternion.Euler(pitch, yaw, roll), new Vector3(sx, sy, sz)));
                return this;
            }

            /// <summary>Flat-colour cylinder or frustum standing on y (base centre), radius r0 bottom / r1 top.</summary>
            public Comp C(float x, float y, float z, float r0, float r1, float h, Sw c, int sides = 10, float pitch = 0f, float roll = 0f, float yaw = 0f)
            {
                Current.Add(CylinderData(r0, r1, h, sides, c), Matrix4x4.TRS(new Vector3(x, y, z), Quaternion.Euler(pitch, yaw, roll), Vector3.one));
                return this;
            }

            public MeshData All()
            {
                var all = new MeshData();
                foreach (var g in Groups) all.Add(g, Matrix4x4.identity);
                return all;
            }
        }

        private static MeshData BoxData(Sw c)
        {
            var d = new MeshData(); var uv = SwatchUv(c);
            Vector3[] n = { Vector3.right, Vector3.left, Vector3.up, Vector3.down, Vector3.forward, Vector3.back };
            foreach (var f in n)
            {
                Vector3 a = new Vector3(f.y, f.z, f.x), b = Vector3.Cross(f, a);
                int o = d.P.Count;
                foreach (var q in new[] { -a - b, a - b, a + b, -a + b }) { d.P.Add((f + q) * .5f); d.N.Add(f); d.U.Add(uv); }
                d.T.AddRange(new[] { o, o + 2, o + 1, o, o + 3, o + 2 });
            }
            FixWinding(d);
            return d;
        }

        private static MeshData CylinderData(float r0, float r1, float h, int sides, Sw c)
        {
            var d = new MeshData(); var uv = SwatchUv(c);
            for (int i = 0; i < sides; i++)
            {
                float a0 = i * Mathf.PI * 2f / sides, a1 = (i + 1) * Mathf.PI * 2f / sides;
                Vector3 b0 = new Vector3(Mathf.Cos(a0) * r0, 0f, Mathf.Sin(a0) * r0), b1 = new Vector3(Mathf.Cos(a1) * r0, 0f, Mathf.Sin(a1) * r0);
                Vector3 t0 = new Vector3(Mathf.Cos(a0) * r1, h, Mathf.Sin(a0) * r1), t1 = new Vector3(Mathf.Cos(a1) * r1, h, Mathf.Sin(a1) * r1);
                Vector3 nrm = Vector3.Cross(t0 - b0, b1 - b0).normalized;
                if (Vector3.Dot(nrm, (b0 + b1) * .5f) < 0f) nrm = -nrm;
                int o = d.P.Count;
                foreach (var p in new[] { b0, b1, t1, t0 }) { d.P.Add(p); d.N.Add(nrm); d.U.Add(uv); }
                d.T.AddRange(new[] { o, o + 2, o + 1, o, o + 3, o + 2 });
                if (r1 > 0.0001f) { int q = d.P.Count; d.P.Add(new Vector3(0, h, 0)); d.P.Add(t0); d.P.Add(t1); for (int k = 0; k < 3; k++) { d.N.Add(Vector3.up); d.U.Add(uv); } d.T.AddRange(new[] { q, q + 2, q + 1 }); }
                { int q = d.P.Count; d.P.Add(Vector3.zero); d.P.Add(b0); d.P.Add(b1); for (int k = 0; k < 3; k++) { d.N.Add(Vector3.down); d.U.Add(uv); } d.T.AddRange(new[] { q, q + 1, q + 2 }); }
            }
            FixWinding(d);
            return d;
        }

        /// <summary>Makes every triangle's winding agree with its vertex normals (front faces outward).</summary>
        private static void FixWinding(MeshData d)
        {
            for (int t = 0; t < d.T.Count; t += 3)
            {
                Vector3 a = d.P[d.T[t]], b = d.P[d.T[t + 1]], c = d.P[d.T[t + 2]];
                // Unity front faces (clockwise as seen by the viewer) have Cross(b-a, c-a) along the outward normal.
                Vector3 face = Vector3.Cross(b - a, c - a);
                if (Vector3.Dot(face, d.N[d.T[t]]) < 0f) { int s = d.T[t + 1]; d.T[t + 1] = d.T[t + 2]; d.T[t + 2] = s; }
            }
        }

        // ---------- Fitting and writing ----------

        /// <summary>Fits all groups together so their union bounds equal <paramref name="target"/> exactly (per axis).</summary>
        private static void FitExact(IList<MeshData> groups, Bounds target)
        {
            var all = Union(groups);
            var scale = new Vector3(target.size.x / all.size.x, target.size.y / all.size.y, target.size.z / all.size.z);
            foreach (var g in groups) g.Remap(all.center, scale, target.center);
        }

        /// <summary>Exact XZ footprint; height follows the mean XZ scale and stands on target.min.y.</summary>
        private static void FitFootprint(IList<MeshData> groups, Bounds target)
        {
            var all = Union(groups);
            float sx = target.size.x / all.size.x, sz = target.size.z / all.size.z, sy = (sx + sz) * .5f;
            var scale = new Vector3(sx, sy, sz);
            float y = target.min.y + all.size.y * sy * .5f;
            foreach (var g in groups) g.Remap(all.center, scale, new Vector3(target.center.x, y, target.center.z));
        }

        /// <summary>Uniform scale that fits inside the target footprint; keeps proportions; stands on target.min.y.</summary>
        private static void FitUniform(IList<MeshData> groups, Bounds target)
        {
            var all = Union(groups);
            float s = Mathf.Min(target.size.x / all.size.x, target.size.z / all.size.z);
            float y = target.min.y + all.size.y * s * .5f;
            foreach (var g in groups) g.Remap(all.center, Vector3.one * s, new Vector3(target.center.x, y, target.center.z));
        }

        private static Bounds Union(IList<MeshData> groups)
        {
            bool any = false; var b = new Bounds();
            foreach (var g in groups) { if (g.P.Count == 0) continue; var gb = g.Bounds(); if (!any) { b = gb; any = true; } else b.Encapsulate(gb); }
            return b;
        }

        private static Bounds Box(float x0, float y0, float z0, float x1, float y1, float z1)
        {
            var b = new Bounds(); b.SetMinMax(new Vector3(x0, y0, z0), new Vector3(x1, y1, z1)); return b;
        }

        private static void Write(string path, MeshData data)
        {
            var mesh = AssetDatabase.LoadAssetAtPath<Mesh>(path);
            if (mesh == null)
            {
                Directory.CreateDirectory(Path.GetDirectoryName(path));
                mesh = new Mesh { name = Path.GetFileNameWithoutExtension(path) };
                data.Fill(mesh);
                AssetDatabase.CreateAsset(mesh, path);
                return;
            }
            data.Fill(mesh);
            EditorUtility.SetDirty(mesh);
        }

        // ---------- Materials ----------

        private static Material AtlasMaterial()
        {
            var tex = ConfigureAtlas();
            var mat = AssetDatabase.LoadAssetAtPath<Material>(AtlasMaterialPath);
            if (mat == null)
            {
                Directory.CreateDirectory(Path.GetDirectoryName(AtlasMaterialPath));
                mat = new Material(Shader.Find("Universal Render Pipeline/Lit"));
                AssetDatabase.CreateAsset(mat, AtlasMaterialPath);
            }
            StyleAtlas(mat, tex, Color.white);
            return mat;
        }

        private static void StyleAtlas(Material mat, Texture2D tex, Color tint)
        {
            mat.shader = Shader.Find("Universal Render Pipeline/Lit");
            mat.SetTexture("_BaseMap", tex); mat.SetTexture("_MainTex", tex);
            mat.SetColor("_BaseColor", tint); mat.SetColor("_Color", tint);
            mat.SetFloat("_Smoothness", .22f); mat.SetFloat("_Metallic", 0f);
            mat.SetFloat("_EnvironmentReflections", 0f);
            mat.EnableKeyword("_ENVIRONMENTREFLECTIONS_OFF");
            mat.enableInstancing = true;
            EditorUtility.SetDirty(mat);
        }

        private static Texture2D ConfigureAtlas()
        {
            var importer = (TextureImporter)AssetImporter.GetAtPath(AtlasPath) ?? throw new FileNotFoundException(AtlasPath + " (run Tools/art/build_world_textures.py)");
            importer.textureType = TextureImporterType.Default;
            importer.mipmapEnabled = false;
            importer.filterMode = FilterMode.Bilinear;
            importer.wrapMode = TextureWrapMode.Clamp;
            importer.isReadable = false;
            importer.maxTextureSize = 1024;
            importer.textureCompression = TextureImporterCompression.CompressedHQ;
            var android = importer.GetPlatformTextureSettings("Android");
            android.overridden = true; android.maxTextureSize = 1024; android.format = TextureImporterFormat.ASTC_6x6;
            importer.SetPlatformTextureSettings(android);
            importer.SaveAndReimport();
            return AssetDatabase.LoadAssetAtPath<Texture2D>(AtlasPath);
        }

        private static Texture2D ConfigureTiling(string path, bool alpha)
        {
            var importer = (TextureImporter)AssetImporter.GetAtPath(path) ?? throw new FileNotFoundException(path);
            importer.mipmapEnabled = true;
            importer.wrapMode = alpha ? TextureWrapMode.Clamp : TextureWrapMode.Repeat;
            importer.filterMode = FilterMode.Bilinear;
            importer.alphaIsTransparency = alpha;
            importer.maxTextureSize = 512;
            importer.anisoLevel = 2;
            var android = importer.GetPlatformTextureSettings("Android");
            android.overridden = true; android.maxTextureSize = 512; android.format = TextureImporterFormat.ASTC_6x6;
            importer.SetPlatformTextureSettings(android);
            importer.SaveAndReimport();
            return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        }

        private static Material SurfaceMaterial(string name, Texture2D tex, Color tint, bool cutout, float smoothness = .08f)
        {
            string path = $"{Root}/Materials/{name}.mat";
            var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (mat == null) { mat = new Material(Shader.Find("Universal Render Pipeline/Lit")); AssetDatabase.CreateAsset(mat, path); }
            mat.shader = Shader.Find("Universal Render Pipeline/Lit");
            mat.SetTexture("_BaseMap", tex); mat.SetTexture("_MainTex", tex);
            mat.SetColor("_BaseColor", tint); mat.SetFloat("_Smoothness", smoothness); mat.SetFloat("_Metallic", 0f);
            mat.SetFloat("_EnvironmentReflections", 0f); mat.EnableKeyword("_ENVIRONMENTREFLECTIONS_OFF");
            if (cutout)
            {
                mat.SetFloat("_AlphaClip", 1f); mat.SetFloat("_Cutoff", .5f); mat.EnableKeyword("_ALPHATEST_ON");
                mat.SetOverrideTag("RenderType", "TransparentCutout"); mat.renderQueue = (int)UnityEngine.Rendering.RenderQueue.AlphaTest;
            }
            mat.enableInstancing = true;
            EditorUtility.SetDirty(mat);
            return mat;
        }

        private static Material ColorMaterial(string name, Color color, float metallic, float smoothness)
        {
            string path = $"{Root}/Materials/{name}.mat";
            var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (mat == null) { mat = new Material(Shader.Find("Universal Render Pipeline/Lit")); AssetDatabase.CreateAsset(mat, path); }
            mat.SetColor("_BaseColor", color); mat.SetFloat("_Metallic", metallic); mat.SetFloat("_Smoothness", smoothness);
            mat.enableInstancing = true;
            EditorUtility.SetDirty(mat);
            return mat;
        }
    }
}
