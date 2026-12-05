// Derived in part from StsRelicStats (MIT License, Copyright (c) 2020 ForgottenArbiter). See LICENSE-RelicStats.

using MegaCrit.Sts2.Core.Models.Relics;
using SlayTheRelicsExporter.RelicStats.Core;
using SlayTheRelicsExporter.RelicStats.Framework;

namespace SlayTheRelicsExporter.RelicStats.Relics;

internal sealed class PlanisphereStat : HealingRelicStat<Planisphere>
{
    public override string RelicEntry => RelicStatIds.Planisphere;
    public override string? ScopedHookMethod => nameof(Planisphere.AfterRoomEntered);
}
