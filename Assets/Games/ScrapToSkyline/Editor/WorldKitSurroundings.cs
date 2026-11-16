using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using Random = System.Random;

namespace Games.ScrapToSkyline.Editor
{
    /// <summary>
    /// Background ring around the play area (x -9..63, z -11..11). The 50 degree portrait camera only ever sees about
    /// 14 m past the north fence, 5 m past the south/west edges and 5 m past the east edge, so the dressing lives there.
    /// Everything is baked into a few static atlas meshes (one draw call per band) with no colliders.
    /// </summary>
    public static partial class WorldKitBuilder
    {
        private const float PlayMinX = -9f, PlayMaxX = 63f;

        private static GameObject BuildSurroundings(Material atlas)
        {
            var rnd = new Random(20261116);
            var north = new Comp(); var south = new Comp(); var west = new Comp(); var east = new Comp(); var details = new Comp();

            // North: hedge, tree belt, sidewalk, street with parked cars, building fronts.
            for (float x = PlayMinX - 2.2f; x < PlayMaxX + 6f; x += 2.2f) north.M("FT", "hedge-large", x, 0, 11.35f, 90f, 2.2f);
            for (float x = -16f; x < 72f; x += 3.1f + (float)rnd.NextDouble() * 1.2f) Tree(north, rnd, x, 13.4f + (float)rnd.NextDouble() * 2.2f);
            for (float x = -14f; x < 70f; x += 4.6f) north.M("KK", "bush", x + (float)rnd.NextDouble(), 0, 12.9f, (float)rnd.NextDouble() * 360f, 3.6f);
            north.B(27f, .06f, 16.85f, 120f, .12f, 1.1f, Sw.Stone).B(27f, .08f, 17.43f, 120f, .16f, .14f, Sw.Cream).B(27f, .02f, 19.45f, 120f, .04f, 4.1f, Sw.Charcoal).B(27f, .06f, 22f, 120f, .12f, 1f, Sw.Stone);
            for (float x = -32f; x < 86f; x += 3.6f) north.B(x, .045f, 19.45f, 1.5f, .01f, .16f, Sw.Cream);
            for (float x = -10f; x < 72f; x += 9.5f) north.M("KK", "streetlight", x, .12f, 16.7f, -90f, 5f);
            string[] cars = { "car_sedan", "car_taxi", "car_hatchback", "car_stationwagon" };
            for (int i = 0; i < 7; i++) { float x = -6f + i * 11.3f + (float)rnd.NextDouble() * 3f; bool lane = i % 2 == 0; north.M("KK", cars[i % cars.Length], x, .04f, lane ? 18.5f : 20.4f, lane ? 90f : -90f, 4.6f); }
            string[] blocks = { "building_A", "building_B", "building_C", "building_D", "building_E", "building_F", "building_G", "building_H" };
            for (int i = 0; i < 11; i++) north.M("KK", blocks[(i * 5 + 3) % blocks.Length], -20f + i * 10.4f, 0, 27.6f, KayKitFrontYaw, 5f);

            // South: low hedge, sidewalk with lamps and benches, tree tops along the bottom edge.
            for (float x = PlayMinX - 2.2f; x < PlayMaxX + 4f; x += 2.2f) south.M("FT", "hedge", x, 0, -11.05f, -90f, 2.2f);
            south.B(27f, .06f, -13.05f, 90f, .12f, 1.3f, Sw.Stone).B(27f, .08f, -12.36f, 90f, .16f, .12f, Sw.Cream);
            for (float x = -6f; x < 66f; x += 9f) { south.M("KK", "streetlight", x, .12f, -12.75f, 90f, 4.6f); south.M("KK", "bench", x + 4.5f, .12f, -13.3f, 0, 5f); }
            for (float x = -14f; x < 70f; x += 3.6f + (float)rnd.NextDouble() * 1.4f) Tree(south, rnd, x, -15.4f - (float)rnd.NextDouble() * 2f);

            // West: scrap yard beyond the fence (containers, tank, crates, water tower).
            west.M("IN", "shipping-container-a", -11.6f, 0, -6.4f, 0, 6f).M("IN", "shipping-container-b", -12f, 0, -1.2f, 4f, 6f).M("IN", "shipping-container-a", -11.9f, 2.1f, -1.4f, -6f, 6f);
            west.M("IN", "detail-tank", -13.2f, 0, 5.2f, 90f, 5f).M("IN", "water-tower", -15.5f, 0, 9.5f, 0, 4f).M("IN", "shipping-container-b", -14.6f, 0, -9.6f, 90f, 6f);
            for (int i = 0; i < 6; i++) west.M("SV", i % 2 == 0 ? "box-large" : "box", -10.4f - (float)rnd.NextDouble() * .8f, 0, -9f + i * 3.4f, (float)rnd.NextDouble() * 90f, 4f);
            west.M("SV", "barrel", -10.6f, 0, 1.6f, 0, 3.6f).M("SV", "barrel", -10.3f, 0, 2.5f, 0, 3.6f).M("SV", "metal-panel", -10.8f, 0, 7.6f, 70f, 3f);
            for (float z = -10f; z < 12f; z += 4.5f) Tree(west, rnd, -17f - (float)rnd.NextDouble() * 2f, z);

            // East (behind Skyline Tower): hedge, trees and a building edge.
            for (float z = -11f; z < 12f; z += 2.2f) east.M("FT", "hedge-large", PlayMaxX + 1.35f, 0, z, 0, 2.2f);
            for (float z = -10f; z < 12f; z += 3.3f) Tree(east, rnd, PlayMaxX + 3f + (float)rnd.NextDouble() * 1.5f, z);
            east.M("KK", "building_C", PlayMaxX + 11f, 0, -6f, KayKitFrontYaw + 90f, 5f).M("KK", "building_F", PlayMaxX + 11f, 0, 5f, KayKitFrontYaw + 90f, 5f);

            // Inside the play area: grass tufts and pebbles along the fences (visual only, nothing blocks movement).
            foreach (float zone in new[] { 0f, 18f, 36f, 54f })
            {
                for (float x = zone - 8.4f; x < zone + 8.5f; x += 2.4f + (float)rnd.NextDouble())
                {
                    details.M("SV", rnd.NextDouble() < .5 ? "grass" : "grass-large", x, 0, 10.05f, (float)rnd.NextDouble() * 360f, 3.2f);
                    details.M("SV", rnd.NextDouble() < .5 ? "grass" : "grass-large", x + 1.1f, 0, -10.05f, (float)rnd.NextDouble() * 360f, 3.2f);
                }
                details.M("SV", "rock-a", zone - 8f, 0, 9.6f, 40f, 1.8f).M("SV", "rock-b", zone + 8f, 0, -9.7f, 10f, 1.6f);
            }

            var meadow = new MeshData(); var muv = new List<Vector2>();
            var floorCorners = new[] { new Vector3(-70f, -.06f, -60f), new Vector3(140f, -.06f, -60f), new Vector3(140f, -.06f, 70f), new Vector3(-70f, -.06f, 70f) };
            foreach (var p in floorCorners) { meadow.P.Add(p); meadow.N.Add(Vector3.up); meadow.U.Add(new Vector2(p.x, p.z) / 6f); }
            meadow.T.AddRange(new[] { 0, 2, 1, 0, 3, 2 });

            var dirt = Decals(rnd, DirtSpots(rnd), 1.6f, 3.2f);
            var cracks = Decals(rnd, CrackSpots(rnd), 1.2f, 2.2f);

            var meadowMat = SurfaceMaterial("MAT_Ground_Meadow", ConfigureTiling(Root + "/Textures/T_Grass.png", false), new Color(.84f, .9f, .74f), false);
            var dirtMat = SurfaceMaterial("MAT_Decal_Dirt", ConfigureTiling(Root + "/Textures/T_Decal_Dirt.png", true), Color.white, true);
            var crackMat = SurfaceMaterial("MAT_Decal_Cracks", ConfigureTiling(Root + "/Textures/T_Decal_Cracks.png", true), Color.white, true);

            var root = new GameObject("WorldSurroundings");
            Part(root, "Meadow", meadow, meadowMat, ShadowCastingMode.Off);
            Part(root, "North", north.All(), atlas, ShadowCastingMode.On);
            Part(root, "South", south.All(), atlas, ShadowCastingMode.On);
            Part(root, "West", west.All(), atlas, ShadowCastingMode.On);
            Part(root, "East", east.All(), atlas, ShadowCastingMode.On);
            Part(root, "Details", details.All(), atlas, ShadowCastingMode.Off);
            Part(root, "DirtDecals", dirt, dirtMat, ShadowCastingMode.Off);
            Part(root, "CrackDecals", cracks, crackMat, ShadowCastingMode.Off);
            var prefab = PrefabUtility.SaveAsPrefabAsset(root, SurroundPrefab);
            Object.DestroyImmediate(root);
            Report.Add($"Surroundings tris: north {north.All().Triangles}, south {south.All().Triangles}, west {west.All().Triangles}, east {east.All().Triangles}, details {details.All().Triangles}");
            return prefab;
        }

