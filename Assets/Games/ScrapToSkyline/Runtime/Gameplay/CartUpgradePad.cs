using Games.ScrapToSkyline.Composition;
using Studio.Runtime.Input;
using UnityEngine;
using UnityEngine.UI;

namespace Games.ScrapToSkyline.Gameplay
{
    /// <summary>Scene-local view. Purchases use the restoration's existing durable transaction.</summary>
    public sealed class CartUpgradePad : MonoBehaviour
    {
        private BenchObjective _objective;
        private Transform _player;
        private CharacterController _controller;
        private PointerInputAdapter _input;
        private YardControls _controls;
        private GameObject _canvas, _overlay;
        private RectTransform _safe, _card;
        private Text _wallet, _message, _freeUpgradeLabel;
        private Button _freeUpgradeButton;
        private readonly Button[] _buttons = new Button[3];
        private readonly Text[] _labels = new Text[3];
        private readonly string[] _names = { "CART CAPACITY", "MOVE SPEED", "COLLECT SPEED" };
        private Material _padMaterial;
        private float _still;
        private bool _dismissed;
        public bool IsOpen => _overlay != null && _overlay.activeSelf;

        public static CartUpgradePad Create(BenchObjective objective, Transform player)
        {
            var root = new GameObject("Cart upgrade pad");
            root.transform.SetParent(objective.transform, false);
            root.transform.position = objective.transform.position + new Vector3(0f, .035f, -3.8f);
            var pad = root.AddComponent<CartUpgradePad>();
            pad._objective = objective; pad._player = player;
            pad._controller = player.GetComponent<CharacterController>();
            pad._input = FindFirstObjectByType<PointerInputAdapter>();
            pad._controls = FindFirstObjectByType<YardControls>();
            pad.BuildPad(); pad.BuildPanel();
            return pad;
        }

        private void BuildPad()
        {
            _padMaterial = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            _padMaterial.color = new Color(.94f, .67f, .13f);
            var disk = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            disk.name = "Gold upgrade platform"; disk.transform.SetParent(transform, false);
            float diameter = _objective.UpgradeBalance.PadRadius * 2f;
            disk.transform.localScale = new Vector3(diameter, .035f, diameter);
            Destroy(disk.GetComponent<Collider>());
            disk.GetComponent<Renderer>().sharedMaterial = _padMaterial;
            var label = new GameObject("UPGRADES"); label.transform.SetParent(transform, false);
            label.transform.localPosition = new Vector3(0f, .08f, -.55f);
            label.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            var text = label.AddComponent<TextMesh>(); text.text = "UPGRADES\nSTOP TO SHOP";
            text.anchor = TextAnchor.MiddleCenter; text.alignment = TextAlignment.Center;
            text.fontSize = 48; text.characterSize = .07f; text.color = new Color(.12f, .21f, .24f);
        }

