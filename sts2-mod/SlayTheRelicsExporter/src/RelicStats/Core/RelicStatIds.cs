// Derived in part from StsRelicStats (MIT License, Copyright (c) 2020 ForgottenArbiter). See LICENSE-RelicStats.

using System;
using System.Collections.Generic;

namespace SlayTheRelicsExporter.RelicStats.Core;

public enum RelicStatKind
{
    SingleInt,
    TurnExtendedInt,
    CombatExtendedInt,
    GremlinHorn,
    Snecko,
    Orbs,
    MummifiedHand,
    ShopDiscount,
    WhiteBeast,
    CardList,
    SealOfGold,
    CombatOnlyInt,
    PaelsEye,
    VitruvianMinion,
    BoomingConch,
    BiiigHug,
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

    // Additional tracked relics
    public const string BathRobes = "BATH_ROBES";
    public const string BathTowel = "BATH_TOWEL";
    public const string BeatingRemnant = "BEATING_REMNANT";
    public const string BoneFlute = "BONE_FLUTE";
    public const string BookOfFiveRings = "BOOK_OF_FIVE_RINGS";
    public const string BookRepairKnife = "BOOK_REPAIR_KNIFE";
    public const string ChosenCheese = "CHOSEN_CHEESE";
    public const string DaughterOfTheWind = "DAUGHTER_OF_THE_WIND";
    public const string DemonTongue = "DEMON_TONGUE";
    public const string DragonFruit = "DRAGON_FRUIT";
    public const string Fertilizer = "FERTILIZER";
    public const string FestivePopper = "FESTIVE_POPPER";
    public const string FishingRod = "FISHING_ROD";
    public const string ForgottenSoul = "FORGOTTEN_SOUL";
    public const string GalacticDust = "GALACTIC_DUST";
    public const string GamePiece = "GAME_PIECE";
    public const string IntimidatingHelmet = "INTIMIDATING_HELMET";
    public const string IronClub = "IRON_CLUB";
    public const string IvoryTile = "IVORY_TILE";
    public const string JossPaper = "JOSS_PAPER";
    public const string Kusarigama = "KUSARIGAMA";
    public const string LeafyPoultice = "LEAFY_POULTICE";
    public const string LostWisp = "LOST_WISP";
    public const string Metronome = "METRONOME";
    public const string MightyWings = "MIGHTY_WINGS";
    public const string MiniRegent = "MINI_REGENT";
    public const string MrStruggles = "MR_STRUGGLES";
    public const string NeowsTalisman = "NEOWS_TALISMAN";
    public const string ObsidianVice = "OBSIDIAN_VICE";
    public const string PaelsBlood = "PAELS_BLOOD";
    public const string PaelsLegion = "PAELS_LEGION";
    public const string PaelsTears = "PAELS_TEARS";
    public const string ParryingShield = "PARRYING_SHIELD";
    public const string Pendulum = "PENDULUM";
    public const string Permafrost = "PERMAFROST";
    public const string Planisphere = "PLANISPHERE";
    public const string PollinousCore = "POLLINOUS_CORE";
    public const string Pomander = "POMANDER";
    public const string Regalite = "REGALITE";
    public const string RingOfTheDrake = "RING_OF_THE_DRAKE";
    public const string RippleBasin = "RIPPLE_BASIN";
    public const string Sai = "SAI";
    public const string SandCastle = "SAND_CASTLE";
    public const string ScreamingFlagon = "SCREAMING_FLAGON";
    public const string SealOfGold = "SEAL_OF_GOLD";
    public const string StoneHumidifier = "STONE_HUMIDIFIER";
    public const string Storyteller = "STORYTELLER";
    public const string ToastyMittens = "TOASTY_MITTENS";
    public const string TuningFork = "TUNING_FORK";
    public const string Twine = "TWINE";
    public const string Vambrace = "VAMBRACE";
    public const string WarHammer = "WAR_HAMMER";
    public const string WhiteStar = "WHITE_STAR";
    public const string WhittlingKnife = "WHITTLING_KNIFE";
    public const string YummyCookie = "YUMMY_COOKIE";
    public const string DingyRug = "DINGY_RUG";
    public const string PaelsTooth = "PAELS_TOOTH";
    public const string SpikedGauntlets = "SPIKED_GAUNTLETS";
    public const string Storybook = "STORYBOOK";

