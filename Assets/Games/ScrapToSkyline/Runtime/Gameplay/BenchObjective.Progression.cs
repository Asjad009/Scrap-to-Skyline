using System;
using Games.ScrapToSkyline.Analytics;
using Studio.Core.Inventory;
using UnityEngine;

namespace Games.ScrapToSkyline.Gameplay
{
    public sealed partial class BenchObjective
    {
        [SerializeField] private ProgressionBalance _progressionBalance;
        /// <summary>Test hook: legacy gameplay tests run with neutral progression (no item coins/XP).</summary>
        internal static ProgressionBalance ProgressionOverride;
        public ProgressionBalance Progression => ProgressionOverride != null ? ProgressionOverride : _progressionBalance != null ? _progressionBalance : (_progressionBalance = ProgressionBalance.Default);

        /// <summary>Override for tests; production uses the UTC calendar day.</summary>
        internal Func<DateTime> UtcClock { get; set; } = () => DateTime.UtcNow;
        internal string TodayKey => UtcClock().ToString("yyyy-MM-dd");

        private ProgressionDelta _lastDelta;
        private LandmarkSite _landmark;
        private ProgressHud _progressHud;
        private float _nextMarketSale;

        public event Action<int> LevelUp;
        public event Action<string, int> DailyTaskCompleted;

        // --- read-only progression API for UI
        public Transform PlayerTransform => _player;
        /// <summary>Changes whenever goal/daily text could change (cheap HUD dirty check).</summary>
        public long HudVersion => (_state?.revision ?? 0) * 7919L + (_collector != null ? _collector.Inventory.Total : 0) * 131L + DisplayCoins;
        public ProgressHud ProgressHud => _progressHud;
        public int PlayerLevel => _state?.progress?.Level ?? 1;
        public long PlayerXp => _state?.progress?.xp ?? 0;
        public long XpToNextLevel => Progression.XpForLevel(PlayerLevel);
        public bool IsMaxPlayerLevel => PlayerLevel >= Progression.maxLevel;
        // Daily tasks for today. Before the first save of the day the roll is computed for display
        // only (deterministic per date), and persisted by ProgressionRules with the next real write.
        private ProgressionState _dailyView;
        private ProgressionState DailyView
        {
            get
            {
                if (_state == null) return null;
                string today = TodayKey;
                if (_state.progress != null && _state.progress.dailyDate == today) return _state.progress;
                if (_dailyView == null || _dailyView.dailyDate != today || _dailyView.level != PlayerLevel)
                {
                    _dailyView = new ProgressionState { level = PlayerLevel };
                    ProgressionRules.RollDaily(_dailyView, Progression, today);
                }
                return _dailyView;
            }
        }
        public int DailyTaskCount => DailyView?.dailyTask.Length ?? 0;
        public string DailyTaskText(int i) => Progression.dailyTaskPool[DailyView.dailyTask[i]].Describe();
        public int DailyTaskProgress(int i) => DailyView.dailyProgress[i];
        public int DailyTaskTarget(int i) => Progression.dailyTaskPool[DailyView.dailyTask[i]].target;
        public bool DailyTaskDone(int i) => DailyView.dailyDone[i];
        public int DailyTaskReward(int i) => Progression.DailyReward(Progression.dailyTaskPool[DailyView.dailyTask[i]], PlayerLevel);
        public long LifetimeItems => _state?.progress?.itemsDelivered ?? 0;

        /// <summary>1 for the yard, +1 per unlocked district, +1 for the open landmark.</summary>
        public int UnlockedRegions
        {
            get
            {
                int n = 1;
                if (_zoneBalance != null) for (int z = 0; z < _zoneBalance.zones.Length; z++) if (ZoneUnlocked(z)) n++;
                if (LandmarkUnlocked) n++;
                return n;
            }
        }

        public bool IsTrackUnlocked(CartUpgrade kind) => _upgradeBalance != null && UnlockedRegions - 1 >= _upgradeBalance.RequiredZones(kind);

