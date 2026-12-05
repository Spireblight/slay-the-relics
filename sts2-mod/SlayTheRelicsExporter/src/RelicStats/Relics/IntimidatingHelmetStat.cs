// Derived in part from StsRelicStats (MIT License, Copyright (c) 2020 ForgottenArbiter). See LICENSE-RelicStats.

using MegaCrit.Sts2.Core.Models.Relics;
using SlayTheRelicsExporter.RelicStats.Core;
using SlayTheRelicsExporter.RelicStats.Framework;

namespace SlayTheRelicsExporter.RelicStats.Relics;

internal sealed class IntimidatingHelmetStat : BlockRelicStat<IntimidatingHelmet>
{
    public override string RelicEntry => RelicStatIds.IntimidatingHelmet;
    public override string? ScopedHookMethod => nameof(IntimidatingHelmet.BeforeCardPlayed);
}