    // Group 1 & 2 tracked relics
    public const string AmethystAubergine = "AMETHYST_AUBERGINE";
    public const string BowlerHat = "BOWLER_HAT";
    public const string Brimstone = "BRIMSTONE";
    public const string HelicalDart = "HELICAL_DART";
    public const string RainbowRing = "RAINBOW_RING";
    public const string ReptileTrinket = "REPTILE_TRINKET";
    public const string RuinedHelmet = "RUINED_HELMET";

    // Group 9 tracked relics
    public const string DelicateFrond = "DELICATE_FROND";
    public const string PetrifiedToad = "PETRIFIED_TOAD";
    public const string TinyMailbox = "TINY_MAILBOX";
    public const string PaelsWing = "PAELS_WING";
    public const string LastingCandy = "LASTING_CANDY";
    public const string Driftwood = "DRIFTWOOD";
    public const string PaelsEyeEntry = "PAELS_EYE";
    public const string Thumbscrew = "THUMBSCREW";
    public const string RoyalPoison = "ROYAL_POISON";

    // Group 3 tracked relics
    public const string StrikeDummy = "STRIKE_DUMMY";
    public const string FakeStrikeDummy = "FAKE_STRIKE_DUMMY";
    public const string MiniatureCannon = "MINIATURE_CANNON";
    public const string MysticLighter = "MYSTIC_LIGHTER";
    public const string UndyingSigil = "UNDYING_SIGIL";
    public const string VitruvianMinion = "VITRUVIAN_MINION";
    public const string PaperKrane = "PAPER_KRANE";
    public const string PaperPhrog = "PAPER_PHROG";

    // Group 4 tracked relics
    public const string BoomingConch = "BOOMING_CONCH";
    public const string Fiddle = "FIDDLE";
    public const string SturdyClamp = "STURDY_CLAMP";
    public const string LunarPastry = "LUNAR_PASTRY";
    public const string BoundPhylactery = "BOUND_PHYLACTERY";
    public const string PhylacteryUnbound = "PHYLACTERY_UNBOUND";
    public const string PaelsFlesh = "PAELS_FLESH";
    public const string PumpkinCandle = "PUMPKIN_CANDLE";

    // Group 5 tracked relics
    public const string Bookmark = "BOOKMARK";
    public const string BrilliantScarf = "BRILLIANT_SCARF";
    public const string JeweledMask = "JEWELED_MASK";
    public const string ThrowingAxe = "THROWING_AXE";

    // Group 6 tracked relics
    public const string MoltenEgg = "MOLTEN_EGG";
    public const string ToxicEgg = "TOXIC_EGG";
    public const string FrozenEgg = "FROZEN_EGG";
    public const string Bellows = "BELLOWS";
    public const string BoneTea = "BONE_TEA";
    public const string RazorTooth = "RAZOR_TOOTH";
    public const string StoneCracker = "STONE_CRACKER";
    public const string LavaLamp = "LAVA_LAMP";

    // Group 7 tracked relics
    public const string FragrantMushroom = "FRAGRANT_MUSHROOM";
    public const string NewLeaf = "NEW_LEAF";
    public const string Claws = "CLAWS";
    public const string BeautifulBracelet = "BEAUTIFUL_BRACELET";
    public const string ElectricShrymp = "ELECTRIC_SHRYMP";
    public const string GnarledHammer = "GNARLED_HAMMER";
    public const string Kifuda = "KIFUDA";
    public const string NutritiousSoup = "NUTRITIOUS_SOUP";
    public const string PaelsClaw = "PAELS_CLAW";
    public const string PaelsGrowth = "PAELS_GROWTH";
    public const string PunchDagger = "PUNCH_DAGGER";
    public const string RoyalStamp = "ROYAL_STAMP";
    public const string TriBoomerang = "TRI_BOOMERANG";
    public const string EmptyCage = "EMPTY_CAGE";
    public const string PrecariousShears = "PRECARIOUS_SHEARS";
    public const string PreciseScissors = "PRECISE_SCISSORS";
    public const string PreservedFog = "PRESERVED_FOG";
    public const string BiiigHug = "BIIIG_HUG";
    public const string ArcaneScroll = "ARCANE_SCROLL";
    public const string DollysMirror = "DOLLYS_MIRROR";
    public const string HeftyTablet = "HEFTY_TABLET";
    public const string LeadPaperweight = "LEAD_PAPERWEIGHT";
    public const string MassiveScroll = "MASSIVE_SCROLL";
    public const string ScrollBoxes = "SCROLL_BOXES";
    public const string SeaGlass = "SEA_GLASS";

