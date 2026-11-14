using System;
using Studio.Core.Inventory;
using UnityEngine;

namespace Games.ScrapToSkyline.Gameplay
{
    public sealed partial class BenchObjective
    {
        private HelperWorkforce _helpers;
        private Action<bool> _helperWriteResult;
        private bool _failedHelperWrite;
        public int HelperHires(int zone) => zone >= 0 && _state?.helperHires != null && zone < _state.helperHires.Length ? _state.helperHires[zone] : 0;
        internal bool HelpersReady => ZoneSaveReady && _error == null;
        public bool TryHireHelper(int zone)
        {
            int zoneCount = _zoneBalance?.zones?.Length ?? 2;
            if (zone < 0 || zone >= zoneCount || !HelpersReady || !ZoneUnlocked(zone) || _helpers == null || !_helpers.CanHire(zone)) return false;
            int count = HelperHires(zone);
            var balance = _zoneBalance.helpers;
            if (balance == null || count >= balance.MaxPerZone || Coins < balance.hireCosts[count]) return false;
            var candidate = HelperCandidate();
            candidate.helperHires ??= new int[zoneCount];
            candidate.helperHires[zone]++;
            candidate.coins -= balance.hireCosts[count];
            _helpers.MarkHireRequested(zone);
            BeginHelperWrite(candidate, success => _helpers.HirePublished(zone, success));
            return true;
        }
        private BenchSnapshot HelperCandidate()
        {
            var candidate = JsonUtility.FromJson<BenchSnapshot>(JsonUtility.ToJson(_state));
            candidate.wood = _collector.Inventory.Wood;
            candidate.metal = _collector.Inventory.Metal;
            candidate.revision++;
            return candidate;
        }
        internal int NearestHelperSite(int zone, Vector3 position, MaterialType? material = null)
        {
            int zoneCount = _zoneBalance?.zones?.Length ?? 2;
            if (zone < 0 || zone >= zoneCount || !ZoneUnlocked(zone)) return -1;
            int nearest = -1; float distance = float.PositiveInfinity;
            int offset = _zoneBalance.GetZoneOffset(zone);
            int siteCount = _zoneBalance.zones[zone].sites.Length;
            for (int i = 0; i < siteCount; i++)
            {
                int globalIdx = offset + i;
                var site = _zoneBalance.zones[zone].sites[i];
                if (ZoneSiteComplete(globalIdx) || (material == MaterialType.Wood && ZoneWood(globalIdx) >= site.wood) ||
                    (material == MaterialType.Metal && ZoneMetal(globalIdx) >= site.metal)) continue;
                float d = (site.padPosition - position).sqrMagnitude;
                if (d < distance) { distance = d; nearest = globalIdx; }
            }
            return nearest;
        }
        internal int HelperRemaining(int site, MaterialType material)
        {
            if (_zoneBalance == null || !_zoneBalance.TryGetLocalIndex(site, out int z, out int i)) return 0;
            var s = _zoneBalance.zones[z].sites[i];
            return material == MaterialType.Wood ? s.wood - ZoneWood(site) : s.metal - ZoneMetal(site);
        }
        internal bool HelperNeedsWood(int site)
        {
            if (_zoneBalance == null || !_zoneBalance.TryGetLocalIndex(site, out int z, out int i)) return false;
            return ZoneWood(site) < _zoneBalance.zones[z].sites[i].wood;
        }
        internal bool TryHelperDelivery(int zone, int site, MaterialType material, int load, Vector3 position, Action<bool, int> published)
        {
            if (!HelpersReady || load <= 0 || _zoneBalance == null || !_zoneBalance.TryGetLocalIndex(site, out int z, out int i) || z != zone || !ZoneUnlocked(zone) || ZoneSiteComplete(site)) return false;
            var recipe = _zoneBalance.zones[zone].sites[i];
            if ((position - recipe.padPosition).sqrMagnitude > _zoneBalance.padRadius * _zoneBalance.padRadius) return false;
            int remaining = material == MaterialType.Wood ? recipe.wood - ZoneWood(site) : recipe.metal - ZoneMetal(site);
            int accepted = Math.Min(load, remaining);
            if (accepted <= 0) return false;
            var candidate = HelperCandidate();
            if (material == MaterialType.Wood) candidate.zones.wood[site] += accepted;
            else candidate.zones.metal[site] += accepted;
            if (ZoneEconomy.Complete(candidate.zones, _zoneBalance, site))
                candidate.coins = (int)Math.Min(int.MaxValue, (long)candidate.coins + recipe.reward);
            BeginHelperWrite(candidate, success => published(success, success ? accepted : 0));
            return true;
        }
        private void BeginHelperWrite(BenchSnapshot candidate, Action<bool> result)
        {
            _checkpoint = false;
            _isReplayCommitPending = _isResetCommitPending = false;
            _candidate = candidate;
            BeginWrite(candidate);
            _helperWriteResult = result;
            Refresh();
        }
        private void ResolveHelperWrite(bool success)
        {
            if (_helperWriteResult == null)
            {
                // A successful player transaction also proves a previous disk failure is resolved.
                if (success) _helpers?.ResumeAfterFailure();
                return;
            }
            var result = _helperWriteResult;
            _helperWriteResult = null;
            _failedHelperWrite = !success;
            result(success);
        }
    }
}
