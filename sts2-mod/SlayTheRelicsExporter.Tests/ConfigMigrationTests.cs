using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Xunit;

namespace SlayTheRelicsExporter.Tests;

[Collection("StreConfigDir")]
public class ConfigMigrationTests : IDisposable
{
    private readonly string _rootDir;
    private readonly string _primaryDir;
    private readonly string _legacyRootDir;
    private readonly string _legacyConfigDir;
    private readonly DirectoryConfigStorage _diskPrimary;
    private readonly LegacyFileConfigReader _diskLegacy;
    private readonly List<string> _infoLogs = new();
    private readonly List<string> _warnLogs = new();
    private readonly List<string> _errorLogs = new();

    public ConfigMigrationTests()
    {
        _rootDir = Path.Combine(Path.GetTempPath(), $"stre_migration_test_{Guid.NewGuid():N}");
        _primaryDir = Path.Combine(_rootDir, "mod_storage");
        _legacyRootDir = Path.Combine(_rootDir, "legacy_appdata");
        _legacyConfigDir = Path.Combine(_legacyRootDir, "SlayTheRelicsExporter");
        Directory.CreateDirectory(_legacyConfigDir);

        _diskPrimary = new DirectoryConfigStorage(_primaryDir);
        _diskLegacy = new LegacyFileConfigReader(_legacyConfigDir);
    }

    public void Dispose()
    {
        Environment.SetEnvironmentVariable("STRE_CONFIG_DIR", null);
        Config.ConfigureStorage(new InMemoryConfigStorage(), legacyStorage: null);
        if (Directory.Exists(_rootDir))
            Directory.Delete(_rootDir, true);
    }

    private sealed class Snapshot
    {
        public required byte[] Bytes { get; init; }
        public required byte[] Sha256 { get; init; }
        public required DateTime LastWriteUtc { get; init; }
    }

    private static Snapshot CaptureSnapshot(string path)
    {
        var bytes = File.ReadAllBytes(path);
        return new Snapshot
        {
            Bytes = bytes,
            Sha256 = SHA256.HashData(bytes),
            LastWriteUtc = File.GetLastWriteTimeUtc(path),
        };
    }

    private static void AssertSnapshotUnchanged(string path, Snapshot before)
    {
        Assert.True(File.Exists(path), $"Legacy file was unexpectedly removed: {path}");
        var afterBytes = File.ReadAllBytes(path);
        var afterSha = SHA256.HashData(afterBytes);
        Assert.Equal(before.Bytes, afterBytes);
        Assert.Equal(before.Sha256, afterSha);
        Assert.Equal(before.LastWriteUtc, File.GetLastWriteTimeUtc(path));
    }

    private string WriteLegacyFile(string fileName, byte[] rawBytes)
    {
        var path = Path.Combine(_legacyConfigDir, fileName);
        File.WriteAllBytes(path, rawBytes);
        // Pin an older timestamp so any accidental write is immediately detectable.
        File.SetLastWriteTimeUtc(path, new DateTime(2025, 1, 15, 12, 0, 0, DateTimeKind.Utc));
        return path;
    }

    private string WriteLegacyText(string fileName, string content) =>
        WriteLegacyFile(fileName, Encoding.UTF8.GetBytes(content));

    private sealed class FaultInjectingPrimaryStorage : IConfigStorage
    {
        private readonly IConfigStorage _inner;

        public bool FailWriteWithFalse { get; set; }
        public bool ThrowOnWrite { get; set; }
        public bool CorruptNextWriteByTruncation { get; set; }
        public bool CorruptNextWriteByBitFlip { get; set; }
        public bool ReturnNullOnNextRead { get; set; }
        public bool ThrowOnNextRead { get; set; }

        public int WriteCount { get; private set; }
        public int DeleteCount { get; private set; }

        public FaultInjectingPrimaryStorage(IConfigStorage inner)
        {
            _inner = inner;
        }

        public bool Exists(string fileName) => _inner.Exists(fileName);

        public string? ReadText(string fileName)
        {
            if (ThrowOnNextRead)
            {
                ThrowOnNextRead = false;
                throw new IOException("Simulated readback failure");
            }
            if (ReturnNullOnNextRead)
            {
                ReturnNullOnNextRead = false;
                return null;
            }
            return _inner.ReadText(fileName);
        }

