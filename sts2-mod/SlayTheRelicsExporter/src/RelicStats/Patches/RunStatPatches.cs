// Derived in part from StsRelicStats (MIT License, Copyright (c) 2020 ForgottenArbiter). See LICENSE-RelicStats.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using HarmonyLib;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Merchant;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Potions;
using MegaCrit.Sts2.Core.Entities.RestSite;
using MegaCrit.Sts2.Core.Hooks;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Relics;
using MegaCrit.Sts2.Core.Nodes.CommonUi;
using MegaCrit.Sts2.Core.Odds;
using MegaCrit.Sts2.Core.Random;
using MegaCrit.Sts2.Core.Rewards;
using MegaCrit.Sts2.Core.Rooms;
using MegaCrit.Sts2.Core.Runs;
using SlayTheRelicsExporter.RelicStats.Core;

namespace SlayTheRelicsExporter.RelicStats.Patches;

internal static class RunStatPatches
{
    internal readonly struct ValueSnapshot
    {
        public Player Owner { get; }
        public string RelicEntry { get; }
        public int Before { get; }

        public ValueSnapshot(Player owner, string relicEntry, int before)
        {
            Owner = owner;
            RelicEntry = relicEntry;
            Before = before;
        }
    }

    private static ValueSnapshot? BeginHpSnapshot(Player? owner, string relicEntry)
    {
        if (owner == null || !RunManager.Instance.IsInProgress)
            return null;
        return new ValueSnapshot(owner, relicEntry, owner.Creature.CurrentHp);
    }

    private static void FinishHpSnapshot(ValueSnapshot? snapshot, ref Task __result)
    {
        if (snapshot == null) return;
        var s = snapshot.Value;
        __result = AsyncTaskTracker.WrapTask(__result, () =>
        {
            int gained = Math.Max(0, s.Owner.Creature.CurrentHp - s.Before);
            RelicStatsManager.ActiveRunStore.IncrementAmount(s.Owner.NetId, s.RelicEntry, gained);
        });
    }

    private static ValueSnapshot? BeginGoldSnapshot(Player? owner, string relicEntry)
    {
        if (owner == null || !RunManager.Instance.IsInProgress)
            return null;
        return new ValueSnapshot(owner, relicEntry, owner.Gold);
    }

    private static void FinishGoldSnapshot(ValueSnapshot? snapshot, ref Task __result)
    {
        if (snapshot == null) return;
        var s = snapshot.Value;
        __result = AsyncTaskTracker.WrapTask(__result, () =>
        {
            int gained = Math.Max(0, s.Owner.Gold - s.Before);
            RelicStatsManager.ActiveRunStore.IncrementAmount(s.Owner.NetId, s.RelicEntry, gained);
        });
    }

    // -------------------------------------------------------------------------
    // Out-of-Combat Healing & Max HP Relics
    // -------------------------------------------------------------------------

    [HarmonyPatch(typeof(MealTicket), nameof(MealTicket.AfterRoomEntered), new[] { typeof(AbstractRoom) })]
    private static class MealTicketPatch
    {
        [HarmonyPrefix]
        private static void Prefix(MealTicket __instance, out ValueSnapshot? __state) =>
            __state = BeginHpSnapshot(RelicStatsManager.TryGetRelicOwner(__instance), RelicStatIds.MealTicket);

        [HarmonyPostfix]
        private static void Postfix(ValueSnapshot? __state, ref Task __result) =>
            FinishHpSnapshot(__state, ref __result);
    }

    [HarmonyPatch(typeof(EternalFeather), nameof(EternalFeather.AfterRoomEntered), new[] { typeof(AbstractRoom) })]
    private static class EternalFeatherPatch
    {
        [HarmonyPrefix]
        private static void Prefix(EternalFeather __instance, out ValueSnapshot? __state) =>
            __state = BeginHpSnapshot(RelicStatsManager.TryGetRelicOwner(__instance), RelicStatIds.EternalFeather);

        [HarmonyPostfix]
        private static void Postfix(ValueSnapshot? __state, ref Task __result) =>
            FinishHpSnapshot(__state, ref __result);
    }

