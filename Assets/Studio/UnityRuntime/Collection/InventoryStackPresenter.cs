using Studio.Core.Inventory;
using Studio.Runtime.Movement;
using UnityEngine;

namespace Studio.Runtime.Collection
{
    public sealed class InventoryStackPresenter : MonoBehaviour
    {
        [SerializeField] private CollectService _collector;
        [SerializeField] private Transform _stackRoot;
        [SerializeField] private int _maxVisible = InventoryModel.DefaultCapacity;
        [SerializeField] private GameObject _cartVisualPrefab;
        [SerializeField] private GameObject _woodCargoPrefab;
        [SerializeField] private GameObject _metalCargoPrefab;

        private Mesh _mesh;
        private Material _material;
        private bool _initialized;
        private int _visible;
        private int _settleStart;
        private MaterialPropertyBlock _tint;
        private int _wood = -1;
        private int _metal = -1;
        private float _settle;
        private float _cue;
        private MaterialType _cueMaterial;

        public bool ReducedEffects { get; set; }
        public void SetVisibleCapacity(int capacity) { _maxVisible = capacity; _wood = -1; }

        public void Configure(CollectService collector, Transform stackRoot)
        {
            _collector = collector;
            _stackRoot = stackRoot;
        }

        private void Update()
        {
            var inventory = _collector != null ? _collector.Inventory : null;
            if (inventory == null || _stackRoot == null)
                return;

            if (!_initialized)
                BuildVisuals();

            if (_wood != inventory.Wood || _metal != inventory.Metal)
            {
                _wood = inventory.Wood;
                _metal = inventory.Metal;
                int visible = Mathf.Min(inventory.Total, Mathf.Max(0, _maxVisible));
                if (visible > _visible)
                {
                    _settleStart = _settle > 0f ? Mathf.Min(_settleStart, _visible) : _visible;
                    _settle = 1f;
                }
                _visible = visible;

                while (_stackRoot.childCount < _visible)
                {
                    int i = _stackRoot.childCount;
                    var resource = CargoPrefab(i);
                    if (resource != null)
                    {
                        var visual = Instantiate(resource, _stackRoot, false);
                        visual.transform.localPosition = CargoPosition(i);
                        visual.transform.localScale = new Vector3(0.50f, 0.50f, 0.45f);
                    }
                    else if (_mesh == null)
                    {
                        var visual = GameObject.CreatePrimitive(PrimitiveType.Cube);
                        visual.transform.SetParent(_stackRoot, false);
                        visual.transform.localPosition = Vector3.up * (i * 0.14f);
                        visual.transform.localScale = new Vector3(0.18f, 0.12f, 0.28f);
                        visual.GetComponent<Collider>().enabled = false;
                    }
                    else
                    {
                        var position = CargoPosition(i);
                        Box("Held scrap", _stackRoot, _mesh, _material, position, new Vector3(0.24f, 0.12f, 0.29f));
                    }
                }
                for (int i = _stackRoot.childCount - 1; i >= _visible; i--)
                    Destroy(_stackRoot.GetChild(i).gameObject);

                if (_mesh != null)
                {
                    for (int i = 0; i < _visible; i++)
                    {
                        var item = _stackRoot.GetChild(i);
                        var resource = CargoPrefab(i);
                        if (resource != null)
                        {
                            // Deposits can change a slot's material without changing total count.
                            item.GetComponent<MeshFilter>().sharedMesh = resource.GetComponent<MeshFilter>().sharedMesh;
                            item.GetComponent<MeshRenderer>().sharedMaterial = resource.GetComponent<MeshRenderer>().sharedMaterial;
                            item.name = resource.name;
                            item.localScale = new Vector3(0.50f, 0.50f, 0.45f);
                        }
                        _tint.SetColor("_BaseColor", CargoBaseColor(i));
                        item.GetComponent<MeshRenderer>().SetPropertyBlock(_tint);
                    }
                }
            }

            if (_mesh == null || _settle <= 0f)
            {
                UpdatePickupCue();
                return;
            }
            _settle = Mathf.MoveTowards(_settle, 0f, Time.deltaTime / 0.22f);
            for (int i = _settleStart; i < _visible; i++)
                _stackRoot.GetChild(i).localPosition = CargoPosition(i) + Vector3.up * (0.19f * _settle * _settle);
            UpdatePickupCue();
        }

        private float _popTime;
        private const float PopDuration = 0.18f;

        // Stack wobble: a damped spring tilts the load against the cart's acceleration.
        private Vector3 _lastCartPosition;
        private Vector3 _lastCartVelocity;
        private Vector2 _wobble, _wobbleVelocity;
        private bool _hasCartSample;
        private const float WobbleMaxDegrees = 5f;

