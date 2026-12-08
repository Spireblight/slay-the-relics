using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Threading.Tasks;
using SlayTheRelicsExporter.RelicStats;
using SlayTheRelicsExporter.RelicStats.Core;
using Xunit;

namespace SlayTheRelicsExporter.Tests;

public class RelicStatsTests
{
    [Fact]
    public void RelicStatIds_TracksExactly213Relics_AndRejectsStaticAndSts1OnlyRelics()
    {
        Assert.Equal(213, RelicStatIds.AllTrackedEntries.Count);

        // Existing and newly added tracked relics
        Assert.True(RelicStatIds.IsTracked(RelicStatIds.BurningBlood));
        Assert.True(RelicStatIds.IsTracked(RelicStatIds.BlackBlood));
        Assert.True(RelicStatIds.IsTracked(RelicStatIds.TheBoot));
        Assert.True(RelicStatIds.IsTracked(RelicStatIds.VenerableTeaSet));
        Assert.True(RelicStatIds.IsTracked(RelicStatIds.WingedBoots));
        Assert.True(RelicStatIds.IsTracked(RelicStatIds.WhiteBeastStatue));
        Assert.True(RelicStatIds.IsTracked(RelicStatIds.FakeBloodVial));
        Assert.True(RelicStatIds.IsTracked(RelicStatIds.FakeHappyFlower));
        Assert.True(RelicStatIds.IsTracked(RelicStatIds.FakeLeesWaffle));
        Assert.True(RelicStatIds.IsTracked(RelicStatIds.FakeOrichalcum));
        Assert.True(RelicStatIds.IsTracked(RelicStatIds.FakeSneckoEye));
        Assert.True(RelicStatIds.IsTracked(RelicStatIds.FakeVenerableTeaSet));
        Assert.True(RelicStatIds.IsTracked(RelicStatIds.LuckyFysh));
        Assert.True(RelicStatIds.IsTracked(RelicStatIds.FestivePopper));
        Assert.True(RelicStatIds.IsTracked(RelicStatIds.SealOfGold));
        Assert.True(RelicStatIds.IsTracked(RelicStatIds.BeatingRemnant));
        Assert.True(RelicStatIds.IsTracked(RelicStatIds.Vambrace));
        Assert.True(RelicStatIds.IsTracked(RelicStatIds.PaelsLegion));
        Assert.True(RelicStatIds.IsTracked(RelicStatIds.RingOfTheDrake));
        Assert.True(RelicStatIds.IsTracked(RelicStatIds.WhiteStar));
        Assert.True(RelicStatIds.IsTracked(RelicStatIds.Storyteller));
        Assert.True(RelicStatIds.IsTracked(RelicStatIds.LeafyPoultice));
        Assert.True(RelicStatIds.IsTracked(RelicStatIds.DingyRug));
        Assert.True(RelicStatIds.IsTracked(RelicStatIds.PaelsTooth));
        Assert.True(RelicStatIds.IsTracked(RelicStatIds.SpikedGauntlets));
        Assert.True(RelicStatIds.IsTracked(RelicStatIds.Storybook));
        Assert.True(RelicStatIds.IsTracked(RelicStatIds.AmethystAubergine));
        Assert.True(RelicStatIds.IsTracked(RelicStatIds.BowlerHat));
        Assert.True(RelicStatIds.IsTracked(RelicStatIds.Brimstone));
        Assert.True(RelicStatIds.IsTracked(RelicStatIds.HelicalDart));
        Assert.True(RelicStatIds.IsTracked(RelicStatIds.RainbowRing));
        Assert.True(RelicStatIds.IsTracked(RelicStatIds.ReptileTrinket));
        Assert.True(RelicStatIds.IsTracked(RelicStatIds.RuinedHelmet));
        Assert.True(RelicStatIds.IsTracked(RelicStatIds.DelicateFrond));
        Assert.True(RelicStatIds.IsTracked(RelicStatIds.PetrifiedToad));
        Assert.True(RelicStatIds.IsTracked(RelicStatIds.TinyMailbox));
        Assert.True(RelicStatIds.IsTracked(RelicStatIds.PaelsWing));
        Assert.True(RelicStatIds.IsTracked(RelicStatIds.LastingCandy));
        Assert.True(RelicStatIds.IsTracked(RelicStatIds.Driftwood));
        Assert.True(RelicStatIds.IsTracked(RelicStatIds.PaelsEyeEntry));
        Assert.True(RelicStatIds.IsTracked(RelicStatIds.Thumbscrew));
        Assert.True(RelicStatIds.IsTracked(RelicStatIds.RoyalPoison));
        Assert.True(RelicStatIds.IsTracked(RelicStatIds.StrikeDummy));
        Assert.True(RelicStatIds.IsTracked(RelicStatIds.FakeStrikeDummy));
        Assert.True(RelicStatIds.IsTracked(RelicStatIds.MiniatureCannon));
        Assert.True(RelicStatIds.IsTracked(RelicStatIds.MysticLighter));
        Assert.True(RelicStatIds.IsTracked(RelicStatIds.UndyingSigil));
        Assert.True(RelicStatIds.IsTracked(RelicStatIds.VitruvianMinion));
        Assert.True(RelicStatIds.IsTracked(RelicStatIds.PaperKrane));
        Assert.True(RelicStatIds.IsTracked(RelicStatIds.PaperPhrog));
        Assert.True(RelicStatIds.IsTracked(RelicStatIds.BoomingConch));
        Assert.True(RelicStatIds.IsTracked(RelicStatIds.Fiddle));
        Assert.True(RelicStatIds.IsTracked(RelicStatIds.SturdyClamp));
        Assert.True(RelicStatIds.IsTracked(RelicStatIds.LunarPastry));
        Assert.True(RelicStatIds.IsTracked(RelicStatIds.BoundPhylactery));
        Assert.True(RelicStatIds.IsTracked(RelicStatIds.PhylacteryUnbound));
        Assert.True(RelicStatIds.IsTracked(RelicStatIds.PaelsFlesh));
        Assert.True(RelicStatIds.IsTracked(RelicStatIds.PumpkinCandle));
        Assert.True(RelicStatIds.IsTracked(RelicStatIds.Bookmark));
        Assert.True(RelicStatIds.IsTracked(RelicStatIds.BrilliantScarf));
        Assert.True(RelicStatIds.IsTracked(RelicStatIds.JeweledMask));
        Assert.True(RelicStatIds.IsTracked(RelicStatIds.ThrowingAxe));
        Assert.True(RelicStatIds.IsTracked(RelicStatIds.MoltenEgg));
        Assert.True(RelicStatIds.IsTracked(RelicStatIds.ToxicEgg));
        Assert.True(RelicStatIds.IsTracked(RelicStatIds.FrozenEgg));
        Assert.True(RelicStatIds.IsTracked(RelicStatIds.Bellows));
        Assert.True(RelicStatIds.IsTracked(RelicStatIds.BoneTea));
        Assert.True(RelicStatIds.IsTracked(RelicStatIds.RazorTooth));
        Assert.True(RelicStatIds.IsTracked(RelicStatIds.StoneCracker));
        Assert.True(RelicStatIds.IsTracked(RelicStatIds.LavaLamp));
        Assert.True(RelicStatIds.IsTracked(RelicStatIds.FragrantMushroom));
        Assert.True(RelicStatIds.IsTracked(RelicStatIds.NewLeaf));
        Assert.True(RelicStatIds.IsTracked(RelicStatIds.Claws));
        Assert.True(RelicStatIds.IsTracked(RelicStatIds.BeautifulBracelet));
        Assert.True(RelicStatIds.IsTracked(RelicStatIds.ElectricShrymp));
        Assert.True(RelicStatIds.IsTracked(RelicStatIds.GnarledHammer));
        Assert.True(RelicStatIds.IsTracked(RelicStatIds.Kifuda));
        Assert.True(RelicStatIds.IsTracked(RelicStatIds.NutritiousSoup));
        Assert.True(RelicStatIds.IsTracked(RelicStatIds.PaelsClaw));
        Assert.True(RelicStatIds.IsTracked(RelicStatIds.PaelsGrowth));
        Assert.True(RelicStatIds.IsTracked(RelicStatIds.PunchDagger));
        Assert.True(RelicStatIds.IsTracked(RelicStatIds.RoyalStamp));
        Assert.True(RelicStatIds.IsTracked(RelicStatIds.TriBoomerang));
        Assert.True(RelicStatIds.IsTracked(RelicStatIds.EmptyCage));
        Assert.True(RelicStatIds.IsTracked(RelicStatIds.PrecariousShears));
        Assert.True(RelicStatIds.IsTracked(RelicStatIds.PreciseScissors));
        Assert.True(RelicStatIds.IsTracked(RelicStatIds.PreservedFog));
        Assert.True(RelicStatIds.IsTracked(RelicStatIds.BiiigHug));
        Assert.True(RelicStatIds.IsTracked(RelicStatIds.ArcaneScroll));
        Assert.True(RelicStatIds.IsTracked(RelicStatIds.DollysMirror));
        Assert.True(RelicStatIds.IsTracked(RelicStatIds.HeftyTablet));
        Assert.True(RelicStatIds.IsTracked(RelicStatIds.LeadPaperweight));
        Assert.True(RelicStatIds.IsTracked(RelicStatIds.MassiveScroll));
        Assert.True(RelicStatIds.IsTracked(RelicStatIds.ScrollBoxes));
        Assert.True(RelicStatIds.IsTracked(RelicStatIds.SeaGlass));
        Assert.True(RelicStatIds.IsTracked(RelicStatIds.BingBong));
        Assert.True(RelicStatIds.IsTracked(RelicStatIds.BurningSticks));
        Assert.True(RelicStatIds.IsTracked(RelicStatIds.MusicBox));
        Assert.True(RelicStatIds.IsTracked(RelicStatIds.HistoryCourse));
        Assert.True(RelicStatIds.IsTracked(RelicStatIds.PowerCell));
        Assert.True(RelicStatIds.IsTracked(RelicStatIds.FresnelLens));
        Assert.True(RelicStatIds.IsTracked(RelicStatIds.Glitter));
        Assert.True(RelicStatIds.IsTracked(RelicStatIds.WingCharm));
        Assert.True(RelicStatIds.IsTracked(RelicStatIds.UnsettlingLamp));
        Assert.True(RelicStatIds.IsTracked(RelicStatIds.ConductorsBaton));
        Assert.True(RelicStatIds.IsTracked(RelicStatIds.LordsParasol));
        Assert.True(RelicStatIds.IsTracked(RelicStatIds.MiniatureTent));
        Assert.True(RelicStatIds.IsTracked(RelicStatIds.SilverCrucible));

        // Rejected static stat relics and STS1-only relics skipped
        Assert.False(RelicStatIds.IsTracked("ANCHOR"));
        Assert.False(RelicStatIds.IsTracked("VAJRA"));
        Assert.False(RelicStatIds.IsTracked("LANTERN"));
        Assert.False(RelicStatIds.IsTracked("DEAD_BRANCH"));
        Assert.False(RelicStatIds.IsTracked("TORII"));
        Assert.False(RelicStatIds.IsTracked("CERAMIC_FISH"));
        Assert.False(RelicStatIds.IsTracked("FROZEN_EYE"));
        Assert.False(RelicStatIds.IsTracked("BOTTLED_FLAME"));
        Assert.False(RelicStatIds.IsTracked("WUPPY"));
        Assert.False(RelicStatIds.IsTracked("BREAD"));
        Assert.False(RelicStatIds.IsTracked("FUR_COAT"));
        Assert.False(RelicStatIds.IsTracked("CALLING_BELL"));
    }

