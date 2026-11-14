using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Runtime.CompilerServices;
using UnityEngine;

[assembly: InternalsVisibleTo("ScrapToSkyline.EditorTests")]
[assembly: InternalsVisibleTo("ScrapToSkyline.PlayModeTests")]

namespace Games.ScrapToSkyline.Gameplay
{
    [Serializable]
    internal sealed class BenchSnapshot
    {
        public long revision;
        public int delivered;
        public int wood;
        public int metal;
        public bool continued;

        // M3a Awning fields
        public int awningWood;
        public int awningMetal;
        public bool awningContinued;

        // M3a Pavilion fields
        public int pavilionWood;
        public int pavilionMetal;
        public bool pavilionContinued;

        // M3b Fields
        public string runId = "run-001";
        public bool firstClear;
        public string unlockedAccents = "Default";
        public string selectedAccent = "Default";
        public bool completionPhase;
        // Additive fields: legacy schema-1 saves deserialize these as zero.
        public int coins;
        public int capacityLevel;
        public int moveSpeedLevel;
        public int collectSpeedLevel;
        public ZoneProgress zones;
        public int[] helperHires = new int[2];
        public bool tutorialCompleted;

        public bool IsBenchComplete => delivered >= BenchSave.BenchWoodGoal;
        public bool IsAwningComplete => awningWood >= BenchSave.AwningWoodGoal && awningMetal >= BenchSave.AwningMetalGoal;
        public bool IsPavilionComplete => pavilionWood >= BenchSave.PavilionWoodGoal && pavilionMetal >= BenchSave.PavilionMetalGoal;
        public bool IsYardComplete => IsPavilionComplete;
    }

    internal sealed class SaveValidationConfig
    {
        public int maxHelperPerZone = HelperBalance.DefaultMaxPerZone;
        public int maxCapacityLevel = CartUpgradeBalance.DefaultMaxLevel;
        public int maxMoveSpeedLevel = CartUpgradeBalance.DefaultMaxLevel;
        public int maxCollectSpeedLevel = CartUpgradeBalance.DefaultMaxLevel;
        public int zoneCount = 2;
        public int totalSites = 10;
        public ZoneSiteLayout layout = ZoneSiteLayout.Default;

        public SaveValidationConfig() { }

        public SaveValidationConfig(CartUpgradeBalance upgradeBalance, ZoneExpansionBalance zoneBalance)
        {
            if (upgradeBalance != null)
            {
                maxCapacityLevel = upgradeBalance.GetMaxLevel(CartUpgrade.Capacity);
                maxMoveSpeedLevel = upgradeBalance.GetMaxLevel(CartUpgrade.MoveSpeed);
                maxCollectSpeedLevel = upgradeBalance.GetMaxLevel(CartUpgrade.CollectSpeed);
            }
            if (zoneBalance != null)
            {
                zoneCount = zoneBalance.zones?.Length ?? 2;
                totalSites = zoneBalance.TotalSites;
                layout = zoneBalance.Layout;
                if (zoneBalance.helpers != null)
                {
                    maxHelperPerZone = zoneBalance.helpers.MaxPerZone;
                }
            }
        }
    }

    internal sealed class BenchSave
    {
        internal const int BenchWoodGoal = 6;
        internal const int Goal = BenchWoodGoal;
        internal const int AwningWoodGoal = 8;
        internal const int AwningMetalGoal = 4;
        internal const int PavilionWoodGoal = 8;
        internal const int PavilionMetalGoal = 12;
        private const int Schema = 1;
        private const int MaxFileBytes = 4096;
        private readonly string _directory;
        private readonly SaveValidationConfig _config;

        private readonly object _gate = new object();
        private readonly byte[][] _slotBytes = new byte[2][];
        private long _revision;
        private bool _loaded;

        internal sealed class PreparedWrite
        {
            internal BenchSnapshot snapshot;
            internal byte[] bytes;
        }

        internal Action<string, BenchSnapshot> OnBeforeStagingWrite;
        internal Action<string, BenchSnapshot> OnAfterStagingWrite;
        internal Action<string, string> OnBeforePublish;

        public string DirectoryPath => _directory;
        internal SaveValidationConfig Config => _config;

        [Serializable]
        private sealed class Envelope
        {
            public int schema;
            public string payload;
            public string checksum;
        }

        public BenchSave(string directory, SaveValidationConfig config = null)
        {
            _directory = directory;
            _config = config ?? new SaveValidationConfig();
        }

