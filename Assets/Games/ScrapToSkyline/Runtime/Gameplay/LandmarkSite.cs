using Studio.Core.Inventory;
using Studio.Runtime.Collection;
using Studio.Runtime.Input;
using UnityEngine;

namespace Games.ScrapToSkyline.Gameplay
{
    /// <summary>
    /// The final landmark district east of Riverside Park: a coin-funded gate, its own supplies and a
    /// tower that grows floor by floor. Layout and all numbers come from <see cref="ProgressionBalance"/>.
    /// </summary>
    public sealed class LandmarkSite : MonoBehaviour
    {
        private BenchObjective _owner;
        private Transform _player;
        private ProgressionBalance _balance;
        private ZoneExpansionBalance _zones;
        private CharacterController _controller;
        private PointerInputAdapter _input;
        private Material _grass, _road, _gold, _stone, _glass, _accent, _scaffold;
        private GameObject[] _floors;
        private GameObject _scaffoldFrame, _spire, _supplies;
        private Transform _towerRoot;
        private TextMesh _gateLabel, _padLabel;
        private float _still, _nextTick, _punch;
        private int _floorsShown = -1;
        private readonly System.Collections.Generic.List<GameObject> _static = new System.Collections.Generic.List<GameObject>();

        internal static LandmarkSite Create(BenchObjective owner, Transform player, ProgressionBalance balance, HelperBalance helpers)
        {
            var root = new GameObject("Skyline Tower landmark");
            var site = root.AddComponent<LandmarkSite>();
            site._owner = owner; site._player = player; site._balance = balance; site._zones = owner.ZoneBalance;
            site._controller = player.GetComponent<CharacterController>();
            site._input = FindAnyObjectByType<PointerInputAdapter>();
            site.Build(helpers);
            return site;
        }

        private static Material Mat(Color c) => new Material(Shader.Find("Universal Render Pipeline/Lit")) { color = c, enableInstancing = true };