        private static void Tree(Comp c, Random rnd, float x, float z)
        {
            double roll = rnd.NextDouble();
            float yaw = (float)rnd.NextDouble() * 360f;
            if (roll < .22) c.M("SV", rnd.NextDouble() < .5 ? "tree-autumn" : "tree-autumn-tall", x, 0, z, yaw, 3.4f + (float)rnd.NextDouble() * .8f);
            else if (roll < .4) c.M("FT", "tree-high-round", x, 0, z, yaw, 1.5f + (float)rnd.NextDouble() * .4f);
            else if (roll < .55) c.M("FT", "tree-high", x, 0, z, yaw, 1.4f + (float)rnd.NextDouble() * .3f);
            else c.M("FT", "tree", x, 0, z, yaw, 1.5f + (float)rnd.NextDouble() * .5f);
        }

        private static List<Vector3> DirtSpots(Random rnd)
        {
            var spots = new List<Vector3> { new Vector3(-7f, .012f, -3.6f), new Vector3(6.8f, .012f, 2.2f), new Vector3(-3.6f, .012f, 9.1f), new Vector3(7.4f, .012f, -9.2f) };
            foreach (float cx in new[] { 18f, 36f, 54f })
                foreach (var o in new[] { new Vector2(-7.4f, -3.4f), new Vector2(7.3f, 3.2f), new Vector2(-6.6f, 9.3f), new Vector2(6.9f, -9.4f), new Vector2(-2.7f, -10f), new Vector2(3f, 9.9f) })
                    spots.Add(new Vector3(cx + o.x + (float)(rnd.NextDouble() - .5), -.022f, o.y + (float)(rnd.NextDouble() - .5) * .4f));
            return spots;
        }

