using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using Games.ScrapToSkyline.Analytics;
using Games.ScrapToSkyline.Composition;
using Games.ScrapToSkyline.Diagnostics;
using Games.ScrapToSkyline.Idle;
using Studio.Core.Ads;
using Studio.Core.Inventory;
using Studio.Runtime.Collection;
using Studio.Runtime.Input;
using Studio.Runtime.Movement;
using UnityEngine;
using UnityEngine.UI;

namespace Games.ScrapToSkyline.Gameplay
{
    public sealed partial class BenchObjective : MonoBehaviour
    {
        private static readonly Vector3 PadOffset = new Vector3(4f, 0f, 0f);
        private static readonly Vector3 AwningPadOffset = new Vector3(-4f, 0f, 0f);
        private static readonly Vector3 PavilionPadOffset = new Vector3(5.5f, 0f, 1.5f);

        [SerializeField] private CollectService _collector;
        [SerializeField] private Transform _player;
        [SerializeField] private RectTransform _safeArea;

        [SerializeField] private CartUpgradeBalance _upgradeBalance;
        public CartUpgradeBalance UpgradeBalance => _upgradeBalance;
        public int Coins => _state?.coins ?? 0;
        /// <summary>Committed coins plus rewards waiting for the next save (display only).</summary>
        public int DisplayCoins => Coins + _pendingCoinDisplay + _inflightCoinDisplay;
        public bool CanUseUpgrades => _state != null && _upgradeBalance != null && !IsCompletionPhaseActive && !IsReplayDialogOpen && !IsResetDialogOpen;
        public string UpgradeError { get; private set; }
        private int SaveCapacity => _upgradeBalance != null ? _upgradeBalance.Capacity(CartUpgradeBalance.MaxLevel) : _collector.Inventory.Capacity;
        private MovementMotor _upgradeMotor;
        private PickupScanner _upgradeScanner;
        private InventoryStackPresenter _upgradeCargo;
        private CartUpgradePad _upgradePad;
        public CartUpgradePad UpgradePad => _upgradePad;

        public bool TutorialCompleted
        {
            get => (_state != null && _state.tutorialCompleted) || PlayerPrefs.GetInt("STS_TutorialCompleted", 0) == 1;
            set
            {
                // Committed state changes only through a durable write (see CompleteTutorial).
                PlayerPrefs.SetInt("STS_TutorialCompleted", value ? 1 : 0);
                PlayerPrefs.Save();
            }
        }

        public void CompleteTutorial()
        {
            if (_state != null && _state.tutorialCompleted) return;
            TutorialCompleted = true;
            AnalyticsService.TutorialComplete();
            if (_state != null)
                QueueMutation(s => { if (s.tutorialCompleted) return false; s.tutorialCompleted = true; return true; });
        }

        [SerializeField] private IdleIncomeSettings _idleSettings;
        private IdleIncomeService _idleService;
        public IdleIncomeSettings IdleSettings => _idleSettings;
        public IdleIncomeService IdleService => _idleService;
        public AudioHapticsCoordinator AudioCoordinator => _audioCoordinator;
        [SerializeField] private GameFeelSettings _feelSettings;
        public GameFeelSettings FeelSettings => _feelSettings ??= GameFeelSettings.Default;

        private readonly GameObject[] _yardCoinPiles = new GameObject[3];
        private readonly Transform[] _yardCoinVisuals = new Transform[3];
        private readonly TextMesh[] _yardCoinLabels = new TextMesh[3];

        // Rewards granted outside a pad transaction (idle piles, offline, gifts, ads, purchases).
        // They are queued and folded into the next durable write, so an in-flight save never
        // drops or duplicates them. A failed write re-queues them.
        private readonly List<Func<BenchSnapshot, bool>> _pendingMutations = new List<Func<BenchSnapshot, bool>>();
        private List<Func<BenchSnapshot, bool>> _inflightMutations;
        private int _pendingCoinDisplay;
        private int _inflightCoinDisplay;
        private float _nextMutationAttempt;
        public bool HasPendingRewards => _pendingMutations.Count > 0 || _inflightMutations != null;

        public bool AwardCoins(int amount)
        {
            if (amount <= 0 || _state == null) return false;
            _pendingCoinDisplay += amount;
            QueueMutation(s => { s.coins = (int)Math.Min(int.MaxValue, (long)s.coins + amount); return true; });
            _uiManager?.SetCoins(DisplayCoins);
            return true;
        }

        internal void QueueMutation(Func<BenchSnapshot, bool> mutation)
        {
            if (mutation != null) _pendingMutations.Add(mutation);
        }

        private bool TryFlushMutations(bool force = false)
        {
            if (_write != null || _state == null || _pendingMutations.Count == 0 || (!force && Time.unscaledTime < _nextMutationAttempt)) return false;
            var candidate = CloneState();
            var applied = new List<Func<BenchSnapshot, bool>>(_pendingMutations);
            _pendingMutations.Clear();
            bool changed = false;
            foreach (var mutation in applied) changed |= mutation(candidate);
            if (!changed) { _pendingCoinDisplay = 0; return false; }
            _inflightCoinDisplay = _pendingCoinDisplay; _pendingCoinDisplay = 0;
            _inflightMutations = applied;
            _checkpoint = true;
            _isReplayCommitPending = _isResetCommitPending = false;
            _candidate = candidate;
            BeginWrite(candidate);
            return true;
        }

        private void ResolveMutationWrite(bool success)
        {
            if (_inflightMutations == null) return;
            if (!success) { _pendingMutations.InsertRange(0, _inflightMutations); _pendingCoinDisplay += _inflightCoinDisplay; _nextMutationAttempt = Time.unscaledTime + 2f; }
            _inflightCoinDisplay = 0;
            _inflightMutations = null;
        }

        /// <summary>Deep copy of the committed state with the next revision and live cargo.</summary>
        private BenchSnapshot CloneState()
        {
            var candidate = JsonUtility.FromJson<BenchSnapshot>(JsonUtility.ToJson(_state));
            candidate.revision = _state.revision + 1;
            if (_collector != null) { candidate.wood = _collector.Inventory.Wood; candidate.metal = _collector.Inventory.Metal; }
            return candidate;
        }

        public int GetRestoredSiteCount()
        {
            int count = 0;
            if (IsBenchComplete) count++;
            if (IsAwningComplete) count++;
            if (IsPavilionComplete) count++;
            if (_zoneBalance != null && _state?.zones != null)
            {
                for (int i = 0; i < 10; i++)
                {
                    if (ZoneSiteComplete(i)) count++;
                }
            }
            return count;
        }

        public int UpgradeLevel(CartUpgrade kind) => _state == null ? 0 : CartUpgradeBalance.GetLevel(_state, kind);

        public bool TryPurchaseUpgrade(CartUpgrade kind)
        {
            if (!CanUseUpgrades || IsSaving || Time.timeScale == 0f || _upgradePad == null || !_upgradePad.IsOpen) return false;
            int level = UpgradeLevel(kind);
            if (!IsTrackUnlocked(kind) || level >= _upgradeBalance.MaxLevelOf(kind) || Coins < _upgradeBalance.Cost(kind, level)) return false;
            var candidate = CloneState();
            candidate.coins -= _upgradeBalance.Cost(kind, level);
            int newLevel = level + 1;
            CartUpgradeBalance.SetLevel(candidate, kind, newLevel);
            _checkpoint = false;
            _isReplayCommitPending = _isResetCommitPending = false;
            _candidate = candidate;
            UpgradeError = null;
            BeginWrite(candidate);
            Refresh();
            AnalyticsService.Upgrade(kind.ToString().ToLowerInvariant(), newLevel);
            return true;
        }

        private YardHud _hud;
        internal YardHud Hud => _hud;
        private UIManager _uiManager;
        public UIManager UI => _uiManager;
        private DeliveryBuildFeedback _buildFeedback;
        private RestorationPresentation _restorationArt;
        private AudioHapticsCoordinator _audioCoordinator;
        private FullCartFeedback _fullCartFeedback;
        private int _lastFullReport;
        private bool _ownsAudioCoordinator;
        private bool _audioPaused;
        private bool _applicationPaused;
        private BenchSave _save;
        private SettingsSave _settingsSave;
        private GameSettings _settings;
        private BenchSnapshot _state;
        private BenchSnapshot _candidate;
        private Task _write;
        private string _activeRunId = "run-001";
        private LocalEventWriter _eventWriter;
        private IAdsService _adsService;
        private bool _isReplayCommitPending;
        private bool _isResetCommitPending;

        public LocalEventWriter EventWriter { get => _eventWriter; set => _eventWriter = value; }
        public IAdsService AdsService { get { if (_adsService == null) InitAds(); return _adsService; } set => _adsService = value; }

        public string ActiveJobId
        {
            get
            {
                if (_state == null) return "job_bench";
                if (!_state.IsBenchComplete) return "job_bench";
                if (!_state.IsAwningComplete) return "job_awning";
                if (!_state.IsPavilionComplete) return "job_pavilion";
                return "job_pavilion";
            }
        }

        // HUD Elements
        private Button _continueBench;
        private Button _continueAwning;
        private Button _continuePavilion;
        private Button _yardOptionsHudButton;

        // Visual Objects
        private GameObject _bench;
        private GameObject _awning;
        private GameObject _pavilion;
        private GameObject _shortcutGate;
        private GameObject _shortcutBarrier;
        private Collider _shortcutCollider;

        // Pavilion Accent Meshes for Dynamic Tinting
        private MeshRenderer _pavilionRoofLowerRenderer;
        private MeshRenderer _pavilionRoofUpperRenderer;
        private MeshRenderer _pavilionFinialRenderer;

        // Completion & Replay Overlays
        private GameObject _completionPanel;
        private Text _completionTitle;
        private Text _completionSubtitle;
        private Button _completionReplayButton;
        private Button _completionExploreButton;
        private Button _accentDefaultButton;
        private Button _accentMilestoneButton;
        private Text _accentDefaultText;
        private Text _accentMilestoneText;

        // Replay & Reset Dialogs
        private GameObject _replayConfirmPanel;
        private Button _confirmReplayButton;
        private Button _cancelReplayButton;

        private GameObject _resetConfirmPanel;
        private Button _confirmResetButton;
        private Button _cancelResetButton;

        // Settings / Recovery controls inside PauseOverlay
        private Button _toggleSfxButton;
        private Text _toggleSfxText;
        private Button _toggleMusicButton;
        private Text _toggleMusicText;
        private Button _toggleHapticsButton;
        private Text _toggleHapticsText;
        private Button _toggleReducedEffectsButton;
        private Text _toggleReducedEffectsText;
        private Button _retrySaveButton;
        private Button _restoreBackupButton;
        private Button _resetYardButton;

        private float _dwell;
        private float _nextWrite;
        private float _nextCheckpoint;
        private bool _checkpoint;
        private bool _queuedPauseCheckpoint;
        public bool QueuedPauseCheckpoint => _queuedPauseCheckpoint;
        private bool _hasDepositError;
        private string _error;
        private bool _actionInProgress;
        private int _lastWood = -1;
        private int _lastMetal = -1;

        internal string SaveDirectory { get; set; }

