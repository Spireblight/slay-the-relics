// Derived in part from StsRelicStats (MIT License, Copyright (c) 2020 ForgottenArbiter). See LICENSE-RelicStats.

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.Relics;
using MegaCrit.Sts2.Core.Nodes.Screens.RunHistoryScreen;
using MegaCrit.Sts2.Core.Platform;
using MegaCrit.Sts2.Core.Runs;
using MegaCrit.Sts2.Core.Saves;
using MegaCrit.Sts2.Core.Saves.Managers;
using MegaCrit.Sts2.Core.Saves.Runs;
using SlayTheRelicsExporter.RelicStats.Core;
using SlayTheRelicsExporter.RelicStats.Framework;

namespace SlayTheRelicsExporter.RelicStats.Patches;

internal static class LifecyclePatches
{
    [HarmonyPatch(typeof(RunManager), "InitializeNewRun")]
    private static class RunManagerInitializeNewRunPatch
    {
        [HarmonyPostfix]
        private static void Postfix(RunManager __instance)
        {
            RelicStatsManager.ResetForNewRun(__instance.DebugOnlyGetState());
        }
    }

    [HarmonyPatch(typeof(RunManager), "InitializeSavedRun", new[] { typeof(SerializableRun) })]
    private static class RunManagerInitializeSavedRunPatch
    {
        [HarmonyPostfix]
        private static void Postfix(RunManager __instance, SerializableRun save)
        {
            RelicStatsManager.RestoreFromSave(save, __instance.DebugOnlyGetState());
        }
    }

    [HarmonyPatch(typeof(RelicCmd), nameof(RelicCmd.Obtain), new[] { typeof(RelicModel), typeof(Player), typeof(int) })]
    private static class RelicCmdObtainPatch
    {
        [HarmonyPrefix]
        private static void Prefix(RelicModel relic, out (object Token, RelicModel Relic)? __state)
        {
            if (RelicStatsManager.IsTrackingActive && RelicTrackerRegistry.HasModelType(relic.GetType()))
            {
                var token = new object();
                ActiveModelStack.Push(token, relic);
                __state = (token, relic);
                return;
            }
            __state = null;
        }

        [HarmonyPostfix]
        private static void Postfix(
            Player player,
            (object Token, RelicModel Relic)? __state,
            ref Task<RelicModel> __result)
        {
            var captured = __state;
            __result = AsyncTaskTracker.WrapTask(__result, obtained =>
            {
                if (captured != null)
                {
                    ActiveModelStack.Pop(captured.Value.Token, captured.Value.Relic);
                }
                if (RelicStatsManager.IsTrackingActive)
                {
                    RelicStatsManager.OnRelicObtained(player, obtained);
                }
            });
        }
    }

    [HarmonyPatch(typeof(CombatManager), nameof(CombatManager.SetUpCombat), new[] { typeof(CombatState) })]
    private static class CombatManagerSetUpCombatPatch
    {
        [HarmonyPostfix]
        private static void Postfix(CombatState state)
        {
            if (RelicStatsManager.IsTrackingActive)
            {
                RelicStatsManager.OnCombatStarted(state.Players);
            }
        }
    }

    [HarmonyPatch(typeof(CombatManager), "SetupPlayerTurn")]
    private static class CombatManagerSetupPlayerTurnCounterPatch
    {
        [HarmonyPrefix]
        private static void Prefix(Player player)
        {
            if (RelicStatsManager.IsTrackingActive)
            {
                RelicStatsManager.OnPlayerTurnStarted(player);
            }
        }
    }

    [HarmonyPatch(typeof(RunSaveManager))]
    private static class RunSaveManagerPatches
    {
        private static readonly FieldInfo? SaveStoreField = AccessTools.Field(typeof(RunSaveManager), "_saveStore");
        private static readonly FieldInfo? ForceSyncField = AccessTools.Field(typeof(RunSaveManager), "_forceSynchronous");
        private static readonly FieldInfo? SavedEventField = AccessTools.Field(typeof(RunSaveManager), "Saved");
        private static readonly PropertyInfo? CurrentRunSavePathProp = AccessTools.Property(typeof(RunSaveManager), "CurrentRunSavePath");
        private static readonly PropertyInfo? CurrentMpRunSavePathProp = AccessTools.Property(typeof(RunSaveManager), "CurrentMultiplayerRunSavePath");

