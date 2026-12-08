// Derived in part from StsRelicStats (MIT License, Copyright (c) 2020 ForgottenArbiter). See LICENSE-RelicStats.

using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Relics;
using SlayTheRelicsExporter.RelicStats.Core;
using SlayTheRelicsExporter.RelicStats.Framework;

namespace SlayTheRelicsExporter.RelicStats.Relics;

internal sealed class ThrowingAxeStat : RelicStatTracker<ThrowingAxe>
{
    public override string RelicEntry => RelicStatIds.ThrowingAxe;
    public override RelicStatKind Kind => RelicStatKind.SingleInt;
    public override string Label => "Cards replayed: ";

    public override void OnModifiedCardPlayCount(Player owner, RelicModel relic, CardModel card, RunRelicStatsStore store)
    {
        store.IncrementAmount(owner.NetId, StorageKey);
    }
}
