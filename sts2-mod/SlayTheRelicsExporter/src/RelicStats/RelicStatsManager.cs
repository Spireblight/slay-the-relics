// Derived in part from StsRelicStats (MIT License, Copyright (c) 2020 ForgottenArbiter). See LICENSE-RelicStats.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text.Json;
using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Relics;
using MegaCrit.Sts2.Core.Runs;
using MegaCrit.Sts2.Core.Saves;
using SlayTheRelicsExporter.RelicStats.Core;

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

internal static class RelicStatsManager
{
    private static readonly FieldInfo? RelicOwnerField =
        AccessTools.Field(typeof(RelicModel), "_owner");

    private static readonly FieldInfo? HoverTipTitleField =
        FindBackingField(typeof(HoverTip), "Title");

    private static readonly FieldInfo? HoverTipDescField =
        FindBackingField(typeof(HoverTip), "Description");

    private static readonly FieldInfo? HoverTipIdField =
        FindBackingField(typeof(HoverTip), "Id");

    private static readonly ConditionalWeakTable<SerializableRun, RunRelicStatsStore> StagedSaveStores = new();
    private static readonly ConditionalWeakTable<RunHistory, RunRelicStatsStore> RunHistoryStores = new();
    private static readonly ConditionalWeakTable<RelicModel, RunHistoryRelicContext> RunHistoryRelicContexts = new();

    private static RunRelicStatsStore _activeRunStore = new();
    private static RunHistory? _currentDisplayedRunHistory;

    public static RunRelicStatsStore ActiveRunStore => _activeRunStore;

    // Per-combat transient tracking for ConfusedPower (Snecko Eye / Fake Snecko Eye).
    private static readonly Dictionary<ulong, Dictionary<CardModel, int>> SneckoOriginalCosts = new();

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
        SneckoOriginalCosts.Clear();
        if (runState == null) return;

        foreach (var player in runState.Players)
        {
            RegisterPlayerExistingRelics(player, _activeRunStore);
        }
    }

    public static void RestoreFromSave(SerializableRun save, IRunState? runState)
    {
        SneckoOriginalCosts.Clear();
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
            if (relic is WhiteBeastStatue)
            {
                var tracker = store.GetOrCreateWhiteBeastTracker(player.NetId);
                tracker.CaptureInitial(player.PlayerOdds.PotionReward.CurrentValue);
            }
            SyncNativeRelicCounters(player.NetId, relic, store);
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

    public static void StageLoadedRunHistory(RunHistory history, JsonElement? statsElement)
    {
        if (statsElement == null) return;
        var store = RunRelicStatsStore.FromJsonElement(statsElement.Value);
        RunHistoryStores.AddOrUpdate(history, store);
    }

    public static void SetCurrentDisplayedRunHistory(RunHistory? history)
    {
        _currentDisplayedRunHistory = history;
    }

    public static void RegisterRunHistoryRelics(Player player, IEnumerable<RelicModel> relics)
    {
        RunRelicStatsStore? store = null;
        if (_currentDisplayedRunHistory != null)
        {
            RunHistoryStores.TryGetValue(_currentDisplayedRunHistory, out store);
        }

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
        SneckoOriginalCosts.Clear();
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
        if (relic is WhiteBeastStatue)
        {
            var tracker = _activeRunStore.GetOrCreateWhiteBeastTracker(player.NetId);
            tracker.CaptureInitial(player.PlayerOdds.PotionReward.CurrentValue);
        }
        SyncNativeRelicCounters(player.NetId, relic, _activeRunStore);
    }

    public static void RecordSneckoCardDraw(Player player, CardModel card, int newCost, int originalCost)
    {
        bool hasSnecko = player.Relics.Any(r => r is SneckoEye);
        bool hasFake = player.Relics.Any(r => r is FakeSneckoEye);
        if (!hasSnecko && !hasFake) return;

        if (hasSnecko)
        {
            _activeRunStore.RecordSneckoDraw(player.NetId, RelicStatIds.SneckoEye, newCost, originalCost);
        }
        if (hasFake)
        {
            _activeRunStore.RecordSneckoDraw(player.NetId, RelicStatIds.FakeSneckoEye, newCost, originalCost);
        }
    }

    public static int GetOrTrackSneckoOriginalCost(ulong playerId, CardModel card, int currentPreRandomizeCost)
    {
        if (!SneckoOriginalCosts.TryGetValue(playerId, out var map))
        {
            map = new Dictionary<CardModel, int>();
            SneckoOriginalCosts[playerId] = map;
        }

        if (!map.TryGetValue(card, out int originalCost))
        {
            originalCost = currentPreRandomizeCost;
            map[card] = originalCost;
        }
        return originalCost;
    }

    public static Player? TryGetRelicOwner(RelicModel relic)
    {
        if (!relic.IsMutable) return null;
        return RelicOwnerField?.GetValue(relic) as Player;
    }

    private static void SyncNativeRelicCounters(ulong playerId, RelicModel relic, RunRelicStatsStore store)
    {
        if (relic is Girya girya && girya.TimesLifted > 0)
        {
            store.SetMaxAmount(playerId, RelicStatIds.Girya, girya.TimesLifted);
        }
        else if (relic is WingedBoots boots && boots.TimesUsed > 0)
        {
            store.SetMaxAmount(playerId, RelicStatIds.WingedBoots, boots.TimesUsed);
        }
    }

    public static IHoverTip? TryCreateStatsHoverTip(RelicModel relic)
    {
        try
        {
            if (!relic.IsMutable)
                return null;

            string entry = relic.Id.Entry;
            if (!RelicStatIds.IsTracked(entry))
                return null;

            if (RunManager.Instance.IsInProgress)
            {
                var owner = TryGetRelicOwner(relic);
                if (owner == null || !owner.Relics.Contains(relic))
                    return null;

                SyncNativeRelicCounters(owner.NetId, relic, _activeRunStore);
                var playerData = _activeRunStore.GetOrCreatePlayer(owner.NetId);
                var ownedEntries = new HashSet<string>(owner.Relics.Select(r => r.Id.Entry), StringComparer.Ordinal);
                string text = RelicStatFormatter.Format(playerData, entry, ownedEntries, missingRecordMeansUnknown: false);
                if (string.IsNullOrEmpty(text))
                    return null;

                return CreateHoverTip(entry, text);
            }

            if (RunHistoryRelicContexts.TryGetValue(relic, out var ctx))
            {
                if (ctx.Store == null)
                    return null;

                if (!ctx.Store.TryGetPlayer(ctx.PlayerId, out var playerData) || playerData == null)
                {
                    return CreateHoverTip(entry, RelicStatFormatter.UnknownStatsText);
                }

                string text = RelicStatFormatter.Format(playerData, entry, ctx.OwnedRelicEntries, missingRecordMeansUnknown: true);
                if (string.IsNullOrEmpty(text))
                    return null;

                return CreateHoverTip(entry, text);
            }

            return null;
        }
        catch (Exception ex)
        {
            Log.Warn($"[SlayTheRelicsExporter] Failed to build relic stats HoverTip for {relic.Id}: {ex.Message}");
            return null;
        }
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
