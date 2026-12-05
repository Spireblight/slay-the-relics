// Derived in part from StsRelicStats (MIT License, Copyright (c) 2020 ForgottenArbiter). See LICENSE-RelicStats.

using MegaCrit.Sts2.Core.Models.Relics;
using SlayTheRelicsExporter.RelicStats.Core;
using SlayTheRelicsExporter.RelicStats.Framework;

namespace SlayTheRelicsExporter.RelicStats.Relics;

internal sealed class MiniRegentStat : PowerRelicStat<MiniRegent>
{
    public override string RelicEntry => RelicStatIds.MiniRegent;
    public override string Label => "Strength gained: ";
    public override string? ScopedHookMethod => nameof(MiniRegent.AfterStarsSpent);
}
