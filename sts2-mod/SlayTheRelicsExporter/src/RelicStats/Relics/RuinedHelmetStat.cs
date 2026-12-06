// Derived in part from StsRelicStats (MIT License, Copyright (c) 2020 ForgottenArbiter). See LICENSE-RelicStats.

using System.Runtime.CompilerServices;
using HarmonyLib;
using MegaCrit.Sts2.Core.Models.Relics;
using SlayTheRelicsExporter.RelicStats.Core;
using SlayTheRelicsExporter.RelicStats.Framework;

namespace SlayTheRelicsExporter.RelicStats.Relics;

internal sealed class RuinedHelmetStat : RelicStatTracker<RuinedHelmet>
{
    private static readonly ConditionalWeakTable<RuinedHelmet, StrongBox<int>> PendingDeltas = new();

    public override string RelicEntry => RelicStatIds.RuinedHelmet;
    public override RelicStatKind Kind => RelicStatKind.CombatExtendedInt;
    public override string Label => "Strength gained: ";

    public override void ApplyCustomPatches(Harmony harmony)
    {
        var mod = AccessTools.Method(typeof(RuinedHelmet), nameof(RuinedHelmet.TryModifyPowerAmountReceived));
        var after = AccessTools.Method(typeof(RuinedHelmet), nameof(RuinedHelmet.AfterModifyingPowerAmountReceived));

        harmony.Patch(mod, postfix: new HarmonyMethod(typeof(RuinedHelmetStat), nameof(TryModifyPowerAmountReceivedPostfix)));
        harmony.Patch(after, postfix: new HarmonyMethod(typeof(RuinedHelmetStat), nameof(AfterModifyingPowerAmountReceivedPostfix)));
    }

    private static void TryModifyPowerAmountReceivedPostfix(
        RuinedHelmet __instance,
        decimal amount,
        decimal modifiedAmount,
        bool __result)
    {
        int delta = __result ? (int)modifiedAmount - (int)amount : 0;
        PendingDeltas.GetOrCreateValue(__instance).Value = delta > 0 ? delta : 0;
    }

    private static void AfterModifyingPowerAmountReceivedPostfix(RuinedHelmet __instance)
    {
        if (!PendingDeltas.TryGetValue(__instance, out var box))
            return;

        int delta = box.Value;
        box.Value = 0;
        if (delta <= 0)
            return;

        var owner = RelicStatsManager.TryGetRelicOwner(__instance);
        if (owner != null)
        {
            RelicStatsManager.ActiveRunStore.IncrementAmount(owner.NetId, RelicStatIds.RuinedHelmet, delta);
        }
    }
}
