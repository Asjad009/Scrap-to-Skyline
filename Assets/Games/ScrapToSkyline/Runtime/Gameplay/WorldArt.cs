using UnityEngine;

namespace Games.ScrapToSkyline.Gameplay
{
    /// <summary>Shared world art produced by WorldKitBuilder (Editor). Visual only; holds no gameplay numbers.</summary>
    public sealed class WorldArt : ScriptableObject
    {
        public Material atlas, grass, path, gold;
        [Min(.5f)] public float grassTile = 4f, pathTile = 2.4f;
        public Mesh padSquare, padRound, coinPile, gateBarrier;
        public GameObject surroundings;
        public Material helperMaterial;
        public Material fxSmoke, fxStar, fxRing, fxConfetti, fxShine;

        private static WorldArt _default;
        public static WorldArt Default => _default != null ? _default : (_default = Resources.Load<WorldArt>("WorldArt"));
    }
}
