# STS2 Relic Stats Implementation Status

Tracked against Slay the Spire 2 `v0.114.0` (`ModelDb.AllRelics`, excluding `DEPRECATED_RELIC`).

Regenerate after game updates or adding relic trackers:

```sh
make relic-stats-status
# or directly:
./scripts/update-relic-stats-status.py
```

States:
- `implemented`: Auto-detected from `sts2-mod/SlayTheRelicsExporter/src/RelicStats/Relics/*.cs`.
- `not implemented`: Not yet tracked by a relic stat implementation.
- `rejected`: Intentionally skipped/excluded. Changing `not implemented` to `rejected` (and adding any `Notes`) in the table below is preserved across script runs.

## Summary

| Status | Count | Share |
| --- | ---: | ---: |
| implemented | 72 | 22.9% |
| not implemented | 243 | 77.1% |
| rejected | 0 | 0.0% |
| **Total** | **315** | **100.0%** |

## By Rarity

| Rarity | Implemented | Not implemented | Rejected | Total |
| --- | ---: | ---: | ---: | ---: |
| Starter | 3 | 9 | 0 | 12 |
| Common | 12 | 19 | 0 | 31 |
| Uncommon | 13 | 29 | 0 | 42 |
| Rare | 21 | 32 | 0 | 53 |
| Shop | 5 | 26 | 0 | 31 |
| Event | 11 | 32 | 0 | 43 |
| Ancient | 7 | 95 | 0 | 102 |
| None | 0 | 1 | 0 | 1 |

## All Relics

