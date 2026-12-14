using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace SlayTheRelicsExporter;

public interface IReadOnlyConfigStorage
{
    bool Exists(string fileName);
    string? ReadText(string fileName);
}

public interface IConfigStorage : IReadOnlyConfigStorage
{
    bool WriteText(string fileName, string content);
    bool Copy(string fromFileName, string toFileName);
    bool Delete(string fileName);
}

public sealed class LegacyFileConfigReader : IReadOnlyConfigStorage
{
    private readonly string _configDir;

    public LegacyFileConfigReader(string? configDir = null)
    {
        _configDir = configDir ?? GetDefaultConfigDir();
    }

    public static string GetDefaultConfigDir() => Path.Combine(
        Environment.GetEnvironmentVariable("STRE_CONFIG_DIR")
            ?? Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
        "SlayTheRelicsExporter"
    );

    public bool Exists(string fileName) => File.Exists(Path.Combine(_configDir, fileName));

    public string? ReadText(string fileName)
    {
        var path = Path.Combine(_configDir, fileName);
        return File.Exists(path) ? File.ReadAllText(path) : null;
    }
}

public sealed class InMemoryConfigStorage : IConfigStorage
{
    private readonly object _lock = new();
    private readonly Dictionary<string, string> _files = new(StringComparer.Ordinal);

    public bool Exists(string fileName)
    {
        lock (_lock)
        {
            return _files.ContainsKey(fileName);
        }
    }

    public string? ReadText(string fileName)
    {
        lock (_lock)
        {
            return _files.TryGetValue(fileName, out var value) ? value : null;
        }
    }

    public bool WriteText(string fileName, string content)
    {
        lock (_lock)
        {
            _files[fileName] = content;
            return true;
        }
    }

    public bool Copy(string fromFileName, string toFileName)
    {
        lock (_lock)
        {
            if (!_files.TryGetValue(fromFileName, out var value))
                return false;

            _files[toFileName] = value;
            return true;
        }
    }

    public bool Delete(string fileName)
    {
        lock (_lock)
        {
            return _files.Remove(fileName);
        }
    }
}

public class Config
{
    public const string DefaultLiveBackendUrl = "https://slay-the-relics.baalorlord.tv";
    public const string DefaultDevBackendUrl = "http://localhost:8888";

    public const string LiveConfigFileName = "config.json";
    public const string DevConfigFileName = "config.dev.json";
    public const string LiveCorruptBackupFileName = "config.corrupt.json";
    public const string DevCorruptBackupFileName = "config.dev.corrupt.json";

    private static readonly object StorageLock = new();
    private static readonly JsonSerializerOptions WriteOptions = new() { WriteIndented = true };

    private static IConfigStorage _primaryStorage = new InMemoryConfigStorage();
    private static IReadOnlyConfigStorage? _legacyStorage;
    private static Action<string>? _logInfo;
    private static Action<string>? _logWarn;
    private static Action<string>? _logError;

    public string BackendUrl { get; set; } = DefaultLiveBackendUrl;
    public string Channel { get; set; } = "";
    public string AuthToken { get; set; } = "";
    public bool EnableRelicStats { get; set; }

    private HashSet<string> _seenPopups = new(StringComparer.Ordinal);
    public HashSet<string> SeenPopups
    {
        get => _seenPopups;
        set => _seenPopups = value != null
            ? new HashSet<string>(value, StringComparer.Ordinal)
            : new HashSet<string>(StringComparer.Ordinal);
    }

    public bool HasSeenPopup(string popupId) =>
        !string.IsNullOrEmpty(popupId) && _seenPopups.Contains(popupId);

    public bool MarkPopupSeen(string popupId) =>
        !string.IsNullOrEmpty(popupId) && _seenPopups.Add(popupId);

    private int _pollIntervalMs = 1000;
    public int PollIntervalMs
    {
        get => _pollIntervalMs;
        set => _pollIntervalMs = Math.Clamp(value, 200, 5000);
    }

    private int _delay = 150;
    public int Delay
    {
        get => _delay;
        set => _delay = Math.Clamp(value, 0, 10000);
    }

    [JsonIgnore]
    public bool IsDevConfig { get; private set; }

    public bool IsAuthenticated =>
        !string.IsNullOrEmpty(Channel) && !string.IsNullOrEmpty(AuthToken);

