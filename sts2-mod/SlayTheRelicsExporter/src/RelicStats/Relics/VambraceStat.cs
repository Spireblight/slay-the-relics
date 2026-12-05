// Derived in part from StsRelicStats (MIT License, Copyright (c) 2020 ForgottenArbiter). See LICENSE-RelicStats.

using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Relics;
using SlayTheRelicsExporter.RelicStats.Core;
using SlayTheRelicsExporter.RelicStats.Framework;

namespace SlayTheRelicsExporter.RelicStats.Relics;

internal sealed class VambraceStat : BlockDoublerRelicStat<Vambrace>
{
    public override string RelicEntry => RelicStatIds.Vambrace;

    protected override bool ShouldRecord(CardModel? cardSource, CardPlay? cardPlay) => cardSource != null;
}
