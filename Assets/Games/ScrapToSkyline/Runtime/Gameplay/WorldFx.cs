using UnityEngine;

namespace Games.ScrapToSkyline.Gameplay
{
    /// <summary>
    /// Stylised particle feedback: cart dust, pickup sparkles, completion confetti with a ground ring, coin twinkles.
    /// Systems are created lazily per scene and pooled; <see cref="Reduced"/> (Low quality / reduced effects) thins them.
    /// </summary>
    public static class WorldFx
    {
        public static bool Reduced;
        private static Transform _player;
        private static ParticleSystem _sparkle, _confetti, _ring, _stars;
        private static readonly Color[] Party = { new Color(1f, .36f, .36f), new Color(1f, .8f, .2f), new Color(.15f, .78f, .72f), new Color(1f, .55f, .75f), new Color(1f, .6f, .2f), new Color(.4f, .7f, 1f) };

        public static void AttachDust(Transform cart)
        {
            var art = WorldArt.Default;
            if (art == null || art.fxSmoke == null || cart == null || cart.Find("Cart dust") != null) return;
            _player = cart;
            var ps = Make("Cart dust", art.fxSmoke, cart, 40);
            ps.transform.localPosition = new Vector3(0f, .06f, .25f);
            var main = ps.main;
            main.loop = true; main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.startLifetime = new ParticleSystem.MinMaxCurve(.5f, .85f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(.12f, .4f);
            main.startSize = new ParticleSystem.MinMaxCurve(.32f, .62f);
            main.startRotation = new ParticleSystem.MinMaxCurve(0f, Mathf.PI * 2f);
            main.startColor = new ParticleSystem.MinMaxGradient(new Color(.93f, .85f, .7f, .32f), new Color(.86f, .78f, .64f, .5f));
            main.gravityModifier = -.03f;
            var emission = ps.emission; emission.rateOverTime = 0f; emission.rateOverDistance = Reduced ? 1.1f : 2.4f;
            var shape = ps.shape; shape.shapeType = ParticleSystemShapeType.Box; shape.scale = new Vector3(1f, .05f, 1.1f);
            Grow(ps, .6f, 1.5f); FadeOut(ps, Color.white);
            ps.Play();
        }

        public static void SetPlayer(Transform player) => _player = player;

        public static void Sparkle(Vector3 at, Color tint)
        {
            var art = WorldArt.Default;
            if (art == null || art.fxStar == null) return;
            if (_sparkle == null)
            {
                _sparkle = Make("Pickup sparkles", art.fxStar, null, 40);
                var main = _sparkle.main;
                main.startLifetime = new ParticleSystem.MinMaxCurve(.35f, .6f);
                main.startSpeed = new ParticleSystem.MinMaxCurve(1.4f, 2.6f);
                main.startSize = new ParticleSystem.MinMaxCurve(.22f, .48f);
                main.gravityModifier = .35f;
                var shape = _sparkle.shape; shape.shapeType = ParticleSystemShapeType.Hemisphere; shape.radius = .25f; shape.rotation = new Vector3(-90f, 0f, 0f);
                Grow(_sparkle, 1f, .2f); FadeOut(_sparkle, Color.white);
            }
            var m = _sparkle.main; m.startColor = new ParticleSystem.MinMaxGradient(Color.white, tint);
            _sparkle.transform.position = at;
            _sparkle.Emit(Reduced ? 4 : 9);
        }

        /// <summary>Confetti fountain, star pop and an expanding ground ring at a restored site.</summary>
        public static void Confetti(Vector3 at)
        {
            var art = WorldArt.Default;
            if (art == null || art.fxConfetti == null) return;
            if (_confetti == null)
            {
                _confetti = Make("Completion confetti", art.fxConfetti, null, 120);
                var main = _confetti.main;
                main.startLifetime = new ParticleSystem.MinMaxCurve(1.5f, 2.3f);
                main.startSpeed = new ParticleSystem.MinMaxCurve(4.5f, 7.5f);
                main.startSize3D = true;
                main.startSizeX = new ParticleSystem.MinMaxCurve(.16f, .26f); main.startSizeY = new ParticleSystem.MinMaxCurve(.1f, .16f); main.startSizeZ = 1f;
                main.startRotation = new ParticleSystem.MinMaxCurve(0f, Mathf.PI * 2f);
                main.gravityModifier = 1.1f;
                var gradient = new Gradient();
                var keys = new GradientColorKey[Party.Length > 8 ? 8 : Party.Length];
                for (int i = 0; i < keys.Length; i++) keys[i] = new GradientColorKey(Party[i], i / (keys.Length - 1f));
                gradient.SetKeys(keys, new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(1f, 1f) });
                main.startColor = new ParticleSystem.MinMaxGradient(gradient) { mode = ParticleSystemGradientMode.RandomColor };
                var shape = _confetti.shape; shape.shapeType = ParticleSystemShapeType.Cone; shape.angle = 32f; shape.radius = .35f; shape.rotation = new Vector3(-90f, 0f, 0f);
                var rot = _confetti.rotationOverLifetime; rot.enabled = true; rot.z = new ParticleSystem.MinMaxCurve(-6f, 6f);
                var drag = _confetti.limitVelocityOverLifetime; drag.enabled = true; drag.drag = .9f; drag.limit = 6f;
                FadeOut(_confetti, Color.white, .8f);
            }
            if (_ring == null && art.fxRing != null)
            {
                _ring = Make("Completion ring", art.fxRing, null, 4);
                var main = _ring.main; main.startLifetime = .5f; main.startSpeed = 0f; main.startSize = 1f; main.startColor = new Color(1f, .92f, .6f, .9f);
                _ring.GetComponent<ParticleSystemRenderer>().renderMode = ParticleSystemRenderMode.HorizontalBillboard;
                Grow(_ring, .4f, 5.2f); FadeOut(_ring, Color.white, 0f);
            }
            if (_stars == null && art.fxStar != null)
            {
                _stars = Make("Completion stars", art.fxStar, null, 40);
                var main = _stars.main;
                main.startLifetime = new ParticleSystem.MinMaxCurve(.5f, .8f); main.startSpeed = new ParticleSystem.MinMaxCurve(2.5f, 4.5f);
                main.startSize = new ParticleSystem.MinMaxCurve(.4f, .8f); main.startColor = new ParticleSystem.MinMaxGradient(new Color(1f, .95f, .7f), new Color(1f, .8f, .3f));
                var shape = _stars.shape; shape.shapeType = ParticleSystemShapeType.Sphere; shape.radius = .5f;
                Grow(_stars, 1f, .1f); FadeOut(_stars, Color.white);
            }
            _confetti.transform.position = at + Vector3.up * .4f; _confetti.Emit(Reduced ? 18 : 48);
            if (_ring != null) { _ring.transform.position = at + Vector3.up * .08f; _ring.Emit(1); }
            if (_stars != null) { _stars.transform.position = at + Vector3.up * 1.2f; _stars.Emit(Reduced ? 5 : 12); }
        }

