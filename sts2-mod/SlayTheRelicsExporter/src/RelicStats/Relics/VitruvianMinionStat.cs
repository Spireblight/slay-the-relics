// Derived in part from StsRelicStats (MIT License, Copyright (c) 2020 ForgottenArbiter). See LICENSE-RelicStats.

using System;
using System.Linq;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Relics;
using SlayTheRelicsExporter.RelicStats.Core;
using SlayTheRelicsExporter.RelicStats.Framework;

namespace SlayTheRelicsExporter.RelicStats.Relics;

internal sealed class VitruvianMinionStat : RelicStatTracker<VitruvianMinion>
{
    public override string RelicEntry => RelicStatIds.VitruvianMinion;
    public override RelicStatKind Kind => RelicStatKind.VitruvianMinion;
    public override DamageModifierRole DamageModifierRole => DamageModifierRole.MultiplicativeAdded;

    public override void OnDamageModifierDelta(Player owner, RelicModel relic, int delta, RunRelicStatsStore store)
    {
        if (delta > 0)
        {
            store.IncrementAmount(owner.NetId, StorageKey, delta);
        }
    }

    public override void OnModifiedBlockAmount(
        Player owner,
        RelicModel relic,
        decimal modifiedBlock,
        CardModel? cardSource,
        CardPlay? cardPlay,
        RunRelicStatsStore store)
    {
        if (modifiedBlock <= 0m || cardSource == null || !cardSource.Tags.Contains(CardTag.Minion))
            return;

        int extra = (int)Math.Floor(modifiedBlock) - (int)Math.Floor(modifiedBlock / 2m);
        if (extra > 0)
        {
            store.IncrementSecondaryAmount(owner.NetId, StorageKey, extra);
        }
    }
}
