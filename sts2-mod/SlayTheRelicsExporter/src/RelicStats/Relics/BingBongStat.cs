// Derived in part from StsRelicStats (MIT License, Copyright (c) 2020 ForgottenArbiter). See LICENSE-RelicStats.

using System.Collections.Generic;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Relics;
using SlayTheRelicsExporter.RelicStats.Core;
using SlayTheRelicsExporter.RelicStats.Framework;

namespace SlayTheRelicsExporter.RelicStats.Relics;

internal sealed class BingBongStat : RelicStatTracker<BingBong>
{
    public override string RelicEntry => RelicStatIds.BingBong;
    public override RelicStatKind Kind => RelicStatKind.SingleInt;
    public override string Label => "Cards copied: ";

    public override void OnCardsAddedToDeck(Player owner, AbstractModel sourceModel, IReadOnlyList<CardModel> cards, RunRelicStatsStore store)
    {
        if (cards.Count > 0)
        {
            store.IncrementAmount(owner.NetId, StorageKey, cards.Count);
        }
    }
}
