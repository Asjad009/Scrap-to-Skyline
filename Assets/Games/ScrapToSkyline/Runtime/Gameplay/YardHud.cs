using UnityEngine;
using UnityEngine.UI;

namespace Games.ScrapToSkyline.Gameplay
{
    // Read-only, event-driven view. Own canvas scaling keeps legacy input sizing unchanged.
    public sealed class YardHud : MonoBehaviour
    {
        private static readonly string[] JobNames = { "Build a bench", "Restore the awning", "Finish the pavilion" };
        private readonly Color _ink = new Color(.08f, .18f, .27f);
        private readonly Color _woodColor = new Color(1f, .57f, .12f);
        private readonly Color _metalColor = new Color(.12f, .64f, .98f);
        private Canvas _canvas;
        private RectTransform _safe, _header;
        private Text _coins;
        public string CoinSummary => _coins.text;
        public void SetCoins(int coins)
        {
            _coins.text = "COINS  " + coins;
            var ui = GetComponentInParent<BenchObjective>()?.UI ?? FindFirstObjectByType<UIManager>();
            ui?.SetCoins(coins);
        }
        private Text _step, _title, _hint, _wood, _metal, _cargo, _cargoItems;
        private RectTransform _woodFill, _metalFill, _cargoFill;
        private GameObject _woodRow, _metalRow;
        private Texture2D _texture;
        private Sprite _rounded;
        private Rect _lastSafe;
        private Vector2Int _lastSize;
        private float _lastScale;
        public string JobTitle => _title.text;
        public string WoodProgress => _wood.text;
        public string MetalProgress => _metal.text;
        public string CargoSummary => _cargo.text;
        public string Hint => _hint.text;
        public RectTransform Header => _header;
        public bool MetalVisible => _metalRow.activeSelf;

        /// <summary>Stops rendering this legacy panel (texts keep updating) when the kit HUD shows the same data.</summary>
        public void HideVisuals() { if (_canvas != null) _canvas.enabled = false; }

        public static YardHud Create(Transform owner)
        {
            var go = new GameObject("Yard HUD", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler));
            UnityEngine.SceneManagement.SceneManager.MoveGameObjectToScene(go, owner.gameObject.scene);
            var hud = go.AddComponent<YardHud>();
            hud.Build();
            return hud;
        }

        private void Build()
        {
            _canvas = GetComponent<Canvas>();
            _canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            _canvas.sortingOrder = -1; // Existing pause/completion overlays and buttons stay above.
            var scaler = GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(540f, 960f);
            scaler.matchWidthOrHeight = .5f;
            _rounded = RoundedSprite();
            _safe = Rect("HUD safe area", transform);
            Stretch(_safe);
            _header = Panel("Current restoration", _safe, new Color(.97f, .99f, 1f, .97f));
            _header.anchorMin = new Vector2(0, 1); _header.anchorMax = Vector2.one;
            _header.pivot = new Vector2(.5f, 1);
            _header.offsetMin = new Vector2(16, -218); _header.offsetMax = new Vector2(-170, -16);
            _step = Label("Job step", _header, 14, new Color(.08f, .48f, .57f), 14, 12, -14, 22);
            _title = Label("Job title", _header, 28, _ink, 14, 34, -14, 38);
            _title.resizeTextForBestFit = true; _title.resizeTextMinSize = 20; _title.resizeTextMaxSize = 28;
            _woodRow = Row("Wood requirement", _header, 80, _woodColor, out _wood, out _woodFill);
            _metalRow = Row("Metal requirement", _header, 126, _metalColor, out _metal, out _metalFill);
            _hint = Label("Next action", _header, 17, _ink, 14, 174, -14, 28);
            _hint.resizeTextForBestFit = true; _hint.resizeTextMinSize = 13; _hint.resizeTextMaxSize = 17;
            var cart = Panel("Cart capacity", _safe, new Color(.97f, .99f, 1f, .97f));
            cart.anchorMin = Vector2.zero; cart.anchorMax = Vector2.right; cart.pivot = new Vector2(.5f, 0);
            cart.offsetMin = new Vector2(16, 16); cart.offsetMax = new Vector2(-16, 110);
            Label("Cart label", cart, 14, new Color(.08f, .48f, .57f), 14, 10, -14, 20).text = "YOUR CART";
            _coins = Label("Coins", cart, 18, new Color(.62f, .35f, .03f), 130, 8, -14, 24);
            _coins.alignment = TextAnchor.MiddleRight;
            _cargo = Label("Cart count", cart, 25, _ink, 14, 29, -14, 32);
            _cargoItems = Label("Cart materials", cart, 17, _ink, 150, 34, -14, 26);
            _cargoItems.alignment = TextAnchor.MiddleRight;
            _cargoFill = Bar(cart, 72, new Color(.10f, .68f, .64f));
            ApplyLayout();
        }