        private void UpdateWobble()
        {
            var cart = _stackRoot.parent;
            float dt = Time.deltaTime;
            if (cart == null || dt <= 0f) return;
            Vector3 position = cart.position;
            if (!_hasCartSample) { _lastCartPosition = position; _hasCartSample = true; return; }
            Vector3 velocity = (position - _lastCartPosition) / dt;
            if (velocity.sqrMagnitude > 400f) velocity = Vector3.zero; // teleport or reload
            Vector3 accel = cart.InverseTransformDirection((velocity - _lastCartVelocity) / dt);
            _lastCartPosition = position; _lastCartVelocity = velocity;
            Vector2 target = ReducedEffects || _visible == 0 ? Vector2.zero
                : Vector2.ClampMagnitude(new Vector2(accel.z, -accel.x) * -0.9f, WobbleMaxDegrees);
            // Soft spring with a little overshoot so the load jiggles, then settles.
            Vector2 force = (target - _wobble) * 140f - _wobbleVelocity * 14f;
            _wobbleVelocity += force * dt;
            _wobble += _wobbleVelocity * dt;
            _wobble = Vector2.ClampMagnitude(_wobble, WobbleMaxDegrees);
            _stackRoot.localRotation = Quaternion.Euler(_wobble.x, 0f, _wobble.y);
        }

        public Vector3 StackWorldPosition => _stackRoot != null ? _stackRoot.position : transform.position;

        public void TriggerPickupCue(MaterialType material, float duration)
        {
            _cueMaterial = material;
            _cue = Mathf.Max(_cue, duration);
        }

        public void TriggerStackPop(MaterialType material)
        {
            _cueMaterial = material;
            _popTime = PopDuration;
        }

        public bool IsPickupCueActive => _cue > 0f;
        public bool IsStackPopActive => _popTime > 0f;
        public MaterialType PickupCueMaterial => _cueMaterial;

        private void UpdatePickupCue()
        {
            if (_stackRoot == null)
                return;
            UpdateWobble();
            _cue = Mathf.MoveTowards(_cue, 0f, Time.unscaledDeltaTime);
            float pulse = (_cue > 0f && !ReducedEffects) ? 1f + Mathf.Sin((_cue / 0.16f) * Mathf.PI) * 0.06f : 1f;

            if (_popTime > 0f && !ReducedEffects)
            {
                _popTime = Mathf.MoveTowards(_popTime, 0f, Time.unscaledDeltaTime);
                float t = 1f - (_popTime / PopDuration);
                // Squash & stretch curve: compress Y, expand X/Z, then rebound
                float squashY = t < 0.4f ? Mathf.Lerp(1f, 0.82f, t / 0.4f) : Mathf.Lerp(0.82f, 1.14f, (t - 0.4f) / 0.35f);
                if (t >= 0.75f) squashY = Mathf.Lerp(1.14f, 1f, (t - 0.75f) / 0.25f);

                float expandXZ = t < 0.4f ? Mathf.Lerp(1f, 1.18f, t / 0.4f) : Mathf.Lerp(1.18f, 0.94f, (t - 0.4f) / 0.35f);
                if (t >= 0.75f) expandXZ = Mathf.Lerp(0.94f, 1f, (t - 0.75f) / 0.25f);

                _stackRoot.localScale = new Vector3(expandXZ, squashY, expandXZ);
            }
            else
            {
                _stackRoot.localScale = (_cue > 0f && !ReducedEffects && _cueMaterial == MaterialType.Wood)
                    ? new Vector3(pulse, 1f, 1f)
                    : (_cue > 0f && !ReducedEffects && _cueMaterial == MaterialType.Metal)
                        ? new Vector3(1f, pulse, 1f)
                        : Vector3.one;
            }

            if (_mesh == null || _visible == 0)
                return;
            Color cueColor = _cueMaterial == MaterialType.Wood
                ? new Color(1f, 0.55f, 0.16f)
                : new Color(0.25f, 0.85f, 1f);
            for (int i = 0; i < _visible; i++)
            {
                MeshRenderer renderer = _stackRoot.GetChild(i).GetComponent<MeshRenderer>();
                if (renderer == null)
                    continue;
                _tint.SetColor("_BaseColor", (_cue > 0f || _popTime > 0f)
                    ? Color.Lerp(CargoBaseColor(i), cueColor, ReducedEffects ? 0.2f : 0.35f)
                    : CargoBaseColor(i));
                renderer.SetPropertyBlock(_tint);
            }
        }

