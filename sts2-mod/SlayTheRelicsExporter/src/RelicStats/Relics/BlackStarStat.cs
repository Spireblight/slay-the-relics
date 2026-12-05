// Derived in part from StsRelicStats (MIT License, Copyright (c) 2020 ForgottenArbiter). See LICENSE-RelicStats.

using MegaCrit.Sts2.Core.Models.Relics;
using SlayTheRelicsExporter.RelicStats.Core;
using SlayTheRelicsExporter.RelicStats.Framework;

namespace SlayTheRelicsExporter.RelicStats.Relics;

internal sealed class BlackStarStat : RewardTriggerRelicStat<BlackStar>
{
    public override string RelicEntry => RelicStatIds.BlackStar;
    public override string Label => "Extra relics: ";
}
