// Derived in part from StsRelicStats (MIT License, Copyright (c) 2020 ForgottenArbiter). See LICENSE-RelicStats.

using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Relics;
using SlayTheRelicsExporter.RelicStats.Core;
using SlayTheRelicsExporter.RelicStats.Framework;

namespace SlayTheRelicsExporter.RelicStats.Relics;

internal sealed class DelicateFrondStat : RelicStatTracker<DelicateFrond>
{
    public override string RelicEntry => RelicStatIds.DelicateFrond;
    public override string Label => "Potions generated: ";
    public override string? ScopedHookMethod => nameof(DelicateFrond.BeforeCombatStart);

    public override void OnPotionProcured(Player owner, AbstractModel sourceModel, PotionModel potion, RunRelicStatsStore store)
    {
        store.IncrementAmount(owner.NetId, StorageKey);
    }
}