        private GameObject CargoPrefab(int slot) => slot < _wood ? _woodCargoPrefab : _metalCargoPrefab;

        private Color CargoBaseColor(int slot) => CargoPrefab(slot) != null ? Color.white
            : slot < _wood ? new Color(0.75f, 0.39f, 0.14f) : new Color(0.56f, 0.75f, 0.86f);

        private Vector3 CargoPosition(int slot) => _woodCargoPrefab != null && _metalCargoPrefab != null
            ? new Vector3((slot % 3 - 1) * 0.27f, 0.06f + slot / 6 * 0.12f, (slot / 3 % 2 - 0.5f) * 0.33f)
            : new Vector3((slot % 3 - 1) * 0.27f, 0.06f + slot / 9 * 0.12f, (slot / 3 % 3 - 1) * 0.33f);

        private void BuildVisuals()
        {
            _initialized = true;
            var cart = _stackRoot.parent != null ? _stackRoot.parent.Find("CartProxy") : null;
            if (cart == null || !cart.TryGetComponent(out MeshFilter filter) ||
                !cart.TryGetComponent(out MeshRenderer renderer) || filter.sharedMesh == null)
                return;

            _tint = new MaterialPropertyBlock();
            _mesh = filter.sharedMesh;
            _material = renderer.sharedMaterial;
            var parent = cart.parent;
            if (_cartVisualPrefab != null)
            {
                var visual = Instantiate(_cartVisualPrefab, parent, false);
                visual.name = "CartVisual";
                cart.gameObject.SetActive(false);
                foreach (Transform child in parent)
                    if (child.name.StartsWith("WheelProxy", System.StringComparison.Ordinal))
                        child.gameObject.SetActive(false);

                var bed = visual.transform.Find("CargoBedAnchor");
                _stackRoot.localPosition = parent.InverseTransformPoint(bed.position);
                var grip = parent.GetComponentInChildren<WorkerGripIK>();
                if (grip != null)
                {
                    grip.LeftSocket = visual.transform.Find("HandleGripLeft");
                    grip.RightSocket = visual.transform.Find("HandleGripRight");
                }
                visual.AddComponent<CartWheelVisual>().Configure(parent, new[]
                {
                    visual.transform.Find("Wheel_FL"), visual.transform.Find("Wheel_FR"),
                    visual.transform.Find("Wheel_RL"), visual.transform.Find("Wheel_RR")
                }, 0.18f);
                return;
            }
            cart.localPosition = new Vector3(0f, 0.29f, 0.25f);
            cart.localScale = new Vector3(1.1f, 0.13f, 1.3f);
            foreach (float x in new[] { -0.5f, 0.5f })
                Box("Cart side", parent, _mesh, _material, new Vector3(x, 0.48f, 0.25f), new Vector3(0.1f, 0.28f, 1.3f));
            foreach (float z in new[] { -0.35f, 0.85f })
                Box("Cart end", parent, _mesh, _material, new Vector3(0f, 0.48f, z), new Vector3(0.9f, 0.28f, 0.1f));

            foreach (float x in new[] { -0.34f, 0.34f })
                Box("Handle riser", parent, _mesh, _material, new Vector3(x, 0.68f, -0.4f), new Vector3(0.06f, 0.40f, 0.06f));
            Box("Push handle", parent, _mesh, _material, new Vector3(0f, 0.88f, -0.4f), new Vector3(0.72f, 0.08f, 0.1f));

            var leftSocket = parent.Find("LeftHandSocket");
            if (leftSocket == null)
            {
                var go = new GameObject("LeftHandSocket");
                go.transform.SetParent(parent, false);
                go.transform.localPosition = new Vector3(0.17f, 0.88f, -0.40f);
            }
            var rightSocket = parent.Find("RightHandSocket");
            if (rightSocket == null)
            {
                var go = new GameObject("RightHandSocket");
                go.transform.SetParent(parent, false);
                go.transform.localPosition = new Vector3(-0.17f, 0.88f, -0.40f);
            }

            _stackRoot.localPosition = new Vector3(0f, 0.37f, 0.25f);
        }

        private static Transform Box(string name, Transform parent, Mesh mesh, Material material, Vector3 position, Vector3 scale)
        {
            var box = new GameObject(name, typeof(MeshFilter), typeof(MeshRenderer));
            box.GetComponent<MeshFilter>().sharedMesh = mesh;
            box.GetComponent<MeshRenderer>().sharedMaterial = material;
            box.transform.SetParent(parent, false);
            box.transform.localPosition = position;
            box.transform.localScale = scale;
            return box.transform;
        }
    }
}
