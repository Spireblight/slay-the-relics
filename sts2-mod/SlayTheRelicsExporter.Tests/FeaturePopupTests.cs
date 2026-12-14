using System;
using System.IO;
using SlayTheRelicsExporter.Popups;
using Xunit;

namespace SlayTheRelicsExporter.Tests;

[Collection("StreConfigDir")]
public class FeaturePopupTests : IDisposable
{
    private readonly string _tempDir;

    public FeaturePopupTests()
    {
        _tempDir = Path.Combine(Path.GetTempPath(), $"stre_popup_test_{Guid.NewGuid():N}");
        Directory.CreateDirectory(_tempDir);
        Config.ConfigureStorage(new DirectoryConfigStorage(_tempDir), legacyStorage: null);
    }

    public void Dispose()
    {
        Config.ConfigureStorage(new InMemoryConfigStorage(), legacyStorage: null);
        if (Directory.Exists(_tempDir))
            Directory.Delete(_tempDir, true);
    }

    [Fact]
    public void DefaultQueue_FirstRun_ShowsBuiltInRelicStatsPopupOnce()
    {
        var queue = FeaturePopupQueue.CreateDefault();
        var config = Config.Load();

        var first = queue.GetNextUnseen(config);

        Assert.NotNull(first);
        Assert.Equal(FeaturePopupIds.BuiltInRelicStats, first!.Id);
        Assert.Contains("Slay the Relics now has built-in relic stats, enable?", first.Body);
        Assert.Contains("mod settings menu", first.Body);

        queue.Resolve(config, first, accepted: true);

        Assert.True(config.EnableRelicStats);
        Assert.True(config.HasSeenPopup(FeaturePopupIds.BuiltInRelicStats));
        Assert.Null(queue.GetNextUnseen(config));

        var reloaded = Config.Load();
        Assert.True(reloaded.EnableRelicStats);
        Assert.True(reloaded.HasSeenPopup(FeaturePopupIds.BuiltInRelicStats));
        Assert.Null(queue.GetNextUnseen(reloaded));
    }

    [Fact]
    public void DefaultQueue_Declined_DisablesRelicStatsAndMarksSeen()
    {
        var queue = FeaturePopupQueue.CreateDefault();
        var config = Config.Load();
        config.EnableRelicStats = true;

        var first = queue.GetNextUnseen(config);
        Assert.NotNull(first);

        queue.Resolve(config, first!, accepted: false);

        Assert.False(config.EnableRelicStats);
        Assert.True(config.HasSeenPopup(FeaturePopupIds.BuiltInRelicStats));
        Assert.Null(queue.GetNextUnseen(config));

        var reloaded = Config.Load();
        Assert.False(reloaded.EnableRelicStats);
        Assert.True(reloaded.HasSeenPopup(FeaturePopupIds.BuiltInRelicStats));
    }

    [Fact]
    public void Queue_FuturePopups_ShowInOrderWithoutRepeatingSeenOnes()
    {
        var queue = FeaturePopupQueue.CreateDefault();
        queue.Register(new FeaturePopupDefinition(
            Id: "future_feature_v2",
            Title: "Future Feature",
            Body: "Try the new feature?"));

        var config = Config.Load();
        config.MarkPopupSeen(FeaturePopupIds.BuiltInRelicStats);
        config.Save();

        var next = queue.GetNextUnseen(config);
        Assert.NotNull(next);
        Assert.Equal("future_feature_v2", next!.Id);

        queue.Resolve(config, next, accepted: true);
        Assert.Null(queue.GetNextUnseen(config));
    }

    [Fact]
    public void Queue_UnresolvedPopup_RemainsPendingAcrossReload()
    {
        var queue = FeaturePopupQueue.CreateDefault();
        var config = Config.Load();

        var pending = queue.GetNextUnseen(config);
        Assert.NotNull(pending);

        var reloaded = Config.Load();
        var stillPending = queue.GetNextUnseen(reloaded);
        Assert.NotNull(stillPending);
        Assert.Equal(FeaturePopupIds.BuiltInRelicStats, stillPending!.Id);
    }
}
