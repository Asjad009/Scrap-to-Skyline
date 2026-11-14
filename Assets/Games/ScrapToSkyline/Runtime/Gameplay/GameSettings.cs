using System;

namespace Games.ScrapToSkyline.Gameplay
{
    [Serializable]
    public sealed class GameSettings
    {
        public bool sfxEnabled = true;
        public bool musicEnabled = true;
        public bool hapticsEnabled = true;
        public bool reducedEffects = false;
        public bool highQuality = true;
        public float sfxVolume = 1f;
        public float musicVolume = 1f;

        public GameSettings Clone()
        {
            return new GameSettings
            {
                sfxEnabled = sfxEnabled,
                musicEnabled = musicEnabled,
                hapticsEnabled = hapticsEnabled,
                reducedEffects = reducedEffects,
                highQuality = highQuality,
                sfxVolume = sfxVolume,
                musicVolume = musicVolume
            };
        }
    }
}
