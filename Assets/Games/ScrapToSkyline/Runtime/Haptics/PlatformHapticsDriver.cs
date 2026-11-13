using UnityEngine;
using UnityEngine.InputSystem;

namespace Games.ScrapToSkyline.Haptics
{
    public sealed class PlatformHapticsDriver : IHapticsDriver
    {
        private readonly MonoBehaviour _coroutineHost;
        private Coroutine _gamepadStopRoutine;

        public PlatformHapticsDriver(MonoBehaviour coroutineHost = null)
        {
            _coroutineHost = coroutineHost;
        }

        public bool IsSupported
        {
            get
            {
                if (Application.isMobilePlatform)
                    return true;

                if (Gamepad.current != null)
                    return true;

                return false;
            }
        }

        public void Vibrate(float durationSeconds, float intensity)
        {
            intensity = Mathf.Clamp01(intensity);
            durationSeconds = Mathf.Clamp(durationSeconds, 0.02f, 0.5f);

            if (Application.isMobilePlatform)
            {
                try
                {
                    Handheld.Vibrate();
                }
                catch
                {
                }
            }

            var pad = Gamepad.current;
            if (pad != null)
            {
                try
                {
                    float lowFreq = intensity * 0.75f;
                    float highFreq = intensity;
                    pad.SetMotorSpeeds(lowFreq, highFreq);

                    if (_coroutineHost != null && _coroutineHost.isActiveAndEnabled)
                    {
                        if (_gamepadStopRoutine != null)
                        {
                            _coroutineHost.StopCoroutine(_gamepadStopRoutine);
                        }
                        _gamepadStopRoutine = _coroutineHost.StartCoroutine(StopGamepadAfterDelay(durationSeconds));
                    }
                }
                catch
                {
                }
            }
        }

        public void Stop()
        {
            var pad = Gamepad.current;
            if (pad != null)
            {
                try
                {
                    pad.SetMotorSpeeds(0f, 0f);
                }
                catch
                {
                }
            }

            if (_coroutineHost != null && _gamepadStopRoutine != null)
            {
                try
                {
                    _coroutineHost.StopCoroutine(_gamepadStopRoutine);
                }
                catch
                {
                }
                _gamepadStopRoutine = null;
            }
        }

        private System.Collections.IEnumerator StopGamepadAfterDelay(float delay)
        {
            yield return new WaitForSecondsRealtime(delay);
            Stop();
        }
    }
}