        private static List<Vector3> CrackSpots(Random rnd)
        {
            var spots = new List<Vector3> { new Vector3(-.6f, .014f, -4.6f), new Vector3(.8f, .014f, 2.4f), new Vector3(-4.8f, .014f, -7.4f) };
            foreach (float cx in new[] { 18f, 36f, 54f })
                foreach (var o in new[] { new Vector2(-5.2f, .9f), new Vector2(5.6f, -1f), new Vector2(.7f, 7.6f), new Vector2(-.5f, -6.8f) })
                    spots.Add(new Vector3(cx + o.x, .012f, o.y));
            return spots;
        }

        private static MeshData Decals(Random rnd, List<Vector3> spots, float minSize, float maxSize)
        {
            var d = new MeshData();
            foreach (var s in spots)
            {
                float size = minSize + (float)rnd.NextDouble() * (maxSize - minSize), a = (float)rnd.NextDouble() * Mathf.PI * 2f;
                Vector3 u = new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a)) * size * .5f, v = new Vector3(-u.z, 0, u.x);
                int o = d.P.Count;
                foreach (var p in new[] { s - u - v, s + u - v, s + u + v, s - u + v }) { d.P.Add(p); d.N.Add(Vector3.up); }
                d.U.Add(new Vector2(0, 0)); d.U.Add(new Vector2(1, 0)); d.U.Add(new Vector2(1, 1)); d.U.Add(new Vector2(0, 1));
                d.T.AddRange(new[] { o, o + 2, o + 1, o, o + 3, o + 2 });
            }
            FixWinding(d);
            return d;
        }

        private static void Part(GameObject root, string name, MeshData data, Material material, ShadowCastingMode shadows)
        {
            var go = new GameObject(name, typeof(MeshFilter), typeof(MeshRenderer));
            go.transform.SetParent(root.transform, false);
            go.isStatic = true;
            go.GetComponent<MeshFilter>().sharedMesh = SaveMesh("Mesh_Surround_" + name, data);
            var r = go.GetComponent<MeshRenderer>();
            r.sharedMaterial = material; r.shadowCastingMode = shadows; r.receiveShadows = true;
        }

        // ---------- Previews (Logs/visual/kit_*.png) ----------

        private static void RenderPreviews()
        {
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var sun = new GameObject("Preview sun").AddComponent<Light>();
            sun.type = LightType.Directional; sun.transform.rotation = Quaternion.Euler(48f, -38f, 0f); sun.intensity = 1.45f; sun.color = new Color(1f, .92f, .78f); sun.shadows = LightShadows.Soft;
            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = new Color(.66f, .75f, .9f); RenderSettings.ambientEquatorColor = new Color(.8f, .72f, .6f); RenderSettings.ambientGroundColor = new Color(.4f, .35f, .28f);
            var floor = GameObject.CreatePrimitive(PrimitiveType.Plane); floor.transform.localScale = new Vector3(20, 1, 6); floor.transform.position = new Vector3(20, -.001f, 0);
            floor.GetComponent<Renderer>().sharedMaterial = AssetDatabase.LoadAssetAtPath<Material>(Root + "/Materials/MAT_Ground_Grass.mat");

            string[] sites = { "Kiosk", "StreetLamp", "WorkbenchShed", "NoticeBoard", "Fence", "Bridge", "Fountain", "GardenBed", "Gazebo", "ParkBench" };
            var spawned = new List<GameObject>();
            for (int i = 0; i < sites.Length; i++)
            {
                spawned.Add(Spawn($"{Art}/ZoneKit/Prefabs/{sites[i]}_Restored.prefab", new Vector3(i * 4.2f, 0, -2.2f)));
                spawned.Add(Spawn($"{Art}/ZoneKit/Prefabs/{sites[i]}_Broken.prefab", new Vector3(i * 4.2f, 0, 2.6f)));
            }
            Shoot(new Vector3(18.9f, 0, .2f), 2400, 1000, 24f, "Logs/visual/kit_sites.png");
            foreach (var g in spawned) Object.DestroyImmediate(g);
            spawned.Clear();

            string[] yard = { "Bench_Restored", "Bench_Damaged", "Awning_Restored", "Awning_Damaged", "Pavilion_Restored", "Pavilion_Damaged" };
            for (int i = 0; i < yard.Length; i++) spawned.Add(Spawn($"{Art}/RestorationKit/Prefabs/{yard[i]}.prefab", new Vector3(i * 3.6f, 0, -2.4f)));
            string[] props = { "FenceModule", "PavingSlab", "Shrub", "Planter", "SmallTree", "TimberBin", "MetalBin", "ToolRack", "WallModule", "GateDressing" };
            for (int i = 0; i < props.Length; i++) spawned.Add(Spawn($"{Art}/YardKit/Prefabs/Prefab_YardKit_{props[i]}.prefab", new Vector3(i * 3.4f, 0, 2.6f)));
            spawned.Add(Spawn("Assets/Games/ScrapToSkyline/Content/Prefabs/ResourcePickups/WoodPickup.prefab", new Vector3(23f, .25f, -2.6f)));
            spawned.Add(Spawn("Assets/Games/ScrapToSkyline/Content/Prefabs/ResourcePickups/MetalPickup.prefab", new Vector3(24.2f, .25f, -2.6f)));
            var art = AssetDatabase.LoadAssetAtPath<Gameplay.WorldArt>(ArtAssetPath);
            spawned.Add(MeshObject(art.coinPile, art.gold, new Vector3(26f, 0, -2.6f), Vector3.one * 5f, 0));
            spawned.Add(MeshObject(art.gateBarrier, art.atlas, new Vector3(30f, 0, -1f), Vector3.one, 0));
            spawned.Add(MeshObject(art.padSquare, art.gold, new Vector3(34f, .045f, -2.4f), new Vector3(2.6f, .09f, 2.6f), 0));
            Shoot(new Vector3(16f, 0, 2f), 2400, 1200, 26f, "Logs/visual/kit_yard.png");
            foreach (var g in spawned) Object.DestroyImmediate(g);
            spawned.Clear();
            // Orientation probe: KayKit block and Kenney stall at yaw 0/90/180/270 (left to right).
            var block = ToMesh(Model("KK", "building_A")); var stall = ToMesh(Model("FT", "stall-red")); var light = ToMesh(Model("KK", "streetlight"));
            for (int k = 0; k < 4; k++)
            {
                spawned.Add(MeshObject(block, art.atlas, new Vector3(k * 12f, 0, 2f), Vector3.one * 5f, k * 90f));
                spawned.Add(MeshObject(stall, art.atlas, new Vector3(k * 12f + 5f, 0, -6f), Vector3.one * 2.2f, k * 90f));
                spawned.Add(MeshObject(light, art.atlas, new Vector3(k * 12f - 4f, 0, -6f), Vector3.one * 4f, k * 90f));
            }
            Shoot(new Vector3(18f, 0, -1f), 2400, 1000, 42f, "Logs/visual/kit_probe.png");
        }

        private static Mesh ToMesh(MeshData d) { var m = new Mesh(); d.Fill(m); return m; }

        private static GameObject Spawn(string path, Vector3 position)
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (prefab == null) { Debug.LogWarning("Preview missing " + path); return new GameObject("missing"); }
            var go = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
            go.transform.position = position;
            return go;
        }

        private static GameObject MeshObject(Mesh mesh, Material mat, Vector3 position, Vector3 scale, float yaw)
        {
            var go = new GameObject(mesh != null ? mesh.name : "empty", typeof(MeshFilter), typeof(MeshRenderer));
            go.GetComponent<MeshFilter>().sharedMesh = mesh; go.GetComponent<MeshRenderer>().sharedMaterial = mat;
            go.transform.SetPositionAndRotation(position, Quaternion.Euler(0, yaw, 0)); go.transform.localScale = scale;
            return go;
        }

        private static void Shoot(Vector3 focus, int width, int height, float distance, string file)
        {
            var cam = new GameObject("Preview camera").AddComponent<Camera>();
            cam.fieldOfView = 35f; cam.transform.rotation = Quaternion.Euler(50f, 0, 0);
            cam.transform.position = focus - cam.transform.forward * distance;
            cam.clearFlags = CameraClearFlags.SolidColor; cam.backgroundColor = new Color(.78f, .88f, .93f); cam.farClipPlane = 300f;
            var rt = new RenderTexture(width, height, 24, RenderTextureFormat.ARGB32) { antiAliasing = 4 };
            cam.targetTexture = rt; cam.aspect = (float)width / height;
            cam.Render();
            var prev = RenderTexture.active; RenderTexture.active = rt;
            var tex = new Texture2D(width, height, TextureFormat.RGB24, false);
            tex.ReadPixels(new Rect(0, 0, width, height), 0, 0); tex.Apply();
            RenderTexture.active = prev;
            Directory.CreateDirectory(Path.GetDirectoryName(file));
            File.WriteAllBytes(file, tex.EncodeToPNG());
            cam.targetTexture = null; rt.Release();
            Object.DestroyImmediate(tex); Object.DestroyImmediate(rt); Object.DestroyImmediate(cam.gameObject);
        }
    }
}
