using System;
using System.IO;
using System.Text;
using UnityEngine;

namespace Games.ScrapToSkyline.Gameplay
{
    public sealed class SettingsSave
    {
        private const string SettingsFileName = "settings.json";
        private readonly string _filePath;

        public SettingsSave(string directory)
        {
            _filePath = Path.Combine(directory, SettingsFileName);
        }

        public GameSettings Load()
        {
            try
            {
                if (!File.Exists(_filePath))
                    return new GameSettings();

                string json = File.ReadAllText(_filePath, Encoding.UTF8);
                if (string.IsNullOrEmpty(json))
                    return new GameSettings();

                var settings = JsonUtility.FromJson<GameSettings>(json);
                return settings ?? new GameSettings();
            }
            catch (Exception)
            {
                // Return safe default if settings file is corrupt or unreadable
                return new GameSettings();
            }
        }

        public void Save(GameSettings settings)
        {
            if (settings == null)
                throw new ArgumentNullException(nameof(settings));

            string directory = Path.GetDirectoryName(_filePath);
            if (!string.IsNullOrEmpty(directory))
                Directory.CreateDirectory(directory);

            string json = JsonUtility.ToJson(settings);
            string staging = _filePath + ".tmp";

            using (var file = new FileStream(staging, FileMode.Create, FileAccess.Write, FileShare.None))
            {
                byte[] bytes = Encoding.UTF8.GetBytes(json);
                file.Write(bytes, 0, bytes.Length);
                file.Flush(true);
            }

            if (File.Exists(_filePath))
                File.Delete(_filePath);

            File.Move(staging, _filePath);
        }
    }
}
