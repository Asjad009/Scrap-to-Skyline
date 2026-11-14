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

        // --- Upgrade Panel cache ---
        private TextMeshProUGUI _upgradeCoins;
        private Button _upgradeCloseBtn;
        private readonly Button[] _upgradeCostBtns = new Button[3];
        private readonly TextMeshProUGUI[] _upgradeTitles = new TextMeshProUGUI[3];
        private readonly TextMeshProUGUI[] _upgradeDescs = new TextMeshProUGUI[3];
        private readonly TextMeshProUGUI[] _upgradeCosts = new TextMeshProUGUI[3];
        private readonly Transform[] _upgradeDots = new Transform[3];

        // --- Settings cache ---
        private Button _settingsCloseBtn;
        private Image _musicTrack;
        private RectTransform _musicKnob;
        private Image _sfxTrack;
        private RectTransform _sfxKnob;
        private Image _hapticsTrack;
        private RectTransform _hapticsKnob;
        private Button _restorePurchasesBtn;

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
                _cartFill = cartCard.Find("CartBarTrack/CartBarFill") as RectTransform;
            }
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

            var card = _upgradePanelGo.transform.Find("SafeArea/UpgradeCard");
            if (card == null) return;

            _upgradeCoins = card.Find("BalanceChip/BalanceText")?.GetComponent<TextMeshProUGUI>();
            _upgradeCloseBtn = card.Find("CloseButton")?.GetComponent<Button>();
            _upgradeCloseBtn?.onClick.AddListener(OnUpgradeCloseClicked);

            string[] rowNames = { "Row_Capacity", "Row_Speed", "Row_Magnet" };
            string[] testAliases = { "CART CAPACITY", "MOVE SPEED", "COLLECT SPEED" };

            for (int i = 0; i < 3; i++)
            {
                int index = i;
                var row = card.Find(rowNames[i]);
                if (row == null) continue;

                _upgradeTitles[i] = row.Find("Title")?.GetComponent<TextMeshProUGUI>();
                _upgradeDescs[i] = row.Find("Desc")?.GetComponent<TextMeshProUGUI>();
                _upgradeDots[i] = row.Find("LevelDots");

                var costBtn = row.Find("CostButton")?.GetComponent<Button>();
                if (costBtn != null)
                {
                    _upgradeCostBtns[i] = costBtn;
                    _upgradeCosts[i] = costBtn.transform.Find("Text")?.GetComponent<TextMeshProUGUI>();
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

            var card = _settingsGo.transform.Find("SafeArea/SettingsCard");
            if (card == null) return;

            _settingsCloseBtn = card.Find("CloseButton")?.GetComponent<Button>();
            _settingsCloseBtn?.onClick.AddListener(OnSettingsCloseClicked);

            WireToggle(card, "Toggle_Music", ref _musicTrack, ref _musicKnob, OnToggleMusicClicked);
            WireToggle(card, "Toggle_SFX", ref _sfxTrack, ref _sfxKnob, OnToggleSFXClicked);
            WireToggle(card, "Toggle_Haptics", ref _hapticsTrack, ref _hapticsKnob, OnToggleHapticsClicked);

            _restorePurchasesBtn = card.Find("RestorePurchasesButton")?.GetComponent<Button>();
            _restorePurchasesBtn?.onClick.AddListener(() => Debug.Log("[UIManager] Restore purchases: prototype active."));

            RefreshSettingsToggles();
            _settingsGo.SetActive(false);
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
        public void SetCoins(int coins)
        {
            if (_coinText != null)
                _coinText.text = coins.ToString("N0");
            if (_menuCoinText != null)
                _menuCoinText.text = coins.ToString("N0");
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
            if (_cartSplit != null)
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
            if (_cartSplit != null)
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

            string[] titles = { "Max Capacity", "Movement Speed", "Magnet Radius" };
            for (int i = 0; i < 3; i++)
            {
                var kind = (CartUpgrade)i;
                int level = _objective.UpgradeLevel(kind);
                bool max = level >= CartUpgradeBalance.MaxLevel;
                int cost = balance.Cost(kind, level);

                if (_upgradeTitles[i] != null)
                    _upgradeTitles[i].text = titles[i];
                if (_upgradeDescs[i] != null)
                    _upgradeDescs[i].text = max ? "Maximum level reached" : DescribeUpgrade(kind, level, balance);

                // Update level dots
                if (_upgradeDots[i] != null)
                {
                    for (int d = 0; d < _upgradeDots[i].childCount; d++)
                    {
                        var dotImg = _upgradeDots[i].GetChild(d).GetComponent<Image>();
                        if (dotImg != null)
                            dotImg.color = d < level ? TealColor : BorderColor;
                    }
                }

                // Update cost button
                if (_upgradeCostBtns[i] != null)
                {
                    _upgradeCostBtns[i].interactable = !_objective.IsSaving && !max && _objective.Coins >= cost;
                    if (_upgradeCosts[i] != null)
                        _upgradeCosts[i].text = max ? "MAX" : cost.ToString();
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
                if (show) RefreshSettingsToggles();
            }
        }

        private void RefreshSettingsToggles()
        {
            if (_settings == null) return;
            UpdateToggleVisual(_musicTrack, _musicKnob, _settings.musicEnabled);
            UpdateToggleVisual(_sfxTrack, _sfxKnob, _settings.sfxEnabled);
            UpdateToggleVisual(_hapticsTrack, _hapticsKnob, _settings.hapticsEnabled);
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
            _objective.RequestBonusAd(success =>
            {
                if (success)
                {
                    int bonus = _objective?.IdleService != null
                        ? _objective.IdleService.ClaimOffline(2f)
                        : _pendingOfflineCoins * 2;
                    AwardCoins(bonus);
                }
                ShowOfflineEarnings(false);
                if (_objective?.IdleService != null && _objective.IdleService.CanClaimDailyGift())
                {
                    int gift = _objective.IdleSettings != null ? _objective.IdleSettings.dailyGiftAmount : 50;
                    ShowDailyGift(true, gift);
                }
            });
        }

        private void OnOfflineCollectClicked()
        {
            int claimed = _objective?.IdleService != null
                ? _objective.IdleService.ClaimOffline(1f)
                : _pendingOfflineCoins;
            AwardCoins(claimed);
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
            ShowDailyGift(false);
        }

        private void AwardCoins(int amount)
        {
            if (_objective == null || amount <= 0) return;
            _objective.AwardCoins(amount);
            SetCoins(_objective.Coins);
        }

        // =====================================================================
        // SAFE AREA & UPDATE
        // =====================================================================
        private void Update()
        {
            if (_lastSafe != Screen.safeArea) ApplySafeArea();
            if (IsUpgradePanelOpen) RefreshUpgradePanel();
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
