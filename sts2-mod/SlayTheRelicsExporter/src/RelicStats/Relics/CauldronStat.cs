// Derived in part from StsRelicStats (MIT License, Copyright (c) 2020 ForgottenArbiter). See LICENSE-RelicStats.

using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using HarmonyLib;
using MegaCrit.Sts2.Core.Models.Relics;
using MegaCrit.Sts2.Core.Rewards;
using MegaCrit.Sts2.Core.Runs;
using SlayTheRelicsExporter.RelicStats.Core;
using SlayTheRelicsExporter.RelicStats.Framework;

namespace SlayTheRelicsExporter.RelicStats.Relics;

internal sealed class CauldronStat : RelicStatTracker<Cauldron>
{
    private static readonly ConditionalWeakTable<PotionReward, StrongBox<ulong>> Rewards = new();

    public override string RelicEntry => RelicStatIds.Cauldron;
    public override string Label => "Potions picked up: ";

    public override void ApplyCustomPatches(Harmony harmony)
    {
        var gen = AccessTools.Method(typeof(Cauldron), "GenerateRewards");
        var sel = AccessTools.Method(typeof(PotionReward), "OnSelect");

        harmony.Patch(gen, postfix: new HarmonyMethod(typeof(CauldronStat), nameof(GenerateRewardsPostfix)));
        harmony.Patch(sel, postfix: new HarmonyMethod(typeof(CauldronStat), nameof(OnSelectPostfix)));
    }

    private static void GenerateRewardsPostfix(Cauldron __instance, List<Reward> __result)
    {
        var owner = RelicStatsManager.TryGetRelicOwner(__instance);
        if (owner == null) return;

        foreach (var reward in __result.OfType<PotionReward>())
        {
            Rewards.AddOrUpdate(reward, new StrongBox<ulong>(owner.NetId));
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
                RelicStatsManager.ActiveRunStore.IncrementAmount(ownerId, RelicStatIds.Cauldron);
            }
        });
    }
}
