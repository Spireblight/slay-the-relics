// Derived in part from StsRelicStats (MIT License, Copyright (c) 2020 ForgottenArbiter). See LICENSE-RelicStats.

using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Relics;
using SlayTheRelicsExporter.RelicStats.Core;
using SlayTheRelicsExporter.RelicStats.Framework;

namespace SlayTheRelicsExporter.RelicStats.Relics;

internal sealed class PaelsEyeStat : RelicStatTracker<PaelsEye>
{
    public override string RelicEntry => RelicStatIds.PaelsEyeEntry;
    public override RelicStatKind Kind => RelicStatKind.PaelsEye;
    public override string? ScopedHookMethod => nameof(PaelsEye.BeforeSideTurnEndEarly);

    public override void OnCardExhausted(Player owner, AbstractModel sourceModel, CardModel card, RunRelicStatsStore store)
    {
        store.IncrementSecondaryAmount(owner.NetId, StorageKey);
    }

    public override void ApplyCustomPatches(Harmony harmony)
    {
        var method = AccessTools.Method(typeof(PaelsEye), nameof(PaelsEye.AfterTakingExtraTurn));
        harmony.Patch(method, postfix: new HarmonyMethod(typeof(PaelsEyeStat), nameof(AfterTakingExtraTurnPostfix)));
    }

    private static void AfterTakingExtraTurnPostfix(PaelsEye __instance, Player player)
    {
        var owner = RelicStatsManager.TryGetRelicOwner(__instance);
        if (owner != null && owner == player)
        {
            RelicStatsManager.ActiveRunStore.IncrementAmount(player.NetId, RelicStatIds.PaelsEyeEntry);
        }
    }
}
