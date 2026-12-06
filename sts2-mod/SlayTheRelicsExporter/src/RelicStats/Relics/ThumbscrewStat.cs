// Derived in part from StsRelicStats (MIT License, Copyright (c) 2020 ForgottenArbiter). See LICENSE-RelicStats.

using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using HarmonyLib;
using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.Models.Relics;
using SlayTheRelicsExporter.RelicStats.Core;
using SlayTheRelicsExporter.RelicStats.Framework;

namespace SlayTheRelicsExporter.RelicStats.Relics;

internal sealed class ThumbscrewStat : RelicStatTracker<Thumbscrew>
{
    private static readonly ConditionalWeakTable<AttackCommand, StrongBox<bool>> ExecutingAttacks = new();

    public override string RelicEntry => RelicStatIds.Thumbscrew;
    public override RelicStatKind Kind => RelicStatKind.CombatOnlyInt;
    public override string Label => "Extra hits generated: ";

    public override void ApplyCustomPatches(Harmony harmony)
    {
        var execute = AccessTools.Method(typeof(AttackCommand), "ExecuteInternal");
        var modify = AccessTools.Method(typeof(Thumbscrew), nameof(Thumbscrew.ModifyAttackHitCount));

        harmony.Patch(
            execute,
            prefix: new HarmonyMethod(typeof(ThumbscrewStat), nameof(ExecuteInternalPrefix)),
            postfix: new HarmonyMethod(typeof(ThumbscrewStat), nameof(ExecuteInternalPostfix)));
        harmony.Patch(modify, postfix: new HarmonyMethod(typeof(ThumbscrewStat), nameof(ModifyAttackHitCountPostfix)));
    }

    private static void ExecuteInternalPrefix(AttackCommand __instance)
    {
        ExecutingAttacks.AddOrUpdate(__instance, new StrongBox<bool>(true));
    }

    private static void ExecuteInternalPostfix(AttackCommand __instance, ref Task __result)
    {
        __result = AsyncTaskTracker.WrapTask(__result, () => ExecutingAttacks.Remove(__instance));
    }

    private static void ModifyAttackHitCountPostfix(
        Thumbscrew __instance,
        AttackCommand attack,
        int hitCount,
        int __result)
    {
        if (__result <= hitCount || !ExecutingAttacks.TryGetValue(attack, out _))
            return;

        var owner = RelicStatsManager.TryGetRelicOwner(__instance);
        if (owner != null)
        {
            RelicStatsManager.ActiveRunStore.IncrementAmount(owner.NetId, RelicStatIds.Thumbscrew, __result - hitCount);
        }
    }
}
