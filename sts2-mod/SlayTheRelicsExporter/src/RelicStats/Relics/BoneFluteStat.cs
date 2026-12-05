// Derived in part from StsRelicStats (MIT License, Copyright (c) 2020 ForgottenArbiter). See LICENSE-RelicStats.

using MegaCrit.Sts2.Core.Models.Relics;
using SlayTheRelicsExporter.RelicStats.Core;
using SlayTheRelicsExporter.RelicStats.Framework;

namespace SlayTheRelicsExporter.RelicStats.Relics;

internal sealed class BoneFluteStat : BlockRelicStat<BoneFlute>
{
    public override string RelicEntry => RelicStatIds.BoneFlute;
    public override string? ScopedHookMethod => nameof(BoneFlute.AfterAttack);
}