        public BenchSnapshot Load(int capacity)
        {
            lock (_gate)
            {
                var first = Read(PathFor(0), 0, capacity, out bool firstExists);
                var second = Read(PathFor(1), 1, capacity, out bool secondExists);
                if (first == null && second == null)
                {
                    if (firstExists || secondExists)
                        throw new InvalidDataException("Neither bench save slot is readable.");
                    _revision = 0;
                    _loaded = true;
                    return new BenchSnapshot { helperHires = new int[_config.zoneCount] };
                }

                var result = second == null || (first != null && first.revision > second.revision) ? first : second;
                _revision = result.revision;
                _loaded = true;
                return result;
            }
        }

        public BenchSnapshot LoadBackup(int capacity)
        {
            lock (_gate)
            {
                var first = Read(PathFor(0), 0, capacity, out _);
                var second = Read(PathFor(1), 1, capacity, out _);
                _revision = Math.Max(first?.revision ?? 0, second?.revision ?? 0);
                _loaded = first != null || second != null;
                if (first == null) return second;
                if (second == null) return first;
                return first.revision <= second.revision ? first : second;
            }
        }

        public static BenchSnapshot CreateReplaySnapshot(BenchSnapshot current)
        {
            return new BenchSnapshot
            {
                revision = current != null ? current.revision + 1 : 1,
                runId = Guid.NewGuid().ToString("N"),
                delivered = 0,
                wood = 0,
                metal = 0,
                continued = false,
                awningWood = 0,
                awningMetal = 0,
                awningContinued = false,
                pavilionWood = 0,
                pavilionMetal = 0,
                pavilionContinued = false,
                firstClear = current != null && current.firstClear,
                unlockedAccents = current != null && !string.IsNullOrEmpty(current.unlockedAccents) ? current.unlockedAccents : "Default",
                selectedAccent = current != null && !string.IsNullOrEmpty(current.selectedAccent) ? current.selectedAccent : "Default",
                completionPhase = false,
                coins = current?.coins ?? 0,
                capacityLevel = current?.capacityLevel ?? 0,
                moveSpeedLevel = current?.moveSpeedLevel ?? 0,
                collectSpeedLevel = current?.collectSpeedLevel ?? 0,
                zones = current?.zones?.Copy(),
                helperHires = current?.helperHires == null ? null : (int[])current.helperHires.Clone(),
                tutorialCompleted = current != null && current.tutorialCompleted
            };
        }

        public void Commit(BenchSnapshot snapshot, int capacity)
        {
            Load(capacity);
            Write(Prepare(snapshot, capacity));
        }

        // Called on the main thread. Only plain data and bytes enter the disk worker.
        internal PreparedWrite Prepare(BenchSnapshot snapshot, int capacity)
        {
            lock (_gate)
            {
                if (!_loaded) Load(capacity);
                // JsonUtility writes null arrays as []; publish an explicit zero-hire array.
                if (snapshot != null) snapshot.helperHires ??= new int[_config.zoneCount];
                if (!IsValid(snapshot, capacity) || snapshot.revision != _revision + 1)
                    throw new IOException("Invalid or stale bench save candidate.");
                if (string.IsNullOrEmpty(snapshot.runId))
                    snapshot.runId = "run-001";
                if (string.IsNullOrEmpty(snapshot.unlockedAccents))
                    snapshot.unlockedAccents = "Default";
                snapshot.selectedAccent = AccentRegistry.GetValidAccent(snapshot.selectedAccent, snapshot.unlockedAccents);
                if (snapshot.completionPhase && !snapshot.IsPavilionComplete)
                    snapshot.completionPhase = false;

                string payload = JsonUtility.ToJson(snapshot);
                var envelope = new Envelope { schema = Schema, payload = payload, checksum = Hash(payload) };
                byte[] bytes = Encoding.UTF8.GetBytes(JsonUtility.ToJson(envelope));
                return new PreparedWrite { snapshot = JsonUtility.FromJson<BenchSnapshot>(payload), bytes = bytes };
            }
        }

