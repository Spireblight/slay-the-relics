// Derived in part from StsRelicStats (MIT License, Copyright (c) 2020 ForgottenArbiter). See LICENSE-RelicStats.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using HarmonyLib;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Hooks;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Orbs;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Models.Relics;
using MegaCrit.Sts2.Core.Rooms;
using MegaCrit.Sts2.Core.Runs;
using MegaCrit.Sts2.Core.ValueProps;
using SlayTheRelicsExporter.RelicStats.Core;

namespace SlayTheRelicsExporter.RelicStats.Patches;

internal static class CombatStatPatches
{
    internal readonly struct HpSnapshot
    {
        public Player Owner { get; }
        public string RelicEntry { get; }
        public int HpBefore { get; }

        public HpSnapshot(Player owner, string relicEntry, int hpBefore)
        {
            Owner = owner;
            RelicEntry = relicEntry;
            HpBefore = hpBefore;
        }
    }

    private static ActionScope? BeginScope(Player? owner, string relicEntry, ActionScopeKind kind)
    {
        if (owner == null || !RunManager.Instance.IsInProgress)
            return null;
        return AsyncTaskTracker.PushScope(owner.NetId, relicEntry, kind);
    }

    private static void FinishScopedIntHook(ActionScope? scope, ref Task __result)
    {
        if (scope == null) return;
        AsyncTaskTracker.PopScope(scope);
        __result = AsyncTaskTracker.WrapTask(__result, () =>
        {
            RelicStatsManager.ActiveRunStore.IncrementAmount(scope.PlayerId, scope.RelicEntry, scope.IntAccum);
        });
    }

    private static HpSnapshot? BeginHpSnapshot(Player? owner, string relicEntry)
    {
        if (owner == null || !RunManager.Instance.IsInProgress)
            return null;
        return new HpSnapshot(owner, relicEntry, owner.Creature.CurrentHp);
    }

    private static void FinishHpSnapshot(HpSnapshot? snapshot, ref Task __result)
    {
        if (snapshot == null) return;
        var s = snapshot.Value;
        __result = AsyncTaskTracker.WrapTask(__result, () =>
        {
            int gained = Math.Max(0, s.Owner.Creature.CurrentHp - s.HpBefore);
            RelicStatsManager.ActiveRunStore.IncrementAmount(s.Owner.NetId, s.RelicEntry, gained);
        });
    }

    // -------------------------------------------------------------------------
    // Scoped Command Observers (capture active scope in Prefix before await!)
    // -------------------------------------------------------------------------

    [HarmonyPatch(typeof(CreatureCmd), nameof(CreatureCmd.Damage), new[]
    {
        typeof(PlayerChoiceContext),
        typeof(IEnumerable<DamageTargetData>),
        typeof(decimal),
        typeof(ValueProp),
        typeof(Creature),
        typeof(CardModel),
        typeof(CardPlay),
        typeof(ModifyDamageHookType),
    })]
    private static class CreatureCmdDamageObserver
    {
        [HarmonyPrefix]
        private static void Prefix(out ActionScope? __state) =>
            __state = AsyncTaskTracker.FindScope(ActionScopeKind.Damage);

        [HarmonyPostfix]
        private static void Postfix(ActionScope? __state, ref Task<IEnumerable<DamageResult>> __result)
        {
            if (__state == null) return;
            var scope = __state;
            __result = AsyncTaskTracker.WrapTask(__result, results =>
            {
                foreach (var r in results)
                {
                    if (r.UnblockedDamage > 0)
                    {
                        scope.IntAccum += r.UnblockedDamage;
                    }
                }
            });
        }
    }

    [HarmonyPatch(typeof(CreatureCmd), nameof(CreatureCmd.GainBlock), new[]
    {
        typeof(Creature),
        typeof(decimal),
        typeof(ValueProp),
        typeof(CardPlay),
        typeof(bool),
    })]
    private static class CreatureCmdGainBlockObserver
    {
        [HarmonyPrefix]
        private static void Prefix(out ActionScope? __state) =>
            __state = AsyncTaskTracker.FindScope(ActionScopeKind.Block);

        [HarmonyPostfix]
        private static void Postfix(ActionScope? __state, ref Task<decimal> __result)
        {
            if (__state == null) return;
            var scope = __state;
            __result = AsyncTaskTracker.WrapTask(__result, gained =>
            {
                if (gained > 0m)
                {
                    scope.IntAccum += (int)gained;
                }
            });
        }
    }

    [HarmonyPatch(typeof(PlayerCmd), nameof(PlayerCmd.GainEnergy), new[] { typeof(decimal), typeof(Player) })]
    private static class PlayerCmdGainEnergyObserver
    {
        [HarmonyPrefix]
        private static void Prefix(Player player, out (ActionScope Scope, int EnergyBefore)? __state)
        {
            var scope = AsyncTaskTracker.FindScope(ActionScopeKind.Energy)
                        ?? AsyncTaskTracker.FindScope(ActionScopeKind.GremlinHorn);
            if (scope == null || player.PlayerCombatState == null)
            {
                __state = null;
                return;
            }
            __state = (scope, player.PlayerCombatState.Energy);
        }

        [HarmonyPostfix]
        private static void Postfix(Player player, (ActionScope Scope, int EnergyBefore)? __state, ref Task __result)
        {
            if (__state == null) return;
            var (scope, before) = __state.Value;
            __result = AsyncTaskTracker.WrapTask(__result, () =>
            {
                int gained = Math.Max(0, (player.PlayerCombatState?.Energy ?? before) - before);
                if (scope.Kind == ActionScopeKind.GremlinHorn)
                {
                    scope.SecondaryAccum += gained;
                }
                else
                {
                    scope.IntAccum += gained;
                }
            });
        }
    }