        public static void ConfettiAtPlayer()
        {
            if (_player != null && _player.gameObject.activeInHierarchy) Confetti(_player.position);
        }

        /// <summary>Slow twinkles over a coin pile (child of the pile, so it hides and scales with it).</summary>
        public static void AttachTwinkle(Transform pile)
        {
            var art = WorldArt.Default;
            if (art == null || art.fxStar == null || pile == null || pile.Find("Coin twinkle") != null) return;
            var ps = Make("Coin twinkle", art.fxStar, pile, 8);
            ps.transform.localPosition = new Vector3(0f, .3f, 0f);
            var main = ps.main; main.loop = true; main.simulationSpace = ParticleSystemSimulationSpace.Local; main.scalingMode = ParticleSystemScalingMode.Hierarchy;
            main.startLifetime = new ParticleSystem.MinMaxCurve(.45f, .75f); main.startSpeed = 0f;
            main.startSize = new ParticleSystem.MinMaxCurve(.18f, .34f); main.startColor = new Color(1f, .93f, .6f);
            var emission = ps.emission; emission.rateOverTime = Reduced ? .8f : 1.8f;
            var shape = ps.shape; shape.shapeType = ParticleSystemShapeType.Box; shape.scale = new Vector3(.8f, .3f, .6f);
            var size = ps.sizeOverLifetime; size.enabled = true;
            size.size = new ParticleSystem.MinMaxCurve(1f, new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(.5f, 1f), new Keyframe(1f, 0f)));
            ps.Play();
        }

        private static ParticleSystem Make(string name, Material material, Transform parent, int max)
        {
            var go = new GameObject(name);
            if (parent != null) go.transform.SetParent(parent, false);
            var ps = go.AddComponent<ParticleSystem>();
            ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            var main = ps.main; main.playOnAwake = false; main.loop = false; main.maxParticles = max;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            var emission = ps.emission; emission.rateOverTime = 0f;
            var renderer = go.GetComponent<ParticleSystemRenderer>();
            renderer.sharedMaterial = material; renderer.renderMode = ParticleSystemRenderMode.Billboard;
            renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; renderer.receiveShadows = false;
            return ps;
        }

        private static void Grow(ParticleSystem ps, float from, float to)
        {
            var size = ps.sizeOverLifetime; size.enabled = true;
            size.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.EaseInOut(0f, from, 1f, to));
        }

        private static void FadeOut(ParticleSystem ps, Color color, float holdUntil = .3f)
        {
            var col = ps.colorOverLifetime; col.enabled = true;
            var g = new Gradient();
            g.SetKeys(new[] { new GradientColorKey(color, 0f), new GradientColorKey(color, 1f) },
                new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(1f, Mathf.Clamp01(holdUntil)), new GradientAlphaKey(0f, 1f) });
            col.color = g;
        }
    }
}
