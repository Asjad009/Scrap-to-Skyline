using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using Games.ScrapToSkyline.Composition;
using NUnit.Framework;
using Studio.Runtime.Input;
using Studio.Runtime.Movement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace Games.ScrapToSkyline.Tests
{
    public sealed class WorkerGameplayIntegrationTests
    {
        private Mouse _mouse;
        private InputSettings.BackgroundBehavior _priorBackground;
        private InputSettings.EditorInputBehaviorInPlayMode _priorEditorInput;
        private PointerInputAdapter _input;
        private MovementMotor _motor;
        private YardControls _controls;
        private GameObject _player;
        private Animator _animator;
        private WorkerGripIK _gripIK;
        private Vector2 Origin => new Vector2(Screen.width * 0.3f, Screen.height * 0.3f);

        [UnitySetUp]
        public IEnumerator SetUp()
        {
            _priorBackground = InputSystem.settings.backgroundBehavior;
            _priorEditorInput = InputSystem.settings.editorInputBehaviorInPlayMode;
            InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
            InputSystem.settings.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;

            yield return SceneManager.LoadSceneAsync("Yard_001");
            yield return null;

            _player = GameObject.Find("WorkerCart");
            Assert.That(_player, Is.Not.Null, "WorkerCart must exist in Yard_001.");

            _input = UnityEngine.Object.FindAnyObjectByType<PointerInputAdapter>();
            _motor = _player.GetComponent<MovementMotor>();
            _controls = UnityEngine.Object.FindAnyObjectByType<YardControls>();
            if (_controls != null) _controls.SetPaused(false);

            var worker = _player.transform.Find("Worker");
            if (worker != null)
            {
                _animator = worker.GetComponent<Animator>();
                _gripIK = worker.GetComponent<WorkerGripIK>();
            }

            _mouse = InputSystem.AddDevice<Mouse>();
            yield return MouseAt(Origin, false);
        }

        [UnityTearDown]
        public IEnumerator TearDown()
        {
            InputSystem.settings.backgroundBehavior = _priorBackground;
            InputSystem.settings.editorInputBehaviorInPlayMode = _priorEditorInput;
            if (_mouse != null)
                InputSystem.RemoveDevice(_mouse);
            yield return null;
        }

        [UnityTest]
        public IEnumerator WorkerVisualReplacesProxyInLiveYard()
        {
            var proxy = _player.transform.Find("WorkerProxy");
            Assert.That(proxy == null || !proxy.gameObject.activeInHierarchy, Is.True,
                "WorkerProxy must not be visible in Yard_001.");

            var worker = _player.transform.Find("Worker");
            Assert.That(worker, Is.Not.Null, "Worker.prefab instance must exist under WorkerCart.");
            Assert.That(worker.gameObject.activeSelf, Is.True, "Worker must be active.");

            Assert.That(_animator, Is.Not.Null, "Worker must have an Animator component.");
            Assert.That(_animator.runtimeAnimatorController, Is.Not.Null, "Animator must have a controller.");
            Assert.That(_animator.runtimeAnimatorController.name, Does.Contain("AC_Worker"));
            Assert.That(_animator.applyRootMotion, Is.False, "Worker Animator must have applyRootMotion disabled.");

            yield return new WaitForSeconds(0.1f);

            var pushHandle = _player.transform.Find("CartVisual/HandleGripLeft");
            Assert.That(pushHandle, Is.Not.Null, "CartKit must expose the worker handle grip.");
            Assert.That(_player.transform.InverseTransformPoint(pushHandle.position).y, Is.InRange(0.85f, 0.90f),
                "Push handle height must be tuned to match hand contact height (~0.88m).");

            var leftSocket = _gripIK.LeftSocket;
            var rightSocket = _gripIK.RightSocket;
            Assert.That(leftSocket, Is.Not.Null, "LeftHandSocket must exist.");
            Assert.That(rightSocket, Is.Not.Null, "RightHandSocket must exist.");
            Assert.That(leftSocket.localPosition.y, Is.InRange(0.85f, 0.90f));
            Assert.That(rightSocket.localPosition.y, Is.InRange(0.85f, 0.90f));
        }

        [UnityTest]
        public IEnumerator LocomotionSpeedDrivesAnimatorAndSettlesToIdle()
        {
            int speedHash = Animator.StringToHash("Speed");
            yield return new WaitForSeconds(0.2f);

            float initialSpeedParam = _animator.GetFloat(speedHash);
            Assert.That(initialSpeedParam, Is.LessThan(0.05f), "At rest, Animator Speed must be ~0 (Idle).");

            // Drive forward
            yield return MouseAt(Origin, true);
            yield return MouseAt(Origin + Vector2.up * 200f, true);
            yield return new WaitForSeconds(0.5f);

            float walkingSpeedParam = _animator.GetFloat(speedHash);
            Assert.That(walkingSpeedParam, Is.GreaterThan(1.5f), "While moving, Animator Speed must drive towards walk speed.");

            // Release input -> should decelerate and settle to idle
            yield return MouseAt(Origin, false);
            yield return new WaitForSeconds(0.5f);

            float settledSpeedParam = _animator.GetFloat(speedHash);
            Assert.That(settledSpeedParam, Is.LessThan(0.05f), "On input release, Animator Speed must settle back to ~0 (Idle).");

            // Test input suspension
            yield return MouseAt(Origin, true);
            yield return MouseAt(Origin + Vector2.up * 200f, true);
            yield return new WaitForSeconds(0.3f);
            Assert.That(_animator.GetFloat(speedHash), Is.GreaterThan(1.0f));

            _input.Suspended = true;
            yield return null;
            yield return null;
            Assert.That(_animator.GetFloat(speedHash), Is.LessThan(0.01f), "On input suspension, Animator Speed must immediately drop to 0.");

            _input.Suspended = false;
            yield return MouseAt(Origin, false);
        }

        [UnityTest]
        public IEnumerator HandGripDriftMeasuredAcrossLocomotionAndTurns()
        {
            var leftHand = _animator.GetBoneTransform(HumanBodyBones.LeftHand);
            var rightHand = _animator.GetBoneTransform(HumanBodyBones.RightHand);
            Assert.That(leftHand, Is.Not.Null, "Left hand bone must be accessible via Avatar.");
            Assert.That(rightHand, Is.Not.Null, "Right hand bone must be accessible via Avatar.");

            Vector3 expectedLeftLocal = new Vector3(0.17f, 0.88f, -0.40f);
            Vector3 expectedRightLocal = new Vector3(-0.17f, 0.88f, -0.40f);

            // 1. Measure RAW clip drift (IK disabled)
            if (_gripIK != null) _gripIK.PositionWeight = 0f;
            yield return null;

            yield return MeasureDriftOverDuration(0.6f, leftHand, rightHand, expectedLeftLocal, expectedRightLocal);
            var rawIdleDrift = _lastDrift;

            // Move to slow/medium walk
            yield return MouseAt(Origin, true);
            yield return MouseAt(Origin + Vector2.up * 100f, true);
            yield return new WaitForSeconds(0.3f);
            yield return MeasureDriftOverDuration(0.6f, leftHand, rightHand, expectedLeftLocal, expectedRightLocal);
            var rawSlowWalkDrift = _lastDrift;

            // Full speed walk
            yield return MouseAt(Origin + Vector2.up * 250f, true);
            yield return new WaitForSeconds(0.3f);
            yield return MeasureDriftOverDuration(0.6f, leftHand, rightHand, expectedLeftLocal, expectedRightLocal);
            var rawFullWalkDrift = _lastDrift;

            // Turn
            yield return MouseAt(Origin + new Vector2(250f, 100f), true);
            yield return new WaitForSeconds(0.3f);
            yield return MeasureDriftOverDuration(0.6f, leftHand, rightHand, expectedLeftLocal, expectedRightLocal);
            var rawTurnDrift = _lastDrift;

            yield return MouseAt(Origin, false);
            yield return new WaitForSeconds(0.3f);

            // 2. Measure WITH Hand IK enabled (IK enabled)
            if (_gripIK != null) _gripIK.PositionWeight = 1f;
            yield return null;

            yield return MeasureDriftOverDuration(0.6f, leftHand, rightHand, expectedLeftLocal, expectedRightLocal);
            var ikIdleDrift = _lastDrift;

            yield return MouseAt(Origin, true);
            yield return MouseAt(Origin + Vector2.up * 250f, true);
            yield return new WaitForSeconds(0.3f);
            yield return MeasureDriftOverDuration(0.6f, leftHand, rightHand, expectedLeftLocal, expectedRightLocal);
            var ikFullWalkDrift = _lastDrift;

            yield return MouseAt(Origin + new Vector2(250f, 100f), true);
            yield return new WaitForSeconds(0.3f);
            yield return MeasureDriftOverDuration(0.6f, leftHand, rightHand, expectedLeftLocal, expectedRightLocal);
            var ikTurnDrift = _lastDrift;

            yield return MouseAt(Origin, false);

            Debug.Log($"STS_DRIFT_REPORT_RAW_IDLE: MaxLeft={rawIdleDrift.maxL:F4}m, MaxRight={rawIdleDrift.maxR:F4}m, MeanLeft={rawIdleDrift.meanL:F4}m, MeanRight={rawIdleDrift.meanR:F4}m");
            Debug.Log($"STS_DRIFT_REPORT_RAW_SLOWWALK: MaxLeft={rawSlowWalkDrift.maxL:F4}m, MaxRight={rawSlowWalkDrift.maxR:F4}m, MeanLeft={rawSlowWalkDrift.meanL:F4}m, MeanRight={rawSlowWalkDrift.meanR:F4}m");
            Debug.Log($"STS_DRIFT_REPORT_RAW_FULLWALK: MaxLeft={rawFullWalkDrift.maxL:F4}m, MaxRight={rawFullWalkDrift.maxR:F4}m, MeanLeft={rawFullWalkDrift.meanL:F4}m, MeanRight={rawFullWalkDrift.meanR:F4}m");
            Debug.Log($"STS_DRIFT_REPORT_RAW_TURN: MaxLeft={rawTurnDrift.maxL:F4}m, MaxRight={rawTurnDrift.maxR:F4}m, MeanLeft={rawTurnDrift.meanL:F4}m, MeanRight={rawTurnDrift.meanR:F4}m");

            Debug.Log($"STS_DRIFT_REPORT_IK_IDLE: MaxLeft={ikIdleDrift.maxL:F4}m, MaxRight={ikIdleDrift.maxR:F4}m, MeanLeft={ikIdleDrift.meanL:F4}m, MeanRight={ikIdleDrift.meanR:F4}m");
            Debug.Log($"STS_DRIFT_REPORT_IK_FULLWALK: MaxLeft={ikFullWalkDrift.maxL:F4}m, MaxRight={ikFullWalkDrift.maxR:F4}m, MeanLeft={ikFullWalkDrift.meanL:F4}m, MeanRight={ikFullWalkDrift.meanR:F4}m");
            Debug.Log($"STS_DRIFT_REPORT_IK_TURN: MaxLeft={ikTurnDrift.maxL:F4}m, MaxRight={ikTurnDrift.maxR:F4}m, MeanLeft={ikTurnDrift.meanL:F4}m, MeanRight={ikTurnDrift.meanR:F4}m");

            Assert.That(ikFullWalkDrift.maxL, Is.LessThan(0.015f), "IK must hold Left Hand firmly to handle socket (< 1.5cm).");
            Assert.That(ikFullWalkDrift.maxR, Is.LessThan(0.015f), "IK must hold Right Hand firmly to handle socket (< 1.5cm).");
            Assert.That(ikTurnDrift.maxL, Is.LessThan(0.015f), "IK must hold Left Hand firmly during turns (< 1.5cm).");
            Assert.That(ikTurnDrift.maxR, Is.LessThan(0.015f), "IK must hold Right Hand firmly during turns (< 1.5cm).");
        }

        [UnityTest]
        public IEnumerator ProduceYardCaptureLogs()
        {
            var sb = new StringBuilder();
            sb.AppendLine("=== STS_YARD_CAPTURE_BEGIN ===");

            // Capture Idle sequence
            sb.AppendLine("--- SEQUENCE: IDLE ---");
            for (int i = 0; i < 4; i++)
            {
                yield return new WaitForSeconds(0.1f);
                sb.AppendLine(FormatCaptureFrame("IDLE", i));
            }

            // Capture Walk sequence
            yield return MouseAt(Origin, true);
            yield return MouseAt(Origin + Vector2.up * 200f, true);
            yield return new WaitForSeconds(0.2f);

            sb.AppendLine("--- SEQUENCE: WALK ---");
            for (int i = 0; i < 6; i++)
            {
                yield return new WaitForSeconds(0.1f);
                sb.AppendLine(FormatCaptureFrame("WALK", i));
            }

            // Capture Turn sequence
            yield return MouseAt(Origin + new Vector2(200f, 200f), true);
            sb.AppendLine("--- SEQUENCE: TURN ---");
            for (int i = 0; i < 6; i++)
            {
                yield return new WaitForSeconds(0.1f);
                sb.AppendLine(FormatCaptureFrame("TURN", i));
            }

            yield return MouseAt(Origin, false);
            sb.AppendLine("=== STS_YARD_CAPTURE_END ===");
            Debug.Log(sb.ToString());
        }

        private string FormatCaptureFrame(string state, int frame)
        {
            var leftHand = _animator.GetBoneTransform(HumanBodyBones.LeftHand);
            var rightHand = _animator.GetBoneTransform(HumanBodyBones.RightHand);
            Vector3 leftLoc = leftHand != null ? _player.transform.InverseTransformPoint(leftHand.position) : Vector3.zero;
            Vector3 rightLoc = rightHand != null ? _player.transform.InverseTransformPoint(rightHand.position) : Vector3.zero;

            var cc = _player.GetComponent<CharacterController>();
            float planarVel = cc != null ? Vector3.ProjectOnPlane(cc.velocity, Vector3.up).magnitude : 0f;
            float animSpeed = _animator.GetFloat(Animator.StringToHash("Speed"));

            return $"FRAME {state}_{frame:D2} | CartPos={_player.transform.position:F2} | CartRotY={_player.transform.eulerAngles.y:F1}deg | Speed={planarVel:F2}m/s | AnimSpeed={animSpeed:F2} | HandL_Local={leftLoc:F3} | HandR_Local={rightLoc:F3}";
        }

        private struct DriftResult
        {
            public float maxL, maxR, meanL, meanR;
        }

        private IEnumerator MeasureDriftOverDuration(float duration, Transform handL, Transform handR, Vector3 targetL, Vector3 targetR)
        {
            float elapsed = 0f;
            float sumL = 0f, sumR = 0f;
            float maxL = 0f, maxR = 0f;
            int count = 0;

            while (elapsed < duration)
            {
                yield return null;
                elapsed += Time.deltaTime;
                count++;

                Vector3 curL = _player.transform.InverseTransformPoint(handL.position);
                Vector3 curR = _player.transform.InverseTransformPoint(handR.position);

                float dL = Vector3.Distance(curL, targetL);
                float dR = Vector3.Distance(curR, targetR);

                sumL += dL;
                sumR += dR;
                if (dL > maxL) maxL = dL;
                if (dR > maxR) maxR = dR;
            }

            var res = new DriftResult
            {
                maxL = maxL,
                maxR = maxR,
                meanL = count > 0 ? sumL / count : 0f,
                meanR = count > 0 ? sumR / count : 0f
            };
            // Return through wrapper
            _lastDrift = res;
        }

        private DriftResult _lastDrift;
        private IEnumerator MeasureDriftOverDurationWrapper(float duration, Transform handL, Transform handR, Vector3 targetL, Vector3 targetR)
        {
            yield return MeasureDriftOverDuration(duration, handL, handR, targetL, targetR);
        }

        private IEnumerator MouseAt(Vector2 position, bool pressed)
        {
            InputSystem.QueueStateEvent(_mouse, new MouseState { position = position, buttons = (ushort)(pressed ? 1 : 0) });
            yield return null;
            yield return null;
        }
    }
}