    // Group 8 tracked relics
    public const string BingBong = "BING_BONG";
    public const string BurningSticks = "BURNING_STICKS";
    public const string MusicBox = "MUSIC_BOX";
    public const string HistoryCourse = "HISTORY_COURSE";
    public const string PowerCell = "POWER_CELL";
    public const string FresnelLens = "FRESNEL_LENS";
    public const string Glitter = "GLITTER";
    public const string WingCharm = "WING_CHARM";
    public const string UnsettlingLamp = "UNSETTLING_LAMP";

    // Final mixed trade-off relics
    public const string ConductorsBaton = "CONDUCTORS_BATON";
    public const string LordsParasol = "LORDS_PARASOL";
    public const string MiniatureTent = "MINIATURE_TENT";
    public const string SilverCrucible = "SILVER_CRUCIBLE";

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

            // Additional healing, Max HP & damage
            [BathRobes] = new(BathRobes, RelicStatKind.SingleInt, "HP healed: "),
            [BathTowel] = new(BathTowel, RelicStatKind.SingleInt, "HP healed: "),
            [BookOfFiveRings] = new(BookOfFiveRings, RelicStatKind.SingleInt, "HP healed: "),
            [BookRepairKnife] = new(BookRepairKnife, RelicStatKind.SingleInt, "HP healed: "),
            [DemonTongue] = new(DemonTongue, RelicStatKind.SingleInt, "HP healed: "),
            [Planisphere] = new(Planisphere, RelicStatKind.SingleInt, "HP healed: "),
            [ChosenCheese] = new(ChosenCheese, RelicStatKind.SingleInt, "Max HP gained: "),
            [DragonFruit] = new(DragonFruit, RelicStatKind.SingleInt, "Max HP gained: "),
            [StoneHumidifier] = new(StoneHumidifier, RelicStatKind.SingleInt, "Max HP gained: "),
            [BeatingRemnant] = new(BeatingRemnant, RelicStatKind.CombatExtendedInt, "Damage prevented: "),
            [FestivePopper] = new(FestivePopper, RelicStatKind.CombatExtendedInt, "Damage dealt: "),
            [ForgottenSoul] = new(ForgottenSoul, RelicStatKind.CombatExtendedInt, "Damage dealt: "),
            [Kusarigama] = new(Kusarigama, RelicStatKind.CombatExtendedInt, "Damage dealt: "),
            [LostWisp] = new(LostWisp, RelicStatKind.CombatExtendedInt, "Damage dealt: "),
            [Metronome] = new(Metronome, RelicStatKind.CombatExtendedInt, "Damage dealt: "),
            [MrStruggles] = new(MrStruggles, RelicStatKind.CombatExtendedInt, "Damage dealt: "),
            [ObsidianVice] = new(ObsidianVice, RelicStatKind.CombatExtendedInt, "Damage dealt: "),
            [ParryingShield] = new(ParryingShield, RelicStatKind.CombatExtendedInt, "Damage dealt: "),
            [ScreamingFlagon] = new(ScreamingFlagon, RelicStatKind.CombatExtendedInt, "Damage dealt: "),

            // Additional block & energy
            [BoneFlute] = new(BoneFlute, RelicStatKind.CombatExtendedInt, "Block gained: "),
            [DaughterOfTheWind] = new(DaughterOfTheWind, RelicStatKind.CombatExtendedInt, "Block gained: "),
            [GalacticDust] = new(GalacticDust, RelicStatKind.CombatExtendedInt, "Block gained: "),
            [IntimidatingHelmet] = new(IntimidatingHelmet, RelicStatKind.CombatExtendedInt, "Block gained: "),
            [PaelsLegion] = new(PaelsLegion, RelicStatKind.CombatExtendedInt, "Block gained: "),
            [Permafrost] = new(Permafrost, RelicStatKind.CombatExtendedInt, "Block gained: "),
            [Regalite] = new(Regalite, RelicStatKind.CombatExtendedInt, "Block gained: "),
            [RippleBasin] = new(RippleBasin, RelicStatKind.CombatExtendedInt, "Block gained: "),
            [Sai] = new(Sai, RelicStatKind.CombatExtendedInt, "Block gained: "),
            [TuningFork] = new(TuningFork, RelicStatKind.CombatExtendedInt, "Block gained: "),
            [Twine] = new(Twine, RelicStatKind.CombatExtendedInt, "Block gained: "),
            [Vambrace] = new(Vambrace, RelicStatKind.CombatExtendedInt, "Block gained: "),
            [IvoryTile] = new(IvoryTile, RelicStatKind.CombatExtendedInt, "Energy gained: "),
            [PaelsTears] = new(PaelsTears, RelicStatKind.CombatExtendedInt, "Energy gained: "),
            [SealOfGold] = new(SealOfGold, RelicStatKind.SealOfGold, ""),

