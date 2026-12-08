// Derived in part from StsRelicStats (MIT License, Copyright (c) 2020 ForgottenArbiter). See LICENSE-RelicStats.

using System.Collections.Generic;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Relics;
using SlayTheRelicsExporter.RelicStats.Core;
using SlayTheRelicsExporter.RelicStats.Framework;

namespace SlayTheRelicsExporter.RelicStats.Relics;

internal sealed class PowerCellStat : RelicStatTracker<PowerCell>
{
    public override string RelicEntry => RelicStatIds.PowerCell;
    public override RelicStatKind Kind => RelicStatKind.CombatOnlyInt;
    public override string Label => "Cards fetched: ";
    public override string? ScopedHookMethod => nameof(PowerCell.BeforeSideTurnStart);

    public override void OnCardsAddedToHand(Player owner, AbstractModel sourceModel, IReadOnlyList<CardModel> cards, RunRelicStatsStore store)
    {
        if (cards.Count > 0)
        {
            store.IncrementAmount(owner.NetId, StorageKey, cards.Count);
        }
    }
}