    [HarmonyPatch(typeof(HealRestSiteOption), nameof(HealRestSiteOption.ExecuteRestSiteHeal), new[] { typeof(Player), typeof(bool) })]
    private static class RegalPillowPatch
    {
        [HarmonyPrefix]
        private static void Prefix(Player player, out (Player Player, int HpBefore, int BaseHealCap)? __state)
        {
            if (!RunManager.Instance.IsInProgress || !player.Relics.Any(r => r is RegalPillow))
            {
                __state = null;
                return;
            }

            int hpBefore = player.Creature.CurrentHp;
            int baseHealCap = Math.Min(
                Math.Max(0, player.Creature.MaxHp - hpBefore),
                (int)HealRestSiteOption.GetBaseHealAmount(player.Creature));
            __state = (player, hpBefore, baseHealCap);
        }

        [HarmonyPostfix]
        private static void Postfix((Player Player, int HpBefore, int BaseHealCap)? __state, ref Task __result)
        {
            if (__state == null) return;
            var (player, hpBefore, baseHealCap) = __state.Value;
            __result = AsyncTaskTracker.WrapTask(__result, () =>
            {
                int actualHealed = Math.Max(0, player.Creature.CurrentHp - hpBefore);
                int extra = Math.Max(0, actualHealed - baseHealCap);
                RelicStatsManager.ActiveRunStore.IncrementAmount(player.NetId, RelicStatIds.RegalPillow, extra);
            });
        }
    }

    [HarmonyPatch(typeof(LeesWaffle), nameof(LeesWaffle.AfterObtained))]
    private static class LeesWafflePatch
    {
        [HarmonyPrefix]
        private static void Prefix(LeesWaffle __instance, out ValueSnapshot? __state) =>
            __state = BeginHpSnapshot(RelicStatsManager.TryGetRelicOwner(__instance), RelicStatIds.LeesWaffle);

        [HarmonyPostfix]
        private static void Postfix(ValueSnapshot? __state, ref Task __result) =>
            FinishHpSnapshot(__state, ref __result);
    }

    [HarmonyPatch(typeof(FakeLeesWaffle), nameof(FakeLeesWaffle.AfterObtained))]
    private static class FakeLeesWafflePatch
    {
        [HarmonyPrefix]
        private static void Prefix(FakeLeesWaffle __instance, out ValueSnapshot? __state) =>
            __state = BeginHpSnapshot(RelicStatsManager.TryGetRelicOwner(__instance), RelicStatIds.FakeLeesWaffle);

        [HarmonyPostfix]
        private static void Postfix(ValueSnapshot? __state, ref Task __result) =>
            FinishHpSnapshot(__state, ref __result);
    }

    [HarmonyPatch(typeof(DarkstonePeriapt), nameof(DarkstonePeriapt.AfterCardChangedPiles), new[]
    {
        typeof(CardModel),
        typeof(PileType),
        typeof(AbstractModel),
    })]
    private static class DarkstonePeriaptPatch
    {
        [HarmonyPrefix]
        private static void Prefix(DarkstonePeriapt __instance, out ValueSnapshot? __state)
        {
            var owner = RelicStatsManager.TryGetRelicOwner(__instance);
            __state = owner != null && RunManager.Instance.IsInProgress
                ? new ValueSnapshot(owner, RelicStatIds.DarkstonePeriapt, owner.Creature.MaxHp)
                : null;
        }

        [HarmonyPostfix]
        private static void Postfix(ValueSnapshot? __state, ref Task __result)
        {
            if (__state == null) return;
            var s = __state.Value;
            __result = AsyncTaskTracker.WrapTask(__result, () =>
            {
                int gained = Math.Max(0, s.Owner.Creature.MaxHp - s.Before);
                RelicStatsManager.ActiveRunStore.IncrementAmount(s.Owner.NetId, RelicStatIds.DarkstonePeriapt, gained);
            });
        }
    }

    // -------------------------------------------------------------------------
    // Gold & Shop Relics
    // -------------------------------------------------------------------------

    [HarmonyPatch(typeof(MawBank), nameof(MawBank.AfterRoomEntered), new[] { typeof(AbstractRoom) })]
    private static class MawBankPatch
    {
        [HarmonyPrefix]
        private static void Prefix(MawBank __instance, out ValueSnapshot? __state) =>
            __state = BeginGoldSnapshot(RelicStatsManager.TryGetRelicOwner(__instance), RelicStatIds.MawBank);

