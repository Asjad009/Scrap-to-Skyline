using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Games.ScrapToSkyline.Gameplay;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using Random = System.Random;

namespace Games.ScrapToSkyline.Editor
{
    /// <summary>Yard kits, resources, runtime art (pads, coins, gate dressing) and the background surroundings.</summary>
    public static partial class WorldKitBuilder
    {
        private const string Resto = Art + "/RestorationKit";
        private const string YardDir = Art + "/YardKit";
        private const string ResDir = Art + "/ResourceKit";
        private const string ArtAssetPath = "Assets/Games/ScrapToSkyline/Content/Resources/WorldArt.asset";
        private const string SurroundPrefab = "Assets/Games/ScrapToSkyline/Content/Resources/WorldSurroundings.prefab";
        private const float KayKitFrontYaw = 180f;

        [MenuItem("Scrap to Skyline/Visual/Build World Kit")]
        public static void Build()
        {
            Cache.Clear(); Used.Clear(); Report.Clear();
            var atlas = AtlasMaterial();
            var tex = AssetDatabase.LoadAssetAtPath<Texture2D>(AtlasPath);
            foreach (var path in new[] { Art + "/ZoneKit/Materials/MAT_ZoneKit_Shared.mat", YardDir + "/Materials/MAT_YardKit_Shared.mat", Resto + "/Materials/MAT_RestorationKit_Shared.mat", Resto + "/Materials/MAT_Pavilion_Default.mat", ResDir + "/Materials/MAT_ResourceKit_Shared.mat", Art + "/CartKit/Materials/MAT_CartKit_Shared.mat" })
                StyleAtlas(Load<Material>(path), tex, Color.white);
            StyleAtlas(Load<Material>(Resto + "/Materials/MAT_Pavilion_Milestone.mat"), tex, new Color(1f, .9f, .62f));
            BuildZoneKit(); BuildRestorationKit(); BuildYardKit(); BuildResourceKit(); BuildCartKit();
            AssetDatabase.SaveAssets();
            CastShadows(new[] { Art + "/ZoneKit/Prefabs", YardDir + "/Prefabs", Resto + "/Prefabs", ResDir + "/Prefabs", "Assets/Games/ScrapToSkyline/Content/Prefabs" });
            var art = BuildRuntimeArt(atlas);
            art.surroundings = BuildSurroundings(atlas);
            EditorUtility.SetDirty(art);
            AssetDatabase.SaveAssets();
            RenderPreviews();
            Directory.CreateDirectory("Logs/visual");
            File.WriteAllLines("Logs/visual/worldkit-report.txt", Report.Concat(Used.OrderBy(u => u).Select(u => "USED " + u)));
            Debug.Log("STS_WORLDKIT_BUILT");
        }

        private static T Load<T>(string path) where T : UnityEngine.Object => AssetDatabase.LoadAssetAtPath<T>(path) ?? throw new FileNotFoundException(path);

        private static void CastShadows(IEnumerable<string> folders)
        {
            foreach (var path in AssetDatabase.FindAssets("t:Prefab", folders.ToArray()).Select(AssetDatabase.GUIDToAssetPath))
            {
                var root = PrefabUtility.LoadPrefabContents(path);
                bool dirty = false;
                foreach (var r in root.GetComponentsInChildren<MeshRenderer>(true))
                {
                    if (r.shadowCastingMode == ShadowCastingMode.On && r.receiveShadows) continue;
                    r.shadowCastingMode = ShadowCastingMode.On; r.receiveShadows = true; dirty = true;
                }
                if (dirty) PrefabUtility.SaveAsPrefabAsset(root, path);
                PrefabUtility.UnloadPrefabContents(root);
            }
        }

        // ---------- Yard restoration kit (bench, awning, pavilion) ----------

        private static void BuildRestorationKit()
        {
            Pair("Bench", BenchRestored, BenchDamaged, Box(-.79f, 0f, -.27f, .79f, .853f, .24f), Box(-.79f, 0f, -.27f, .77f, .857f, .273f));
            Pair("Awning", AwningRestored, AwningDamaged, Box(-1.125f, 0f, -1.14f, 1.125f, 2.3f, 1.14f), Box(-1.1f, 0f, -1.203f, 1.299f, 2.22f, 1.1f));
            Pair("Pavilion", PavilionRestored, PavilionDamaged, Box(-1.34f, 0f, -1.27f, 1.34f, 3.38f, 1.27f), Box(-1.32f, -.057f, -1.27f, 1.32f, 3.355f, 1.27f));
        }