        public bool WriteText(string fileName, string content)
        {
            WriteCount++;
            if (ThrowOnWrite)
                throw new IOException("Simulated disk full");
            if (FailWriteWithFalse)
                return false;

            if (CorruptNextWriteByTruncation)
            {
                CorruptNextWriteByTruncation = false;
                return _inner.WriteText(fileName, content[..Math.Max(1, content.Length / 2)]);
            }

            if (CorruptNextWriteByBitFlip)
            {
                CorruptNextWriteByBitFlip = false;
                var corrupted = content.Replace("legacy_token", "corrupt_token", StringComparison.Ordinal);
                if (corrupted == content)
                    corrupted = content + " ";
                return _inner.WriteText(fileName, corrupted);
            }

            return _inner.WriteText(fileName, content);
        }

        public bool Copy(string fromFileName, string toFileName) => _inner.Copy(fromFileName, toFileName);

        public bool Delete(string fileName)
        {
            DeleteCount++;
            return _inner.Delete(fileName);
        }
    }

    private sealed class SpyReadOnlyLegacyStorage : IReadOnlyConfigStorage
    {
        private readonly IReadOnlyConfigStorage _inner;
        public Exception? ThrowOnExists { get; set; }
        public Exception? ThrowOnRead { get; set; }
        public int ExistsCallCount { get; private set; }
        public int ReadCallCount { get; private set; }

        public SpyReadOnlyLegacyStorage(IReadOnlyConfigStorage inner)
        {
            _inner = inner;
        }

        public bool Exists(string fileName)
        {
            ExistsCallCount++;
            if (ThrowOnExists != null)
                throw ThrowOnExists;
            return _inner.Exists(fileName);
        }

        public string? ReadText(string fileName)
        {
            ReadCallCount++;
            if (ThrowOnRead != null)
                throw ThrowOnRead;
            return _inner.ReadText(fileName);
        }
    }

    [Fact]
    public void Migrate_LiveConfig_CopiesVerbatimWithExactChecksumAndPreservesLegacy()
    {
        const string legacyJson = """
        {
          "BackendUrl": "https://custom.example.invalid",
          "Channel": "baalor_☆_test",
          "AuthToken": "tok_live_secret_123",
          "EnableRelicStats": true,
          "SeenPopups": ["built_in_relic_stats", "future_popup"],
          "PollIntervalMs": 600,
          "Delay": 2500,
          "FutureUnknownField": { "nested": 42 }
        }
        """;

        var legacyPath = WriteLegacyText(Config.LiveConfigFileName, legacyJson);
        var before = CaptureSnapshot(legacyPath);

        Config.ConfigureStorage(_diskPrimary, _diskLegacy, _infoLogs.Add, _warnLogs.Add, _errorLogs.Add);

        var loaded = Config.Load();

        Assert.Equal("https://custom.example.invalid", loaded.BackendUrl);
        Assert.Equal("baalor_☆_test", loaded.Channel);
        Assert.Equal("tok_live_secret_123", loaded.AuthToken);
        Assert.True(loaded.EnableRelicStats);
        Assert.True(loaded.HasSeenPopup("built_in_relic_stats"));
        Assert.True(loaded.HasSeenPopup("future_popup"));
        Assert.Equal(600, loaded.PollIntervalMs);
        Assert.Equal(2500, loaded.Delay);
        Assert.False(loaded.IsDevConfig);

        // Primary matches legacy bytes and SHA-256 verbatim (including FutureUnknownField).
        var migratedBytes = File.ReadAllBytes(_diskPrimary.PathFor(Config.LiveConfigFileName));
        Assert.Equal(before.Sha256, SHA256.HashData(migratedBytes));
        AssertSnapshotUnchanged(legacyPath, before);
        Assert.Empty(_errorLogs);
    }

