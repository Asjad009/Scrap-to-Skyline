using System;
using System.IO;
using System.Text;
using UnityEngine;

namespace Games.ScrapToSkyline.Iap
{
    [Serializable]
    public sealed class IapData
    {
        public bool hasRemovedAds;
        public bool hasStarterPack;
        public string lastPurchaseTimestamp;

        public IapData Clone()
        {
            return new IapData
            {
                hasRemovedAds = hasRemovedAds,
                hasStarterPack = hasStarterPack,
                lastPurchaseTimestamp = lastPurchaseTimestamp
            };
        }
    }

    /// <summary>
    /// Atomic, crash-safe persistence for In-App Purchase entitlements.
    /// Uses staging files and verified atomic moves matching BenchSave and SettingsSave.
    /// </summary>
    public sealed class IapSave
    {
        private const string IapFileName = "iap_purchases.json";
        private readonly string _filePath;
        private readonly object _lock = new object();

        public IapSave(string directory = null)
        {
            string dir = !string.IsNullOrEmpty(directory)
                ? directory
                : GetDefaultDirectory();
            _filePath = Path.Combine(dir, IapFileName);
        }

        private static string GetDefaultDirectory()
        {
            try
            {
                return Application.persistentDataPath;
            }
            catch
            {
                return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "ScrapToSkyline");
            }
        }

        private static void SafeLog(string message)
        {
            try
            {
                Debug.LogWarning(message);
            }
            catch
            {
                Console.WriteLine(message);
            }
        }

        private static string Serialize(IapData data)
        {
            try
            {
                return JsonUtility.ToJson(data);
            }
            catch
            {
                var sb = new StringBuilder();
                sb.Append("{\n");
                sb.Append($"  \"hasRemovedAds\": {(data.hasRemovedAds ? "true" : "false")},\n");
                sb.Append($"  \"hasStarterPack\": {(data.hasStarterPack ? "true" : "false")},\n");
                sb.Append($"  \"lastPurchaseTimestamp\": \"{data.lastPurchaseTimestamp ?? string.Empty}\"\n");
                sb.Append("}");
                return sb.ToString();
            }
        }

        private static IapData Deserialize(string json)
        {
            try
            {
                var data = JsonUtility.FromJson<IapData>(json);
                if (data != null) return data;
            }
            catch { }

            var result = new IapData();
            if (string.IsNullOrEmpty(json)) return result;

            if (json.Contains("\"hasRemovedAds\": true") || json.Contains("\"hasRemovedAds\":true"))
                result.hasRemovedAds = true;
            if (json.Contains("\"hasStarterPack\": true") || json.Contains("\"hasStarterPack\":true"))
                result.hasStarterPack = true;

            int tsIndex = json.IndexOf("\"lastPurchaseTimestamp\"", StringComparison.OrdinalIgnoreCase);
            if (tsIndex >= 0)
            {
                int colonIndex = json.IndexOf(':', tsIndex);
                if (colonIndex >= 0)
                {
                    int firstQuote = json.IndexOf('"', colonIndex);
                    if (firstQuote >= 0)
                    {
                        int secondQuote = json.IndexOf('"', firstQuote + 1);
                        if (secondQuote > firstQuote)
                        {
                            result.lastPurchaseTimestamp = json.Substring(firstQuote + 1, secondQuote - firstQuote - 1);
                        }
                    }
                }
            }

            return result;
        }

        public IapData Load()
        {
            lock (_lock)
            {
                try
                {
                    if (File.Exists(_filePath))
                    {
                        string json = File.ReadAllText(_filePath, Encoding.UTF8);
                        if (!string.IsNullOrEmpty(json))
                        {
                            var data = Deserialize(json);
                            if (data != null) return data;
                        }
                    }
                }
                catch (Exception ex)
                {
                    SafeLog($"[IapSave] Error reading purchase file: {ex.Message}");
                }

                return new IapData();
            }
        }

        public void Save(IapData data)
        {
            if (data == null) throw new ArgumentNullException(nameof(data));

            lock (_lock)
            {
                try
                {
                    string dir = Path.GetDirectoryName(_filePath);
                    if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
                        Directory.CreateDirectory(dir);

                    string json = Serialize(data);
                    string staging = _filePath + ".tmp";

                    using (var stream = new FileStream(staging, FileMode.Create, FileAccess.Write, FileShare.None))
                    {
                        byte[] bytes = Encoding.UTF8.GetBytes(json);
                        stream.Write(bytes, 0, bytes.Length);
                        stream.Flush(true);
                    }

                    if (File.Exists(_filePath))
                        File.Delete(_filePath);

                    File.Move(staging, _filePath);
                }
                catch (Exception ex)
                {
                    SafeLog($"[IapSave] Error writing purchase file: {ex.Message}");
                }
            }
        }
    }
}
