using System.Collections.Generic;
using Studio.Runtime.Camera;
using Studio.Runtime.Collection;
using Studio.Runtime.Input;
using UnityEngine;

namespace Games.ScrapToSkyline.Gameplay
{
    public sealed class ZoneExpansion : MonoBehaviour
    {
        private BenchObjective _owner;
        private Transform _player;
        private CollectService _collector;
        private ZoneExpansionBalance _balance;
        private CharacterController _controller;
        private PointerInputAdapter _input;
        private FollowCameraRig _camera;
        private GameObject _oldEast;
        private readonly List<GameObject> _hiddenFences = new List<GameObject>();
        private readonly GameObject[] _barriers = new GameObject[2];
        private readonly GameObject[] _broken = new GameObject[10], _restored = new GameObject[10];
        private readonly GameObject[][] _parts = new GameObject[10][];
        private readonly TextMesh[] _gateLabels = new TextMesh[2], _siteLabels = new TextMesh[10];
        private readonly GameObject[] _coinPiles = new GameObject[10];
        private readonly Transform[] _coinPileVisuals = new Transform[10];
        private readonly TextMesh[] _coinPileLabels = new TextMesh[10];
        private Material _grass, _road, _gold;
        private int _target = -1, _blockedTarget = -1, _context = -99;
        private readonly int[] _partsShown = new int[10];
        private readonly List<GameObject> _static = new List<GameObject>();
        private bool _refreshedOnce;
        private float _still, _nextTick;
        public int CurrentTarget => _target;
        public bool BarrierVisible(int zone) => _barriers[zone].activeSelf;
        public bool BrokenVisible(int site) => _broken[site].activeSelf;
        public bool RestoredVisible(int site) => _restored[site].activeSelf;
        public int VisibleParts(int site) { int n = 0; foreach (var p in _parts[site]) if (p.activeSelf) n++; return n; }

