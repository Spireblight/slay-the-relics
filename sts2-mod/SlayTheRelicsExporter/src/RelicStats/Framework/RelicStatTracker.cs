// Derived in part from StsRelicStats (MIT License, Copyright (c) 2020 ForgottenArbiter). See LICENSE-RelicStats.

using System;
using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Models;
using SlayTheRelicsExporter.RelicStats.Core;

namespace SlayTheRelicsExporter.RelicStats.Framework;

internal enum DamageModifierRole
{
    None,
    AdditiveAdded,
    MultiplicativeAdded,
    MultiplicativePrevented,
}

/// <summary>
/// Base class for per-relic stats trackers discovered automatically by <see cref="RelicTrackerRegistry"/>.
/// Subclasses declare metadata and override only the engine callbacks relevant to their relic.
/// </summary>
internal abstract class RelicStatTracker
{
    public abstract string RelicEntry { get; }
    public virtual RelicStatKind Kind => RelicStatKind.SingleInt;
    public virtual string Label => "";
    public virtual string? StorageKeyOverride => null;
    public string StorageKey => StorageKeyOverride ?? RelicEntry;

    public RelicStatDefinition Definition => new(RelicEntry, Kind, Label, StorageKeyOverride);

    public abstract Type PrimaryRelicType { get; }
    public virtual IReadOnlyList<Type> ObservedModelTypes => new[] { PrimaryRelicType };

    public virtual Type? ScopedHookTargetType => null;
    public virtual string? ScopedHookMethod => null;
    public virtual Type[]? ScopedHookParameterTypes => null;
    public virtual DamageModifierRole DamageModifierRole => DamageModifierRole.None;

    public virtual void ApplyCustomPatches(Harmony harmony) { }

    public virtual Player? ResolveOwner(AbstractModel model)
    {
        if (model is RelicModel relic)
            return RelicStatsManager.TryGetRelicOwner(relic);

        if (model is PowerModel power)
        {
            var player = power.Owner?.Player;
            if (player != null && player.Relics.Any(r => PrimaryRelicType.IsInstanceOfType(r)))
                return player;
        }

        return null;
    }

    public virtual void OnRelicObtained(Player player, RelicModel relic, RunRelicStatsStore store) { }
    public virtual void OnCombatStarted() { }
    public virtual void SyncNativeCounter(Player player, RelicModel relic, RunRelicStatsStore store) { }

    public virtual void OnDamageDealt(Player owner, AbstractModel sourceModel, int unblockedDamage, RunRelicStatsStore store) { }
    public virtual void OnBlockGained(Player owner, AbstractModel sourceModel, Creature target, int blockGained, RunRelicStatsStore store) { }
    public virtual void OnHealed(Player owner, AbstractModel sourceModel, Creature target, int hpGained, RunRelicStatsStore store) { }
    public virtual void OnMaxHpGained(Player owner, AbstractModel sourceModel, Creature target, int maxHpGained, RunRelicStatsStore store) { }
    public virtual void OnMaxHpLost(Player owner, AbstractModel sourceModel, Creature target, int maxHpLost, RunRelicStatsStore store) { }
    public virtual void OnGoldGained(Player owner, AbstractModel sourceModel, int goldGained, RunRelicStatsStore store) { }
    public virtual void OnGoldLost(Player owner, AbstractModel sourceModel, int goldLost, RunRelicStatsStore store) { }
    public virtual void OnEnergyGained(Player owner, AbstractModel sourceModel, int energyGained, RunRelicStatsStore store) { }
    public virtual void OnCardsDrawn(Player owner, AbstractModel sourceModel, int cardCount, RunRelicStatsStore store) { }
    public virtual void OnPowerApplied(Player owner, AbstractModel sourceModel, PowerModel power, int amount, RunRelicStatsStore store) { }
    public virtual void OnOrbPassiveTriggered(Player owner, AbstractModel sourceModel, OrbModel orb, RunRelicStatsStore store) { }
    public virtual void OnCardMadeFree(Player owner, AbstractModel sourceModel, CardModel card, int energySaved, int starsSaved, RunRelicStatsStore store) { }
    public virtual void OnCardsTransformed(Player owner, AbstractModel sourceModel, IReadOnlyList<string> cardTitles, RunRelicStatsStore store) { }
    public virtual void OnOriginalCardsTransformed(Player owner, AbstractModel sourceModel, IReadOnlyList<string> originalTitles, RunRelicStatsStore store) { }
    public virtual void OnCardsUpgraded(Player owner, AbstractModel sourceModel, IReadOnlyList<string> cardTitles, RunRelicStatsStore store) { }
    public virtual void OnCardEnchanted(Player owner, AbstractModel sourceModel, string cardTitle, RunRelicStatsStore store) { }
    public virtual void OnCardsRemovedFromDeck(Player owner, AbstractModel sourceModel, IReadOnlyList<string> cardTitles, RunRelicStatsStore store) { }
    public virtual void OnCardsAddedToDeck(Player owner, AbstractModel sourceModel, IReadOnlyList<CardModel> cards, RunRelicStatsStore store) { }
    public virtual void OnCardsAddedToHand(Player owner, AbstractModel sourceModel, IReadOnlyList<CardModel> cards, RunRelicStatsStore store) { }
    public virtual void OnCombatCardsGenerated(Player owner, AbstractModel sourceModel, IReadOnlyList<CardModel> cards, RunRelicStatsStore store) { }
    public virtual void OnCardAutoPlayed(Player owner, AbstractModel sourceModel, CardPlay cardPlay, RunRelicStatsStore store) { }
    public virtual void OnFreeShopItemObtained(Player owner, AbstractModel sourceModel, int goldValue, RunRelicStatsStore store) { }
    public virtual void OnPotionProcured(Player owner, AbstractModel sourceModel, PotionModel potion, RunRelicStatsStore store) { }
    public virtual void OnCardExhausted(Player owner, AbstractModel sourceModel, CardModel card, RunRelicStatsStore store) { }
    public virtual void OnStarsGained(Player owner, AbstractModel sourceModel, int starsGained, RunRelicStatsStore store) { }
    public virtual void OnOstySummoned(Player owner, AbstractModel sourceModel, int hpSummoned, RunRelicStatsStore store) { }
    public virtual void OnCardEnergyDiscounted(Player owner, AbstractModel sourceModel, int energySaved, RunRelicStatsStore store) { }

