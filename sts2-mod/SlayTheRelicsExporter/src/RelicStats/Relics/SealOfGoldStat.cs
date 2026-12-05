// Derived in part from StsRelicStats (MIT License, Copyright (c) 2020 ForgottenArbiter). See LICENSE-RelicStats.

using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Relics;
using SlayTheRelicsExporter.RelicStats.Core;
using SlayTheRelicsExporter.RelicStats.Framework;

namespace SlayTheRelicsExporter.RelicStats.Relics;

internal sealed class SealOfGoldStat : RelicStatTracker<SealOfGold>
{
    public override string RelicEntry => RelicStatIds.SealOfGold;
    public override RelicStatKind Kind => RelicStatKind.SealOfGold;
    public override string? ScopedHookMethod => nameof(SealOfGold.AfterSideTurnStart);

    public override void OnEnergyGained(Player owner, AbstractModel sourceModel, int energyGained, RunRelicStatsStore store)
    {
        if (energyGained > 0)
        {
            store.IncrementAmount(owner.NetId, StorageKey, energyGained);
        }
    }

    public override void OnGoldLost(Player owner, AbstractModel sourceModel, int goldLost, RunRelicStatsStore store)
    {
        if (goldLost > 0)
        {
            store.IncrementSecondaryAmount(owner.NetId, StorageKey, goldLost);
        }
    }
}
