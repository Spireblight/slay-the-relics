// Derived in part from StsRelicStats (MIT License, Copyright (c) 2020 ForgottenArbiter). See LICENSE-RelicStats.

using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Factories;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Relics;
using MegaCrit.Sts2.Core.Runs;
using SlayTheRelicsExporter.RelicStats.Core;
using SlayTheRelicsExporter.RelicStats.Framework;

namespace SlayTheRelicsExporter.RelicStats.Relics;

internal sealed class DingyRugStat : RelicStatTracker<DingyRug>
{
    public override string RelicEntry => RelicStatIds.DingyRug;
    public override RelicStatKind Kind => RelicStatKind.SingleInt;
    public override string Label => "Colorless cards generated: ";

    public override void ApplyCustomPatches(Harmony harmony)
    {
        var method = AccessTools.Method(
            typeof(CardFactory),
            "CreateForReward",
            new[] { typeof(Player), typeof(IEnumerable<CardModel>), typeof(CardCreationOptions) });

        if (method == null)
        {
            Log.Warn("[SlayTheRelicsExporter] CardFactory.CreateForReward target not found for DingyRugStat.");
            return;
        }

        harmony.Patch(
            method,
            prefix: new HarmonyMethod(typeof(DingyRugStat), nameof(Prefix)),
            postfix: new HarmonyMethod(typeof(DingyRugStat), nameof(Postfix)));
    }

    private static void Prefix(Player player, CardCreationOptions options, out bool __state)
    {
        __state = RunManager.Instance.IsInProgress &&
                  !options.Flags.HasFlag(CardCreationFlags.NoCardPoolModifications) &&
                  options.Flags.HasFlag(CardCreationFlags.IsCardReward) &&
                  !options.CardPools.Any(p => p.IsColorless) &&
                  player.Relics.Any(r => r is DingyRug);
    }

    private static void Postfix(Player player, bool __state, CardModel? __result)
    {
        if (__state && __result != null && __result.Pool.IsColorless)
        {
            RelicStatsManager.ActiveRunStore.IncrementAmount(player.NetId, RelicStatIds.DingyRug);
        }
    }
}
