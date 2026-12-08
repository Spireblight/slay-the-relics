// Derived in part from StsRelicStats (MIT License, Copyright (c) 2020 ForgottenArbiter). See LICENSE-RelicStats.

using System;
using System.Collections.Generic;
using System.Linq;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Orbs;
using MegaCrit.Sts2.Core.Models.Powers;
using SlayTheRelicsExporter.RelicStats.Core;

namespace SlayTheRelicsExporter.RelicStats.Framework;

internal interface IDeltaModifierTracker
{
    Type TargetRelicType { get; }
    string ModifyMethodName { get; }
    string AfterModifyingMethodName { get; }
    string StorageKey { get; }
    int ComputeDelta(decimal originalAmount, decimal modifiedResult);
}

internal abstract class HealingRelicStat<TRelic> : RelicStatTracker<TRelic> where TRelic : RelicModel
{
    public override RelicStatKind Kind => RelicStatKind.SingleInt;
    public override string Label => "HP healed: ";

    public override void OnHealed(Player owner, AbstractModel sourceModel, Creature target, int hpGained, RunRelicStatsStore store)
    {
        if (target == owner.Creature && hpGained > 0)
        {
            store.IncrementAmount(owner.NetId, StorageKey, hpGained);
        }
    }
}

internal abstract class MaxHpRelicStat<TRelic> : RelicStatTracker<TRelic> where TRelic : RelicModel
{
    public override RelicStatKind Kind => RelicStatKind.SingleInt;
    public override string Label => "Max HP gained: ";

    public override void OnMaxHpGained(Player owner, AbstractModel sourceModel, Creature target, int maxHpGained, RunRelicStatsStore store)
    {
        if (target == owner.Creature && maxHpGained > 0)
        {
            store.IncrementAmount(owner.NetId, StorageKey, maxHpGained);
        }
    }
}

internal abstract class GoldRelicStat<TRelic> : RelicStatTracker<TRelic> where TRelic : RelicModel
{
    public override RelicStatKind Kind => RelicStatKind.SingleInt;
    public override string Label => "Gold earned: ";

    public override void OnGoldGained(Player owner, AbstractModel sourceModel, int goldGained, RunRelicStatsStore store)
    {
        if (goldGained > 0)
        {
            store.IncrementAmount(owner.NetId, StorageKey, goldGained);
        }
    }
}

internal abstract class DamageRelicStat<TRelic> : RelicStatTracker<TRelic> where TRelic : RelicModel
{
    public override RelicStatKind Kind => RelicStatKind.CombatExtendedInt;
    public override string Label => "Damage dealt: ";

    public override void OnDamageDealt(Player owner, AbstractModel sourceModel, int unblockedDamage, RunRelicStatsStore store)
    {
        if (unblockedDamage > 0)
        {
            store.IncrementAmount(owner.NetId, StorageKey, unblockedDamage);
        }
    }
}

internal abstract class BlockRelicStat<TRelic> : RelicStatTracker<TRelic> where TRelic : RelicModel
{
    public override RelicStatKind Kind => RelicStatKind.CombatExtendedInt;
    public override string Label => "Block gained: ";

    public override void OnBlockGained(Player owner, AbstractModel sourceModel, Creature target, int blockGained, RunRelicStatsStore store)
    {
        if (blockGained > 0)
        {
            store.IncrementAmount(owner.NetId, StorageKey, blockGained);
        }
    }
}

internal abstract class BlockDoublerRelicStat<TRelic> : RelicStatTracker<TRelic> where TRelic : RelicModel
{
    public override RelicStatKind Kind => RelicStatKind.CombatExtendedInt;
    public override string Label => "Block gained: ";

    protected abstract bool ShouldRecord(CardModel? cardSource, CardPlay? cardPlay);

