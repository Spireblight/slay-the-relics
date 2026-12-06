// Derived in part from StsRelicStats (MIT License, Copyright (c) 2020 ForgottenArbiter). See LICENSE-RelicStats.

using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Relics;
using SlayTheRelicsExporter.RelicStats.Core;
using SlayTheRelicsExporter.RelicStats.Framework;

namespace SlayTheRelicsExporter.RelicStats.Relics;

internal sealed class LastingCandyStat : RelicStatTracker<LastingCandy>
{
    public override string RelicEntry => RelicStatIds.LastingCandy;
    public override string Label => "Extra cards generated: ";

    public override void SyncNativeCounter(Player player, RelicModel relic, RunRelicStatsStore store)
    {
        if (relic is LastingCandy candy)
        {
            store.SetMaxAmount(player.NetId, StorageKey, candy.CombatRewardsSeen / 2);
        }
    }

    public override void ApplyCustomPatches(Harmony harmony)
    {
        var method = AccessTools.Method(typeof(LastingCandy), nameof(LastingCandy.TryModifyCardRewardOptions));
        harmony.Patch(method, postfix: new HarmonyMethod(typeof(LastingCandyStat), nameof(TryModifyCardRewardOptionsPostfix)));
    }

    private static void TryModifyCardRewardOptionsPostfix(LastingCandy __instance, bool __result)
    {
        if (!__result)
            return;

        var owner = RelicStatsManager.TryGetRelicOwner(__instance);
        if (owner != null)
        {
            RelicStatsManager.ActiveRunStore.IncrementAmount(owner.NetId, RelicStatIds.LastingCandy);
        }
    }
}