        public CartUpgrade? NextFreeUpgradeTrack()
        {
            if (_upgradeBalance == null || _state == null) return null;
            CartUpgrade? best = null; int bestCost = int.MaxValue;
            foreach (var kind in CartUpgradeBalance.Tracks)
            {
                int level = UpgradeLevel(kind);
                if (!IsTrackUnlocked(kind) || level >= _upgradeBalance.MaxLevelOf(kind)) continue;
                int cost = _upgradeBalance.Cost(kind, level);
                if (cost < bestCost) { bestCost = cost; best = kind; }
            }
            return best;
        }

        // --- helper and idle values driven by upgrade tracks
        public float HelperWalkSpeed => _upgradeBalance != null && _state != null ? _upgradeBalance.Value(CartUpgrade.HelperSpeed, _state.helperSpeedLevel) : (_zoneBalance?.helpers?.walkSpeed ?? 2.4f);
        public int HelperLoad => _upgradeBalance != null && _state != null ? Mathf.Max(1, Mathf.RoundToInt(_upgradeBalance.Value(CartUpgrade.HelperCapacity, _state.helperCapacityLevel))) : (_zoneBalance?.helpers?.loadCapacity ?? 3);
        public float IdleMultiplier => _upgradeBalance != null && _state != null ? _upgradeBalance.Value(CartUpgrade.IdleIncome, _state.idleIncomeLevel) : 1f;

        private void ApplyProgressionToCandidate(BenchSnapshot candidate)
        {
            if (_state == null || candidate == null) { _lastDelta = default; return; }
            _lastDelta = ProgressionRules.Apply(_state, candidate, Progression, _zoneBalance, TodayKey);
        }

        /// <summary>Presentation after a durable publish: XP bar, level-up celebration, daily toasts.</summary>
        private void PublishProgressionFeedback(BenchSnapshot previous, BenchSnapshot next)
        {
            var before = previous?.progress; var after = next?.progress;
            if (after == null) return;
            int oldLevel = before?.Level ?? 1;
            for (int level = oldLevel + 1; level <= after.Level; level++)
            {
                AnalyticsService.LevelUp(level);
                LevelUp?.Invoke(level);
                _progressHud?.ShowLevelUp(level, Progression.LevelCoinReward(level), Progression.LevelAccent(level));
                _audioCoordinator?.OnMilestoneCompleted();
            }
            if (before != null && before.dailyDate == after.dailyDate)
                for (int i = 0; i < after.dailyDone.Length && i < before.dailyDone.Length; i++)
                    if (after.dailyDone[i] && !before.dailyDone[i])
                    {
                        var task = Progression.dailyTaskPool[after.dailyTask[i]];
                        int reward = Progression.DailyReward(task, before.Level);
                        AnalyticsService.DailyTaskComplete(task.kind.ToString().ToLowerInvariant());
                        DailyTaskCompleted?.Invoke(task.Describe(), reward);
                        _progressHud?.ShowToast("Daily task done! +" + reward + " coins");
                    }
            if (_lastDelta.items > 0 || _lastDelta.xp > 0) _progressHud?.PulseXp();
            if (_lastDelta.upgrades > 0)
            {
                // Make every purchase visible: stack pop, haptic and a floating label on the cart.
                _upgradeCargo?.TriggerStackPop(MaterialType.Metal);
                _audioCoordinator?.TriggerMediumHaptic();
                if (_player != null) _progressHud?.FloatText(_player.position + Vector3.up * 2.2f, "UPGRADED!");
            }
            if (_lastDelta.sitesCompleted > 0 && next.coins > (previous?.coins ?? 0))
                OfferDoubleRestorationReward(next.coins - previous.coins);
            _landmark?.Refresh();
        }

        private float _starterOfferAt = -1f;
        private bool _starterOfferShown;

