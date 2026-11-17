using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using Games.ScrapToSkyline.Composition;
using Games.ScrapToSkyline.Gameplay;
using NUnit.Framework;
using Studio.Runtime.Camera;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using Object = UnityEngine.Object;

namespace Games.ScrapToSkyline.Tests
{
    /// <summary>
    /// Opt-in visual review: renders the real gameplay camera (with HUD) for four districts into
    /// StoreAssets/visual/ and dumps every collider so art passes can prove footprints did not move.
    /// Run with -testFilter Games.ScrapToSkyline.Tests.VisualCaptureTests and STS_VISUAL_PHASE=before|after.
    /// </summary>
    public sealed class VisualCaptureTests
    {
        private const int Width = 1080, Height = 2400;
        private string _directory;

        [SetUp] public void SetUp()
        {
            _directory = Path.Combine(Path.GetTempPath(), "STSVisual-" + Guid.NewGuid().ToString("N"));
            SceneManager.sceneLoaded += Isolate;
        }

        private void Isolate(Scene scene, LoadSceneMode mode)
        {
            var owner = Object.FindAnyObjectByType<BenchObjective>();
            if (owner != null) owner.SaveDirectory = _directory;
        }

        [UnityTearDown] public IEnumerator TearDown()
        {
            SceneManager.sceneLoaded -= Isolate;
            var owner = Object.FindAnyObjectByType<BenchObjective>();
            if (owner != null) Object.DestroyImmediate(owner);
            yield return null;
            if (Directory.Exists(_directory)) Directory.Delete(_directory, true);
        }

        [UnityTest, Explicit("Writes review screenshots; run on demand only.")]
        public IEnumerator CaptureGameplayViews()
        {
            string phase = Environment.GetEnvironmentVariable("STS_VISUAL_PHASE") ?? "before";
            string root = Path.GetFullPath(Path.Combine(Application.dataPath, ".."));
            string shots = Path.Combine(root, "StoreAssets", "visual");
            string logs = Path.Combine(root, "Logs", "visual");
            Directory.CreateDirectory(shots); Directory.CreateDirectory(logs);

            var zones = UnityEditor.AssetDatabase.LoadAssetAtPath<ZoneExpansionBalance>("Assets/Games/ScrapToSkyline/Content/ZoneExpansionBalance.asset");
            var seed = new BenchSnapshot
            {
                revision = 1, coins = 340, tutorialCompleted = true,
                delivered = BenchSave.BenchWoodGoal, continued = true,
                awningWood = BenchSave.AwningWoodGoal, awningMetal = BenchSave.AwningMetalGoal, awningContinued = true,
                pavilionWood = 3, pavilionMetal = 2,
                zones = new ZoneProgress()
            };
            seed.zones.paid[0] = zones.zones[0].unlockCost;
            seed.zones.paid[1] = 120;
            for (int i = 0; i < 2; i++) { seed.zones.wood[i] = zones.zones[0].sites[i].wood; seed.zones.metal[i] = zones.zones[0].sites[i].metal; }
            seed.zones.wood[2] = zones.zones[0].sites[2].wood / 2; seed.zones.metal[2] = zones.zones[0].sites[2].metal / 2;
            new BenchSave(_directory).Commit(seed, 24);

            yield return SceneManager.LoadSceneAsync("Yard_001");
            yield return null;
            Object.FindAnyObjectByType<YardControls>().SetPaused(false);
            yield return new WaitForSeconds(1f);
            var ui = Object.FindAnyObjectByType<Games.ScrapToSkyline.Gameplay.UIManager>();
            if (ui != null) { ui.ShowOfflineEarnings(false); ui.ShowDailyGift(false); }

            File.WriteAllText(Path.Combine(logs, phase + "_colliders.txt"), DumpColliders());
            File.WriteAllText(Path.Combine(logs, phase + "_renderers.txt"), DumpRenderers());

            var player = GameObject.Find("WorkerCart").GetComponent<CharacterController>();
            var rig = Camera.main.GetComponent<FollowCameraRig>();
            Vector3 start = player.transform.position;
            var views = new (string name, Vector3 position)[]
            {
                ("1_yard", start),
                ("2_workshop_street", new Vector3(18f, start.y, -1.5f)),
                ("3_riverside_park", new Vector3(36f, start.y, -1.5f)),
                ("4_skyline_tower", new Vector3(54f, start.y, -5f)),
            };
            // Render into a phone-shaped target the whole time so aspect-driven framing settles exactly as on a 1080x2400 phone.
            var camera = Camera.main;
            var stats = new StringBuilder();
            var recorders = new Dictionary<string, Unity.Profiling.ProfilerRecorder>();
            foreach (var counter in new[] { "Batches Count", "SetPass Calls Count", "Draw Calls Count", "Triangles Count", "Vertices Count", "Shadow Casters Count" })
                recorders[counter.Replace(" Count", "")] = Unity.Profiling.ProfilerRecorder.StartNew(Unity.Profiling.ProfilerCategory.Render, counter);
            var target = new RenderTexture(Width, Height, 24, RenderTextureFormat.ARGB32) { antiAliasing = 4 };
            camera.targetTexture = target;
            try
            {
                foreach (var view in views)
                {
                    if (view.position.x > 45f) rig.SetExpansionLimit(59f);
                    player.enabled = false; player.transform.position = view.position; player.transform.rotation = Quaternion.identity; player.enabled = true;
                    Physics.SyncTransforms();
                    yield return new WaitForSeconds(1.6f);
                    foreach (var t in Object.FindObjectsByType<RectTransform>()) if (t.name == "Offer") t.gameObject.SetActive(false);
                    yield return null;
                    // Render statistics of the last gameplay-camera frame (editor only; perf budget review).
                    stats.Append(view.name).Append(':');
                    foreach (var r in recorders) stats.Append(' ').Append(r.Key).Append(' ').Append(r.Value.LastValue);
                    stats.AppendLine();
                    Capture(camera, target, Path.Combine(shots, phase + "_" + view.name + ".jpg"));
                }
                // Close-up of the worker and cart mid-celebration (no HUD).
                player.enabled = false; player.transform.position = new Vector3(30.5f, start.y, .5f); player.transform.rotation = Quaternion.Euler(0f, 35f, 0f); player.enabled = true;
                yield return new WaitForSeconds(.5f);
                Games.ScrapToSkyline.Gameplay.WorkerLife.CelebratePlayer();
                Games.ScrapToSkyline.Gameplay.WorldFx.Confetti(player.transform.position + player.transform.forward * 1.2f);
                yield return new WaitForSeconds(.3f);
                Games.ScrapToSkyline.Gameplay.WorldFx.Sparkle(player.transform.position + Vector3.up * .95f, new Color(1f, .8f, .45f));
                yield return new WaitForSeconds(.25f);
                var close = new GameObject("Capture close-up camera").AddComponent<Camera>();
                close.CopyFrom(camera); close.targetTexture = target; close.fieldOfView = 34f;
                Vector3 focus = player.transform.position + player.transform.forward * .1f + Vector3.up * .55f;
                close.transform.position = focus + player.transform.forward * 3.1f + player.transform.right * 1.6f + Vector3.up * 2.2f; close.transform.LookAt(focus);
                var image = new Texture2D(Width, Height, TextureFormat.RGB24, false);
                close.Render(); var prev = RenderTexture.active; RenderTexture.active = target;
                image.ReadPixels(new Rect(0, 0, Width, Height), 0, 0); image.Apply(); RenderTexture.active = prev;
                File.WriteAllBytes(Path.Combine(shots, phase + "_5_worker_closeup.jpg"), image.EncodeToJPG(92));
                File.WriteAllText(Path.Combine(logs, phase + "_stats.txt"), stats.ToString());
                foreach (var r in recorders.Values) r.Dispose();
                Object.Destroy(image); Object.Destroy(close.gameObject);
            }
            finally
            {
                camera.targetTexture = null; target.Release(); Object.Destroy(target);
            }
        }

