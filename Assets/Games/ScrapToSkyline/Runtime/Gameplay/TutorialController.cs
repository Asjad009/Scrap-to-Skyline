using Studio.Core.Inventory;
using Studio.Runtime.Collection;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Games.ScrapToSkyline.Gameplay
{
    public sealed class TutorialController : MonoBehaviour
    {
        public enum TutorialStep
        {
            DragToMove = 0,
            CollectWood = 1,
            BuildBench = 2,
            VisitUpgradePad = 3,
            Completed = 4
        }

        [SerializeField] private BenchObjective _objective;
        [SerializeField] private Transform _player;
        [SerializeField] private CollectService _collector;
        [SerializeField] private TutorialSettings _settings;

        private Vector3 _startPosition;
        private TutorialStep _step = TutorialStep.DragToMove;
        private bool _isCompleted;

        // UI references
        private GameObject _canvasGo;
        private GameObject _fingerPrompt;
        private RectTransform _fingerIconRect;
        private TextMeshProUGUI _promptText;
        private Vector2 _fingerBasePos;

        // 3D Arrow references
        private GameObject _arrowRoot;
        private GameObject _groundDisk;
        private Transform _arrowVisual;
        private Vector3 _currentTargetPos;
        private SupplyZone _cachedWoodSupply;

        public TutorialStep CurrentStep => _step;
        public bool IsCompleted => _isCompleted;

        public static TutorialController Install(BenchObjective objective, Transform player, CollectService collector)
        {
            if (objective == null || objective.TutorialCompleted)
                return null;

            var existing = objective.GetComponentInChildren<TutorialController>();
            if (existing != null)
                return existing;

            var go = new GameObject("TutorialController");
            go.transform.SetParent(objective.transform, false);
            var controller = go.AddComponent<TutorialController>();
            controller.Configure(objective, player, collector);
            return controller;
        }

        public void Configure(BenchObjective objective, Transform player, CollectService collector, TutorialSettings settings = null)
        {
            _objective = objective;
            _player = player;
            _collector = collector;
            _settings = settings ?? TutorialSettings.Default;

            if (_player != null)
                _startPosition = _player.position;

            // Check if player has already progressed or completed
            if (_objective != null && (_objective.TutorialCompleted || _objective.IsBenchComplete))
            {
                _isCompleted = true;
                _step = TutorialStep.Completed;
                gameObject.SetActive(false);
                return;
            }

            BuildUI();
            Build3DArrow();
            UpdateStepState();
        }

        private void Start()
        {
            if (_player == null && _objective != null)
                _player = _objective.transform;
            if (_player != null && _startPosition == Vector3.zero)
                _startPosition = _player.position;

            if (_objective != null && (_objective.TutorialCompleted || _objective.IsBenchComplete))
            {
                _isCompleted = true;
                _step = TutorialStep.Completed;
                gameObject.SetActive(false);
            }
        }

        private void Update()
        {
            if (_isCompleted) return;
            if (_player == null) return;

            // Step 0: Drag to Move
            if (_step == TutorialStep.DragToMove)
            {
                AnimateFinger();
                float distMoved = Vector3.Distance(_player.position, _startPosition);
                if (distMoved > _settings.moveThresholdDistance)
                {
                    AdvanceTo(TutorialStep.CollectWood);
                }
            }
            // Step 1: Collect Wood
            else if (_step == TutorialStep.CollectWood)
            {
                UpdateArrowPosition();
                if (_collector != null && _collector.Inventory.Wood > 0)
                {
                    AdvanceTo(TutorialStep.BuildBench);
                }
            }
            // Step 2: Build Bench
            else if (_step == TutorialStep.BuildBench)
            {
                UpdateArrowPosition();
                if (_objective != null && _objective.IsBenchComplete)
                {
                    AdvanceTo(TutorialStep.VisitUpgradePad);
                }
            }
            // Step 3: Visit Upgrade Pad
            else if (_step == TutorialStep.VisitUpgradePad)
            {
                UpdateArrowPosition();
                Vector3 padPos = GetUpgradePadPosition();
                float dist = Vector3.Distance(_player.position, padPos);
                bool isOpen = _objective != null && _objective.UpgradePad != null && _objective.UpgradePad.IsOpen;

                if (isOpen || dist < 2.0f)
                {
                    CompleteTutorial();
                }
            }
        }

        public void AdvanceTo(TutorialStep nextStep)
        {
            _step = nextStep;
            Games.ScrapToSkyline.Analytics.AnalyticsService.TutorialStep((int)nextStep, nextStep.ToString());
            UpdateStepState();
        }

        private void UpdateStepState()
        {
            if (_fingerPrompt != null)
                _fingerPrompt.SetActive(_step == TutorialStep.DragToMove);

            bool showArrow = _step == TutorialStep.CollectWood ||
                             _step == TutorialStep.BuildBench ||
                             _step == TutorialStep.VisitUpgradePad;

            if (_arrowRoot != null)
                _arrowRoot.SetActive(showArrow);
            if (_groundDisk != null)
                _groundDisk.SetActive(showArrow);

            _currentTargetPos = GetTargetPositionForStep(_step);
        }

        private void CompleteTutorial()
        {
            _isCompleted = true;
            _step = TutorialStep.Completed;

            if (_fingerPrompt != null) _fingerPrompt.SetActive(false);
            if (_arrowRoot != null) _arrowRoot.SetActive(false);
            if (_groundDisk != null) _groundDisk.SetActive(false);

            if (_objective != null)
            {
                _objective.CompleteTutorial();
                _objective.CheckIdlePopups();
            }

            Destroy(gameObject, 0.5f);
        }

        private void AnimateFinger()
        {
            if (_fingerIconRect == null) return;
            float t = Time.unscaledTime * 3.2f;
            float swipeX = Mathf.Sin(t) * 55f;
            float swipeY = Mathf.Abs(Mathf.Cos(t)) * 14f;
            _fingerIconRect.anchoredPosition = _fingerBasePos + new Vector2(swipeX, swipeY);
        }

        private void UpdateArrowPosition()
        {
            if (_arrowRoot == null || !_arrowRoot.activeSelf) return;

            _currentTargetPos = GetTargetPositionForStep(_step);
            float bob = Mathf.Sin(Time.time * _settings.arrowBounceSpeed) * _settings.arrowBounceAmplitude;
            _arrowRoot.transform.position = _currentTargetPos + Vector3.up * (_settings.arrowBaseHeight + bob);

            if (_arrowVisual != null)
            {
                _arrowVisual.Rotate(Vector3.up, _settings.arrowRotationSpeed * Time.deltaTime, Space.World);
            }

            if (_groundDisk != null)
            {
                _groundDisk.transform.position = _currentTargetPos + Vector3.up * 0.05f;
                float pulse = 1f + Mathf.Sin(Time.time * 4f) * 0.15f;
                _groundDisk.transform.localScale = new Vector3(pulse * 1.5f, 0.02f, pulse * 1.5f);
            }
        }

        private Vector3 GetTargetPositionForStep(TutorialStep step)
        {
            switch (step)
            {
                case TutorialStep.CollectWood:
                    return GetWoodSupplyPosition();
                case TutorialStep.BuildBench:
                    return GetBenchPadPosition();
                case TutorialStep.VisitUpgradePad:
                    return GetUpgradePadPosition();
                default:
                    return Vector3.zero;
            }
        }

        private Vector3 GetWoodSupplyPosition()
        {
            if (_cachedWoodSupply == null)
            {
                var supplies = FindObjectsByType<SupplyZone>();
                foreach (var s in supplies)
                {
                    if (s.Material == MaterialType.Wood)
                    {
                        _cachedWoodSupply = s;
                        break;
                    }
                }
            }

            if (_cachedWoodSupply != null)
                return _cachedWoodSupply.transform.position;

            var woodGo = GameObject.Find("WoodSupply");
            if (woodGo != null)
                return woodGo.transform.position;

            return _objective != null ? _objective.transform.position + _settings.woodSupplyOffset : _settings.woodSupplyOffset;
        }

        private Vector3 GetBenchPadPosition()
        {
            var benchPad = GameObject.Find("Bench delivery pad");
            if (benchPad != null)
                return benchPad.transform.position;

            return _objective != null ? _objective.transform.position + _settings.benchPadOffset : _settings.benchPadOffset;
        }

        private Vector3 GetUpgradePadPosition()
        {
            if (_objective != null && _objective.UpgradePad != null)
                return _objective.UpgradePad.transform.position;

            var pad = GameObject.Find("CartUpgradePad");
            if (pad != null)
                return pad.transform.position;

            return _objective != null ? _objective.transform.position + _settings.upgradePadOffset : _settings.upgradePadOffset;
        }

        private void BuildUI()
        {
            _canvasGo = new GameObject("TutorialCanvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            _canvasGo.transform.SetParent(transform, false);

            var canvas = _canvasGo.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 40;

            var scaler = _canvasGo.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1080, 1920);
            scaler.matchWidthOrHeight = 0.5f;

            // Finger Prompt Container
            _fingerPrompt = new GameObject("FingerPrompt", typeof(RectTransform));
            _fingerPrompt.transform.SetParent(_canvasGo.transform, false);
            var promptRect = (RectTransform)_fingerPrompt.transform;
            promptRect.anchorMin = new Vector2(0.5f, 0.28f);
            promptRect.anchorMax = new Vector2(0.5f, 0.28f);
            promptRect.sizeDelta = new Vector2(300, 160);
            promptRect.anchoredPosition = Vector2.zero;

            // Finger Icon
            var fingerIconGo = new GameObject("FingerIcon", typeof(RectTransform), typeof(Image));
            fingerIconGo.transform.SetParent(_fingerPrompt.transform, false);
            _fingerIconRect = (RectTransform)fingerIconGo.transform;
            _fingerIconRect.sizeDelta = new Vector2(72, 72);
            _fingerBasePos = new Vector2(0, 30);
            _fingerIconRect.anchoredPosition = _fingerBasePos;

            var fingerImg = fingerIconGo.GetComponent<Image>();
            fingerImg.sprite = CreateFingerSprite();
            fingerImg.raycastTarget = false;

            // Prompt Label "DRAG TO MOVE"
            var textGo = new GameObject("PromptLabel", typeof(RectTransform), typeof(TextMeshProUGUI));
            textGo.transform.SetParent(_fingerPrompt.transform, false);
            var textRect = (RectTransform)textGo.transform;
            textRect.anchoredPosition = new Vector2(0, -35);
            textRect.sizeDelta = new Vector2(280, 45);

            _promptText = textGo.GetComponent<TextMeshProUGUI>();
            _promptText.text = "DRAG TO MOVE";
            _promptText.fontSize = 26;
            _promptText.fontStyle = FontStyles.Bold;
            _promptText.alignment = TextAlignmentOptions.Center;
            _promptText.color = new Color(1f, 1f, 1f, 0.95f);
            _promptText.raycastTarget = false;
        }

        private void Build3DArrow()
        {
            _arrowRoot = new GameObject("TutorialArrow");
            _arrowRoot.transform.SetParent(transform, false);

            var visualGo = new GameObject("ArrowVisual", typeof(MeshFilter), typeof(MeshRenderer));
            visualGo.transform.SetParent(_arrowRoot.transform, false);
            _arrowVisual = visualGo.transform;

            var mf = visualGo.GetComponent<MeshFilter>();
            mf.sharedMesh = CreateArrowMesh();

            var mr = visualGo.GetComponent<MeshRenderer>();
            var shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard") ?? Shader.Find("Sprites/Default");
            var mat = new Material(shader);
            Color gold = new Color(1f, 0.84f, 0.15f);
            mat.SetColor("_BaseColor", gold);
            mat.SetColor("_Color", gold);
            if (mat.HasProperty("_EmissionColor"))
            {
                mat.EnableKeyword("_EMISSION");
                mat.SetColor("_EmissionColor", gold * 0.6f);
            }
            mr.sharedMaterial = mat;

            // Ground pulse disk
            _groundDisk = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            _groundDisk.name = "TutorialGroundDisk";
            _groundDisk.transform.SetParent(transform, false);
            var col = _groundDisk.GetComponent<Collider>();
            if (col != null)
            {
                if (Application.isPlaying) Destroy(col);
                else DestroyImmediate(col);
            }
            _groundDisk.transform.localScale = new Vector3(1.5f, 0.02f, 1.5f);

            var diskMr = _groundDisk.GetComponent<MeshRenderer>();
            var diskMat = new Material(shader);
            Color diskColor = new Color(1f, 0.84f, 0.15f, 0.5f);
            diskMat.SetColor("_BaseColor", diskColor);
            diskMat.SetColor("_Color", diskColor);
            diskMr.sharedMaterial = diskMat;

            _arrowRoot.SetActive(false);
            _groundDisk.SetActive(false);
        }

        private static Mesh CreateArrowMesh()
        {
            var mesh = new Mesh { name = "TutorialArrowMesh" };
            // Downward pointing arrow with pyramid head and prism shaft
            var verts = new Vector3[]
            {
                // Head tip (pointing down at origin)
                new Vector3(0f, 0f, 0f),                 // 0
                // Head base
                new Vector3(-0.40f, 0.65f, -0.40f),      // 1
                new Vector3(0.40f, 0.65f, -0.40f),       // 2
                new Vector3(0.40f, 0.65f, 0.40f),        // 3
                new Vector3(-0.40f, 0.65f, 0.40f),       // 4
                // Shaft top
                new Vector3(-0.16f, 1.30f, -0.16f),      // 5
                new Vector3(0.16f, 1.30f, -0.16f),       // 6
                new Vector3(0.16f, 1.30f, 0.16f),        // 7
                new Vector3(-0.16f, 1.30f, 0.16f)        // 8
            };

            var tris = new int[]
            {
                // Head sides (tip to base)
                0, 2, 1,
                0, 3, 2,
                0, 4, 3,
                0, 1, 4,
                // Head base cap
                1, 2, 3,
                1, 3, 4,
                // Shaft sides
                1, 5, 6,  1, 6, 2,
                2, 6, 7,  2, 7, 3,
                3, 7, 8,  3, 8, 4,
                4, 8, 5,  4, 5, 1,
                // Shaft top cap
                5, 7, 6,
                5, 8, 7
            };

            mesh.vertices = verts;
            mesh.triangles = tris;
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            return mesh;
        }

        private static Sprite CreateFingerSprite()
        {
            // Crisp procedural finger pointer silhouette
            const int w = 64;
            const int h = 64;
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            Color clear = Color.clear;
            Color white = new Color(1f, 1f, 1f, 0.95f);
            Color cyan = new Color(0.2f, 0.85f, 1f, 0.90f);

            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    // Touch point circle at tip (x: 32, y: 52)
                    float tipDist = Vector2.Distance(new Vector2(x, y), new Vector2(32, 52));
                    // Finger body capsule (from y: 16 to 52, width ~18)
                    float lineDist = DistanceToSegment(new Vector2(x, y), new Vector2(32, 16), new Vector2(32, 48));

                    if (tipDist <= 8.5f)
                    {
                        tex.SetPixel(x, y, cyan);
                    }
                    else if (lineDist <= 7.5f)
                    {
                        tex.SetPixel(x, y, white);
                    }
                    else if (tipDist <= 12f && tipDist >= 10f)
                    {
                        // Outer pulse ring
                        tex.SetPixel(x, y, new Color(0.2f, 0.85f, 1f, 0.5f));
                    }
                    else
                    {
                        tex.SetPixel(x, y, clear);
                    }
                }
            }

            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f));
        }

        private static float DistanceToSegment(Vector2 p, Vector2 a, Vector2 b)
        {
            Vector2 pa = p - a, ba = b - a;
            float h = Mathf.Clamp01(Vector2.Dot(pa, ba) / Vector2.Dot(ba, ba));
            return (pa - ba * h).magnitude;
        }

        private void OnDestroy()
        {
            if (_canvasGo != null) Destroy(_canvasGo);
            if (_arrowRoot != null) Destroy(_arrowRoot);
            if (_groundDisk != null) Destroy(_groundDisk);
        }
    }
}
