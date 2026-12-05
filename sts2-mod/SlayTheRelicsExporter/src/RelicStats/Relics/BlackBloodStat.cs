// Derived in part from StsRelicStats (MIT License, Copyright (c) 2020 ForgottenArbiter). See LICENSE-RelicStats.

using MegaCrit.Sts2.Core.Models.Relics;
using SlayTheRelicsExporter.RelicStats.Core;
using SlayTheRelicsExporter.RelicStats.Framework;

namespace SlayTheRelicsExporter.RelicStats.Relics;

internal sealed class BlackBloodStat : HealingRelicStat<BlackBlood>
{
    public override string RelicEntry => RelicStatIds.BlackBlood;
    public override string? StorageKeyOverride => RelicStatIds.BurningBlood;
    public override string? ScopedHookMethod => nameof(BlackBlood.AfterCombatVictory);
}
