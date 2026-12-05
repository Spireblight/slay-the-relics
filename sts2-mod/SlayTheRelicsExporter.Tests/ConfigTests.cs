using System;
using System.IO;
using System.Text.Json;
using Xunit;

namespace SlayTheRelicsExporter.Tests;

[CollectionDefinition("StreConfigDir", DisableParallelization = true)]
public sealed class StreConfigDirCollection
{
}

[Collection("StreConfigDir")]
public class ConfigTests : IDisposable
{
    private readonly string _tempDir;

    public ConfigTests()
    {
        _tempDir = Path.Combine(Path.GetTempPath(), $"stre_test_{Guid.NewGuid():N}");
        Directory.CreateDirectory(_tempDir);
        Environment.SetEnvironmentVariable("STRE_CONFIG_DIR", _tempDir);
    }

    public void Dispose()
    {
        Environment.SetEnvironmentVariable("STRE_CONFIG_DIR", null);
        if (Directory.Exists(_tempDir))
            Directory.Delete(_tempDir, true);
    }

    [Fact]
    public void Load_NoExistingFile_ReturnsDefaults()
    {
        var config = Config.Load();

        Assert.Equal("", config.Channel);
        Assert.Equal("", config.AuthToken);
    }

    [Fact]
    public void Save_ThenLoad_RoundTripsCredentials()
    {
        var config = Config.Load();
        config.Channel = "testuser";
        config.AuthToken = "tok_abc123";
        config.Save();

        var reloaded = Config.Load();

        Assert.Equal("testuser", reloaded.Channel);
        Assert.Equal("tok_abc123", reloaded.AuthToken);
    }

    [Fact]
    public void Load_EmptyAuthToken_ReturnsFreshDefaults()
    {
        var configDir = Path.Combine(_tempDir, "SlayTheRelicsExporter");
        Directory.CreateDirectory(configDir);
        var configPath = Path.Combine(configDir, "config.json");
        var json = JsonSerializer.Serialize(new { Channel = "stale", AuthToken = "" });
        File.WriteAllText(configPath, json);

        var config = Config.Load();

        Assert.Equal("", config.Channel);
        Assert.Equal("", config.AuthToken);
    }

    [Fact]
    public void Save_CreatesDirectoryIfMissing()
    {
        var config = Config.Load();
        config.Channel = "newuser";
        config.AuthToken = "tok_new";

        var configDir = Path.Combine(_tempDir, "SlayTheRelicsExporter");
        if (Directory.Exists(configDir))
            Directory.Delete(configDir, true);

        config.Save();

        Assert.True(File.Exists(Path.Combine(configDir, "config.json")));
    }

    [Fact]
    public void Load_NoExistingFile_ReturnsDefaultSettings()
    {
        var config = Config.Load();

        Assert.Equal(1000, config.PollIntervalMs);
        Assert.Equal(150, config.Delay);
    }

    [Fact]
    public void Save_ThenLoad_RoundTripsSettings()
    {
        var config = Config.Load();
        config.PollIntervalMs = 2500;
        config.Delay = 400;
        config.Save();

        var reloaded = Config.Load();

        Assert.Equal(2500, reloaded.PollIntervalMs);
        Assert.Equal(400, reloaded.Delay);
    }

    [Fact]
    public void Settings_ClampsToBounds()
    {
        var config = new Config();

        config.PollIntervalMs = 50;
        Assert.Equal(200, config.PollIntervalMs);

        config.PollIntervalMs = 10000;
        Assert.Equal(5000, config.PollIntervalMs);

        config.Delay = -100;
        Assert.Equal(0, config.Delay);

        config.Delay = 20000;
        Assert.Equal(10000, config.Delay);
    }

    [Fact]
    public void Load_PreservesSettingsEvenWhenAuthTokenIsEmpty()
    {
        var configDir = Path.Combine(_tempDir, "SlayTheRelicsExporter");
        Directory.CreateDirectory(configDir);
        var configPath = Path.Combine(configDir, "config.json");
        var json = JsonSerializer.Serialize(new
        {
            Channel = "stale",
            AuthToken = "",
            PollIntervalMs = 2200,
            Delay = 350
        });
        File.WriteAllText(configPath, json);

        var config = Config.Load();

        Assert.Equal("", config.Channel);
        Assert.Equal("", config.AuthToken);
        Assert.Equal(2200, config.PollIntervalMs);
        Assert.Equal(350, config.Delay);
    }

    [Fact]
    public void DevConfig_IsolatedFromLiveConfig()
    {
        Assert.False(Config.DevConfigExists);

        var live = Config.Load();
        live.Channel = "live_user";
        live.AuthToken = "live_token";
        live.Save();

        Assert.False(Config.DevConfigExists);

        var dev = Config.Load(devMode: true);
        Assert.True(dev.IsDevConfig);
        Assert.True(Config.DevConfigExists);
        Assert.Equal(Config.DefaultDevBackendUrl, dev.BackendUrl);

        dev.Channel = "dev_user";
        dev.AuthToken = "dev_token";
        dev.Save();

        var reloadedLive = Config.Load();
        Assert.False(reloadedLive.IsDevConfig);
        Assert.Equal(Config.DefaultLiveBackendUrl, reloadedLive.BackendUrl);
        Assert.Equal("live_user", reloadedLive.Channel);
        Assert.Equal("live_token", reloadedLive.AuthToken);

        var reloadedDev = Config.Load(devMode: true);
        Assert.True(reloadedDev.IsDevConfig);
        Assert.Equal(Config.DefaultDevBackendUrl, reloadedDev.BackendUrl);
        Assert.Equal("dev_user", reloadedDev.Channel);
        Assert.Equal("dev_token", reloadedDev.AuthToken);
    }

    [Fact]
    public void Load_NoExistingFile_RelicStatsDisabledAndNoPopupsSeen()
    {
        var config = Config.Load();

        Assert.False(config.EnableRelicStats);
        Assert.Empty(config.SeenPopups);
        Assert.False(config.HasSeenPopup("built_in_relic_stats"));
    }

    [Fact]
    public void Save_ThenLoad_RoundTripsRelicStatsAndSeenPopups()
    {
        var config = Config.Load();
        config.EnableRelicStats = true;
        Assert.True(config.MarkPopupSeen("built_in_relic_stats"));
        Assert.False(config.MarkPopupSeen("built_in_relic_stats"));
        config.Save();

        var reloaded = Config.Load();

        Assert.True(reloaded.EnableRelicStats);
        Assert.True(reloaded.HasSeenPopup("built_in_relic_stats"));
        Assert.False(reloaded.HasSeenPopup("some_future_popup"));
    }

    [Fact]
    public void Load_LegacyOrNullSeenPopups_HandlesGracefully()
    {
        var configDir = Path.Combine(_tempDir, "SlayTheRelicsExporter");
        Directory.CreateDirectory(configDir);
        var configPath = Path.Combine(configDir, "config.json");
        File.WriteAllText(configPath, """
        {
          "Channel": "test",
          "AuthToken": "tok",
          "SeenPopups": null
        }
        """);

        var config = Config.Load();

        Assert.False(config.EnableRelicStats);
        Assert.NotNull(config.SeenPopups);
        Assert.Empty(config.SeenPopups);
        Assert.True(config.MarkPopupSeen("built_in_relic_stats"));
        Assert.True(config.HasSeenPopup("built_in_relic_stats"));
    }
}
