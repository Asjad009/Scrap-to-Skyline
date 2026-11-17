using System.IO;
using Games.ScrapToSkyline.Gameplay;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

namespace Games.ScrapToSkyline.Editor
{
    /// <summary>
    /// V4: particle materials (Kenney Particle Pack textures + generated confetti/shine), 3D-rendered UI icons from the
    /// game's own meshes (coin pile, wood, metal, glass pane, cart), sprite import settings and the UiSkin asset.
    /// Run Tools/art/build_ui_textures.py first. Batch: -executeMethod Games.ScrapToSkyline.Editor.FxUiBuilder.Build
    /// </summary>
    public static class FxUiBuilder
    {
        private const string Art = "Assets/Games/ScrapToSkyline/Content/Art";
        private const string FxDir = Art + "/Fx";
        private const string SkinDir = "Assets/Games/ScrapToSkyline/Content/UI/Skin";
        private const string KitDir = "Assets/Games/ScrapToSkyline/Content/UI/Textures";
        private const string Particles = "Assets/ThirdParty/Kenney_ParticlePack/Textures";

        [MenuItem("Scrap to Skyline/Visual/Build FX and UI Skin")]
        public static void Build()
        {
            var art = AssetDatabase.LoadAssetAtPath<WorldArt>("Assets/Games/ScrapToSkyline/Content/Resources/WorldArt.asset") ?? throw new FileNotFoundException("WorldArt.asset (run WorldKitBuilder first)");
            art.fxSmoke = Particle("MAT_Fx_Smoke", Particles + "/smoke_07.png", false);
            art.fxStar = Particle("MAT_Fx_Star", Particles + "/star_06.png", true);
            art.fxRing = Particle("MAT_Fx_Ring", Particles + "/circle_01.png", true);
            art.fxConfetti = Particle("MAT_Fx_Confetti", FxDir + "/T_Fx_Confetti.png", false);
            art.fxShine = Particle("MAT_Fx_Shine", FxDir + "/T_Fx_ShineBar.png", true);
            EditorUtility.SetDirty(art);
            AssetDatabase.SaveAssets();

            RenderIcons();
            var skin = AssetDatabase.LoadAssetAtPath<UiSkin>("Assets/Games/ScrapToSkyline/Content/Resources/UiSkin.asset");
            if (skin == null) { skin = ScriptableObject.CreateInstance<UiSkin>(); AssetDatabase.CreateAsset(skin, "Assets/Games/ScrapToSkyline/Content/Resources/UiSkin.asset"); }
            skin.panel = Sprite(SkinDir + "/Sprite_Skin_Panel.png", 18);
            skin.button = Sprite(SkinDir + "/Sprite_Skin_Button.png", 20);
            skin.coin = Sprite(SkinDir + "/Sprite_Icon_Coin.png", 0);
            skin.wood = Sprite(SkinDir + "/Sprite_Icon_Wood.png", 0);
            skin.metal = Sprite(SkinDir + "/Sprite_Icon_Metal.png", 0);
            skin.glass = Sprite(SkinDir + "/Sprite_Icon_Glass.png", 0);
            skin.capacity = Sprite(SkinDir + "/Sprite_Icon_Capacity.png", 0);
            skin.speed = Sprite(SkinDir + "/Sprite_Icon_Speed.png", 0);
            skin.collect = Sprite(SkinDir + "/Sprite_Icon_Collect.png", 0);
            EditorUtility.SetDirty(skin);
            AssetDatabase.SaveAssets();
            Debug.Log("STS_FX_UI_BUILT");
        }