    [Fact]
    public void BurningBloodAndBlackBlood_ShareCumulativeHealing_WhileFakeRelicsStayIndependent()
    {
        var store = new RunRelicStatsStore();
        store.RecordRelicObtained(1UL, RelicStatIds.BurningBlood);
        store.IncrementAmount(1UL, RelicStatIds.BurningBlood, 18);

        store.RecordRelicObtained(1UL, RelicStatIds.BlackBlood);
        store.IncrementAmount(1UL, RelicStatIds.BlackBlood, 24);

        store.RecordRelicObtained(1UL, RelicStatIds.BloodVial);
        store.IncrementAmount(1UL, RelicStatIds.BloodVial, 6);
        store.RecordRelicObtained(1UL, RelicStatIds.FakeBloodVial);
        store.IncrementAmount(1UL, RelicStatIds.FakeBloodVial, 3);

        var p = store.GetOrCreatePlayer(1UL);
        var owned = new HashSet<string> { RelicStatIds.BlackBlood, RelicStatIds.BloodVial, RelicStatIds.FakeBloodVial };

        Assert.Equal("HP healed: [blue]42[/blue]", RelicStatFormatter.Format(p, RelicStatIds.BlackBlood, owned));
        Assert.Equal("HP healed: [blue]6[/blue]", RelicStatFormatter.Format(p, RelicStatIds.BloodVial, owned));
        Assert.Equal("HP healed: [blue]3[/blue]", RelicStatFormatter.Format(p, RelicStatIds.FakeBloodVial, owned));
    }

    [Fact]
    public void Formatter_CombatExtended_ClampsZeroTurnsAndZeroCombats()
    {
        var store = new RunRelicStatsStore();
        var p = store.GetOrCreatePlayer(1UL);
        p.BattleCount = 2;
        p.TurnCount = 8;
        store.RecordRelicObtained(1UL, RelicStatIds.Shuriken);
        store.IncrementAmount(1UL, RelicStatIds.Shuriken, 5);

        // Obtained at current battle/turn -> diff is 0, clamped to 1.
        var owned = new HashSet<string> { RelicStatIds.Shuriken };
        Assert.Equal(
            "Strength gained: [blue]5[/blue]\nPer turn: [blue]5[/blue]\nPer combat: [blue]5[/blue]",
            RelicStatFormatter.Format(p, RelicStatIds.Shuriken, owned));

        p.BattleCount = 4;
        p.TurnCount = 12;
        Assert.Equal(
            "Strength gained: [blue]5[/blue]\nPer turn: [blue]1.25[/blue]\nPer combat: [blue]2.5[/blue]",
            RelicStatFormatter.Format(p, RelicStatIds.Shuriken, owned));
    }

    [Fact]
    public void Formatter_GremlinHorn_FormatsFourLines()
    {
        var store = new RunRelicStatsStore();
        var p = store.GetOrCreatePlayer(1UL);
        store.RecordRelicObtained(1UL, RelicStatIds.GremlinHorn);
        p.BattleCount = 4;
        p.TurnCount = 16;
        store.IncrementAmount(1UL, RelicStatIds.GremlinHorn, 6);
        store.IncrementSecondaryAmount(1UL, RelicStatIds.GremlinHorn, 6);

        var owned = new HashSet<string> { RelicStatIds.GremlinHorn };
        Assert.Equal(
            "Cards drawn: [blue]6[/blue]\nEnergy gained: [blue]6[/blue]\nCards per combat: [blue]1.5[/blue]\nEnergy per combat: [blue]1.5[/blue]",
            RelicStatFormatter.Format(p, RelicStatIds.GremlinHorn, owned));
    }

    [Fact]
    public void Formatter_SneckoEye_FormatsBucketsAndAverageDiscount()
    {
        var store = new RunRelicStatsStore();
        var p = store.GetOrCreatePlayer(1UL);
        store.RecordRelicObtained(1UL, RelicStatIds.SneckoEye);
        store.RecordSneckoDraw(1UL, RelicStatIds.SneckoEye, 0, 2); // +2
        store.RecordSneckoDraw(1UL, RelicStatIds.SneckoEye, 1, 2); // +1
        store.RecordSneckoDraw(1UL, RelicStatIds.SneckoEye, 3, 1); // -2
        store.RecordSneckoDraw(1UL, RelicStatIds.SneckoEye, 2, 2); // 0 -> total discount +1 over 4 cards = 0.25

        var owned = new HashSet<string> { RelicStatIds.SneckoEye };
        Assert.Equal(
            "Card cost counts:\n0 energy: [blue]1[/blue]\n1 energy: [blue]1[/blue]\n2 energy: [blue]1[/blue]\n3 energy: [blue]1[/blue]\nAverage discount: [blue]0.25[/blue]",
            RelicStatFormatter.Format(p, RelicStatIds.SneckoEye, owned));
    }

    [Fact]
    public void Formatter_SneckoEye_ShowsFourEnergyWhenNonZero_AndKeepsAverageDiscountAccurate()
    {
        var store = new RunRelicStatsStore();
        var p = store.GetOrCreatePlayer(1UL);
        store.RecordRelicObtained(1UL, RelicStatIds.SneckoEye);
        store.RecordSneckoDraw(1UL, RelicStatIds.SneckoEye, 0, 1); // +1
        store.RecordSneckoDraw(1UL, RelicStatIds.SneckoEye, 1, 2); // +1
        store.RecordSneckoDraw(1UL, RelicStatIds.SneckoEye, 4, 2); // Spiked Gauntlets Power (eff. orig 2 -> 4): -2
        store.RecordSneckoDraw(1UL, RelicStatIds.SneckoEye, 2, 4); // Spiked Gauntlets Power (eff. orig 4 -> 2): +2
        // Total discount = +1 +1 -2 +2 = +2 across 4 cards = 0.5

        var owned = new HashSet<string> { RelicStatIds.SneckoEye };
        Assert.Equal(
            "Card cost counts:\n0 energy: [blue]1[/blue]\n1 energy: [blue]1[/blue]\n2 energy: [blue]1[/blue]\n3 energy: [blue]0[/blue]\n4 energy: [blue]1[/blue]\nAverage discount: [blue]0.5[/blue]",
            RelicStatFormatter.Format(p, RelicStatIds.SneckoEye, owned));
    }

    [Fact]
    public void SneckoEye_JsonRoundTrip_PreservesOrderedBucketsAndDiscount()
    {
        var store = new RunRelicStatsStore();
        store.RecordSneckoDraw(1UL, RelicStatIds.SneckoEye, 4, 3); // -1 across 1 card
        store.RecordSneckoDraw(1UL, RelicStatIds.SneckoEye, 1, 3); // +2 -> total +1 across 2 cards = 0.5
        using (var doc = JsonDocument.Parse(store.ToJsonObject().ToJsonString()))
        {
            var restored = RunRelicStatsStore.FromJsonElement(doc.RootElement);
            var player = restored.GetOrCreatePlayer(1UL);
            Assert.Equal(new[] { 0, 1, 0, 0, 1, 1 }, player.Relics[RelicStatIds.SneckoEye].Buckets);

            var owned = new HashSet<string> { RelicStatIds.SneckoEye };
            Assert.Equal(
                "Card cost counts:\n0 energy: [blue]0[/blue]\n1 energy: [blue]1[/blue]\n2 energy: [blue]0[/blue]\n3 energy: [blue]0[/blue]\n4 energy: [blue]1[/blue]\nAverage discount: [blue]0.5[/blue]",
                RelicStatFormatter.Format(player, RelicStatIds.SneckoEye, owned));
        }
    }

    [Fact]
    public void Formatter_OrbRelics_IncludeGlassOrbs()
    {
        var store = new RunRelicStatsStore();
        var p = store.GetOrCreatePlayer(1UL);
        store.RecordRelicObtained(1UL, RelicStatIds.GoldPlatedCables);
        store.RecordOrbTrigger(1UL, RelicStatIds.GoldPlatedCables, 0);
        store.RecordOrbTrigger(1UL, RelicStatIds.GoldPlatedCables, 1);
        store.RecordOrbTrigger(1UL, RelicStatIds.GoldPlatedCables, 4);
        store.RecordOrbTrigger(1UL, RelicStatIds.GoldPlatedCables, 4);

        var owned = new HashSet<string> { RelicStatIds.GoldPlatedCables };
        Assert.Equal(
            "Orbs triggered: [blue]4[/blue]\nLightning orbs: [blue]1[/blue]\nFrost orbs: [blue]1[/blue]\nDark orbs: [blue]0[/blue]\nPlasma orbs: [blue]0[/blue]\nGlass orbs: [blue]2[/blue]",
            RelicStatFormatter.Format(p, RelicStatIds.GoldPlatedCables, owned));
    }