        private static void Pair(string name, Action<Comp> restored, Action<Comp> damaged, Bounds rb, Bounds db)
        {
            var r = new Comp(); restored(r); var rl = new List<MeshData> { r.All() }; FitFootprint(rl, rb); Write($"{Resto}/Meshes/Mesh_{name}_Restored.asset", rl[0]);
            var d = new Comp(); damaged(d); var dl = new List<MeshData> { d.All() }; FitFootprint(dl, db); Write($"{Resto}/Meshes/Mesh_{name}_Damaged.asset", dl[0]);
            Report.Add($"{name}: restored {rl[0].Triangles} tris, damaged {dl[0].Triangles} tris");
        }

        private static void BenchRestored(Comp c)
        {
            foreach (float x in new[] { -.66f, .66f })
                c.B(x, .22f, -.12f, .08f, .44f, .08f, Sw.Teal).B(x, .22f, .12f, .08f, .44f, .08f, Sw.Teal).B(x, .44f, 0, .08f, .06f, .42f, Sw.Teal).B(x, .66f, .2f, .07f, .46f, .07f, Sw.Teal, 0, -12f, 0).B(x, .62f, -.04f, .07f, .05f, .34f, Sw.Teal);
            foreach (float z in new[] { -.16f, -.03f, .1f }) c.B(0, .48f, z, 1.56f, .05f, .12f, Sw.Wood);
            c.B(0, .63f, .21f, 1.56f, .1f, .04f, Sw.Wood, 0, -12f, 0).B(0, .8f, .245f, 1.56f, .1f, .04f, Sw.Orange, 0, -12f, 0);
        }

        private static void BenchDamaged(Comp c)
        {
            c.B(-.66f, .22f, -.12f, .08f, .44f, .08f, Sw.Charcoal).B(-.66f, .22f, .12f, .08f, .44f, .08f, Sw.Charcoal).B(.5f, .05f, .05f, .08f, .44f, .44f, Sw.Charcoal, 20f, 0, 90f);
            c.B(-.1f, .28f, -.05f, 1.5f, .05f, .12f, Sw.DarkWood, 5f, 0, -18f).B(.25f, .03f, -.2f, 1.1f, .05f, .12f, Sw.DarkWood, -14f).M("SV", "resource-planks", -.45f, 0, .15f, 75f, 1.4f);
            c.B(-.15f, .55f, .2f, 1.4f, .1f, .04f, Sw.DarkWood, 4f, -35f, 8f);
        }

        private static void AwningRestored(Comp c)
        {
            c.M("FT", "stall-green", 0, 0, 0, 180f, 2.25f);
            for (int i = 0; i < 3; i++) c.B(-.55f + i * .55f, .92f, -.35f, .42f, .14f, .32f, i == 0 ? Sw.Red : i == 1 ? Sw.Gold : Sw.Leaf);
            c.M("SV", "box", -.85f, 0, -.85f, 20f, 1.6f).M("SV", "box", .85f, 0, -.85f, -15f, 1.5f);
        }

        private static void AwningDamaged(Comp c)
        {
            c.M("FT", "stall", .1f, 0, .05f, 15f, 2.1f, 0, 8f).B(-.6f, .9f, .6f, .1f, 1.8f, .1f, Sw.DarkWood, 0, 0, 22f).B(.75f, .5f, -.7f, .1f, 1.3f, .1f, Sw.DarkWood, 30f, 60f, 0);
            c.B(.3f, .06f, -.55f, 1.1f, .03f, .8f, Sw.Teal, 18f, 3f, 0).B(-.55f, .05f, .2f, .7f, .03f, .5f, Sw.Teal, -30f).M("SV", "box-open", .8f, 0, .7f, 40f, 1.8f, 0, 70f).M("SV", "resource-planks", -.7f, 0, -.6f, 20f, 1.8f);
        }

