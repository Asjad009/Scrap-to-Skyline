using System;
using Games.ScrapToSkyline.Analytics;
using Studio.Core.Inventory;
using UnityEngine;

namespace Games.ScrapToSkyline.Gameplay
{
    public sealed partial class BenchObjective
    {
        private HelperWorkforce _helpers;
        private Action<bool> _helperWriteResult;
        private bool _failedHelperWrite;
        public int HelperHires(int zone) => zone >= 0 && zone < 2 ? _state?.helperHires?[zone] ?? 0 : 0;
        internal bool HelpersReady => ZoneSaveReady && _error == null;
        public bool TryHireHelper(int zone)
        {
            if (zone < 0 || zone >= 2 || !HelpersReady || !ZoneUnlocked(zone) || _helpers == null || !_helpers.CanHire(zone)) return false;
            int count = HelperHires(zone);
            var balance = _zoneBalance.helpers;
            if (count >= HelperBalance.MaxPerZone || Coins < balance.hireCosts[count]) return false;
            var candidate = HelperCandidate();
            candidate.helperHires ??= new int[2];
            candidate.helperHires[zone]++;
            candidate.coins -= balance.hireCosts[count];
            _helpers.MarkHireRequested(zone);
            BeginHelperWrite(candidate, success =>
            {
                if (success)
                {
                    AnalyticsService.HelperHire();
                }
                _helpers.HirePublished(zone, success);
            });
            return true;
        }
        internal bool ZoneAllSitesComplete(int zone)
        {
            if (_zoneBalance == null || zone < 0 || zone >= 2) return false;
            for (int i = zone * 5; i < zone * 5 + 5; i++) if (!ZoneSiteComplete(i)) return false;
            return true;
        }

        /// <summary>A helper sold <paramref name="load"/> items at its hire pad (finished district).</summary>
        internal void HelperSale(int zone, int load, Vector3 position)
        {
            if (load <= 0 || _state == null) return;
            int price = Progression.MarketCoins(UnlockedRegions - 1);
            int coins = load * price;
            _pendingCoinDisplay += coins;
            QueueMutation(s =>
            {
                ProgressionRules.AddCoins(s, coins);
                ProgressionRules.Ensure(s).soldItems += load;
                return true;
            });
            _progressHud?.FloatText(position + Vector3.up * 1.6f, "+" + coins);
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
            if (zone < 0 || zone >= 2 || !ZoneUnlocked(zone)) return -1;
            int nearest = -1; float distance = float.PositiveInfinity;
            for (int i = zone * 5; i < zone * 5 + 5; i++)
            {
                var site = _zoneBalance.zones[zone].sites[i % 5];
                if (ZoneSiteComplete(i) || (material == MaterialType.Wood && ZoneWood(i) >= site.wood) ||
                    (material == MaterialType.Metal && ZoneMetal(i) >= site.metal)) continue;
                float d = (site.padPosition - position).sqrMagnitude;
                if (d < distance) { distance = d; nearest = i; }
            }
            return nearest;
        }
        internal int HelperRemaining(int site, MaterialType material) => material == MaterialType.Wood ?
            _zoneBalance.zones[site / 5].sites[site % 5].wood - ZoneWood(site) :
            _zoneBalance.zones[site / 5].sites[site % 5].metal - ZoneMetal(site);
        internal bool HelperNeedsWood(int site) => ZoneWood(site) < _zoneBalance.zones[site / 5].sites[site % 5].wood;
        internal bool TryHelperDelivery(int zone, int site, MaterialType material, int load, Vector3 position, Action<bool, int> published)
        {
            if (!HelpersReady || load <= 0 || site / 5 != zone || site < 0 || site >= 10 || !ZoneUnlocked(zone) || ZoneSiteComplete(site)) return false;
            var recipe = _zoneBalance.zones[zone].sites[site % 5];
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
