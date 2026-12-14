// Derived in part from StsRelicStats (MIT License, Copyright (c) 2020 ForgottenArbiter). See LICENSE-RelicStats.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.Screens.RunHistoryScreen;
using MegaCrit.Sts2.Core.Runs;
using MegaCrit.Sts2.Core.Saves;
using MegaCrit.Sts2.Core.Saves.Managers;
using SlayTheRelicsExporter.RelicStats.Core;
using SlayTheRelicsExporter.RelicStats.Framework;

namespace SlayTheRelicsExporter.RelicStats;

internal sealed class RunHistoryRelicContext
{
    public RunRelicStatsStore? Store { get; }
    public ulong PlayerId { get; }
    public IReadOnlySet<string> OwnedRelicEntries { get; }

    public RunHistoryRelicContext(RunRelicStatsStore? store, ulong playerId, IReadOnlySet<string> ownedRelicEntries)
    {
        Store = store;
        PlayerId = playerId;
        OwnedRelicEntries = ownedRelicEntries;
    }
}

internal sealed class CachedRunHistoryStats
{
    public RunRelicStatsStore? Store { get; }

    public CachedRunHistoryStats(RunRelicStatsStore? store)
    {
        Store = store;
    }
}

internal static class RelicStatsManager
{
    private static readonly FieldInfo? RelicOwnerField =
        AccessTools.Field(typeof(RelicModel), "_owner");

    private static readonly FieldInfo? NRunHistoryHistoryField =
        AccessTools.Field(typeof(NRunHistory), "_history");

    private static readonly FieldInfo? NRunHistorySelectedPlayerIconField =
        AccessTools.Field(typeof(NRunHistory), "_selectedPlayerIcon");

    private static readonly FieldInfo? SaveManagerRunHistoryField =
        AccessTools.Field(typeof(SaveManager), "_runHistorySaveManager");

    private static readonly FieldInfo? RunHistorySaveStoreField =
        AccessTools.Field(typeof(RunHistorySaveManager), "_saveStore");

    private static readonly PropertyInfo? RunHistoryPathProp =
        AccessTools.Property(typeof(RunHistorySaveManager), "HistoryPath");

    private static readonly FieldInfo? HoverTipTitleField =
        FindBackingField(typeof(HoverTip), "Title");

    private static readonly FieldInfo? HoverTipDescField =
        FindBackingField(typeof(HoverTip), "Description");

    private static readonly FieldInfo? HoverTipIdField =
        FindBackingField(typeof(HoverTip), "Id");

    private static readonly ConditionalWeakTable<SerializableRun, RunRelicStatsStore> StagedSaveStores = new();
    private static readonly ConditionalWeakTable<RunHistory, CachedRunHistoryStats> RunHistoryStores = new();
    private static readonly ConditionalWeakTable<RelicModel, RunHistoryRelicContext> RunHistoryRelicContexts = new();

    private static RunRelicStatsStore _activeRunStore = new();
    private static WeakReference<NRunHistory>? _activeRunHistoryScreen;
    private static RunHistory? _currentDisplayedRunHistory;
    private static RunHistoryPlayer? _currentDisplayedRunHistoryPlayer;
    private static (ISaveStore SaveStore, string HistoryPath)? _sessionHistoryStore;
    private static CancellationTokenSource? _preloadCts;
    private static RunHistory? _preloadHistory;
    private static Task? _preloadTask;

    [ThreadStatic]
    private static RunRelicStatsStore? _pendingHistoryStore;

    public static RunRelicStatsStore ActiveRunStore => _activeRunStore;
    public static bool IsEnabled => SlayTheRelicsExporterMod.CurrentConfig?.EnableRelicStats == true;
    public static bool IsTrackingActive => IsEnabled && RunManager.Instance.IsInProgress;

    public static void SyncEnabledState() => RelicTrackerRegistry.SetEnabled(IsEnabled);

    private static FieldInfo? FindBackingField(Type type, string propertyName)
    {
        var exact = type.GetField($"<{propertyName}>k__BackingField", BindingFlags.Instance | BindingFlags.NonPublic);
        if (exact != null) return exact;

        foreach (var field in type.GetFields(BindingFlags.Instance | BindingFlags.NonPublic))
        {
            if (field.Name.Contains($"<{propertyName}>", StringComparison.Ordinal))
                return field;
        }
        return null;
    }

