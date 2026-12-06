// Derived in part from StsRelicStats (MIT License, Copyright (c) 2020 ForgottenArbiter). See LICENSE-RelicStats.

using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Relics;
using SlayTheRelicsExporter.RelicStats.Core;
using SlayTheRelicsExporter.RelicStats.Framework;

namespace SlayTheRelicsExporter.RelicStats.Relics;

internal sealed class PetrifiedToadStat : RelicStatTracker<PetrifiedToad>
{
    public override string RelicEntry => RelicStatIds.PetrifiedToad;
    public override string Label => "Potion-Shaped Rocks generated: ";
    public override string? ScopedHookMethod => nameof(PetrifiedToad.BeforeCombatStartLate);

    public override void OnPotionProcured(Player owner, AbstractModel sourceModel, PotionModel potion, RunRelicStatsStore store)
    {
        store.IncrementAmount(owner.NetId, StorageKey);
    }
}
