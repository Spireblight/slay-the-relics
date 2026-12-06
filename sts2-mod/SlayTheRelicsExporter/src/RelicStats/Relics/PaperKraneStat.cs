// Derived in part from StsRelicStats (MIT License, Copyright (c) 2020 ForgottenArbiter). See LICENSE-RelicStats.

using MegaCrit.Sts2.Core.Models.Relics;
using SlayTheRelicsExporter.RelicStats.Core;
using SlayTheRelicsExporter.RelicStats.Framework;

namespace SlayTheRelicsExporter.RelicStats.Relics;

internal sealed class PaperKraneStat : DamageModifierRelicStat<PaperKrane>
{
    public override string RelicEntry => RelicStatIds.PaperKrane;
    public override string Label => "Damage prevented: ";
}
