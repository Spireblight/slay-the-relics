// Derived in part from StsRelicStats (MIT License, Copyright (c) 2020 ForgottenArbiter). See LICENSE-RelicStats.

using MegaCrit.Sts2.Core.Models.Relics;
using SlayTheRelicsExporter.RelicStats.Core;
using SlayTheRelicsExporter.RelicStats.Framework;

namespace SlayTheRelicsExporter.RelicStats.Relics;

internal sealed class WarHammerStat : CardUpgradeRelicStat<WarHammer>
{
    public override string RelicEntry => RelicStatIds.WarHammer;
    public override string? ScopedHookMethod => nameof(WarHammer.AfterCombatVictory);
}