    [HarmonyPatch(typeof(CardPileCmd), nameof(CardPileCmd.Draw), new[]
    {
        typeof(PlayerChoiceContext),
        typeof(decimal),
        typeof(Player),
        typeof(bool),
    })]
    private static class CardPileCmdDrawObserver
    {
        [HarmonyPrefix]
        private static void Prefix(
            Player player,
            bool fromHandDraw,
            out (ActionScope? DrawScope, HandDrawTurnContext? TurnHandDraw) __state)
        {
            var drawScope = AsyncTaskTracker.FindScope(ActionScopeKind.Draw)
                            ?? AsyncTaskTracker.FindScope(ActionScopeKind.GremlinHorn);
            var turnHandDraw = fromHandDraw ? AsyncTaskTracker.ActiveHandDraw : null;
            if (turnHandDraw != null && turnHandDraw.PlayerId != player.NetId)
                turnHandDraw = null;

            __state = (drawScope, turnHandDraw);
        }

        [HarmonyPostfix]
        private static void Postfix(
            Player player,
            (ActionScope? DrawScope, HandDrawTurnContext? TurnHandDraw) __state,
            ref Task<IEnumerable<CardModel>> __result)
        {
            if (__state.DrawScope == null && __state.TurnHandDraw == null)
                return;

            var (drawScope, turnHandDraw) = __state;
            __result = AsyncTaskTracker.WrapTask(__result, drawnCards =>
            {
                int actualDrawn = drawnCards.Count();
                if (drawScope != null)
                {
                    drawScope.IntAccum += actualDrawn;
                }

                if (turnHandDraw != null && turnHandDraw.PlayerId == player.NetId)
                {
                    var attributed = HandDrawAttributor.AttributeExtraDraw(
                        turnHandDraw.BaseDraw,
                        turnHandDraw.Modifiers,
                        actualDrawn);

                    foreach (var (key, count) in attributed)
                    {
                        RelicStatsManager.ActiveRunStore.IncrementAmount(player.NetId, key, count);
                    }
                }
            });
        }
    }

    [HarmonyPatch(typeof(Hook), nameof(Hook.AfterPowerAmountChanged), new[]
    {
        typeof(ICombatState),
        typeof(PlayerChoiceContext),
        typeof(PowerModel),
        typeof(decimal),
        typeof(Creature),
        typeof(CardModel),
    })]
    private static class HookAfterPowerAmountChangedObserver
    {
        [HarmonyPrefix]
        private static void Prefix(out ActionScope? __state) =>
            __state = AsyncTaskTracker.FindScope(ActionScopeKind.Power);

        [HarmonyPostfix]
        private static void Postfix(decimal amount, ActionScope? __state, ref Task __result)
        {
            if (__state == null) return;
            var scope = __state;
            int applied = (int)amount;
            __result = AsyncTaskTracker.WrapTask(__result, () =>
            {
                if (applied > 0)
                {
                    scope.IntAccum += applied;
                }
            });
        }
    }

    // -------------------------------------------------------------------------
    // Combat Healing Relics
    // -------------------------------------------------------------------------

    [HarmonyPatch(typeof(BurningBlood), nameof(BurningBlood.AfterCombatVictory), new[] { typeof(CombatRoom) })]
    private static class BurningBloodPatch
    {
        [HarmonyPrefix]
        private static void Prefix(BurningBlood __instance, out HpSnapshot? __state) =>
            __state = BeginHpSnapshot(RelicStatsManager.TryGetRelicOwner(__instance), RelicStatIds.BurningBlood);

        [HarmonyPostfix]
        private static void Postfix(HpSnapshot? __state, ref Task __result) =>
            FinishHpSnapshot(__state, ref __result);
    }

    [HarmonyPatch(typeof(BlackBlood), nameof(BlackBlood.AfterCombatVictory), new[] { typeof(CombatRoom) })]
    private static class BlackBloodPatch
    {
        [HarmonyPrefix]
        private static void Prefix(BlackBlood __instance, out HpSnapshot? __state) =>
            __state = BeginHpSnapshot(RelicStatsManager.TryGetRelicOwner(__instance), RelicStatIds.BlackBlood);

        [HarmonyPostfix]
        private static void Postfix(HpSnapshot? __state, ref Task __result) =>
            FinishHpSnapshot(__state, ref __result);
    }

    [HarmonyPatch(typeof(BloodVial), nameof(BloodVial.AfterPlayerTurnStartLate), new[] { typeof(PlayerChoiceContext), typeof(Player) })]
    private static class BloodVialPatch
    {
        [HarmonyPrefix]
        private static void Prefix(BloodVial __instance, out HpSnapshot? __state) =>
            __state = BeginHpSnapshot(RelicStatsManager.TryGetRelicOwner(__instance), RelicStatIds.BloodVial);

        [HarmonyPostfix]
        private static void Postfix(HpSnapshot? __state, ref Task __result) =>
            FinishHpSnapshot(__state, ref __result);
    }

    [HarmonyPatch(typeof(FakeBloodVial), nameof(FakeBloodVial.AfterPlayerTurnStartLate), new[] { typeof(PlayerChoiceContext), typeof(Player) })]
    private static class FakeBloodVialPatch
    {
        [HarmonyPrefix]
        private static void Prefix(FakeBloodVial __instance, out HpSnapshot? __state) =>
            __state = BeginHpSnapshot(RelicStatsManager.TryGetRelicOwner(__instance), RelicStatIds.FakeBloodVial);

        [HarmonyPostfix]
        private static void Postfix(HpSnapshot? __state, ref Task __result) =>
            FinishHpSnapshot(__state, ref __result);
    }

    [HarmonyPatch(typeof(MeatOnTheBone), nameof(MeatOnTheBone.AfterCombatVictoryEarly), new[] { typeof(CombatRoom) })]
    private static class MeatOnTheBonePatch
    {
        [HarmonyPrefix]
        private static void Prefix(MeatOnTheBone __instance, out HpSnapshot? __state) =>
            __state = BeginHpSnapshot(RelicStatsManager.TryGetRelicOwner(__instance), RelicStatIds.MeatOnTheBone);

