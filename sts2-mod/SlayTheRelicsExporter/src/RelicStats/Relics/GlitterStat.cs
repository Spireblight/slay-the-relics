// Derived in part from StsRelicStats (MIT License, Copyright (c) 2020 ForgottenArbiter). See LICENSE-RelicStats.

using MegaCrit.Sts2.Core.Models.Relics;
using SlayTheRelicsExporter.RelicStats.Core;
using SlayTheRelicsExporter.RelicStats.Framework;

namespace SlayTheRelicsExporter.RelicStats.Relics;

internal sealed class GlitterStat : DeckCardModifierCountRelicStat<Glitter>
{
    public override string RelicEntry => RelicStatIds.Glitter;
    public override string Label => "Cards enchanted: ";
}