        public bool IsSaving => _write != null;
        public string ActiveRunId => _activeRunId;
        public bool IsBenchComplete => _state != null && _state.IsBenchComplete;
        public bool IsAwningUnlocked => _state != null && _state.continued;
        public bool IsAwningComplete => _state != null && _state.IsAwningComplete;
        public bool IsAwningContinued => _state != null && _state.awningContinued;
        public int AwningWoodDelivered => _state != null ? _state.awningWood : 0;
        public int AwningMetalDelivered => _state != null ? _state.awningMetal : 0;

        public bool IsPavilionUnlocked => _state != null && _state.continued && _state.IsAwningComplete && _state.awningContinued;
        public bool IsPavilionComplete => _state != null && _state.IsPavilionComplete;
        public bool IsPavilionContinued => _state != null && _state.pavilionContinued;
        public int PavilionWoodDelivered => _state != null ? _state.pavilionWood : 0;
        public int PavilionMetalDelivered => _state != null ? _state.pavilionMetal : 0;
        public Vector3 PavilionPadPosition => transform.position + PavilionPadOffset;

        public bool IsCompletionPhaseActive => _state != null && _state.completionPhase;
        public bool IsReplayDialogOpen => _replayConfirmPanel != null && _replayConfirmPanel.activeSelf;
        public bool IsResetDialogOpen => _resetConfirmPanel != null && _resetConfirmPanel.activeSelf;
        public bool FirstClearAwarded => _state != null && _state.firstClear;
        public string UnlockedAccents => _state != null ? _state.unlockedAccents : AccentRegistry.DefaultId;
        public string SelectedAccent => _state != null ? _state.selectedAccent : AccentRegistry.DefaultId;
        public GameSettings Settings => _settings;
        public SettingsSave SettingsService => _settingsSave;

        public bool IsShortcutOpen => _shortcutCollider != null && !_shortcutCollider.enabled;
        public GameObject BenchStructure => _bench;
        public GameObject AwningStructure => _awning;
        public GameObject PavilionStructure => _pavilion;
        public string ActivePad
        {
            get
            {
                if (_state == null) return "None";
                if (_state.delivered < BenchSave.BenchWoodGoal) return "Bench";
                if (_state.continued && !_state.IsAwningComplete) return "Awning";
                if (_state.continued && _state.IsAwningComplete && _state.awningContinued && !_state.IsPavilionComplete) return "Pavilion";
                return "None";
            }
        }

        private void Start()
        {
            AnalyticsService.SessionStart();
            string dir = SaveDirectory ?? Path.Combine(Application.persistentDataPath, "Yard001");
            _save = new BenchSave(dir);
            _settingsSave = new SettingsSave(dir);
            _settings = _settingsSave.Load();

            string eventDir = Path.Combine(dir, "events");
            _eventWriter ??= new LocalEventWriter(eventDir);
            InitAds();
            if (_collector != null)
            {
                _collector.OnMaterialCollected -= HandleMaterialCollected;
                _collector.OnMaterialCollected += HandleMaterialCollected;
                if (_collector.PickupFeedback != null)
                {
                    _collector.PickupFeedback.ConfigureFeel(FeelSettings.pickupArcDuration, FeelSettings.pickupArcHeight);
                    _collector.PickupFeedback.OnPickupLanded -= HandlePickupLanded;
                    _collector.PickupFeedback.OnPickupLanded += HandlePickupLanded;
                }
            }

            var inventory = _collector.Inventory;
            if (_upgradeBalance != null && !_upgradeBalance.IsValid()) throw new InvalidOperationException("Invalid cart upgrade balance.");
            _upgradeMotor = _player.GetComponent<MovementMotor>();
            WorkerLife.Attach(_player.GetComponentInChildren<Animator>(), true);
            WorldFx.AttachDust(_player);
            _upgradeScanner = _player.GetComponent<PickupScanner>();
            _upgradeCargo = _player.GetComponent<InventoryStackPresenter>();
            CreatePresentation();
            if (_upgradeBalance != null) _upgradePad = CartUpgradePad.Create(this, _player);
            YardEnvironment.Install();
            if (_zoneBalance != null)
            {
                if (!_zoneBalance.IsValid()) throw new InvalidOperationException("Invalid zone expansion balance.");
                _zones = ZoneExpansion.Create(this, _player, _collector, _zoneBalance);
                if (_zoneBalance.helpers != null)
                {
                    if (!_zoneBalance.helpers.IsValid()) throw new InvalidOperationException("Invalid helper balance.");
                    _helpers = HelperWorkforce.Create(this, _player, _zoneBalance);
                }
            }

            InstallProgression();
            try
            {
                _state = _save.Load(SaveCapacity);
                _activeRunId = _state.runId;
                RestoreCargo(_state);
                ApplyAccent(_state.selectedAccent);
            }
            catch (Exception exception) when (IsSaveError(exception))
            {
                _error = "Save unavailable. " + exception.Message;
                _state = null;
                _collector.CargoLocked = true;
            }

            _nextCheckpoint = Time.unscaledTime + 2f;

            if (_state != null && _state.completionPhase && _state.IsPavilionComplete)
            {
                ShowCompletionOverlay(true);
            }

            _fullCartFeedback = _collector.GetComponent<FullCartFeedback>() ?? FindFirstObjectByType<FullCartFeedback>();
            _lastFullReport = _fullCartFeedback != null ? _fullCartFeedback.ReportCount : 0;
            _ownsAudioCoordinator = FindFirstObjectByType<AudioHapticsCoordinator>() == null;
            _audioCoordinator = AudioHapticsCoordinator.EnsureInstance();
            ApplySettingsToFeedback();
            Refresh();
            SyncIapStateWithSystems();
            InitIdleSystem();
            BuildYardCoinPiles();
            ApplyStaticBatching();
            if (!TutorialCompleted)
            {
                TutorialController.Install(this, _player, _collector);
            }
        }

        private void HandleMaterialCollected(MaterialType material)
        {
            _audioCoordinator?.OnMaterialCollected(material);
            if (_eventWriter == null) return;
            string matId = material == MaterialType.Wood ? "wood" : "metal";
            _eventWriter.TryWrite(
                "material_collected",
                LocalEventWriter.UtcNow(),
                _activeRunId,
                ActiveJobId,
                new Dictionary<string, object>
                {
                    { "materialId", matId },
                    { "acceptedQuantity", 1 }
                });
        }

        private void HandlePickupLanded(MaterialType material)
        {
            _audioCoordinator?.Haptics?.TriggerLightHaptic();
            if (_player != null) WorldFx.Sparkle(_player.position + Vector3.up * .95f, material == MaterialType.Wood ? new Color(1f, .8f, .45f) : new Color(.6f, .85f, 1f));
        }

        public void ApplySettingsToFeedback()
        {
            ApplyQualitySettings();
            _audioCoordinator?.ApplySettings(_settings);
            if (_buildFeedback != null)
            {
                _buildFeedback.ReducedEffects = (_settings != null && (!_settings.highQuality || _settings.reducedEffects));
                _buildFeedback.ApplySettings(_settings != null ? _settings.sfxEnabled : true, _settings != null ? _settings.sfxVolume : 1f);
            }
            UpdateAudioPause();
            if (_collector != null && _settings != null)
            {
                var feedback = _collector.PickupFeedback ?? _collector.GetComponent<PickupFeedback>() ?? FindFirstObjectByType<PickupFeedback>();
                if (feedback != null)
                {
                    feedback.ApplySettings(_settings.sfxEnabled, _settings.sfxVolume, !_settings.highQuality || _settings.reducedEffects);
                }
            }
        }

        public void ApplyQualitySettings()
        {
            if (_settings == null) return;
            WorldFx.Reduced = !_settings.highQuality || _settings.reducedEffects;
            // Shadows, SSAO and post-processing live in the URP asset of each quality level (see WorldLook).
            WorldLook.ApplyQuality(_settings.highQuality);
            Application.targetFrameRate = _settings.highQuality ? 60 : 30;
            QualitySettings.particleRaycastBudget = _settings.highQuality ? 256 : 16;
        }

