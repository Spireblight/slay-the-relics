// Derived in part from StsRelicStats (MIT License, Copyright (c) 2020 ForgottenArbiter). See LICENSE-RelicStats.

using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Models.Relics;
using SlayTheRelicsExporter.RelicStats.Core;
using SlayTheRelicsExporter.RelicStats.Framework;

namespace SlayTheRelicsExporter.RelicStats.Relics;

internal sealed class HelicalDartStat : PowerRelicStat<HelicalDart>
{
    public override string RelicEntry => RelicStatIds.HelicalDart;
    public override string Label => "Dexterity gained: ";
    public override string? ScopedHookMethod => nameof(HelicalDart.AfterCardPlayed);

    public override void OnPowerApplied(Player owner, AbstractModel sourceModel, PowerModel power, int amount, RunRelicStatsStore store)
    {
        if (power is HelicalDartPower && power.Owner == owner.Creature && amount > 0)
        {
            store.IncrementAmount(owner.NetId, StorageKey, amount);
        }
    }
}
