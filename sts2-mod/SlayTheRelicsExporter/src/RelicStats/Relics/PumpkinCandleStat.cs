// Derived in part from StsRelicStats (MIT License, Copyright (c) 2020 ForgottenArbiter). See LICENSE-RelicStats.

using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Relics;
using SlayTheRelicsExporter.RelicStats.Core;
using SlayTheRelicsExporter.RelicStats.Framework;

namespace SlayTheRelicsExporter.RelicStats.Relics;

internal sealed class PumpkinCandleStat : RelicStatTracker<PumpkinCandle>
{
    public override string RelicEntry => RelicStatIds.PumpkinCandle;
    public override RelicStatKind Kind => RelicStatKind.CombatExtendedInt;
    public override string Label => "Energy gained: ";

    public override void OnTurnEnergyReset(Player owner, RelicModel relic, RunRelicStatsStore store)
    {
        if (relic is PumpkinCandle candle && candle.KindleCount > 0)
        {
            int amount = candle.DynamicVars.Energy.IntValue;
            if (amount > 0)
            {
                store.IncrementAmount(owner.NetId, StorageKey, amount);
            }
        }
    }
}
