// Derived in part from StsRelicStats (MIT License, Copyright (c) 2020 ForgottenArbiter). See LICENSE-RelicStats.

using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Relics;
using SlayTheRelicsExporter.RelicStats.Core;
using SlayTheRelicsExporter.RelicStats.Framework;

namespace SlayTheRelicsExporter.RelicStats.Relics;

internal sealed class RoyalPoisonStat : RelicStatTracker<RoyalPoison>
{
    public override string RelicEntry => RelicStatIds.RoyalPoison;
    public override string Label => "HP lost: ";
    public override string? ScopedHookMethod => nameof(RoyalPoison.AfterPlayerTurnStart);

    public override void OnDamageDealt(Player owner, AbstractModel sourceModel, int unblockedDamage, RunRelicStatsStore store)
    {
        if (unblockedDamage > 0)
        {
            store.IncrementAmount(owner.NetId, StorageKey, unblockedDamage);
        }
    }
}
