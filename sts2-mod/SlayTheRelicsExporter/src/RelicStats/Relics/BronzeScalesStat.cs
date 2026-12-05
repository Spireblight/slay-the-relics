// Derived in part from StsRelicStats (MIT License, Copyright (c) 2020 ForgottenArbiter). See LICENSE-RelicStats.

using System;
using System.Collections.Generic;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Models.Relics;
using SlayTheRelicsExporter.RelicStats.Core;
using SlayTheRelicsExporter.RelicStats.Framework;

namespace SlayTheRelicsExporter.RelicStats.Relics;

internal sealed class BronzeScalesStat : DamageRelicStat<BronzeScales>
{
    public override string RelicEntry => RelicStatIds.BronzeScales;
    public override IReadOnlyList<Type> ObservedModelTypes { get; } = new[] { typeof(ThornsPower) };

    public override void OnDamageDealt(Player owner, AbstractModel sourceModel, int unblockedDamage, RunRelicStatsStore store)
    {
        int credited = Math.Min(3, unblockedDamage);
        if (credited > 0)
        {
            store.IncrementAmount(owner.NetId, StorageKey, credited);
        }
    }
}
