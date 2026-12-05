// Derived in part from StsRelicStats (MIT License, Copyright (c) 2020 ForgottenArbiter). See LICENSE-RelicStats.

using System;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Relics;
using SlayTheRelicsExporter.RelicStats.Core;
using SlayTheRelicsExporter.RelicStats.Framework;

namespace SlayTheRelicsExporter.RelicStats.Relics;

internal sealed class SpikedGauntletsStat : RelicStatTracker<SpikedGauntlets>
{
    public override string RelicEntry => RelicStatIds.SpikedGauntlets;
    public override RelicStatKind Kind => RelicStatKind.TurnExtendedInt;
    public override string Label => "Energy lost: ";

    public override void OnBeforeCardPlayed(Player owner, RelicModel relic, CardPlay cardPlay, RunRelicStatsStore store)
    {
        if (!cardPlay.IsFirstInSeries || cardPlay.IsAutoPlay)
            return;

        var card = cardPlay.Card;
        if (card.Owner != owner || card.Type != CardType.Power || card.EnergyCost.CostsX)
            return;

        int spent = cardPlay.Resources.EnergySpent;
        if (spent <= 0)
            return;

        var combatState = card.CombatState;
        if (combatState == null)
        {
            store.IncrementAmount(owner.NetId, StorageKey, 1);
            return;
        }

        decimal cost = card.EnergyCost.GetWithModifiers(CostModifiers.Local);
        if (cost < 0m)
            return;

        foreach (var item in combatState.IterateHookListeners())
        {
            if (ReferenceEquals(item, relic))
                continue;
            item.TryModifyEnergyCostInCombat(card, cost, out cost);
        }
        foreach (var item in combatState.IterateHookListeners())
        {
            item.TryModifyEnergyCostInCombatLate(card, cost, out cost);
        }

        int withoutGauntlets = Math.Max(0, (int)cost);
        int extra = Math.Clamp(spent - withoutGauntlets, 0, 1);
        if (extra > 0)
        {
            store.IncrementAmount(owner.NetId, StorageKey, extra);
        }
    }
}
