// Derived in part from StsRelicStats (MIT License, Copyright (c) 2020 ForgottenArbiter). See LICENSE-RelicsStats.

using MegaCrit.Sts2.Core.Models.Relics;
using SlayTheRelicsExporter.RelicStats.Core;
using SlayTheRelicsExporter.RelicStats.Framework;

namespace SlayTheRelicsExporter.RelicStats.Relics;

internal sealed class LavaLampStat : DeckCardModifierCountRelicStat<LavaLamp>
{
    public override string RelicEntry => RelicStatIds.LavaLamp;
    public override string Label => "Cards upgraded: ";
}
