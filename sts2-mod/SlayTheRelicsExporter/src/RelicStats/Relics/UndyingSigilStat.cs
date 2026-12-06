// Derived in part from StsRelicStats (MIT License, Copyright (c) 2020 ForgottenArbiter). See LICENSE-RelicStats.

using MegaCrit.Sts2.Core.Models.Relics;
using SlayTheRelicsExporter.RelicStats.Core;
using SlayTheRelicsExporter.RelicStats.Framework;

namespace SlayTheRelicsExporter.RelicStats.Relics;

internal sealed class UndyingSigilStat : DamageModifierRelicStat<UndyingSigil>
{
    public override string RelicEntry => RelicStatIds.UndyingSigil;
    public override string Label => "Damage prevented: ";
    public override DamageModifierRole DamageModifierRole => DamageModifierRole.MultiplicativePrevented;
}