    [Fact]
    public void Migrate_LegacyWithUtf8Bom_StripsBomCleanlyAndLeavesLegacyUntouched()
    {
        const string body = """
        {
          "Channel": "bom_user",
          "AuthToken": "bom_token",
          "EnableRelicStats": true
        }
        """;
        var rawWithBom = Encoding.UTF8.GetPreamble().Concat(Encoding.UTF8.GetBytes(body)).ToArray();
        var legacyPath = WriteLegacyFile(Config.LiveConfigFileName, rawWithBom);
        var before = CaptureSnapshot(legacyPath);

        Config.ConfigureStorage(_diskPrimary, _diskLegacy, _infoLogs.Add, _warnLogs.Add, _errorLogs.Add);

        var loaded = Config.Load();

        Assert.Equal("bom_user", loaded.Channel);
        Assert.Equal("bom_token", loaded.AuthToken);
        Assert.True(loaded.EnableRelicStats);
        Assert.True(_diskPrimary.Exists(Config.LiveConfigFileName));
        Assert.Equal(body, _diskPrimary.ReadText(Config.LiveConfigFileName));
        AssertSnapshotUnchanged(legacyPath, before);
        Assert.Empty(_errorLogs);
    }

    [Fact]
    public void Migrate_DevConfig_IsolatedFromLiveAndDetectedBeforeAndAfterMigration()
    {
        var legacyLivePath = WriteLegacyText(Config.LiveConfigFileName, """
        { "Channel": "live_c", "AuthToken": "live_t" }
        """);
        var legacyDevPath = WriteLegacyText(Config.DevConfigFileName, """
        { "BackendUrl": "http://localhost:9999", "Channel": "dev_c", "AuthToken": "dev_t" }
        """);
        var liveSnap = CaptureSnapshot(legacyLivePath);
        var devSnap = CaptureSnapshot(legacyDevPath);

        Config.ConfigureStorage(_diskPrimary, _diskLegacy, _infoLogs.Add, _warnLogs.Add, _errorLogs.Add);

        // DevConfigExists must detect legacy dev config before loading it.
        Assert.True(Config.DevConfigExists);

        var live = Config.Load(devMode: false);
        var dev = Config.Load(devMode: true);

        Assert.Equal("live_c", live.Channel);
        Assert.False(live.IsDevConfig);
        Assert.Equal("http://localhost:9999", dev.BackendUrl);
        Assert.Equal("dev_c", dev.Channel);
        Assert.True(dev.IsDevConfig);
        Assert.True(Config.DevConfigExists);

        AssertSnapshotUnchanged(legacyLivePath, liveSnap);
        AssertSnapshotUnchanged(legacyDevPath, devSnap);
    }

    [Fact]
    public void Load_RepeatedCalls_IdempotentAndNeverTouchesLegacyAfterFirstMigration()
    {
        const string legacyJson = """
        { "Channel": "idempotent_user", "AuthToken": "idempotent_tok", "PollIntervalMs": 800 }
        """;
        var legacyPath = WriteLegacyText(Config.LiveConfigFileName, legacyJson);
        var before = CaptureSnapshot(legacyPath);

        var primarySpy = new FaultInjectingPrimaryStorage(_diskPrimary);
        var legacySpy = new SpyReadOnlyLegacyStorage(_diskLegacy);
        Config.ConfigureStorage(primarySpy, legacySpy, _infoLogs.Add, _warnLogs.Add, _errorLogs.Add);

        var first = Config.Load();
        var primaryShaAfterFirst = SHA256.HashData(File.ReadAllBytes(_diskPrimary.PathFor(Config.LiveConfigFileName)));

        Assert.Equal(1, primarySpy.WriteCount);
        Assert.Equal(1, legacySpy.ReadCallCount);

        for (int i = 0; i < 10; i++)
        {
            var next = Config.Load();
            Assert.Equal(first.Channel, next.Channel);
            Assert.Equal(first.AuthToken, next.AuthToken);
            Assert.Equal(first.PollIntervalMs, next.PollIntervalMs);
        }

        Assert.Equal(1, primarySpy.WriteCount);
        Assert.Equal(1, legacySpy.ReadCallCount);
        Assert.Equal(1, legacySpy.ExistsCallCount);
        Assert.Equal(primaryShaAfterFirst, SHA256.HashData(File.ReadAllBytes(_diskPrimary.PathFor(Config.LiveConfigFileName))));
        AssertSnapshotUnchanged(legacyPath, before);
    }