        private static void PavilionRestored(Comp c)
        {
            c.B(0, .1f, 0, 2.6f, .2f, 2.5f, Sw.Stone).B(0, .21f, 0, 2.4f, .02f, 2.3f, Sw.Cream);
            foreach (float x in new[] { -1.12f, 1.12f }) foreach (float z in new[] { -1.05f, 1.05f }) c.M("FT", "pillar-wood", x, .2f, z, 0, 2.6f);
            foreach (float z in new[] { -1.05f, 1.05f }) c.B(0, 2.78f, z, 2.45f, .14f, .14f, Sw.DarkWood);
            foreach (float x in new[] { -1.12f, 1.12f }) c.B(x, 2.78f, 0, .14f, .14f, 2.3f, Sw.DarkWood);
            c.M("FT", "roof-point", 0, 2.85f, 0, 0, 2.6f).C(0, 4.15f, 0, .06f, 0f, .32f, Sw.Gold, 6);
            foreach (float x in new[] { -.95f, .95f }) c.B(x, .32f, .1f, .34f, .24f, 1.2f, Sw.DarkWood).M("KK", "bush", x, .44f, -.25f, 0, 1.5f).M("KK", "bush", x, .44f, .45f, 50f, 1.4f);
            c.M("FT", "stall-bench", 0, .22f, .7f, 90f, 2.1f);
        }

        private static void PavilionDamaged(Comp c)
        {
            c.B(0, .1f, 0, 2.6f, .2f, 2.5f, Sw.Stone).M("FT", "pillar-wood", -1.12f, .2f, -1.05f, 0, 2.6f).M("FT", "pillar-wood", 1.12f, .2f, 1.05f, 0, 1.3f, 0, 7f).M("FT", "pillar-wood", .4f, .28f, -.9f, 70f, 2.4f, 0, 90f);
            c.M("FT", "roof-point", -.3f, .6f, .4f, 15f, 2.2f, 26f, 0).B(.75f, .3f, .1f, 2.2f, .14f, .14f, Sw.DarkWood, 40f, 0, 6f).M("SV", "rock-a", .9f, .2f, -.6f, 30f, 1.3f).M("SV", "rock-b", -.8f, .2f, .8f, 0, 1f);
        }

        // ---------- Yard kit props ----------

        private static void BuildYardKit()
        {
            YardMesh("FenceModule", c => RailFence(c, 2.34f, 1.24f), Box(-1.17f, 0f, -.12f, 1.17f, 1.32f, .13f), true);
            YardMesh("PavingSlab", c => c.B(0, .015f, 0, 1.58f, .03f, 1.58f, Sw.Stone).B(0, .035f, 0, 1.3f, .02f, 1.3f, Sw.Cream).B(0, .05f, 0, .5f, .02f, .5f, Sw.Teal, 45f).B(0, .055f, 0, .22f, .02f, .22f, Sw.Gold, 45f), Box(-.79f, 0f, -.79f, .79f, .115f, .79f), false);
            YardMesh("Shrub", c => c.M("KK", "bush", -.35f, 0, .1f, 0, 2.6f).M("KK", "bush", .3f, 0, .2f, 60f, 2.4f).M("KK", "bush", 0, 0, -.3f, 120f, 2.5f), Box(-.64f, .02f, -.6f, .6f, .98f, .6f), false);
            YardMesh("Planter", c => c.M("SB", "planter", 0, 0, 0, 0, 3.5f), Box(-.71f, 0f, -.5f, .71f, .85f, .5f), false);
            YardMesh("SmallTree", c => c.M("FT", "tree", 0, 0, 0, 0, 1.4f), Box(-.8f, .017f, -.8f, .8f, 3.35f, .8f), false);
            YardMesh("TimberBin", TimberBin, Box(-.78f, 0f, -.5f, .78f, .8f, .5f), false);
            YardMesh("MetalBin", MetalBin, Box(-.79f, 0f, -.64f, .79f, .9f, .64f), false);
            YardMesh("ToolRack", ToolRack, Box(-.75f, .004f, -.455f, .75f, 1.63f, .455f), false);
            YardMesh("WallModule", c => c.M("FT", "wall", 0, 0, 0, 90f, 2.3f).B(0, 2.33f, 1.03f, 2.4f, .08f, .3f, Sw.Cream), Box(-1.2f, 0f, -.23f, 1.27f, 2.06f, .23f), true);
            YardMesh("GateDressing", Gate, Box(-1.4f, 0f, -.25f, 1.4f, 2.36f, .25f), false);
        }

        private static void YardMesh(string name, Action<Comp> design, Bounds target, bool exact)
        {
            var c = new Comp(); design(c); var list = new List<MeshData> { c.All() };
            if (exact) FitExact(list, target); else FitUniform(list, target);
            Write($"{YardDir}/Meshes/Mesh_YardKit_{name}.asset", list[0]);
            Report.Add($"YardKit {name}: {list[0].Triangles} tris");
        }

