using System;
using System.IO;
using Games.ScrapToSkyline.Composition;
using Studio.Runtime.Input;
using Studio.Runtime.Movement;
using Studio.Runtime.Camera;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

namespace Games.ScrapToSkyline.Editor
{
    public static class MovementSetup
    {
        public static void Configure()
        {
            var scene = EditorSceneManager.OpenScene(ProjectSetup.YardPath);
            foreach (var root in scene.GetRootGameObjects())
                if (root.name == "M1bBlockout") throw new InvalidOperationException("M1b blockout already exists; refusing to duplicate or overwrite it.");
            var blockout = new GameObject("M1bBlockout");
            var workerMaterial = Material("MAT_GreyboxWorker", new Color(0.08f, 0.65f, 0.61f));
            var cartMaterial = Material("MAT_GreyboxCart", new Color(0.22f, 0.26f, 0.30f));
            var wallMaterial = Material("MAT_GreyboxBoundary", new Color(0.5f, 0.48f, 0.42f));
            var player = new GameObject("WorkerCart"); player.transform.SetParent(blockout.transform);
            player.layer = LayerMask.NameToLayer("Player");
            var controller = player.AddComponent<CharacterController>();
            controller.radius = 1.15f; controller.height = 2.4f; controller.center = new Vector3(0f, 1.2f, 0f);
            controller.skinWidth = 0.08f; controller.stepOffset = 0.15f; controller.minMoveDistance = 0f;
            Visual("WorkerProxy", PrimitiveType.Capsule, player.transform, new Vector3(0f, 0.7f, -0.55f), new Vector3(0.4f, 0.7f, 0.4f), workerMaterial);
            Visual("CartProxy", PrimitiveType.Cube, player.transform, new Vector3(0f, 0.45f, 0.25f), new Vector3(1.1f, 0.6f, 1.3f), cartMaterial);
            foreach (float x in new[] { -0.57f, 0.57f })
                foreach (float z in new[] { -0.25f, 0.75f })
                    Visual("WheelProxy", PrimitiveType.Sphere, player.transform, new Vector3(x, 0.18f, z), Vector3.one * 0.3f, cartMaterial);
            Wall("West", blockout.transform, new Vector3(-8.75f, 0.6f, 0f), new Vector3(0.5f, 1.2f, 22f), wallMaterial);
            Wall("East", blockout.transform, new Vector3(8.75f, 0.6f, 0f), new Vector3(0.5f, 1.2f, 22f), wallMaterial);
            Wall("North", blockout.transform, new Vector3(0f, 0.6f, 10.75f), new Vector3(18f, 1.2f, 0.5f), wallMaterial);
            Wall("South", blockout.transform, new Vector3(0f, 0.6f, -10.75f), new Vector3(18f, 1.2f, 0.5f), wallMaterial);
            var camera = GameObject.Find("MainCamera").GetComponent<UnityEngine.Camera>();
            camera.orthographicSize = 10f;
            camera.transform.position = new Vector3(0f, 16f, -11f);
            camera.gameObject.AddComponent<FollowCameraRig>().Configure(player.transform);
            var canvasObject = new GameObject("MovementUI", typeof(RectTransform), typeof(Canvas), typeof(GraphicRaycaster));
            canvasObject.transform.SetParent(blockout.transform);
            canvasObject.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
            var safe = Rect("SafeArea", canvasObject.transform); Stretch(safe);
            var body = Image("FloatingJoystick", canvasObject.transform, new Color(0f, 0f, 0f, 0.28f));
            body.raycastTarget = false;
            var thumb = Image("JoystickThumb", body.transform, new Color(1f, 1f, 1f, 0.65f)); thumb.raycastTarget = false;
            var input = blockout.AddComponent<PointerInputAdapter>(); input.Configure(body.rectTransform, thumb.rectTransform);
            body.gameObject.SetActive(false);
            var pause = Button("Pause", safe, new Vector2(-80f, -50f), new Vector2(1f, 1f));
            var panel = Image("PauseOverlay", safe, new Color(0f, 0f, 0f, 0.7f)); Stretch(panel.rectTransform);
            var resume = Button("Resume", panel.transform, Vector2.zero, new Vector2(0.5f, 0.5f));
            panel.gameObject.SetActive(false);
            blockout.AddComponent<YardControls>().Configure(input, pause, resume, panel.gameObject, safe);
            player.AddComponent<MovementMotor>().Configure(input, camera);
            var events = new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule)); events.transform.SetParent(blockout.transform);
            events.GetComponent<InputSystemUIInputModule>().AssignDefaultActions();
            if (!EditorSceneManager.SaveScene(scene)) throw new IOException("Cannot save M1b scene.");
            AssetDatabase.SaveAssets();
            Debug.Log("STS_M1B_SETUP_READY: additive worker/cart, input, camera, bounds and prototype pause UI.");
        }
        private static Material Material(string name, Color color)
        {
            string path = "Assets/Games/ScrapToSkyline/Content/Art/Materials/" + name + ".mat";
            var asset = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (asset != null) return asset;
            asset = new Material(Shader.Find("Universal Render Pipeline/Lit")) { color = color };
            AssetDatabase.CreateAsset(asset, path); return asset;
        }
        private static void Visual(string name, PrimitiveType type, Transform parent, Vector3 position, Vector3 scale, Material material)
        {
            var value = GameObject.CreatePrimitive(type); value.name = name; value.transform.SetParent(parent, false);
            value.transform.localPosition = position; value.transform.localScale = scale;
            UnityEngine.Object.DestroyImmediate(value.GetComponent<Collider>());
            value.GetComponent<Renderer>().sharedMaterial = material;
        }
        private static void Wall(string name, Transform parent, Vector3 position, Vector3 scale, Material material)
        {
            var value = GameObject.CreatePrimitive(PrimitiveType.Cube); value.name = name; value.transform.SetParent(parent, false);
            value.transform.localPosition = position; value.transform.localScale = scale;
            value.layer = LayerMask.NameToLayer("WorldObstacle"); value.GetComponent<Renderer>().sharedMaterial = material;
        }
        private static RectTransform Rect(string name, Transform parent)
        {
            var value = new GameObject(name, typeof(RectTransform)); value.transform.SetParent(parent, false); return value.GetComponent<RectTransform>();
        }
        private static void Stretch(RectTransform rect) { rect.anchorMin = Vector2.zero; rect.anchorMax = Vector2.one; rect.offsetMin = rect.offsetMax = Vector2.zero; }
        private static Image Image(string name, Transform parent, Color color)
        {
            var rect = Rect(name, parent); var image = rect.gameObject.AddComponent<Image>(); image.color = color; return image;
        }
        private static Button Button(string caption, Transform parent, Vector2 position, Vector2 anchor)
        {
            var image = Image(caption, parent, new Color(0.12f, 0.28f, 0.31f));
            image.rectTransform.anchorMin = image.rectTransform.anchorMax = anchor;
            image.rectTransform.anchoredPosition = position; image.rectTransform.sizeDelta = new Vector2(140f, 70f);
            var button = image.gameObject.AddComponent<Button>(); button.targetGraphic = image;
            var rect = Rect("PrototypeLabel", image.transform); Stretch(rect);
            var text = rect.gameObject.AddComponent<Text>(); text.text = caption; text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            text.fontSize = 24; text.color = Color.white; text.alignment = TextAnchor.MiddleCenter; text.raycastTarget = false;
            return button;
        }
    }
}