        [HarmonyPostfix]
        private static void Postfix(HpSnapshot? __state, ref Task __result) =>
            FinishHpSnapshot(__state, ref __result);
    }

    [HarmonyPatch(typeof(Pantograph), nameof(Pantograph.BeforeCombatStart))]
    private static class PantographPatch
    {
        [HarmonyPrefix]
        private static void Prefix(Pantograph __instance, out HpSnapshot? __state) =>
            __state = BeginHpSnapshot(RelicStatsManager.TryGetRelicOwner(__instance), RelicStatIds.Pantograph);

        [HarmonyPostfix]
        private static void Postfix(HpSnapshot? __state, ref Task __result) =>
            FinishHpSnapshot(__state, ref __result);
    }

    [HarmonyPatch(typeof(LizardTail), nameof(LizardTail.AfterPreventingDeath), new[] { typeof(Creature) })]
    private static class LizardTailPatch
    {
        [HarmonyPrefix]
        private static void Prefix(LizardTail __instance, out HpSnapshot? __state) =>
            __state = BeginHpSnapshot(RelicStatsManager.TryGetRelicOwner(__instance), RelicStatIds.LizardTail);

        [HarmonyPostfix]
        private static void Postfix(HpSnapshot? __state, ref Task __result) =>
            FinishHpSnapshot(__state, ref __result);
    }

    // -------------------------------------------------------------------------
    // Damage Relics
    // -------------------------------------------------------------------------

    [HarmonyPatch(typeof(TheBoot))]
    private static class TheBootPatches
    {
        private static readonly ConditionalWeakTable<TheBoot, StrongBox<int>> PendingDelta = new();

        [HarmonyPostfix]
        [HarmonyPatch(nameof(TheBoot.ModifyHpLostAfterOstyLate), new[] { typeof(Creature), typeof(decimal), typeof(ValueProp), typeof(Creature), typeof(CardModel) })]
        private static void ModifyPostfix(TheBoot __instance, decimal amount, decimal __result)
        {
            if (__result > amount)
            {
                PendingDelta.GetOrCreateValue(__instance).Value = (int)(__result - amount);
            }
            else if (PendingDelta.TryGetValue(__instance, out var box))
            {
                box.Value = 0;
            }
        }

        [HarmonyPostfix]
        [HarmonyPatch(nameof(TheBoot.AfterModifyingHpLostAfterOsty))]
        private static void AfterModifyingPostfix(TheBoot __instance)
        {
            if (!RunManager.Instance.IsInProgress) return;
            if (!PendingDelta.TryGetValue(__instance, out var box) || box.Value <= 0) return;

            var owner = RelicStatsManager.TryGetRelicOwner(__instance);
            if (owner != null)
            {
                RelicStatsManager.ActiveRunStore.IncrementAmount(owner.NetId, RelicStatIds.TheBoot, box.Value);
            }
            box.Value = 0;
        }
    }

    [HarmonyPatch(typeof(TungstenRod))]
    private static class TungstenRodPatches
    {
        private static readonly ConditionalWeakTable<TungstenRod, StrongBox<int>> PendingDelta = new();

        [HarmonyPostfix]
        [HarmonyPatch(nameof(TungstenRod.ModifyHpLostAfterOsty), new[] { typeof(Creature), typeof(decimal), typeof(ValueProp), typeof(Creature), typeof(CardModel) })]
        private static void ModifyPostfix(TungstenRod __instance, decimal amount, decimal __result)
        {
            if (amount > __result)
            {
                PendingDelta.GetOrCreateValue(__instance).Value = (int)(amount - __result);
            }
            else if (PendingDelta.TryGetValue(__instance, out var box))
            {
                box.Value = 0;
            }
        }

        [HarmonyPostfix]
        [HarmonyPatch(nameof(TungstenRod.AfterModifyingHpLostAfterOsty))]
        private static void AfterModifyingPostfix(TungstenRod __instance)
        {
            if (!RunManager.Instance.IsInProgress) return;
            if (!PendingDelta.TryGetValue(__instance, out var box) || box.Value <= 0) return;

            var owner = RelicStatsManager.TryGetRelicOwner(__instance);
            if (owner != null)
            {
                RelicStatsManager.ActiveRunStore.IncrementAmount(owner.NetId, RelicStatIds.TungstenRod, box.Value);
            }
            box.Value = 0;
        }
    }

    [HarmonyPatch(typeof(MercuryHourglass), nameof(MercuryHourglass.AfterPlayerTurnStart), new[] { typeof(PlayerChoiceContext), typeof(Player) })]
    private static class MercuryHourglassPatch
    {
        [HarmonyPrefix]
        private static void Prefix(MercuryHourglass __instance, out ActionScope? __state) =>
            __state = BeginScope(RelicStatsManager.TryGetRelicOwner(__instance), RelicStatIds.MercuryHourglass, ActionScopeKind.Damage);

        [HarmonyPostfix]
        private static void Postfix(ActionScope? __state, ref Task __result) =>
            FinishScopedIntHook(__state, ref __result);
    }

    [HarmonyPatch(typeof(StoneCalendar), nameof(StoneCalendar.BeforeSideTurnEnd), new[] { typeof(PlayerChoiceContext), typeof(CombatSide), typeof(IEnumerable<Creature>) })]
    private static class StoneCalendarPatch
    {
        [HarmonyPrefix]
        private static void Prefix(StoneCalendar __instance, out ActionScope? __state) =>
            __state = BeginScope(RelicStatsManager.TryGetRelicOwner(__instance), RelicStatIds.StoneCalendar, ActionScopeKind.Damage);

        [HarmonyPostfix]
        private static void Postfix(ActionScope? __state, ref Task __result) =>
            FinishScopedIntHook(__state, ref __result);
    }

    [HarmonyPatch(typeof(LetterOpener), nameof(LetterOpener.AfterCardPlayed), new[] { typeof(PlayerChoiceContext), typeof(CardPlay) })]
    private static class LetterOpenerPatch
    {
        [HarmonyPrefix]
        private static void Prefix(LetterOpener __instance, out ActionScope? __state) =>
            __state = BeginScope(RelicStatsManager.TryGetRelicOwner(__instance), RelicStatIds.LetterOpener, ActionScopeKind.Damage);

