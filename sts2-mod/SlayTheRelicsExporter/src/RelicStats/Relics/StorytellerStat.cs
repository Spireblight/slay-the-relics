// Derived in part from StsRelicStats (MIT License, Copyright (c) 2020 ForgottenArbiter). See LICENSE-RelicStats.

using MegaCrit.Sts2.Core.Models.Relics;
using SlayTheRelicsExporter.RelicStats.Core;
using SlayTheRelicsExporter.RelicStats.Framework;

namespace SlayTheRelicsExporter.RelicStats.Relics;

internal sealed class StorytellerStat : PowerRelicStat<Storyteller>
{
    public override string RelicEntry => RelicStatIds.Storyteller;
    public override string Label => "Aim gained: ";
    public override string? ScopedHookMethod => nameof(Storyteller.AfterRoomEntered);
}
