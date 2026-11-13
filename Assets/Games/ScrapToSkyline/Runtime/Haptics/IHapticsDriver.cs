namespace Games.ScrapToSkyline.Haptics
{
    public interface IHapticsDriver
    {
        bool IsSupported { get; }
        void Vibrate(float durationSeconds, float intensity);
        void Stop();
    }
}