        [HarmonyPostfix]
        private static void Postfix(ValueSnapshot? __state, ref Task __result) =>
            FinishGoldSnapshot(__state, ref __result);
    }

    [HarmonyPatch(typeof(LuckyFysh), nameof(LuckyFysh.AfterCardChangedPiles), new[]
    {
        typeof(CardModel),
        typeof(PileType),
        typeof(AbstractModel),
    })]
    private static class LuckyFyshPatch
    {
        [HarmonyPrefix]
        private static void Prefix(LuckyFysh __instance, out ValueSnapshot? __state) =>
            __state = BeginGoldSnapshot(RelicStatsManager.TryGetRelicOwner(__instance), RelicStatIds.LuckyFysh);

        [HarmonyPostfix]
        private static void Postfix(ValueSnapshot? __state, ref Task __result) =>
            FinishGoldSnapshot(__state, ref __result);
    }

    [HarmonyPatch(typeof(Ectoplasm))]
    private static class EctoplasmPatches
    {
        private static readonly ConditionalWeakTable<Ectoplasm, StrongBox<int>> PendingGoldLost = new();

        [HarmonyPostfix]
        [HarmonyPatch(nameof(Ectoplasm.ModifyGoldGained), new[] { typeof(Player), typeof(decimal) })]
        private static void ModifyPostfix(Ectoplasm __instance, Player player, decimal amount, decimal __result)
        {
            var owner = RelicStatsManager.TryGetRelicOwner(__instance);
            if (owner == null || player != owner) return;

            int lost = (int)Math.Max(0m, amount - __result);
            PendingGoldLost.GetOrCreateValue(__instance).Value = lost;
        }

        [HarmonyPostfix]
        [HarmonyPatch(nameof(Ectoplasm.AfterModifyingGoldGained), new[] { typeof(Player), typeof(decimal) })]
        private static void AfterModifyingPostfix(Ectoplasm __instance, Player player)
        {
            if (!RunManager.Instance.IsInProgress) return;
            var owner = RelicStatsManager.TryGetRelicOwner(__instance);
            if (owner == null || player != owner) return;
            if (!PendingGoldLost.TryGetValue(__instance, out var box) || box.Value <= 0) return;

            RelicStatsManager.ActiveRunStore.IncrementAmount(owner.NetId, RelicStatIds.Ectoplasm, box.Value);
            box.Value = 0;
        }
    }

    [HarmonyPatch(typeof(MerchantEntry), nameof(MerchantEntry.OnTryPurchaseUnsynchronized), new[] { typeof(MerchantInventory), typeof(bool) })]
    private static class MerchantEntryBaseCostCapturePatch
    {
        private static readonly FieldInfo? CostField = AccessTools.Field(typeof(MerchantEntry), "_cost");
        internal static readonly ConditionalWeakTable<MerchantEntry, StrongBox<int>> CapturedBaseCost = new();

        [HarmonyPrefix]
        private static void Prefix(MerchantEntry __instance, bool ignoreCost)
        {
            if (ignoreCost)
            {
                CapturedBaseCost.Remove(__instance);
                return;
            }

            if (CostField?.GetValue(__instance) is int baseCost)
            {
                CapturedBaseCost.GetOrCreateValue(__instance).Value = baseCost;
            }
        }
    }

    [HarmonyPatch(typeof(Hook), nameof(Hook.AfterItemPurchased), new[] { typeof(IRunState), typeof(Player), typeof(MerchantEntry), typeof(int) })]
    private static class ShopDiscountPatch
    {
        [HarmonyPostfix]
        private static void Postfix(Player player, MerchantEntry itemPurchased, int goldSpent, ref Task __result)
        {
            if (!RunManager.Instance.IsInProgress) return;
            if (player.RunState.CurrentRoom is not MerchantRoom) return;
            if (!player.Relics.Any(r => r is MembershipCard || r is TheCourier))
                return;

            if (!MerchantEntryBaseCostCapturePatch.CapturedBaseCost.TryGetValue(itemPurchased, out var box))
                return;

            int baseCost = box.Value;
            MerchantEntryBaseCostCapturePatch.CapturedBaseCost.Remove(itemPurchased);

            int saved = Math.Max(0, baseCost - goldSpent);
            if (saved <= 0) return;

            __result = AsyncTaskTracker.WrapTask(__result, () =>
            {
                RelicStatsManager.ActiveRunStore.IncrementAmount(player.NetId, RelicStatIds.MembershipCard, saved);
            });
        }
    }