    public static void ResetForNewRun(IRunState? runState)
    {
        _activeRunStore = new RunRelicStatsStore();
        ActiveModelStack.Clear();
        RelicTrackerRegistry.NotifyCombatStarted();
        if (runState == null) return;

        foreach (var player in runState.Players)
        {
            RegisterPlayerExistingRelics(player, _activeRunStore);
        }
    }

    public static void RestoreFromSave(SerializableRun save, IRunState? runState)
    {
        ActiveModelStack.Clear();
        RelicTrackerRegistry.NotifyCombatStarted();
        if (StagedSaveStores.TryGetValue(save, out var staged))
        {
            _activeRunStore = staged.Clone();
            StagedSaveStores.Remove(save);
        }
        else
        {
            _activeRunStore = new RunRelicStatsStore();
        }

        if (runState == null) return;

        foreach (var player in runState.Players)
        {
            RegisterPlayerExistingRelics(player, _activeRunStore);
        }
    }

    private static void RegisterPlayerExistingRelics(Player player, RunRelicStatsStore store)
    {
        foreach (var relic in player.Relics)
        {
            store.RecordRelicObtained(player.NetId, relic.Id.Entry);
            RelicTrackerRegistry.NotifyRelicObtained(player, relic, store);
        }
    }

    public static void StageLoadedSave(SerializableRun save, JsonElement? statsElement)
    {
        if (statsElement == null) return;
        var store = RunRelicStatsStore.FromJsonElement(statsElement.Value);
        StagedSaveStores.AddOrUpdate(save, store);
    }

    public static RunRelicStatsStore GetStoreForSave(SerializableRun save)
    {
        if (StagedSaveStores.TryGetValue(save, out var staged))
        {
            return staged;
        }
        return _activeRunStore;
    }

    public static RunRelicStatsStore? PendingHistoryStore => _pendingHistoryStore;

    public static RunRelicStatsStore? TryGetStoreForHistory(SerializableRun save)
    {
        if (StagedSaveStores.TryGetValue(save, out var staged))
        {
            return staged;
        }
        return RunManager.Instance.IsInProgress ? _activeRunStore : null;
    }

    public static RunRelicStatsStore? PushPendingHistoryStore(RunRelicStatsStore? store)
    {
        var previous = _pendingHistoryStore;
        _pendingHistoryStore = store;
        return previous;
    }

    public static void PopPendingHistoryStore(RunRelicStatsStore? previous)
    {
        _pendingHistoryStore = previous;
    }

    public static void StageLoadedRunHistory(RunHistory history, JsonElement? statsElement)
    {
        var store = statsElement != null ? RunRelicStatsStore.FromJsonElement(statsElement.Value) : null;
        RunHistoryStores.AddOrUpdate(history, new CachedRunHistoryStats(store));
    }

    public static void SetActiveRunHistoryScreen(NRunHistory? screen)
    {
        _activeRunHistoryScreen = screen != null ? new WeakReference<NRunHistory>(screen) : null;
        if (screen != null)
        {
            _sessionHistoryStore = TryResolveHistoryStore();
        }
    }

    public static void ClearActiveRunHistoryScreen(NRunHistory screen)
    {
        if (_activeRunHistoryScreen != null &&
            _activeRunHistoryScreen.TryGetTarget(out var current) &&
            ReferenceEquals(current, screen))
        {
            CancelPreload();
            _activeRunHistoryScreen = null;
            _currentDisplayedRunHistory = null;
            _currentDisplayedRunHistoryPlayer = null;
            _sessionHistoryStore = null;
        }
    }

    public static void SetCurrentDisplayedRunHistory(RunHistory? history)
    {
        _currentDisplayedRunHistory = history;
        _currentDisplayedRunHistoryPlayer = null;
        CancelPreload();

        if (IsEnabled && history != null && !RunHistoryStores.TryGetValue(history, out _))
        {
            StartOffThreadPreload(history);
        }
    }

