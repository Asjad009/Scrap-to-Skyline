using System;
using System.Collections;
using System.IO;
using System.Collections.Generic;
using System.Reflection;
using Games.ScrapToSkyline.Composition;
using Games.ScrapToSkyline.Gameplay;
using NUnit.Framework;
using Studio.Core.Inventory;
using Studio.Runtime.Collection;
using Studio.Runtime.Movement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using Object = UnityEngine.Object;

namespace Games.ScrapToSkyline.Tests
{
    public sealed class CartGameplayTests
    {
        private string _directory;
        private Transform _player;
        private Transform _cart;
        private void UseSave(Scene scene, LoadSceneMode mode)
        {
            Object.FindAnyObjectByType<BenchObjective>().SaveDirectory = _directory;
        }

        [UnitySetUp]
        public IEnumerator SetUp()
        {
            _directory = Path.Combine(Path.GetTempPath(), "STSCart-" + Guid.NewGuid().ToString("N"));
            SceneManager.sceneLoaded += UseSave;
            yield return SceneManager.LoadSceneAsync("Yard_001");
            yield return null;
            Object.FindAnyObjectByType<YardControls>().SetPaused(false);
            _player = GameObject.Find("WorkerCart").transform;
            _player.GetComponent<MovementMotor>().enabled = false;
            _cart = _player.Find("CartVisual");
            Assert.That(_cart, Is.Not.Null, "The saved yard must install the imported CartKit prefab.");
        }

        [UnityTearDown]
        public IEnumerator TearDown()
        {
            Time.timeScale = 1f;
            SceneManager.sceneLoaded -= UseSave;
            var objective = Object.FindAnyObjectByType<BenchObjective>();
            if (objective != null) Object.DestroyImmediate(objective);
            yield return null;
        }

        [UnityTest]
        public IEnumerator KitReplacesProxiesAndTwelveCargoPiecesFitInsideBed()
        {
            Assert.That(_player.Find("CartProxy").gameObject.activeSelf, Is.False);
            foreach (Transform child in _player)
                if (child.name.StartsWith("WheelProxy", StringComparison.Ordinal))
                    Assert.That(child.gameObject.activeSelf, Is.False);
            Assert.That(_player.Find("Push handle"), Is.Null, "Runtime fallback must not duplicate imported geometry.");
            Assert.That(_cart.GetComponentsInChildren<Renderer>().Length, Is.EqualTo(5));
            Assert.That(_cart.GetComponentsInChildren<Collider>().Length, Is.Zero);
            Assert.That(_cart.GetComponentsInChildren<Rigidbody>().Length, Is.Zero);
            int triangles = 0; float maxRadius = 0f;
            var materials = new HashSet<Material>();
            foreach (var filter in _cart.GetComponentsInChildren<MeshFilter>())
            {
                triangles += filter.sharedMesh.triangles.Length / 3;
                materials.Add(filter.GetComponent<Renderer>().sharedMaterial);
                foreach (var vertex in filter.sharedMesh.vertices)
                {
                    Vector3 point = _player.InverseTransformPoint(filter.transform.TransformPoint(vertex));
                    maxRadius = Mathf.Max(maxRadius, new Vector2(point.x, point.z).magnitude);
                }
            }
            Debug.Log($"STS_CART_GEOMETRY: triangles={triangles}, renderers=5, materials={materials.Count}, radialExtent={maxRadius:F5}, controllerRadius={_player.GetComponent<CharacterController>().radius:F2}");
            Assert.That(triangles, Is.LessThanOrEqualTo(2000));
            Assert.That(materials.Count, Is.EqualTo(1));
            Assert.That(maxRadius, Is.LessThanOrEqualTo(_player.GetComponent<CharacterController>().radius), "Cart geometry must remain within the existing collision footprint.");
            var grip = _player.GetComponentInChildren<WorkerGripIK>();
            Assert.That(grip.LeftSocket, Is.SameAs(_cart.Find("HandleGripLeft")));
            Assert.That(grip.RightSocket, Is.SameAs(_cart.Find("HandleGripRight")));
            var inventory = Object.FindAnyObjectByType<CollectService>().Inventory;
            inventory.ReturnAll();
            Assert.That(inventory.TryAdd(MaterialType.Wood, 6).Accepted, Is.True);
            Assert.That(inventory.TryAdd(MaterialType.Metal, 6).Accepted, Is.True);
            yield return new WaitForSeconds(0.3f);
            var cargo = _player.Find("HeldMaterialStack");
            Assert.That(cargo.childCount, Is.EqualTo(12));
            Assert.That(Vector3.Distance(cargo.position, _cart.Find("CargoBedAnchor").position), Is.LessThan(0.001f));
            foreach (Transform item in cargo)
            {
                var points = item.GetComponent<MeshFilter>().sharedMesh.vertices;
                var bounds = new Bounds(_player.InverseTransformPoint(item.TransformPoint(points[0])), Vector3.zero);
                foreach (var point in points) bounds.Encapsulate(_player.InverseTransformPoint(item.TransformPoint(point)));
                Vector3 center = bounds.center;
                Vector3 half = bounds.extents;
                Assert.That(center.y - half.y, Is.GreaterThanOrEqualTo(0.355f));
                Assert.That(Mathf.Abs(center.x) + half.x, Is.LessThanOrEqualTo(0.45f));
                Assert.That(center.z - half.z, Is.GreaterThanOrEqualTo(-0.30f));
                Assert.That(center.z + half.z, Is.LessThanOrEqualTo(0.82f));
            }
            Capture("00-full-cargo");
            var camera = Camera.main;
            Vector3 cameraPosition = camera.transform.position;
            Quaternion cameraRotation = camera.transform.rotation;
            float size = camera.orthographicSize, fov = camera.fieldOfView;
            var canvases = Object.FindObjectsByType<Canvas>(FindObjectsSortMode.None);
            var enabled = Array.ConvertAll(canvases, c => c.enabled);
            try
            {
                foreach (var canvas in canvases) canvas.enabled = false;
                camera.orthographicSize = 1.65f; camera.fieldOfView = 24f;
                camera.transform.position = _player.position + new Vector3(2.7f, 3.2f, -4f);
                camera.transform.LookAt(_player.position + Vector3.up * 0.55f);
                Capture("00-cart-closeup");
            }
            finally
            {
                camera.transform.SetPositionAndRotation(cameraPosition, cameraRotation);
                camera.orthographicSize = size; camera.fieldOfView = fov;
                for (int i = 0; i < canvases.Length; i++) canvases[i].enabled = enabled[i];
            }
            inventory.ReturnAll();
            yield return null; yield return null;
            Assert.That(cargo.childCount, Is.Zero);
            Assert.That(_cart.gameObject.activeSelf, Is.True);
        }

