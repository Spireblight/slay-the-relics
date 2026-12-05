// Derived in part from StsRelicStats (MIT License, Copyright (c) 2020 ForgottenArbiter). See LICENSE-RelicStats.

using System.Reflection;
using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Relics;
using SlayTheRelicsExporter.RelicStats.Core;
using SlayTheRelicsExporter.RelicStats.Framework;

namespace SlayTheRelicsExporter.RelicStats.Relics;

internal sealed class PenNibStat : RelicStatTracker<PenNib>
{
    private static readonly PropertyInfo? AttackToDoubleProp = AccessTools.Property(typeof(PenNib), "AttackToDouble");

    public override string RelicEntry => RelicStatIds.PenNib;
    public override RelicStatKind Kind => RelicStatKind.CombatExtendedInt;
    public override string Label => "Attacks doubled: ";

    public override void OnBeforeCardPlayed(Player owner, RelicModel relic, CardPlay cardPlay, RunRelicStatsStore store)
    {
        if (relic is not PenNib penNib || penNib.AttacksPlayed != 0)
            return;

        var attackToDouble = AttackToDoubleProp?.GetValue(penNib) as CardModel;
        if (attackToDouble == cardPlay.Card)
        {
            store.IncrementAmount(owner.NetId, StorageKey);
        }
    }
}