        private void UpdateProgression()
        {
            // Starter Pack: offered once per session after the configured district unlock, never on
            // first launch, never when owned, only once the store has a localized price.
            if (_starterOfferShown || _state == null || _progressHud == null || IsStarterPackPurchased) return;
            var ads = AdSettings;
            int zonesOpen = UnlockedRegions - 1;
            if (zonesOpen < (ads != null ? ads.starterPackOfferAfterZones : 1)) return;
            if (_starterOfferAt < 0f) { _starterOfferAt = Time.unscaledTime + (ads != null ? ads.starterPackOfferDelaySeconds : 4f); return; }
            if (Time.unscaledTime < _starterOfferAt || Time.timeScale == 0f || _progressHud.IsCelebrating || _progressHud.IsOfferOpen) return;
            string price = IapService.GetProductPriceString(IapSettings.StarterPackProductId, "");
            if (string.IsNullOrEmpty(price)) return;
            _starterOfferShown = true;
            _progressHud.ShowOffer(IapSettings.StarterPackTitle, IapSettings.StarterPackDescription, "BUY " + price,
                () => PurchaseProduct(IapSettings.StarterPackProductId), 12f);
        }

        /// <summary>Optional rewarded ad after a restoration: watch to receive the same coins again.</summary>
        private void OfferDoubleRestorationReward(int coins)
        {
            if (coins <= 0 || _progressHud == null || _progressHud.IsOfferOpen || !IsRewardedAvailable("reward_double_restore")) return;
            AnalyticsService.AdRewardedOffer("reward_double_restore");
            _progressHud.ShowOffer("Site restored!", "Watch a short ad to get +" + coins + " coins more.", "WATCH AD +" + coins, () =>
            {
                if (!IsRewardedAvailable("reward_double_restore")) return;
                AdsService.ShowRewarded("reward_double_restore", success => { if (success) AwardCoins(coins); });
            }, 8f);
        }

        // ---------------------------------------------------------------- Scrap Market
        /// <summary>Sells one carried item at the Scrap Market. Never-ending fallback income.</summary>
        public bool TrySellOne()
        {
            if (!ZoneSaveReady || _error != null || _collector == null || Time.unscaledTime < _nextMarketSale) return false;
            var inventory = _collector.Inventory;
            if (inventory.Total <= 0) return false;
            var candidate = CloneState();
            if (candidate.metal > 0) candidate.metal--; else candidate.wood--;
            ProgressionRules.AddCoins(candidate, Progression.MarketCoins(UnlockedRegions - 1));
            ProgressionRules.Ensure(candidate).soldItems++;
            _nextMarketSale = Time.unscaledTime + Progression.marketInterval;
            _checkpoint = false; _isReplayCommitPending = _isResetCommitPending = false;
            _candidate = candidate; BeginWrite(candidate); Refresh();
            return true;
        }

        public int MarketPrice => Progression.MarketCoins(UnlockedRegions - 1);

        // ---------------------------------------------------------------- Landmark
        public bool AllZoneSitesComplete
        {
            get
            {
                if (_zoneBalance == null || _state == null) return false;
                for (int i = 0; i < 10; i++) if (!ZoneSiteComplete(i)) return false;
                return true;
            }
        }
        public int LandmarkPaid => _state?.progress?.landmarkPaid ?? 0;
        public bool LandmarkUnlocked => _state?.progress != null && _state.progress.landmarkPaid >= Progression.landmarkUnlockCost;
        public int LandmarkStage => _state?.progress?.landmarkStage ?? 0;
        public int LandmarkWood => _state?.progress?.landmarkWood ?? 0;
        public int LandmarkMetal => _state?.progress?.landmarkMetal ?? 0;
        public bool LandmarkComplete => LandmarkStage >= Progression.landmarkStages.Length;

