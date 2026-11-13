using UnityEngine;

namespace Games.ScrapToSkyline.Gameplay
{
    public sealed partial class BenchObjective
    {
        [SerializeField] private ZoneExpansionBalance _zoneBalance;
        private ZoneExpansion _zones;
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
            for (int i = 0; i < 10; i++)
            {
                int before = (previous?.zones?.wood[i] ?? 0) + (previous?.zones?.metal[i] ?? 0);
                int after = (next.zones?.wood[i] ?? 0) + (next.zones?.metal[i] ?? 0);
                if (after <= before) continue;
                if (ZoneEconomy.Complete(next.zones, _zoneBalance, i)) _audioCoordinator?.OnMilestoneCompleted();
                else _audioCoordinator?.OnDepositCommitted();
            }
        }
    }
}