    [Fact]
    public void Formatter_MummifiedHand_HidesZeroStarsAndShowsPositiveStars()
    {
        var store = new RunRelicStatsStore();
        var p = store.GetOrCreatePlayer(1UL);
        store.RecordRelicObtained(1UL, RelicStatIds.MummifiedHand);
        p.BattleCount = 2;
        p.TurnCount = 4;
        store.IncrementAmount(1UL, RelicStatIds.MummifiedHand, 6);

        var owned = new HashSet<string> { RelicStatIds.MummifiedHand };
        Assert.Equal(
            "Energy discounted: [blue]6[/blue]\nPer turn: [blue]1.5[/blue]\nPer combat: [blue]3[/blue]",
            RelicStatFormatter.Format(p, RelicStatIds.MummifiedHand, owned));

        store.IncrementSecondaryAmount(1UL, RelicStatIds.MummifiedHand, 3);
        Assert.Equal(
            "Energy discounted: [blue]6[/blue]\nStars discounted: [blue]3[/blue]\nPer turn: [blue]1.5[/blue]\nPer combat: [blue]3[/blue]",
            RelicStatFormatter.Format(p, RelicStatIds.MummifiedHand, owned));
    }

    [Fact]
    public void Formatter_ShopDiscount_ShowsCombinedAddendumOnlyWhenBothOwned()
    {
        var store = new RunRelicStatsStore();
        var p = store.GetOrCreatePlayer(1UL);
        store.RecordRelicObtained(1UL, RelicStatIds.MembershipCard);
        store.IncrementAmount(1UL, RelicStatIds.MembershipCard, 120);

        Assert.Equal(
            "Gold saved: [blue]120[/blue]",
            RelicStatFormatter.Format(p, RelicStatIds.MembershipCard, new HashSet<string> { RelicStatIds.MembershipCard }));

        var both = new HashSet<string> { RelicStatIds.MembershipCard, RelicStatIds.TheCourier };
        Assert.Equal(
            "Gold saved: [blue]120[/blue]\n(Includes The Courier and Membership Card)",
            RelicStatFormatter.Format(p, RelicStatIds.TheCourier, both));
    }

    [Fact]
    public void Formatter_CardListsAndUnknownFallback()
    {
        var store = new RunRelicStatsStore();
        var p = store.GetOrCreatePlayer(1UL);
        var owned = new HashSet<string> { RelicStatIds.Astrolabe, RelicStatIds.Shovel };

        Assert.Equal("Cards obtained: Unknown", RelicStatFormatter.Format(p, RelicStatIds.Astrolabe, owned));
        Assert.Equal("Stats unknown", RelicStatFormatter.Format(p, RelicStatIds.Shovel, owned, missingRecordMeansUnknown: true));

        store.SetCards(1UL, RelicStatIds.Astrolabe, new[] { "Pommel Strike+", "Bash+" });
        Assert.Equal(
            "Cards obtained: [gold]Pommel Strike+[/gold], [gold]Bash+[/gold]",
            RelicStatFormatter.Format(p, RelicStatIds.Astrolabe, owned));
    }

    [Fact]
    public void WhiteBeastOddsTracker_ComputesNormalAndEliteBonusCorrectly()
    {
        var tracker = new WhiteBeastOddsTracker();
        tracker.CaptureInitial(0.4f);

        // Normal combat at p=0.4 -> expected extra = 0.6
        tracker.RecordCombatRoll(isElite: false, hasWhiteBeast: true);
        Assert.Equal(0.6, tracker.ExpectedExtraPotions, precision: 6);
        Assert.Equal(0.4, tracker.Chances[3], precision: 6);
        Assert.Equal(0.6, tracker.Chances[5], precision: 6);

        // Next roll is Elite (+0.125):
        // bucket 3 -> p = 0.3 + 0.125 = 0.425 (weight 0.4)
        // bucket 5 -> p = 0.5 + 0.125 = 0.625 (weight 0.6)
        // E_drop = 0.4 * 0.425 + 0.6 * 0.625 = 0.17 + 0.375 = 0.545
        // expected extra += 1 - 0.545 = 0.455 -> total 1.055
        tracker.RecordCombatRoll(isElite: true, hasWhiteBeast: true);
        Assert.Equal(1.055, tracker.ExpectedExtraPotions, precision: 6);

        double sum = 0;
        foreach (double c in tracker.Chances) sum += c;
        Assert.Equal(1.0, sum, precision: 9);
    }

    [Fact]
    public void HandDrawAttributor_RespectsHookOrderAndHandCaps()
    {
        var modifiers = new List<(string Key, int Delta)>
        {
            (RelicStatIds.SneckoEye, 2),
            (RelicStatIds.RingOfTheSnake, 2),
            (RelicStatIds.BagOfPreparation, 2),
            (RelicStatIds.Pocketwatch, 3),
        };

        // Base 5 + Snecko(2) + Ring(2) + Bag(2) + Pocketwatch(3) = 14 requested, capped at 10 hand size.
        // Extra beyond base 5 = 5 -> Snecko consumes 2, Ring gets 2, Bag gets 1, Pocketwatch gets 0.
        var attributed = HandDrawAttributor.AttributeExtraDraw(5, modifiers, actualDrawn: 10);
        Assert.Equal(2, attributed[RelicStatIds.RingOfTheSnake]);
        Assert.Equal(1, attributed[RelicStatIds.BagOfPreparation]);
        Assert.False(attributed.ContainsKey(RelicStatIds.Pocketwatch));

        // Deck exhaustion: only 6 cards drawn -> extra = 1 -> Snecko consumes 1, Ring gets 0.
        var exhausted = HandDrawAttributor.AttributeExtraDraw(5, modifiers, actualDrawn: 6);
        Assert.Empty(exhausted);
    }

    [Fact]
    public void HandDrawAttributor_AttributesNewHandDrawRelics()
    {
        var modifiers = new List<(string Key, int Delta)>
        {
            (RelicStatIds.RingOfTheDrake, 2),
            (RelicStatIds.PaelsBlood, 1),
            (RelicStatIds.Pendulum, 1),
            (RelicStatIds.PollinousCore, 1),
        };

        var attributed = HandDrawAttributor.AttributeExtraDraw(5, modifiers, actualDrawn: 9);
        Assert.Equal(2, attributed[RelicStatIds.RingOfTheDrake]);
        Assert.Equal(1, attributed[RelicStatIds.PaelsBlood]);
        Assert.Equal(1, attributed[RelicStatIds.Pendulum]);
        Assert.False(attributed.ContainsKey(RelicStatIds.PollinousCore));
    }

    [Fact]
    public void Formatter_SealOfGold_FormatsEnergyGoldLostAndAverages()
    {
        var store = new RunRelicStatsStore();
        var p = store.GetOrCreatePlayer(1UL);
        store.RecordRelicObtained(1UL, RelicStatIds.SealOfGold);
        p.BattleCount = 4;
        p.TurnCount = 12;
        store.IncrementAmount(1UL, RelicStatIds.SealOfGold, 9);
        store.IncrementSecondaryAmount(1UL, RelicStatIds.SealOfGold, 27);

        var owned = new HashSet<string> { RelicStatIds.SealOfGold };
        Assert.Equal(
            "Energy gained: [blue]9[/blue]\nGold lost: [blue]27[/blue]\nEnergy per turn: [blue]0.75[/blue]\nEnergy per combat: [blue]2.25[/blue]",
            RelicStatFormatter.Format(p, RelicStatIds.SealOfGold, owned));
    }

    [Fact]
    public void RingOfTheDrake_TracksIndependentlyFromRingOfTheSnake()
    {
        var store = new RunRelicStatsStore();
        store.RecordRelicObtained(1UL, RelicStatIds.RingOfTheSnake);
        store.IncrementAmount(1UL, RelicStatIds.RingOfTheSnake, 12);

        store.RecordRelicObtained(1UL, RelicStatIds.RingOfTheDrake);
        store.IncrementAmount(1UL, RelicStatIds.RingOfTheDrake, 4);

        var p = store.GetOrCreatePlayer(1UL);
        var owned = new HashSet<string> { RelicStatIds.RingOfTheSnake, RelicStatIds.RingOfTheDrake };
        Assert.Equal(12, p.Relics[RelicStatIds.RingOfTheSnake].Amount);
        Assert.Equal(4, p.Relics[RelicStatIds.RingOfTheDrake].Amount);
        Assert.StartsWith("Cards drawn: [blue]4[/blue]", RelicStatFormatter.Format(p, RelicStatIds.RingOfTheDrake, owned));
    }

    [Fact]
    public void RunRelicStatsStore_And_SaveJsonInjector_RoundTripMultiplayerSaves()
    {
        var store = new RunRelicStatsStore();
        store.GetOrCreatePlayer(100UL).BattleCount = 7;
        store.GetOrCreatePlayer(100UL).TurnCount = 25;
        store.RecordRelicObtained(100UL, RelicStatIds.WhiteBeastStatue);
        store.GetOrCreateWhiteBeastTracker(100UL).CaptureInitial(0.5f);
        store.GetOrCreateWhiteBeastTracker(100UL).RecordCombatRoll(isElite: false, hasWhiteBeast: true);
        store.SetCards(100UL, RelicStatIds.PandorasBox, new[] { "Feed", "Reaper" });

        store.GetOrCreatePlayer(200UL).BattleCount = 7;
        store.IncrementAmount(200UL, RelicStatIds.MawBank, 36);

        const string vanillaSave = "{\n  \"ascension\": 5,\n  \"schema_version\": 20\n}";
        string enriched = SaveJsonInjector.InjectRelicStats(vanillaSave, store.ToJsonObject());

        using (var doc = JsonDocument.Parse(enriched))
        {
            Assert.Equal(5, doc.RootElement.GetProperty("ascension").GetInt32());
            Assert.Equal(20, doc.RootElement.GetProperty("schema_version").GetInt32());
        }

        var extracted = SaveJsonInjector.ExtractRelicStats(enriched);
        Assert.NotNull(extracted);
        var restored = RunRelicStatsStore.FromJsonElement(extracted!.Value);

        Assert.Equal(7, restored.GetOrCreatePlayer(100UL).BattleCount);
        Assert.Equal(25, restored.GetOrCreatePlayer(100UL).TurnCount);
        Assert.Equal(0.5, restored.GetOrCreateWhiteBeastTracker(100UL).ExpectedExtraPotions, precision: 6);
        Assert.Equal(new[] { "Feed", "Reaper" }, restored.GetOrCreatePlayer(100UL).Relics[RelicStatIds.PandorasBox].Cards);
        Assert.Equal(36, restored.GetOrCreatePlayer(200UL).Relics[RelicStatIds.MawBank].Amount);

        // Pre-mod save without relic_stats returns null cleanly
        Assert.Null(SaveJsonInjector.ExtractRelicStats(vanillaSave));
    }

