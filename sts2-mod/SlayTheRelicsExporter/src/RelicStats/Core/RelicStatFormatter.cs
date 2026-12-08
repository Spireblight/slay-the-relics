// Derived in part from StsRelicStats (MIT License, Copyright (c) 2020 ForgottenArbiter). See LICENSE-RelicStats.

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

namespace SlayTheRelicsExporter.RelicStats.Core;

public static class RelicStatFormatter
{
    public const string StatsHeader = "Stats";
    public const string UnknownStatsText = "Stats unknown";

    private static string Blue(int value) =>
        $"[blue]{value.ToString(CultureInfo.InvariantCulture)}[/blue]";

    private static string BlueDecimal(double value) =>
        $"[blue]{value.ToString("0.###", CultureInfo.InvariantCulture)}[/blue]";

    private static string Gold(string value) =>
        $"[gold]{value}[/gold]";

    public static string Format(
        PlayerRelicStatsData playerData,
        string relicEntry,
        IReadOnlySet<string> ownedRelicEntries,
        bool missingRecordMeansUnknown = false)
    {
        if (!RelicStatIds.TryGetDefinition(relicEntry, out var def) || def == null)
            return "";

        string storageKey = def.StorageKey;
        if (!playerData.Relics.TryGetValue(storageKey, out var record))
        {
            if (missingRecordMeansUnknown)
                return UnknownStatsText;

            record = new RelicStatRecord();
        }

        var obtain = playerData.GetObtainInfo(storageKey);
        int totalCombats = Math.Max(1, playerData.BattleCount - obtain.BattleObtained);
        int totalTurns = Math.Max(1, playerData.TurnCount - obtain.TurnObtained);

        return def.Kind switch
        {
            RelicStatKind.SingleInt => $"{def.Label}{Blue(record.Amount)}",
            RelicStatKind.TurnExtendedInt => FormatTurnExtended(def.Label, record.Amount, totalTurns),
            RelicStatKind.CombatExtendedInt => FormatCombatExtended(def.Label, record.Amount, totalCombats, totalTurns),
            RelicStatKind.GremlinHorn => FormatGremlinHorn(record.Amount, record.SecondaryAmount, totalCombats),
            RelicStatKind.Snecko => FormatSnecko(record.Buckets),
            RelicStatKind.Orbs => FormatOrbs(record.Amount, record.Buckets),
            RelicStatKind.MummifiedHand => FormatMummifiedHand(record.Amount, record.SecondaryAmount, totalCombats, totalTurns),
            RelicStatKind.ShopDiscount => FormatShopDiscount(record.Amount, ownedRelicEntries),
            RelicStatKind.WhiteBeast => $"{def.Label}{BlueDecimal(record.WhiteBeast?.ExpectedExtraPotions ?? 0.0)}",
            RelicStatKind.CardList => FormatCardList(def.Label, record.Cards),
            RelicStatKind.SealOfGold => FormatSealOfGold(record.Amount, record.SecondaryAmount, totalCombats, totalTurns),
            RelicStatKind.CombatOnlyInt => FormatCombatOnly(def.Label, record.Amount, totalCombats),
            RelicStatKind.PaelsEye => FormatPaelsEye(record.Amount, record.SecondaryAmount),
            RelicStatKind.VitruvianMinion => FormatVitruvianMinion(record.Amount, record.SecondaryAmount, totalCombats, totalTurns),
            RelicStatKind.BoomingConch => FormatBoomingConch(record.Amount, record.SecondaryAmount, totalCombats),
            RelicStatKind.BiiigHug => FormatBiiigHug(record.Cards, record.Amount, totalCombats, totalTurns),
            _ => "",
        };
    }

    private static string FormatTurnExtended(string label, int amount, int totalTurns)
    {
        double perTurn = (double)amount / totalTurns;
        return $"{label}{Blue(amount)}\nPer turn: {BlueDecimal(perTurn)}";
    }

    private static string FormatCombatExtended(string label, int amount, int totalCombats, int totalTurns)
    {
        double perTurn = (double)amount / totalTurns;
        double perCombat = (double)amount / totalCombats;
        return $"{label}{Blue(amount)}\nPer turn: {BlueDecimal(perTurn)}\nPer combat: {BlueDecimal(perCombat)}";
    }

    private static string FormatCombatOnly(string label, int amount, int totalCombats)
    {
        double perCombat = (double)amount / totalCombats;
        return $"{label}{Blue(amount)}\nPer combat: {BlueDecimal(perCombat)}";
    }

    private static string FormatPaelsEye(int timesUsed, int cardsExhausted) =>
        $"Times used: {Blue(timesUsed)}\nCards exhausted: {Blue(cardsExhausted)}";

    private static string FormatVitruvianMinion(int damageAdded, int blockGained, int totalCombats, int totalTurns)
    {
        double dmgPerTurn = (double)damageAdded / totalTurns;
        double blkPerTurn = (double)blockGained / totalTurns;
        double dmgPerCombat = (double)damageAdded / totalCombats;
        double blkPerCombat = (double)blockGained / totalCombats;
        return $"Damage added/Block gained:\n" +
               $"Total: {Blue(damageAdded)}/{Blue(blockGained)}\n" +
               $"Per turn: {BlueDecimal(dmgPerTurn)}/{BlueDecimal(blkPerTurn)}\n" +
               $"Per combat: {BlueDecimal(dmgPerCombat)}/{BlueDecimal(blkPerCombat)}";
    }

