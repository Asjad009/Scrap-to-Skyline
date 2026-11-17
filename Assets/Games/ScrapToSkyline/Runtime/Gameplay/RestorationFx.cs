using UnityEngine;

namespace Games.ScrapToSkyline.Gameplay
{
    /// <summary>Restoration motion: new build parts drop in with a bounce/overshoot; finished sites get a shine sweep.</summary>
    public static class RestorationFx
    {
        public static void DropIn(GameObject part, float delay = 0f)
        {
            if (part == null || !part.activeInHierarchy) return;
            if (!part.TryGetComponent<DropInMotion>(out var motion)) motion = part.AddComponent<DropInMotion>();
            motion.Play(delay);
        }

        public static void Shine(GameObject target)
        {
            var art = WorldArt.Default;
            var camera = Camera.main;
            if (art == null || art.fxShine == null || target == null || camera == null) return;
            bool any = false; var bounds = new Bounds();
            foreach (var r in target.GetComponentsInChildren<Renderer>())
            {
                if (r is ParticleSystemRenderer) continue;
                if (!any) { bounds = r.bounds; any = true; } else bounds.Encapsulate(r.bounds);
            }
            if (!any) return;
            var go = new GameObject("Restore shine", typeof(MeshFilter), typeof(MeshRenderer), typeof(ShineSweep));
            go.GetComponent<ShineSweep>().Init(bounds, camera.transform, art.fxShine);
        }
    }
}