        private void Build(HelperBalance helpers)
        {
            _grass = Mat(new Color(.36f, .67f, .28f)); _road = Mat(new Color(.97f, .93f, .83f)); _gold = Mat(new Color(1f, .68f, .12f));
            _stone = Mat(new Color(.82f, .80f, .74f)); _glass = Mat(new Color(.36f, .74f, .92f)); _accent = Mat(new Color(.10f, .65f, .60f));
            _scaffold = Mat(new Color(.95f, .62f, .18f));
            Vector3 c = _balance.landmarkCenter;
            WorldDressing.Ground(Box("Landmark ground", c + Vector3.down * .08f, new Vector3(18, .1f, 22), _grass, true), false);
            WorldDressing.Ground(Box("Landmark main walk", c + Vector3.down * .015f, new Vector3(18, .03f, 4), _road, false), true);
            WorldDressing.Ground(Box("Landmark plaza", c + new Vector3(0, -.012f, 1.5f), new Vector3(9, .03f, 9), _road, false), true);
            Wall(c + new Vector3(0, .65f, 10.75f), new Vector3(18, 1.3f, .4f));
            Wall(c + new Vector3(0, .65f, -10.75f), new Vector3(18, 1.3f, .4f));
            Wall(c + new Vector3(8.75f, .65f, 0), new Vector3(.4f, 1.3f, 22));
            if (_zones != null && _zones.fence != null)
            {
                for (int x = -8; x <= 8; x += 2) { Fence(c + new Vector3(x, 0, 10.5f), 0); Fence(c + new Vector3(x, 0, -10.5f), 0); }
                for (int z = -10; z <= 10; z += 2) Fence(c + new Vector3(8.75f, 0, z), 90);
            }

            // Tower: one floor per stage, plus scaffold for the active floor and a spire at the end.
            _towerRoot = new GameObject("Skyline Tower").transform;
            _towerRoot.SetParent(transform, false); _towerRoot.position = c + new Vector3(0, 0, 3.2f);
            var footprint = new GameObject("Skyline Tower footprint"); footprint.transform.SetParent(transform, false);
            footprint.layer = LayerMask.NameToLayer("WorldObstacle");
            var col = footprint.AddComponent<BoxCollider>(); col.center = _towerRoot.position + Vector3.up * 2f; col.size = new Vector3(4.4f, 4f, 4.4f);
            int n = _balance.landmarkStages.Length;
            _floors = new GameObject[n];
            Box("Tower base", _towerRoot.position + Vector3.up * .15f, new Vector3(4.6f, .3f, 4.6f), _stone, false).transform.SetParent(_towerRoot, true);
            for (int i = 0; i < n; i++)
            {
                float w = Mathf.Lerp(4f, 2.6f, i / Mathf.Max(1f, n - 1f));
                var floor = new GameObject("Floor " + (i + 1)); floor.transform.SetParent(_towerRoot, false);
                floor.transform.localPosition = new Vector3(0, .3f + i * 1.25f, 0);
                Child(floor.transform, new Vector3(0, .6f, 0), new Vector3(w, 1.15f, w), _stone);
                Child(floor.transform, new Vector3(0, .62f, -w * .5f - .01f), new Vector3(w * .78f, .6f, .05f), _glass);
                Child(floor.transform, new Vector3(-w * .5f - .01f, .62f, 0), new Vector3(.05f, .6f, w * .78f), _glass);
                Child(floor.transform, new Vector3(w * .5f + .01f, .62f, 0), new Vector3(.05f, .6f, w * .78f), _glass);
                Child(floor.transform, new Vector3(0, 1.2f, 0), new Vector3(w + .2f, .1f, w + .2f), _accent);
                _floors[i] = floor;
            }
            _scaffoldFrame = new GameObject("Scaffold"); _scaffoldFrame.transform.SetParent(_towerRoot, false);
            for (int sx = -1; sx <= 1; sx += 2)
                for (int sz = -1; sz <= 1; sz += 2)
                    Child(_scaffoldFrame.transform, new Vector3(sx * 2.1f, .65f, sz * 2.1f), new Vector3(.12f, 1.3f, .12f), _scaffold);
            Child(_scaffoldFrame.transform, new Vector3(0, 1.3f, -2.1f), new Vector3(4.3f, .1f, .12f), _scaffold);
            Child(_scaffoldFrame.transform, new Vector3(0, 1.3f, 2.1f), new Vector3(4.3f, .1f, .12f), _scaffold);
            _spire = new GameObject("Spire"); _spire.transform.SetParent(_towerRoot, false);
            _spire.transform.localPosition = new Vector3(0, .3f + n * 1.25f, 0);
            Child(_spire.transform, new Vector3(0, .5f, 0), new Vector3(1.2f, 1f, 1.2f), _accent);
            Child(_spire.transform, new Vector3(0, 1.6f, 0), new Vector3(.25f, 1.6f, .25f), _gold);

            Pad("Landmark unlock pad", _balance.landmarkUnlockPadPosition, _gold);
            _gateLabel = Label("Landmark gate sign", _balance.landmarkUnlockPadPosition + new Vector3(0, .12f, -.5f));
            Pad("Landmark delivery pad", _balance.landmarkPadPosition, _road);
            _padLabel = Label("Landmark recipe", _balance.landmarkPadPosition + new Vector3(0, .12f, -.5f));

            _supplies = new GameObject("Landmark supplies"); _supplies.transform.SetParent(transform, false);
            if (helpers != null)
                for (int kind = 0; kind < 2; kind++)
                {
                    var source = new GameObject(kind == 0 ? "Landmark wood supply" : "Landmark metal supply");
                    source.transform.SetParent(_supplies.transform, false);
                    source.transform.position = c + new Vector3(kind == 0 ? -5.5f : 5.5f, 0, -1f);
                    var supply = source.AddComponent<SupplyZone>();
                    supply.Configure(kind == 0 ? MaterialType.Wood : MaterialType.Metal, 10, 1f, kind == 0 ? helpers.woodPrefab : helpers.metalPrefab);
                }
            _supplies.SetActive(false);
            StaticBatchingUtility.Combine(_static.ToArray(), gameObject);
            Refresh();
        }

        public void Refresh()
        {
            if (_owner == null || _balance == null) return;
            bool open = _owner.LandmarkUnlocked;
            _owner.Zones?.SetEastEdgeOpen(open, _balance.landmarkCenter.x + 5f);
            if (_supplies.activeSelf != open) _supplies.SetActive(open);
            int stage = _owner.LandmarkStage, n = _floors.Length;
            for (int i = 0; i < n; i++) _floors[i].SetActive(i < stage);
            if (_floorsShown >= 0) for (int i = _floorsShown; i < stage && i < n; i++) RestorationFx.DropIn(_floors[i], (i - _floorsShown) * .15f);
            _floorsShown = stage;
            bool building = open && stage < n;
            _scaffoldFrame.SetActive(building);
            if (building) _scaffoldFrame.transform.localPosition = new Vector3(0, .3f + stage * 1.25f, 0);
            _spire.SetActive(stage >= n);

            if (!_owner.AllZoneSitesComplete) _gateLabel.text = _balance.landmarkName.ToUpperInvariant() + "\nRESTORE RIVERSIDE PARK FIRST";
            else _gateLabel.text = _balance.landmarkName.ToUpperInvariant() + "\n" + (open ? "OPEN" : _owner.LandmarkPaid + "/" + _balance.landmarkUnlockCost + " COINS - STOP TO PAY");
            if (stage >= n) _padLabel.text = _balance.landmarkName.ToUpperInvariant() + "\nCOMPLETE!";
            else
            {
                var s = _balance.landmarkStages[stage];
                _padLabel.text = "FLOOR " + (stage + 1) + "/" + n + "\nWOOD " + _owner.LandmarkWood + "/" + s.wood + "  METAL " + _owner.LandmarkMetal + "/" + s.metal + "\n+" + s.reward + " COINS";
            }
        }

