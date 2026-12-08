// Derived in part from StsRelicStats (MIT License, Copyright (c) 2020 ForgottenArbiter). See LICENSE-RelicStats.

using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Relics;
using SlayTheRelicsExporter.RelicStats.Core;
using SlayTheRelicsExporter.RelicStats.Framework;

namespace SlayTheRelicsExporter.RelicStats.Relics;

internal sealed class PaelsFleshStat : RelicStatTracker<PaelsFlesh>
{
    public override string RelicEntry => RelicStatIds.PaelsFlesh;
    public override RelicStatKind Kind => RelicStatKind.CombatExtendedInt;
    public override string Label => "Energy gained: ";

    public override void OnTurnEnergyReset(Player owner, RelicModel relic, RunRelicStatsStore store)
    {
        if (owner.PlayerCombatState is { TurnNumber: >= 3 })
        {
            int amount = relic.DynamicVars.Energy.IntValue;
            if (amount > 0)
            {
                store.IncrementAmount(owner.NetId, StorageKey, amount);
            }
        }
    }
}
