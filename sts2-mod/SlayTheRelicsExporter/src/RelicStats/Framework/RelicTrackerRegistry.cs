// Derived in part from StsRelicStats (MIT License, Copyright (c) 2020 ForgottenArbiter). See LICENSE-RelicStats.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Runs;
using SlayTheRelicsExporter.RelicStats.Core;

namespace SlayTheRelicsExporter.RelicStats.Framework;

internal static class RelicTrackerRegistry
{
    private sealed class PendingDeltaBox
    {
        public IDeltaModifierTracker? Tracker;
        public int Value;
    }

    private static readonly List<RelicStatTracker> AllTrackers = new();
    private static readonly Dictionary<string, RelicStatTracker> TrackersByEntry = new(StringComparer.Ordinal);
    private static readonly Dictionary<Type, List<RelicStatTracker>> TrackersByModelType = new();
    private static readonly Dictionary<Type, RelicStatTracker> TrackersByRelicType = new();
    private static readonly Dictionary<MethodBase, IDeltaModifierTracker> DeltaTrackersByModifyMethod = new();
    private static readonly ConditionalWeakTable<RelicModel, PendingDeltaBox> PendingDeltas = new();

    private static readonly HarmonyMethod ScopedPrefixMethod =
        new(AccessTools.Method(typeof(RelicTrackerRegistry), nameof(ScopedHookPrefix)));

    private static readonly HarmonyMethod ScopedAsyncPostfixMethod =
        new(AccessTools.Method(typeof(RelicTrackerRegistry), nameof(ScopedHookPostfixAsync)));

    private static readonly HarmonyMethod ScopedSyncPostfixMethod =
        new(AccessTools.Method(typeof(RelicTrackerRegistry), nameof(ScopedHookPostfixSync)));

    private static readonly HarmonyMethod DeltaModifyPostfixMethod =
        new(AccessTools.Method(typeof(RelicTrackerRegistry), nameof(DeltaModifyPostfix)));

    private static readonly HarmonyMethod DeltaAfterModifyingPostfixMethod =
        new(AccessTools.Method(typeof(RelicTrackerRegistry), nameof(DeltaAfterModifyingPostfix)));

    private const string TrackerHarmonyId = "com.spireblight.slaytherelicsexporter.relicstats.trackers";

    private static readonly Harmony TrackerHarmony = new(TrackerHarmonyId);
    private static readonly object PatchLock = new();

    private static bool _initialized;
    private static bool _patchesApplied;

    public static IReadOnlyList<RelicStatTracker> All => AllTrackers;

    public static void Initialize()
    {
        if (_initialized)
            return;

        _initialized = true;

        var discovered = typeof(RelicTrackerRegistry).Assembly
            .GetTypes()
            .Where(t => !t.IsAbstract && typeof(RelicStatTracker).IsAssignableFrom(t))
            .OrderBy(t => t.Name, StringComparer.Ordinal);

        foreach (var type in discovered)
        {
            if (Activator.CreateInstance(type) is not RelicStatTracker tracker)
                continue;

            RegisterTracker(tracker);
        }
    }

    public static void SetEnabled(bool enabled)
    {
        lock (PatchLock)
        {
            if (!_initialized || _patchesApplied == enabled)
                return;

            if (enabled)
            {
                foreach (var tracker in AllTrackers)
                {
                    ApplyTrackerPatches(TrackerHarmony, tracker);
                }
                _patchesApplied = true;
            }
            else
            {
                try
                {
                    TrackerHarmony.UnpatchAll(TrackerHarmonyId);
                }
                catch (Exception ex)
                {
                    Log.Warn($"[SlayTheRelicsExporter] Failed to unpatch relic trackers: {ex.Message}");
                }
                DeltaTrackersByModifyMethod.Clear();
                ActiveModelStack.Clear();
                _patchesApplied = false;
            }
        }
    }

    private static void RegisterTracker(RelicStatTracker tracker)
    {
        AllTrackers.Add(tracker);
        TrackersByEntry[tracker.RelicEntry] = tracker;
        TrackersByRelicType[tracker.PrimaryRelicType] = tracker;
        RelicStatIds.Register(tracker.Definition);

        foreach (var modelType in tracker.ObservedModelTypes)
        {
            if (!TrackersByModelType.TryGetValue(modelType, out var list))
            {
                list = new List<RelicStatTracker>();
                TrackersByModelType[modelType] = list;
            }
            list.Add(tracker);
        }
    }