    [Fact]
    public async Task AsyncTaskTracker_PrefixPushAndPostfixPop_PreservesScopeAcrossYieldingAwait()
    {
        static async Task TargetMethodAsync(Func<Task> innerWork)
        {
            // Yield immediately so TargetMethodAsync returns an incomplete Task to caller/Postfix
            await Task.Yield();
            await innerWork();
        }

        // Simulate Harmony Prefix -> TargetMethodAsync -> Harmony Postfix
        var scope = AsyncTaskTracker.PushScope(1UL, RelicStatIds.StoneCalendar, ActionScopeKind.Damage);
        Task task = TargetMethodAsync(async () =>
        {
            var foundBeforeAwait = AsyncTaskTracker.FindScope(ActionScopeKind.Damage);
            Assert.Same(scope, foundBeforeAwait);
            await Task.Delay(10);
            var foundAfterAwait = AsyncTaskTracker.FindScope(ActionScopeKind.Damage);
            Assert.Same(scope, foundAfterAwait);
            foundAfterAwait!.IntAccum += 52;
        });

        // Simulate Harmony Postfix popping immediately after TargetMethodAsync returns incomplete Task
        AsyncTaskTracker.PopScope(scope);
        Assert.Null(AsyncTaskTracker.ActiveScope);

        int committed = 0;
        Task wrapped = AsyncTaskTracker.WrapTask(task, () => committed = scope.IntAccum);
        await wrapped;

        Assert.Equal(52, committed);
        Assert.Null(AsyncTaskTracker.ActiveScope);
    }

    [Fact]
    public async Task AsyncTaskTracker_SynchronousCompletion_CommitsAccumulatedDelta()
    {
        var scope = AsyncTaskTracker.PushScope(1UL, RelicStatIds.LetterOpener, ActionScopeKind.Damage);
        var found = AsyncTaskTracker.FindScope(ActionScopeKind.Damage);
        Assert.Same(scope, found);
        found!.IntAccum += 15;

        Task completed = Task.CompletedTask;
        AsyncTaskTracker.PopScope(scope);
        Assert.Null(AsyncTaskTracker.ActiveScope);

        int committed = 0;
        await AsyncTaskTracker.WrapTask(completed, () => committed = scope.IntAccum);
        Assert.Equal(15, committed);
    }

    [Fact]
    public void ExtractRelicStats_Utf8Bytes_ExtractsTopLevelAndSkipsLargeFields()
    {
        const string json = """
        {
          "map_point_history": [[{ "rooms": [], "player_stats": [{"current_hp": 50}] }]],
          "players": [{ "id": 1, "relics": [] }],
          "relic_stats": {
            "version": 1,
            "players": {
              "1": {
                "battle_count": 3,
                "turn_count": 9,
                "relics": {
                  "BURNING_BLOOD": { "amount": 18 }
                }
              }
            }
          }
        }
        """;

        var extracted = SaveJsonInjector.ExtractRelicStats(System.Text.Encoding.UTF8.GetBytes(json));
        Assert.NotNull(extracted);
        var restored = RunRelicStatsStore.FromJsonElement(extracted!.Value);
        Assert.Equal(18, restored.GetOrCreatePlayer(1UL).Relics[RelicStatIds.BurningBlood].Amount);
    }

    [Fact]
    public void ExtractRelicStats_Utf8WithBom_ExtractsCorrectly()
    {
        const string json = """{"start_time":123,"relic_stats":{"version":1,"players":{"1":{"battle_count":1,"turn_count":2,"relics":{"VAJRA":{"amount":0}}}}}}""";
        var payload = System.Text.Encoding.UTF8.GetBytes(json);
        var withBom = new byte[3 + payload.Length];
        withBom[0] = 0xEF;
        withBom[1] = 0xBB;
        withBom[2] = 0xBF;
        payload.CopyTo(withBom, 3);

        var extracted = SaveJsonInjector.ExtractRelicStats(withBom);
        Assert.NotNull(extracted);
        var restored = RunRelicStatsStore.FromJsonElement(extracted!.Value);
        Assert.Equal(2, restored.GetOrCreatePlayer(1UL).TurnCount);
    }

    [Fact]
    public void ExtractRelicStats_Utf8WithoutStatsKey_ReturnsNull()
    {
        var bytes = System.Text.Encoding.UTF8.GetBytes("""{"start_time":123,"players":[{"id":1}]}""");
        Assert.Null(SaveJsonInjector.ExtractRelicStats(bytes));
    }

    [Fact]
    public void ExtractRelicStats_NestedRelicStatsKeyOnly_ReturnsNull()
    {
        var bytes = System.Text.Encoding.UTF8.GetBytes("""{"outer":{"relic_stats":{"version":1}}}""");
        Assert.Null(SaveJsonInjector.ExtractRelicStats(bytes));
    }

    [Fact]
    public void ScopedModelStack_PushPopOutOfOrderAndFindLast()
    {
        var stack = new ScopedModelStack<string>();
        var tokenA = new object();
        var tokenB = new object();
        var tokenC = new object();

        stack.Push(tokenA, "BurningBlood");
        stack.Push(tokenB, "OtherModel");
        stack.Push(tokenC, "Shuriken");

        Assert.Equal(3, stack.Count);
        Assert.Equal("Shuriken", stack.Peek());
        Assert.Equal("Shuriken", stack.FindLast(m => m != "OtherModel"));

        // Pop inner entry out of order; outer entries stay intact.
        stack.Pop(tokenB, "OtherModel");
        Assert.Equal(2, stack.Count);
        Assert.Equal("Shuriken", stack.Peek());

        // Pop with wrong token does not remove model.
        stack.Pop(tokenA, "Shuriken");
        Assert.Equal(2, stack.Count);

        stack.Pop(tokenC, "Shuriken");
        Assert.Equal("BurningBlood", stack.Peek());

        stack.Clear();
        Assert.Equal(0, stack.Count);
        Assert.Null(stack.Peek());
    }

    [Fact]
    public void RelicStatIds_Register_FormatsDynamicallyRegisteredRelic()
    {
        const string customEntry = "TEST_DYNAMIC_RELIC_XYZ";
        RelicStatIds.Register(new RelicStatDefinition(customEntry, RelicStatKind.SingleInt, "Triggered: "));
        try
        {
            Assert.True(RelicStatIds.IsTracked(customEntry));
            var store = new RunRelicStatsStore();
            store.IncrementAmount(1UL, customEntry, 7);

            string formatted = RelicStatFormatter.Format(
                store.GetOrCreatePlayer(1UL),
                customEntry,
                new HashSet<string> { customEntry });

            Assert.Equal("Triggered: [blue]7[/blue]", formatted);
        }
        finally
        {
            RelicStatIds.Unregister(customEntry);
        }
    }

    [Fact]
    public void AppendCards_AppendsAcrossCallsAndIgnoresEmptyTitles()
    {
        var store = new RunRelicStatsStore();
        store.AppendCards(1UL, RelicStatIds.PandorasBox, new[] { "Bash+", "" });
        store.AppendCards(1UL, RelicStatIds.PandorasBox, new[] { "Inflame+" });

        var cards = store.GetOrCreatePlayer(1UL).Relics[RelicStatIds.PandorasBox].Cards;
        Assert.NotNull(cards);
        Assert.Equal(new[] { "Bash+", "Inflame+" }, cards);
    }

    [Fact]
    public void Formatter_Group10TrackedRelics_FormatExpectedStats()
    {
        var store = new RunRelicStatsStore();
        var p = store.GetOrCreatePlayer(1UL);

        store.RecordRelicObtained(1UL, RelicStatIds.PaelsTooth);
        store.AppendCards(1UL, RelicStatIds.PaelsTooth, new[] { "Bash+", "Shrug It Off+" });

        store.RecordRelicObtained(1UL, RelicStatIds.DingyRug);
        store.IncrementAmount(1UL, RelicStatIds.DingyRug, 5);

        store.RecordRelicObtained(1UL, RelicStatIds.Storybook);
        store.IncrementAmount(1UL, RelicStatIds.Storybook, 6);

        store.RecordRelicObtained(1UL, RelicStatIds.SpikedGauntlets);
        store.IncrementAmount(1UL, RelicStatIds.SpikedGauntlets, 3);

        p.BattleCount = 4;
        p.TurnCount = 12;

        var owned = new HashSet<string>
        {
            RelicStatIds.PaelsTooth,
            RelicStatIds.DingyRug,
            RelicStatIds.Storybook,
            RelicStatIds.SpikedGauntlets,
        };

        Assert.Equal(
            "Cards upgraded: [gold]Bash+[/gold], [gold]Shrug It Off+[/gold]",
            RelicStatFormatter.Format(p, RelicStatIds.PaelsTooth, owned));
        Assert.Equal(
            "Colorless cards generated: [blue]5[/blue]",
            RelicStatFormatter.Format(p, RelicStatIds.DingyRug, owned));
        Assert.Equal(
            "Max HP lost: [blue]6[/blue]",
            RelicStatFormatter.Format(p, RelicStatIds.Storybook, owned));
        Assert.Equal(
            "Energy lost: [blue]3[/blue]\nPer turn: [blue]0.25[/blue]",
            RelicStatFormatter.Format(p, RelicStatIds.SpikedGauntlets, owned));
    }

