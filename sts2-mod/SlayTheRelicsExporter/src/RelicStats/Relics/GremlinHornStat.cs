// Derived in part from StsRelicStats (MIT License, Copyright (c) 2020 ForgottenArbiter). See LICENSE-RelicStats.

using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Relics;
using SlayTheRelicsExporter.RelicStats.Core;
using SlayTheRelicsExporter.RelicStats.Framework;

namespace SlayTheRelicsExporter.RelicStats.Relics;

internal sealed class GremlinHornStat : RelicStatTracker<GremlinHorn>
{
    public override string RelicEntry => RelicStatIds.GremlinHorn;
    public override RelicStatKind Kind => RelicStatKind.GremlinHorn;

    public override void OnCardsDrawn(Player owner, AbstractModel sourceModel, int cardCount, RunRelicStatsStore store)
    {
        if (cardCount > 0)
        {
            store.IncrementAmount(owner.NetId, StorageKey, cardCount);
        }
    }

    public override void OnEnergyGained(Player owner, AbstractModel sourceModel, int energyGained, RunRelicStatsStore store)
    {
        if (energyGained > 0)
        {
            store.IncrementSecondaryAmount(owner.NetId, StorageKey, energyGained);
        }
    }
}
