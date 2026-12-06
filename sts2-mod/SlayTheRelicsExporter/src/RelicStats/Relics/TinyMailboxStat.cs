// Derived in part from StsRelicStats (MIT License, Copyright (c) 2020 ForgottenArbiter). See LICENSE-RelicStats.

using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using HarmonyLib;
using MegaCrit.Sts2.Core.Models.Relics;
using MegaCrit.Sts2.Core.Rewards;
using MegaCrit.Sts2.Core.Runs;
using SlayTheRelicsExporter.RelicStats.Core;
using SlayTheRelicsExporter.RelicStats.Framework;

namespace SlayTheRelicsExporter.RelicStats.Relics;

internal sealed class TinyMailboxStat : RelicStatTracker<TinyMailbox>
{
    private static readonly ConditionalWeakTable<PotionReward, StrongBox<ulong>> Rewards = new();

    public override string RelicEntry => RelicStatIds.TinyMailbox;
    public override string Label => "Potions generated: ";

    public override void ApplyCustomPatches(Harmony harmony)
    {
        var mod = AccessTools.Method(typeof(TinyMailbox), nameof(TinyMailbox.TryModifyRestSiteHealRewards));
        var sel = AccessTools.Method(typeof(PotionReward), "OnSelect");

        harmony.Patch(
            mod,
            prefix: new HarmonyMethod(typeof(TinyMailboxStat), nameof(TryModifyRestSiteHealRewardsPrefix)),
            postfix: new HarmonyMethod(typeof(TinyMailboxStat), nameof(TryModifyRestSiteHealRewardsPostfix)));
        harmony.Patch(sel, postfix: new HarmonyMethod(typeof(TinyMailboxStat), nameof(OnSelectPostfix)));
    }

    private static void TryModifyRestSiteHealRewardsPrefix(List<Reward> rewards, out int __state) =>
        __state = rewards.Count;

    private static void TryModifyRestSiteHealRewardsPostfix(
        TinyMailbox __instance,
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
            if (rewards[i] is PotionReward potionReward)
            {
                Rewards.AddOrUpdate(potionReward, new StrongBox<ulong>(owner.NetId));
            }
        }
    }

    private static void OnSelectPostfix(PotionReward __instance, ref Task<bool> __result)
    {
        if (!Rewards.TryGetValue(__instance, out var box))
            return;

        ulong ownerId = box.Value;
        __result = AsyncTaskTracker.WrapTask(__result, taken =>
        {
            if (taken && __instance.ClaimedPotion != null && RunManager.Instance.IsInProgress)
            {
                RelicStatsManager.ActiveRunStore.IncrementAmount(ownerId, RelicStatIds.TinyMailbox);
            }
        });
    }
}
