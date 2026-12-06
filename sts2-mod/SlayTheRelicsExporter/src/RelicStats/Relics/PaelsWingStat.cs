// Derived in part from StsRelicStats (MIT License, Copyright (c) 2020 ForgottenArbiter). See LICENSE-RelicStats.

using System;
using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Relics;
using SlayTheRelicsExporter.RelicStats.Core;
using SlayTheRelicsExporter.RelicStats.Framework;

namespace SlayTheRelicsExporter.RelicStats.Relics;

internal sealed class PaelsWingStat : RelicStatTracker<PaelsWing>
{
    public override string RelicEntry => RelicStatIds.PaelsWing;
    public override string Label => "Relics generated: ";

    public override void SyncNativeCounter(Player player, RelicModel relic, RunRelicStatsStore store)
    {
        if (relic is PaelsWing wing)
        {
            int threshold = Math.Max(1, wing.DynamicVars["Sacrifices"].IntValue);
            store.SetMaxAmount(player.NetId, StorageKey, wing.RewardsSacrificed / threshold);
        }
    }

    public override void ApplyCustomPatches(Harmony harmony)
    {
        var method = AccessTools.Method(typeof(PaelsWing), nameof(PaelsWing.OnSacrifice));
        harmony.Patch(method, postfix: new HarmonyMethod(typeof(PaelsWingStat), nameof(OnSacrificePostfix)));
    }

    private static void OnSacrificePostfix(PaelsWing __instance)
    {
        var owner = RelicStatsManager.TryGetRelicOwner(__instance);
        if (owner == null)
            return;

        int threshold = Math.Max(1, __instance.DynamicVars["Sacrifices"].IntValue);
        RelicStatsManager.ActiveRunStore.SetMaxAmount(owner.NetId, RelicStatIds.PaelsWing, __instance.RewardsSacrificed / threshold);
    }
}
