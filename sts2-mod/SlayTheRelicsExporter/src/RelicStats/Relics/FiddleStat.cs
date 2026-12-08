// Derived in part from StsRelicStats (MIT License, Copyright (c) 2020 ForgottenArbiter). See LICENSE-RelicStats.

using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Relics;
using SlayTheRelicsExporter.RelicStats.Core;
using SlayTheRelicsExporter.RelicStats.Framework;

namespace SlayTheRelicsExporter.RelicStats.Relics;

internal sealed class FiddleStat : HandDrawRelicStat<Fiddle>
{
    public override string RelicEntry => RelicStatIds.Fiddle;

    public override void OnDrawPrevented(Player owner, RelicModel relic, int cardsBlocked, RunRelicStatsStore store)
    {
        if (cardsBlocked > 0)
        {
            store.IncrementAmount(owner.NetId, StorageKey, -cardsBlocked);
        }
    }
}
