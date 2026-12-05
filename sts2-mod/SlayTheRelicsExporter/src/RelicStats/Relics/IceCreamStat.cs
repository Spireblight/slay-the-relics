// Derived in part from StsRelicStats (MIT License, Copyright (c) 2020 ForgottenArbiter). See LICENSE-RelicStats.

using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Relics;
using SlayTheRelicsExporter.RelicStats.Core;
using SlayTheRelicsExporter.RelicStats.Framework;

namespace SlayTheRelicsExporter.RelicStats.Relics;

internal sealed class IceCreamStat : RelicStatTracker<IceCream>
{
    public override string RelicEntry => RelicStatIds.IceCream;
    public override RelicStatKind Kind => RelicStatKind.CombatExtendedInt;
    public override string Label => "Energy retained: ";

    public override void OnPreventedEnergyReset(Player owner, RelicModel relic, int energyRetained, RunRelicStatsStore store)
    {
        if (energyRetained > 0)
        {
            store.IncrementAmount(owner.NetId, StorageKey, energyRetained);
        }
    }
}