    [Fact]
    public void Formatter_Group1And2TrackedRelics_FormatExpectedStats()
    {
        var store = new RunRelicStatsStore();
        var p = store.GetOrCreatePlayer(1UL);

        store.RecordRelicObtained(1UL, RelicStatIds.AmethystAubergine);
        store.IncrementAmount(1UL, RelicStatIds.AmethystAubergine, 45);

        store.RecordRelicObtained(1UL, RelicStatIds.BowlerHat);
        store.IncrementAmount(1UL, RelicStatIds.BowlerHat, 37);

        store.RecordRelicObtained(1UL, RelicStatIds.Brimstone);
        store.IncrementAmount(1UL, RelicStatIds.Brimstone, 16);

        store.RecordRelicObtained(1UL, RelicStatIds.HelicalDart);
        store.IncrementAmount(1UL, RelicStatIds.HelicalDart, 9);

        store.RecordRelicObtained(1UL, RelicStatIds.RainbowRing);
        store.IncrementAmount(1UL, RelicStatIds.RainbowRing, 6);

        store.RecordRelicObtained(1UL, RelicStatIds.ReptileTrinket);
        store.IncrementAmount(1UL, RelicStatIds.ReptileTrinket, 9);

        store.RecordRelicObtained(1UL, RelicStatIds.RuinedHelmet);
        store.IncrementAmount(1UL, RelicStatIds.RuinedHelmet, 8);

        p.BattleCount = 4;
        p.TurnCount = 12;

        var owned = new HashSet<string>
        {
            RelicStatIds.AmethystAubergine,
            RelicStatIds.BowlerHat,
            RelicStatIds.Brimstone,
            RelicStatIds.HelicalDart,
            RelicStatIds.RainbowRing,
            RelicStatIds.ReptileTrinket,
            RelicStatIds.RuinedHelmet,
        };

        Assert.Equal("Gold earned: [blue]45[/blue]", RelicStatFormatter.Format(p, RelicStatIds.AmethystAubergine, owned));
        Assert.Equal("Gold earned: [blue]37[/blue]", RelicStatFormatter.Format(p, RelicStatIds.BowlerHat, owned));
        Assert.Equal(
            "Strength gained: [blue]16[/blue]\nPer turn: [blue]1.333[/blue]\nPer combat: [blue]4[/blue]",
            RelicStatFormatter.Format(p, RelicStatIds.Brimstone, owned));
        Assert.Equal(
            "Dexterity gained: [blue]9[/blue]\nPer turn: [blue]0.75[/blue]\nPer combat: [blue]2.25[/blue]",
            RelicStatFormatter.Format(p, RelicStatIds.HelicalDart, owned));
        Assert.Equal(
            "Strength/Dexterity gained: [blue]6[/blue]\nPer turn: [blue]0.5[/blue]\nPer combat: [blue]1.5[/blue]",
            RelicStatFormatter.Format(p, RelicStatIds.RainbowRing, owned));
        Assert.Equal(
            "Strength gained: [blue]9[/blue]\nPer turn: [blue]0.75[/blue]\nPer combat: [blue]2.25[/blue]",
            RelicStatFormatter.Format(p, RelicStatIds.ReptileTrinket, owned));
        Assert.Equal(
            "Strength gained: [blue]8[/blue]\nPer turn: [blue]0.667[/blue]\nPer combat: [blue]2[/blue]",
            RelicStatFormatter.Format(p, RelicStatIds.RuinedHelmet, owned));
    }

    [Fact]
    public void Formatter_Group9TrackedRelics_FormatExpectedStats()
    {
        var store = new RunRelicStatsStore();
        var p = store.GetOrCreatePlayer(1UL);

        store.RecordRelicObtained(1UL, RelicStatIds.DelicateFrond);
        store.IncrementAmount(1UL, RelicStatIds.DelicateFrond, 4);

        store.RecordRelicObtained(1UL, RelicStatIds.PetrifiedToad);
        store.IncrementAmount(1UL, RelicStatIds.PetrifiedToad, 7);

        store.RecordRelicObtained(1UL, RelicStatIds.TinyMailbox);
        store.IncrementAmount(1UL, RelicStatIds.TinyMailbox, 3);

        store.RecordRelicObtained(1UL, RelicStatIds.PaelsWing);
        store.IncrementAmount(1UL, RelicStatIds.PaelsWing, 2);

        store.RecordRelicObtained(1UL, RelicStatIds.LastingCandy);
        store.IncrementAmount(1UL, RelicStatIds.LastingCandy, 5);

        store.RecordRelicObtained(1UL, RelicStatIds.Driftwood);
        store.IncrementAmount(1UL, RelicStatIds.Driftwood, 6);

        store.RecordRelicObtained(1UL, RelicStatIds.PaelsEyeEntry);
        store.IncrementAmount(1UL, RelicStatIds.PaelsEyeEntry, 3);
        store.IncrementSecondaryAmount(1UL, RelicStatIds.PaelsEyeEntry, 11);

        store.RecordRelicObtained(1UL, RelicStatIds.Thumbscrew);
        store.IncrementAmount(1UL, RelicStatIds.Thumbscrew, 10);

        store.RecordRelicObtained(1UL, RelicStatIds.RoyalPoison);
        store.IncrementAmount(1UL, RelicStatIds.RoyalPoison, 12);

        p.BattleCount = 4;
        p.TurnCount = 12;

        var owned = new HashSet<string>
        {
            RelicStatIds.DelicateFrond,
            RelicStatIds.PetrifiedToad,
            RelicStatIds.TinyMailbox,
            RelicStatIds.PaelsWing,
            RelicStatIds.LastingCandy,
            RelicStatIds.Driftwood,
            RelicStatIds.PaelsEyeEntry,
            RelicStatIds.Thumbscrew,
            RelicStatIds.RoyalPoison,
        };

        Assert.Equal("Potions generated: [blue]4[/blue]", RelicStatFormatter.Format(p, RelicStatIds.DelicateFrond, owned));
        Assert.Equal("Potion-Shaped Rocks generated: [blue]7[/blue]", RelicStatFormatter.Format(p, RelicStatIds.PetrifiedToad, owned));
        Assert.Equal("Potions generated: [blue]3[/blue]", RelicStatFormatter.Format(p, RelicStatIds.TinyMailbox, owned));
        Assert.Equal("Relics generated: [blue]2[/blue]", RelicStatFormatter.Format(p, RelicStatIds.PaelsWing, owned));
        Assert.Equal("Extra cards generated: [blue]5[/blue]", RelicStatFormatter.Format(p, RelicStatIds.LastingCandy, owned));
        Assert.Equal("Times rerolled: [blue]6[/blue]", RelicStatFormatter.Format(p, RelicStatIds.Driftwood, owned));
        Assert.Equal(
            "Times used: [blue]3[/blue]\nCards exhausted: [blue]11[/blue]",
            RelicStatFormatter.Format(p, RelicStatIds.PaelsEyeEntry, owned));
        Assert.Equal(
            "Extra hits generated: [blue]10[/blue]\nPer combat: [blue]2.5[/blue]",
            RelicStatFormatter.Format(p, RelicStatIds.Thumbscrew, owned));
        Assert.Equal("HP lost: [blue]12[/blue]", RelicStatFormatter.Format(p, RelicStatIds.RoyalPoison, owned));
    }

    [Fact]
    public void DamageModifierAttributor_ComputesCounterfactualDeltasAcrossMultipliersAndCaps()
    {
        // Additive normal, Vulnerable, Weak, Intangible cap
        Assert.Equal(3, DamageModifierAttributor.ComputeAdditiveAdded(9m, 3m, 1m, null));
        Assert.Equal(4, DamageModifierAttributor.ComputeAdditiveAdded(9m, 3m, 1.5m, null));
        Assert.Equal(2, DamageModifierAttributor.ComputeAdditiveAdded(9m, 3m, 0.75m, null));
        Assert.Equal(0, DamageModifierAttributor.ComputeAdditiveAdded(9m, 3m, 1m, 1m));

        // Multiplicative added (Vitruvian Minion 2x) and prevented (Undying Sigil 0.5x)
        Assert.Equal(10, DamageModifierAttributor.ComputeMultiplicativeAdded(10m, 2m, 1m, 1m, null));
        Assert.Equal(8, DamageModifierAttributor.ComputeMultiplicativePrevented(15m, 0.5m, 1m, 1m, null));

        // Paper Krane: Weak 0.75 -> 0.60, with Debilitate 0.50 -> 0.20, and combined with Vulnerable
        Assert.Equal(3, DamageModifierAttributor.ComputeMultiplicativePrevented(20m, 0.60m, 0.75m, 1m, null));
        Assert.Equal(6, DamageModifierAttributor.ComputeMultiplicativePrevented(20m, 0.20m, 0.50m, 1m, null));
        Assert.Equal(1, DamageModifierAttributor.ComputeMultiplicativePrevented(7m, 0.60m, 0.75m, 1.5m, null));

        // Paper Phrog: Vulnerable 1.50 -> 1.75, with Debilitate 2.00 -> 2.50
        Assert.Equal(2, DamageModifierAttributor.ComputeMultiplicativeAdded(8m, 1.75m, 1.50m, 1m, null));
        Assert.Equal(4, DamageModifierAttributor.ComputeMultiplicativeAdded(8m, 2.50m, 2.00m, 1m, null));
    }

