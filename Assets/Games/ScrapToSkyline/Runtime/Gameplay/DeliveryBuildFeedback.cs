using Studio.Core.Inventory;
using Games.ScrapToSkyline.Haptics;
using UnityEngine;
using UnityEngine.Rendering;

namespace Games.ScrapToSkyline.Gameplay
{
    // Presentation only: this component never mutates inventory, progress or saves.
    public sealed class DeliveryBuildFeedback : MonoBehaviour
    {
        private const int Segments = 48;
        private readonly Color[] _colors = { new Color(1f, .63f, .18f), new Color(.12f, .85f, 1f), new Color(.25f, 1f, .55f) };
        private readonly string[] _names = { "BENCH", "AWNING", "PAVILION" };
        private readonly GameObject[] _rings = new GameObject[3];
        private readonly LineRenderer[] _fills = new LineRenderer[3];
        private readonly Vector3[][] _circles = new Vector3[3][];
        private readonly Transform[][] _parts = new Transform[3][];
        private readonly Vector3[][] _positions = new Vector3[3][];
        private readonly bool[][] _movable = new bool[3][];
        private readonly Vector3[][] _scales = new Vector3[3][];
        private Transform[] _pads;
        private Transform[] _structures;
        private Transform _player;
        private TextMesh _caption;
        private Camera _camera;
        private int _animated = -1;
        private float _animationTime;
        private float _captionTime;
        private Vector3 _captionStart;
        private int _captionJob = -1;
        private MaterialType _captionMaterial;
        private int _amount;
        private bool _completionCaption;

        // --- Audio & Haptics ---
        private AudioSource _audioSource;
        private AudioClip _tickClip;
        private bool _sfxEnabled = true;
        private float _sfxVolume = 1f;
        private float _tickVolume = 0.40f;

        // --- Delivery Part Pool (24 items) ---
        private const int PartPoolSize = 24;
        private struct DeliveryFlight
        {
            public GameObject GameObject;
            public Transform Transform;
            public Vector3 StartPos;
            public Vector3 TargetPos;
            public float LaunchTime;
            public float Duration;
            public float ArcHeight;
            public MaterialType Material;
            public bool Active;
        }
        private readonly DeliveryFlight[] _partFlights = new DeliveryFlight[PartPoolSize];
        private Transform _partPoolRoot;
        private bool _partPoolInitialized;

        // --- Site Completion Particle Burst Pool (6 systems) ---
        private const int BurstPoolSize = 6;
        private ParticleSystem[] _burstPool;
        private Transform _burstPoolRoot;
        private bool _burstPoolInitialized;

        // --- Structure Bounces ---
        private struct StructureBounce
        {
            public Transform Transform;
            public Vector3 BaseScale;
            public float Timer;
            public float Duration;
            public bool Active;
        }
        private const int MaxBounces = 6;
        private readonly StructureBounce[] _bounces = new StructureBounce[MaxBounces];

        public bool ReducedEffects { get; set; }
        public int VisibleJob { get; private set; } = -1;
        public float DwellFill { get; private set; }
        public int ConfirmedCueCount { get; private set; }
        public bool IsAnimating => _animated >= 0;
        public string Caption => _caption != null ? _caption.text : string.Empty;

