// Derived in part from StsRelicStats (MIT License, Copyright (c) 2020 ForgottenArbiter). See LICENSE-RelicStats.

using System.Collections.Generic;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Relics;
using SlayTheRelicsExporter.RelicStats.Core;
using SlayTheRelicsExporter.RelicStats.Framework;

namespace SlayTheRelicsExporter.RelicStats.Relics;

internal sealed class MusicBoxStat : RelicStatTracker<MusicBox>
{
    public override string RelicEntry => RelicStatIds.MusicBox;
    public override RelicStatKind Kind => RelicStatKind.CombatExtendedInt;
    public override string Label => "Attacks generated: ";
    public override string? ScopedHookMethod => nameof(MusicBox.AfterCardPlayed);

    public override void OnCombatCardsGenerated(Player owner, AbstractModel sourceModel, IReadOnlyList<CardModel> cards, RunRelicStatsStore store)
    {
        if (cards.Count > 0)
        {
            store.IncrementAmount(owner.NetId, StorageKey, cards.Count);
        }
    }
}