        /// <summary>Pays one coin tick into the landmark gate, or delivers one item to the active stage.</summary>
        internal bool TryLandmarkTransaction(bool fund)
        {
            if (!ZoneSaveReady || _error != null || !AllZoneSitesComplete) return false;
            var pb = Progression;
            var candidate = CloneState();
            var p = ProgressionRules.Ensure(candidate);
            if (fund)
            {
                if (p.landmarkPaid >= pb.landmarkUnlockCost || candidate.coins <= 0) return false;
                int tick = Mathf.Max(1, Mathf.Max(_zoneBalance.coinsPerTick, pb.landmarkUnlockCost / 120));
                int amount = Math.Min(tick, Math.Min(candidate.coins, pb.landmarkUnlockCost - p.landmarkPaid));
                p.landmarkPaid += amount; candidate.coins -= amount;
            }
            else
            {
                if (p.landmarkPaid < pb.landmarkUnlockCost || p.landmarkStage >= pb.landmarkStages.Length) return false;
                var stage = pb.landmarkStages[p.landmarkStage];
                if (p.landmarkWood < stage.wood && candidate.wood > 0) { candidate.wood--; p.landmarkWood++; }
                else if (p.landmarkMetal < stage.metal && candidate.metal > 0) { candidate.metal--; p.landmarkMetal++; }
                else return false;
                p.landmarkItems++;
                if (p.landmarkWood >= stage.wood && p.landmarkMetal >= stage.metal)
                {
                    ProgressionRules.AddCoins(candidate, stage.reward);
                    p.landmarkStage++; p.landmarkWood = 0; p.landmarkMetal = 0;
                }
            }
            _checkpoint = false; _isReplayCommitPending = _isResetCommitPending = false;
            _candidate = candidate; BeginWrite(candidate); Refresh();
            return true;
        }

        private void PublishLandmarkFeedback(BenchSnapshot previous, BenchSnapshot next)
        {
            var a = previous?.progress; var b = next?.progress;
            if (b == null || _landmark == null) return;
            var pb = Progression;
            bool wasOpen = a != null && a.landmarkPaid >= pb.landmarkUnlockCost;
            if (!wasOpen && b.landmarkPaid >= pb.landmarkUnlockCost)
            {
                _uiManager?.ShowZoneUnlock(2, pb.landmarkName, "Build the Skyline Tower, floor by floor, to finish restoring the city!");
                _progressHud?.ShowCelebration(pb.landmarkName.ToUpperInvariant() + " OPEN", "The final landmark awaits");
                AnalyticsService.ZoneUnlock("landmark");
                NotifyZoneUnlocked();
            }
            int itemsDelta = (int)((b.landmarkItems) - (a?.landmarkItems ?? 0));
            if (itemsDelta > 0)
            {
                Vector3 from = _player != null ? _player.position : pb.landmarkPadPosition;
                bool metal = (b.landmarkMetal > (a?.landmarkMetal ?? 0)) && b.landmarkStage == (a?.landmarkStage ?? 0);
                _buildFeedback?.FlyDeliveryParts(from, pb.landmarkCenter + new Vector3(0f, .6f, 3.2f), metal ? MaterialType.Metal : MaterialType.Wood, itemsDelta);
                _landmark.PlayDelivery(from);
                _audioCoordinator?.OnDepositCommitted();
            }
            if (b.landmarkStage > (a?.landmarkStage ?? 0))
            {
                _landmark.PlayStageComplete();
                _uiManager?.PlayCoinsFlyToHud(pb.landmarkPadPosition, 8);
                AnalyticsService.SiteComplete("landmark_stage_" + b.landmarkStage);
                _audioCoordinator?.OnMilestoneCompleted();
                if (b.landmarkStage >= pb.landmarkStages.Length)
                    _progressHud?.ShowCelebration("SKYLINE RESTORED!", "You rebuilt the whole city");
                NotifySiteCompleted();
            }
        }