        private static void Capture(string name)
        {
            typeof(PlayableYardTests).GetMethod("CaptureHudScreenshot", BindingFlags.Static | BindingFlags.NonPublic)
                .Invoke(null, new object[] { name, 960 });
        }

        [UnityTest]
        public IEnumerator MirroredWheelsRollWithTravelAndIgnorePauseTeleportAndIdle()
        {
            var left = _cart.Find("Wheel_FL"); var right = _cart.Find("Wheel_FR");
            Quaternion leftRest = left.localRotation, rightRest = right.localRotation;
            Vector3 previous = _player.position;
            _player.position += _player.forward * 0.09f;
            yield return null; yield return null;
            float degrees = Vector3.Distance(previous, _player.position) / 0.18f * Mathf.Rad2Deg;
            Assert.That(Quaternion.Angle(left.localRotation, Quaternion.AngleAxis(degrees, Vector3.right) * leftRest), Is.LessThan(0.1f));
            Assert.That(Quaternion.Angle(right.localRotation, Quaternion.AngleAxis(degrees, Vector3.right) * rightRest), Is.LessThan(0.1f));
            leftRest = left.localRotation; rightRest = right.localRotation;
            yield return null; yield return null;
            Assert.That(Quaternion.Angle(leftRest, left.localRotation), Is.LessThan(0.01f), "Idle wheels must stop.");
            _player.position += Vector3.forward * 5f;
            yield return null; yield return null;
            Assert.That(Quaternion.Angle(leftRest, left.localRotation), Is.LessThan(0.01f), "Teleport must not spin wheels.");
            Time.timeScale = 0f;
            _player.position += _player.forward * 0.09f;
            yield return null; yield return null;
            Time.timeScale = 1f;
            yield return null; yield return null;
            Assert.That(Quaternion.Angle(rightRest, right.localRotation), Is.LessThan(0.01f), "Paused displacement must not accumulate a resume jump.");
            _player.position -= _player.forward * 0.09f;
            yield return null; yield return null;
            Assert.That(Quaternion.Angle(left.localRotation, Quaternion.AngleAxis(-degrees, Vector3.right) * leftRest), Is.LessThan(0.1f));
        }
    }
}