        // Run after normal-priority observer prefixes (e.g. Run Resumer) because returning false skips subsequent prefixes.
        [HarmonyPrefix]
        [HarmonyPriority(Priority.Last)]
        [HarmonyPatch(nameof(RunSaveManager.SaveRun), new[] { typeof(SerializableRun), typeof(bool) })]
        private static bool SaveRunPrefix(RunSaveManager __instance, SerializableRun save, bool isMultiplayer, ref Task __result)
        {
            if (!RelicStatsManager.IsEnabled)
                return true;

            var saveStore = SaveStoreField?.GetValue(__instance) as ISaveStore;
            string? savePath = (isMultiplayer
                ? CurrentMpRunSavePathProp?.GetValue(__instance)
                : CurrentRunSavePathProp?.GetValue(__instance)) as string;

            if (saveStore == null || string.IsNullOrEmpty(savePath))
                return true;

            bool forceSync = ForceSyncField?.GetValue(__instance) is true;
            var statsNode = RelicStatsManager.GetStoreForSave(save).ToJsonObject();
            __result = SaveWithRelicStatsAsync(__instance, saveStore, savePath, save, statsNode, forceSync);
            return false;
        }

        private static async Task SaveWithRelicStatsAsync(
            RunSaveManager instance,
            ISaveStore saveStore,
            string savePath,
            SerializableRun save,
            System.Text.Json.Nodes.JsonObject statsNode,
            bool forceSync)
        {
            string json = JsonSerializer.Serialize(save, JsonSerializationUtility.GetTypeInfo<SerializableRun>());
            string enrichedJson = SaveJsonInjector.InjectRelicStats(json, statsNode);
            byte[] bytes = Encoding.UTF8.GetBytes(enrichedJson);

            if (!forceSync)
            {
                await saveStore.WriteFileAsync(savePath, bytes);
            }
            else
            {
                saveStore.WriteFile(savePath, bytes);
            }

            if (SavedEventField?.GetValue(instance) is Action savedDelegate)
            {
                savedDelegate.Invoke();
            }
        }

        [HarmonyPostfix]
        [HarmonyPatch(nameof(RunSaveManager.LoadRunSave))]
        private static void LoadRunSavePostfix(RunSaveManager __instance, ReadSaveResult<SerializableRun> __result)
        {
            StageRelicStatsFromSaveFile(__instance, isMultiplayer: false, __result);
        }

        [HarmonyPostfix]
        [HarmonyPatch(nameof(RunSaveManager.LoadMultiplayerRunSave))]
        private static void LoadMultiplayerRunSavePostfix(RunSaveManager __instance, ReadSaveResult<SerializableRun> __result)
        {
            StageRelicStatsFromSaveFile(__instance, isMultiplayer: true, __result);
        }

        private static void StageRelicStatsFromSaveFile(
            RunSaveManager instance,
            bool isMultiplayer,
            ReadSaveResult<SerializableRun> result)
        {
            if (!result.Success || result.SaveData == null)
                return;

            try
            {
                var saveStore = SaveStoreField?.GetValue(instance) as ISaveStore;
                string? savePath = (isMultiplayer
                    ? CurrentMpRunSavePathProp?.GetValue(instance)
                    : CurrentRunSavePathProp?.GetValue(instance)) as string;
                if (saveStore == null || string.IsNullOrEmpty(savePath))
                    return;

                string? raw = TryReadWithBackup(saveStore, savePath);
                if (string.IsNullOrWhiteSpace(raw))
                    return;

                var statsEl = SaveJsonInjector.ExtractRelicStats(raw);
                RelicStatsManager.StageLoadedSave(result.SaveData, statsEl);
            }
            catch (Exception ex)
            {
                Log.Warn($"[SlayTheRelicsExporter] Failed to extract relic stats from run save: {ex.Message}");
            }
        }

        private static string? TryReadWithBackup(ISaveStore saveStore, string path)
        {
            if (saveStore.FileExists(path))
            {
                string? content = saveStore.ReadFile(path);
                if (!string.IsNullOrWhiteSpace(content))
                    return content;
            }
            string backup = path + ".backup";
            if (saveStore.FileExists(backup))
            {
                return saveStore.ReadFile(backup);
            }
            return null;
        }
    }

    [HarmonyPatch(
        typeof(RunHistoryUtilities),
        nameof(RunHistoryUtilities.CreateRunHistoryEntry),
        new[] { typeof(SerializableRun), typeof(bool), typeof(bool), typeof(PlatformType) })]
    private static class RunHistoryUtilitiesCreateEntryPatch
    {
        [HarmonyPrefix]
        private static void Prefix(SerializableRun run, out RunRelicStatsStore? __state)
        {
            var store = RelicStatsManager.IsEnabled
                ? RelicStatsManager.TryGetStoreForHistory(run)
                : null;
            __state = RelicStatsManager.PushPendingHistoryStore(store);
        }