        private static void TimberBin(Comp c)
        {
            c.B(0, .05f, 0, 1.56f, .1f, 1f, Sw.DarkWood).B(0, .32f, .48f, 1.56f, .46f, .05f, Sw.Wood).B(0, .32f, -.48f, 1.56f, .46f, .05f, Sw.Wood).B(.76f, .32f, 0, .05f, .46f, 1f, Sw.Wood).B(-.76f, .32f, 0, .05f, .46f, 1f, Sw.Wood);
            c.M("SV", "resource-planks", -.35f, .4f, 0, 90f, 2.1f).M("SV", "resource-planks", .3f, .42f, .05f, 84f, 2f).M("SV", "tree-log-small", .1f, .58f, -.15f, 90f, 1.6f);
        }

        private static void MetalBin(Comp c)
        {
            c.B(0, .32f, 0, 1.58f, .56f, 1.28f, Sw.Orange).B(0, .62f, 0, 1.62f, .06f, 1.32f, Sw.Charcoal).B(0, .06f, 0, 1.5f, .12f, 1.2f, Sw.Charcoal);
            c.B(-.3f, .62f, .1f, .62f, .5f, .04f, Sw.Metal, 10f, -35f, 0).B(.35f, .64f, -.15f, .3f, .55f, .04f, Sw.Stone, 70f, 25f, 0).B(.05f, .66f, -.32f, .5f, .04f, .4f, Sw.Teal, -20f, 12f, 0).C(.15f, .7f, .25f, .07f, .07f, 1.1f, Sw.Metal, 6, 0, 80f, 20f);
        }

        private static void ToolRack(Comp c)
        {
            c.B(0, .95f, 0, 1.4f, 1.1f, .08f, Sw.DarkWood).B(-.68f, .8f, 0, .1f, 1.6f, .1f, Sw.Wood).B(.68f, .8f, 0, .1f, 1.6f, .1f, Sw.Wood).B(-.68f, .05f, 0, .12f, .1f, .8f, Sw.Wood).B(.68f, .05f, 0, .12f, .1f, .8f, Sw.Wood);
            c.M("SV", "tool-hammer", -.42f, .75f, -.06f, 0, 4.2f).B(-.1f, .95f, -.07f, .05f, .8f, .04f, Sw.Wood).B(-.1f, .5f, -.07f, .2f, .26f, .03f, Sw.Metal).M("SV", "tool-axe", .2f, .7f, -.06f, 0, 3.6f).M("SV", "tool-pickaxe", .46f, .7f, -.06f, 0, 3.2f);
            c.B(0, 1.55f, -.05f, 1.5f, .08f, .3f, Sw.Red);
        }

        private static void Gate(Comp c)
        {
            foreach (float x in new[] { -1.25f, 1.25f }) c.B(x, 1.1f, 0, .34f, 2.2f, .34f, Sw.Stone).B(x, .1f, 0, .44f, .2f, .44f, Sw.Metal).B(x, 2.24f, 0, .42f, .1f, .42f, Sw.Cream);
            c.B(0, 2.3f, 0, 2.8f, .2f, .32f, Sw.DarkWood).B(0, 2.02f, -.04f, 1.7f, .34f, .08f, Sw.Teal).B(0, 2.02f, -.09f, 1.4f, .14f, .02f, Sw.Cream);
            c.M("FT", "banner-green", -.75f, .9f, 0, 0, 1.2f).M("FT", "banner-red", 1.75f, .9f, 0, 0, 1.2f);
        }

        // ---------- Resources (pickups and cart stack) ----------

        private static void BuildResourceKit()
        {
            var wood = new Comp(); wood.M("SV", "resource-planks", 0, 0, 0, 0, 1.1f).M("SV", "resource-planks", .02f, .095f, 0, 6f, 1.05f);
            var w = new List<MeshData> { wood.All() }; FitExact(w, Box(-.222f, -.124f, -.34f, .222f, .124f, .34f)); Write($"{ResDir}/Meshes/Mesh_WoodResource.asset", w[0]);
            var metal = new Comp();
            metal.B(-.075f, 0, 0, .14f, .1f, .66f, Sw.Metal).B(.075f, 0, 0, .14f, .1f, .66f, Sw.Metal).B(0, .1f, 0, .14f, .1f, .66f, Sw.Metal)
                 .B(-.075f, .052f, 0, .1f, .006f, .62f, Sw.Cream).B(.075f, .052f, 0, .1f, .006f, .62f, Sw.Cream).B(0, .152f, 0, .1f, .006f, .62f, Sw.Cream)
                 .B(0, .055f, .2f, .32f, .17f, .05f, Sw.Teal).B(0, .055f, -.2f, .32f, .17f, .05f, Sw.Teal);
            var m = new List<MeshData> { metal.All() }; FitExact(m, Box(-.222f, -.124f, -.34f, .222f, .126f, .34f)); Write($"{ResDir}/Meshes/Mesh_MetalResource.asset", m[0]);
            Report.Add($"Resources: wood {w[0].Triangles}, metal {m[0].Triangles} tris");
        }