        [HarmonyPostfix]
        private static void Postfix(ActionScope? __state, ref Task __result) =>
            FinishScopedIntHook(__state, ref __result);
    }

    [HarmonyPatch(typeof(CharonsAshes), nameof(CharonsAshes.AfterCardExhausted), new[] { typeof(PlayerChoiceContext), typeof(CardModel), typeof(bool) })]
    private static class CharonsAshesPatch
    {
        [HarmonyPrefix]
        private static void Prefix(CharonsAshes __instance, out ActionScope? __state) =>
            __state = BeginScope(RelicStatsManager.TryGetRelicOwner(__instance), RelicStatIds.CharonsAshes, ActionScopeKind.Damage);

        [HarmonyPostfix]
        private static void Postfix(ActionScope? __state, ref Task __result) =>
            FinishScopedIntHook(__state, ref __result);
    }

    [HarmonyPatch(typeof(Tingsha), nameof(Tingsha.AfterCardDiscarded), new[] { typeof(PlayerChoiceContext), typeof(CardModel) })]
    private static class TingshaPatch
    {
        [HarmonyPrefix]
        private static void Prefix(Tingsha __instance, out ActionScope? __state) =>
            __state = BeginScope(RelicStatsManager.TryGetRelicOwner(__instance), RelicStatIds.Tingsha, ActionScopeKind.Damage);

        [HarmonyPostfix]
        private static void Postfix(ActionScope? __state, ref Task __result) =>
            FinishScopedIntHook(__state, ref __result);
    }

    [HarmonyPatch(typeof(ThornsPower), nameof(ThornsPower.BeforeDamageReceived), new[]
    {
        typeof(PlayerChoiceContext),
        typeof(Creature),
        typeof(decimal),
        typeof(ValueProp),
        typeof(Creature),
        typeof(CardModel),
    })]
    private static class BronzeScalesThornsPatch
    {
        [HarmonyPrefix]
        private static void Prefix(ThornsPower __instance, out ActionScope? __state)
        {
            __state = null;
            if (!RunManager.Instance.IsInProgress) return;
            var owner = __instance.Owner?.Player;
            if (owner == null || !owner.Relics.Any(r => r is BronzeScales))
                return;

            __state = AsyncTaskTracker.PushScope(owner.NetId, RelicStatIds.BronzeScales, ActionScopeKind.Damage);
        }

        [HarmonyPostfix]
        private static void Postfix(ActionScope? __state, ref Task __result)
        {
            if (__state == null) return;
            var scope = __state;
            AsyncTaskTracker.PopScope(scope);
            __result = AsyncTaskTracker.WrapTask(__result, () =>
            {
                int credited = Math.Min(3, scope.IntAccum);
                RelicStatsManager.ActiveRunStore.IncrementAmount(scope.PlayerId, scope.RelicEntry, credited);
            });
        }
    }

    [HarmonyPatch(typeof(PenNib), nameof(PenNib.BeforeCardPlayed), new[] { typeof(CardPlay) })]
    private static class PenNibPatch
    {
        private static readonly PropertyInfo? AttackToDoubleProp = AccessTools.Property(typeof(PenNib), "AttackToDouble");

        [HarmonyPostfix]
        private static void Postfix(PenNib __instance, CardPlay cardPlay)
        {
            if (!RunManager.Instance.IsInProgress) return;
            if (__instance.AttacksPlayed != 0) return;

            var attackToDouble = AttackToDoubleProp?.GetValue(__instance) as CardModel;
            if (attackToDouble != cardPlay.Card) return;

            var owner = RelicStatsManager.TryGetRelicOwner(__instance);
            if (owner != null)
            {
                RelicStatsManager.ActiveRunStore.IncrementAmount(owner.NetId, RelicStatIds.PenNib);
            }
        }
    }

    // -------------------------------------------------------------------------
    // Block Relics
    // -------------------------------------------------------------------------

    [HarmonyPatch(typeof(OrnamentalFan), nameof(OrnamentalFan.AfterCardPlayed), new[] { typeof(PlayerChoiceContext), typeof(CardPlay) })]
    private static class OrnamentalFanPatch
    {
        [HarmonyPrefix]
        private static void Prefix(OrnamentalFan __instance, out ActionScope? __state) =>
            __state = BeginScope(RelicStatsManager.TryGetRelicOwner(__instance), RelicStatIds.OrnamentalFan, ActionScopeKind.Block);

        [HarmonyPostfix]
        private static void Postfix(ActionScope? __state, ref Task __result) =>
            FinishScopedIntHook(__state, ref __result);
    }

    [HarmonyPatch(typeof(CloakClasp), nameof(CloakClasp.BeforeSideTurnEnd), new[] { typeof(PlayerChoiceContext), typeof(CombatSide), typeof(IEnumerable<Creature>) })]
    private static class CloakClaspPatch
    {
        [HarmonyPrefix]
        private static void Prefix(CloakClasp __instance, out ActionScope? __state) =>
            __state = BeginScope(RelicStatsManager.TryGetRelicOwner(__instance), RelicStatIds.CloakClasp, ActionScopeKind.Block);

        [HarmonyPostfix]
        private static void Postfix(ActionScope? __state, ref Task __result) =>
            FinishScopedIntHook(__state, ref __result);
    }

    [HarmonyPatch(typeof(ToughBandages), nameof(ToughBandages.AfterCardDiscarded), new[] { typeof(PlayerChoiceContext), typeof(CardModel) })]
    private static class ToughBandagesPatch
    {
        [HarmonyPrefix]
        private static void Prefix(ToughBandages __instance, out ActionScope? __state) =>
            __state = BeginScope(RelicStatsManager.TryGetRelicOwner(__instance), RelicStatIds.ToughBandages, ActionScopeKind.Block);

