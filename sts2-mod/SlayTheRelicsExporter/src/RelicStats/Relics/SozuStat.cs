// Derived in part from StsRelicStats (MIT License, Copyright (c) 2020 ForgottenArbiter). See LICENSE-RelicStats.

using System.Linq;
using System.Threading.Tasks;
using HarmonyLib;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Potions;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Relics;
using MegaCrit.Sts2.Core.Runs;
using SlayTheRelicsExporter.RelicStats.Core;
using SlayTheRelicsExporter.RelicStats.Framework;

namespace SlayTheRelicsExporter.RelicStats.Relics;

internal sealed class SozuStat : RelicStatTracker<Sozu>
{
    public override string RelicEntry => RelicStatIds.Sozu;
    public override string Label => "Potions lost: ";

    public override void ApplyCustomPatches(Harmony harmony)
    {
        var method = AccessTools.Method(
            typeof(PotionCmd),
            nameof(PotionCmd.TryToProcure),
            new[] { typeof(PotionModel), typeof(Player), typeof(int) });

        harmony.Patch(method, postfix: new HarmonyMethod(typeof(SozuStat), nameof(Postfix)));
    }

    private static void Postfix(Player player, ref Task<PotionProcureResult> __result)
    {
        if (!RunManager.Instance.IsInProgress || !player.Relics.Any(r => r is Sozu))
            return;

        __result = AsyncTaskTracker.WrapTask(__result, res =>
        {
            if (!res.success && res.failureReason == PotionProcureFailureReason.NotAllowed)
            {
                RelicStatsManager.ActiveRunStore.IncrementAmount(player.NetId, RelicStatIds.Sozu);
            }
        });
    }
}