    private string TargetFileName => IsDevConfig ? DevConfigFileName : LiveConfigFileName;

    public static void ConfigureStorage(
        IConfigStorage primaryStorage,
        IReadOnlyConfigStorage? legacyStorage = null,
        Action<string>? logInfo = null,
        Action<string>? logWarn = null,
        Action<string>? logError = null)
    {
        ArgumentNullException.ThrowIfNull(primaryStorage);
        lock (StorageLock)
        {
            _primaryStorage = primaryStorage;
            _legacyStorage = legacyStorage;
            _logInfo = logInfo;
            _logWarn = logWarn;
            _logError = logError;
        }
    }

    public static bool DevConfigExists
    {
        get
        {
            lock (StorageLock)
            {
                if (_primaryStorage.Exists(DevConfigFileName))
                    return true;

                if (_legacyStorage == null)
                    return false;

                try
                {
                    return _legacyStorage.Exists(DevConfigFileName);
                }
                catch
                {
                    return false;
                }
            }
        }
    }

    public static Config Load(bool devMode = false)
    {
        lock (StorageLock)
        {
            var fileName = devMode ? DevConfigFileName : LiveConfigFileName;
            var corruptBackupName = devMode ? DevCorruptBackupFileName : LiveCorruptBackupFileName;

            if (_primaryStorage.Exists(fileName))
            {
                string? raw = null;
                try
                {
                    raw = _primaryStorage.ReadText(fileName);
                }
                catch (Exception ex)
                {
                    _logWarn?.Invoke($"[SlayTheRelicsExporter] Failed to read {fileName}: {ex.Message}");
                }

                if (TryParseConfig(raw, out var config, out _))
                {
                    NormalizeInMemory(config!, devMode);
                    return config!;
                }

                // Preserve corrupt primary forensically before attempting recovery so bytes are never silently lost.
                _logWarn?.Invoke($"[SlayTheRelicsExporter] Primary {fileName} is corrupt or unreadable; backing up to {corruptBackupName}.");
                try
                {
                    _primaryStorage.Copy(fileName, corruptBackupName);
                }
                catch
                {
                }

                if (_legacyStorage != null && TryMigrateFromLegacy(fileName, devMode, out var recovered, out _))
                {
                    return recovered!;
                }

                try
                {
                    _primaryStorage.Delete(fileName);
                }
                catch
                {
                }

                return CreateDefaults(devMode);
            }

            if (_legacyStorage != null)
            {
                if (TryMigrateFromLegacy(fileName, devMode, out var migrated, out var legacyAttempted))
                {
                    return migrated!;
                }

                if (legacyAttempted)
                {
                    // Legacy file exists but could not be read or parsed; return in-memory defaults without writing
                    // to primary so the legacy file is never masked on subsequent launches.
                    return CreateDefaults(devMode);
                }
            }

            var fresh = CreateDefaults(devMode);
            fresh.Save();
            return fresh;
        }
    }

    public void Save()
    {
        lock (StorageLock)
        {
            var json = JsonSerializer.Serialize(this, WriteOptions);
            if (!_primaryStorage.WriteText(TargetFileName, json))
            {
                _logWarn?.Invoke($"[SlayTheRelicsExporter] Failed to save {TargetFileName} to storage.");
            }
        }
    }