        [HarmonyPostfix]
        private static void Postfix(ActionScope? __state, ref Task __result) =>
            FinishScopedIntHook(__state, ref __result);
    }

    [HarmonyPatch(typeof(TheAbacus), nameof(TheAbacus.AfterShuffle), new[] { typeof(PlayerChoiceContext), typeof(Player) })]
    private static class TheAbacusPatch
    {
        [HarmonyPrefix]
        private static void Prefix(TheAbacus __instance, out ActionScope? __state) =>
            __state = BeginScope(RelicStatsManager.TryGetRelicOwner(__instance), RelicStatIds.TheAbacus, ActionScopeKind.Block);

        [HarmonyPostfix]
        private static void Postfix(ActionScope? __state, ref Task __result) =>
            FinishScopedIntHook(__state, ref __result);
    }

    [HarmonyPatch(typeof(SelfFormingClayPower), nameof(SelfFormingClayPower.AfterBlockCleared), new[] { typeof(Creature) })]
    private static class SelfFormingClayPowerPatch
    {
        [HarmonyPrefix]
        private static void Prefix(SelfFormingClayPower __instance, out ActionScope? __state)
        {
            __state = null;
            if (!RunManager.Instance.IsInProgress) return;
            var owner = __instance.Owner?.Player;
            if (owner == null || !owner.Relics.Any(r => r is SelfFormingClay))
                return;

            __state = AsyncTaskTracker.PushScope(owner.NetId, RelicStatIds.SelfFormingClay, ActionScopeKind.Block);
        }

        [HarmonyPostfix]
        private static void Postfix(ActionScope? __state, ref Task __result) =>
            FinishScopedIntHook(__state, ref __result);
    }

    [HarmonyPatch(typeof(Orichalcum), nameof(Orichalcum.BeforeSideTurnEnd), new[] { typeof(PlayerChoiceContext), typeof(CombatSide), typeof(IEnumerable<Creature>) })]
    private static class OrichalcumPatch
    {
        [HarmonyPrefix]
        private static void Prefix(Orichalcum __instance, out ActionScope? __state) =>
            __state = BeginScope(RelicStatsManager.TryGetRelicOwner(__instance), RelicStatIds.Orichalcum, ActionScopeKind.Block);

        [HarmonyPostfix]
        private static void Postfix(ActionScope? __state, ref Task __result) =>
            FinishScopedIntHook(__state, ref __result);
    }

    [HarmonyPatch(typeof(FakeOrichalcum), nameof(FakeOrichalcum.BeforeSideTurnEnd), new[] { typeof(PlayerChoiceContext), typeof(CombatSide), typeof(IEnumerable<Creature>) })]
    private static class FakeOrichalcumPatch
    {
        [HarmonyPrefix]
        private static void Prefix(FakeOrichalcum __instance, out ActionScope? __state) =>
            __state = BeginScope(RelicStatsManager.TryGetRelicOwner(__instance), RelicStatIds.FakeOrichalcum, ActionScopeKind.Block);

        [HarmonyPostfix]
        private static void Postfix(ActionScope? __state, ref Task __result) =>
            FinishScopedIntHook(__state, ref __result);
    }

    // -------------------------------------------------------------------------
    // Energy, Cost & Discount Relics
    // -------------------------------------------------------------------------

    [HarmonyPatch(typeof(ArtOfWar), nameof(ArtOfWar.AfterEnergyReset), new[] { typeof(Player) })]
    private static class ArtOfWarPatch
    {
        [HarmonyPrefix]
        private static void Prefix(ArtOfWar __instance, out ActionScope? __state) =>
            __state = BeginScope(RelicStatsManager.TryGetRelicOwner(__instance), RelicStatIds.ArtOfWar, ActionScopeKind.Energy);

        [HarmonyPostfix]
        private static void Postfix(ActionScope? __state, ref Task __result) =>
            FinishScopedIntHook(__state, ref __result);
    }

    [HarmonyPatch(typeof(Nunchaku), nameof(Nunchaku.AfterCardPlayed), new[] { typeof(PlayerChoiceContext), typeof(CardPlay) })]
    private static class NunchakuPatch
    {
        [HarmonyPrefix]
        private static void Prefix(Nunchaku __instance, out ActionScope? __state) =>
            __state = BeginScope(RelicStatsManager.TryGetRelicOwner(__instance), RelicStatIds.Nunchaku, ActionScopeKind.Energy);

        [HarmonyPostfix]
        private static void Postfix(ActionScope? __state, ref Task __result) =>
            FinishScopedIntHook(__state, ref __result);
    }

    [HarmonyPatch(typeof(HappyFlower), nameof(HappyFlower.AfterPlayerTurnStartEarly), new[] { typeof(PlayerChoiceContext), typeof(Player) })]
    private static class HappyFlowerPatch
    {
        [HarmonyPrefix]
        private static void Prefix(HappyFlower __instance, out ActionScope? __state) =>
            __state = BeginScope(RelicStatsManager.TryGetRelicOwner(__instance), RelicStatIds.HappyFlower, ActionScopeKind.Energy);

        [HarmonyPostfix]
        private static void Postfix(ActionScope? __state, ref Task __result) =>
            FinishScopedIntHook(__state, ref __result);
    }

    [HarmonyPatch(typeof(FakeHappyFlower), nameof(FakeHappyFlower.AfterPlayerTurnStartEarly), new[] { typeof(PlayerChoiceContext), typeof(Player) })]
    private static class FakeHappyFlowerPatch
    {
        [HarmonyPrefix]
        private static void Prefix(FakeHappyFlower __instance, out ActionScope? __state) =>
            __state = BeginScope(RelicStatsManager.TryGetRelicOwner(__instance), RelicStatIds.FakeHappyFlower, ActionScopeKind.Energy);

        [HarmonyPostfix]
        private static void Postfix(ActionScope? __state, ref Task __result) =>
            FinishScopedIntHook(__state, ref __result);
    }

