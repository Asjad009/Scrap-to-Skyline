using UnityEngine;

namespace Games.ScrapToSkyline.Gameplay
{
    /// <summary>Falls from above, squashes on landing, springs back; always restores the exact authored transform.</summary>
    public sealed class DropInMotion : MonoBehaviour
    {
        private const float Duration = .62f, Height = 1.6f;
        private Vector3 _home, _homeScale;
        private bool _captured;
        private float _t = -1f, _delay;

        public void Play(float delay)
        {
            if (!_captured) { _home = transform.localPosition; _homeScale = transform.localScale; _captured = true; }
            _t = 0f; _delay = delay; enabled = true; Apply(0f);
        }

        private void Update()
        {
            if (_t < 0f) return;
            if (_delay > 0f) { _delay -= Time.deltaTime; return; }
            _t += Time.deltaTime / Duration;
            if (_t >= 1f) { Restore(); return; }
            Apply(_t);
        }

        private void Apply(float t)
        {
            float y, squash;
            if (t < .45f) { float k = t / .45f; y = Height * (1f - k * k); squash = 0f; }
            else
            {
                float k = (t - .45f) / .55f;
                y = Mathf.Max(0f, Mathf.Sin(k * Mathf.PI * 2f)) * Height * .1f * (1f - k);
                squash = Mathf.Exp(-k * 5f) * Mathf.Cos(k * 14f) * .18f;
            }
            transform.localPosition = _home + Vector3.up * y;
            transform.localScale = Vector3.Scale(_homeScale, new Vector3(1f + squash * .6f, 1f - squash, 1f + squash * .6f));
        }

        private void Restore()
        {
            _t = -1f;
            if (!_captured) return;
            transform.localPosition = _home; transform.localScale = _homeScale;
        }

        private void OnDisable() => Restore();
    }
}
