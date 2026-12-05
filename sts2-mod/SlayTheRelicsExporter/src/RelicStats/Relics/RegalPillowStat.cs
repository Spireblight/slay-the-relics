// Derived in part from StsRelicStats (MIT License, Copyright (c) 2020 ForgottenArbiter). See LICENSE-RelicStats.

using System;
using System.Linq;
using System.Threading.Tasks;
using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.RestSite;
using MegaCrit.Sts2.Core.Models.Relics;
using MegaCrit.Sts2.Core.Runs;
using SlayTheRelicsExporter.RelicStats.Core;
using SlayTheRelicsExporter.RelicStats.Framework;

namespace SlayTheRelicsExporter.RelicStats.Relics;

internal sealed class RegalPillowStat : RelicStatTracker<RegalPillow>
{
    public override string RelicEntry => RelicStatIds.RegalPillow;
    public override string Label => "HP healed: ";

    public override void ApplyCustomPatches(Harmony harmony)
    {
        var method = AccessTools.Method(
            typeof(HealRestSiteOption),
            nameof(HealRestSiteOption.ExecuteRestSiteHeal),
            new[] { typeof(Player), typeof(bool) });

        harmony.Patch(
            method,
            prefix: new HarmonyMethod(typeof(RegalPillowStat), nameof(Prefix)),
            postfix: new HarmonyMethod(typeof(RegalPillowStat), nameof(Postfix)));
    }

    private static void Prefix(Player player, out (Player Player, int HpBefore, int BaseHealCap)? __state)
    {
        if (!RunManager.Instance.IsInProgress || !player.Relics.Any(r => r is RegalPillow))
        {
            __state = null;
            return;
        }

        int hpBefore = player.Creature.CurrentHp;
        int baseHealCap = Math.Min(
            Math.Max(0, player.Creature.MaxHp - hpBefore),
            (int)HealRestSiteOption.GetBaseHealAmount(player.Creature));
        __state = (player, hpBefore, baseHealCap);
    }

    private static void Postfix((Player Player, int HpBefore, int BaseHealCap)? __state, ref Task __result)
    {
        if (__state == null) return;
        var (player, hpBefore, baseHealCap) = __state.Value;
        __result = AsyncTaskTracker.WrapTask(__result, () =>
        {
            int actualHealed = Math.Max(0, player.Creature.CurrentHp - hpBefore);
            int extra = Math.Max(0, actualHealed - baseHealCap);
            RelicStatsManager.ActiveRunStore.IncrementAmount(player.NetId, RelicStatIds.RegalPillow, extra);
        });
    }
}