    public static void SetCurrentDisplayedRunHistoryPlayer(RunHistoryPlayer? player)
    {
        _currentDisplayedRunHistoryPlayer = player;
    }

    private static (ISaveStore SaveStore, string HistoryPath)? TryResolveHistoryStore()
    {
        try
        {
            if (SaveManagerRunHistoryField?.GetValue(SaveManager.Instance) is not RunHistorySaveManager historyManager)
                return null;

            var saveStore = RunHistorySaveStoreField?.GetValue(historyManager) as ISaveStore;
            string? historyPath = RunHistoryPathProp?.GetValue(historyManager) as string;
            if (saveStore == null || string.IsNullOrEmpty(historyPath))
                return null;

            return (saveStore, historyPath);
        }
        catch (Exception ex)
        {
            Log.Warn($"[SlayTheRelicsExporter] Could not resolve run history store: {ex.Message}");
            return null;
        }
    }

    private static string CombineSavePath(string dir, string fileName) =>
        $"{dir.TrimEnd('/', '\\')}/{fileName}";

    private static void CancelPreload()
    {
        var cts = _preloadCts;
        _preloadCts = null;
        _preloadHistory = null;
        _preloadTask = null;
        if (cts != null)
        {
            try
            {
                cts.Cancel();
            }
            catch
            {
                // Ignore cancellation exceptions
            }
        }
    }

    private static void StartOffThreadPreload(RunHistory history)
    {
        CancelPreload();

        var resolved = _sessionHistoryStore ?? TryResolveHistoryStore();
        if (resolved == null)
            return;

        var (saveStore, historyPath) = resolved.Value;
        string fileName = $"{history.StartTime}.run";
        string filePath = CombineSavePath(historyPath, fileName);
        var cts = new CancellationTokenSource();
        var ct = cts.Token;
        _preloadCts = cts;
        _preloadHistory = history;
        _preloadTask = Task.Run(() => PreloadRunHistoryStatsWorkerAsync(history, saveStore, filePath, fileName, ct), ct);
    }

    private static async Task PreloadRunHistoryStatsWorkerAsync(
        RunHistory history,
        ISaveStore saveStore,
        string filePath,
        string fileName,
        CancellationToken ct)
    {
        try
        {
            ct.ThrowIfCancellationRequested();
            if (!saveStore.FileExists(filePath))
            {
                RunHistoryStores.AddOrUpdate(history, new CachedRunHistoryStats(null));
                return;
            }

            string? raw = await saveStore.ReadFileAsync(filePath).ConfigureAwait(false);
            ct.ThrowIfCancellationRequested();

            var statsEl = string.IsNullOrWhiteSpace(raw) ? null : SaveJsonInjector.ExtractRelicStats(raw);
            var store = statsEl != null ? RunRelicStatsStore.FromJsonElement(statsEl.Value) : null;
            RunHistoryStores.AddOrUpdate(history, new CachedRunHistoryStats(store));
        }
        catch (OperationCanceledException)
        {
            // Rapid run flip or Run History closed; discard silently.
        }
        catch (Exception ex)
        {
            Log.Warn($"[SlayTheRelicsExporter] Failed to preload relic stats from {fileName}: {ex.Message}");
        }
    }

    internal static JsonElement? TryReadRunHistoryStats(RunHistorySaveManager manager, string fileName)
    {
        try
        {
            var saveStore = RunHistorySaveStoreField?.GetValue(manager) as ISaveStore;
            string? historyPath = RunHistoryPathProp?.GetValue(manager) as string;
            if (saveStore == null || string.IsNullOrEmpty(historyPath))
                return null;

            string filePath = CombineSavePath(historyPath, fileName);
            if (!saveStore.FileExists(filePath))
                return null;

            string? raw = saveStore.ReadFile(filePath);
            return string.IsNullOrWhiteSpace(raw) ? null : SaveJsonInjector.ExtractRelicStats(raw);
        }
        catch (Exception ex)
        {
            Log.Warn($"[SlayTheRelicsExporter] Failed to extract relic stats from run history {fileName}: {ex.Message}");
            return null;
        }
    }