    [Fact]
    public void Formatter_Group3TrackedRelics_FormatExpectedStats()
    {
        var store = new RunRelicStatsStore();
        var p = store.GetOrCreatePlayer(1UL);

        store.RecordRelicObtained(1UL, RelicStatIds.StrikeDummy);
        store.IncrementAmount(1UL, RelicStatIds.StrikeDummy, 15);

        store.RecordRelicObtained(1UL, RelicStatIds.FakeStrikeDummy);
        store.IncrementAmount(1UL, RelicStatIds.FakeStrikeDummy, 5);

        store.RecordRelicObtained(1UL, RelicStatIds.MiniatureCannon);
        store.IncrementAmount(1UL, RelicStatIds.MiniatureCannon, 18);

        store.RecordRelicObtained(1UL, RelicStatIds.MysticLighter);
        store.IncrementAmount(1UL, RelicStatIds.MysticLighter, 27);

        store.RecordRelicObtained(1UL, RelicStatIds.UndyingSigil);
        store.IncrementAmount(1UL, RelicStatIds.UndyingSigil, 24);

        store.RecordRelicObtained(1UL, RelicStatIds.VitruvianMinion);
        store.IncrementAmount(1UL, RelicStatIds.VitruvianMinion, 20);
        store.IncrementSecondaryAmount(1UL, RelicStatIds.VitruvianMinion, 12);

        store.RecordRelicObtained(1UL, RelicStatIds.PaperKrane);
        store.IncrementAmount(1UL, RelicStatIds.PaperKrane, 14);

        store.RecordRelicObtained(1UL, RelicStatIds.PaperPhrog);
        store.IncrementAmount(1UL, RelicStatIds.PaperPhrog, 30);

        p.BattleCount = 4;
        p.TurnCount = 12;

        var owned = new HashSet<string>
        {
            RelicStatIds.StrikeDummy,
            RelicStatIds.FakeStrikeDummy,
            RelicStatIds.MiniatureCannon,
            RelicStatIds.MysticLighter,
            RelicStatIds.UndyingSigil,
            RelicStatIds.VitruvianMinion,
            RelicStatIds.PaperKrane,
            RelicStatIds.PaperPhrog,
        };

        Assert.Equal(
            "Damage added: [blue]15[/blue]\nPer turn: [blue]1.25[/blue]\nPer combat: [blue]3.75[/blue]",
            RelicStatFormatter.Format(p, RelicStatIds.StrikeDummy, owned));
        Assert.Equal(
            "Damage added: [blue]5[/blue]\nPer turn: [blue]0.417[/blue]\nPer combat: [blue]1.25[/blue]",
            RelicStatFormatter.Format(p, RelicStatIds.FakeStrikeDummy, owned));
        Assert.Equal(
            "Damage added: [blue]18[/blue]\nPer turn: [blue]1.5[/blue]\nPer combat: [blue]4.5[/blue]",
            RelicStatFormatter.Format(p, RelicStatIds.MiniatureCannon, owned));
        Assert.Equal(
            "Damage added: [blue]27[/blue]\nPer turn: [blue]2.25[/blue]\nPer combat: [blue]6.75[/blue]",
            RelicStatFormatter.Format(p, RelicStatIds.MysticLighter, owned));
        Assert.Equal(
            "Damage prevented: [blue]24[/blue]\nPer turn: [blue]2[/blue]\nPer combat: [blue]6[/blue]",
            RelicStatFormatter.Format(p, RelicStatIds.UndyingSigil, owned));
        Assert.Equal(
            "Damage added/Block gained:\nTotal: [blue]20[/blue]/[blue]12[/blue]\nPer turn: [blue]1.667[/blue]/[blue]1[/blue]\nPer combat: [blue]5[/blue]/[blue]3[/blue]",
            RelicStatFormatter.Format(p, RelicStatIds.VitruvianMinion, owned));
        Assert.Equal(
            "Damage prevented: [blue]14[/blue]\nPer turn: [blue]1.167[/blue]\nPer combat: [blue]3.5[/blue]",
            RelicStatFormatter.Format(p, RelicStatIds.PaperKrane, owned));
        Assert.Equal(
            "Damage added: [blue]30[/blue]\nPer turn: [blue]2.5[/blue]\nPer combat: [blue]7.5[/blue]",
            RelicStatFormatter.Format(p, RelicStatIds.PaperPhrog, owned));
    }

    [Fact]
    public void HandDrawAttributor_AttributesGroup4RelicsAndComputesBlockedDraws()
    {
        var modifiers = new List<(string Key, int Delta)>
        {
            (RelicStatIds.BoomingConch, 2),
            (RelicStatIds.Fiddle, 2),
        };

        var attributed = HandDrawAttributor.AttributeExtraDraw(5, modifiers, actualDrawn: 8);
        Assert.Equal(2, attributed[RelicStatIds.BoomingConch]);
        Assert.Equal(1, attributed[RelicStatIds.Fiddle]);

        Assert.Equal(3, HandDrawAttributor.ComputeBlockedDrawCount(3m, handCount: 4, maxHandSize: 10, drawPileCount: 5, discardPileCount: 5));
        Assert.Equal(2, HandDrawAttributor.ComputeBlockedDrawCount(1.5m, handCount: 5, maxHandSize: 10, drawPileCount: 2, discardPileCount: 1));
        Assert.Equal(2, HandDrawAttributor.ComputeBlockedDrawCount(5m, handCount: 8, maxHandSize: 10, drawPileCount: 4, discardPileCount: 4));
        Assert.Equal(3, HandDrawAttributor.ComputeBlockedDrawCount(5m, handCount: 2, maxHandSize: 10, drawPileCount: 1, discardPileCount: 2));
        Assert.Equal(0, HandDrawAttributor.ComputeBlockedDrawCount(2m, handCount: 10, maxHandSize: 10, drawPileCount: 5, discardPileCount: 0));
        Assert.Equal(0, HandDrawAttributor.ComputeBlockedDrawCount(0m, handCount: 4, maxHandSize: 10, drawPileCount: 5, discardPileCount: 0));
        Assert.Equal(0, HandDrawAttributor.ComputeBlockedDrawCount(-1m, handCount: 4, maxHandSize: 10, drawPileCount: 5, discardPileCount: 0));
    }

    [Fact]
    public void BoundPhylacteryAndPhylacteryUnbound_ShareCumulativeSummonStats()
    {
        var store = new RunRelicStatsStore();
        var p = store.GetOrCreatePlayer(1UL);

        store.RecordRelicObtained(1UL, RelicStatIds.BoundPhylactery);
        store.IncrementAmount(1UL, RelicStatIds.BoundPhylactery, 7);

        p.BattleCount = 2;
        p.TurnCount = 6;
        store.RecordRelicObtained(1UL, RelicStatIds.PhylacteryUnbound);
        store.IncrementAmount(1UL, RelicStatIds.PhylacteryUnbound, 13);

        p.BattleCount = 4;
        p.TurnCount = 12;

        var owned = new HashSet<string> { RelicStatIds.PhylacteryUnbound };
        Assert.Equal(
            "Osty HP summoned: [blue]20[/blue]\nPer turn: [blue]1.667[/blue]\nPer combat: [blue]5[/blue]",
            RelicStatFormatter.Format(p, RelicStatIds.PhylacteryUnbound, owned));
    }

    [Fact]
    public void Formatter_Group4TrackedRelics_FormatExpectedStats()
    {
        var store = new RunRelicStatsStore();
        var p = store.GetOrCreatePlayer(1UL);

        store.RecordRelicObtained(1UL, RelicStatIds.BoomingConch);
        store.IncrementAmount(1UL, RelicStatIds.BoomingConch, 4);
        store.IncrementSecondaryAmount(1UL, RelicStatIds.BoomingConch, 2);

        store.RecordRelicObtained(1UL, RelicStatIds.Fiddle);
        store.IncrementAmount(1UL, RelicStatIds.Fiddle, 10);
        store.IncrementAmount(1UL, RelicStatIds.Fiddle, -3);

        store.RecordRelicObtained(1UL, RelicStatIds.SturdyClamp);
        store.IncrementAmount(1UL, RelicStatIds.SturdyClamp, 26);

        store.RecordRelicObtained(1UL, RelicStatIds.LunarPastry);
        store.IncrementAmount(1UL, RelicStatIds.LunarPastry, 9);

        store.RecordRelicObtained(1UL, RelicStatIds.BoundPhylactery);
        store.IncrementAmount(1UL, RelicStatIds.BoundPhylactery, 16);

        store.RecordRelicObtained(1UL, RelicStatIds.PaelsFlesh);
        store.IncrementAmount(1UL, RelicStatIds.PaelsFlesh, 5);

        store.RecordRelicObtained(1UL, RelicStatIds.PumpkinCandle);
        store.IncrementAmount(1UL, RelicStatIds.PumpkinCandle, 12);

        p.BattleCount = 4;
        p.TurnCount = 12;

        var owned = new HashSet<string>
        {
            RelicStatIds.BoomingConch,
            RelicStatIds.Fiddle,
            RelicStatIds.SturdyClamp,
            RelicStatIds.LunarPastry,
            RelicStatIds.BoundPhylactery,
            RelicStatIds.PaelsFlesh,
            RelicStatIds.PumpkinCandle,
        };

        Assert.Equal(
            "Cards drawn/Energy gained:\nTotal: [blue]4[/blue]/[blue]2[/blue]\nPer combat: [blue]1[/blue]/[blue]0.5[/blue]",
            RelicStatFormatter.Format(p, RelicStatIds.BoomingConch, owned));
        Assert.Equal(
            "Cards drawn: [blue]7[/blue]\nPer turn: [blue]0.583[/blue]\nPer combat: [blue]1.75[/blue]",
            RelicStatFormatter.Format(p, RelicStatIds.Fiddle, owned));
        Assert.Equal(
            "Block retained: [blue]26[/blue]\nPer turn: [blue]2.167[/blue]\nPer combat: [blue]6.5[/blue]",
            RelicStatFormatter.Format(p, RelicStatIds.SturdyClamp, owned));
        Assert.Equal(
            "Stars gained: [blue]9[/blue]\nPer turn: [blue]0.75[/blue]\nPer combat: [blue]2.25[/blue]",
            RelicStatFormatter.Format(p, RelicStatIds.LunarPastry, owned));
        Assert.Equal(
            "Osty HP summoned: [blue]16[/blue]\nPer turn: [blue]1.333[/blue]\nPer combat: [blue]4[/blue]",
            RelicStatFormatter.Format(p, RelicStatIds.BoundPhylactery, owned));
        Assert.Equal(
            "Energy gained: [blue]5[/blue]\nPer turn: [blue]0.417[/blue]\nPer combat: [blue]1.25[/blue]",
            RelicStatFormatter.Format(p, RelicStatIds.PaelsFlesh, owned));
        Assert.Equal(
            "Energy gained: [blue]12[/blue]\nPer turn: [blue]1[/blue]\nPer combat: [blue]3[/blue]",
            RelicStatFormatter.Format(p, RelicStatIds.PumpkinCandle, owned));

        // Fiddle can go negative when more mid-turn draws are blocked than extra hand draws gained.
        store.IncrementAmount(1UL, RelicStatIds.Fiddle, -13);
        Assert.Equal(
            "Cards drawn: [blue]-6[/blue]\nPer turn: [blue]-0.5[/blue]\nPer combat: [blue]-1.5[/blue]",
            RelicStatFormatter.Format(p, RelicStatIds.Fiddle, owned));

        using var doc = JsonDocument.Parse(store.ToJsonObject().ToJsonString());
        var restored = RunRelicStatsStore.FromJsonElement(doc.RootElement);
        Assert.Equal(-6, restored.GetOrCreatePlayer(1UL).Relics[RelicStatIds.Fiddle].Amount);
    }

