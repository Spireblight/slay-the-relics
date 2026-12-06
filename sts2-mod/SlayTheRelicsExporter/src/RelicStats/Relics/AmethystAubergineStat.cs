// Derived in part from StsRelicStats (MIT License, Copyright (c) 2020 ForgottenArbiter). See LICENSE-RelicStats.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Models.Relics;
using MegaCrit.Sts2.Core.Rewards;
using MegaCrit.Sts2.Core.Rooms;
using MegaCrit.Sts2.Core.Runs;
using SlayTheRelicsExporter.RelicStats.Core;
using SlayTheRelicsExporter.RelicStats.Framework;

namespace SlayTheRelicsExporter.RelicStats.Relics;

internal sealed class AmethystAubergineStat : RelicStatTracker<AmethystAubergine>
{
    private sealed record TaggedReward(ulong OwnerId, Player Owner);

    private static readonly ConditionalWeakTable<GoldReward, TaggedReward> Rewards = new();

    public override string RelicEntry => RelicStatIds.AmethystAubergine;
    public override string Label => "Gold earned: ";

    public override void ApplyCustomPatches(Harmony harmony)
    {
        var mod = AccessTools.Method(typeof(AmethystAubergine), nameof(AmethystAubergine.TryModifyRewards));
        var sel = AccessTools.Method(typeof(GoldReward), "OnSelect");

        harmony.Patch(
            mod,
            prefix: new HarmonyMethod(typeof(AmethystAubergineStat), nameof(TryModifyRewardsPrefix)),
            postfix: new HarmonyMethod(typeof(AmethystAubergineStat), nameof(TryModifyRewardsPostfix)));
        harmony.Patch(
            sel,
            prefix: new HarmonyMethod(typeof(AmethystAubergineStat), nameof(OnSelectPrefix)),
            postfix: new HarmonyMethod(typeof(AmethystAubergineStat), nameof(OnSelectPostfix)));
    }

    private static void TryModifyRewardsPrefix(List<Reward> rewards, out int __state) =>
        __state = rewards.Count;

    private static void TryModifyRewardsPostfix(
        AmethystAubergine __instance,
        List<Reward> rewards,
        int __state,
        bool __result)
    {
        if (!__result)
            return;

        var owner = RelicStatsManager.TryGetRelicOwner(__instance);
        if (owner == null)
            return;

        for (int i = __state; i < rewards.Count; i++)
        {
            if (rewards[i] is GoldReward goldReward)
            {
                Rewards.AddOrUpdate(goldReward, new TaggedReward(owner.NetId, owner));
            }
        }
    }

    private static void OnSelectPrefix(GoldReward __instance, out (TaggedReward Tag, int GoldBefore)? __state)
    {
        __state = Rewards.TryGetValue(__instance, out var tag)
            ? (tag, tag.Owner.Gold)
            : null;
    }

    private static void OnSelectPostfix(
        GoldReward __instance,
        (TaggedReward Tag, int GoldBefore)? __state,
        ref Task<bool> __result)
    {
        if (__state == null)
            return;

        var (tag, goldBefore) = __state.Value;
        __result = AsyncTaskTracker.WrapTask(__result, taken =>
        {
            if (!taken || !RunManager.Instance.IsInProgress)
                return;

            int gained = Math.Min(Math.Max(0, tag.Owner.Gold - goldBefore), __instance.Amount);
            if (gained > 0)
            {
                RelicStatsManager.ActiveRunStore.IncrementAmount(tag.OwnerId, RelicStatIds.AmethystAubergine, gained);
            }
        });
    }
}