    private static string FormatBoomingConch(int cardsDrawn, int energyGained, int totalCombats)
    {
        double cardsPerCombat = (double)cardsDrawn / totalCombats;
        double energyPerCombat = (double)energyGained / totalCombats;
        return $"Cards drawn/Energy gained:\n" +
               $"Total: {Blue(cardsDrawn)}/{Blue(energyGained)}\n" +
               $"Per combat: {BlueDecimal(cardsPerCombat)}/{BlueDecimal(energyPerCombat)}";
    }

    private static string FormatGremlinHorn(int cardsDrawn, int energyGained, int totalCombats)
    {
        double cardsPerCombat = (double)cardsDrawn / totalCombats;
        double energyPerCombat = (double)energyGained / totalCombats;
        return $"Cards drawn: {Blue(cardsDrawn)}\n" +
               $"Energy gained: {Blue(energyGained)}\n" +
               $"Cards per combat: {BlueDecimal(cardsPerCombat)}\n" +
               $"Energy per combat: {BlueDecimal(energyPerCombat)}";
    }

    private static string FormatSealOfGold(int energyGained, int goldLost, int totalCombats, int totalTurns)
    {
        double energyPerTurn = (double)energyGained / totalTurns;
        double energyPerCombat = (double)energyGained / totalCombats;
        return $"Energy gained: {Blue(energyGained)}\n" +
               $"Gold lost: {Blue(goldLost)}\n" +
               $"Energy per turn: {BlueDecimal(energyPerTurn)}\n" +
               $"Energy per combat: {BlueDecimal(energyPerCombat)}";
    }

    private static string FormatSnecko(int[]? buckets)
    {
        int c0 = GetBucket(buckets, 0);
        int c1 = GetBucket(buckets, 1);
        int c2 = GetBucket(buckets, 2);
        int c3 = GetBucket(buckets, 3);
        int c4 = GetBucket(buckets, 4);
        int totalDiscount = GetBucket(buckets, 5);
        int totalCards = Math.Max(1, c0 + c1 + c2 + c3 + c4);
        double avgDiscount = (double)totalDiscount / totalCards;

        var sb = new StringBuilder();
        sb.Append($"Card cost counts:\n" +
                  $"0 energy: {Blue(c0)}\n" +
                  $"1 energy: {Blue(c1)}\n" +
                  $"2 energy: {Blue(c2)}\n" +
                  $"3 energy: {Blue(c3)}\n");
        if (c4 > 0)
        {
            sb.Append($"4 energy: {Blue(c4)}\n");
        }
        sb.Append($"Average discount: {BlueDecimal(avgDiscount)}");
        return sb.ToString();
    }

    private static string FormatOrbs(int totalTriggered, int[]? buckets)
    {
        int lightning = GetBucket(buckets, 0);
        int frost = GetBucket(buckets, 1);
        int dark = GetBucket(buckets, 2);
        int plasma = GetBucket(buckets, 3);
        int glass = GetBucket(buckets, 4);

        return $"Orbs triggered: {Blue(totalTriggered)}\n" +
               $"Lightning orbs: {Blue(lightning)}\n" +
               $"Frost orbs: {Blue(frost)}\n" +
               $"Dark orbs: {Blue(dark)}\n" +
               $"Plasma orbs: {Blue(plasma)}\n" +
               $"Glass orbs: {Blue(glass)}";
    }

    private static string FormatMummifiedHand(int energyDiscounted, int starsDiscounted, int totalCombats, int totalTurns)
    {
        var sb = new StringBuilder();
        sb.Append($"Energy discounted: {Blue(energyDiscounted)}");
        if (starsDiscounted > 0)
        {
            sb.Append($"\nStars discounted: {Blue(starsDiscounted)}");
        }
        double perTurn = (double)energyDiscounted / totalTurns;
        double perCombat = (double)energyDiscounted / totalCombats;
        sb.Append($"\nPer turn: {BlueDecimal(perTurn)}\nPer combat: {BlueDecimal(perCombat)}");
        return sb.ToString();
    }

    private static string FormatShopDiscount(int goldSaved, IReadOnlySet<string> ownedRelicEntries)
    {
        bool hasBoth = ownedRelicEntries.Contains(RelicStatIds.MembershipCard) &&
                       ownedRelicEntries.Contains(RelicStatIds.TheCourier);
        string text = $"Gold saved: {Blue(goldSaved)}";
        if (hasBoth)
        {
            text += "\n(Includes The Courier and Membership Card)";
        }
        return text;
    }

    private static string FormatCardList(string label, List<string>? cards)
    {
        if (cards == null || cards.Count == 0)
            return $"{label}Unknown";

        return label + string.Join(", ", cards.Select(Gold));
    }

    private static string FormatBiiigHug(List<string>? cards, int sootsGenerated, int totalCombats, int totalTurns) =>
        $"{FormatCardList("Cards removed: ", cards)}\n{FormatCombatExtended("Soots generated: ", sootsGenerated, totalCombats, totalTurns)}";

    private static int GetBucket(int[]? buckets, int index) =>
        buckets != null && index >= 0 && index < buckets.Length ? buckets[index] : 0;
}