    [Fact]
    public void Formatter_Group5TrackedRelics_FormatExpectedStats()
    {
        var store = new RunRelicStatsStore();
        var p = store.GetOrCreatePlayer(1UL);

        store.RecordRelicObtained(1UL, RelicStatIds.Bookmark);
        store.IncrementAmount(1UL, RelicStatIds.Bookmark, 6);

        store.RecordRelicObtained(1UL, RelicStatIds.BrilliantScarf);
        store.IncrementAmount(1UL, RelicStatIds.BrilliantScarf, 8);

        store.RecordRelicObtained(1UL, RelicStatIds.JeweledMask);
        store.IncrementAmount(1UL, RelicStatIds.JeweledMask, 6);

        store.RecordRelicObtained(1UL, RelicStatIds.ThrowingAxe);
        store.IncrementAmount(1UL, RelicStatIds.ThrowingAxe, 5);

        p.BattleCount = 4;
        p.TurnCount = 12;

        var owned = new HashSet<string>
        {
            RelicStatIds.Bookmark,
            RelicStatIds.BrilliantScarf,
            RelicStatIds.JeweledMask,
            RelicStatIds.ThrowingAxe,
        };

        Assert.Equal(
            "Energy discounted: [blue]6[/blue]\nPer turn: [blue]0.5[/blue]\nPer combat: [blue]1.5[/blue]",
            RelicStatFormatter.Format(p, RelicStatIds.Bookmark, owned));
        Assert.Equal(
            "Energy discounted: [blue]8[/blue]\nPer turn: [blue]0.667[/blue]\nPer combat: [blue]2[/blue]",
            RelicStatFormatter.Format(p, RelicStatIds.BrilliantScarf, owned));
        Assert.Equal(
            "Energy discounted: [blue]6[/blue]\nPer turn: [blue]0.5[/blue]\nPer combat: [blue]1.5[/blue]",
            RelicStatFormatter.Format(p, RelicStatIds.JeweledMask, owned));
        Assert.Equal(
            "Cards replayed: [blue]5[/blue]",
            RelicStatFormatter.Format(p, RelicStatIds.ThrowingAxe, owned));

        store.IncrementSecondaryAmount(1UL, RelicStatIds.BrilliantScarf, 4);
        store.IncrementSecondaryAmount(1UL, RelicStatIds.JeweledMask, 3);
        Assert.Equal(
            "Energy discounted: [blue]8[/blue]\nStars discounted: [blue]4[/blue]\nPer turn: [blue]0.667[/blue]\nPer combat: [blue]2[/blue]",
            RelicStatFormatter.Format(p, RelicStatIds.BrilliantScarf, owned));
        Assert.Equal(
            "Energy discounted: [blue]6[/blue]\nStars discounted: [blue]3[/blue]\nPer turn: [blue]0.5[/blue]\nPer combat: [blue]1.5[/blue]",
            RelicStatFormatter.Format(p, RelicStatIds.JeweledMask, owned));
    }

    [Fact]
    public void Formatter_Group6TrackedRelics_FormatExpectedStats()
    {
        var store = new RunRelicStatsStore();
        var p = store.GetOrCreatePlayer(1UL);

        store.RecordRelicObtained(1UL, RelicStatIds.MoltenEgg);
        store.IncrementAmount(1UL, RelicStatIds.MoltenEgg, 4);

        store.RecordRelicObtained(1UL, RelicStatIds.ToxicEgg);
        store.IncrementAmount(1UL, RelicStatIds.ToxicEgg, 7);

        store.RecordRelicObtained(1UL, RelicStatIds.FrozenEgg);
        store.IncrementAmount(1UL, RelicStatIds.FrozenEgg, 2);

        store.RecordRelicObtained(1UL, RelicStatIds.Bellows);
        store.IncrementAmount(1UL, RelicStatIds.Bellows, 10);

        store.RecordRelicObtained(1UL, RelicStatIds.BoneTea);
        store.IncrementAmount(1UL, RelicStatIds.BoneTea, 5);

        store.RecordRelicObtained(1UL, RelicStatIds.RazorTooth);
        store.IncrementAmount(1UL, RelicStatIds.RazorTooth, 9);

        store.RecordRelicObtained(1UL, RelicStatIds.StoneCracker);
        store.IncrementAmount(1UL, RelicStatIds.StoneCracker, 8);

        store.RecordRelicObtained(1UL, RelicStatIds.LavaLamp);
        store.IncrementAmount(1UL, RelicStatIds.LavaLamp, 3);

        p.BattleCount = 4;
        p.TurnCount = 12;

        var owned = new HashSet<string>
        {
            RelicStatIds.MoltenEgg,
            RelicStatIds.ToxicEgg,
            RelicStatIds.FrozenEgg,
            RelicStatIds.Bellows,
            RelicStatIds.BoneTea,
            RelicStatIds.RazorTooth,
            RelicStatIds.StoneCracker,
            RelicStatIds.LavaLamp,
        };

        Assert.Equal("Cards upgraded: [blue]4[/blue]", RelicStatFormatter.Format(p, RelicStatIds.MoltenEgg, owned));
        Assert.Equal("Cards upgraded: [blue]7[/blue]", RelicStatFormatter.Format(p, RelicStatIds.ToxicEgg, owned));
        Assert.Equal("Cards upgraded: [blue]2[/blue]", RelicStatFormatter.Format(p, RelicStatIds.FrozenEgg, owned));
        Assert.Equal(
            "Cards upgraded: [blue]10[/blue]\nPer combat: [blue]2.5[/blue]",
            RelicStatFormatter.Format(p, RelicStatIds.Bellows, owned));
        Assert.Equal("Cards upgraded: [blue]5[/blue]", RelicStatFormatter.Format(p, RelicStatIds.BoneTea, owned));
        Assert.Equal(
            "Cards upgraded: [blue]9[/blue]\nPer turn: [blue]0.75[/blue]\nPer combat: [blue]2.25[/blue]",
            RelicStatFormatter.Format(p, RelicStatIds.RazorTooth, owned));
        Assert.Equal(
            "Cards upgraded: [blue]8[/blue]\nPer combat: [blue]2[/blue]",
            RelicStatFormatter.Format(p, RelicStatIds.StoneCracker, owned));
        Assert.Equal("Cards upgraded: [blue]3[/blue]", RelicStatFormatter.Format(p, RelicStatIds.LavaLamp, owned));
    }

