using System;
using Studio.Core.Inventory;
using Studio.Runtime.Collection;
using Studio.Runtime.Input;
using Studio.Runtime.Movement;
using UnityEngine;

namespace Games.ScrapToSkyline.Gameplay
{
    /// <summary>Four prewarmed workers, cached supplies, and three-segment routes along authored walks.</summary>
    public sealed class HelperWorkforce : MonoBehaviour
    {
        private enum Phase { Idle, Supply, Delivery, Saving }
        private const int SellSite = -2;
        private const float LocomotionReferenceSpeed = 2.5f;
        private sealed class Worker
        {
            internal int zone, slot, load, site = -1, waypoint;
            internal float think;
            internal MaterialType material;
            internal Phase phase;
            internal Transform body;
            internal Animator animator;
            internal Action<bool, int> published;
            internal GameObject wood, metal;
            internal readonly Vector3[] route = new Vector3[3];
        }
        private BenchObjective _owner;
        private Transform _player;
        private CharacterController _controller;
        private PointerInputAdapter _input;
        private ZoneExpansionBalance _zones;
        private HelperBalance _balance;
        private readonly Worker[] _workers = new Worker[2 * HelperBalance.MaxPerZone];
        private readonly SupplyZone[,] _supplies = new SupplyZone[2, 2];
        private readonly TextMesh[] _labels = new TextMesh[2];
        private readonly float[] _dwell = new float[2];
        private readonly bool[] _visited = new bool[2], _hireFailed = new bool[2];
        private Material _padMaterial;
        private bool _deliveryFailed;
        private static readonly int Speed = Animator.StringToHash("Speed"), MotionSpeed = Animator.StringToHash("MotionSpeed");
        public int PoolCount => _workers.Length;
        public int ActiveCount { get { int count = 0; foreach (var w in _workers) if (w.body.gameObject.activeSelf) count++; return count; } }
        public int CarriedCount { get { int count = 0; foreach (var w in _workers) count += w.load; return count; } }
        public bool DeliveryFailed => _deliveryFailed;
        public Vector3 HirePosition(int zone) => _zones.zones[zone].center + _balance.hireOffset;
        public SupplyZone Supply(int zone, MaterialType kind) => _supplies[zone, kind == MaterialType.Wood ? 0 : 1];

