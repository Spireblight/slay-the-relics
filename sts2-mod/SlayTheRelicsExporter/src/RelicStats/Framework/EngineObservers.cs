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
using MegaCrit.Sts2.Core.Entities.Gold;
using MegaCrit.Sts2.Core.Entities.Merchant;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Potions;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Hooks;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Models.Relics;
using MegaCrit.Sts2.Core.Multiplayer.Game;
using MegaCrit.Sts2.Core.Nodes.CommonUi;
using MegaCrit.Sts2.Core.Random;
using MegaCrit.Sts2.Core.Rewards;
using MegaCrit.Sts2.Core.Rooms;
using MegaCrit.Sts2.Core.Runs;
using MegaCrit.Sts2.Core.ValueProps;
using SlayTheRelicsExporter.RelicStats.Core;

namespace SlayTheRelicsExporter.RelicStats.Framework;

/// <summary>
/// Central engine-level Harmony observers that bridge STS2 commands and hooks into
/// registered <see cref="RelicStatTracker"/> instances without per-relic patching.
/// </summary>
internal static class EngineObservers
{
    [HarmonyPatch(typeof(PlayerChoiceContext), nameof(PlayerChoiceContext.PushModel), new[] { typeof(AbstractModel) })]
    private static class PlayerChoiceContextPushModelPatch
    {
        [HarmonyPostfix]
        private static void Postfix(PlayerChoiceContext __instance, AbstractModel model)
        {
            if (RelicStatsManager.IsTrackingActive && RelicTrackerRegistry.HasModelType(model.GetType()))
            {
                ActiveModelStack.Push(__instance, model);
            }
        }
    }

    [HarmonyPatch(typeof(PlayerChoiceContext), nameof(PlayerChoiceContext.PopModel), new[] { typeof(AbstractModel) })]
    private static class PlayerChoiceContextPopModelPatch
    {
        [HarmonyPrefix]
        private static void Prefix(PlayerChoiceContext __instance, AbstractModel model) =>
            ActiveModelStack.Pop(__instance, model);
    }

    [HarmonyPatch(typeof(HookPlayerChoiceContext), "ExecuteTaskThenInvokeExecutionFinished", new[] { typeof(Task) })]
    private static class HookPlayerChoiceContextExecutePatch
    {
        [HarmonyPostfix]
        private static void Postfix(HookPlayerChoiceContext __instance, ref Task __result)
        {
            if (__instance.Source is AbstractModel source)
            {
                __result = AsyncTaskTracker.WrapTask(__result, () => ActiveModelStack.Pop(__instance, source));
            }
        }
    }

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
        private static void Prefix(PlayerChoiceContext? choiceContext, out AbstractModel? __state) =>
            __state = RelicStatsManager.IsTrackingActive ? ActiveModelStack.ResolveActiveModel(choiceContext) : null;

