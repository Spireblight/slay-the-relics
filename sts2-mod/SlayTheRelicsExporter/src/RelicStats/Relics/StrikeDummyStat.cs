// Derived in part from StsRelicStats (MIT License, Copyright (c) 2020 ForgottenArbiter). See LICENSE-RelicStats.

using MegaCrit.Sts2.Core.Models.Relics;
using SlayTheRelicsExporter.RelicStats.Core;
using SlayTheRelicsExporter.RelicStats.Framework;

namespace SlayTheRelicsExporter.RelicStats.Relics;

internal sealed class StrikeDummyStat : DamageModifierRelicStat<StrikeDummy>
{
    public override string RelicEntry => RelicStatIds.StrikeDummy;
    public override string Label => "Damage added: ";
    public override DamageModifierRole DamageModifierRole => DamageModifierRole.AdditiveAdded;
}