    // -------------------------------------------------------------------------
    // Rewards, Potions & Map Relics
    // -------------------------------------------------------------------------

    [HarmonyPatch(typeof(BlackStar), nameof(BlackStar.TryModifyRewards), new[] { typeof(Player), typeof(List<Reward>), typeof(AbstractRoom) })]
    private static class BlackStarPatch
    {
        [HarmonyPostfix]
        private static void Postfix(BlackStar __instance, bool __result)
        {
            if (!__result || !RunManager.Instance.IsInProgress) return;
            var owner = RelicStatsManager.TryGetRelicOwner(__instance);
            if (owner != null)
            {
                RelicStatsManager.ActiveRunStore.IncrementAmount(owner.NetId, RelicStatIds.BlackStar);
            }
        }
    }

    [HarmonyPatch(typeof(PrayerWheel), nameof(PrayerWheel.TryModifyRewards), new[] { typeof(Player), typeof(List<Reward>), typeof(AbstractRoom) })]
    private static class PrayerWheelPatch
    {
        [HarmonyPostfix]
        private static void Postfix(PrayerWheel __instance, bool __result)
        {
            if (!__result || !RunManager.Instance.IsInProgress) return;
            var owner = RelicStatsManager.TryGetRelicOwner(__instance);
            if (owner != null)
            {
                RelicStatsManager.ActiveRunStore.IncrementAmount(owner.NetId, RelicStatIds.PrayerWheel);
            }
        }
    }

    [HarmonyPatch(typeof(DreamCatcher), nameof(DreamCatcher.TryModifyRestSiteHealRewards), new[] { typeof(Player), typeof(List<Reward>), typeof(bool) })]
    private static class DreamCatcherPatch
    {
        [HarmonyPostfix]
        private static void Postfix(DreamCatcher __instance, bool __result)
        {
            if (!__result || !RunManager.Instance.IsInProgress) return;
            var owner = RelicStatsManager.TryGetRelicOwner(__instance);
            if (owner != null)
            {
                RelicStatsManager.ActiveRunStore.IncrementAmount(owner.NetId, RelicStatIds.DreamCatcher);
            }
        }
    }

    [HarmonyPatch(typeof(PotionRewardOdds), nameof(PotionRewardOdds.Roll), new[] { typeof(Player), typeof(RoomType) })]
    private static class WhiteBeastStatueOddsPatch
    {
        [HarmonyPrefix]
        private static void Prefix(PotionRewardOdds __instance, Player player, RoomType roomType)
        {
            if (!RunManager.Instance.IsInProgress) return;
            if (!roomType.IsCombatRoom()) return;
            if (!player.Relics.Any(r => r is WhiteBeastStatue)) return;

            var tracker = RelicStatsManager.ActiveRunStore.GetOrCreateWhiteBeastTracker(player.NetId);
            if (!tracker.Initialized)
            {
                tracker.CaptureInitial(__instance.CurrentValue);
            }
            tracker.RecordCombatRoll(roomType == RoomType.Elite, hasWhiteBeast: true);
        }
    }

    [HarmonyPatch(typeof(PotionCmd), nameof(PotionCmd.TryToProcure), new[] { typeof(PotionModel), typeof(Player), typeof(int) })]
    private static class SozuPatch
    {
        [HarmonyPostfix]
        private static void Postfix(Player player, ref Task<PotionProcureResult> __result)
        {
            if (!RunManager.Instance.IsInProgress || !player.Relics.Any(r => r is Sozu))
                return;

            __result = AsyncTaskTracker.WrapTask(__result, res =>
            {
                if (!res.success && res.failureReason == PotionProcureFailureReason.NotAllowed)
                {
                    RelicStatsManager.ActiveRunStore.IncrementAmount(player.NetId, RelicStatIds.Sozu);
                }
            });
        }
    }

    private static readonly ConditionalWeakTable<PotionReward, StrongBox<ulong>> CauldronRewards = new();