            // Additional draw, powers, rewards & cards
            [GamePiece] = new(GamePiece, RelicStatKind.CombatExtendedInt, "Cards drawn: "),
            [IronClub] = new(IronClub, RelicStatKind.CombatExtendedInt, "Cards drawn: "),
            [JossPaper] = new(JossPaper, RelicStatKind.CombatExtendedInt, "Cards drawn: "),
            [PaelsBlood] = new(PaelsBlood, RelicStatKind.CombatExtendedInt, "Cards drawn: "),
            [Pendulum] = new(Pendulum, RelicStatKind.CombatExtendedInt, "Cards drawn: "),
            [PollinousCore] = new(PollinousCore, RelicStatKind.CombatExtendedInt, "Cards drawn: "),
            [RingOfTheDrake] = new(RingOfTheDrake, RelicStatKind.CombatExtendedInt, "Cards drawn: "),
            [Fertilizer] = new(Fertilizer, RelicStatKind.CombatExtendedInt, "Strength gained: "),
            [MightyWings] = new(MightyWings, RelicStatKind.CombatExtendedInt, "Strength gained: "),
            [MiniRegent] = new(MiniRegent, RelicStatKind.CombatExtendedInt, "Strength gained: "),
            [ToastyMittens] = new(ToastyMittens, RelicStatKind.CombatExtendedInt, "Strength gained: "),
            [Storyteller] = new(Storyteller, RelicStatKind.CombatExtendedInt, "Aim gained: "),
            [WhittlingKnife] = new(WhittlingKnife, RelicStatKind.CombatExtendedInt, "Aim gained: "),
            [WhiteStar] = new(WhiteStar, RelicStatKind.SingleInt, "Extra card rewards: "),
            [LeafyPoultice] = new(LeafyPoultice, RelicStatKind.CardList, "Cards obtained: "),
            [FishingRod] = new(FishingRod, RelicStatKind.CardList, "Cards upgraded: "),
            [NeowsTalisman] = new(NeowsTalisman, RelicStatKind.CardList, "Cards upgraded: "),
            [Pomander] = new(Pomander, RelicStatKind.CardList, "Cards upgraded: "),
            [SandCastle] = new(SandCastle, RelicStatKind.CardList, "Cards upgraded: "),
            [WarHammer] = new(WarHammer, RelicStatKind.CardList, "Cards upgraded: "),
            [YummyCookie] = new(YummyCookie, RelicStatKind.CardList, "Cards upgraded: "),
            [DingyRug] = new(DingyRug, RelicStatKind.SingleInt, "Colorless cards generated: "),
            [PaelsTooth] = new(PaelsTooth, RelicStatKind.CardList, "Cards upgraded: "),
            [SpikedGauntlets] = new(SpikedGauntlets, RelicStatKind.TurnExtendedInt, "Energy lost: "),
            [Storybook] = new(Storybook, RelicStatKind.SingleInt, "Max HP lost: "),

            // Group 1 & 2
            [AmethystAubergine] = new(AmethystAubergine, RelicStatKind.SingleInt, "Gold earned: "),
            [BowlerHat] = new(BowlerHat, RelicStatKind.SingleInt, "Gold earned: "),
            [Brimstone] = new(Brimstone, RelicStatKind.CombatExtendedInt, "Strength gained: "),
            [HelicalDart] = new(HelicalDart, RelicStatKind.CombatExtendedInt, "Dexterity gained: "),
            [RainbowRing] = new(RainbowRing, RelicStatKind.CombatExtendedInt, "Strength/Dexterity gained: "),
            [ReptileTrinket] = new(ReptileTrinket, RelicStatKind.CombatExtendedInt, "Strength gained: "),
            [RuinedHelmet] = new(RuinedHelmet, RelicStatKind.CombatExtendedInt, "Strength gained: "),