    private static bool TryMigrateFromLegacy(
        string fileName,
        bool devMode,
        out Config? result,
        out bool legacyAttempted)
    {
        result = null;
        legacyAttempted = false;

        if (_legacyStorage == null)
            return false;

        bool legacyExists;
        try
        {
            legacyExists = _legacyStorage.Exists(fileName);
        }
        catch (Exception ex)
        {
            legacyAttempted = true;
            _logWarn?.Invoke($"[SlayTheRelicsExporter] Failed to check legacy {fileName}: {ex.Message}");
            return false;
        }

        if (!legacyExists)
            return false;

        legacyAttempted = true;

        string? legacyRaw;
        try
        {
            legacyRaw = _legacyStorage.ReadText(fileName);
        }
        catch (Exception ex)
        {
            _logWarn?.Invoke($"[SlayTheRelicsExporter] Failed to read legacy {fileName}: {ex.Message}");
            return false;
        }

        if (!TryParseConfig(legacyRaw, out var legacyConfig, out var normalizedText))
        {
            _logWarn?.Invoke($"[SlayTheRelicsExporter] Legacy {fileName} is corrupt or invalid JSON; leaving legacy untouched.");
            return false;
        }

        var sourceSha256 = ComputeSha256(normalizedText!);

        var written = false;
        try
        {
            written = _primaryStorage.WriteText(fileName, normalizedText!);
        }
        catch (Exception ex)
        {
            _logWarn?.Invoke($"[SlayTheRelicsExporter] Failed writing migrated {fileName}: {ex.Message}");
        }

        if (!written)
        {
            _logWarn?.Invoke($"[SlayTheRelicsExporter] Could not persist migrated {fileName}; using legacy values in memory and retrying next launch.");
            NormalizeInMemory(legacyConfig!, devMode);
            result = legacyConfig;
            return true;
        }

        string? readBack = null;
        try
        {
            readBack = _primaryStorage.ReadText(fileName);
        }
        catch (Exception ex)
        {
            _logError?.Invoke($"[SlayTheRelicsExporter] Readback after migrating {fileName} failed: {ex.Message}");
        }

        var verified = readBack != null
            && TryParseConfig(readBack, out var readBackConfig, out var readBackNormalized)
            && CryptographicOperations.FixedTimeEquals(sourceSha256, ComputeSha256(readBackNormalized!))
            && AreSemanticallyEqual(legacyConfig!, readBackConfig!);

        if (!verified)
        {
            // Remove unverified primary so it cannot mask the untouched legacy file on next launch.
            try
            {
                _primaryStorage.Delete(fileName);
            }
            catch
            {
            }

            _logError?.Invoke($"[SlayTheRelicsExporter] Migration verification failed for {fileName}; reverted primary and kept legacy untouched.");
            NormalizeInMemory(legacyConfig!, devMode);
            result = legacyConfig;
            return true;
        }

        var shortHash = Convert.ToHexString(sourceSha256, 0, 8).ToLowerInvariant();
        _logInfo?.Invoke($"[SlayTheRelicsExporter] Migrated {fileName} to ModStorage (sha256:{shortHash}); legacy file preserved.");
        NormalizeInMemory(legacyConfig!, devMode);
        result = legacyConfig;
        return true;
    }

    private static Config CreateDefaults(bool devMode) => new()
    {
        BackendUrl = devMode ? DefaultDevBackendUrl : DefaultLiveBackendUrl,
        IsDevConfig = devMode,
    };

    private static void NormalizeInMemory(Config config, bool devMode)
    {
        if (string.IsNullOrEmpty(config.AuthToken))
            config.Channel = "";
        config.IsDevConfig = devMode;
    }

    private static bool TryParseConfig(string? raw, out Config? config, out string? normalizedText)
    {
        config = null;
        normalizedText = null;

        if (string.IsNullOrWhiteSpace(raw))
            return false;

        // ModStorage.ReadText strips a leading UTF-8 BOM on decode, so normalise before hashing.
        var trimmedBom = raw.Length > 0 && raw[0] == '\uFEFF' ? raw[1..] : raw;
        if (string.IsNullOrWhiteSpace(trimmedBom))
            return false;

        try
        {
            using var doc = JsonDocument.Parse(trimmedBom);
            if (doc.RootElement.ValueKind != JsonValueKind.Object)
                return false;

            var parsed = JsonSerializer.Deserialize<Config>(trimmedBom);
            if (parsed == null)
                return false;

            config = parsed;
            normalizedText = trimmedBom;
            return true;
        }
        catch
        {
            return false;
        }
    }

    private static byte[] ComputeSha256(string text) =>
        SHA256.HashData(Encoding.UTF8.GetBytes(text));

    private static bool AreSemanticallyEqual(Config a, Config b) =>
        string.Equals(a.BackendUrl, b.BackendUrl, StringComparison.Ordinal)
        && string.Equals(a.Channel, b.Channel, StringComparison.Ordinal)
        && string.Equals(a.AuthToken, b.AuthToken, StringComparison.Ordinal)
        && a.EnableRelicStats == b.EnableRelicStats
        && a.PollIntervalMs == b.PollIntervalMs
        && a.Delay == b.Delay
        && a.SeenPopups.SetEquals(b.SeenPopups);
}
