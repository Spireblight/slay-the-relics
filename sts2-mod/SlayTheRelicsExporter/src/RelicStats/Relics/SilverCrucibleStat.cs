// Derived in part from StsRelicStats (MIT License, Copyright (c) 2020 ForgottenArbiter). See LICENSE-RelicStats.

using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Relics;
using SlayTheRelicsExporter.RelicStats.Core;
using SlayTheRelicsExporter.RelicStats.Framework;

namespace SlayTheRelicsExporter.RelicStats.Relics;

internal sealed class SilverCrucibleStat : RelicStatTracker<SilverCrucible>
{
    public override string RelicEntry => RelicStatIds.SilverCrucible;
    public override RelicStatKind Kind => RelicStatKind.CardList;
    public override string Label => "Cards upgraded: ";

    public override void OnModifiedCardAddedToDeck(Player owner, RelicModel relic, CardModel card, RunRelicStatsStore store)
    {
        store.AppendCards(owner.NetId, StorageKey, new[] { card.Title });
    }
}