    public virtual void OnBeforeCardPlayed(Player owner, RelicModel relic, CardPlay cardPlay, RunRelicStatsStore store) { }
    public virtual void OnCardDrawn(Player owner, RelicModel relic, CardModel card, int preCost, int newCost, RunRelicStatsStore store) { }
    public virtual void OnPreventedEnergyReset(Player owner, RelicModel relic, int energyRetained, RunRelicStatsStore store) { }
    public virtual void OnTurnEnergyReset(Player owner, RelicModel relic, RunRelicStatsStore store) { }
    public virtual void OnPreventedBlockClear(Player owner, RelicModel relic, Creature creature, int currentBlock, RunRelicStatsStore store) { }
    public virtual void OnDrawPrevented(Player owner, RelicModel relic, int cardsBlocked, RunRelicStatsStore store) { }
    public virtual void OnModifiedCardPlayCount(Player owner, RelicModel relic, CardModel card, RunRelicStatsStore store) { }
    public virtual void OnModifiedCardAddedToDeck(Player owner, RelicModel relic, CardModel card, RunRelicStatsStore store) { }
    public virtual void OnModifiedPowerAmountGiven(Player owner, RelicModel relic, PowerModel power, RunRelicStatsStore store) { }
    public virtual void OnRestSiteOptionCompleted(Player owner, RelicModel relic, int choicesAtThisRestSite, RunRelicStatsStore store) { }
    public virtual void OnModifiedRewards(Player owner, RelicModel relic, RunRelicStatsStore store) { }
    public virtual void OnModifiedRestSiteHealRewards(Player owner, RelicModel relic, RunRelicStatsStore store) { }
    public virtual void OnModifiedOrbPassiveTriggerCount(Player owner, RelicModel relic, OrbModel orb, RunRelicStatsStore store) { }
    public virtual void OnModifiedBlockAmount(Player owner, RelicModel relic, decimal modifiedBlock, CardModel? cardSource, CardPlay? cardPlay, RunRelicStatsStore store) { }
    public virtual void OnDamageModifierDelta(Player owner, RelicModel relic, int delta, RunRelicStatsStore store) { }
    public virtual void OnShopItemPurchased(Player owner, int goldSaved, RunRelicStatsStore store) { }

    public virtual string FormatStats(
        PlayerRelicStatsData playerData,
        IReadOnlySet<string> ownedRelicEntries,
        bool missingRecordMeansUnknown) =>
        RelicStatFormatter.Format(playerData, RelicEntry, ownedRelicEntries, missingRecordMeansUnknown);
}

internal abstract class RelicStatTracker<TRelic> : RelicStatTracker where TRelic : RelicModel
{
    public override Type PrimaryRelicType => typeof(TRelic);
    public override Type? ScopedHookTargetType => ScopedHookMethod != null ? typeof(TRelic) : null;
}
