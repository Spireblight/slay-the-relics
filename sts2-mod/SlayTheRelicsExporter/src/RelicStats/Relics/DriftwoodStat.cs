// Derived in part from StsRelicStats (MIT License, Copyright (c) 2020 ForgottenArbiter). See LICENSE-RelicStats.

using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Models.Relics;
using MegaCrit.Sts2.Core.Rewards;
using MegaCrit.Sts2.Core.Runs;
using SlayTheRelicsExporter.RelicStats.Core;
using SlayTheRelicsExporter.RelicStats.Framework;

namespace SlayTheRelicsExporter.RelicStats.Relics;

internal sealed class DriftwoodStat : RelicStatTracker<Driftwood>
{
    private static readonly ConditionalWeakTable<CardReward, StrongBox<ulong>> TaggedRewards = new();
    private static readonly MethodInfo? RewardPlayerGetter = AccessTools.PropertyGetter(typeof(Reward), "Player");

    public override string RelicEntry => RelicStatIds.Driftwood;
    public override string Label => "Times rerolled: ";

    public override void ApplyCustomPatches(Harmony harmony)
    {
        var mod = AccessTools.Method(typeof(Driftwood), nameof(Driftwood.TryModifyRewardsLate));
        var reroll = AccessTools.Method(typeof(CardReward), nameof(CardReward.Reroll));

        harmony.Patch(mod, postfix: new HarmonyMethod(typeof(DriftwoodStat), nameof(TryModifyRewardsLatePostfix)));
        harmony.Patch(reroll, prefix: new HarmonyMethod(typeof(DriftwoodStat), nameof(RerollPrefix)));
    }

    private static void TryModifyRewardsLatePostfix(Driftwood __instance, List<Reward> rewards, bool __result)
    {
        if (!__result)
            return;

        var owner = RelicStatsManager.TryGetRelicOwner(__instance);
        if (owner == null)
            return;

        foreach (var cardReward in rewards.OfType<CardReward>())
        {
            TaggedRewards.AddOrUpdate(cardReward, new StrongBox<ulong>(owner.NetId));
        }
    }

    private static void RerollPrefix(CardReward __instance)
    {
        if (!__instance.CanReroll || !RunManager.Instance.IsInProgress)
            return;

        ulong ownerId;
        if (TaggedRewards.TryGetValue(__instance, out var box))
        {
            ownerId = box.Value;
        }
        else if (RewardPlayerGetter?.Invoke(__instance, null) is Player player && player.Relics.Any(r => r is Driftwood))
        {
            ownerId = player.NetId;
        }
        else
        {
            return;
        }

        RelicStatsManager.ActiveRunStore.IncrementAmount(ownerId, RelicStatIds.Driftwood);
    }
}
