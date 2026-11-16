using System.Collections;
using Games.ScrapToSkyline.Composition;
using NUnit.Framework;
using Studio.Runtime.Input;
using Studio.Runtime.Movement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace Games.ScrapToSkyline.Tests
{
    public sealed class MovementTests
    {
        private Mouse _mouse;
        private Touchscreen _touchscreen;
        private Keyboard _keyboard;
        private InputSettings.BackgroundBehavior _priorBackground;
        private InputSettings.EditorInputBehaviorInPlayMode _priorEditorInput;
        private PointerInputAdapter _input;
        private MovementMotor _motor;
        private YardControls _controls;
        private Vector2 Origin => new Vector2(Screen.width * 0.3f, Screen.height * 0.3f);
        [UnitySetUp]
        public IEnumerator SetUp()
        {
            // Synthetic input must reach the Game view in an unfocused batch-mode Editor.
            // Restore both settings after every case; production focus handling stays intact.
            _priorBackground = InputSystem.settings.backgroundBehavior;
            _priorEditorInput = InputSystem.settings.editorInputBehaviorInPlayMode;
            InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
            InputSystem.settings.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
            yield return SceneManager.LoadSceneAsync("Bootstrap");
            float deadline = Time.realtimeSinceStartup + 15f;
            while (SceneManager.GetActiveScene().name != "Yard_001" && Time.realtimeSinceStartup < deadline) yield return null;
            Assert.That(SceneManager.GetActiveScene().name, Is.EqualTo("Yard_001"));
            yield return null;
            _input = Object.FindAnyObjectByType<PointerInputAdapter>();
            _motor = Object.FindAnyObjectByType<MovementMotor>();
            _controls = Object.FindAnyObjectByType<YardControls>();
            Assert.That(_input, Is.Not.Null); Assert.That(_motor, Is.Not.Null);
            _controls.SetPaused(false);
            _mouse = InputSystem.AddDevice<Mouse>();
            _keyboard = InputSystem.AddDevice<Keyboard>();
            yield return MouseAt(Origin, false);
        }
        [UnityTest]
        public IEnumerator DragMovesInScreenDirectionStopsAndCollidesWithBoundary()
        {
            Vector3 start = _motor.transform.position;
            var camera = UnityEngine.Camera.main;
            camera.aspect = 0.45f; // Tall portrait coverage, independent of the batch Game view size.
            yield return null; // Allow the portrait presentation to settle after an aspect change.
            float initialScreenY = camera.WorldToViewportPoint(start).y;
            Quaternion rotation = camera.transform.rotation;
            float fov = camera.fieldOfView;
            Assert.That(camera.orthographic, Is.False, "Gameplay camera is a narrow-FOV perspective camera.");
            yield return MouseAt(Origin, true);
            yield return MouseAt(Origin + Vector2.up * 200f, true);
            yield return new WaitForSeconds(0.3f);
            Assert.That(_motor.transform.position.z, Is.GreaterThan(start.z + 0.3f));
            Assert.That(camera.WorldToViewportPoint(_motor.transform.position).y, Is.GreaterThan(initialScreenY));
            yield return MouseAt(Origin, false);
            yield return new WaitForSeconds(0.25f);
            Vector3 stopped = _motor.transform.position;
            yield return new WaitForSeconds(0.15f);
            Assert.That(Vector3.Distance(stopped, _motor.transform.position), Is.LessThan(0.03f));
            yield return MouseAt(Origin, true);
            yield return MouseAt(Origin + Vector2.right * 200f, true);
            yield return new WaitForSeconds(2.7f);
            Assert.That(_motor.transform.position.x, Is.InRange(7f, 7.5f));
            Assert.That(_motor.transform.position.y, Is.InRange(-0.1f, 0.1f));
            yield return MouseAt(Origin + new Vector2(200f, 200f), true);
            yield return new WaitForSeconds(3.3f);
            Assert.That(_motor.transform.position.z, Is.InRange(9f, 9.6f));
            Assert.That(camera.WorldToViewportPoint(_motor.transform.position + Vector3.right * 1.15f).x, Is.LessThan(1f), "The whole footprint must remain visible in tall portrait at a corner.");
            yield return MouseAt(Origin - new Vector2(200f, 200f), true);
            yield return new WaitForSeconds(0.5f);
            Assert.That(_motor.transform.position.x, Is.LessThan(7f));
            Assert.That(_motor.transform.position.z, Is.LessThan(9f), "Cart must leave the corner without getting stuck.");
            Assert.That(camera.transform.rotation, Is.EqualTo(rotation));
            Assert.That(camera.fieldOfView, Is.EqualTo(fov));
            Assert.That(Object.FindObjectsByType<UnityEngine.EventSystems.EventSystem>().Length, Is.EqualTo(1));
        }
        [UnityTest]
        public IEnumerator UIWinsAndFocusLossRequiresNewPress()
        {
            var blocker = new GameObject("TestUIBlocker", typeof(RectTransform), typeof(Image));
            blocker.transform.SetParent(GameObject.Find("MovementUI").transform, false);
            var rect = blocker.GetComponent<RectTransform>(); rect.sizeDelta = new Vector2(120f,120f); rect.position = Origin;
            Canvas.ForceUpdateCanvases();
            yield return MouseAt(Origin, true);
            yield return MouseAt(Origin + Vector2.right * 200f, true);
            Assert.That(_input.HasPointer, Is.False, "UI presses must not become gameplay drags.");
            Object.Destroy(blocker);
            yield return MouseAt(Origin, false);
            yield return MouseAt(Origin, true);
            yield return MouseAt(Origin + Vector2.right * 200f, true);
            Assert.That(_input.Direction.x, Is.GreaterThan(0.9f));
            _input.SendMessage("OnApplicationFocus", false);
            _input.SendMessage("OnApplicationFocus", true);
            yield return null;
            Assert.That(_input.Direction, Is.EqualTo(Vector2.zero));
            Assert.That(_input.HasPointer, Is.False);
            Assert.That(_controls.IsPaused, Is.True, "Focus loss opens the pause overlay.");
            Vector2 resumePosition = new Vector2(Screen.width * 0.5f, Screen.height * 0.5f);
            yield return MouseAt(resumePosition, false);
            yield return MouseAt(resumePosition, true);
            yield return MouseAt(resumePosition, false);
            Assert.That(_controls.IsPaused, Is.False, "The real Resume button must release the overlay.");
            yield return MouseAt(Origin, false);
            yield return MouseAt(Origin, true);
            yield return MouseAt(Origin + Vector2.up * 200f, true);
            Assert.That(_input.Direction.y, Is.GreaterThan(0.9f));
            InputSystem.QueueStateEvent(_keyboard, new KeyboardState(Key.Escape));
            yield return null; yield return null;
            Assert.That(_controls.IsPaused, Is.True);
            Vector3 paused = _motor.transform.position;
            yield return new WaitForSecondsRealtime(0.1f);
            Assert.That(_motor.transform.position, Is.EqualTo(paused));
            InputSystem.QueueStateEvent(_keyboard, new KeyboardState());
            yield return null; yield return null;
            InputSystem.QueueStateEvent(_keyboard, new KeyboardState(Key.Escape));
            yield return null; yield return null;
            Assert.That(_controls.IsPaused, Is.False);
            Assert.That(_input.HasPointer, Is.False, "Resume cannot reuse a held pointer.");
        }
        [UnityTest]
        public IEnumerator SecondTouchCannotStealAnOwnedJoystick()
        {
            _touchscreen = InputSystem.AddDevice<Touchscreen>();
            yield return Touch(1, Origin, UnityEngine.InputSystem.TouchPhase.Began);
            yield return Touch(1, Origin + Vector2.right * 200f, UnityEngine.InputSystem.TouchPhase.Moved);
            yield return Touch(2, Origin + Vector2.down * 100f, UnityEngine.InputSystem.TouchPhase.Began);
            Assert.That(_input.Direction.x, Is.GreaterThan(0.9f));
            Assert.That(Mathf.Abs(_input.Direction.y), Is.LessThan(0.01f));
            yield return Touch(1, Origin, UnityEngine.InputSystem.TouchPhase.Ended);
            Assert.That(_input.Direction, Is.EqualTo(Vector2.zero));
            yield return Touch(2, Origin + Vector2.up * 200f, UnityEngine.InputSystem.TouchPhase.Moved);
            Assert.That(_input.HasPointer, Is.False, "A previously held second touch must begin again.");
        }
        private IEnumerator MouseAt(Vector2 point, bool pressed)
        {
            InputSystem.QueueStateEvent(_mouse, new MouseState { position = point, buttons = (ushort)(pressed ? 1 : 0) });
            yield return null; yield return null;
        }
        private IEnumerator Touch(int id, Vector2 point, UnityEngine.InputSystem.TouchPhase phase)
        {
            InputSystem.QueueStateEvent(_touchscreen, new TouchState { touchId = id, position = point, phase = phase });
            yield return null; yield return null;
        }
        [UnityTearDown]
        public IEnumerator TearDown()
        {
            if (_mouse != null) InputSystem.RemoveDevice(_mouse);
            if (_keyboard != null) InputSystem.RemoveDevice(_keyboard);
            if (_touchscreen != null) InputSystem.RemoveDevice(_touchscreen);
            foreach (var root in Object.FindObjectsByType<GameBootstrap>()) Object.Destroy(root.gameObject);
            Time.timeScale = 1f;
            InputSystem.settings.backgroundBehavior = _priorBackground;
            InputSystem.settings.editorInputBehaviorInPlayMode = _priorEditorInput;
            yield return null;
        }
    }
}