    [HarmonyPatch(typeof(Cauldron), "GenerateRewards")]
    private static class CauldronGenerateRewardsPatch
    {
        [HarmonyPostfix]
        private static void Postfix(Cauldron __instance, List<Reward> __result)
        {
            var owner = RelicStatsManager.TryGetRelicOwner(__instance);
            if (owner == null) return;

            foreach (var reward in __result.OfType<PotionReward>())
            {
                CauldronRewards.AddOrUpdate(reward, new StrongBox<ulong>(owner.NetId));
            }
        }
    }

    [HarmonyPatch(typeof(PotionReward), "OnSelect")]
    private static class CauldronPotionSelectPatch
    {
        [HarmonyPostfix]
        private static void Postfix(PotionReward __instance, ref Task<bool> __result)
        {
            if (!CauldronRewards.TryGetValue(__instance, out var box))
                return;

            ulong ownerId = box.Value;
            __result = AsyncTaskTracker.WrapTask(__result, taken =>
            {
                if (taken && __instance.ClaimedPotion != null && RunManager.Instance.IsInProgress)
                {
                    RelicStatsManager.ActiveRunStore.IncrementAmount(ownerId, RelicStatIds.Cauldron);
                }
            });
        }
    }

    [HarmonyPatch(typeof(UnknownMapPointOdds), nameof(UnknownMapPointOdds.Roll), new[] { typeof(IEnumerable<RoomType>), typeof(IRunState) })]
    private static class JuzuBraceletPatch
    {
        private static readonly FieldInfo? NonEventOddsField = AccessTools.Field(typeof(UnknownMapPointOdds), "_nonEventOdds");
        private static readonly FieldInfo? RngField = AccessTools.Field(typeof(UnknownMapPointOdds), "_rng");

        [HarmonyPrefix]
        private static void Prefix(UnknownMapPointOdds __instance, IEnumerable<RoomType> blacklist, IRunState runState)
        {
            if (!RunManager.Instance.IsInProgress) return;
            if (runState.UnlockState.NumberOfRuns == 0) return;

            var juzuOwners = runState.Players
                .Where(p => p.Relics.Any(r => r is JuzuBracelet))
                .ToList();
            if (juzuOwners.Count == 0) return;

            if (NonEventOddsField?.GetValue(__instance) is not Dictionary<RoomType, float> nonEventOdds)
                return;
            if (RngField?.GetValue(__instance) is not Rng rng)
                return;

            var preJuzuTypes = nonEventOdds.Keys
                .Append(RoomType.Event)
                .Except(blacklist)
                .ToHashSet();

            bool couldRollMonster = preJuzuTypes.Contains(RoomType.Monster) &&
                                    nonEventOdds.TryGetValue(RoomType.Monster, out float mOdd) && mOdd > 0f;
            bool couldRollElite = preJuzuTypes.Contains(RoomType.Elite) &&
                                  nonEventOdds.TryGetValue(RoomType.Elite, out float eOdd) && eOdd > 0f;
            if (!couldRollMonster && !couldRollElite)
                return;

            // Clone RNG state so the real Rng counter is never mutated.
            float peekRoll = new Rng(rng.ToSerializable()).NextFloat();
            RoomType rolledWithoutJuzu = preJuzuTypes.Contains(RoomType.Event)
                ? RoomType.Event
                : preJuzuTypes.Order().First();

            float cumulative = 0f;
            foreach (var (roomType, odd) in nonEventOdds)
            {
                if (preJuzuTypes.Contains(roomType) && !(odd < 0f))
                {
                    cumulative += odd;
                    if (peekRoll <= cumulative)
                    {
                        rolledWithoutJuzu = roomType;
                        break;
                    }
                }
            }

            if (rolledWithoutJuzu == RoomType.Monster || rolledWithoutJuzu == RoomType.Elite)
            {
                foreach (var owner in juzuOwners)
                {
                    RelicStatsManager.ActiveRunStore.IncrementAmount(owner.NetId, RelicStatIds.JuzuBracelet);
                }
            }
        }
    }

    // -------------------------------------------------------------------------
    // Rest Site, Charges & Pickup Card-List Relics
    // -------------------------------------------------------------------------

    private static readonly PropertyInfo? RestSiteOptionOwnerProp = AccessTools.Property(typeof(RestSiteOption), "Owner");

