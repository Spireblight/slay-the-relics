// Derived in part from StsRelicStats (MIT License, Copyright (c) 2020 ForgottenArbiter). See LICENSE-RelicStats.

using MegaCrit.Sts2.Core.Models.Relics;
using SlayTheRelicsExporter.RelicStats.Core;
using SlayTheRelicsExporter.RelicStats.Framework;

namespace SlayTheRelicsExporter.RelicStats.Relics;

internal sealed class StoneCrackerStat : CardUpgradeCountRelicStat<StoneCracker>
{
    public override string RelicEntry => RelicStatIds.StoneCracker;
    public override RelicStatKind Kind => RelicStatKind.CombatOnlyInt;
    public override string? ScopedHookMethod => nameof(StoneCracker.AfterRoomEntered);
}
