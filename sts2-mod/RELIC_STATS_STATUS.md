# STS2 Relic Stats Implementation Status

Tracked against Slay the Spire 2 `v0.114.0` (`ModelDb.AllRelics`, excluding `DEPRECATED_RELIC`).

Regenerate after game updates or adding relic trackers:

```sh
make relic-stats-status
# or directly:
./scripts/update-relic-stats-status.py
```

States:
- ✅ implemented: Auto-detected from `sts2-mod/SlayTheRelicsExporter/src/RelicStats/Relics/*.cs`.
- ⬜ not implemented: Not yet tracked by a relic stat implementation.
- 🚫 rejected: Intentionally skipped/excluded. Changing the status cell to `rejected` or `🚫 rejected` (and adding any `Notes`) is preserved across script runs.

## Summary

| Status | Count | Share |
| --- | ---: | ---: |
| ✅ implemented | 213 | 67.6% |
| ⬜ not implemented | 0 | 0.0% |
| 🚫 rejected | 102 | 32.4% |
| **Total** | **315** | **100.0%** |

## By Rarity

| Rarity | Implemented | Not implemented | Rejected | Total |
| --- | ---: | ---: | ---: | ---: |
| Starter | 7 | 0 | 5 | 12 |
| Common | 18 | 0 | 13 | 31 |
| Uncommon | 33 | 0 | 9 | 42 |
| Rare | 46 | 0 | 7 | 53 |
| Shop | 21 | 0 | 10 | 31 |
| Event | 29 | 0 | 14 | 43 |
| Ancient | 59 | 0 | 43 | 102 |
| None | 0 | 0 | 1 | 1 |

## All Relics