        public void Configure(Transform[] pads, Transform[] structures, Material material, Transform player = null)
        {
            _pads = pads;
            _structures = structures;
            _player = player;
            _camera = Camera.main;
            EnsureAudio();
            EnsurePartPool(material);
            EnsureBurstPool(material);

            for (int j = 0; j < 3; j++)
            {
                _rings[j] = new GameObject(_names[j] + " delivery progress");
                _rings[j].transform.SetParent(transform, false);
                _circles[j] = new Vector3[Segments + 1];
                for (int i = 0; i <= Segments; i++)
                {
                    float angle = i * Mathf.PI * 2f / Segments;
                    _circles[j][i] = pads[j].position + new Vector3(Mathf.Cos(angle) * 1.4f, .095f, Mathf.Sin(angle) * 1.4f);
                }
                var track = Line("Range", _rings[j].transform, material, new Color(.21f, .28f, .30f), .075f);
                track.positionCount = Segments + 1;
                track.SetPositions(_circles[j]);
                _fills[j] = Line("Dwell", _rings[j].transform, material, _colors[j], .10f);
                _fills[j].enabled = false;
                _rings[j].SetActive(false);
                var renderers = structures[j].GetComponentsInChildren<MeshRenderer>(true);
                _parts[j] = new Transform[renderers.Length];
                _movable[j] = new bool[renderers.Length];
                _positions[j] = new Vector3[renderers.Length];
                _scales[j] = new Vector3[renderers.Length];
                for (int i = 0; i < renderers.Length; i++)
                {
                    var part = renderers[i].transform;
                    _parts[j][i] = part;
                    var collider = part.GetComponent<Collider>();
                    _movable[j][i] = collider == null || !collider.enabled;
                    _positions[j][i] = part.localPosition;
                    _scales[j][i] = part.localScale;
                }
            }
            var label = new GameObject("Confirmed delivery cue", typeof(TextMesh));
            label.transform.SetParent(transform, false);
            _caption = label.GetComponent<TextMesh>();
            _caption.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            label.GetComponent<MeshRenderer>().sharedMaterial = _caption.font.material;
            _caption.fontSize = 48;
            _caption.characterSize = .07f;
            _caption.anchor = TextAnchor.MiddleCenter;
            _caption.alignment = TextAlignment.Center;
            label.SetActive(false);
        }

        public void ApplySettings(bool sfxEnabled, float sfxVolume = 1f)
        {
            _sfxEnabled = sfxEnabled;
            _sfxVolume = Mathf.Clamp01(sfxVolume);
            if (_audioSource != null)
            {
                _audioSource.mute = !_sfxEnabled;
                _audioSource.volume = _tickVolume * _sfxVolume;
            }
        }

        public void SetPlayer(Transform player) => _player = player;

        public void SetDelivery(int job, bool onPad, bool eligible, float dwell, bool saving, bool paused)
        {
            VisibleJob = paused ? -1 : job;
            DwellFill = job >= 0 && !paused && (saving || (onPad && eligible)) ? (saving ? 1f : Mathf.Clamp01(dwell)) : 0f;
            for (int j = 0; j < 3; j++)
            {
                if (_rings[j] == null) continue;
                _rings[j].SetActive(j == VisibleJob);
                if (j != VisibleJob) continue;
                var line = _fills[j];
                line.enabled = DwellFill > .001f;
                int count = Mathf.Clamp(Mathf.CeilToInt(DwellFill * Segments) + 1, 2, Segments + 1);
                line.positionCount = count;
                for (int i = 0; i < count; i++) line.SetPosition(i, _circles[j][i]);
            }
        }

        public void ConfirmDelivery(int job, MaterialType material, int amount)
        {
            if (_pads == null || job < 0 || job > 2 || amount <= 0) return;
            ConfirmedCueCount++;
            _amount = _captionTime > 0f && _captionJob == job && _captionMaterial == material && !_completionCaption ? _amount + amount : amount;
            _captionJob = job;
            _captionMaterial = material;
            _completionCaption = false;
            ShowCaption(job, "+" + _amount + (material == MaterialType.Wood ? " WOOD" : " METAL"));

            Vector3 fromPos = _player != null ? _player.position : (_pads[job].position + Vector3.back * 2f);
            Vector3 toPos = _pads[job].position + Vector3.up * 0.4f;
            FlyDeliveryParts(fromPos, toPos, material, amount);
        }

        public void FlyDeliveryParts(Vector3 fromPos, Vector3 toPos, MaterialType material, int count)
        {
            EnsurePartPool(null);
            var feel = GameFeelSettings.Default;
            float stagger = feel != null ? feel.deliveryStaggerDelay : 0.05f;
            float duration = feel != null ? feel.deliveryFlightDuration : 0.28f;
            float height = feel != null ? feel.deliveryArcHeight : 1.35f;

            int scheduled = 0;
            for (int i = 0; i < PartPoolSize && scheduled < count; i++)
            {
                if (!_partFlights[i].Active)
                {
                    _partFlights[i].Active = true;
                    _partFlights[i].StartPos = fromPos;
                    _partFlights[i].TargetPos = toPos;
                    _partFlights[i].LaunchTime = Time.time + scheduled * stagger;
                    _partFlights[i].Duration = duration;
                    _partFlights[i].ArcHeight = height;
                    _partFlights[i].Material = material;
                    _partFlights[i].Transform.position = fromPos;

                    var renderer = _partFlights[i].GameObject.GetComponent<MeshRenderer>();
                    if (renderer != null)
                    {
                        var prop = new MaterialPropertyBlock();
                        Color c = material == MaterialType.Wood ? new Color(0.72f, 0.40f, 0.16f) : new Color(0.25f, 0.85f, 1f);
                        prop.SetColor("_BaseColor", c);
                        prop.SetColor("_Color", c);
                        renderer.SetPropertyBlock(prop);
                    }

                    scheduled++;
                }
            }
        }