    [HarmonyPatch(typeof(VenerableTeaSet), nameof(VenerableTeaSet.AfterEnergyReset), new[] { typeof(Player) })]
    private static class VenerableTeaSetPatch
    {
        [HarmonyPrefix]
        private static void Prefix(VenerableTeaSet __instance, out ActionScope? __state) =>
            __state = BeginScope(RelicStatsManager.TryGetRelicOwner(__instance), RelicStatIds.VenerableTeaSet, ActionScopeKind.Energy);

        [HarmonyPostfix]
        private static void Postfix(ActionScope? __state, ref Task __result) =>
            FinishScopedIntHook(__state, ref __result);
    }

    [HarmonyPatch(typeof(FakeVenerableTeaSet), nameof(FakeVenerableTeaSet.AfterEnergyReset), new[] { typeof(Player) })]
    private static class FakeVenerableTeaSetPatch
    {
        [HarmonyPrefix]
        private static void Prefix(FakeVenerableTeaSet __instance, out ActionScope? __state) =>
            __state = BeginScope(RelicStatsManager.TryGetRelicOwner(__instance), RelicStatIds.FakeVenerableTeaSet, ActionScopeKind.Energy);

        [HarmonyPostfix]
        private static void Postfix(ActionScope? __state, ref Task __result) =>
            FinishScopedIntHook(__state, ref __result);
    }

    [HarmonyPatch(typeof(IceCream), nameof(IceCream.ShouldPlayerResetEnergy), new[] { typeof(Player) })]
    private static class IceCreamPatch
    {
        [HarmonyPostfix]
        private static void Postfix(IceCream __instance, Player player, bool __result)
        {
            if (__result || !RunManager.Instance.IsInProgress)
                return;

            var owner = RelicStatsManager.TryGetRelicOwner(__instance);
            if (owner == null || owner != player || player.PlayerCombatState == null)
                return;

            int energyRetained = player.PlayerCombatState.Energy;
            if (energyRetained > 0)
            {
                RelicStatsManager.ActiveRunStore.IncrementAmount(owner.NetId, RelicStatIds.IceCream, energyRetained);
            }
        }
    }

    [HarmonyPatch(typeof(ChemicalX), nameof(ChemicalX.BeforeCardPlayed), new[] { typeof(CardPlay) })]
    private static class ChemicalXPatch
    {
        [HarmonyPostfix]
        private static void Postfix(ChemicalX __instance, CardPlay cardPlay)
        {
            if (!RunManager.Instance.IsInProgress) return;
            var owner = RelicStatsManager.TryGetRelicOwner(__instance);
            if (owner == null || cardPlay.Card.Owner != owner) return;
            if (!cardPlay.Card.EnergyCost.CostsX && !cardPlay.Card.HasStarCostX) return;

            RelicStatsManager.ActiveRunStore.IncrementAmount(owner.NetId, RelicStatIds.ChemicalX);
        }
    }

    [HarmonyPatch(typeof(MummifiedHand), nameof(MummifiedHand.AfterCardPlayed), new[] { typeof(PlayerChoiceContext), typeof(CardPlay) })]
    private static class MummifiedHandPatch
    {
        [HarmonyPrefix]
        private static void Prefix(MummifiedHand __instance, out ActionScope? __state) =>
            __state = BeginScope(RelicStatsManager.TryGetRelicOwner(__instance), RelicStatIds.MummifiedHand, ActionScopeKind.MummifiedHand);

        [HarmonyPostfix]
        private static void Postfix(ActionScope? __state)
        {
            if (__state == null) return;
            AsyncTaskTracker.PopScope(__state);
            RelicStatsManager.ActiveRunStore.IncrementAmount(__state.PlayerId, RelicStatIds.MummifiedHand, __state.IntAccum);
            RelicStatsManager.ActiveRunStore.IncrementSecondaryAmount(__state.PlayerId, RelicStatIds.MummifiedHand, __state.SecondaryAccum);
        }
    }

    [HarmonyPatch(typeof(CardModel), nameof(CardModel.SetToFreeThisTurn))]
    private static class CardModelSetToFreeThisTurnPatch
    {
        [HarmonyPrefix]
        private static void Prefix(CardModel __instance)
        {
            var scope = AsyncTaskTracker.FindScope(ActionScopeKind.MummifiedHand);
            if (scope == null) return;

            int energyCost = __instance.EnergyCost.GetWithModifiers(CostModifiers.Local);
            if (energyCost > 0)
            {
                scope.IntAccum += energyCost;
            }

            if (!__instance.HasStarCostX && __instance.CurrentStarCost > 0)
            {
                scope.SecondaryAccum += __instance.CurrentStarCost;
            }
        }
    }

    [HarmonyPatch(typeof(ConfusedPower), nameof(ConfusedPower.AfterCardDrawn), new[] { typeof(PlayerChoiceContext), typeof(CardModel), typeof(bool) })]
    private static class ConfusedPowerPatch
    {
        [HarmonyPrefix]
        private static void Prefix(ConfusedPower __instance, CardModel card, out (Player Player, int OriginalCost)? __state)
        {
            __state = null;
            if (!RunManager.Instance.IsInProgress) return;

            var player = __instance.Owner?.Player;
            if (player == null || card.Owner != player || card.EnergyCost.Canonical < 0)
                return;

            int preCost = card.EnergyCost.GetWithModifiers(CostModifiers.Local);
            int originalCost = RelicStatsManager.GetOrTrackSneckoOriginalCost(player.NetId, card, preCost);
            __state = (player, originalCost);
        }

        [HarmonyPostfix]
        private static void Postfix(CardModel card, (Player Player, int OriginalCost)? __state)
        {
            if (__state == null) return;
            var (player, originalCost) = __state.Value;
            int newCost = card.EnergyCost.GetWithModifiers(CostModifiers.Local);
            RelicStatsManager.RecordSneckoCardDraw(player, card, newCost, originalCost);
        }
    }