    public override void OnModifiedBlockAmount(
        Player owner,
        RelicModel relic,
        decimal modifiedBlock,
        CardModel? cardSource,
        CardPlay? cardPlay,
        RunRelicStatsStore store)
    {
        if (modifiedBlock <= 0m || !ShouldRecord(cardSource, cardPlay))
            return;

        int extra = (int)Math.Floor(modifiedBlock) - (int)Math.Floor(modifiedBlock / 2m);
        if (extra > 0)
        {
            store.IncrementAmount(owner.NetId, StorageKey, extra);
        }
    }
}

internal abstract class EnergyRelicStat<TRelic> : RelicStatTracker<TRelic> where TRelic : RelicModel
{
    public override RelicStatKind Kind => RelicStatKind.CombatExtendedInt;
    public override string Label => "Energy gained: ";

    public override void OnEnergyGained(Player owner, AbstractModel sourceModel, int energyGained, RunRelicStatsStore store)
    {
        if (energyGained > 0)
        {
            store.IncrementAmount(owner.NetId, StorageKey, energyGained);
        }
    }
}

internal abstract class DrawRelicStat<TRelic> : RelicStatTracker<TRelic> where TRelic : RelicModel
{
    public override RelicStatKind Kind => RelicStatKind.CombatExtendedInt;
    public override string Label => "Cards drawn: ";

    public override void OnCardsDrawn(Player owner, AbstractModel sourceModel, int cardCount, RunRelicStatsStore store)
    {
        if (cardCount > 0)
        {
            store.IncrementAmount(owner.NetId, StorageKey, cardCount);
        }
    }
}

internal abstract class HandDrawRelicStat<TRelic> : RelicStatTracker<TRelic> where TRelic : RelicModel
{
    public override RelicStatKind Kind => RelicStatKind.CombatExtendedInt;
    public override string Label => "Cards drawn: ";
}

internal abstract class PowerRelicStat<TRelic> : RelicStatTracker<TRelic> where TRelic : RelicModel
{
    public override RelicStatKind Kind => RelicStatKind.CombatExtendedInt;

    public override void OnPowerApplied(Player owner, AbstractModel sourceModel, PowerModel power, int amount, RunRelicStatsStore store)
    {
        if (amount > 0)
        {
            store.IncrementAmount(owner.NetId, StorageKey, amount);
        }
    }
}

internal abstract class StarsRelicStat<TRelic> : RelicStatTracker<TRelic> where TRelic : RelicModel
{
    public override RelicStatKind Kind => RelicStatKind.CombatExtendedInt;
    public override string Label => "Stars gained: ";

    public override void OnStarsGained(Player owner, AbstractModel sourceModel, int starsGained, RunRelicStatsStore store)
    {
        if (starsGained > 0)
        {
            store.IncrementAmount(owner.NetId, StorageKey, starsGained);
        }
    }
}

internal abstract class OstySummonRelicStat<TRelic> : RelicStatTracker<TRelic> where TRelic : RelicModel
{
    public override RelicStatKind Kind => RelicStatKind.CombatExtendedInt;
    public override string Label => "Osty HP summoned: ";

    public override void OnOstySummoned(Player owner, AbstractModel sourceModel, int hpSummoned, RunRelicStatsStore store)
    {
        if (hpSummoned > 0)
        {
            store.IncrementAmount(owner.NetId, StorageKey, hpSummoned);
        }
    }
}

internal abstract class OrbRelicStat<TRelic> : RelicStatTracker<TRelic> where TRelic : RelicModel
{
    public override RelicStatKind Kind => RelicStatKind.Orbs;

    protected static int GetOrbBucketIndex(OrbModel orb) => orb switch
    {
        LightningOrb => 0,
        FrostOrb => 1,
        DarkOrb => 2,
        PlasmaOrb => 3,
        GlassOrb => 4,
        _ => -1,
    };

    protected void RecordOrbTrigger(Player owner, OrbModel orb, RunRelicStatsStore store) =>
        store.RecordOrbTrigger(owner.NetId, StorageKey, GetOrbBucketIndex(orb));
}