            // Group 9
            [DelicateFrond] = new(DelicateFrond, RelicStatKind.SingleInt, "Potions generated: "),
            [PetrifiedToad] = new(PetrifiedToad, RelicStatKind.SingleInt, "Potion-Shaped Rocks generated: "),
            [TinyMailbox] = new(TinyMailbox, RelicStatKind.SingleInt, "Potions generated: "),
            [PaelsWing] = new(PaelsWing, RelicStatKind.SingleInt, "Relics generated: "),
            [LastingCandy] = new(LastingCandy, RelicStatKind.SingleInt, "Extra cards generated: "),
            [Driftwood] = new(Driftwood, RelicStatKind.SingleInt, "Times rerolled: "),
            [PaelsEyeEntry] = new(PaelsEyeEntry, RelicStatKind.PaelsEye, ""),
            [Thumbscrew] = new(Thumbscrew, RelicStatKind.CombatOnlyInt, "Extra hits generated: "),
            [RoyalPoison] = new(RoyalPoison, RelicStatKind.SingleInt, "HP lost: "),

            // Group 3
            [StrikeDummy] = new(StrikeDummy, RelicStatKind.CombatExtendedInt, "Damage added: "),
            [FakeStrikeDummy] = new(FakeStrikeDummy, RelicStatKind.CombatExtendedInt, "Damage added: "),
            [MiniatureCannon] = new(MiniatureCannon, RelicStatKind.CombatExtendedInt, "Damage added: "),
            [MysticLighter] = new(MysticLighter, RelicStatKind.CombatExtendedInt, "Damage added: "),
            [UndyingSigil] = new(UndyingSigil, RelicStatKind.CombatExtendedInt, "Damage prevented: "),
            [VitruvianMinion] = new(VitruvianMinion, RelicStatKind.VitruvianMinion, ""),
            [PaperKrane] = new(PaperKrane, RelicStatKind.CombatExtendedInt, "Damage prevented: "),
            [PaperPhrog] = new(PaperPhrog, RelicStatKind.CombatExtendedInt, "Damage added: "),

            // Group 4
            [BoomingConch] = new(BoomingConch, RelicStatKind.BoomingConch, ""),
            [Fiddle] = new(Fiddle, RelicStatKind.CombatExtendedInt, "Cards drawn: "),
            [SturdyClamp] = new(SturdyClamp, RelicStatKind.CombatExtendedInt, "Block retained: "),
            [LunarPastry] = new(LunarPastry, RelicStatKind.CombatExtendedInt, "Stars gained: "),
            [BoundPhylactery] = new(BoundPhylactery, RelicStatKind.CombatExtendedInt, "Osty HP summoned: "),
            [PhylacteryUnbound] = new(PhylacteryUnbound, RelicStatKind.CombatExtendedInt, "Osty HP summoned: ", BoundPhylactery),
            [PaelsFlesh] = new(PaelsFlesh, RelicStatKind.CombatExtendedInt, "Energy gained: "),
            [PumpkinCandle] = new(PumpkinCandle, RelicStatKind.CombatExtendedInt, "Energy gained: "),

            // Group 5
            [Bookmark] = new(Bookmark, RelicStatKind.CombatExtendedInt, "Energy discounted: "),
            [BrilliantScarf] = new(BrilliantScarf, RelicStatKind.MummifiedHand, "Energy discounted: "),
            [JeweledMask] = new(JeweledMask, RelicStatKind.MummifiedHand, "Energy discounted: "),
            [ThrowingAxe] = new(ThrowingAxe, RelicStatKind.SingleInt, "Cards replayed: "),

            // Group 6
            [MoltenEgg] = new(MoltenEgg, RelicStatKind.SingleInt, "Cards upgraded: "),
            [ToxicEgg] = new(ToxicEgg, RelicStatKind.SingleInt, "Cards upgraded: "),
            [FrozenEgg] = new(FrozenEgg, RelicStatKind.SingleInt, "Cards upgraded: "),
            [Bellows] = new(Bellows, RelicStatKind.CombatOnlyInt, "Cards upgraded: "),
            [BoneTea] = new(BoneTea, RelicStatKind.SingleInt, "Cards upgraded: "),
            [RazorTooth] = new(RazorTooth, RelicStatKind.CombatExtendedInt, "Cards upgraded: "),
            [StoneCracker] = new(StoneCracker, RelicStatKind.CombatOnlyInt, "Cards upgraded: "),
            [LavaLamp] = new(LavaLamp, RelicStatKind.SingleInt, "Cards upgraded: "),