        internal void Write(PreparedWrite prepared)
        {
            lock (_gate)
            {
                var snapshot = prepared.snapshot;
                byte[] bytes = prepared.bytes;
                if (snapshot.revision != _revision + 1)
                    throw new IOException("Stale bench save candidate.");
                // Reject externally replaced/unreadable files, including a newer schema.
                for (int i = 0; i < 2; i++)
                    if (!SameBytes(ReadBytes(PathFor(i)), _slotBytes[i]))
                        throw new IOException("Bench save changed on disk. Reload before retrying.");
                Directory.CreateDirectory(_directory);
                int slot = (int)(snapshot.revision % 2);
                string target = PathFor(slot);
                string staging = target + ".tmp";

                OnBeforeStagingWrite?.Invoke(staging, snapshot);

                using (var file = new FileStream(staging, FileMode.Create, FileAccess.Write, FileShare.None))
                {
                    file.Write(bytes, 0, bytes.Length);
                    file.Flush(true);
                }

                OnAfterStagingWrite?.Invoke(staging, snapshot);

                if (!SameBytes(ReadBytes(staging), bytes))
                    throw new IOException("Bench save verification failed.");

                OnBeforePublish?.Invoke(staging, target);

                // Publish only verified bytes. The other slot remains the last committed revision.
                File.Delete(target);
                // A failed move must permit retry against the now-absent inactive slot.
                _slotBytes[slot] = null;
                File.Move(staging, target);
                _slotBytes[slot] = bytes;
                _revision = snapshot.revision;
            }
        }

        private static byte[] ReadBytes(string path)
        {
            try
            {
                using var file = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read);
                if (file.Length > MaxFileBytes) throw new IOException("Bench save exceeds the supported size.");
                using var buffer = new MemoryStream();
                file.CopyTo(buffer);
                return buffer.ToArray();
            }
            catch (FileNotFoundException) { return null; }
            catch (DirectoryNotFoundException) { return null; }
        }

        private static bool SameBytes(byte[] first, byte[] second)
        {
            if (first == null || second == null) return first == second;
            if (first.Length != second.Length) return false;
            for (int i = 0; i < first.Length; i++)
                if (first[i] != second[i]) return false;
            return true;
        }

        private bool IsValid(BenchSnapshot snapshot, int capacity) =>
            !(snapshot == null || snapshot.revision <= 0 || snapshot.revision == long.MaxValue ||
            (snapshot.zones != null && !snapshot.zones.IsValid(_config.zoneCount, _config.totalSites)) ||
            (snapshot.helperHires != null && (snapshot.helperHires.Length != _config.zoneCount || Array.Exists(snapshot.helperHires, n => n < 0 || n > _config.maxHelperPerZone))) ||
            snapshot.coins < 0 ||
            snapshot.capacityLevel < 0 || snapshot.capacityLevel > _config.maxCapacityLevel ||
            snapshot.moveSpeedLevel < 0 || snapshot.moveSpeedLevel > _config.maxMoveSpeedLevel ||
            snapshot.collectSpeedLevel < 0 || snapshot.collectSpeedLevel > _config.maxCollectSpeedLevel ||
            snapshot.delivered < 0 || snapshot.delivered > BenchWoodGoal ||
            snapshot.wood < 0 || snapshot.metal < 0 || (long)snapshot.wood + snapshot.metal > capacity ||
            (snapshot.continued && snapshot.delivered != BenchWoodGoal) ||
            snapshot.awningWood < 0 || snapshot.awningWood > AwningWoodGoal ||
            snapshot.awningMetal < 0 || snapshot.awningMetal > AwningMetalGoal ||
            ((snapshot.awningWood > 0 || snapshot.awningMetal > 0 || snapshot.awningContinued) && (!snapshot.continued || snapshot.delivered != BenchWoodGoal)) ||
            (snapshot.awningContinued && (snapshot.awningWood != AwningWoodGoal || snapshot.awningMetal != AwningMetalGoal)) ||
            snapshot.pavilionWood < 0 || snapshot.pavilionWood > PavilionWoodGoal ||
            snapshot.pavilionMetal < 0 || snapshot.pavilionMetal > PavilionMetalGoal ||
            ((snapshot.pavilionWood > 0 || snapshot.pavilionMetal > 0 || snapshot.pavilionContinued) && (!snapshot.awningContinued || !snapshot.IsAwningComplete || !snapshot.continued || snapshot.delivered != BenchWoodGoal)) ||
            (snapshot.pavilionContinued && (snapshot.pavilionWood != PavilionWoodGoal || snapshot.pavilionMetal != PavilionMetalGoal)));

        public void PreserveAndReset()
        {
            lock (_gate)
            {
                _loaded = false;
                if (!Directory.Exists(_directory))
                    return;

                for (int slot = 0; slot < 2; slot++)
                {
                    string path = PathFor(slot);
                    if (File.Exists(path))
                        PreserveFile(path);

                    string tmp = path + ".tmp";
                    if (File.Exists(tmp))
                        PreserveFile(tmp);
                }
            }
        }

        private static void PreserveFile(string path)
        {
            string destination = path + ".corrupt";
            int index = 1;
            while (File.Exists(destination))
            {
                destination = $"{path}.corrupt.{index}";
                index++;
            }
            File.Move(path, destination);
        }

