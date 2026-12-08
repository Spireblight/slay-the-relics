// Derived in part from StsRelicStats (MIT License, Copyright (c) 2020 ForgottenArbiter). See LICENSE-RelicStats.

using System;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Relics;
using SlayTheRelicsExporter.RelicStats.Core;
using SlayTheRelicsExporter.RelicStats.Framework;

namespace SlayTheRelicsExporter.RelicStats.Relics;

internal sealed class SturdyClampStat : RelicStatTracker<SturdyClamp>
{
    private const int MaxRetainedBlock = 10;

    public override string RelicEntry => RelicStatIds.SturdyClamp;
    public override RelicStatKind Kind => RelicStatKind.CombatExtendedInt;
    public override string Label => "Block retained: ";

    public override void OnPreventedBlockClear(Player owner, RelicModel relic, Creature creature, int currentBlock, RunRelicStatsStore store)
    {
        if (creature == owner.Creature && currentBlock > 0)
        {
            int retained = Math.Min(currentBlock, MaxRetainedBlock);
            store.IncrementAmount(owner.NetId, StorageKey, retained);
        }
    }
}
