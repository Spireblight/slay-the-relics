// Derived in part from StsRelicStats (MIT License, Copyright (c) 2020 ForgottenArbiter). See LICENSE-RelicStats.

using System;
using System.Collections.Generic;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Models.Relics;
using SlayTheRelicsExporter.RelicStats.Core;
using SlayTheRelicsExporter.RelicStats.Framework;

namespace SlayTheRelicsExporter.RelicStats.Relics;

internal sealed class SelfFormingClayStat : BlockRelicStat<SelfFormingClay>
{
    public override string RelicEntry => RelicStatIds.SelfFormingClay;
    public override IReadOnlyList<Type> ObservedModelTypes { get; } = new[] { typeof(SelfFormingClayPower) };
    public override Type? ScopedHookTargetType => typeof(SelfFormingClayPower);
    public override string? ScopedHookMethod => nameof(SelfFormingClayPower.AfterBlockCleared);
}