        [HarmonyFinalizer]
        private static Exception? Finalizer(RunRelicStatsStore? __state, Exception? __exception)
        {
            RelicStatsManager.PopPendingHistoryStore(__state);
            return __exception;
        }
    }

    [HarmonyPatch(typeof(RunHistorySaveManager))]
    private static class RunHistorySaveManagerPatches
    {
        [HarmonyPrefix]
        [HarmonyPatch("SaveHistoryInternal", new[] { typeof(string), typeof(string) })]
        private static void SaveHistoryInternalPrefix(ref string content)
        {
            if (!RelicStatsManager.IsEnabled)
                return;

            var store = RelicStatsManager.PendingHistoryStore;
            if (store == null)
                return;

            try
            {
                var statsNode = store.ToJsonObject();
                content = SaveJsonInjector.InjectRelicStats(content, statsNode);
            }
            catch (Exception ex)
            {
                Log.Warn($"[SlayTheRelicsExporter] Failed to inject relic stats into run history: {ex.Message}");
            }
        }

        [HarmonyPostfix]
        [HarmonyPatch(nameof(RunHistorySaveManager.LoadHistory), new[] { typeof(string) })]
        private static void LoadHistoryPostfix(RunHistorySaveManager __instance, string fileName, ReadSaveResult<RunHistory> __result)
        {
            if (!RelicStatsManager.IsEnabled || !__result.Success || __result.SaveData == null)
                return;

            var statsEl = RelicStatsManager.TryReadRunHistoryStats(__instance, fileName);
            RelicStatsManager.StageLoadedRunHistory(__result.SaveData, statsEl);
        }
    }

    [HarmonyPatch(typeof(NRunHistory), "DisplayRun", new[] { typeof(RunHistory) })]
    private static class NRunHistoryDisplayRunPatch
    {
        [HarmonyPrefix]
        [HarmonyPriority(Priority.First)]
        private static void Prefix(NRunHistory __instance, RunHistory history)
        {
            if (!RelicStatsManager.IsEnabled)
                return;

            RelicStatsManager.SetActiveRunHistoryScreen(__instance);
            RelicStatsManager.SetCurrentDisplayedRunHistory(history);
        }
    }

    [HarmonyPatch(typeof(NRunHistory), "SelectPlayer", new[] { typeof(NRunHistoryPlayerIcon) })]
    private static class NRunHistorySelectPlayerPatch
    {
        [HarmonyPrefix]
        [HarmonyPriority(Priority.First)]
        private static void Prefix(NRunHistoryPlayerIcon playerIcon)
        {
            RelicStatsManager.SetCurrentDisplayedRunHistoryPlayer(playerIcon?.Player);
        }
    }

    [HarmonyPatch(typeof(NRunHistory), nameof(NRunHistory.OnSubmenuOpened))]
    private static class NRunHistorySubmenuOpenedPatch
    {
        [HarmonyPrefix]
        [HarmonyPriority(Priority.First)]
        private static void Prefix(NRunHistory __instance)
        {
            RelicStatsManager.SetActiveRunHistoryScreen(__instance);
        }
    }

    [HarmonyPatch(typeof(NRunHistory), "OnSubmenuHidden")]
    private static class NRunHistorySubmenuHiddenPatch
    {
        [HarmonyPostfix]
        private static void Postfix(NRunHistory __instance)
        {
            RelicStatsManager.ClearActiveRunHistoryScreen(__instance);
        }
    }

    [HarmonyPatch(typeof(NRelicHistory), nameof(NRelicHistory.LoadRelics), new[] { typeof(Player), typeof(IEnumerable<SerializableRelic>) })]
    private static class NRelicHistoryLoadRelicsPatch
    {
        private static readonly FieldInfo? RelicsContainerField = AccessTools.Field(typeof(NRelicHistory), "_relicsContainer");
        private static readonly FieldInfo? HolderModelField = AccessTools.Field(typeof(NRelicBasicHolder), "_model");

        [HarmonyPostfix]
        private static void Postfix(NRelicHistory __instance, Player player)
        {
            if (!RelicStatsManager.IsEnabled)
                return;

            if (RelicsContainerField?.GetValue(__instance) is not Control container)
                return;

            var models = new List<RelicModel>();
            foreach (var holder in container.GetChildren().OfType<NRelicBasicHolder>())
            {
                if (holder.IsQueuedForDeletion())
                    continue;

                var model = holder.Relic?.Model ?? HolderModelField?.GetValue(holder) as RelicModel;
                if (model != null)
                {
                    models.Add(model);
                }
            }
            RelicStatsManager.RegisterRunHistoryRelics(player, models);
        }
    }
}
