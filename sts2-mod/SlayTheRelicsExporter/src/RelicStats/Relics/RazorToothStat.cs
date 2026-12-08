// Derived in part from StsRelicStats (MIT License, Copyright (c) 2020 ForgottenArbiter). See LICENSE-RelicStats.

using MegaCrit.Sts2.Core.Models.Relics;
using SlayTheRelicsExporter.RelicStats.Core;
using SlayTheRelicsExporter.RelicStats.Framework;

namespace SlayTheRelicsExporter.RelicStats.Relics;

internal sealed class RazorToothStat : CardUpgradeCountRelicStat<RazorTooth>
{
    public override string RelicEntry => RelicStatIds.RazorTooth;
    public override RelicStatKind Kind => RelicStatKind.CombatExtendedInt;
    public override string? ScopedHookMethod => nameof(RazorTooth.AfterCardPlayed);
}