    [Fact]
    public void Conflict_PrimaryAndLegacyBothExist_PrimaryWinsAndSaveNeverTouchesLegacy()
    {
        var legacyPath = WriteLegacyText(Config.LiveConfigFileName, """
        { "Channel": "old_user", "AuthToken": "old_tok", "Delay": 100 }
        """);
        var before = CaptureSnapshot(legacyPath);

        _diskPrimary.WriteText(Config.LiveConfigFileName, """
        { "Channel": "new_user", "AuthToken": "new_tok", "Delay": 900 }
        """);

        var legacySpy = new SpyReadOnlyLegacyStorage(_diskLegacy);
        Config.ConfigureStorage(_diskPrimary, legacySpy, _infoLogs.Add, _warnLogs.Add, _errorLogs.Add);

        var loaded = Config.Load();
        Assert.Equal("new_user", loaded.Channel);
        Assert.Equal("new_tok", loaded.AuthToken);
        Assert.Equal(900, loaded.Delay);
        Assert.Equal(0, legacySpy.ExistsCallCount);
        Assert.Equal(0, legacySpy.ReadCallCount);

        loaded.Delay = 1200;
        loaded.Save();

        var reloaded = Config.Load();
        Assert.Equal(1200, reloaded.Delay);
        AssertSnapshotUnchanged(legacyPath, before);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void Fault_LegacyReadThrows_DoesNotMaskLegacyAndRecoversWhenCleared(bool throwOnExists)
    {
        var legacyPath = WriteLegacyText(Config.LiveConfigFileName, """
        { "Channel": "locked_user", "AuthToken": "locked_tok" }
        """);
        var before = CaptureSnapshot(legacyPath);

        var legacySpy = new SpyReadOnlyLegacyStorage(_diskLegacy);
        if (throwOnExists)
            legacySpy.ThrowOnExists = new UnauthorizedAccessException("Access denied");
        else
            legacySpy.ThrowOnRead = new IOException("Sharing violation");

        Config.ConfigureStorage(_diskPrimary, legacySpy, _infoLogs.Add, _warnLogs.Add, _errorLogs.Add);

        var fallback = Config.Load();
        Assert.Equal("", fallback.AuthToken);
        Assert.False(_diskPrimary.Exists(Config.LiveConfigFileName));
        Assert.NotEmpty(_warnLogs);
        AssertSnapshotUnchanged(legacyPath, before);

        // Once the transient OS lock clears, the next Load migrates cleanly.
        legacySpy.ThrowOnExists = null;
        legacySpy.ThrowOnRead = null;

        var recovered = Config.Load();
        Assert.Equal("locked_user", recovered.Channel);
        Assert.Equal("locked_tok", recovered.AuthToken);
        Assert.True(_diskPrimary.Exists(Config.LiveConfigFileName));
        AssertSnapshotUnchanged(legacyPath, before);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void Fault_PrimaryWriteFails_ReturnsLegacyInMemoryAndRetriesNextLaunch(bool throwInsteadOfFalse)
    {
        var legacyPath = WriteLegacyText(Config.LiveConfigFileName, """
        { "Channel": "write_fail_user", "AuthToken": "write_fail_tok", "EnableRelicStats": true }
        """);
        var before = CaptureSnapshot(legacyPath);

        var primaryFaulty = new FaultInjectingPrimaryStorage(_diskPrimary)
        {
            FailWriteWithFalse = !throwInsteadOfFalse,
            ThrowOnWrite = throwInsteadOfFalse,
        };
        Config.ConfigureStorage(primaryFaulty, _diskLegacy, _infoLogs.Add, _warnLogs.Add, _errorLogs.Add);

        var sessionConfig = Config.Load();
        Assert.Equal("write_fail_user", sessionConfig.Channel);
        Assert.Equal("write_fail_tok", sessionConfig.AuthToken);
        Assert.True(sessionConfig.EnableRelicStats);
        Assert.False(_diskPrimary.Exists(Config.LiveConfigFileName));
        Assert.NotEmpty(_warnLogs);
        AssertSnapshotUnchanged(legacyPath, before);

        // Clear fault and verify next launch completes durable migration.
        primaryFaulty.FailWriteWithFalse = false;
        primaryFaulty.ThrowOnWrite = false;

        var migrated = Config.Load();
        Assert.Equal("write_fail_user", migrated.Channel);
        Assert.Equal("write_fail_tok", migrated.AuthToken);
        Assert.True(_diskPrimary.Exists(Config.LiveConfigFileName));
        AssertSnapshotUnchanged(legacyPath, before);
    }

    [Theory]
    [InlineData("truncate")]
    [InlineData("bitflip")]
    [InlineData("readback_null")]
    [InlineData("readback_throw")]
    public void Fault_WriteCorruptionOrReadbackFailure_RevertsPrimaryAndRecovers(string mode)
    {
        var legacyPath = WriteLegacyText(Config.LiveConfigFileName, """
        { "Channel": "integrity_user", "AuthToken": "legacy_token", "Delay": 450 }
        """);
        var before = CaptureSnapshot(legacyPath);

        var primaryFaulty = new FaultInjectingPrimaryStorage(_diskPrimary)
        {
            CorruptNextWriteByTruncation = mode == "truncate",
            CorruptNextWriteByBitFlip = mode == "bitflip",
            ReturnNullOnNextRead = mode == "readback_null",
            ThrowOnNextRead = mode == "readback_throw",
        };
        Config.ConfigureStorage(primaryFaulty, _diskLegacy, _infoLogs.Add, _warnLogs.Add, _errorLogs.Add);

        var sessionConfig = Config.Load();

        // Session still receives the valid legacy config in memory.
        Assert.Equal("integrity_user", sessionConfig.Channel);
        Assert.Equal("legacy_token", sessionConfig.AuthToken);
        Assert.Equal(450, sessionConfig.Delay);

        // Corrupt/unverified primary was rolled back so it cannot mask legacy on next launch.
        Assert.False(_diskPrimary.Exists(Config.LiveConfigFileName));
        Assert.True(primaryFaulty.DeleteCount >= 1);
        Assert.NotEmpty(_errorLogs);
        AssertSnapshotUnchanged(legacyPath, before);

        // Subsequent clean Load succeeds and persists verified primary.
        var clean = Config.Load();
        Assert.Equal("integrity_user", clean.Channel);
        Assert.Equal("legacy_token", clean.AuthToken);
        Assert.Equal(450, clean.Delay);
        Assert.True(_diskPrimary.Exists(Config.LiveConfigFileName));
        AssertSnapshotUnchanged(legacyPath, before);
    }

    [Theory]
    [InlineData("{ truncated")]
    [InlineData("not json at all")]
    [InlineData("null")]
    [InlineData("[]")]
    [InlineData("   ")]
    public void CorruptLegacy_DoesNotTouchLegacyOrMaskWithBlankPrimary(string corruptPayload)
    {
        var legacyPath = WriteLegacyText(Config.LiveConfigFileName, corruptPayload);
        var before = CaptureSnapshot(legacyPath);

        Config.ConfigureStorage(_diskPrimary, _diskLegacy, _infoLogs.Add, _warnLogs.Add, _errorLogs.Add);

        var config = Config.Load();

        Assert.Equal(Config.DefaultLiveBackendUrl, config.BackendUrl);
        Assert.Equal("", config.AuthToken);
        Assert.False(_diskPrimary.Exists(Config.LiveConfigFileName));
        Assert.NotEmpty(_warnLogs);
        AssertSnapshotUnchanged(legacyPath, before);

        // If the user repairs the legacy file, the next launch migrates it.
        WriteLegacyText(Config.LiveConfigFileName, """
        { "Channel": "repaired", "AuthToken": "tok_repaired" }
        """);
        var repaired = Config.Load();
        Assert.Equal("repaired", repaired.Channel);
        Assert.Equal("tok_repaired", repaired.AuthToken);
        Assert.True(_diskPrimary.Exists(Config.LiveConfigFileName));
    }

    [Fact]
    public void CorruptPrimary_WithValidLegacy_BacksUpCorruptPrimaryAndRecoversFromLegacy()
    {
        const string corruptPrimary = "{ broken json";
        _diskPrimary.WriteText(Config.LiveConfigFileName, corruptPrimary);

        var legacyPath = WriteLegacyText(Config.LiveConfigFileName, """
        { "Channel": "recovered_user", "AuthToken": "recovered_tok", "PollIntervalMs": 700 }
        """);
        var before = CaptureSnapshot(legacyPath);

        Config.ConfigureStorage(_diskPrimary, _diskLegacy, _infoLogs.Add, _warnLogs.Add, _errorLogs.Add);

        var loaded = Config.Load();

        Assert.Equal("recovered_user", loaded.Channel);
        Assert.Equal("recovered_tok", loaded.AuthToken);
        Assert.Equal(700, loaded.PollIntervalMs);
        Assert.True(_diskPrimary.Exists(Config.LiveCorruptBackupFileName));
        Assert.Equal(corruptPrimary, _diskPrimary.ReadText(Config.LiveCorruptBackupFileName));
        Assert.Equal(before.Sha256, SHA256.HashData(File.ReadAllBytes(_diskPrimary.PathFor(Config.LiveConfigFileName))));
        AssertSnapshotUnchanged(legacyPath, before);
    }

    [Fact]
    public void CorruptPrimary_WithoutLegacy_BacksUpCorruptPrimaryAndReturnsDefaults()
    {
        const string corruptPrimary = "{ broken json";
        _diskPrimary.WriteText(Config.LiveConfigFileName, corruptPrimary);

        Config.ConfigureStorage(_diskPrimary, _diskLegacy, _infoLogs.Add, _warnLogs.Add, _errorLogs.Add);

        var loaded = Config.Load();

        Assert.Equal(Config.DefaultLiveBackendUrl, loaded.BackendUrl);
        Assert.Equal("", loaded.AuthToken);
        Assert.True(_diskPrimary.Exists(Config.LiveCorruptBackupFileName));
        Assert.Equal(corruptPrimary, _diskPrimary.ReadText(Config.LiveCorruptBackupFileName));
        Assert.False(_diskPrimary.Exists(Config.LiveConfigFileName));
    }

    [Fact]
    public async Task ConcurrentLoad_OnInitialMiss_MigratesSafelyWithConsistentResults()
    {
        const string legacyJson = """
        { "Channel": "concurrent_user", "AuthToken": "concurrent_tok", "Delay": 300 }
        """;
        var legacyPath = WriteLegacyText(Config.LiveConfigFileName, legacyJson);
        var before = CaptureSnapshot(legacyPath);

        var primarySpy = new FaultInjectingPrimaryStorage(_diskPrimary);
        Config.ConfigureStorage(primarySpy, _diskLegacy, _infoLogs.Add, _warnLogs.Add, _errorLogs.Add);

        var tasks = Enumerable.Range(0, 16)
            .Select(_ => Task.Run(() => Config.Load()))
            .ToArray();

        var results = await Task.WhenAll(tasks);

        Assert.Equal(1, primarySpy.WriteCount);
        foreach (var item in results)
        {
            Assert.Equal("concurrent_user", item.Channel);
            Assert.Equal("concurrent_tok", item.AuthToken);
            Assert.Equal(300, item.Delay);
        }
        Assert.Equal(before.Sha256, SHA256.HashData(File.ReadAllBytes(_diskPrimary.PathFor(Config.LiveConfigFileName))));
        AssertSnapshotUnchanged(legacyPath, before);
    }

    [Fact]
    public void LegacyFileConfigReader_UsesStreConfigDirEnvironmentVariable()
    {
        WriteLegacyText(Config.LiveConfigFileName, """
        { "Channel": "env_user", "AuthToken": "env_tok" }
        """);
        Environment.SetEnvironmentVariable("STRE_CONFIG_DIR", _legacyRootDir);

        var envReader = new LegacyFileConfigReader();
        Config.ConfigureStorage(_diskPrimary, envReader, _infoLogs.Add, _warnLogs.Add, _errorLogs.Add);

        var loaded = Config.Load();
        Assert.Equal("env_user", loaded.Channel);
        Assert.Equal("env_tok", loaded.AuthToken);
    }
}
