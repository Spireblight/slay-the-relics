// Derived in part from StsRelicStats (MIT License, Copyright (c) 2020 ForgottenArbiter). See LICENSE-RelicStats.

using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Relics;
using SlayTheRelicsExporter.RelicStats.Core;
using SlayTheRelicsExporter.RelicStats.Framework;

namespace SlayTheRelicsExporter.RelicStats.Relics;

internal sealed class MiniatureTentStat : RelicStatTracker<MiniatureTent>
{
    public override string RelicEntry => RelicStatIds.MiniatureTent;
    public override RelicStatKind Kind => RelicStatKind.SingleInt;
    public override string Label => "Extra Rest Site actions: ";

    public override void OnRestSiteOptionCompleted(Player owner, RelicModel relic, int choicesAtThisRestSite, RunRelicStatsStore store)
    {
        if (choicesAtThisRestSite > 1)
        {
            store.IncrementAmount(owner.NetId, StorageKey);
        }
    }
}
