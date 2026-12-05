// Derived in part from StsRelicStats (MIT License, Copyright (c) 2020 ForgottenArbiter). See LICENSE-RelicStats.

using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Relics;
using MegaCrit.Sts2.Core.Runs;
using SlayTheRelicsExporter.RelicStats.Core;
using SlayTheRelicsExporter.RelicStats.Framework;

namespace SlayTheRelicsExporter.RelicStats.Relics;

internal sealed class WingedBootsStat : RelicStatTracker<WingedBoots>
{
    public override string RelicEntry => RelicStatIds.WingedBoots;
    public override string Label => "Charges used: ";

    public override void SyncNativeCounter(Player player, RelicModel relic, RunRelicStatsStore store)
    {
        if (relic is WingedBoots boots && boots.TimesUsed > 0)
        {
            store.SetMaxAmount(player.NetId, StorageKey, boots.TimesUsed);
        }
    }

    public override void ApplyCustomPatches(Harmony harmony)
    {
        var setter = AccessTools.Property(typeof(WingedBoots), nameof(WingedBoots.TimesUsed))?.GetSetMethod(true);
        if (setter != null)
        {
            harmony.Patch(setter, postfix: new HarmonyMethod(typeof(WingedBootsStat), nameof(Postfix)));
        }
    }

    private static void Postfix(WingedBoots __instance, int value)
    {
        if (!RunManager.Instance.IsInProgress) return;
        var owner = RelicStatsManager.TryGetRelicOwner(__instance);
        if (owner != null)
        {
            RelicStatsManager.ActiveRunStore.SetMaxAmount(owner.NetId, RelicStatIds.WingedBoots, value);
        }
    }
}
