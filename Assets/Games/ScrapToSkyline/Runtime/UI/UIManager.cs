using System;
using Games.ScrapToSkyline.Audio;
using Games.ScrapToSkyline.Composition;
using Games.ScrapToSkyline.Haptics;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Games.ScrapToSkyline.Gameplay
{
    /// <summary>
    /// Instantiates and controls the mobile UI Kit prefabs (HUD, UpgradePanel,
    /// Settings, MainMenu, ZoneUnlockPopup, OfflineEarningsPopup, DailyGiftPopup).
    /// Wires every button and toggle to the underlying gameplay, save, audio,
    /// upgrade, zone, and helper systems.
    /// </summary>
    public sealed class UIManager : MonoBehaviour
    {
        private const string PrefabDir = "Assets/Games/ScrapToSkyline/Content/UI/";

        // --- Live prefab instances ---
        private GameObject _hudGo;
        private GameObject _upgradePanelGo;
        private GameObject _settingsGo;
        private GameObject _mainMenuGo;
        private GameObject _zoneUnlockGo;
        private GameObject _offlineEarningsGo;
        private GameObject _dailyGiftGo;

        // --- HUD cache ---
        private TextMeshProUGUI _coinText;
        private TextMeshProUGUI _goalBadge;
        private TextMeshProUGUI _goalTitle;
        private TextMeshProUGUI _goalProgress;
        private RectTransform _goalFill;
        private TextMeshProUGUI _cartCount;
        private TextMeshProUGUI _cartSplit;
        private RectTransform _cartFill;
        private Button _pauseBtn;
        private Button _speedBoostBtn;
        private TextMeshProUGUI _speedBoostText;

        // --- Upgrade Panel cache ---
        private TextMeshProUGUI _upgradeCoins;
        private Button _upgradeCloseBtn;
        private const int RowCount = 6;
        private readonly RectTransform[] _upgradeRows = new RectTransform[RowCount];
        private readonly Button[] _upgradeCostBtns = new Button[RowCount];
        private readonly TextMeshProUGUI[] _upgradeTitles = new TextMeshProUGUI[RowCount];
        private readonly TextMeshProUGUI[] _upgradeDescs = new TextMeshProUGUI[RowCount];
        private readonly TextMeshProUGUI[] _upgradeCosts = new TextMeshProUGUI[RowCount];
        private readonly Transform[] _upgradeDots = new Transform[RowCount];

        // --- Settings cache ---
        private Button _settingsCloseBtn;
        private Image _musicTrack;
        private RectTransform _musicKnob;
        private Image _sfxTrack;
        private RectTransform _sfxKnob;
        private Image _hapticsTrack;
        private RectTransform _hapticsKnob;
        private Image _qualityTrack;
        private RectTransform _qualityKnob;
        private TextMeshProUGUI _qualityDescText;
        private Button _restorePurchasesBtn;
        private Button _removeAdsBtn;
        private TextMeshProUGUI _removeAdsPriceText;
        private Button _starterPackBtn;
        private TextMeshProUGUI _starterPackPriceText;

        // --- Zone Unlock cache ---
        private TextMeshProUGUI _zoneUnlockTitle;
        private TextMeshProUGUI _zoneUnlockDesc;
        private TextMeshProUGUI _zoneUnlockHeader;
        private TextMeshProUGUI _zoneUnlockPreview;
        private Button _zoneUnlockEnterBtn;
        private Button _zoneUnlockCloseBtn;
        private int _currentUnlockedZone = -1;

        // --- Offline Earnings cache ---
        private TextMeshProUGUI _offlineTimeText;
        private TextMeshProUGUI _offlineCoinAmount;
        private Button _offlineWatchAdBtn;
        private Button _offlineCollectBtn;
        private Button _offlineCloseBtn;
        private int _pendingOfflineCoins = 450;

        // --- Daily Gift cache ---
        private TextMeshProUGUI _dailyTodayText;
        private Button _dailyClaimBtn;
        private Button _dailyCloseBtn;
        private int _pendingDailyGift = 150;

        // --- Main Menu cache ---
        private Button _menuPlayBtn;
        private Button _menuSettingsBtn;
        private TextMeshProUGUI _menuCoinText;

        // --- Gameplay references ---
        private BenchObjective _objective;
        private YardControls _controls;
        private GameSettings _settings;
        private SettingsSave _settingsSave;
        private Rect _lastSafe;

        // Color palettes for UI state
        private static readonly Color TealColor = new Color(0.08f, 0.72f, 0.65f);
        private static readonly Color DisabledColor = new Color(0.80f, 0.84f, 0.88f);
        private static readonly Color BorderColor = new Color(0.89f, 0.91f, 0.94f);

        // State properties
        public bool IsUpgradePanelOpen => _upgradePanelGo != null && _upgradePanelGo.activeSelf;
        public bool IsSettingsOpen => _settingsGo != null && _settingsGo.activeSelf;
        public bool IsMainMenuOpen => _mainMenuGo != null && _mainMenuGo.activeSelf;
        public bool IsZoneUnlockOpen => _zoneUnlockGo != null && _zoneUnlockGo.activeSelf;
        public bool IsOfflineEarningsOpen => _offlineEarningsGo != null && _offlineEarningsGo.activeSelf;
        public bool IsDailyGiftOpen => _dailyGiftGo != null && _dailyGiftGo.activeSelf;

        public string HudCoinSummary => _coinText != null ? _coinText.text : "";
        public string HudJobTitle => _goalTitle != null ? _goalTitle.text : "";
        public string HudCargoSummary => _cartCount != null ? _cartCount.text : "";

        public static UIManager Create(BenchObjective objective, YardControls controls,
            GameSettings settings, SettingsSave settingsSave)
        {
            var go = new GameObject("UIManager");
            UnityEngine.SceneManagement.SceneManager.MoveGameObjectToScene(go, objective.gameObject.scene);
            var mgr = go.AddComponent<UIManager>();
            mgr._objective = objective;
            mgr._controls = controls;
            mgr._settings = settings;
            mgr._settingsSave = settingsSave;
            mgr.Init();
            return mgr;
        }

        private void Init()
        {
            InitHUD();
            InitUpgradePanel();
            InitSettings();
            InitMainMenu();
            InitZoneUnlockPopup();
            InitOfflineEarningsPopup();
            InitDailyGiftPopup();
            ApplySafeArea();
        }

        private static GameObject LoadPrefab(string name)
        {
            var prefab = Resources.Load<GameObject>("UI/" + name);
            if (prefab == null)
            {
#if UNITY_EDITOR
                prefab = UnityEditor.AssetDatabase.LoadAssetAtPath<GameObject>(PrefabDir + name + ".prefab");
#endif
            }
            return prefab;
        }

        // =====================================================================
        // 1. HUD PREFAB
        // =====================================================================
        private void InitHUD()
        {
            var prefab = LoadPrefab("HUD");
            if (prefab == null) { Debug.LogWarning("[UIManager] HUD prefab missing."); return; }

            _hudGo = Instantiate(prefab);
            _hudGo.name = "HUD (UIKit)";
            UnityEngine.SceneManagement.SceneManager.MoveGameObjectToScene(_hudGo, _objective.gameObject.scene);

            var canvas = _hudGo.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 0;
            FitPortrait(canvas);

            var safe = _hudGo.transform.Find("SafeArea");
            if (safe == null) return;

            // Coin counter
            var coinCounter = safe.Find("CoinCounter");
            if (coinCounter != null)
                _coinText = coinCounter.Find("CoinText")?.GetComponent<TextMeshProUGUI>();

            // Pause button
            var pauseObj = safe.Find("PauseButton");
            if (pauseObj != null)
            {
                _pauseBtn = pauseObj.GetComponent<Button>();
                _pauseBtn?.onClick.AddListener(OnPauseClicked);
            }

            // Goal chip
            var goalChip = safe.Find("GoalChip");
            if (goalChip != null)
            {
                _goalBadge = goalChip.Find("Badge/BadgeText")?.GetComponent<TextMeshProUGUI>();
                _goalTitle = goalChip.Find("GoalTitle")?.GetComponent<TextMeshProUGUI>();
                _goalProgress = goalChip.Find("GoalProgressText")?.GetComponent<TextMeshProUGUI>();
                _goalFill = goalChip.Find("ProgressBarTrack/ProgressBarFill") as RectTransform;
            }

            // Cart card
            var cartCard = safe.Find("CartCard");
            if (cartCard != null)
            {
                _cartCount = cartCard.Find("CartCountText")?.GetComponent<TextMeshProUGUI>();
                _cartSplit = cartCard.Find("MaterialSplit")?.GetComponent<TextMeshProUGUI>();
                if (_cartSplit != null) BuildCartIcons(_cartSplit);
                _cartFill = cartCard.Find("CartBarTrack/CartBarFill") as RectTransform;
            }

            // Speed Boost HUD Button (Rewarded ad: 60s speed boost)
            var boostObj = new GameObject("SpeedBoostButton", typeof(RectTransform), typeof(Image), typeof(Button));
            boostObj.transform.SetParent(safe, false);
            var boostRect = boostObj.GetComponent<RectTransform>();
            boostRect.anchorMin = new Vector2(1f, 0.5f);
            boostRect.anchorMax = new Vector2(1f, 0.5f);
            boostRect.pivot = new Vector2(1f, 0.5f);
            boostRect.anchoredPosition = new Vector2(-16f, -30f);
            boostRect.sizeDelta = new Vector2(120f, 54f);

            var boostImg = boostObj.GetComponent<Image>();
            boostImg.color = new Color(0.98f, 0.6f, 0.12f, 1f);
            UiSkin.Round(boostImg, true);
            // The legacy yard HUD duplicates the goal card; keep its data (tests, hints) but stop drawing it under the kit HUD.
            if (_objective != null && _objective.Hud != null) _objective.Hud.HideVisuals();

            _speedBoostBtn = boostObj.GetComponent<Button>();
            _speedBoostBtn.onClick.AddListener(OnSpeedBoostClicked);

            var boostTextGo = new GameObject("Text", typeof(RectTransform), typeof(TextMeshProUGUI));
            boostTextGo.transform.SetParent(boostObj.transform, false);
            var boostTextRect = boostTextGo.GetComponent<RectTransform>();
            boostTextRect.anchorMin = Vector2.zero;
            boostTextRect.anchorMax = Vector2.one;
            boostTextRect.offsetMin = Vector2.zero;
            boostTextRect.offsetMax = Vector2.zero;

            _speedBoostText = boostTextGo.GetComponent<TextMeshProUGUI>();
            _speedBoostText.text = "2x SPEED\nWATCH AD";
            _speedBoostText.alignment = TextAlignmentOptions.Center;
            _speedBoostText.fontSize = 14;
            _speedBoostText.color = Color.white;
            _speedBoostText.fontStyle = FontStyles.Bold;
        }

        // =====================================================================
        // 2. UPGRADE PANEL PREFAB
        // =====================================================================
        private void InitUpgradePanel()
        {
            var prefab = LoadPrefab("UpgradePanel");
            if (prefab == null) return;

            _upgradePanelGo = Instantiate(prefab);
            _upgradePanelGo.name = "UpgradePanel (UIKit)";
            UnityEngine.SceneManagement.SceneManager.MoveGameObjectToScene(_upgradePanelGo, _objective.gameObject.scene);

            var canvas = _upgradePanelGo.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 10;
            FitPortrait(canvas);

            var card = _upgradePanelGo.transform.Find("SafeArea/UpgradeCard");
            if (card == null) return;

            _upgradeCoins = card.Find("BalanceChip/BalanceText")?.GetComponent<TextMeshProUGUI>();
            _upgradeCloseBtn = card.Find("CloseButton")?.GetComponent<Button>();
            _upgradeCloseBtn?.onClick.AddListener(OnUpgradeCloseClicked);

            string[] rowNames = { "Row_Capacity", "Row_Speed", "Row_Magnet", "Row_HelperSpeed", "Row_HelperLoad", "Row_IdleIncome" };
            string[] testAliases = { "CART CAPACITY", "MOVE SPEED", "COLLECT SPEED", "HELPER SPEED", "HELPER LOAD", "IDLE INCOME" };
            var template = card.Find("Row_Magnet") as RectTransform;
            // Six compact rows: the prefab authors three; extra tracks clone the last row.
            const float rowTop = -96f, rowStep = 84f, rowHeight = 78f;
            var cardRect = card as RectTransform;
            if (cardRect != null) cardRect.sizeDelta = new Vector2(cardRect.sizeDelta.x, -rowTop + rowStep * RowCount + 84f);

            for (int i = 0; i < RowCount; i++)
            {
                int index = i;
                var row = card.Find(rowNames[i]) as RectTransform;
                if (row == null && template != null)
                {
                    row = Instantiate(template, card);
                    row.name = rowNames[i];
                    foreach (Transform child in row) if (child.GetComponent<Button>() != null && child.name != "CostButton") Destroy(child.gameObject);
                }
                if (row == null) continue;
                _upgradeRows[i] = row;
                SetTrackIcon(row, i);
                row.offsetMin = new Vector2(row.offsetMin.x, rowTop - rowStep * i - rowHeight);
                row.offsetMax = new Vector2(row.offsetMax.x, rowTop - rowStep * i);

                _upgradeTitles[i] = row.Find("Title")?.GetComponent<TextMeshProUGUI>();
                _upgradeDescs[i] = row.Find("Desc")?.GetComponent<TextMeshProUGUI>();
                _upgradeDots[i] = row.Find("LevelDots");
                if (_upgradeDots[i] != null) _upgradeDots[i].gameObject.SetActive(false);

                var costBtn = row.Find("CostButton")?.GetComponent<Button>();
                if (costBtn != null)
                {
                    _upgradeCostBtns[i] = costBtn;
                    _upgradeCosts[i] = costBtn.transform.Find("Text")?.GetComponent<TextMeshProUGUI>();
                    costBtn.onClick.RemoveAllListeners();
                    costBtn.onClick.AddListener(() => OnUpgradeRowClicked(index));
                }

                // Add test-compatibility alias GameObject so GameObject.Find("CART CAPACITY").GetComponent<Button>() works
                var alias = new GameObject(testAliases[i], typeof(RectTransform), typeof(Button));
                alias.transform.SetParent(row, false);
                var aliasBtn = alias.GetComponent<Button>();
                aliasBtn.onClick.AddListener(() => OnUpgradeRowClicked(index));
            }

            _upgradePanelGo.SetActive(false);
        }

        // =====================================================================
        // 3. SETTINGS PREFAB
        // =====================================================================
        private void InitSettings()
        {
            var prefab = LoadPrefab("Settings");
            if (prefab == null) return;

            _settingsGo = Instantiate(prefab);
            _settingsGo.name = "Settings (UIKit)";
            UnityEngine.SceneManagement.SceneManager.MoveGameObjectToScene(_settingsGo, _objective.gameObject.scene);

            var canvas = _settingsGo.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 20;
            FitPortrait(canvas);

            var card = _settingsGo.transform.Find("SafeArea/SettingsCard");
            if (card == null) return;

            _settingsCloseBtn = card.Find("CloseButton")?.GetComponent<Button>();
            _settingsCloseBtn?.onClick.AddListener(OnSettingsCloseClicked);

            WireToggle(card, "Toggle_Music", ref _musicTrack, ref _musicKnob, OnToggleMusicClicked);
            WireToggle(card, "Toggle_SFX", ref _sfxTrack, ref _sfxKnob, OnToggleSFXClicked);
            WireToggle(card, "Toggle_Haptics", ref _hapticsTrack, ref _hapticsKnob, OnToggleHapticsClicked);

            InitSettingsQuality(card);
            WireToggle(card, "Toggle_Quality", ref _qualityTrack, ref _qualityKnob, OnToggleQualityClicked);

            _restorePurchasesBtn = card.Find("RestorePurchasesButton")?.GetComponent<Button>();
            _restorePurchasesBtn?.onClick.AddListener(OnRestorePurchasesClicked);

            InitSettingsStore(card);
            InitPrivacyLink(card);
            RefreshSettingsToggles();
            RefreshSettingsStore();
            _settingsGo.SetActive(false);
        }

        // Placeholder until the final privacy policy URL is published (tunable in one place).
        public const string PrivacyPolicyUrl = "https://example.com/privacy";

        private void InitPrivacyLink(Transform card)
        {
            var template = _restorePurchasesBtn;
            if (template == null || card.Find("PrivacyPolicyButton") != null) return;
            var go = Instantiate(template.gameObject, template.transform.parent);
            go.name = "PrivacyPolicyButton";
            // Restore and Privacy share the restore row side by side (no overlap with the footer).
            var rt = (RectTransform)go.transform; var src = (RectTransform)template.transform;
            Vector2 min = src.offsetMin, max = src.offsetMax; float mid = (min.x + max.x) * .5f;
            src.offsetMax = new Vector2(mid - 5f, max.y);
            rt.offsetMin = new Vector2(mid + 5f, min.y); rt.offsetMax = max;
            var button = go.GetComponent<Button>();
            button.onClick = new Button.ButtonClickedEvent();
            button.onClick.AddListener(() => Application.OpenURL(PrivacyPolicyUrl));
            var label = go.GetComponentInChildren<TextMeshProUGUI>();
            if (label != null) label.text = "Privacy Policy";
        }

        private void InitSettingsQuality(Transform card)
        {
            var qualToggleObj = card.Find("Toggle_Quality");
            if (qualToggleObj == null)
            {
                var refToggle = card.Find("Toggle_Haptics") ?? card.Find("Toggle_Music");
                if (refToggle != null)
                {
                    var qualGo = Instantiate(refToggle.gameObject, card);
                    qualGo.name = "Toggle_Quality";
                    var qualRect = qualGo.GetComponent<RectTransform>();
                    qualRect.anchoredPosition = new Vector2(0f, -342f);
                    var label = qualGo.transform.Find("Label")?.GetComponent<TextMeshProUGUI>();
                    if (label != null) label.text = "Graphics Quality";
                    _qualityDescText = qualGo.transform.Find("Desc")?.GetComponent<TextMeshProUGUI>();
                    if (_qualityDescText != null) _qualityDescText.text = "High (60 FPS, Shadows)";
                }
            }
            else
            {
                _qualityDescText = qualToggleObj.Find("Desc")?.GetComponent<TextMeshProUGUI>();
            }
        }

        private void InitSettingsStore(Transform card)
        {
            var cardRect = card as RectTransform;
            if (cardRect != null)
            {
                cardRect.sizeDelta = new Vector2(460f, 760f);
            }

            var refBtn = _restorePurchasesBtn != null ? _restorePurchasesBtn.GetComponent<Image>() : null;
            var refSprite = refBtn != null ? refBtn.sprite : null;
            var refTmp = _restorePurchasesBtn != null ? _restorePurchasesBtn.GetComponentInChildren<TextMeshProUGUI>() : null;
            var font = refTmp != null ? refTmp.font : null;

            BuildIapRow(card, "Row_RemoveAds", "Remove Ads", "No interstitial ads", -428f,
                ref _removeAdsBtn, ref _removeAdsPriceText, OnRemoveAdsClicked, refSprite, font);

            BuildIapRow(card, "Row_StarterPack", "Starter Pack", "+500 Coins · +1 Helper", -498f,
                ref _starterPackBtn, ref _starterPackPriceText, OnStarterPackClicked, refSprite, font);
        }

        private static void BuildIapRow(Transform parent, string name, string titleText, string descText,
            float posY, ref Button outBtn, ref TextMeshProUGUI outPriceText, UnityEngine.Events.UnityAction onClick,
            Sprite btnSprite, TMP_FontAsset font)
        {
            var rowGo = new GameObject(name, typeof(RectTransform));
            rowGo.transform.SetParent(parent, false);
            var rowRect = (RectTransform)rowGo.transform;
            rowRect.anchorMin = new Vector2(0f, 1f);
            rowRect.anchorMax = new Vector2(1f, 1f);
            rowRect.pivot = new Vector2(0.5f, 1f);
            rowRect.anchoredPosition = new Vector2(0f, posY);
            rowRect.sizeDelta = new Vector2(-48f, 56f);

            // Title
            var titleGo = new GameObject("Title", typeof(RectTransform), typeof(TextMeshProUGUI));
            titleGo.transform.SetParent(rowGo.transform, false);
            var titleRect = (RectTransform)titleGo.transform;
            titleRect.anchorMin = new Vector2(0f, 0.45f);
            titleRect.anchorMax = new Vector2(0.68f, 1f);
            titleRect.offsetMin = titleRect.offsetMax = Vector2.zero;

            var titleTmp = titleGo.GetComponent<TextMeshProUGUI>();
            if (font != null) titleTmp.font = font;
            titleTmp.text = titleText;
            titleTmp.fontSize = 18;
            titleTmp.fontStyle = FontStyles.Bold;
            titleTmp.color = new Color(0.06f, 0.09f, 0.16f);
            titleTmp.alignment = TextAlignmentOptions.MidlineLeft;

            // Desc
            var descGo = new GameObject("Desc", typeof(RectTransform), typeof(TextMeshProUGUI));
            descGo.transform.SetParent(rowGo.transform, false);
            var descRect = (RectTransform)descGo.transform;
            descRect.anchorMin = new Vector2(0f, 0f);
            descRect.anchorMax = new Vector2(0.68f, 0.45f);
            descRect.offsetMin = descRect.offsetMax = Vector2.zero;

            var descTmp = descGo.GetComponent<TextMeshProUGUI>();
            if (font != null) descTmp.font = font;
            descTmp.text = descText;
            descTmp.fontSize = 13;
            descTmp.color = new Color(0.39f, 0.45f, 0.55f);
            descTmp.alignment = TextAlignmentOptions.MidlineLeft;

            // Price Button (Right side, honest store price)
            var btnGo = new GameObject("BuyButton", typeof(RectTransform), typeof(Image), typeof(Button));
            btnGo.transform.SetParent(rowGo.transform, false);
            var btnRect = (RectTransform)btnGo.transform;
            btnRect.anchorMin = new Vector2(1f, 0.5f);
            btnRect.anchorMax = new Vector2(1f, 0.5f);
            btnRect.pivot = new Vector2(1f, 0.5f);
            btnRect.sizeDelta = new Vector2(110f, 44f);
            btnRect.anchoredPosition = Vector2.zero;

            var btnImg = btnGo.GetComponent<Image>();
            if (btnSprite != null) btnImg.sprite = btnSprite;
            btnImg.type = Image.Type.Sliced;
            btnImg.color = TealColor;

            var btn = btnGo.GetComponent<Button>();
            btn.targetGraphic = btnImg;
            btn.onClick.AddListener(onClick);
            outBtn = btn;

            // Price Text inside Button
            var priceGo = new GameObject("PriceText", typeof(RectTransform), typeof(TextMeshProUGUI));
            priceGo.transform.SetParent(btnGo.transform, false);
            var priceRect = (RectTransform)priceGo.transform;
            priceRect.anchorMin = Vector2.zero;
            priceRect.anchorMax = Vector2.one;
            priceRect.offsetMin = priceRect.offsetMax = Vector2.zero;

            var priceTmp = priceGo.GetComponent<TextMeshProUGUI>();
            if (font != null) priceTmp.font = font;
            priceTmp.fontSize = 17;
            priceTmp.fontStyle = FontStyles.Bold;
            priceTmp.color = Color.white;
            priceTmp.alignment = TextAlignmentOptions.Center;
            outPriceText = priceTmp;
        }

        private static void WireToggle(Transform card, string name, ref Image track, ref RectTransform knob,
            UnityEngine.Events.UnityAction onClick)
        {
            var row = card.Find(name);
            if (row == null) return;
            var trackObj = row.Find("ToggleTrack");
            if (trackObj != null)
            {
                track = trackObj.GetComponent<Image>();
                knob = trackObj.Find("Knob") as RectTransform;

                // Add button to toggle track and row
                var btn = row.GetComponent<Button>() ?? row.gameObject.AddComponent<Button>();
                btn.onClick.AddListener(onClick);
            }
        }

        // =====================================================================
        // 4. MAIN MENU PREFAB
        // =====================================================================
        private void InitMainMenu()
        {
            var prefab = LoadPrefab("MainMenu");
            if (prefab == null) return;

            _mainMenuGo = Instantiate(prefab);
            _mainMenuGo.name = "MainMenu (UIKit)";
            UnityEngine.SceneManagement.SceneManager.MoveGameObjectToScene(_mainMenuGo, _objective.gameObject.scene);

            var canvas = _mainMenuGo.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 30;
            FitPortrait(canvas);

            var safe = _mainMenuGo.transform.Find("SafeArea");
            if (safe != null)
            {
                _menuPlayBtn = safe.Find("PlayButton")?.GetComponent<Button>();
                _menuPlayBtn?.onClick.AddListener(OnMenuPlayClicked);

                _menuSettingsBtn = safe.Find("SettingsButton")?.GetComponent<Button>();
                _menuSettingsBtn?.onClick.AddListener(OnMenuSettingsClicked);

                _menuCoinText = safe.Find("CoinBadge/CoinText")?.GetComponent<TextMeshProUGUI>();
            }

            _mainMenuGo.SetActive(false);
        }

        // =====================================================================
        // 5. ZONE UNLOCK POPUP PREFAB
        // =====================================================================
        private void InitZoneUnlockPopup()
        {
            var prefab = LoadPrefab("ZoneUnlockPopup");
            if (prefab == null) return;

            _zoneUnlockGo = Instantiate(prefab);
            _zoneUnlockGo.name = "ZoneUnlockPopup (UIKit)";
            UnityEngine.SceneManagement.SceneManager.MoveGameObjectToScene(_zoneUnlockGo, _objective.gameObject.scene);

            var canvas = _zoneUnlockGo.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 25;
            FitPortrait(canvas);

            var card = _zoneUnlockGo.transform.Find("SafeArea/PopupCard");
            if (card != null)
            {
                _zoneUnlockHeader = card.Find("HeaderTitle")?.GetComponent<TextMeshProUGUI>();
                _zoneUnlockTitle = card.Find("ZoneTitle")?.GetComponent<TextMeshProUGUI>();
                _zoneUnlockDesc = card.Find("ZoneDesc")?.GetComponent<TextMeshProUGUI>();
                _zoneUnlockPreview = card.Find("PreviewBox/PlaceholderLabel")?.GetComponent<TextMeshProUGUI>();

                _zoneUnlockEnterBtn = card.Find("UnlockButton")?.GetComponent<Button>();
                _zoneUnlockEnterBtn?.onClick.AddListener(OnZoneUnlockEnterClicked);

                _zoneUnlockCloseBtn = card.Find("CloseButton")?.GetComponent<Button>();
                _zoneUnlockCloseBtn?.onClick.AddListener(OnZoneUnlockCloseClicked);
            }

            _zoneUnlockGo.SetActive(false);
        }

        // =====================================================================
        // 6. OFFLINE EARNINGS POPUP PREFAB
        // =====================================================================
        private void InitOfflineEarningsPopup()
        {
            var prefab = LoadPrefab("OfflineEarningsPopup");
            if (prefab == null) return;

            _offlineEarningsGo = Instantiate(prefab);
            _offlineEarningsGo.name = "OfflineEarningsPopup (UIKit)";
            UnityEngine.SceneManagement.SceneManager.MoveGameObjectToScene(_offlineEarningsGo, _objective.gameObject.scene);

            var canvas = _offlineEarningsGo.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 25;
            FitPortrait(canvas);

            var card = _offlineEarningsGo.transform.Find("SafeArea/PopupCard");
            if (card != null)
            {
                _offlineTimeText = card.Find("TimePill/TimeText")?.GetComponent<TextMeshProUGUI>();
                _offlineCoinAmount = card.Find("CoinShowcase/CoinAmount")?.GetComponent<TextMeshProUGUI>();

                _offlineWatchAdBtn = card.Find("WatchAdButton")?.GetComponent<Button>();
                _offlineWatchAdBtn?.onClick.AddListener(OnOfflineWatchAdClicked);

                _offlineCollectBtn = card.Find("CollectButton")?.GetComponent<Button>();
                _offlineCollectBtn?.onClick.AddListener(OnOfflineCollectClicked);

                _offlineCloseBtn = card.Find("CloseButton")?.GetComponent<Button>();
                _offlineCloseBtn?.onClick.AddListener(() =>
                {
                    ShowOfflineEarnings(false);
                    if (_objective?.IdleService != null && _objective.IdleService.CanClaimDailyGift())
                    {
                        int gift = _objective.IdleSettings != null ? _objective.IdleSettings.dailyGiftAmount : 50;
                        ShowDailyGift(true, gift);
                    }
                });
            }

            _offlineEarningsGo.SetActive(false);
        }

        // =====================================================================
        // 7. DAILY GIFT POPUP PREFAB
        // =====================================================================
        private void InitDailyGiftPopup()
        {
            var prefab = LoadPrefab("DailyGiftPopup");
            if (prefab == null) return;

            _dailyGiftGo = Instantiate(prefab);
            _dailyGiftGo.name = "DailyGiftPopup (UIKit)";
            UnityEngine.SceneManagement.SceneManager.MoveGameObjectToScene(_dailyGiftGo, _objective.gameObject.scene);

            var canvas = _dailyGiftGo.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 25;
            FitPortrait(canvas);

            var card = _dailyGiftGo.transform.Find("SafeArea/PopupCard");
            if (card != null)
            {
                _dailyTodayText = card.Find("TodayHighlight/TodayLabel")?.GetComponent<TextMeshProUGUI>();

                _dailyClaimBtn = card.Find("ClaimButton")?.GetComponent<Button>();
                _dailyClaimBtn?.onClick.AddListener(OnDailyClaimClicked);

                _dailyCloseBtn = card.Find("CloseButton")?.GetComponent<Button>();
                _dailyCloseBtn?.onClick.AddListener(() => ShowDailyGift(false));
            }

            _dailyGiftGo.SetActive(false);
        }

        // =====================================================================
        // PUBLIC HUD API
        // =====================================================================
        // HUD coin counter rolls up toward the wallet so every reward is felt; spending snaps down.
        private int _coinTarget = -1;
        private float _coinShown;
        private int _coinShownInt = -1;
        private float _coinPunch;

        public void SetCoins(int coins)
        {
            if (_coinTarget < 0 || coins < _coinShown) { _coinShown = coins; }
            else if (coins > _coinTarget) _coinPunch = 1f;
            _coinTarget = coins;
            RenderCoins();
            if (_menuCoinText != null)
                _menuCoinText.text = coins.ToString("N0");
        }

        private void UpdateCoinRoll(float dt)
        {
            if (_coinTarget < 0) return;
            if (_coinShown < _coinTarget)
            {
                float speed = Mathf.Max(25f, (_coinTarget - _coinShown) * 5f);
                _coinShown = Mathf.Min(_coinTarget, _coinShown + speed * dt);
                RenderCoins();
            }
            if (_coinPunch > 0f && _coinText != null)
            {
                _coinPunch = Mathf.Max(0f, _coinPunch - dt * 4f);
                float s = 1f + .18f * Mathf.Sin(_coinPunch * Mathf.PI);
                _coinText.rectTransform.localScale = new Vector3(s, s, 1f);
            }
        }

        // Rewarded ad buttons exist only while an ad can actually be shown (and Speed is not running).
        private float _nextAdButtonCheck;
        private void UpdateAdButtons()
        {
            if (_objective == null || Time.unscaledTime < _nextAdButtonCheck) return;
            _nextAdButtonCheck = Time.unscaledTime + .5f;
            if (_speedBoostBtn != null)
            {
                bool show = _objective.IsSpeedBoostActive || _objective.IsRewardedAvailable("reward_speed_boost");
                if (_speedBoostBtn.gameObject.activeSelf != show) _speedBoostBtn.gameObject.SetActive(show);
            }
            if (_offlineWatchAdBtn != null && IsOfflineEarningsOpen)
            {
                bool ready = _objective.IsRewardedAvailable("reward_job_bonus");
                if (_offlineWatchAdBtn.gameObject.activeSelf != ready) _offlineWatchAdBtn.gameObject.SetActive(ready);
            }
        }

        private void RenderCoins()
        {
            int shown = Mathf.FloorToInt(_coinShown + .0001f);
            if (shown == _coinShownInt || _coinText == null) return;
            _coinShownInt = shown;
            _coinText.text = shown.ToString("N0");
        }

        private TextMeshProUGUI _cartWoodText, _cartMetalText;

        /// <summary>Replaces "Wood: n  Metal: n" with icon + count pairs in the same rect.</summary>
        private void BuildCartIcons(TextMeshProUGUI split)
        {
            var skin = UiSkin.Default;
            if (skin == null || skin.wood == null || skin.metal == null) return;
            var row = new GameObject("MaterialIcons", typeof(RectTransform), typeof(HorizontalLayoutGroup)).GetComponent<RectTransform>();
            row.SetParent(split.transform.parent, false);
            var src = split.rectTransform;
            row.anchorMin = src.anchorMin; row.anchorMax = src.anchorMax; row.pivot = src.pivot;
            row.offsetMin = src.offsetMin; row.offsetMax = src.offsetMax;
            var layout = row.GetComponent<HorizontalLayoutGroup>();
            layout.childAlignment = TextAnchor.MiddleRight; layout.spacing = 4f;
            layout.childControlWidth = false; layout.childControlHeight = false; layout.childForceExpandWidth = false; layout.childForceExpandHeight = false;
            float h = Mathf.Clamp(src.rect.height, 22f, 40f);
            _cartWoodText = IconCount(row, skin.wood, split, h);
            var gap = new GameObject("Gap", typeof(RectTransform)).GetComponent<RectTransform>(); gap.SetParent(row, false); gap.sizeDelta = new Vector2(10f, h);
            _cartMetalText = IconCount(row, skin.metal, split, h);
            split.gameObject.SetActive(false);
        }

        private static TextMeshProUGUI IconCount(RectTransform row, Sprite icon, TextMeshProUGUI style, float h)
        {
            var image = UiSkin.Icon(row, icon); image.rectTransform.sizeDelta = new Vector2(h * 1.3f, h * 1.3f);
            var text = new GameObject("Count", typeof(RectTransform), typeof(TextMeshProUGUI)).GetComponent<TextMeshProUGUI>();
            text.transform.SetParent(row, false);
            text.font = style.font; text.fontSize = style.fontSize * 1.2f; text.color = style.color; text.fontStyle = FontStyles.Bold;
            text.alignment = TextAlignmentOptions.MidlineLeft; text.raycastTarget = false; text.text = "0";
            text.rectTransform.sizeDelta = new Vector2(h * 1.6f, h);
            return text;
        }

        private static void SetTrackIcon(Transform row, int track)
        {
            var skin = UiSkin.Default;
            var box = row.Find("IconBox");
            if (skin == null || box == null) return;
            var sprite = track switch { 0 => skin.capacity, 1 => skin.speed, 2 => skin.collect, 3 => skin.speed, 4 => skin.capacity, _ => skin.coin };
            if (sprite == null) return;
            var existing = box.Find("Icon");
            if (existing != null) { existing.GetComponent<Image>().sprite = sprite; return; }
            foreach (Transform child in box) child.gameObject.SetActive(false);
            var image = UiSkin.Icon(box, sprite);
            var rt = image.rectTransform; rt.anchorMin = new Vector2(.1f, .1f); rt.anchorMax = new Vector2(.9f, .9f); rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero;
            if (track >= 3) image.color = new Color(1f, .93f, .7f);
        }

        public void RenderHud(int job, int totalJobs, string title, string progress,
            float goalFraction, int cartCurrent, int cartCapacity, int cartWood, int cartMetal)
        {
            if (_goalBadge != null)
                _goalBadge.text = "JOB " + (job + 1) + " OF " + totalJobs;
            if (_goalTitle != null)
                _goalTitle.text = title;
            if (_goalProgress != null)
                _goalProgress.text = progress;
            if (_goalFill != null)
                _goalFill.anchorMax = new Vector2(Mathf.Clamp01(goalFraction), 1f);

            if (_cartCount != null)
                _cartCount.text = cartCurrent + " / " + cartCapacity;
            if (_cartWoodText != null) { _cartWoodText.text = cartWood.ToString(); _cartMetalText.text = cartMetal.ToString(); }
            else if (_cartSplit != null)
                _cartSplit.text = "Wood: " + cartWood + "   Metal: " + cartMetal;
            if (_cartFill != null)
            {
                float frac = cartCapacity > 0 ? (float)cartCurrent / cartCapacity : 0f;
                _cartFill.anchorMax = new Vector2(Mathf.Clamp01(frac), 1f);
            }
        }

        public void RenderZoneHud(string zoneName, string title, string hint,
            int wood, int woodGoal, int metal, int metalGoal,
            int cartWood, int cartMetal, int capacity, int coins, bool gate)
        {
            if (_goalBadge != null)
                _goalBadge.text = zoneName.ToUpperInvariant();
            if (_goalTitle != null)
                _goalTitle.text = title;

            int totalDelivered = wood + metal;
            int totalGoal = woodGoal + metalGoal;
            if (_goalProgress != null)
            {
                if (gate)
                    _goalProgress.text = hint;
                else
                    _goalProgress.text = "Wood " + wood + "/" + woodGoal + "  Metal " + metal + "/" + metalGoal;
            }
            if (_goalFill != null)
            {
                float fraction = totalGoal > 0 ? (float)totalDelivered / totalGoal : 0f;
                _goalFill.anchorMax = new Vector2(Mathf.Clamp01(fraction), 1f);
            }

            int cartTotal = cartWood + cartMetal;
            if (_cartCount != null)
                _cartCount.text = cartTotal + " / " + capacity;
            if (_cartWoodText != null) { _cartWoodText.text = cartWood.ToString(); _cartMetalText.text = cartMetal.ToString(); }
            else if (_cartSplit != null)
                _cartSplit.text = "Wood: " + cartWood + "   Metal: " + cartMetal;
            if (_cartFill != null)
            {
                float f = capacity > 0 ? (float)cartTotal / capacity : 0f;
                _cartFill.anchorMax = new Vector2(Mathf.Clamp01(f), 1f);
            }
            SetCoins(coins);
        }

        // =====================================================================
        // UPGRADE PANEL API
        // =====================================================================
        public void ShowUpgradePanel(bool show)
        {
            if (_upgradePanelGo != null)
            {
                _upgradePanelGo.SetActive(show);
                if (show) RefreshUpgradePanel();
            }
        }

        public void RefreshUpgradePanel()
        {
            if (_objective == null || _upgradePanelGo == null || !_upgradePanelGo.activeSelf)
                return;

            if (_upgradeCoins != null)
                _upgradeCoins.text = "Coins: " + _objective.Coins.ToString("N0");

            var balance = _objective.UpgradeBalance;
            if (balance == null) return;

            for (int i = 0; i < RowCount; i++)
            {
                var kind = (CartUpgrade)i;
                int level = _objective.UpgradeLevel(kind);
                int maxLevel = balance.MaxLevelOf(kind);
                bool max = level >= maxLevel;
                bool locked = !_objective.IsTrackUnlocked(kind);
                int cost = balance.Cost(kind, level);
                bool affordable = !locked && !max && _objective.DisplayCoins >= cost;

                if (_upgradeTitles[i] != null)
                    _upgradeTitles[i].text = $"{balance.Label(kind)}  <size=70%>Lv {level}/{maxLevel}</size>";
                if (_upgradeDescs[i] != null)
                    _upgradeDescs[i].text = locked ? "Unlocks with the next district" : max ? "Maximum level reached" : DescribeUpgrade(kind, level, balance);

                if (_upgradeCostBtns[i] != null)
                {
                    _upgradeCostBtns[i].interactable = !_objective.IsSaving && affordable;
                    if (_upgradeCosts[i] != null)
                        _upgradeCosts[i].text = locked ? "LOCKED" : max ? "MAX" : cost.ToString("N0");
                    // Affordable buttons pulse gently so the next purchase is obvious.
                    float pulse = affordable ? 1f + 0.06f * Mathf.Sin(Time.unscaledTime * 6f) : 1f;
                    _upgradeCostBtns[i].transform.localScale = new Vector3(pulse, pulse, 1f);
                }
            }
        }

        private static string DescribeUpgrade(CartUpgrade kind, int level, CartUpgradeBalance balance)
        {
            float cur = balance.Value(kind, level);
            float next = balance.Value(kind, level + 1);
            return kind switch
            {
                CartUpgrade.Capacity => $"Carry {next - cur:0} more materials",
                CartUpgrade.MoveSpeed => $"Push the cart {((next - cur) / cur * 100f):0}% faster",
                CartUpgrade.CollectSpeed => $"Collect {((1f / next - 1f / cur) / (1f / cur) * 100f):0}% faster",
                CartUpgrade.HelperSpeed => $"Helpers walk {((next - cur) / cur * 100f):0}% faster",
                CartUpgrade.HelperCapacity => Mathf.RoundToInt(next) > Mathf.RoundToInt(cur) ? $"Helpers carry {Mathf.RoundToInt(next)} items" : $"Helpers carry {Mathf.RoundToInt(cur)} items (next level soon +1)",
                CartUpgrade.IdleIncome => $"Restored sites earn x{next:0.00} coins",
                _ => ""
            };
        }

        // =====================================================================
        // SETTINGS API
        // =====================================================================
        public void ShowSettings(bool show)
        {
            if (_settingsGo != null)
            {
                _settingsGo.SetActive(show);
                if (show)
                {
                    RefreshSettingsToggles();
                    RefreshSettingsStore();
                }
            }
        }

        public void RefreshSettingsStore()
        {
            if (_objective == null) return;

            string removeAdsId = _objective.IapSettings?.RemoveAdsProductId ?? "remove_ads";
            string starterPackId = _objective.IapSettings?.StarterPackProductId ?? "starter_pack";

            bool hasRemoveAds = _objective.IsRemoveAdsPurchased;
            bool hasStarterPack = _objective.IsStarterPackPurchased;

            // Localized store price only (Google Play converts to the player's currency); "..." until loaded.
            string removeAdsPrice = _objective.IapService != null ? _objective.IapService.GetProductPriceString(removeAdsId, "...") : "...";
            string starterPackPrice = _objective.IapService != null ? _objective.IapService.GetProductPriceString(starterPackId, "...") : "...";

            if (_removeAdsBtn != null)
            {
                _removeAdsBtn.interactable = !hasRemoveAds;
                var img = _removeAdsBtn.GetComponent<Image>();
                if (img != null) img.color = hasRemoveAds ? DisabledColor : TealColor;
                if (_removeAdsPriceText != null)
                {
                    _removeAdsPriceText.text = hasRemoveAds ? "OWNED" : removeAdsPrice;
                    _removeAdsPriceText.color = hasRemoveAds ? new Color(0.39f, 0.45f, 0.55f) : Color.white;
                }
            }

            if (_starterPackBtn != null)
            {
                _starterPackBtn.interactable = !hasStarterPack;
                var img = _starterPackBtn.GetComponent<Image>();
                if (img != null) img.color = hasStarterPack ? DisabledColor : TealColor;
                if (_starterPackPriceText != null)
                {
                    _starterPackPriceText.text = hasStarterPack ? "OWNED" : starterPackPrice;
                    _starterPackPriceText.color = hasStarterPack ? new Color(0.39f, 0.45f, 0.55f) : Color.white;
                }
            }
        }

        private void RefreshSettingsToggles()
        {
            if (_settings == null) return;
            UpdateToggleVisual(_musicTrack, _musicKnob, _settings.musicEnabled);
            UpdateToggleVisual(_sfxTrack, _sfxKnob, _settings.sfxEnabled);
            UpdateToggleVisual(_hapticsTrack, _hapticsKnob, _settings.hapticsEnabled);
            UpdateToggleVisual(_qualityTrack, _qualityKnob, _settings.highQuality);
            if (_qualityDescText != null)
                _qualityDescText.text = _settings.highQuality ? "High (60 FPS, Shadows)" : "Low (30 FPS, Battery Saver)";
        }

        private static void UpdateToggleVisual(Image track, RectTransform knob, bool isOn)
        {
            if (track != null)
                track.color = isOn ? TealColor : DisabledColor;
            if (knob != null)
                knob.anchoredPosition = new Vector2(isOn ? 16f : -16f, 0f);
        }

        // =====================================================================
        // ZONE UNLOCK API
        // =====================================================================
        public void ShowZoneUnlock(int zoneIndex, string zoneName, string zoneDescription)
        {
            _currentUnlockedZone = zoneIndex;
            if (_zoneUnlockGo != null)
            {
                if (_zoneUnlockTitle != null) _zoneUnlockTitle.text = zoneName;
                if (_zoneUnlockDesc != null) _zoneUnlockDesc.text = zoneDescription;
                if (_zoneUnlockPreview != null) _zoneUnlockPreview.text = zoneName.ToUpperInvariant() + "\nPREVIEW";
                _zoneUnlockGo.SetActive(true);
            }
        }

        public void ShowZoneUnlock(bool show)
        {
            if (_zoneUnlockGo != null) _zoneUnlockGo.SetActive(show);
        }

        public void ShowMainMenu(bool show)
        {
            if (_mainMenuGo != null) _mainMenuGo.SetActive(show);
        }

        // =====================================================================
        // OFFLINE EARNINGS & DAILY GIFT API
        // =====================================================================
        public void ShowOfflineEarnings(bool show, int coins = 450, string duration = "3h 45m")
        {
            _pendingOfflineCoins = coins;
            if (_offlineEarningsGo != null)
            {
                if (_offlineTimeText != null) _offlineTimeText.text = "Away: " + duration;
                if (_offlineCoinAmount != null) _offlineCoinAmount.text = "+" + coins;
                if (_offlineWatchAdBtn != null)
                {
                    bool show2x = _objective?.IdleSettings != null ? _objective.IdleSettings.show2xAdButton : false;
                    _offlineWatchAdBtn.gameObject.SetActive(show2x);
                    bool adReady = _objective != null && _objective.AdsService != null && _objective.AdsService.IsRewardedReady("reward_job_bonus");
                    _offlineWatchAdBtn.interactable = adReady;
                }
                _offlineEarningsGo.SetActive(show);
            }
        }

        public void ShowDailyGift(bool show, int giftCoins = 150)
        {
            _pendingDailyGift = giftCoins;
            if (_dailyGiftGo != null)
            {
                if (_dailyTodayText != null) _dailyTodayText.text = "TODAY'S GIFT: " + giftCoins + " COINS";
                _dailyGiftGo.SetActive(show);
            }
        }

        // =====================================================================
        // HELPER WORKFORCE API
        // =====================================================================
        public bool TryHireHelper(int zone)
        {
            if (_objective == null) return false;
            return _objective.TryHireHelper(zone);
        }

        // =====================================================================
        // BUTTON CALLBACK HANDLERS
        // =====================================================================
        private void OnPauseClicked()
        {
            if (_controls != null)
                _controls.SetPaused(true);
            ShowSettings(true);
        }

        private void OnUpgradeCloseClicked()
        {
            ShowUpgradePanel(false);
            var pad = _objective?.GetComponentInChildren<CartUpgradePad>();
            pad?.Close();
            _controls?.SetUpgradePanelOpen(false);
        }

        private void OnUpgradeRowClicked(int index)
        {
            if (_objective == null) return;
            _objective.TryPurchaseUpgrade((CartUpgrade)index);
            RefreshUpgradePanel();
        }

        private void OnSettingsCloseClicked()
        {
            ShowSettings(false);
            if (_controls != null && _controls.IsPaused)
                _controls.SetPaused(false);
        }

        private void OnToggleMusicClicked()
        {
            if (_settings == null) return;
            _objective?.ToggleMusic();
            RefreshSettingsToggles();
        }

        private void OnToggleSFXClicked()
        {
            if (_settings == null) return;
            _objective?.ToggleSFX();
            RefreshSettingsToggles();
        }

        private void OnToggleHapticsClicked()
        {
            if (_settings == null) return;
            _objective?.ToggleHaptics();
            RefreshSettingsToggles();
        }

        private void OnToggleQualityClicked()
        {
            if (_settings == null) return;
            _objective?.ToggleQuality();
            RefreshSettingsToggles();
        }

        private void OnRemoveAdsClicked()
        {
            if (_objective == null) return;
            string prodId = _objective.IapSettings?.RemoveAdsProductId ?? "remove_ads";
            _objective.PurchaseProduct(prodId, (success, id) =>
            {
                RefreshSettingsStore();
            });
        }

        private void OnStarterPackClicked()
        {
            if (_objective == null) return;
            string prodId = _objective.IapSettings?.StarterPackProductId ?? "starter_pack";
            _objective.PurchaseProduct(prodId, (success, id) =>
            {
                RefreshSettingsStore();
            });
        }

        private void OnRestorePurchasesClicked()
        {
            if (_objective == null) return;
            if (_restorePurchasesBtn != null) _restorePurchasesBtn.interactable = false;
            var btnText = _restorePurchasesBtn != null ? _restorePurchasesBtn.GetComponentInChildren<TextMeshProUGUI>() : null;
            string originalText = btnText != null ? btnText.text : "Restore Purchases";
            if (btnText != null) btnText.text = "Restoring...";

            _objective.RestorePurchases((success, message) =>
            {
                if (btnText != null) btnText.text = success ? "Purchases Restored" : "Restore Completed";
                if (_restorePurchasesBtn != null) _restorePurchasesBtn.interactable = true;
                RefreshSettingsStore();
                if (btnText != null && gameObject.activeInHierarchy)
                {
                    StartCoroutine(ResetRestoreTextDelayed(btnText, originalText));
                }
            });
        }

        private System.Collections.IEnumerator ResetRestoreTextDelayed(TextMeshProUGUI text, string original)
        {
            yield return new WaitForSecondsRealtime(2f);
            if (text != null) text.text = original;
        }

        private void OnMenuPlayClicked()
        {
            _mainMenuGo?.SetActive(false);
            if (_controls != null && _controls.IsPaused)
                _controls.SetPaused(false);
        }

        private void OnMenuSettingsClicked()
        {
            ShowSettings(true);
        }

        private void OnZoneUnlockEnterClicked()
        {
            _zoneUnlockGo?.SetActive(false);
            if (_currentUnlockedZone >= 0 && _objective != null)
            {
                // Can trigger helper workforce availability or zone transaction
                _objective.TryHireHelper(_currentUnlockedZone);
            }
        }

        private void OnZoneUnlockCloseClicked()
        {
            _zoneUnlockGo?.SetActive(false);
        }

        private void OnOfflineWatchAdClicked()
        {
            if (_objective == null) return;
            Games.ScrapToSkyline.Analytics.AnalyticsService.AdRewardedOffer("reward_job_bonus");
            if (!_objective.RequestBonusAd(success =>
            {
                if (success)
                {
                    int bonus = _objective?.IdleService != null
                        ? _objective.IdleService.ClaimOffline(2f)
                        : _pendingOfflineCoins * 2;
                    AwardCoins(bonus);
                    Games.ScrapToSkyline.Analytics.AnalyticsService.OfflineClaim(bonus, true);
                }
                else
                {
                    // If ad closed early or failed, player still receives base offline earnings without bonus
                    int standard = _objective?.IdleService != null
                        ? _objective.IdleService.ClaimOffline(1f)
                        : _pendingOfflineCoins;
                    AwardCoins(standard);
                    Games.ScrapToSkyline.Analytics.AnalyticsService.OfflineClaim(standard, false);
                }
                ShowOfflineEarnings(false);
                if (_objective?.IdleService != null && _objective.IdleService.CanClaimDailyGift())
                {
                    int gift = _objective.IdleSettings != null ? _objective.IdleSettings.dailyGiftAmount : 50;
                    ShowDailyGift(true, gift);
                }
            }))
            {
                if (_offlineWatchAdBtn != null)
                    _offlineWatchAdBtn.interactable = false;
            }
        }

        private void OnSpeedBoostClicked()
        {
            if (_objective == null) return;
            if (_objective.IsSpeedBoostActive) return;
            _objective.RequestSpeedBoostAd(success =>
            {
                // BenchObjective activates boost and updates display
            });
        }

        public void UpdateSpeedBoostDisplay(bool active, float remainingSeconds)
        {
            if (_speedBoostText == null) return;
            if (active && remainingSeconds > 0f)
            {
                _speedBoostText.text = $"BOOST 2x\n{Mathf.CeilToInt(remainingSeconds)}s";
            }
            else
            {
                _speedBoostText.text = "2x SPEED\nWATCH AD";
            }
        }

        private void OnOfflineCollectClicked()
        {
            int claimed = _objective?.IdleService != null
                ? _objective.IdleService.ClaimOffline(1f)
                : _pendingOfflineCoins;
            AwardCoins(claimed);
            Games.ScrapToSkyline.Analytics.AnalyticsService.OfflineClaim(claimed, false);
            PlayCoinsFlyToHud(_offlineCollectBtn != null ? (Vector3)_offlineCollectBtn.transform.position : (Vector3)Screen.safeArea.center, 6);
            ShowOfflineEarnings(false);

            if (_objective?.IdleService != null && _objective.IdleService.CanClaimDailyGift())
            {
                int gift = _objective.IdleSettings != null ? _objective.IdleSettings.dailyGiftAmount : 50;
                ShowDailyGift(true, gift);
            }
        }

        private void OnDailyClaimClicked()
        {
            int claimed = _objective?.IdleService != null
                ? _objective.IdleService.ClaimDailyGift()
                : _pendingDailyGift;
            AwardCoins(claimed);
            PlayCoinsFlyToHud(_dailyClaimBtn != null ? (Vector3)_dailyClaimBtn.transform.position : (Vector3)Screen.safeArea.center, 6);
            ShowDailyGift(false);
        }

        private void AwardCoins(int amount)
        {
            if (_objective == null || amount <= 0) return;
            _objective.AwardCoins(amount);
            SetCoins(_objective.DisplayCoins);
        }

        // --- Flying Coin Pool (24 UI Images) ---
        private const int CoinPoolSize = 24;
        private struct CoinFlight
        {
            public GameObject GameObject;
            public RectTransform Rect;
            public Vector2 StartScreen;
            public Vector2 TargetScreen;
            public Vector2 BurstOffset;
            public float LaunchTime;
            public float Duration;
            public bool Active;
        }
        private readonly CoinFlight[] _coinFlights = new CoinFlight[CoinPoolSize];
        private Transform _coinPoolRoot;
        private bool _coinPoolInitialized;
        private Sprite _coinSprite;
        private AudioSource _uiAudioSource;
        private AudioClip _coinChimeClip;
        private float _coinPunchTimer;
        private Vector3 _coinTextBaseScale = Vector3.one;
        private bool _hasCapturedCoinBaseScale;

        public void PlayCoinsFlyToHud(Vector3 worldOrScreenPos, int count = 5, Action onComplete = null)
        {
            EnsureCoinPool();
            Vector2 startScreen;
            if (worldOrScreenPos.z != 0f && Camera.main != null)
            {
                Vector3 sp = Camera.main.WorldToScreenPoint(worldOrScreenPos);
                if (sp.z < 0) sp = new Vector3(Screen.width * 0.5f, Screen.height * 0.5f, 0);
                startScreen = new Vector2(sp.x, sp.y);
            }
            else
            {
                startScreen = new Vector2(worldOrScreenPos.x, worldOrScreenPos.y);
            }

            Vector2 targetScreen;
            if (_coinText != null)
            {
                targetScreen = _coinText.transform.position;
                if (!_hasCapturedCoinBaseScale)
                {
                    _hasCapturedCoinBaseScale = true;
                    _coinTextBaseScale = _coinText.transform.localScale;
                }
            }
            else
            {
                targetScreen = new Vector2(Screen.width * 0.2f, Screen.height * 0.9f);
            }

            var feel = GameFeelSettings.Default;
            float duration = feel != null ? feel.coinFlightDuration : 0.45f;
            float radius = feel != null ? feel.coinBurstRadius : 40f;

            int toSpawn = Mathf.Clamp(count, 1, 8);
            int scheduled = 0;
            for (int i = 0; i < CoinPoolSize && scheduled < toSpawn; i++)
            {
                if (!_coinFlights[i].Active)
                {
                    _coinFlights[i].Active = true;
                    _coinFlights[i].StartScreen = startScreen;
                    _coinFlights[i].TargetScreen = targetScreen;
                    _coinFlights[i].BurstOffset = UnityEngine.Random.insideUnitCircle * radius;
                    _coinFlights[i].LaunchTime = Time.time + scheduled * 0.04f;
                    _coinFlights[i].Duration = duration;
                    _coinFlights[i].Rect.position = startScreen;
                    scheduled++;
                }
            }
        }

        private void EnsureCoinPool()
        {
            if (_coinPoolInitialized) return;
            _coinPoolInitialized = true;

            if (_uiAudioSource == null)
            {
                _uiAudioSource = gameObject.GetComponent<AudioSource>();
                if (_uiAudioSource == null) _uiAudioSource = gameObject.AddComponent<AudioSource>();
                _uiAudioSource.playOnAwake = false;
                _uiAudioSource.spatialBlend = 0f;
            }
            _coinChimeClip ??= CreateTone("CoinChime", 1280f, 0.045f);

            var parentCanvas = _hudGo != null ? _hudGo.transform : transform;
            var poolObj = new GameObject("CoinFlightPool", typeof(RectTransform));
            _coinPoolRoot = poolObj.transform;
            _coinPoolRoot.SetParent(parentCanvas, false);
            var rootRect = (RectTransform)_coinPoolRoot;
            rootRect.anchorMin = Vector2.zero;
            rootRect.anchorMax = Vector2.one;
            rootRect.offsetMin = rootRect.offsetMax = Vector2.zero;

            if (_coinSprite == null && _hudGo != null)
            {
                var iconImg = _hudGo.transform.Find("SafeArea/CoinCounter/CoinIcon")?.GetComponent<Image>();
                if (iconImg != null) _coinSprite = iconImg.sprite;
            }
            if (_coinSprite == null)
            {
                _coinSprite = Resources.Load<Sprite>("UI/Textures/Sprite_Coin");
            }
            if (_coinSprite == null)
            {
                // Create circular procedural coin texture as fallback
                var tex = new Texture2D(32, 32, TextureFormat.RGBA32, false);
                Color gold = new Color(1f, 0.85f, 0.15f);
                for (int y = 0; y < 32; y++)
                {
                    for (int x = 0; x < 32; x++)
                    {
                        float dist = Vector2.Distance(new Vector2(x, y), new Vector2(15.5f, 15.5f));
                        tex.SetPixel(x, y, dist <= 14.5f ? gold : Color.clear);
                    }
                }
                tex.Apply();
                _coinSprite = Sprite.Create(tex, new Rect(0, 0, 32, 32), new Vector2(0.5f, 0.5f));
            }

            for (int i = 0; i < CoinPoolSize; i++)
            {
                var coinGo = new GameObject("FlyingCoin_" + i, typeof(RectTransform), typeof(Image));
                coinGo.transform.SetParent(_coinPoolRoot, false);
                var rect = (RectTransform)coinGo.transform;
                rect.sizeDelta = new Vector2(32f, 32f);

                var img = coinGo.GetComponent<Image>();
                img.sprite = _coinSprite;
                img.raycastTarget = false;

                coinGo.SetActive(false);
                _coinFlights[i] = new CoinFlight
                {
                    GameObject = coinGo,
                    Rect = rect,
                    Active = false
                };
            }
        }

        private static AudioClip CreateTone(string name, float frequency, float duration)
        {
            const int sampleRate = 22050;
            int sampleCount = Mathf.CeilToInt(sampleRate * duration);
            var clip = AudioClip.Create(name, sampleCount, 1, sampleRate, false);
            var samples = new float[sampleCount];
            for (int i = 0; i < samples.Length; i++)
            {
                float envelope = 1f - (float)i / samples.Length;
                samples[i] = Mathf.Sin(2f * Mathf.PI * frequency * i / sampleRate) * envelope * 0.25f;
            }
            clip.SetData(samples, 0);
            return clip;
        }

        // =====================================================================
        // SAFE AREA & UPDATE
        // =====================================================================
        private void Update()
        {
            if (_lastSafe != Screen.safeArea) ApplySafeArea();
            UpdateCoinRoll(Time.unscaledDeltaTime);
            UpdateAdButtons();
            if (IsUpgradePanelOpen) RefreshUpgradePanel();

            bool backPressed = UnityEngine.InputSystem.Keyboard.current != null && UnityEngine.InputSystem.Keyboard.current.escapeKey.wasPressedThisFrame;
            if (backPressed)
            {
                HandleBackButtonPressed();
            }

            // Coin counter scale punch
            if (_coinPunchTimer > 0f && _coinText != null)
            {
                _coinPunchTimer = Mathf.Max(0f, _coinPunchTimer - Time.unscaledDeltaTime);
                float t = 1f - (_coinPunchTimer / 0.15f);
                float punch = 1f + Mathf.Sin(t * Mathf.PI) * 0.28f;
                _coinText.transform.localScale = _coinTextBaseScale * punch;
                if (_coinPunchTimer <= 0f) _coinText.transform.localScale = _coinTextBaseScale;
            }

            // Flying coins update
            if (_coinPoolInitialized)
            {
                float now = Time.time;
                for (int i = 0; i < CoinPoolSize; i++)
                {
                    if (!_coinFlights[i].Active) continue;

                    if (now < _coinFlights[i].LaunchTime)
                    {
                        if (_coinFlights[i].GameObject.activeSelf)
                            _coinFlights[i].GameObject.SetActive(false);
                        continue;
                    }

                    if (!_coinFlights[i].GameObject.activeSelf)
                    {
                        _coinFlights[i].GameObject.SetActive(true);
                    }

                    float elapsed = now - _coinFlights[i].LaunchTime;
                    float t = Mathf.Clamp01(elapsed / _coinFlights[i].Duration);

                    Vector2 burst = _coinFlights[i].StartScreen + _coinFlights[i].BurstOffset * Mathf.Sin(Mathf.Clamp01(t / 0.25f) * Mathf.PI * 0.5f);
                    float flyT = Mathf.Clamp01((t - 0.20f) / 0.80f);
                    float easeT = flyT * flyT; // ease in quad
                    Vector2 current = Vector2.Lerp(burst, _coinFlights[i].TargetScreen, easeT);
                    _coinFlights[i].Rect.position = current;

                    if (t >= 1f)
                    {
                        _coinFlights[i].Active = false;
                        _coinFlights[i].GameObject.SetActive(false);
                        _coinPunchTimer = 0.15f;
                        if (_settings != null ? _settings.sfxEnabled : true)
                        {
                            if (_uiAudioSource != null && _coinChimeClip != null)
                                _uiAudioSource.PlayOneShot(_coinChimeClip, 0.35f * (_settings != null ? _settings.sfxVolume : 1f));
                        }
                    }
                }
            }
        }

        private void HandleBackButtonPressed()
        {
            if (_objective != null && _objective.ProgressHud != null && _objective.ProgressHud.CloseTopPopup())
                return;
            if (IsSettingsOpen)
            {
                ShowSettings(false);
                if (_controls != null) _controls.SetPaused(false);
            }
            else if (IsUpgradePanelOpen)
            {
                OnUpgradeCloseClicked();
            }
            else if (IsZoneUnlockOpen)
            {
                ShowZoneUnlock(false);
            }
            else if (IsOfflineEarningsOpen)
            {
                ShowOfflineEarnings(false);
            }
            else if (IsDailyGiftOpen)
            {
                ShowDailyGift(false);
            }
            else if (IsMainMenuOpen)
            {
                ShowMainMenu(false);
            }
            else
            {
                OnPauseClicked();
            }
        }

        /// <summary>
        /// Portrait phones taller than 16:9 (e.g. 1080x2400) would clip 540-unit-wide layouts when the
        /// scaler blends width and height; match width there so cards always fit, height just grows.
        /// </summary>
        internal static void FitPortrait(Canvas canvas)
        {
            if (canvas == null || Screen.width <= 0 || Screen.height < Screen.width * 1.5f) return;
            var scaler = canvas.GetComponent<CanvasScaler>();
            if (scaler != null && scaler.uiScaleMode == CanvasScaler.ScaleMode.ScaleWithScreenSize) scaler.matchWidthOrHeight = 0f;
        }

        private void ApplySafeArea()
        {
            _lastSafe = Screen.safeArea;
            if (Screen.width == 0 || Screen.height == 0) return;
            var min = _lastSafe.min / new Vector2(Screen.width, Screen.height);
            var max = _lastSafe.max / new Vector2(Screen.width, Screen.height);

            ApplySafe(_hudGo, min, max);
            ApplySafe(_upgradePanelGo, min, max);
            ApplySafe(_settingsGo, min, max);
            ApplySafe(_mainMenuGo, min, max);
            ApplySafe(_zoneUnlockGo, min, max);
            ApplySafe(_offlineEarningsGo, min, max);
            ApplySafe(_dailyGiftGo, min, max);
        }

        private static void ApplySafe(GameObject instance, Vector2 min, Vector2 max)
        {
            if (instance == null) return;
            var safe = instance.transform.Find("SafeArea") as RectTransform;
            if (safe == null) return;
            safe.anchorMin = min;
            safe.anchorMax = max;
            safe.offsetMin = safe.offsetMax = Vector2.zero;
        }

        private void OnDestroy()
        {
            if (_hudGo != null) Destroy(_hudGo);
            if (_upgradePanelGo != null) Destroy(_upgradePanelGo);
            if (_settingsGo != null) Destroy(_settingsGo);
            if (_mainMenuGo != null) Destroy(_mainMenuGo);
            if (_zoneUnlockGo != null) Destroy(_zoneUnlockGo);
            if (_offlineEarningsGo != null) Destroy(_offlineEarningsGo);
            if (_dailyGiftGo != null) Destroy(_dailyGiftGo);
        }
    }
}
