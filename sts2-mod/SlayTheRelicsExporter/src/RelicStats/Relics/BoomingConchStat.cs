// Derived in part from StsRelicStats (MIT License, Copyright (c) 2020 ForgottenArbiter). See LICENSE-RelicStats.

using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Relics;
using SlayTheRelicsExporter.RelicStats.Core;
using SlayTheRelicsExporter.RelicStats.Framework;

namespace SlayTheRelicsExporter.RelicStats.Relics;

internal sealed class BoomingConchStat : RelicStatTracker<BoomingConch>
{
    public override string RelicEntry => RelicStatIds.BoomingConch;
    public override RelicStatKind Kind => RelicStatKind.BoomingConch;
    public override string? ScopedHookMethod => nameof(BoomingConch.AfterSideTurnStart);

    public override void OnEnergyGained(Player owner, AbstractModel sourceModel, int energyGained, RunRelicStatsStore store)
    {
        if (energyGained > 0)
        {
            store.IncrementSecondaryAmount(owner.NetId, StorageKey, energyGained);
        }
    }
}