| Relic | ID | Rarity | Pool | Status | Tracker | Notes |
| --- | --- | --- | --- | --- | --- | --- |
| Akabeko | `AKABEKO` | Uncommon | Shared | 🚫 rejected | — | Static combat-start Vigor |
| Alchemical Coffer | `ALCHEMICAL_COFFER` | Ancient | Event | 🚫 rejected | — | Fixed potion slots and random potions on pickup |
| Amethyst Aubergine | `AMETHYST_AUBERGINE` | Common | Shared | ✅ implemented | [AmethystAubergineStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/AmethystAubergineStat.cs) |  |
| Anchor | `ANCHOR` | Common | Shared | 🚫 rejected | — | Static combat-start Block |
| Anchor??? | `FAKE_ANCHOR` | Event | Event | 🚫 rejected | — | Static combat-start Block |
| Arcane Scroll | `ARCANE_SCROLL` | Ancient | Event | ✅ implemented | [ArcaneScrollStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/ArcaneScrollStat.cs) |  |
| Archaic Tooth | `ARCHAIC_TOOTH` | Ancient | Event | 🚫 rejected | — | Self-describing vanilla tooltip |
| Art of War | `ART_OF_WAR` | Rare | Shared | ✅ implemented | [ArtOfWarStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/ArtOfWarStat.cs) |  |
| Astrolabe | `ASTROLABE` | Ancient | Event | ✅ implemented | [AstrolabeStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/AstrolabeStat.cs) |  |
| Bag of Marbles | `BAG_OF_MARBLES` | Common | Shared | 🚫 rejected | — | Static combat-start Vulnerable |
| Bag of Preparation | `BAG_OF_PREPARATION` | Common | Shared | ✅ implemented | [BagOfPreparationStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/BagOfPreparationStat.cs) |  |
| Bath Robes | `BATH_ROBES` | Event | Event | ✅ implemented | [BathRobesStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/BathRobesStat.cs) |  |
| Bath Towel | `BATH_TOWEL` | Event | Event | ✅ implemented | [BathTowelStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/BathTowelStat.cs) |  |
| Beating Remnant | `BEATING_REMNANT` | Rare | Shared | ✅ implemented | [BeatingRemnantStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/BeatingRemnantStat.cs) |  |
| Beautiful Bracelet | `BEAUTIFUL_BRACELET` | Ancient | Event | ✅ implemented | [BeautifulBraceletStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/BeautifulBraceletStat.cs) |  |
| Bellows | `BELLOWS` | Rare | Shared | ✅ implemented | [BellowsStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/BellowsStat.cs) |  |
| Belt Buckle | `BELT_BUCKLE` | Shop | Shared | 🚫 rejected | — | Conditional toggle Dexterity buff |
| Big Hat | `BIG_HAT` | Rare | Necrobinder | 🚫 rejected | — | Static combat-start Ethereal cards |
| Big Mushroom | `BIG_MUSHROOM` | Event | Event | 🚫 rejected | — | Flat Max HP on pickup and static turn-1 draw penalty |
| Biiig Hug | `BIIIG_HUG` | Ancient | Event | ✅ implemented | [BiiigHugStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/BiiigHugStat.cs) |  |
| Bing Bong | `BING_BONG` | Event | Event | ✅ implemented | [BingBongStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/BingBongStat.cs) |  |
| Bizarre Lamp | `BIZARRE_LAMP` | Shop | Fool | 🚫 rejected | — | Static combat-start Joy and Sadness |
| Black Blood | `BLACK_BLOOD` | Starter | Event | ✅ implemented | [BlackBloodStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/BlackBloodStat.cs) |  |
| Black Star | `BLACK_STAR` | Ancient | Event | ✅ implemented | [BlackStarStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/BlackStarStat.cs) |  |
| Blessed Antler | `BLESSED_ANTLER` | Ancient | Event | 🚫 rejected | — | Flat +1 Energy per turn and static combat-start Dazed |
| Blood Vial | `BLOOD_VIAL` | Common | Shared | ✅ implemented | [BloodVialStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/BloodVialStat.cs) |  |
| Blood Vial??? | `FAKE_BLOOD_VIAL` | Event | Event | ✅ implemented | [FakeBloodVialStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/FakeBloodVialStat.cs) |  |
| Blood-Soaked Rose | `BLOOD_SOAKED_ROSE` | Ancient | Event | 🚫 rejected | — | Flat +1 Energy per turn and fixed Curse on pickup |
| Bone Flute | `BONE_FLUTE` | Common | Necrobinder | ✅ implemented | [BoneFluteStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/BoneFluteStat.cs) |  |
| Bone Tea | `BONE_TEA` | Event | Event | ✅ implemented | [BoneTeaStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/BoneTeaStat.cs) |  |
| Book of Five Rings | `BOOK_OF_FIVE_RINGS` | Common | Shared | ✅ implemented | [BookOfFiveRingsStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/BookOfFiveRingsStat.cs) |  |
| Book Repair Knife | `BOOK_REPAIR_KNIFE` | Uncommon | Necrobinder | ✅ implemented | [BookRepairKnifeStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/BookRepairKnifeStat.cs) |  |
| Bookmark | `BOOKMARK` | Rare | Necrobinder | ✅ implemented | [BookmarkStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/BookmarkStat.cs) |  |
| Booming Conch | `BOOMING_CONCH` | Ancient | Event | ✅ implemented | [BoomingConchStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/BoomingConchStat.cs) |  |
| Bound Phylactery | `BOUND_PHYLACTERY` | Starter | Necrobinder | ✅ implemented | [BoundPhylacteryStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/BoundPhylacteryStat.cs) |  |
| Bowler Hat | `BOWLER_HAT` | Uncommon | Shared | ✅ implemented | [BowlerHatStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/BowlerHatStat.cs) |  |
| Bread | `BREAD` | Shop | Shared | 🚫 rejected | — | Mixed energy trade-off across turns |
| Brilliant Scarf | `BRILLIANT_SCARF` | Ancient | Event | ✅ implemented | [BrilliantScarfStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/BrilliantScarfStat.cs) |  |
| Brimstone | `BRIMSTONE` | Shop | Ironclad | ✅ implemented | [BrimstoneStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/BrimstoneStat.cs) |  |
| Bronze Scales | `BRONZE_SCALES` | Common | Shared | ✅ implemented | [BronzeScalesStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/BronzeScalesStat.cs) |  |
| Burning Blood | `BURNING_BLOOD` | Starter | Ironclad | ✅ implemented | [BurningBloodStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/BurningBloodStat.cs) |  |
| Burning Sticks | `BURNING_STICKS` | Shop | Shared | ✅ implemented | [BurningSticksStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/BurningSticksStat.cs) |  |
| Byrdine | `BYRDINE` | Event | Event | 🚫 rejected | — | Fixed transform and pet on pickup |
| Byrdpip | `BYRDPIP` | Event | Event | 🚫 rejected | — | Fixed card and pet on pickup |
| Calling Bell | `CALLING_BELL` | Ancient | Event | 🚫 rejected | — | Fixed Curse and random relics on pickup |
| Candelabra | `CANDELABRA` | Uncommon | Shared | 🚫 rejected | — | Static turn-2 Energy |
| Captain's Wheel | `CAPTAINS_WHEEL` | Rare | Shared | 🚫 rejected | — | Static turn-3 Block |
| Cauldron | `CAULDRON` | Shop | Shared | ✅ implemented | [CauldronStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/CauldronStat.cs) |  |
| Centennial Puzzle | `CENTENNIAL_PUZZLE` | Common | Shared | ✅ implemented | [CentennialPuzzleStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/CentennialPuzzleStat.cs) |  |
| Chandelier | `CHANDELIER` | Rare | Shared | 🚫 rejected | — | Static turn-3 Energy |
| Charon's Ashes | `CHARONS_ASHES` | Rare | Ironclad | ✅ implemented | [CharonsAshesStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/CharonsAshesStat.cs) |  |
| Chemical X | `CHEMICAL_X` | Shop | Shared | ✅ implemented | [ChemicalXStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/ChemicalXStat.cs) |  |
| Choices Paradox | `CHOICES_PARADOX` | Ancient | Event | 🚫 rejected | — | Static combat-start card choice |
| Circlet | `CIRCLET` | None | Fallback | 🚫 rejected | — | No gameplay effect |
| Claws | `CLAWS` | Ancient | Event | ✅ implemented | [ClawsStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/ClawsStat.cs) |  |
| Cloak Clasp | `CLOAK_CLASP` | Rare | Shared | ✅ implemented | [CloakClaspStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/CloakClaspStat.cs) |  |
| Conductor's Baton | `CONDUCTORS_BATON` | Rare | Fool | ✅ implemented | [ConductorsBatonStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/ConductorsBatonStat.cs) |  |
| Cracked Core | `CRACKED_CORE` | Starter | Defect | 🚫 rejected | — | Static combat-start Lightning |
| Crossbow | `CROSSBOW` | Ancient | Event | 🚫 rejected | — | Static per-turn free Attack generation |
| Cursed Pearl | `CURSED_PEARL` | Ancient | Event | 🚫 rejected | — | Flat Gold on pickup |
| Darkstone Periapt | `DARKSTONE_PERIAPT` | Event | Event | ✅ implemented | [DarkstonePeriaptStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/DarkstonePeriaptStat.cs) |  |
| Data Disk | `DATA_DISK` | Common | Defect | 🚫 rejected | — | Static combat-start Focus |
| Daughter of the Wind | `DAUGHTER_OF_THE_WIND` | Event | Event | ✅ implemented | [DaughterOfTheWindStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/DaughterOfTheWindStat.cs) |  |
| Delicate Frond | `DELICATE_FROND` | Ancient | Event | ✅ implemented | [DelicateFrondStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/DelicateFrondStat.cs) |  |
| Demon Tongue | `DEMON_TONGUE` | Rare | Ironclad | ✅ implemented | [DemonTongueStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/DemonTongueStat.cs) |  |
| Diamond Diadem | `DIAMOND_DIADEM` | Ancient | Event | 🚫 rejected | — | Static combat-start Block and turn-2 retention |
| Dingy Rug | `DINGY_RUG` | Shop | Shared | ✅ implemented | [DingyRugStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/DingyRugStat.cs) |  |
| Distinguished Cape | `DISTINGUISHED_CAPE` | Ancient | Event | 🚫 rejected | — | Fixed Curses and Apparitions on pickup |
| Divine Destiny | `DIVINE_DESTINY` | Starter | Event | 🚫 rejected | — | Static combat-start Stars |
| Divine Right | `DIVINE_RIGHT` | Starter | Regent | 🚫 rejected | — | Static combat-start Stars |
| Dolly's Mirror | `DOLLYS_MIRROR` | Shop | Shared | ✅ implemented | [DollysMirrorStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/DollysMirrorStat.cs) |  |
| Dowsing Rod | `DOWSING_ROD` | Ancient | Event | 🚫 rejected | — | Fixed card on pickup |
| Dragon Fruit | `DRAGON_FRUIT` | Shop | Shared | ✅ implemented | [DragonFruitStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/DragonFruitStat.cs) |  |
| Dream Catcher | `DREAM_CATCHER` | Event | Event | ✅ implemented | [DreamCatcherStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/DreamCatcherStat.cs) |  |
| Driftwood | `DRIFTWOOD` | Ancient | Event | ✅ implemented | [DriftwoodStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/DriftwoodStat.cs) |  |
| Dusty Tome | `DUSTY_TOME` | Ancient | Event | 🚫 rejected | — | Self-describing vanilla tooltip |
| Ectoplasm | `ECTOPLASM` | Ancient | Event | ✅ implemented | [EctoplasmStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/EctoplasmStat.cs) |  |
| Electric Shrymp | `ELECTRIC_SHRYMP` | Ancient | Event | ✅ implemented | [ElectricShrympStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/ElectricShrympStat.cs) |  |
| Ember Tea | `EMBER_TEA` | Event | Event | 🚫 rejected | — | Static combat-start Strength for N combats |
| Emotion Chip | `EMOTION_CHIP` | Rare | Defect | ✅ implemented | [EmotionChipStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/EmotionChipStat.cs) |  |
| Empty Cage | `EMPTY_CAGE` | Ancient | Event | ✅ implemented | [EmptyCageStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/EmptyCageStat.cs) |  |
| Eternal Feather | `ETERNAL_FEATHER` | Uncommon | Shared | ✅ implemented | [EternalFeatherStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/EternalFeatherStat.cs) |  |
| Exercise Mat | `EXERCISE_MAT` | Common | Fool | 🚫 rejected | — | Static combat-start Stretch |
| Fencing Manual | `FENCING_MANUAL` | Common | Regent | 🚫 rejected | — | Static combat-start Forge |
| Fertilizer | `FERTILIZER` | Rare | Fool | ✅ implemented | [FertilizerStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/FertilizerStat.cs) |  |
| Festive Popper | `FESTIVE_POPPER` | Common | Shared | ✅ implemented | [FestivePopperStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/FestivePopperStat.cs) |  |
| Fiddle | `FIDDLE` | Ancient | Event | ✅ implemented | [FiddleStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/FiddleStat.cs) |  |
| Fishing Rod | `FISHING_ROD` | Ancient | Event | ✅ implemented | [FishingRodStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/FishingRodStat.cs) |  |
| Forgotten Soul | `FORGOTTEN_SOUL` | Event | Event | ✅ implemented | [ForgottenSoulStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/ForgottenSoulStat.cs) |  |
| Fragrant Mushroom | `FRAGRANT_MUSHROOM` | Event | Event | ✅ implemented | [FragrantMushroomStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/FragrantMushroomStat.cs) |  |
| Fresnel Lens | `FRESNEL_LENS` | Event | Shared | ✅ implemented | [FresnelLensStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/FresnelLensStat.cs) |  |
| Frozen Egg | `FROZEN_EGG` | Rare | Shared | ✅ implemented | [FrozenEggStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/FrozenEggStat.cs) |  |
| Funerary Mask | `FUNERARY_MASK` | Uncommon | Necrobinder | 🚫 rejected | — | Static combat-start Souls |
| Fur Coat | `FUR_COAT` | Ancient | Event | 🚫 rejected | — | Fixed 1 HP enemy reduction for 8 combats |
| Galactic Dust | `GALACTIC_DUST` | Uncommon | Regent | ✅ implemented | [GalacticDustStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/GalacticDustStat.cs) |  |
| Gambling Chip | `GAMBLING_CHIP` | Rare | Shared | ✅ implemented | [GamblingChipStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/GamblingChipStat.cs) |  |
| Game Piece | `GAME_PIECE` | Rare | Shared | ✅ implemented | [GamePieceStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/GamePieceStat.cs) |  |
| Ghost Seed | `GHOST_SEED` | Shop | Shared | 🚫 rejected | — | Static Ethereal keyword on Strikes and Defends |
| Girya | `GIRYA` | Rare | Shared | ✅ implemented | [GiryaStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/GiryaStat.cs) |  |
| Glass Eye | `GLASS_EYE` | Ancient | Event | 🚫 rejected | — | Fixed card reward bundle on pickup |
| Glitter | `GLITTER` | Ancient | Event | ✅ implemented | [GlitterStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/GlitterStat.cs) |  |
| Gnarled Hammer | `GNARLED_HAMMER` | Shop | Shared | ✅ implemented | [GnarledHammerStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/GnarledHammerStat.cs) |  |
| Gold-Plated Cables | `GOLD_PLATED_CABLES` | Uncommon | Defect | ✅ implemented | [GoldPlatedCablesStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/GoldPlatedCablesStat.cs) |  |
| Golden Compass | `GOLDEN_COMPASS` | Ancient | Event | 🚫 rejected | — | Replaces Act 2 map layout |
| Golden Pearl | `GOLDEN_PEARL` | Ancient | Event | 🚫 rejected | — | Flat Gold on pickup |
| Gorget | `GORGET` | Common | Shared | 🚫 rejected | — | Static combat-start Plating |
| Gremlin Horn | `GREMLIN_HORN` | Uncommon | Shared | ✅ implemented | [GremlinHornStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/GremlinHornStat.cs) |  |
| Hand Drill | `HAND_DRILL` | Event | Event | ✅ implemented | [HandDrillStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/HandDrillStat.cs) |  |
| Happy Flower | `HAPPY_FLOWER` | Common | Shared | ✅ implemented | [HappyFlowerStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/HappyFlowerStat.cs) |  |
| Happy Flower??? | `FAKE_HAPPY_FLOWER` | Event | Event | ✅ implemented | [FakeHappyFlowerStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/FakeHappyFlowerStat.cs) |  |
| Hefty Tablet | `HEFTY_TABLET` | Ancient | Event | ✅ implemented | [HeftyTabletStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/HeftyTabletStat.cs) |  |
| Helical Dart | `HELICAL_DART` | Rare | Silent | ✅ implemented | [HelicalDartStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/HelicalDartStat.cs) |  |
| History Course | `HISTORY_COURSE` | Event | Event | ✅ implemented | [HistoryCourseStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/HistoryCourseStat.cs) |  |
| Horn Cleat | `HORN_CLEAT` | Uncommon | Shared | 🚫 rejected | — | Static turn-2 Block |
| Ice Cream | `ICE_CREAM` | Rare | Shared | ✅ implemented | [IceCreamStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/IceCreamStat.cs) |  |
| Infused Core | `INFUSED_CORE` | Starter | Event | 🚫 rejected | — | Static combat-start Lightning orbs and damage bonus |
| Intimidating Helmet | `INTIMIDATING_HELMET` | Rare | Shared | ✅ implemented | [IntimidatingHelmetStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/IntimidatingHelmetStat.cs) |  |
| Iron Club | `IRON_CLUB` | Ancient | Event | ✅ implemented | [IronClubStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/IronClubStat.cs) |  |
| Ivory Tile | `IVORY_TILE` | Rare | Necrobinder | ✅ implemented | [IvoryTileStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/IvoryTileStat.cs) |  |
| Jeweled Mask | `JEWELED_MASK` | Ancient | Event | ✅ implemented | [JeweledMaskStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/JeweledMaskStat.cs) |  |
| Jewelry Box | `JEWELRY_BOX` | Ancient | Event | 🚫 rejected | — | Fixed card on pickup |
| Joss Paper | `JOSS_PAPER` | Uncommon | Shared | ✅ implemented | [JossPaperStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/JossPaperStat.cs) |  |
| Juzu Bracelet | `JUZU_BRACELET` | Common | Shared | ✅ implemented | [JuzuBraceletStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/JuzuBraceletStat.cs) |  |
| Kaleidoscope | `KALEIDOSCOPE` | Ancient | Event | 🚫 rejected | — | Fixed card reward bundle on pickup |
| Kifuda | `KIFUDA` | Shop | Shared | ✅ implemented | [KifudaStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/KifudaStat.cs) |  |
| Kunai | `KUNAI` | Rare | Shared | ✅ implemented | [KunaiStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/KunaiStat.cs) |  |
| Kusarigama | `KUSARIGAMA` | Uncommon | Shared | ✅ implemented | [KusarigamaStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/KusarigamaStat.cs) |  |
| Lantern | `LANTERN` | Common | Shared | 🚫 rejected | — | Static combat-start Energy |
| Large Capsule | `LARGE_CAPSULE` | Ancient | Event | 🚫 rejected | — | Fixed relic and card bundle on pickup |
| Lasting Candy | `LASTING_CANDY` | Uncommon | Event | ✅ implemented | [LastingCandyStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/LastingCandyStat.cs) |  |
| Lava Lamp | `LAVA_LAMP` | Shop | Shared | ✅ implemented | [LavaLampStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/LavaLampStat.cs) |  |
| Lava Rock | `LAVA_ROCK` | Ancient | Event | 🚫 rejected | — | Fixed Act 1 Boss relic drop |
| Lead Paperweight | `LEAD_PAPERWEIGHT` | Ancient | Event | ✅ implemented | [LeadPaperweightStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/LeadPaperweightStat.cs) |  |
| Leafy Poultice | `LEAFY_POULTICE` | Ancient | Event | ✅ implemented | [LeafyPoulticeStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/LeafyPoulticeStat.cs) |  |
| Lee's Waffle | `LEES_WAFFLE` | Shop | Shared | ✅ implemented | [LeesWaffleStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/LeesWaffleStat.cs) |  |
| Lee's Waffle??? | `FAKE_LEES_WAFFLE` | Event | Event | ✅ implemented | [FakeLeesWaffleStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/FakeLeesWaffleStat.cs) |  |
| Letter Opener | `LETTER_OPENER` | Uncommon | Shared | ✅ implemented | [LetterOpenerStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/LetterOpenerStat.cs) |  |
| Lizard Tail | `LIZARD_TAIL` | Rare | Shared | ✅ implemented | [LizardTailStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/LizardTailStat.cs) |  |
| Looming Fruit | `LOOMING_FRUIT` | Ancient | Shared | 🚫 rejected | — | Flat Max HP on pickup |
| Lord's Parasol | `LORDS_PARASOL` | Ancient | Event | ✅ implemented | [LordsParasolStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/LordsParasolStat.cs) |  |
| Lost Coffer | `LOST_COFFER` | Ancient | Event | 🚫 rejected | — | Fixed card reward and potion bundle on pickup |
| Lost Wisp | `LOST_WISP` | Event | Event | ✅ implemented | [LostWispStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/LostWispStat.cs) |  |
| Lucky Fysh | `LUCKY_FYSH` | Uncommon | Shared | ✅ implemented | [LuckyFyshStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/LuckyFyshStat.cs) |  |
| Lunar Pastry | `LUNAR_PASTRY` | Rare | Regent | ✅ implemented | [LunarPastryStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/LunarPastryStat.cs) |  |
| Mango | `MANGO` | Rare | Shared | 🚫 rejected | — | Flat Max HP on pickup |
| Mango??? | `FAKE_MANGO` | Event | Event | 🚫 rejected | — | Flat Max HP on pickup |
| Massive Scroll | `MASSIVE_SCROLL` | Ancient | Event | ✅ implemented | [MassiveScrollStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/MassiveScrollStat.cs) |  |
| Maw Bank | `MAW_BANK` | Event | Event | ✅ implemented | [MawBankStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/MawBankStat.cs) |  |
| Meal Ticket | `MEAL_TICKET` | Common | Shared | ✅ implemented | [MealTicketStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/MealTicketStat.cs) |  |
| Meat Cleaver | `MEAT_CLEAVER` | Ancient | Event | 🚫 rejected | — | Enables Cook option at Rest Sites |
| Meat on the Bone | `MEAT_ON_THE_BONE` | Rare | Shared | ✅ implemented | [MeatOnTheBoneStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/MeatOnTheBoneStat.cs) |  |
| Membership Card | `MEMBERSHIP_CARD` | Shop | Shared | ✅ implemented | [MembershipCardStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/MembershipCardStat.cs) |  |
| Mercury Hourglass | `MERCURY_HOURGLASS` | Uncommon | Shared | ✅ implemented | [MercuryHourglassStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/MercuryHourglassStat.cs) |  |
| Metronome | `METRONOME` | Rare | Defect | ✅ implemented | [MetronomeStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/MetronomeStat.cs) |  |
| Mighty Wings | `MIGHTY_WINGS` | Event | Event | ✅ implemented | [MightyWingsStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/MightyWingsStat.cs) |  |
| Mini Regent | `MINI_REGENT` | Rare | Regent | ✅ implemented | [MiniRegentStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/MiniRegentStat.cs) |  |
| Miniature Cannon | `MINIATURE_CANNON` | Uncommon | Shared | ✅ implemented | [MiniatureCannonStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/MiniatureCannonStat.cs) |  |
| Miniature Tent | `MINIATURE_TENT` | Shop | Shared | ✅ implemented | [MiniatureTentStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/MiniatureTentStat.cs) |  |
| Molten Egg | `MOLTEN_EGG` | Rare | Shared | ✅ implemented | [MoltenEggStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/MoltenEggStat.cs) |  |
| Mr. Struggles | `MR_STRUGGLES` | Event | Event | ✅ implemented | [MrStrugglesStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/MrStrugglesStat.cs) |  |
| Mummified Hand | `MUMMIFIED_HAND` | Rare | Shared | ✅ implemented | [MummifiedHandStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/MummifiedHandStat.cs) |  |
| Music Box | `MUSIC_BOX` | Ancient | Event | ✅ implemented | [MusicBoxStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/MusicBoxStat.cs) |  |
| Mystic Lighter | `MYSTIC_LIGHTER` | Shop | Shared | ✅ implemented | [MysticLighterStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/MysticLighterStat.cs) |  |
| Neow's Bones | `NEOWS_BONES` | Ancient | Event | 🚫 rejected | — | Fixed Neow relics and Curses bundle on pickup |
| Neow's Sacrifice | `NEOWS_SACRIFICE` | Ancient | Event | 🚫 rejected | — | Fixed potion and Curse on pickup |
| Neow's Talisman | `NEOWS_TALISMAN` | Ancient | Event | ✅ implemented | [NeowsTalismanStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/NeowsTalismanStat.cs) |  |
| Neow's Torment | `NEOWS_TORMENT` | Ancient | Event | 🚫 rejected | — | Fixed card on pickup |
| New Leaf | `NEW_LEAF` | Ancient | Event | ✅ implemented | [NewLeafStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/NewLeafStat.cs) |  |
| Ninja Scroll | `NINJA_SCROLL` | Shop | Silent | 🚫 rejected | — | Static combat-start Shivs |
| Nunchaku | `NUNCHAKU` | Uncommon | Shared | ✅ implemented | [NunchakuStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/NunchakuStat.cs) |  |
| Nutritious Oyster | `NUTRITIOUS_OYSTER` | Ancient | Event | 🚫 rejected | — | Flat Max HP on pickup |
| Nutritious Soup | `NUTRITIOUS_SOUP` | Ancient | Event | ✅ implemented | [NutritiousSoupStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/NutritiousSoupStat.cs) |  |
| Obsidian Vice | `OBSIDIAN_VICE` | Event | Event | ✅ implemented | [ObsidianViceStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/ObsidianViceStat.cs) |  |
| Ocarina | `OCARINA` | Uncommon | Fool | 🚫 rejected | — | Static combat-start Melody card |
| Oddly Smooth Stone | `ODDLY_SMOOTH_STONE` | Common | Shared | 🚫 rejected | — | Static combat-start Dexterity |
| Old Coin | `OLD_COIN` | Rare | Shared | 🚫 rejected | — | Flat Gold on pickup |
| Orange Dough | `ORANGE_DOUGH` | Rare | Regent | 🚫 rejected | — | Static combat-start Colorless cards |
| Orichalcum | `ORICHALCUM` | Uncommon | Shared | ✅ implemented | [OrichalcumStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/OrichalcumStat.cs) |  |
| Orichalcum??? | `FAKE_ORICHALCUM` | Event | Event | ✅ implemented | [FakeOrichalcumStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/FakeOrichalcumStat.cs) |  |
| Ornamental Fan | `ORNAMENTAL_FAN` | Uncommon | Shared | ✅ implemented | [OrnamentalFanStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/OrnamentalFanStat.cs) |  |
| Orrery | `ORRERY` | Shop | Shared | 🚫 rejected | — | Fixed 5 card rewards on pickup |
| Pael's Blood | `PAELS_BLOOD` | Ancient | Event | ✅ implemented | [PaelsBloodStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/PaelsBloodStat.cs) |  |
| Pael's Claw | `PAELS_CLAW` | Ancient | Event | ✅ implemented | [PaelsClawStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/PaelsClawStat.cs) |  |
| Pael's Eye | `PAELS_EYE` | Ancient | Event | ✅ implemented | [PaelsEyeStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/PaelsEyeStat.cs) |  |
| Pael's Flesh | `PAELS_FLESH` | Ancient | Event | ✅ implemented | [PaelsFleshStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/PaelsFleshStat.cs) |  |
| Pael's Growth | `PAELS_GROWTH` | Ancient | Event | ✅ implemented | [PaelsGrowthStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/PaelsGrowthStat.cs) |  |
| Pael's Horn | `PAELS_HORN` | Ancient | Event | 🚫 rejected | — | Fixed cards on pickup |
| Pael's Legion | `PAELS_LEGION` | Ancient | Event | ✅ implemented | [PaelsLegionStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/PaelsLegionStat.cs) |  |
| Pael's Tears | `PAELS_TEARS` | Ancient | Event | ✅ implemented | [PaelsTearsStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/PaelsTearsStat.cs) |  |
| Pael's Tooth | `PAELS_TOOTH` | Ancient | Event | ✅ implemented | [PaelsToothStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/PaelsToothStat.cs) |  |
| Pael's Wing | `PAELS_WING` | Ancient | Event | ✅ implemented | [PaelsWingStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/PaelsWingStat.cs) |  |
| Pandora's Box | `PANDORAS_BOX` | Ancient | Event | ✅ implemented | [PandorasBoxStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/PandorasBoxStat.cs) |  |
| Pantograph | `PANTOGRAPH` | Uncommon | Shared | ✅ implemented | [PantographStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/PantographStat.cs) |  |
| Paper Krane | `PAPER_KRANE` | Rare | Silent | ✅ implemented | [PaperKraneStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/PaperKraneStat.cs) |  |
| Paper Phrog | `PAPER_PHROG` | Uncommon | Ironclad | ✅ implemented | [PaperPhrogStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/PaperPhrogStat.cs) |  |
| Parrying Shield | `PARRYING_SHIELD` | Uncommon | Shared | ✅ implemented | [ParryingShieldStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/ParryingShieldStat.cs) |  |
| Pear | `PEAR` | Uncommon | Shared | 🚫 rejected | — | Flat Max HP on pickup |
| Pen Nib | `PEN_NIB` | Uncommon | Shared | ✅ implemented | [PenNibStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/PenNibStat.cs) |  |
| Pendulum | `PENDULUM` | Common | Shared | ✅ implemented | [PendulumStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/PendulumStat.cs) |  |
| Permafrost | `PERMAFROST` | Uncommon | Shared | ✅ implemented | [PermafrostStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/PermafrostStat.cs) |  |
| Petrified Toad | `PETRIFIED_TOAD` | Uncommon | Shared | ✅ implemented | [PetrifiedToadStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/PetrifiedToadStat.cs) |  |
| Phial Holster | `PHIAL_HOLSTER` | Ancient | Event | 🚫 rejected | — | Fixed potion slots and random potions on pickup |
| Philosopher's Stone | `PHILOSOPHERS_STONE` | Ancient | Event | 🚫 rejected | — | Flat +1 Energy per turn and static enemy Strength |
| Phylactery Unbound | `PHYLACTERY_UNBOUND` | Starter | Event | ✅ implemented | [PhylacteryUnboundStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/PhylacteryUnboundStat.cs) |  |
| Planisphere | `PLANISPHERE` | Uncommon | Shared | ✅ implemented | [PlanisphereStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/PlanisphereStat.cs) |  |
| Pocketwatch | `POCKETWATCH` | Rare | Shared | ✅ implemented | [PocketwatchStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/PocketwatchStat.cs) |  |
| Pollinous Core | `POLLINOUS_CORE` | Event | Event | ✅ implemented | [PollinousCoreStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/PollinousCoreStat.cs) |  |
| Pomander | `POMANDER` | Ancient | Event | ✅ implemented | [PomanderStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/PomanderStat.cs) |  |
| Potion Belt | `POTION_BELT` | Common | Shared | 🚫 rejected | — | Flat potion slots on pickup |
| Power Cell | `POWER_CELL` | Rare | Defect | ✅ implemented | [PowerCellStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/PowerCellStat.cs) |  |
| Prayer Wheel | `PRAYER_WHEEL` | Rare | Shared | ✅ implemented | [PrayerWheelStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/PrayerWheelStat.cs) |  |
| Precarious Shears | `PRECARIOUS_SHEARS` | Ancient | Event | ✅ implemented | [PrecariousShearsStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/PrecariousShearsStat.cs) |  |
| Precise Scissors | `PRECISE_SCISSORS` | Ancient | Event | ✅ implemented | [PreciseScissorsStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/PreciseScissorsStat.cs) |  |
| Preserved Fog | `PRESERVED_FOG` | Ancient | Event | ✅ implemented | [PreservedFogStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/PreservedFogStat.cs) |  |
| Prismatic Gem | `PRISMATIC_GEM` | Ancient | Event | 🚫 rejected | — | Flat +1 Energy per turn and cross-colour rewards |
| Pumpkin Candle | `PUMPKIN_CANDLE` | Ancient | Event | ✅ implemented | [PumpkinCandleStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/PumpkinCandleStat.cs) |  |
| Punch Dagger | `PUNCH_DAGGER` | Shop | Shared | ✅ implemented | [PunchDaggerStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/PunchDaggerStat.cs) |  |
| Radiant Pearl | `RADIANT_PEARL` | Ancient | Event | 🚫 rejected | — | Static combat-start Luminesce |
| Rainbow Ring | `RAINBOW_RING` | Rare | Shared | ✅ implemented | [RainbowRingStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/RainbowRingStat.cs) |  |
| Razor Tooth | `RAZOR_TOOTH` | Rare | Event | ✅ implemented | [RazorToothStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/RazorToothStat.cs) |  |
| Red Mask | `RED_MASK` | Common | Shared | 🚫 rejected | — | Static combat-start Weak |
| Red Skull | `RED_SKULL` | Common | Ironclad | 🚫 rejected | — | Conditional toggle Strength buff |
| Regal Pillow | `REGAL_PILLOW` | Common | Shared | ✅ implemented | [RegalPillowStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/RegalPillowStat.cs) |  |
| Regalite | `REGALITE` | Uncommon | Regent | ✅ implemented | [RegaliteStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/RegaliteStat.cs) |  |
| Reptile Trinket | `REPTILE_TRINKET` | Uncommon | Shared | ✅ implemented | [ReptileTrinketStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/ReptileTrinketStat.cs) |  |
| Ring of the Drake | `RING_OF_THE_DRAKE` | Starter | Event | ✅ implemented | [RingOfTheDrakeStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/RingOfTheDrakeStat.cs) |  |
| Ring of the Snake | `RING_OF_THE_SNAKE` | Starter | Silent | ✅ implemented | [RingOfTheSnakeStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/RingOfTheSnakeStat.cs) |  |
| Ringing Triangle | `RINGING_TRIANGLE` | Shop | Shared | 🚫 rejected | — | Static turn-1 Hand Retain |
| Ripple Basin | `RIPPLE_BASIN` | Uncommon | Shared | ✅ implemented | [RippleBasinStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/RippleBasinStat.cs) |  |
| Royal Poison | `ROYAL_POISON` | Event | Event | ✅ implemented | [RoyalPoisonStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/RoyalPoisonStat.cs) |  |
| Royal Stamp | `ROYAL_STAMP` | Shop | Shared | ✅ implemented | [RoyalStampStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/RoyalStampStat.cs) |  |
| Ruined Helmet | `RUINED_HELMET` | Rare | Ironclad | ✅ implemented | [RuinedHelmetStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/RuinedHelmetStat.cs) |  |
| Runic Capacitor | `RUNIC_CAPACITOR` | Shop | Defect | 🚫 rejected | — | Static combat-start Orb Slots |
| Runic Pyramid | `RUNIC_PYRAMID` | Ancient | Event | 🚫 rejected | — | Passive hand retention |
| Sai | `SAI` | Ancient | Event | ✅ implemented | [SaiStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/SaiStat.cs) |  |
| Sand Castle | `SAND_CASTLE` | Ancient | Event | ✅ implemented | [SandCastleStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/SandCastleStat.cs) |  |
| Screaming Flagon | `SCREAMING_FLAGON` | Shop | Shared | ✅ implemented | [ScreamingFlagonStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/ScreamingFlagonStat.cs) |  |
| Scroll Boxes | `SCROLL_BOXES` | Ancient | Event | ✅ implemented | [ScrollBoxesStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/ScrollBoxesStat.cs) |  |
| Sea Glass | `SEA_GLASS` | Ancient | Event | ✅ implemented | [SeaGlassStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/SeaGlassStat.cs) |  |
| Seal of Gold | `SEAL_OF_GOLD` | Ancient | Event | ✅ implemented | [SealOfGoldStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/SealOfGoldStat.cs) |  |
| Self-Forming Clay | `SELF_FORMING_CLAY` | Uncommon | Ironclad | ✅ implemented | [SelfFormingClayStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/SelfFormingClayStat.cs) |  |
| Sere Talon | `SERE_TALON` | Ancient | Event | 🚫 rejected | — | Fixed Max HP loss and Wishes on pickup |
| Shovel | `SHOVEL` | Rare | Shared | ✅ implemented | [ShovelStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/ShovelStat.cs) |  |
| Shuriken | `SHURIKEN` | Rare | Shared | ✅ implemented | [ShurikenStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/ShurikenStat.cs) |  |
| Signet Ring | `SIGNET_RING` | Ancient | Event | 🚫 rejected | — | Flat Gold on pickup |
| Silken Tress | `SILKEN_TRESS` | Ancient | Event | 🚫 rejected | — | One-time gold loss and Glam enchant on first card reward |
| Silver Crucible | `SILVER_CRUCIBLE` | Ancient | Event | ✅ implemented | [SilverCrucibleStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/SilverCrucibleStat.cs) |  |
| Sling of Courage | `SLING_OF_COURAGE` | Shop | Shared | 🚫 rejected | — | Static Elite combat-start Strength |
| Small Capsule | `SMALL_CAPSULE` | Ancient | Event | 🚫 rejected | — | Fixed random relic on pickup |
| Snecko Eye | `SNECKO_EYE` | Ancient | Event | ✅ implemented | [SneckoEyeStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/SneckoEyeStat.cs) |  |
| Snecko Eye??? | `FAKE_SNECKO_EYE` | Event | Event | ✅ implemented | [FakeSneckoEyeStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/FakeSneckoEyeStat.cs) |  |
| Snecko Skull | `SNECKO_SKULL` | Common | Silent | ✅ implemented | [SneckoSkullStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/SneckoSkullStat.cs) |  |
| Song Bow | `SONG_BOW` | Starter | Fool | 🚫 rejected | — | Static combat-start Aim |
| Sozu | `SOZU` | Ancient | Event | ✅ implemented | [SozuStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/SozuStat.cs) |  |
| Sparkling Rouge | `SPARKLING_ROUGE` | Uncommon | Event | 🚫 rejected | — | Static turn-3 Strength and Dexterity |
| Spiked Gauntlets | `SPIKED_GAUNTLETS` | Ancient | Event | ✅ implemented | [SpikedGauntletsStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/SpikedGauntletsStat.cs) |  |
| Stone Calendar | `STONE_CALENDAR` | Rare | Shared | ✅ implemented | [StoneCalendarStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/StoneCalendarStat.cs) |  |
| Stone Cracker | `STONE_CRACKER` | Uncommon | Shared | ✅ implemented | [StoneCrackerStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/StoneCrackerStat.cs) |  |
| Stone Humidifier | `STONE_HUMIDIFIER` | Ancient | Event | ✅ implemented | [StoneHumidifierStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/StoneHumidifierStat.cs) |  |
| Storybook | `STORYBOOK` | Ancient | Event | ✅ implemented | [StorybookStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/StorybookStat.cs) |  |
| Storyteller | `STORYTELLER` | Starter | Event | ✅ implemented | [StorytellerStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/StorytellerStat.cs) |  |
| Strawberry | `STRAWBERRY` | Common | Shared | 🚫 rejected | — | Flat Max HP on pickup |
| Strike Dummy | `STRIKE_DUMMY` | Common | Shared | ✅ implemented | [StrikeDummyStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/StrikeDummyStat.cs) |  |
| Strike Dummy??? | `FAKE_STRIKE_DUMMY` | Event | Event | ✅ implemented | [FakeStrikeDummyStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/FakeStrikeDummyStat.cs) |  |
| Sturdy Clamp | `STURDY_CLAMP` | Rare | Shared | ✅ implemented | [SturdyClampStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/SturdyClampStat.cs) |  |
| Sword of Jade | `SWORD_OF_JADE` | Event | Event | 🚫 rejected | — | Static combat-start Strength |
| Sword of Stone | `SWORD_OF_STONE` | Event | Event | 🚫 rejected | — | Fixed counter until replacing into Sword of Jade |
| Symbiotic Virus | `SYMBIOTIC_VIRUS` | Uncommon | Defect | 🚫 rejected | — | Static combat-start Dark |
| Tanx's Whistle | `TANXS_WHISTLE` | Ancient | Event | 🚫 rejected | — | Fixed card on pickup |
| Tea of Discourtesy | `TEA_OF_DISCOURTESY` | Event | Event | 🚫 rejected | — | Static combat-start Dazed for 1 combat |
| The Abacus | `THE_ABACUS` | Shop | Shared | ✅ implemented | [TheAbacusStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/TheAbacusStat.cs) |  |
| The Boot | `THE_BOOT` | Event | Event | ✅ implemented | [TheBootStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/TheBootStat.cs) |  |
| The Chosen Cheese | `CHOSEN_CHEESE` | Event | Event | ✅ implemented | [ChosenCheeseStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/ChosenCheeseStat.cs) |  |
| The Courier | `THE_COURIER` | Rare | Shared | ✅ implemented | [TheCourierStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/TheCourierStat.cs) |  |
| The Merchant's Rug??? | `FAKE_MERCHANTS_RUG` | Event | Event | 🚫 rejected | — | No gameplay effect |
| Throwing Axe | `THROWING_AXE` | Ancient | Event | ✅ implemented | [ThrowingAxeStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/ThrowingAxeStat.cs) |  |
| Thumbscrew | `THUMBSCREW` | Event | Event | ✅ implemented | [ThumbscrewStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/ThumbscrewStat.cs) |  |
| Tingsha | `TINGSHA` | Uncommon | Silent | ✅ implemented | [TingshaStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/TingshaStat.cs) |  |
| Tiny Mailbox | `TINY_MAILBOX` | Uncommon | Shared | ✅ implemented | [TinyMailboxStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/TinyMailboxStat.cs) |  |
| Toasty Mittens | `TOASTY_MITTENS` | Ancient | Event | ✅ implemented | [ToastyMittensStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/ToastyMittensStat.cs) |  |
| Toolbox | `TOOLBOX` | Shop | Shared | 🚫 rejected | — | Static combat-start Colorless card choice |
| Tormentous Collar | `TORMENTOUS_COLLAR` | Event | Event | 🚫 rejected | — | Static Elite combat-start Weak |
| Touch of Orobas | `TOUCH_OF_OROBAS` | Ancient | Event | 🚫 rejected | — | Self-describing vanilla tooltip |
| Tough Bandages | `TOUGH_BANDAGES` | Rare | Silent | ✅ implemented | [ToughBandagesStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/ToughBandagesStat.cs) |  |
| Toxic Egg | `TOXIC_EGG` | Rare | Shared | ✅ implemented | [ToxicEggStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/ToxicEggStat.cs) |  |
| Toy Box | `TOY_BOX` | Ancient | Event | 🚫 rejected | — | Fixed Wax relics bundle on pickup |
| Tri-Boomerang | `TRI_BOOMERANG` | Ancient | Event | ✅ implemented | [TriBoomerangStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/TriBoomerangStat.cs) |  |
| Tungsten Rod | `TUNGSTEN_ROD` | Rare | Shared | ✅ implemented | [TungstenRodStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/TungstenRodStat.cs) |  |
| Tuning Fork | `TUNING_FORK` | Uncommon | Shared | ✅ implemented | [TuningForkStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/TuningForkStat.cs) |  |
| Twine | `TWINE` | Rare | Fool | ✅ implemented | [TwineStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/TwineStat.cs) |  |
| Twisted Funnel | `TWISTED_FUNNEL` | Uncommon | Silent | 🚫 rejected | — | Static combat-start Poison |
| Unceasing Top | `UNCEASING_TOP` | Rare | Shared | ✅ implemented | [UnceasingTopStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/UnceasingTopStat.cs) |  |
| Undying Sigil | `UNDYING_SIGIL` | Shop | Necrobinder | ✅ implemented | [UndyingSigilStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/UndyingSigilStat.cs) |  |
| Unsettling Lamp | `UNSETTLING_LAMP` | Rare | Shared | ✅ implemented | [UnsettlingLampStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/UnsettlingLampStat.cs) |  |
| Vajra | `VAJRA` | Common | Shared | 🚫 rejected | — | Static combat-start Strength |
| Vambrace | `VAMBRACE` | Uncommon | Shared | ✅ implemented | [VambraceStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/VambraceStat.cs) |  |
| Velvet Choker | `VELVET_CHOKER` | Ancient | Event | 🚫 rejected | — | Flat +1 Energy per turn and 6-card turn limit |
| Venerable Tea Set | `VENERABLE_TEA_SET` | Common | Shared | ✅ implemented | [VenerableTeaSetStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/VenerableTeaSetStat.cs) |  |
| Venerable Tea Set??? | `FAKE_VENERABLE_TEA_SET` | Event | Event | ✅ implemented | [FakeVenerableTeaSetStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/FakeVenerableTeaSetStat.cs) |  |
| Very Hot Cocoa | `VERY_HOT_COCOA` | Ancient | Shared | 🚫 rejected | — | Static combat-start Energy |
| Vexing Puzzlebox | `VEXING_PUZZLEBOX` | Rare | Shared | 🚫 rejected | — | Static combat-start free card generation |
| Vitruvian Minion | `VITRUVIAN_MINION` | Shop | Regent | ✅ implemented | [VitruvianMinionStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/VitruvianMinionStat.cs) |  |
| War Hammer | `WAR_HAMMER` | Ancient | Event | ✅ implemented | [WarHammerStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/WarHammerStat.cs) |  |
| War Paint | `WAR_PAINT` | Common | Shared | ✅ implemented | [WarPaintStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/WarPaintStat.cs) |  |
| Whetstone | `WHETSTONE` | Common | Shared | ✅ implemented | [WhetstoneStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/WhetstoneStat.cs) |  |
| Whispering Earring | `WHISPERING_EARRING` | Ancient | Event | 🚫 rejected | — | Flat +1 Energy per turn and Vakuu turn-1 autoplay |
| White Beast Statue | `WHITE_BEAST_STATUE` | Rare | Shared | ✅ implemented | [WhiteBeastStatueStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/WhiteBeastStatueStat.cs) |  |
| White Star | `WHITE_STAR` | Rare | Shared | ✅ implemented | [WhiteStarStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/WhiteStarStat.cs) |  |
| Whittling Knife | `WHITTLING_KNIFE` | Uncommon | Fool | ✅ implemented | [WhittlingKnifeStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/WhittlingKnifeStat.cs) |  |
| Wing Charm | `WING_CHARM` | Shop | Shared | ✅ implemented | [WingCharmStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/WingCharmStat.cs) |  |
| Winged Boots | `WINGED_BOOTS` | Ancient | Event | ✅ implemented | [WingedBootsStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/WingedBootsStat.cs) |  |
| Wongo Customer Appreciation Badge | `WONGO_CUSTOMER_APPRECIATION_BADGE` | Event | Event | 🚫 rejected | — | No gameplay effect |
| Wongo's Mystery Ticket | `WONGOS_MYSTERY_TICKET` | Event | Event | 🚫 rejected | — | Fixed relic reward after 5 combats |
| Wuppy | `WUPPY` | Event | Event | 🚫 rejected | — | Pet HP shown natively on relic counter |
| Yummy Cookie | `YUMMY_COOKIE` | Ancient | Event | ✅ implemented | [YummyCookieStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/YummyCookieStat.cs) |  |