        public void Render(int job, int wood, int woodGoal, int metal, int metalGoal,
            int cartWood, int cartMetal, int capacity, bool saving, bool error, bool unavailable, bool complete, bool continued)
        {
            _step.text = "YARD 1   /   JOB " + (job + 1) + " OF 3";
            _title.text = unavailable ? "Save recovery" : job == 2 && complete ? "Yard restored!" : JobNames[job];
            _woodRow.SetActive(!unavailable);
            _metalRow.SetActive(!unavailable && metalGoal > 0);
            _wood.text = "WOOD   " + wood + " / " + woodGoal;
            _metal.text = "METAL   " + metal + " / " + metalGoal;
            Fill(_woodFill, woodGoal > 0 ? (float)wood / woodGoal : 0f);
            Fill(_metalFill, metalGoal > 0 ? (float)metal / metalGoal : 0f);
            int total = cartWood + cartMetal;
            _cargo.text = total + " / " + capacity;
            _cargo.color = total >= capacity ? new Color(.88f, .32f, .06f) : _ink;
            _cargoItems.text = "Wood " + cartWood + "    Metal " + cartMetal;
            Fill(_cargoFill, capacity > 0 ? (float)total / capacity : 0f);
            bool canDeliver = cartWood > 0 && wood < woodGoal || cartMetal > 0 && metal < metalGoal;
            string pad = job == 0 ? "orange" : job == 1 ? "blue" : "green";
            _hint.text = unavailable ? "Open Pause for save recovery" : error ? "Save failed. Retry from Pause" : saving ? "Saving progress..."
                : complete ? (continued ? "Explore the yard or replay" : "Built! Tap Continue below")
                : canDeliver ? "Deliver materials to " + pad + " pad"
                : total >= capacity ? "Cart full: return unwanted scrap"
                : wood < woodGoal && metal < metalGoal ? "Collect wood and metal"
                : wood < woodGoal ? "Collect wood for " + pad + " pad" : "Collect metal for " + pad + " pad";
            float height = unavailable ? 114f : metalGoal > 0 ? 218f : 172f;
            _header.offsetMin = new Vector2(16f, -height);
            _hint.rectTransform.anchoredPosition = new Vector2(14f, -(height - 44f));

            var ui = GetComponentInParent<BenchObjective>()?.UI ?? FindFirstObjectByType<UIManager>();
            int goalTotal = woodGoal + metalGoal;
            int currentTotal = wood + metal;
            float fraction = goalTotal > 0 ? (float)currentTotal / goalTotal : 0f;
            string progressText = metalGoal > 0
                ? "Wood " + wood + "/" + woodGoal + "  Metal " + metal + "/" + metalGoal
                : "Delivered " + wood + " / " + woodGoal + " Wood";
            ui?.RenderHud(job, 3, _title.text, progressText, fraction, total, capacity, cartWood, cartMetal);
        }

        public void RenderZone(string zone, string title, string hint, int wood, int woodGoal, int metal, int metalGoal,
            int cartWood, int cartMetal, int capacity, int coins, bool saving, bool gate)
        {
            Render(0, wood, woodGoal, metal, metalGoal, cartWood, cartMetal, capacity, saving, false, false, false, false);
            _step.text = zone.ToUpperInvariant(); _title.text = title;
            _hint.text = saving ? "Saving progress..." : hint;
            if (gate) { _woodRow.SetActive(false); _metalRow.SetActive(false); _header.offsetMin = new Vector2(16, -132); _hint.rectTransform.anchoredPosition = new Vector2(14, -82); }
            SetCoins(coins);

            var ui = GetComponentInParent<BenchObjective>()?.UI ?? FindFirstObjectByType<UIManager>();
            ui?.RenderZoneHud(zone, title, hint, wood, woodGoal, metal, metalGoal, cartWood, cartMetal, capacity, coins, gate);
        }

        private void Update()
        {
            var size = new Vector2Int(Screen.width, Screen.height);
            if (_lastSafe != Screen.safeArea || _lastSize != size || !Mathf.Approximately(_lastScale, _canvas.scaleFactor)) ApplyLayout();
        }