    private static void ApplyTrackerPatches(Harmony harmony, RelicStatTracker tracker)
    {
        try
        {
            if (tracker.ScopedHookMethod != null)
            {
                var targetType = tracker.ScopedHookTargetType ?? tracker.PrimaryRelicType;
                var target = tracker.ScopedHookParameterTypes != null
                    ? AccessTools.Method(targetType, tracker.ScopedHookMethod, tracker.ScopedHookParameterTypes)
                    : AccessTools.Method(targetType, tracker.ScopedHookMethod);

                if (target == null)
                {
                    Log.Warn($"[SlayTheRelicsExporter] Scoped hook target not found: {targetType.Name}.{tracker.ScopedHookMethod}");
                }
                else if (target.ReturnType == typeof(Task))
                {
                    harmony.Patch(target, prefix: ScopedPrefixMethod, postfix: ScopedAsyncPostfixMethod);
                }
                else
                {
                    harmony.Patch(target, prefix: ScopedPrefixMethod, postfix: ScopedSyncPostfixMethod);
                }
            }

            if (tracker is IDeltaModifierTracker deltaTracker)
            {
                var modifyMethod = AccessTools.Method(deltaTracker.TargetRelicType, deltaTracker.ModifyMethodName);
                var afterMethod = AccessTools.Method(deltaTracker.TargetRelicType, deltaTracker.AfterModifyingMethodName);
                if (modifyMethod == null || afterMethod == null)
                {
                    Log.Warn($"[SlayTheRelicsExporter] Delta hook targets not found for {deltaTracker.TargetRelicType.Name}");
                }
                else
                {
                    DeltaTrackersByModifyMethod[modifyMethod] = deltaTracker;
                    harmony.Patch(modifyMethod, postfix: DeltaModifyPostfixMethod);
                    harmony.Patch(afterMethod, postfix: DeltaAfterModifyingPostfixMethod);
                }
            }

            tracker.ApplyCustomPatches(harmony);
        }
        catch (Exception ex)
        {
            Log.Warn($"[SlayTheRelicsExporter] Failed to initialize relic tracker {tracker.GetType().Name}: {ex.Message}");
        }
    }

    public static bool HasModelType(Type modelType) =>
        TrackersByModelType.ContainsKey(modelType);

    public static bool TryGetByEntry(string entry, out RelicStatTracker? tracker) =>
        TrackersByEntry.TryGetValue(entry, out tracker);

    public static bool TryGetByRelicType(Type relicType, out RelicStatTracker? tracker) =>
        TrackersByRelicType.TryGetValue(relicType, out tracker);

    public static IReadOnlyList<RelicStatTracker> GetByModelType(Type modelType) =>
        TrackersByModelType.TryGetValue(modelType, out var list) ? list : Array.Empty<RelicStatTracker>();

    public static void DispatchForModel(AbstractModel? sourceModel, Action<RelicStatTracker, Player, AbstractModel> callback)
    {
        if (sourceModel == null)
            return;

        foreach (var tracker in GetByModelType(sourceModel.GetType()))
        {
            var owner = tracker.ResolveOwner(sourceModel);
            if (owner != null)
            {
                callback(tracker, owner, sourceModel);
            }
        }
    }

    public static void NotifyCombatStarted()
    {
        foreach (var tracker in AllTrackers)
        {
            tracker.OnCombatStarted();
        }
    }

    public static void NotifyRelicObtained(Player player, RelicModel relic, RunRelicStatsStore store)
    {
        if (TryGetByRelicType(relic.GetType(), out var tracker) && tracker != null)
        {
            tracker.OnRelicObtained(player, relic, store);
            tracker.SyncNativeCounter(player, relic, store);
        }
    }

    public static void SyncNativeCounter(Player player, RelicModel relic, RunRelicStatsStore store)
    {
        if (TryGetByRelicType(relic.GetType(), out var tracker) && tracker != null)
        {
            tracker.SyncNativeCounter(player, relic, store);
        }
    }

    public static void NotifyOwnedRelics(Player player, Action<RelicStatTracker, RelicModel> callback)
    {
        foreach (var relic in player.Relics)
        {
            if (TryGetByRelicType(relic.GetType(), out var tracker) && tracker != null)
            {
                callback(tracker, relic);
            }
        }
    }

    private static void ScopedHookPrefix(AbstractModel __instance, out (object Token, AbstractModel Model)? __state)
    {
        if (!RelicStatsManager.IsTrackingActive || !HasModelType(__instance.GetType()))
        {
            __state = null;
            return;
        }

        var token = new object();
        ActiveModelStack.Push(token, __instance);
        __state = (token, __instance);
    }

    private static void ScopedHookPostfixAsync(ref Task __result, (object Token, AbstractModel Model)? __state)
    {
        if (__state == null)
            return;

        var (token, model) = __state.Value;
        __result = AsyncTaskTracker.WrapTask(__result, () => ActiveModelStack.Pop(token, model));
    }

    private static void ScopedHookPostfixSync((object Token, AbstractModel Model)? __state)
    {
        if (__state == null)
            return;

        ActiveModelStack.Pop(__state.Value.Token, __state.Value.Model);
    }

    private static void DeltaModifyPostfix(
        RelicModel __instance,
        decimal amount,
        decimal __result,
        MethodBase __originalMethod)
    {
        if (!RelicStatsManager.IsTrackingActive || !DeltaTrackersByModifyMethod.TryGetValue(__originalMethod, out var tracker))
            return;

        int delta = tracker.ComputeDelta(amount, __result);
        var box = PendingDeltas.GetOrCreateValue(__instance);
        box.Tracker = tracker;
        box.Value = delta > 0 ? delta : 0;
    }

    private static void DeltaAfterModifyingPostfix(RelicModel __instance)
    {
        if (!RelicStatsManager.IsTrackingActive)
            return;

        if (!PendingDeltas.TryGetValue(__instance, out var box) || box.Value <= 0 || box.Tracker == null)
            return;

        var owner = RelicStatsManager.TryGetRelicOwner(__instance);
        if (owner != null)
        {
            RelicStatsManager.ActiveRunStore.IncrementAmount(owner.NetId, box.Tracker.StorageKey, box.Value);
        }
        box.Value = 0;
    }
}