        // ---------- Cart (authored in place: grips at (+-0.17, 0.88, -0.40), bed floor 0.36, wheel axles at y 0.18) ----------

        private static void BuildCartKit()
        {
            var c = new Comp();
            foreach (float x in new[] { -.42f, .42f }) c.B(x, .24f, .27f, .06f, .08f, 1.22f, Sw.Charcoal);
            foreach (float z in new[] { -.25f, .75f }) c.C(.57f, .18f, z, .025f, .025f, 1.14f, Sw.Metal, 8, 0, 90f);
            c.B(0, .29f, .27f, 1.02f, .04f, 1.22f, Sw.DarkWood).MS("FT", "planks", new Vector3(0, .3f, .27f), Vector3.zero, new Vector3(1f, 1f, 1.2f));
            foreach (float x in new[] { -.505f, .505f }) c.B(x, .47f, .27f, .04f, .24f, 1.22f, Sw.Teal).B(x, .6f, .27f, .06f, .03f, 1.24f, Sw.Gold);
            c.B(0, .47f, .875f, 1.05f, .24f, .04f, Sw.Teal).B(0, .6f, .875f, 1.07f, .03f, .06f, Sw.Gold).B(0, .41f, -.335f, 1.05f, .12f, .04f, Sw.Teal);
            c.B(0, .3f, .93f, .9f, .1f, .06f, Sw.Orange);
            foreach (float x in new[] { -.36f, .36f }) c.B(x, .65f, -.37f, .045f, .5f, .045f, Sw.Charcoal, 0, -7f, 0);
            c.C(.38f, .88f, -.4f, .028f, .028f, .76f, Sw.Charcoal, 8, 0, 90f).C(.24f, .88f, -.4f, .036f, .036f, .14f, Sw.Red, 8, 0, 90f).C(-.1f, .88f, -.4f, .036f, .036f, .14f, Sw.Red, 8, 0, 90f);
            c.B(-.49f, .85f, .86f, .02f, .6f, .02f, Sw.Charcoal).B(-.42f, 1.07f, .86f, .14f, .1f, .01f, Sw.Orange);
            var body = c.All();
            Write(Art + "/CartKit/Meshes/Mesh_Cart_Body.asset", body);
            var wheel = new Comp(); wheel.M("FT", "wheel", 0, 0, 0, 0, 1f);
            var w = new List<MeshData> { wheel.All() };
            FitExact(w, Box(-.075f, -.18f, -.18f, .078f, .18f, .18f));
            Write(Art + "/CartKit/Meshes/Mesh_Cart_Wheel.asset", w[0]);
            Report.Add($"Cart: body {body.Triangles}, wheel {w[0].Triangles} tris");
        }

        // ---------- Runtime art: pads, coins, gate dressing, ground materials ----------

        private static WorldArt BuildRuntimeArt(Material atlas)
        {
            var art = AssetDatabase.LoadAssetAtPath<WorldArt>(ArtAssetPath);
            if (art == null) { art = ScriptableObject.CreateInstance<WorldArt>(); AssetDatabase.CreateAsset(art, ArtAssetPath); }
            art.atlas = atlas; art.grassTile = 4f; art.pathTile = 3f;
            art.grass = SurfaceMaterial("MAT_Ground_Grass", ConfigureTiling(Root + "/Textures/T_Grass.png", false), Color.white, false);
            art.path = SurfaceMaterial("MAT_Ground_Path", ConfigureTiling(Root + "/Textures/T_Path.png", false), Color.white, false, .12f);
            art.gold = ColorMaterial("MAT_Gold", new Color(1f, .76f, .2f), .55f, .72f);
            art.padSquare = SaveMesh("Mesh_PadSquare", PadData(.13f, 5, -.5f, .5f, .04f));
            art.padRound = SaveMesh("Mesh_PadRound", PadData(.5f, 8, -1f, 1f, .035f));
            var coin = new MeshData();
            var coinModel = Load<GameObject>("Assets/ThirdParty/Quaternius_FantasyPropsMegaKit/Models/Coin_Pile.fbx");
            foreach (var mf in coinModel.GetComponentsInChildren<MeshFilter>(true)) coin.AddSource(mf.sharedMesh, mf.transform.localToWorldMatrix, new Rect(0, 0, 1, 1));
            Used.Add("Quaternius_FantasyPropsMegaKit/Models/Coin_Pile.fbx");
            art.coinPile = SaveMesh("Mesh_CoinPile", coin);
            var gate = new Comp();
            foreach (float z in new[] { -2f, 0f, 2f }) gate.M("RD", "construction-barrier", -.12f, 0, z, 0, 5.2f);
            foreach (float z in new[] { -2.9f, -1f, 1f, 2.9f }) gate.M("RD", "construction-cone", .75f, 0, z, z * 20f, 6f);
            gate.M("RD", "construction-light", -.12f, 0, -3.1f, 0, 5f).M("RD", "construction-light", -.12f, 0, 3.1f, 0, 5f);
            art.gateBarrier = SaveMesh("Mesh_GateBarrier", gate.All());
            return art;
        }

