// Derived in part from StsRelicStats (MIT License, Copyright (c) 2020 ForgottenArbiter). See LICENSE-RelicStats.

using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Relics;
using SlayTheRelicsExporter.RelicStats.Core;
using SlayTheRelicsExporter.RelicStats.Framework;

namespace SlayTheRelicsExporter.RelicStats.Relics;

internal sealed class EmotionChipStat : OrbRelicStat<EmotionChip>
{
    public override string RelicEntry => RelicStatIds.EmotionChip;

    public override void OnOrbPassiveTriggered(Player owner, AbstractModel sourceModel, OrbModel orb, RunRelicStatsStore store)
    {
        RecordOrbTrigger(owner, orb, store);
    }
}