        public static HelperWorkforce Create(BenchObjective owner, Transform player, ZoneExpansionBalance zones)
        {
            var go = new GameObject("Zone helper workforce");
            go.transform.SetParent(owner.transform, false);
            var view = go.AddComponent<HelperWorkforce>();
            view._owner = owner; view._player = player; view._zones = zones; view._balance = zones.helpers;
            view._controller = player.GetComponent<CharacterController>();
            view._input = FindAnyObjectByType<PointerInputAdapter>();
            view.Build(); return view;
        }
        private void Build()
        {
            _padMaterial = new Material(Shader.Find("Universal Render Pipeline/Lit")) { color = new Color(.2f, .75f, .85f) };
            for (int z = 0; z < 2; z++)
            {
                var pad = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                pad.name = _zones.zones[z].name + " hire pad";
                pad.transform.SetParent(transform, false); pad.transform.position = HirePosition(z) + Vector3.up * .03f;
                pad.transform.localScale = new Vector3(_zones.padRadius * 2, .025f, _zones.padRadius * 2);
                pad.GetComponent<Collider>().enabled = false;
                pad.GetComponent<Renderer>().sharedMaterial = _padMaterial;
                WorldDressing.Pad(pad, true);
                var sign = new GameObject("Hire sign"); sign.transform.SetParent(pad.transform, false);
                sign.transform.SetParent(transform, true); sign.transform.position = HirePosition(z) + new Vector3(0, .1f, -.4f);
                sign.transform.rotation = Quaternion.Euler(90, 0, 0); sign.transform.localScale = Vector3.one;
                var text = sign.AddComponent<TextMesh>(); text.fontSize = 64; text.characterSize = .04f;
                text.anchor = TextAnchor.MiddleCenter; text.alignment = TextAlignment.Center; text.color = new Color(.05f, .15f, .2f);
                _labels[z] = text;
                for (int kind = 0; kind < 2; kind++)
                {
                    var source = new GameObject(_zones.zones[z].name + (kind == 0 ? " wood supply" : " metal supply"));
                    source.transform.SetParent(transform, false);
                    source.transform.position = _zones.zones[z].center + (kind == 0 ? _balance.woodOffset : _balance.metalOffset);
                    source.SetActive(false);
                    var supply = source.AddComponent<SupplyZone>();
                    supply.Configure(kind == 0 ? MaterialType.Wood : MaterialType.Metal, _balance.supplyCount, _balance.supplyRespawnSeconds,
                        kind == 0 ? _balance.woodPrefab : _balance.metalPrefab);
                    _supplies[z, kind] = supply;
                }
                for (int slot = 0; slot < HelperBalance.MaxPerZone; slot++)
                {
                    var body = new GameObject("Helper " + z + ":" + slot); body.transform.SetParent(transform, false);
                    body.transform.position = HirePosition(z);
                    var art = Instantiate(_balance.workerPrefab, body.transform);
                    foreach (var ik in art.GetComponentsInChildren<WorkerGripIK>()) ik.enabled = false;
                    var animator = art.GetComponentInChildren<Animator>();
                    if (animator != null) { animator.applyRootMotion = false; animator.cullingMode = AnimatorCullingMode.CullUpdateTransforms; animator.SetFloat(MotionSpeed, 1); }
                    var helperLook = WorldArt.Default != null ? WorldArt.Default.helperMaterial : null;
                    if (helperLook != null) foreach (var skin in art.GetComponentsInChildren<SkinnedMeshRenderer>(true)) skin.sharedMaterial = helperLook;
                    WorkerLife.Attach(animator, false);
                    var w = new Worker { zone = z, slot = slot, body = body.transform, animator = animator, think = slot * _balance.decisionInterval };
                    w.published = (success, accepted) =>
                    {
                        w.load -= accepted; w.phase = Phase.Idle; _deliveryFailed = !success; ShowLoad(w);
                    };
                    w.wood = CarryVisual(_balance.woodPrefab, body.transform);
                    w.metal = CarryVisual(_balance.metalPrefab, body.transform);
                    _workers[z * HelperBalance.MaxPerZone + slot] = w;
                    body.SetActive(false);
                }
            }
            Refresh();
        }
        private GameObject CarryVisual(MaterialPickup prefab, Transform parent)
        {
            var go = Instantiate(prefab.gameObject, parent);
            foreach (var collider in go.GetComponentsInChildren<Collider>()) collider.enabled = false;
            go.GetComponent<MaterialPickup>().enabled = false;
            go.transform.localPosition = new Vector3(0, .75f, .4f); go.SetActive(false); return go;
        }
        public void Refresh()
        {
            if (_owner == null) return;
            for (int z = 0; z < 2; z++)
            {
                bool unlocked = _owner.ZoneUnlocked(z); int hires = _owner.HelperHires(z);
                _labels[z].text = "HELPERS " + hires + "/2\n" + (!unlocked ? "OPEN ZONE FIRST" : _hireFailed[z] ? "SAVE FAILED - PAUSE / RETRY" :
                    hires >= HelperBalance.MaxPerZone ? "FULLY STAFFED" : _visited[z] ? "LEAVE PAD TO HIRE AGAIN" :
                    _balance.hireCosts[hires] + " COINS - STOP TO HIRE");
                for (int k = 0; k < 2; k++) _supplies[z, k].gameObject.SetActive(unlocked);
                for (int slot = 0; slot < HelperBalance.MaxPerZone; slot++)
                {
                    var w = _workers[z * HelperBalance.MaxPerZone + slot];
                    bool active = unlocked && slot < hires;
                    if (w.body.gameObject.activeSelf == active) continue;
                    w.body.gameObject.SetActive(active);
                    w.phase = Phase.Idle; w.load = 0; w.site = -1;
                    w.body.position = HirePosition(z); ShowLoad(w);
                }
            }
        }
        private bool NearPad(int z)
        {
            var delta = _player.position - HirePosition(z); delta.y = 0;
            return delta.sqrMagnitude <= _zones.padRadius * _zones.padRadius;
        }
        public bool CanHire(int zone) => !_visited[zone] && _dwell[zone] >= _zones.standStillSeconds && NearPad(zone);
        internal void MarkHireRequested(int zone) { _visited[zone] = true; }
        internal void HirePublished(int zone, bool success) { _hireFailed[zone] = !success; Refresh(); }
        internal void ResumeAfterFailure() { _deliveryFailed = false; for (int z = 0; z < 2; z++) _hireFailed[z] = false; Refresh(); }
        private void Update()
        {
            for (int z = 0; z < 2; z++)
            {
                if (!NearPad(z))
                {
                    bool refresh = _visited[z]; _visited[z] = false; _hireFailed[z] = false; _dwell[z] = 0;
                    if (refresh) Refresh();
                    continue;
                }
                bool stopped = _controller == null || Vector3.ProjectOnPlane(_controller.velocity, Vector3.up).sqrMagnitude < .0025f;
                if (!stopped || (_input != null && _input.HasPointer) || !_owner.HelpersReady) { _dwell[z] = 0; continue; }
                _dwell[z] += Time.deltaTime;
                if (_owner.TryHireHelper(z)) { _visited[z] = true; Refresh(); }
            }
            Step(Time.deltaTime);
        }
        internal void Step(float deltaTime)
        {
            if (!_owner.HelpersReady || _deliveryFailed || deltaTime <= 0)
            {
                foreach (var paused in _workers) if (paused.animator != null && paused.body.gameObject.activeSelf) paused.animator.SetFloat(Speed, 0);
                return;
            }
            foreach (var w in _workers)
            {
                if (!w.body.gameObject.activeSelf || w.phase == Phase.Saving) continue;
                if (w.phase == Phase.Supply || w.phase == Phase.Delivery)
                {
                    if (!Move(w, deltaTime)) continue;
                    if (w.phase == Phase.Supply)
                    {
                        int want = w.site == SellSite ? _owner.HelperLoad : Mathf.Min(_owner.HelperLoad, _owner.HelperRemaining(w.site, w.material));
                        w.load = Supply(w.zone, w.material).TakeLoad(want);
                        ShowLoad(w);
                        w.phase = Phase.Idle;
                    }
                    else
                    {
                        if (w.site == SellSite)
                        {
                            // Finished districts keep their helpers busy: they sell scrap at the hire pad.
                            if (w.load > 0) { _owner.HelperSale(w.zone, w.load, w.body.position); w.load = 0; ShowLoad(w); }
                            w.phase = Phase.Idle;
                            continue;
                        }
                        if (_owner.TryHelperDelivery(w.zone, w.site, w.material, w.load, w.body.position, w.published)) { w.phase = Phase.Saving; break; }
                        w.phase = Phase.Idle;
                    }
                }
                w.think -= deltaTime;
                if (w.think > 0) continue;
                w.think = _balance.decisionInterval;
                w.site = _owner.NearestHelperSite(w.zone, w.body.position, w.load > 0 ? w.material : (MaterialType?)null);
                if (w.site < 0 && _owner.ZoneAllSitesComplete(w.zone))
                {
                    w.site = SellSite;
                    if (w.load > 0) { Route(w, HirePosition(w.zone)); w.phase = Phase.Delivery; }
                    else
                    {
                        w.material = w.slot % 2 == 0 ? MaterialType.Wood : MaterialType.Metal;
                        Route(w, Supply(w.zone, w.material).transform.position);
                        w.phase = Phase.Supply;
                    }
                    continue;
                }
                if (w.site < 0)
                {
                    // Another delivery can satisfy this material while we travel. Supplies replenish;
                    // release obsolete cargo so both helpers can switch to the remaining material.
                    if (w.load > 0) { w.load = 0; ShowLoad(w); }
                    continue;
                }
                if (w.load > 0)
                {
                    Route(w, _zones.zones[w.zone].sites[w.site % 5].padPosition);
                    w.phase = Phase.Delivery;
                }
                else
                {
                    w.material = _owner.HelperNeedsWood(w.site) ? MaterialType.Wood : MaterialType.Metal;
                    Route(w, Supply(w.zone, w.material).transform.position);
                    w.phase = Phase.Supply;
                }
            }
        }
        private void Route(Worker w, Vector3 destination)
        {
            float spine = _zones.zones[w.zone].center.x;
            w.route[0] = new Vector3(spine, 0, w.body.position.z);
            w.route[1] = new Vector3(spine, 0, destination.z);
            w.route[2] = destination; w.waypoint = 0;
        }
        private bool Move(Worker w, float deltaTime)
        {
            float speed = _owner.HelperWalkSpeed;
            float budget = speed * deltaTime;
            while (w.waypoint < w.route.Length && budget > 0)
            {
                var direction = w.route[w.waypoint] - w.body.position;
                float distance = direction.magnitude;
                if (distance <= _balance.arrivalDistance) { w.body.position = w.route[w.waypoint++]; continue; }
                float step = Mathf.Min(budget, distance);
                w.body.position += direction / distance * step;
                w.body.rotation = Quaternion.LookRotation(direction);
                budget -= step;
            }
            bool arrived = w.waypoint >= w.route.Length;
            if (w.animator != null)
            {
                w.animator.SetFloat(Speed, arrived ? 0 : speed);
                // Same cadence rule as the player motor: stride playback follows travel speed (no sliding).
                w.animator.SetFloat(MotionSpeed, arrived ? 0 : speed / LocomotionReferenceSpeed);
            }
            return arrived;
        }
        private static void ShowLoad(Worker w)
        {
            w.wood.SetActive(w.load > 0 && w.material == MaterialType.Wood);
            w.metal.SetActive(w.load > 0 && w.material == MaterialType.Metal);
        }
        private void OnDestroy() { if (_padMaterial != null) Destroy(_padMaterial); }
    }
}
