// Derived in part from StsRelicStats (MIT License, Copyright (c) 2020 ForgottenArbiter). See LICENSE-RelicStats.

using System;
using System.Collections.Generic;
using System.Linq;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models.Relics;
using SlayTheRelicsExporter.RelicStats.Core;
using SlayTheRelicsExporter.RelicStats.Framework;

namespace SlayTheRelicsExporter.RelicStats.Relics;

internal sealed class StorybookStat : RelicStatTracker<Storybook>
{
    public override string RelicEntry => RelicStatIds.Storybook;
    public override RelicStatKind Kind => RelicStatKind.SingleInt;
    public override string Label => "Max HP lost: ";

    public override IReadOnlyList<Type> ObservedModelTypes => new[]
    {
        typeof(Storybook),
        typeof(BrightestFlame),
    };

    public override Player? ResolveOwner(AbstractModel model)
    {
        if (model is BrightestFlame card)
        {
            return card.Owner != null && card.Owner.Relics.Any(r => r is Storybook) ? card.Owner : null;
        }
        return base.ResolveOwner(model);
    }

    public override void OnMaxHpLost(Player owner, AbstractModel sourceModel, Creature target, int maxHpLost, RunRelicStatsStore store)
    {
        if (target == owner.Creature && maxHpLost > 0)
        {
            store.IncrementAmount(owner.NetId, StorageKey, maxHpLost);
        }
    }
}