        private void BuildPanel()
        {
            _canvas = new GameObject("Cart upgrades UI", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            UnityEngine.SceneManagement.SceneManager.MoveGameObjectToScene(_canvas, gameObject.scene);
            var canvas = _canvas.GetComponent<Canvas>(); canvas.renderMode = RenderMode.ScreenSpaceOverlay; canvas.sortingOrder = 10;
            var scaler = _canvas.GetComponent<CanvasScaler>(); scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(540, 960); scaler.matchWidthOrHeight = .5f;
            var overlay = Rect("Upgrade panel", _canvas.transform); Stretch(overlay);
            overlay.gameObject.AddComponent<Image>().color = new Color(.03f, .10f, .13f, .65f);
            _overlay = overlay.gameObject;
            _safe = Rect("Upgrade safe area", overlay); Stretch(_safe);
            _card = Rect("Upgrade card", _safe); _card.sizeDelta = new Vector2(480, 625);
            _card.gameObject.AddComponent<Image>().color = new Color(.96f, .98f, .97f);
            Label("Title", _card, 0, 20, 480, 42, 30, new Color(.08f, .24f, .27f)).text = "CART UPGRADES";
            _wallet = Label("Coin balance", _card, 0, 67, 480, 30, 23, new Color(.63f, .37f, .03f));
            Label("Instructions", _card, 16, 104, 448, 40, 17, new Color(.19f, .29f, .32f)).text = "Restore the yard to earn coins.\nFive upgrades per track. Purchases are saved.";
            for (int i = 0; i < 3; i++)
            {
                int index = i;
                var row = Rect(_names[i], _card); Top(row, 20, 159 + i * 98, 440, 86);
                var image = row.gameObject.AddComponent<Image>(); image.color = new Color(.10f, .39f, .41f);
                var button = row.gameObject.AddComponent<Button>(); button.targetGraphic = image;
                var colors = button.colors; colors.disabledColor = new Color(.49f, .57f, .57f); button.colors = colors;
                _labels[i] = Label("Upgrade details", row, 8, 3, 424, 80, 20, Color.white);
                _buttons[i] = button;
                button.onClick.AddListener(() => _objective.TryPurchaseUpgrade((CartUpgrade)index));
            }
            _message = Label("Purchase status", _card, 15, 458, 450, 36, 17, new Color(.27f, .34f, .35f));

            var freeRow = Rect("Free upgrade row", _card); Top(freeRow, 40, 502, 400, 48);
            var freeImg = freeRow.gameObject.AddComponent<Image>(); freeImg.color = new Color(.11f, .48f, .31f);
            _freeUpgradeButton = freeRow.gameObject.AddComponent<Button>(); _freeUpgradeButton.targetGraphic = freeImg;
            _freeUpgradeButton.onClick.AddListener(OnFreeUpgradeOfferClicked);
            _freeUpgradeLabel = Label("Free upgrade text", freeRow, 0, 0, 400, 48, 17, Color.white);
            _freeUpgradeLabel.text = "FREE UPGRADE: WATCH AD (+1 LEVEL)";

            var close = Rect("Close upgrades", _card); Top(close, 140, 562, 200, 46);
            var closeImage = close.gameObject.AddComponent<Image>(); closeImage.color = new Color(.12f, .23f, .28f);
            var closeButton = close.gameObject.AddComponent<Button>(); closeButton.targetGraphic = closeImage; closeButton.onClick.AddListener(Close);
            Label("Close label", close, 0, 0, 200, 46, 22, Color.white).text = "BACK TO YARD";
            _overlay.SetActive(false);
        }

        private void Update()
        {
            if (_objective == null || _player == null) return;
            Vector3 delta = _player.position - transform.position; delta.y = 0;
            bool inside = delta.sqrMagnitude <= _objective.UpgradeBalance.PadRadius * _objective.UpgradeBalance.PadRadius;
            if (!inside) { _dismissed = false; _still = 0; }
            bool available = inside && _objective.CanUseUpgrades && Time.timeScale > 0 && (_controls == null || !_controls.IsPaused);
            if (IsOpen && !available) Close();
            bool stopped = _controller == null || Vector3.ProjectOnPlane(_controller.velocity, Vector3.up).sqrMagnitude < .0025f;
            if (!IsOpen && available && !_dismissed && stopped && (_input == null || !_input.HasPointer))
            {
                _still += Time.deltaTime;
                if (_still >= _objective.UpgradeBalance.StandStillSeconds)
                {
                    _overlay.SetActive(true);
                    _objective?.UI?.ShowUpgradePanel(true);
                    _controls?.SetUpgradePanelOpen(true);
                }
            }
            else if (!IsOpen) _still = 0;
            if (IsOpen) RefreshPanel();
        }

        public void Close()
        {
            if (!IsOpen) return;
            _overlay.SetActive(false); _dismissed = true; _still = 0;
            _objective?.UI?.ShowUpgradePanel(false);
            _controls?.SetUpgradePanelOpen(false);
        }

        private void RefreshPanel()
        {
            _objective?.UI?.RefreshUpgradePanel();
            _safe.anchorMin = Screen.safeArea.min / new Vector2(Screen.width, Screen.height);
            _safe.anchorMax = Screen.safeArea.max / new Vector2(Screen.width, Screen.height);
            _card.localScale = Vector3.one * Mathf.Min(1f, _safe.rect.width / 510f, _safe.rect.height / 600f);
            _wallet.text = "COINS  " + _objective.Coins;
            for (int i = 0; i < 3; i++)
            {
                var kind = (CartUpgrade)i; int level = _objective.UpgradeLevel(kind);
                bool max = level >= CartUpgradeBalance.MaxLevel;
                int cost = _objective.UpgradeBalance.Cost(kind, level);
                _buttons[i].interactable = !_objective.IsSaving && !max && _objective.Coins >= cost;
                string now = DisplayValue(kind, level);
                string next = max ? "MAX LEVEL" : now + " > " + DisplayValue(kind, level + 1) + "    |    " + cost + " coins";
                _labels[i].text = _names[i] + "    " + level + "/5\n" + (max ? now + "    |    " + next : next);
            }
            _message.text = _objective.IsSaving ? "Saving purchase..." : _objective.UpgradeError ?? "Close to leave. Re-enter the gold pad to shop again.";

            if (_freeUpgradeButton != null)
            {
                bool anyUnmaxed = _objective != null && (_objective.UpgradeLevel(CartUpgrade.Capacity) < CartUpgradeBalance.MaxLevel ||
                                                         _objective.UpgradeLevel(CartUpgrade.MoveSpeed) < CartUpgradeBalance.MaxLevel ||
                                                         _objective.UpgradeLevel(CartUpgrade.CollectSpeed) < CartUpgradeBalance.MaxLevel);
                bool canClaim = _objective != null && _objective.CanClaimFreeUpgrade;
                float cooldownLeft = _objective != null ? _objective.FreeUpgradeCooldownRemaining : 0f;

                if (!anyUnmaxed)
                {
                    _freeUpgradeButton.gameObject.SetActive(false);
                }
                else if (canClaim)
                {
                    _freeUpgradeButton.gameObject.SetActive(true);
                    _freeUpgradeButton.interactable = !_objective.IsSaving;
                    _freeUpgradeLabel.text = "FREE UPGRADE: WATCH AD (+1 LEVEL)";
                }
                else
                {
                    _freeUpgradeButton.gameObject.SetActive(true);
                    _freeUpgradeButton.interactable = false;
                    int mins = Mathf.FloorToInt(cooldownLeft / 60f);
                    int secs = Mathf.FloorToInt(cooldownLeft % 60f);
                    _freeUpgradeLabel.text = $"FREE UPGRADE IN {mins:00}:{secs:00}";
                }
            }
        }

        private void OnFreeUpgradeOfferClicked()
        {
            if (_objective == null || !_objective.CanClaimFreeUpgrade) return;
            for (int i = 0; i < 3; i++)
            {
                var kind = (CartUpgrade)i;
                if (_objective.UpgradeLevel(kind) < CartUpgradeBalance.MaxLevel)
                {
                    _objective.RequestFreeUpgradeAd(kind, success => RefreshPanel());
                    break;
                }
            }
        }
        private string DisplayValue(CartUpgrade kind, int level)
        {
            float value = _objective.UpgradeBalance.Value(kind, level);
            return kind == CartUpgrade.Capacity ? value.ToString("0") + " slots" : kind == CartUpgrade.MoveSpeed ? value.ToString("0.0") + " m/s" : (1f / value).ToString("0.0") + " items/s";
        }
        private static RectTransform Rect(string name, Transform parent)
        {
            var go = new GameObject(name, typeof(RectTransform)); go.layer = 5;
            var rect = go.GetComponent<RectTransform>(); rect.SetParent(parent, false); return rect;
        }
        private static void Stretch(RectTransform rect) { rect.anchorMin = Vector2.zero; rect.anchorMax = Vector2.one; rect.offsetMin = rect.offsetMax = Vector2.zero; }
        private static void Top(RectTransform rect, float x, float top, float width, float height)
        {
            rect.anchorMin = rect.anchorMax = new Vector2(0, 1); rect.pivot = new Vector2(0, 1);
            rect.anchoredPosition = new Vector2(x, -top); rect.sizeDelta = new Vector2(width, height);
        }
        private static Text Label(string name, Transform parent, float x, float top, float width, float height, int size, Color color)
        {
            var rect = Rect(name, parent); Top(rect, x, top, width, height);
            var text = rect.gameObject.AddComponent<Text>(); text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            text.text = ""; text.color = color; text.fontSize = size; text.alignment = TextAnchor.MiddleCenter; text.raycastTarget = false;
            return text;
        }
        private void OnDestroy()
        {
            if (IsOpen) _controls?.SetUpgradePanelOpen(false);
            if (_canvas != null) Destroy(_canvas);
            if (_padMaterial != null) Destroy(_padMaterial);
        }
    }
}
