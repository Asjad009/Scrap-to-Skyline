using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Games.ScrapToSkyline.Editor
{
    /// <summary>Site and prop designs (site space: metres, +z away from the camera, front faces -z).</summary>
    public static partial class WorldKitBuilder
    {
        private const string Zone = Art + "/ZoneKit/Meshes/Mesh_";
        private static readonly Sw[] Blooms = { Sw.Pink, Sw.Gold, Sw.Red, Sw.Cream, Sw.Orange, Sw.Sky };

        // Original (pre-overhaul) bounds. Restored zone sites are fitted to these exactly: their union drives the
        // gameplay footprint collider in ZoneExpansion, so the colliders stay identical.
        private static readonly Dictionary<string, Bounds> RestoredBounds = new Dictionary<string, Bounds>
        {
            ["Kiosk"] = Box(-1.23f, 0f, -1.07f, 1.23f, 2.71f, 1.17f),
            ["StreetLamp"] = Box(-.3f, 0f, -.3f, .3f, 3.25f, .3f),
            ["WorkbenchShed"] = Box(-1.34f, 0f, -1.184786f, 1.34f, 2.624801f, 1.21f),
            ["NoticeBoard"] = Box(-.8f, 0f, -.3357757f, .8f, 2.17f, .3357757f),
            ["Fence"] = Box(-1.25f, 0f, -.15f, 1.25f, 1.15f, .15f),
            ["Bridge"] = Box(-1.7f, 0f, -.8100001f, 1.7f, 1.07f, .8100001f),
            ["Fountain"] = Box(-1.457216f, 0f, -1.457216f, 1.457216f, 2.44f, 1.457216f),
            ["GardenBed"] = Box(-1.25f, 0f, -.85f, 1.25f, .85f, .85f),
            ["Gazebo"] = Box(-1.5f, 0f, -1.5f, 1.5f, 3.52f, 1.58f),
            ["ParkBench"] = Box(-.85f, 0f, -.2897114f, .85f, .8716139f, .27f),
        };

        private static readonly Dictionary<string, Bounds> BrokenBounds = new Dictionary<string, Bounds>
        {
            ["Kiosk"] = Box(-1.203464f, 0f, -1.007852f, 1.175f, 2.595484f, 1.16f),
            ["StreetLamp"] = Box(-.29f, 0f, -.6218772f, .29f, 2.904915f, .29f),
            ["WorkbenchShed"] = Box(-1.379371f, 0f, -1.099404f, 1.391348f, 2.639664f, 1.136983f),
            ["NoticeBoard"] = Box(-.8189186f, 0f, -.29f, .775f, 2.125f, .32572f),
            ["Fence"] = Box(-1.25f, 0f, -.15f, 1.25f, 1.1f, .15f),
            ["Bridge"] = Box(-1.64f, 0f, -.8f, 1.64f, .6639419f, .8f),
            ["Fountain"] = Box(-1.443358f, 0f, -1.443358f, 1.443358f, 1.212445f, 1.443358f),
            ["GardenBed"] = Box(-1.23f, 0f, -.83f, 1.367862f, .4445489f, .978661f),
            ["Gazebo"] = Box(-1.38f, 0f, -1.38f, 1.38f, 2.857301f, 1.38f),
            ["ParkBench"] = Box(-.8315232f, .00527966f, -.2895739f, .825f, .8748081f, .26f),
        };

        private static void BuildZoneKit()
        {
            Site("Kiosk", new[] { "Part_01_Base", "Part_02_Counter", "Part_03_Shelves", "Part_04_Canopy" }, KioskRestored, KioskBroken);
            Site("StreetLamp", new[] { "Part_01_Base", "Part_02_Post", "Part_03_Lantern" }, LampRestored, LampBroken);
            Site("WorkbenchShed", new[] { "Part_01_Deck", "Part_02_Workbench", "Part_03_Pegboard", "Part_04_Roof" }, ShedRestored, ShedBroken);
            Site("NoticeBoard", new[] { "Part_01_Posts", "Part_02_Board", "Part_03_Canopy" }, BoardRestored, BoardBroken);
            Site("Fence", new[] { "Part_01_Posts", "Part_02_Rails", "Part_03_Pickets" }, FenceRestored, FenceBroken);
            Site("Bridge", new[] { "Part_01_Abutments", "Part_02_Arches", "Part_03_Deck", "Part_04_Parapets" }, BridgeRestored, BridgeBroken);
            Site("Fountain", new[] { "Part_01_Basin", "Part_02_LowerTier", "Part_03_UpperTier", "Part_04_Water" }, FountainRestored, FountainBroken);
            Site("GardenBed", new[] { "Part_01_Border", "Part_02_Soil", "Part_03_Shrubs", "Part_04_Flowers" }, GardenRestored, GardenBroken);
            Site("Gazebo", new[] { "Part_01_Plinth", "Part_02_Columns", "Part_03_Rafters", "Part_04_Roof" }, GazeboRestored, GazeboBroken);
            Site("ParkBench", new[] { "Part_01_Trestles", "Part_02_Seat", "Part_03_Backrest" }, ParkBenchRestored, ParkBenchBroken);

            // Modular boundary fence pieces (2 m module used by every district edge).
            var straight = new Comp(); RailFence(straight, 2.12f, 1.0f); Single(Zone + "Fence_Straight.asset", straight, Box(-1f, 0f, -.12f, 1.12f, 1.085f, .12f), exact: true);
            var post = new Comp(); post.B(0, .6f, 0, .26f, 1.2f, .26f, Sw.DarkWood).B(0, 1.22f, 0, .32f, .06f, .32f, Sw.Cream); Single(Zone + "Fence_Post.asset", post, Box(-.16f, 0f, -.16f, .16f, 1.25f, .16f), exact: true);
            var corner = new Comp(); RailFence(corner, 1.1f, 1f, .55f); corner.B(0, .6f, 0, .2f, 1.2f, .2f, Sw.DarkWood);
            Single(Zone + "Fence_Corner.asset", corner, Box(-.16f, 0f, -.16f, 1.05f, 1.15f, 1.05f), exact: false, cornerSecondArm: true);
            var gate = new Comp(); gate.B(-.7f, .6f, 0, .12f, 1.2f, .12f, Sw.DarkWood).B(.7f, .6f, 0, .12f, 1.2f, .12f, Sw.DarkWood).B(0, .95f, 0, 1.3f, .1f, .06f, Sw.Teal).B(0, .35f, 0, 1.3f, .1f, .06f, Sw.Teal).B(0, .65f, 0, 1.3f, .08f, .05f, Sw.Teal, 0, 0, 24f);
            Single(Zone + "Fence_Gate.asset", gate, Box(-.76f, 0f, -.06f, .76f, 1.2f, .07f), exact: true);
        }

        private static void Site(string name, string[] parts, Action<Comp> restored, Action<Comp> broken)
        {
            var r = new Comp(); restored(r);
            while (r.Groups.Count < parts.Length) r.Groups.Add(new MeshData());
            FitExact(r.Groups, RestoredBounds[name]);
            for (int i = 0; i < parts.Length; i++) Write($"{Zone}{name}_{parts[i]}.asset", r.Groups[i]);
            var b = new Comp(); broken(b);
            var all = new List<MeshData> { b.All() };
            FitFootprint(all, BrokenBounds[name]);
            Write($"{Zone}{name}_Broken.asset", all[0]);
            Report.Add($"{name}: restored {r.All().Triangles} tris, broken {all[0].Triangles} tris");
        }

        private static void Single(string path, Comp c, Bounds target, bool exact, bool cornerSecondArm = false)
        {
            if (cornerSecondArm)
            {
                // Second arm of the corner: rotate the existing rail run by 90 degrees around the post.
                var arm = new MeshData(); arm.Add(c.Groups[0], Matrix4x4.TRS(Vector3.zero, Quaternion.Euler(0, -90f, 0), Vector3.one));
                c.Groups[0].Add(arm, Matrix4x4.identity);
            }
            var list = new List<MeshData> { c.All() };
            if (exact) FitExact(list, target); else FitUniform(list, target);
            Write(path, list[0]);
        }

        public static readonly List<string> Report = new List<string>();

        // ---------- Workshop Street ----------

        private static void KioskRestored(Comp c)
        {
            c.Stage(0).B(0, .08f, .05f, 2.4f, .16f, 2.2f, Sw.Stone).M("FT", "planks", 0, .16f, .05f, 0, 2.2f);
            c.Stage(1).M("SV", "box", -.95f, .29f, -.72f, 15f, 2.1f).M("SV", "box-large", .98f, .29f, -.6f, -8f, 1.9f).M("SV", "box-open", -.95f, .82f, -.72f, 40f, 1.5f);
            c.Stage(2);
            for (int i = 0; i < 3; i++) c.B(-.55f + i * .55f, 1.18f, -.42f, .46f, .16f, .34f, i == 0 ? Sw.Orange : i == 1 ? Sw.Leaf : Sw.Red);
            c.B(0, 1.06f, -.42f, 1.7f, .08f, .4f, Sw.DarkWood);
            c.Stage(3).M("FT", "stall-red", 0, .29f, .05f, 180f, 2.25f).M("FT", "banner-green", 1.32f, 1.2f, .05f, 0, 1.3f);
        }

        private static void KioskBroken(Comp c)
        {
            c.B(0, .05f, .05f, 2.3f, .1f, 2.1f, Sw.Stone).B(-.5f, .11f, .3f, .9f, .04f, .7f, Sw.Soil, 12f);
            c.M("FT", "stall", .25f, .1f, .15f, 25f, 2f, 0, 10f).M("SV", "resource-planks", -.7f, .1f, -.45f, 35f, 2.2f).M("SV", "resource-planks", .8f, .1f, .55f, -25f, 2f, 0, 8f);
            c.M("SV", "box-open", -.95f, .1f, .65f, 50f, 2f, 0, 75f).B(.45f, .14f, -.62f, .95f, .03f, .6f, Sw.Red, 20f, 4f, 0).B(-1f, .55f, -.2f, .08f, .9f, .08f, Sw.DarkWood, 0, 0, 25f);
        }

        private static void LampRestored(Comp c)
        {
            c.Stage(0).C(0, 0, 0, .3f, .26f, .38f, Sw.Stone, 8).C(0, .38f, 0, .2f, .17f, .08f, Sw.Charcoal, 8);
            c.Stage(1).C(0, .45f, 0, .07f, .06f, 2.05f, Sw.Charcoal, 8).C(0, 1.25f, 0, .2f, .26f, .16f, Sw.DarkWood, 8);
            for (int i = 0; i < 6; i++) { float a = i * 60f * Mathf.Deg2Rad; c.B(Mathf.Cos(a) * .15f, 1.45f, Mathf.Sin(a) * .15f, .09f, .09f, .09f, Blooms[i % Blooms.Length], i * 30f); }
            c.Stage(2).M("FT", "lantern", 0, 0, 0, 0, 2.08f).M("FT", "banner-red", .55f, 1.15f, 0, 0, 1.15f);
        }

        private static void LampBroken(Comp c)
        {
            c.C(0, 0, 0, .3f, .26f, .32f, Sw.Stone, 8).C(.02f, .32f, .02f, .07f, .065f, 1.1f, Sw.Charcoal, 8, 9f, 0f);
            c.B(-.05f, .12f, -.42f, .32f, .24f, .32f, Sw.Charcoal, 30f, 0, 60f).B(.12f, .04f, -.3f, .1f, .06f, .1f, Sw.Glass, 15f).B(-.15f, .04f, -.15f, .08f, .05f, .12f, Sw.Glass, 60f);
            c.M("SV", "rock-a", .2f, 0, .15f, 40f, .7f);
        }

        private static void ShedRestored(Comp c)
        {
            c.Stage(0).B(0, .07f, 0, 2.6f, .14f, 2.3f, Sw.Stone).M("FT", "planks", 0, .14f, 0, 0, 2.3f);
            c.Stage(1).M("SV", "workbench", -.5f, .21f, .45f, 180f, 3.4f).M("SV", "workbench-anvil", .62f, .21f, .5f, 180f, 2.6f).M("SV", "tool-hammer", -.35f, 1.2f, .35f, 30f, 3f).M("SV", "bucket", 1f, .21f, -.55f, 0, 2.6f);
            c.Stage(2).M("SV", "structure", 0, .21f, 0, 0, 4.7f).B(0, 1.25f, 1.08f, 2.25f, 1.9f, .07f, Sw.DarkWood);
            c.B(-.6f, 1.55f, 1.03f, .12f, .55f, .02f, Sw.Metal, 0, 0, 20f).B(.1f, 1.6f, 1.03f, .5f, .1f, .02f, Sw.Metal).B(.6f, 1.45f, 1.03f, .1f, .5f, .02f, Sw.Orange, 0, 0, -15f);
            c.Stage(3).B(0, 2.42f, 0, 2.75f, .09f, 2.5f, Sw.Red, 0, -8f, 0).B(0, 2.36f, -1.24f, 2.75f, .12f, .06f, Sw.Cream, 0, -8f, 0).M("FT", "banner-green", 1.42f, 1.5f, -1f, 0, 1.1f);
        }

        private static void ShedBroken(Comp c)
        {
            c.B(0, .06f, 0, 2.6f, .12f, 2.3f, Sw.Stone).M("SV", "structure", .1f, .12f, .15f, 6f, 4.4f, 0, 8f);
            c.B(-.3f, .55f, -.75f, 2.4f, .08f, 1.3f, Sw.Red, 10f, 38f, 0).M("SV", "workbench", .6f, .12f, .55f, 140f, 3f, 0, 80f);
            c.M("SV", "resource-planks", -.85f, .12f, .5f, 70f, 2.4f).M("SV", "resource-planks", .9f, .12f, -.6f, 15f, 2.2f, 0, 6f);
        }

        private static void BoardRestored(Comp c)
        {
            c.Stage(0).B(-.7f, 1.05f, 0, .14f, 2.1f, .14f, Sw.DarkWood).B(.7f, 1.05f, 0, .14f, 2.1f, .14f, Sw.DarkWood).B(-.7f, .06f, 0, .3f, .12f, .3f, Sw.Stone).B(.7f, .06f, 0, .3f, .12f, .3f, Sw.Stone);
            c.Stage(1).B(0, 1.3f, 0, 1.32f, .98f, .1f, Sw.DarkWood).B(0, 1.3f, -.03f, 1.2f, .86f, .08f, Sw.Cream);
            c.B(-.35f, 1.47f, -.075f, .3f, .38f, .01f, Sw.Sky).B(.06f, 1.52f, -.075f, .26f, .3f, .01f, Sw.Orange).B(.38f, 1.4f, -.075f, .28f, .36f, .01f, Sw.Pink).B(-.12f, 1.08f, -.075f, .42f, .24f, .01f, Sw.Teal).B(.36f, 1.02f, -.075f, .22f, .2f, .01f, Sw.Gold);
            c.Stage(2).B(-.4f, 2.02f, 0, .95f, .07f, .66f, Sw.Red, 0, 0, 25f).B(.4f, 2.02f, 0, .95f, .07f, .66f, Sw.Red, 0, 0, -25f).B(0, 2.2f, 0, .12f, .07f, .7f, Sw.DarkWood);
        }

        private static void BoardBroken(Comp c)
        {
            c.B(-.7f, .9f, 0, .14f, 1.8f, .14f, Sw.DarkWood, 0, 0, 7f).B(-.7f, .06f, 0, .3f, .12f, .3f, Sw.Stone).B(.7f, .06f, 0, .3f, .12f, .3f, Sw.Stone);
            c.B(.25f, .08f, -.12f, 1.2f, .14f, .14f, Sw.DarkWood, 14f).B(.1f, .4f, .15f, 1.1f, .8f, .07f, Sw.Cream, 8f, 62f, 0);
            c.B(-.3f, .02f, -.25f, .3f, .01f, .36f, Sw.Sky, 25f).B(.5f, .02f, -.2f, .26f, .01f, .3f, Sw.Orange, -30f).B(.2f, .02f, .25f, .28f, .01f, .34f, Sw.Pink, 70f);
        }

        private static void FenceRestored(Comp c)
        {
            c.Stage(0);
            foreach (float x in new[] { -1.17f, 0f, 1.17f }) c.B(x, .55f, 0, .16f, 1.1f, .16f, Sw.DarkWood).B(x, 1.12f, 0, .2f, .06f, .2f, Sw.Cream);
            c.Stage(1).B(0, .38f, .04f, 2.34f, .08f, .06f, Sw.Wood).B(0, .84f, .04f, 2.34f, .08f, .06f, Sw.Wood);
            c.Stage(2);
            for (int i = 0; i < 10; i++)
            {
                float x = -1.05f + i * .233f;
                if (Mathf.Abs(x) < .1f) continue;
                c.B(x, .56f, -.04f, .1f, .9f, .04f, Sw.Cream).B(x, 1.01f, -.04f, .07f, .07f, .04f, Sw.Cream, 0, 0, 45f);
                c.B(x + .05f, .07f, -.11f, .09f, .09f, .09f, Blooms[i % Blooms.Length], i * 20f);
            }
        }

        private static void FenceBroken(Comp c)
        {
            c.B(-1.17f, .5f, 0, .16f, 1f, .16f, Sw.DarkWood, 0, 0, 12f).B(0, .45f, 0, .16f, .9f, .16f, Sw.DarkWood, 0, 0, -8f).B(1.17f, .3f, 0, .16f, .6f, .16f, Sw.DarkWood);
            c.B(-.55f, .55f, .03f, 1.2f, .08f, .06f, Sw.Wood, 0, 0, -14f).B(.5f, .05f, -.05f, 1.15f, .08f, .06f, Sw.Wood, 8f);
            for (int i = 0; i < 6; i++) c.B(-.9f + i * .36f, i % 2 == 0 ? .03f : .35f, -.06f + (i % 3) * .05f, .1f, .8f, .04f, Sw.Cream, 0, i % 2 == 0 ? 90f : 0f, i % 2 == 0 ? 0f : 25f - i * 9f);
        }

        // ---------- Riverside Park ----------

        private static void BridgeRestored(Comp c)
        {
            c.Stage(0).B(-1.45f, .2f, 0, .5f, .4f, 1.6f, Sw.Stone).B(1.45f, .2f, 0, .5f, .4f, 1.6f, Sw.Stone).B(0, .015f, 0, 2.4f, .03f, 1.62f, Sw.Glass).B(0, .02f, .74f, 2.4f, .05f, .12f, Sw.Soil).B(0, .02f, -.74f, 2.4f, .05f, .12f, Sw.Soil);
            c.Stage(1);
            foreach (float z in new[] { -.52f, .52f }) c.B(-.62f, .3f, z, 1.1f, .1f, .1f, Sw.DarkWood, 0, 0, 16f).B(.62f, .3f, z, 1.1f, .1f, .1f, Sw.DarkWood, 0, 0, -16f);
            c.Stage(2).B(-.86f, .45f, 0, .95f, .07f, 1.28f, Sw.Wood, 0, 0, 12f).B(0, .54f, 0, .85f, .07f, 1.28f, Sw.Wood).B(.86f, .45f, 0, .95f, .07f, 1.28f, Sw.Wood, 0, 0, -12f);
            c.Stage(3);
            foreach (float z in new[] { -.66f, .66f })
            {
                foreach (float x in new[] { -1.25f, -.42f, .42f, 1.25f }) c.B(x, Mathf.Abs(x) > 1f ? .62f : .78f, z, .08f, .5f, .08f, Sw.DarkWood);
                c.B(-.84f, .98f, z, .9f, .06f, .06f, Sw.Wood, 0, 0, 11f).B(0, 1.04f, z, .86f, .06f, .06f, Sw.Wood).B(.84f, .98f, z, .9f, .06f, .06f, Sw.Wood, 0, 0, -11f);
            }
            c.M("FT", "lantern", -1.45f, .4f, -.62f, 0, .42f).M("FT", "lantern", 1.45f, .4f, -.62f, 0, .42f);
        }

        private static void BridgeBroken(Comp c)
        {
            c.B(-1.45f, .2f, 0, .5f, .4f, 1.6f, Sw.Stone).B(1.45f, .14f, .05f, .5f, .28f, 1.5f, Sw.Stone, 6f).B(0, .015f, 0, 2.4f, .03f, 1.6f, Sw.Glass);
            c.B(-.8f, .3f, .1f, .95f, .07f, 1.2f, Sw.Wood, 8f, 0, -16f).B(.5f, .06f, -.2f, .8f, .07f, .9f, Sw.Wood, -20f, 0, 6f).B(.95f, .25f, .4f, .9f, .1f, .1f, Sw.DarkWood, 30f, 0, -20f);
            c.B(-1.25f, .52f, -.66f, .08f, .25f, .08f, Sw.DarkWood).B(1.25f, .4f, .66f, .08f, .2f, .08f, Sw.DarkWood).M("SV", "rock-b", .1f, 0, .5f, 30f, .9f);
        }

        private static void FountainRestored(Comp c)
        {
            c.Stage(0).C(0, 0, 0, 1.45f, 1.42f, .34f, Sw.Stone, 16).C(0, .34f, 0, 1.42f, 1.4f, .05f, Sw.Cream, 16);
            c.Stage(1).C(0, .36f, 0, .3f, .22f, .8f, Sw.Stone, 10).C(0, 1.14f, 0, .5f, .78f, .18f, Sw.Cream, 12);
            c.Stage(2).C(0, 1.32f, 0, .14f, .12f, .5f, Sw.Stone, 8).C(0, 1.8f, 0, .24f, .42f, .12f, Sw.Cream, 10).C(0, 1.92f, 0, .08f, 0f, .3f, Sw.Gold, 8);
            c.Stage(3).C(0, .39f, 0, 1.24f, 1.24f, .02f, Sw.Glass, 16).C(0, 1.32f, 0, .68f, .68f, .02f, Sw.Glass, 12).C(0, 1.92f, 0, .36f, .36f, .02f, Sw.Glass, 10).C(0, 1.95f, 0, .055f, .025f, .49f, Sw.Glass, 6);
            for (int i = 0; i < 8; i++) { float a = i * 45f * Mathf.Deg2Rad; c.C(Mathf.Cos(a) * .72f, .4f, Mathf.Sin(a) * .72f, .035f, .02f, .8f, Sw.Glass, 4, 0, 0); }
        }

        private static void FountainBroken(Comp c)
        {
            c.C(0, 0, 0, 1.45f, 1.42f, .34f, Sw.Stone, 16).C(0, .34f, 0, 1.25f, 1.25f, .02f, Sw.Soil, 16).C(0, .34f, 0, .3f, .26f, .45f, Sw.Stone, 10);
            c.C(.55f, .36f, .35f, .5f, .78f, .18f, Sw.Cream, 12, 58f, 0).M("SV", "rock-a", -.75f, .34f, -.45f, 30f, 1.1f).M("SV", "resource-stone", .45f, .34f, -.6f, 0, 2.4f).M("SV", "rock-c", -.3f, .34f, .7f, 80f, .9f);
        }

        private static void GardenRestored(Comp c)
        {
            c.Stage(0).B(0, .16f, .8f, 2.5f, .32f, .1f, Sw.Wood).B(0, .16f, -.8f, 2.5f, .32f, .1f, Sw.Wood).B(1.2f, .16f, 0, .1f, .32f, 1.5f, Sw.Wood).B(-1.2f, .16f, 0, .1f, .32f, 1.5f, Sw.Wood);
            foreach (float x in new[] { -1.2f, 1.2f }) foreach (float z in new[] { -.8f, .8f }) c.B(x, .19f, z, .15f, .38f, .15f, Sw.DarkWood);
            c.Stage(1).B(0, .2f, 0, 2.3f, .12f, 1.5f, Sw.Soil);
            c.Stage(2).M("KK", "bush", -.78f, .26f, .38f, 0, 1.6f).M("KK", "bush", 0f, .26f, .42f, 40f, 1.7f).M("KK", "bush", .78f, .26f, .34f, 80f, 1.6f);
            c.Stage(3);
            int n = 0;
            foreach (float z in new[] { -.48f, -.12f })
                for (int i = -4; i <= 4; i++)
                {
                    float x = i * .24f + (z < -.3f ? .06f : -.06f);
                    c.B(x, .31f, z, .03f, .12f, .03f, Sw.Leaf).B(x, .41f, z, .11f, .08f, .11f, Blooms[n++ % Blooms.Length], n * 17f);
                }
        }

        private static void GardenBroken(Comp c)
        {
            c.B(0, .14f, .8f, 2.5f, .28f, .1f, Sw.Wood, 0, 0, 4f).B(-.3f, .05f, -.95f, 1.6f, .1f, .28f, Sw.Wood, 8f, 80f, 0).B(1.2f, .14f, 0, .1f, .28f, 1.5f, Sw.Wood).B(-1.22f, .12f, .1f, .1f, .24f, 1.3f, Sw.Wood, 0, 0, -10f);
            c.B(0, .18f, 0, 2.3f, .1f, 1.5f, Sw.Soil).M("SV", "tree-trunk", .45f, .23f, .25f, 0, 1.9f).M("SV", "grass", -.6f, .23f, .2f, 0, 3f).M("SV", "grass", .9f, .23f, -.4f, 50f, 2.6f).M("SV", "grass", -.1f, .23f, -.45f, 20f, 2.8f).M("SV", "resource-stone", -.85f, .23f, -.3f, 0, 2f);
        }

        private static void GazeboRestored(Comp c)
        {
            c.Stage(0).B(0, .115f, 0, 2.8f, .23f, 2.8f, Sw.Stone).B(0, .06f, -1.55f, 1.2f, .12f, .3f, Sw.Stone).B(0, .235f, 0, 2.6f, .02f, 2.6f, Sw.Cream);
            c.Stage(1);
            foreach (float x in new[] { -1.12f, 1.12f }) foreach (float z in new[] { -1.12f, 1.12f }) c.M("FT", "pillar-stone", x, .23f, z, 0, 2.05f);
            c.Stage(2);
            foreach (float z in new[] { -1.12f, 1.12f }) c.B(0, 2.3f, z, 2.45f, .14f, .14f, Sw.DarkWood);
            foreach (float x in new[] { -1.12f, 1.12f }) c.B(x, 2.3f, 0, .14f, .14f, 2.45f, Sw.DarkWood);
            for (int i = 0; i < 4; i++) { float a = (45f + i * 90f) * Mathf.Deg2Rad; c.C(Mathf.Cos(a) * 1.12f, 1.95f, Mathf.Sin(a) * 1.12f, .11f, .14f, .14f, Sw.DarkWood, 6).B(Mathf.Cos(a) * 1.12f, 2.1f, Mathf.Sin(a) * 1.12f, .14f, .1f, .14f, Blooms[i], i * 25f); }
            c.Stage(3).M("FT", "roof-point", 0, 2.36f, 0, 0, 2.75f).C(0, 3.7f, 0, .06f, 0f, .32f, Sw.Gold, 6).M("FT", "banner-red", .42f, 3.55f, 0, 0, .55f);
        }

        private static void GazeboBroken(Comp c)
        {
            c.B(0, .115f, 0, 2.8f, .23f, 2.8f, Sw.Stone).M("FT", "pillar-stone", -1.12f, .23f, -1.12f, 0, 2.05f).M("FT", "pillar-stone", 1.12f, .23f, 1.12f, 0, 1.2f, 0, 6f).M("FT", "pillar-stone", .5f, .3f, -1.05f, 80f, 2f, 0, 90f);
            c.M("FT", "roof-point", -.35f, .5f, .45f, 20f, 2.2f, 24f, 0).B(.8f, .3f, -.2f, 2.2f, .14f, .14f, Sw.DarkWood, 35f, 0, 6f).M("SV", "rock-b", 1f, .23f, .6f, 0, 1f);
        }

        private static void ParkBenchRestored(Comp c)
        {
            c.Stage(0);
            foreach (float x in new[] { -.68f, .68f })
                c.B(x, .22f, -.13f, .08f, .44f, .08f, Sw.Charcoal).B(x, .22f, .13f, .08f, .44f, .08f, Sw.Charcoal).B(x, .44f, 0, .08f, .06f, .44f, Sw.Charcoal).B(x, .66f, .21f, .07f, .48f, .07f, Sw.Charcoal, 0, -12f, 0).B(x, .6f, -.18f, .07f, .05f, .3f, Sw.Charcoal);
            c.Stage(1);
            foreach (float z in new[] { -.17f, -.03f, .11f }) c.B(0, .48f, z, 1.7f, .05f, .12f, Sw.Wood);
            c.Stage(2).B(0, .63f, .22f, 1.7f, .1f, .04f, Sw.Wood, 0, -12f, 0).B(0, .8f, .255f, 1.7f, .1f, .04f, Sw.Wood, 0, -12f, 0);
        }

        private static void ParkBenchBroken(Comp c)
        {
            c.B(-.68f, .22f, -.13f, .08f, .44f, .08f, Sw.Charcoal).B(-.68f, .22f, .13f, .08f, .44f, .08f, Sw.Charcoal).B(-.68f, .44f, 0, .08f, .06f, .44f, Sw.Charcoal);
            c.B(.55f, .05f, .05f, .08f, .44f, .44f, Sw.Charcoal, 20f, 0, 90f).B(-.1f, .3f, -.05f, 1.6f, .05f, .12f, Sw.Wood, 6f, 0, -18f).B(.25f, .03f, -.2f, 1.2f, .05f, .12f, Sw.Wood, -12f);
            c.B(-.2f, .5f, .2f, 1.5f, .1f, .04f, Sw.Wood, 4f, -30f, 8f);
        }

        /// <summary>Warm wooden rail fence along x, length L, height H, optional post at x = 0 only for corners.</summary>
        private static void RailFence(Comp c, float length, float height, float offset = 0f)
        {
            float half = length * .5f, x0 = offset - half, x1 = offset + half;
            c.B(x0 + .08f, height * .5f, 0, .16f, height, .16f, Sw.DarkWood).B(x1 - .08f, height * .5f, 0, .16f, height, .16f, Sw.DarkWood);
            c.B(offset, height * .32f, 0, length, .09f, .07f, Sw.Wood).B(offset, height * .72f, 0, length, .09f, .07f, Sw.Wood);
            c.B(x0 + .08f, height + .02f, 0, .2f, .05f, .2f, Sw.Cream).B(x1 - .08f, height + .02f, 0, .2f, .05f, .2f, Sw.Cream);
        }
    }
}
