// Derived in part from StsRelicStats (MIT License, Copyright (c) 2020 ForgottenArbiter). See LICENSE-RelicStats.

using System.Reflection;
using System.Threading.Tasks;
using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.RestSite;
using MegaCrit.Sts2.Core.Models.Relics;
using MegaCrit.Sts2.Core.Runs;
using SlayTheRelicsExporter.RelicStats.Core;
using SlayTheRelicsExporter.RelicStats.Framework;

namespace SlayTheRelicsExporter.RelicStats.Relics;

internal sealed class ShovelStat : RelicStatTracker<Shovel>
{
    private static readonly PropertyInfo? OwnerProp = AccessTools.Property(typeof(RestSiteOption), "Owner");

    public override string RelicEntry => RelicStatIds.Shovel;
    public override string Label => "Relics dug: ";

    public override void ApplyCustomPatches(Harmony harmony)
    {
        var method = AccessTools.Method(typeof(DigRestSiteOption), nameof(DigRestSiteOption.OnSelect));
        harmony.Patch(method, postfix: new HarmonyMethod(typeof(ShovelStat), nameof(Postfix)));
    }

    private static void Postfix(DigRestSiteOption __instance, ref Task<bool> __result)
    {
        if (OwnerProp?.GetValue(__instance) is not Player owner || !RunManager.Instance.IsInProgress)
            return;

        __result = AsyncTaskTracker.WrapTask(__result, success =>
        {
            if (success)
            {
                RelicStatsManager.ActiveRunStore.IncrementAmount(owner.NetId, RelicStatIds.Shovel);
            }
        });
    }
}