            // Group 7
            [FragrantMushroom] = new(FragrantMushroom, RelicStatKind.CardList, "Cards upgraded: "),
            [NewLeaf] = new(NewLeaf, RelicStatKind.CardList, "Cards obtained: "),
            [Claws] = new(Claws, RelicStatKind.CardList, "Cards transformed: "),
            [BeautifulBracelet] = new(BeautifulBracelet, RelicStatKind.CardList, "Cards enchanted: "),
            [ElectricShrymp] = new(ElectricShrymp, RelicStatKind.CardList, "Cards enchanted: "),
            [GnarledHammer] = new(GnarledHammer, RelicStatKind.CardList, "Cards enchanted: "),
            [Kifuda] = new(Kifuda, RelicStatKind.CardList, "Cards enchanted: "),
            [NutritiousSoup] = new(NutritiousSoup, RelicStatKind.CardList, "Cards enchanted: "),
            [PaelsClaw] = new(PaelsClaw, RelicStatKind.CardList, "Cards enchanted: "),
            [PaelsGrowth] = new(PaelsGrowth, RelicStatKind.CardList, "Cards enchanted: "),
            [PunchDagger] = new(PunchDagger, RelicStatKind.CardList, "Cards enchanted: "),
            [RoyalStamp] = new(RoyalStamp, RelicStatKind.CardList, "Cards enchanted: "),
            [TriBoomerang] = new(TriBoomerang, RelicStatKind.CardList, "Cards enchanted: "),
            [EmptyCage] = new(EmptyCage, RelicStatKind.CardList, "Cards removed: "),
            [PrecariousShears] = new(PrecariousShears, RelicStatKind.CardList, "Cards removed: "),
            [PreciseScissors] = new(PreciseScissors, RelicStatKind.CardList, "Cards removed: "),
            [PreservedFog] = new(PreservedFog, RelicStatKind.CardList, "Cards removed: "),
            [BiiigHug] = new(BiiigHug, RelicStatKind.BiiigHug, ""),
            [ArcaneScroll] = new(ArcaneScroll, RelicStatKind.CardList, "Cards obtained: "),
            [DollysMirror] = new(DollysMirror, RelicStatKind.CardList, "Card copied: "),
            [HeftyTablet] = new(HeftyTablet, RelicStatKind.CardList, "Cards obtained: "),
            [LeadPaperweight] = new(LeadPaperweight, RelicStatKind.CardList, "Cards obtained: "),
            [MassiveScroll] = new(MassiveScroll, RelicStatKind.CardList, "Cards obtained: "),
            [ScrollBoxes] = new(ScrollBoxes, RelicStatKind.CardList, "Cards obtained: "),
            [SeaGlass] = new(SeaGlass, RelicStatKind.CardList, "Cards obtained: "),

            // Group 8
            [BingBong] = new(BingBong, RelicStatKind.SingleInt, "Cards copied: "),
            [BurningSticks] = new(BurningSticks, RelicStatKind.SingleInt, "Skills generated: "),
            [MusicBox] = new(MusicBox, RelicStatKind.CombatExtendedInt, "Attacks generated: "),
            [HistoryCourse] = new(HistoryCourse, RelicStatKind.CombatExtendedInt, "Attacks replayed: "),
            [PowerCell] = new(PowerCell, RelicStatKind.CombatOnlyInt, "Cards fetched: "),
            [FresnelLens] = new(FresnelLens, RelicStatKind.SingleInt, "Cards enchanted: "),
            [Glitter] = new(Glitter, RelicStatKind.SingleInt, "Cards enchanted: "),
            [WingCharm] = new(WingCharm, RelicStatKind.SingleInt, "Cards enchanted: "),
            [UnsettlingLamp] = new(UnsettlingLamp, RelicStatKind.CombatOnlyInt, "Debuffs doubled: "),

            // Final mixed trade-off relics
            [ConductorsBaton] = new(ConductorsBaton, RelicStatKind.CombatExtendedInt, "Damage prevented: "),
            [LordsParasol] = new(LordsParasol, RelicStatKind.SingleInt, "Gold value obtained: "),
            [MiniatureTent] = new(MiniatureTent, RelicStatKind.SingleInt, "Extra Rest Site actions: "),
            [SilverCrucible] = new(SilverCrucible, RelicStatKind.CardList, "Cards upgraded: "),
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
