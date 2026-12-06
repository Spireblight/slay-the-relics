// Derived in part from StsRelicStats (MIT License, Copyright (c) 2020 ForgottenArbiter). See LICENSE-RelicStats.

using System;
using System.Runtime.CompilerServices;
using HarmonyLib;
using MegaCrit.Sts2.Core.Models.Relics;
using SlayTheRelicsExporter.RelicStats.Core;
using SlayTheRelicsExporter.RelicStats.Framework;

namespace SlayTheRelicsExporter.RelicStats.Relics;

internal sealed class BowlerHatStat : RelicStatTracker<BowlerHat>
{
    private static readonly ConditionalWeakTable<BowlerHat, StrongBox<int>> PendingDeltas = new();

    public override string RelicEntry => RelicStatIds.BowlerHat;
    public override string Label => "Gold earned: ";

    public override void ApplyCustomPatches(Harmony harmony)
    {
        var mod = AccessTools.Method(typeof(BowlerHat), nameof(BowlerHat.ModifyGoldGained));
        var after = AccessTools.Method(typeof(BowlerHat), nameof(BowlerHat.AfterModifyingGoldGained));

        harmony.Patch(mod, postfix: new HarmonyMethod(typeof(BowlerHatStat), nameof(ModifyGoldGainedPostfix)));
        harmony.Patch(after, postfix: new HarmonyMethod(typeof(BowlerHatStat), nameof(AfterModifyingGoldGainedPostfix)));
    }

    private static void ModifyGoldGainedPostfix(BowlerHat __instance, decimal amount, decimal __result)
    {
        int delta = (int)Math.Floor(__result) - (int)Math.Floor(amount);
        PendingDeltas.GetOrCreateValue(__instance).Value = delta > 0 ? delta : 0;
    }

    private static void AfterModifyingGoldGainedPostfix(BowlerHat __instance, decimal amount)
    {
        if (!PendingDeltas.TryGetValue(__instance, out var box))
            return;

        int delta = box.Value;
        box.Value = 0;
        if (delta <= 0 || amount <= 0m)
            return;

        var owner = RelicStatsManager.TryGetRelicOwner(__instance);
        if (owner != null)
        {
            RelicStatsManager.ActiveRunStore.IncrementAmount(owner.NetId, RelicStatIds.BowlerHat, delta);
        }
    }
}