internal abstract class CardTransformRelicStat<TRelic> : RelicStatTracker<TRelic> where TRelic : RelicModel
{
    public override RelicStatKind Kind => RelicStatKind.CardList;
    public override string Label => "Cards obtained: ";

    public override void OnCardsTransformed(Player owner, AbstractModel sourceModel, IReadOnlyList<string> cardTitles, RunRelicStatsStore store)
    {
        store.AppendCards(owner.NetId, StorageKey, cardTitles);
    }
}

internal abstract class CardUpgradeRelicStat<TRelic> : RelicStatTracker<TRelic> where TRelic : RelicModel
{
    public override RelicStatKind Kind => RelicStatKind.CardList;
    public override string Label => "Cards upgraded: ";

    public override void OnCardsUpgraded(Player owner, AbstractModel sourceModel, IReadOnlyList<string> cardTitles, RunRelicStatsStore store)
    {
        store.AppendCards(owner.NetId, StorageKey, cardTitles);
    }
}

internal abstract class RewardTriggerRelicStat<TRelic> : RelicStatTracker<TRelic> where TRelic : RelicModel
{
    public override RelicStatKind Kind => RelicStatKind.SingleInt;

    public override void OnModifiedRewards(Player owner, RelicModel relic, RunRelicStatsStore store)
    {
        store.IncrementAmount(owner.NetId, StorageKey);
    }
}

internal abstract class RestSiteRewardTriggerRelicStat<TRelic> : RelicStatTracker<TRelic> where TRelic : RelicModel
{
    public override RelicStatKind Kind => RelicStatKind.SingleInt;

    public override void OnModifiedRestSiteHealRewards(Player owner, RelicModel relic, RunRelicStatsStore store)
    {
        store.IncrementAmount(owner.NetId, StorageKey);
    }
}

internal abstract class ShopDiscountRelicStat<TRelic> : RelicStatTracker<TRelic> where TRelic : RelicModel
{
    public override RelicStatKind Kind => RelicStatKind.ShopDiscount;
    public override string Label => "Gold saved: ";

    public override void OnShopItemPurchased(Player owner, int goldSaved, RunRelicStatsStore store)
    {
        if (goldSaved > 0)
        {
            store.IncrementAmount(owner.NetId, StorageKey, goldSaved);
        }
    }
}

internal abstract class SneckoRelicStat<TRelic> : RelicStatTracker<TRelic> where TRelic : RelicModel
{
    private static readonly Dictionary<ulong, Dictionary<CardModel, int>> OriginalCosts = new();

    public override RelicStatKind Kind => RelicStatKind.Snecko;

    public override void OnCombatStarted() => OriginalCosts.Clear();

    public override void OnCardDrawn(Player owner, RelicModel relic, CardModel card, int preCost, int newCost, RunRelicStatsStore store)
    {
        if (card.Owner != owner || card.EnergyCost.Canonical < 0 || card.EnergyCost.CostsX || !owner.Creature.HasPower<ConfusedPower>())
            return;

        if (!OriginalCosts.TryGetValue(owner.NetId, out var map))
        {
            map = new Dictionary<CardModel, int>();
            OriginalCosts[owner.NetId] = map;
        }

        if (!map.TryGetValue(card, out int originalCost))
        {
            originalCost = preCost;
            map[card] = originalCost;
        }

        int effectiveNewCost = ApplyRelicCombatCostModifiers(owner, card, newCost);
        int effectiveOriginalCost = ApplyRelicCombatCostModifiers(owner, card, originalCost);
        store.RecordSneckoDraw(owner.NetId, StorageKey, effectiveNewCost, effectiveOriginalCost);
    }