        private static Material Particle(string name, string texturePath, bool additive)
        {
            var importer = (TextureImporter)AssetImporter.GetAtPath(texturePath) ?? throw new FileNotFoundException(texturePath);
            importer.textureType = TextureImporterType.Default; importer.alphaIsTransparency = true; importer.mipmapEnabled = true;
            importer.wrapMode = TextureWrapMode.Clamp; importer.maxTextureSize = 256; importer.sRGBTexture = true;
            var android = importer.GetPlatformTextureSettings("Android"); android.overridden = true; android.maxTextureSize = 256; android.format = TextureImporterFormat.ASTC_6x6;
            importer.SetPlatformTextureSettings(android); importer.SaveAndReimport();
            var tex = AssetDatabase.LoadAssetAtPath<Texture2D>(texturePath);
            string path = $"{FxDir}/{name}.mat";
            var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            var shader = Shader.Find("Universal Render Pipeline/Particles/Unlit");
            if (mat == null) { mat = new Material(shader); AssetDatabase.CreateAsset(mat, path); }
            mat.shader = shader;
            mat.SetTexture("_BaseMap", tex); mat.SetColor("_BaseColor", Color.white);
            mat.SetFloat("_Surface", 1f); mat.SetFloat("_Blend", additive ? 2f : 0f);
            mat.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha); mat.SetFloat("_DstBlend", additive ? (float)BlendMode.One : (float)BlendMode.OneMinusSrcAlpha);
            mat.SetFloat("_SrcBlendAlpha", (float)BlendMode.One); mat.SetFloat("_DstBlendAlpha", (float)BlendMode.OneMinusSrcAlpha);
            mat.SetFloat("_ZWrite", 0f); mat.SetFloat("_Cull", 0f);
            mat.SetOverrideTag("RenderType", "Transparent"); mat.renderQueue = (int)RenderQueue.Transparent;
            mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            mat.DisableKeyword("_ALPHAPREMULTIPLY_ON"); mat.DisableKeyword("_ALPHAMODULATE_ON");
            mat.enableInstancing = true;
            EditorUtility.SetDirty(mat);
            return mat;
        }

        private static Sprite Sprite(string path, int border)
        {
            var importer = (TextureImporter)AssetImporter.GetAtPath(path) ?? throw new FileNotFoundException(path);
            importer.textureType = TextureImporterType.Sprite; importer.spriteImportMode = SpriteImportMode.Single;
            importer.alphaIsTransparency = true; importer.mipmapEnabled = border == 0; importer.maxTextureSize = 256;
            importer.wrapMode = TextureWrapMode.Clamp; importer.filterMode = FilterMode.Bilinear;
            importer.spriteBorder = new Vector4(border, border, border, border);
            var android = importer.GetPlatformTextureSettings("Android"); android.overridden = true; android.maxTextureSize = 256; android.format = TextureImporterFormat.ASTC_4x4;
            importer.SetPlatformTextureSettings(android); importer.SaveAndReimport();
            return AssetDatabase.LoadAssetAtPath<Sprite>(path);
        }

        // ---------- 3D icons rendered from the game's own meshes ----------