| Relic | ID | Rarity | Pool | Status | Tracker | Notes |
| --- | --- | --- | --- | --- | --- | --- |
| Akabeko | `AKABEKO` | Uncommon | Shared | not implemented | — |  |
| Alchemical Coffer | `ALCHEMICAL_COFFER` | Ancient | Event | not implemented | — |  |
| Amethyst Aubergine | `AMETHYST_AUBERGINE` | Common | Shared | not implemented | — |  |
| Anchor | `ANCHOR` | Common | Shared | not implemented | — |  |
| Anchor??? | `FAKE_ANCHOR` | Event | Event | not implemented | — |  |
| Arcane Scroll | `ARCANE_SCROLL` | Ancient | Event | not implemented | — |  |
| Archaic Tooth | `ARCHAIC_TOOTH` | Ancient | Event | not implemented | — |  |
| Art of War | `ART_OF_WAR` | Rare | Shared | implemented | [ArtOfWarStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/ArtOfWarStat.cs) |  |
| Astrolabe | `ASTROLABE` | Ancient | Event | implemented | [AstrolabeStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/AstrolabeStat.cs) |  |
| Bag of Marbles | `BAG_OF_MARBLES` | Common | Shared | not implemented | — |  |
| Bag of Preparation | `BAG_OF_PREPARATION` | Common | Shared | implemented | [BagOfPreparationStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/BagOfPreparationStat.cs) |  |
| Bath Robes | `BATH_ROBES` | Event | Event | not implemented | — |  |
| Bath Towel | `BATH_TOWEL` | Event | Event | not implemented | — |  |
| Beating Remnant | `BEATING_REMNANT` | Rare | Shared | not implemented | — |  |
| Beautiful Bracelet | `BEAUTIFUL_BRACELET` | Ancient | Event | not implemented | — |  |
| Bellows | `BELLOWS` | Rare | Shared | not implemented | — |  |
| Belt Buckle | `BELT_BUCKLE` | Shop | Shared | not implemented | — |  |
| Big Hat | `BIG_HAT` | Rare | Necrobinder | not implemented | — |  |
| Big Mushroom | `BIG_MUSHROOM` | Event | Event | not implemented | — |  |
| Biiig Hug | `BIIIG_HUG` | Ancient | Event | not implemented | — |  |
| Bing Bong | `BING_BONG` | Event | Event | not implemented | — |  |
| Bizarre Lamp | `BIZARRE_LAMP` | Shop | Fool | not implemented | — |  |
| Black Blood | `BLACK_BLOOD` | Starter | Event | implemented | [BlackBloodStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/BlackBloodStat.cs) |  |
| Black Star | `BLACK_STAR` | Ancient | Event | implemented | [BlackStarStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/BlackStarStat.cs) |  |
| Blessed Antler | `BLESSED_ANTLER` | Ancient | Event | not implemented | — |  |
| Blood Vial | `BLOOD_VIAL` | Common | Shared | implemented | [BloodVialStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/BloodVialStat.cs) |  |
| Blood Vial??? | `FAKE_BLOOD_VIAL` | Event | Event | implemented | [FakeBloodVialStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/FakeBloodVialStat.cs) |  |
| Blood-Soaked Rose | `BLOOD_SOAKED_ROSE` | Ancient | Event | not implemented | — |  |
| Bone Flute | `BONE_FLUTE` | Common | Necrobinder | not implemented | — |  |
| Bone Tea | `BONE_TEA` | Event | Event | not implemented | — |  |
| Book of Five Rings | `BOOK_OF_FIVE_RINGS` | Common | Shared | not implemented | — |  |
| Book Repair Knife | `BOOK_REPAIR_KNIFE` | Uncommon | Necrobinder | not implemented | — |  |
| Bookmark | `BOOKMARK` | Rare | Necrobinder | not implemented | — |  |
| Booming Conch | `BOOMING_CONCH` | Ancient | Event | not implemented | — |  |
| Bound Phylactery | `BOUND_PHYLACTERY` | Starter | Necrobinder | not implemented | — |  |
| Bowler Hat | `BOWLER_HAT` | Uncommon | Shared | not implemented | — |  |
| Bread | `BREAD` | Shop | Shared | not implemented | — |  |
| Brilliant Scarf | `BRILLIANT_SCARF` | Ancient | Event | not implemented | — |  |
| Brimstone | `BRIMSTONE` | Shop | Ironclad | not implemented | — |  |
| Bronze Scales | `BRONZE_SCALES` | Common | Shared | implemented | [BronzeScalesStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/BronzeScalesStat.cs) |  |
| Burning Blood | `BURNING_BLOOD` | Starter | Ironclad | implemented | [BurningBloodStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/BurningBloodStat.cs) |  |
| Burning Sticks | `BURNING_STICKS` | Shop | Shared | not implemented | — |  |
| Byrdine | `BYRDINE` | Event | Event | not implemented | — |  |
| Byrdpip | `BYRDPIP` | Event | Event | not implemented | — |  |
| Calling Bell | `CALLING_BELL` | Ancient | Event | not implemented | — |  |
| Candelabra | `CANDELABRA` | Uncommon | Shared | not implemented | — |  |
| Captain's Wheel | `CAPTAINS_WHEEL` | Rare | Shared | not implemented | — |  |
| Cauldron | `CAULDRON` | Shop | Shared | implemented | [CauldronStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/CauldronStat.cs) |  |
| Centennial Puzzle | `CENTENNIAL_PUZZLE` | Common | Shared | implemented | [CentennialPuzzleStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/CentennialPuzzleStat.cs) |  |
| Chandelier | `CHANDELIER` | Rare | Shared | not implemented | — |  |
| Charon's Ashes | `CHARONS_ASHES` | Rare | Ironclad | implemented | [CharonsAshesStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/CharonsAshesStat.cs) |  |
| Chemical X | `CHEMICAL_X` | Shop | Shared | implemented | [ChemicalXStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/ChemicalXStat.cs) |  |
| Choices Paradox | `CHOICES_PARADOX` | Ancient | Event | not implemented | — |  |
| Circlet | `CIRCLET` | None | Fallback | not implemented | — |  |
| Claws | `CLAWS` | Ancient | Event | not implemented | — |  |
| Cloak Clasp | `CLOAK_CLASP` | Rare | Shared | implemented | [CloakClaspStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/CloakClaspStat.cs) |  |
| Conductor's Baton | `CONDUCTORS_BATON` | Rare | Fool | not implemented | — |  |
| Cracked Core | `CRACKED_CORE` | Starter | Defect | not implemented | — |  |
| Crossbow | `CROSSBOW` | Ancient | Event | not implemented | — |  |
| Cursed Pearl | `CURSED_PEARL` | Ancient | Event | not implemented | — |  |
| Darkstone Periapt | `DARKSTONE_PERIAPT` | Event | Event | implemented | [DarkstonePeriaptStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/DarkstonePeriaptStat.cs) |  |
| Data Disk | `DATA_DISK` | Common | Defect | not implemented | — |  |
| Daughter of the Wind | `DAUGHTER_OF_THE_WIND` | Event | Event | not implemented | — |  |
| Delicate Frond | `DELICATE_FROND` | Ancient | Event | not implemented | — |  |
| Demon Tongue | `DEMON_TONGUE` | Rare | Ironclad | not implemented | — |  |
| Diamond Diadem | `DIAMOND_DIADEM` | Ancient | Event | not implemented | — |  |
| Dingy Rug | `DINGY_RUG` | Shop | Shared | not implemented | — |  |
| Distinguished Cape | `DISTINGUISHED_CAPE` | Ancient | Event | not implemented | — |  |
| Divine Destiny | `DIVINE_DESTINY` | Starter | Event | not implemented | — |  |
| Divine Right | `DIVINE_RIGHT` | Starter | Regent | not implemented | — |  |
| Dolly's Mirror | `DOLLYS_MIRROR` | Shop | Shared | not implemented | — |  |
| Dowsing Rod | `DOWSING_ROD` | Ancient | Event | not implemented | — |  |
| Dragon Fruit | `DRAGON_FRUIT` | Shop | Shared | not implemented | — |  |
| Dream Catcher | `DREAM_CATCHER` | Event | Event | implemented | [DreamCatcherStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/DreamCatcherStat.cs) |  |
| Driftwood | `DRIFTWOOD` | Ancient | Event | not implemented | — |  |
| Dusty Tome | `DUSTY_TOME` | Ancient | Event | not implemented | — |  |
| Ectoplasm | `ECTOPLASM` | Ancient | Event | implemented | [EctoplasmStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/EctoplasmStat.cs) |  |
| Electric Shrymp | `ELECTRIC_SHRYMP` | Ancient | Event | not implemented | — |  |
| Ember Tea | `EMBER_TEA` | Event | Event | not implemented | — |  |
| Emotion Chip | `EMOTION_CHIP` | Rare | Defect | implemented | [EmotionChipStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/EmotionChipStat.cs) |  |
| Empty Cage | `EMPTY_CAGE` | Ancient | Event | not implemented | — |  |
| Eternal Feather | `ETERNAL_FEATHER` | Uncommon | Shared | implemented | [EternalFeatherStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/EternalFeatherStat.cs) |  |
| Exercise Mat | `EXERCISE_MAT` | Common | Fool | not implemented | — |  |
| Fencing Manual | `FENCING_MANUAL` | Common | Regent | not implemented | — |  |
| Fertilizer | `FERTILIZER` | Rare | Fool | not implemented | — |  |
| Festive Popper | `FESTIVE_POPPER` | Common | Shared | not implemented | — |  |
| Fiddle | `FIDDLE` | Ancient | Event | not implemented | — |  |
| Fishing Rod | `FISHING_ROD` | Ancient | Event | not implemented | — |  |
| Forgotten Soul | `FORGOTTEN_SOUL` | Event | Event | not implemented | — |  |
| Fragrant Mushroom | `FRAGRANT_MUSHROOM` | Event | Event | not implemented | — |  |
| Fresnel Lens | `FRESNEL_LENS` | Event | Shared | not implemented | — |  |
| Frozen Egg | `FROZEN_EGG` | Rare | Shared | not implemented | — |  |
| Funerary Mask | `FUNERARY_MASK` | Uncommon | Necrobinder | not implemented | — |  |
| Fur Coat | `FUR_COAT` | Ancient | Event | not implemented | — |  |
| Galactic Dust | `GALACTIC_DUST` | Uncommon | Regent | not implemented | — |  |
| Gambling Chip | `GAMBLING_CHIP` | Rare | Shared | implemented | [GamblingChipStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/GamblingChipStat.cs) |  |
| Game Piece | `GAME_PIECE` | Rare | Shared | not implemented | — |  |
| Ghost Seed | `GHOST_SEED` | Shop | Shared | not implemented | — |  |
| Girya | `GIRYA` | Rare | Shared | implemented | [GiryaStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/GiryaStat.cs) |  |
| Glass Eye | `GLASS_EYE` | Ancient | Event | not implemented | — |  |
| Glitter | `GLITTER` | Ancient | Event | not implemented | — |  |
| Gnarled Hammer | `GNARLED_HAMMER` | Shop | Shared | not implemented | — |  |
| Gold-Plated Cables | `GOLD_PLATED_CABLES` | Uncommon | Defect | implemented | [GoldPlatedCablesStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/GoldPlatedCablesStat.cs) |  |
| Golden Compass | `GOLDEN_COMPASS` | Ancient | Event | not implemented | — |  |
| Golden Pearl | `GOLDEN_PEARL` | Ancient | Event | not implemented | — |  |
| Gorget | `GORGET` | Common | Shared | not implemented | — |  |
| Gremlin Horn | `GREMLIN_HORN` | Uncommon | Shared | implemented | [GremlinHornStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/GremlinHornStat.cs) |  |
| Hand Drill | `HAND_DRILL` | Event | Event | implemented | [HandDrillStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/HandDrillStat.cs) |  |
| Happy Flower | `HAPPY_FLOWER` | Common | Shared | implemented | [HappyFlowerStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/HappyFlowerStat.cs) |  |
| Happy Flower??? | `FAKE_HAPPY_FLOWER` | Event | Event | implemented | [FakeHappyFlowerStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/FakeHappyFlowerStat.cs) |  |
| Hefty Tablet | `HEFTY_TABLET` | Ancient | Event | not implemented | — |  |
| Helical Dart | `HELICAL_DART` | Rare | Silent | not implemented | — |  |
| History Course | `HISTORY_COURSE` | Event | Event | not implemented | — |  |
| Horn Cleat | `HORN_CLEAT` | Uncommon | Shared | not implemented | — |  |
| Ice Cream | `ICE_CREAM` | Rare | Shared | implemented | [IceCreamStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/IceCreamStat.cs) |  |
| Infused Core | `INFUSED_CORE` | Starter | Event | not implemented | — |  |
| Intimidating Helmet | `INTIMIDATING_HELMET` | Rare | Shared | not implemented | — |  |
| Iron Club | `IRON_CLUB` | Ancient | Event | not implemented | — |  |
| Ivory Tile | `IVORY_TILE` | Rare | Necrobinder | not implemented | — |  |
| Jeweled Mask | `JEWELED_MASK` | Ancient | Event | not implemented | — |  |
| Jewelry Box | `JEWELRY_BOX` | Ancient | Event | not implemented | — |  |
| Joss Paper | `JOSS_PAPER` | Uncommon | Shared | not implemented | — |  |
| Juzu Bracelet | `JUZU_BRACELET` | Common | Shared | implemented | [JuzuBraceletStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/JuzuBraceletStat.cs) |  |
| Kaleidoscope | `KALEIDOSCOPE` | Ancient | Event | not implemented | — |  |
| Kifuda | `KIFUDA` | Shop | Shared | not implemented | — |  |
| Kunai | `KUNAI` | Rare | Shared | implemented | [KunaiStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/KunaiStat.cs) |  |
| Kusarigama | `KUSARIGAMA` | Uncommon | Shared | not implemented | — |  |
| Lantern | `LANTERN` | Common | Shared | not implemented | — |  |
| Large Capsule | `LARGE_CAPSULE` | Ancient | Event | not implemented | — |  |
| Lasting Candy | `LASTING_CANDY` | Uncommon | Event | not implemented | — |  |
| Lava Lamp | `LAVA_LAMP` | Shop | Shared | not implemented | — |  |
| Lava Rock | `LAVA_ROCK` | Ancient | Event | not implemented | — |  |
| Lead Paperweight | `LEAD_PAPERWEIGHT` | Ancient | Event | not implemented | — |  |
| Leafy Poultice | `LEAFY_POULTICE` | Ancient | Event | not implemented | — |  |
| Lee's Waffle | `LEES_WAFFLE` | Shop | Shared | implemented | [LeesWaffleStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/LeesWaffleStat.cs) |  |
| Lee's Waffle??? | `FAKE_LEES_WAFFLE` | Event | Event | implemented | [FakeLeesWaffleStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/FakeLeesWaffleStat.cs) |  |
| Letter Opener | `LETTER_OPENER` | Uncommon | Shared | implemented | [LetterOpenerStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/LetterOpenerStat.cs) |  |
| Lizard Tail | `LIZARD_TAIL` | Rare | Shared | implemented | [LizardTailStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/LizardTailStat.cs) |  |
| Looming Fruit | `LOOMING_FRUIT` | Ancient | Shared | not implemented | — |  |
| Lord's Parasol | `LORDS_PARASOL` | Ancient | Event | not implemented | — |  |
| Lost Coffer | `LOST_COFFER` | Ancient | Event | not implemented | — |  |
| Lost Wisp | `LOST_WISP` | Event | Event | not implemented | — |  |
| Lucky Fysh | `LUCKY_FYSH` | Uncommon | Shared | implemented | [LuckyFyshStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/LuckyFyshStat.cs) |  |
| Lunar Pastry | `LUNAR_PASTRY` | Rare | Regent | not implemented | — |  |
| Mango | `MANGO` | Rare | Shared | not implemented | — |  |
| Mango??? | `FAKE_MANGO` | Event | Event | not implemented | — |  |
| Massive Scroll | `MASSIVE_SCROLL` | Ancient | Event | not implemented | — |  |
| Maw Bank | `MAW_BANK` | Event | Event | implemented | [MawBankStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/MawBankStat.cs) |  |
| Meal Ticket | `MEAL_TICKET` | Common | Shared | implemented | [MealTicketStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/MealTicketStat.cs) |  |
| Meat Cleaver | `MEAT_CLEAVER` | Ancient | Event | not implemented | — |  |
| Meat on the Bone | `MEAT_ON_THE_BONE` | Rare | Shared | implemented | [MeatOnTheBoneStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/MeatOnTheBoneStat.cs) |  |
| Membership Card | `MEMBERSHIP_CARD` | Shop | Shared | implemented | [MembershipCardStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/MembershipCardStat.cs) |  |
| Mercury Hourglass | `MERCURY_HOURGLASS` | Uncommon | Shared | implemented | [MercuryHourglassStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/MercuryHourglassStat.cs) |  |
| Metronome | `METRONOME` | Rare | Defect | not implemented | — |  |
| Mighty Wings | `MIGHTY_WINGS` | Event | Event | not implemented | — |  |
| Mini Regent | `MINI_REGENT` | Rare | Regent | not implemented | — |  |
| Miniature Cannon | `MINIATURE_CANNON` | Uncommon | Shared | not implemented | — |  |
| Miniature Tent | `MINIATURE_TENT` | Shop | Shared | not implemented | — |  |
| Molten Egg | `MOLTEN_EGG` | Rare | Shared | not implemented | — |  |
| Mr. Struggles | `MR_STRUGGLES` | Event | Event | not implemented | — |  |
| Mummified Hand | `MUMMIFIED_HAND` | Rare | Shared | implemented | [MummifiedHandStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/MummifiedHandStat.cs) |  |
| Music Box | `MUSIC_BOX` | Ancient | Event | not implemented | — |  |
| Mystic Lighter | `MYSTIC_LIGHTER` | Shop | Shared | not implemented | — |  |
| Neow's Bones | `NEOWS_BONES` | Ancient | Event | not implemented | — |  |
| Neow's Sacrifice | `NEOWS_SACRIFICE` | Ancient | Event | not implemented | — |  |
| Neow's Talisman | `NEOWS_TALISMAN` | Ancient | Event | not implemented | — |  |
| Neow's Torment | `NEOWS_TORMENT` | Ancient | Event | not implemented | — |  |
| New Leaf | `NEW_LEAF` | Ancient | Event | not implemented | — |  |
| Ninja Scroll | `NINJA_SCROLL` | Shop | Silent | not implemented | — |  |
| Nunchaku | `NUNCHAKU` | Uncommon | Shared | implemented | [NunchakuStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/NunchakuStat.cs) |  |
| Nutritious Oyster | `NUTRITIOUS_OYSTER` | Ancient | Event | not implemented | — |  |
| Nutritious Soup | `NUTRITIOUS_SOUP` | Ancient | Event | not implemented | — |  |
| Obsidian Vice | `OBSIDIAN_VICE` | Event | Event | not implemented | — |  |
| Ocarina | `OCARINA` | Uncommon | Fool | not implemented | — |  |
| Oddly Smooth Stone | `ODDLY_SMOOTH_STONE` | Common | Shared | not implemented | — |  |
| Old Coin | `OLD_COIN` | Rare | Shared | not implemented | — |  |
| Orange Dough | `ORANGE_DOUGH` | Rare | Regent | not implemented | — |  |
| Orichalcum | `ORICHALCUM` | Uncommon | Shared | implemented | [OrichalcumStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/OrichalcumStat.cs) |  |
| Orichalcum??? | `FAKE_ORICHALCUM` | Event | Event | implemented | [FakeOrichalcumStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/FakeOrichalcumStat.cs) |  |
| Ornamental Fan | `ORNAMENTAL_FAN` | Uncommon | Shared | implemented | [OrnamentalFanStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/OrnamentalFanStat.cs) |  |
| Orrery | `ORRERY` | Shop | Shared | not implemented | — |  |
| Pael's Blood | `PAELS_BLOOD` | Ancient | Event | not implemented | — |  |
| Pael's Claw | `PAELS_CLAW` | Ancient | Event | not implemented | — |  |
| Pael's Eye | `PAELS_EYE` | Ancient | Event | not implemented | — |  |
| Pael's Flesh | `PAELS_FLESH` | Ancient | Event | not implemented | — |  |
| Pael's Growth | `PAELS_GROWTH` | Ancient | Event | not implemented | — |  |
| Pael's Horn | `PAELS_HORN` | Ancient | Event | not implemented | — |  |
| Pael's Legion | `PAELS_LEGION` | Ancient | Event | not implemented | — |  |
| Pael's Tears | `PAELS_TEARS` | Ancient | Event | not implemented | — |  |
| Pael's Tooth | `PAELS_TOOTH` | Ancient | Event | not implemented | — |  |
| Pael's Wing | `PAELS_WING` | Ancient | Event | not implemented | — |  |
| Pandora's Box | `PANDORAS_BOX` | Ancient | Event | implemented | [PandorasBoxStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/PandorasBoxStat.cs) |  |
| Pantograph | `PANTOGRAPH` | Uncommon | Shared | implemented | [PantographStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/PantographStat.cs) |  |
| Paper Krane | `PAPER_KRANE` | Rare | Silent | not implemented | — |  |
| Paper Phrog | `PAPER_PHROG` | Uncommon | Ironclad | not implemented | — |  |
| Parrying Shield | `PARRYING_SHIELD` | Uncommon | Shared | not implemented | — |  |
| Pear | `PEAR` | Uncommon | Shared | not implemented | — |  |
| Pen Nib | `PEN_NIB` | Uncommon | Shared | implemented | [PenNibStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/PenNibStat.cs) |  |
| Pendulum | `PENDULUM` | Common | Shared | not implemented | — |  |
| Permafrost | `PERMAFROST` | Uncommon | Shared | not implemented | — |  |
| Petrified Toad | `PETRIFIED_TOAD` | Uncommon | Shared | not implemented | — |  |
| Phial Holster | `PHIAL_HOLSTER` | Ancient | Event | not implemented | — |  |
| Philosopher's Stone | `PHILOSOPHERS_STONE` | Ancient | Event | not implemented | — |  |
| Phylactery Unbound | `PHYLACTERY_UNBOUND` | Starter | Event | not implemented | — |  |
| Planisphere | `PLANISPHERE` | Uncommon | Shared | not implemented | — |  |
| Pocketwatch | `POCKETWATCH` | Rare | Shared | implemented | [PocketwatchStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/PocketwatchStat.cs) |  |
| Pollinous Core | `POLLINOUS_CORE` | Event | Event | not implemented | — |  |
| Pomander | `POMANDER` | Ancient | Event | not implemented | — |  |
| Potion Belt | `POTION_BELT` | Common | Shared | not implemented | — |  |
| Power Cell | `POWER_CELL` | Rare | Defect | not implemented | — |  |
| Prayer Wheel | `PRAYER_WHEEL` | Rare | Shared | implemented | [PrayerWheelStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/PrayerWheelStat.cs) |  |
| Precarious Shears | `PRECARIOUS_SHEARS` | Ancient | Event | not implemented | — |  |
| Precise Scissors | `PRECISE_SCISSORS` | Ancient | Event | not implemented | — |  |
| Preserved Fog | `PRESERVED_FOG` | Ancient | Event | not implemented | — |  |
| Prismatic Gem | `PRISMATIC_GEM` | Ancient | Event | not implemented | — |  |
| Pumpkin Candle | `PUMPKIN_CANDLE` | Ancient | Event | not implemented | — |  |
| Punch Dagger | `PUNCH_DAGGER` | Shop | Shared | not implemented | — |  |
| Radiant Pearl | `RADIANT_PEARL` | Ancient | Event | not implemented | — |  |
| Rainbow Ring | `RAINBOW_RING` | Rare | Shared | not implemented | — |  |
| Razor Tooth | `RAZOR_TOOTH` | Rare | Event | not implemented | — |  |
| Red Mask | `RED_MASK` | Common | Shared | not implemented | — |  |
| Red Skull | `RED_SKULL` | Common | Ironclad | not implemented | — |  |
| Regal Pillow | `REGAL_PILLOW` | Common | Shared | implemented | [RegalPillowStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/RegalPillowStat.cs) |  |
| Regalite | `REGALITE` | Uncommon | Regent | not implemented | — |  |
| Reptile Trinket | `REPTILE_TRINKET` | Uncommon | Shared | not implemented | — |  |
| Ring of the Drake | `RING_OF_THE_DRAKE` | Starter | Event | not implemented | — |  |
| Ring of the Snake | `RING_OF_THE_SNAKE` | Starter | Silent | implemented | [RingOfTheSnakeStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/RingOfTheSnakeStat.cs) |  |
| Ringing Triangle | `RINGING_TRIANGLE` | Shop | Shared | not implemented | — |  |
| Ripple Basin | `RIPPLE_BASIN` | Uncommon | Shared | not implemented | — |  |
| Royal Poison | `ROYAL_POISON` | Event | Event | not implemented | — |  |
| Royal Stamp | `ROYAL_STAMP` | Shop | Shared | not implemented | — |  |
| Ruined Helmet | `RUINED_HELMET` | Rare | Ironclad | not implemented | — |  |
| Runic Capacitor | `RUNIC_CAPACITOR` | Shop | Defect | not implemented | — |  |
| Runic Pyramid | `RUNIC_PYRAMID` | Ancient | Event | not implemented | — |  |
| Sai | `SAI` | Ancient | Event | not implemented | — |  |
| Sand Castle | `SAND_CASTLE` | Ancient | Event | not implemented | — |  |
| Screaming Flagon | `SCREAMING_FLAGON` | Shop | Shared | not implemented | — |  |
| Scroll Boxes | `SCROLL_BOXES` | Ancient | Event | not implemented | — |  |
| Sea Glass | `SEA_GLASS` | Ancient | Event | not implemented | — |  |
| Seal of Gold | `SEAL_OF_GOLD` | Ancient | Event | not implemented | — |  |
| Self-Forming Clay | `SELF_FORMING_CLAY` | Uncommon | Ironclad | implemented | [SelfFormingClayStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/SelfFormingClayStat.cs) |  |
| Sere Talon | `SERE_TALON` | Ancient | Event | not implemented | — |  |
| Shovel | `SHOVEL` | Rare | Shared | implemented | [ShovelStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/ShovelStat.cs) |  |
| Shuriken | `SHURIKEN` | Rare | Shared | implemented | [ShurikenStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/ShurikenStat.cs) |  |
| Signet Ring | `SIGNET_RING` | Ancient | Event | not implemented | — |  |
| Silken Tress | `SILKEN_TRESS` | Ancient | Event | not implemented | — |  |
| Silver Crucible | `SILVER_CRUCIBLE` | Ancient | Event | not implemented | — |  |
| Sling of Courage | `SLING_OF_COURAGE` | Shop | Shared | not implemented | — |  |
| Small Capsule | `SMALL_CAPSULE` | Ancient | Event | not implemented | — |  |
| Snecko Eye | `SNECKO_EYE` | Ancient | Event | implemented | [SneckoEyeStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/SneckoEyeStat.cs) |  |
| Snecko Eye??? | `FAKE_SNECKO_EYE` | Event | Event | implemented | [FakeSneckoEyeStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/FakeSneckoEyeStat.cs) |  |
| Snecko Skull | `SNECKO_SKULL` | Common | Silent | implemented | [SneckoSkullStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/SneckoSkullStat.cs) |  |
| Song Bow | `SONG_BOW` | Starter | Fool | not implemented | — |  |
| Sozu | `SOZU` | Ancient | Event | implemented | [SozuStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/SozuStat.cs) |  |
| Sparkling Rouge | `SPARKLING_ROUGE` | Uncommon | Event | not implemented | — |  |
| Spiked Gauntlets | `SPIKED_GAUNTLETS` | Ancient | Event | not implemented | — |  |
| Stone Calendar | `STONE_CALENDAR` | Rare | Shared | implemented | [StoneCalendarStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/StoneCalendarStat.cs) |  |
| Stone Cracker | `STONE_CRACKER` | Uncommon | Shared | not implemented | — |  |
| Stone Humidifier | `STONE_HUMIDIFIER` | Ancient | Event | not implemented | — |  |
| Storybook | `STORYBOOK` | Ancient | Event | not implemented | — |  |
| Storyteller | `STORYTELLER` | Starter | Event | not implemented | — |  |
| Strawberry | `STRAWBERRY` | Common | Shared | not implemented | — |  |
| Strike Dummy | `STRIKE_DUMMY` | Common | Shared | not implemented | — |  |
| Strike Dummy??? | `FAKE_STRIKE_DUMMY` | Event | Event | not implemented | — |  |
| Sturdy Clamp | `STURDY_CLAMP` | Rare | Shared | not implemented | — |  |
| Sword of Jade | `SWORD_OF_JADE` | Event | Event | not implemented | — |  |
| Sword of Stone | `SWORD_OF_STONE` | Event | Event | not implemented | — |  |
| Symbiotic Virus | `SYMBIOTIC_VIRUS` | Uncommon | Defect | not implemented | — |  |
| Tanx's Whistle | `TANXS_WHISTLE` | Ancient | Event | not implemented | — |  |
| Tea of Discourtesy | `TEA_OF_DISCOURTESY` | Event | Event | not implemented | — |  |
| The Abacus | `THE_ABACUS` | Shop | Shared | implemented | [TheAbacusStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/TheAbacusStat.cs) |  |
| The Boot | `THE_BOOT` | Event | Event | implemented | [TheBootStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/TheBootStat.cs) |  |
| The Chosen Cheese | `CHOSEN_CHEESE` | Event | Event | not implemented | — |  |
| The Courier | `THE_COURIER` | Rare | Shared | implemented | [TheCourierStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/TheCourierStat.cs) |  |
| The Merchant's Rug??? | `FAKE_MERCHANTS_RUG` | Event | Event | not implemented | — |  |
| Throwing Axe | `THROWING_AXE` | Ancient | Event | not implemented | — |  |
| Thumbscrew | `THUMBSCREW` | Event | Event | not implemented | — |  |
| Tingsha | `TINGSHA` | Uncommon | Silent | implemented | [TingshaStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/TingshaStat.cs) |  |
| Tiny Mailbox | `TINY_MAILBOX` | Uncommon | Shared | not implemented | — |  |
| Toasty Mittens | `TOASTY_MITTENS` | Ancient | Event | not implemented | — |  |
| Toolbox | `TOOLBOX` | Shop | Shared | not implemented | — |  |
| Tormentous Collar | `TORMENTOUS_COLLAR` | Event | Event | not implemented | — |  |
| Touch of Orobas | `TOUCH_OF_OROBAS` | Ancient | Event | not implemented | — |  |
| Tough Bandages | `TOUGH_BANDAGES` | Rare | Silent | implemented | [ToughBandagesStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/ToughBandagesStat.cs) |  |
| Toxic Egg | `TOXIC_EGG` | Rare | Shared | not implemented | — |  |
| Toy Box | `TOY_BOX` | Ancient | Event | not implemented | — |  |
| Tri-Boomerang | `TRI_BOOMERANG` | Ancient | Event | not implemented | — |  |
| Tungsten Rod | `TUNGSTEN_ROD` | Rare | Shared | implemented | [TungstenRodStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/TungstenRodStat.cs) |  |
| Tuning Fork | `TUNING_FORK` | Uncommon | Shared | not implemented | — |  |
| Twine | `TWINE` | Rare | Fool | not implemented | — |  |
| Twisted Funnel | `TWISTED_FUNNEL` | Uncommon | Silent | not implemented | — |  |
| Unceasing Top | `UNCEASING_TOP` | Rare | Shared | implemented | [UnceasingTopStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/UnceasingTopStat.cs) |  |
| Undying Sigil | `UNDYING_SIGIL` | Shop | Necrobinder | not implemented | — |  |
| Unsettling Lamp | `UNSETTLING_LAMP` | Rare | Shared | not implemented | — |  |
| Vajra | `VAJRA` | Common | Shared | not implemented | — |  |
| Vambrace | `VAMBRACE` | Uncommon | Shared | not implemented | — |  |
| Velvet Choker | `VELVET_CHOKER` | Ancient | Event | not implemented | — |  |
| Venerable Tea Set | `VENERABLE_TEA_SET` | Common | Shared | implemented | [VenerableTeaSetStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/VenerableTeaSetStat.cs) |  |
| Venerable Tea Set??? | `FAKE_VENERABLE_TEA_SET` | Event | Event | implemented | [FakeVenerableTeaSetStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/FakeVenerableTeaSetStat.cs) |  |
| Very Hot Cocoa | `VERY_HOT_COCOA` | Ancient | Shared | not implemented | — |  |
| Vexing Puzzlebox | `VEXING_PUZZLEBOX` | Rare | Shared | not implemented | — |  |
| Vitruvian Minion | `VITRUVIAN_MINION` | Shop | Regent | not implemented | — |  |
| War Hammer | `WAR_HAMMER` | Ancient | Event | not implemented | — |  |
| War Paint | `WAR_PAINT` | Common | Shared | implemented | [WarPaintStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/WarPaintStat.cs) |  |
| Whetstone | `WHETSTONE` | Common | Shared | implemented | [WhetstoneStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/WhetstoneStat.cs) |  |
| Whispering Earring | `WHISPERING_EARRING` | Ancient | Event | not implemented | — |  |
| White Beast Statue | `WHITE_BEAST_STATUE` | Rare | Shared | implemented | [WhiteBeastStatueStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/WhiteBeastStatueStat.cs) |  |
| White Star | `WHITE_STAR` | Rare | Shared | not implemented | — |  |
| Whittling Knife | `WHITTLING_KNIFE` | Uncommon | Fool | not implemented | — |  |
| Wing Charm | `WING_CHARM` | Shop | Shared | not implemented | — |  |
| Winged Boots | `WINGED_BOOTS` | Ancient | Event | implemented | [WingedBootsStat.cs](SlayTheRelicsExporter/src/RelicStats/Relics/WingedBootsStat.cs) |  |
| Wongo Customer Appreciation Badge | `WONGO_CUSTOMER_APPRECIATION_BADGE` | Event | Event | not implemented | — |  |
| Wongo's Mystery Ticket | `WONGOS_MYSTERY_TICKET` | Event | Event | not implemented | — |  |
| Wuppy | `WUPPY` | Event | Event | not implemented | — |  |
| Yummy Cookie | `YUMMY_COOKIE` | Ancient | Event | not implemented | — |  |