        public static ZoneExpansion Create(BenchObjective owner, Transform player, CollectService collector, ZoneExpansionBalance balance)
        {
            var root = new GameObject("Yard zone expansion");
            UnityEngine.SceneManagement.SceneManager.MoveGameObjectToScene(root, owner.gameObject.scene);
            var view = root.AddComponent<ZoneExpansion>();
            view._owner = owner; view._player = player; view._collector = collector; view._balance = balance;
            view._controller = player.GetComponent<CharacterController>(); view._input = FindAnyObjectByType<PointerInputAdapter>();
            view._camera = Camera.main.GetComponent<FollowCameraRig>();
            view._camera.SetExpansionLimit(balance.zones[1].center.x + 5f);
            view.Build(); return view;
        }
        private static Material Material(Color color) => new Material(Shader.Find("Universal Render Pipeline/Lit")) { color = color };
        private void Build()
        {
            _grass = Material(new Color(.36f, .67f, .28f)); _road = Material(new Color(.97f, .93f, .83f)); _gold = Material(new Color(1f, .68f, .12f));
            _oldEast = GameObject.Find("East"); if (_oldEast != null) _oldEast.SetActive(false);
            var oldArt = FindAnyObjectByType<YardEnvironment>();
            if (oldArt != null) foreach (var child in oldArt.GetComponentsInChildren<Transform>())
            {
                if (child.name.Contains("FenceModule") && child.position.x > 7.8f && Mathf.Abs(child.position.z) < 3f)
                { _hiddenFences.Add(child.gameObject); child.gameObject.SetActive(false); }
            }
            for (int z = 0; z < 2; z++)
            {
                var zone = _balance.zones[z];
                WorldDressing.Ground(Box(zone.name + " ground", zone.center + Vector3.down * .08f, new Vector3(18, .1f, 22), _grass, true), false);
                WorldDressing.Ground(Box(zone.name + " main walk", zone.center + Vector3.down * .015f, new Vector3(18, .03f, 4), _road, false), true);
                WorldDressing.Ground(Box(zone.name + " site walk", zone.center + Vector3.down * .012f, new Vector3(3.4f, .03f, 19), _road, false), true);
                Boundary(zone.center + new Vector3(0, .65f, 10.75f), new Vector3(18, 1.3f, .4f));
                Boundary(zone.center + new Vector3(0, .65f, -10.75f), new Vector3(18, 1.3f, .4f));
                for (int x = -8; x <= 8; x += 2) { Fence(zone.center + new Vector3(x, 0, 10.5f), 0, transform); Fence(zone.center + new Vector3(x, 0, -10.5f), 0, transform); }
                float boundary = zone.gatePosition.x;
                foreach (float side in new[] { -1f, 1f })
                {
                    Boundary(new Vector3(boundary, .65f, side * 7f), new Vector3(.4f, 1.3f, 8));
                    for (int i = 4; i <= 10; i += 2) Fence(new Vector3(boundary, 0, side * i), 90, transform);
                }
                var barrier = new GameObject(zone.name + " locked barrier"); barrier.transform.SetParent(transform, false); barrier.transform.position = zone.gatePosition;
                barrier.layer = LayerMask.NameToLayer("WorldObstacle");
                var collider = barrier.AddComponent<BoxCollider>(); collider.center = Vector3.up * .7f; collider.size = new Vector3(.4f, 1.4f, 6);
                for (int i = -2; i <= 2; i += 2) Fence(zone.gatePosition + Vector3.forward * i, 90, barrier.transform);
                WorldDressing.GateBarrier(barrier.transform, Vector3.zero);
                _barriers[z] = barrier;
                Pad(zone.name + " unlock pad", zone.unlockPadPosition, _gold);
                _gateLabels[z] = Label(zone.name + " unlock sign", zone.unlockPadPosition + new Vector3(0, .12f, -.5f));
                for (int i = 0; i < 5; i++)
                {
                    int index = z * 5 + i; var site = zone.sites[i];
                    _broken[index] = Art(site.broken, site.position, transform); _broken[index].name = site.name + " broken";
                    _restored[index] = Art(site.restored, site.position, transform); _restored[index].name = site.name + " restored";
                    _parts[index] = new GameObject[site.parts.Length];
                    for (int p = 0; p < site.parts.Length; p++) _parts[index][p] = Art(site.parts[p], site.position, transform);
                    // Art-only prefabs retain their origins; gameplay collision belongs to this wrapper.
                    var bounds = new Bounds(site.position, Vector3.zero);
                    foreach (var renderer in _restored[index].GetComponentsInChildren<Renderer>()) bounds.Encapsulate(renderer.bounds);
                    var obstacle = new GameObject(site.name + " footprint"); obstacle.transform.SetParent(transform, false);
                    obstacle.layer = LayerMask.NameToLayer("WorldObstacle");
                    var col = obstacle.AddComponent<BoxCollider>(); col.center = bounds.center; col.size = new Vector3(Mathf.Max(.4f, bounds.size.x), Mathf.Max(.6f, bounds.size.y), Mathf.Max(.4f, bounds.size.z));
                    Pad(site.name + " delivery pad", site.padPosition, _road);
                    _siteLabels[index] = Label(site.name + " recipe", site.padPosition + new Vector3(0, .12f, -.4f));
                    CreateSiteCoinPile(index, site.name, site.padPosition);
                }
            }
            float east = _balance.zones[1].center.x + 8.75f;
            // East edge of the last district; it becomes the Skyline Tower gate (see LandmarkSite).
            _eastEdge = new GameObject("East district edge"); _eastEdge.transform.SetParent(transform, false);
            Boundary(new Vector3(east, .65f, 0), new Vector3(.4f, 1.3f, 22)).transform.SetParent(_eastEdge.transform, true);
            for (int z = -10; z <= 10; z += 2) Fence(new Vector3(east, 0, z), 90, _eastEdge.transform);
            WorldDressing.GateBarrier(_eastEdge.transform, new Vector3(east, 0, 0));
            // Grounds, walks, pads, fences and gate dressing never move: static batches (site art animates, so it stays dynamic).
            foreach (var root in _barriers) foreach (var r in root.GetComponentsInChildren<MeshRenderer>(true)) _static.Add(r.gameObject);
            foreach (var r in _eastEdge.GetComponentsInChildren<MeshRenderer>(true)) if (r.enabled) _static.Add(r.gameObject);
            StaticBatchingUtility.Combine(_static.ToArray(), gameObject);
            Refresh(); Physics.SyncTransforms();
        }
        private GameObject Art(GameObject prefab, Vector3 position, Transform parent)
        {
            var go = Instantiate(prefab, parent); go.transform.position = position; return go;
        }
        private void Fence(Vector3 position, float yaw, Transform parent)
        {
            var go = Art(_balance.fence, position, parent); go.transform.rotation = Quaternion.Euler(0, yaw, 0);
            if (parent == transform) _static.Add(go);
        }
        private GameObject Box(string name, Vector3 position, Vector3 size, Material material, bool solid)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube); go.name = name; go.transform.SetParent(transform, false);
            go.transform.position = position; go.transform.localScale = size; go.GetComponent<Renderer>().sharedMaterial = material;
            go.GetComponent<Collider>().enabled = solid;
            if (solid) go.layer = LayerMask.NameToLayer("WorldObstacle");
            _static.Add(go);
            return go;
        }
        private GameObject _eastEdge;
        internal float EastEdgeX => _balance.zones[1].center.x + 8.75f;
        /// <summary>Opens the far east edge once the final landmark is unlocked.</summary>
        internal void SetEastEdgeOpen(bool open, float cameraMaxX)
        {
            if (_eastEdge != null && _eastEdge.activeSelf == open) _eastEdge.SetActive(!open);
            if (_camera != null) _camera.SetExpansionLimit(open ? cameraMaxX : _balance.zones[1].center.x + 5f);
        }
        private GameObject Boundary(Vector3 position, Vector3 size)
        {
            var go = Box("Zone boundary", position, size, _grass, true); go.layer = LayerMask.NameToLayer("WorldObstacle"); go.GetComponent<Renderer>().enabled = false;
            _static.Remove(go);
            return go;
        }
        private void Pad(string name, Vector3 position, Material material)
        {
            // Visual only (collider disabled): rounded bevelled pad slab.
            WorldDressing.Pad(Box(name, position + Vector3.up * .045f, new Vector3(2.6f, .09f, 2.6f), material, false), false);
        }
        private TextMesh Label(string name, Vector3 position)
        {
            var go = new GameObject(name); go.transform.SetParent(transform, false); go.transform.position = position;
            go.transform.rotation = Quaternion.Euler(90, 0, 0);
            var text = go.AddComponent<TextMesh>(); text.fontSize = 64; text.characterSize = .045f;
            text.anchor = TextAnchor.MiddleCenter; text.alignment = TextAlignment.Center; text.color = new Color(.08f, .2f, .24f); return text;
        }
        public void Refresh()
        {
            if (_owner == null) return;
            for (int z = 0; z < 2; z++)
            {
                bool unlocked = _owner.ZoneUnlocked(z); var zone = _balance.zones[z];
                _barriers[z].SetActive(!unlocked);
                _gateLabels[z].text = zone.name + "\n" + (unlocked ? "OPEN" : _owner.ZonePaid(z) + "/" + zone.unlockCost + " COINS - STOP TO PAY");
                for (int i = 0; i < 5; i++)
                {
                    int n = z * 5 + i; var s = zone.sites[i]; bool complete = _owner.ZoneSiteComplete(n);
                    int delivered = _owner.ZoneWood(n) + _owner.ZoneMetal(n);
                    _broken[n].SetActive(delivered == 0); _restored[n].SetActive(complete);
                    int count = delivered == 0 || complete ? 0 : Mathf.Max(1, Mathf.FloorToInt((float)delivered / (s.wood + s.metal) * _parts[n].Length));
                    for (int p = 0; p < _parts[n].Length; p++) _parts[n][p].SetActive(p < count);
                    // New build stages drop in with a bounce (never on the first build after load).
                    if (_refreshedOnce) for (int p = _partsShown[n]; p < count; p++) RestorationFx.DropIn(_parts[n][p], (p - _partsShown[n]) * .12f);
                    _partsShown[n] = count;
                    _siteLabels[n].text = s.name + (complete ? "\nRESTORED" : "\nWOOD " + _owner.ZoneWood(n) + "/" + s.wood + "  METAL " + _owner.ZoneMetal(n) + "/" + s.metal + "\n+" + s.reward + " COINS");
                    _siteLabels[n].color = unlocked && (i == 0 || _owner.ZoneSiteComplete(n - 1)) ? new Color(.08f, .2f, .24f) : new Color(.4f, .4f, .4f);
                }
            }
            _refreshedOnce = true;
        }
        private bool Near(Vector3 position) { var delta = _player.position - position; delta.y = 0; return delta.sqrMagnitude <= _balance.padRadius * _balance.padRadius; }
        private int FindTarget()
        {
            for (int z = 0; z < 2; z++)
            {
                if (!_owner.ZoneUnlocked(z)) { if (Near(_balance.zones[z].unlockPadPosition)) return z; continue; }
                for (int i = 0; i < 5; i++)
                {
                    int n = z * 5 + i;
                    if (_owner.ZoneSiteComplete(n)) continue;
                    if (Near(_balance.zones[z].sites[i].padPosition)) return n + 2;
                    break;
                }
            }
            return -1;
        }
        internal bool CanInteract(int target) => target >= 0 && target == _target && _blockedTarget != target && _still >= _balance.standStillSeconds;
        public void ReportSaveFailure() { _blockedTarget = _target; }
        private void Update()
        {
            if (_owner == null) return;
            int target = FindTarget();
            if (target != _target) { _target = target; _still = 0; _blockedTarget = -1; }
            bool stopped = _controller == null || Vector3.ProjectOnPlane(_controller.velocity, Vector3.up).sqrMagnitude < .0025f;
            if (target >= 0 && Time.timeScale > 0 && stopped && (_input == null || !_input.HasPointer)) _still += Time.deltaTime;
            else _still = 0;
            if (_owner.ZoneSaveReady && CanInteract(target) && Time.time >= _nextTick)
            {
                _nextTick = Time.time + _balance.transactionInterval;
                _owner.TryZoneTransaction(target);
            }
            int context = Context();
            if (context != _context) { _context = context; _owner.RefreshZoneHud(); }
            UpdateCoinPiles();
        }
        private int Context()
        {
            if (_target >= 0) return _target;
            return _player.position.x > 27 ? 101 : _player.position.x > 9 ? 100 : -1;
        }
        public bool RenderHud()
        {
            int context = Context(); if (context < 0 || _owner.Hud == null) return false;
            int z = context < 2 ? context : context < 100 ? (context - 2) / 5 : context - 100;
            int index = context >= 2 && context < 100 ? context - 2 : -1;
            if (context >= 100) for (int i = 0; i < 5; i++) if (!_owner.ZoneSiteComplete(z * 5 + i)) { index = z * 5 + i; break; }
            var zone = _balance.zones[z]; var inventory = _collector.Inventory;
            bool gate = context < 2 || index < 0;
            string title = index < 0 ? (_owner.ZoneUnlocked(z) ? "District restored!" : "Unlock district") : zone.sites[index % 5].name;
            string hint = _blockedTarget == _target && _target >= 0 ? "Save failed: leave pad to retry" : context < 2 ?
                ((z > 0 && !_owner.ZoneUnlocked(z - 1)) ? "Open Workshop Street first" : _owner.Coins == 0 ? "Restore sites to earn coins" : _owner.ZonePaid(z) + "/" + zone.unlockCost + " coins paid - stand still") : "Deliver to the marked site pad";
            var site = index >= 0 ? zone.sites[index % 5] : null;
            _owner.Hud.RenderZone(zone.name, title, hint, index >= 0 ? _owner.ZoneWood(index) : 0, site?.wood ?? 0,
                index >= 0 ? _owner.ZoneMetal(index) : 0, site?.metal ?? 0, inventory.Wood, inventory.Metal, inventory.Capacity, _owner.Coins, _owner.IsSaving, gate);
            return true;
        }

        private void CreateSiteCoinPile(int index, string siteName, Vector3 position)
        {
            var pile = new GameObject(siteName + " coin pile");
            pile.transform.SetParent(transform, false);
            pile.transform.position = position;

            var visual = new GameObject("Visual");
            visual.transform.SetParent(pile.transform, false);
            visual.transform.localPosition = Vector3.zero;

            var mat = _gold ?? Material(new Color(1f, .68f, .12f));
            var cylinder = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            cylinder.name = "CoinMesh";
            cylinder.transform.SetParent(visual.transform, false);
            cylinder.transform.localPosition = new Vector3(0f, 0.08f, 0f);
            cylinder.transform.localScale = new Vector3(0.8f, 0.08f, 0.8f);
            cylinder.GetComponent<Renderer>().sharedMaterial = mat;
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

            _coinPiles[index] = pile;
            _coinPileVisuals[index] = visual.transform;
            _coinPileLabels[index] = tm;
            pile.SetActive(false);
        }

        private readonly int[] _coinPileShown = { -1, -1, -1, -1, -1, -1, -1, -1, -1, -1 };
        private float _nextCoinPileRefresh;

        private void UpdateCoinPiles()
        {
            if (_owner == null) return;
            // Idle accrual touches disk periodically; five refreshes per second are plenty.
            if (Time.unscaledTime < _nextCoinPileRefresh) return;
            _nextCoinPileRefresh = Time.unscaledTime + .2f;
            var idle = _owner.IdleService;
            for (int n = 0; n < 10; n++)
            {
                if (_coinPiles[n] == null) continue;
                bool complete = _owner.ZoneSiteComplete(n);
                if (!complete || idle == null)
                {
                    if (_coinPiles[n].activeSelf) _coinPiles[n].SetActive(false);
                    continue;
                }

                int siteIndex = 3 + n;
                int coins = idle.GetSiteCoins(siteIndex);
                if (coins > 0)
                {
                    if (!_coinPiles[n].activeSelf) _coinPiles[n].SetActive(true);
                    float progress = idle.GetSiteProgress(siteIndex);
                    float s = Mathf.Lerp(0.5f, 1.3f, progress);
                    _coinPileVisuals[n].localScale = new Vector3(s, s, s);
                    if (_coinPileShown[n] != coins) { _coinPileShown[n] = coins; _coinPileLabels[n].text = "+" + coins; }

                    int z = n / 5;
                    int i = n % 5;
                    Vector3 padPos = _balance.zones[z].sites[i].padPosition;
                    if (Near(padPos))
                    {
                        int claimed = idle.ClaimSiteCoins(siteIndex);
                        if (claimed > 0)
                        {
                            _owner.AwardCoins(claimed);
                            _owner.AudioCoordinator?.OnDepositCommitted();
                            _owner.AudioCoordinator?.Haptics?.TriggerLightHaptic();
                            _owner.UI?.PlayCoinsFlyToHud(padPos, 5);
                            _coinPiles[n].SetActive(false);
                        }
                    }
                }
                else
                {
                    if (_coinPiles[n].activeSelf) _coinPiles[n].SetActive(false);
                }
            }
        }

        public GameObject GetRestoredSite(int site) => (site >= 0 && site < 10) ? _restored[site] : null;
        public GameObject GetCoinPile(int site) => (site >= 0 && site < 10) ? _coinPiles[site] : null;

        private void OnDestroy()
        {
            if (_oldEast != null) _oldEast.SetActive(true);
            foreach (var fence in _hiddenFences) if (fence != null) fence.SetActive(true);
            if (_camera != null) _camera.SetExpansionLimit(float.NegativeInfinity);
            if (_grass != null) Destroy(_grass); if (_road != null) Destroy(_road); if (_gold != null) Destroy(_gold);
        }
    }
}
