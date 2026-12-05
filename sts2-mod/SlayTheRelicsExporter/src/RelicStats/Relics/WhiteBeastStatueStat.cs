// Derived in part from StsRelicStats (MIT License, Copyright (c) 2020 ForgottenArbiter). See LICENSE-RelicStats.

using System.Linq;
using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Relics;
using MegaCrit.Sts2.Core.Odds;
using MegaCrit.Sts2.Core.Rooms;
using MegaCrit.Sts2.Core.Runs;
using SlayTheRelicsExporter.RelicStats.Core;
using SlayTheRelicsExporter.RelicStats.Framework;

namespace SlayTheRelicsExporter.RelicStats.Relics;

internal sealed class WhiteBeastStatueStat : RelicStatTracker<WhiteBeastStatue>
{
    public override string RelicEntry => RelicStatIds.WhiteBeastStatue;
    public override RelicStatKind Kind => RelicStatKind.WhiteBeast;
    public override string Label => "Expected extra potions: ";

    public override void OnRelicObtained(Player player, RelicModel relic, RunRelicStatsStore store)
    {
        var tracker = store.GetOrCreateWhiteBeastTracker(player.NetId);
        tracker.CaptureInitial(player.PlayerOdds.PotionReward.CurrentValue);
    }

    public override void ApplyCustomPatches(Harmony harmony)
    {
        var method = AccessTools.Method(
            typeof(PotionRewardOdds),
            nameof(PotionRewardOdds.Roll),
            new[] { typeof(Player), typeof(RoomType) });

        harmony.Patch(method, prefix: new HarmonyMethod(typeof(WhiteBeastStatueStat), nameof(RollPrefix)));
    }

    private static void RollPrefix(PotionRewardOdds __instance, Player player, RoomType roomType)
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