        private static void Capture(Camera source, RenderTexture target, string path)
        {
            var image = new Texture2D(Width, Height, TextureFormat.RGB24, false);
            var overlays = new List<(Canvas canvas, RenderMode mode, Camera camera, float distance)>();
            var oldActive = RenderTexture.active;
            // The overlay HUD is never post-processed on device. Render it separately over black and over white
            // (linear, no post) and composite exactly: out = hudOverBlack + world * (hudOverWhite - hudOverBlack).
            var ui = new GameObject("Capture HUD camera").AddComponent<Camera>();
            var hud = new RenderTexture(Width, Height, 24, RenderTextureFormat.ARGBHalf, RenderTextureReadWrite.Linear);
            var hudImage = new Texture2D(Width, Height, TextureFormat.RGBAHalf, false, true);
            ui.enabled = false; ui.clearFlags = CameraClearFlags.SolidColor; ui.cullingMask = ~0;
            ui.orthographic = true; ui.nearClipPlane = .1f; ui.farClipPlane = 10f; ui.targetTexture = hud;
            ui.allowHDR = false; ui.allowMSAA = false;
            ui.transform.position = new Vector3(0f, -2000f, 0f);
            try
            {
                source.Render();
                RenderTexture.active = target;
                image.ReadPixels(new Rect(0, 0, Width, Height), 0, 0); image.Apply();
                foreach (var canvas in Object.FindObjectsByType<Canvas>())
                {
                    if (!canvas.isRootCanvas || !canvas.gameObject.activeInHierarchy || canvas.renderMode != RenderMode.ScreenSpaceOverlay) continue;
                    overlays.Add((canvas, canvas.renderMode, canvas.worldCamera, canvas.planeDistance));
                    canvas.renderMode = RenderMode.ScreenSpaceCamera; canvas.worldCamera = ui;
                    canvas.planeDistance = 5f - canvas.sortingOrder * .001f;
                }
                Canvas.ForceUpdateCanvases();
                Color[] overBlack = RenderHud(ui, hud, hudImage, Color.black), overWhite = RenderHud(ui, hud, hudImage, Color.white);
                var world = image.GetPixels32();
                for (int i = 0; i < world.Length; i++)
                {
                    Color b = overBlack[i]; Color w = overWhite[i]; Color32 p = world[i];
                    world[i] = new Color32(Mix(b.r, w.r, p.r), Mix(b.g, w.g, p.g), Mix(b.b, w.b, p.b), 255);
                }
                image.SetPixels32(world); image.Apply();
                File.WriteAllBytes(path, image.EncodeToJPG(92));
            }
            finally
            {
                foreach (var o in overlays) { o.canvas.renderMode = o.mode; o.canvas.worldCamera = o.camera; o.canvas.planeDistance = o.distance; }
                RenderTexture.active = oldActive;
                ui.targetTexture = null; hud.Release();
                Object.Destroy(image); Object.Destroy(hudImage); Object.Destroy(hud); Object.Destroy(ui.gameObject);
            }
        }

