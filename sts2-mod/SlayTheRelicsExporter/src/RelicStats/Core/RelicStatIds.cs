// Derived in part from StsRelicStats (MIT License, Copyright (c) 2020 ForgottenArbiter). See LICENSE-RelicStats.

using System;
using System.Collections.Generic;

namespace SlayTheRelicsExporter.RelicStats.Core;

public enum RelicStatKind
{
    SingleInt,
    CombatExtendedInt,
    GremlinHorn,
    Snecko,
    Orbs,
    MummifiedHand,
    ShopDiscount,
    WhiteBeast,
    CardList,
}

public sealed record RelicStatDefinition(
    string Entry,
    RelicStatKind Kind,
    string Label,
    string? StorageKeyOverride = null)
{
    public string StorageKey => StorageKeyOverride ?? Entry;
}

public static class RelicStatIds
{
    public const string ArtOfWar = "ART_OF_WAR";
    public const string Astrolabe = "ASTROLABE";
    public const string BagOfPreparation = "BAG_OF_PREPARATION";
    public const string BlackBlood = "BLACK_BLOOD";
    public const string BlackStar = "BLACK_STAR";
    public const string BloodVial = "BLOOD_VIAL";
    public const string BronzeScales = "BRONZE_SCALES";
    public const string BurningBlood = "BURNING_BLOOD";
    public const string Cauldron = "CAULDRON";
    public const string CentennialPuzzle = "CENTENNIAL_PUZZLE";
    public const string CharonsAshes = "CHARONS_ASHES";
    public const string ChemicalX = "CHEMICAL_X";
    public const string CloakClasp = "CLOAK_CLASP";
    public const string DarkstonePeriapt = "DARKSTONE_PERIAPT";
    public const string DreamCatcher = "DREAM_CATCHER";
    public const string Ectoplasm = "ECTOPLASM";
    public const string EmotionChip = "EMOTION_CHIP";
    public const string EternalFeather = "ETERNAL_FEATHER";
    public const string FakeBloodVial = "FAKE_BLOOD_VIAL";
    public const string FakeHappyFlower = "FAKE_HAPPY_FLOWER";
    public const string FakeLeesWaffle = "FAKE_LEES_WAFFLE";
    public const string FakeOrichalcum = "FAKE_ORICHALCUM";
    public const string FakeSneckoEye = "FAKE_SNECKO_EYE";
    public const string FakeVenerableTeaSet = "FAKE_VENERABLE_TEA_SET";
    public const string GamblingChip = "GAMBLING_CHIP";
    public const string Girya = "GIRYA";
    public const string GoldPlatedCables = "GOLD_PLATED_CABLES";
    public const string GremlinHorn = "GREMLIN_HORN";
    public const string HandDrill = "HAND_DRILL";
    public const string HappyFlower = "HAPPY_FLOWER";
    public const string IceCream = "ICE_CREAM";
    public const string JuzuBracelet = "JUZU_BRACELET";
    public const string Kunai = "KUNAI";
    public const string LeesWaffle = "LEES_WAFFLE";
    public const string LetterOpener = "LETTER_OPENER";
    public const string LizardTail = "LIZARD_TAIL";
    public const string LuckyFysh = "LUCKY_FYSH";
    public const string MawBank = "MAW_BANK";
    public const string MealTicket = "MEAL_TICKET";
    public const string MeatOnTheBone = "MEAT_ON_THE_BONE";
    public const string MembershipCard = "MEMBERSHIP_CARD";
    public const string MercuryHourglass = "MERCURY_HOURGLASS";
    public const string MummifiedHand = "MUMMIFIED_HAND";
    public const string Nunchaku = "NUNCHAKU";
    public const string Orichalcum = "ORICHALCUM";
    public const string OrnamentalFan = "ORNAMENTAL_FAN";
    public const string PandorasBox = "PANDORAS_BOX";
    public const string Pantograph = "PANTOGRAPH";
    public const string PenNib = "PEN_NIB";
    public const string Pocketwatch = "POCKETWATCH";
    public const string PrayerWheel = "PRAYER_WHEEL";
    public const string RegalPillow = "REGAL_PILLOW";
    public const string RingOfTheSnake = "RING_OF_THE_SNAKE";
    public const string SelfFormingClay = "SELF_FORMING_CLAY";
    public const string Shovel = "SHOVEL";
    public const string Shuriken = "SHURIKEN";
    public const string SneckoEye = "SNECKO_EYE";
    public const string SneckoSkull = "SNECKO_SKULL";
    public const string Sozu = "SOZU";
    public const string StoneCalendar = "STONE_CALENDAR";
    public const string TheAbacus = "THE_ABACUS";
    public const string TheBoot = "THE_BOOT";
    public const string TheCourier = "THE_COURIER";
    public const string Tingsha = "TINGSHA";
    public const string ToughBandages = "TOUGH_BANDAGES";
    public const string TungstenRod = "TUNGSTEN_ROD";
    public const string UnceasingTop = "UNCEASING_TOP";
    public const string VenerableTeaSet = "VENERABLE_TEA_SET";
    public const string WarPaint = "WAR_PAINT";
    public const string Whetstone = "WHETSTONE";
    public const string WhiteBeastStatue = "WHITE_BEAST_STATUE";
    public const string WingedBoots = "WINGED_BOOTS";