    [HarmonyPatch(typeof(GremlinHorn), nameof(GremlinHorn.AfterDeath), new[]
    {
        typeof(PlayerChoiceContext),
        typeof(Creature),
        typeof(CardModel),
        typeof(bool),
        typeof(float),
    })]
    private static class GremlinHornPatch
    {
        [HarmonyPrefix]
        private static void Prefix(GremlinHorn __instance, out ActionScope? __state) =>
            __state = BeginScope(RelicStatsManager.TryGetRelicOwner(__instance), RelicStatIds.GremlinHorn, ActionScopeKind.GremlinHorn);

        [HarmonyPostfix]
        private static void Postfix(ActionScope? __state, ref Task __result)
        {
            if (__state == null) return;
            var scope = __state;
            AsyncTaskTracker.PopScope(scope);
            __result = AsyncTaskTracker.WrapTask(__result, () =>
            {
                RelicStatsManager.ActiveRunStore.IncrementAmount(scope.PlayerId, RelicStatIds.GremlinHorn, scope.IntAccum);
                RelicStatsManager.ActiveRunStore.IncrementSecondaryAmount(scope.PlayerId, RelicStatIds.GremlinHorn, scope.SecondaryAccum);
            });
        }
    }

    // -------------------------------------------------------------------------
    // Card Draw Relics
    // -------------------------------------------------------------------------

    [HarmonyPatch(typeof(CombatManager), "SetupPlayerTurn")]
    private static class SetupPlayerTurnHandDrawPatch
    {
        [HarmonyPrefix]
        private static void Prefix(Player player, out HandDrawTurnContext? __state)
        {
            __state = RunManager.Instance.IsInProgress
                ? AsyncTaskTracker.PushHandDraw(player.NetId)
                : null;
        }

        [HarmonyPostfix]
        private static void Postfix(HandDrawTurnContext? __state)
        {
            if (__state != null)
            {
                AsyncTaskTracker.PopHandDraw(__state);
            }
        }
    }

    [HarmonyPatch(typeof(Hook), nameof(Hook.ModifyHandDraw), new[]
    {
        typeof(ICombatState),
        typeof(Player),
        typeof(decimal),
        typeof(IEnumerable<AbstractModel>),
    }, new[]
    {
        ArgumentType.Normal,
        ArgumentType.Normal,
        ArgumentType.Normal,
        ArgumentType.Out,
    })]
    private static class HookModifyHandDrawPatch
    {
        private static readonly MethodInfo? IterateCombatHookListenersMethod =
            AccessTools.Method(typeof(Hook), "IterateCombatHookListeners", new[] { typeof(ICombatState) });

        [HarmonyPrefix]
        private static bool Prefix(
            ICombatState combatState,
            Player player,
            decimal originalCardCount,
            out IEnumerable<AbstractModel> modifiers,
            ref decimal __result)
        {
            var handCtx = AsyncTaskTracker.ActiveHandDraw;
            if (handCtx == null || handCtx.PlayerId != player.NetId || IterateCombatHookListenersMethod == null)
            {
                modifiers = Array.Empty<AbstractModel>();
                return true;
            }

            handCtx.BaseDraw = (int)originalCardCount;
            handCtx.Modifiers.Clear();

            decimal num = originalCardCount;
            var modList = new List<AbstractModel>();

            var listeners1 = (IEnumerable<AbstractModel>)IterateCombatHookListenersMethod.Invoke(null, new object[] { combatState })!;
            foreach (var item in listeners1)
            {
                decimal prev = num;
                num = item.ModifyHandDraw(player, num);
                int delta = (int)num - (int)prev;
                if (delta != 0)
                {
                    modList.Add(item);
                    handCtx.Modifiers.Add((item.Id.Entry, delta));
                }
            }

            var listeners2 = (IEnumerable<AbstractModel>)IterateCombatHookListenersMethod.Invoke(null, new object[] { combatState })!;
            foreach (var item2 in listeners2)
            {
                decimal prev = num;
                num = item2.ModifyHandDrawLate(player, num);
                int delta = (int)num - (int)prev;
                if (delta != 0)
                {
                    modList.Add(item2);
                    handCtx.Modifiers.Add((item2.Id.Entry, delta));
                }
            }

            modifiers = modList;
            __result = num;
            return false;
        }
    }

    [HarmonyPatch(typeof(GamblingChip), nameof(GamblingChip.AfterPlayerTurnStart), new[] { typeof(PlayerChoiceContext), typeof(Player) })]
    private static class GamblingChipPatch
    {
        [HarmonyPrefix]
        private static void Prefix(GamblingChip __instance, out ActionScope? __state) =>
            __state = BeginScope(RelicStatsManager.TryGetRelicOwner(__instance), RelicStatIds.GamblingChip, ActionScopeKind.Draw);

        [HarmonyPostfix]
        private static void Postfix(ActionScope? __state, ref Task __result) =>
            FinishScopedIntHook(__state, ref __result);
    }

    [HarmonyPatch(typeof(CentennialPuzzle), nameof(CentennialPuzzle.AfterDamageReceived), new[]
    {
        typeof(PlayerChoiceContext),
        typeof(Creature),
        typeof(DamageResult),
        typeof(ValueProp),
        typeof(Creature),
        typeof(CardModel),
    })]
    private static class CentennialPuzzlePatch
    {
        [HarmonyPrefix]
        private static void Prefix(CentennialPuzzle __instance, out ActionScope? __state) =>
            __state = BeginScope(RelicStatsManager.TryGetRelicOwner(__instance), RelicStatIds.CentennialPuzzle, ActionScopeKind.Draw);

        [HarmonyPostfix]
        private static void Postfix(ActionScope? __state, ref Task __result) =>
            FinishScopedIntHook(__state, ref __result);
    }

    [HarmonyPatch(typeof(UnceasingTop), nameof(UnceasingTop.AfterHandEmptied), new[] { typeof(PlayerChoiceContext), typeof(Player) })]
    private static class UnceasingTopPatch
    {
        [HarmonyPrefix]
        private static void Prefix(UnceasingTop __instance, out ActionScope? __state) =>
            __state = BeginScope(RelicStatsManager.TryGetRelicOwner(__instance), RelicStatIds.UnceasingTop, ActionScopeKind.Draw);

