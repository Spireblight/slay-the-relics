// Derived in part from StsRelicStats (MIT License, Copyright (c) 2020 ForgottenArbiter). See LICENSE-RelicStats.

using System;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Relics;
using SlayTheRelicsExporter.RelicStats.Core;
using SlayTheRelicsExporter.RelicStats.Framework;

namespace SlayTheRelicsExporter.RelicStats.Relics;

internal sealed class BrilliantScarfStat : RelicStatTracker<BrilliantScarf>
{
    public override string RelicEntry => RelicStatIds.BrilliantScarf;
    public override RelicStatKind Kind => RelicStatKind.MummifiedHand;
    public override string Label => "Energy discounted: ";

    public override void OnBeforeCardPlayed(Player owner, RelicModel relic, CardPlay cardPlay, RunRelicStatsStore store)
    {
        if (relic is not BrilliantScarf scarf || cardPlay.IsAutoPlay || cardPlay.PlayIndex != 0 || cardPlay.Card.Owner != owner)
            return;

        if (scarf.DisplayAmount != scarf.DynamicVars.Cards.IntValue - 1)
            return;

        var card = cardPlay.Card;
        var combatState = card.CombatState ?? owner.Creature.CombatState;
        if (combatState == null)
            return;

        int energySaved = 0;
        if (!card.EnergyCost.CostsX && card.EnergyCost.Canonical >= 0)
        {
            decimal cost = card.EnergyCost.GetWithModifiers(CostModifiers.Local);
            foreach (var listener in combatState.IterateHookListeners())
            {
                if (listener != scarf)
                    listener.TryModifyEnergyCostInCombat(card, cost, out cost);
            }
            foreach (var listener in combatState.IterateHookListeners())
            {
                if (listener != scarf)
                    listener.TryModifyEnergyCostInCombatLate(card, cost, out cost);
            }
            energySaved = Math.Max(0, (int)cost);
        }

        int starsSaved = 0;
        if (!card.HasStarCostX && card.CurrentStarCost >= 0)
        {
            decimal starCost = card.CurrentStarCost;
            foreach (var listener in combatState.IterateHookListeners())
            {
                if (listener != scarf)
                    listener.TryModifyStarCost(card, starCost, out starCost);
            }
            starsSaved = Math.Max(0, (int)starCost);
        }

        if (energySaved > 0)
        {
            store.IncrementAmount(owner.NetId, StorageKey, energySaved);
        }
        if (starsSaved > 0)
        {
            store.IncrementSecondaryAmount(owner.NetId, StorageKey, starsSaved);
        }
    }
}