    [Fact]
    public void Formatter_Group7TrackedRelics_FormatExpectedStats()
    {
        var store = new RunRelicStatsStore();
        var p = store.GetOrCreatePlayer(1UL);

        store.RecordRelicObtained(1UL, RelicStatIds.FragrantMushroom);
        store.AppendCards(1UL, RelicStatIds.FragrantMushroom, new[] { "Strike+", "Bash+" });

        store.RecordRelicObtained(1UL, RelicStatIds.NewLeaf);
        store.AppendCards(1UL, RelicStatIds.NewLeaf, new[] { "Whirlwind" });

        store.RecordRelicObtained(1UL, RelicStatIds.Claws);
        store.AppendCards(1UL, RelicStatIds.Claws, new[] { "Strike", "Defend" });

        store.RecordRelicObtained(1UL, RelicStatIds.BeautifulBracelet);
        store.AppendCards(1UL, RelicStatIds.BeautifulBracelet, new[] { "Strike", "Bash" });

        store.RecordRelicObtained(1UL, RelicStatIds.Kifuda);
        store.AppendCards(1UL, RelicStatIds.Kifuda, new[] { "Shrug It Off" });

        store.RecordRelicObtained(1UL, RelicStatIds.EmptyCage);
        store.AppendCards(1UL, RelicStatIds.EmptyCage, new[] { "Strike", "Strike" });

        store.RecordRelicObtained(1UL, RelicStatIds.PreservedFog);
        store.AppendCards(1UL, RelicStatIds.PreservedFog, new[] { "Strike", "Defend", "Ascender's Bane" });

        store.RecordRelicObtained(1UL, RelicStatIds.BiiigHug);

        store.RecordRelicObtained(1UL, RelicStatIds.DollysMirror);
        store.AppendCards(1UL, RelicStatIds.DollysMirror, new[] { "Demon Form+" });

        store.RecordRelicObtained(1UL, RelicStatIds.ArcaneScroll);
        store.AppendCards(1UL, RelicStatIds.ArcaneScroll, new[] { "Offering" });

        store.RecordRelicObtained(1UL, RelicStatIds.HeftyTablet);
        store.AppendCards(1UL, RelicStatIds.HeftyTablet, new[] { "Impervious" });

        store.RecordRelicObtained(1UL, RelicStatIds.SeaGlass);
        store.AppendCards(1UL, RelicStatIds.SeaGlass, new[] { "Blade Dance", "Accuracy" });

        var owned = new HashSet<string>
        {
            RelicStatIds.FragrantMushroom,
            RelicStatIds.NewLeaf,
            RelicStatIds.Claws,
            RelicStatIds.BeautifulBracelet,
            RelicStatIds.Kifuda,
            RelicStatIds.EmptyCage,
            RelicStatIds.PreservedFog,
            RelicStatIds.BiiigHug,
            RelicStatIds.DollysMirror,
            RelicStatIds.ArcaneScroll,
            RelicStatIds.HeftyTablet,
            RelicStatIds.SeaGlass,
        };

        p.BattleCount = 4;
        p.TurnCount = 12;

        Assert.Equal("Cards upgraded: [gold]Strike+[/gold], [gold]Bash+[/gold]", RelicStatFormatter.Format(p, RelicStatIds.FragrantMushroom, owned));
        Assert.Equal("Cards obtained: [gold]Whirlwind[/gold]", RelicStatFormatter.Format(p, RelicStatIds.NewLeaf, owned));
        Assert.Equal("Cards transformed: [gold]Strike[/gold], [gold]Defend[/gold]", RelicStatFormatter.Format(p, RelicStatIds.Claws, owned));
        Assert.Equal("Cards enchanted: [gold]Strike[/gold], [gold]Bash[/gold]", RelicStatFormatter.Format(p, RelicStatIds.BeautifulBracelet, owned));
        Assert.Equal("Cards enchanted: [gold]Shrug It Off[/gold]", RelicStatFormatter.Format(p, RelicStatIds.Kifuda, owned));
        Assert.Equal("Cards removed: [gold]Strike[/gold], [gold]Strike[/gold]", RelicStatFormatter.Format(p, RelicStatIds.EmptyCage, owned));
        Assert.Equal("Cards removed: [gold]Strike[/gold], [gold]Defend[/gold], [gold]Ascender's Bane[/gold]", RelicStatFormatter.Format(p, RelicStatIds.PreservedFog, owned));
        Assert.Equal("Cards removed: Unknown\nSoots generated: [blue]0[/blue]\nPer turn: [blue]0[/blue]\nPer combat: [blue]0[/blue]", RelicStatFormatter.Format(p, RelicStatIds.BiiigHug, owned));
        Assert.Equal("Card copied: [gold]Demon Form+[/gold]", RelicStatFormatter.Format(p, RelicStatIds.DollysMirror, owned));
        Assert.Equal("Cards obtained: [gold]Offering[/gold]", RelicStatFormatter.Format(p, RelicStatIds.ArcaneScroll, owned));
        Assert.Equal("Cards obtained: [gold]Impervious[/gold]", RelicStatFormatter.Format(p, RelicStatIds.HeftyTablet, owned));
        Assert.Equal("Cards obtained: [gold]Blade Dance[/gold], [gold]Accuracy[/gold]", RelicStatFormatter.Format(p, RelicStatIds.SeaGlass, owned));

        store.AppendCards(1UL, RelicStatIds.BiiigHug, new[] { "Strike", "Defend" });
        store.IncrementAmount(1UL, RelicStatIds.BiiigHug, 4);
        Assert.Equal(
            "Cards removed: [gold]Strike[/gold], [gold]Defend[/gold]\nSoots generated: [blue]4[/blue]\nPer turn: [blue]0.333[/blue]\nPer combat: [blue]1[/blue]",
            RelicStatFormatter.Format(p, RelicStatIds.BiiigHug, owned));

        using var doc = JsonDocument.Parse(store.ToJsonObject().ToJsonString());
        var restored = RunRelicStatsStore.FromJsonElement(doc.RootElement);
        Assert.Equal(
            "Cards removed: [gold]Strike[/gold], [gold]Defend[/gold]\nSoots generated: [blue]4[/blue]\nPer turn: [blue]0.333[/blue]\nPer combat: [blue]1[/blue]",
            RelicStatFormatter.Format(restored.GetOrCreatePlayer(1UL), RelicStatIds.BiiigHug, owned));
    }

    [Fact]
    public void Formatter_Group8TrackedRelics_FormatExpectedStats()
    {
        var store = new RunRelicStatsStore();
        var p = store.GetOrCreatePlayer(1UL);

        store.RecordRelicObtained(1UL, RelicStatIds.BingBong);
        store.IncrementAmount(1UL, RelicStatIds.BingBong, 7);

        store.RecordRelicObtained(1UL, RelicStatIds.BurningSticks);
        store.IncrementAmount(1UL, RelicStatIds.BurningSticks, 4);

        store.RecordRelicObtained(1UL, RelicStatIds.MusicBox);
        store.IncrementAmount(1UL, RelicStatIds.MusicBox, 9);

        store.RecordRelicObtained(1UL, RelicStatIds.HistoryCourse);
        store.IncrementAmount(1UL, RelicStatIds.HistoryCourse, 6);

        store.RecordRelicObtained(1UL, RelicStatIds.PowerCell);
        store.IncrementAmount(1UL, RelicStatIds.PowerCell, 8);

        store.RecordRelicObtained(1UL, RelicStatIds.FresnelLens);
        store.IncrementAmount(1UL, RelicStatIds.FresnelLens, 5);

        store.RecordRelicObtained(1UL, RelicStatIds.Glitter);
        store.IncrementAmount(1UL, RelicStatIds.Glitter, 3);

        store.RecordRelicObtained(1UL, RelicStatIds.WingCharm);
        store.IncrementAmount(1UL, RelicStatIds.WingCharm, 2);

        store.RecordRelicObtained(1UL, RelicStatIds.UnsettlingLamp);
        store.IncrementAmount(1UL, RelicStatIds.UnsettlingLamp, 6);

        p.BattleCount = 4;
        p.TurnCount = 12;

        var owned = new HashSet<string>
        {
            RelicStatIds.BingBong,
            RelicStatIds.BurningSticks,
            RelicStatIds.MusicBox,
            RelicStatIds.HistoryCourse,
            RelicStatIds.PowerCell,
            RelicStatIds.FresnelLens,
            RelicStatIds.Glitter,
            RelicStatIds.WingCharm,
            RelicStatIds.UnsettlingLamp,
        };

        Assert.Equal("Cards copied: [blue]7[/blue]", RelicStatFormatter.Format(p, RelicStatIds.BingBong, owned));
        Assert.Equal("Skills generated: [blue]4[/blue]", RelicStatFormatter.Format(p, RelicStatIds.BurningSticks, owned));
        Assert.Equal(
            "Attacks generated: [blue]9[/blue]\nPer turn: [blue]0.75[/blue]\nPer combat: [blue]2.25[/blue]",
            RelicStatFormatter.Format(p, RelicStatIds.MusicBox, owned));
        Assert.Equal(
            "Attacks replayed: [blue]6[/blue]\nPer turn: [blue]0.5[/blue]\nPer combat: [blue]1.5[/blue]",
            RelicStatFormatter.Format(p, RelicStatIds.HistoryCourse, owned));
        Assert.Equal(
            "Cards fetched: [blue]8[/blue]\nPer combat: [blue]2[/blue]",
            RelicStatFormatter.Format(p, RelicStatIds.PowerCell, owned));
        Assert.Equal("Cards enchanted: [blue]5[/blue]", RelicStatFormatter.Format(p, RelicStatIds.FresnelLens, owned));
        Assert.Equal("Cards enchanted: [blue]3[/blue]", RelicStatFormatter.Format(p, RelicStatIds.Glitter, owned));
        Assert.Equal("Cards enchanted: [blue]2[/blue]", RelicStatFormatter.Format(p, RelicStatIds.WingCharm, owned));
        Assert.Equal(
            "Debuffs doubled: [blue]6[/blue]\nPer combat: [blue]1.5[/blue]",
            RelicStatFormatter.Format(p, RelicStatIds.UnsettlingLamp, owned));
    }

    [Fact]
    public void Formatter_FinalTrackedRelics_FormatExpectedStats()
    {
        var store = new RunRelicStatsStore();
        var p = store.GetOrCreatePlayer(1UL);

        store.RecordRelicObtained(1UL, RelicStatIds.ConductorsBaton);
        store.IncrementAmount(1UL, RelicStatIds.ConductorsBaton, 18);

        store.RecordRelicObtained(1UL, RelicStatIds.LordsParasol);
        store.IncrementAmount(1UL, RelicStatIds.LordsParasol, 475);

        store.RecordRelicObtained(1UL, RelicStatIds.MiniatureTent);
        store.IncrementAmount(1UL, RelicStatIds.MiniatureTent, 3);

        store.RecordRelicObtained(1UL, RelicStatIds.SilverCrucible);
        store.AppendCards(1UL, RelicStatIds.SilverCrucible, new[] { "Pommel Strike+", "Shrug It Off+" });

        p.BattleCount = 4;
        p.TurnCount = 12;

        var owned = new HashSet<string>
        {
            RelicStatIds.ConductorsBaton,
            RelicStatIds.LordsParasol,
            RelicStatIds.MiniatureTent,
            RelicStatIds.SilverCrucible,
        };

        Assert.Equal(
            "Damage prevented: [blue]18[/blue]\nPer turn: [blue]1.5[/blue]\nPer combat: [blue]4.5[/blue]",
            RelicStatFormatter.Format(p, RelicStatIds.ConductorsBaton, owned));
        Assert.Equal("Gold value obtained: [blue]475[/blue]", RelicStatFormatter.Format(p, RelicStatIds.LordsParasol, owned));
        Assert.Equal("Extra Rest Site actions: [blue]3[/blue]", RelicStatFormatter.Format(p, RelicStatIds.MiniatureTent, owned));
        Assert.Equal(
            "Cards upgraded: [gold]Pommel Strike+[/gold], [gold]Shrug It Off+[/gold]",
            RelicStatFormatter.Format(p, RelicStatIds.SilverCrucible, owned));
    }
}