        [HarmonyPostfix]
        private static void Postfix(ActionScope? __state, ref Task __result) =>
            FinishScopedIntHook(__state, ref __result);
    }

    // -------------------------------------------------------------------------
    // Power, Debuff & Orb Relics
    // -------------------------------------------------------------------------

    [HarmonyPatch(typeof(Shuriken), nameof(Shuriken.AfterCardPlayed), new[] { typeof(PlayerChoiceContext), typeof(CardPlay) })]
    private static class ShurikenPatch
    {
        [HarmonyPrefix]
        private static void Prefix(Shuriken __instance, out ActionScope? __state) =>
            __state = BeginScope(RelicStatsManager.TryGetRelicOwner(__instance), RelicStatIds.Shuriken, ActionScopeKind.Power);

        [HarmonyPostfix]
        private static void Postfix(ActionScope? __state, ref Task __result) =>
            FinishScopedIntHook(__state, ref __result);
    }

    [HarmonyPatch(typeof(Kunai), nameof(Kunai.AfterCardPlayed), new[] { typeof(PlayerChoiceContext), typeof(CardPlay) })]
    private static class KunaiPatch
    {
        [HarmonyPrefix]
        private static void Prefix(Kunai __instance, out ActionScope? __state) =>
            __state = BeginScope(RelicStatsManager.TryGetRelicOwner(__instance), RelicStatIds.Kunai, ActionScopeKind.Power);

        [HarmonyPostfix]
        private static void Postfix(ActionScope? __state, ref Task __result) =>
            FinishScopedIntHook(__state, ref __result);
    }

    [HarmonyPatch(typeof(HandDrill), nameof(HandDrill.AfterBlockBroken), new[] { typeof(PlayerChoiceContext), typeof(Creature), typeof(Creature) })]
    private static class HandDrillPatch
    {
        [HarmonyPrefix]
        private static void Prefix(HandDrill __instance, out ActionScope? __state) =>
            __state = BeginScope(RelicStatsManager.TryGetRelicOwner(__instance), RelicStatIds.HandDrill, ActionScopeKind.Power);

        [HarmonyPostfix]
        private static void Postfix(ActionScope? __state, ref Task __result) =>
            FinishScopedIntHook(__state, ref __result);
    }

    [HarmonyPatch(typeof(SneckoSkull))]
    private static class SneckoSkullPatches
    {
        private static readonly ConditionalWeakTable<SneckoSkull, StrongBox<int>> PendingDelta = new();

        [HarmonyPostfix]
        [HarmonyPatch(nameof(SneckoSkull.ModifyPowerAmountGivenAdditive), new[] { typeof(PowerModel), typeof(Creature), typeof(decimal), typeof(Creature), typeof(CardModel) })]
        private static void ModifyPostfix(SneckoSkull __instance, decimal __result)
        {
            if (__result > 0m)
            {
                PendingDelta.GetOrCreateValue(__instance).Value = (int)__result;
            }
            else if (PendingDelta.TryGetValue(__instance, out var box))
            {
                box.Value = 0;
            }
        }

        [HarmonyPostfix]
        [HarmonyPatch(nameof(SneckoSkull.AfterModifyingPowerAmountGiven), new[] { typeof(PowerModel) })]
        private static void AfterModifyingPostfix(SneckoSkull __instance)
        {
            if (!RunManager.Instance.IsInProgress) return;
            if (!PendingDelta.TryGetValue(__instance, out var box) || box.Value <= 0) return;

            var owner = RelicStatsManager.TryGetRelicOwner(__instance);
            if (owner != null)
            {
                RelicStatsManager.ActiveRunStore.IncrementAmount(owner.NetId, RelicStatIds.SneckoSkull, box.Value);
            }
            box.Value = 0;
        }
    }

    private static int GetOrbBucketIndex(OrbModel orb) => orb switch
    {
        LightningOrb => 0,
        FrostOrb => 1,
        DarkOrb => 2,
        PlasmaOrb => 3,
        GlassOrb => 4,
        _ => -1,
    };

    [HarmonyPatch(typeof(GoldPlatedCables), nameof(GoldPlatedCables.AfterModifyingOrbPassiveTriggerCount), new[] { typeof(OrbModel) })]
    private static class GoldPlatedCablesPatch
    {
        [HarmonyPostfix]
        private static void Postfix(GoldPlatedCables __instance, OrbModel orb)
        {
            if (!RunManager.Instance.IsInProgress) return;
            var owner = RelicStatsManager.TryGetRelicOwner(__instance);
            if (owner == null) return;

            RelicStatsManager.ActiveRunStore.RecordOrbTrigger(owner.NetId, RelicStatIds.GoldPlatedCables, GetOrbBucketIndex(orb));
        }
    }

    [HarmonyPatch(typeof(EmotionChip), nameof(EmotionChip.AfterPlayerTurnStart), new[] { typeof(PlayerChoiceContext), typeof(Player) })]
    private static class EmotionChipPatch
    {
        private static readonly PropertyInfo? LostHpProp = AccessTools.Property(typeof(EmotionChip), "LostHpInPreviousTurn");

        [HarmonyPrefix]
        private static void Prefix(EmotionChip __instance, Player player)
        {
            if (!RunManager.Instance.IsInProgress) return;
            var owner = RelicStatsManager.TryGetRelicOwner(__instance);
            if (owner == null || player != owner || owner.PlayerCombatState == null)
                return;

            if (LostHpProp?.GetValue(__instance) is not true)
                return;

            foreach (var orb in owner.PlayerCombatState.OrbQueue.Orbs)
            {
                RelicStatsManager.ActiveRunStore.RecordOrbTrigger(owner.NetId, RelicStatIds.EmotionChip, GetOrbBucketIndex(orb));
            }
        }
    }
}