        private static Color[] RenderHud(Camera ui, RenderTexture hud, Texture2D read, Color background)
        {
            ui.backgroundColor = background;
            ui.Render();
            RenderTexture.active = hud;
            read.ReadPixels(new Rect(0, 0, Width, Height), 0, 0); read.Apply();
            return read.GetPixels();
        }

        private static byte Mix(float overBlack, float overWhite, byte worldSrgb)
        {
            float transmission = Mathf.Clamp01(overWhite - overBlack);
            float linear = overBlack + Mathf.GammaToLinearSpace(worldSrgb / 255f) * transmission;
            return (byte)Mathf.Clamp(Mathf.RoundToInt(Mathf.LinearToGammaSpace(Mathf.Clamp01(linear)) * 255f), 0, 255);
        }

        private static string F(Vector3 v) => string.Format(CultureInfo.InvariantCulture, "({0:0.00},{1:0.00},{2:0.00})", v.x, v.y, v.z);

        private static string PathOf(Transform t)
        {
            var sb = new StringBuilder(t.name);
            for (var p = t.parent; p != null; p = p.parent) sb.Insert(0, p.name + "/");
            return sb.ToString();
        }

        /// <summary>Stable, sorted collider listing (world space) used to diff gameplay geometry between art passes.</summary>
        internal static string DumpColliders()
        {
            var lines = new List<string>();
            foreach (var c in Object.FindObjectsByType<Collider>(FindObjectsInactive.Include))
            {
                if (c.gameObject.scene.name != "Yard_001") continue;
                string shape = c switch
                {
                    BoxCollider b => "box c" + F(b.transform.TransformPoint(b.center)) + " s" + F(Vector3.Scale(b.size, b.transform.lossyScale)),
                    CharacterController cc => string.Format(CultureInfo.InvariantCulture, "cc r{0:0.00} h{1:0.00} c{2} step{3:0.00} slope{4:0.0}", cc.radius, cc.height, F(cc.center), cc.stepOffset, cc.slopeLimit),
                    CapsuleCollider k => string.Format(CultureInfo.InvariantCulture, "capsule c{0} r{1:0.00} h{2:0.00}", F(k.transform.TransformPoint(k.center)), k.radius, k.height),
                    SphereCollider s => string.Format(CultureInfo.InvariantCulture, "sphere c{0} r{1:0.00}", F(s.transform.TransformPoint(s.center)), s.radius),
                    MeshCollider m => "mesh " + (m.sharedMesh != null ? m.sharedMesh.name : "null") + " p" + F(m.transform.position),
                    _ => c.GetType().Name
                };
                bool on = c.enabled && c.gameObject.activeInHierarchy;
                lines.Add(PathOf(c.transform) + " | " + LayerMask.LayerToName(c.gameObject.layer) + " | " + (on ? "on" : "off") + (c.isTrigger ? " trigger" : "") + " | " + shape);
            }
            lines.Sort(StringComparer.Ordinal);
            return string.Join("\n", lines) + "\n";
        }

        private static string DumpRenderers()
        {
            var lines = new List<string>();
            foreach (var r in Object.FindObjectsByType<Renderer>())
            {
                if (!r.enabled || !r.gameObject.activeInHierarchy) continue;
                string mesh = r is SkinnedMeshRenderer s ? (s.sharedMesh != null ? s.sharedMesh.name : "-") :
                    r.TryGetComponent<MeshFilter>(out var f) && f.sharedMesh != null ? f.sharedMesh.name : r.GetType().Name;
                var mats = new StringBuilder();
                foreach (var m in r.sharedMaterials) mats.Append(m != null ? m.name : "null").Append(',');
                lines.Add(PathOf(r.transform) + " | " + mesh + " | " + mats + " | b" + F(r.bounds.center) + " " + F(r.bounds.size) + " | shadow " + r.shadowCastingMode);
            }
            lines.Sort(StringComparer.Ordinal);
            return string.Join("\n", lines) + "\n";
        }
    }
}
