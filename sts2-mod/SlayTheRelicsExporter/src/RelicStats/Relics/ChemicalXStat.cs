// Derived in part from StsRelicStats (MIT License, Copyright (c) 2020 ForgottenArbiter). See LICENSE-RelicStats.

using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Relics;
using SlayTheRelicsExporter.RelicStats.Core;
using SlayTheRelicsExporter.RelicStats.Framework;

namespace SlayTheRelicsExporter.RelicStats.Relics;

internal sealed class ChemicalXStat : RelicStatTracker<ChemicalX>
{
    public override string RelicEntry => RelicStatIds.ChemicalX;
    public override RelicStatKind Kind => RelicStatKind.CombatExtendedInt;
    public override string Label => "X-Cost cards played: ";

    public override void OnBeforeCardPlayed(Player owner, RelicModel relic, CardPlay cardPlay, RunRelicStatsStore store)
    {
        if (cardPlay.Card.EnergyCost.CostsX || cardPlay.Card.HasStarCostX)
        {
            store.IncrementAmount(owner.NetId, StorageKey);
        }
    }
}
