using Studio.Core.Inventory;
using UnityEngine;
using UnityEngine.Rendering;

namespace Games.ScrapToSkyline.Gameplay
{
    // Presentation only: this component never mutates inventory, progress or saves.
    public sealed class DeliveryBuildFeedback : MonoBehaviour
    {
        private const int Segments = 48;
        private readonly Color[] _colors = { new Color(1f, .63f, .18f), new Color(.12f, .85f, 1f), new Color(.25f, 1f, .55f) };
        private readonly string[] _names = { "BENCH", "AWNING", "PAVILION" };
        private readonly GameObject[] _rings = new GameObject[3];
        private readonly LineRenderer[] _fills = new LineRenderer[3];
        private readonly Vector3[][] _circles = new Vector3[3][];
        private readonly Transform[][] _parts = new Transform[3][];
        private readonly Vector3[][] _positions = new Vector3[3][];
        private readonly bool[][] _movable = new bool[3][];
        private readonly Vector3[][] _scales = new Vector3[3][];
        private Transform[] _pads;
        private TextMesh _caption;
        private Camera _camera;
        private int _animated = -1;
        private float _animationTime;
        private float _captionTime;
        private Vector3 _captionStart;
        private int _captionJob = -1;
        private MaterialType _captionMaterial;
        private int _amount;
        private bool _completionCaption;

        public bool ReducedEffects { get; set; }
        public int VisibleJob { get; private set; } = -1;
        public float DwellFill { get; private set; }
        public int ConfirmedCueCount { get; private set; }
        public bool IsAnimating => _animated >= 0;
        public string Caption => _caption != null ? _caption.text : string.Empty;

        public void Configure(Transform[] pads, Transform[] structures, Material material)
        {
            _pads = pads;
            _camera = Camera.main;
            for (int j = 0; j < 3; j++)
            {
                _rings[j] = new GameObject(_names[j] + " delivery progress");
                _rings[j].transform.SetParent(transform, false);
                _circles[j] = new Vector3[Segments + 1];
                for (int i = 0; i <= Segments; i++)
                {
                    float angle = i * Mathf.PI * 2f / Segments;
                    _circles[j][i] = pads[j].position + new Vector3(Mathf.Cos(angle) * 1.4f, .095f, Mathf.Sin(angle) * 1.4f);
                }
                var track = Line("Range", _rings[j].transform, material, new Color(.21f, .28f, .30f), .075f);
                track.positionCount = Segments + 1;
                track.SetPositions(_circles[j]);
                _fills[j] = Line("Dwell", _rings[j].transform, material, _colors[j], .10f);
                _fills[j].enabled = false;
                _rings[j].SetActive(false);
                var renderers = structures[j].GetComponentsInChildren<MeshRenderer>(true);
                _parts[j] = new Transform[renderers.Length];
                _movable[j] = new bool[renderers.Length];
                _positions[j] = new Vector3[renderers.Length];
                _scales[j] = new Vector3[renderers.Length];
                for (int i = 0; i < renderers.Length; i++)
                {
                    var part = renderers[i].transform;
                    _parts[j][i] = part;
                    var collider = part.GetComponent<Collider>();
                    _movable[j][i] = collider == null || !collider.enabled;
                    _positions[j][i] = part.localPosition;
                    _scales[j][i] = part.localScale;
                }
            }
            var label = new GameObject("Confirmed delivery cue", typeof(TextMesh));
            label.transform.SetParent(transform, false);
            _caption = label.GetComponent<TextMesh>();
            _caption.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            label.GetComponent<MeshRenderer>().sharedMaterial = _caption.font.material;
            _caption.fontSize = 48;
            _caption.characterSize = .07f;
            _caption.anchor = TextAnchor.MiddleCenter;
            _caption.alignment = TextAlignment.Center;
            label.SetActive(false);
        }