        internal bool HasNewerSchema()
        {
            for (int slot = 0; slot < 2; slot++)
            {
                string path = PathFor(slot);
                if (File.Exists(path) && ReadSchema(path) > Schema)
                    return true;
            }
            return false;
        }

        private static int ReadSchema(string path)
        {
            try
            {
                using var file = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read);
                if (file.Length == 0 || file.Length > MaxFileBytes)
                    return 0;
                using var reader = new StreamReader(file);
                var envelope = JsonUtility.FromJson<Envelope>(reader.ReadToEnd());
                return envelope?.schema ?? 0;
            }
            catch
            {
                return 0;
            }
        }

        private BenchSnapshot Read(string path, int slot, int capacity, out bool exists)
        {
            try
            {
                using var file = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read);
                exists = true;
                using var buffer = new MemoryStream();
                if (file.Length <= MaxFileBytes) file.CopyTo(buffer);
                _slotBytes[slot] = file.Length <= MaxFileBytes ? buffer.ToArray() : null;
                if (file.Length == 0 || file.Length > MaxFileBytes)
                    return null;
                var envelope = JsonUtility.FromJson<Envelope>(Encoding.UTF8.GetString(_slotBytes[slot]));
                if (envelope == null)
                    return null;
                if (envelope.schema > Schema)
                    throw new NotSupportedException("Bench save belongs to a newer version.");
                if (envelope.schema != Schema || string.IsNullOrEmpty(envelope.payload) ||
                    envelope.checksum != Hash(envelope.payload))
                    return null;

                var snapshot = JsonUtility.FromJson<BenchSnapshot>(envelope.payload);
                if (snapshot == null)
                    return null;

                // Handle legacy saves without helper data or with fewer zones
                if (snapshot.helperHires == null)
                {
                    snapshot.helperHires = new int[_config.zoneCount];
                }
                else if (snapshot.helperHires.Length < _config.zoneCount)
                {
                    var padded = new int[_config.zoneCount];
                    Array.Copy(snapshot.helperHires, padded, snapshot.helperHires.Length);
                    snapshot.helperHires = padded;
                }

                // Handle previously valid saved levels if a track becomes shorter
                if (snapshot.capacityLevel > _config.maxCapacityLevel)
                    snapshot.capacityLevel = _config.maxCapacityLevel;
                if (snapshot.moveSpeedLevel > _config.maxMoveSpeedLevel)
                    snapshot.moveSpeedLevel = _config.maxMoveSpeedLevel;
                if (snapshot.collectSpeedLevel > _config.maxCollectSpeedLevel)
                    snapshot.collectSpeedLevel = _config.maxCollectSpeedLevel;

                // Handle zone progress migration if layout changed
                if (snapshot.zones != null)
                {
                    if (snapshot.zones.wood != null && (snapshot.zones.wood.Length != _config.totalSites || snapshot.zones.paid?.Length != _config.zoneCount))
                    {
                        snapshot.zones = ZoneProgress.Migrate(snapshot.zones, ZoneSiteLayout.Default, _config.layout);
                    }
                }

                if (!IsValid(snapshot, capacity) || snapshot.revision % 2 != slot)
                    return null;

                if (string.IsNullOrEmpty(snapshot.runId))
                    snapshot.runId = "run-001";
                if (string.IsNullOrEmpty(snapshot.unlockedAccents))
                    snapshot.unlockedAccents = "Default";
                snapshot.selectedAccent = AccentRegistry.GetValidAccent(snapshot.selectedAccent, snapshot.unlockedAccents);
                if (snapshot.completionPhase && !snapshot.IsPavilionComplete)
                    snapshot.completionPhase = false;

                return snapshot;
            }
            catch (FileNotFoundException)
            {
                _slotBytes[slot] = null;
                exists = false;
                return null;
            }
            catch (DirectoryNotFoundException)
            {
                _slotBytes[slot] = null;
                exists = false;
                return null;
            }
            catch (ArgumentException)
            {
                exists = true;
                return null;
            }
            catch (IOException)
            {
                exists = true;
                return null;
            }
            catch (UnauthorizedAccessException)
            {
                exists = true;
                return null;
            }
        }

        private string PathFor(int slot) => Path.Combine(_directory, $"bench-{slot}.json");

        private static string Hash(string payload)
        {
            using var hash = SHA256.Create();
            return Convert.ToBase64String(hash.ComputeHash(Encoding.UTF8.GetBytes(payload)));
        }
    }
}
