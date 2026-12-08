// Derived in part from StsRelicStats (MIT License, Copyright (c) 2020 ForgottenArbiter). See LICENSE-RelicStats.

using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Relics;
using SlayTheRelicsExporter.RelicStats.Core;
using SlayTheRelicsExporter.RelicStats.Framework;

namespace SlayTheRelicsExporter.RelicStats.Relics;

internal sealed class HistoryCourseStat : RelicStatTracker<HistoryCourse>
{
    public override string RelicEntry => RelicStatIds.HistoryCourse;
    public override RelicStatKind Kind => RelicStatKind.CombatExtendedInt;
    public override string Label => "Attacks replayed: ";
    public override string? ScopedHookMethod => nameof(HistoryCourse.AfterAutoPrePlayPhaseEntered);

    public override void OnCardAutoPlayed(Player owner, AbstractModel sourceModel, CardPlay cardPlay, RunRelicStatsStore store)
    {
        store.IncrementAmount(owner.NetId, StorageKey);
    }
}
