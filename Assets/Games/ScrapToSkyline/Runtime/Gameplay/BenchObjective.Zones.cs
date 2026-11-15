using Games.ScrapToSkyline.Analytics;
using Studio.Core.Inventory;
using UnityEngine;

namespace Games.ScrapToSkyline.Gameplay
{
    public sealed partial class BenchObjective
    {
        [SerializeField] private ZoneExpansionBalance _zoneBalance;
        private ZoneExpansion _zones;
        internal ZoneExpansion Zones => _zones;
        public ZoneExpansionBalance ZoneBalance => _zoneBalance;
        public bool ZoneSaveReady => _state != null && !IsSaving && Time.timeScale > 0 && !IsCompletionPhaseActive && !IsReplayDialogOpen && !IsResetDialogOpen && (_upgradePad == null || !_upgradePad.IsOpen);
        public int ZonePaid(int zone) => _state?.zones?.paid[zone] ?? 0;
        public int ZoneWood(int site) => _state?.zones?.wood[site] ?? 0;
        public int ZoneMetal(int site) => _state?.zones?.metal[site] ?? 0;
        public bool ZoneUnlocked(int zone) => _zoneBalance != null && ZonePaid(zone) >= _zoneBalance.zones[zone].unlockCost;
        public bool ZoneSiteComplete(int site) => _zoneBalance != null && _state != null && ZoneEconomy.Complete(_state.zones, _zoneBalance, site);
        internal bool TryZoneTransaction(int target)
        {
            if (!ZoneSaveReady || _zones == null || !_zones.CanInteract(target)) return false;
            var candidate = JsonUtility.FromJson<BenchSnapshot>(JsonUtility.ToJson(_state));
            candidate.wood = _collector.Inventory.Wood; candidate.metal = _collector.Inventory.Metal;
            bool accepted = target < 2 ? ZoneEconomy.Fund(candidate, _zoneBalance, target) : ZoneEconomy.Deliver(candidate, _zoneBalance, target - 2);
            if (!accepted) return false;
            candidate.revision++;
            _checkpoint = false; _isReplayCommitPending = _isResetCommitPending = false;
            _candidate = candidate; BeginWrite(candidate); Refresh();
            return true;
        }
        internal void RefreshZoneHud() => RefreshHud(IsBenchComplete, IsAwningComplete, IsPavilionComplete);
        private void PublishZoneFeedback(BenchSnapshot previous, BenchSnapshot next)
        {
            if (_zoneBalance == null) return;
            for (int z = 0; z < 2; z++)
            {
                bool wasUnlocked = previous?.zones != null && previous.zones.paid[z] >= _zoneBalance.zones[z].unlockCost;
                bool nowUnlocked = next.zones != null && next.zones.paid[z] >= _zoneBalance.zones[z].unlockCost;
                if (!wasUnlocked && nowUnlocked)
                {
                    _uiManager?.ShowZoneUnlock(z, _zoneBalance.zones[z].name, z == 0
                        ? "Kiosks, lamps and workshops are waiting. Hire helpers here to speed things up!"
                        : "Bridges, fountains and gardens need you. Bigger jobs, bigger rewards!");
                    _progressHud?.ShowCelebration(_zoneBalance.zones[z].name.ToUpperInvariant() + " OPEN!", "New district unlocked");
                    NotifyZoneUnlocked();
                    string zoneId = !string.IsNullOrEmpty(_zoneBalance.zones[z].name) ? _zoneBalance.zones[z].name : $"zone_{z}";
                    AnalyticsService.ZoneUnlock(zoneId);
                }
            }
            for (int i = 0; i < 10; i++)
            {
                int before = (previous?.zones?.wood[i] ?? 0) + (previous?.zones?.metal[i] ?? 0);
                int after = (next.zones?.wood[i] ?? 0) + (next.zones?.metal[i] ?? 0);
                if (after <= before) continue;
                int diff = after - before;
                int z = i / 5;
                int siteInZone = i % 5;
                Vector3 sitePos = _zoneBalance.zones[z].sites[siteInZone].padPosition;
                MaterialType mat = (next.zones.metal[i] > (previous?.zones?.metal[i] ?? 0)) ? MaterialType.Metal : MaterialType.Wood;
                Vector3 playerPos = _player != null ? _player.position : sitePos + Vector3.back * 2f;
                _buildFeedback?.FlyDeliveryParts(playerPos, sitePos + Vector3.up * 0.4f, mat, diff);

                bool wasComplete = previous?.zones != null && ZoneEconomy.Complete(previous.zones, _zoneBalance, i);
                if (ZoneEconomy.Complete(next.zones, _zoneBalance, i))
                {
                    if (!wasComplete)
                    {
                        string siteName = _zoneBalance.zones[z].sites[siteInZone].name;
                        string siteId = !string.IsNullOrEmpty(siteName) ? siteName : $"zone_{z}_site_{siteInZone}";
                        AnalyticsService.SiteComplete(siteId);
                    }
                    _audioCoordinator?.OnMilestoneCompleted();
                    _buildFeedback?.PlaySiteCompleteFeedback(sitePos, _zones?.GetRestoredSite(i));
                    _uiManager?.PlayCoinsFlyToHud(sitePos, 6);
                    _idleService?.SetRestoredSiteCount(GetRestoredSiteCount());
                    NotifySiteCompleted();
                }
                else _audioCoordinator?.OnDepositCommitted();
            }
        }
    }
}