    [HarmonyPatch(typeof(DigRestSiteOption), nameof(DigRestSiteOption.OnSelect))]
    private static class ShovelPatch
    {
        [HarmonyPostfix]
        private static void Postfix(DigRestSiteOption __instance, ref Task<bool> __result)
        {
            if (RestSiteOptionOwnerProp?.GetValue(__instance) is not Player owner || !RunManager.Instance.IsInProgress)
                return;

            __result = AsyncTaskTracker.WrapTask(__result, success =>
            {
                if (success)
                {
                    RelicStatsManager.ActiveRunStore.IncrementAmount(owner.NetId, RelicStatIds.Shovel);
                }
            });
        }
    }

    [HarmonyPatch(typeof(LiftRestSiteOption), nameof(LiftRestSiteOption.OnSelect))]
    private static class GiryaPatch
    {
        [HarmonyPostfix]
        private static void Postfix(LiftRestSiteOption __instance, ref Task<bool> __result)
        {
            if (RestSiteOptionOwnerProp?.GetValue(__instance) is not Player owner || !RunManager.Instance.IsInProgress)
                return;

            __result = AsyncTaskTracker.WrapTask(__result, success =>
            {
                if (success)
                {
                    var girya = owner.GetRelic<Girya>();
                    if (girya != null)
                    {
                        RelicStatsManager.ActiveRunStore.SetMaxAmount(owner.NetId, RelicStatIds.Girya, girya.TimesLifted);
                    }
                }
            });
        }
    }

    [HarmonyPatch(typeof(WingedBoots), nameof(WingedBoots.TimesUsed), MethodType.Setter)]
    private static class WingedBootsPatch
    {
        [HarmonyPostfix]
        private static void Postfix(WingedBoots __instance, int value)
        {
            if (!RunManager.Instance.IsInProgress) return;
            var owner = RelicStatsManager.TryGetRelicOwner(__instance);
            if (owner != null)
            {
                RelicStatsManager.ActiveRunStore.SetMaxAmount(owner.NetId, RelicStatIds.WingedBoots, value);
            }
        }
    }

    [HarmonyPatch(typeof(PandorasBox), nameof(PandorasBox.AfterObtained))]
    private static class PandorasBoxPatch
    {
        [HarmonyPrefix]
        private static void Prefix(PandorasBox __instance, out ActionScope? __state)
        {
            var owner = RelicStatsManager.TryGetRelicOwner(__instance);
            __state = owner != null && RunManager.Instance.IsInProgress
                ? AsyncTaskTracker.PushScope(owner.NetId, RelicStatIds.PandorasBox, ActionScopeKind.Upgrade)
                : null;
        }

        [HarmonyPostfix]
        private static void Postfix(ActionScope? __state, ref Task __result)
        {
            if (__state == null) return;
            var scope = __state;
            scope.CardNames ??= new List<string>();
            AsyncTaskTracker.PopScope(scope);
            __result = AsyncTaskTracker.WrapTask(__result, () =>
            {
                if (scope.CardNames != null && scope.CardNames.Count > 0)
                {
                    RelicStatsManager.ActiveRunStore.SetCards(scope.PlayerId, RelicStatIds.PandorasBox, scope.CardNames);
                }
            });
        }
    }

    [HarmonyPatch(typeof(Astrolabe), nameof(Astrolabe.AfterObtained))]
    private static class AstrolabePatch
    {
        [HarmonyPrefix]
        private static void Prefix(Astrolabe __instance, out ActionScope? __state)
        {
            var owner = RelicStatsManager.TryGetRelicOwner(__instance);
            __state = owner != null && RunManager.Instance.IsInProgress
                ? AsyncTaskTracker.PushScope(owner.NetId, RelicStatIds.Astrolabe, ActionScopeKind.Upgrade)
                : null;
        }

        [HarmonyPostfix]
        private static void Postfix(ActionScope? __state, ref Task __result)
        {
            if (__state == null) return;
            var scope = __state;
            scope.CardNames ??= new List<string>();
            AsyncTaskTracker.PopScope(scope);
            __result = AsyncTaskTracker.WrapTask(__result, () =>
            {
                if (scope.CardNames != null && scope.CardNames.Count > 0)
                {
                    RelicStatsManager.ActiveRunStore.SetCards(scope.PlayerId, RelicStatIds.Astrolabe, scope.CardNames);
                }
            });
        }
    }