        public void SetDelivery(int job, bool onPad, bool eligible, float dwell, bool saving, bool paused)
        {
            VisibleJob = paused ? -1 : job;
            DwellFill = job >= 0 && !paused && (saving || (onPad && eligible)) ? (saving ? 1f : Mathf.Clamp01(dwell)) : 0f;
            for (int j = 0; j < 3; j++)
            {
                if (_rings[j] == null) continue;
                _rings[j].SetActive(j == VisibleJob);
                if (j != VisibleJob) continue;
                var line = _fills[j];
                line.enabled = DwellFill > .001f;
                int count = Mathf.Clamp(Mathf.CeilToInt(DwellFill * Segments) + 1, 2, Segments + 1);
                line.positionCount = count;
                for (int i = 0; i < count; i++) line.SetPosition(i, _circles[j][i]);
            }
        }

        public void ConfirmDelivery(int job, MaterialType material, int amount)
        {
            if (_pads == null || job < 0 || job > 2 || amount <= 0) return;
            ConfirmedCueCount++;
            _amount = _captionTime > 0f && _captionJob == job && _captionMaterial == material && !_completionCaption ? _amount + amount : amount;
            _captionJob = job;
            _captionMaterial = material;
            _completionCaption = false;
            ShowCaption(job, "+" + _amount + (material == MaterialType.Wood ? " WOOD" : " METAL"));
        }

        public void Complete(int job)
        {
            if (_pads == null || job < 0 || job > 2) return;
            RestoreParts();
            _completionCaption = true;
            ShowCaption(job, _names[job] + " BUILT!");
            if (ReducedEffects) return;
            _animated = job;
            _animationTime = 0f;
        }

        private void ShowCaption(int job, string text)
        {
            _caption.text = text;
            _caption.color = _colors[job];
            _captionStart = _pads[job].position + Vector3.up * 1.3f;
            _captionTime = _completionCaption ? 1.1f : .55f;
            _caption.transform.position = _captionStart;
            _caption.gameObject.SetActive(true);
        }

        private void Update()
        {
            if (Time.timeScale == 0f) return;
            if (_captionTime > 0f)
            {
                _captionTime = Mathf.Max(0f, _captionTime - Time.deltaTime);
                _caption.transform.position = _captionStart + (ReducedEffects ? Vector3.zero : Vector3.up * (.55f - Mathf.Min(.55f, _captionTime)) * .6f);
                if (_camera != null) _caption.transform.rotation = _camera.transform.rotation;
                _caption.gameObject.SetActive(_captionTime > 0f);
            }
            if (_animated < 0) return;
            if (ReducedEffects) { RestoreParts(); return; }
            _animationTime += Time.deltaTime;
            int job = _animated;
            bool finished = true;
            for (int i = 0; i < _parts[job].Length; i++)
            {
                float t = Mathf.Clamp01((_animationTime - i * .014f) / .42f);
                finished &= t >= 1f;
                var part = _parts[job][i];
                // Authored collision never moves with decorative reveal motion.
                if (!_movable[job][i]) continue;
                float eased = 1f - Mathf.Pow(1f - t, 3f);
                part.localPosition = _positions[job][i] - Vector3.up * (.28f * (1f - eased));
                part.localScale = _scales[job][i] * (1f - .10f * (1f - t) + .10f * Mathf.Sin(t * Mathf.PI));
            }
            if (finished) RestoreParts();
        }

        private void RestoreParts()
        {
            if (_animated < 0) return;
            int job = _animated;
            for (int i = 0; i < _parts[job].Length; i++)
            {
                if (_parts[job][i] == null) continue;
                _parts[job][i].localPosition = _positions[job][i];
                _parts[job][i].localScale = _scales[job][i];
            }
            _animated = -1;
        }

        private void OnDisable() { RestoreParts(); }

        private static LineRenderer Line(string name, Transform parent, Material material, Color color, float width)
        {
            var go = new GameObject(name, typeof(LineRenderer));
            go.transform.SetParent(parent, false);
            var line = go.GetComponent<LineRenderer>();
            line.sharedMaterial = material;
            line.useWorldSpace = true;
            line.widthMultiplier = width;
            line.shadowCastingMode = ShadowCastingMode.Off;
            line.receiveShadows = false;
            var tint = new MaterialPropertyBlock();
            tint.SetColor("_BaseColor", color);
            line.SetPropertyBlock(tint);
            return line;
        }
    }
}
