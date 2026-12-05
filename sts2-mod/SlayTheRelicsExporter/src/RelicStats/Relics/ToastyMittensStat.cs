// Derived in part from StsRelicStats (MIT License, Copyright (c) 2020 ForgottenArbiter). See LICENSE-RelicStats.

using MegaCrit.Sts2.Core.Models.Relics;
using SlayTheRelicsExporter.RelicStats.Core;
using SlayTheRelicsExporter.RelicStats.Framework;

namespace SlayTheRelicsExporter.RelicStats.Relics;

internal sealed class ToastyMittensStat : PowerRelicStat<ToastyMittens>
{
    public override string RelicEntry => RelicStatIds.ToastyMittens;
    public override string Label => "Strength gained: ";
}
