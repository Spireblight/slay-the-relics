// Derived in part from StsRelicStats (MIT License, Copyright (c) 2020 ForgottenArbiter). See LICENSE-RelicStats.

using System.Collections.Generic;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Relics;
using SlayTheRelicsExporter.RelicStats.Core;
using SlayTheRelicsExporter.RelicStats.Framework;

namespace SlayTheRelicsExporter.RelicStats.Relics;

internal sealed class ClawsStat : RelicStatTracker<Claws>
{
    public override string RelicEntry => RelicStatIds.Claws;
    public override RelicStatKind Kind => RelicStatKind.CardList;
    public override string Label => "Cards transformed: ";

    public override void OnOriginalCardsTransformed(Player owner, AbstractModel sourceModel, IReadOnlyList<string> originalTitles, RunRelicStatsStore store)
    {
        store.AppendCards(owner.NetId, StorageKey, originalTitles);
    }
}
