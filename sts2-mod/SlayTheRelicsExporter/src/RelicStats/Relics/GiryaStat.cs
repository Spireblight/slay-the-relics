// Derived in part from StsRelicStats (MIT License, Copyright (c) 2020 ForgottenArbiter). See LICENSE-RelicStats.

using System.Reflection;
using System.Threading.Tasks;
using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.RestSite;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Relics;
using MegaCrit.Sts2.Core.Runs;
using SlayTheRelicsExporter.RelicStats.Core;
using SlayTheRelicsExporter.RelicStats.Framework;

namespace SlayTheRelicsExporter.RelicStats.Relics;

internal sealed class GiryaStat : RelicStatTracker<Girya>
{
    private static readonly PropertyInfo? OwnerProp = AccessTools.Property(typeof(RestSiteOption), "Owner");

    public override string RelicEntry => RelicStatIds.Girya;
    public override string Label => "Times lifted: ";

    public override void SyncNativeCounter(Player player, RelicModel relic, RunRelicStatsStore store)
    {
        if (relic is Girya girya && girya.TimesLifted > 0)
        {
            store.SetMaxAmount(player.NetId, StorageKey, girya.TimesLifted);
        }
    }

    public override void ApplyCustomPatches(Harmony harmony)
    {
        var method = AccessTools.Method(typeof(LiftRestSiteOption), nameof(LiftRestSiteOption.OnSelect));
        harmony.Patch(method, postfix: new HarmonyMethod(typeof(GiryaStat), nameof(Postfix)));
    }

    private static void Postfix(LiftRestSiteOption __instance, ref Task<bool> __result)
    {
        if (OwnerProp?.GetValue(__instance) is not Player owner || !RunManager.Instance.IsInProgress)
            return;

        __result = AsyncTaskTracker.WrapTask(__result, success =>
        {
            if (success)
            {
                var girya = owner.GetRelic<Girya>();
                if (girya != null)
                {
                    RelicStatsManager.ActiveRunStore.SetMaxAmount(owner.NetId, RelicStatIds.Girya, girya.TimesLifted);
                }
            }
        });
    }
}
