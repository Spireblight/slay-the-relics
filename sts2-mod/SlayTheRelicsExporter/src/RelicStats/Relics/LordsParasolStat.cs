// Derived in part from StsRelicStats (MIT License, Copyright (c) 2020 ForgottenArbiter). See LICENSE-RelicStats.

using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Relics;
using SlayTheRelicsExporter.RelicStats.Core;
using SlayTheRelicsExporter.RelicStats.Framework;

namespace SlayTheRelicsExporter.RelicStats.Relics;

internal sealed class LordsParasolStat : RelicStatTracker<LordsParasol>
{
    public override string RelicEntry => RelicStatIds.LordsParasol;
    public override RelicStatKind Kind => RelicStatKind.SingleInt;
    public override string Label => "Gold value obtained: ";
    public override string? ScopedHookMethod => "PurchaseEverything";

    public override void OnFreeShopItemObtained(Player owner, AbstractModel sourceModel, int goldValue, RunRelicStatsStore store)
    {
        if (goldValue > 0)
        {
            store.IncrementAmount(owner.NetId, StorageKey, goldValue);
        }
    }
}