        public void Complete(int job)
        {
            if (_pads == null || job < 0 || job > 2) return;
            RestoreParts();
            _completionCaption = true;
            ShowCaption(job, _names[job] + " BUILT!");

            // Site completion feel: bounce + particle burst + medium haptic
            var structure = _structures != null && job < _structures.Length ? _structures[job] : null;
            PlaySiteCompleteFeedback(_pads[job].position, structure != null ? structure.gameObject : null);

            if (ReducedEffects) return;
            _animated = job;
            _animationTime = 0f;
        }

        public void PlaySiteCompleteFeedback(Vector3 sitePosition, GameObject structureObj = null)
        {
            WorkerLife.CelebratePlayer();
            WorldFx.Confetti(sitePosition);
            RestorationFx.Shine(structureObj);
            SpawnBurst(sitePosition + Vector3.up * 0.5f);
            HapticsController.Instance?.TriggerMediumHaptic();

            if (structureObj != null)
            {
                for (int i = 0; i < MaxBounces; i++)
                {
                    if (!_bounces[i].Active)
                    {
                        _bounces[i].Active = true;
                        _bounces[i].Transform = structureObj.transform;
                        _bounces[i].BaseScale = structureObj.transform.localScale;
                        _bounces[i].Timer = 0.35f;
                        _bounces[i].Duration = 0.35f;
                        break;
                    }
                }
            }
        }

        private void SpawnBurst(Vector3 position)
        {
            EnsureBurstPool(null);
            if (_burstPool == null) return;
            for (int i = 0; i < BurstPoolSize; i++)
            {
                if (_burstPool[i] != null && !_burstPool[i].gameObject.activeSelf)
                {
                    _burstPool[i].transform.position = position;
                    _burstPool[i].gameObject.SetActive(true);
                    _burstPool[i].Play();
                    return;
                }
            }
        }

        private void ShowCaption(int job, string text)
        {
            _caption.text = text;
            _caption.color = _colors[job];
            _captionStart = _pads[job].position + Vector3.up * 1.3f;
            _captionTime = _completionCaption ? 1.1f : .55f;
            _caption.transform.position = _captionStart;
            _caption.gameObject.SetActive(true);
        }