    private static readonly Dictionary<string, RelicStatDefinition> Definitions =
        new(StringComparer.Ordinal)
        {
            // Healing
            [BurningBlood] = new(BurningBlood, RelicStatKind.SingleInt, "HP healed: "),
            [BlackBlood] = new(BlackBlood, RelicStatKind.SingleInt, "HP healed: ", BurningBlood),
            [BloodVial] = new(BloodVial, RelicStatKind.SingleInt, "HP healed: "),
            [FakeBloodVial] = new(FakeBloodVial, RelicStatKind.SingleInt, "HP healed: "),
            [MealTicket] = new(MealTicket, RelicStatKind.SingleInt, "HP healed: "),
            [MeatOnTheBone] = new(MeatOnTheBone, RelicStatKind.SingleInt, "HP healed: "),
            [Pantograph] = new(Pantograph, RelicStatKind.SingleInt, "HP healed: "),
            [EternalFeather] = new(EternalFeather, RelicStatKind.SingleInt, "HP healed: "),
            [RegalPillow] = new(RegalPillow, RelicStatKind.SingleInt, "HP healed: "),
            [LeesWaffle] = new(LeesWaffle, RelicStatKind.SingleInt, "HP healed: "),
            [FakeLeesWaffle] = new(FakeLeesWaffle, RelicStatKind.SingleInt, "HP healed: "),
            [LizardTail] = new(LizardTail, RelicStatKind.SingleInt, "HP healed: "),

            // Damage dealt / modified / prevented
            [TheBoot] = new(TheBoot, RelicStatKind.CombatExtendedInt, "Damage added: "),
            [TungstenRod] = new(TungstenRod, RelicStatKind.CombatExtendedInt, "Damage prevented: "),
            [MercuryHourglass] = new(MercuryHourglass, RelicStatKind.CombatExtendedInt, "Damage dealt: "),
            [StoneCalendar] = new(StoneCalendar, RelicStatKind.CombatExtendedInt, "Damage dealt: "),
            [LetterOpener] = new(LetterOpener, RelicStatKind.CombatExtendedInt, "Damage dealt: "),
            [CharonsAshes] = new(CharonsAshes, RelicStatKind.CombatExtendedInt, "Damage dealt: "),
            [Tingsha] = new(Tingsha, RelicStatKind.CombatExtendedInt, "Damage dealt: "),
            [BronzeScales] = new(BronzeScales, RelicStatKind.CombatExtendedInt, "Damage dealt: "),
            [PenNib] = new(PenNib, RelicStatKind.CombatExtendedInt, "Attacks doubled: "),

            // Block
            [OrnamentalFan] = new(OrnamentalFan, RelicStatKind.CombatExtendedInt, "Block gained: "),
            [CloakClasp] = new(CloakClasp, RelicStatKind.CombatExtendedInt, "Block gained: "),
            [ToughBandages] = new(ToughBandages, RelicStatKind.CombatExtendedInt, "Block gained: "),
            [TheAbacus] = new(TheAbacus, RelicStatKind.CombatExtendedInt, "Block gained: "),
            [SelfFormingClay] = new(SelfFormingClay, RelicStatKind.CombatExtendedInt, "Block gained: "),
            [Orichalcum] = new(Orichalcum, RelicStatKind.CombatExtendedInt, "Block gained: "),
            [FakeOrichalcum] = new(FakeOrichalcum, RelicStatKind.CombatExtendedInt, "Block gained: "),

            // Energy, cost & discount
            [ArtOfWar] = new(ArtOfWar, RelicStatKind.CombatExtendedInt, "Energy gained: "),
            [Nunchaku] = new(Nunchaku, RelicStatKind.CombatExtendedInt, "Energy gained: "),
            [HappyFlower] = new(HappyFlower, RelicStatKind.CombatExtendedInt, "Energy gained: "),
            [FakeHappyFlower] = new(FakeHappyFlower, RelicStatKind.CombatExtendedInt, "Energy gained: "),
            [VenerableTeaSet] = new(VenerableTeaSet, RelicStatKind.CombatExtendedInt, "Energy gained: "),
            [FakeVenerableTeaSet] = new(FakeVenerableTeaSet, RelicStatKind.CombatExtendedInt, "Energy gained: "),
            [IceCream] = new(IceCream, RelicStatKind.CombatExtendedInt, "Energy retained: "),
            [ChemicalX] = new(ChemicalX, RelicStatKind.CombatExtendedInt, "X-Cost cards played: "),
            [MummifiedHand] = new(MummifiedHand, RelicStatKind.MummifiedHand, "Energy discounted: "),
            [GremlinHorn] = new(GremlinHorn, RelicStatKind.GremlinHorn, ""),
            [SneckoEye] = new(SneckoEye, RelicStatKind.Snecko, ""),
            [FakeSneckoEye] = new(FakeSneckoEye, RelicStatKind.Snecko, ""),

            // Card draw
            [BagOfPreparation] = new(BagOfPreparation, RelicStatKind.CombatExtendedInt, "Cards drawn: "),
            [RingOfTheSnake] = new(RingOfTheSnake, RelicStatKind.CombatExtendedInt, "Cards drawn: "),
            [Pocketwatch] = new(Pocketwatch, RelicStatKind.CombatExtendedInt, "Cards drawn: "),
            [GamblingChip] = new(GamblingChip, RelicStatKind.CombatExtendedInt, "Cards drawn: "),
            [CentennialPuzzle] = new(CentennialPuzzle, RelicStatKind.CombatExtendedInt, "Cards drawn: "),
            [UnceasingTop] = new(UnceasingTop, RelicStatKind.CombatExtendedInt, "Cards drawn: "),

            // Powers & orbs
            [Shuriken] = new(Shuriken, RelicStatKind.CombatExtendedInt, "Strength gained: "),
            [Kunai] = new(Kunai, RelicStatKind.CombatExtendedInt, "Dexterity gained: "),
            [SneckoSkull] = new(SneckoSkull, RelicStatKind.CombatExtendedInt, "Poison applied: "),
            [HandDrill] = new(HandDrill, RelicStatKind.CombatExtendedInt, "Vulnerable applied: "),
            [GoldPlatedCables] = new(GoldPlatedCables, RelicStatKind.Orbs, ""),
            [EmotionChip] = new(EmotionChip, RelicStatKind.Orbs, ""),

            // Gold, shop, rewards, map, rest & pickup
            [MawBank] = new(MawBank, RelicStatKind.SingleInt, "Gold earned: "),
            [LuckyFysh] = new(LuckyFysh, RelicStatKind.SingleInt, "Gold earned: "),
            [Ectoplasm] = new(Ectoplasm, RelicStatKind.SingleInt, "Gold lost: "),
            [MembershipCard] = new(MembershipCard, RelicStatKind.ShopDiscount, "Gold saved: "),
            [TheCourier] = new(TheCourier, RelicStatKind.ShopDiscount, "Gold saved: ", MembershipCard),
            [BlackStar] = new(BlackStar, RelicStatKind.SingleInt, "Extra relics: "),
            [PrayerWheel] = new(PrayerWheel, RelicStatKind.SingleInt, "Extra card rewards: "),
            [DreamCatcher] = new(DreamCatcher, RelicStatKind.SingleInt, "Extra card rewards: "),
            [WhiteBeastStatue] = new(WhiteBeastStatue, RelicStatKind.WhiteBeast, "Expected extra potions: "),
            [Sozu] = new(Sozu, RelicStatKind.SingleInt, "Potions lost: "),
            [Cauldron] = new(Cauldron, RelicStatKind.SingleInt, "Potions picked up: "),
            [JuzuBracelet] = new(JuzuBracelet, RelicStatKind.SingleInt, "Combats avoided: "),
            [DarkstonePeriapt] = new(DarkstonePeriapt, RelicStatKind.SingleInt, "Max HP gained: "),
            [Shovel] = new(Shovel, RelicStatKind.SingleInt, "Relics dug: "),
            [Girya] = new(Girya, RelicStatKind.SingleInt, "Times lifted: "),
            [WingedBoots] = new(WingedBoots, RelicStatKind.SingleInt, "Charges used: "),
            [PandorasBox] = new(PandorasBox, RelicStatKind.CardList, "Cards obtained: "),
            [Astrolabe] = new(Astrolabe, RelicStatKind.CardList, "Cards obtained: "),
            [Whetstone] = new(Whetstone, RelicStatKind.CardList, "Cards upgraded: "),
            [WarPaint] = new(WarPaint, RelicStatKind.CardList, "Cards upgraded: "),
        };

    public static IReadOnlyCollection<string> AllTrackedEntries => Definitions.Keys;

    public static void Register(RelicStatDefinition definition)
    {
        Definitions[definition.Entry] = definition;
    }

    public static bool Unregister(string relicEntry) =>
        Definitions.Remove(relicEntry);

    public static bool IsTracked(string relicEntry) =>
        Definitions.ContainsKey(relicEntry);

    public static bool TryGetDefinition(string relicEntry, out RelicStatDefinition? definition) =>
        Definitions.TryGetValue(relicEntry, out definition);

    public static string GetStorageKey(string relicEntry) =>
        Definitions.TryGetValue(relicEntry, out var def) ? def.StorageKey : relicEntry;
}
