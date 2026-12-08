// Derived in part from StsRelicStats (MIT License, Copyright (c) 2020 ForgottenArbiter). See LICENSE-RelicStats.

using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Relics;
using SlayTheRelicsExporter.RelicStats.Core;
using SlayTheRelicsExporter.RelicStats.Framework;

namespace SlayTheRelicsExporter.RelicStats.Relics;

internal sealed class BookmarkStat : RelicStatTracker<Bookmark>
{
    public override string RelicEntry => RelicStatIds.Bookmark;
    public override RelicStatKind Kind => RelicStatKind.CombatExtendedInt;
    public override string Label => "Energy discounted: ";
    public override string? ScopedHookMethod => nameof(Bookmark.AfterFlush);

    public override void OnCardEnergyDiscounted(Player owner, AbstractModel sourceModel, int energySaved, RunRelicStatsStore store)
    {
        if (energySaved > 0)
        {
            store.IncrementAmount(owner.NetId, StorageKey, energySaved);
        }
    }
}