        private static void RenderIcons()
        {
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var sun = new GameObject("Icon sun").AddComponent<Light>();
            sun.type = LightType.Directional; sun.transform.rotation = Quaternion.Euler(42f, -32f, 0f); sun.intensity = 1.35f; sun.color = new Color(1f, .95f, .86f); sun.shadows = LightShadows.None;
            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = new Color(.9f, .92f, .98f); RenderSettings.ambientEquatorColor = new Color(.82f, .78f, .72f); RenderSettings.ambientGroundColor = new Color(.5f, .46f, .42f);
            RenderSettings.fog = false;

            var gold = AssetDatabase.LoadAssetAtPath<Material>(Art + "/WorldKit/Materials/MAT_Gold.mat");
            var res = AssetDatabase.LoadAssetAtPath<Material>(Art + "/ResourceKit/Materials/MAT_ResourceKit_Shared.mat");
            Shot(Mesh(Art + "/WorldKit/Meshes/Mesh_CoinPile.asset", gold, Vector3.one * 5f), SkinDir + "/Sprite_Icon_Coin.png", 30f, 256);
            Shot(Mesh(Art + "/WorldKit/Meshes/Mesh_CoinPile.asset", gold, Vector3.one * 5f), KitDir + "/Sprite_Coin.png", 30f, 96);
            Shot(Mesh(Art + "/ResourceKit/Meshes/Mesh_WoodResource.asset", res, Vector3.one), SkinDir + "/Sprite_Icon_Wood.png", 32f, 256);
            Shot(Mesh(Art + "/ResourceKit/Meshes/Mesh_MetalResource.asset", res, Vector3.one), SkinDir + "/Sprite_Icon_Metal.png", 32f, 256);
            Shot(GlassPane(), SkinDir + "/Sprite_Icon_Glass.png", 22f, 256);
            var cart = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(Art + "/CartKit/Prefabs/Cart.prefab"));
            Shot(cart, SkinDir + "/Sprite_Icon_Capacity.png", 30f, 256);
        }

        private static GameObject Mesh(string meshPath, Material material, Vector3 scale)
        {
            var go = new GameObject(Path.GetFileNameWithoutExtension(meshPath), typeof(MeshFilter), typeof(MeshRenderer));
            go.GetComponent<MeshFilter>().sharedMesh = AssetDatabase.LoadAssetAtPath<Mesh>(meshPath);
            go.GetComponent<MeshRenderer>().sharedMaterial = material;
            go.transform.localScale = scale;
            return go;
        }

        private static GameObject GlassPane()
        {
            var root = new GameObject("Glass pane");
            var frameMat = new Material(Shader.Find("Universal Render Pipeline/Lit")) { color = new Color(.95f, .93f, .88f) };
            var glassMat = new Material(Shader.Find("Universal Render Pipeline/Lit")) { color = new Color(.55f, .82f, .96f) };
            glassMat.SetFloat("_Smoothness", .9f); glassMat.SetFloat("_Metallic", .1f);
            var shineMat = new Material(Shader.Find("Universal Render Pipeline/Unlit")) { color = new Color(.95f, .99f, 1f) };
            Part(root, new Vector3(0, 0, 0), new Vector3(1f, 1.2f, .06f), glassMat, 0f);
            Part(root, new Vector3(0, .62f, 0), new Vector3(1.12f, .1f, .12f), frameMat, 0f);
            Part(root, new Vector3(0, -.62f, 0), new Vector3(1.12f, .1f, .12f), frameMat, 0f);
            Part(root, new Vector3(-.56f, 0, 0), new Vector3(.1f, 1.34f, .12f), frameMat, 0f);
            Part(root, new Vector3(.56f, 0, 0), new Vector3(.1f, 1.34f, .12f), frameMat, 0f);
            Part(root, new Vector3(-.12f, .14f, -.035f), new Vector3(.12f, .9f, .01f), shineMat, -32f);
            Part(root, new Vector3(.12f, .04f, -.035f), new Vector3(.05f, .7f, .01f), shineMat, -32f);
            root.transform.rotation = Quaternion.Euler(0f, 160f, 0f);
            return root;
        }

        private static void Part(GameObject root, Vector3 p, Vector3 s, Material m, float roll)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            Object.DestroyImmediate(go.GetComponent<Collider>());
            go.transform.SetParent(root.transform, false); go.transform.localPosition = p; go.transform.localScale = s; go.transform.localRotation = Quaternion.Euler(0, 0, roll);
            go.GetComponent<Renderer>().sharedMaterial = m;
        }

        private static void Shot(GameObject subject, string file, float pitch, int size)
        {
            var bounds = new Bounds(subject.transform.position, Vector3.zero); bool any = false;
            foreach (var r in subject.GetComponentsInChildren<Renderer>()) { if (!any) { bounds = r.bounds; any = true; } else bounds.Encapsulate(r.bounds); }
            var cam = new GameObject("Icon camera").AddComponent<Camera>();
            cam.fieldOfView = 24f; cam.clearFlags = CameraClearFlags.SolidColor; cam.backgroundColor = new Color(0, 0, 0, 0);
            cam.allowHDR = false; cam.allowMSAA = true;
            var dir = Quaternion.Euler(pitch, -35f, 0f) * Vector3.forward;
            float distance = bounds.extents.magnitude / Mathf.Sin(cam.fieldOfView * .5f * Mathf.Deg2Rad) * 1.02f;
            cam.transform.position = bounds.center - dir * distance; cam.transform.rotation = Quaternion.LookRotation(dir);
            cam.nearClipPlane = .01f; cam.farClipPlane = distance * 3f;
            var rt = new RenderTexture(size, size, 24, RenderTextureFormat.ARGB32) { antiAliasing = 8 };
            cam.targetTexture = rt; cam.Render();
            var prev = RenderTexture.active; RenderTexture.active = rt;
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            tex.ReadPixels(new Rect(0, 0, size, size), 0, 0); tex.Apply();
            RenderTexture.active = prev;
            File.WriteAllBytes(file, tex.EncodeToPNG());
            cam.targetTexture = null; rt.Release();
            Object.DestroyImmediate(tex); Object.DestroyImmediate(rt); Object.DestroyImmediate(cam.gameObject); Object.DestroyImmediate(subject);
            AssetDatabase.ImportAsset(file, ImportAssetOptions.ForceUpdate);
        }
    }
}
