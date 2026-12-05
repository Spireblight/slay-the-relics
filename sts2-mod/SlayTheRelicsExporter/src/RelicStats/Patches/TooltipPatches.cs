// Derived in part from StsRelicStats (MIT License, Copyright (c) 2020 ForgottenArbiter). See LICENSE-RelicStats.

using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;

namespace SlayTheRelicsExporter.RelicStats.Patches;

[HarmonyPatch(typeof(RelicModel))]
internal static class TooltipPatches
{
    [HarmonyPostfix]
    [HarmonyPatch(nameof(RelicModel.HoverTips), MethodType.Getter)]
    private static void AppendStatsToHoverTips(RelicModel __instance, ref IEnumerable<IHoverTip> __result)
    {
        var statsTip = RelicStatsManager.TryCreateStatsHoverTip(__instance);
        if (statsTip == null) return;

        var list = __result.ToList();
        list.Add(statsTip);
        __result = list;
    }

    [HarmonyPostfix]
    [HarmonyPatch(nameof(RelicModel.HoverTipsExcludingRelic), MethodType.Getter)]
    private static void AppendStatsToHoverTipsExcludingRelic(RelicModel __instance, ref IEnumerable<IHoverTip> __result)
    {
        var statsTip = RelicStatsManager.TryCreateStatsHoverTip(__instance);
        if (statsTip == null) return;

        var list = __result.ToList();
        list.Add(statsTip);
        __result = list;
    }
}