        private void Update()
        {
            if (Time.timeScale == 0f) return;

            // Caption animation
            if (_captionTime > 0f)
            {
                _captionTime = Mathf.Max(0f, _captionTime - Time.deltaTime);
                _caption.transform.position = _captionStart + (ReducedEffects ? Vector3.zero : Vector3.up * (.55f - Mathf.Min(.55f, _captionTime)) * .6f);
                if (_camera != null) _caption.transform.rotation = _camera.transform.rotation;
                _caption.gameObject.SetActive(_captionTime > 0f);
            }

            // Flying delivery parts
            if (_partPoolInitialized)
            {
                float now = Time.time;
                for (int i = 0; i < PartPoolSize; i++)
                {
                    if (!_partFlights[i].Active) continue;

                    if (now < _partFlights[i].LaunchTime)
                    {
                        if (_partFlights[i].GameObject.activeSelf)
                            _partFlights[i].GameObject.SetActive(false);
                        continue;
                    }

                    if (!_partFlights[i].GameObject.activeSelf)
                    {
                        _partFlights[i].GameObject.SetActive(true);
                    }

                    float elapsed = now - _partFlights[i].LaunchTime;
                    float t = Mathf.Clamp01(elapsed / _partFlights[i].Duration);

                    Vector3 pos = Vector3.Lerp(_partFlights[i].StartPos, _partFlights[i].TargetPos, t);
                    pos.y += Mathf.Sin(t * Mathf.PI) * _partFlights[i].ArcHeight;
                    _partFlights[i].Transform.position = pos;
                    _partFlights[i].Transform.Rotate(Vector3.up + Vector3.right, 400f * Time.deltaTime);

                    if (t >= 1f)
                    {
                        _partFlights[i].Active = false;
                        _partFlights[i].GameObject.SetActive(false);
                        PlayTick(_partFlights[i].Material);
                    }
                }
            }

            // Burst system cleanup
            if (_burstPool != null)
            {
                for (int i = 0; i < BurstPoolSize; i++)
                {
                    if (_burstPool[i] != null && _burstPool[i].gameObject.activeSelf && !_burstPool[i].IsAlive(true))
                    {
                        _burstPool[i].gameObject.SetActive(false);
                    }
                }
            }

            // Structure bounces
            for (int i = 0; i < MaxBounces; i++)
            {
                if (!_bounces[i].Active || _bounces[i].Transform == null) continue;
                _bounces[i].Timer -= Time.deltaTime;
                float t = Mathf.Clamp01(1f - (_bounces[i].Timer / _bounces[i].Duration));
                float punch = 1f + Mathf.Sin(t * Mathf.PI) * (1f - t) * 0.20f;
                _bounces[i].Transform.localScale = _bounces[i].BaseScale * punch;
                if (t >= 1f)
                {
                    _bounces[i].Transform.localScale = _bounces[i].BaseScale;
                    _bounces[i].Active = false;
                }
            }

            // Revealing parts animation for yard structures
            if (_animated < 0) return;
            if (ReducedEffects) { RestoreParts(); return; }
            _animationTime += Time.deltaTime;
            int job = _animated;
            bool finished = true;
            for (int i = 0; i < _parts[job].Length; i++)
            {
                float t = Mathf.Clamp01((_animationTime - i * .014f) / .42f);
                finished &= t >= 1f;
                var part = _parts[job][i];
                if (!_movable[job][i]) continue;
                float eased = 1f - Mathf.Pow(1f - t, 3f);
                part.localPosition = _positions[job][i] - Vector3.up * (.28f * (1f - eased));
                part.localScale = _scales[job][i] * (1f - .10f * (1f - t) + .10f * Mathf.Sin(t * Mathf.PI));
            }
            if (finished) RestoreParts();
        }

        private float _lastTickTime = -10f;
        private int _tickStreak;

        private void PlayTick(MaterialType material)
        {
            if (!_sfxEnabled) return;
            EnsureAudio();
            if (_audioSource != null && _tickClip != null)
            {
                // Consecutive deliveries climb in pitch so a full unload sounds like a rising scale.
                _tickStreak = Time.unscaledTime - _lastTickTime < .7f ? Mathf.Min(_tickStreak + 1, 14) : 0;
                _lastTickTime = Time.unscaledTime;
                _audioSource.pitch = 1f + _tickStreak * .045f + (material == MaterialType.Metal ? .08f : 0f);
                _audioSource.PlayOneShot(_tickClip, _tickVolume * _sfxVolume);
            }
        }

        private void EnsureAudio()
        {
            if (_audioSource == null)
            {
                _audioSource = GetComponent<AudioSource>();
                if (_audioSource == null)
                    _audioSource = gameObject.AddComponent<AudioSource>();
                _audioSource.playOnAwake = false;
                _audioSource.loop = false;
                _audioSource.spatialBlend = 0f;
                _audioSource.volume = _tickVolume * _sfxVolume;
                _audioSource.mute = !_sfxEnabled;
            }

            _tickClip ??= CreateTone("DeliveryTick", 1020f, 0.035f);
        }

        private void EnsurePartPool(Material material)
        {
            if (_partPoolInitialized) return;
            _partPoolInitialized = true;
            var poolObj = new GameObject("DeliveryPartPool");
            _partPoolRoot = poolObj.transform;
            _partPoolRoot.SetParent(transform, false);

            for (int i = 0; i < PartPoolSize; i++)
            {
                var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
                go.name = "DeliveryPart_" + i;
                go.transform.SetParent(_partPoolRoot, false);
                var col = go.GetComponent<Collider>();
                if (col != null)
                {
                    if (Application.isPlaying) Destroy(col);
                    else DestroyImmediate(col);
                }
                go.transform.localScale = new Vector3(0.22f, 0.22f, 0.22f);
                go.SetActive(false);

                _partFlights[i] = new DeliveryFlight
                {
                    GameObject = go,
                    Transform = go.transform,
                    Active = false
                };
            }
        }