        private void ApplyLayout()
        {
            _lastSafe = Screen.safeArea; _lastSize = new Vector2Int(Screen.width, Screen.height); _lastScale = _canvas.scaleFactor;
            if (Screen.width == 0 || Screen.height == 0) return;
            _safe.anchorMin = _lastSafe.min / new Vector2(Screen.width, Screen.height);
            _safe.anchorMax = _lastSafe.max / new Vector2(Screen.width, Screen.height);
            _safe.offsetMin = _safe.offsetMax = Vector2.zero;
            // Reserve the existing pause control's screen-space footprint at every scale.
            float reserve = Mathf.Max(96f, 160f / Mathf.Max(.1f, _canvas.scaleFactor));
            _header.offsetMax = new Vector2(-reserve, -16f);
        }

        private GameObject Row(string name, RectTransform parent, float top, Color color, out Text text, out RectTransform fill)
        {
            var row = Rect(name, parent); row.anchorMin = new Vector2(0, 1); row.anchorMax = Vector2.one; row.pivot = new Vector2(0, 1);
            row.offsetMin = new Vector2(0, -(top + 42)); row.offsetMax = new Vector2(0, -top);
            text = Label(name + " count", row, 19, _ink, 14, 0, -14, 26);
            var dot = Panel("Material colour", row, color); dot.anchorMin = dot.anchorMax = new Vector2(1, 1); dot.pivot = Vector2.one;
            dot.anchoredPosition = new Vector2(-14, -3); dot.sizeDelta = new Vector2(16, 16);
            fill = Bar(row, 29, color);
            return row.gameObject;
        }

        private RectTransform Bar(RectTransform parent, float top, Color color)
        {
            var track = Panel("Progress track", parent, new Color(.84f, .89f, .91f));
            track.anchorMin = new Vector2(0, 1); track.anchorMax = Vector2.one; track.pivot = new Vector2(.5f, 1);
            track.offsetMin = new Vector2(14, -(top + 8)); track.offsetMax = new Vector2(-14, -top);
            var fill = Panel("Progress fill", track, color); Stretch(fill); Fill(fill, 0);
            return fill;
        }
        private static void Fill(RectTransform rect, float fraction) { rect.anchorMax = new Vector2(Mathf.Clamp01(fraction), 1); }
        private RectTransform Panel(string name, Transform parent, Color color)
        {
            var r = Rect(name, parent); var image = r.gameObject.AddComponent<Image>(); image.sprite = _rounded; image.type = Image.Type.Sliced;
            image.color = color; image.raycastTarget = false; return r;
        }
        private static RectTransform Rect(string name, Transform parent)
        {
            var go = new GameObject(name, typeof(RectTransform)); go.layer = 5; var rect = go.GetComponent<RectTransform>(); rect.SetParent(parent, false); return rect;
        }
        private static void Stretch(RectTransform rect) { rect.anchorMin = Vector2.zero; rect.anchorMax = Vector2.one; rect.offsetMin = rect.offsetMax = Vector2.zero; }
        private static Text Label(string name, Transform parent, int size, Color color, float left, float top, float right, float height)
        {
            var rect = Rect(name, parent); rect.anchorMin = new Vector2(0, 1); rect.anchorMax = Vector2.one; rect.pivot = new Vector2(0, 1);
            rect.offsetMin = new Vector2(left, -(top + height)); rect.offsetMax = new Vector2(right, -top);
            var label = rect.gameObject.AddComponent<Text>(); label.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf"); label.fontSize = size;
            label.color = color; label.alignment = TextAnchor.MiddleLeft; label.raycastTarget = false; label.verticalOverflow = VerticalWrapMode.Truncate;
            return label;
        }
        private Sprite RoundedSprite()
        {
            const int size = 32, radius = 8;
            _texture = new Texture2D(size, size, TextureFormat.RGBA32, false); _texture.name = "Original HUD rounded panel";
            _texture.wrapMode = TextureWrapMode.Clamp; _texture.filterMode = FilterMode.Bilinear;
            var pixels = new Color32[size * size];
            for (int y = 0; y < size; y++) for (int x = 0; x < size; x++)
            {
                float dx = Mathf.Max(Mathf.Max(radius - x, x - (size - radius - 1)), 0); float dy = Mathf.Max(Mathf.Max(radius - y, y - (size - radius - 1)), 0);
                pixels[y * size + x] = new Color32(255, 255, 255, (byte)(255f * Mathf.Clamp01(radius + .5f - Mathf.Sqrt(dx * dx + dy * dy))));
            }
            _texture.SetPixels32(pixels); _texture.Apply();
            return Sprite.Create(_texture, new Rect(0, 0, size, size), Vector2.one * .5f, 100, 0, SpriteMeshType.FullRect, Vector4.one * radius);
        }
        private void OnDestroy() { if (_rounded != null) Destroy(_rounded); if (_texture != null) Destroy(_texture); }
    }
}
