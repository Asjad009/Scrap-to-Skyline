using Studio.Runtime.Collection;
using UnityEngine;

namespace Games.ScrapToSkyline.Gameplay
{
    public sealed class ReturnPad : MonoBehaviour
    {
        [SerializeField] private CollectService _collector;
        [SerializeField] private float _radius = 1.4f;
        [SerializeField] private Transform _player;
        private bool _inside;

        public void Configure(CollectService collector, Transform player)
        {
            _collector = collector;
            _player = player;
        }

        private void BuildSign()
        {
            var go = new GameObject("Scrap market sign");
            go.transform.SetParent(transform.parent, false);
            go.transform.position = transform.position + new Vector3(0f, .12f, 1.7f);
            go.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
            _sign = go.AddComponent<TextMesh>();
            _sign.fontSize = 64; _sign.characterSize = .045f; _sign.anchor = TextAnchor.MiddleCenter; _sign.alignment = TextAlignment.Center;
            _sign.color = new Color(.08f, .2f, .24f);
            var renderer = GetComponent<Renderer>();
            if (renderer != null) renderer.material.color = new Color(.25f, .78f, .55f);
        }

        public bool TryReturn()
        {
            if (_collector == null || _collector.CargoLocked || _collector.Inventory.Total == 0)
                return false;
            _collector.Inventory.ReturnAll();
            return true;
        }

        private BenchObjective _market;
        private bool _searched;
        private TextMesh _sign;
        private int _shownPrice = -1;

        /// <summary>
        /// With a BenchObjective present this pad is the Scrap Market: it buys carried scrap one item at
        /// a time (a never-ending income source). Without one it keeps the old free-return behaviour.
        /// </summary>
        private void Update()
        {
            if (_collector == null || _player == null)
                return;
            if (!_searched) { _searched = true; _market = FindAnyObjectByType<BenchObjective>(); if (_market != null) BuildSign(); }
            bool inside = Vector3.Distance(_player.position, transform.position) <= _radius;
            if (_market != null && _market.isActiveAndEnabled)
            {
                int price = _market.MarketPrice;
                if (_sign != null && price != _shownPrice)
                {
                    _shownPrice = price;
                    _sign.text = "SCRAP MARKET\n" + price + " COIN" + (price == 1 ? "" : "S") + " / ITEM";
                }
                if (inside) _market.TrySellOne();
                _inside = inside;
                return;
            }
            if (inside && _collector.CargoLocked)
                return;
            if (inside && !_inside && TryReturn())
            {
                Debug.Log("STS_RETURN_COMPLETE: held material returned without charge.", this);
            }
            _inside = inside;
        }
    }
}
