// Derived in part from StsRelicStats (MIT License, Copyright (c) 2020 ForgottenArbiter). See LICENSE-RelicStats.

using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Relics;
using SlayTheRelicsExporter.RelicStats.Core;
using SlayTheRelicsExporter.RelicStats.Framework;

namespace SlayTheRelicsExporter.RelicStats.Relics;

internal sealed class UnsettlingLampStat : RelicStatTracker<UnsettlingLamp>
{
    public override string RelicEntry => RelicStatIds.UnsettlingLamp;
    public override RelicStatKind Kind => RelicStatKind.CombatOnlyInt;
    public override string Label => "Debuffs doubled: ";

    public override void OnModifiedPowerAmountGiven(Player owner, RelicModel relic, PowerModel power, RunRelicStatsStore store)
    {
        store.IncrementAmount(owner.NetId, StorageKey);
    }
}