    private static RunRelicStatsStore? GetOrLoadRunHistoryStore(RunHistory history)
    {
        if (RunHistoryStores.TryGetValue(history, out var cached))
            return cached.Store;

        if (!ReferenceEquals(_preloadHistory, history) || _preloadTask == null)
        {
            StartOffThreadPreload(history);
        }

        if (ReferenceEquals(_preloadHistory, history) && _preloadTask != null)
        {
            try
            {
                _preloadTask.Wait(50);
            }
            catch (AggregateException)
            {
                // Logged/ignored by worker
            }
            catch (OperationCanceledException)
            {
                // Ignored
            }

            if (RunHistoryStores.TryGetValue(history, out cached))
                return cached.Store;

            return null;
        }

        // Fallback safety net only if globalized history directory could not be resolved
        RunRelicStatsStore? loaded = null;
        if (SaveManagerRunHistoryField?.GetValue(SaveManager.Instance) is RunHistorySaveManager historyManager)
        {
            var statsEl = TryReadRunHistoryStats(historyManager, $"{history.StartTime}.run");
            if (statsEl != null)
            {
                loaded = RunRelicStatsStore.FromJsonElement(statsEl.Value);
            }
        }

        RunHistoryStores.AddOrUpdate(history, new CachedRunHistoryStats(loaded));
        return loaded;
    }

    private static RunHistory? GetActiveDisplayedRunHistory()
    {
        if (_activeRunHistoryScreen != null &&
            _activeRunHistoryScreen.TryGetTarget(out var screen) &&
            GodotObject.IsInstanceValid(screen) &&
            screen.IsVisibleInTree() &&
            NRunHistoryHistoryField?.GetValue(screen) is RunHistory liveHistory)
        {
            return liveHistory;
        }

        return _currentDisplayedRunHistory;
    }

    private static RunHistoryPlayer? GetActiveDisplayedRunHistoryPlayer(RunHistory history, RelicModel relic)
    {
        var owner = TryGetRelicOwner(relic);
        if (owner != null)
        {
            var match = history.Players.FirstOrDefault(p => p.Id == owner.NetId);
            if (match != null) return match;
        }

        if (_activeRunHistoryScreen != null &&
            _activeRunHistoryScreen.TryGetTarget(out var screen) &&
            GodotObject.IsInstanceValid(screen) &&
            NRunHistorySelectedPlayerIconField?.GetValue(screen) is NRunHistoryPlayerIcon icon &&
            icon.Player != null &&
            history.Players.Contains(icon.Player))
        {
            return icon.Player;
        }

        if (_currentDisplayedRunHistoryPlayer != null && history.Players.Contains(_currentDisplayedRunHistoryPlayer))
            return _currentDisplayedRunHistoryPlayer;

        return history.Players.Count == 1 ? history.Players[0] : null;
    }

    public static void RegisterRunHistoryRelics(Player player, IEnumerable<RelicModel> relics)
    {
        if (!IsEnabled) return;

        var history = GetActiveDisplayedRunHistory();
        var store = history != null ? GetOrLoadRunHistoryStore(history) : null;

        var list = relics.ToList();
        var ownedEntries = new HashSet<string>(list.Select(r => r.Id.Entry), StringComparer.Ordinal);
        var ctx = new RunHistoryRelicContext(store, player.NetId, ownedEntries);

        foreach (var relic in list)
        {
            RunHistoryRelicContexts.AddOrUpdate(relic, ctx);
        }
    }

    public static void OnCombatStarted(IEnumerable<Player> players)
    {
        ActiveModelStack.Clear();
        RelicTrackerRegistry.NotifyCombatStarted();
        foreach (var player in players)
        {
            _activeRunStore.GetOrCreatePlayer(player.NetId).BattleCount += 1;
        }
    }

    public static void OnPlayerTurnStarted(Player player)
    {
        _activeRunStore.GetOrCreatePlayer(player.NetId).TurnCount += 1;
    }

    public static void OnRelicObtained(Player player, RelicModel relic)
    {
        _activeRunStore.RecordRelicObtained(player.NetId, relic.Id.Entry);
        RelicTrackerRegistry.NotifyRelicObtained(player, relic, _activeRunStore);
    }

