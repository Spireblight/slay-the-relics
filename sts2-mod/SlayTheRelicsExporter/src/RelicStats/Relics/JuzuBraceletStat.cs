// Derived in part from StsRelicStats (MIT License, Copyright (c) 2020 ForgottenArbiter). See LICENSE-RelicStats.

using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using HarmonyLib;
using MegaCrit.Sts2.Core.Models.Relics;
using MegaCrit.Sts2.Core.Odds;
using MegaCrit.Sts2.Core.Random;
using MegaCrit.Sts2.Core.Rooms;
using MegaCrit.Sts2.Core.Runs;
using SlayTheRelicsExporter.RelicStats.Core;
using SlayTheRelicsExporter.RelicStats.Framework;

namespace SlayTheRelicsExporter.RelicStats.Relics;

internal sealed class JuzuBraceletStat : RelicStatTracker<JuzuBracelet>
{
    private static readonly FieldInfo? NonEventOddsField = AccessTools.Field(typeof(UnknownMapPointOdds), "_nonEventOdds");
    private static readonly FieldInfo? RngField = AccessTools.Field(typeof(UnknownMapPointOdds), "_rng");

    public override string RelicEntry => RelicStatIds.JuzuBracelet;
    public override string Label => "Combats avoided: ";

    public override void ApplyCustomPatches(Harmony harmony)
    {
        var method = AccessTools.Method(
            typeof(UnknownMapPointOdds),
            nameof(UnknownMapPointOdds.Roll),
            new[] { typeof(IEnumerable<RoomType>), typeof(IRunState) });

        harmony.Patch(method, prefix: new HarmonyMethod(typeof(JuzuBraceletStat), nameof(RollPrefix)));
    }

    private static void RollPrefix(UnknownMapPointOdds __instance, IEnumerable<RoomType> blacklist, IRunState runState)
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
