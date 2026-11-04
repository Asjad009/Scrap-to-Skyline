using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

namespace Studio.Runtime.Input
{
    [DefaultExecutionOrder(-100)]
    public sealed class PointerInputAdapter : MonoBehaviour
    {
        [SerializeField] private RectTransform _base;
        [SerializeField] private RectTransform _thumb;
        [SerializeField, Range(0f, 1f)] private float _deadZone = 0.15f;
        [SerializeField, Range(0.2f, 1f)] private float _inputRegionHeight = 0.65f;
        private readonly List<RaycastResult> _hits = new List<RaycastResult>(8);
        private PointerEventData _eventData;
        private EventSystem _events;
        private TouchControl _touch;
        private bool _mouseOwned;
        private bool _requireRelease;
        private bool _suspended;
        private Vector2 _origin;
        public Vector2 Direction { get; private set; }
        public bool RequiresFreshPress => _requireRelease;
        public bool HasPointer => _touch != null || _mouseOwned;
        public bool Suspended
        {
            get => _suspended;
            set { _suspended = value; Cancel(); }
        }
        public void Configure(RectTransform body, RectTransform thumb) { _base = body; _thumb = thumb; }
        public void Cancel()
        {
            _touch = null;
            _mouseOwned = false;
            _requireRelease = true;
            Direction = Vector2.zero;
            if (_base != null) _base.gameObject.SetActive(false);
        }
        private void OnEnable() { Cancel(); }
        private void OnDisable() { Cancel(); }
        private void OnApplicationFocus(bool focused) { if (!focused) Cancel(); }
        private void OnApplicationPause(bool paused) { if (paused) Cancel(); }
        private void Update()
        {
            if (_suspended) return;
            if (_requireRelease)
            {
                if (Mouse.current != null && Mouse.current.leftButton.isPressed) return;
                if (Touchscreen.current != null)
                    foreach (var touch in Touchscreen.current.touches)
                        if (touch.press.isPressed) return;
                _requireRelease = false;
            }
            if (_touch != null)
            {
                if (!_touch.press.isPressed) { EndPointer(); return; }
                Drag(_touch.position.ReadValue()); return;
            }
            if (_mouseOwned)
            {
                if (Mouse.current == null || !Mouse.current.leftButton.isPressed) { EndPointer(); return; }
                Drag(Mouse.current.position.ReadValue()); return;
            }
            if (Touchscreen.current != null)
                foreach (var touch in Touchscreen.current.touches)
                    if (touch.press.wasPressedThisFrame && CanBegin(touch.position.ReadValue()))
                    { _touch = touch; Begin(touch.position.ReadValue()); return; }
            if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame && CanBegin(Mouse.current.position.ReadValue()))
            { _mouseOwned = true; Begin(Mouse.current.position.ReadValue()); }
        }
        private bool CanBegin(Vector2 position)
        {
            if (!Screen.safeArea.Contains(position) || position.y > Screen.height * _inputRegionHeight) return false;
            var events = EventSystem.current;
            if (events == null) return true;
            if (_eventData == null || _events != events) { _events = events; _eventData = new PointerEventData(events); }
            _eventData.position = position;
            _hits.Clear();
            events.RaycastAll(_eventData, _hits);
            return _hits.Count == 0;
        }
        private void Begin(Vector2 position)
        {
            _origin = position;
            if (_base != null) { _base.gameObject.SetActive(true); _base.position = position; }
            Drag(position);
        }
        private void Drag(Vector2 position)
        {
            float radius = Mathf.Max(32f, Mathf.Min(Screen.width, Screen.height) * 0.12f);
            Vector2 offset = Vector2.ClampMagnitude(position - _origin, radius);
            Vector2 value = offset / radius;
            Direction = value.magnitude <= _deadZone ? Vector2.zero : value.normalized * Mathf.InverseLerp(_deadZone, 1f, value.magnitude);
            if (_base != null) _base.sizeDelta = Vector2.one * radius * 2f;
            if (_thumb != null) { _thumb.sizeDelta = Vector2.one * radius * 0.7f; _thumb.position = _origin + offset; }
        }
        private void EndPointer()
        {
            _touch = null; _mouseOwned = false; Direction = Vector2.zero;
            if (_base != null) _base.gameObject.SetActive(false);
        }
    }
}