        private void EnsureBurstPool(Material material)
        {
            if (_burstPoolInitialized) return;
            _burstPoolInitialized = true;
            var poolObj = new GameObject("SiteCompletionBurstPool");
            _burstPoolRoot = poolObj.transform;
            _burstPoolRoot.SetParent(transform, false);

            _burstPool = new ParticleSystem[BurstPoolSize];
            var shader = Shader.Find("Universal Render Pipeline/Particles/Unlit") ??
                         Shader.Find("Particles/Standard Unlit") ??
                         Shader.Find("Sprites/Default") ??
                         material?.shader;
            var burstMat = shader != null ? new Material(shader) : material;

            for (int i = 0; i < BurstPoolSize; i++)
            {
                var go = new GameObject("CompletionBurst_" + i);
                go.transform.SetParent(_burstPoolRoot, false);
                var ps = go.AddComponent<ParticleSystem>();
                ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

                var main = ps.main;
                main.duration = 0.5f;
                main.loop = false;
                main.startLifetime = 0.65f;
                main.startSpeed = 5.5f;
                main.startSize = 0.35f;
                main.gravityModifier = 1.0f;
                main.playOnAwake = false;
                main.startColor = new ParticleSystem.MinMaxGradient(
                    new Color(1f, 0.84f, 0.15f, 1f),
                    new Color(0.18f, 0.88f, 0.78f, 1f));

                var emission = ps.emission;
                emission.rateOverTime = 0;
                emission.SetBursts(new[] { new ParticleSystem.Burst(0f, 25) });

                var shape = ps.shape;
                shape.shapeType = ParticleSystemShapeType.Sphere;
                shape.radius = 0.5f;

                var sizeOverLifetime = ps.sizeOverLifetime;
                sizeOverLifetime.enabled = true;
                var curve = new AnimationCurve();
                curve.AddKey(0f, 1f);
                curve.AddKey(1f, 0f);
                sizeOverLifetime.size = new ParticleSystem.MinMaxCurve(1f, curve);

                var renderer = go.GetComponent<ParticleSystemRenderer>();
                if (renderer != null && burstMat != null)
                    renderer.sharedMaterial = burstMat;

                go.SetActive(false);
                _burstPool[i] = ps;
            }
        }

        private void RestoreParts()
        {
            if (_animated < 0) return;
            int job = _animated;
            for (int i = 0; i < _parts[job].Length; i++)
            {
                if (_parts[job][i] == null) continue;
                _parts[job][i].localPosition = _positions[job][i];
                _parts[job][i].localScale = _scales[job][i];
            }
            _animated = -1;
        }

        private void OnDisable() { RestoreParts(); }

        private static AudioClip CreateTone(string name, float frequency, float duration)
        {
            const int sampleRate = 22050;
            int sampleCount = Mathf.CeilToInt(sampleRate * duration);
            var clip = AudioClip.Create(name, sampleCount, 1, sampleRate, false);
            var samples = new float[sampleCount];
            for (int i = 0; i < samples.Length; i++)
            {
                float envelope = 1f - (float)i / samples.Length;
                samples[i] = Mathf.Sin(2f * Mathf.PI * frequency * i / sampleRate) * envelope * 0.25f;
            }
            clip.SetData(samples, 0);
            return clip;
        }

        private static LineRenderer Line(string name, Transform parent, Material material, Color color, float width)
        {
            var go = new GameObject(name, typeof(LineRenderer));
            go.transform.SetParent(parent, false);
            var line = go.GetComponent<LineRenderer>();
            line.sharedMaterial = material;
            line.useWorldSpace = true;
            line.widthMultiplier = width;
            line.shadowCastingMode = ShadowCastingMode.Off;
            line.receiveShadows = false;
            var tint = new MaterialPropertyBlock();
            tint.SetColor("_BaseColor", color);
            line.SetPropertyBlock(tint);
            return line;
        }
    }
}