        private void ApplyStaticBatching()
        {
            try
            {
                var roots = gameObject.scene.GetRootGameObjects();
                for (int i = 0; i < roots.Length; i++)
                {
                    var r = roots[i];
                    if (r == null) continue;
                    string name = r.name;
                    if (name.IndexOf("Environment", StringComparison.OrdinalIgnoreCase) >= 0 ||
                        name.IndexOf("Scenery", StringComparison.OrdinalIgnoreCase) >= 0 ||
                        name.IndexOf("Ground", StringComparison.OrdinalIgnoreCase) >= 0 ||
                        name.IndexOf("Boundary", StringComparison.OrdinalIgnoreCase) >= 0 ||
                        name.IndexOf("Props", StringComparison.OrdinalIgnoreCase) >= 0 ||
                        name.IndexOf("Static", StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        StaticBatchingUtility.Combine(r);
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.LogWarning("[BenchObjective] Static batching combine notice: " + ex.Message);
            }
        }

        private void Update()
        {
            UpdateSpeedBoost(Time.deltaTime);
            UpdateAudioPause();
            UpdateProgression();
            UpdateDeliveryFeedback();
            UpdateYardCoinPiles();
            if (_fullCartFeedback != null && _fullCartFeedback.ReportCount != _lastFullReport)
            {
                _lastFullReport = _fullCartFeedback.ReportCount;
                if (!_audioPaused) _audioCoordinator?.OnCartFull();
            }
            if (_collector != null)
            {
                var inv = _collector.Inventory;
                if (inv.Wood != _lastWood || inv.Metal != _lastMetal)
                {
                    _lastWood = inv.Wood;
                    _lastMetal = inv.Metal;
                    Refresh();
                }
            }

            Vector3 activeOffset = ActivePad == "Awning" ? AwningPadOffset : ActivePad == "Pavilion" ? PavilionPadOffset : PadOffset;
            var padDelta = _player.position - (transform.position + activeOffset);
            padDelta.y = 0f;
            if (Time.timeScale == 0f || padDelta.sqrMagnitude > 1.4f * 1.4f) _dwell = 0f;

            if (_write != null)
            {
                if (!_write.IsCompleted)
                    return;

                _collector.CargoLocked = _state == null;
                _actionInProgress = false;

                if (_write.IsFaulted)
                {
                    Debug.LogWarning(_write.Exception.GetBaseException().Message, this);
                    _zones?.ReportSaveFailure();
                    if (_state != null && _candidate != null && _inflightMutations == null && UpgradeLevelsChanged(_state, _candidate))
                        UpgradeError = "Save failed. Coins were not spent. Try again.";
                    _activeRunId = _state?.runId ?? _activeRunId;
                    _eventWriter?.TryWrite(
                        "save_failed",
                        LocalEventWriter.UtcNow(),
                        _activeRunId,
                        ActiveJobId,
                        new Dictionary<string, object>
                        {
                            { "failureCategory", "save_faulted" }
                        });
                    bool wasContinue = _state != null && _candidate != null && (_candidate.continued != _state.continued ||
                                       _candidate.awningContinued != _state.awningContinued ||
                                       _candidate.pavilionContinued != _state.pavilionContinued ||
                                       _candidate.completionPhase != _state.completionPhase);
                    _hasDepositError = !_checkpoint && !wasContinue;
                    if (_checkpoint)
                        _error = "Could not save cargo. Retrying shortly.";
                    else if (wasContinue)
                        _error = "Could not save. Tap Continue to retry.";
                    else
                        _error = "Could not save. Leave delivery pad and re-enter, or use Pause menu recovery.";
                    _dwell = 0f;
                }
                else
                {
                    // Stale run rejection: only accept candidates matching active run ID
                    if (_candidate != null && (_candidate.runId == _activeRunId || _isReplayCommitPending || _isResetCommitPending))
                    {
                        bool wasBenchComplete = _state != null && _state.IsBenchComplete;
                        bool wasAwningComplete = _state != null && _state.IsAwningComplete;
                        bool wasPavilionComplete = _state != null && _state.IsPavilionComplete;

                        var previous = _state != null && _state.runId == _candidate.runId ? _state : _candidate;
                        _activeRunId = _candidate.runId;

                        // Emit deposit_committed events
                        int benchWoodDiff = _candidate.delivered - previous.delivered;
                        int awningWoodDiff = _candidate.awningWood - previous.awningWood;
                        int awningMetalDiff = _candidate.awningMetal - previous.awningMetal;
                        int pavilionWoodDiff = _candidate.pavilionWood - previous.pavilionWood;
                        int pavilionMetalDiff = _candidate.pavilionMetal - previous.pavilionMetal;

                        if (benchWoodDiff > 0)
                        {
                            _eventWriter?.TryWrite("deposit_committed", LocalEventWriter.UtcNow(), _activeRunId, "job_bench",
                                new Dictionary<string, object> { { "materialId", "wood" }, { "acceptedQuantity", benchWoodDiff } });
                        }
                        if (awningWoodDiff > 0)
                        {
                            _eventWriter?.TryWrite("deposit_committed", LocalEventWriter.UtcNow(), _activeRunId, "job_awning",
                                new Dictionary<string, object> { { "materialId", "wood" }, { "acceptedQuantity", awningWoodDiff } });
                        }
                        if (awningMetalDiff > 0)
                        {
                            _eventWriter?.TryWrite("deposit_committed", LocalEventWriter.UtcNow(), _activeRunId, "job_awning",
                                new Dictionary<string, object> { { "materialId", "metal" }, { "acceptedQuantity", awningMetalDiff } });
                        }
                        if (pavilionWoodDiff > 0)
                        {
                            _eventWriter?.TryWrite("deposit_committed", LocalEventWriter.UtcNow(), _activeRunId, "job_pavilion",
                                new Dictionary<string, object> { { "materialId", "wood" }, { "acceptedQuantity", pavilionWoodDiff } });
                        }
                        if (pavilionMetalDiff > 0)
                        {
                            _eventWriter?.TryWrite("deposit_committed", LocalEventWriter.UtcNow(), _activeRunId, "job_pavilion",
                                new Dictionary<string, object> { { "materialId", "metal" }, { "acceptedQuantity", pavilionMetalDiff } });
                        }

                        // Feedback follows the same successful publication as cargo, progress and events.
                        bool milestoneCompleted = (!wasBenchComplete && _candidate.IsBenchComplete) ||
                                                  (!wasAwningComplete && _candidate.IsAwningComplete) ||
                                                  (!wasPavilionComplete && _candidate.IsPavilionComplete);
                        if (milestoneCompleted)
                        {
                            _audioCoordinator?.OnMilestoneCompleted();
                            _idleService?.SetRestoredSiteCount(GetRestoredSiteCount());
                        }
                        else if (benchWoodDiff + awningWoodDiff + awningMetalDiff + pavilionWoodDiff + pavilionMetalDiff > 0)
                            _audioCoordinator?.OnDepositCommitted();

                        if (benchWoodDiff > 0) _buildFeedback?.ConfirmDelivery(0, MaterialType.Wood, benchWoodDiff);
                        if (awningWoodDiff > 0) _buildFeedback?.ConfirmDelivery(1, MaterialType.Wood, awningWoodDiff);
                        if (awningMetalDiff > 0) _buildFeedback?.ConfirmDelivery(1, MaterialType.Metal, awningMetalDiff);
                        if (pavilionWoodDiff > 0) _buildFeedback?.ConfirmDelivery(2, MaterialType.Wood, pavilionWoodDiff);
                        if (pavilionMetalDiff > 0) _buildFeedback?.ConfirmDelivery(2, MaterialType.Metal, pavilionMetalDiff);
                        if (!wasBenchComplete && _candidate.IsBenchComplete)
                        {
                            _buildFeedback?.Complete(0);
                            _uiManager?.PlayCoinsFlyToHud(transform.position + PadOffset, 6);
                            NotifySiteCompleted();
                            AnalyticsService.SiteComplete("bench");
                        }
                        if (!wasAwningComplete && _candidate.IsAwningComplete)
                        {
                            _buildFeedback?.Complete(1);
                            _uiManager?.PlayCoinsFlyToHud(transform.position + AwningPadOffset, 6);
                            NotifySiteCompleted();
                            AnalyticsService.SiteComplete("awning");
                        }
                        if (!wasPavilionComplete && _candidate.IsPavilionComplete)
                        {
                            _buildFeedback?.Complete(2);
                            _uiManager?.PlayCoinsFlyToHud(transform.position + PavilionPadOffset, 6);
                            NotifySiteCompleted();
                            AnalyticsService.SiteComplete("pavilion");
                        }

                        // Emit job_complete events (only when transitioning from not complete to complete)
                        if (!wasBenchComplete && _candidate.IsBenchComplete)
                        {
                            _eventWriter?.TryWrite("job_complete", LocalEventWriter.UtcNow(), _activeRunId, "job_bench",
                                new Dictionary<string, object> { { "firstClear", _candidate.firstClear } });
                        }
                        if (!wasAwningComplete && _candidate.IsAwningComplete)
                        {
                            _eventWriter?.TryWrite("job_complete", LocalEventWriter.UtcNow(), _activeRunId, "job_awning",
                                new Dictionary<string, object> { { "firstClear", _candidate.firstClear } });
                        }
                        if (!wasPavilionComplete && _candidate.IsPavilionComplete)
                        {
                            _eventWriter?.TryWrite("job_complete", LocalEventWriter.UtcNow(), _activeRunId, "job_pavilion",
                                new Dictionary<string, object> { { "firstClear", _candidate.firstClear } });
                        }

                        // Emit replay_started if this was a confirmed replay commit
                        if (_isReplayCommitPending)
                        {
                            _isReplayCommitPending = false;
                            _eventWriter?.TryWrite("replay_started", LocalEventWriter.UtcNow(), _activeRunId, "yard_001",
                                new Dictionary<string, object> { { "source", "replay_confirmed" } });
                        }

                        _isResetCommitPending = false;
                        PublishZoneFeedback(_state, _candidate);
                        PublishProgressionFeedback(_state, _candidate);
                        PublishLandmarkFeedback(_state, _candidate);
                        if (_state != null && UpgradeLevelsChanged(_state, _candidate)) _upgradeFeedback = true;
                        _state = _candidate;
                        _collector.CargoLocked = false;
                        RestoreCargo(_state);
                        ApplyAccent(_state.selectedAccent);
                        ShowCompletionOverlay(_state.completionPhase);
                        _error = null;
                        _hasDepositError = false;

                        // Pavilion newly completed
                        if (!wasPavilionComplete && _state.IsPavilionComplete)
                        {
                            ShowCompletionOverlay(true);
                        }
                    }
                    else
                    {
                        Debug.LogWarning($"Rejected stale write result from run '{_candidate?.runId}' (active run is '{_activeRunId}').");
                    }
                }
                bool published = !_write.IsFaulted && !_write.IsCanceled && _state == _candidate;
                ResolveMutationWrite(published);
                ResolveHelperWrite(published);
                _write = null;
                _nextWrite = Time.time + 0.12f;
                _nextCheckpoint = Time.unscaledTime + 2f;
                if (_queuedPauseCheckpoint)
                {
                    _queuedPauseCheckpoint = false;
                    SaveForBackground();
                }
                Refresh();
                return;
            }

            if (TryFlushMutations())
            {
                Refresh();
                return;
            }

            if (_state == null || Time.timeScale == 0f)
                return;

            var playerPos = _player.position;
            playerPos.y = 0f;

            var benchCenter = transform.position + PadOffset;
            benchCenter.y = 0f;
            bool onBenchPad = (playerPos - benchCenter).sqrMagnitude <= 1.4f * 1.4f;

            var awningCenter = transform.position + AwningPadOffset;
            awningCenter.y = 0f;
            bool onAwningPad = (playerPos - awningCenter).sqrMagnitude <= 1.4f * 1.4f;

            var pavilionCenter = transform.position + PavilionPadOffset;
            pavilionCenter.y = 0f;
            bool onPavilionPad = (playerPos - pavilionCenter).sqrMagnitude <= 1.4f * 1.4f;

            bool benchActive = _state.delivered < BenchSave.BenchWoodGoal;
            bool awningActive = _state.continued && !_state.IsAwningComplete;
            bool pavilionActive = _state.continued && _state.IsAwningComplete && _state.awningContinued && !_state.IsPavilionComplete;

            bool onActivePad = (benchActive && onBenchPad) || (awningActive && onAwningPad) || (pavilionActive && onPavilionPad);

            if (!onActivePad)
            {
                _dwell = 0f;
                if (_error != null)
                {
                    _error = null;
                    _hasDepositError = false;
                    Refresh();
                }
            }
            else
            {
                _dwell += Time.deltaTime;
            }

            var inventory = _collector.Inventory;
            if (onActivePad && !_hasDepositError && _dwell >= 0.3f && Time.time >= _nextWrite)
            {
                if (benchActive && inventory.Wood > 0)
                {
                    Submit(_state.delivered + 1, inventory.Wood - 1, inventory.Metal, false, 0, 0, false, 0, 0, false);
                }
                else if (awningActive)
                {
                    if (_state.awningWood < BenchSave.AwningWoodGoal && inventory.Wood > 0)
                    {
                        Submit(_state.delivered, inventory.Wood - 1, inventory.Metal, _state.continued,
                               _state.awningWood + 1, _state.awningMetal, false, 0, 0, false);
                    }
                    else if (_state.awningMetal < BenchSave.AwningMetalGoal && inventory.Metal > 0)
                    {
                        Submit(_state.delivered, inventory.Wood, inventory.Metal - 1, _state.continued,
                               _state.awningWood, _state.awningMetal + 1, false, 0, 0, false);
                    }
                }
                else if (pavilionActive)
                {
                    if (_state.pavilionWood < BenchSave.PavilionWoodGoal && inventory.Wood > 0)
                    {
                        Submit(_state.delivered, inventory.Wood - 1, inventory.Metal, _state.continued,
                               _state.awningWood, _state.awningMetal, _state.awningContinued,
                               _state.pavilionWood + 1, _state.pavilionMetal, false);
                    }
                    else if (_state.pavilionMetal < BenchSave.PavilionMetalGoal && inventory.Metal > 0)
                    {
                        int newMetal = _state.pavilionMetal + 1;
                        bool completesPavilion = _state.pavilionWood == BenchSave.PavilionWoodGoal && newMetal == BenchSave.PavilionMetalGoal;
                        bool isFirstClear = !_state.firstClear && completesPavilion;
                        string unlocks = isFirstClear ? AccentRegistry.UnlockAccent(AccentRegistry.MilestoneId, _state.unlockedAccents) : _state.unlockedAccents;

                        Submit(_state.delivered, inventory.Wood, inventory.Metal - 1, _state.continued,
                               _state.awningWood, _state.awningMetal, _state.awningContinued,
                               _state.pavilionWood, newMetal, false,
                               completionPhase: completesPavilion,
                               firstClear: isFirstClear || _state.firstClear,
                               unlockedAccents: unlocks);
                    }
                }
            }
            else if (!onBenchPad && !onAwningPad && !onPavilionPad && Time.unscaledTime >= _nextCheckpoint)
            {
                CheckpointCargo();
            }
        }

        public void ContinueBench()
        {
            if (Time.timeScale > 0f && _write == null && _state != null && _state.delivered == BenchSave.BenchWoodGoal && !_state.continued)
                Submit(_state.delivered, 0, 0, true, 0, 0, false, 0, 0, false);
        }

        public void ContinueAwning()
        {
            if (Time.timeScale > 0f && _write == null && _state != null && _state.IsAwningComplete && !_state.awningContinued)
            {
                var inventory = _collector.Inventory;
                Submit(_state.delivered, inventory.Wood, inventory.Metal, _state.continued,
                       BenchSave.AwningWoodGoal, BenchSave.AwningMetalGoal, true, 0, 0, false);
            }
        }

        public void ContinuePavilion()
        {
            if (_write == null && _state != null && _state.IsPavilionComplete && (!_state.pavilionContinued || _state.completionPhase))
            {
                var inventory = _collector.Inventory;

                Submit(_state.delivered, inventory.Wood, inventory.Metal, _state.continued,
                       _state.awningWood, _state.awningMetal, _state.awningContinued,
                       BenchSave.PavilionWoodGoal, BenchSave.PavilionMetalGoal, true, completionPhase: false);
            }
        }

        public void ShowCompletionOverlay(bool show)
        {
            if (_completionPanel != null)
                _completionPanel.SetActive(show);

            var pointer = FindAnyObjectByType<PointerInputAdapter>();
            if (pointer != null)
                pointer.Suspended = show || (_upgradePad != null && _upgradePad.IsOpen);

            UpdateAccentButtons();
        }

        public bool RequestBonusAd(Action<bool> onCompleted = null)
        {
            if (AdsService == null || !AdsService.IsRewardedReady("reward_job_bonus"))
            {
                onCompleted?.Invoke(false);
                return false;
            }

            AdsService.ShowRewarded("reward_job_bonus", success =>
            {
                onCompleted?.Invoke(success);
            });
            return true;
        }

        public void OpenReplayDialog()
        {
            if (_write != null || _actionInProgress || _state == null) return;
            if (_replayConfirmPanel != null)
                _replayConfirmPanel.SetActive(true);
        }

        public void CancelReplay()
        {
            if (_replayConfirmPanel != null)
                _replayConfirmPanel.SetActive(false);
            // Current yard remains intact!
        }

        public void ConfirmReplay()
        {
            if (_write != null || _actionInProgress || _state == null) return;
            _actionInProgress = true;

            // Generate fresh run ID
            _activeRunId = Guid.NewGuid().ToString("N");

            // Reset yard objectives, reset shortcut, preserve settings and unlocks
            var replaySnapshot = BenchSave.CreateReplaySnapshot(_state);
            replaySnapshot.runId = _activeRunId;

            if (_replayConfirmPanel != null)
                _replayConfirmPanel.SetActive(false);
            if (_completionPanel != null)
                _completionPanel.SetActive(false);

            var pointer = FindAnyObjectByType<PointerInputAdapter>();
            if (pointer != null)
                pointer.Suspended = false;

            _checkpoint = false;
            _isReplayCommitPending = true;
            _candidate = replaySnapshot;
            _collector.CargoLocked = true;
            BeginWrite(replaySnapshot);
            Refresh();
        }

        public void SelectAccent(string accentId)
        {
            if (_state == null) return;

            string validAccent = AccentRegistry.GetValidAccent(accentId, UnlockedAccents);
            _state.selectedAccent = validAccent;
            ApplyAccent(validAccent);
            UpdateAccentButtons();

            if (_write == null && !_actionInProgress)
            {
                Submit(_state.delivered, _collector.Inventory.Wood, _collector.Inventory.Metal, _state.continued,
                       _state.awningWood, _state.awningMetal, _state.awningContinued,
                       _state.pavilionWood, _state.pavilionMetal, _state.pavilionContinued,
                       completionPhase: _state.completionPhase, selectedAccent: validAccent);
            }
        }

        public void ApplyAccent(string accentId)
        {
            var def = AccentRegistry.GetDefinition(accentId);
            _restorationArt?.ApplyAccent(accentId);
            if (_pavilionRoofLowerRenderer != null)
            {
                var block = new MaterialPropertyBlock();
                block.SetColor("_BaseColor", def.RoofColor);
                _pavilionRoofLowerRenderer.SetPropertyBlock(block);
            }
            if (_pavilionRoofUpperRenderer != null)
            {
                var block = new MaterialPropertyBlock();
                block.SetColor("_BaseColor", def.RoofColor);
                _pavilionRoofUpperRenderer.SetPropertyBlock(block);
            }
            if (_pavilionFinialRenderer != null)
            {
                var block = new MaterialPropertyBlock();
                block.SetColor("_BaseColor", def.FinialColor);
                _pavilionFinialRenderer.SetPropertyBlock(block);
            }
        }

        private void UpdateAccentButtons()
        {
            if (_accentDefaultButton != null && _accentMilestoneButton != null)
            {
                bool milestoneUnlocked = AccentRegistry.IsAccentUnlocked(AccentRegistry.MilestoneId, UnlockedAccents);
                _accentMilestoneButton.interactable = milestoneUnlocked && _write == null;

                string sel = SelectedAccent;
                if (_accentDefaultText != null)
                    _accentDefaultText.text = sel == AccentRegistry.DefaultId ? "[Classic Active]" : "Classic";
                if (_accentMilestoneText != null)
                    _accentMilestoneText.text = !milestoneUnlocked ? "Milestone (Locked)" : (sel == AccentRegistry.MilestoneId ? "[Teal Active]" : "Skyline Teal");
            }
        }

        // Settings & Save Recovery
        public void ToggleSFX()
        {
            _settings.sfxEnabled = !_settings.sfxEnabled;
            _settingsSave.Save(_settings);
            ApplySettingsToFeedback();
            UpdateSettingsView();
        }

        public void ToggleMusic()
        {
            _settings.musicEnabled = !_settings.musicEnabled;
            _settingsSave.Save(_settings);
            ApplySettingsToFeedback();
            UpdateSettingsView();
        }

        public void ToggleHaptics()
        {
            _settings.hapticsEnabled = !_settings.hapticsEnabled;
            _settingsSave.Save(_settings);
            ApplySettingsToFeedback();
            UpdateSettingsView();
        }

        public void ToggleReducedEffects()
        {
            _settings.reducedEffects = !_settings.reducedEffects;
            _settingsSave.Save(_settings);
            ApplySettingsToFeedback();
            UpdateSettingsView();
        }

        public void ToggleQuality()
        {
            if (_settings == null) return;
            _settings.highQuality = !_settings.highQuality;
            _settingsSave.Save(_settings);
            ApplySettingsToFeedback();
            UpdateSettingsView();
        }

        public void RetrySave()
        {
            if (_write != null) return;
            if (_failedHelperWrite)
            {
                // Retry from the retained helper load; never debit the player's cargo.
                _failedHelperWrite = false;
                _candidate = null;
                _error = null;
                _hasDepositError = false;
                _helpers?.ResumeAfterFailure();
                Refresh();
                return;
            }
            if (_state == null)
            {
                try
                {
                    _state = _save.Load(SaveCapacity);
                    _activeRunId = _state.runId;
                    RestoreCargo(_state);
                    ApplyAccent(_state.selectedAccent);
                    _collector.CargoLocked = false;
                    _error = null;
                }
                catch (Exception ex) when (IsSaveError(ex)) { _error = "Save unavailable. " + ex.Message; }
                Refresh();
                return;
            }
            if (_candidate == null || _error == null) return;
            // Rebase a failed delivery on current cargo, never replay its old inventory snapshot.
            if (_candidate.runId == _state.runId)
            {
                int woodDebit = (_candidate.zones?.TotalWood ?? 0) - (_state.zones?.TotalWood ?? 0) + _candidate.delivered - _state.delivered + _candidate.awningWood - _state.awningWood + _candidate.pavilionWood - _state.pavilionWood;
                int metalDebit = (_candidate.zones?.TotalMetal ?? 0) - (_state.zones?.TotalMetal ?? 0) + _candidate.awningMetal - _state.awningMetal + _candidate.pavilionMetal - _state.pavilionMetal;
                var inventory = _collector.Inventory;
                if (inventory.Wood < woodDebit || inventory.Metal < metalDebit) return;
                bool returnsCargo = _candidate.continued && !_state.continued;
                _candidate.wood = returnsCargo ? 0 : inventory.Wood - woodDebit;
                _candidate.metal = returnsCargo ? 0 : inventory.Metal - metalDebit;
            }
            _hasDepositError = false;
            _error = null;
            BeginWrite(_candidate);
            Refresh();
        }

        public void RestoreBackup()
        {
            if (_write != null) return;
            try
            {
                int capacity = SaveCapacity;
                _save.Load(capacity);
                var backup = _save.LoadBackup(capacity);
                if (backup == null) { _error = "No valid backup slot found."; Refresh(); return; }
                // Preserve the original slots before making the chosen recovery durable.
                _save.PreserveAndReset();
                backup.revision = 1;
                _save.Commit(backup, capacity);
                _state = backup;
                _activeRunId = backup.runId;
                _candidate = null;
                _hasDepositError = false;
                RestoreCargo(_state);
                ApplyAccent(_state.selectedAccent);
                _collector.CargoLocked = false;
                _error = null;
            }
            catch (Exception ex) when (IsSaveError(ex)) { _error = "Backup restore failed: " + ex.Message; }
            Refresh();
        }

        public void OpenResetDialog()
        {
            if (_resetConfirmPanel != null)
                _resetConfirmPanel.SetActive(true);
        }

        public void CancelReset()
        {
            if (_resetConfirmPanel != null)
                _resetConfirmPanel.SetActive(false);
        }

        public void ConfirmReset()
        {
            if (_write != null || _actionInProgress) return;
            try
            {
                _save.PreserveAndReset();
                var resetSnapshot = BenchSave.CreateReplaySnapshot(_state);
                resetSnapshot.revision = 1;
                _checkpoint = false;
                _candidate = resetSnapshot;
                _isResetCommitPending = true;
                _isReplayCommitPending = false;
                if (_resetConfirmPanel != null) _resetConfirmPanel.SetActive(false);
                BeginWrite(resetSnapshot);
            }
            catch (Exception ex) when (IsSaveError(ex)) { _error = "Could not reset save: " + ex.Message; }
            Refresh();
        }

        private void UpdateSettingsView()
        {
            if (_toggleSfxText != null)
                _toggleSfxText.text = $"Sound FX: {(_settings.sfxEnabled ? "ON" : "OFF")}";
            if (_toggleMusicText != null)
                _toggleMusicText.text = $"Music: {(_settings.musicEnabled ? "ON" : "OFF")}";
            if (_toggleHapticsText != null)
                _toggleHapticsText.text = $"Haptics: {(_settings.hapticsEnabled ? "ON" : "OFF")}";
            if (_toggleReducedEffectsText != null)
                _toggleReducedEffectsText.text = $"Reduced FX: {(_settings.reducedEffects ? "ON" : "OFF")}";
            UpdateAccentButtons();
        }

        private void UpdateDeliveryFeedback()
        {
            if (_buildFeedback == null || _state == null) return;
            int job = ActivePad == "Bench" ? 0 : ActivePad == "Awning" ? 1 : ActivePad == "Pavilion" ? 2 : -1;
            var offset = job == 1 ? AwningPadOffset : job == 2 ? PavilionPadOffset : PadOffset;
            var delta = _player.position - (transform.position + offset);
            delta.y = 0f;
            var inventory = _collector.Inventory;
            bool eligible = job == 0 ? inventory.Wood > 0 : job == 1
                ? (_state.awningWood < BenchSave.AwningWoodGoal && inventory.Wood > 0) || (_state.awningMetal < BenchSave.AwningMetalGoal && inventory.Metal > 0)
                : job == 2 && ((_state.pavilionWood < BenchSave.PavilionWoodGoal && inventory.Wood > 0) || (_state.pavilionMetal < BenchSave.PavilionMetalGoal && inventory.Metal > 0));
            _buildFeedback.SetDelivery(job, delta.sqrMagnitude <= 1.4f * 1.4f, eligible && !_hasDepositError,
                _dwell / .3f, IsSaving, _applicationPaused || Time.timeScale == 0f);
        }

        private void UpdateAudioPause()
        {
            bool paused = _applicationPaused || Time.timeScale == 0f;
            if (_audioCoordinator == null || paused == _audioPaused) return;
            _audioPaused = paused;
            _audioCoordinator.SetPaused(paused);
        }

        private void OnApplicationPause(bool paused)
        {
            _applicationPaused = paused;
            UpdateAudioPause();
            if (paused)
            {
                _dwell = 0f;
                if (_state != null)
                {
                    if (_write == null)
                        SaveForBackground();
                    else
                    {
                        _queuedPauseCheckpoint = true;
                        // Android may kill a paused app: give the in-flight write a moment, publish it,
                        // then persist queued rewards/cargo before the OS freezes us.
                        try { if (_write.Wait(300)) Update(); } catch (AggregateException) { Update(); }
                    }
                }
            }
        }

        private void SaveForBackground()
        {
            if (!TryFlushMutations(force: true)) CheckpointCargo();
        }

        private void OnApplicationQuit()
        {
            if (_state == null) return;
            if (_write != null) { try { if (_write.Wait(500)) Update(); } catch (AggregateException) { Update(); } }
            if (_write == null) SaveForBackground();
        }

        private void CheckpointCargo()
        {
            if (_state == null || _collector == null) return;
            var inventory = _collector.Inventory;
            if (inventory.Wood != _state.wood || inventory.Metal != _state.metal)
                Submit(_state.delivered, inventory.Wood, inventory.Metal, _state.continued,
                       _state.awningWood, _state.awningMetal, _state.awningContinued,
                       _state.pavilionWood, _state.pavilionMetal, _state.pavilionContinued,
                       checkpoint: true, completionPhase: _state.completionPhase,
                       selectedAccent: _state.selectedAccent);
        }

        private void Submit(int delivered, int wood, int metal, bool continued,
                            int awningWood = 0, int awningMetal = 0, bool awningContinued = false,
                            int pavilionWood = 0, int pavilionMetal = 0, bool pavilionContinued = false,
                            bool checkpoint = false, bool completionPhase = false,
                            string selectedAccent = null, bool? firstClear = null, string unlockedAccents = null)
        {
            if (_write != null)
                return;

            string accent = selectedAccent ?? (_state != null ? _state.selectedAccent : AccentRegistry.DefaultId);
            string unlocked = unlockedAccents ?? (_state != null ? _state.unlockedAccents : AccentRegistry.DefaultId);
            bool fc = firstClear ?? (_state != null && _state.firstClear);

            // Clone committed state so every persisted field (tutorial, progression, purchases)
            // survives pad transactions; only the yard fields below are replaced.
            var candidate = _state != null ? JsonUtility.FromJson<BenchSnapshot>(JsonUtility.ToJson(_state)) : new BenchSnapshot { helperHires = new int[2] };
            candidate.revision = (_state != null ? _state.revision : 0) + 1;
            candidate.runId = _activeRunId;
            candidate.delivered = delivered;
            candidate.wood = wood;
            candidate.metal = metal;
            candidate.continued = continued;
            candidate.awningWood = awningWood;
            candidate.awningMetal = awningMetal;
            candidate.awningContinued = awningContinued;
            candidate.pavilionWood = pavilionWood;
            candidate.pavilionMetal = pavilionMetal;
            candidate.pavilionContinued = pavilionContinued;
            candidate.firstClear = fc;
            candidate.unlockedAccents = unlocked;
            candidate.selectedAccent = accent;
            candidate.completionPhase = completionPhase;
            if (_upgradeBalance != null && _state != null)
            {
                if (!_state.IsBenchComplete && candidate.IsBenchComplete) candidate.coins = (int)Math.Min(int.MaxValue, (long)candidate.coins + _upgradeBalance.RestorationCoins(0));
                if (!_state.IsAwningComplete && candidate.IsAwningComplete) candidate.coins = (int)Math.Min(int.MaxValue, (long)candidate.coins + _upgradeBalance.RestorationCoins(1));
                if (!_state.IsPavilionComplete && candidate.IsPavilionComplete) candidate.coins = (int)Math.Min(int.MaxValue, (long)candidate.coins + _upgradeBalance.RestorationCoins(2));
            }
            _isReplayCommitPending = false;
            _isResetCommitPending = false;
            _checkpoint = checkpoint;
            _candidate = candidate;
            int capacity = _collector.Inventory.Capacity;
            _collector.CargoLocked = true;
            BeginWrite(candidate);
            Refresh();
        }

        private void BeginWrite(BenchSnapshot candidate)
        {
            _failedHelperWrite = false;
            _actionInProgress = true;
            _collector.CargoLocked = true;
            try
            {
                ApplyProgressionToCandidate(candidate);
                var prepared = _save.Prepare(candidate, SaveCapacity);
                _write = Task.Run(() => _save.Write(prepared));
            }
            catch (Exception ex) when (IsSaveError(ex)) { _write = Task.FromException(ex); }
        }

        private bool _upgradeFeedback;
        public bool ConsumeUpgradeFeedback() { bool v = _upgradeFeedback; _upgradeFeedback = false; return v; }

        private static bool UpgradeLevelsChanged(BenchSnapshot a, BenchSnapshot b)
        {
            foreach (var kind in CartUpgradeBalance.Tracks)
                if (CartUpgradeBalance.GetLevel(a, kind) != CartUpgradeBalance.GetLevel(b, kind)) return true;
            return false;
        }

        private void RestoreCargo(BenchSnapshot snapshot)
        {
            if (_zoneBalance != null && !_zoneBalance.IsProgressValid(snapshot.zones)) throw new System.IO.InvalidDataException("Saved zone progress is invalid.");
            var inventory = _collector.Inventory;
            int capacity = _upgradeBalance != null ? _upgradeBalance.Capacity(snapshot.capacityLevel) : inventory.Capacity;
            if ((long)snapshot.wood + snapshot.metal > capacity) throw new InvalidDataException("Saved cargo exceeds its purchased cart capacity.");
            inventory.ReturnAll();
            _collector.SetCapacity(capacity);
            if (_upgradeBalance != null)
            {
                float baseSpeed = _upgradeBalance.Value(CartUpgrade.MoveSpeed, snapshot.moveSpeedLevel);
                if (_isSpeedBoostActive) baseSpeed *= (AdSettings?.speedBoostMultiplier ?? 1.5f);
                _upgradeMotor?.SetMoveSpeed(baseSpeed);
                _upgradeScanner?.SetCollectionInterval(_upgradeBalance.Value(CartUpgrade.CollectSpeed, snapshot.collectSpeedLevel));
                _upgradeCargo?.SetVisibleCapacity(capacity);
            }
            if (snapshot.wood > 0)
                inventory.TryAdd(MaterialType.Wood, snapshot.wood);
            if (snapshot.metal > 0)
                inventory.TryAdd(MaterialType.Metal, snapshot.metal);
        }

        private void OnDestroy()
        {
            if (_helpers != null) Destroy(_helpers.gameObject);
            if (_landmark != null) Destroy(_landmark.gameObject);
            if (_progressHud != null) Destroy(_progressHud.gameObject);
            if (_zones != null) Destroy(_zones.gameObject);
            if (_upgradePad != null) Destroy(_upgradePad.gameObject);
            if (_hud != null) Destroy(_hud.gameObject);
            if (_ownsAudioCoordinator && _audioCoordinator != null)
            {
                _audioCoordinator.SetPaused(true);
                if (Application.isPlaying) Destroy(_audioCoordinator.gameObject);
                else DestroyImmediate(_audioCoordinator.gameObject);
            }
            if (_collector != null)
            {
                _collector.OnMaterialCollected -= HandleMaterialCollected;
                if (_collector.PickupFeedback != null)
                {
                    _collector.PickupFeedback.OnPickupLanded -= HandlePickupLanded;
                }
            }

            if (_write == null)
                return;

            try { _write.GetAwaiter().GetResult(); }
            catch (Exception exception) when (IsSaveError(exception))
            {
                Debug.LogWarning(exception.Message, this);
            }
            if (_collector != null)
                _collector.CargoLocked = false;
        }

        private static bool IsSaveError(Exception exception) =>
            exception is IOException || exception is InvalidDataException || exception is UnauthorizedAccessException || exception is NotSupportedException;

        private void Refresh()
        {
            if (_retrySaveButton != null) _retrySaveButton.interactable = _write == null && (_state == null || _error != null);
            if (_restoreBackupButton != null) _restoreBackupButton.interactable = _write == null;
            if (_resetYardButton != null) _resetYardButton.interactable = _write == null;
            bool benchDone = _state != null && _state.delivered >= BenchSave.BenchWoodGoal;
            _bench.SetActive(benchDone);
            _continueBench.gameObject.SetActive(benchDone && !_state.continued);
            _continueBench.interactable = _write == null;

            bool awningDone = _state != null && _state.IsAwningComplete;
            _awning.SetActive(awningDone);
            _continueAwning.gameObject.SetActive(awningDone && !_state.awningContinued);
            _continueAwning.interactable = _write == null;

            bool pavilionDone = _state != null && _state.IsPavilionComplete;
            _pavilion.SetActive(pavilionDone);
            _continuePavilion.gameObject.SetActive(pavilionDone && !_state.pavilionContinued);
            _continuePavilion.interactable = _write == null;

            if (_yardOptionsHudButton != null)
                _yardOptionsHudButton.gameObject.SetActive(pavilionDone);

            if (_shortcutCollider != null)
                _shortcutCollider.enabled = !awningDone;
            if (_shortcutBarrier != null)
                _shortcutBarrier.SetActive(!awningDone);

            _zones?.Refresh();
            _helpers?.Refresh();
            _restorationArt?.SetPublishedState(benchDone, awningDone, pavilionDone);
            RefreshHud(benchDone, awningDone, pavilionDone);
            UpdateAccentButtons();
            UpdateSettingsView();
        }

        private void RefreshHud(bool benchDone, bool awningDone, bool pavilionDone)
        {
            // Drive new UI Kit HUD
            if (_uiManager != null)
            {
                _uiManager.SetCoins(DisplayCoins);
                if (_zones != null && _zones.RenderHud())
                {
                    // Zone HUD was rendered — also render to UIManager via zone-aware path
                    // (already handled in ZoneExpansion.RenderHud via Hud.RenderZone)
                }
                else
                {
                    int job = !benchDone || !_state.continued ? 0 : !awningDone || !_state.awningContinued ? 1 : 2;
                    var inventory = _collector.Inventory;
                    int wood = job == 0 ? (_state?.delivered ?? 0) : job == 1 ? _state.awningWood : _state.pavilionWood;
                    int metal = job == 0 ? 0 : job == 1 ? _state.awningMetal : _state.pavilionMetal;
                    int goalWood = job == 0 ? BenchSave.BenchWoodGoal : job == 1 ? BenchSave.AwningWoodGoal : BenchSave.PavilionWoodGoal;
                    int goalMetal = job == 0 ? 0 : job == 1 ? BenchSave.AwningMetalGoal : BenchSave.PavilionMetalGoal;
                    int totalGoal = goalWood + goalMetal;
                    int totalDone = wood + metal;
                    float fraction = totalGoal > 0 ? (float)totalDone / totalGoal : 0f;
                    string title = _state == null ? "Save recovery"
                        : job == 0 ? (_state.delivered >= BenchSave.BenchWoodGoal && _state.continued ? "Bench built!" : "Build a bench")
                        : job == 1 ? "Restore the awning"
                        : (_state.IsPavilionComplete ? "Yard restored!" : "Finish the pavilion");
                    string progress = goalMetal > 0
                        ? "Wood " + wood + "/" + goalWood + "  Metal " + metal + "/" + goalMetal
                        : "Delivered " + wood + " / " + goalWood + " Wood";
                    _uiManager.RenderHud(job, 3, title, progress, fraction,
                        inventory.Wood + inventory.Metal, inventory.Capacity,
                        inventory.Wood, inventory.Metal);
                }
            }

            // Legacy HUD fallback
            if (_hud == null) return;
            if (_zones != null && _zones.RenderHud()) return;
            int legacyJob = !benchDone || !_state.continued ? 0 : !awningDone || !_state.awningContinued ? 1 : 2;
            var legacyInv = _collector.Inventory;
            int lw = legacyJob == 0 ? (_state?.delivered ?? 0) : legacyJob == 1 ? _state.awningWood : _state.pavilionWood;
            int lm = legacyJob == 0 ? 0 : legacyJob == 1 ? _state.awningMetal : _state.pavilionMetal;
            int lgw = legacyJob == 0 ? BenchSave.BenchWoodGoal : legacyJob == 1 ? BenchSave.AwningWoodGoal : BenchSave.PavilionWoodGoal;
            int lgm = legacyJob == 0 ? 0 : legacyJob == 1 ? BenchSave.AwningMetalGoal : BenchSave.PavilionMetalGoal;
            bool complete = legacyJob == 0 ? benchDone : legacyJob == 1 ? awningDone : pavilionDone;
            bool continued = _state != null && (legacyJob == 0 ? _state.continued : legacyJob == 1 ? _state.awningContinued : _state.pavilionContinued);
            _hud.Render(legacyJob, lw, lgw, lm, lgm, legacyInv.Wood, legacyInv.Metal, legacyInv.Capacity,
                IsSaving, _error != null, _state == null, complete, continued);
            _hud.SetCoins(DisplayCoins);
        }

        private void CreatePresentation()
        {
            var material = GetComponent<MeshRenderer>().sharedMaterial;

            // 1. Bench Delivery Pad & Bench Visual
            var pad = Box("Bench delivery pad", transform.position + PadOffset, new Vector3(2.4f, 0.12f, 2.4f), material, new Color(1f, 0.46f, 0.12f));
            WorldDressing.Pad(pad, false);
            _bench = new GameObject("Completed bench");
            _bench.transform.SetParent(pad.transform.parent, false);
            var center = pad.transform.position;
            var wood = new Color(0.68f, 0.36f, 0.16f);
            Box("Seat", center + Vector3.up * 0.46f, new Vector3(1.6f, 0.13f, 0.5f), material, wood).transform.SetParent(_bench.transform);
            foreach (float x in new[] { -0.6f, 0.6f })
                Box("Leg", center + new Vector3(x, 0.24f, 0f), new Vector3(0.15f, 0.44f, 0.44f), material, wood).transform.SetParent(_bench.transform);
            _bench.SetActive(false);

            // 2. Awning Delivery Pad & Awning Visual
            var awningPad = Box("Awning delivery pad", transform.position + AwningPadOffset, new Vector3(2.4f, 0.12f, 2.4f), material, new Color(0.12f, 0.68f, 0.95f));
            WorldDressing.Pad(awningPad, false);
            _awning = new GameObject("Completed awning");
            _awning.transform.SetParent(awningPad.transform.parent, false);
            var awningCenter = awningPad.transform.position;
            var metalColor = new Color(0.35f, 0.45f, 0.55f);
            var fabricColor = new Color(0.15f, 0.65f, 0.60f);
            foreach (float x in new[] { -0.9f, 0.9f })
            {
                foreach (float z in new[] { -0.9f, 0.9f })
                {
                    Box("Post", awningCenter + new Vector3(x, 1.0f, z), new Vector3(0.14f, 2.0f, 0.14f), material, metalColor).transform.SetParent(_awning.transform);
                }
            }
            Box("FrameNorth", awningCenter + new Vector3(0f, 1.95f, 0.9f), new Vector3(1.94f, 0.1f, 0.12f), material, metalColor).transform.SetParent(_awning.transform);
            Box("FrameSouth", awningCenter + new Vector3(0f, 1.95f, -0.9f), new Vector3(1.94f, 0.1f, 0.12f), material, metalColor).transform.SetParent(_awning.transform);
            Box("FrameEast", awningCenter + new Vector3(0.9f, 1.95f, 0f), new Vector3(0.12f, 0.1f, 1.94f), material, metalColor).transform.SetParent(_awning.transform);
            Box("FrameWest", awningCenter + new Vector3(-0.9f, 1.95f, 0f), new Vector3(0.12f, 0.1f, 1.94f), material, metalColor).transform.SetParent(_awning.transform);
            Box("Canopy", awningCenter + new Vector3(0f, 2.08f, 0f), new Vector3(2.2f, 0.08f, 2.2f), material, fabricColor).transform.SetParent(_awning.transform);
            _awning.SetActive(false);

            // 3. Pavilion Delivery Pad & Pavilion Visual
            var pavilionPad = Box("Pavilion delivery pad", transform.position + PavilionPadOffset, new Vector3(2.4f, 0.12f, 2.4f), material, new Color(0.15f, 0.75f, 0.35f));
            WorldDressing.Pad(pavilionPad, false);
            _pavilion = new GameObject("Completed pavilion");
            _pavilion.transform.SetParent(pavilionPad.transform.parent, false);
            var pavilionCenter = pavilionPad.transform.position;
            var stoneColor = new Color(0.40f, 0.42f, 0.45f);
            var timberColor = new Color(0.55f, 0.32f, 0.18f);
            var roofColor = new Color(0.20f, 0.50f, 0.42f);
            var metalAccent = new Color(0.70f, 0.58f, 0.28f);
            var planterColor = new Color(0.48f, 0.35f, 0.22f);
            var foliageColor = new Color(0.22f, 0.58f, 0.25f);
            foreach (float x in new[] { -1.0f, 1.0f })
            {
                foreach (float z in new[] { -1.0f, 1.0f })
                {
                    Box("PavilionPost", pavilionCenter + new Vector3(x, 1.25f, z), new Vector3(0.18f, 2.5f, 0.18f), material, stoneColor).transform.SetParent(_pavilion.transform);
                }
            }
            Box("PavilionBeamNorth", pavilionCenter + new Vector3(0f, 2.45f, 1.0f), new Vector3(2.18f, 0.14f, 0.14f), material, timberColor).transform.SetParent(_pavilion.transform);
            Box("PavilionBeamSouth", pavilionCenter + new Vector3(0f, 2.45f, -1.0f), new Vector3(2.18f, 0.14f, 0.14f), material, timberColor).transform.SetParent(_pavilion.transform);
            Box("PavilionBeamEast", pavilionCenter + new Vector3(1.0f, 2.45f, 0f), new Vector3(0.14f, 0.14f, 2.18f), material, timberColor).transform.SetParent(_pavilion.transform);
            Box("PavilionBeamWest", pavilionCenter + new Vector3(-1.0f, 2.45f, 0f), new Vector3(0.14f, 0.14f, 2.18f), material, timberColor).transform.SetParent(_pavilion.transform);

            var roofLower = Box("PavilionRoofLower", pavilionCenter + new Vector3(0f, 2.62f, 0f), new Vector3(2.5f, 0.12f, 2.5f), material, roofColor);
            roofLower.transform.SetParent(_pavilion.transform);
            _pavilionRoofLowerRenderer = roofLower.GetComponent<MeshRenderer>();

            var roofUpper = Box("PavilionRoofUpper", pavilionCenter + new Vector3(0f, 2.82f, 0f), new Vector3(1.7f, 0.22f, 1.7f), material, roofColor);
            roofUpper.transform.SetParent(_pavilion.transform);
            _pavilionRoofUpperRenderer = roofUpper.GetComponent<MeshRenderer>();

            var finial = Box("PavilionFinial", pavilionCenter + new Vector3(0f, 3.02f, 0f), new Vector3(0.24f, 0.20f, 0.24f), material, metalAccent);
            finial.transform.SetParent(_pavilion.transform);
            _pavilionFinialRenderer = finial.GetComponent<MeshRenderer>();

            Box("PavilionPlanterWest", pavilionCenter + new Vector3(-1.05f, 0.22f, 0f), new Vector3(0.3f, 0.35f, 1.2f), material, planterColor).transform.SetParent(_pavilion.transform);
            Box("PavilionPlanterEast", pavilionCenter + new Vector3(1.05f, 0.22f, 0f), new Vector3(0.3f, 0.35f, 1.2f), material, planterColor).transform.SetParent(_pavilion.transform);
            Box("PavilionFoliageWest", pavilionCenter + new Vector3(-1.05f, 0.45f, 0f), new Vector3(0.26f, 0.22f, 1.1f), material, foliageColor).transform.SetParent(_pavilion.transform);
            Box("PavilionFoliageEast", pavilionCenter + new Vector3(1.05f, 0.45f, 0f), new Vector3(0.26f, 0.22f, 1.1f), material, foliageColor).transform.SetParent(_pavilion.transform);
            _pavilion.SetActive(false);

            // 4. Shortcut Gate & Divider Fence
            _shortcutGate = new GameObject("ShortcutGate");
            _shortcutGate.transform.SetParent(transform.parent, false);
            var wallColor = new Color(0.5f, 0.48f, 0.42f);
            var gateColor = new Color(0.72f, 0.55f, 0.25f);
            ObstacleBox("ShortcutFenceWest", new Vector3(0.5f, 0.6f, -3.5f), new Vector3(2.5f, 1.2f, 0.4f), material, wallColor).transform.SetParent(_shortcutGate.transform);
            ObstacleBox("ShortcutFenceEast", new Vector3(6.5f, 0.6f, -3.5f), new Vector3(2.5f, 1.2f, 0.4f), material, wallColor).transform.SetParent(_shortcutGate.transform);
            _shortcutBarrier = ObstacleBox("ShortcutGateBarrier", new Vector3(3.5f, 0.6f, -3.5f), new Vector3(3.5f, 1.2f, 0.2f), material, gateColor);
            _shortcutBarrier.transform.SetParent(_shortcutGate.transform);
            _shortcutCollider = _shortcutBarrier.GetComponent<Collider>();

            // 5. HUD Elements in SafeArea
            _hud = YardHud.Create(transform);

            _continueBench = CreateButton("Continue bench", _safeArea, new Vector2(16f, 118f), new Vector2(160f, 52f), "Continue", ContinueBench);
            _continueAwning = CreateButton("Continue awning", _safeArea, new Vector2(16f, 118f), new Vector2(160f, 52f), "Continue", ContinueAwning);
            _continueAwning.gameObject.SetActive(false);
            _continuePavilion = CreateButton("Continue pavilion", _safeArea, new Vector2(16f, 118f), new Vector2(160f, 52f), "Continue", ContinuePavilion);
            _continuePavilion.gameObject.SetActive(false);

            _yardOptionsHudButton = CreateButton("YardOptionsButton", _safeArea, new Vector2(186f, 118f), new Vector2(160f, 52f), "Yard Options", () => ShowCompletionOverlay(true));
            _yardOptionsHudButton.gameObject.SetActive(false);

            // 6. Wire Settings & Recovery controls into PauseOverlay
            WirePauseAndSettings();

            // 7. Completion Overlay
            BuildCompletionPanel();

            // 8. Replay Confirmation Dialog
            BuildReplayConfirmPanel();

            // 9. Reset Confirmation Dialog
            BuildResetConfirmPanel();
            _restorationArt = RestorationPresentation.Create(transform, new[] {pad.transform, awningPad.transform, pavilionPad.transform}, new[] {_bench.transform, _awning.transform, _pavilion.transform});
            _buildFeedback = gameObject.AddComponent<DeliveryBuildFeedback>();
            _buildFeedback.Configure(new[] { pad.transform, awningPad.transform, pavilionPad.transform },
                new[] { _bench.transform, _awning.transform, _pavilion.transform }, material, _player);

            // 10. New UI Kit manager
            var yardControls = FindFirstObjectByType<YardControls>();
            _uiManager = UIManager.Create(this, yardControls, _settings, _settingsSave);
        }

        private void WirePauseAndSettings()
        {
            var pausePanel = _safeArea.Find("PauseOverlay");
            if (pausePanel != null)
            {
                var rect = (RectTransform)pausePanel;

                var title = Label("SettingsTitle", rect, new Vector2(0f, -40f), new Vector2(360f, 36f), anchorTop: true);
                title.text = "SETTINGS & RECOVERY";
                title.fontSize = 22;
                title.alignment = TextAnchor.MiddleCenter;

                _toggleSfxButton = CreateButton("ToggleSFX", rect, new Vector2(0f, -85f), new Vector2(240f, 38f), "Sound FX: ON", ToggleSFX, anchorTop: true);
                _toggleSfxText = _toggleSfxButton.GetComponentInChildren<Text>();

                _toggleMusicButton = CreateButton("ToggleMusic", rect, new Vector2(0f, -130f), new Vector2(240f, 38f), "Music: ON", ToggleMusic, anchorTop: true);
                _toggleMusicText = _toggleMusicButton.GetComponentInChildren<Text>();

                _toggleHapticsButton = CreateButton("ToggleHaptics", rect, new Vector2(0f, -175f), new Vector2(240f, 38f), "Haptics: ON", ToggleHaptics, anchorTop: true);
                _toggleHapticsText = _toggleHapticsButton.GetComponentInChildren<Text>();

                _toggleReducedEffectsButton = CreateButton("ToggleReducedEffects", rect, new Vector2(0f, -220f), new Vector2(240f, 38f), "Reduced FX: OFF", ToggleReducedEffects, anchorTop: true);
                _toggleReducedEffectsText = _toggleReducedEffectsButton.GetComponentInChildren<Text>();

                // Save recovery buttons below the center Resume button (Y = -90 and below)
                var recoveryTitle = Label("RecoveryTitle", rect, new Vector2(0f, -90f), new Vector2(340f, 28f), anchorBottom: true);
                recoveryTitle.text = "Save Diagnostics & Recovery:";
                recoveryTitle.fontSize = 15;
                recoveryTitle.alignment = TextAnchor.MiddleCenter;

                _retrySaveButton = CreateButton("RetrySaveButton", rect, new Vector2(-75f, -135f), new Vector2(140f, 38f), "Retry Save", RetrySave, anchorBottom: true);
                _restoreBackupButton = CreateButton("RestoreBackupButton", rect, new Vector2(75f, -135f), new Vector2(140f, 38f), "Restore Backup", RestoreBackup, anchorBottom: true);

                _resetYardButton = CreateButton("ResetYardButton", rect, new Vector2(0f, -185f), new Vector2(240f, 38f), "Reset Yard Progress...", OpenResetDialog, anchorBottom: true);

                // Ensure the Resume button remains at the top of the hierarchy to receive center clicks cleanly
                var resumeTransform = pausePanel.Find("Resume");
                if (resumeTransform != null)
                    resumeTransform.SetAsLastSibling();
            }
        }

        private void BuildCompletionPanel()
        {
            _completionPanel = CreatePanel("CompletionOverlay", _safeArea, new Color(0.05f, 0.08f, 0.12f, 0.94f));

            _completionTitle = Label("CompletionTitle", (RectTransform)_completionPanel.transform, new Vector2(0f, -40f), new Vector2(360f, 48f), anchorTop: true);
            _completionTitle.text = "YARD COMPLETE!";
            _completionTitle.fontSize = 28;
            _completionTitle.alignment = TextAnchor.MiddleCenter;

            _completionSubtitle = Label("CompletionSubtitle", (RectTransform)_completionPanel.transform, new Vector2(0f, -100f), new Vector2(360f, 70f), anchorTop: true);
            _completionSubtitle.text = "Skyline Pavilion Completed!\nMilestone Accent Unlocked: Skyline Teal";
            _completionSubtitle.fontSize = 18;
            _completionSubtitle.alignment = TextAnchor.MiddleCenter;

            var pickerLabel = Label("PickerLabel", (RectTransform)_completionPanel.transform, new Vector2(0f, -185f), new Vector2(340f, 32f), anchorTop: true);
            pickerLabel.text = "Select Skyline Accent:";
            pickerLabel.fontSize = 18;
            pickerLabel.alignment = TextAnchor.MiddleCenter;

            _accentDefaultButton = CreateButton("AccentDefault", (RectTransform)_completionPanel.transform, new Vector2(-85f, -225f), new Vector2(150f, 44f), "Classic", () => SelectAccent(AccentRegistry.DefaultId), anchorTop: true);
            _accentDefaultText = _accentDefaultButton.GetComponentInChildren<Text>();

            _accentMilestoneButton = CreateButton("AccentMilestone", (RectTransform)_completionPanel.transform, new Vector2(85f, -225f), new Vector2(150f, 44f), "Skyline Teal", () => SelectAccent(AccentRegistry.MilestoneId), anchorTop: true);
            _accentMilestoneText = _accentMilestoneButton.GetComponentInChildren<Text>();

            _completionExploreButton = CreateButton("ExploreYardButton", (RectTransform)_completionPanel.transform, new Vector2(0f, -295f), new Vector2(240f, 52f), "Explore Yard", ContinuePavilion, anchorTop: true);
            _completionReplayButton = CreateButton("ReplayYardButton", (RectTransform)_completionPanel.transform, new Vector2(0f, -360f), new Vector2(240f, 52f), "Replay Yard...", OpenReplayDialog, anchorTop: true);

            _completionPanel.SetActive(false);
        }

        private void BuildReplayConfirmPanel()
        {
            _replayConfirmPanel = CreatePanel("ReplayConfirmOverlay", _safeArea, new Color(0.08f, 0.08f, 0.12f, 0.96f));

            var title = Label("ReplayTitle", (RectTransform)_replayConfirmPanel.transform, new Vector2(0f, -120f), new Vector2(360f, 44f), anchorTop: true);
            title.text = "Confirm Replay?";
            title.fontSize = 26;
            title.alignment = TextAnchor.MiddleCenter;

            var desc = Label("ReplayDesc", (RectTransform)_replayConfirmPanel.transform, new Vector2(0f, -190f), new Vector2(340f, 80f), anchorTop: true);
            desc.text = "Start a fresh yard run?\nBench, Awning, and Pavilion will reset.\nSettings and unlocked accents are kept.";
            desc.fontSize = 18;
            desc.alignment = TextAnchor.MiddleCenter;

            _cancelReplayButton = CreateButton("CancelReplayButton", (RectTransform)_replayConfirmPanel.transform, new Vector2(-85f, -300f), new Vector2(150f, 52f), "Cancel", CancelReplay, anchorTop: true);
            _confirmReplayButton = CreateButton("ConfirmReplayButton", (RectTransform)_replayConfirmPanel.transform, new Vector2(85f, -300f), new Vector2(150f, 52f), "Confirm Replay", ConfirmReplay, anchorTop: true);

            _replayConfirmPanel.SetActive(false);
        }

        private void BuildResetConfirmPanel()
        {
            _resetConfirmPanel = CreatePanel("ResetConfirmOverlay", _safeArea, new Color(0.12f, 0.05f, 0.05f, 0.96f));

            var title = Label("ResetTitle", (RectTransform)_resetConfirmPanel.transform, new Vector2(0f, -120f), new Vector2(360f, 44f), anchorTop: true);
            title.text = "Reset Yard Progress?";
            title.fontSize = 26;
            title.color = new Color(1f, 0.6f, 0.6f);
            title.alignment = TextAnchor.MiddleCenter;

            var desc = Label("ResetDesc", (RectTransform)_resetConfirmPanel.transform, new Vector2(0f, -190f), new Vector2(340f, 80f), anchorTop: true);
            desc.text = "This will reset all yard structures to start.\nSettings and unlocked accents are kept.";
            desc.fontSize = 18;
            desc.alignment = TextAnchor.MiddleCenter;

            _cancelResetButton = CreateButton("CancelResetButton", (RectTransform)_resetConfirmPanel.transform, new Vector2(-85f, -300f), new Vector2(150f, 52f), "Cancel", CancelReset, anchorTop: true);
            _confirmResetButton = CreateButton("ConfirmResetButton", (RectTransform)_resetConfirmPanel.transform, new Vector2(85f, -300f), new Vector2(150f, 52f), "Confirm Reset", ConfirmReset, anchorTop: true);

            _resetConfirmPanel.SetActive(false);
        }

        private GameObject CreatePanel(string name, RectTransform parent, Color color)
        {
            var panelObj = new GameObject(name, typeof(RectTransform), typeof(Image));
            var rect = (RectTransform)panelObj.transform;
            rect.SetParent(parent, false);
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
            var image = panelObj.GetComponent<Image>();
            image.color = color;
            UiSkin.Round(image);
            return panelObj;
        }

        private Button CreateButton(string name, RectTransform parent, Vector2 position, Vector2 size, string text, UnityEngine.Events.UnityAction onClick, bool anchorTop = false, bool anchorBottom = false)
        {
            var buttonObj = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button));
            var rect = (RectTransform)buttonObj.transform;
            rect.SetParent(parent, false);

            if (anchorTop)
            {
                rect.anchorMin = new Vector2(0.5f, 1f);
                rect.anchorMax = new Vector2(0.5f, 1f);
                rect.pivot = new Vector2(0.5f, 1f);
            }
            else if (anchorBottom)
            {
                rect.anchorMin = new Vector2(0.5f, 0.5f);
                rect.anchorMax = new Vector2(0.5f, 0.5f);
                rect.pivot = new Vector2(0.5f, 0.5f);
            }
            else
            {
                rect.anchorMin = Vector2.zero;
                rect.anchorMax = Vector2.zero;
                rect.pivot = Vector2.zero;
            }

            rect.anchoredPosition = position;
            rect.sizeDelta = size;

            var image = buttonObj.GetComponent<Image>();
            image.color = new Color(0.13f, 0.33f, 0.35f);
            UiSkin.Round(image, true);

            var button = buttonObj.GetComponent<Button>();
            button.targetGraphic = image;
            button.onClick.AddListener(onClick);

            var caption = Label("Caption", rect, Vector2.zero, size);
            caption.alignment = TextAnchor.MiddleCenter;
            caption.text = text;

            return button;
        }

        private GameObject Box(string name, Vector3 position, Vector3 size, Material material, Color color)
        {
            var box = GameObject.CreatePrimitive(PrimitiveType.Cube);
            box.name = name;
            box.transform.SetParent(transform.parent, false);
            box.transform.position = position;
            box.transform.localScale = size;
            box.GetComponent<Collider>().enabled = false;
            var renderer = box.GetComponent<MeshRenderer>();
            renderer.sharedMaterial = material;
            var tint = new MaterialPropertyBlock();
            tint.SetColor("_BaseColor", color);
            renderer.SetPropertyBlock(tint);
            return box;
        }

        private GameObject ObstacleBox(string name, Vector3 position, Vector3 size, Material material, Color color)
        {
            var box = GameObject.CreatePrimitive(PrimitiveType.Cube);
            box.name = name;
            box.layer = LayerMask.NameToLayer("WorldObstacle");
            box.transform.SetParent(transform.parent, false);
            box.transform.position = position;
            box.transform.localScale = size;
            var renderer = box.GetComponent<MeshRenderer>();
            renderer.sharedMaterial = material;
            var tint = new MaterialPropertyBlock();
            tint.SetColor("_BaseColor", color);
            renderer.SetPropertyBlock(tint);
            return box;
        }

        private static Text Label(string name, RectTransform parent, Vector2 position, Vector2 size, bool anchorTop = false, bool anchorBottom = false)
        {
            var label = new GameObject(name, typeof(RectTransform), typeof(Text));
            var rect = (RectTransform)label.transform;
            rect.SetParent(parent, false);

            if (anchorTop)
            {
                rect.anchorMin = new Vector2(0.5f, 1f);
                rect.anchorMax = new Vector2(0.5f, 1f);
                rect.pivot = new Vector2(0.5f, 1f);
            }
            else if (anchorBottom)
            {
                rect.anchorMin = new Vector2(0.5f, 0.5f);
                rect.anchorMax = new Vector2(0.5f, 0.5f);
                rect.pivot = new Vector2(0.5f, 0.5f);
            }
            else
            {
                rect.anchorMin = Vector2.zero;
                rect.anchorMax = Vector2.zero;
                rect.pivot = Vector2.zero;
            }

            rect.anchoredPosition = position;
            rect.sizeDelta = size;

            var text = label.GetComponent<Text>();
            text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            text.fontSize = 20;
            text.color = Color.white;
            text.raycastTarget = false;
            label.AddComponent<Outline>().effectColor = Color.black;
            return text;
        }

        private void InitIdleSystem()
        {
            if (_idleSettings == null)
            {
                _idleSettings = Resources.Load<IdleIncomeSettings>("IdleIncomeSettings")
                    ?? Resources.Load<IdleIncomeSettings>("UI/IdleIncomeSettings");
                if (_idleSettings == null)
                {
                    _idleSettings = ScriptableObject.CreateInstance<IdleIncomeSettings>();
                }
            }

            string saveDir = !string.IsNullOrEmpty(SaveDirectory) ? SaveDirectory : Application.persistentDataPath;
            string idlePath = Path.Combine(saveDir, "idle-income.json");
            _idleService = new IdleIncomeService(_idleSettings, GetRestoredSiteCount(), idlePath, null, IdleMultiplier);
            CheckIdlePopups();
        }

        public void CheckIdlePopups()
        {
            if (_idleService == null || _uiManager == null) return;
            if (!TutorialCompleted) return;
            int offlineCoins = _idleService.GetOfflineEarnings();
            if (offlineCoins > 0)
            {
                TimeSpan elapsed = _idleService.OfflineDurationAtLoad;
                double capMinutes = _idleSettings != null && _idleSettings.offlineCapMinutes > 0 ? _idleSettings.offlineCapMinutes : IdleIncomeSettings.OfflineCapMinutes;
                if (elapsed.TotalMinutes > capMinutes) elapsed = TimeSpan.FromMinutes(capMinutes);
                string durationStr = elapsed.TotalHours >= 1
                    ? $"{(int)elapsed.TotalHours}h {elapsed.Minutes}m"
                    : $"{Mathf.Max(1, (int)elapsed.TotalMinutes)}m";
                _uiManager.ShowOfflineEarnings(true, offlineCoins, durationStr);
            }
            else if (_idleService.CanClaimDailyGift())
            {
                _uiManager.ShowDailyGift(true, _idleSettings != null ? _idleSettings.dailyGiftAmount : 50);
            }
        }

        private void BuildYardCoinPiles()
        {
            Vector3[] padPositions = new[]
            {
                transform.position + PadOffset,
                transform.position + AwningPadOffset,
                transform.position + PavilionPadOffset
            };
            string[] names = new[] { "Bench", "Awning", "Pavilion" };

            var goldShader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
            var goldMaterial = goldShader != null ? new Material(goldShader) { color = new Color(1f, .68f, .12f), enableInstancing = true } : null;

            for (int i = 0; i < 3; i++)
            {
                var pile = new GameObject(names[i] + " coin pile");
                pile.transform.SetParent(transform, false);
                pile.transform.position = padPositions[i];

                var visual = new GameObject("Visual");
                visual.transform.SetParent(pile.transform, false);
                visual.transform.localPosition = Vector3.zero;

                var cylinder = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                cylinder.name = "CoinMesh";
                cylinder.transform.SetParent(visual.transform, false);
                cylinder.transform.localPosition = new Vector3(0f, 0.08f, 0f);
                cylinder.transform.localScale = new Vector3(0.8f, 0.08f, 0.8f);
                if (goldMaterial != null) cylinder.GetComponent<Renderer>().sharedMaterial = goldMaterial;
                var col = cylinder.GetComponent<Collider>();
                if (col != null) DestroyImmediate(col);
                WorldDressing.CoinPile(cylinder);

                var labelGo = new GameObject("Label");
                labelGo.transform.SetParent(pile.transform, false);
                labelGo.transform.localPosition = new Vector3(0f, 0.7f, 0f);
                labelGo.transform.localRotation = Quaternion.Euler(45f, 0f, 0f);
                var tm = labelGo.AddComponent<TextMesh>();
                tm.fontSize = 54;
                tm.characterSize = 0.045f;
                tm.anchor = TextAnchor.MiddleCenter;
                tm.alignment = TextAlignment.Center;
                tm.color = new Color(1f, 0.88f, 0.15f);

                _yardCoinPiles[i] = pile;
                _yardCoinVisuals[i] = visual.transform;
                _yardCoinLabels[i] = tm;
                pile.SetActive(false);
            }
        }

        private readonly bool[] _yardDone = new bool[3];
        private readonly int[] _yardCoinShown = { -1, -1, -1 };
        private readonly Vector3[] _yardPadPositions = new Vector3[3];
        private float _nextYardPileRefresh;

        private void UpdateYardCoinPiles()
        {
            if (_idleService == null || _player == null) return;
            // Accrual touches disk periodically; a few refreshes per second are plenty for coin piles.
            if (Time.unscaledTime < _nextYardPileRefresh) return;
            _nextYardPileRefresh = Time.unscaledTime + .2f;
            _yardDone[0] = IsBenchComplete; _yardDone[1] = IsAwningComplete; _yardDone[2] = IsPavilionComplete;
            _yardPadPositions[0] = transform.position + PadOffset;
            _yardPadPositions[1] = transform.position + AwningPadOffset;
            _yardPadPositions[2] = transform.position + PavilionPadOffset;
            _idleService.Multiplier = IdleMultiplier;

            for (int i = 0; i < 3; i++)
            {
                if (_yardCoinPiles[i] == null) continue;
                if (!_yardDone[i])
                {
                    if (_yardCoinPiles[i].activeSelf) _yardCoinPiles[i].SetActive(false);
                    continue;
                }

                int coins = _idleService.GetSiteCoins(i);
                if (coins > 0)
                {
                    if (!_yardCoinPiles[i].activeSelf) _yardCoinPiles[i].SetActive(true);
                    float progress = _idleService.GetSiteProgress(i);
                    float s = Mathf.Lerp(0.5f, 1.3f, progress);
                    _yardCoinVisuals[i].localScale = new Vector3(s, s, s);
                    if (_yardCoinShown[i] != coins) { _yardCoinShown[i] = coins; _yardCoinLabels[i].text = "+" + coins; }

                    var delta = _player.position - _yardPadPositions[i];
                    delta.y = 0;
                    if (delta.sqrMagnitude <= 1.4f * 1.4f)
                    {
                        int claimed = _idleService.ClaimSiteCoins(i);
                        if (claimed > 0)
                        {
                            AwardCoins(claimed);
                            _audioCoordinator?.OnDepositCommitted();
                            _audioCoordinator?.Haptics?.TriggerLightHaptic();
                            _uiManager?.PlayCoinsFlyToHud(_yardPadPositions[i], 5);
                            _yardCoinPiles[i].SetActive(false);
                        }
                    }
                }
                else
                {
                    if (_yardCoinPiles[i].activeSelf) _yardCoinPiles[i].SetActive(false);
                }
            }
        }

        public GameObject GetYardCoinPile(int jobIndex) => (jobIndex >= 0 && jobIndex < 3) ? _yardCoinPiles[jobIndex] : null;
    }
}
