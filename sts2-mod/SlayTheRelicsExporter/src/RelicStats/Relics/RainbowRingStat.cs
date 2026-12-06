// Derived in part from StsRelicStats (MIT License, Copyright (c) 2020 ForgottenArbiter). See LICENSE-RelicStats.

using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Models.Relics;
using SlayTheRelicsExporter.RelicStats.Core;
using SlayTheRelicsExporter.RelicStats.Framework;

namespace SlayTheRelicsExporter.RelicStats.Relics;

internal sealed class RainbowRingStat : PowerRelicStat<RainbowRing>
{
    public override string RelicEntry => RelicStatIds.RainbowRing;
    public override string Label => "Strength/Dexterity gained: ";
    public override string? ScopedHookMethod => nameof(RainbowRing.AfterCardPlayed);

    public override void OnPowerApplied(Player owner, AbstractModel sourceModel, PowerModel power, int amount, RunRelicStatsStore store)
    {
        if (power is DexterityPower && power.Owner == owner.Creature && amount > 0)
        {
            store.IncrementAmount(owner.NetId, StorageKey, amount);
        }
    }
}