        // ---------------------------------------------------------------- Current goal
        /// <summary>The one next thing to do, shown on the HUD with a guiding arrow.</summary>
        public bool TryGetGoal(out string text, out Vector3 position)
        {
            text = null; position = Vector3.zero;
            if (_state == null) return false;
            var inv = _collector.Inventory;
            if (!_state.IsBenchComplete) { text = "Bring wood to the Bench"; position = transform.position + PadOffset; return true; }
            if (!_state.continued) { text = "Tap Continue"; position = transform.position + PadOffset; return true; }
            if (!_state.IsAwningComplete) { text = $"Restore the Awning  {_state.awningWood + _state.awningMetal}/{BenchSave.AwningWoodGoal + BenchSave.AwningMetalGoal}"; position = transform.position + AwningPadOffset; return true; }
            if (!_state.awningContinued) { text = "Tap Continue"; position = transform.position + AwningPadOffset; return true; }
            if (!_state.IsPavilionComplete) { text = $"Restore the Pavilion  {_state.pavilionWood + _state.pavilionMetal}/{BenchSave.PavilionWoodGoal + BenchSave.PavilionMetalGoal}"; position = transform.position + PavilionPadOffset; return true; }
            if (_zoneBalance != null)
                for (int z = 0; z < _zoneBalance.zones.Length; z++)
                {
                    var zone = _zoneBalance.zones[z];
                    if (!ZoneUnlocked(z))
                    {
                        int paid = ZonePaid(z);
                        if (Coins + paid < zone.unlockCost)
                        {
                            text = $"Earn coins to open {zone.name}  {Coins + paid}/{zone.unlockCost}";
                            position = inv.Total > 0 ? MarketPosition : zone.unlockPadPosition;
                            if (inv.Total > 0) text = $"Sell scrap at the Market for {zone.name}  {Coins + paid}/{zone.unlockCost}";
                            return true;
                        }
                        text = $"Open {zone.name}"; position = zone.unlockPadPosition; return true;
                    }
                    for (int i = 0; i < 5; i++)
                    {
                        int n = z * 5 + i; if (ZoneSiteComplete(n)) continue;
                        var site = zone.sites[i];
                        text = $"Restore {site.name}  {ZoneWood(n) + ZoneMetal(n)}/{site.wood + site.metal}";
                        position = site.padPosition; return true;
                    }
                }
            var pb = Progression;
            if (!LandmarkUnlocked)
            {
                text = $"Open the {pb.landmarkName}  {Mathf.Min(pb.landmarkUnlockCost, Coins + LandmarkPaid)}/{pb.landmarkUnlockCost}";
                position = pb.landmarkUnlockPadPosition; return true;
            }
            if (!LandmarkComplete)
            {
                var stage = pb.landmarkStages[LandmarkStage];
                text = $"Build {pb.landmarkName} floor {LandmarkStage + 1}/{pb.landmarkStages.Length}  {LandmarkWood + LandmarkMetal}/{stage.wood + stage.metal}";
                position = pb.landmarkPadPosition; return true;
            }
            var track = NextFreeUpgradeTrack();
            if (track.HasValue && _upgradePad != null)
            {
                text = $"Max your upgrades: {_upgradeBalance.Label(track.Value)}"; position = _upgradePad.transform.position; return true;
            }
            text = "City restored! Keep earning"; position = MarketPosition; return true;
        }

        private ReturnPad _market;
        public Vector3 MarketPosition
        {
            get
            {
                if (_market == null) _market = FindAnyObjectByType<ReturnPad>();
                return _market != null ? _market.transform.position : transform.position + new Vector3(0, 0, -7.5f);
            }
        }

        private void InstallProgression()
        {
            if (_zoneBalance != null && _zoneBalance.helpers != null && Progression != null && Progression.IsValid())
                _landmark = LandmarkSite.Create(this, _player, Progression, _zoneBalance.helpers);
            _progressHud = ProgressHud.Create(this);
            if (_zones != null)
            {
                for (int z = 0; z < _zoneBalance.zones.Length; z++)
                {
                    int zone = z;
                    MarketPad.Create(this, _player, _zoneBalance.zones[z].center + new Vector3(0f, 0f, 2.6f), () => ZoneUnlocked(zone), _zones.transform);
                }
                if (_landmark != null)
                    MarketPad.Create(this, _player, Progression.landmarkCenter + new Vector3(0f, 0f, -7f), () => LandmarkUnlocked, _landmark.transform);
            }
            int maxLevel = 0;
            if (_upgradeBalance != null) foreach (var kind in CartUpgradeBalance.Tracks) maxLevel = Mathf.Max(maxLevel, _upgradeBalance.MaxLevelOf(kind));
            BenchSave.MaxSavedLevel = Mathf.Max(CartUpgradeBalance.MaxLevel, maxLevel);
        }
    }
}
