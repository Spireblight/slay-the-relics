// Derived in part from StsRelicStats (MIT License, Copyright (c) 2020 ForgottenArbiter). See LICENSE-RelicStats.

using System.Collections.Generic;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Relics;
using SlayTheRelicsExporter.RelicStats.Core;
using SlayTheRelicsExporter.RelicStats.Framework;

namespace SlayTheRelicsExporter.RelicStats.Relics;

internal sealed class BiiigHugStat : RelicStatTracker<BiiigHug>
{
    public override string RelicEntry => RelicStatIds.BiiigHug;
    public override RelicStatKind Kind => RelicStatKind.BiiigHug;
    public override string? ScopedHookMethod => nameof(BiiigHug.AfterShuffle);

    public override void OnCardsRemovedFromDeck(Player owner, AbstractModel sourceModel, IReadOnlyList<string> cardTitles, RunRelicStatsStore store)
    {
        store.AppendCards(owner.NetId, StorageKey, cardTitles);
    }

    public override void OnCombatCardsGenerated(Player owner, AbstractModel sourceModel, IReadOnlyList<CardModel> cards, RunRelicStatsStore store)
    {
        if (cards.Count > 0)
        {
            store.IncrementAmount(owner.NetId, StorageKey, cards.Count);
        }
    }
}
