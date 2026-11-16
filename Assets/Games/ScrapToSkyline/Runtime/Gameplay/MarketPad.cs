using System;
using UnityEngine;

namespace Games.ScrapToSkyline.Gameplay
{
    /// <summary>
    /// A district Scrap Market: sells carried scrap one item at a time while the player stands on it.
    /// Shown only once its district is open, so selling never needs a long walk back to the yard.
    /// </summary>
    public sealed class MarketPad : MonoBehaviour
    {
        private BenchObjective _owner;
        private Transform _player;
        private Func<bool> _isOpen;
        private TextMesh _sign;
        private GameObject _visual;
        private int _shownPrice = -1;
        private Material _material;
        private const float Radius = 1.3f;

        internal static MarketPad Create(BenchObjective owner, Transform player, Vector3 position, Func<bool> isOpen, Transform parent)
        {
            var root = new GameObject("Scrap market pad");
            root.transform.SetParent(parent, false);
            root.transform.position = position;
            var pad = root.AddComponent<MarketPad>();
            pad._owner = owner; pad._player = player; pad._isOpen = isOpen;
            pad._visual = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            pad._visual.name = "Market pad visual";
            Destroy(pad._visual.GetComponent<Collider>());
            pad._visual.transform.SetParent(root.transform, false);
            pad._visual.transform.localPosition = Vector3.up * .03f;
            pad._visual.transform.localScale = new Vector3(Radius * 2f, .025f, Radius * 2f);
            pad._material = new Material(Shader.Find("Universal Render Pipeline/Lit")) { color = new Color(.25f, .78f, .55f) };
            pad._visual.GetComponent<Renderer>().sharedMaterial = pad._material;
            WorldDressing.Pad(pad._visual, true);
            var sign = new GameObject("Market sign"); sign.transform.SetParent(root.transform, false);
            sign.transform.localPosition = new Vector3(0f, .1f, 0f); sign.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
            pad._sign = sign.AddComponent<TextMesh>();
            pad._sign.fontSize = 56; pad._sign.characterSize = .04f; pad._sign.anchor = TextAnchor.MiddleCenter; pad._sign.alignment = TextAlignment.Center;
            pad._sign.color = new Color(.05f, .2f, .15f);
            return pad;
        }

        private void Update()
        {
            if (_owner == null || _player == null) return;
            bool open = _isOpen == null || _isOpen();
            if (_visual.activeSelf != open) { _visual.SetActive(open); _sign.gameObject.SetActive(open); }
            if (!open) return;
            int price = _owner.MarketPrice;
            if (price != _shownPrice) { _shownPrice = price; _sign.text = "SELL SCRAP\n+" + price + " / ITEM"; }
            var d = _player.position - transform.position; d.y = 0f;
            if (d.sqrMagnitude <= Radius * Radius) _owner.TrySellOne();
        }

        private void OnDestroy() { if (_material != null) Destroy(_material); }
    }
}
