using Studio.Core.Inventory;
using UnityEngine;

namespace Games.ScrapToSkyline.Gameplay
{
    public sealed partial class BenchObjective
    {
        [SerializeField] private ZoneExpansionBalance _zoneBalance;
        private ZoneExpansion _zones;
        public ZoneExpansionBalance ZoneBalance
        {
            get => _zoneBalance;
            internal set => _zoneBalance = value;
        }
        public bool ZoneSaveReady => _state != null && !IsSaving && Time.timeScale > 0 && !IsCompletionPhaseActive && !IsReplayDialogOpen && !IsResetDialogOpen && (_upgradePad == null || !_upgradePad.IsOpen);
        public int ZonePaid(int zone) => _state?.zones?.paid != null && zone >= 0 && zone < _state.zones.paid.Length ? _state.zones.paid[zone] : 0;
        public int ZoneWood(int site) => _state?.zones?.wood != null && site >= 0 && site < _state.zones.wood.Length ? _state.zones.wood[site] : 0;
        public int ZoneMetal(int site) => _state?.zones?.metal != null && site >= 0 && site < _state.zones.metal.Length ? _state.zones.metal[site] : 0;
        public bool ZoneUnlocked(int zone) => _zoneBalance != null && _zoneBalance.zones != null && zone >= 0 && zone < _zoneBalance.zones.Length && ZonePaid(zone) >= _zoneBalance.zones[zone].unlockCost;
        public bool ZoneSiteComplete(int site) => _zoneBalance != null && _state != null && ZoneEconomy.Complete(_state.zones, _zoneBalance, site);
        internal bool TryZoneTransaction(int target)
        {
            if (!ZoneSaveReady || _zones == null || !_zones.CanInteract(target)) return false;
            var candidate = JsonUtility.FromJson<BenchSnapshot>(JsonUtility.ToJson(_state));
            candidate.wood = _collector.Inventory.Wood; candidate.metal = _collector.Inventory.Metal;
            int zoneCount = _zoneBalance?.zones?.Length ?? 2;
            bool accepted = target < zoneCount ? ZoneEconomy.Fund(candidate, _zoneBalance, target) : ZoneEconomy.Deliver(candidate, _zoneBalance, target - zoneCount);
            if (!accepted) return false;
            candidate.revision++;
            _checkpoint = false; _isReplayCommitPending = _isResetCommitPending = false;
            _candidate = candidate; BeginWrite(candidate); Refresh();
            return true;
        }
        internal void RefreshZoneHud() => RefreshHud(IsBenchComplete, IsAwningComplete, IsPavilionComplete);
        private void PublishZoneFeedback(BenchSnapshot previous, BenchSnapshot next)
        {
            if (_zoneBalance == null || _zoneBalance.zones == null) return;
            int zoneCount = _zoneBalance.zones.Length;
            for (int z = 0; z < zoneCount; z++)
            {
                bool wasUnlocked = previous?.zones?.paid != null && z < previous.zones.paid.Length && previous.zones.paid[z] >= _zoneBalance.zones[z].unlockCost;
                bool nowUnlocked = next.zones?.paid != null && z < next.zones.paid.Length && next.zones.paid[z] >= _zoneBalance.zones[z].unlockCost;
                if (!wasUnlocked && nowUnlocked)
                {
                    _uiManager?.ShowZoneUnlock(z, _zoneBalance.zones[z].name, "New craftsman kiosks, repair benches, and tool sheds await your restoration!");
                }
            }
            int totalSites = _zoneBalance.TotalSites;
            for (int i = 0; i < totalSites; i++)
            {
                int before = (previous?.zones?.wood != null && i < previous.zones.wood.Length ? previous.zones.wood[i] : 0) +
                             (previous?.zones?.metal != null && i < previous.zones.metal.Length ? previous.zones.metal[i] : 0);
                int after = (next.zones?.wood != null && i < next.zones.wood.Length ? next.zones.wood[i] : 0) +
                            (next.zones?.metal != null && i < next.zones.metal.Length ? next.zones.metal[i] : 0);
                if (after <= before) continue;
                int diff = after - before;
                if (!_zoneBalance.TryGetLocalIndex(i, out int z, out int siteInZone)) continue;
                Vector3 sitePos = _zoneBalance.zones[z].sites[siteInZone].padPosition;
                MaterialType mat = (next.zones.metal != null && i < next.zones.metal.Length && next.zones.metal[i] > (previous?.zones?.metal != null && i < previous.zones.metal.Length ? previous.zones.metal[i] : 0)) ? MaterialType.Metal : MaterialType.Wood;
                Vector3 playerPos = _player != null ? _player.position : sitePos + Vector3.back * 2f;
                _buildFeedback?.FlyDeliveryParts(playerPos, sitePos + Vector3.up * 0.4f, mat, diff);

                if (ZoneEconomy.Complete(next.zones, _zoneBalance, i))
                {
                    _audioCoordinator?.OnMilestoneCompleted();
                    _buildFeedback?.PlaySiteCompleteFeedback(sitePos, _zones?.GetRestoredSite(i));
                    _uiManager?.PlayCoinsFlyToHud(sitePos, 6);
                    _idleService?.SetRestoredSiteCount(GetRestoredSiteCount());
                }
                else _audioCoordinator?.OnDepositCommitted();
            }
        }
    }
}
