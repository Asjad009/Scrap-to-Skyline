using System;
using System.IO;
using System.Text;
using UnityEngine;

namespace Games.ScrapToSkyline.Idle
{
    public sealed class IdleIncomeService
    {
        private const int SaveSchema = 1;
        private const string SaveFileName = "idle-income.json";

        private readonly IdleIncomeSettings _settings;
        private readonly string _savePath;
        private readonly Func<DateTime> _utcNow;
        private IdleIncomeSaveData _data;
        private DateTime _lastSavedTime;

        public event Action<int> OfflineClaimed;
        public event Action<int> DailyGiftClaimed;

        public IdleIncomeService(IdleIncomeSettings settings, int restoredSiteCount, string savePath = null, Func<DateTime> utcNow = null, float multiplier = 1f)
        {
            Multiplier = multiplier;
            _settings = settings != null ? settings : throw new ArgumentNullException(nameof(settings));
            _savePath = string.IsNullOrEmpty(savePath)
                ? Path.Combine(Application.persistentDataPath, SaveFileName)
                : savePath;
            _utcNow = utcNow ?? (() => DateTime.UtcNow);
            _data = Load();
            _lastSavedTime = _utcNow().ToUniversalTime();
            // Remember how long the player was away before the first accrual moves the anchor.
            OfflineDurationAtLoad = GetElapsedOfflineTime();
            SetRestoredSiteCount(restoredSiteCount);
        }

        /// <summary>Real time away when this session started (for the welcome-back popup).</summary>
        public TimeSpan OfflineDurationAtLoad { get; private set; }

        /// <summary>Idle income multiplier from the Idle Income upgrade track (1 = base rate).</summary>
        public float Multiplier { get; set; } = 1f;

        public int RestoredSiteCount => _data.pendingCoinsPerSite.Length;
        public DateTime LastAccrualTime => new DateTime(_data.lastAccrualUtcTicks, DateTimeKind.Utc);
        public IdleIncomeSettings Settings => _settings;

        public void SetRestoredSiteCount(int restoredSiteCount)
        {
            if (restoredSiteCount < 0)
                throw new ArgumentOutOfRangeException(nameof(restoredSiteCount));

            Accrue();
            if (restoredSiteCount != _data.pendingCoinsPerSite.Length)
            {
                var pending = new float[restoredSiteCount];
                Array.Copy(_data.pendingCoinsPerSite, pending, Math.Min(_data.pendingCoinsPerSite.Length, pending.Length));
                _data.pendingCoinsPerSite = pending;
                Save();
            }
        }

        public TimeSpan GetElapsedOfflineTime()
        {
            DateTime now = _utcNow().ToUniversalTime();
            DateTime last = new DateTime(_data.lastAccrualUtcTicks, DateTimeKind.Utc);
            if (now <= last) return TimeSpan.Zero;
            return now - last;
        }

        public int GetOfflineEarnings()
        {
            Accrue();
            return FloorPendingCoins();
        }

        public int GetSiteCoins(int siteIndex)
        {
            Accrue();
            if (siteIndex < 0 || siteIndex >= _data.pendingCoinsPerSite.Length)
                return 0;
            return Mathf.FloorToInt(_data.pendingCoinsPerSite[siteIndex]);
        }

        public float GetSiteProgress(int siteIndex)
        {
            Accrue();
            if (siteIndex < 0 || siteIndex >= _data.pendingCoinsPerSite.Length || _settings.capPerSite <= 0)
                return 0f;
            return Mathf.Clamp01(_data.pendingCoinsPerSite[siteIndex] / (_settings.capPerSite * Mathf.Max(1f, Multiplier)));
        }

        public int ClaimSiteCoins(int siteIndex)
        {
            Accrue();
            if (siteIndex < 0 || siteIndex >= _data.pendingCoinsPerSite.Length)
                return 0;
            int claimed = Mathf.FloorToInt(_data.pendingCoinsPerSite[siteIndex]);
            if (claimed > 0)
            {
                _data.pendingCoinsPerSite[siteIndex] -= claimed;
                Save();
                OfflineClaimed?.Invoke(claimed);
            }
            return claimed;
        }