        [HarmonyPostfix]
        private static void Postfix(AbstractModel? __state, ref Task<IEnumerable<DamageResult>> __result)
        {
            if (__state == null) return;
            var source = __state;
            __result = AsyncTaskTracker.WrapTask(__result, results =>
            {
                if (!RelicStatsManager.IsTrackingActive) return;
                int total = 0;
                foreach (var r in results)
                {
                    if (r.UnblockedDamage > 0)
                    {
                        total += r.UnblockedDamage;
                    }
                }
                if (total <= 0) return;

                RelicTrackerRegistry.DispatchForModel(source, (tracker, owner, model) =>
                    tracker.OnDamageDealt(owner, model, total, RelicStatsManager.ActiveRunStore));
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
        private static void Prefix(out AbstractModel? __state) =>
            __state = RelicStatsManager.IsTrackingActive ? ActiveModelStack.ResolveActiveModel(null) : null;

        [HarmonyPostfix]
        private static void Postfix(Creature creature, AbstractModel? __state, ref Task<decimal> __result)
        {
            if (__state == null) return;
            var source = __state;
            __result = AsyncTaskTracker.WrapTask(__result, gained =>
            {
                if (!RelicStatsManager.IsTrackingActive) return;
                int amount = (int)gained;
                if (amount <= 0) return;

                RelicTrackerRegistry.DispatchForModel(source, (tracker, owner, model) =>
                    tracker.OnBlockGained(owner, model, creature, amount, RelicStatsManager.ActiveRunStore));
            });
        }
    }

    [HarmonyPatch(typeof(CreatureCmd), nameof(CreatureCmd.Heal), new[] { typeof(Creature), typeof(decimal), typeof(bool) })]
    private static class CreatureCmdHealObserver
    {
        [HarmonyPrefix]
        private static void Prefix(Creature creature, out (AbstractModel Source, int Before)? __state)
        {
            var source = RelicStatsManager.IsTrackingActive ? ActiveModelStack.ResolveActiveModel(null) : null;
            __state = source != null
                ? (source, creature.CurrentHp)
                : null;
        }

        [HarmonyPostfix]
        private static void Postfix(Creature creature, (AbstractModel Source, int Before)? __state, ref Task __result)
        {
            if (__state == null) return;
            var (source, before) = __state.Value;
            __result = AsyncTaskTracker.WrapTask(__result, () =>
            {
                if (!RelicStatsManager.IsTrackingActive) return;
                int gained = Math.Max(0, creature.CurrentHp - before);
                if (gained <= 0) return;

                RelicTrackerRegistry.DispatchForModel(source, (tracker, owner, model) =>
                    tracker.OnHealed(owner, model, creature, gained, RelicStatsManager.ActiveRunStore));
            });
        }
    }

    [HarmonyPatch(typeof(CreatureCmd), nameof(CreatureCmd.GainMaxHp), new[] { typeof(Creature), typeof(decimal) })]
    private static class CreatureCmdGainMaxHpObserver
    {
        [HarmonyPrefix]
        private static void Prefix(Creature creature, out (AbstractModel Source, int Before)? __state)
        {
            var source = RelicStatsManager.IsTrackingActive ? ActiveModelStack.ResolveActiveModel(null) : null;
            __state = source != null
                ? (source, creature.MaxHp)
                : null;
        }

        [HarmonyPostfix]
        private static void Postfix(Creature creature, (AbstractModel Source, int Before)? __state, ref Task __result)
        {
            if (__state == null) return;
            var (source, before) = __state.Value;
            __result = AsyncTaskTracker.WrapTask(__result, () =>
            {
                if (!RelicStatsManager.IsTrackingActive) return;
                int gained = Math.Max(0, creature.MaxHp - before);
                if (gained <= 0) return;

                RelicTrackerRegistry.DispatchForModel(source, (tracker, owner, model) =>
                    tracker.OnMaxHpGained(owner, model, creature, gained, RelicStatsManager.ActiveRunStore));
            });
        }
    }

    [HarmonyPatch(typeof(CreatureCmd), nameof(CreatureCmd.LoseMaxHp), new[] { typeof(PlayerChoiceContext), typeof(Creature), typeof(decimal), typeof(CardModel) })]
    private static class CreatureCmdLoseMaxHpObserver
    {
        [HarmonyPrefix]
        private static void Prefix(
            PlayerChoiceContext? choiceContext,
            Creature creature,
            CardModel? cardSource,
            out (AbstractModel Source, int Before)? __state)
        {
            if (!RelicStatsManager.IsTrackingActive)
            {
                __state = null;
                return;
            }

            AbstractModel? source = (AbstractModel?)cardSource ?? ActiveModelStack.ResolveActiveModel(choiceContext);
            __state = source != null
                ? (source, creature.MaxHp)
                : null;
        }

        [HarmonyPostfix]
        private static void Postfix(Creature creature, (AbstractModel Source, int Before)? __state, ref Task __result)
        {
            if (__state == null) return;
            var (source, before) = __state.Value;
            __result = AsyncTaskTracker.WrapTask(__result, () =>
            {
                if (!RelicStatsManager.IsTrackingActive) return;
                int lost = Math.Max(0, before - creature.MaxHp);
                if (lost <= 0) return;

                RelicTrackerRegistry.DispatchForModel(source, (tracker, owner, model) =>
                    tracker.OnMaxHpLost(owner, model, creature, lost, RelicStatsManager.ActiveRunStore));
            });
        }
    }

    [HarmonyPatch(typeof(PlayerCmd), nameof(PlayerCmd.GainGold), new[] { typeof(decimal), typeof(Player), typeof(bool) })]
    private static class PlayerCmdGainGoldObserver
    {
        [HarmonyPrefix]
        private static void Prefix(Player player, out (AbstractModel Source, int Before)? __state)
        {
            var source = RelicStatsManager.IsTrackingActive ? ActiveModelStack.ResolveActiveModel(null) : null;
            __state = source != null
                ? (source, player.Gold)
                : null;
        }

        [HarmonyPostfix]
        private static void Postfix(Player player, (AbstractModel Source, int Before)? __state, ref Task __result)
        {
            if (__state == null) return;
            var (source, before) = __state.Value;
            __result = AsyncTaskTracker.WrapTask(__result, () =>
            {
                if (!RelicStatsManager.IsTrackingActive) return;
                int gained = Math.Max(0, player.Gold - before);
                if (gained <= 0) return;

                RelicTrackerRegistry.DispatchForModel(source, (tracker, owner, model) =>
                    tracker.OnGoldGained(owner, model, gained, RelicStatsManager.ActiveRunStore));
            });
        }
    }

    [HarmonyPatch(typeof(PlayerCmd), nameof(PlayerCmd.LoseGold), new[] { typeof(decimal), typeof(Player), typeof(GoldLossType) })]
    private static class PlayerCmdLoseGoldObserver
    {
        [HarmonyPrefix]
        private static void Prefix(Player player, out (AbstractModel Source, int Before)? __state)
        {
            var source = RelicStatsManager.IsTrackingActive ? ActiveModelStack.ResolveActiveModel(null) : null;
            __state = source != null
                ? (source, player.Gold)
                : null;
        }

        [HarmonyPostfix]
        private static void Postfix(Player player, (AbstractModel Source, int Before)? __state, ref Task __result)
        {
            if (__state == null) return;
            var (source, before) = __state.Value;
            __result = AsyncTaskTracker.WrapTask(__result, () =>
            {
                if (!RelicStatsManager.IsTrackingActive) return;
                int lost = Math.Max(0, before - player.Gold);
                if (lost <= 0) return;

                RelicTrackerRegistry.DispatchForModel(source, (tracker, owner, model) =>
                    tracker.OnGoldLost(owner, model, lost, RelicStatsManager.ActiveRunStore));
            });
        }
    }

    [HarmonyPatch(typeof(PlayerCmd), nameof(PlayerCmd.GainEnergy), new[] { typeof(decimal), typeof(Player) })]
    private static class PlayerCmdGainEnergyObserver
    {
        [HarmonyPrefix]
        private static void Prefix(Player player, out (AbstractModel Source, int EnergyBefore)? __state)
        {
            var source = RelicStatsManager.IsTrackingActive ? ActiveModelStack.ResolveActiveModel(null) : null;
            if (source == null || player.PlayerCombatState == null)
            {
                __state = null;
                return;
            }
            __state = (source, player.PlayerCombatState.Energy);
        }

        [HarmonyPostfix]
        private static void Postfix(Player player, (AbstractModel Source, int EnergyBefore)? __state, ref Task __result)
        {
            if (__state == null) return;
            var (source, before) = __state.Value;
            __result = AsyncTaskTracker.WrapTask(__result, () =>
            {
                if (!RelicStatsManager.IsTrackingActive) return;
                int gained = Math.Max(0, (player.PlayerCombatState?.Energy ?? before) - before);
                if (gained <= 0) return;

                RelicTrackerRegistry.DispatchForModel(source, (tracker, owner, model) =>
                    tracker.OnEnergyGained(owner, model, gained, RelicStatsManager.ActiveRunStore));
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
        [ThreadStatic]
        private static Stack<(Player Player, decimal Count)>? _activeDrawRequests;

        internal static bool TryPeekActiveDrawCount(Player player, out decimal count)
        {
            if (_activeDrawRequests != null && _activeDrawRequests.Count > 0)
            {
                var top = _activeDrawRequests.Peek();
                if (top.Player == player)
                {
                    count = top.Count;
                    return true;
                }
            }

            count = 0m;
            return false;
        }

        [HarmonyPrefix]
        private static void Prefix(
            PlayerChoiceContext? choiceContext,
            decimal count,
            Player player,
            bool fromHandDraw,
            out (AbstractModel? Source, HandDrawTurnContext? TurnHandDraw, bool PushedDrawRequest) __state)
        {
            if (!RelicStatsManager.IsTrackingActive)
            {
                __state = (null, null, false);
                return;
            }

            _activeDrawRequests ??= new Stack<(Player Player, decimal Count)>();
            _activeDrawRequests.Push((player, count));

            var source = ActiveModelStack.ResolveActiveModel(choiceContext);
            var turnHandDraw = fromHandDraw ? AsyncTaskTracker.ActiveHandDraw : null;
            if (turnHandDraw != null && turnHandDraw.PlayerId != player.NetId)
                turnHandDraw = null;

            __state = (source, turnHandDraw, true);
        }

        [HarmonyPostfix]
        private static void Postfix(
            Player player,
            (AbstractModel? Source, HandDrawTurnContext? TurnHandDraw, bool PushedDrawRequest) __state,
            ref Task<IEnumerable<CardModel>> __result)
        {
            if (__state.PushedDrawRequest && _activeDrawRequests != null && _activeDrawRequests.Count > 0)
            {
                _activeDrawRequests.Pop();
            }

            if (__state.Source == null && __state.TurnHandDraw == null)
                return;

            var (source, turnHandDraw, _) = __state;
            __result = AsyncTaskTracker.WrapTask(__result, drawnCards =>
            {
                if (!RelicStatsManager.IsTrackingActive)
                    return;

                int actualDrawn = drawnCards.Count();
                if (source != null && actualDrawn > 0)
                {
                    RelicTrackerRegistry.DispatchForModel(source, (tracker, owner, model) =>
                        tracker.OnCardsDrawn(owner, model, actualDrawn, RelicStatsManager.ActiveRunStore));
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

    [HarmonyPatch(typeof(Hook), nameof(Hook.ShouldDraw), new[]
    {
        typeof(ICombatState),
        typeof(Player),
        typeof(bool),
        typeof(AbstractModel),
    }, new[]
    {
        ArgumentType.Normal,
        ArgumentType.Normal,
        ArgumentType.Normal,
        ArgumentType.Out,
    })]
    private static class HookShouldDrawObserver
    {
        [HarmonyPostfix]
        private static void Postfix(Player player, AbstractModel? modifier, bool __result)
        {
            if (__result || !RelicStatsManager.IsTrackingActive || modifier is not RelicModel relic)
                return;

            if (!CardPileCmdDrawObserver.TryPeekActiveDrawCount(player, out decimal requestedCount))
                return;

            int blocked = HandDrawAttributor.ComputeBlockedDrawCount(
                requestedCount,
                PileType.Hand.GetPile(player).Cards.Count,
                CardPile.MaxCardsInHand,
                PileType.Draw.GetPile(player).Cards.Count,
                PileType.Discard.GetPile(player).Cards.Count);

            if (blocked <= 0)
                return;

            var owner = RelicStatsManager.TryGetRelicOwner(relic);
            if (owner != null && RelicTrackerRegistry.TryGetByRelicType(relic.GetType(), out var tracker) && tracker != null)
            {
                tracker.OnDrawPrevented(owner, relic, blocked, RelicStatsManager.ActiveRunStore);
            }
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
        private static void Prefix(PlayerChoiceContext? choiceContext, out AbstractModel? __state) =>
            __state = RelicStatsManager.IsTrackingActive ? ActiveModelStack.ResolveActiveModel(choiceContext) : null;

        [HarmonyPostfix]
        private static void Postfix(PowerModel power, decimal amount, AbstractModel? __state, ref Task __result)
        {
            int applied = (int)amount;
            if (__state == null || applied <= 0) return;

            var source = __state;
            __result = AsyncTaskTracker.WrapTask(__result, () =>
            {
                if (!RelicStatsManager.IsTrackingActive) return;
                RelicTrackerRegistry.DispatchForModel(source, (tracker, owner, model) =>
                    tracker.OnPowerApplied(owner, model, power, applied, RelicStatsManager.ActiveRunStore));
            });
        }
    }

    [HarmonyPatch(typeof(OrbCmd), nameof(OrbCmd.Passive), new[]
    {
        typeof(PlayerChoiceContext),
        typeof(OrbModel),
        typeof(Creature),
        typeof(bool),
    })]
    private static class OrbCmdPassiveObserver
    {
        [HarmonyPrefix]
        private static void Prefix(PlayerChoiceContext? choiceContext, OrbModel orb)
        {
            if (!RelicStatsManager.IsTrackingActive || CombatManager.Instance.IsOverOrEnding)
                return;

            var source = ActiveModelStack.ResolveActiveModel(choiceContext);
            RelicTrackerRegistry.DispatchForModel(source, (tracker, owner, model) =>
                tracker.OnOrbPassiveTriggered(owner, model, orb, RelicStatsManager.ActiveRunStore));
        }
    }

    [HarmonyPatch(typeof(CardModel), nameof(CardModel.SetToFreeThisTurn))]
    private static class CardModelSetToFreeThisTurnObserver
    {
        [HarmonyPrefix]
        private static void Prefix(CardModel __instance) => RecordCardMadeFree(__instance);
    }

    [HarmonyPatch(typeof(CardModel), nameof(CardModel.SetToFreeThisCombat))]
    private static class CardModelSetToFreeThisCombatObserver
    {
        [HarmonyPrefix]
        private static void Prefix(CardModel __instance) => RecordCardMadeFree(__instance);
    }

    private static void RecordCardMadeFree(CardModel card)
    {
        if (!RelicStatsManager.IsTrackingActive)
            return;

        var source = ActiveModelStack.ResolveActiveModel(null);
        if (source == null)
            return;

        int energySaved = !card.EnergyCost.CostsX ? Math.Max(0, card.EnergyCost.GetWithModifiers(CostModifiers.Local)) : 0;
        int starsSaved = !card.HasStarCostX ? Math.Max(0, card.CurrentStarCost) : 0;

        RelicTrackerRegistry.DispatchForModel(source, (tracker, owner, model) =>
            tracker.OnCardMadeFree(owner, model, card, energySaved, starsSaved, RelicStatsManager.ActiveRunStore));
    }

    [HarmonyPatch(typeof(CardEnergyCost), nameof(CardEnergyCost.AddUntilPlayed), new[] { typeof(int), typeof(bool) })]
    private static class CardEnergyCostAddUntilPlayedObserver
    {
        [HarmonyPrefix]
        private static void Prefix(CardEnergyCost __instance, int amount, out (AbstractModel Source, int Before)? __state)
        {
            if (!RelicStatsManager.IsTrackingActive || amount >= 0 || __instance.CostsX)
            {
                __state = null;
                return;
            }

            var source = ActiveModelStack.ResolveActiveModel(null);
            __state = source != null
                ? (source, __instance.GetWithModifiers(CostModifiers.Local))
                : null;
        }

        [HarmonyPostfix]
        private static void Postfix(CardEnergyCost __instance, (AbstractModel Source, int Before)? __state)
        {
            if (__state == null || !RelicStatsManager.IsTrackingActive)
                return;

            int saved = Math.Max(0, __state.Value.Before - __instance.GetWithModifiers(CostModifiers.Local));
            if (saved <= 0)
                return;

            RelicTrackerRegistry.DispatchForModel(__state.Value.Source, (tracker, owner, model) =>
                tracker.OnCardEnergyDiscounted(owner, model, saved, RelicStatsManager.ActiveRunStore));
        }
    }

    [HarmonyPatch(typeof(CardCmd), nameof(CardCmd.Transform), new[] { typeof(IEnumerable<CardTransformation>), typeof(Rng), typeof(CardPreviewStyle) })]
    private static class CardCmdTransformObserver
    {
        [HarmonyPrefix]
        private static void Prefix(
            ref IEnumerable<CardTransformation> transformations,
            out (bool Active, AbstractModel? Source, List<string>? OriginalTitles) __state)
        {
            if (!RelicStatsManager.IsTrackingActive)
            {
                __state = (false, null, null);
                return;
            }

            var source = ActiveModelStack.ResolveActiveModel(null);
            List<string>? originalTitles = null;
            if (source != null)
            {
                var list = transformations as IList<CardTransformation> ?? transformations.ToList();
                transformations = list;
                originalTitles = list.Select(t => t.Original.Title).ToList();
            }

            __state = (true, source, originalTitles);
        }

        [HarmonyPostfix]
        private static void Postfix(
            (bool Active, AbstractModel? Source, List<string>? OriginalTitles) __state,
            ref Task<IEnumerable<CardPileAddResult>> __result)
        {
            if (!__state.Active) return;
            var ( _, source, originalTitles) = __state;
            __result = AsyncTaskTracker.WrapTask(__result, results =>
            {
                if (!RelicStatsManager.IsTrackingActive) return;
                var resultList = results as IList<CardPileAddResult> ?? results.ToList();

                if (source != null)
                {
                    var titles = resultList
                        .Where(r => r.success && r.cardAdded != null)
                        .Select(r => r.cardAdded!.Title)
                        .ToList();

                    if (titles.Count > 0)
                    {
                        RelicTrackerRegistry.DispatchForModel(source, (tracker, owner, model) =>
                            tracker.OnCardsTransformed(owner, model, titles, RelicStatsManager.ActiveRunStore));
                    }

                    if (originalTitles != null && originalTitles.Count > 0 && resultList.Any(r => r.success))
                    {
                        RelicTrackerRegistry.DispatchForModel(source, (tracker, owner, model) =>
                            tracker.OnOriginalCardsTransformed(owner, model, originalTitles, RelicStatsManager.ActiveRunStore));
                    }
                }

                foreach (var r in resultList)
                {
                    if (!r.success || r.cardAdded == null || r.modifyingModels == null)
                        continue;

                    foreach (var relic in r.modifyingModels.OfType<RelicModel>())
                    {
                        DispatchModifiedCardAddedToDeck(relic, r.cardAdded);
                    }
                }
            });
        }
    }

    [HarmonyPatch(typeof(CardCmd), nameof(CardCmd.Upgrade), new[] { typeof(IEnumerable<CardModel>), typeof(CardPreviewStyle) })]
    private static class CardCmdUpgradeObserver
    {
        [HarmonyPrefix]
        private static void Prefix(
            ref IEnumerable<CardModel> cards,
            out (AbstractModel Source, List<string> Titles)? __state)
        {
            if (!RelicStatsManager.IsTrackingActive || CombatManager.Instance.IsEnding)
            {
                __state = null;
                return;
            }

            var source = ActiveModelStack.ResolveActiveModel(null);
            if (source == null)
            {
                __state = null;
                return;
            }

            var list = cards as IList<CardModel> ?? cards.ToList();
            cards = list;

            var titles = list.Where(c => c.IsUpgradable).Select(c => c.Title).ToList();
            __state = titles.Count > 0 ? (source, titles) : null;
        }

        [HarmonyPostfix]
        private static void Postfix((AbstractModel Source, List<string> Titles)? __state)
        {
            if (__state == null) return;
            var (source, titles) = __state.Value;
            RelicTrackerRegistry.DispatchForModel(source, (tracker, owner, model) =>
                tracker.OnCardsUpgraded(owner, model, titles, RelicStatsManager.ActiveRunStore));
        }
    }

    [HarmonyPatch(typeof(CombatManager), "SetupPlayerTurn")]
    private static class SetupPlayerTurnHandDrawPatch
    {
        [HarmonyPrefix]
        private static void Prefix(Player player, out HandDrawTurnContext? __state)
        {
            __state = RelicStatsManager.IsTrackingActive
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
            if (!RelicStatsManager.IsEnabled || handCtx == null || handCtx.PlayerId != player.NetId || IterateCombatHookListenersMethod == null)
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

    [HarmonyPatch(typeof(Hook), nameof(Hook.ModifyRewards), new[] { typeof(IRunState), typeof(Player), typeof(List<Reward>), typeof(AbstractRoom) })]
    private static class HookModifyRewardsObserver
    {
        [HarmonyPostfix]
        private static void Postfix(Player player, IEnumerable<AbstractModel> __result)
        {
            if (!RelicStatsManager.IsTrackingActive)
                return;

            foreach (var relic in __result.OfType<RelicModel>())
            {
                if (RelicTrackerRegistry.TryGetByRelicType(relic.GetType(), out var tracker) && tracker != null)
                {
                    tracker.OnModifiedRewards(player, relic, RelicStatsManager.ActiveRunStore);
                }
            }
        }
    }

    [HarmonyPatch(typeof(Hook), nameof(Hook.ModifyRestSiteHealRewards), new[] { typeof(IRunState), typeof(Player), typeof(List<Reward>), typeof(bool) })]
    private static class HookModifyRestSiteHealRewardsObserver
    {
        [HarmonyPostfix]
        private static void Postfix(Player player, IEnumerable<AbstractModel> __result)
        {
            if (!RelicStatsManager.IsTrackingActive)
                return;

            foreach (var relic in __result.OfType<RelicModel>())
            {
                if (RelicTrackerRegistry.TryGetByRelicType(relic.GetType(), out var tracker) && tracker != null)
                {
                    tracker.OnModifiedRestSiteHealRewards(player, relic, RelicStatsManager.ActiveRunStore);
                }
            }
        }
    }

    [HarmonyPatch(typeof(Hook), nameof(Hook.AfterModifyingOrbPassiveTriggerCount), new[] { typeof(ICombatState), typeof(OrbModel), typeof(IEnumerable<AbstractModel>) })]
    private static class HookAfterModifyingOrbPassiveTriggerCountObserver
    {
        [HarmonyPostfix]
        private static void Postfix(OrbModel orb, IEnumerable<AbstractModel> modifiers, ref Task __result)
        {
            if (!RelicStatsManager.IsTrackingActive)
                return;

            var relicModifiers = modifiers.OfType<RelicModel>().ToList();
            if (relicModifiers.Count == 0)
                return;

            __result = AsyncTaskTracker.WrapTask(__result, () =>
            {
                if (!RelicStatsManager.IsTrackingActive) return;
                foreach (var relic in relicModifiers)
                {
                    var owner = RelicStatsManager.TryGetRelicOwner(relic);
                    if (owner != null && RelicTrackerRegistry.TryGetByRelicType(relic.GetType(), out var tracker) && tracker != null)
                    {
                        tracker.OnModifiedOrbPassiveTriggerCount(owner, relic, orb, RelicStatsManager.ActiveRunStore);
                    }
                }
            });
        }
    }

    [HarmonyPatch(typeof(Hook), nameof(Hook.AfterModifyingBlockAmount), new[]
    {
        typeof(ICombatState),
        typeof(decimal),
        typeof(CardModel),
        typeof(CardPlay),
        typeof(IEnumerable<AbstractModel>),
    })]
    private static class HookAfterModifyingBlockAmountObserver
    {
        [HarmonyPostfix]
        private static void Postfix(
            decimal modifiedBlock,
            CardModel? cardSource,
            CardPlay? cardPlay,
            IEnumerable<AbstractModel> modifiers,
            ref Task __result)
        {
            if (!RelicStatsManager.IsTrackingActive)
                return;

            var relicModifiers = modifiers.OfType<RelicModel>().ToList();
            if (relicModifiers.Count == 0)
                return;

            __result = AsyncTaskTracker.WrapTask(__result, () =>
            {
                if (!RelicStatsManager.IsTrackingActive) return;
                foreach (var relic in relicModifiers)
                {
                    var owner = RelicStatsManager.TryGetRelicOwner(relic);
                    if (owner != null && RelicTrackerRegistry.TryGetByRelicType(relic.GetType(), out var tracker) && tracker != null)
                    {
                        tracker.OnModifiedBlockAmount(owner, relic, modifiedBlock, cardSource, cardPlay, RelicStatsManager.ActiveRunStore);
                    }
                }
            });
        }
    }

    [HarmonyPatch(typeof(Hook), nameof(Hook.ShouldPlayerResetEnergy), new[] { typeof(ICombatState), typeof(Player) })]
    private static class HookShouldPlayerResetEnergyObserver
    {
        [HarmonyPostfix]
        private static void Postfix(Player player, bool __result)
        {
            if (__result || !RelicStatsManager.IsTrackingActive || player.PlayerCombatState == null)
                return;

            int energyRetained = player.PlayerCombatState.Energy;
            if (energyRetained <= 0)
                return;

            RelicTrackerRegistry.NotifyOwnedRelics(player, (tracker, relic) =>
                tracker.OnPreventedEnergyReset(player, relic, energyRetained, RelicStatsManager.ActiveRunStore));
        }
    }

    [HarmonyPatch(typeof(Hook), nameof(Hook.BeforeCardPlayed), new[] { typeof(ICombatState), typeof(CardPlay) })]
    private static class HookBeforeCardPlayedObserver
    {
        [HarmonyPrefix]
        private static void Prefix(CardPlay cardPlay, out AbstractModel? __state) =>
            __state = RelicStatsManager.IsTrackingActive && cardPlay.IsAutoPlay && cardPlay.PlayIndex == 0
                ? ActiveModelStack.ResolveActiveModel(null)
                : null;

        [HarmonyPostfix]
        private static void Postfix(CardPlay cardPlay, AbstractModel? __state, ref Task __result)
        {
            if (!RelicStatsManager.IsTrackingActive)
                return;

            var player = cardPlay.Card.Owner;
            var autoPlaySource = __state;
            __result = AsyncTaskTracker.WrapTask(__result, () =>
            {
                if (!RelicStatsManager.IsTrackingActive) return;
                RelicTrackerRegistry.NotifyOwnedRelics(player, (tracker, relic) =>
                    tracker.OnBeforeCardPlayed(player, relic, cardPlay, RelicStatsManager.ActiveRunStore));

                if (autoPlaySource != null)
                {
                    RelicTrackerRegistry.DispatchForModel(autoPlaySource, (tracker, owner, model) =>
                        tracker.OnCardAutoPlayed(owner, model, cardPlay, RelicStatsManager.ActiveRunStore));
                }
            });
        }
    }

    [HarmonyPatch(typeof(Hook), nameof(Hook.AfterCardDrawn), new[]
    {
        typeof(ICombatState),
        typeof(PlayerChoiceContext),
        typeof(CardModel),
        typeof(bool),
    })]
    private static class HookAfterCardDrawnObserver
    {
        [HarmonyPrefix]
        private static void Prefix(CardModel card, out int __state)
        {
            if (!RelicStatsManager.IsTrackingActive || card.EnergyCost.Canonical < 0 || card.EnergyCost.CostsX)
            {
                __state = -1;
                return;
            }
            __state = card.EnergyCost.GetWithModifiers(CostModifiers.Local);
        }

        [HarmonyPostfix]
        private static void Postfix(CardModel card, int __state, ref Task __result)
        {
            if (__state < 0)
                return;

            int preCost = __state;
            __result = AsyncTaskTracker.WrapTask(__result, () =>
            {
                if (!RelicStatsManager.IsTrackingActive) return;
                int newCost = card.EnergyCost.GetWithModifiers(CostModifiers.Local);
                var player = card.Owner;
                RelicTrackerRegistry.NotifyOwnedRelics(player, (tracker, relic) =>
                    tracker.OnCardDrawn(player, relic, card, preCost, newCost, RelicStatsManager.ActiveRunStore));
            });
        }
    }

    [HarmonyPatch(typeof(MerchantEntry), nameof(MerchantEntry.OnTryPurchaseUnsynchronized), new[] { typeof(MerchantInventory), typeof(bool) })]
    private static class MerchantEntryBaseCostCapturePatch
    {
        private static readonly FieldInfo? CostField = AccessTools.Field(typeof(MerchantEntry), "_cost");
        internal static readonly ConditionalWeakTable<MerchantEntry, StrongBox<int>> CapturedBaseCost = new();

        [HarmonyPrefix]
        private static void Prefix(
            MerchantEntry __instance,
            bool ignoreCost,
            out (AbstractModel Source, int ItemCost)? __state)
        {
            if (!RelicStatsManager.IsTrackingActive)
            {
                CapturedBaseCost.Remove(__instance);
                __state = null;
                return;
            }

            if (ignoreCost)
            {
                CapturedBaseCost.Remove(__instance);
                var source = ActiveModelStack.ResolveActiveModel(null);
                __state = source != null && __instance.IsStocked
                    ? (source, __instance.Cost)
                    : null;
                return;
            }

            __state = null;
            if (CostField?.GetValue(__instance) is int baseCost)
            {
                CapturedBaseCost.GetOrCreateValue(__instance).Value = baseCost;
            }
        }

        [HarmonyPostfix]
        private static void Postfix((AbstractModel Source, int ItemCost)? __state, ref Task<bool> __result)
        {
            if (__state == null)
                return;

            var (source, itemCost) = __state.Value;
            __result = AsyncTaskTracker.WrapTask(__result, success =>
            {
                if (!RelicStatsManager.IsTrackingActive || !success || itemCost <= 0)
                    return;

                RelicTrackerRegistry.DispatchForModel(source, (tracker, owner, model) =>
                    tracker.OnFreeShopItemObtained(owner, model, itemCost, RelicStatsManager.ActiveRunStore));
            });
        }
    }

    [HarmonyPatch(typeof(Hook), nameof(Hook.AfterItemPurchased), new[] { typeof(IRunState), typeof(Player), typeof(MerchantEntry), typeof(int) })]
    private static class HookAfterItemPurchasedObserver
    {
        [HarmonyPostfix]
        private static void Postfix(Player player, MerchantEntry itemPurchased, int goldSpent, ref Task __result)
        {
            if (!RelicStatsManager.IsTrackingActive) return;
            if (player.RunState.CurrentRoom is not MerchantRoom) return;
            if (!MerchantEntryBaseCostCapturePatch.CapturedBaseCost.TryGetValue(itemPurchased, out var box))
                return;

            int baseCost = box.Value;
            MerchantEntryBaseCostCapturePatch.CapturedBaseCost.Remove(itemPurchased);

            int saved = Math.Max(0, baseCost - goldSpent);
            if (saved <= 0) return;

            __result = AsyncTaskTracker.WrapTask(__result, () =>
            {
                if (!RelicStatsManager.IsTrackingActive) return;
                var seenKeys = new HashSet<string>(StringComparer.Ordinal);
                RelicTrackerRegistry.NotifyOwnedRelics(player, (tracker, _) =>
                {
                    if (seenKeys.Add(tracker.StorageKey))
                    {
                        tracker.OnShopItemPurchased(player, saved, RelicStatsManager.ActiveRunStore);
                    }
                });
            });
        }
    }

    [HarmonyPatch(typeof(PotionCmd), nameof(PotionCmd.TryToProcure), new[] { typeof(PotionModel), typeof(Player), typeof(int) })]
    private static class PotionCmdTryToProcureObserver
    {
        [HarmonyPrefix]
        private static void Prefix(out AbstractModel? __state) =>
            __state = RelicStatsManager.IsTrackingActive ? ActiveModelStack.ResolveActiveModel(null) : null;

        [HarmonyPostfix]
        private static void Postfix(PotionModel potion, AbstractModel? __state, ref Task<PotionProcureResult> __result)
        {
            if (__state == null) return;
            var source = __state;
            __result = AsyncTaskTracker.WrapTask(__result, result =>
            {
                if (!RelicStatsManager.IsTrackingActive || !result.success) return;
                RelicTrackerRegistry.DispatchForModel(source, (tracker, owner, model) =>
                    tracker.OnPotionProcured(owner, model, potion, RelicStatsManager.ActiveRunStore));
            });
        }
    }

    [HarmonyPatch(typeof(CardCmd), nameof(CardCmd.Exhaust), new[] { typeof(PlayerChoiceContext), typeof(CardModel), typeof(bool), typeof(bool) })]
    private static class CardCmdExhaustObserver
    {
        [HarmonyPrefix]
        private static void Prefix(PlayerChoiceContext? choiceContext, out AbstractModel? __state) =>
            __state = RelicStatsManager.IsTrackingActive ? ActiveModelStack.ResolveActiveModel(choiceContext) : null;

        [HarmonyPostfix]
        private static void Postfix(CardModel card, AbstractModel? __state, ref Task<CardPileAddResult?> __result)
        {
            if (__state == null) return;
            var source = __state;
            __result = AsyncTaskTracker.WrapTask(__result, result =>
            {
                if (!RelicStatsManager.IsTrackingActive || result is not { success: true }) return;
                RelicTrackerRegistry.DispatchForModel(source, (tracker, owner, model) =>
                    tracker.OnCardExhausted(owner, model, card, RelicStatsManager.ActiveRunStore));
            });
        }
    }

    private static readonly ConditionalWeakTable<IEnumerable<AbstractModel>, List<(Player Owner, RelicModel Relic, int Delta)>> PendingDamageAttributions = new();

    [HarmonyPatch(typeof(Hook), nameof(Hook.ModifyDamage), new[]
    {
        typeof(IRunState),
        typeof(ICombatState),
        typeof(Creature),
        typeof(Creature),
        typeof(decimal),
        typeof(ValueProp),
        typeof(CardModel),
        typeof(CardPlay),
        typeof(ModifyDamageHookType),
        typeof(CardPreviewMode),
        typeof(IEnumerable<AbstractModel>),
    }, new[]
    {
        ArgumentType.Normal,
        ArgumentType.Normal,
        ArgumentType.Normal,
        ArgumentType.Normal,
        ArgumentType.Normal,
        ArgumentType.Normal,
        ArgumentType.Normal,
        ArgumentType.Normal,
        ArgumentType.Normal,
        ArgumentType.Normal,
        ArgumentType.Out,
    })]
    private static class HookModifyDamageObserver
    {
        [HarmonyPostfix]
        private static void Postfix(
            IRunState runState,
            ICombatState? combatState,
            Creature? target,
            Creature? dealer,
            decimal damage,
            ValueProp props,
            CardModel? cardSource,
            CardPlay? cardPlay,
            ModifyDamageHookType modifyDamageHookType,
            CardPreviewMode previewMode,
            IEnumerable<AbstractModel> modifiers)
        {
            if (!RelicStatsManager.IsTrackingActive || previewMode != CardPreviewMode.None || modifiers == null)
                return;

            bool hasCandidate = false;
            foreach (var item in modifiers)
            {
                if (item is RelicModel relic &&
                    RelicTrackerRegistry.TryGetByRelicType(relic.GetType(), out var tr) &&
                    tr != null &&
                    tr.DamageModifierRole != DamageModifierRole.None)
                {
                    hasCandidate = true;
                    break;
                }
                if (item is WeakPower && props.IsPoweredAttack() && target?.Player?.GetRelic<PaperKrane>() != null)
                {
                    hasCandidate = true;
                    break;
                }
                if (item is VulnerablePower && props.IsPoweredAttack() && dealer?.Player?.GetRelic<PaperPhrog>() != null)
                {
                    hasCandidate = true;
                    break;
                }
                if (item is ConductorsBatonPower && props.IsPoweredAttack() && target?.Player?.GetRelic<ConductorsBaton>() != null)
                {
                    hasCandidate = true;
                    break;
                }
            }

            if (!hasCandidate)
                return;

            decimal num = damage;
            if (cardSource?.Enchantment != null)
            {
                if (modifyDamageHookType.HasFlag(ModifyDamageHookType.Additive))
                {
                    num += cardSource.Enchantment.EnchantDamageAdditive(num, props);
                }
                if (modifyDamageHookType.HasFlag(ModifyDamageHookType.Multiplicative))
                {
                    num *= cardSource.Enchantment.EnchantDamageMultiplicative(num, props);
                }
            }

            var additiveRelics = new List<(RelicModel Relic, decimal Delta)>();
            if (modifyDamageHookType.HasFlag(ModifyDamageHookType.Additive))
            {
                foreach (var item in runState.IterateHookListeners(combatState))
                {
                    decimal add = item.ModifyDamageAdditive(target, num, props, dealer, cardSource, cardPlay);
                    num += add;
                    if (add > 0m &&
                        item is RelicModel relic &&
                        RelicTrackerRegistry.TryGetByRelicType(relic.GetType(), out var tr) &&
                        tr?.DamageModifierRole == DamageModifierRole.AdditiveAdded)
                    {
                        additiveRelics.Add((relic, add));
                    }
                }
            }
            decimal baseWithAdd = num;

            var multEntries = new List<(AbstractModel Model, decimal Mult)>();
            decimal totalMult = 1m;
            if (modifyDamageHookType.HasFlag(ModifyDamageHookType.Multiplicative))
            {
                foreach (var item in runState.IterateHookListeners(combatState))
                {
                    decimal m = item.ModifyDamageMultiplicative(target, num, props, dealer, cardSource, cardPlay);
                    num *= m;
                    if (m != 1m)
                    {
                        multEntries.Add((item, m));
                        totalMult *= m;
                    }
                }
                foreach (var item in runState.IterateHookListeners(combatState))
                {
                    decimal m = item.ModifyDamageMultiplicativeLate(target, num, props, dealer, cardSource, cardPlay);
                    num *= m;
                    if (m != 1m)
                    {
                        multEntries.Add((item, m));
                        totalMult *= m;
                    }
                }
            }

            decimal lowestCap = decimal.MaxValue;
            if (modifyDamageHookType.HasFlag(ModifyDamageHookType.Cap))
            {
                foreach (var item in runState.IterateHookListeners(combatState))
                {
                    decimal cap = item.ModifyDamageCap(target, props, dealer, cardSource, cardPlay);
                    if (cap < lowestCap)
                    {
                        lowestCap = cap;
                    }
                }
            }
            decimal? damageCap = lowestCap < decimal.MaxValue ? lowestCap : null;

            var deltas = new List<(Player Owner, RelicModel Relic, int Delta)>();
            foreach (var (relic, add) in additiveRelics)
            {
                int delta = DamageModifierAttributor.ComputeAdditiveAdded(baseWithAdd, add, totalMult, damageCap);
                if (delta > 0)
                {
                    var owner = RelicStatsManager.TryGetRelicOwner(relic);
                    if (owner != null)
                    {
                        deltas.Add((owner, relic, delta));
                    }
                }
            }

            for (int i = 0; i < multEntries.Count; i++)
            {
                var (model, multWith) = multEntries[i];
                decimal otherMult = 1m;
                for (int j = 0; j < multEntries.Count; j++)
                {
                    if (i != j)
                    {
                        otherMult *= multEntries[j].Mult;
                    }
                }

                if (model is RelicModel mRelic &&
                    RelicTrackerRegistry.TryGetByRelicType(mRelic.GetType(), out var tr) &&
                    tr != null &&
                    (tr.DamageModifierRole == DamageModifierRole.MultiplicativeAdded ||
                     tr.DamageModifierRole == DamageModifierRole.MultiplicativePrevented))
                {
                    int delta = tr.DamageModifierRole == DamageModifierRole.MultiplicativeAdded
                        ? DamageModifierAttributor.ComputeMultiplicativeAdded(baseWithAdd, multWith, 1m, otherMult, damageCap)
                        : DamageModifierAttributor.ComputeMultiplicativePrevented(baseWithAdd, multWith, 1m, otherMult, damageCap);
                    if (delta > 0)
                    {
                        var owner = RelicStatsManager.TryGetRelicOwner(mRelic);
                        if (owner != null)
                        {
                            deltas.Add((owner, mRelic, delta));
                        }
                    }
                }
                else if (model is WeakPower weak && props.IsPoweredAttack() && dealer == weak.Owner && target != null)
                {
                    var krane = target.Player?.GetRelic<PaperKrane>();
                    if (krane != null)
                    {
                        decimal withoutKrane = weak.DynamicVars["DamageDecrease"].BaseValue;
                        var debil = dealer.GetPower<DebilitatePower>();
                        if (debil != null)
                        {
                            withoutKrane = debil.ModifyWeakMultiplier(dealer, withoutKrane, props, dealer, cardSource);
                        }

                        int delta = DamageModifierAttributor.ComputeMultiplicativePrevented(
                            baseWithAdd, multWith, withoutKrane, otherMult, damageCap);
                        if (delta > 0)
                        {
                            var owner = RelicStatsManager.TryGetRelicOwner(krane);
                            if (owner != null)
                            {
                                deltas.Add((owner, krane, delta));
                            }
                        }
                    }
                }
                else if (model is VulnerablePower vuln && props.IsPoweredAttack() && target == vuln.Owner && dealer != null)
                {
                    var phrog = dealer.Player?.GetRelic<PaperPhrog>();
                    if (phrog != null)
                    {
                        decimal withoutPhrog = vuln.DynamicVars["DamageIncrease"].BaseValue;
                        var cruelty = dealer.GetPower<CrueltyPower>() ?? dealer.PetOwner?.Creature.GetPower<CrueltyPower>();
                        if (cruelty != null)
                        {
                            withoutPhrog = cruelty.ModifyVulnerableMultiplier(target, withoutPhrog, props, dealer, cardSource);
                        }
                        var debil = target.GetPower<DebilitatePower>();
                        if (debil != null)
                        {
                            withoutPhrog = debil.ModifyVulnerableMultiplier(target, withoutPhrog, props, dealer, cardSource);
                        }

                        int delta = DamageModifierAttributor.ComputeMultiplicativeAdded(
                            baseWithAdd, multWith, withoutPhrog, otherMult, damageCap);
                        if (delta > 0)
                        {
                            var owner = RelicStatsManager.TryGetRelicOwner(phrog);
                            if (owner != null)
                            {
                                deltas.Add((owner, phrog, delta));
                            }
                        }
                    }
                }
                else if (model is ConductorsBatonPower batonPower && props.IsPoweredAttack() && target == batonPower.Owner)
                {
                    var baton = target.Player?.GetRelic<ConductorsBaton>();
                    if (baton != null)
                    {
                        int delta = DamageModifierAttributor.ComputeMultiplicativePrevented(
                            baseWithAdd, multWith, 1m, otherMult, damageCap);
                        if (delta > 0)
                        {
                            var owner = RelicStatsManager.TryGetRelicOwner(baton);
                            if (owner != null)
                            {
                                deltas.Add((owner, baton, delta));
                            }
                        }
                    }
                }
            }

            if (deltas.Count > 0)
            {
                PendingDamageAttributions.AddOrUpdate(modifiers, deltas);
            }
        }
    }

    [HarmonyPatch(typeof(Hook), nameof(Hook.AfterModifyingDamageAmount), new[]
    {
        typeof(IRunState),
        typeof(ICombatState),
        typeof(CardModel),
        typeof(IEnumerable<AbstractModel>),
    })]
    private static class HookAfterModifyingDamageAmountObserver
    {
        [HarmonyPrefix]
        private static void Prefix(IEnumerable<AbstractModel> modifiers)
        {
            if (!RelicStatsManager.IsTrackingActive || modifiers == null)
                return;

            if (!PendingDamageAttributions.TryGetValue(modifiers, out var deltas))
                return;

            PendingDamageAttributions.Remove(modifiers);
            foreach (var (owner, relic, delta) in deltas)
            {
                if (RelicTrackerRegistry.TryGetByRelicType(relic.GetType(), out var tracker) && tracker != null)
                {
                    tracker.OnDamageModifierDelta(owner, relic, delta, RelicStatsManager.ActiveRunStore);
                }
            }
        }
    }

    [HarmonyPatch(typeof(Hook), nameof(Hook.AfterStarsGained), new[] { typeof(ICombatState), typeof(int), typeof(Player) })]
    private static class HookAfterStarsGainedObserver
    {
        [HarmonyPrefix]
        private static void Prefix(int amount, Player gainer)
        {
            if (!RelicStatsManager.IsTrackingActive || amount <= 0)
                return;

            var source = ActiveModelStack.ResolveActiveModel(null);
            if (source == null)
                return;

            RelicTrackerRegistry.DispatchForModel(source, (tracker, owner, model) =>
            {
                if (owner == gainer)
                {
                    tracker.OnStarsGained(owner, model, amount, RelicStatsManager.ActiveRunStore);
                }
            });
        }
    }

    [HarmonyPatch(typeof(OstyCmd), nameof(OstyCmd.Summon), new[] { typeof(PlayerChoiceContext), typeof(Player), typeof(decimal), typeof(AbstractModel) })]
    private static class OstyCmdSummonObserver
    {
        [HarmonyPrefix]
        private static void Prefix(PlayerChoiceContext? choiceContext, AbstractModel? source, out AbstractModel? __state) =>
            __state = RelicStatsManager.IsTrackingActive ? (source ?? ActiveModelStack.ResolveActiveModel(choiceContext)) : null;

        [HarmonyPostfix]
        private static void Postfix(AbstractModel? __state, ref Task<SummonResult> __result)
        {
            if (__state == null) return;
            var modelSource = __state;
            __result = AsyncTaskTracker.WrapTask(__result, result =>
            {
                if (!RelicStatsManager.IsTrackingActive) return;
                int summoned = (int)result.Amount;
                if (summoned <= 0) return;

                RelicTrackerRegistry.DispatchForModel(modelSource, (tracker, owner, model) =>
                    tracker.OnOstySummoned(owner, model, summoned, RelicStatsManager.ActiveRunStore));
            });
        }
    }

    [HarmonyPatch(typeof(Hook), nameof(Hook.AfterEnergyReset), new[] { typeof(ICombatState), typeof(Player) })]
    private static class HookAfterEnergyResetObserver
    {
        [HarmonyPrefix]
        private static void Prefix(Player player)
        {
            if (!RelicStatsManager.IsTrackingActive || player.PlayerCombatState == null)
                return;

            RelicTrackerRegistry.NotifyOwnedRelics(player, (tracker, relic) =>
                tracker.OnTurnEnergyReset(player, relic, RelicStatsManager.ActiveRunStore));
        }
    }

    [HarmonyPatch(typeof(Hook), nameof(Hook.AfterPreventingBlockClear), new[] { typeof(ICombatState), typeof(AbstractModel), typeof(Creature) })]
    private static class HookAfterPreventingBlockClearObserver
    {
        [HarmonyPrefix]
        private static void Prefix(AbstractModel? preventer, Creature creature)
        {
            if (!RelicStatsManager.IsTrackingActive || preventer is not RelicModel relic || creature.Block <= 0)
                return;

            var owner = RelicStatsManager.TryGetRelicOwner(relic);
            if (owner != null && RelicTrackerRegistry.TryGetByRelicType(relic.GetType(), out var tracker) && tracker != null)
            {
                tracker.OnPreventedBlockClear(owner, relic, creature, creature.Block, RelicStatsManager.ActiveRunStore);
            }
        }
    }

    [HarmonyPatch(typeof(Hook), nameof(Hook.AfterModifyingCardPlayCount), new[] { typeof(ICombatState), typeof(CardModel), typeof(IEnumerable<AbstractModel>) })]
    private static class HookAfterModifyingCardPlayCountObserver
    {
        [HarmonyPrefix]
        private static void Prefix(CardModel card, IEnumerable<AbstractModel>? modifiers)
        {
            if (!RelicStatsManager.IsTrackingActive || modifiers == null)
                return;

            foreach (var relic in modifiers.OfType<RelicModel>())
            {
                var owner = RelicStatsManager.TryGetRelicOwner(relic);
                if (owner != null && RelicTrackerRegistry.TryGetByRelicType(relic.GetType(), out var tracker) && tracker != null)
                {
                    tracker.OnModifiedCardPlayCount(owner, relic, card, RelicStatsManager.ActiveRunStore);
                }
            }
        }
    }

    private static readonly ConditionalWeakTable<CardModel, CardCreationResult> CardCreationResultsByCard = new();

    private static void DispatchModifiedCardAddedToDeck(RelicModel relic, CardModel card)
    {
        var owner = RelicStatsManager.TryGetRelicOwner(relic);
        if (owner != null && RelicTrackerRegistry.TryGetByRelicType(relic.GetType(), out var tracker) && tracker != null)
        {
            tracker.OnModifiedCardAddedToDeck(owner, relic, card, RelicStatsManager.ActiveRunStore);
        }
    }

    [HarmonyPatch(typeof(CardCreationResult), nameof(CardCreationResult.ModifyCard), new[] { typeof(CardModel), typeof(RelicModel) })]
    private static class CardCreationResultModifyCardWithRelicObserver
    {
        [HarmonyPostfix]
        private static void Postfix(CardCreationResult __instance, CardModel card)
        {
            if (RelicStatsManager.IsTrackingActive)
            {
                CardCreationResultsByCard.AddOrUpdate(card, __instance);
            }
        }
    }

    [HarmonyPatch(typeof(CardCreationResult), nameof(CardCreationResult.ModifyCard), new[] { typeof(CardModel) })]
    private static class CardCreationResultModifyCardObserver
    {
        [HarmonyPostfix]
        private static void Postfix(CardCreationResult __instance, CardModel card)
        {
            if (RelicStatsManager.IsTrackingActive)
            {
                CardCreationResultsByCard.AddOrUpdate(card, __instance);
            }
        }
    }

    [HarmonyPatch(typeof(CardPileCmd), nameof(CardPileCmd.Add), new[]
    {
        typeof(IEnumerable<CardModel>),
        typeof(CardPile),
        typeof(CardPilePosition),
        typeof(AbstractModel),
        typeof(bool),
        typeof(bool),
    })]
    private static class CardPileCmdAddDeckObserver
    {
        [HarmonyPrefix]
        private static void Prefix(
            ref IEnumerable<CardModel> cards,
            CardPile newPile,
            AbstractModel? clonedBy,
            out (PileType TargetPile, List<CardModel>? InputCards, AbstractModel? Source)? __state)
        {
            if (!RelicStatsManager.IsTrackingActive)
            {
                __state = null;
                return;
            }

            if (newPile.Type == PileType.Deck)
            {
                var list = cards.ToList();
                cards = list;
                var source = clonedBy ?? ActiveModelStack.ResolveActiveModel(null);
                __state = (PileType.Deck, list, source);
                return;
            }

            if (newPile.Type == PileType.Hand)
            {
                var source = ActiveModelStack.ResolveActiveModel(null);
                __state = source != null ? (PileType.Hand, null, source) : null;
                return;
            }

            __state = null;
        }

        [HarmonyPostfix]
        private static void Postfix(
            (PileType TargetPile, List<CardModel>? InputCards, AbstractModel? Source)? __state,
            ref Task<IReadOnlyList<CardPileAddResult>> __result)
        {
            if (__state == null)
                return;

            var (targetPile, inputCards, source) = __state.Value;
            __result = AsyncTaskTracker.WrapTask(__result, results =>
            {
                if (!RelicStatsManager.IsTrackingActive)
                    return;

                if (targetPile == PileType.Hand)
                {
                    if (source == null)
                        return;

                    var movedToHand = results.Where(r => r.success && r.cardAdded != null).Select(r => r.cardAdded!).ToList();
                    if (movedToHand.Count > 0)
                    {
                        RelicTrackerRegistry.DispatchForModel(source, (tracker, owner, model) =>
                            tracker.OnCardsAddedToHand(owner, model, movedToHand, RelicStatsManager.ActiveRunStore));
                    }
                    return;
                }

                if (inputCards == null)
                    return;

                List<CardModel>? addedCards = null;
                int count = Math.Min(inputCards.Count, results.Count);
                for (int i = 0; i < count; i++)
                {
                    var r = results[i];
                    if (!r.success || r.oldPile != null || r.cardAdded == null)
                        continue;

                    addedCards ??= new List<CardModel>();
                    addedCards.Add(r.cardAdded);

                    HashSet<RelicModel>? notified = null;
                    if (CardCreationResultsByCard.TryGetValue(inputCards[i], out var creationResult))
                    {
                        CardCreationResultsByCard.Remove(inputCards[i]);
                        foreach (var relic in creationResult.ModifyingRelics)
                        {
                            notified ??= new HashSet<RelicModel>();
                            if (notified.Add(relic))
                            {
                                DispatchModifiedCardAddedToDeck(relic, r.cardAdded);
                            }
                        }
                    }

                    if (r.modifyingModels != null)
                    {
                        foreach (var relic in r.modifyingModels.OfType<RelicModel>())
                        {
                            notified ??= new HashSet<RelicModel>();
                            if (notified.Add(relic))
                            {
                                DispatchModifiedCardAddedToDeck(relic, r.cardAdded);
                            }
                        }
                    }
                }

                if (source != null && addedCards != null && addedCards.Count > 0)
                {
                    RelicTrackerRegistry.DispatchForModel(source, (tracker, owner, model) =>
                        tracker.OnCardsAddedToDeck(owner, model, addedCards, RelicStatsManager.ActiveRunStore));
                }
            });
        }
    }

    [HarmonyPatch(typeof(CardCmd), nameof(CardCmd.Enchant), new[] { typeof(EnchantmentModel), typeof(CardModel), typeof(decimal) })]
    private static class CardCmdEnchantObserver
    {
        [HarmonyPrefix]
        private static void Prefix(out AbstractModel? __state) =>
            __state = RelicStatsManager.IsTrackingActive ? ActiveModelStack.ResolveActiveModel(null) : null;

        [HarmonyPostfix]
        private static void Postfix(CardModel card, EnchantmentModel? __result, AbstractModel? __state)
        {
            if (__state == null || __result == null || !RelicStatsManager.IsTrackingActive)
                return;

            RelicTrackerRegistry.DispatchForModel(__state, (tracker, owner, model) =>
                tracker.OnCardEnchanted(owner, model, card.Title, RelicStatsManager.ActiveRunStore));
        }
    }

    [HarmonyPatch(typeof(CardPileCmd), nameof(CardPileCmd.RemoveFromDeck), new[] { typeof(IReadOnlyList<CardModel>), typeof(bool) })]
    private static class CardPileCmdRemoveFromDeckObserver
    {
        [HarmonyPrefix]
        private static void Prefix(IReadOnlyList<CardModel> cards, out (AbstractModel Source, List<string> Titles)? __state)
        {
            if (!RelicStatsManager.IsTrackingActive)
            {
                __state = null;
                return;
            }

            var source = ActiveModelStack.ResolveActiveModel(null);
            if (source == null)
            {
                __state = null;
                return;
            }

            var titles = cards.Where(c => c.Pile?.Type == PileType.Deck).Select(c => c.Title).ToList();
            __state = titles.Count > 0 ? (source, titles) : null;
        }

        [HarmonyPostfix]
        private static void Postfix((AbstractModel Source, List<string> Titles)? __state, ref Task __result)
        {
            if (__state == null)
                return;

            var (source, titles) = __state.Value;
            __result = AsyncTaskTracker.WrapTask(__result, () =>
            {
                if (!RelicStatsManager.IsTrackingActive)
                    return;

                RelicTrackerRegistry.DispatchForModel(source, (tracker, owner, model) =>
                    tracker.OnCardsRemovedFromDeck(owner, model, titles, RelicStatsManager.ActiveRunStore));
            });
        }
    }

    [HarmonyPatch(typeof(CardPileCmd), nameof(CardPileCmd.AddGeneratedCardsToCombat), new[]
    {
        typeof(IEnumerable<CardModel>),
        typeof(PileType),
        typeof(Player),
        typeof(CardPilePosition),
    })]
    private static class CardPileCmdAddGeneratedCardsToCombatObserver
    {
        [HarmonyPrefix]
        private static void Prefix(out AbstractModel? __state) =>
            __state = RelicStatsManager.IsTrackingActive ? ActiveModelStack.ResolveActiveModel(null) : null;

        [HarmonyPostfix]
        private static void Postfix(AbstractModel? __state, ref Task<IReadOnlyList<CardPileAddResult>> __result)
        {
            if (__state == null)
                return;

            var source = __state;
            __result = AsyncTaskTracker.WrapTask(__result, results =>
            {
                if (!RelicStatsManager.IsTrackingActive)
                    return;

                var added = results.Where(r => r.success && r.cardAdded != null).Select(r => r.cardAdded!).ToList();
                if (added.Count == 0)
                    return;

                RelicTrackerRegistry.DispatchForModel(source, (tracker, owner, model) =>
                    tracker.OnCombatCardsGenerated(owner, model, added, RelicStatsManager.ActiveRunStore));
            });
        }
    }

    [HarmonyPatch(typeof(Hook), nameof(Hook.AfterModifyingPowerAmountGiven), new[]
    {
        typeof(ICombatState),
        typeof(IEnumerable<AbstractModel>),
        typeof(PowerModel),
    })]
    private static class HookAfterModifyingPowerAmountGivenObserver
    {
        [HarmonyPrefix]
        private static void Prefix(IEnumerable<AbstractModel>? modifiers, PowerModel modifiedPower)
        {
            if (!RelicStatsManager.IsTrackingActive || modifiers == null)
                return;

            foreach (var relic in modifiers.OfType<RelicModel>())
            {
                var owner = RelicStatsManager.TryGetRelicOwner(relic);
                if (owner != null && RelicTrackerRegistry.TryGetByRelicType(relic.GetType(), out var tracker) && tracker != null)
                {
                    tracker.OnModifiedPowerAmountGiven(owner, relic, modifiedPower, RelicStatsManager.ActiveRunStore);
                }
            }
        }
    }

    [HarmonyPatch(typeof(RestSiteSynchronizer), "ChooseOption", new[] { typeof(Player), typeof(int) })]
    private static class RestSiteSynchronizerChooseOptionObserver
    {
        [HarmonyPostfix]
        private static void Postfix(Player player, ref Task<bool> __result)
        {
            if (!RelicStatsManager.IsTrackingActive)
                return;

            __result = AsyncTaskTracker.WrapTask(__result, success =>
            {
                if (!RelicStatsManager.IsTrackingActive || !success)
                    return;

                int choiceCount = player.RunState.CurrentMapPointHistoryEntry?.GetEntry(player.NetId)?.RestSiteChoices.Count ?? 0;
                RelicTrackerRegistry.NotifyOwnedRelics(player, (tracker, relic) =>
                    tracker.OnRestSiteOptionCompleted(player, relic, choiceCount, RelicStatsManager.ActiveRunStore));
            });
        }
    }
}