    [HarmonyPatch(typeof(CardCmd), nameof(CardCmd.Transform), new[] { typeof(IEnumerable<CardTransformation>), typeof(Rng), typeof(CardPreviewStyle) })]
    private static class CardCmdTransformObserver
    {
        [HarmonyPrefix]
        private static void Prefix(out ActionScope? __state)
        {
            var scope = AsyncTaskTracker.FindScope(ActionScopeKind.Upgrade);
            __state = scope != null && (scope.RelicEntry == RelicStatIds.PandorasBox || scope.RelicEntry == RelicStatIds.Astrolabe)
                ? scope
                : null;
        }

        [HarmonyPostfix]
        private static void Postfix(ActionScope? __state, ref Task<IEnumerable<CardPileAddResult>> __result)
        {
            if (__state == null) return;
            var scope = __state;
            __result = AsyncTaskTracker.WrapTask(__result, results =>
            {
                scope.CardNames ??= new List<string>();
                foreach (var r in results)
                {
                    if (r.success && r.cardAdded != null)
                    {
                        scope.CardNames.Add(r.cardAdded.Title);
                    }
                }
            });
        }
    }

    [HarmonyPatch(typeof(Whetstone), nameof(Whetstone.AfterObtained))]
    private static class WhetstonePatch
    {
        [HarmonyPrefix]
        private static void Prefix(Whetstone __instance, out ActionScope? __state)
        {
            var owner = RelicStatsManager.TryGetRelicOwner(__instance);
            __state = owner != null && RunManager.Instance.IsInProgress
                ? AsyncTaskTracker.PushScope(owner.NetId, RelicStatIds.Whetstone, ActionScopeKind.Upgrade)
                : null;
        }

        [HarmonyPostfix]
        private static void Postfix(ActionScope? __state)
        {
            if (__state == null) return;
            AsyncTaskTracker.PopScope(__state);
            if (__state.CardNames != null && __state.CardNames.Count > 0)
            {
                RelicStatsManager.ActiveRunStore.SetCards(__state.PlayerId, RelicStatIds.Whetstone, __state.CardNames);
            }
        }
    }

    [HarmonyPatch(typeof(WarPaint), nameof(WarPaint.AfterObtained))]
    private static class WarPaintPatch
    {
        [HarmonyPrefix]
        private static void Prefix(WarPaint __instance, out ActionScope? __state)
        {
            var owner = RelicStatsManager.TryGetRelicOwner(__instance);
            __state = owner != null && RunManager.Instance.IsInProgress
                ? AsyncTaskTracker.PushScope(owner.NetId, RelicStatIds.WarPaint, ActionScopeKind.Upgrade)
                : null;
        }

        [HarmonyPostfix]
        private static void Postfix(ActionScope? __state)
        {
            if (__state == null) return;
            AsyncTaskTracker.PopScope(__state);
            if (__state.CardNames != null && __state.CardNames.Count > 0)
            {
                RelicStatsManager.ActiveRunStore.SetCards(__state.PlayerId, RelicStatIds.WarPaint, __state.CardNames);
            }
        }
    }

    [HarmonyPatch(typeof(CardCmd), nameof(CardCmd.Upgrade), new[] { typeof(IEnumerable<CardModel>), typeof(CardPreviewStyle) })]
    private static class CardCmdUpgradeObserver
    {
        [HarmonyPrefix]
        private static void Prefix(IEnumerable<CardModel> cards, out List<CardModel>? __state)
        {
            var scope = AsyncTaskTracker.FindScope(ActionScopeKind.Upgrade);
            if (scope == null || (scope.RelicEntry != RelicStatIds.Whetstone && scope.RelicEntry != RelicStatIds.WarPaint))
            {
                __state = null;
                return;
            }

            __state = cards.Where(c => c.IsUpgradable).ToList();
        }

        [HarmonyPostfix]
        private static void Postfix(List<CardModel>? __state)
        {
            if (__state == null || __state.Count == 0) return;

            var scope = AsyncTaskTracker.FindScope(ActionScopeKind.Upgrade);
            if (scope == null || (scope.RelicEntry != RelicStatIds.Whetstone && scope.RelicEntry != RelicStatIds.WarPaint))
                return;

            scope.CardNames ??= new List<string>();
            foreach (var card in __state)
            {
                scope.CardNames.Add(card.Title);
            }
        }
    }
}
