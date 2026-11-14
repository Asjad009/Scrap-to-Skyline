using Studio.Runtime.Input;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Games.ScrapToSkyline.Composition
{
    public sealed class YardControls : MonoBehaviour
    {
        [SerializeField] private PointerInputAdapter _input;
        [SerializeField] private Button _pauseButton;
        [SerializeField] private Button _resumeButton;
        [SerializeField] private GameObject _pausePanel;
        [SerializeField] private RectTransform _safeArea;
        private Rect _lastSafeArea;
        private bool _upgradePanelOpen;
        public bool IsPaused { get; private set; }
        public void SetUpgradePanelOpen(bool open)
        {
            _upgradePanelOpen = open;
            _input.Suspended = IsPaused || open;
        }
        public void Configure(PointerInputAdapter input, Button pause, Button resume, GameObject panel, RectTransform safeArea)
        { _input = input; _pauseButton = pause; _resumeButton = resume; _pausePanel = panel; _safeArea = safeArea; }
        private void Start()
        {
            _pauseButton.onClick.AddListener(TogglePause);
            _resumeButton.onClick.AddListener(TogglePause);
            SetPaused(false);
            ApplySafeArea();
        }
        private void Update()
        {
            if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
            {
                if (FindFirstObjectByType<Games.ScrapToSkyline.Gameplay.UIManager>() == null)
                    TogglePause();
            }
            if (_lastSafeArea != Screen.safeArea) ApplySafeArea();
        }
        private void TogglePause() { SetPaused(!IsPaused); }
        public void SetPaused(bool paused)
        {
            IsPaused = paused;
            _input.Suspended = paused || _upgradePanelOpen;
            _pausePanel.SetActive(paused);
            _pauseButton.gameObject.SetActive(!paused);
            Time.timeScale = paused ? 0f : 1f;
        }
        private void ApplySafeArea()
        {
            _lastSafeArea = Screen.safeArea;
            _safeArea.anchorMin = _lastSafeArea.min / new Vector2(Screen.width, Screen.height);
            _safeArea.anchorMax = _lastSafeArea.max / new Vector2(Screen.width, Screen.height);
            _safeArea.offsetMin = _safeArea.offsetMax = Vector2.zero;
        }
        private void OnApplicationFocus(bool focused) { if (!focused && _input != null) SetPaused(true); }
        private void OnApplicationPause(bool paused) { if (paused && _input != null) SetPaused(true); }
        private void OnDestroy()
        {
            if (_pauseButton != null) _pauseButton.onClick.RemoveListener(TogglePause);
            if (_resumeButton != null) _resumeButton.onClick.RemoveListener(TogglePause);
            Time.timeScale = 1f;
        }
    }
}