        private void Update()
        {
            if (_owner == null || _player == null) return;
            if (_punch > 0f)
            {
                _punch = Mathf.Max(0f, _punch - Time.deltaTime * 3f);
                float k = 1f + Mathf.Sin(_punch * Mathf.PI) * .08f;
                _towerRoot.localScale = new Vector3(k, 1f + (k - 1f) * 1.5f, k);
            }
            bool gate = Near(_balance.landmarkUnlockPadPosition) && !_owner.LandmarkUnlocked;
            bool pad = Near(_balance.landmarkPadPosition) && _owner.LandmarkUnlocked && !_owner.LandmarkComplete;
            bool stopped = _controller == null || Vector3.ProjectOnPlane(_controller.velocity, Vector3.up).sqrMagnitude < .0025f;
            if ((!gate && !pad) || (_input != null && _input.HasPointer && !stopped)) { _still = 0f; return; }
            _still += Time.deltaTime;
            float hold = _zones != null ? _zones.standStillSeconds : .3f;
            float interval = _zones != null ? _zones.transactionInterval : .12f;
            if (_still < hold || Time.time < _nextTick) return;
            if (_owner.TryLandmarkTransaction(gate)) _nextTick = Time.time + interval;
        }

        internal void PlayDelivery(Vector3 from) { _punch = Mathf.Max(_punch, .35f); Refresh(); }
        internal void PlayStageComplete() { _punch = 1f; Refresh(); }

        private bool Near(Vector3 p)
        {
            var d = _player.position - p; d.y = 0;
            float r = _zones != null ? _zones.padRadius : 1.4f;
            return d.sqrMagnitude <= r * r;
        }

        private GameObject Box(string name, Vector3 position, Vector3 size, Material material, bool solid)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube); go.name = name; go.transform.SetParent(transform, false);
            go.transform.position = position; go.transform.localScale = size; go.GetComponent<Renderer>().sharedMaterial = material;
            var collider = go.GetComponent<Collider>(); collider.enabled = solid;
            if (solid) go.layer = LayerMask.NameToLayer("WorldObstacle");
            if (!name.StartsWith("Tower")) _static.Add(go);
            return go;
        }

        private void Child(Transform parent, Vector3 local, Vector3 size, Material material)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube); Destroy(go.GetComponent<Collider>());
            go.transform.SetParent(parent, false); go.transform.localPosition = local; go.transform.localScale = size;
            go.GetComponent<Renderer>().sharedMaterial = material;
        }

        private void Wall(Vector3 position, Vector3 size) { var go = Box("Landmark boundary", position, size, _grass, true); go.GetComponent<Renderer>().enabled = false; _static.Remove(go); }
        private void Pad(string name, Vector3 position, Material material) { WorldDressing.Pad(Box(name, position + Vector3.up * .045f, new Vector3(2.6f, .09f, 2.6f), material, false), false); }
        private void Fence(Vector3 position, float yaw)
        {
            var go = Instantiate(_zones.fence, transform); go.transform.position = position; go.transform.rotation = Quaternion.Euler(0, yaw, 0);
            _static.Add(go);
        }

        private TextMesh Label(string name, Vector3 position)
        {
            var go = new GameObject(name); go.transform.SetParent(transform, false); go.transform.position = position;
            go.transform.rotation = Quaternion.Euler(90, 0, 0);
            var text = go.AddComponent<TextMesh>(); text.fontSize = 64; text.characterSize = .045f;
            text.anchor = TextAnchor.MiddleCenter; text.alignment = TextAlignment.Center; text.color = new Color(.08f, .2f, .24f); return text;
        }

        private void OnDestroy()
        {
            foreach (var m in new[] { _grass, _road, _gold, _stone, _glass, _accent, _scaffold }) if (m != null) Destroy(m);
        }
    }
}