        public int ClaimOffline(float multiplier)
        {
            if (float.IsNaN(multiplier) || float.IsInfinity(multiplier) || multiplier < 0f)
                throw new ArgumentOutOfRangeException(nameof(multiplier));

            Accrue();
            int claimed = Mathf.FloorToInt(FloorPendingCoins() * multiplier);
            Array.Clear(_data.pendingCoinsPerSite, 0, _data.pendingCoinsPerSite.Length);
            Save();
            OfflineClaimed?.Invoke(claimed);
            return claimed;
        }

        public bool CanClaimDailyGift()
        {
            return _data.dailyGiftClaimedUtcDate != UtcDate(_utcNow());
        }

        public int ClaimDailyGift()
        {
            if (!CanClaimDailyGift())
                return 0;

            int claimed = Mathf.Max(0, _settings.dailyGiftAmount);
            _data.dailyGiftClaimedUtcDate = UtcDate(_utcNow());
            Save();
            DailyGiftClaimed?.Invoke(claimed);
            return claimed;
        }

        public void Accrue()
        {
            DateTime now = _utcNow().ToUniversalTime();
            DateTime last = new DateTime(_data.lastAccrualUtcTicks, DateTimeKind.Utc);
            // Clock moved backwards: credit nothing until real time passes the last accrual again,
            // so moving the clock back and forward can never create income twice.
            if (now < last)
                return;

            double elapsedMinutes = (now - last).TotalMinutes;
            if (elapsedMinutes <= 0d)
                return;

            double capMinutes = _settings.offlineCapMinutes > 0 ? _settings.offlineCapMinutes : IdleIncomeSettings.OfflineCapMinutes;
            elapsedMinutes = Math.Min(elapsedMinutes, capMinutes);
            float mult = float.IsNaN(Multiplier) || Multiplier <= 0f ? 1f : Multiplier;
            float earned = Mathf.Max(0, _settings.coinsPerMinutePerRestoredSite) * mult * (float)elapsedMinutes;
            float cap = Mathf.Max(0, _settings.capPerSite) * mult;
            for (int i = 0; i < _data.pendingCoinsPerSite.Length; i++)
                _data.pendingCoinsPerSite[i] = Mathf.Min(cap, _data.pendingCoinsPerSite[i] + earned);

            _data.lastAccrualUtcTicks = now.Ticks;
            if ((now - _lastSavedTime).TotalSeconds >= 5.0)
            {
                Save();
            }
        }

        private int FloorPendingCoins()
        {
            float total = 0f;
            for (int i = 0; i < _data.pendingCoinsPerSite.Length; i++)
                total += _data.pendingCoinsPerSite[i];
            return Mathf.Max(0, Mathf.FloorToInt(total));
        }

        private IdleIncomeSaveData Load()
        {
            if (!File.Exists(_savePath))
                return NewSaveData(_utcNow());

            try
            {
                string json = File.ReadAllText(_savePath, Encoding.UTF8);
                var loaded = JsonUtility.FromJson<IdleIncomeSaveData>(json);
                if (loaded == null || loaded.schema > SaveSchema || loaded.lastAccrualUtcTicks <= 0)
                    return NewSaveData(_utcNow());
                loaded.pendingCoinsPerSite ??= Array.Empty<float>();
                return loaded;
            }
            catch (Exception exception) when (exception is IOException || exception is UnauthorizedAccessException || exception is ArgumentException)
            {
                return NewSaveData(_utcNow());
            }
        }

        public void Save()
        {
            string directory = Path.GetDirectoryName(_savePath);
            if (!string.IsNullOrEmpty(directory))
                Directory.CreateDirectory(directory);

            string stagingPath = _savePath + ".tmp";
            string json = JsonUtility.ToJson(_data);
            File.WriteAllText(stagingPath, json, Encoding.UTF8);
            if (File.Exists(_savePath))
                File.Delete(_savePath);
            File.Move(stagingPath, _savePath);
            _lastSavedTime = _utcNow().ToUniversalTime();
        }

        private static IdleIncomeSaveData NewSaveData(DateTime now)
        {
            return new IdleIncomeSaveData
            {
                schema = SaveSchema,
                lastAccrualUtcTicks = now.ToUniversalTime().Ticks,
                pendingCoinsPerSite = Array.Empty<float>()
            };
        }

        private static string UtcDate(DateTime value) => value.ToUniversalTime().ToString("yyyy-MM-dd");

        [Serializable]
        private sealed class IdleIncomeSaveData
        {
            public int schema;
            public long lastAccrualUtcTicks;
            public float[] pendingCoinsPerSite;
            public string dailyGiftClaimedUtcDate;
        }
    }
}