    // Apply relic TryModifyEnergyCostInCombat modifiers (e.g. Spiked Gauntlets +1 on Powers) without running
    // TryModifyEnergyCostInCombatLate, so temporary zero-cost powers/relics don't skew Snecko rolls.
    private static int ApplyRelicCombatCostModifiers(Player owner, CardModel card, int baseCost)
    {
        decimal cost = baseCost;
        foreach (var ownedRelic in owner.Relics)
        {
            ownedRelic.TryModifyEnergyCostInCombat(card, cost, out cost);
        }
        return Math.Max(0, (int)cost);
    }
}

internal abstract class DeltaModifierRelicStat<TRelic> : RelicStatTracker<TRelic>, IDeltaModifierTracker
    where TRelic : RelicModel
{
    public Type TargetRelicType => typeof(TRelic);
    public abstract string ModifyMethodName { get; }
    public abstract string AfterModifyingMethodName { get; }
    public abstract int ComputeDelta(decimal originalAmount, decimal modifiedResult);
}

internal abstract class DamageModifierRelicStat<TRelic> : RelicStatTracker<TRelic>
    where TRelic : RelicModel
{
    public override RelicStatKind Kind => RelicStatKind.CombatExtendedInt;

    public override void OnDamageModifierDelta(Player owner, RelicModel relic, int delta, RunRelicStatsStore store)
    {
        if (delta > 0)
        {
            store.IncrementAmount(owner.NetId, StorageKey, delta);
        }
    }
}

internal abstract class DeckCardModifierCountRelicStat<TRelic> : RelicStatTracker<TRelic> where TRelic : RelicModel
{
    public override RelicStatKind Kind => RelicStatKind.SingleInt;

    public override void OnModifiedCardAddedToDeck(Player owner, RelicModel relic, CardModel card, RunRelicStatsStore store)
    {
        store.IncrementAmount(owner.NetId, StorageKey);
    }
}

internal abstract class CardUpgradeCountRelicStat<TRelic> : RelicStatTracker<TRelic> where TRelic : RelicModel
{
    public override string Label => "Cards upgraded: ";

    public override void OnCardsUpgraded(Player owner, AbstractModel sourceModel, IReadOnlyList<string> cardTitles, RunRelicStatsStore store)
    {
        if (cardTitles.Count > 0)
        {
            store.IncrementAmount(owner.NetId, StorageKey, cardTitles.Count);
        }
    }
}

internal abstract class CardEnchantRelicStat<TRelic> : RelicStatTracker<TRelic> where TRelic : RelicModel
{
    public override RelicStatKind Kind => RelicStatKind.CardList;
    public override string Label => "Cards enchanted: ";

    public override void OnCardEnchanted(Player owner, AbstractModel sourceModel, string cardTitle, RunRelicStatsStore store)
    {
        store.AppendCards(owner.NetId, StorageKey, new[] { cardTitle });
    }
}

internal abstract class CardRemovalRelicStat<TRelic> : RelicStatTracker<TRelic> where TRelic : RelicModel
{
    public override RelicStatKind Kind => RelicStatKind.CardList;
    public override string Label => "Cards removed: ";

    public override void OnCardsRemovedFromDeck(Player owner, AbstractModel sourceModel, IReadOnlyList<string> cardTitles, RunRelicStatsStore store)
    {
        store.AppendCards(owner.NetId, StorageKey, cardTitles);
    }
}

internal abstract class CardDeckAddRelicStat<TRelic> : RelicStatTracker<TRelic> where TRelic : RelicModel
{
    public override RelicStatKind Kind => RelicStatKind.CardList;
    public override string Label => "Cards obtained: ";

    protected virtual bool ShouldRecordCard(CardModel card) => true;

    public override void OnCardsAddedToDeck(Player owner, AbstractModel sourceModel, IReadOnlyList<CardModel> cards, RunRelicStatsStore store)
    {
        store.AppendCards(owner.NetId, StorageKey, cards.Where(ShouldRecordCard).Select(c => c.Title));
    }
}
