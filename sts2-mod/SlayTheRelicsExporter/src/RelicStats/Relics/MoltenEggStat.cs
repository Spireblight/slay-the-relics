// Derived in part from StsRelicStats (MIT License, Copyright (c) 2020 ForgottenArbiter). See LICENSE-RelicStats.

using MegaCrit.Sts2.Core.Models.Relics;
using SlayTheRelicsExporter.RelicStats.Core;
using SlayTheRelicsExporter.RelicStats.Framework;

namespace SlayTheRelicsExporter.RelicStats.Relics;

internal sealed class MoltenEggStat : DeckCardModifierCountRelicStat<MoltenEgg>
{
    public override string RelicEntry => RelicStatIds.MoltenEgg;
    public override string Label => "Cards upgraded: ";
}