    public static Player? TryGetRelicOwner(RelicModel relic)
    {
        if (!relic.IsMutable) return null;
        return RelicOwnerField?.GetValue(relic) as Player;
    }

    private static string FormatEntry(
        string relicEntry,
        PlayerRelicStatsData playerData,
        IReadOnlySet<string> ownedRelicEntries,
        bool missingRecordMeansUnknown)
    {
        if (RelicTrackerRegistry.TryGetByEntry(relicEntry, out var tracker) && tracker != null)
        {
            return tracker.FormatStats(playerData, ownedRelicEntries, missingRecordMeansUnknown);
        }

        return RelicStatFormatter.Format(playerData, relicEntry, ownedRelicEntries, missingRecordMeansUnknown);
    }

    public static IHoverTip? TryCreateStatsHoverTip(RelicModel relic)
    {
        try
        {
            if (!IsEnabled || !relic.IsMutable)
                return null;

            string entry = relic.Id.Entry;
            if (!RelicStatIds.IsTracked(entry))
                return null;

            if (RunManager.Instance.IsInProgress)
            {
                var owner = TryGetRelicOwner(relic);
                if (owner == null || !owner.Relics.Contains(relic))
                    return null;

                RelicTrackerRegistry.SyncNativeCounter(owner, relic, _activeRunStore);
                var playerData = _activeRunStore.GetOrCreatePlayer(owner.NetId);
                var ownedEntries = new HashSet<string>(owner.Relics.Select(r => r.Id.Entry), StringComparer.Ordinal);
                string text = FormatEntry(entry, playerData, ownedEntries, missingRecordMeansUnknown: false);
                if (string.IsNullOrEmpty(text))
                    return null;

                return CreateHoverTip(entry, text);
            }

            if (RunHistoryRelicContexts.TryGetValue(relic, out var ctx))
            {
                return FormatHistoryStatsHoverTip(entry, ctx.Store, ctx.PlayerId, ctx.OwnedRelicEntries);
            }

            var history = GetActiveDisplayedRunHistory();
            if (history != null)
            {
                var store = GetOrLoadRunHistoryStore(history);
                var historyPlayer = GetActiveDisplayedRunHistoryPlayer(history, relic);
                if (store != null &&
                    historyPlayer != null &&
                    historyPlayer.Relics.Any(r => string.Equals(r.Id?.Entry, entry, StringComparison.Ordinal)))
                {
                    var ownedEntries = new HashSet<string>(
                        historyPlayer.Relics.Select(r => r.Id?.Entry).OfType<string>(),
                        StringComparer.Ordinal);
                    return FormatHistoryStatsHoverTip(entry, store, historyPlayer.Id, ownedEntries);
                }
            }

            return null;
        }
        catch (Exception ex)
        {
            Log.Warn($"[SlayTheRelicsExporter] Failed to build relic stats HoverTip for {relic.Id}: {ex.Message}");
            return null;
        }
    }

    private static IHoverTip? FormatHistoryStatsHoverTip(
        string relicEntry,
        RunRelicStatsStore? store,
        ulong playerId,
        IReadOnlySet<string> ownedEntries)
    {
        if (store == null)
            return null;

        if (!store.TryGetPlayer(playerId, out var playerData) || playerData == null)
            return CreateHoverTip(relicEntry, RelicStatFormatter.UnknownStatsText);

        string text = FormatEntry(relicEntry, playerData, ownedEntries, missingRecordMeansUnknown: true);
        return string.IsNullOrEmpty(text) ? null : CreateHoverTip(relicEntry, text);
    }

    private static IHoverTip? CreateHoverTip(string relicEntry, string description)
    {
        if (HoverTipTitleField == null || HoverTipDescField == null || HoverTipIdField == null)
            return null;

        object boxed = default(HoverTip);
        HoverTipTitleField.SetValue(boxed, RelicStatFormatter.StatsHeader);
        HoverTipDescField.SetValue(boxed, description);
        HoverTipIdField.SetValue(boxed, $"RELIC_STATS:{relicEntry}");
        return (HoverTip)boxed;
    }
}