        private static Mesh SaveMesh(string name, MeshData data)
        {
            string path = $"{Root}/Meshes/{name}.asset";
            Write(path, data);
            return AssetDatabase.LoadAssetAtPath<Mesh>(path);
        }

        /// <summary>Rounded slab in primitive unit space: footprint half-size .5, wall then bevel up to the top.</summary>
        private static MeshData PadData(float radius, int segments, float yMin, float yMax, float inset)
        {
            var outer = RoundedOutline(.5f, radius, segments);
            var inner = RoundedOutline(.5f - inset, Mathf.Max(.001f, radius - inset), segments);
            float yWall = yMin + (yMax - yMin) * .55f;
            var d = new MeshData(); var uv = SwatchUv(Sw.Cream);
            int n = outer.Count;
            for (int i = 0; i < n; i++)
            {
                int j = (i + 1) % n;
                Vector3 o0 = outer[i], o1 = outer[j], i0 = inner[i], i1 = inner[j];
                Vector3 side0 = new Vector3(o0.x, 0, o0.z).normalized, side1 = new Vector3(o1.x, 0, o1.z).normalized;
                Quad(d, new Vector3(o0.x, yMin, o0.z), new Vector3(o1.x, yMin, o1.z), new Vector3(o1.x, yWall, o1.z), new Vector3(o0.x, yWall, o0.z), side0, side1, uv);
                Vector3 b0 = (side0 + Vector3.up * 1.6f).normalized, b1 = (side1 + Vector3.up * 1.6f).normalized;
                Quad(d, new Vector3(o0.x, yWall, o0.z), new Vector3(o1.x, yWall, o1.z), new Vector3(i1.x, yMax, i1.z), new Vector3(i0.x, yMax, i0.z), b0, b1, uv);
                int c = d.P.Count;
                d.P.Add(new Vector3(0, yMax, 0)); d.P.Add(new Vector3(i0.x, yMax, i0.z)); d.P.Add(new Vector3(i1.x, yMax, i1.z));
                for (int k = 0; k < 3; k++) { d.N.Add(Vector3.up); d.U.Add(uv); }
                d.T.AddRange(new[] { c, c + 1, c + 2 });
            }
            FixWinding(d);
            return d;
        }

        private static void Quad(MeshData d, Vector3 a, Vector3 b, Vector3 c2, Vector3 e, Vector3 na, Vector3 nb, Vector2 uv)
        {
            int o = d.P.Count;
            d.P.Add(a); d.P.Add(b); d.P.Add(c2); d.P.Add(e);
            d.N.Add(na); d.N.Add(nb); d.N.Add(nb); d.N.Add(na);
            for (int k = 0; k < 4; k++) d.U.Add(uv);
            d.T.AddRange(new[] { o, o + 1, o + 2, o, o + 2, o + 3 });
        }

        private static List<Vector3> RoundedOutline(float half, float radius, int segments)
        {
            var pts = new List<Vector3>();
            float inner = half - radius;
            Vector2[] centres = { new Vector2(inner, inner), new Vector2(-inner, inner), new Vector2(-inner, -inner), new Vector2(inner, -inner) };
            for (int corner = 0; corner < 4; corner++)
                for (int s = 0; s <= segments; s++)
                {
                    float a = (corner * 90f + s * 90f / segments) * Mathf.Deg2Rad;
                    pts.Add(new Vector3(centres[corner].x + Mathf.Cos(a) * radius, 0, centres[corner].y + Mathf.Sin(a) * radius));
                }
            return pts;
        }
    }
}
